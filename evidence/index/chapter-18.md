# Chapter 18 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-18-measure-data-access-where-it-executes)

## Benchmark Result Table 18-1

Three ways to send a membership list on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-18-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/src/recipes/Chapter18)

Archived inputs

- [CollectionBenchmarks-report.csv](../artifacts/18/CollectionBenchmarks-report.csv)

## Benchmark Result Table 18-2

Produce 256 ordered summaries on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-18-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/src/recipes/Chapter18)

Archived inputs

- [ProjectionBenchmarks-report.csv](../artifacts/18/ProjectionBenchmarks-report.csv)

## SQL Diagnostic Table 18-1

Executed commands, result shape, and page reads.

Combine exact replay parameters and result shape with the sum of regular logical page reads from STATISTICS IO. [Exhibit or displayed values](../tables/diagnostic-18-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/src/recipes/Chapter18)

Archived inputs

- [EntityGraph.io.txt](../artifacts/18/EntityGraph.io.txt)
- [InlineConstants-40.io.txt](../artifacts/18/InlineConstants-40.io.txt)
- [InlineConstants-8.io.txt](../artifacts/18/InlineConstants-8.io.txt)
- [JsonParameter-40.io.txt](../artifacts/18/JsonParameter-40.io.txt)
- [JsonParameter-8.io.txt](../artifacts/18/JsonParameter-8.io.txt)
- [PaddedScalars-40.io.txt](../artifacts/18/PaddedScalars-40.io.txt)
- [PaddedScalars-8.io.txt](../artifacts/18/PaddedScalars-8.io.txt)
- [ProjectedTotals.io.txt](../artifacts/18/ProjectedTotals.io.txt)
- [EntityGraph.sqlplan](../artifacts/18/EntityGraph.sqlplan)
- [InlineConstants-40.sqlplan](../artifacts/18/InlineConstants-40.sqlplan)
- [InlineConstants-8.sqlplan](../artifacts/18/InlineConstants-8.sqlplan)
- [JsonParameter-40.sqlplan](../artifacts/18/JsonParameter-40.sqlplan)
- [JsonParameter-8.sqlplan](../artifacts/18/JsonParameter-8.sqlplan)
- [PaddedScalars-40.sqlplan](../artifacts/18/PaddedScalars-40.sqlplan)
- [PaddedScalars-8.sqlplan](../artifacts/18/PaddedScalars-8.sqlplan)
- [ProjectedTotals.sqlplan](../artifacts/18/ProjectedTotals.sqlplan)
- [EntityGraph.json](../artifacts/18/EntityGraph.json)
- [InlineConstants-40.json](../artifacts/18/InlineConstants-40.json)
- [InlineConstants-8.json](../artifacts/18/InlineConstants-8.json)
- [JsonParameter-40.json](../artifacts/18/JsonParameter-40.json)
- [JsonParameter-8.json](../artifacts/18/JsonParameter-8.json)
- [PaddedScalars-40.json](../artifacts/18/PaddedScalars-40.json)
- [PaddedScalars-8.json](../artifacts/18/PaddedScalars-8.json)
- [ProjectedTotals.json](../artifacts/18/ProjectedTotals.json)

## Benchmark Result Table 18-3

Commit the same 128-row transaction on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-18-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter18)

Archived inputs

- [WriteBenchmarks-report.csv](../artifacts/18/WriteBenchmarks-report.csv)

## Figure 18-1

Actual BenchmarkDotNet report for the collection translations.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-18-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/src/recipes/Chapter18)

Archived inputs

- [CollectionBenchmarks-report.csv](../artifacts/18/CollectionBenchmarks-report.csv)

## Figure 18-2

Actual BenchmarkDotNet report for the graph and projection.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-18-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/src/recipes/Chapter18)

Archived inputs

- [ProjectionBenchmarks-report.csv](../artifacts/18/ProjectionBenchmarks-report.csv)

## Figure 18-3

Actual .NET 11 heap excerpt for the buffered read.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-18-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/src/recipes/Chapter18)

Archived inputs

- [dump.sha256](../artifacts/18/dump.sha256)
- [heap.txt](../artifacts/18/heap.txt)
- [static.txt](../artifacts/18/static.txt)
- [type.txt](../artifacts/18/type.txt)

Capture SHA-256

- `sample.dmp` `3fac58131a4bed6d05a410d18245c80e5cc1a34faedee371608cf332d94e4a04`

## Figure 18-4

Actual .NET 11 heap excerpt for the paused streaming read.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-18-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/src/recipes/Chapter18)

Archived inputs

- [dump-streamed-dump.sha256](../artifacts/18/dump-streamed-dump.sha256)
- [dump-streamed-heap.txt](../artifacts/18/dump-streamed-heap.txt)
- [dump-streamed-static.txt](../artifacts/18/dump-streamed-static.txt)
- [type.txt](../artifacts/18/type.txt)

Capture SHA-256

- `sample.dmp` `87a70040d373255e2223e727ca2a50674ae56abebeb2827f8f066cdd23c5e0cb`

## Figure 18-5

Actual BenchmarkDotNet report for the three write command sizes.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-18-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter18)

Archived inputs

- [WriteBenchmarks-report.csv](../artifacts/18/WriteBenchmarks-report.csv)

## EF Core, Dapper, and ADO.NET comparison

