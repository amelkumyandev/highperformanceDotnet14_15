using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class FieldOrderBenchmarks
{
    private Interleaved[] interleaved = [];
    private Ordered[] ordered = [];

    [Params(4_096, 2_097_152)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Verify()
    {
        interleaved = new Interleaved[Length];
        ordered = new Ordered[Length];
        long expected = 0;
        for (int i = 0; i < Length; i++)
        {
            long amount = (long)i * 3;
            int id = i ^ 17;
            short status = (short)(i & 255);
            byte kind = (byte)(i & 7);
            interleaved[i] = new() { Kind = kind, Amount = amount, Id = id, Status = status };
            ordered[i] = new() { Kind = kind, Amount = amount, Id = id, Status = status };
            expected += amount + id + status + kind;
        }

        if (ScanInterleaved() != expected || ScanOrdered() != expected)
            throw new InvalidOperationException("The field-order checksums differ.");
    }

    [Benchmark(Baseline = true)]
    public long ScanInterleaved()
    {
        long checksum = 0;
        foreach (ref readonly Interleaved item in interleaved.AsSpan())
            checksum += item.Amount + item.Id + item.Status + item.Kind;
        return checksum;
    }

    [Benchmark]
    public long ScanOrdered()
    {
        long checksum = 0;
        foreach (ref readonly Ordered item in ordered.AsSpan())
            checksum += item.Amount + item.Id + item.Status + item.Kind;
        return checksum;
    }

    public static void PrintSizes() =>
        Console.WriteLine($"Managed size in bytes: interleaved={Unsafe.SizeOf<Interleaved>()}, ordered={Unsafe.SizeOf<Ordered>()}.");

    [StructLayout(LayoutKind.Sequential)]
    private struct Interleaved
    {
        public byte Kind;
        public long Amount;
        public int Id;
        public short Status;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Ordered
    {
        public long Amount;
        public int Id;
        public short Status;
        public byte Kind;
    }
}
