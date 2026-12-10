using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class BurstBenchmarks
{
    internal const int BaselineBudget = 8;
    internal const int TunedBudget = 2;
    private BurstHost baseline = null!;
    private BurstHost tuned = null!;

    [GlobalSetup]
    public async Task SetUpAsync()
    {
        baseline = new BurstHost(BaselineBudget);
        tuned = new BurstHost(TunedBudget);
        try
        {
            await CheckAsync(baseline, BaselineBudget, print: false);
            await CheckAsync(tuned, TunedBudget, print: false);
        }
        catch
        {
            await CleanUpAsync();
            throw;
        }
    }

    [GlobalCleanup]
    public async Task CleanUpAsync()
    {
        await baseline.DisposeAsync();
        await tuned.DisposeAsync();
    }

    [Benchmark(Baseline = true)]
    public Task<int> RetainEight() => baseline.RunBatchAsync();

    [Benchmark]
    public Task<int> RetainTwo() => tuned.RunBatchAsync();

    internal static async Task VerifyAsync()
    {
        foreach (int budget in new[] { BaselineBudget, TunedBudget })
        {
            await using var fixture = new BurstHost(budget);
            await CheckAsync(fixture, budget, print: true);
        }
    }

    private static async Task CheckAsync(BurstHost fixture, int budget, bool print)
    {
        await fixture.StartAsync();
        int bytes = await fixture.RunBatchAsync(verify: true);
        var first = fixture.Pool.Snapshot();
        int laterBytes = await fixture.RunBatchAsync(verify: true);
        var second = fixture.Pool.Snapshot();
        if (bytes != BurstHost.Requests * BurstHost.PayloadBytes || bytes != laterBytes ||
            first.Retained != budget || second.Retained != budget ||
            first.Allocated != BurstHost.Requests || second.Allocated - first.Allocated != BurstHost.Requests - budget ||
            second.Discarded - first.Discarded != BurstHost.Requests - budget)
            throw new InvalidOperationException("Unexpected burst work or buffer ownership.");
        if (print)
            Console.WriteLine($"BURST budget={budget} replies={BurstHost.Requests} bytes={bytes} retained={second.Retained} new-on-next-burst={second.Allocated - first.Allocated} discarded-on-next-burst={second.Discarded - first.Discarded}");
    }
}
