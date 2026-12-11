using Microsoft.Diagnostics.Tracing;

internal static class PauseReader
{
    public static int Run(string path, bool timeline = false)
    {
        using var trace = new EventPipeEventSource(path);
        var phases = new List<Phase>();
        Phase? active = null;
        double? suspendedAt = null;
        int? workerId = null;
        bool invalid = false;

        trace.Dynamic.All += data =>
        {
            if (data.ProviderName != "Chapter08-Memory" || data.EventName != "Phase")
                return;
            string name = (string)data.PayloadValue(0);
            if (name.StartsWith("Begin", StringComparison.Ordinal))
            {
                workerId ??= data.ProcessID;
                invalid |= active is not null || data.ProcessID != workerId;
                active = new Phase(name[5..], data.TimeStampRelativeMSec);
                suspendedAt = null;
            }
            else if (active is not null && name == "End" + active.Name)
            {
                invalid |= suspendedAt.HasValue || data.ProcessID != workerId;
                active.EndMs = data.TimeStampRelativeMSec;
                phases.Add(active);
                active = null;
                suspendedAt = null;
            }
            else if (name.StartsWith("End", StringComparison.Ordinal))
                invalid = true;
        };
        trace.Clr.GCStart += data =>
        {
            if (active is not null && data.ProcessID == workerId)
                active.Collections++;
        };
        trace.Clr.GCSuspendEEStart += data =>
        {
            if (active is not null && data.ProcessID == workerId)
            {
                invalid |= suspendedAt.HasValue;
                suspendedAt = data.TimeStampRelativeMSec;
            }
        };
        trace.Clr.GCRestartEEStop += data =>
        {
            if (active is null || data.ProcessID != workerId)
                return;
            if (suspendedAt is double start && data.TimeStampRelativeMSec >= start)
            {
                active.Suspensions.Add((start - active.StartMs, data.TimeStampRelativeMSec - active.StartMs));
                suspendedAt = null;
            }
            else
                invalid = true;
        };
        trace.Process();

        if (invalid || active is not null || phases.Count == 0 || trace.EventsLost != 0)
        {
            Console.Error.WriteLine($"Incomplete or mismatched phase or suspension events. Reported loss: {trace.EventsLost}.");
            return 1;
        }

        if (timeline)
        {
            Console.WriteLine("phase,start_ms,end_ms,duration_ms");
            foreach (Phase phase in phases)
                foreach (var window in phase.Suspensions)
                    Console.WriteLine(FormattableString.Invariant(
                        $"{phase.Name},{window.Start:F6},{window.End:F6},{window.End - window.Start:F6}"));
            return 0;
        }

        Console.WriteLine("Complete suspension windows from GCSuspendEEStart to GCRestartEEStop.");
        foreach (Phase phase in phases)
        {
            double[] sorted = phase.Suspensions.Select(window => window.End - window.Start).Order().ToArray();
            Console.WriteLine(FormattableString.Invariant(
                $"{phase.Name}: {phase.EndMs - phase.StartMs:F3} ms; {phase.Collections} GC starts; {sorted.Length} paired windows"));
            if (sorted.Length > 0)
            {
                double p50 = NearestRank(sorted, 0.50);
                double p95 = NearestRank(sorted, 0.95);
                Console.WriteLine(FormattableString.Invariant($"  Window ms (nearest rank): p50 {p50:F3}, p95 {p95:F3}, max {sorted[^1]:F3}"));
            }
        }
        return 0;
    }

    private static double NearestRank(double[] sorted, double fraction) =>
        sorted[(int)Math.Ceiling(sorted.Length * fraction) - 1];

    private sealed record Phase(string Name, double StartMs)
    {
        public int Collections { get; set; }
        public double EndMs { get; set; }
        public List<(double Start, double End)> Suspensions { get; } = [];
    }
}
