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
    private const int Warmups = 24;
    private const int Operations = 160;
    private static readonly string[] Cases = ["AdoNet", "Dapper", "EfCore"];
    private static readonly OrderRow[] ExpectedRead = Enumerable.Range(1, ReadRows).Select(id =>
        new OrderRow(id, 1 + id % 71,
            Enumerable.Range(1, ChapterDb.LinesPerOrder).Sum(line => 1 + (id * 17 + line * 5) % 23))).ToArray();


    internal static async Task RunAsync(string output, bool traceControls = false)
    {
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("HPNET_CH18_TCP")
            ?? throw new InvalidOperationException("Set HPNET_CH18_TCP for the dedicated TCP fixture."));
        if (!settings.DataSource.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase)
            || !settings.InitialCatalog.Equals("HpNetChapter18", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Use a TCP connection to the dedicated HpNetChapter18 database.");

        var controlSettings = new SqlConnectionStringBuilder(settings.ConnectionString);
        if (traceControls)
            controlSettings.ApplicationName = "HPNetChapter18.ControlTrace";
        await using var control = new SqlConnection(controlSettings.ConnectionString);
        await control.OpenAsync();
        var trace = traceControls ? ControlTrace.Log : null;
        if (trace is not null)
        {
            var endpoint = await control.QuerySingleAsync<(int SessionId, int ClientPort)>("""
                SELECT @@SPID, client_tcp_port
                FROM sys.dm_exec_connections WHERE session_id = @@SPID;
                """);
            trace.Session(control.ClientConnectionId.ToString(), endpoint.SessionId, endpoint.ClientPort, Stopwatch.Frequency);
        }
        await RecordEnvironmentAsync(control, output);
        using var calibration = new StreamWriter(Path.Combine(output, "calibration.csv")) { AutoFlush = true };
        calibration.WriteLine("Attempt,MedianUs,P95Us,Ready");
        await CalibrateAsync(control, calibration, trace);

        using var process = Process.GetCurrentProcess();
        using var summary = new StreamWriter(Path.Combine(output, "workflows.csv")) { AutoFlush = true };
        using var samples = new StreamWriter(Path.Combine(output, "operations.csv"));
        using var waits = new StreamWriter(Path.Combine(output, "waits.csv"));
        summary.WriteLine("Connections,Workload,Case,Round,Operations,MeanUs,P95Us,ClientAllocatedBytesPerOp,CommandsPerOp,ServerSessionCpuMs,ClientCpuMs,WallMs,ControlBeforeMedianUs,ControlAfterMedianUs,ControlBeforeP95Us,ControlAfterP95Us,ControlStable");
        samples.WriteLine("Connections,Workload,Case,Round,Session,Operation,ElapsedUs,Commands");
        waits.WriteLine("Connections,Workload,Case,Round,Session,WaitType,WaitMs,SignalWaitMs");

        foreach (int connections in new[] { 1, 4 })
        {
            Lane[] lanes = Enumerable.Range(0, connections).Select(_ => new Lane(settings.ConnectionString)).ToArray();
            try
            {
                foreach (Lane lane in lanes)
                    await lane.Connection.OpenAsync();

                foreach (string workload in new[] { "Read32", "Commit128" })
                {
                    bool write = workload == "Commit128";
                    for (int round = 0; round < Rounds; round++)
                    {
                        for (int offset = 0; offset < Cases.Length; offset++)
                        {
                            string kind = Cases[(round + offset) % Cases.Length];
                            Guid run = Guid.NewGuid();
                            int perLane = Operations / connections;
                            int totalPerLane = perLane + Warmups;
                            try
                            {
                                if (write)
                                {
                                    await PostAsync(lanes[0].Connection, lanes[0].Options, lanes[0].Commands, kind, run, -1, false);
                                    await VerifyRowsAsync(control, run, firstBatch: 0, batchCount: 0);
                                }

                                await Task.WhenAll(lanes.Select((lane, index) => WarmAsync(lane, index)));
                                trace?.Block(connections, workload, kind, round + 1, "Before");
                                var before = await ReadControlAsync(control, trace);
                                var serverBefore = await Task.WhenAll(lanes.Select(lane => SnapshotAsync(lane.Connection)));
                                TimeSpan cpuBefore = ProcessCpu(process);
                                long start = Stopwatch.GetTimestamp();
                                long allocBefore = GC.GetTotalAllocatedBytes(precise: true);
                                Sample[][] runs = await Task.WhenAll(lanes.Select((lane, index) => MeasureAsync(lane, index)));
                                long allocated = GC.GetTotalAllocatedBytes(precise: true) - allocBefore;
                                double wall = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                                double clientCpu = (ProcessCpu(process) - cpuBefore).TotalMilliseconds;
                                var serverAfter = await Task.WhenAll(lanes.Select(lane => SnapshotAsync(lane.Connection)));
                                trace?.Block(connections, workload, kind, round + 1, "After");
                                var after = await ReadControlAsync(control, trace);

                                if (write)
                                    await VerifyRowsAsync(control, run, firstBatch: 0, batchCount: totalPerLane * connections);
                                Sample[] all = runs.SelectMany(items => items).ToArray();
                                double p95 = Percentile(all.Select(item => item.ElapsedUs), .95);
                                int serverCpu = serverAfter.Sum(stats => stats.CpuMs) - serverBefore.Sum(stats => stats.CpuMs);
                                bool stable = WithinControlBand([before, after]);
                                summary.WriteLine(FormattableString.Invariant(
                                    $"{connections},{workload},{kind},{round + 1},{all.Length},{all.Average(x => x.ElapsedUs):F6},{p95:F6},{allocated / (double)all.Length:F6},{all.Average(x => x.Commands):F6},{serverCpu},{clientCpu:F6},{wall:F6},{before.MedianUs:F6},{after.MedianUs:F6},{before.P95Us:F6},{after.P95Us:F6},{stable}"));
                                for (int lane = 0; lane < connections; lane++)
                                {
                                    for (int i = 0; i < runs[lane].Length; i++)
                                        samples.WriteLine(FormattableString.Invariant(
                                            $"{connections},{workload},{kind},{round + 1},{lane + 1},{i + 1},{runs[lane][i].ElapsedUs:F6},{runs[lane][i].Commands}"));
                                    foreach (WaitStat wait in serverAfter[lane].Waits.Values)
                                    {
                                        serverBefore[lane].Waits.TryGetValue(wait.WaitType, out WaitStat? initial);
                                        long waitDelta = wait.WaitMs - (initial?.WaitMs ?? 0);
                                        if (waitDelta > 0)
                                            waits.WriteLine(FormattableString.Invariant(
                                                $"{connections},{workload},{kind},{round + 1},{lane + 1},{wait.WaitType},{waitDelta},{wait.SignalWaitMs - (initial?.SignalWaitMs ?? 0)}"));
                                    }
                                }
                                Console.WriteLine($"VERIFIED {connections} connection(s) {workload} {kind} round={round + 1} operations={all.Length} controls={stable}");
                            }
                            finally
                            {
                                if (write)
                                    await control.ExecuteAsync("DELETE dbo.PostedReadings WHERE RunId = @run", new { run });
                            }

                            async Task WarmAsync(Lane lane, int index)
                            {
                                for (int i = 0; i < Warmups; i++)
                                    await OperateAsync(lane, kind, write, run, index * totalPerLane + i);
                            }

                            async Task<Sample[]> MeasureAsync(Lane lane, int index)
                            {
                                var result = new Sample[perLane];
                                for (int i = 0; i < perLane; i++)
                                    result[i] = await OperateAsync(lane, kind, write, run, index * totalPerLane + Warmups + i);
                                return result;
                            }
                        }
                    }
                }
            }
            finally
            {
                foreach (Lane lane in lanes)
                    await lane.Connection.DisposeAsync();
            }
        }
    }

    private static async Task<Sample> OperateAsync(Lane lane, string kind, bool write, Guid run, int batch)
    {
        lane.Commands.Reset();
        long start = Stopwatch.GetTimestamp();
        if (!write)
        {
            List<OrderRow> rows = await ReadAsync(lane.Connection, lane.Options, lane.Commands, kind);
            double duration = Stopwatch.GetElapsedTime(start).TotalMicroseconds;
            if (!rows.SequenceEqual(ExpectedRead))
                throw new InvalidOperationException("The complete ordered result differed.");
            return new Sample(duration, lane.Commands.Count);
        }

        int written = await PostAsync(lane.Connection, lane.Options, lane.Commands, kind, run, batch, true);
        double elapsed = Stopwatch.GetElapsedTime(start).TotalMicroseconds;
        if (written != WriteRows)
            throw new InvalidOperationException("The affected row count differed.");
        return new Sample(elapsed, lane.Commands.Count);
    }

    private static async Task CalibrateAsync(SqlConnection connection, StreamWriter log, ControlTrace? trace)
    {
        const int attempts = 30;
        var recent = new Queue<Control>(3);
        for (int i = 1; i <= attempts; i++)
        {
            if (recent.Count == 3)
                recent.Dequeue();
            trace?.Block(0, "Calibration", "SelectOne", i, "Calibration");
            Control observed = await ReadControlAsync(connection, trace);
            recent.Enqueue(observed);
            bool ready = recent.Count == 3 && WithinControlBand(recent);
            log.WriteLine(FormattableString.Invariant($"{i},{observed.MedianUs:F6},{observed.P95Us:F6},{ready}"));
            if (ready)
                return;
            await Task.Delay(TimeSpan.FromMilliseconds(500));
        }
        throw new InvalidOperationException("SQL control did not stabilize. Inspect calibration.csv before retrying.");
    }

    private static async Task<Control> ReadControlAsync(SqlConnection connection, ControlTrace? trace)
    {
        var elapsed = new double[24];
        await using var command = new SqlCommand("SELECT 1", connection);
        for (int i = 0; i < elapsed.Length; i++)
        {
            long started = Stopwatch.GetTimestamp();
            object? result = await command.ExecuteScalarAsync();
            long completed = Stopwatch.GetTimestamp();
            elapsed[i] = Stopwatch.GetElapsedTime(started, completed).TotalMicroseconds;
            trace?.Request(i + 1, started, completed);
            if (result is not 1)
                throw new InvalidOperationException("The SQL control query did not return its sentinel.");
        }
        return new Control(Percentile(elapsed, .5), Percentile(elapsed, .95));
    }

    private static bool WithinControlBand(IReadOnlyCollection<Control> controls) =>
        controls.Max(x => x.P95Us) <= 20_000 &&
        controls.Max(x => x.MedianUs) <= 2 * controls.Min(x => x.MedianUs);

    private static double Percentile(IEnumerable<double> values, double quantile)
    {
        double[] ordered = values.Order().ToArray();
        return ordered[(int)Math.Ceiling(ordered.Length * quantile) - 1];
    }

    private static TimeSpan ProcessCpu(Process process)
    {
        process.Refresh();
        return process.TotalProcessorTime;
    }

    private static async Task<SessionSnapshot> SnapshotAsync(SqlConnection connection)
    {
        int cpu = await connection.ExecuteScalarAsync<int>("SELECT cpu_time FROM sys.dm_exec_sessions WHERE session_id = @@SPID");
        IEnumerable<WaitStat> waits = await connection.QueryAsync<WaitStat>("""
            SELECT wait_type AS WaitType, wait_time_ms AS WaitMs, signal_wait_time_ms AS SignalWaitMs
            FROM sys.dm_exec_session_wait_stats WHERE session_id = @@SPID
            """);
        return new SessionSnapshot(cpu, waits.ToDictionary(wait => wait.WaitType, StringComparer.Ordinal));
    }

    private readonly record struct Sample(double ElapsedUs, int Commands);
    private readonly record struct Control(double MedianUs, double P95Us);
    private sealed record WaitStat(string WaitType, long WaitMs, long SignalWaitMs);
    private sealed record SessionSnapshot(int CpuMs, Dictionary<string, WaitStat> Waits);

    private sealed class Lane
    {
        internal Lane(string connectionString)
        {
            Connection = new SqlConnection(connectionString);
            Options = new DbContextOptionsBuilder<WorkflowDb>()
                .UseSqlServer(Connection, sql => sql.UseCompatibilityLevel(170))
                .AddInterceptors(Commands).Options;
        }

        internal SqlConnection Connection { get; }
        internal CommandCounter Commands { get; } = new();
        internal DbContextOptions<WorkflowDb> Options { get; }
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
            $"Warmups {Warmups}; measured operations {Operations}; rounds {Rounds}; one or four open workload sessions; separate SELECT 1 control"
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
