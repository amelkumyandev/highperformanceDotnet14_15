using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Diagnostics.Tracing;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args is ["--callers", var path])
{
    Read(path, 'P', true);
    return;
}
if (args is ["--counters", var directory, var recording])
{
    Hardware.Report(directory, recording, (stem, key) => Read(stem, key));
    return;
}
if (args is ["--tiering", _, ..] && args.Length <= 3)
{
    Tiering.Report(args[1], args.Length == 3 ? args[2] : null, (stem, key) => Read(stem, key));
    return;
}
if (args is ["--schedule", var folder, var etl])
{
    var runs = Enumerable.Range(1, 12).Select(i => Read(Path.Combine(folder, $"cycles-{i}"))).ToArray();
    Scheduling.Report(runs, etl);
    return;
}
if (args.Length != 1)
    throw new ArgumentException("Supply a stem, --callers <P stem>, --schedule <folder> <etl>, --tiering <folder> [etl] or --counters <folder> <etl>.");
Read(args[0]);

static Capture Read(string stem, char setting = '-', bool callers = false)
{
    Console.WriteLine(Path.GetFileName(stem));
    var rows = File.ReadLines(stem + ".csv").Skip(1).Select(line => new Window(line)).ToArray();
    string[] orders = ["ABC", "BCA", "CAB", "CBA", "BAC", "ACB"];
    var expected = Enumerable.Range(1, 24).SelectMany(i =>
        (i <= 12 ? (i % 2 == 1 ? "AB" : "BA") : orders[(i - 13) % 6])
        .Select(arm => (i, arm.ToString())));
    if (!rows.Select(w => (w.Block, w.Arm)).SequenceEqual(expected)
        || rows.Zip(rows.Skip(1)).Any(p => p.First.Stop >= p.Second.Start)
        || rows.Select(w => w.Frequency).Distinct().Count() != 1)
        throw new InvalidDataException("Invalid windows, order or clock frequency.");

    int pos = 0, thread = 0, pid = 0;
    bool active = false;
    var loads = new List<(long Time, ulong Start, int Size, string Tier)>();
    var regions = new List<NativeBody>();
    var paths = new Dictionary<string, long>();
    using var trace = new EventPipeEventSource(stem + ".nettrace");
    trace.Clr.MethodLoadVerbose += e =>
    {
        if (e.OptimizationTier.ToString() == "OptimizedTier1")
        {
            if (callers && ((e.MethodNamespace == "PrefixBenchmarks" &&
                    e.MethodName is "BufferAll" or "BufferPrefix" or "Full" or "Prefix")
                || (e.MethodNamespace == "PrefixReversal" && e.MethodName == "Measure")
                || (e.MethodNamespace == "PrefixCostBenchmarks" && e.MethodName == "BuildAll")))
            {
                string method = $"{e.MethodNamespace}.{e.MethodName}";
                paths[method] = Counter(e);
                Console.WriteLine($"{method} Tier1 bytes={e.MethodSize} QPC={Counter(e)} before={Counter(e) <= rows[0].Start}");
            }
            string? name = e.MethodName switch
            {
                "Consume" when e.MethodNamespace == "PrefixBenchmarks" => "Consume",
                "ToArray" when e.MethodNamespace.Contains("IEnumerableSkipTakeIterator") => "Limit",
                "ToArray" when e.MethodNamespace.Contains("ArrayWhereSelectIterator") => "Full",
                _ => null
            };
            if (name != null) regions.Add(new(name, Counter(e), e.MethodStartAddress, e.MethodSize));
        }
        if (e.MethodName == "ToArray" && (e.MethodNamespace.Contains("IEnumerableSkipTakeIterator")
            || e.MethodNamespace.Contains("ArrayWhereSelectIterator")))
            Console.WriteLine($"{e.MethodNamespace} {e.OptimizationTier} bytes={e.MethodSize} QPC={Counter(e)} before={Counter(e) <= rows[0].Start}");
        if (e.MethodNamespace == "PrefixBenchmarks" && e.MethodName == "Consume")
            loads.Add((Counter(e), e.MethodStartAddress, e.MethodSize, e.OptimizationTier.ToString()));
    };
    trace.Dynamic.All += e =>
    {
        if (e.ProviderName != "Chapter10-Reversal") return;
        if (pos == 0 && !active) pid = e.ProcessID;
        if (pid != e.ProcessID || ((pos != 0 || active) && thread != e.ThreadID))
            throw new InvalidDataException("Markers changed process or native thread.");
        if (pos >= rows.Length || (int)e.ID != (active ? 2 : 1))
            throw new InvalidDataException("Unexpected marker.");
        var w = rows[pos];
        if ((int)e.PayloadValue(0) != w.Block || (string)e.PayloadValue(1) != w.Arm)
            throw new InvalidDataException("Wrong block or method.");
        if (!active)
        {
            thread = e.ThreadID;
            if (Counter(e) > w.Start || (pos > 0 && Counter(e) < rows[pos-1].Stop))
                throw new InvalidDataException("Start outside the expected clock interval.");
        }
        else
        {
            if (thread != e.ThreadID || Counter(e) < w.Stop ||
                (pos+1 < rows.Length && Counter(e) > rows[pos+1].Start))
                throw new InvalidDataException("End outside the expected clock interval.");
            pos++;
        }
        active = !active;
    };
    trace.Process();
    if (pos != 60 || active || trace.EventsLost != 0 || loads.Count == 0)
        throw new InvalidDataException("Incomplete trace or missing Consume load.");

    // Windows Stopwatch and the EventPipe provider share the QPC clock.
    // Comparing their absolute ticks also detects a CSV from another process.
    #pragma warning disable CS0618
    static long Counter(TraceEvent e) => e.TimeStampQPC;
    #pragma warning restore CS0618

    string asm = File.ReadAllText(stem + ".asm");
    string kind = setting == 'F' ? "(FullOpts)" : "(Tier1)";
    if (setting != '-') Tiering.Fingerprint(asm, kind);
    var bodies = asm.Split("; Assembly listing for method ")
        .Where(b => b.StartsWith("PrefixBenchmarks:Consume(") && b.Split('\n')[0].TrimEnd().EndsWith(kind))
        .ToArray();
    foreach (var load in loads)
        Console.WriteLine($"Consume {load.Tier} 0x{load.Start:X} bytes={load.Size} QPC={load.Time} before={load.Time <= rows[0].Start}");
    if (bodies.Length == 0)
        throw new InvalidDataException($"No {kind} consumer. Inspect the disassembly.");
    foreach (string body in bodies)
    {
        int bytes = int.Parse(Regex.Match(body, @"Total bytes of code (\d+)").Groups[1].Value);
        if (!loads.Any(m => m.Size == bytes))
            throw new InvalidDataException("No matching code size in the method loads.");
        if (setting != '-')
        {
            var last = loads.LastOrDefault(m => m.Time <= rows[0].Start);
            string expectedTier = setting == 'F' ? "Optimized" : "OptimizedTier1";
            bool stable = last.Size == bytes && last.Tier == expectedTier &&
                !loads.Any(m => m.Time > rows[0].Start && m.Time <= rows[^1].Stop);
            Console.WriteLine($"Setting {setting} Consume {kind} bytes={bytes} loadedBeforeAndUnchanged={stable}");
            if (!stable) throw new InvalidDataException("Separate transitions from steady measurements.");
        }
    }
    Console.WriteLine($"Validated {pos} windows, lost={trace.EventsLost}, first QPC={rows[0].Start}");
    var byKey = rows.ToDictionary(w => (w.Block, w.Arm));
    Compare(1, "B", "A");
    Compare(13, "B", "A");
    Compare(13, "A", "C");
    Compare(13, "B", "C");
    if (callers)
    {
        if (paths.Count != 6 || paths.Values.Max() >= rows.First(w => w.Block == 19).Start)
            throw new InvalidDataException("Missing or late Tier 1 loads. Inspect the final rotation separately.");
        foreach (var (x, y) in new[] { ("B","A"), ("B","C"), ("A","C") })
        {
            var differences = Enumerable.Range(19, 6)
                .Select(i => (byKey[(i,x)].Cycles!.Value - byKey[(i,y)].Cycles!.Value) / 8192.0)
                .Order().ToArray();
            Console.WriteLine($"19-24 {x}-{y} median cycles={(differences[2]+differences[3])/2:F2}");
        }
    }
    return new Capture(pid, thread, rows) { Regions = regions };

    void Compare(int first, string x, string y)
    {
        int[] ids = Enumerable.Range(first, 12).ToArray();
        var times = ids.Select(i => byKey[(i,x)].Ns - byKey[(i,y)].Ns).ToArray();
        Console.Write($"{first}-{first+11} {x}-{y} median ns={Median(times):F2} negative={times.Count(t => t < 0)}/12");
        if (rows.All(r => r.Cycles != null))
        {
            var cycles = ids.Select(i => (byKey[(i,x)].Cycles!.Value - byKey[(i,y)].Cycles!.Value) / 8192.0);
            Console.Write($" median cycles={Median(cycles):F2}");
        }
        Console.WriteLine();
    }
}

static double Median(IEnumerable<double> values)
{
    var sorted = values.Order().ToArray();
    return (sorted[5] + sorted[6]) / 2;
}

sealed class Window
{
    public int Block;
    public string Arm;
    public long Start, Stop, Frequency;
    public long? Cycles;
    public double Ns => (Stop - Start) * 1e9 / Frequency / 8192;
    public Window(string line)
    {
        string[] f = line.Split(',');
        Block = int.Parse(f[0]);
        Arm = f[1];
        Start = long.Parse(f[3]);
        Stop = long.Parse(f[4]);
        Frequency = long.Parse(f[5]);
        Cycles = f.Length == 10 ? long.Parse(f[8]) : null;
        if (f.Length is not (8 or 10) || Stop <= Start || Frequency <= 0 || long.Parse(f[7]) != 8192L * 6296576)
            throw new InvalidDataException("Invalid timestamps or checksum.");
    }
}
