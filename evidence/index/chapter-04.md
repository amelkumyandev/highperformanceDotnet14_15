# Chapter 04 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-4-revisit-the-cost-of-abstraction)

## Benchmark Result Table 4-1

Array iteration, two passes per operation.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-4-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter04)

Archived inputs

- [array.csv](../artifacts/04/array.csv)

## Benchmark Result Table 4-2

Interface and readonly calls.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-4-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter04)

Archived inputs

- [boxing.csv](../artifacts/04/boxing.csv)

## Benchmark Result Table 4-3

Local and field-retained charge.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-4-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter04)

Archived inputs

- [escape.csv](../artifacts/04/escape.csv)

## Figure 4-1

Actual array iteration report on .NET 11.0.0.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-4-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter04)

Archived inputs

- [array.csv](../artifacts/04/array.csv)

## Figure 4-2

Actual interface and readonly calls report on .NET 11.0.0.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-4-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter04)

Archived inputs

- [boxing.csv](../artifacts/04/boxing.csv)

## Figure 4-3

Heap statistics, root path, and static field from the collected dump.

The displayed capture preserves the SOS lines and redacts local paths. [Figure](../artifacts/figures/figure-4-3.png) · [SOS transcript](../artifacts/figures/figure-4-3.txt) · [Replay](../../REPRODUCE.md#chapter-4-heap-root) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter04)

Archived inputs

- [dumpheap-stat.txt](../artifacts/04/dumpheap-stat.txt)
- [gcroot.txt](../artifacts/04/gcroot.txt)
- [dump-retention-class.txt](../artifacts/04/dump-retention-class.txt)
- [retention-dump.sha256](../artifacts/04/retention-dump.sha256)

Capture SHA-256

- `retention-sample.dmp` `61534696b80943dc55809bcb11a9a4c55a1f76a303da09abf25945fcea602e68`

## Figure 4-4

Actual local and field-retained charge report on .NET 11.0.0.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-4-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter04)

Archived inputs

- [escape.csv](../artifacts/04/escape.csv)
