using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Reflection;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

internal static class TcpWorkflows
{
    private const int ReadRows = 32;
    private const int WriteRows = 128;
    private const int Rounds = 3;
    private const int Warmups = 12;
    private const int Operations = 120;
    private static readonly string[] Cases = ["AdoNet", "Dapper", "EfCore"];
    private static readonly OrderRow[] ExpectedRead = Enumerable.Range(1, ReadRows).Select(id =>
        new OrderRow(id, 1 + id % 71,
            Enumerable.Range(1, ChapterDb.LinesPerOrder).Sum(line => 1 + (id * 17 + line * 5) % 23))).ToArray();

    internal static async Task RunAsync(string output)
    {
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("HPNET_CH18_TCP")
            ?? throw new InvalidOperationException("Set HPNET_CH18_TCP for the dedicated TCP fixture."));
        if (!settings.DataSource.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase)
            || !settings.InitialCatalog.Equals("HpNetChapter18", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Use a TCP connection to the dedicated HpNetChapter18 database.");

        await using var connection = new SqlConnection(settings.ConnectionString);
        await connection.OpenAsync();
        await RecordEnvironmentAsync(connection, output);
        var commands = new CommandCounter();
        DbContextOptions<WorkflowDb> options = new DbContextOptionsBuilder<WorkflowDb>()
            .UseSqlServer(connection, sql => sql.UseCompatibilityLevel(170))
            .AddInterceptors(commands).Options;
        using var summary = new StreamWriter(Path.Combine(output, "workflows.csv"));
        using var samples = new StreamWriter(Path.Combine(output, "operations.csv"));
        summary.WriteLine("Workload,Case,Round,Operations,MeanUs,P95Us,ClientAllocatedBytesPerOp,CommandsPerOp,ServerSessionCpuMs");
        samples.WriteLine("Workload,Case,Round,Operation,ElapsedUs,Commands");

        foreach (string workload in new[] { "Read32", "Commit128" })
        {
            for (int round = 0; round < Rounds; round++)
            {
                for (int offset = 0; offset < Cases.Length; offset++)
                {
                    string kind = Cases[(round + offset) % Cases.Length];
                    Guid run = Guid.NewGuid();
                    try
                    {
                        if (workload == "Commit128")
                        {
                            await PostAsync(connection, options, commands, kind, run, -1, false);
                            await VerifyRowsAsync(connection, run, firstBatch: 0, batchCount: 0);
                        }

                        for (int i = 0; i < Warmups; i++)
                            await RunOperationAsync(i);

                        var elapsed = new double[Operations];
                        var commandCounts = new int[Operations];
                        int cpuBefore = await ServerCpuAsync(connection);
                        long allocBefore = GC.GetTotalAllocatedBytes(precise: true);
                        for (int i = 0; i < Operations; i++)
                        {
                            (elapsed[i], commandCounts[i]) = await RunOperationAsync(Warmups + i);
                        }
                        long allocated = GC.GetTotalAllocatedBytes(precise: true) - allocBefore;
                        int serverCpu = await ServerCpuAsync(connection) - cpuBefore;
                        if (workload == "Commit128")
                            await VerifyRowsAsync(connection, run, firstBatch: 0, batchCount: Warmups + Operations);
                        double p95 = elapsed.Order().ElementAt((int)Math.Ceiling(Operations * 0.95) - 1);
                        summary.WriteLine(FormattableString.Invariant(
                            $"{workload},{kind},{round + 1},{Operations},{elapsed.Average():F6},{p95:F6},{allocated / (double)Operations:F6},{commandCounts.Average():F6},{serverCpu}"));
                        for (int i = 0; i < Operations; i++)
                            samples.WriteLine(FormattableString.Invariant(
                                $"{workload},{kind},{round + 1},{i + 1},{elapsed[i]:F6},{commandCounts[i]}"));
                        Console.WriteLine($"VERIFIED {workload} {kind} round={round + 1} operations={Operations}");
                    }
                    finally
                    {
                        if (workload == "Commit128")
                            await connection.ExecuteAsync("DELETE dbo.PostedReadings WHERE RunId = @run", new { run });
                    }

                    async Task<(double Microseconds, int Commands)> RunOperationAsync(int batch)
                    {
                        commands.Reset();
                        long start = Stopwatch.GetTimestamp();
                        if (workload == "Read32")
                        {
                            List<OrderRow> rows = await ReadAsync(connection, options, commands, kind);
                            double time = Stopwatch.GetElapsedTime(start).TotalMicroseconds;
                            if (!rows.SequenceEqual(ExpectedRead))
                                throw new InvalidOperationException("The complete ordered result differed.");
                            return (time, commands.Count);
                        }

                        int written = await PostAsync(connection, options, commands, kind, run, batch, true);
                        double duration = Stopwatch.GetElapsedTime(start).TotalMicroseconds;
                        if (written != WriteRows)
                            throw new InvalidOperationException("The affected row count differed.");
                        return (duration, commands.Count);
                    }
                }
            }
        }
    }

