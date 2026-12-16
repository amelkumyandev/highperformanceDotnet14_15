using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

static class Tiering
{
    // Compare instruction text, not executable memory. Keep register choices, offsets
    // and branch labels. Mask long hexadecimal operands that can vary by process.
    public static void Fingerprint(string asm, string kind)
    {
        foreach (string body in asm.Split("; Assembly listing for method "))
        {
            string header = body.Split('\n')[0].TrimEnd();
            if (!header.EndsWith(kind) || !(header.StartsWith("PrefixBenchmarks:Consume(")
                || header.StartsWith("System.Linq.Enumerable+ArrayWhereSelectIterator")
                || header.StartsWith("System.Linq.Enumerable+IEnumerableSkipTakeIterator"))) continue;

            var instructions = body.Split('\n')
                .Select(line => line.Split(';')[0].Trim())
                .Skip(1).Where(line => line.Length > 0);
            string normalized = Regex.Replace(string.Join("\n", instructions), @"0x[\dA-Fa-f]{9,}", "ADDRESS");
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
            Console.WriteLine($"Listing {Convert.ToHexString(hash)} {header}");
        }
    }

    public static void Report(string folder, string? etl, Func<string, char, Capture> read)
    {
        const string order = "PTF" + "TFP" + "FPT" + "FTP" + "TPF" + "PFT";
        var cases = File.ReadAllLines(Path.Combine(folder, "cases.csv")).Skip(1).ToArray();
        if (cases.Length != order.Length) throw new InvalidDataException("Incomplete campaign.");
        int cpu = int.Parse(cases[0].Split(',')[6]);
        var runs = new Capture[order.Length];
        for (int i = 0; i < order.Length; i++)
        {
            char key = order[i];
            string flags = key switch { 'P' => "1,1", 'T' => "1,0", _ => "0,0" };
            if (cases[i] != $"{i+1},{i/3+1},{key},{flags},1,{cpu}")
                throw new InvalidDataException($"Wrong settings or order at run {i+1}.");
            runs[i] = read(Path.Combine(folder, $"cycles-{i+1}"), key);
        }
        if (runs.Zip(runs.Skip(1)).Any(p => p.First.Stop >= p.Second.Start))
            throw new InvalidDataException("Runs out of order.");
        if (etl != null)
        {
            Scheduling.Report(runs, etl);
            if (runs.Any(r => r.Cpu != cpu))
                throw new InvalidDataException("Unexpected CPU in the kernel trace.");
        }

        foreach (int first in new[] { 1, 13 })
        {
            Console.WriteLine($"Blocks {first}-{first+11}. Median B-A per sum, six process medians per setting.");
            foreach (char key in "PTF")
            {
                var group = runs.Where((_, i) => order[i] == key).ToArray();
                void Print(string label, Func<Capture, Window, double> metric)
                {
                    var values = group.Select(r =>
                    {
                        var windows = r.Windows.ToDictionary(w => (w.Block, w.Arm));
                        return Median(Enumerable.Range(first, 12).Select(block =>
                            metric(r, windows[(block, "B")]) - metric(r, windows[(block, "A")])));
                    }).ToArray();
                    Console.WriteLine($"{key} {label} median={Median(values):F2} B wins={values.Count(t => t < 0)}/6 " +
                        $"rounds={string.Join(",", values.Select(v => v.ToString("F2")))}");
                }
                Print("elapsed ns", (_, w) => w.Ns);
                Print("cycles", (_, w) => w.Cycles!.Value / 8192.0);
                if (etl != null) Print("scheduled ns", (r, w) => w.Ns - r.OffTicks(w) * 1e9 / w.Frequency / 8192);
            }
        }
    }

    private static double Median(IEnumerable<double> input)
    {
        var sorted = input.Order().ToArray();
        int mid = sorted.Length / 2;
        return (sorted[mid-1] + sorted[mid]) / 2;
    }
}
