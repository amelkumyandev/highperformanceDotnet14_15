using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

internal static class WritePaths
{
    internal const string InsertSql = """
        INSERT dbo.PostedReadings (RunId, BatchNo, RowNo, Reading)
        SELECT @run, @batch, value, 29 + value * 7
        FROM GENERATE_SERIES(0, @count - 1)
        """;

    internal static Task<int> AdoNet(Guid run, int batch, int count, bool commit) =>
        ExecuteAsync(commit, async (connection, transaction) =>
        {
            await using var command = new SqlCommand(InsertSql, connection, transaction);
            command.Parameters.AddRange(Parameters(run, batch, count));
            return await command.ExecuteNonQueryAsync();
        });

    internal static Task<int> Dapper(Guid run, int batch, int count, bool commit) =>
        ExecuteAsync(commit, (connection, transaction) =>
            connection.ExecuteAsync(InsertSql, new { run, batch, count }, transaction));

    internal static Task<int> EfCore(Guid run, int batch, int count, bool commit) =>
        ExecuteAsync(commit, async (connection, transaction) =>
        {
            await using var db = new ChapterDb(ReadPaths.Options);
            db.Database.SetDbConnection(connection);
            await using var enlistment = await db.Database.UseTransactionAsync(transaction);
            return await db.Database.ExecuteSqlRawAsync(InsertSql, Parameters(run, batch, count));
        });

    private static SqlParameter[] Parameters(Guid run, int batch, int count) =>
    [
        new("@run", SqlDbType.UniqueIdentifier) { Value = run },
        new("@batch", SqlDbType.Int) { Value = batch },
        new("@count", SqlDbType.Int) { Value = count }
    ];

    private static async Task<int> ExecuteAsync(bool commit, Func<SqlConnection, SqlTransaction, Task<int>> post)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        int written = await post(connection, transaction);
        if (commit)
            await transaction.CommitAsync();
        else
            await transaction.RollbackAsync();
        return written;
    }

    internal static void Delete(Guid run)
    {
        using var connection = new SqlConnection(ChapterDb.ConnectionString);
        connection.Open();
        using var command = new SqlCommand("DELETE dbo.PostedReadings WHERE RunId = @run", connection);
        command.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = run;
        command.ExecuteNonQuery();
    }

    internal static async Task VerifyAsync()
    {
        Guid run = Guid.NewGuid();
        int batch = 0;
        try
        {
            foreach (int count in new[] { 16, 128 })
            {
                (string Name, Func<Guid, int, int, bool, Task<int>> Post)[] paths =
                    [("ADO.NET", AdoNet), ("Dapper", Dapper), ("EF Core", EfCore)];
                foreach (var (name, post) in paths)
                {
                    int committedBatch = ++batch;
                    int rolledBackBatch = ++batch;
                    if (await post(run, committedBatch, count, true) != count ||
                        !(await ReadRowsAsync(run, committedBatch)).SequenceEqual(
                            Enumerable.Range(0, count).Select(row => (row, 29 + row * 7))) ||
                        await post(run, rolledBackBatch, count, false) != count ||
                        (await ReadRowsAsync(run, rolledBackBatch)).Count != 0)
                        throw new InvalidOperationException($"{name}: commit or rollback verification failed.");
                    Console.WriteLine($"WRITE {name} committed-rows={count} rolled-back-rows=0");
                }
            }
        }
        finally
        {
            Delete(run);
        }
    }

    private static async Task<List<(int Row, int Reading)>> ReadRowsAsync(Guid run, int batch)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT RowNo, Reading FROM dbo.PostedReadings
            WHERE RunId = @run AND BatchNo = @batch
            ORDER BY RowNo
            """, connection);
        command.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = run;
        command.Parameters.Add("@batch", SqlDbType.Int).Value = batch;
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<(int, int)>();
        while (await reader.ReadAsync())
            rows.Add((reader.GetInt32(0), reader.GetInt32(1)));
        return rows;
    }
}