The comparison ran on .NET 11.0.0 (11.0.26.53018) with SQL Server Express LocalDB 17.0.4025.3. The fixture verifies the ordered read values and every committed or rolled-back batch. The verification record covers 27 cases and 81 child launches. The logs replace local checkout and artifacts paths. The screenshots come from the BenchmarkDotNet HTML exports.

[Fixture verification](../artifacts/18/comparison/verify.txt) · [Launch verification](../artifacts/18/comparison/verification.json)

## Benchmark Result Table 18-4 and Figure 18-6

Read one order line by primary key.

[Displayed table](../tables/benchmark-18-4.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e68ade37e070389d5f113332a9d31136b9d94fad/src/recipes/Chapter18/DataAccessComparison)

- [PointReadBenchmarks-report.csv](../artifacts/18/comparison/PointReadBenchmarks-report.csv)
- [PointReadBenchmarks-report.html](../artifacts/18/comparison/PointReadBenchmarks-report.html)
- [PointReadBenchmarks-console.log](../artifacts/18/comparison/PointReadBenchmarks-console.log)
- [PointReadBenchmarks-report.png](../artifacts/18/comparison/PointReadBenchmarks-report.png)

## Benchmark Result Table 18-5 and Figure 18-7

Return 32 or 512 ordered customer and unit summaries.

[Displayed table](../tables/benchmark-18-5.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e68ade37e070389d5f113332a9d31136b9d94fad/src/recipes/Chapter18/DataAccessComparison)

- [AggregateReadBenchmarks-report.csv](../artifacts/18/comparison/AggregateReadBenchmarks-report.csv)
- [AggregateReadBenchmarks-report.html](../artifacts/18/comparison/AggregateReadBenchmarks-report.html)
- [AggregateReadBenchmarks-console.log](../artifacts/18/comparison/AggregateReadBenchmarks-console.log)
- [AggregateReadBenchmarks-report.png](../artifacts/18/comparison/AggregateReadBenchmarks-report.png)

## Benchmark Result Table 18-6 and Figure 18-8

Buffer or stream the same ordered line projection.

[Displayed table](../tables/benchmark-18-6.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e68ade37e070389d5f113332a9d31136b9d94fad/src/recipes/Chapter18/DataAccessComparison)

- [LineReadBenchmarks-report.csv](../artifacts/18/comparison/LineReadBenchmarks-report.csv)
- [LineReadBenchmarks-report.html](../artifacts/18/comparison/LineReadBenchmarks-report.html)
- [LineReadBenchmarks-console.log](../artifacts/18/comparison/LineReadBenchmarks-console.log)
- [LineReadBenchmarks-report.png](../artifacts/18/comparison/LineReadBenchmarks-report.png)

## Benchmark Result Table 18-7 and Figure 18-9

Insert and commit 16 or 128 rows in one transaction.

[Displayed table](../tables/benchmark-18-7.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/e68ade37e070389d5f113332a9d31136b9d94fad/src/recipes/Chapter18/DataAccessComparison)

- [CommitBenchmarks-report.csv](../artifacts/18/comparison/CommitBenchmarks-report.csv)
- [CommitBenchmarks-report.html](../artifacts/18/comparison/CommitBenchmarks-report.html)
- [CommitBenchmarks-console.log](../artifacts/18/comparison/CommitBenchmarks-console.log)
- [CommitBenchmarks-report.png](../artifacts/18/comparison/CommitBenchmarks-report.png)

## Benchmark Result Table 18-8

One open workload connection. The client runs on .NET 11 and connects to SQL Server 2025 Developer over TCP. Three qualifying preflight blocks establish a control baseline. Every timed window has recorded pre- and post-control probes. The workload verifies all projected values and committed rows and checks rollback separately.

