using BenchmarkDotNet.Attributes;

public enum MembershipSource { List, Projected }
public enum ProbePosition { First, Missing }

[MemoryDiagnoser]
public class MembershipBenchmarks
{
    private const int Count = 4_096;
    private IEnumerable<int> source = null!;
    private int target;

    [Params(MembershipSource.List, MembershipSource.Projected)]
    public MembershipSource Source { get; set; }

    [Params(ProbePosition.First, ProbePosition.Missing)]
    public ProbePosition Probe { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        int[] input = Enumerable.Range(0, Count).ToArray();
        source = Source == MembershipSource.List
            ? input.Select(static value => 2 * value + 1).ToList()
            : input.Select(static value => 2 * value + 1);
        bool found = Probe == ProbePosition.First;
        target = found ? 1 : 2 * Count;
        if (Scan() != found || LinqContains() != found)
            throw new InvalidOperationException("Membership differed from its expected result.");
    }

    [Benchmark(Baseline = true)]
    public bool Scan()
    {
        foreach (int value in source)
        {
            if (value == target)
                return true;
        }
        return false;
    }

    [Benchmark]
    public bool LinqContains() => source.Contains(target);
}

[MemoryDiagnoser]
public class MaterializationBenchmarks
{
    private Chapter10Reading[] source = null!;

    [Params(256, 16_384)]
    public int Length { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        source = ReadingQueries.Create(Length);
        ReadingQueries.Verify(ManualArray(), source.Length);
        ReadingQueries.Verify(LinqArray(), source.Length);
    }

    [Benchmark(Baseline = true)]
    public int[] ManualArray()
    {
        var values = new List<int>();
        foreach (Chapter10Reading reading in source)
        {
            if (reading.Published)
                values.Add(reading.Points);
        }
        return values.ToArray();
    }

    [Benchmark]
    public int[] LinqArray() => ReadingQueries.Project(source).ToArray();
}

[MemoryDiagnoser]
public class ParallelBenchmarks
{
    private int[] source = null!;
    private Func<int, long> score = null!;

    [Params(0, 192)]
    public int Rounds { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        source = Enumerable.Range(0, 4_096).ToArray();
        int rounds = Rounds;
        score = input => Score(input, rounds);
        long expected = 0;
        foreach (int input in source)
            expected += score(input);
        if (SequentialSum() != expected || ParallelSum() != expected)
            throw new InvalidOperationException("The sequential and parallel queries produced different sums.");
    }

    [Benchmark(Baseline = true)]
    public long SequentialSum() => source.Select(score).Sum();

    [Benchmark]
    public long ParallelSum() => source.AsParallel()
        .WithDegreeOfParallelism(4)
        .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
        .Select(score)
        .Sum();

    private static long Score(int input, int rounds)
    {
        uint state = (uint)input + 1;
        for (int i = 0; i < rounds; i++)
        {
            state = unchecked(state * 1_664_525u + 1_013_904_223u);
            state ^= state >> 13;
        }
        return state & 0xFFFF;
    }
}
