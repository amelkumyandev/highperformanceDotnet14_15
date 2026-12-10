using System.Diagnostics;

internal static class BurstProbe
{
    private static BurstBufferPool? retained;

    internal static async Task HoldAsync(int budget)
    {
        await using var host = new BurstHost(budget);
        await host.StartAsync();
        int bytes = await host.RunBatchAsync(verify: true);
        retained = host.Pool;
        try
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            var result = retained.Snapshot();
            if (result.Retained != budget)
                throw new InvalidOperationException("The expected buffers were not retained.");
            Console.WriteLine($"READY PID {Environment.ProcessId} budget={budget} reply-bytes={bytes} retained={result.Retained} pooled-bytes={result.Retained * BurstBufferPool.BufferBytes}");
            Console.ReadLine();
            GC.KeepAlive(retained);
        }
        finally
        {
            retained = null;
        }
    }

    internal static async Task RecoveryAsync(int budget)
    {
        const int warmups = 8;
        const int batches = 128;
        await using var host = new BurstHost(budget);
        await host.StartAsync();
        for (int i = 0; i < warmups; i++)
            await host.RunBatchAsync();

        using Process process = Process.GetCurrentProcess();
        PrintSnapshot("before", host, process);
        var elapsed = new double[batches];
        for (int i = 0; i < elapsed.Length; i++)
        {
            long start = Stopwatch.GetTimestamp();
            await host.RunBatchAsync();
            elapsed[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            Console.WriteLine(FormattableString.Invariant($"SAMPLE budget={budget} burst={i + 1} ms={elapsed[i]:F6}"));
        }
        PrintSnapshot("drained", host, process);
        await Task.Delay(TimeSpan.FromSeconds(1));
        PrintSnapshot("idle-1000ms", host, process);
        Array.Sort(elapsed);
        double p99 = elapsed[(int)Math.Ceiling(elapsed.Length * 0.99) - 1];
        Console.WriteLine(FormattableString.Invariant($"RECOVERY budget={budget} bursts={batches} sequential-burst-p99-ms={p99:F6}"));
    }

    private static void PrintSnapshot(string phase, BurstHost host, Process process)
    {
        var counters = host.Pool.Snapshot();
        process.Refresh();
        Console.WriteLine($"MEM stage={phase} retained={counters.Retained} pooled-bytes={counters.Retained * BurstBufferPool.BufferBytes} allocations={counters.Allocated} discards={counters.Discarded} working-set={process.WorkingSet64} gen2={GC.CollectionCount(2)}");
    }
}
