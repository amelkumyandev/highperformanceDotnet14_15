# Chapter 19 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-19-control-latency-across-service-boundaries)

## Benchmark Result Table 19-1

Refresh after a real cache expiry on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-19-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/src/recipes/Chapter19)

Archived inputs

- [CacheBenchmarks-report.csv](../artifacts/19/CacheBenchmarks-report.csv)

## Benchmark Result Table 19-2

Logical HTTP request under two fault scenarios.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-19-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter19)

Archived inputs

- [RetryBenchmarks-report.csv](../artifacts/19/RetryBenchmarks-report.csv)

## Benchmark Result Table 19-3

Drain 128 publisher-confirmed RabbitMQ messages.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-19-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/src/recipes/Chapter19)

Archived inputs

- [BrokerBenchmarks-report.csv](../artifacts/19/BrokerBenchmarks-report.csv)

## Figure 19-1

Actual BenchmarkDotNet report for the expiry wave.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-19-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/src/recipes/Chapter19)

Archived inputs

- [CacheBenchmarks-report.csv](../artifacts/19/CacheBenchmarks-report.csv)

## Figure 19-2

Actual BenchmarkDotNet report for the two retry policies.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-19-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter19)

Archived inputs

- [RetryBenchmarks-report.csv](../artifacts/19/RetryBenchmarks-report.csv)

## Figure 19-3

Actual BenchmarkDotNet report for the three broker cases.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-19-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/src/recipes/Chapter19)

Archived inputs

- [BrokerBenchmarks-report.csv](../artifacts/19/BrokerBenchmarks-report.csv)

## Figure 19-4

Actual .NET 11 heap excerpt with prefetch one.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-19-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/src/recipes/Chapter19)

Archived inputs

- [dump.sha256](../artifacts/19/dump.sha256)
- [heap.txt](../artifacts/19/heap.txt)
- [static.txt](../artifacts/19/static.txt)
- [type.txt](../artifacts/19/type.txt)
- [root.txt](../artifacts/19/root.txt)

Capture SHA-256

- `sample.dmp` `7610bd918d4e3979ce74247a04da28540f9f51386f1f7e9cef36f803b4ca0e47`

## Figure 19-5

Actual .NET 11 heap excerpt with prefetch 32.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-19-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/src/recipes/Chapter19)

Archived inputs

- [dump-32-dump.sha256](../artifacts/19/dump-32-dump.sha256)
- [dump-32-heap.txt](../artifacts/19/dump-32-heap.txt)
- [dump-32-static.txt](../artifacts/19/dump-32-static.txt)
- [dump-32-type.txt](../artifacts/19/dump-32-type.txt)
- [dump-32-root.txt](../artifacts/19/dump-32-root.txt)

Capture SHA-256

- `sample.dmp` `5a53fd5161efea96e0eb953352b9ea7b415c0764e9c95ec7055e16261f45c812`
