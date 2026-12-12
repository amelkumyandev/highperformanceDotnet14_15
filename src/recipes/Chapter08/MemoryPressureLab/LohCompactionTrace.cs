using System.Text.Json;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers.Clr;

internal static class LohCompactionTrace
{
    public static int Run(string path, string workerPath)
    {
        using JsonDocument worker = JsonDocument.Parse(File.ReadAllText(workerPath));
        JsonElement result = worker.RootElement;
        using var trace = new EventPipeEventSource(path);
        double begin = -1;
        double end = -1;
        var starts = new List<(int Index, int Depth, GCType Type, GCReason Reason, double Time)>();
        var ends = new Dictionary<int, double>();
        var suspends = new List<double>();
        var restarts = new List<double>();
        var stats = new List<(double Time, long Size, long Survived)>();
        var ranges = new List<(double Time, ulong Old, ulong New, ulong Length)>();
        trace.Dynamic.All += data =>
        {
            if (data.ProviderName != "Chapter08-Memory" || data.EventName != "Phase")
                return;
            if (data.PayloadValue(0) is "LohCollectBegin")
                begin = data.TimeStampRelativeMSec;
            if (data.PayloadValue(0) is "LohCollectEnd")
                end = data.TimeStampRelativeMSec;
        };
        trace.Clr.GCStart += d => starts.Add((d.Count, d.Depth, d.Type, d.Reason, d.TimeStampRelativeMSec));
        trace.Clr.GCStop += d => ends.Add(d.Count, d.TimeStampRelativeMSec);
        trace.Clr.GCSuspendEEStart += d => suspends.Add(d.TimeStampRelativeMSec);
        trace.Clr.GCRestartEEStop += d => restarts.Add(d.TimeStampRelativeMSec);
        trace.Clr.GCHeapStats += d => stats.Add((d.TimeStampRelativeMSec, d.GenerationSize3, d.TotalPromotedSize3));
        trace.Clr.GCBulkMovedObjectRanges += d =>
        {
            for (int i = 0; i < d.Count; i++)
            {
                var range = d.Values(i);
                ranges.Add((d.TimeStampRelativeMSec, range.OldRangeBase, range.NewRangeBase, (ulong)range.RangeLength));
            }
        };
        trace.Process();

        if (trace.EventsLost != 0 || begin < 0 || end <= begin)
            throw new InvalidDataException("Missing collection markers or lost events.");
        bool Inside(double time) => begin <= time && time <= end;
        var gc = starts.Single(d => Inside(d.Time));
        double stop = ends[gc.Index];
        double suspend = suspends.Single(Inside);
        double restart = restarts.Single(Inside);
        var heap = stats.Single(d => Inside(d.Time));
        if (gc.Depth != 2 || gc.Type != GCType.NonConcurrentGC || gc.Reason != GCReason.Induced ||
            gc.Index != result.GetProperty("GcIndex").GetInt64() ||
            !(suspend <= gc.Time && gc.Time <= stop && stop <= restart) ||
            heap.Size != result.GetProperty("LohAfterBytes").GetInt64())
            throw new InvalidDataException("The blocking Gen 2 collection or LOH size did not match the worker.");

        var movement = ranges.Where(r => Inside(r.Time) && r.Old != r.New).ToArray();
        var before = result.GetProperty("Before").EnumerateArray().Select(a => a.GetUInt64()).ToArray();
        var after = result.GetProperty("After").EnumerateArray().Select(a => a.GetUInt64()).ToArray();
        int matches = 0;
        if (before.Length != after.Length || before.Length != result.GetProperty("Survivors").GetInt32())
            throw new InvalidDataException("The address counts differ.");
        for (int i = 0; i < before.Length; i++)
        {
            ulong old = before[i];
            ulong next = after[i];
            if (old != next && movement.Any(r => old >= r.Old && old - r.Old < r.Length && r.New + (old - r.Old) == next))
                matches++;
        }
        if (matches != result.GetProperty("Moved").GetInt32() || matches != before.Zip(after).Count(a => a.First != a.Second))
            throw new InvalidDataException("The runtime movement ranges do not verify the LOH addresses.");

        Console.WriteLine($"Trace: {Path.GetFileName(path)}   LOH policy: {result.GetProperty("Policy").GetString()}");
        Console.WriteLine("Event time in ms from LohCollectBegin");
        var timeline = new (double Time, string Label)[]
        {
            (suspend, "GCSuspendEEStart"),
            (gc.Time, $"GCStart #{gc.Index}  Depth={gc.Depth}  Type={gc.Type}  Reason={gc.Reason}"),
            (stop, $"GCStop #{gc.Index}"),
            (heap.Time, $"GCHeapStats  LOH size={heap.Size} bytes  LOH survivors={heap.Survived} bytes"),
            (restart, "GCRestartEEStop"),
            (end, "LohCollectEnd")
        };
        foreach (var item in timeline.OrderBy(t => t.Time))
            Console.WriteLine(FormattableString.Invariant($"{item.Time - begin,9:F3}  {item.Label}"));
        Console.WriteLine($"Changed payload addresses matched to GC movement ranges: {matches}/{before.Length}");
        Console.WriteLine($"Worker LOH fragmentation after collection: {result.GetProperty("LohFragmentedAfterBytes").GetInt64()} bytes");
        Console.WriteLine($"Events lost: {trace.EventsLost}");
        Console.WriteLine(FormattableString.Invariant($"Result: gc={stop - gc.Time:F6}; pause={restart - suspend:F6}; moved={matches}"));
        return 0;
    }
}
