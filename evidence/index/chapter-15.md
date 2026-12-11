# Chapter 15 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-15-cross-the-native-boundary-deliberately)

## Benchmark Result Table 15-1

Checksum of 64 values on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-15-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/774585b1744f26e3540761d9cab05e00052d9b06/src/recipes/Chapter15)

Archived inputs

- [BoundaryBenchmarks-report.csv](../artifacts/15/BoundaryBenchmarks-report.csv)

## Benchmark Result Table 15-2

Checksum of 4,096 values on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-15-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/774585b1744f26e3540761d9cab05e00052d9b06/src/recipes/Chapter15)

Archived inputs

- [BoundaryBenchmarks-report.csv](../artifacts/15/BoundaryBenchmarks-report.csv)

## Figure 15-1

Actual BenchmarkDotNet report for all twelve cases.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-15-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/774585b1744f26e3540761d9cab05e00052d9b06/src/recipes/Chapter15)

Archived inputs

- [BoundaryBenchmarks-report.csv](../artifacts/15/BoundaryBenchmarks-report.csv)

## Figure 15-2

Actual .NET 11 heap excerpt for the pinned managed array.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-15-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/774585b1744f26e3540761d9cab05e00052d9b06/src/recipes/Chapter15)

Archived inputs

- [dump.sha256](../artifacts/15/dump.sha256)
- [static.txt](../artifacts/15/static.txt)
- [type.txt](../artifacts/15/type.txt)

Capture SHA-256

- `sample.dmp` `1829f9fd61c117bccb48e5b3155f989316b5f1637a0ced3ad6886a2c31b3dabf`

## Figure 15-3

Actual .NET 11 heap excerpt for the copied native buffer.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-15-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/774585b1744f26e3540761d9cab05e00052d9b06/src/recipes/Chapter15)

Archived inputs

- [dump-copy-dump.sha256](../artifacts/15/dump-copy-dump.sha256)
- [dump-copy-static.txt](../artifacts/15/dump-copy-static.txt)
- [dump-copy-type.txt](../artifacts/15/dump-copy-type.txt)

Capture SHA-256

- `sample.dmp` `1cdcad71dfa3151efe46a2e74720e078306b17cc731b8c3be56387fdf205c002`
