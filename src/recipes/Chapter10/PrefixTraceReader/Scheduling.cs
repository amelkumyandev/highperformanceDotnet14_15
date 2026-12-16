using Microsoft.Diagnostics.Tracing;

sealed record Capture(int Pid, int Tid, Window[] Windows)
{
    public required List<NativeBody> Regions { get; init; }
    public long? Enter, Leave;
    public bool Created;
    public int Cpu = -1;
    public readonly List<(long Start, long Stop)> Gaps = new();
    public readonly List<long> Ready = new();
    public long Start => Windows[0].Start;
    public long Stop => Windows[^1].Stop;
    public long OffTicks(Window w) =>
        Gaps.Sum(g => Math.Max(0, Math.Min(g.Stop, w.Stop) - Math.Max(g.Start, w.Start)));
}

static class Scheduling
{
    public static void Report(Capture[] runs, string etl)
    {
        if (runs.Zip(runs.Skip(1)).Any(p => p.First.Stop >= p.Second.Start))
            throw new InvalidDataException("Campaign out of order.");

        using var source = new ETWTraceEventSource(etl);
        int index = 0;
#pragma warning disable CS0618 // Absolute QPC ticks for the same Windows boot.
        source.Kernel.ThreadStart += e =>
        {
            if (index >= runs.Length) return;
            var r = runs[index];
            if (e.ThreadID == r.Tid && e.ProcessID == r.Pid && e.TimeStampQPC < r.Start)
                r.Created = true;
        };
        source.Kernel.DispatcherReadyThread += e =>
        {
            if (index < runs.Length && e.AwakenedThreadID == runs[index].Tid)
                runs[index].Ready.Add(e.TimeStampQPC);
        };
        source.Kernel.ThreadCSwitch += e =>
        {
            if (index >= runs.Length) return;
            var r = runs[index];
            if (r.Tid != e.NewThreadID && r.Tid != e.OldThreadID) return;
            long t = e.TimeStampQPC;
            if (t < r.Start)
            {
                // Track the last transition before the first clock read.
                r.Enter = e.NewThreadID == r.Tid ? t : null;
                r.Cpu = e.ProcessorNumber;
                return;
            }
            if (!r.Created || r.Enter == null || r.Cpu != e.ProcessorNumber)
                throw new InvalidDataException($"Missing switch-in or migration for thread {r.Tid}.");
            if (e.OldThreadID == r.Tid)
            {
                if (r.Leave != null) throw new InvalidDataException("Missing switch-in.");
                if (t >= r.Stop) { index++; return; }
                r.Leave = t;
            }
            else
            {
                if (r.Leave is not long start || t > r.Stop || t < start)
                    throw new InvalidDataException("Unmatched switch or invalid clock bounds.");
                r.Gaps.Add((start, t));
                r.Leave = null;
            }
        };
#pragma warning restore CS0618
        source.Process();
        if (source.EventsLost != 0 || index != runs.Length)
            throw new InvalidDataException($"ETW lost {source.EventsLost} events or incomplete coverage ({index} runs).");

        Console.WriteLine($"ETW runs={index} lost={source.EventsLost}");
        var output = new List<string>();
        for (int i = 0; i < runs.Length; i++)
        {
            var r = runs[i];
            var times = new Dictionary<(int, string), (double Wall, double Off)>();
            foreach (var w in r.Windows)
            {
                var gaps = r.Gaps.Where(g => g.Start < w.Stop && g.Stop > w.Start).ToArray();
                long off = r.OffTicks(w);
                int ready = r.Ready.Count(t => w.Start <= t && t < w.Stop);
                times.Add((w.Block, w.Arm), (w.Ns, off * 1e9 / w.Frequency / 8192));
                output.Add($"{i+1},{r.Pid},{r.Tid},{r.Cpu},{w.Block},{w.Arm},{w.Stop-w.Start},{off},{gaps.Length},{ready},{w.Frequency}");
            }
            foreach (int first in new[] { 1, 13 })
            {
                var pairs = Enumerable.Range(first, 12).Select(block =>
                {
                    var a = times[(block, "A")];
                    var b = times[(block, "B")];
                    double wall = b.Wall - a.Wall;
                    double off = b.Off - a.Off;
                    return (wall, off, scheduled: wall - off);
                }).ToArray();
                Console.WriteLine($"Run {i+1} blocks {first}-{first+11} B-A ns/sum " +
                    $"elapsed={Median(pairs.Select(p => p.wall)):F2} off={Median(pairs.Select(p => p.off)):F2} " +
                    $"scheduled={Median(pairs.Select(p => p.scheduled)):F2} " +
                    $"B wins elapsed={pairs.Count(p => p.wall < 0)} scheduled={pairs.Count(p => p.scheduled < 0)}");
            }
        }
        Console.WriteLine("Run,PID,TID,CPU,Block,Arm,ElapsedTicks,OffTicks,Switches,ReadyEvents,Hz");
        foreach (var line in output) Console.WriteLine(line);
    }

    private static double Median(IEnumerable<double> values)
    {
        var sorted = values.Order().ToArray();
        return (sorted[5] + sorted[6]) / 2;
    }
}
