using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public sealed record OrderRow(int Id, int CustomerId, int Units);

internal static class ReadPaths
{
    internal const int PointId = 6144;
    internal const int StreamPage = 1024;
    internal const int AllLines = ChapterDb.OrderCount * ChapterDb.LinesPerOrder;
    internal const string PointSql = """
        SELECT l.Id, o.CustomerId, l.Units
        FROM dbo.OrderLines AS l
        JOIN dbo.Orders AS o ON o.Id = l.OrderId
        WHERE l.Id = @limit
        """;
    internal const string SummarySql = """
        SELECT o.Id, o.CustomerId, SUM(l.Units) AS Units
        FROM dbo.Orders AS o
        JOIN dbo.OrderLines AS l ON l.OrderId = o.Id
        WHERE o.Id <= @limit
        GROUP BY o.Id, o.CustomerId
        ORDER BY o.Id
        """;
    internal const string LineSql = """
        SELECT l.Id, o.CustomerId, l.Units
        FROM dbo.OrderLines AS l
        JOIN dbo.Orders AS o ON o.Id = l.OrderId
        WHERE l.Id <= @limit
        ORDER BY l.Id
        """;
    internal static readonly DbContextOptions<ChapterDb> Options = ChapterDb.Options();
    internal static SqlParameter Limit(int limit) => new("@limit", SqlDbType.Int) { Value = limit };

    internal static async Task<List<OrderRow>> AdoBuffered(string sql, int limit)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(Limit(limit));
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess);
        var rows = new List<OrderRow>();
        while (await reader.ReadAsync())
            rows.Add(new OrderRow(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    internal static async Task<List<OrderRow>> DapperBuffered(string sql, int limit)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        return (await connection.QueryAsync<OrderRow>(sql, new { limit })).AsList();
    }

    internal static async Task<List<OrderRow>> EfBuffered(string sql, int limit)
    {
        await using var db = new ChapterDb(Options);
        return await db.Database.SqlQueryRaw<OrderRow>(sql, Limit(limit)).ToListAsync();
    }

    internal static async IAsyncEnumerable<OrderRow> AdoStream(string sql, int limit)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(Limit(limit));
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess);
        while (await reader.ReadAsync())
            yield return new OrderRow(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2));
    }

    internal static async IAsyncEnumerable<OrderRow> DapperStream(string sql, int limit)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        await foreach (var row in connection.QueryUnbufferedAsync<OrderRow>(sql, new { limit }))
            yield return row;
    }

    internal static async IAsyncEnumerable<OrderRow> EfStream(string sql, int limit)
    {
        await using var db = new ChapterDb(Options);
        await foreach (var row in db.Database.SqlQueryRaw<OrderRow>(sql, Limit(limit)).AsAsyncEnumerable())
            yield return row;
    }

    internal static async Task<long> Checksum(Task<List<OrderRow>> result)
    {
        long checksum = 0;
        foreach (var row in await result)
            checksum = Add(checksum, row);
        return checksum;
    }

    internal static async Task<long> Checksum(IAsyncEnumerable<OrderRow> result)
    {
        long checksum = 0;
        await foreach (var row in result)
            checksum = Add(checksum, row);
        return checksum;
    }

    private static long Add(long checksum, OrderRow row) =>
        unchecked(checksum * 31 + row.Id * 9L + row.CustomerId * 5L + row.Units);

    internal static async Task VerifyAsync()
    {
        await VerifyBuffered(PointSql, PointId, [ExpectedLine(PointId)]);
        Console.WriteLine($"READ point id={PointId} three paths matched one row");

        foreach (int count in new[] { 32, 512 })
        {
            var expected = Enumerable.Range(1, count).Select(orderId => new OrderRow(
                orderId, CustomerAt(orderId),
                Enumerable.Range(1, ChapterDb.LinesPerOrder).Sum(line => UnitsAt(orderId, line)))).ToArray();
            await VerifyBuffered(SummarySql, count, expected);
            Console.WriteLine($"READ aggregate rows={count} three paths matched ordered rows");
        }

        foreach (int count in new[] { StreamPage, AllLines })
        {
            var expected = Enumerable.Range(1, count).Select(ExpectedLine).ToArray();
            await VerifyBuffered(LineSql, count, expected);
            await VerifyStream(AdoStream(LineSql, count), expected);
            await VerifyStream(DapperStream(LineSql, count), expected);
            await VerifyStream(EfStream(LineSql, count), expected);
            Console.WriteLine($"READ ordered lines={count} six buffered and streaming paths matched ordered rows");
        }
    }

    private static async Task VerifyBuffered(string sql, int limit, OrderRow[] expected)
    {
        if (!(await AdoBuffered(sql, limit)).SequenceEqual(expected) ||
            !(await DapperBuffered(sql, limit)).SequenceEqual(expected) ||
            !(await EfBuffered(sql, limit)).SequenceEqual(expected))
            throw new InvalidOperationException("Buffered output differs from the seeded rows.");
    }

    private static async Task VerifyStream(IAsyncEnumerable<OrderRow> rows, OrderRow[] expected)
    {
        int index = 0;
        await foreach (var row in rows)
        {
            if (index == expected.Length || row != expected[index++])
                throw new InvalidOperationException("Streaming output differs from the seeded rows.");
        }
        if (index != expected.Length)
            throw new InvalidOperationException("Streaming output ended before the final seeded row.");
    }

    private static OrderRow ExpectedLine(int id)
    {
        int orderId = (id - 1) / ChapterDb.LinesPerOrder + 1;
        int line = (id - 1) % ChapterDb.LinesPerOrder + 1;
        return new OrderRow(id, CustomerAt(orderId), UnitsAt(orderId, line));
    }

    private static int CustomerAt(int orderId) => 1 + orderId % 71;
    private static int UnitsAt(int orderId, int line) => 1 + (orderId * 17 + line * 5) % 23;
}
