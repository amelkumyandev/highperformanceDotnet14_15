using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

public sealed record OrderRow(int Id, int CustomerId, int? Units);

[MemoryDiagnoser]
public class SparseLoadingBenchmarks
{
    [Params(0, 1, 4, 16, 32)]
    public int Expanded { get; set; }

    private DbContextOptions<LoadingDb> options = null!;

    [GlobalSetup]
    public async Task SetupAsync()
    {
        await ChapterDb.PrintEnvironmentAsync(print: false);
        Initialize(null);
        Check(await ExplicitPerOrder());
        Check(await LazyNavigation());
        Check(await EagerSingle());
    }

    [Benchmark(Baseline = true)]
    public async Task<OrderRow[]> ExplicitPerOrder()
    {
        await using var db = new LoadingDb(options);
        var rows = await Roots(db).ToListAsync();
        foreach (var row in rows.Take(Expanded))
            await db.Entry(row).Collection(o => o.Lines).LoadAsync();
        return Display(rows);
    }

    [Benchmark]
    public async Task<OrderRow[]> LazyNavigation()
    {
        await using var db = new LoadingDb(options);
        return Display(await Roots(db).ToListAsync());
    }

    [Benchmark]
    public async Task<OrderRow[]> EagerSingle()
    {
        await using var db = new LoadingDb(options);
        return Display(await Roots(db).Include(o => o.Lines).AsSingleQuery().ToListAsync());
    }

    private static IQueryable<LoadingOrder> Roots(LoadingDb db) =>
        db.Orders.AsTracking().Where(o => o.Id <= 32).OrderBy(o => o.Id);

    private OrderRow[] Display(List<LoadingOrder> rows) =>
        rows.Select((o, i) => new OrderRow(o.Id, o.CustomerId,
            i < Expanded ? o.Lines.Sum(l => l.Units) : null)).ToArray();

    private void Initialize(RelatedLoadingBenchmarks.ReaderCommands? counter)
    {
        var builder = new DbContextOptionsBuilder<LoadingDb>()
            .UseSqlServer(ChapterDb.ConnectionString, sql => sql.UseCompatibilityLevel(170));
        if (counter is not null)
            builder.AddInterceptors(counter);
        options = builder.Options;
    }

    private void Check(OrderRow[] rows)
    {
        var expected = Enumerable.Range(1, 32).Select(ProjectionBenchmarks.Expected)
            .Select(o => new OrderRow(o.Id, o.CustomerId, o.Id <= Expanded ? o.Units : null));
        if (!rows.SequenceEqual(expected))
            throw new InvalidOperationException($"Incorrect ordered rows for Expanded={Expanded}.");
    }

    internal static async Task ObserveAsync()
    {
        await ChapterDb.PrintEnvironmentAsync();
        var counter = new RelatedLoadingBenchmarks.ReaderCommands();
        var test = new SparseLoadingBenchmarks();
        test.Initialize(counter);
        foreach (int count in new[] { 0, 1, 4, 16, 32 })
        {
            test.Expanded = count;
            await Verify(nameof(ExplicitPerOrder), test.ExplicitPerOrder, 0, count + 1);
            await Verify(nameof(LazyNavigation), test.LazyNavigation, count, 1);
            await Verify(nameof(EagerSingle), test.EagerSingle, 0, 1);
        }

        async Task Verify(string name, Func<Task<OrderRow[]>> run, int sync, int asyncCount)
        {
            counter.Clear();
            var result = await run();
            test.Check(result);
            if (counter.Sync != sync || counter.Async != asyncCount)
                throw new InvalidOperationException($"Unexpected reader count for {name}.");
            Console.WriteLine($"{name}: expanded={test.Expanded}; orders={result.Length}; sync={counter.Sync}; async={counter.Async}");
            foreach (string sql in counter.Statements.Distinct())
                Console.WriteLine(sql.Trim());
        }
    }
}
