using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

switch (args)
{
    case ["--mode-probe", var mode, var blocks] when int.TryParse(blocks, out int count):
        GcModeProbe.Run(mode, count);
        return 0;
    case ["--ceiling"]:
        Ceiling.Run();
        return 0;
    case ["--stores", "old"]:
        Stores.Run(youngSource: false);
        return 0;
    case ["--stores", "young"]:
        Stores.Run(youngSource: true);
        return 0;
    case ["--read-trace", var path] when File.Exists(path):
        return PauseReader.Run(path);
    case ["--read-trace", var path, "--timeline"] when File.Exists(path):
        return PauseReader.Run(path, timeline: true);
    case ["--server-gen2", var background] when background is "on" or "off":
        ServerGen2.Run(background == "on");
        return 0;
    case ["--read-server-gen2", var path, var background] when (background is "on" or "off") && File.Exists(path):
        return ServerGen2Trace.Run(path, background == "on");
    case ["--loh", var policy] when policy is "default" or "compact-once":
        LohCompaction.Run(policy == "compact-once");
        return 0;
    case ["--read-loh", var path, var worker] when File.Exists(path) && File.Exists(worker):
        return LohCompactionTrace.Run(path, worker);
    default:
        Console.Error.WriteLine("Usage: MemoryPressureLab --mode-probe <mode> <blocks> | --ceiling | --stores old|young | --read-trace <file> [--timeline] | --server-gen2 on|off | --read-server-gen2 <file> on|off");
        Console.Error.WriteLine("       MemoryPressureLab --loh default|compact-once | --read-loh <trace> <worker.json>");
        return 2;
}

internal static class Ceiling
{
    private const int Size = 256 * 1_024;
    private const int Operations = 1_024;

    public static void Run()
    {
        var settings = GC.GetConfigurationVariables();
        Console.WriteLine($"Effective GC settings: cap={settings["GCHeapHardLimit"]}; " +
            $"server={settings["ServerGC"]}; concurrent={settings["ConcurrentGC"]}");
        var live = new byte[96][];
        var countsBefore = CollectionCounts();
        using Process process = Process.GetCurrentProcess();
        TimeSpan cpuBefore = process.TotalProcessorTime;
        int completed = 0;
        long checksum = 0;

        LabEvents.Log.Phase("BeginBurst");
        long start = Stopwatch.GetTimestamp();
        try
        {
            for (; completed < Operations; completed++)
            {
                var block = new byte[Size];
                block.AsSpan().Fill((byte)completed);
                checksum += block[0] + block[^1];
                live[completed % live.Length] = block;
            }
        }
        catch (OutOfMemoryException)
        {
            // The partial result is printed with its completed count.
        }

        TimeSpan wall = Stopwatch.GetElapsedTime(start);
        LabEvents.Log.Phase("EndBurst");
        TimeSpan cpu = process.TotalProcessorTime - cpuBefore;
        var countsAfter = CollectionCounts();
        if (completed == Operations && checksum != 261_120)
            throw new InvalidOperationException("The burst checksum differed.");

        process.Refresh();
        long burstWorkingSet = process.WorkingSet64;
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        GCMemoryInfo snapshot = GC.GetGCMemoryInfo(GCKind.FullBlocking);
        Console.WriteLine($"Runtime {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}; " +
            $"{System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}; ServerGC {System.Runtime.GCSettings.IsServerGC}");
        Console.WriteLine($"Available GC bytes: {snapshot.TotalAvailableMemoryBytes}");
        Console.WriteLine($"Completed: {completed}/{Operations}; allocation failures: {(completed == Operations ? 0 : 1)}; checksum: {checksum}");
        Console.WriteLine(FormattableString.Invariant($"Burst wall ms: {wall.TotalMilliseconds:F3}; CPU ms: {cpu.TotalMilliseconds:F3}"));
        Console.WriteLine($"Burst collections Gen0/Gen1/Gen2: {countsAfter.Gen0 - countsBefore.Gen0}/{countsAfter.Gen1 - countsBefore.Gen1}/{countsAfter.Gen2 - countsBefore.Gen2}");
        Console.WriteLine($"End-of-burst working set bytes: {burstWorkingSet}");
        Console.WriteLine($"Post-collection live estimate bytes: {snapshot.HeapSizeBytes - snapshot.FragmentedBytes}; fragmented bytes: {snapshot.FragmentedBytes}; committed bytes: {snapshot.TotalCommittedBytes}");
        GC.KeepAlive(live);
    }

    private static (int Gen0, int Gen1, int Gen2) CollectionCounts() =>
        (GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));
}

internal static class Stores
{
    private const int Slots = 8_192;
    private const int Passes = 512;

    public static void Run(bool youngSource)
    {
        var target = new object?[Slots];
        var first = new object();
        var last = new object();
        Write(target, first, last, 1);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);

        if (youngSource)
        {
            first = new object();
            last = new object();
        }

        int targetGen = GC.GetGeneration(target);
        int sourceGen = GC.GetGeneration(last);
        if ((youngSource && sourceGen >= targetGen) || (!youngSource && sourceGen != targetGen))
            throw new InvalidOperationException("The reference ages do not match the requested case.");

        LabEvents.Log.Phase("BeginStores");
        int gcBefore = GC.CollectionCount(0);
        long before = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        Write(target, first, last, Passes);
        TimeSpan stores = Stopwatch.GetElapsedTime(start);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        int collections = GC.CollectionCount(0) - gcBefore;
        LabEvents.Log.Phase("EndStores");
        if (target.Any(value => !ReferenceEquals(value, last)))
            throw new InvalidOperationException("One or more reference stores failed verification.");

        LabEvents.Log.Phase("BeginCollection");
        start = Stopwatch.GetTimestamp();
        GC.Collect(0, GCCollectionMode.Forced, blocking: true);
        TimeSpan collect = Stopwatch.GetElapsedTime(start);
        LabEvents.Log.Phase("EndCollection");

        Console.WriteLine($"Target generation: {targetGen}; source generation: {sourceGen}; stores: {Slots * Passes}");
        Console.WriteLine(FormattableString.Invariant($"Store ms: {stores.TotalMilliseconds:F3}; allocated bytes: {allocated}; collections during stores: {collections}"));
        Console.WriteLine(FormattableString.Invariant($"Separate Gen0 collection wall ms: {collect.TotalMilliseconds:F3}"));
        GC.KeepAlive(target);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Write(object?[] slots, object first, object last, int passes)
    {
        for (int pass = 0; pass < passes; pass++)
        {
            object value = (pass & 1) == 0 ? first : last;
            for (int i = 0; i < slots.Length; i++)
                slots[i] = value;
        }
    }
}

[EventSource(Name = "Chapter08-Memory")]
internal sealed class LabEvents : EventSource
{
    public static readonly LabEvents Log = new();

    [Event(1, Level = EventLevel.Informational)]
    public void Phase(string name) => WriteEvent(1, name);
}
