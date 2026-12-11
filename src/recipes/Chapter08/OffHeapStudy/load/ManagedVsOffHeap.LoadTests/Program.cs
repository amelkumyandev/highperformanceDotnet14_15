using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using HdrHistogram;
using NBomber.Contracts;
using NBomber.Contracts.Stats;
using NBomber.CSharp;

LoadArguments parsed = LoadArguments.Parse(args);
Directory.CreateDirectory(parsed.Output);
string repositoryRoot = FindRepositoryRoot();

if (parsed.SingleMode is null)
{
    Random orderRandom = new(parsed.Seed);
    string[] order = parsed.Modes.OrderBy(_ => orderRandom.Next()).ToArray();
    await File.WriteAllTextAsync(
        Path.Combine(parsed.Output, "execution-order.json"),
        JsonSerializer.Serialize(order, JsonOptions.Default));
    foreach (string mode in order)
    {
        string childOutput = Path.Combine(parsed.Output, mode);
        Directory.CreateDirectory(childOutput);
        ProcessStartInfo childInfo = new(Environment.ProcessPath!)
        {
            UseShellExecute = false,
            WorkingDirectory = repositoryRoot,
        };
        foreach (string argument in args)
        {
            childInfo.ArgumentList.Add(argument);
        }

        childInfo.ArgumentList.Add("--single-mode");
        childInfo.ArgumentList.Add(mode);
        childInfo.ArgumentList.Add("--output");
        childInfo.ArgumentList.Add(childOutput);
        using Process child = Process.Start(childInfo) ??
            throw new InvalidOperationException($"Unable to launch the HTTP smoke process for '{mode}'.");
        await child.WaitForExitAsync();
        if (child.ExitCode != 0)
        {
            return child.ExitCode;
        }
    }

    return 0;
}

string selectedMode = parsed.SingleMode;
string projectPath = Path.Combine(repositoryRoot, HostProjectPath(selectedMode));
if (!File.Exists(projectPath))
{
    throw new FileNotFoundException("The selected cache application project was not found.", projectPath);
}

int port = ReserveLoopbackPort();
Uri baseAddress = new($"http://127.0.0.1:{port}");
using Process host = StartHost(projectPath, baseAddress, parsed.Configuration, repositoryRoot);
try
{
    using HttpClient client = CreateClient(baseAddress);
    await WaitUntilHealthy(client, host, selectedMode);
    await SeedDataset(client, parsed.Seed);
    int largePayloadRoundTrips = await ValidateLargePayloadRoundTrips(client, parsed.Seed, selectedMode);

    byte[] payload64 = CreatePayload(64, parsed.Seed + 64);
    byte[] payload4KiB = CreatePayload(4096, parsed.Seed + 4096);
    Recorder latency = new(
        1,
        60_000_000,
        3,
        static (instanceId, lowest, highest, digits) => new LongHistogram(instanceId, lowest, highest, digits));
    long operationSequence = -1;
    Func<IScenarioContext, Task<IResponse>> operationHandler = async _ =>
    {
        long operation = Interlocked.Increment(ref operationSequence);
        long started = Stopwatch.GetTimestamp();
        try
        {
            using HttpResponseMessage response = await ExecuteOperation(client, operation, payload64, payload4KiB);
            RecordLatency(latency, started);
            string statusCode = ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture);
            long sizeBytes = response.Content.Headers.ContentLength ?? 0;
            bool accepted = response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NotFound;
            return accepted
                ? Response.Ok(statusCode: statusCode, sizeBytes: sizeBytes)
                : Response.Fail(statusCode: statusCode, message: response.ReasonPhrase ?? "HTTP request failed.");
        }
        catch (Exception exception)
        {
            RecordLatency(latency, started);
            return Response.Fail(statusCode: "exception", message: exception.Message);
        }
    };

    ScenarioProps scenario = Scenario.Create($"cache_{selectedMode}_smoke", operationHandler)
        .WithMaxFailCount(1)
        .WithThresholds(Threshold.Create(stats => stats.Fail.Request.Count == 0))
        .WithoutWarmUp()
        .WithLoadSimulations(
            Simulation.RampingConstant(copies: 8, during: TimeSpan.FromSeconds(1)),
            Simulation.KeepConstant(copies: 8, during: parsed.Duration - TimeSpan.FromSeconds(1)));

    NodeStats stats = NBomberRunner
        .RegisterScenarios(scenario)
        .WithTestSuite("binary-cache-http-smoke")
        .WithTestName(selectedMode)
        .WithReportFolder(parsed.Output)
        .WithReportFileName($"nbomber-{selectedMode}")
        .WithReportFormats(ReportFormat.Html, ReportFormat.Csv, ReportFormat.Md)
        .Run();

    HistogramBase interval = latency.GetIntervalHistogram();
    int failures = stats.ScenarioStats.Sum(static item => item.Fail.Request.Count);
    int operations = stats.ScenarioStats.Sum(static item => item.Ok.Request.Count + item.Fail.Request.Count);
    HttpSmokeResult result = new(
        selectedMode,
        parsed.Profile,
        parsed.Seed,
        operations,
        failures,
        interval.GetValueAtPercentile(50),
        interval.GetValueAtPercentile(95),
        interval.GetValueAtPercentile(99),
        interval.GetValueAtPercentile(99.9),
        interval.GetMaxValue(),
        stats.Duration.TotalSeconds,
        LargePayloadCatalog.Sizes,
        largePayloadRoundTrips,
        LocalSameHostSmoke: true,
        PerformanceRankingAllowed: false);
    await File.WriteAllTextAsync(
        Path.Combine(parsed.Output, "http-smoke-result.json"),
        JsonSerializer.Serialize(result, JsonOptions.Default));

    return failures == 0 && stats.Thresholds.All(static threshold => !threshold.IsFailed) ? 0 : 1;
}
finally
{
    if (!host.HasExited)
    {
        host.Kill(entireProcessTree: true);
        await host.WaitForExitAsync();
    }
}

