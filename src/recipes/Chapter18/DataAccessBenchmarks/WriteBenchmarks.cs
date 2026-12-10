using System.Data;
using BenchmarkDotNet.Attributes;
using Microsoft.Data.SqlClient;

[MemoryDiagnoser]
public class WriteBenchmarks
{
    private readonly Guid run = Guid.NewGuid();
    private int batch;

    [GlobalSetup]
    public Task SetUpAsync() => VerifyAsync(print: false);

    [IterationCleanup]
    public void CleanIteration()
    {
        using var connection = new SqlConnection(ChapterDb.ConnectionString);
        connection.Open();
        using var sql = DeleteRun(connection, run);
        sql.ExecuteNonQuery();
    }

    [Benchmark(Baseline = true)]
    public Task<int> OneRowPerCommand() => RunAsync(1);

    [Benchmark]
    public Task<int> Values16() => RunAsync(16);

    [Benchmark]
    public Task<int> Values64() => RunAsync(64);

    private async Task<int> RunAsync(int rowsPerCommand) =>
        (await PostAsync(run, ++batch, rowsPerCommand)).Rows;

    internal const int BatchRows = 128;
    internal static int ReadingAt(int row) => 29 + row * 7;

    private static async Task<(int Rows, long LogBytes)> PostAsync(Guid runId, int batchNo,
        int rowsPerCommand, int? failAt = null, bool measureLog = false)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        try
        {
            await using var command = CreateInsert(connection, transaction, runId, batchNo, rowsPerCommand);
            int written = 0;
            for (int offset = 0; offset < BatchRows; offset += rowsPerCommand)
            {
                for (int i = 0; i < rowsPerCommand; i++)
                {
                    int row = offset + i;
                    command.Parameters[2 + i * 2].Value = row == failAt ? 0 : row;
                    command.Parameters[3 + i * 2].Value = ReadingAt(row);
                }
                written += await command.ExecuteNonQueryAsync();
            }
            long logBytes = measureLog ? await ReadLogBytesAsync(connection, transaction) : 0;
            await transaction.CommitAsync();
            return (written, logBytes);
        }
        catch
        {
            if (transaction.Connection is not null)
                await transaction.RollbackAsync();
            throw;
        }
    }

    private static SqlCommand CreateInsert(SqlConnection connection, SqlTransaction transaction,
        Guid runId, int batchNo, int rowsPerCommand)
    {
        string values = string.Join(", ", Enumerable.Range(0, rowsPerCommand)
            .Select(i => $"(@run, @batch, @row{i}, @value{i})"));
        var command = new SqlCommand(
            $"INSERT dbo.PostedReadings (RunId, BatchNo, RowNo, Reading) VALUES {values}",
            connection, transaction);
        command.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = runId;
        command.Parameters.Add("@batch", SqlDbType.Int).Value = batchNo;
        for (int i = 0; i < rowsPerCommand; i++)
        {
            command.Parameters.Add($"@row{i}", SqlDbType.Int);
            command.Parameters.Add($"@value{i}", SqlDbType.Int);
        }
        return command;
    }

    private static async Task<long> ReadLogBytesAsync(SqlConnection connection, SqlTransaction transaction)
    {
        await using var cmd = new SqlCommand("""
            SELECT dt.database_transaction_log_bytes_used
            FROM sys.dm_tran_database_transactions AS dt
            JOIN sys.dm_tran_session_transactions AS st ON st.transaction_id = dt.transaction_id
            WHERE st.session_id = @@SPID AND dt.database_id = DB_ID();
            """, connection, transaction);
        return (long)(await cmd.ExecuteScalarAsync() ??
            throw new InvalidOperationException("The transaction log counter was unavailable."));
    }

    internal static async Task VerifyAsync(bool print = true)
    {
        var runId = Guid.NewGuid();
        try
        {
            foreach (int size in new[] { 1, 16, 64 })
            {
                var result = await PostAsync(runId, size, size, measureLog: print);
                if (result.Rows != BatchRows ||
                    !(await ReadCommittedAsync(runId, size)).SequenceEqual(Enumerable.Range(0, BatchRows).Select(ReadingAt)))
                    throw new InvalidOperationException("Committed data differs from the complete batch.");
                try
                {
                    await PostAsync(runId, -size, size, failAt: 71);
                    throw new InvalidOperationException("The duplicate key should fail.");
                }
                catch (SqlException ex) when (ex.Number is 2601 or 2627)
                {
                }
                if ((await ReadCommittedAsync(runId, -size)).Count != 0)
                    throw new InvalidOperationException("An unsuccessful batch left committed rows.");
                if (print)
                    Console.WriteLine($"WRITE chunk={size} rows={result.Rows} insert-commands={BatchRows / size} before-commit-log-bytes={result.LogBytes} failed-batch-rows=0");
            }
        }
        finally
        {
            await using var connection = new SqlConnection(ChapterDb.ConnectionString);
            await connection.OpenAsync();
            await using var sql = DeleteRun(connection, runId);
            await sql.ExecuteNonQueryAsync();
        }
    }

    private static SqlCommand DeleteRun(SqlConnection connection, Guid runId)
    {
        var sql = new SqlCommand("DELETE dbo.PostedReadings WHERE RunId = @run", connection);
        sql.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = runId;
        return sql;
    }

    private static async Task<List<int>> ReadCommittedAsync(Guid runId, int batchNo)
    {
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        await connection.OpenAsync();
        await using var sql = new SqlCommand("""
            SELECT Reading FROM dbo.PostedReadings
            WHERE RunId = @run AND BatchNo = @batch
            ORDER BY RowNo;
            """, connection);
        sql.Parameters.Add("@run", SqlDbType.UniqueIdentifier).Value = runId;
        sql.Parameters.Add("@batch", SqlDbType.Int).Value = batchNo;
        var readings = new List<int>();
        await using var reader = await sql.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            readings.Add(reader.GetInt32(0));
        return readings;
    }
}
