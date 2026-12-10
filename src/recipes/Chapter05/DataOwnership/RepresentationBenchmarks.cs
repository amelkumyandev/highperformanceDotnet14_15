using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class RepresentationBenchmarks
{
    private const int Count = 512;

    [GlobalSetup]
    public void Verify()
    {
        Check(Classes(), static item => (item.Id, item.Reading));
        Check(RecordClasses(), static item => (item.Id, item.Reading));
        Check(Structs(), static item => (item.Id, item.Reading));
        Check(RecordStructs(), static item => (item.Id, item.Reading));
        Check(BoxedStructs(), static item => item is Cell value
            ? (value.Id, value.Reading) : throw new InvalidOperationException());
    }

    [Benchmark(Baseline = true)]
    public ReferenceCell[] Classes() => Fill(static i => new ReferenceCell(i, i * 3));

    [Benchmark]
    public ReferenceRecord[] RecordClasses() => Fill(static i => new ReferenceRecord(i, i * 3));

    [Benchmark]
    public Cell[] Structs() => Fill(static i => new Cell(i, i * 3));

    [Benchmark]
    public ValueRecord[] RecordStructs() => Fill(static i => new ValueRecord(i, i * 3));

    [Benchmark]
    public object[] BoxedStructs() => Fill<object>(static i => new Cell(i, i * 3));

    private static T[] Fill<T>(Func<int, T> create)
    {
        var batch = new T[Count];
        for (int i = 0; i < batch.Length; i++)
            batch[i] = create(i);
        return batch;
    }

    private static void Check<T>(T[] batch, Func<T, (int Id, int Reading)> fields)
    {
        if (batch.Length != Count)
            throw new InvalidOperationException("The batch length differed.");
        for (int i = 0; i < batch.Length; i++)
            if (fields(batch[i]) != (i, i * 3))
                throw new InvalidOperationException($"The fields differed at {i}.");
    }

    public sealed class ReferenceCell(int id, int reading)
    {
        public int Id { get; } = id;
        public int Reading { get; } = reading;
    }

    public sealed record ReferenceRecord(int Id, int Reading);

    public readonly struct Cell(int id, int reading)
    {
        public int Id { get; } = id;
        public int Reading { get; } = reading;
    }

    public readonly record struct ValueRecord(int Id, int Reading);

    private static Array? retainedBatch;

    internal static void Hold(string kind)
    {
        var benchmark = new RepresentationBenchmarks();
        benchmark.Verify();
        retainedBatch = kind == "class" ? benchmark.Classes() : benchmark.Structs();
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} kind={kind} count={retainedBatch.Length}");
        Console.ReadLine();
        Console.WriteLine($"VERIFIED retained={retainedBatch.Length}");
    }
}
