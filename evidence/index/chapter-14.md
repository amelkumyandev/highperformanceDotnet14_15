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

## Compare concurrency and CPU parallelism

The fixture ran real HTTP and Brotli compression on .NET 11.0.0 (11.0.26.53018). The verification record covers nine BenchmarkDotNet cases, 27 child launches, and 180 separate instrumented batches. The archived console logs replace local checkout and artifact paths. The observation CSV retains each item sample. The screenshots come from the BenchmarkDotNet HTML reports.

## Benchmark Result Table 14-6

Consume 96 HTTP bodies with five fetch policies.

[Exhibit or displayed table](../tables/benchmark-14-6.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2de64f65c682cb881a835762f81f3f765ddcd3f1/src/recipes/Chapter14/WorkloadComparison)

- [IoBenchmarks-report.csv](../artifacts/14/workload-comparison/IoBenchmarks-report.csv)
- [IoBenchmarks-report.html](../artifacts/14/workload-comparison/IoBenchmarks-report.html)
- [IoBenchmarks-console.log](../artifacts/14/workload-comparison/IoBenchmarks-console.log)
- [IoBenchmarks-report.png](../artifacts/14/workload-comparison/IoBenchmarks-report.png)
- [verify.txt](../artifacts/14/workload-comparison/verify.txt)
- [verification.json](../artifacts/14/workload-comparison/verification.json)

## Figure 14-8

Actual BenchmarkDotNet report for the io comparison.

[Exhibit or displayed table](../artifacts/14/workload-comparison/IoBenchmarks-report.png) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2de64f65c682cb881a835762f81f3f765ddcd3f1/src/recipes/Chapter14/WorkloadComparison)

- [IoBenchmarks-report.csv](../artifacts/14/workload-comparison/IoBenchmarks-report.csv)
- [IoBenchmarks-report.html](../artifacts/14/workload-comparison/IoBenchmarks-report.html)

## Benchmark Result Table 14-7

Fetch and compress 96 bodies with four execution policies.

[Exhibit or displayed table](../tables/benchmark-14-7.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2de64f65c682cb881a835762f81f3f765ddcd3f1/src/recipes/Chapter14/WorkloadComparison)

- [MixedBenchmarks-report.csv](../artifacts/14/workload-comparison/MixedBenchmarks-report.csv)
- [MixedBenchmarks-report.html](../artifacts/14/workload-comparison/MixedBenchmarks-report.html)
- [MixedBenchmarks-console.log](../artifacts/14/workload-comparison/MixedBenchmarks-console.log)
- [MixedBenchmarks-report.png](../artifacts/14/workload-comparison/MixedBenchmarks-report.png)
- [verify.txt](../artifacts/14/workload-comparison/verify.txt)
- [verification.json](../artifacts/14/workload-comparison/verification.json)

## Figure 14-9

Actual BenchmarkDotNet report for the mixed comparison.

[Exhibit or displayed table](../artifacts/14/workload-comparison/MixedBenchmarks-report.png) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2de64f65c682cb881a835762f81f3f765ddcd3f1/src/recipes/Chapter14/WorkloadComparison)

- [MixedBenchmarks-report.csv](../artifacts/14/workload-comparison/MixedBenchmarks-report.csv)
- [MixedBenchmarks-report.html](../artifacts/14/workload-comparison/MixedBenchmarks-report.html)

## Benchmark Result Table 14-8

Observe I/O batch throughput, latency, CPU and in-flight work.

[Exhibit or displayed table](../tables/benchmark-14-8.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2de64f65c682cb881a835762f81f3f765ddcd3f1/src/recipes/Chapter14/WorkloadComparison)

- [observations.csv](../artifacts/14/workload-comparison/observations.csv)
- [verify.txt](../artifacts/14/workload-comparison/verify.txt)
- [verification.json](../artifacts/14/workload-comparison/verification.json)

## Benchmark Result Table 14-9

Observe mixed batch throughput, latency, CPU and in-flight work.

[Exhibit or displayed table](../tables/benchmark-14-9.csv) · [Measured source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2de64f65c682cb881a835762f81f3f765ddcd3f1/src/recipes/Chapter14/WorkloadComparison)

- [observations.csv](../artifacts/14/workload-comparison/observations.csv)
- [verify.txt](../artifacts/14/workload-comparison/verify.txt)
- [verification.json](../artifacts/14/workload-comparison/verification.json)

## Benchmark Result Table 14-10

The generator writes scheduled releases from a separate process with its own logical-processor affinity. The workload and Kestrel fixture run in separate processes whose affinity masks exclude that processor. All three policies receive the same 96-body workload and the same per-rate schedule. The throughput and item-completion p95 use actual successes. The offered denominator includes rejected batches.

[Replay commands](../../REPRODUCE.md#chapter-14-fixed-arrival-sweep) · [Displayed results](../tables/benchmark-14-10.csv) · [Window summaries](../artifacts/14/isolated-pacer/sweep.csv) · [Raw arrivals](../artifacts/14/isolated-pacer/arrivals.csv) · [Process isolation](../artifacts/14/isolated-pacer/isolation.txt)

## Benchmark Result Table 14-11

For each offered rate, take the maximum of the nine window-level p95s for pacer lag and the maximum for receive lag. The pipeline's end-to-end completion figures are in Table 14-10.

[Displayed results](../tables/benchmark-14-11.csv) · [Window summaries](../artifacts/14/isolated-pacer/sweep.csv)

## Figure 14-10

[Measured report capture](../artifacts/figures/figure-14-10.png) · [HTML used for capture](../artifacts/14/isolated-pacer/report.html)

## Header handoff

[Exercise](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/aab3e26a82896566df963efdb3e60935895d43bc/src/recipes/Chapter14/ConcurrencyBenchmarks/PooledHandoff.cs) · [Run command](../../REPRODUCE.md#chapter-14-who-returns-the-header) · [Check output](../artifacts/14/handoff.txt)

Chapter 5 copies a header and clears the original before returning the buffer. Chapter 14 verifies the release paths on rejection, cancellation, eviction and shutdown. This is an untimed .NET 11 ownership check.

## Arrival windows

[Reader](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/aab3e26a82896566df963efdb3e60935895d43bc/scripts/Read-ArrivalWindows.ps1) · [Commands](../../REPRODUCE.md#chapter-14-compare-individual-arrival-windows) · [Original arrivals](../artifacts/14/isolated-pacer/arrivals.csv) · [Computed windows](../tables/arrival-14-windows.csv)

At 40 batches per second, the second window gives Fused8 a lower successful-item p95 than Staged8Io8Cpu. The order reverses when pooling all eligible items across the three windows. With a 200 ms deadline for all 96 items, the two paths completed 145 and 203 batches on time out of 480 offered each. These are calculations from the existing Table 14-10 capture.
