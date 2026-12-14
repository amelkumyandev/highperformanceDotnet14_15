# Chapter 12 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-12-quantify-async-costs-and-threadpool-behavior)

## Benchmark Result Table 12-1

Completion and suspension on .NET 11.0.0 with default lowering.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-12-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [default.csv](../artifacts/12/default.csv)

## Benchmark Result Table 12-2

Completion and suspension on .NET 11.0.0 with Runtime Async preview.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-12-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [optin.csv](../artifacts/12/optin.csv)

## Benchmark Result Table 12-3

Finish the same 128 scores inline or through scheduled work.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-12-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter12)

Archived inputs

- [TaskSchedulingBenchmarks-report.csv](../artifacts/12/TaskSchedulingBenchmarks-report.csv)

## Figure 12-1

Actual default-lowering benchmark report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [default.csv](../artifacts/12/default.csv)

## Figure 12-2

SOS root and payload array while the default .NET 11 operation was pending.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [dump.sha256](../artifacts/12/dump.sha256)
- [heap.txt](../artifacts/12/heap.txt)
- [static.txt](../artifacts/12/static.txt)
- [type.txt](../artifacts/12/type.txt)

Capture SHA-256

- `sample.dmp` `eb8528064ff0ada6e79974b6894432fe330fd95ed53bc8441cb5cf3a54544c09`

## Figure 12-3

SOS confirms a retained completed task and an empty payload type result.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [dump-completed-dump.sha256](../artifacts/12/dump-completed-dump.sha256)
- [dump-completed-heap.txt](../artifacts/12/dump-completed-heap.txt)
- [dump-completed-static.txt](../artifacts/12/dump-completed-static.txt)
- [dump-completed-type.txt](../artifacts/12/dump-completed-type.txt)

Capture SHA-256

- `sample.dmp` `691f435f0d855f91b963d6e3b7cb6de8f124e25239e8d93b238eeb999fbd153a`

## Figure 12-4

Actual queue probe observations and an SOS worker stack excerpt.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [await-1.txt](../artifacts/12/await-1.txt)
- [await-2.txt](../artifacts/12/await-2.txt)
- [await-3.txt](../artifacts/12/await-3.txt)
- [block-1.txt](../artifacts/12/block-1.txt)
- [block-2.txt](../artifacts/12/block-2.txt)
- [block-3.txt](../artifacts/12/block-3.txt)

## Figure 12-5

Actual Runtime Async opt-in benchmark report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [optin.csv](../artifacts/12/optin.csv)

## Figure 12-6

Actual EventPipe verifier phase output from both .NET 11 builds.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [trace-read.txt](../artifacts/12/trace-read.txt)
- [net11-preview-trace-read.txt](../artifacts/12/net11-preview-trace-read.txt)

Capture SHA-256

- `verification.nettrace` `28c7d4b5f361837c0a9f67a2ae786eaa77d94802cdd8094313ae64b6c3d84b57`
- `verification.nettrace` `da9d19887f8312a803d41f783b3aa1d400d544941ef95c2fb22b35c4921d3f5f`

## Figure 12-7

Actual method metadata and resumed live stack excerpts on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-7.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter12)

Archived inputs

- [inspect.txt](../artifacts/12/inspect.txt)
- [net11-preview-inspect.txt](../artifacts/12/net11-preview-inspect.txt)

## Figure 12-8

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-12-8.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter12)

Archived inputs

- [TaskSchedulingBenchmarks-report.csv](../artifacts/12/TaskSchedulingBenchmarks-report.csv)

## Join verification

Both builds use a pending final input to hold the join open. This checks exception identity without depending on which exception await propagates. [Output](../artifacts/12/join.txt) · [Commands](../../REPRODUCE.md#chapter-12-cancel-the-wait-and-observe-the-join)

SDK 11.0.100, net11.0, C# 15, .NET 11.0.0 build 11.0.26.53018, Windows x64. [Source](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/a7ef10b70f6928936a47da03151876b626e74b68/src/recipes/Chapter12)
