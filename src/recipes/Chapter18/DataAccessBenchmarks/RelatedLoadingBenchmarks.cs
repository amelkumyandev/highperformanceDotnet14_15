using System.Data.Common;
using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;

[MemoryDiagnoser]
public class RelatedLoadingBenchmarks
{
    private const int LastId = 32;
    private DbContextOptions<LoadingDb> options = null!;

    [GlobalSetup]
    public async Task SetupAsync()
    {
        await ChapterDb.PrintEnvironmentAsync(print: false);
        Initialize();
        ProjectionBenchmarks.Check(LastId, await LazyNavigation());
        ProjectionBenchmarks.Check(LastId, await EagerSingle());
        ProjectionBenchmarks.Check(LastId, await EagerSplit());
        ProjectionBenchmarks.Check(LastId, await ExplicitPerOrder());
        ProjectionBenchmarks.Check(LastId, await ProjectedTotals());
    }

    [Benchmark(Baseline = true)]
    public async Task<OrderSummary[]> LazyNavigation()
    {
        await using var db = new LoadingDb(options);
        var orders = await RootOrders(db).ToListAsync();
        return Summarize(orders);
    }

    [Benchmark]
    public async Task<OrderSummary[]> EagerSingle()
    {
        await using var db = new LoadingDb(options);
        var orders = await RootOrders(db).Include(o => o.Lines).AsSingleQuery().ToListAsync();
        return Summarize(orders);
    }

    [Benchmark]
    public async Task<OrderSummary[]> EagerSplit()
    {
        await using var db = new LoadingDb(options);
        var orders = await RootOrders(db).Include(o => o.Lines).AsSplitQuery().ToListAsync();
        return Summarize(orders);
    }

    [Benchmark]
    public async Task<OrderSummary[]> ExplicitPerOrder()
    {
        await using var db = new LoadingDb(options);
        var orders = await RootOrders(db).ToListAsync();
        foreach (var order in orders)
            await db.Entry(order).Collection(o => o.Lines).LoadAsync();
        return Summarize(orders);
    }

    [Benchmark]
    public async Task<OrderSummary[]> ProjectedTotals()
    {
        await using var db = new LoadingDb(options);
        return await RootOrders(db)
            .Select(o => new OrderSummary(o.Id, o.CustomerId, o.Lines.Sum(l => l.Units)))
            .ToArrayAsync();
    }

    private static IQueryable<LoadingOrder> RootOrders(LoadingDb db) =>
        db.Orders.AsTracking().Where(o => o.Id <= LastId).OrderBy(o => o.Id);

    private static OrderSummary[] Summarize(List<LoadingOrder> orders) =>
        orders.Select(o => new OrderSummary(o.Id, o.CustomerId, o.Lines.Sum(l => l.Units))).ToArray();

    private void Initialize(ReaderCommands? commands = null)
    {
        var builder = new DbContextOptionsBuilder<LoadingDb>()
            .UseSqlServer(ChapterDb.ConnectionString, sql => sql.UseCompatibilityLevel(170));
        if (commands is not null)
            builder.AddInterceptors(commands);
        options = builder.Options;
    }

    internal static async Task ObserveAsync()
    {
        await ChapterDb.PrintEnvironmentAsync();
        var commands = new ReaderCommands();
        var example = new RelatedLoadingBenchmarks();
        example.Initialize(commands);
        (string Name, Func<Task<OrderSummary[]>> Run, int Sync, int Async)[] cases =
        [
            (nameof(LazyNavigation), example.LazyNavigation, LastId, 1),
            (nameof(EagerSingle), example.EagerSingle, 0, 1),
            (nameof(EagerSplit), example.EagerSplit, 0, 2),
            (nameof(ExplicitPerOrder), example.ExplicitPerOrder, 0, LastId + 1),
            (nameof(ProjectedTotals), example.ProjectedTotals, 0, 1)
        ];
        foreach (var (name, run, sync, asyncCount) in cases)
        {
            commands.Clear();
            var result = await run();
            ProjectionBenchmarks.Check(LastId, result);
            if (commands.Sync != sync || commands.Async != asyncCount)
                throw new InvalidOperationException($"Unexpected SQL command count for {name}.");
            Console.WriteLine($"{name}: orders={result.Length}; reader commands={sync + asyncCount}; sync={sync}; async={asyncCount}");
            foreach (string sql in commands.Statements.Distinct())
                Console.WriteLine(sql.Trim());
        }
    }

    internal sealed class ReaderCommands : DbCommandInterceptor
    {
        internal List<string> Statements { get; } = [];
        internal int Sync { get; private set; }
        internal int Async { get; private set; }

        internal void Clear()
        {
            Statements.Clear();
            Sync = Async = 0;
        }

        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            Sync++;
            Statements.Add(command.CommandText);
            return result;
        }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Async++;
            Statements.Add(command.CommandText);
            return ValueTask.FromResult(result);
        }
    }
}

internal sealed class LoadingDb(DbContextOptions<LoadingDb> options) : DbContext(options)
{
    internal DbSet<LoadingOrder> Orders => Set<LoadingOrder>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<LoadingOrder>().ToTable("Orders", "dbo");
        model.Entity<LoadingLine>().ToTable("OrderLines", "dbo")
            .HasOne<LoadingOrder>().WithMany(o => o.Lines).HasForeignKey(l => l.OrderId);
    }
}

internal sealed class LoadingOrder(ILazyLoader lazyLoader)
{
    private List<LoadingLine>? lines;

    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Note { get; set; } = "";
    public List<LoadingLine> Lines
    {
        get => lazyLoader.Load(this, ref lines)!;
        set => lines = value;
    }
}

internal sealed class LoadingLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int Units { get; set; }
    public string Note { get; set; } = "";
}