    private static async Task<List<OrderRow>> ReadAsync(SqlConnection connection,
        DbContextOptions<WorkflowDb> options, CommandCounter commands, string kind)
    {
        if (kind == "EfCore")
        {
            await using var db = new WorkflowDb(options);
            return await db.Orders.Where(order => order.Id <= ReadRows).OrderBy(order => order.Id)
                .Select(order => new OrderRow(order.Id, order.CustomerId, order.Lines.Sum(line => line.Units)))
                .ToListAsync();
        }
        commands.Record();
        if (kind == "Dapper")
            return (await connection.QueryAsync<OrderRow>(ReadPaths.SummarySql, new { limit = ReadRows })).AsList();

        await using var command = new SqlCommand(ReadPaths.SummarySql, connection);
        command.Parameters.Add(ReadPaths.Limit(ReadRows));
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess);
        var rows = new List<OrderRow>();
        while (await reader.ReadAsync())
            rows.Add(new OrderRow(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }

    private static async Task<int> PostAsync(SqlConnection connection, DbContextOptions<WorkflowDb> options,
        CommandCounter commands, string kind, Guid run, int batch, bool commit)
    {
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        int written;
        if (kind == "EfCore")
        {
            await using var db = new WorkflowDb(options);
            await using var enlistment = await db.Database.UseTransactionAsync(transaction);
            db.Readings.AddRange(Enumerable.Range(0, WriteRows)
                .Select(row => new WorkflowReading(run, batch, row, 29 + row * 7)));
            written = await db.SaveChangesAsync();
        }
        else
        {
            commands.Record();
            if (kind == "Dapper")
                written = await connection.ExecuteAsync(WritePaths.InsertSql, new { run, batch, count = WriteRows }, transaction);
            else
            {
                await using var command = new SqlCommand(WritePaths.InsertSql, connection, transaction);
                command.Parameters.Add(new SqlParameter("@run", SqlDbType.UniqueIdentifier) { Value = run });
                command.Parameters.Add(new SqlParameter("@batch", SqlDbType.Int) { Value = batch });
                command.Parameters.Add(new SqlParameter("@count", SqlDbType.Int) { Value = WriteRows });
                written = await command.ExecuteNonQueryAsync();
            }
        }
        if (commit)
            await transaction.CommitAsync();
        else
            await transaction.RollbackAsync();
        return written;
    }

    private static async Task VerifyRowsAsync(SqlConnection connection, Guid run, int firstBatch, int batchCount)
    {
        await using var command = new SqlCommand("""
            SELECT BatchNo, RowNo, Reading FROM dbo.PostedReadings WHERE RunId = @run ORDER BY BatchNo, RowNo
            """, connection);
        command.Parameters.Add(new SqlParameter("@run", SqlDbType.UniqueIdentifier) { Value = run });
        await using var rows = await command.ExecuteReaderAsync();
        for (int batch = firstBatch; batch < firstBatch + batchCount; batch++)
        {
            for (int row = 0; row < WriteRows; row++)
            {
                if (!await rows.ReadAsync() || rows.GetInt32(0) != batch || rows.GetInt32(1) != row
                    || rows.GetInt32(2) != 29 + row * 7)
                    throw new InvalidOperationException("The durable rows differed.");
            }
        }
        if (await rows.ReadAsync())
            throw new InvalidOperationException("Unexpected durable rows remain.");
    }

    private static Task<int> ServerCpuAsync(SqlConnection connection) =>
        connection.ExecuteScalarAsync<int>("SELECT cpu_time FROM sys.dm_exec_sessions WHERE session_id = @@SPID");

    private static async Task RecordEnvironmentAsync(SqlConnection connection, string output)
    {
        await using var command = new SqlCommand("""
            SELECT CONVERT(nvarchar(64), SERVERPROPERTY('ProductVersion')), c.net_transport,
                   d.compatibility_level, d.recovery_model_desc, d.delayed_durability_desc,
                   d.is_read_committed_snapshot_on, (SELECT COUNT(*) FROM dbo.Orders),
                   (SELECT COUNT(*) FROM dbo.OrderLines)
            FROM sys.databases AS d JOIN sys.dm_exec_connections AS c ON c.session_id = @@SPID
            WHERE d.database_id = DB_ID() AND EXISTS (SELECT 1 FROM dbo.FixtureVersion WHERE VersionNumber = 1);
            """, connection);
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync() || reader.GetString(1) != "TCP" || reader.GetByte(2) != 170
            || reader.GetString(3) != "SIMPLE" || reader.GetString(4) != "DISABLED" || reader.GetBoolean(5)
            || reader.GetInt32(6) != ChapterDb.OrderCount || reader.GetInt32(7) != ReadPaths.AllLines)
            throw new InvalidOperationException("The TCP SQL Server environment differs from the fixture.");
        string runtime = FileVersionInfo.GetVersionInfo(typeof(object).Assembly.Location).FileVersion ?? "";
        if (Environment.Version.ToString() != "11.0.0" || runtime != "11.0.26.53018")
            throw new InvalidOperationException("Use the pinned .NET 11 runtime build.");
        Assembly sqlClient = typeof(SqlConnection).Assembly;
        File.WriteAllLines(Path.Combine(output, "environment.txt"),
        [
            $"SQL Server {reader.GetString(0)}; TCP; compatibility 170; SIMPLE; delayed durability off; RCSI off",
            $"Runtime {Environment.Version}; build {runtime}; OS {Environment.OSVersion}; logical processors {Environment.ProcessorCount}",
            $"SqlClient assembly {sqlClient.GetName().Version}; informational {sqlClient.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}",
            $"Warmups {Warmups}; measured operations {Operations}; rounds {Rounds}; one open client connection"
        ]);
    }

    private sealed class CommandCounter : DbCommandInterceptor
    {
        internal int Count { get; private set; }
        internal void Reset() => Count = 0;
        internal void Record() => Count++;

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Record();
            return ValueTask.FromResult(result);
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Record();
            return ValueTask.FromResult(result);
        }
    }

    private sealed class WorkflowDb(DbContextOptions<WorkflowDb> options) : DbContext(options)
    {
        internal DbSet<Order> Orders => Set<Order>();
        internal DbSet<WorkflowReading> Readings => Set<WorkflowReading>();

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Order>().ToTable("Orders", "dbo").HasMany(order => order.Lines)
                .WithOne().HasForeignKey(line => line.OrderId);
            model.Entity<OrderLine>().ToTable("OrderLines", "dbo");
            model.Entity<WorkflowReading>().ToTable("PostedReadings", "dbo")
                .HasKey(row => new { row.RunId, row.BatchNo, row.RowNo });
        }
    }

    private sealed record WorkflowReading(Guid RunId, int BatchNo, int RowNo, int Reading);
}
