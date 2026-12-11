# Chapter 03 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-3-follow-c-from-source-to-machine-code)

## Diagnostic Result Table 3-1

Native body sizes in bytes on .NET 11.0.0, Windows x64.

Read emitted native bytes from the named JIT body headers. The lane and tier belong to each captured process. [Exhibit or displayed values](../tables/diagnostic-3-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/7ff3c95cb99b648caf5f6b7cc491f70e685be0f0/src/recipes/Chapter03)

Archived inputs

- [loop-default.txt](../artifacts/03/loop-default.txt)
- [loop-no-tier.txt](../artifacts/03/loop-no-tier.txt)
- [r2r-win-x64-default.txt](../artifacts/03/r2r-win-x64-default.txt)
- [r2r-win-x64-disabled.txt](../artifacts/03/r2r-win-x64-disabled.txt)
- [r2r-win-x64-publish.txt](../artifacts/03/r2r-win-x64-publish.txt)
- [calls-default.txt](../artifacts/03/calls-default.txt)

## Talk recipe evidence

### Benchmark Result Table 3-1

Inlining policy for a million checksum updates.

Match method and parameters. Read the measured mean, error and allocation from the native HTML exporter. The archived console lines verify runtime, warmups, iteration counts and child exits. [Exhibit or displayed values](../tables/benchmark-3-1.csv) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter03/InliningBenchmarks)

[inline-report.html](../artifacts/talk/inline-report.html) · [inline-launches.txt](../artifacts/talk/inline-launches.txt)

### Figure 3-2

Actual BenchmarkDotNet report capture.

Screenshot of the recorded HTML export, cropped to the report. [Exhibit or displayed values](../artifacts/talk/inline-report.png) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter03/InliningBenchmarks)

[inline-report.html](../artifacts/talk/inline-report.html)

### Diagnostic Result Table 3-2

Observed calls to the checksum helper in optimized code.

The runtime produced these FullOpts bodies with tiering disabled in a separate diagnostic run. The timed jobs use default tiering. [Exhibit or displayed values](../tables/diagnostic-3-2.csv) · [Recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/b044b58372a63b688883d10c795102a8b11a3215/src/recipes/Chapter03/InliningBenchmarks)

[inlining-fullopts.txt](../artifacts/talk/inlining-fullopts.txt)
