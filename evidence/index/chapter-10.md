# Chapter 10 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-10-understand-the-cost-of-a-linq-query)

## Benchmark Result Table 10-1

Membership on the prepared sources on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-10-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [membership.csv](../artifacts/10/membership.csv)

## Benchmark Result Table 10-2

Ordered filter and projection to an array on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-10-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [materialize.csv](../artifacts/10/materialize.csv)

## Diagnostic Result Table 10-1

Shallow objects selected from the two .NET 11 heaps.

Read shallow sizes for the held objects and follow the retained references to the static owner. [Exhibit or displayed values](../tables/diagnostic-10-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [dump.sha256](../artifacts/10/dump.sha256)
- [static.txt](../artifacts/10/static.txt)
- [type.txt](../artifacts/10/type.txt)
- [snapshot.txt](../artifacts/10/snapshot.txt)
- [root.txt](../artifacts/10/root.txt)
- [dump-materialized-dump.sha256](../artifacts/10/dump-materialized-dump.sha256)
- [dump-materialized-static.txt](../artifacts/10/dump-materialized-static.txt)
- [dump-materialized-type.txt](../artifacts/10/dump-materialized-type.txt)
- [dump-materialized-snapshot.txt](../artifacts/10/dump-materialized-snapshot.txt)
- [dump-materialized-root.txt](../artifacts/10/dump-materialized-root.txt)
- [input-address.txt](../artifacts/10/input-address.txt)
- [input-heap.txt](../artifacts/10/input-heap.txt)
- [input-root.txt](../artifacts/10/input-root.txt)
- [input.txt](../artifacts/10/input.txt)

## Benchmark Result Table 10-3

Sequential LINQ and four-way PLINQ scoring on .NET 11.0.0.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-10-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [parallel.csv](../artifacts/10/parallel.csv)

## Figure 10-1

Actual membership benchmark report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-10-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [membership.csv](../artifacts/10/membership.csv)

## Figure 10-2

Actual ordered materialization report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-10-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [materialize.csv](../artifacts/10/materialize.csv)

## Figure 10-3

SOS root, iterator and backing array from the deferred heap.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-10-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [dump.sha256](../artifacts/10/dump.sha256)
- [static.txt](../artifacts/10/static.txt)
- [type.txt](../artifacts/10/type.txt)
- [snapshot.txt](../artifacts/10/snapshot.txt)
- [root.txt](../artifacts/10/root.txt)
- [dump-materialized-dump.sha256](../artifacts/10/dump-materialized-dump.sha256)
- [dump-materialized-static.txt](../artifacts/10/dump-materialized-static.txt)
- [dump-materialized-type.txt](../artifacts/10/dump-materialized-type.txt)
- [dump-materialized-snapshot.txt](../artifacts/10/dump-materialized-snapshot.txt)
- [dump-materialized-root.txt](../artifacts/10/dump-materialized-root.txt)
- [input-address.txt](../artifacts/10/input-address.txt)
- [input-heap.txt](../artifacts/10/input-heap.txt)
- [input-root.txt](../artifacts/10/input-root.txt)
- [input.txt](../artifacts/10/input.txt)

Capture SHA-256

- `deferred.dmp` `9286c8c9e99de00a621266b74cdae6053c71e0b8aa69ff72d39303c5f1d3d256`

## Figure 10-4

SOS root, value array and input type filter from the materialized heap.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-10-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [dump.sha256](../artifacts/10/dump.sha256)
- [static.txt](../artifacts/10/static.txt)
- [type.txt](../artifacts/10/type.txt)
- [snapshot.txt](../artifacts/10/snapshot.txt)
- [root.txt](../artifacts/10/root.txt)
- [dump-materialized-dump.sha256](../artifacts/10/dump-materialized-dump.sha256)
- [dump-materialized-static.txt](../artifacts/10/dump-materialized-static.txt)
- [dump-materialized-type.txt](../artifacts/10/dump-materialized-type.txt)
- [dump-materialized-snapshot.txt](../artifacts/10/dump-materialized-snapshot.txt)
- [dump-materialized-root.txt](../artifacts/10/dump-materialized-root.txt)
- [input-address.txt](../artifacts/10/input-address.txt)
- [input-heap.txt](../artifacts/10/input-heap.txt)
- [input-root.txt](../artifacts/10/input-root.txt)
- [input.txt](../artifacts/10/input.txt)

Capture SHA-256

- `materialized.dmp` `7bac14583d41efaf670f3ac259acbaeb9f30601a4a1d39a2e76f505a318f3ef6`

## Figure 10-5

Actual sequential and parallel scoring report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-10-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter10)

Archived inputs

- [parallel.csv](../artifacts/10/parallel.csv)

## Benchmark Result Table 10-4

The two pass counts use the same 4,096 source readings and 1,024 projected values. The deferred method repeats the projection for each pass. Each materialized method buffers once per measured operation. The independent iterator check verifies early termination and two passes over the saved list. Three launches, four warm-up iterations and ten measured iterations per launch, with a 100 ms iteration target. SDK 11.0.100, .NET 11.0.0 build 11.0.26.53018, C# 15, Windows x64. [Displayed values](../tables/benchmark-10-4.csv) · [Raw CSV](../artifacts/10/loading/report.csv) · [Native report](../artifacts/10/loading/report.html) · [Launch and iteration log](../artifacts/10/loading/launches.txt) · [Verifier output](../artifacts/10/loading/verification.txt) · [Commands](../../REPRODUCE.md#chapter-10-replay-or-materialize-a-projection) · [Measured recipe](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/52f2983daf6bbadf4abb345541698cec5b014b57/src/recipes/Chapter10)

