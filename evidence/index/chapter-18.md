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
