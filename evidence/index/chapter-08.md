# Chapter 08 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-8-diagnose-gc-and-memory-pressure)

## Benchmark Result Table 8-10

Default LOH sweeping and CompactOnce with the same 192 surviving arrays. Seven alternating pairs used SDK 11.0.100, net11.0, C# 15, runtime 11.0.0 build 11.0.26.53018, and Workstation GC on Windows x64. The shared operation forces one blocking Gen 2 collection. Each worker checks every retained byte. The trace reader verifies the GC kind, pause, and address changes against the runtime's movement ranges. [Measured medians](../tables/benchmark-8-10.csv) · [All samples](../artifacts/08/loh/samples.csv) · [Host and toolchain](../artifacts/08/loh/environment.json) · [Reproduction commands](../../REPRODUCE.md#chapter-8-loh-sweeping-and-compaction) · [Measured recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/355deeca478ba0d0921efd0771b617e3b6b23aca/src/recipes/Chapter08/MemoryPressureLab)

The archive contains 14 raw EventPipe traces, the matching worker results, and decoded events.

### Figure 8-12

Default sweeping in round 4. [Screenshot](../artifacts/08/loh/trace-12.png) · [Raw trace](../artifacts/08/loh/loh-default-04.nettrace) · [Decoded events](../artifacts/08/loh/loh-default-04.events.txt) · [Worker output](../artifacts/08/loh/loh-default-04.worker.json)

### Figure 8-13

CompactOnce in round 4. [Screenshot](../artifacts/08/loh/trace-13.png) · [Raw trace](../artifacts/08/loh/loh-compact-once-04.nettrace) · [Decoded events](../artifacts/08/loh/loh-compact-once-04.events.txt) · [Worker output](../artifacts/08/loh/loh-compact-once-04.worker.json)

## Benchmark Result Table 8-1

Allocation burst under three GC heap budgets.

Use one observation per effective heap cap. The 24 MiB time ends at allocation failure. Divide working-set bytes by 1,048,576. [Exhibit or displayed values](../tables/benchmark-8-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter08)

Archived inputs

- [Cap24MiB.txt](../artifacts/08/Cap24MiB.txt)
- [Cap64MiB.txt](../artifacts/08/Cap64MiB.txt)
- [Default.txt](../artifacts/08/Default.txt)

## Benchmark Result Table 8-2

Reference stores and a separate forced Gen 0 collection.

Take the median of three processes per source age for store and separate collection times. [Exhibit or displayed values](../tables/benchmark-8-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter08)

Archived inputs

- [stores-old-1.txt](../artifacts/08/stores-old-1.txt)
- [stores-old-2.txt](../artifacts/08/stores-old-2.txt)
- [stores-old-3.txt](../artifacts/08/stores-old-3.txt)
- [stores-young-1.txt](../artifacts/08/stores-young-1.txt)
- [stores-young-2.txt](../artifacts/08/stores-young-2.txt)
- [stores-young-3.txt](../artifacts/08/stores-young-3.txt)

## Benchmark Result Table 8-3

Owned and pooled buffers on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-8-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter08)

Archived inputs

- [pool.csv](../artifacts/08/pool.csv)

## Benchmark Result Table 8-4

GC flavor and latency policy for 32,768 allocations.

Take the median of five fresh samples per case for time, pause, managed allocation in MiB, and each individual GC counter. [Exhibit or displayed values](../tables/benchmark-8-4.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter08)

Archived inputs

- [gc-modes.json](../artifacts/08/gc-modes.json)

## Benchmark Result Table 8-5

Interactive and admitted NoGCRegion for 2,048 allocations.

Take the median of five fresh samples per case from the 2,048-allocation subgroup. [Exhibit or displayed values](../tables/benchmark-8-5.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter08)

Archived inputs

- [gc-modes.json](../artifacts/08/gc-modes.json)

## Benchmark Result Table 8-6

Induced Server Gen 2 with the same retained graph.

Take the median of seven paired-mode trials using wall, collection, overlap, and suspension intervals from the trace reader. [Exhibit or displayed values](../tables/benchmark-8-6.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b48e3ddc120d570fd7c9f1751a935a8bb26acb77/src/recipes/Chapter08)

Archived inputs

- [samples.csv](../artifacts/08/samples.csv)
- [table.json](../artifacts/08/table.json)
- [trace-sha256.txt](../artifacts/08/trace-sha256.txt)

## Figure 8-1

Trace-reader output for the .NET 11 capped burst and the separate store run.

Separate original capped-burst and reference-store captures. The current heap-budget timings have their own three worker logs. [Exhibit or displayed values](../artifacts/figures/figure-8-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter08)

Archived inputs

- [ceilingtrace.txt](../artifacts/08/ceilingtrace.txt)
- [stores.txt](../artifacts/08/stores.txt)
- [ceiling64-trace-read.txt](../artifacts/08/ceiling64-trace-read.txt)
- [stores-trace-read.txt](../artifacts/08/stores-trace-read.txt)

Capture SHA-256

