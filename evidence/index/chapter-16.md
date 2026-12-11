# Chapter 16 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-16-move-data-through-files-sockets-and-pipelines)

## Benchmark Result Table 16-1

Parse 2,048 records through a .NET 11 pipe.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-16-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter16)

Archived inputs

- [PipelineBenchmarks-report.csv](../artifacts/16/PipelineBenchmarks-report.csv)

## Benchmark Result Table 16-2

HTTP/1.1 connection reuse on IPv4 loopback.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-16-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2db28f3674e886eecf9e90cda5db4c7bdab3568a/src/recipes/Chapter16)

Archived inputs

- [ConnectionBenchmarks-report.csv](../artifacts/16/ConnectionBenchmarks-report.csv)

## Benchmark Result Table 16-3

Encode 65,536 bytes with each codec on .NET 11.

Time the encoder through finalization. The separate verifier supplies encoded byte counts and checks decoding. [Exhibit or displayed values](../tables/benchmark-16-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2db28f3674e886eecf9e90cda5db4c7bdab3568a/src/recipes/Chapter16)

Archived inputs

- [CompressionBenchmarks-report.csv](../artifacts/16/CompressionBenchmarks-report.csv)
- [verify.txt](../artifacts/16/verify.txt)

## Figure 16-1

Actual BenchmarkDotNet report for the two pipe readers.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-16-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter16)

Archived inputs

- [PipelineBenchmarks-report.csv](../artifacts/16/PipelineBenchmarks-report.csv)

## Figure 16-2

Actual .NET 11 heap excerpt for the borrowed pipe view.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-16-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2db28f3674e886eecf9e90cda5db4c7bdab3568a/src/recipes/Chapter16)

Archived inputs

- [dump.sha256](../artifacts/16/dump.sha256)
- [static.txt](../artifacts/16/static.txt)
- [type.txt](../artifacts/16/type.txt)

Capture SHA-256

- `sample.dmp` `219d3f947af52389d857f0358bbab85040e5a4106d3cf1e516fdae9b6e9e5b7e`

## Figure 16-3

Actual .NET 11 heap excerpt for the flattened read.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-16-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2db28f3674e886eecf9e90cda5db4c7bdab3568a/src/recipes/Chapter16)

Archived inputs

- [dump-flatten-dump.sha256](../artifacts/16/dump-flatten-dump.sha256)
- [dump-flatten-static.txt](../artifacts/16/dump-flatten-static.txt)
- [dump-flatten-type.txt](../artifacts/16/dump-flatten-type.txt)

Capture SHA-256

- `sample.dmp` `7c1d00f462c969239e68bfcab8fed4aa80e91f7a7c470be5d830a1881f37e6d7`

## Figure 16-4

Actual BenchmarkDotNet report for HTTP/1.1 connection reuse.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-16-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2db28f3674e886eecf9e90cda5db4c7bdab3568a/src/recipes/Chapter16)

Archived inputs

- [ConnectionBenchmarks-report.csv](../artifacts/16/ConnectionBenchmarks-report.csv)

## Figure 16-5

Actual BenchmarkDotNet report for Gzip, Brotli, and Zstandard.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-16-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2db28f3674e886eecf9e90cda5db4c7bdab3568a/src/recipes/Chapter16)

Archived inputs

- [CompressionBenchmarks-report.csv](../artifacts/16/CompressionBenchmarks-report.csv)
- [verify.txt](../artifacts/16/verify.txt)
