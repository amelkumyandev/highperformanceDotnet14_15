using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

public sealed record OrderSummary(int Id, int CustomerId, int Units);

[MemoryDiagnoser]
public class ProjectionBenchmarks
{
    internal const int EndId = 256;
    private DbContextOptions<ChapterDb> options = null!;

    [GlobalSetup]
    public async Task SetUpAsync()
    {
        await ChapterDb.PrintEnvironmentAsync(print: false);
        options = ChapterDb.Options();
        Check(EndId, await EntityGraph());
        Check(EndId, await ProjectedTotals());
    }

    [Benchmark(Baseline = true)]
    public Task<OrderSummary[]> EntityGraph() => ReadEntitiesAsync(options, EndId);

    [Benchmark]
    public Task<OrderSummary[]> ProjectedTotals() => ReadProjectionAsync(options, EndId);

    internal static async Task<OrderSummary[]> ReadEntitiesAsync(DbContextOptions<ChapterDb> options, int endId)
    {
        await using var db = new ChapterDb(options);
        Order[] orders = await db.Orders.AsNoTracking().AsSingleQuery()
            .Where(o => o.Id <= endId).OrderBy(o => o.Id).Include(o => o.Lines).ToArrayAsync();
        return orders.Select(o => new OrderSummary(o.Id, o.CustomerId, o.Lines.Sum(l => l.Units))).ToArray();
    }

    internal static async Task<OrderSummary[]> ReadProjectionAsync(DbContextOptions<ChapterDb> options, int endId)
    {
        await using var db = new ChapterDb(options);
        return await Summaries(db, endId).ToArrayAsync();
    }

    internal static IQueryable<OrderSummary> Summaries(ChapterDb db, int endId) =>
        db.Orders.AsNoTracking().Where(o => o.Id <= endId).OrderBy(o => o.Id)
            .Select(o => new OrderSummary(o.Id, o.CustomerId, o.Lines.Sum(l => l.Units)));

    internal static OrderSummary Expected(int id) => new(id, 1 + id % 71,
        Enumerable.Range(1, ChapterDb.LinesPerOrder).Sum(i => 1 + (id * 17 + i * 5) % 23));

    internal static void Check(int endId, IEnumerable<OrderSummary> actual)
    {
        if (!actual.SequenceEqual(Enumerable.Range(1, endId).Select(Expected)))
            throw new InvalidOperationException("Ordered summaries differ from the seeded orders.");
    }
}
