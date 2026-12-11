# Chapter 08 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-8-diagnose-gc-and-memory-pressure)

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
