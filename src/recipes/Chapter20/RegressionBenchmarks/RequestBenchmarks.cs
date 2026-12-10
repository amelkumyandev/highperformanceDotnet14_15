using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Logging;

[MemoryDiagnoser]
public class RequestBenchmarks
{
    private LookupService service = null!;

    [GlobalSetup]
    public async Task StartAsync() => service = await LookupService.OpenAsync();

    [GlobalCleanup]
    public ValueTask StopAsync() => service.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<int> RebuildLookup() => service.WaveAsync(reuse: false);

    [Benchmark]
    public Task<int> ReuseLookup() => service.WaveAsync(reuse: true);

    internal static async Task VerifyAsync()
    {
        await using var live = await LookupService.OpenAsync();
        foreach (bool reuse in new[] { false, true })
        {
            int returned = await live.WaveAsync(reuse);
            await live.CheckMissingAsync(reuse);
            Console.WriteLine($"HTTP reuse={reuse} matched={returned} missing=404 checksum={LookupService.ExpectedSum}");
        }
    }

    internal static async Task ExerciseAsync(bool reuse, bool capture)
    {
        using var listener = capture ? TraceReader.Listen() : null;
        await using var live = await LookupService.OpenAsync();
        for (int i = 0; i < 64; i++)
            await live.WaveAsync(reuse);

        Console.WriteLine($"READY PID {Environment.ProcessId} reuse={reuse} spans={capture}");
        await Task.Delay(TimeSpan.FromSeconds(3));
        var clock = Stopwatch.StartNew();
        int waves = 0;
        while (clock.Elapsed < TimeSpan.FromSeconds(10))
        {
            await live.WaveAsync(reuse, traceFirst: capture && waves < 8);
            waves++;
            await Task.Delay(4);
        }

        Console.WriteLine($"DONE reuse={reuse} waves={waves} requests={waves * LookupService.Keys.Length} elapsed-ms={clock.Elapsed.TotalMilliseconds:F1}");
    }
}

internal sealed class LookupService(WebApplication app, HttpClient client) : IAsyncDisposable
{
    internal const int CatalogSize = 4096;
    internal static readonly int[] Keys = [7, 31, 127, 511, 1023, 2047, 3071, 4095];
    internal static readonly int ExpectedSum = Keys.Sum(ExpectedPrice);
    private static readonly CatalogRow[] Rows = Enumerable.Range(0, CatalogSize)
        .Select(static id => new CatalogRow(id, ExpectedPrice(id))).ToArray();
    private static readonly Dictionary<int, int> Snapshot = BuildIndex();
    internal static readonly ActivitySource Activities = new("Chapter20.Regression");

    internal static async Task<LookupService> OpenAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0,
            endpoint => endpoint.Protocols = HttpProtocols.Http1));
        var app = builder.Build();
        app.MapGet("/quote/{mode}/{id:int}", Quote);
        await app.StartAsync();
        var client = new HttpClient(new SocketsHttpHandler
        {
            UseProxy = false,
            UseCookies = false,
            MaxConnectionsPerServer = Keys.Length
        })
        {
            BaseAddress = new Uri(app.Urls.Single()),
            DefaultRequestVersion = HttpVersion.Version11,
            DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
            Timeout = TimeSpan.FromSeconds(10)
        };
        return new LookupService(app, client);
    }

    private static IResult Quote(HttpContext context, string mode, int id, bool trace = false)
    {
        ActivityContext parent = default;
        if (trace && !ActivityContext.TryParse(context.Request.Headers.TraceParent,
                context.Request.Headers.TraceState, isRemote: true, out parent))
            throw new InvalidOperationException("The traced HTTP request lacked a W3C parent.");
        using var request = trace
            ? Activities.StartActivity("quote.endpoint", ActivityKind.Server, parent) : null;
        return Lookup(mode == "reuse", id, trace) is int price
            ? Results.Text(price.ToString(System.Globalization.CultureInfo.InvariantCulture))
            : Results.NotFound();
    }

    private static int? Lookup(bool reuse, int id, bool trace)
    {
        using var lookup = trace ? Activities.StartActivity("quote.lookup") : null;
        var index = reuse ? Snapshot : BuildIndex();
        return index.TryGetValue(id, out int result) ? result : null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Dictionary<int, int> BuildIndex() =>
        Rows.ToDictionary(static row => row.Id, static row => row.Price);

    private static int ExpectedPrice(int id) => id * 3 + 100;

    internal async Task<int> WaveAsync(bool reuse, bool traceFirst = false)
    {
        Task<int>[] pending = new Task<int>[Keys.Length];
        for (int i = 0; i < pending.Length; i++)
            pending[i] = RequestAsync(reuse, Keys[i], traceFirst && i == 0);
        int[] prices = await Task.WhenAll(pending);
        if (prices.Sum() != ExpectedSum)
            throw new InvalidOperationException("The returned quotes differ.");
        return prices.Length;
    }

    private async Task<int> RequestAsync(bool reuse, int id, bool trace)
    {
        using var activity = trace ? Activities.StartActivity("quote.client", ActivityKind.Client) : null;
        string route = reuse ? "reuse" : "rebuild";
        using var message = new HttpRequestMessage(HttpMethod.Get, $"/quote/{route}/{id}?trace={trace}")
        {
            Version = client.DefaultRequestVersion,
            VersionPolicy = client.DefaultVersionPolicy
        };
        if (activity?.Id is string traceParent)
            message.Headers.TryAddWithoutValidation("traceparent", traceParent);
        using var response = await client.SendAsync(message);
        response.EnsureSuccessStatusCode();
        string body = await response.Content.ReadAsStringAsync();
        if (!int.TryParse(body, out int value) || value != ExpectedPrice(id))
            throw new InvalidOperationException("A quote did not match its catalog row.");
        return value;
    }

    internal async Task CheckMissingAsync(bool reuse)
    {
        string route = reuse ? "reuse" : "rebuild";
        using var response = await client.GetAsync($"/quote/{route}/{CatalogSize}");
        if (response.StatusCode != HttpStatusCode.NotFound)
            throw new InvalidOperationException("Missing quote did not return 404.");
    }

    public async ValueTask DisposeAsync()
    {
        client.Dispose();
        await app.StopAsync();
        await app.DisposeAsync();
    }

    private readonly record struct CatalogRow(int Id, int Price);
}
