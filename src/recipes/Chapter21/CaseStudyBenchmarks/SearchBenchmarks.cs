using System.Buffers;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class SearchBenchmarks
{
    private static readonly SearchValues<byte> Delimiters = SearchValues.Create(",;\t\n"u8);
    private byte[] line = null!;

    [Params(128, 16384)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        line = new byte[Length];
        line.AsSpan().Fill((byte)'x');
        line[^2] = (byte)';';
    }

    [Benchmark(Baseline = true)]
    public int ManualDelimiterScan() => Scan(line);

    [Benchmark]
    public int LibraryDelimiterSearch() => line.AsSpan().IndexOfAny(Delimiters);

    private static int Scan(ReadOnlySpan<byte> bytes)
    {
        for (int i = 0; i < bytes.Length; i++)
        {
            if (bytes[i] is (byte)',' or (byte)';' or (byte)'\t' or (byte)'\n')
                return i;
        }
        return -1;
    }

    internal static void Verify()
    {
        foreach (int length in new[] { 128, 16384 })
        {
            var sample = new SearchBenchmarks { Length = length };
            sample.Setup();
            if (sample.ManualDelimiterScan() != length - 2 || sample.LibraryDelimiterSearch() != length - 2)
                throw new InvalidOperationException("The late match differs.");
            Console.WriteLine($"SEARCH length={length} index={length - 2}");
        }
        foreach (var (text, expected) in new[] { ("", -1), ("abc", -1), (",abc", 0), ("a\tb", 1), ("a;\nb", 1), ("a\n", 1) })
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);
            if (Scan(bytes) != expected || bytes.AsSpan().IndexOfAny(Delimiters) != expected)
                throw new InvalidOperationException("Delimiter behavior differs.");
        }
        Console.WriteLine("SEARCH edge cases matched: empty, missing, first and each delimiter.");
    }
}
