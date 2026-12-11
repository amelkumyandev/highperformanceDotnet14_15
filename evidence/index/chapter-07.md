# Chapter 07 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-7-explain-where-memory-goes)

## Benchmark Result Table 7-1

Copy and native comparison on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-7-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter07)

Archived inputs

- [pinning.csv](../artifacts/07/pinning.csv)

## Diagnostic Result Table 7-1

Array placement verified by static field and SOS.

Match the fixture's static field addresses to the heap segment and SOS object sizes. [Exhibit or displayed values](../tables/diagnostic-7-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter07)

Archived inputs

- [dump.sha256](../artifacts/07/dump.sha256)
- [type.txt](../artifacts/07/type.txt)
- [fields.txt](../artifacts/07/fields.txt)
- [field-addresses.csv](../artifacts/07/field-addresses.csv)
- [heap-map.txt](../artifacts/07/heap-map.txt)
- [ordinary.txt](../artifacts/07/ordinary.txt)
- [pinned.txt](../artifacts/07/pinned.txt)
- [aboveThreshold.txt](../artifacts/07/aboveThreshold.txt)
- [belowThreshold.txt](../artifacts/07/belowThreshold.txt)

## Benchmark Result Table 7-2

Sum 1,024 existing values through a span or a fixed pointer.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-7-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter07)

Archived inputs

- [PointerAccessBenchmarks-report.csv](../artifacts/07/PointerAccessBenchmarks-report.csv)

## Figure 7-1

Actual pinning benchmark report for the two allocation strategies.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-7-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter07)

Archived inputs

- [pinning.csv](../artifacts/07/pinning.csv)

## Figure 7-2

Original trace-reader output for the .NET 11 collection.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-7-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter07)

Archived inputs

- [trace-read.txt](../artifacts/07/trace-read.txt)

Capture SHA-256

- `pinning.dmp` `609e482f4daae09df8d020d7b51e75d3198248bb99f7d3648a0f4834fb39121b`
- `pinning.nettrace` `ed9505fd034667670e2b2b02c1580f741fda4b391904db751f4b509d5ba694a8`

## Figure 7-3

Original SOS field and placement output for .NET 11.0.0.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-7-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter07)

Archived inputs

- [dump.sha256](../artifacts/07/dump.sha256)
- [type.txt](../artifacts/07/type.txt)
- [fields.txt](../artifacts/07/fields.txt)
- [field-addresses.csv](../artifacts/07/field-addresses.csv)
- [heap-map.txt](../artifacts/07/heap-map.txt)
- [ordinary.txt](../artifacts/07/ordinary.txt)
- [pinned.txt](../artifacts/07/pinned.txt)
- [aboveThreshold.txt](../artifacts/07/aboveThreshold.txt)
- [belowThreshold.txt](../artifacts/07/belowThreshold.txt)

Capture SHA-256

- `pinning.dmp` `609e482f4daae09df8d020d7b51e75d3198248bb99f7d3648a0f4834fb39121b`

## Figure 7-4

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-7-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter07)

Archived inputs

- [PointerAccessBenchmarks-report.csv](../artifacts/07/PointerAccessBenchmarks-report.csv)
