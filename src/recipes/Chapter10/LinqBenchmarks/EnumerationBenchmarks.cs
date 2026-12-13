using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class EnumerationBenchmarks
{
    private Chapter10Reading[] source = null!;

    [Params(1, 4)]
    public int Passes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        source = ReadingQueries.Create(4_096);
        long expected = Enumerable.Range(0, 1_024).Sum(i => 12L * i + 11) * Passes;
        if (DeferredEachPass() != expected || ListOnce() != expected || ArrayOnce() != expected)
            throw new InvalidOperationException("A case produced a different total.");
    }

    [Benchmark(Baseline = true)]
    public long DeferredEachPass() => SumEachPass(ReadingQueries.Project(source));

    [Benchmark]
    public long ListOnce() => SumEachPass(ReadingQueries.Project(source).ToList());

    [Benchmark]
    public long ArrayOnce() => SumEachPass(ReadingQueries.Project(source).ToArray());

    private long SumEachPass(IEnumerable<int> values)
    {
        long total = 0;
        for (int pass = 0; pass < Passes; pass++)
        {
            foreach (int value in values)
                total += value;
        }
        return total;
    }

    internal static void Observe()
    {
        int reads = 0;
        IEnumerable<int> Read()
        {
            foreach (int value in new[] { 3, 8, 10 })
            {
                reads++;
                yield return value;
            }
        }

        var pipeline = Read().Where(value => value >= 8).Select(value => value * 2);
        int first = pipeline.First();
        int afterFirst = reads;
        List<int> saved = pipeline.ToList();
        int afterList = reads;
        int total = saved.Sum() + saved.Sum();
        if (first != 16 || afterFirst != 2 || afterList != 5 || reads != 5 || total != 72)
            throw new InvalidOperationException("Enumeration did not follow the expected demand.");
        Console.WriteLine($"First={first}; source reads={afterFirst}");
        Console.WriteLine($"ToList=[{string.Join(", ", saved)}]; cumulative source reads={afterList}");
        Console.WriteLine($"Two list passes total={total}; cumulative source reads={reads}");
    }
}
