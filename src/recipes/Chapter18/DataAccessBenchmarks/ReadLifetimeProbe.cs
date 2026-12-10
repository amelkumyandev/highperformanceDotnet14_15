using Microsoft.EntityFrameworkCore;

internal static class ReadLifetimeProbe
{
    private static HeldSummaries? retained;

    internal static async Task HoldAsync(bool buffered)
    {
        await using var db = new ChapterDb(ChapterDb.Options());
        IQueryable<OrderSummary> query = ProjectionBenchmarks.Summaries(db, ChapterDb.OrderCount);
        if (buffered)
        {
            var rows = await query.ToListAsync();
            ProjectionBenchmarks.Check(ChapterDb.OrderCount, rows);
            Hold("buffered", new HeldSummaries(rows, null), db);
            return;
        }

        await using var read = query.AsAsyncEnumerable().GetAsyncEnumerator();
        if (!await read.MoveNextAsync() || read.Current != ProjectionBenchmarks.Expected(1))
            throw new InvalidOperationException("The first streamed row differs.");
        Hold("streamed", new HeldSummaries(null, read.Current), db);
        int count = 1;
        while (await read.MoveNextAsync())
            if (read.Current != ProjectionBenchmarks.Expected(++count))
                throw new InvalidOperationException("A subsequent streamed row differs.");
        if (count != ChapterDb.OrderCount)
            throw new InvalidOperationException("The stream did not deliver all orders.");
        Console.WriteLine($"DRAINED {count} rows.");
    }

    private static void Hold(string mode, HeldSummaries read, ChapterDb db)
    {
        retained = read;
        try
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            Console.WriteLine($"READY PID {Environment.ProcessId} {mode} held={read.Buffer?.Count ?? 1} connection={db.Database.GetDbConnection().State}");
            Console.ReadLine();
            GC.KeepAlive(retained);
        }
        finally
        {
            retained = null;
        }
    }
}

internal sealed class HeldSummaries(List<OrderSummary>? buffer, OrderSummary? current)
{
    internal readonly List<OrderSummary>? Buffer = buffer;
    internal readonly OrderSummary? Current = current;
}
