using Microsoft.Diagnostics.Tracing;
using System.Text.RegularExpressions;

sealed record NativeBody(string Name, long Loaded, ulong Start, int Size);

static class Hardware
{
    public static void Report(string folder, string etl, Func<string, char, Capture> read)
    {
        var cases = File.ReadAllLines(Path.Combine(folder, "cases.csv")).Skip(1).ToArray();
        if (cases.Length != 18) throw new InvalidDataException("Expected 18 profiled processes.");
        int cpu = int.Parse(cases[0].Split(',')[6]);
        var runs = new Capture[cases.Length];
        for (int i = 0; i < runs.Length; i++)
        {
            if (cases[i] != $"{i+1},{i/3+1},P,1,1,1,{cpu}")
                throw new InvalidDataException("Wrong setting or CPU.");
            runs[i] = read(Path.Combine(folder, $"cycles-{i+1}"), 'P');
        }
        Scheduling.Report(runs, etl);
        if (runs.Any(r => r.Cpu != cpu)) throw new InvalidDataException("Unexpected CPU.");

        using var source = new ETWTraceEventSource(etl);
        int process = 0, window = 0;
        var counts = new Dictionary<(int Run, int Window, int Id, string Body), long>();
        var offsets = new Dictionary<(int Run, int Window, int Id, ulong Offset), int>();
        var sources = new Dictionary<int, long>();
        source.Kernel.PerfInfoPMCSample += e =>
        {
#pragma warning disable CS0618 // Use the same Windows counter as Stopwatch and the ETW switch records.
            long t = e.TimeStampQPC;
#pragma warning restore CS0618
            while (process < runs.Length && t >= runs[process].Stop) { process++; window = 0; }
            if (process == runs.Length) return;
            var run = runs[process];
            if (t < run.Start || run.Tid != e.ThreadID || cpu != e.ProcessorNumber) return;
            while (t >= run.Windows[window].Stop) window++;
            if (t < run.Windows[window].Start) return;

            ulong ip = e.InstructionPointer;
            var body = run.Regions.FirstOrDefault(b => b.Loaded <= t && ip >= b.Start && ip - b.Start < (ulong)b.Size);
            int id = e.ProfileSource;
            if (body?.Name == "Consume")
            {
                var site = (process, window, id, ip - body.Start);
                offsets[site] = offsets.GetValueOrDefault(site) + 1;
            }
            sources[id] = sources.GetValueOrDefault(id) + 1;
            var key = (process, window, id, body?.Name ?? "Other");
            counts[key] = counts.GetValueOrDefault(key) + 1;
        };
        source.Process();
        Console.WriteLine($"PMC lost={source.EventsLost}");
        foreach (var (id, count) in sources.OrderBy(k => k.Key))
            Console.WriteLine($"Source {id} samples={count}");
        if (source.EventsLost != 0 || sources.Count == 0)
            throw new InvalidDataException("Missing or incomplete hardware samples.");
        string[] active = File.ReadAllLines(Path.Combine(folder, "active.txt"));
        foreach (var name in new[] { "InstructionRetired", "UnhaltedCoreCycles", "BranchMispredictsRetired", "LLCMisses" })
        {
            int interval = name is "InstructionRetired" or "UnhaltedCoreCycles" ? 1000003 : 4099;
            var match = active.Select(s => Regex.Match(s, $@"^\s*(\d+)\s+{name}\s+{interval}\s+"))
                .SingleOrDefault(m => m.Success);
            if (match == null || !sources.ContainsKey(int.Parse(match.Groups[1].Value)))
                throw new InvalidDataException($"No verified samples for {name}. Check the active profile and CPU.");
            int id = int.Parse(match.Groups[1].Value);
            Console.WriteLine($"{name} source={id} interval={interval}");
            if (name == "BranchMispredictsRetired")
            {
                foreach (var (key, count) in offsets.Where(p => p.Key.Id == id).OrderBy(p => p.Key))
                {
                    var w = runs[key.Run].Windows[key.Window];
                    Console.WriteLine($"BranchIP {key.Run+1} {w.Block} {w.Arm} +0x{key.Offset:X} {count}");
                }
            }
            for (int i = 0; i < runs.Length; i++)
            {
                var totals = runs[i].Windows.Select((w, j) => (w.Block, w.Arm, Count:
                    new[] { "Consume", "Full", "Limit", "Other" }.Sum(b => counts.GetValueOrDefault((i, j, id, b)))))
                    .ToDictionary(t => (t.Block, t.Arm), t => t.Count);
                foreach (int first in new[] { 1, 13 })
                {
                    var pairs = Enumerable.Range(first, 12).Select(block =>
                        totals[(block, "B")] - totals[(block, "A")]).Order().ToArray();
                    Console.WriteLine($"Run {i+1} blocks {first}-{first+11} {name} median B-A samples/batch={(pairs[5]+pairs[6])/2.0:F1}");
                }
            }
        }
        Console.WriteLine("Run,Block,Arm,Source,Consume,Full,Limit,Other,Total");
        for (int i = 0; i < runs.Length; i++)
        for (int j = 0; j < runs[i].Windows.Length; j++)
        foreach (int id in sources.Keys.Order())
        {
            var w = runs[i].Windows[j];
            long N(string name) => counts.GetValueOrDefault((i, j, id, name));
            long c = N("Consume"), a = N("Full"), b = N("Limit"), other = N("Other");
            Console.WriteLine($"{i+1},{w.Block},{w.Arm},{id},{c},{a},{b},{other},{c+a+b+other}");
        }
    }
}