- `ceiling64.nettrace` `2fed8e9dc3866fd9a0ff842511da496dc92ef5ba685fab11144c65be6904e82d`
- `stores.nettrace` `a8badd9a6cb67d5e88e81b0944a1df0fa21e85743514c83a5a0fdbc51a0e1a47`

## Figure 8-2

SOS type-filtered heap output for the owned fixture.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-8-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter08)

Archived inputs

- [dump.sha256](../artifacts/08/dump.sha256)
- [heap.txt](../artifacts/08/heap.txt)

Capture SHA-256

- `owned.dmp` `31c16f3a9ed6de92f6ff1a91006e2b2550c104d75cadfee53091fc5ce25fe6f6`

## Figure 8-3

SOS heap counts, root path and static-field excerpts for the pooled fixture.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-8-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter08)

Archived inputs

- [dump-pooled-dump.sha256](../artifacts/08/dump-pooled-dump.sha256)
- [dump-pooled-heap.txt](../artifacts/08/dump-pooled-heap.txt)
- [type.txt](../artifacts/08/type.txt)
- [root.txt](../artifacts/08/root.txt)

Capture SHA-256

- `pooled.dmp` `c9758abe5c7e9c6078410f97869a4d160d783ba904f075ccd2f1482a8d260719`

## Figure 8-4

Actual pooling report for owned, pooled and cleared pooled buffers.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-8-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter08)

Archived inputs

- [pool.csv](../artifacts/08/pool.csv)

## Figure 8-5

Actual GC probe output, first of five trials.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-8-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter08)

Archived inputs

- [gc-modes.json](../artifacts/08/gc-modes.json)

## Figure 8-6

Actual GC probe output, first of five trials.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-8-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter08)

Archived inputs

- [gc-modes.json](../artifacts/08/gc-modes.json)

## Figure 8-7

Actual EventPipe trace with Server background GC off, trial 6.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-8-7.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b48e3ddc120d570fd7c9f1751a935a8bb26acb77/src/recipes/Chapter08)

Archived inputs

- [server-gen2-off-06.events.txt](../artifacts/08/server-gen2-off-06.events.txt)
- [samples.csv](../artifacts/08/samples.csv)
- [table.json](../artifacts/08/table.json)
- [trace-sha256.txt](../artifacts/08/trace-sha256.txt)

Capture SHA-256

- `server-gen2-off-06.nettrace` `f1cd4bfe553897b4f4e30490523a37a65924a9bee0de1f9f40ff10c0a7a52b14`

## Figure 8-8

Actual EventPipe trace with Server background GC on, trial 6.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-8-8.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b48e3ddc120d570fd7c9f1751a935a8bb26acb77/src/recipes/Chapter08)

Archived inputs

- [server-gen2-on-06.events.txt](../artifacts/08/server-gen2-on-06.events.txt)
- [samples.csv](../artifacts/08/samples.csv)
- [table.json](../artifacts/08/table.json)
- [trace-sha256.txt](../artifacts/08/trace-sha256.txt)

Capture SHA-256

- `server-gen2-on-06.nettrace` `65bc334e4bf1e426d2455243fa8bf51c64aa599e277f821d92c31c289a2e02d0`

## Benchmark Result Table 8-7

Hot cache reads for nine payload sizes.

