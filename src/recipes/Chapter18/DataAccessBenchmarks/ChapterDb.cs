using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Reflection;

internal sealed class ChapterDb(DbContextOptions<ChapterDb> options) : DbContext(options)
{
    internal const string ConnectionString = @"Server=(localdb)\HPNetChapter18;Database=HpNetChapter18;Integrated Security=true;Pooling=true;Encrypt=False;Application Name=HighPerformanceChapter18";
    internal const int OrderCount = 2048;
    internal const int PartCount = 16_384;
    internal const int LinesPerOrder = 6;

    internal DbSet<Part> Parts => Set<Part>();
    internal DbSet<Order> Orders => Set<Order>();

    internal static DbContextOptions<ChapterDb> Options(IInterceptor? interceptor = null)
    {
        var builder = new DbContextOptionsBuilder<ChapterDb>()
            .UseSqlServer(ConnectionString, sql => sql.UseCompatibilityLevel(170));
        if (interceptor is not null)
            builder.AddInterceptors(interceptor);
        return builder.Options;
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Part>().ToTable("Parts", "dbo");
        model.Entity<Order>().ToTable("Orders", "dbo");
        model.Entity<OrderLine>().ToTable("OrderLines", "dbo");
        model.Entity<OrderLine>().HasOne<Order>().WithMany(o => o.Lines)
            .HasForeignKey(line => line.OrderId);
    }

    internal static async Task PrintEnvironmentAsync(bool print = true)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("""
            SELECT CONVERT(nvarchar(64), SERVERPROPERTY('ProductVersion')),
                   CONVERT(nvarchar(64), SERVERPROPERTY('Edition')),
                   d.compatibility_level, d.recovery_model_desc, d.delayed_durability_desc,
                   d.is_read_committed_snapshot_on, c.net_transport,
                   (SELECT COUNT(*) FROM dbo.Parts), (SELECT COUNT(*) FROM dbo.Orders),
                   (SELECT COUNT(*) FROM dbo.OrderLines)
            FROM sys.databases AS d
            JOIN sys.dm_exec_connections AS c ON c.session_id = @@SPID
            WHERE d.database_id = DB_ID()
              AND (SELECT COUNT(*) FROM dbo.FixtureVersion WHERE VersionNumber = 1) = 1;
            """, connection);
        await using var read = await command.ExecuteReaderAsync();
        if (!await read.ReadAsync() || read.GetByte(2) != 170 || read.GetString(3) != "SIMPLE" ||
            read.GetString(4) != "DISABLED" || read.GetBoolean(5) || read.GetString(6) != "Named pipe" ||
            read.GetInt32(7) != PartCount || read.GetInt32(8) != OrderCount ||
            read.GetInt32(9) != OrderCount * LinesPerOrder)
            throw new InvalidOperationException("The database does not match the chapter fixture.");
        if (!print)
            return;
        Console.WriteLine($"DATABASE version={read.GetString(0)} edition={read.GetString(1)} compatibility={read.GetByte(2)} recovery={read.GetString(3)} delayed-durability={read.GetString(4)} rcsi={read.GetBoolean(5)} transport={read.GetString(6)} parts={read.GetInt32(7)} orders={read.GetInt32(8)} lines={read.GetInt32(9)}");
        Assembly sqlClient = typeof(SqlConnection).Assembly;
        Console.WriteLine($"RUNTIME {Environment.Version} EF.AssemblyVersion {typeof(DbContext).Assembly.GetName().Version} SqlClient.AssemblyVersion {sqlClient.GetName().Version} SqlClient.InformationalVersion {sqlClient.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");
    }
}

internal sealed class Part
{
    public int Id { get; set; }
    public int PriceCents { get; set; }
    public string Description { get; set; } = "";
}

internal sealed class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Note { get; set; } = "";
    public List<OrderLine> Lines { get; set; } = [];
}

internal sealed class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int Units { get; set; }
    public string Note { get; set; } = "";
}
