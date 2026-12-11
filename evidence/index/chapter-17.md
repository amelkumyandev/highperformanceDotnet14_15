# Chapter 17 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-17-build-a-measurable-aspnet-core-request-path)

## Benchmark Result Table 17-1

Drain eight concurrent requests on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-17-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter17)

Archived inputs

- [BurstBenchmarks-report.csv](../artifacts/17/BurstBenchmarks-report.csv)

## Benchmark Result Table 17-2

First and reused exchanges over HTTP/2 and HTTP/3.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-17-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b5f130e3c1bbb1261562209ddacea79583192716/src/recipes/Chapter17)

Archived inputs

- [ProtocolBenchmarks-report.csv](../artifacts/17/ProtocolBenchmarks-report.csv)

## Figure 17-1

Actual BenchmarkDotNet report for both burst pool budgets.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-17-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter17)

Archived inputs

- [BurstBenchmarks-report.csv](../artifacts/17/BurstBenchmarks-report.csv)

## Figure 17-2

Actual .NET 11 heap excerpt after the retain-eight burst.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-17-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/8e46a6ed184eb8a7ca70a5006822dcb27a4f6581/src/recipes/Chapter17)

Archived inputs

- [dump.sha256](../artifacts/17/dump.sha256)
- [static.txt](../artifacts/17/static.txt)
- [type.txt](../artifacts/17/type.txt)
- [root.txt](../artifacts/17/root.txt)

Capture SHA-256

- `sample.dmp` `3f3c888559974dd13841837c110f5e835d57b0bf0cfba36af66589429b91c7c7`

## Figure 17-3

Actual .NET 11 heap excerpt after the retain-two burst.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-17-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/8e46a6ed184eb8a7ca70a5006822dcb27a4f6581/src/recipes/Chapter17)

Archived inputs

- [dump-2-dump.sha256](../artifacts/17/dump-2-dump.sha256)
- [dump-2-static.txt](../artifacts/17/dump-2-static.txt)
- [type.txt](../artifacts/17/type.txt)
- [dump-2-root.txt](../artifacts/17/dump-2-root.txt)

Capture SHA-256

- `sample.dmp` `b7fa58b8f941d7f41ce31f013b4b76e089aab93f78d61fbc1886e0d16bb0b48c`

## Figure 17-4

Actual BenchmarkDotNet report for the four TLS and QUIC cases.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-17-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b5f130e3c1bbb1261562209ddacea79583192716/src/recipes/Chapter17)

Archived inputs

- [ProtocolBenchmarks-report.csv](../artifacts/17/ProtocolBenchmarks-report.csv)

## Burst recovery and idle working set

Burst recovery and idle working set.

Separate warm-burst diagnostics by pool budget. [Exhibit or displayed values](../artifacts/17/recovery-observations.json) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/8e46a6ed184eb8a7ca70a5006822dcb27a4f6581/src/recipes/Chapter17)

Archived inputs

- [recovery-8.txt](../artifacts/17/recovery-8.txt)
- [recovery-2.txt](../artifacts/17/recovery-2.txt)
