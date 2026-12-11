# Chapter 11 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-11-account-for-cpu-and-memory-limits)

## Benchmark Result Table 11-1

Scan the same telemetry values in two layouts on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-11-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [layout.csv](../artifacts/11/layout.csv)

## Diagnostic Result Table 11-1

Shallow objects inspected after collection.

Read shallow sizes and element counts for the held row array, column holder and five columns. [Exhibit or displayed values](../tables/diagnostic-11-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [dump.sha256](../artifacts/11/dump.sha256)
- [static.txt](../artifacts/11/static.txt)
- [type.txt](../artifacts/11/type.txt)
- [snapshot.txt](../artifacts/11/snapshot.txt)
- [root.txt](../artifacts/11/root.txt)
- [dump-columns-dump.sha256](../artifacts/11/dump-columns-dump.sha256)
- [dump-columns-static.txt](../artifacts/11/dump-columns-static.txt)
- [dump-columns-type.txt](../artifacts/11/dump-columns-type.txt)
- [dump-columns-snapshot.txt](../artifacts/11/dump-columns-snapshot.txt)
- [dump-columns-root.txt](../artifacts/11/dump-columns-root.txt)
- [Values.txt](../artifacts/11/Values.txt)
- [Statuses.txt](../artifacts/11/Statuses.txt)
- [Timestamps.txt](../artifacts/11/Timestamps.txt)
- [SensorIds.txt](../artifacts/11/SensorIds.txt)
- [Sequences.txt](../artifacts/11/Sequences.txt)

## Benchmark Result Table 11-2

Scalar and SIMD checksums on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-11-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [simd.csv](../artifacts/11/simd.csv)

## Figure 11-1

Actual row and column layout report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-11-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [layout.csv](../artifacts/11/layout.csv)

## Figure 11-2

SOS root and row array from the array-of-structs dump.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-11-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [dump.sha256](../artifacts/11/dump.sha256)
- [static.txt](../artifacts/11/static.txt)
- [type.txt](../artifacts/11/type.txt)
- [snapshot.txt](../artifacts/11/snapshot.txt)
- [root.txt](../artifacts/11/root.txt)
- [dump-columns-dump.sha256](../artifacts/11/dump-columns-dump.sha256)
- [dump-columns-static.txt](../artifacts/11/dump-columns-static.txt)
- [dump-columns-type.txt](../artifacts/11/dump-columns-type.txt)
- [dump-columns-snapshot.txt](../artifacts/11/dump-columns-snapshot.txt)
- [dump-columns-root.txt](../artifacts/11/dump-columns-root.txt)
- [Values.txt](../artifacts/11/Values.txt)
- [Statuses.txt](../artifacts/11/Statuses.txt)
- [Timestamps.txt](../artifacts/11/Timestamps.txt)
- [SensorIds.txt](../artifacts/11/SensorIds.txt)
- [Sequences.txt](../artifacts/11/Sequences.txt)

Capture SHA-256

- `rows.dmp` `dc94ab520c136e0031d76b4839ddd90d4a6c586933ce3d87cb9f7cdb73e4b02c`

## Figure 11-3

SOS column holder, field addresses and array sizes from the split-layout dump.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-11-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [dump.sha256](../artifacts/11/dump.sha256)
- [static.txt](../artifacts/11/static.txt)
- [type.txt](../artifacts/11/type.txt)
- [snapshot.txt](../artifacts/11/snapshot.txt)
- [root.txt](../artifacts/11/root.txt)
- [dump-columns-dump.sha256](../artifacts/11/dump-columns-dump.sha256)
- [dump-columns-static.txt](../artifacts/11/dump-columns-static.txt)
- [dump-columns-type.txt](../artifacts/11/dump-columns-type.txt)
- [dump-columns-snapshot.txt](../artifacts/11/dump-columns-snapshot.txt)
- [dump-columns-root.txt](../artifacts/11/dump-columns-root.txt)
- [Values.txt](../artifacts/11/Values.txt)
- [Statuses.txt](../artifacts/11/Statuses.txt)
- [Timestamps.txt](../artifacts/11/Timestamps.txt)
- [SensorIds.txt](../artifacts/11/SensorIds.txt)
- [Sequences.txt](../artifacts/11/Sequences.txt)

Capture SHA-256

- `columns.dmp` `2d2a814e57bdfd1c3e2c57341c4c2663a4c80f73e102ac5ecbd0c606d4026baf`

## Figure 11-4

Actual verifier output and the .NET 11 JIT listing excerpt.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-11-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [verify-portable.txt](../artifacts/11/verify-portable.txt)
- [verify-scalar.txt](../artifacts/11/verify-scalar.txt)
- [verify.txt](../artifacts/11/verify.txt)
- [jit-avx2.txt](../artifacts/11/jit-avx2.txt)

## Figure 11-5

Actual scalar, portable vector, and dispatched checksum report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-11-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [simd.csv](../artifacts/11/simd.csv)

## Figure 11-6

Actual Windows Performance Recorder event-source listing excerpt.

Hardware event availability from WPR. No cache misses were sampled in this command. [Exhibit or displayed values](../artifacts/figures/figure-11-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter11)

Archived inputs

- [pmcsources.txt](../artifacts/11/pmcsources.txt)

## Talk recipe evidence

### Benchmark Result Table 11-3

Field order and sequential array scan.

Match method and parameters. Read the measured mean, error and allocation from the native HTML exporter. The archived console lines verify runtime, warmups, iteration counts and child exits. [Exhibit or displayed values](../tables/benchmark-11-3.csv) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter11/CpuMemoryBenchmarks)

[layout-report.html](../artifacts/talk/layout-report.html) · [layout-launches.txt](../artifacts/talk/layout-launches.txt)

### Figure 11-7

Actual BenchmarkDotNet report capture.

Screenshot of the recorded HTML export, cropped to the report. [Exhibit or displayed values](../artifacts/talk/layout-report.png) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter11/CpuMemoryBenchmarks)

[layout-report.html](../artifacts/talk/layout-report.html)

### Diagnostic Result Table 11-2

Managed element strides for equivalent fields.

The sizes are the values printed by Unsafe.SizeOf<T> in the verification run. They describe contiguous managed array elements. [Exhibit or displayed values](../tables/diagnostic-11-2.csv) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter11/CpuMemoryBenchmarks)

[verify-layout.txt](../artifacts/talk/verify-layout.txt)
