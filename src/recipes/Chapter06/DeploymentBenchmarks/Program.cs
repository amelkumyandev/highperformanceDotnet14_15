using System.Diagnostics;
using System.Globalization;

const string coreLibraryBuild = "11.0.26.53018";

if (args.Length < 4 || !int.TryParse(args[0], CultureInfo.InvariantCulture, out int rounds)
    || rounds < 1 || rounds > 100 || !File.Exists(Path.Combine(args[2], "dotnet.exe")))
{
    Console.Error.WriteLine("Usage: DeploymentBenchmarks <rounds> <output.csv> <isolated-dotnet-root> <mode=path> [mode=path ...]");
    return 2;
}

string dotnetRoot = Path.GetFullPath(args[2]);
var deployments = new List<Deployment>();
foreach (string argument in args.Skip(3))
{
    string[] pair = argument.Split('=', 2);
    if (pair.Length != 2 || pair[0] is not ("FDD-JIT" or "SCD-JIT" or "SCD-R2R" or "NativeAOT")
        || !File.Exists(pair[1]) || deployments.Any(d => d.Name == pair[0]))
    {
        Console.Error.WriteLine($"Invalid or duplicate deployment: {argument}");
        return 2;
    }
    deployments.Add(new Deployment(pair[0], Path.GetFullPath(pair[1])));
}

var results = new List<Observation>();
for (int round = 0; round < rounds; round++)
{
    for (int index = 0; index < deployments.Count; index++)
    {
        // Rotate the first deployment so every mode runs in each position over a full cycle.
        Deployment deployment = deployments[(round + index) % deployments.Count];
        string expected = $"RUNTIME .NET 11.0.0 build={coreLibraryBuild} X64 dynamic-code={deployment.Name != "NativeAOT"}";
        results.Add(await MeasureAsync(deployment, round + 1, dotnetRoot, expected));
    }
}

await using (var report = new StreamWriter(new FileStream(args[1], FileMode.CreateNew, FileAccess.Write)))
{
    await report.WriteLineAsync("Mode,Round,ReadinessMs,FirstResultMs,ReadyWorkingSetBytes,WarmOps,WarmMs,WarmChecksum,RuntimeIdentity");
    foreach (Observation observation in results)
    {
        await report.WriteLineAsync(FormattableString.Invariant(
            $"{observation.Mode},{observation.Round},{observation.ReadinessMs:F6},{observation.FirstResultMs:F6},{observation.WorkingSetBytes},50000,{observation.WarmMs:F6},26400000,{observation.Runtime}"));
    }
}

Console.WriteLine($"DeploymentWorker | {rounds} fresh launches per mode | 50,000 measured batches per launch");
Console.WriteLine("Times are medians. First result is the parent round trip. Working set is sampled at readiness.");
Console.WriteLine();
Console.WriteLine($"{"Mode",-18} {"Ready (ms)",12} {"First (ms)",12} {"Ready WS (MiB)",16} {"Warm batch (ms)",17}");
foreach (IGrouping<string, Observation> group in results.GroupBy(item => item.Mode))
{
    double ready = Median(group.Select(o => o.ReadinessMs));
    double first = Median(group.Select(o => o.FirstResultMs));
    double memory = Median(group.Select(o => o.WorkingSetBytes / 1_048_576d));
    double warm = Median(group.Select(o => o.WarmMs));
    Console.WriteLine(FormattableString.Invariant($"{group.Key,-18} {ready,12:F3} {first,12:F3} {memory,16:F3} {warm,17:F3}"));
}
Console.WriteLine();
foreach (IGrouping<string, Observation> group in results.GroupBy(item => item.Mode))
    Console.WriteLine($"{group.Key,-18} {group.First().Runtime}");
return 0;

static async Task<Observation> MeasureAsync(Deployment deployment, int round, string dotnetRoot, string expected)
{
    var startInfo = new ProcessStartInfo(deployment.Executable)
    {
        WorkingDirectory = Path.GetDirectoryName(deployment.Executable)!,
        UseShellExecute = false,
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        CreateNoWindow = true,
    };
    foreach (string name in startInfo.Environment.Keys.ToArray())
    {
        if (name.StartsWith("DOTNET_", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("COMPlus_", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("CORECLR_", StringComparison.OrdinalIgnoreCase))
            startInfo.Environment.Remove(name);
    }
    startInfo.Environment["DOTNET_ROOT_X64"] = dotnetRoot;
    startInfo.Environment["DOTNET_ROLL_FORWARD"] = "Disable";

    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
    long started = Stopwatch.GetTimestamp();
    using Process process = Process.Start(startInfo)
        ?? throw new InvalidOperationException($"Cannot start {deployment.Name}.");

    try
    {
        string? ready = await process.StandardOutput.ReadLineAsync(timeout.Token);
        double readiness = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
        if (ready != "READY")
            throw new InvalidDataException($"{deployment.Name} did not report readiness.");

        process.Refresh();
        long workingSet = process.WorkingSet64;
        long firstStarted = Stopwatch.GetTimestamp();
        process.StandardInput.WriteLine("FIRST");
        string? first = await process.StandardOutput.ReadLineAsync(timeout.Token);
        double firstResult = Stopwatch.GetElapsedTime(firstStarted).TotalMilliseconds;
        if (first != "FIRST 528")
            throw new InvalidDataException($"{deployment.Name} returned an incorrect first result: {first}.");

        process.StandardInput.WriteLine("WARM");
        string[] warm = (await process.StandardOutput.ReadLineAsync(timeout.Token) ?? "").Split(' ');
        if (warm is not ["WARM", "50000", "26400000", var milliseconds]
            || !double.TryParse(milliseconds, CultureInfo.InvariantCulture, out double warmMs)
            || !double.IsFinite(warmMs) || warmMs <= 0)
            throw new InvalidDataException($"{deployment.Name} returned an invalid warm result.");

        string? runtime = await process.StandardOutput.ReadLineAsync(timeout.Token);
        if (runtime != expected)
            throw new InvalidDataException($"{deployment.Name} reported '{runtime}'. Expected '{expected}'.");

        process.StandardInput.WriteLine("EXIT");
        await process.WaitForExitAsync(timeout.Token);
        if (process.ExitCode != 0)
            throw new InvalidDataException($"{deployment.Name} exited with code {process.ExitCode}.");

        return new Observation(deployment.Name, round, readiness, firstResult, workingSet, warmMs, runtime[8..]);
    }
    finally
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill();
                await process.WaitForExitAsync();
            }
        }
        catch (InvalidOperationException) when (process.HasExited)
        {
            // The process exited between the status check and Kill.
        }
    }
}

static double Median(IEnumerable<double> values)
{
    double[] items = values.Order().ToArray();
    int middle = items.Length / 2;
    return items.Length % 2 == 0 ? (items[middle - 1] + items[middle]) / 2 : items[middle];
}

internal sealed record Deployment(string Name, string Executable);
internal sealed record Observation(string Mode, int Round, double ReadinessMs, double FirstResultMs,
    long WorkingSetBytes, double WarmMs, string Runtime);
