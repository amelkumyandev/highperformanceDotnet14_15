using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class TaskSchedulingBenchmarks
{
    private const int Items = 128;
    private const int Chunk = 16;
    private readonly ConcurrentExclusiveSchedulerPair pair = new(TaskScheduler.Default, maxConcurrencyLevel: 2);

    [GlobalSetup]
    public async Task VerifyAsync()
    {
        long expected = Enumerable.Range(0, Items).Sum(Score);
        if (Inline() != expected || await TaskPerItem() != expected ||
            await BatchedDefault() != expected || await BatchedTwoSlots() != expected)
            throw new InvalidOperationException("The task cases produced different work.");
    }

    [GlobalCleanup]
    public async Task CloseAsync()
    {
        pair.Complete();
        await pair.Completion;
    }

    [Benchmark(Baseline = true)]
    public long Inline() => SumRange(0, Items);

    [Benchmark]
    public Task<long> TaskPerItem() => Schedule(1, TaskScheduler.Default);

    [Benchmark]
    public Task<long> BatchedDefault() => Schedule(Chunk, TaskScheduler.Default);

    [Benchmark]
    public Task<long> BatchedTwoSlots() => Schedule(Chunk, pair.ConcurrentScheduler);

    private static async Task<long> Schedule(int chunk, TaskScheduler scheduler)
    {
        var tasks = new Task<long>[Items / chunk];
        for (int i = 0; i < tasks.Length; i++)
        {
            int start = i * chunk;
            tasks[i] = Task.Factory.StartNew(() => SumRange(start, chunk), CancellationToken.None,
                TaskCreationOptions.DenyChildAttach, scheduler);
        }
        return (await Task.WhenAll(tasks)).Sum();
    }

    private static long SumRange(int start, int count)
    {
        long total = 0;
        for (int i = start; i < start + count; i++)
            total += Score(i);
        return total;
    }

    private static long Score(int index)
    {
        uint value = (uint)index;
        for (int i = 0; i < 64; i++)
            value = unchecked(value * 1664525 + 1013904223);
        return value;
    }
}
