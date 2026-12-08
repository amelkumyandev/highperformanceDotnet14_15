using Microsoft.Diagnostics.Tracing;

internal static class PauseReader
{
    public static int Run(string path)
    {
        using var trace = new EventPipeEventSource(path);
        var phases = new List<Phase>();
        Phase? active = null;
        double? suspendedAt = null;

        trace.Dynamic.All += data =>
        {
            if (data.ProviderName != "Chapter08-Memory" || data.EventName != "Phase")
                return;
            string name = (string)data.PayloadValue(0);
            if (name.StartsWith("Begin", StringComparison.Ordinal))
            {
                active = new Phase(name[5..], data.TimeStampRelativeMSec);
                suspendedAt = null;
            }
            else if (active is not null && name == "End" + active.Name)
            {
                active.EndMs = data.TimeStampRelativeMSec;
                phases.Add(active);
                active = null;
                suspendedAt = null;
            }
        };
        trace.Clr.GCStart += _ =>
        {
            if (active is not null)
                active.Collections++;
        };
        trace.Clr.GCSuspendEEStart += data =>
        {
            if (active is not null)
                suspendedAt = data.TimeStampRelativeMSec;
        };
        trace.Clr.GCRestartEEStop += data =>
        {
            if (active is not null && suspendedAt is double start)
            {
                active.Suspensions.Add(data.TimeStampRelativeMSec - start);
                suspendedAt = null;
            }
        };
        trace.Process();

        Console.WriteLine("Complete suspension windows from GCSuspendEEStart to GCRestartEEStop.");
        foreach (Phase phase in phases)
        {
            double[] sorted = phase.Suspensions.Order().ToArray();
            Console.WriteLine(FormattableString.Invariant(
                $"{phase.Name}: {phase.EndMs - phase.StartMs:F3} ms; {phase.Collections} GC starts; {sorted.Length} paired windows"));
            if (sorted.Length > 0)
            {
                double p50 = NearestRank(sorted, 0.50);
                double p95 = NearestRank(sorted, 0.95);
                Console.WriteLine(FormattableString.Invariant($"  Window ms (nearest rank): p50 {p50:F3}, p95 {p95:F3}, max {sorted[^1]:F3}"));
            }
        }
        return phases.Count > 0 ? 0 : 1;
    }

    private static double NearestRank(double[] sorted, double fraction) =>
        sorted[(int)Math.Ceiling(sorted.Length * fraction) - 1];

    private sealed record Phase(string Name, double StartMs)
    {
        public int Collections { get; set; }
        public double EndMs { get; set; }
        public List<double> Suspensions { get; } = [];
    }
}
