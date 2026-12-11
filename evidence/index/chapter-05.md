# Chapter 05 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-5-design-apis-for-data-references-and-ownership)

## Benchmark Result Table 5-1

Explicit and implicit overload calls on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-5-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [span.csv](../artifacts/05/span.csv)

## Benchmark Result Table 5-2

Building a case-insensitive set.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-5-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [sets.csv](../artifacts/05/sets.csv)

## Benchmark Result Table 5-3

Creating and matching 256 delivery outcomes.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-5-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [unions.csv](../artifacts/05/unions.csv)

## Benchmark Result Table 5-4

Build one batch of 512 equivalent cells on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-5-4.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter05)

Archived inputs

- [RepresentationBenchmarks-report.csv](../artifacts/05/RepresentationBenchmarks-report.csv)

## Figure 5-1

Original analyzer output for borrowed headers.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-5-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [dump.sha256](../artifacts/05/dump.sha256)
- [heap.txt](../artifacts/05/heap.txt)
- [static.txt](../artifacts/05/static.txt)
- [root.txt](../artifacts/05/root.txt)

Capture SHA-256

- `borrow.dmp` `443463ae72ca964483d3a8d6afa822bbfc2650c88fabd295b312d54586199dd3`

## Figure 5-2

Original analyzer output for copied headers.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-5-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [dump-copy-dump.sha256](../artifacts/05/dump-copy-dump.sha256)
- [dump-copy-heap.txt](../artifacts/05/dump-copy-heap.txt)
- [dump-copy-static.txt](../artifacts/05/dump-copy-static.txt)
- [dump-copy-root.txt](../artifacts/05/dump-copy-root.txt)

Capture SHA-256

- `copy.dmp` `f56246a54f6c8067061e7203cf34ce30e0dc2e93ca6b3712a14a377846134cfe`

## Figure 5-3

Actual span and enumerable overload report.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-5-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [span.csv](../artifacts/05/span.csv)

## Figure 5-4

Actual set construction report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-5-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [sets.csv](../artifacts/05/sets.csv)

## Figure 5-5

Actual finite result report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-5-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/src/recipes/Chapter05)

Archived inputs

- [unions.csv](../artifacts/05/unions.csv)

## Figure 5-6

Actual BenchmarkDotNet report on .NET 11.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-5-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter05)

Archived inputs

- [RepresentationBenchmarks-report.csv](../artifacts/05/RepresentationBenchmarks-report.csv)

## Figure 5-7

Actual SOS excerpts for the held class and struct batches.

SOS excerpts compare the held class and struct batches. [Exhibit or displayed values](../artifacts/figures/figure-5-7.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/d7f838e719e81d878701fd94d6043ae777304146/src/recipes/Chapter05)

Archived inputs

- [sos.txt](../artifacts/05/sos.txt)
- [sha256.txt](../artifacts/05/sha256.txt)
- [heap-struct-sos.txt](../artifacts/05/heap-struct-sos.txt)
- [heap-struct-sha256.txt](../artifacts/05/heap-struct-sha256.txt)

Capture SHA-256

- `sample.dmp` `184330b099e91e8d252ff50f200c095c8e2e358b5b1d7f7eaa2337cee4e21d86`
- `sample.dmp` `26331a97d53d25f25fb35255e2dfa97affba3d038b68a0cc6131c0f757d14c89`

## Talk recipe evidence

### Benchmark Result Table 5-5

Copy and borrow equal windows for two read lengths.

Match method and parameters. Read the measured mean, error and allocation from the native HTML exporter. The archived console lines verify runtime, warmups, iteration counts and child exits. [Exhibit or displayed values](../tables/benchmark-5-5.csv) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/0d11a77e79c0eecf77fa9160b2dbc85867328374/src/recipes/Chapter05/DataOwnership)

[span-controlled-report.html](../artifacts/talk/span-controlled-report.html) · [span-controlled-launches.txt](../artifacts/talk/span-controlled-launches.txt) · [span-pilot-report.html](../artifacts/talk/span-pilot-report.html) ([initial source revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter05/DataOwnership))

### Figure 5-8

Actual BenchmarkDotNet report capture.

Screenshot of the recorded HTML export, cropped to the report. [Exhibit or displayed values](../artifacts/talk/span-controlled-report.png) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/0d11a77e79c0eecf77fa9160b2dbc85867328374/src/recipes/Chapter05/DataOwnership)

[span-controlled-report.html](../artifacts/talk/span-controlled-report.html)

### Benchmark Result Table 5-6

Process 10,000 transient values through a typed boundary.

Match method and parameters. Read the measured mean, error and allocation from the native HTML exporter. The archived console lines verify runtime, warmups, iteration counts and child exits. [Exhibit or displayed values](../tables/benchmark-5-6.csv) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter05/DataOwnership)

[values-report.html](../artifacts/talk/values-report.html) · [values-launches.txt](../artifacts/talk/values-launches.txt)

### Figure 5-9

Actual BenchmarkDotNet report capture.

Screenshot of the recorded HTML export, cropped to the report. [Exhibit or displayed values](../artifacts/talk/values-report.png) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter05/DataOwnership)

[values-report.html](../artifacts/talk/values-report.html)