static string HostProjectPath(string mode) => mode switch
{
    "managed-gc" => "src/BinaryTtlCache/ManagedGc/BinaryTtlCache.ManagedGc.csproj",
    "off-heap" => "src/BinaryTtlCache/OffHeap/BinaryTtlCache.OffHeap.csproj",
    _ => throw new ArgumentException($"Unsupported mode '{mode}'."),
};

static Process StartHost(string projectPath, Uri baseAddress, string configuration, string repositoryRoot)
{
    ProcessStartInfo startInfo = new("dotnet")
    {
        UseShellExecute = false,
        WorkingDirectory = repositoryRoot,
    };
    startInfo.ArgumentList.Add("run");
    startInfo.ArgumentList.Add("-c");
    startInfo.ArgumentList.Add(configuration);
    startInfo.ArgumentList.Add("--no-build");
    startInfo.ArgumentList.Add("--project");
    startInfo.ArgumentList.Add(projectPath);
    startInfo.ArgumentList.Add("--urls");
    startInfo.ArgumentList.Add(baseAddress.ToString());
    startInfo.Environment["Logging__LogLevel__Default"] = "Warning";
    startInfo.Environment["Cache__ByteBudget"] = (64L * 1024 * 1024).ToString(CultureInfo.InvariantCulture);
    return Process.Start(startInfo) ?? throw new InvalidOperationException("Unable to start the cache application.");
}

static HttpClient CreateClient(Uri baseAddress)
{
    SocketsHttpHandler handler = new()
    {
        MaxConnectionsPerServer = 128,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    };
    return new HttpClient(handler, disposeHandler: true)
    {
        BaseAddress = baseAddress,
        Timeout = TimeSpan.FromSeconds(10),
    };
}

