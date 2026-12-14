using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Runtime.InteropServices;

[EventSource(Name = "Chapter10-Reversal")]
internal sealed class ReversalEvents : EventSource
{
    internal static readonly ReversalEvents Log = new();
    [Event(1)] public void Begin(int block, string arm) => WriteEvent(1, block, arm);
    [Event(2)] public void End(int block, string arm) => WriteEvent(2, block, arm);
}

internal static class PrefixReversal
{
    private const int Count = 8192;

    internal static void Run(string mode)
    {
        var test = new PrefixCostBenchmarks();
        test.Setup();
        Func<long> a = test.BufferAll, b = test.BufferPrefix;
        Func<long> c = () => PrefixBenchmarks.Consume(test.BuildAll());
        _ = ReversalEvents.Log;
        bool warmPrefixFirst = mode == "BA";
        if (mode is "Array" or "Take")
        {
            Func<long> prime = mode == "Array" ? test.ReadArray : test.ReadTake;
            for (int i = 0; i < 24; i++) Measure(prime);
        }
        for (int i = 0; i < 4; i++)
        {
            Measure(warmPrefixFirst ? b : a);
            Measure(warmPrefixFirst ? a : b);
        }

        _ = Cycles();
        Console.WriteLine("Block,Arm,Thread,Start,Stop,Frequency,Bytes,Sum,Cycles,Gen0");
        for (int pair = 1; pair <= 12; pair++)
        {
            bool ab = pair % 2 == 1;
            Record(pair, ab ? "A" : "B", ab ? a : b);
            Record(pair, ab ? "B" : "A", ab ? b : a);
        }

        for (int i = 0; i < 4; i++) Measure(c);
        string[] orders = ["ABC", "BCA", "CAB", "CBA", "BAC", "ACB"];
        for (int i = 0; i < 12; i++)
            foreach (char arm in orders[i % orders.Length])
                Record(i + 13, arm.ToString(), arm == 'A' ? a : arm == 'B' ? b : c);
    }

    private static void Record(int block, string arm, Func<long> operation)
    {
        ReversalEvents.Log.Begin(block, arm);
        int gen0 = GC.CollectionCount(0);
        long before = GC.GetAllocatedBytesForCurrentThread();
        ulong initial = Cycles();
        var (start, stop, sum) = Measure(operation);
        ulong cycles = Cycles() - initial;
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        gen0 = GC.CollectionCount(0) - gen0;
        ReversalEvents.Log.End(block, arm);
        long frequency = Stopwatch.Frequency;
        int thread = Environment.CurrentManagedThreadId;
        Console.WriteLine($"{block},{arm},{thread},{start},{stop},{frequency},{bytes},{sum},{cycles},{gen0}");
    }

    [DllImport("kernel32.dll")]
    private static extern nint GetCurrentThread();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool QueryThreadCycleTime(nint thread, out ulong cycles);

    private static ulong Cycles()
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("This diagnostic uses Windows thread counters.");
        if (!QueryThreadCycleTime(GetCurrentThread(), out ulong value))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        return value;
    }

    private static (long Start, long Stop, long Sum) Measure(Func<long> operation)
    {
        long sum = 0;
        long start = Stopwatch.GetTimestamp();
        for (int i = 0; i < Count; i++)
            sum += operation();
        long stop = Stopwatch.GetTimestamp();
        if (sum != Count * 6296576L)
            throw new InvalidOperationException("Wrong sum.");
        return (start, stop, sum);
    }
}
