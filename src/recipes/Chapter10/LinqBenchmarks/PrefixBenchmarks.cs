using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class PrefixBenchmarks
{
    private Chapter10Reading[] source = null!;

    [Params(1, 16, 1024)]
    public int Needed { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        source = ReadingQueries.Create(4096);
        int[] expected = Enumerable.Range(0, Needed).Select(i => 12 * i + 11).ToArray();
        long sum = expected.Sum(i => (long)i);
        if (!Stream().SequenceEqual(expected) || !Full().SequenceEqual(expected)
            || !Prefix().SequenceEqual(expected) || StreamPrefix() != sum
            || BufferAll() != sum || BufferPrefix() != sum)
            throw new InvalidOperationException("Ordered values or sum differ.");
    }

    private IEnumerable<int> Stream() => ReadingQueries.Project(source).Take(Needed);
    private IEnumerable<int> Full() => ReadingQueries.Project(source).ToArray().Take(Needed);
    private int[] Prefix() => ReadingQueries.Project(source).Take(Needed).ToArray();

    [Benchmark(Baseline = true)]
    public long StreamPrefix() => Consume(Stream());

    [Benchmark]
    public long BufferAll() => Consume(Full());

    [Benchmark]
    public long BufferPrefix() => Consume(Prefix());

    internal static long Consume(IEnumerable<int> values)
    {
        long sum = 0;
        foreach (int value in values)
            sum += value;
        return sum;
    }

    // Each case is timed on the original array. This separate observer counts predicate calls.
    internal static void Verify()
    {
        foreach (int n in new[] { 1, 16, 1024 })
        {
            var test = new PrefixBenchmarks { Needed = n };
            test.Setup();
            int calls = 0;
            IEnumerable<int> Counted() => test.source
                .Where(x => { calls++; return x.Published; }).Select(x => x.Points);
            void Check(string name, IEnumerable<int> values, int visits)
            {
                int[] expected = Enumerable.Range(0, n).Select(i => 12 * i + 11).ToArray();
                if (!values.SequenceEqual(expected) || calls != visits)
                    throw new InvalidOperationException($"Unexpected demand for {name}.");
                Console.WriteLine($"{name} needed={n} matches={expected.Length} predicates={calls}");
                calls = 0;
            }
            Check(nameof(StreamPrefix), Counted().Take(n), 4 * n - 3);
            Check(nameof(BufferAll), Counted().ToArray().Take(n), 4096);
            Check(nameof(BufferPrefix), Counted().Take(n).ToArray(), 4 * n - 3);
        }
    }
}