static async Task WaitUntilHealthy(HttpClient client, Process host, string expectedMode)
{
    using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(30));
    while (!timeout.IsCancellationRequested)
    {
        if (host.HasExited)
        {
            throw new InvalidOperationException($"Cache application exited before health with code {host.ExitCode}.");
        }

        try
        {
            using HttpResponseMessage response = await client.GetAsync("/health", timeout.Token);
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync(timeout.Token);
                if (json.Contains(expectedMode, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
        }
        catch (HttpRequestException)
        {
        }
        catch (TaskCanceledException) when (!timeout.IsCancellationRequested)
        {
        }

        await Task.Delay(TimeSpan.FromMilliseconds(100), timeout.Token);
    }

    throw new TimeoutException("Cache application did not become healthy within 30 seconds.");
}

static async Task SeedDataset(HttpClient client, int seed)
{
    const int itemCount = 2048;
    byte[] value = CreatePayload(256, seed);
    using SemaphoreSlim throttle = new(32);
    Task[] puts = Enumerable.Range(0, itemCount)
        .Select(async key =>
        {
            await throttle.WaitAsync();
            try
            {
                using ByteArrayContent content = new(value);
                using HttpResponseMessage response = await client.PutAsync($"/cache/{key}?ttlSeconds=3600", content);
                response.EnsureSuccessStatusCode();
            }
            finally
            {
                throttle.Release();
            }
        })
        .ToArray();
    await Task.WhenAll(puts);
}

static async Task<int> ValidateLargePayloadRoundTrips(HttpClient client, int seed, string mode)
{
    int completed = 0;
    for (int index = 0; index < LargePayloadCatalog.Sizes.Length; index++)
    {
        int size = LargePayloadCatalog.Sizes[index];
        ulong key = checked(9_000_000UL + (ulong)index);
        byte[] expected = CreatePayload(size, seed + size);

        using (ByteArrayContent content = new(expected))
        using (HttpResponseMessage put = await client.PutAsync($"/cache/{key}?ttlSeconds=300", content))
        {
            put.EnsureSuccessStatusCode();
        }

        using (HttpResponseMessage get = await client.GetAsync($"/cache/{key}"))
        {
            get.EnsureSuccessStatusCode();
            byte[] observed = await get.Content.ReadAsByteArrayAsync();
            if (!expected.AsSpan().SequenceEqual(observed))
            {
                throw new InvalidDataException(
                    $"The {size}-byte HTTP round trip returned different payload bytes in mode '{mode}'.");
            }
        }

        using (HttpResponseMessage delete = await client.DeleteAsync($"/cache/{key}"))
        {
            delete.EnsureSuccessStatusCode();
        }

        completed++;
    }

    return completed;
}

static async Task<HttpResponseMessage> ExecuteOperation(
    HttpClient client,
    long operation,
    byte[] payload64,
    byte[] payload4KiB)
{
    int selector = (int)(operation % 100);
    if (selector < 80)
    {
        return await client.GetAsync($"/cache/{operation & 4095}");
    }

    ulong mutationKey = 4096UL + ((ulong)operation & 2047UL);
    if (selector < 95)
    {
        byte[] payload = selector % 2 == 0 ? payload64 : payload4KiB;
        using ByteArrayContent content = new(payload);
        return await client.PutAsync($"/cache/{mutationKey}?ttlSeconds=300", content);
    }

    return await client.DeleteAsync($"/cache/{mutationKey}");
}

static byte[] CreatePayload(int size, int seed)
{
    byte[] value = new byte[size];
    new Random(seed).NextBytes(value);
    return value;
}

static void RecordLatency(Recorder recorder, long started)
{
    long elapsedMicroseconds = (long)Math.Ceiling(
        (Stopwatch.GetTimestamp() - started) * 1_000_000d / Stopwatch.Frequency);
    recorder.RecordValue(Math.Clamp(elapsedMicroseconds, 1, 60_000_000));
}

static int ReserveLoopbackPort()
{
    TcpListener listener = new(IPAddress.Loopback, 0);
    listener.Start();
    int port = ((IPEndPoint)listener.LocalEndpoint).Port;
    listener.Stop();
    return port;
}

static string FindRepositoryRoot()
{
    DirectoryInfo? directory = new(AppContext.BaseDirectory);
    while (directory is not null)
    {
        if (File.Exists(Path.Combine(directory.FullName, "ManagedVsOffHeap.sln")))
        {
            return directory.FullName;
        }

        directory = directory.Parent;
    }

    throw new DirectoryNotFoundException("Could not locate ManagedVsOffHeap.sln.");
}

internal sealed record HttpSmokeResult(
    string Mode,
    string Profile,
    int Seed,
    int Operations,
    int Errors,
    long P50Microseconds,
    long P95Microseconds,
    long P99Microseconds,
    long P999Microseconds,
    long MaximumMicroseconds,
    double DurationSeconds,
    int[] LargePayloadSizesBytes,
    int LargePayloadRoundTrips,
    bool LocalSameHostSmoke,
    bool PerformanceRankingAllowed);

internal sealed record LoadArguments(
    string Profile,
    string[] Modes,
    string? SingleMode,
    int Seed,
    string Output,
    string Configuration,
    TimeSpan Duration)
{
    internal static LoadArguments Parse(string[] args)
    {
        Dictionary<string, string> values = new(StringComparer.OrdinalIgnoreCase);
        for (int index = 0; index < args.Length; index += 2)
        {
            if (index + 1 >= args.Length || !args[index].StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Invalid argument near '{args[index]}'.");
            }

            values[args[index][2..]] = args[index + 1];
        }

        string profile = values.GetValueOrDefault("profile", "ci-smoke").ToLowerInvariant();
        TimeSpan duration = profile switch
        {
            "ci-smoke" => TimeSpan.FromSeconds(10),
            "standard" => TimeSpan.FromMinutes(5),
            _ => throw new ArgumentException($"Unknown profile '{profile}'."),
        };
        if (values.TryGetValue("duration", out string? durationText))
        {
            duration = TimeSpan.Parse(durationText, CultureInfo.InvariantCulture);
        }

        string[] modes = values.GetValueOrDefault("modes", "managed-gc,off-heap")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(static mode => mode.ToLowerInvariant())
            .ToArray();
        if (modes.Length == 0 || modes.Any(static mode => mode is not ("managed-gc" or "off-heap")))
        {
            throw new ArgumentException("Modes must contain managed-gc, off-heap, or both.");
        }

        string configuration = values.GetValueOrDefault("configuration", "Release");
        if (configuration is not ("Release" or "Debug"))
        {
            throw new ArgumentException("Configuration must be Release or Debug.");
        }

        if (duration < TimeSpan.FromSeconds(2))
        {
            throw new ArgumentOutOfRangeException(nameof(args), "HTTP smoke duration must be at least two seconds.");
        }

        return new LoadArguments(
            profile,
            modes,
            values.GetValueOrDefault("single-mode"),
            int.Parse(values.GetValueOrDefault("seed", "424242"), CultureInfo.InvariantCulture),
            Path.GetFullPath(values.GetValueOrDefault("output", "artifacts/load/http-smoke")),
            configuration,
            duration);
    }
}

internal static class JsonOptions
{
    internal static readonly JsonSerializerOptions Default = new() { WriteIndented = true };
}

internal static class LargePayloadCatalog
{
    internal static readonly int[] Sizes =
    [
        8 * 1024,
        16 * 1024,
        64 * 1024,
        128 * 1024,
        256 * 1024,
        512 * 1024,
        1024 * 1024,
    ];
}