Pair ManagedGc and OffHeap rows by PayloadBytes. Read Mean and Allocated from the BenchmarkDotNet export for the DefaultJob Workstation GC run. The export reports managed allocation. [Exhibit or displayed values](../tables/benchmark-8-7.csv) · [Original recipe revision](https://github.com/amelkumyandev/off-heap-memory/tree/6f6c024124d0f39ca6935e467e46f5e35c82fcb7/off-heap%20memory) · [Companion recipe](../../src/recipes/Chapter08/OffHeapStudy/README.md)

Archived inputs

- [archived-hot-reads.csv](../artifacts/off-heap/archived-hot-reads.csv)
- [source-provenance.json](../artifacts/off-heap/source-provenance.json)

## Benchmark Result Table 8-8

Five paired core-harness runs per executed tier.

Match by Repetition within each campaign and tier. Calculate off-heap operations/s divided by managed operations/s, minus one, for each pair. Managed won all ten 1 GiB pairs across both campaigns. At 5 GiB the independent off-heap median was 1.5% higher. Managed won four of five pairs and the paired median change was −4.2%. The replay had insufficient physical memory to admit the 5 GiB tier. [Exhibit or displayed values](../tables/benchmark-8-8.csv) · [Matched-pair data](../artifacts/off-heap/paired-capacity-comparisons.csv) · [Original recipe revision](https://github.com/amelkumyandev/off-heap-memory/tree/6f6c024124d0f39ca6935e467e46f5e35c82fcb7/off-heap%20memory) · [Companion recipe](../../src/recipes/Chapter08/OffHeapStudy/README.md)

Archived inputs

- [original-1gib-children.json](../artifacts/off-heap/original-1gib-children.json)
- [original-1gib-order.json](../artifacts/off-heap/original-1gib-order.json)
- [original-1gib-plan.json](../artifacts/off-heap/original-1gib-plan.json)
- [original-1gib-admission.json](../artifacts/off-heap/original-1gib-admission.json)
- [original-5gib-children.json](../artifacts/off-heap/original-5gib-children.json)
- [original-5gib-order.json](../artifacts/off-heap/original-5gib-order.json)
- [original-5gib-plan.json](../artifacts/off-heap/original-5gib-plan.json)
- [original-5gib-admission.json](../artifacts/off-heap/original-5gib-admission.json)
- [replay-1gib-children.json](../artifacts/off-heap/replay-1gib-children.json)
- [replay-1gib-order.json](../artifacts/off-heap/replay-1gib-order.json)
- [replay-1gib-plan.json](../artifacts/off-heap/replay-1gib-plan.json)
- [replay-1gib-admission.json](../artifacts/off-heap/replay-1gib-admission.json)
- [replay-5gib-admission.json](../artifacts/off-heap/replay-5gib-admission.json)
- [source-provenance.json](../artifacts/off-heap/source-provenance.json)

## Diagnostic Result Table 8-1

Post-workload memory and preload duration.

Use the median of the five children per engine and tier. Convert each byte measure using 1 GiB = 2³⁰ bytes. ManagedHeapBytes reports the last GC snapshot. WorkingSetAfterBytes and PrivateBytesAfter are process metrics. At 5 GiB the off-heap case lowered both metrics in all five pairs, with median paired reductions of 6.5% and 6.9% respectively. [Exhibit or displayed values](../tables/diagnostic-8-1.csv) · [Matched-pair data](../artifacts/off-heap/paired-capacity-comparisons.csv) · [Original recipe revision](https://github.com/amelkumyandev/off-heap-memory/tree/6f6c024124d0f39ca6935e467e46f5e35c82fcb7/off-heap%20memory) · [Companion recipe](../../src/recipes/Chapter08/OffHeapStudy/README.md)

Archived inputs

- [original-1gib-children.json](../artifacts/off-heap/original-1gib-children.json)
- [original-5gib-children.json](../artifacts/off-heap/original-5gib-children.json)
- [replay-1gib-children.json](../artifacts/off-heap/replay-1gib-children.json)

## Figure 8-9

Original paired throughput at the admitted tiers.

Original study graphic. Within each repetition both modes use the same logical dataset and seed. Each bar gives the percent change in operations/s from managed to off-heap for one matched repetition. [Exhibit or displayed values](../artifacts/off-heap/original-paired-throughput.png) · [Original recipe revision](https://github.com/amelkumyandev/off-heap-memory/tree/6f6c024124d0f39ca6935e467e46f5e35c82fcb7/off-heap%20memory) · [Companion recipe](../../src/recipes/Chapter08/OffHeapStudy/README.md)

Archived inputs

- [original-1gib-children.json](../artifacts/off-heap/original-1gib-children.json)
- [original-1gib-order.json](../artifacts/off-heap/original-1gib-order.json)
- [original-5gib-children.json](../artifacts/off-heap/original-5gib-children.json)
- [original-5gib-order.json](../artifacts/off-heap/original-5gib-order.json)

## Figure 8-10

Original 5 GiB post-workload memory accounting.

Original study graphic. Each group shows a different accounting boundary, aggregated as the median of five processes for each engine. [Exhibit or displayed values](../artifacts/off-heap/original-5gib-memory.png) · [Original recipe revision](https://github.com/amelkumyandev/off-heap-memory/tree/6f6c024124d0f39ca6935e467e46f5e35c82fcb7/off-heap%20memory) · [Companion recipe](../../src/recipes/Chapter08/OffHeapStudy/README.md)

Archived inputs

- [original-5gib-children.json](../artifacts/off-heap/original-5gib-children.json)

## Talk recipe evidence

### Benchmark Result Table 8-9

Allocate or rent a 128 KiB payload buffer.

Match method and parameters. Read the measured mean, error and allocation from the native HTML exporter. The archived console lines verify runtime, warmups, iteration counts and child exits. [Exhibit or displayed values](../tables/benchmark-8-9.csv) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter08/PoolingBenchmarks)

[pool-report.html](../artifacts/talk/pool-report.html) · [pool-launches.txt](../artifacts/talk/pool-launches.txt)

### Figure 8-11

Actual BenchmarkDotNet report capture.

Screenshot of the recorded HTML export, cropped to the report. [Exhibit or displayed values](../artifacts/talk/pool-report.png) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter08/PoolingBenchmarks)

[pool-report.html](../artifacts/talk/pool-report.html)

## Server Gen 2 trace acceptance replay

The publication verifier opens all fourteen paired traces. It checks the collection type, suspension windows and traversal overlap, then compares the decoded measurements with the recorded rows. Two separate checks used a scratch copy to show that substituting a genuine trace from the wrong mode or wrong trial is rejected. The archive contains the decoded events and SHA-256 fingerprints of the matching raw captures.

[Replay commands](../../REPRODUCE.md#chapter-8-server-gen-2) · [Trial data](../artifacts/08/content-verified/samples.csv) · [Trace hashes](../artifacts/08/content-verified/trace-sha256.txt) · [Rejection checks](../artifacts/08/content-verified/negative-checks.txt)
