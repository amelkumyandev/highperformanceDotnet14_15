using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class WindowBenchmarks
{
    private const int WindowCount = 4_096;
    private const int WindowLength = 192;
    private const int Stride = 193;
    private readonly byte[] input = new byte[WindowCount * Stride];

    [GlobalSetup]
    public void Verify()
    {
        new Random(42).NextBytes(input);
        int expected = 0;
        for (int start = 0; start < input.Length; start += Stride)
            for (int index = start; index < start + WindowLength; index++)
                expected += input[index];

        if (CopyWindows() != expected || BorrowWindows() != expected)
            throw new InvalidOperationException("The window checksums differ.");
    }

    [Benchmark(Baseline = true)]
    public int CopyWindows()
    {
        int total = 0;
        for (int start = 0; start < input.Length; start += Stride)
        {
            var copy = new byte[WindowLength];
            Array.Copy(input, start, copy, 0, WindowLength);
            total += SumWindow(copy);
        }

        return total;
    }

    [Benchmark]
    public int BorrowWindows()
    {
        int total = 0;
        for (int start = 0; start < input.Length; start += Stride)
            total += SumWindow(input.AsSpan(start, WindowLength));
        return total;
    }

    private static int SumWindow(ReadOnlySpan<byte> window)
    {
        int total = 0;
        foreach (byte value in window)
            total += value;
        return total;
    }
}
