using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class PointerAccessBenchmarks
{
    private readonly int[] values = Enumerable.Range(0, 1024).ToArray();

    [GlobalSetup]
    public void Verify()
    {
        if (SpanSum() != 523_776 || FixedPointerSum() != 523_776)
            throw new InvalidOperationException("The array sums differed.");
    }

    [Benchmark(Baseline = true)]
    public int SpanSum()
    {
        ReadOnlySpan<int> span = values;
        int total = 0;
        for (int i = 0; i < span.Length; i++)
            total += span[i];
        return total;
    }

    [Benchmark]
    public unsafe int FixedPointerSum()
    {
        int total = 0;
        fixed (int* start = values)
            for (int i = 0; i < values.Length; i++)
                total += start[i];
        return total;
    }
}
