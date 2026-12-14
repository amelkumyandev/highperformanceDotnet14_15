using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

[MemoryDiagnoser, CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class PrefixCostBenchmarks
{
    private readonly PrefixBenchmarks original = new() { Needed = 1024 };
    private Chapter10Reading[] source = null!;
    private int[] saved = null!;

    [GlobalSetup]
    public void Setup()
    {
        original.Setup();
        source = ReadingQueries.Create(4096);
        saved = Enumerable.Range(0, 1024).Select(i => 12 * i + 11).ToArray();
        long expected = saved.Sum(i => (long)i);
        if (!BuildAll().SequenceEqual(saved) || !BuildPrefix().SequenceEqual(saved)
            || BufferAll() != expected || BufferPrefix() != expected
            || ReadTake() != expected || ReadArray() != expected)
            throw new InvalidOperationException("Prefix results differ.");
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Whole")]
    public long BufferAll() => original.BufferAll();

    [Benchmark, BenchmarkCategory("Whole")]
    public long BufferPrefix() => original.BufferPrefix();

    [Benchmark(Baseline = true), BenchmarkCategory("Build")]
    public int[] BuildAll() => ReadingQueries.Project(source).ToArray();

    [Benchmark, BenchmarkCategory("Build")]
    public int[] BuildPrefix() => ReadingQueries.Project(source).Take(1024).ToArray();

    [Benchmark(Baseline = true), BenchmarkCategory("Read")]
    public long ReadTake() => PrefixBenchmarks.Consume(saved.Take(1024));

    [Benchmark, BenchmarkCategory("Read")]
    public long ReadArray() => PrefixBenchmarks.Consume(saved);
}
