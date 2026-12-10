using System.Diagnostics;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Text.Json;

internal static class GcModeProbe
{
    private const int Workers = 4;
    private const int Slots = 128;
    private const int BlockBytes = 8192;

    internal static void Run(string latency, int blocks)
    {
        if (blocks is not (512 or 8192))
            throw new ArgumentOutOfRangeException(nameof(blocks));

        long expected = (long)Workers * blocks * (blocks + 1) / 2;
        if (Burst(512) != (long)Workers * 512 * 513 / 2)
            throw new InvalidOperationException("Warm-up failed.");
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);

        GCLatencyMode previous = GCSettings.LatencyMode;
        bool region = latency == nameof(GCLatencyMode.NoGCRegion);
        if (region)
        {
            if (blocks != 512 || !GC.TryStartNoGCRegion(64L * 1024 * 1024, disallowFullBlockingGC: true))
                throw new InvalidOperationException("The 64 MiB no-GC region could not start.");
        }
        else
        {
            GCSettings.LatencyMode = Enum.Parse<GCLatencyMode>(latency);
        }

        try
        {
            string actualLatency = GCSettings.LatencyMode.ToString();
            if (actualLatency != latency)
                throw new InvalidOperationException($"Expected {latency}, got {actualLatency}.");
            int[] collections = [GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2)];
            long allocated = GC.GetTotalAllocatedBytes(precise: true);
            TimeSpan paused = GC.GetTotalPauseDuration();
            long start = Stopwatch.GetTimestamp();
            long observed = Burst(blocks);
            TimeSpan elapsed = Stopwatch.GetElapsedTime(start);
            TimeSpan pause = GC.GetTotalPauseDuration() - paused;
            allocated = GC.GetTotalAllocatedBytes(precise: true) - allocated;
            for (int i = 0; i < collections.Length; i++)
                collections[i] = GC.CollectionCount(i) - collections[i];
            if (observed != expected || (region && (GCSettings.LatencyMode != GCLatencyMode.NoGCRegion || collections[0] != 0)))
                throw new InvalidOperationException("The workload or no-GC region did not verify.");
            if (region)
                GC.EndNoGCRegion();

            Console.WriteLine(JsonSerializer.Serialize(new
            {
                Runtime = RuntimeInformation.FrameworkDescription,
                RuntimeBuild = FileVersionInfo.GetVersionInfo(typeof(object).Assembly.Location).FileVersion,
                Architecture = RuntimeInformation.ProcessArchitecture.ToString(),
                Processors = Environment.ProcessorCount,
                Server = GCSettings.IsServerGC,
                ConcurrentRequested = Environment.GetEnvironmentVariable("DOTNET_gcConcurrent"),
                Latency = actualLatency,
                Blocks = Workers * blocks,
                Checksum = observed,
                WallMs = elapsed.TotalMilliseconds,
                PauseMs = pause.TotalMilliseconds,
                Allocated = allocated,
                Collections = collections,
                Configuration = GC.GetConfigurationVariables()
            }));
        }
        finally
        {
            if (region && GCSettings.LatencyMode == GCLatencyMode.NoGCRegion)
                GC.EndNoGCRegion();
            if (!region)
                GCSettings.LatencyMode = previous;
        }
    }

    private static long Burst(int blocks)
    {
        var partial = new long[Workers];
        Parallel.For(0, Workers, new ParallelOptions { MaxDegreeOfParallelism = Workers }, worker =>
        {
            var ring = new byte[Slots][];
            long sum = 0;
            for (int i = 0; i < blocks; i++)
            {
                var payload = new byte[BlockBytes];
                payload[0] = (byte)i;
                payload[^1] = (byte)(i >> 8);
                ring[i % ring.Length] = payload;
                sum += payload[0] + (payload[^1] << 8) + 1;
            }
            partial[worker] = sum;
            GC.KeepAlive(ring);
        });
        return partial.Sum();
    }
}
