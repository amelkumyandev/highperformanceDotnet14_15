using System.Diagnostics;
using System.Globalization;

internal sealed class BatchObservation(bool verifyBytes = false, bool trackQueue = false)
{
    private readonly long[] completed = new long[BatchWork.Count];
    internal long StartAt { get; } = Stopwatch.GetTimestamp();
    internal bool VerifyBytes { get; } = verifyBytes;
    internal bool TrackQueue { get; } = trackQueue;
    internal PeakCounter Http { get; } = new();
    internal PeakCounter Cpu { get; } = new();
    internal PeakCounter Queue { get; } = new();

    internal void Complete(int id) => completed[id] = Stopwatch.GetTimestamp();

    internal double[] CompletionMilliseconds()
    {
        if (completed.Contains(0L))
            throw new InvalidOperationException("The observation is missing an item completion.");
        return completed.Select(end => Stopwatch.GetElapsedTime(StartAt, end).TotalMilliseconds).ToArray();
    }
}

internal sealed class PeakCounter
{
    private int active;
    private int peak;
    internal int Peak => Volatile.Read(ref peak);

    internal void Enter()
    {
        Observe(Interlocked.Increment(ref active));
    }

    internal void Observe(int now)
    {
        int previous = Peak;
        while (now > previous)
        {
            int observed = Interlocked.CompareExchange(ref peak, now, previous);
            if (observed == previous)
                return;
            previous = observed;
        }
    }

    internal void Exit() => Interlocked.Decrement(ref active);
}

internal static class ObservedRun
{
    private sealed record Case(string Name, int MaxHttp, int MaxCpu,
        Func<BatchWork, BatchObservation?, Task<ItemResult[]>> Run);

    private static readonly Case[] Io =
    [
        new("SequentialIo", 1, 0, (w, o) => w.Sequential(compress: false, o)),
        new("Bounded4", 4, 0, (w, o) => w.Bound(4, compress: false, o)),
        new("Bounded8", 8, 0, (w, o) => w.Bound(8, compress: false, o)),
        new("Bounded16", 16, 0, (w, o) => w.Bound(16, compress: false, o)),
        new("Eager96", 96, 0, (w, o) => w.Eager(o))
    ];

    private static readonly Case[] Mixed =
    [
        new("SequentialMixed", 1, 1, (w, o) => w.Sequential(compress: true, o)),
        new("Fused8", 8, 8, (w, o) => w.Bound(8, compress: true, o)),
        new("Staged8Io1Cpu", 8, 1, (w, o) => w.Staged(8, 1, o)),
        new("Staged8Io4Cpu", 8, 4, (w, o) => w.Staged(8, 4, o))
    ];

    internal static async Task VerifyAsync(BatchWork work)
    {
        foreach (var cases in new[] { Io, Mixed })
        {
            ItemResult[]? baseline = null;
            foreach (var test in cases)
            {
                var observation = new BatchObservation(verifyBytes: true);
                ItemResult[] actual = await test.Run(work, observation);
                baseline ??= actual;
                Check(test, observation, actual, baseline);
                Console.WriteLine($"VERIFIED {test.Name} items={actual.Length} http-peak={observation.Http.Peak} cpu-peak={observation.Cpu.Peak}");
            }
        }
    }

    internal static async Task MeasureAsync(BatchWork work, string output)
    {
        const int warmups = 4;
        const int batches = 20;
        using var process = Process.GetCurrentProcess();
        using var file = new FileStream(output, FileMode.CreateNew);
        using var writer = new StreamWriter(file);
        writer.WriteLine("Mode,Case,Round,Item,CompletionMs,BatchMs,ProcessCpuMs,HttpPeak,CpuPeak");
        foreach (var (mode, cases) in new[] { ("Io", Io), ("Mixed", Mixed) })
        {
            ItemResult[] baseline = await cases[0].Run(work, null);
            for (int round = -warmups; round < batches; round++)
            {
                for (int offset = 0; offset < cases.Length; offset++)
                {
                    Case test = cases[(offset + round + warmups) % cases.Length];
                    process.Refresh();
                    TimeSpan cpuBefore = process.TotalProcessorTime;
                    var observation = new BatchObservation();
                    ItemResult[] actual = await test.Run(work, observation);
                    double elapsed = Stopwatch.GetElapsedTime(observation.StartAt).TotalMilliseconds;
                    process.Refresh();
                    double cpu = (process.TotalProcessorTime - cpuBefore).TotalMilliseconds;
                    double[] completion = Check(test, observation, actual, baseline);
                    if (round < 0)
                        continue;
                    for (int id = 0; id < actual.Length; id++)
                        writer.WriteLine(string.Create(CultureInfo.InvariantCulture,
                            $"{mode},{test.Name},{round + 1},{id},{completion[id]:F6},{elapsed:F6},{cpu:F6},{observation.Http.Peak},{observation.Cpu.Peak}"));
                }
            }
        }
    }

    private static double[] Check(Case test, BatchObservation observation,
        ItemResult[] actual, ItemResult[] baseline)
    {
        if (actual.Length != BatchWork.Count || !actual.SequenceEqual(baseline)
            || actual.Any(item => item.Bytes <= 0)
            || observation.Http.Peak < 1 || observation.Http.Peak > test.MaxHttp
            || observation.Cpu.Peak > test.MaxCpu || (test.MaxCpu > 0 && observation.Cpu.Peak == 0))
            throw new InvalidOperationException($"The verified results or in-flight limits differ for {test.Name}.");
        return observation.CompletionMilliseconds();
    }
}