[Replay commands](../../REPRODUCE.md#chapter-18-tcp-workflows) · [Displayed results](../tables/benchmark-18-8.csv) · [Preflight calibration](../artifacts/18/controlled-workflows/calibration.csv) · [Window summaries](../artifacts/18/controlled-workflows/workflows.csv) · [Operation samples](../artifacts/18/controlled-workflows/operations.csv) · [Session waits](../artifacts/18/controlled-workflows/waits.csv)

## Benchmark Result Table 18-9

Four open workload connections. Warm up each connection, then complete 160 measured operations across them. The control runs on a separate connection. The archive retains the earlier controlled campaign to make the variation between campaigns visible.

[Displayed results](../tables/benchmark-18-9.csv) · [Window summaries](../artifacts/18/controlled-workflows/workflows.csv) · [Earlier controlled campaign](../artifacts/18/controlled-workflows/recheck/workflows.csv)

## Figure 18-10

[Measured one-connection report](../artifacts/figures/figure-18-10.png) · [HTML used for capture](../artifacts/18/controlled-workflows/report-1.html)

## Figure 18-11

[Measured four-connection report](../artifacts/figures/figure-18-11.png) · [HTML used for capture](../artifacts/18/controlled-workflows/report-4.html)

## SQL control drift follow-up

The Appendix A replay flagged three `Read32` windows. The separate 24-request `SELECT 1` control timed each request from the client. In these three windows, both control p95 values stayed below 20 ms and the ratio of the larger median to the smaller exceeded 2.00. Every window still completed its 160 checked operations.

| Connections | Case | Round | Before median (ms) | After median (ms) | Larger ÷ smaller |
| ---: | --- | ---: | ---: | ---: | ---: |
| 1 | Dapper | 1 | 1.3364 | 3.0838 | 2.31 |
| 1 | ADO.NET | 2 | 4.1535 | 1.4242 | 2.92 |
| 4 | Dapper | 2 | 2.1836 | 0.8024 | 2.72 |

The timed workload sessions recorded 1 ms of `SOS_SCHEDULER_YIELD` in the ADO.NET window and no positive wait deltas in the other two. Those samples belong to the workload sessions. The client-side control timings alone cannot locate the change inside the SQL engine, transport, or client. [Microsoft’s SQL Server session wait statistics](https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-exec-session-wait-stats-transact-sql?view=sql-server-ver17)

Two complete repeats used the [same TCP procedure](../../REPRODUCE.md#chapter-18-tcp-workflows) from the [pinned checkout](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fd4ac4a61cf5d124e4d2bac16b0697f8044a3532), on SDK 11.0.100 and .NET 11.0.0 build 11.0.26.53018. Each started with a newly seeded SQL Server 2025 Developer 17.0.5075.4 container using the same image digest and four-CPU limit. Each completed all 36 windows and 5,760 checked operations. The first repeat flagged one four-connection write window. The second flagged nine four-connection windows, covering reads and writes. One of those nine also exceeded the 20 ms control p95 limit. The procedure always runs one connection before four, so connection count and run order are coupled in this series.

In repeat 1, the three-window median of the four-connection `Commit128` p95 was 12.34 ms for ADO.NET and 10.72 ms for Dapper. Reporting the observations with in-band controls gives 9.83 ms for ADO.NET (two windows) and 10.72 ms for Dapper (three windows). The ordering is sensitive to the window set. In repeat 2, just one of three four-connection write windows qualified for each of ADO.NET and EF Core. That coverage is too small to reproduce the three-window comparison in Tables 18-8 and 18-9. All windows remain in the exports. The tracked EF Core write still used four application commands per operation in both repeats, while the SQL-first writes used one each.

| Run | Flagged windows | Calibration | Windows | Operations | Workload waits | Environment |
| --- | ---: | --- | --- | --- | --- | --- |
| Initial replay | 3 / 36 | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/initial-replay/calibration.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/initial-replay/workflows.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/initial-replay/operations.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/initial-replay/waits.csv) | [Text](../artifacts/18/controlled-workflows/drift-follow-up/initial-replay/environment.txt) |
| Repeat 1 | 1 / 36 | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-1/calibration.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-1/workflows.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-1/operations.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-1/waits.csv) | [Text](../artifacts/18/controlled-workflows/drift-follow-up/repeat-1/environment.txt) |
| Repeat 2 | 9 / 36 | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-2/calibration.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-2/workflows.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-2/operations.csv) | [CSV](../artifacts/18/controlled-workflows/drift-follow-up/repeat-2/waits.csv) | [Text](../artifacts/18/controlled-workflows/drift-follow-up/repeat-2/environment.txt) |

### LocalDB replay

