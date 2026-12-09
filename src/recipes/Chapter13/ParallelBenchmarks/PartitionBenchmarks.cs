using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

public enum WorkProfile { Uniform, FrontLoaded }

[MemoryDiagnoser]
public class PartitionBenchmarks
{
    [Params(WorkProfile.Uniform, WorkProfile.FrontLoaded)]
    public WorkProfile Profile { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        long expected = Sequential();
        if (Ranges64() != expected || Ranges1024() != expected || Ranges8192() != expected)
            throw new InvalidOperationException("The reductions did not produce the same checksum.");
    }

    [Benchmark(Baseline = true)]
    public long Sequential()
    {
        long sum = 0;
        for (int index = 0; index < Workload.Length; index++)
            sum += Workload.Score(index, Profile);
        return sum;
    }

    [Benchmark]
    public long Ranges64() => Workload.ParallelSum(Profile, 64, Workload.Workers);

    [Benchmark]
    public long Ranges1024() => Workload.ParallelSum(Profile, 1_024, Workload.Workers);

    [Benchmark]
    public long Ranges8192() => Workload.ParallelSum(Profile, 8_192, Workload.Workers);
}

internal static class Workload
{
    internal const int Length = 65_536;
    internal static readonly ParallelOptions Workers = new() { MaxDegreeOfParallelism = 4 };

    internal static long ParallelSum(WorkProfile profile, int size, ParallelOptions options)
    {
        long total = 0;
        Parallel.ForEach(Partitioner.Create(0, Length, size), options, () => 0L,
            (range, _, partial) =>
            {
                for (int index = range.Item1; index < range.Item2; index++)
                    partial += Score(index, profile);
                return partial;
            },
            partial => Interlocked.Add(ref total, partial));
        return total;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static long Score(int index, WorkProfile profile)
    {
        int rounds = profile == WorkProfile.FrontLoaded && index < 8_192 ? 144 : 12;
        uint state = (uint)index + 1;
        for (int round = 0; round < rounds; round++)
        {
            state = unchecked(state * 1_664_525u + 1_013_904_223u);
            state ^= state >> 13;
        }
        return state & 0xFFFF;
    }
}
