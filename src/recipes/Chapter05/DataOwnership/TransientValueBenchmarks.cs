using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class TransientValueBenchmarks
{
    private const int Count = 10_000;

    [GlobalSetup]
    public void Verify()
    {
        long expected = 4L * (Count - 1) * Count / 2;
        if (ProcessClasses() != expected || ProcessRecords() != expected || ProcessStructs() != expected)
            throw new InvalidOperationException("The value checksums differ.");
    }

    [Benchmark(Baseline = true)]
    public long ProcessClasses()
    {
        long checksum = 0;
        for (long i = 0; i < Count; i++)
            checksum += Consume(new ReferenceReading(i, i * 3));
        return checksum;
    }

    [Benchmark]
    public long ProcessRecords()
    {
        long checksum = 0;
        for (long i = 0; i < Count; i++)
            checksum += Consume(new RecordReading(i, i * 3));
        return checksum;
    }

    [Benchmark]
    public long ProcessStructs()
    {
        long checksum = 0;
        for (long i = 0; i < Count; i++)
            checksum += Consume(new ValueReading(i, i * 3));
        return checksum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long Consume(ReferenceReading value) => value.Id + value.Amount;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long Consume(RecordReading value) => value.Id + value.Amount;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long Consume(ValueReading value) => value.Id + value.Amount;

    private sealed class ReferenceReading(long id, long amount)
    {
        public long Id { get; } = id;
        public long Amount { get; } = amount;
    }

    private sealed record RecordReading(long Id, long Amount);
    private readonly record struct ValueReading(long Id, long Amount);
}
