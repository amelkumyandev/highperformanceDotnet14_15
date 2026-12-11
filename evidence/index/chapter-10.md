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
