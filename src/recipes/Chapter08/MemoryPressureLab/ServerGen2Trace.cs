using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers.Clr;

internal static class ServerGen2Trace
{
    public static int Run(string path, bool background)
    {
        using var trace = new EventPipeEventSource(path);
        var phases = new Dictionary<string, double>(StringComparer.Ordinal);
        var starts = new List<(int Index, int Depth, GCType Type, GCReason Reason, double Time)>();
        var stops = new Dictionary<int, double>();
        var suspends = new List<double>();
        var restarts = new List<double>();
        var heaps = new List<(int Count, double Time)>();

        trace.Dynamic.All += data =>
        {
            if (data.ProviderName == "Chapter08-Memory" && data.EventName == "Phase" &&
                data.PayloadValue(0) is string name && name.StartsWith("ServerGen2", StringComparison.Ordinal))
                phases.Add(name, data.TimeStampRelativeMSec);
        };
        trace.Clr.GCStart += data => starts.Add((data.Count, data.Depth, data.Type, data.Reason, data.TimeStampRelativeMSec));
        trace.Clr.GCStop += data => stops.Add(data.Count, data.TimeStampRelativeMSec);
        trace.Clr.GCSuspendEEStart += data => suspends.Add(data.TimeStampRelativeMSec);
        trace.Clr.GCRestartEEStop += data => restarts.Add(data.TimeStampRelativeMSec);
        trace.Clr.GCGlobalHeapHistory += data => heaps.Add((data.NumHeaps, data.TimeStampRelativeMSec));
        trace.Process();

        double begin = phases["ServerGen2Begin"];
        double workStart = phases["ServerGen2WorkStart"];
        double workEnd = phases["ServerGen2WorkEnd"];
        double end = phases["ServerGen2End"];
        var gc = starts.Single(start => start.Time >= begin && start.Time <= end);
        double stop = stops[gc.Index];
        GCType expected = background ? GCType.BackgroundGC : GCType.NonConcurrentGC;
        double overlap = Math.Max(0, Math.Min(stop, workEnd) - Math.Max(gc.Time, workStart));

        double[] windowStarts = suspends.Where(time => time >= begin && time <= stop).Order().ToArray();
        double[] windowEnds = restarts.Where(time => time >= begin && time <= end).Order().ToArray();
        int heapCount = heaps.Single(heap => heap.Time >= gc.Time && heap.Time <= end).Count;
        if (trace.EventsLost != 0 || gc.Depth != 2 || gc.Type != expected || heapCount != 4 ||
            !(begin <= workStart && workStart <= workEnd && workEnd <= end && gc.Time <= stop && stop <= end) ||
            (background && overlap <= 0) ||
            (!background && stop > workStart) ||
            windowStarts.Length == 0 || windowStarts.Length != windowEnds.Length)
            throw new InvalidDataException("The trace does not prove the requested Gen 2 collection and work ordering.");

        var windows = new double[windowStarts.Length];
        for (int i = 0; i < windows.Length; i++)
        {
            if (windowEnds[i] <= windowStarts[i] || (i + 1 < windows.Length && windowEnds[i] > windowStarts[i + 1]))
                throw new InvalidDataException("The suspension windows could not be paired.");
            windows[i] = windowEnds[i] - windowStarts[i];
        }

        Console.WriteLine($"Trace: {Path.GetFileName(path)}");
        Console.WriteLine("Event order (milliseconds from benchmark begin)");
        var timeline = new List<(double Time, string Label)>
        {
            (gc.Time, $"GCStart #{gc.Index} | Depth={gc.Depth} | Type={gc.Type} | Reason={gc.Reason}"),
            (stop, $"GCStop #{gc.Index}"),
            (workStart, "Work start (GC.Collect returned)"),
            (workEnd, "Work end"),
            (end, "Benchmark end")
        };
        for (int i = 0; i < windows.Length; i++)
        {
            timeline.Add((windowStarts[i], "GCSuspendEEStart"));
            timeline.Add((windowEnds[i], "GCRestartEEStop"));
        }
        foreach (var entry in timeline.OrderBy(entry => entry.Time))
            Console.WriteLine(FormattableString.Invariant($"{entry.Time - begin,9:F3}  {entry.Label}"));
        Console.WriteLine($"Server heaps: {heapCount}; trace events lost: {trace.EventsLost}");
        Console.WriteLine(FormattableString.Invariant(
            $"Result: wall={end - begin:F6}; gc={stop - gc.Time:F6}; overlap={overlap:F6}; pause={windows.Sum():F6}; windows={windows.Length}"));
        return 0;
    }
}
