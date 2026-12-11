# Chapter 14 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-14-coordinate-concurrency-under-load)

## Benchmark Result Table 14-1

Reservation batches on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-14-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter14)

Archived inputs

- [reserve.csv](../artifacts/14/reserve.csv)

## Benchmark Result Table 14-2

Lossless FIFO transfers on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-14-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter14)

Archived inputs

- [channels.csv](../artifacts/14/channels.csv)

## Benchmark Result Table 14-3

Protect 4,096 increments across four logical workers.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-14-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter14)

Archived inputs

- [ExclusiveUpdateBenchmarks-report.csv](../artifacts/14/ExclusiveUpdateBenchmarks-report.csv)

## Benchmark Result Table 14-4

Read 1,024 values through exclusive or shared gates.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-14-4.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter14)

Archived inputs

- [SharedReadBenchmarks-report.csv](../artifacts/14/SharedReadBenchmarks-report.csv)

## Benchmark Result Table 14-5

Publish and acknowledge 32 payloads with equivalent volatile access.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-14-5.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter14)

Archived inputs

- [VolatilePublicationBenchmarks-report.csv](../artifacts/14/VolatilePublicationBenchmarks-report.csv)

## Figure 14-1

Actual reservation report for both lock types and worker counts.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-14-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter14)

Archived inputs

- [reserve.csv](../artifacts/14/reserve.csv)

## Figure 14-2

Actual lossless FIFO report for the three channel configurations.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-14-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter14)

Archived inputs

- [channels.csv](../artifacts/14/channels.csv)

## Figure 14-3

Actual .NET 11 bounded heap and SOS root output.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-14-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter14)

Archived inputs

- [dump.sha256](../artifacts/14/dump.sha256)
- [heap.txt](../artifacts/14/heap.txt)
- [static.txt](../artifacts/14/static.txt)
- [type.txt](../artifacts/14/type.txt)

Capture SHA-256

- `sample.dmp` `64fde1641c7f58185a42f7a86d2fa7c8a65fe7d87d51a324fd3ee87d58eb3ea2`

## Figure 14-4

Actual .NET 11 unbounded heap and SOS root output.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-14-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter14)

Archived inputs

- [dump-unbounded-dump.sha256](../artifacts/14/dump-unbounded-dump.sha256)
- [dump-unbounded-heap.txt](../artifacts/14/dump-unbounded-heap.txt)
- [dump-unbounded-static.txt](../artifacts/14/dump-unbounded-static.txt)
- [dump-unbounded-type.txt](../artifacts/14/dump-unbounded-type.txt)

Capture SHA-256

- `sample.dmp` `a0d43eb4117076b5680fac775165f4caa741b3f0ab7db780f869849b0aff5480`

## Figure 14-5

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-14-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter14)

Archived inputs

- [ExclusiveUpdateBenchmarks-report.csv](../artifacts/14/ExclusiveUpdateBenchmarks-report.csv)

## Figure 14-6

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-14-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter14)

Archived inputs

- [SharedReadBenchmarks-report.csv](../artifacts/14/SharedReadBenchmarks-report.csv)

## Figure 14-7

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-14-7.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter14)

Archived inputs

- [VolatilePublicationBenchmarks-report.csv](../artifacts/14/VolatilePublicationBenchmarks-report.csv)
