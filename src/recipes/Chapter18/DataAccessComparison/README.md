# Chapter 18 data-access comparison

The four benchmark suites compare EF Core raw SQL, Dapper, and direct ADO.NET over the same SqlClient provider and the book's SQL Server LocalDB fixture. The project targets .NET 11 with C# 15. SDK 11.0.100, runtime 11.0.0, EF Core 11.0.0, SqlClient 7.1.1, Dapper 2.1.100, and BenchmarkDotNet 0.16.0-preview.1 are pinned.

Use Windows x64, SQL Server 2025 Express LocalDB, and the `sqlcmd` utility. Keep the checkout path short, for example `C:\hpnet\book`, so BenchmarkDotNet's nested build can load SqlClient's native library. [Microsoft's LocalDB guide](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb?view=sql-server-ver17)

From the checkout root, prepare the chapter database. Create the instance once if it is missing.

```powershell
SqlLocalDB create HPNetChapter18 17.0 -s
SqlLocalDB start HPNetChapter18
sqlcmd -S '(localdb)\HPNetChapter18' -E -C -b -i src/recipes/Chapter18/setup.sql
& './src/recipes/Chapter18/DataAccessComparison/Run-Comparison.ps1' -Artifacts 'C:\hpnet\ch18-results'
```

The verifier checks every returned row in order, every committed batch and every rolled-back batch. The read suites open a pooled connection per operation and consume every row. The write suite opens a pooled connection and commits one parameterized insert per operation under Read Committed. Cleanup runs outside the measured iterations and is scoped to each benchmark instance's run ID. EF Core uses a new, unpooled context per operation and shared options. The EF Core samples use SQL-first APIs.

The four suites produce a console log, CSV and HTML reports. See the [Chapter 18 evidence index](../../../../evidence/index/chapter-18.md) for the measured tables and archived inputs.
