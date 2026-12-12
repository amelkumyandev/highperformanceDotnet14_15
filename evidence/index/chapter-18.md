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
