# Chapter 13 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-13-make-cpu-parallelism-pay-for-itself)

## Benchmark Result Table 13-1

Whole-batch partitioning on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-13-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter13)

Archived inputs

- [partitions.csv](../artifacts/13/partitions.csv)

## Benchmark Result Table 13-2

Packed and spaced counter updates on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-13-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter13)

Archived inputs

- [counters.csv](../artifacts/13/counters.csv)

## Figure 13-1

Actual partition report for both work profiles.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-13-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter13)

Archived inputs

- [partitions.csv](../artifacts/13/partitions.csv)

## Figure 13-2

Actual packed and spaced counter report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-13-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter13)

Archived inputs

- [counters.csv](../artifacts/13/counters.csv)

## Figure 13-3

Actual packed-counter addresses and SOS root and array output.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-13-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter13)

Archived inputs

- [dump.sha256](../artifacts/13/dump.sha256)
- [static.txt](../artifacts/13/static.txt)
- [type.txt](../artifacts/13/type.txt)

Capture SHA-256

- `sample.dmp` `cb77405cd14e4809f3e36bb0bc810e0e064267809624789a892209ddcf44a57c`

## Figure 13-4

Actual spaced-counter addresses and SOS root and array output.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-13-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter13)

Archived inputs

- [dump-spaced-dump.sha256](../artifacts/13/dump-spaced-dump.sha256)
- [dump-spaced-static.txt](../artifacts/13/dump-spaced-static.txt)
- [dump-spaced-type.txt](../artifacts/13/dump-spaced-type.txt)

Capture SHA-256

- `sample.dmp` `1b7ad2ad753b1fe499da675fd8c39bf11df6134d88d6e95148e8396d3b82256f`
