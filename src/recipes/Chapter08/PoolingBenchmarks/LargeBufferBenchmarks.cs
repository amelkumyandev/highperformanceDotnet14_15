using System.Buffers;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class LargeBufferBenchmarks
{
    private const int Length = 32_768;

    [GlobalSetup]
    public void Verify()
    {
        const int expected = Length + 84;
        if (NewLargeArray() != expected || RentLargeArray() != expected)
            throw new InvalidOperationException("The large-buffer checksums differ.");
    }

    [Benchmark(Baseline = true)]
    public int NewLargeArray() => Fill(new int[Length]);

    [Benchmark]
    public int RentLargeArray()
    {
        ArrayPool<int> pool = ArrayPool<int>.Shared;
        int[] buffer = pool.Rent(Length);
        try
        {
            return Fill(buffer.AsSpan(0, Length));
        }
        finally
        {
            pool.Return(buffer, clearArray: false);
        }
    }

    private static int Fill(Span<int> used)
    {
        used.Fill(42);
        return used[0] + used[^1] + used.Length;
    }
}