## Figure 10-6

Actual BenchmarkDotNet report for the deferred, list, and array cases. [Screenshot](../artifacts/figures/figure-10-6.png)

## Benchmark Result Table 10-5

Use StreamPrefix as the baseline at each requested size. One operation sums the requested matches from 4,096 readings. Three launches each used four warmups and ten measured iterations with a 100 ms target. Keep the short iterations, multiple modes and outlier handling in mind when comparing means. The observer counts predicate calls outside timing.

[Displayed values](../tables/benchmark-10-5.csv) · [Raw CSV](../artifacts/10/prefix/report.csv) · [Native report](../artifacts/10/prefix/report.html) · [Launches](../artifacts/10/prefix/launches.txt) · [Verification](../artifacts/10/prefix/verification.txt) · [Commands](../../REPRODUCE.md#chapter-10-stop-after-the-requested-matches)

## Figure 10-7

[Screenshot](../artifacts/figures/figure-10-7.png) of the native report above.

SDK 11.0.100, net11.0, C# 15, .NET 11.0.0 build 11.0.26.53018, Windows x64. [Source](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/a7ef10b70f6928936a47da03151876b626e74b68/src/recipes/Chapter10)

## Benchmark Result Table 10-6

[Displayed results](../tables/benchmark-10-6.csv) and [exact commands](../../REPRODUCE.md#chapter-10-investigate-the-cost-of-a-full-prefix) for the [six cases](../../src/recipes/Chapter10/LinqBenchmarks/PrefixCostBenchmarks.cs). Each job used SDK 11.0.100, net11.0, C# 15, .NET 11.0.0 build 11.0.26.53018 on Windows x64 and BenchmarkDotNet 0.16.0-preview.1. Per case there were three launches, four warmups and ten measured iterations per launch with a 100 ms target. All timing runs used default tiering without trace or disassembly switches.

| Run | Native output | Interpretation |
| --- | --- | --- |
| 1 | [CSV](../artifacts/10/cost/report-1.csv), [HTML](../artifacts/10/cost/report-1.html), [log](../artifacts/10/cost/launches-1.txt) | Times in microseconds. |
| 2 | [CSV](../artifacts/10/cost/report-2.csv), [HTML](../artifacts/10/cost/report-2.html), [log](../artifacts/10/cost/launches-2.txt) | Times in nanoseconds. The whole-operation error intervals overlap. |

BuildPrefix took about 2.37 and 2.40 times the respective BuildAll means. The direct array read was cheaper than constructing and reading a Take wrapper. Each arm ran in its own processes. Do not sum the separate means to predict whole-operation time. The final source includes the subsequent diagnostic entry points. The measured methods were unchanged between runs.

## Figure 10-8

[First browser capture](../artifacts/figures/figure-10-8.png) of the native report from run 1.

## Figure 10-9

[Repeat browser capture](../artifacts/figures/figure-10-9.png) of the native report from run 2.

## Benchmark Result Table 10-7

[Summary](../tables/benchmark-10-7.csv) of the [alternating calls](../../src/recipes/Chapter10/LinqBenchmarks/PrefixPairs.cs). [Process 1](../artifacts/10/cost/pairs-1.csv), [process 2](../artifacts/10/cost/pairs-2.csv) and [process 3](../artifacts/10/cost/pairs-3.csv) used the same build and runtime settings as Table 10-6. Each pair compares two batches of 8,192 calls. Each process contains both orders six times. Subtract BufferAll from BufferPrefix within each pair before taking the median. The change of sign in process 2 precludes a universal ranking.

## Prefix diagnostics

Use the [capture commands](../../REPRODUCE.md#capture-and-check-allocation-ticks) and [probe and event reader](../../src/recipes/Chapter10/LinqBenchmarks/PrefixProbe.cs) on the same pinned build. The capture host exposed the runtime directory as V: to keep local account paths out of trace metadata. Use the regular pinned SDK path when reproducing.

- [Counter and sampled types](../artifacts/10/cost/allocations.txt) from [BufferAll](../artifacts/10/cost/BufferAll.nettrace) and [BufferPrefix](../artifacts/10/cost/BufferPrefix.nettrace). Both files have 1,365 ticks in the marked interval with zero reported loss. All ticks in the first named a 48 B iterator even though the operation builds an array. A sampling threshold cannot provide an object census.
- [Direct array builder](../artifacts/10/cost/BufferAll-tier1.txt#L78-L88) and [limited builder](../artifacts/10/cost/BufferPrefix-tier1.txt#L135-L176). These are the optimized parameterless ToArray bodies with blank lines removed. Inspect [full output A](../artifacts/10/cost/BufferAll.asm) and [full output B](../artifacts/10/cost/BufferPrefix.asm) for the other versions. Both show segmented storage and copying. The limited loop also maintains iterator state and checks its remaining count.
- Three additional processes had disassembly enabled. Compare the final Tier1 Consume bodies across [code 1](../artifacts/10/cost/shared-1.asm), [code 2](../artifacts/10/cost/shared-2.asm) and [code 3](../artifacts/10/cost/shared-3.asm). Sizes were 520, 202 and 202 bytes. Keep [record 1](../artifacts/10/cost/shared-1.csv), [record 2](../artifacts/10/cost/shared-2.csv) and [record 3](../artifacts/10/cost/shared-3.csv) separate from the runs without diagnostic switches. These captures cannot identify the code active in a previous process.
