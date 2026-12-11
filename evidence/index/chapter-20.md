# Chapter 20 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-20-investigate-a-production-regression)

## Benchmark Result Table 20-1

ActivitySource sampling cost for sixteen operations.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-20-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [SamplingBenchmarks-report.csv](../artifacts/20/SamplingBenchmarks-report.csv)

## Benchmark Result Table 20-2

Complete eight verified HTTP quotes.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-20-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [RequestBenchmarks-report.csv](../artifacts/20/RequestBenchmarks-report.csv)

## Benchmark Result Table 20-3

Process 2,048 replies under two ownership policies.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-20-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [RetentionBenchmarks-report.csv](../artifacts/20/RetentionBenchmarks-report.csv)

## Figure 20-1

Live dotnet-counters CSV excerpts for the same HTTP wave.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-20-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [runtime.csv](../artifacts/20/runtime.csv)
- [counters-reuse-runtime.csv](../artifacts/20/counters-reuse-runtime.csv)

## Figure 20-2

Actual BenchmarkDotNet report for the three listener settings.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-20-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [SamplingBenchmarks-report.csv](../artifacts/20/SamplingBenchmarks-report.csv)

## Figure 20-3

Actual BenchmarkDotNet report for the two lookup implementations.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-20-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [RequestBenchmarks-report.csv](../artifacts/20/RequestBenchmarks-report.csv)

## Figure 20-4

Actual EventPipe span and allocation excerpts from both runs.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-20-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [reader.txt](../artifacts/20/reader.txt)
- [trace-reuse-reader.txt](../artifacts/20/trace-reuse-reader.txt)

Capture SHA-256

- `request.nettrace` `fc34f4b3a5f5eeb6a75c92ac00d3d0856c1fa8ef3c61cba96db374bd01f3890a`
- `request.nettrace` `b900c6c8143d294e1a0ead7f80cc3654d494dd7bdbbedf7c40919bd605749531`

## Figure 20-5

Actual BenchmarkDotNet report for the two retention policies.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-20-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [RetentionBenchmarks-report.csv](../artifacts/20/RetentionBenchmarks-report.csv)

## Figure 20-6

Actual .NET 11 heap excerpt for RetainAll.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-20-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [heap.txt](../artifacts/20/heap.txt)
- [static.txt](../artifacts/20/static.txt)
- [type.txt](../artifacts/20/type.txt)
- [root.txt](../artifacts/20/root.txt)

Capture SHA-256

- `sample.dmp` `c898464068c8f55a716e4fda87f825b1243e97e096b66a83fe134e0b96c086eb`

## Figure 20-7

Actual .NET 11 heap excerpt for KeepLatest32.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-20-7.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b1dc1689d554948b9486d4f43716c39d8e2fdc19/src/recipes/Chapter20)

Archived inputs

- [dump-latest32-heap.txt](../artifacts/20/dump-latest32-heap.txt)
- [dump-latest32-static.txt](../artifacts/20/dump-latest32-static.txt)
- [dump-latest32-type.txt](../artifacts/20/dump-latest32-type.txt)
- [dump-latest32-root.txt](../artifacts/20/dump-latest32-root.txt)

Capture SHA-256

- `sample.dmp` `53c5b854099cdd603e54e3da163fa796cc947e01e87f52387013a85a23cbe5cb`
