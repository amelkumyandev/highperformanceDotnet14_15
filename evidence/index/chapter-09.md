# Chapter 09 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-9-choose-data-structures-by-access-pattern)

## Benchmark Result Table 9-1

Construction from existing key-value pairs on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-9-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [build.csv](../artifacts/09/build.csv)

## Benchmark Result Table 9-2

Warmed string lookup per probe on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-9-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [lookup.csv](../artifacts/09/lookup.csv)

## Model Output Table 9-1

Estimated probes per published snapshot to offset construction.

Divide the extra frozen build cost in ns by the per-probe saving in ns and round up to a whole probe. [Exhibit or displayed values](../tables/model-9-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [build.csv](../artifacts/09/build.csv)
- [lookup.csv](../artifacts/09/lookup.csv)

## Diagnostic Result Table 9-1

Shallow sizes of the snapshot and its selected arrays.

Read shallow object and field sizes from SOS after matching arrays to their owning snapshot. [Exhibit or displayed values](../tables/diagnostic-9-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [dump.sha256](../artifacts/09/dump.sha256)
- [static.txt](../artifacts/09/static.txt)
- [type.txt](../artifacts/09/type.txt)
- [snapshot.txt](../artifacts/09/snapshot.txt)
- [root.txt](../artifacts/09/root.txt)
- [arrays.json](../artifacts/09/arrays.json)
- [dump-frozen-dump.sha256](../artifacts/09/dump-frozen-dump.sha256)
- [dump-frozen-static.txt](../artifacts/09/dump-frozen-static.txt)
- [dump-frozen-type.txt](../artifacts/09/dump-frozen-type.txt)
- [dump-frozen-snapshot.txt](../artifacts/09/dump-frozen-snapshot.txt)
- [dump-frozen-root.txt](../artifacts/09/dump-frozen-root.txt)
- [dump-frozen-arrays.json](../artifacts/09/dump-frozen-arrays.json)

## Benchmark Result Table 9-3

Apply 8,192 counter updates across 64 keys.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-9-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter09)

Archived inputs

- [CounterCollectionBenchmarks-report.csv](../artifacts/09/CounterCollectionBenchmarks-report.csv)

## Benchmark Result Table 9-4

Enqueue and snapshot 8,192 items.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-9-4.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter09)

Archived inputs

- [ProducerQueueBenchmarks-report.csv](../artifacts/09/ProducerQueueBenchmarks-report.csv)

## Benchmark Result Table 9-5

Check membership for 4,096 case-insensitive probes.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-9-5.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter09)

Archived inputs

- [FrozenSetBenchmarks-report.csv](../artifacts/09/FrozenSetBenchmarks-report.csv)

## Figure 9-1

Actual construction report for all three collection builders.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-9-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [build.csv](../artifacts/09/build.csv)

## Figure 9-2

Actual lookup report for the two collections.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-9-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [lookup.csv](../artifacts/09/lookup.csv)

## Figure 9-3

SOS root and backing-storage output for the dictionary snapshot.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-9-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [dump.sha256](../artifacts/09/dump.sha256)
- [static.txt](../artifacts/09/static.txt)
- [type.txt](../artifacts/09/type.txt)
- [snapshot.txt](../artifacts/09/snapshot.txt)
- [root.txt](../artifacts/09/root.txt)
- [arrays.json](../artifacts/09/arrays.json)
- [dump-frozen-dump.sha256](../artifacts/09/dump-frozen-dump.sha256)
- [dump-frozen-static.txt](../artifacts/09/dump-frozen-static.txt)
- [dump-frozen-type.txt](../artifacts/09/dump-frozen-type.txt)
- [dump-frozen-snapshot.txt](../artifacts/09/dump-frozen-snapshot.txt)
- [dump-frozen-root.txt](../artifacts/09/dump-frozen-root.txt)
- [dump-frozen-arrays.json](../artifacts/09/dump-frozen-arrays.json)

Capture SHA-256

- `dictionary.dmp` `9cb8151e18aad2826d6a1b323f9a2b295325a97a3535ed1faa64319c5729fe37`

## Figure 9-4

SOS root and backing-storage output for the frozen snapshot.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-9-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter09)

Archived inputs

- [dump.sha256](../artifacts/09/dump.sha256)
- [static.txt](../artifacts/09/static.txt)
- [type.txt](../artifacts/09/type.txt)
- [snapshot.txt](../artifacts/09/snapshot.txt)
- [root.txt](../artifacts/09/root.txt)
- [arrays.json](../artifacts/09/arrays.json)
- [dump-frozen-dump.sha256](../artifacts/09/dump-frozen-dump.sha256)
- [dump-frozen-static.txt](../artifacts/09/dump-frozen-static.txt)
- [dump-frozen-type.txt](../artifacts/09/dump-frozen-type.txt)
- [dump-frozen-snapshot.txt](../artifacts/09/dump-frozen-snapshot.txt)
- [dump-frozen-root.txt](../artifacts/09/dump-frozen-root.txt)
- [dump-frozen-arrays.json](../artifacts/09/dump-frozen-arrays.json)

Capture SHA-256

- `frozen.dmp` `ac5b649ff13df7463bfddcebb5edb28c58f4f67625ea21ce345c80c7a6896c75`

## Figure 9-5

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-9-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter09)

Archived inputs

- [CounterCollectionBenchmarks-report.csv](../artifacts/09/CounterCollectionBenchmarks-report.csv)

## Figure 9-6

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-9-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter09)

Archived inputs

- [ProducerQueueBenchmarks-report.csv](../artifacts/09/ProducerQueueBenchmarks-report.csv)

## Figure 9-7

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-9-7.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter09)

Archived inputs

- [FrozenSetBenchmarks-report.csv](../artifacts/09/FrozenSetBenchmarks-report.csv)