The LocalDB rerun used the chapter’s original benchmark jobs on SDK 11.0.100 and .NET 11.0.0 build 11.0.26.53018. The pinned SQL Server Express LocalDB 17.0.4025.3 engine used named pipes. The seven suites completed 38 cases and 114 successful child launches. The separate fixture checks verified reads, commits, rollbacks and commit reconciliation. [Chapter recipe](../../README.md#chapter-18-measure-data-access-where-it-executes) · [Comparison replay commands](../../REPRODUCE.md#chapter-18-ef-core-dapper-and-adonet) · [Runtime and launch checks](../artifacts/18/controlled-workflows/drift-follow-up/localdb/verification.json) · [Query-shape fixture](../artifacts/18/controlled-workflows/drift-follow-up/localdb/query-shape-verification.txt) · [Comparison fixture](../artifacts/18/controlled-workflows/drift-follow-up/localdb/comparison-verification.txt)

At 40 IDs, `InlineConstants` had the lowest archived mean of 194.7 μs. `PaddedScalars` had the lowest replay mean of 767.2 μs and `InlineConstants` averaged 1,272.5 μs. The SQL plan replay again returned 162 regular logical reads for padded scalars and 120 for both constants and JSON. The projection replay again recorded 751 regular logical reads for `EntityGraph` and 30 for `ProjectedTotals`. These page counts describe work at the SQL engine boundary. The benchmark times describe the complete operation in each run. [Collection benchmark](../artifacts/18/controlled-workflows/drift-follow-up/localdb/CollectionBenchmarks-report.csv) · [Graph IO](../artifacts/18/controlled-workflows/drift-follow-up/localdb/EntityGraph.io.txt) · [Projection IO](../artifacts/18/controlled-workflows/drift-follow-up/localdb/ProjectedTotals.io.txt) · [Projection benchmark](../artifacts/18/controlled-workflows/drift-follow-up/localdb/ProjectionBenchmarks-report.csv) · [Write command benchmark](../artifacts/18/controlled-workflows/drift-follow-up/localdb/WriteBenchmarks-report.csv)

- [Point lookup](../artifacts/18/controlled-workflows/drift-follow-up/localdb/PointReadBenchmarks-report.csv)
- [Grouped reads](../artifacts/18/controlled-workflows/drift-follow-up/localdb/AggregateReadBenchmarks-report.csv)
- [Buffered and streamed reads](../artifacts/18/controlled-workflows/drift-follow-up/localdb/LineReadBenchmarks-report.csv)
- [Transactional inserts](../artifacts/18/controlled-workflows/drift-follow-up/localdb/CommitBenchmarks-report.csv)

### SQL control trace

A separate diagnostic run used SQL Server Extended Events to time batches and remote procedure calls at their server completion boundary. The capture matched 1,848 `SELECT 1` events on one session. That accounts for five 24-request calibration blocks and two 24-request controls for each of 36 windows. Across all captured control requests, server duration was 129 μs at the median and 261 μs at p95. All 36 windows were in band in this diagnostic run. There is no corresponding server trace for the original three flagged windows, so their cause remains undetermined. [Microsoft’s Extended Events guide](https://learn.microsoft.com/en-us/sql/relational-databases/extended-events/quick-start-extended-events-in-sql-server?view=sql-server-ver17) · [Microsoft’s XEL reader documentation](https://learn.microsoft.com/en-us/sql/relational-databases/system-functions/sys-fn-xe-file-target-read-file-transact-sql?view=sql-server-ver17)

Use the same dedicated container and connection setup as the [TCP procedure](../../REPRODUCE.md#chapter-18-tcp-workflows). Run the first block after seeding the database and setting `HPNET_CH18_TCP`. This is a diagnostic pass with tracing enabled. Keep its measurements separate from the TCP timing repeats.

```powershell
$container = 'hpnet-ch18-tcp-audit'
$tools = 'src/recipes/Chapter18/DataAccessComparison/diagnostics'
docker cp "$tools/start-control-trace.sql" "${container}:/tmp/start-control-trace.sql"
docker exec -e SQLCMDPASSWORD $container /opt/mssql-tools18/bin/sqlcmd `
    -S localhost -U sa -C -b -i /tmp/start-control-trace.sql
./src/recipes/Chapter18/DataAccessComparison/Run-TcpWorkflows.ps1 `
    -Output ./replay/ch18-traced
docker exec -e SQLCMDPASSWORD $container /opt/mssql-tools18/bin/sqlcmd `
    -S localhost -U sa -C -b -Q 'ALTER EVENT SESSION [hpnet_read_control] ON SERVER STATE = STOP;'
docker exec $container ls /var/opt/mssql/log
```

Copy the `hpnet_read_control*.xel` file from that directory before stopping the container. Read it with the same SQL Server engine or copy it to a directory that your chapter LocalDB instance can read. Pass the full copied filename as `TracePath`. Save the event order and session ID when joining the events to the control blocks. [Start trace](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/start-control-trace.sql) · [Decode trace](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/read-control-trace.sql)

```powershell
$traceFolder = (Get-Item -LiteralPath './replay/ch18-traced').FullName
$tracePath = Join-Path $traceFolder 'hpnet_read_control*.xel'
$traceArg = 'TracePath="' + $tracePath.Replace("'", "''") + '"'
$events = './replay/ch18-traced/control-events.csv'
'Sequence,TimestampUtc,SessionId,DurationUs,CpuUs,Event' | Set-Content -LiteralPath $events
sqlcmd -S '(localdb)\HPNetChapter18' -E -C -b -h -1 -W -s ',' `
    -i "$tools/read-control-trace.sql" -v $traceArg | Add-Content -LiteralPath $events
```

[Raw XEL](../artifacts/18/controlled-workflows/drift-follow-up/trace/hpnet_read_control_0_134415631927480000.xel) · [Decoded events](../artifacts/18/controlled-workflows/drift-follow-up/trace/control-events.csv) · [Paired control blocks](../artifacts/18/controlled-workflows/drift-follow-up/trace/control-by-window.csv) · [Calibration](../artifacts/18/controlled-workflows/drift-follow-up/trace/calibration.csv) · [Workload windows](../artifacts/18/controlled-workflows/drift-follow-up/trace/workflows.csv)

### Matched client and SQL traces from flagged windows

The traced TCP experiment used SDK 11.0.100, C# 15, runtime 11.0.0 build 11.0.26.53018, and the chapter’s pinned SQL Server Developer 17.0.5075.4 container. The fourth lower-volume capture contained two out-of-band commit windows. All 36 windows completed 5,760 checked workload operations. The analysis matched all 1,800 serial `SELECT 1` controls using the client connection ID and ordinal. The client trace reported zero lost events. Each Linux TCP request and reply was paired by sequence and acknowledgment on the control connection’s server-side port. SQL Server, the Linux interface, and Windows each supplied elapsed durations on their own clocks. [Fixture and runtime](../artifacts/18/controlled-workflows/correlated-control/environment.txt) · [Verification summary](../artifacts/18/controlled-workflows/correlated-control/verification.json)

Each pair of columns below shows the before and after block medians in milliseconds. Each block contained 24 requests. The last column uses the median of the per-request difference between the complete client time and the Linux interface turnaround. Compute that difference before taking a median.

| Commit128 window | Client round trip | SqlClient execute | Linux TCP turnaround | SQL batch | Client time minus Linux turnaround |
| --- | ---: | ---: | ---: | ---: | ---: |
| EF Core, one connection, round 3 | 0.738 → 2.297 | 0.713 → 2.222 | 0.312 → 0.854 | 0.102 → 0.251 | 0.431 → 1.217 |
| ADO.NET, four connections, round 2 | 2.954 → 1.348 | 2.904 → 1.300 | 1.285 → 0.550 | 0.323 → 0.181 | 1.620 → 0.790 |

The change was already present inside the SqlClient execute interval. Part of it was visible in the Linux interface turnaround, and the larger movement in the paired difference lay beyond that turnaround. The change in SQL batch duration was much smaller. No recorded managed GC pause or positive control-session SQL wait overlapped the 96 flagged-window control requests. The two traces localize the variation to the wider command round trip. They leave the contributions of Windows scheduling and the host-to-container path unresolved. [Microsoft SqlClient tracing](https://learn.microsoft.com/en-us/sql/connect/ado-net/enable-eventsource-tracing?view=sql-server-ver17) · [Microsoft’s EventPipe documentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/eventpipe)

A fresh run through the ordinary, untraced entry point also flagged two windows. These were different windows in the same workload. The traced measurements describe their own diagnostic run. [Ordinary replay windows](../artifacts/18/controlled-workflows/correlated-control/untraced-replay/workflows.csv) · [Ordinary calibration](../artifacts/18/controlled-workflows/correlated-control/untraced-replay/calibration.csv)

Use the dedicated fixture in the [TCP workflow guide](../../REPRODUCE.md#chapter-18-tcp-workflows) and `dotnet-trace` 10.0.750501. After seeding and setting the fixture connection string, run [start-correlated-control.sql](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/start-correlated-control.sql) in the SQL container. In a Python 3 container sharing its network namespace, run [capture-control-headers.py](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/capture-control-headers.py) with `NET_RAW` and save its CSV output without the `READY` line. That program records only TCP header-derived metadata. The recorded Python image was locally identified as `sha256:f0fa218d5b06f9b9235024fa061cde2cb141f726de52134471053d2d9b5324a3`.

```powershell
$project = './src/recipes/Chapter18/DataAccessComparison'
$out = './replay/ch18-matched'
New-Item -ItemType Directory -Path $out | Out-Null
dotnet restore $project --locked-mode
dotnet build $project -c Release --no-restore
$events = 'HPNet-Ch18-Control:0xFFFFFFFFFFFFFFFF:4,Microsoft-Windows-DotNETRuntime:0x18001:4,Microsoft.Data.SqlClient.EventSource:0x1:4'
dotnet-trace collect --providers $events --buffersize 192 --show-child-io `
    --output "$out/client.nettrace" -- dotnet exec --fx-version 11.0.0 `
    "$project/bin/Release/net11.0/DataAccessComparison.dll" --trace-tcp-workflows $out
```

Stop `hpnet_correlated_control` and copy its XEL before removing the container. Decode it using [read-correlated-control.sql](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/read-correlated-control.sql) with the `TracePath` argument as in the previous section. Use the header `Sequence,Utc,SessionId,ConnectionId,Event,Duration,CpuUs,WaitType` for `server.csv`. Build the [EventPipe reader](../../src/recipes/Chapter18/ControlTraceReader/ClientTraceReader.csproj) with locked restore and pass it `client.nettrace` and `client.jsonl`. Run [correlate-control.py](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/correlate-control.py) on the common capture directory. The reproduction uses the normal flag rule with tracing enabled before any measured window begins.

[Flagged request pairs](../artifacts/18/controlled-workflows/correlated-control/flagged-requests.csv) · [Client control event export](../artifacts/18/controlled-workflows/correlated-control/client.jsonl) · [Raw XEL](../artifacts/18/controlled-workflows/correlated-control/hpnet_correlated_control_0_134415645326460000.xel) · [Decoded SQL events](../artifacts/18/controlled-workflows/correlated-control/server.csv) · [Control TCP metadata](../artifacts/18/controlled-workflows/correlated-control/network.csv) · [All workload windows](../artifacts/18/controlled-workflows/correlated-control/workflows.csv)


### Elevated Windows traces

Two new diagnostic passes used the [same TCP fixture and pinned runtime](../../REPRODUCE.md#chapter-18-tcp-workflows). Each pass completed 5,760 checked operations in 36 windows and matched all 1,800 serial calibration and control requests against SqlClient, Linux TCP and SQL Server records. Three windows crossed the existing control band. The 144 requests below are their before and after `SELECT 1` controls, 24 per block. The library labels identify the adjacent workload windows. The control query always uses the same separate SqlClient session. These passes occurred with tracing active.

Event Tracing for Windows (ETW) supplied the timestamps on both sides of the Windows loopback connection. TCP send and delivery events identify the two ends of one persistent flow by address, direction, and TCP control block, the kernel state for the connection. The isolated control connection carried one outstanding query at a time. Each matched Windows request and reply had 101 and 68 encrypted transport bytes, respectively. The receiving Windows process was Rancher Desktop's `host-switch.exe`, which forwards the connection to the Linux environment. At the Linux interface, TCP sequence and acknowledgment data match the incoming request to the outgoing reply. The analysis uses elapsed durations within each clock and pairs by control request. [Windows network tracing filters](https://learn.microsoft.com/en-us/windows/win32/ndf/using-netsh-to-manage-traces) · [Windows CPU analysis](https://learn.microsoft.com/en-us/windows-hardware/test/wpt/cpu-analysis)

| Flagged round 3 window | Client round trip, ms | Windows proxy receive to reply send, ms | Linux TCP turnaround, ms | SQL batch, ms | Proxy interval less Linux turnaround, ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Initial, Dapper Read32, four connections | 3.139 → 1.524 | 2.354 → 1.143 | 0.982 → 0.545 | 0.288 → 0.157 | 1.324 → 0.615 |
| Focused, ADO.NET Read32, one connection | 1.179 → 4.824 | 0.889 → 4.418 | 0.441 → 1.207 | 0.127 → 0.261 | 0.419 → 2.179 |
| Focused, EF Core Commit128, four connections | 1.165 → 2.935 | 0.958 → 2.488 | 0.473 → 1.109 | 0.154 → 0.271 | 0.482 → 1.321 |

Values are before and after block medians, using nearest rank. The last column is the median of each request's proxy interval minus its own Linux TCP turnaround. Compute the difference before taking the median. The Linux exchange is contained in the proxy interval, and SQL batch execution is part of the Linux exchange. Each Windows loopback leg stayed below 0.10 ms at p95 in all six blocks. The largest median movement was in the measured forwarding interval. The paired difference places part of that movement outside the observed Linux exchange. The traces do not resolve how that time splits between the Windows proxy and the guest forwarding path.

In the focused capture, request 452 from the slower ADO.NET block took 20.668 ms. The proxy interval was 20.302 ms, including 5.704 ms of Linux turnaround and a 0.265 ms SQL batch. After Windows TCP delivered the reply to the client, the client finished in 0.229 ms. The recorded time spent ready to run was 0.008 ms on the client completion thread and 0.156 ms on the proxy reply thread during their respective intervals. A ready thread can run once the scheduler gives it a processor. These observations account for the named threads and leave the upstream handoff unmeasured.

The initial Dapper pass shows a separate contribution. In request 1326, the end-to-end control took 16.246 ms. Windows delivered the reply with 7.417 ms of client time left. The client completion thread spent 7.145 ms between its ready event and its next dispatch. The broad scheduler capture reported 3,712 lost events across the system trace, so this is a positive observation for that thread and request. The focused capture reported zero lost scheduler events. Both Windows network traces and both client EventPipe traces also reported zero lost events. The SQL and client streams recorded no positive SQL waits or overlapping managed GC pauses on these 144 controls. The historical untraced windows remain unattributed.

[Runtime and verification summary](../artifacts/18/controlled-workflows/elevated-windows/verification.json) · [Initial request pairs](../artifacts/18/controlled-workflows/elevated-windows/initial/matched-requests.csv) · [Focused request pairs](../artifacts/18/controlled-workflows/elevated-windows/focused/matched-requests.csv) · [Initial windows](../artifacts/18/controlled-workflows/elevated-windows/initial/workflows.csv) · [Focused windows](../artifacts/18/controlled-workflows/elevated-windows/focused/workflows.csv)

The paired exports contain Windows performance-counter ticks, Linux TCP timestamps, SQL durations, and ready-to-dispatch pairs for the two relevant processes. One microsecond corresponds to ten Windows ticks on this host. The summary records SHA-256 digests for the raw captures retained locally. [Focused Windows network decoder counts](../artifacts/18/controlled-workflows/elevated-windows/focused/windows-network-decode.json) · [Focused scheduler decoder counts](../artifacts/18/controlled-workflows/elevated-windows/focused/windows-cpu-decode.json) · [Initial scheduler decoder counts](../artifacts/18/controlled-workflows/elevated-windows/initial/windows-cpu-decode.json)

#### Capture the Windows intervals

Use the same clients, SQL, and Linux trace setup as the [matched control procedure](#matched-client-and-sql-traces-from-flagged-windows). Before starting the fixture, open an elevated PowerShell in the checkout and confirm with `netsh trace show status` that a network trace session is available. Use the checked-in [WPR schedule profile](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/ch18-scheduler.wprp). It collects process and thread events, context switches, and ready-thread events using 256 buffers of 256 KiB, without stack walking. [WPR command-line options](https://learn.microsoft.com/en-us/windows-hardware/test/wpt/wpr-command-line-options) · [WPR system provider settings](https://learn.microsoft.com/en-us/windows-hardware/test/wpt/systemprovider)

```powershell
$out = New-Item -ItemType Directory -Path ./replay/ch18-windows
$profile = (Resolve-Path './src/recipes/Chapter18/DataAccessComparison/diagnostics/ch18-scheduler.wprp').Path
netsh trace start capture=yes capturetype=both report=disabled persistent=no `
    correlation=no maxsize=256 filemode=circular "tracefile=$($out.FullName)/windows-network.etl" `
    Protocol=6 IPv4.Address=127.0.0.1 PacketTruncateBytes=64 `
    provider=Microsoft-Windows-TCPIP level=5 keywords=0x0000000700000000 `
    provider=Microsoft-Windows-Winsock-AFD level=5
wpr -start "$profile!HPNetScheduler" -filemode -recordtempto $out.FullName -instancename HPNetCh18ScheduleNarrow
```

While both sessions are active, run the matched-control commands in the ordinary PowerShell. After the run, stop your sessions from the elevated PowerShell.

```powershell
netsh trace stop
wpr -stop "$($out.FullName)/windows-scheduling.etl" -skipPdbGen -instancename HPNetCh18ScheduleNarrow
```

In the trace viewer, the TCP provider's `TcpDataTransferSend` and `TcpDeliverySatisfied` events mark the four Windows boundaries. Correlate the client and proxy process IDs with the reverse socket directions and capture the Windows performance-counter timestamps. For a ready-to-dispatch pair, use the matching thread ID from the ready event and the next context switch onto a CPU. Confirm request nesting and inspect loss counters before interpreting any absence of activity. A control breach can occur in different cases or rounds on another run. [Microsoft netsh trace reference](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/netsh-trace) · [Thread scheduling in WPA](https://learn.microsoft.com/en-us/troubleshoot/windows-server/support-tools/support-tools-xperf-wpa-wpr)

### Windows proxy to Linux guest handoff

This diagnostic pass used SDK 11.0.100, `net11.0`, C# 15, Windows x64 runtime build 11.0.26.53018, the pinned SQL Server 17.0.5075.4 image, and WSL 2 kernel 6.6.114.1. It completed 5,760 verified operations across 36 windows and correlated all 1,800 serial calibration and control requests against SqlClient, SQL Server, and the container interface. Five windows crossed the existing control band. All 240 before-and-after controls from those windows matched the additional Windows proxy, guest TAP, and guest bridge observations. Each block had 24 controls and used the same separate SqlClient connection. The library names below identify the workload next to the controls. [Run settings and verification](../artifacts/18/controlled-workflows/guest-handoff/verification.json) · [All windows](../artifacts/18/controlled-workflows/guest-handoff/workflows.csv) · [All workload operations](../artifacts/18/controlled-workflows/guest-handoff/operations.csv)

A TAP interface lets a user-space process pass Ethernet frames to and from the guest kernel. The guest's `vm-switch` held a `/dev/net/tun` descriptor attached to the TAP interface named `eth0`. Linux function tracing recorded `vm-switch` using Hyper-V socket read and write paths. Hyper-V sockets carry streams across the host and guest boundary using the virtualization transport. The function events identify the process and transport. They lack a fixture stream identifier, so the timed per-request boundary is the identifiable frame at TAP. Within Linux, the same TCP sequence, acknowledgment, and length matched each frame through `docker0` to the SQL container. The encrypted payload digests agreed between TAP and `docker0`. On Windows, the TCP send and delivery events identified the matching loopback connection and `host-switch.exe`. [Microsoft Hyper-V sockets](https://learn.microsoft.com/en-us/windows-server/virtualization/hyper-v/make-integration-service) · [Guest configuration](../artifacts/18/controlled-workflows/guest-handoff/guest-trace-config.txt) · [Matched request timestamps](../artifacts/18/controlled-workflows/guest-handoff/handoff-requests.csv)

| Flagged Commit128 window | Client round trip, ms | Proxy receive to reply, ms | Guest TAP round trip, ms | Paired time between proxy and TAP in both directions, ms |
| --- | ---: | ---: | ---: | ---: |
| ADO.NET, one connection, round 1 | 0.882 → 2.404 | 0.682 → 2.017 | 0.377 → 0.961 | 0.314 → 0.870 |
| ADO.NET, four connections, round 1 | 4.571 → 4.312 | 4.131 → 3.082 | 2.758 → 1.621 | 1.292 → 0.851 |
| EF Core, four connections, round 1 | 8.799 → 4.249 | 8.001 → 3.705 | 2.236 → 2.620 | 2.725 → 1.895 |
| Dapper, four connections, round 2 | 2.895 → 7.113 | 2.524 → 6.589 | 1.459 → 2.580 | 0.744 → 1.753 |
| ADO.NET, four connections, round 2 | 4.638 → 4.933 | 4.109 → 4.435 | 2.016 → 3.587 | 2.568 → 0.998 |

The table shows nearest-rank before and after medians. The final column subtracts the guest TAP elapsed time from the Windows proxy elapsed time for each request before taking the median. Each duration uses its own clock. The result contains both directions of the handoff. It includes user-space work at the proxy and guest switch and any time in the transport between them.

The directions can be bounded without treating the two clocks as synchronized. Let `wIn` and `wOut` be the Windows proxy receive and reply timestamps, and let `gIn` and `gOut` be the corresponding guest TAP timestamps, expressed in the same units. If one clock offset applies across the paired blocks, causality requires `wIn - gIn ≤ offset ≤ wOut - gOut` for every request. Intersect those intervals and apply the resulting offset range to each direction. This calculation bounds elapsed time across the observed endpoints under the fixed-offset assumption. It gives no timestamp for the moment the Hyper-V transport made the data available. [Direction calculations](../artifacts/18/controlled-workflows/guest-handoff/guest-function-verification.json)

- **Inbound delay.** Control 1630, in the four-connection ADO.NET round 2 before block, took 23.482 ms end to end. The guest TAP exchange took 1.231 ms, leaving 20.453 ms of the Windows proxy interval outside the TAP exchange. Under the clock assumption, 17.216–17.669 ms lay from Windows proxy receive to guest TAP ingress.
- **Return delay.** Control 1466, in the four-connection EF Core round 1 before block, took 27.235 ms. It spent 8.784 ms inside the TAP exchange. Of the 17.826 ms outside that exchange within the proxy interval, 16.226–16.692 ms lay on the return leg under the same assumption.
- **Delay inside the guest.** Control 1369, in the four-connection ADO.NET round 1 before block, took 60.385 ms. TAP turnaround was 51.754 ms and the container-interface exchange took 51.617 ms. The recorded SQL batch took 0.768 ms. Those observations locate most of this tail in the container-side exchange and leave the activity within that exchange unresolved.

The Windows TCP and client EventPipe traces reported zero lost events. The guest function recorder reported zero trace-buffer overruns or dropped events. Across the interface capture, the TAP socket dropped 28 packets and the bridge socket dropped 74. All 240 selected controls still had a unique matching packet pair at every required checkpoint. No client GC pause or positive SQL wait was recorded on those controls. The individual observations explain where the sampled requests spent time. The captures leave the split among proxy processing, guest switch scheduling, and Hyper-V transport within the handoff intervals unresolved. [Windows decode counts](../artifacts/18/controlled-workflows/guest-handoff/windows-tcpip-decode.json) · [Guest trace loss counters](../artifacts/18/controlled-workflows/guest-handoff/guest-trace-stats.txt) · [Capture counts and raw trace digests](../artifacts/18/controlled-workflows/guest-handoff/verification.json)

#### Capture the guest handoff

Use the [matched control setup](#matched-client-and-sql-traces-from-flagged-windows), including the existing SQL-container packet capture. On the measured Rancher Desktop topology, the added Linux capture observes ports 15433 at TAP and 1433 at `docker0`. Use the Linux guest that owns the container host network namespace. In an elevated PowerShell, start the Windows TCP provider with a named file session. The capture writes timestamped TCP metadata. [Microsoft logman reference](https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/logman-create-trace)

```powershell
$trace = New-Item -ItemType Directory -Path ./replay/ch18-guest-handoff
logman create trace HPNetChapter18GuestTcp -ets -o "$($trace.FullName)/windows-network.etl" `
    -f bin -max 1536 -ct perf -bs 128 -nb 64 256 -p Microsoft-Windows-TCPIP 0x0000000700000000 5
```

In the ordinary PowerShell, start the guest interface capture using the same pinned local Python image as the matched procedure. Wait for `READY` before starting the workload. In a separate shell, run the linked guest function script as root in the WSL distribution. Pass the Linux path to an existing capture directory as its only argument. The measured run invoked it with `unshare -m sh` to put the `tracefs` mount in a private mount namespace. After the workload ends, create the `guest-stop` file in that directory and wait for `guest-finished`. [Guest packet capture](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/capture-guest-tap.py) · [Guest function capture](../../src/recipes/Chapter18/DataAccessComparison/diagnostics/capture-guest-vsock.sh)

```powershell
$diag = (Resolve-Path './src/recipes/Chapter18/DataAccessComparison/diagnostics').Path
docker run -d --name hpnet-ch18-guest-tap --cap-drop ALL --cap-add NET_RAW --network host `
    --mount "type=bind,source=$diag,target=/tools,readonly" `
    sha256:f0fa218d5b06f9b9235024fa061cde2cb141f726de52134471053d2d9b5324a3 `
    python -u /tools/capture-guest-tap.py
docker logs hpnet-ch18-guest-tap
```

Run `--trace-tcp-workflows` as above. After the workload, terminate the guest packet collector so it writes its loss counters, save its output, and remove that collector. Stop the named Windows trace in the elevated shell.

```powershell
docker kill --signal TERM hpnet-ch18-guest-tap
docker logs -f hpnet-ch18-guest-tap | Set-Content ./replay/ch18-guest-handoff/guest-packets.csv
docker rm hpnet-ch18-guest-tap
logman stop HPNetChapter18GuestTcp -ets
```

## Benchmark Result Table 18-10

The five cases check the same 32 ordered summaries using SQL Server Express LocalDB 17.0.4025.3. Each operation opens a fresh context over the existing database. The command-count run separately records EF Core reader executions and SQL shapes with an interceptor. Three launches, four warm-up iterations and ten measured iterations per launch, with a 100 ms iteration target. SDK 11.0.100, .NET 11.0.0 build 11.0.26.53018, C# 15, Windows x64. [Displayed values](../tables/benchmark-18-10.csv) · [Raw CSV](../artifacts/18/loading/report.csv) · [Native report](../artifacts/18/loading/report.html) · [Launch and iteration log](../artifacts/18/loading/launches.txt) · [Verifier output](../artifacts/18/loading/verification.txt) · [Commands](../../REPRODUCE.md#chapter-18-load-related-rows-with-ef-core) · [Measured recipe](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/52f2983daf6bbadf4abb345541698cec5b014b57/src/recipes/Chapter18)

## Figure 18-12

Actual BenchmarkDotNet report for five ways to obtain the summaries. [Screenshot](../artifacts/figures/figure-18-12.png)

## SQL Diagnostic Table 18-2

The verifier counts synchronous and asynchronous reader executions for each fresh context and prints the executed SQL shapes. It checks all 32 summaries before printing each row. [Recorded counts](../tables/diagnostic-18-2.csv) · [SQL transcript](../artifacts/18/loading/verification.txt)

## Benchmark Result Table 18-11

[Measured source](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/aab3e26a82896566df963efdb3e60935895d43bc/src/recipes/Chapter18/DataAccessBenchmarks/SparseLoadingBenchmarks.cs) · [Commands](../../REPRODUCE.md#chapter-18-sparse-order-details) · [Displayed values](../tables/benchmark-18-11.csv) · [Raw CSV](../artifacts/18/sparse/report.csv) · [HTML](../artifacts/18/sparse/report.html) · [Launches and warnings](../artifacts/18/sparse/launches.txt) · [SQL and command counts](../artifacts/18/sparse/verification.txt)

SDK 11.0.100, C# 15, net11.0 Release, .NET 11.0.0 build 11.0.26.53018, Windows x64, EF Core 11.0.0, SQL Server Express LocalDB 17.0.4025.3 over a named pipe, compatibility 170. Three launches per case, four warm-up iterations and ten measured iterations per launch, 100 ms target. Each operation returns 32 ordered rows. Compare within Expanded against ExplicitPerOrder. The high dispersion, short iterations, multiple modes and excluded outliers limit timing conclusions. No stable switch point follows from these means.

## Figure 18-13

[Browser capture](../artifacts/figures/figure-18-13.png) of the [original BenchmarkDotNet report](../artifacts/18/sparse/report.html).
