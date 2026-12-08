using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkSwitcher.FromAssembly(typeof(FieldParsingBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class FieldParsingBenchmarks
{
    private string[] records = [];

    [Params(16, 256)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        records = new string[Count];
        int expected = 0;
        for (int index = 0; index < records.Length; index++)
        {
            int id = (index * 7_919 + 17) % 1_000_000;
            records[index] = FormattableString.Invariant($"id={id:D6}|accepted");
            expected += id;
        }

        if (Substring() != expected || Span() != expected
            || !TryReadSubstring("id=000000", out int zeroSubstring) || zeroSubstring != 0
            || !TryReadSpan("id=000000", out int zeroSpan) || zeroSpan != 0
            || TryReadSubstring("id=00001", out _) || TryReadSpan("id=00001", out _)
            || TryReadSubstring("id=bad000", out _) || TryReadSpan("id=bad000", out _))
        {
            throw new InvalidOperationException("The parser check failed.");
        }
    }

    [Benchmark(Baseline = true)]
    public int Substring()
    {
        int total = 0;
        foreach (string record in records)
            if (TryReadSubstring(record, out int value))
                total += value;

        return total;
    }

    [Benchmark]
    public int Span()
    {
        int total = 0;
        foreach (string record in records)
            if (TryReadSpan(record, out int value))
                total += value;

        return total;
    }

    private static bool TryReadSubstring(string record, out int value)
    {
        value = 0;
        return record.Length >= 9
            && int.TryParse(record.Substring(3, 6), NumberStyles.None,
                CultureInfo.InvariantCulture, out value);
    }

    private static bool TryReadSpan(string record, out int value)
    {
        value = 0;
        return record.Length >= 9
            && int.TryParse(record.AsSpan(3, 6), NumberStyles.None,
                CultureInfo.InvariantCulture, out value);
    }
}
