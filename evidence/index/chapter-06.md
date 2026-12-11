# Chapter 06 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-6-choose-jit-readytorun-or-native-aot)

## Benchmark Result Table 6-1

Publish wall time and payload size.

One publish per mode. Convert bytes to MiB and milliseconds to seconds and round to the displayed precision. [Exhibit or displayed values](../tables/benchmark-6-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter06)

Archived inputs

- [publish.csv](../artifacts/06/publish.csv)
- [pe-checks.csv](../artifacts/06/pe-checks.csv)

## Benchmark Result Table 6-2

Median process results on .NET 11.

Take the median of eight process launches per mode. Scale working-set bytes by 1,048,576. [Exhibit or displayed values](../tables/benchmark-6-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter06)

Archived inputs

- [launches.csv](../artifacts/06/launches.csv)
- [launches.txt](../artifacts/06/launches.txt)

## Figure 6-1

Original analyzer output for the SCD-JIT worker.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-6-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter06)

Archived inputs

- [dump.sha256](../artifacts/06/dump.sha256)
- [heap.txt](../artifacts/06/heap.txt)
- [static.txt](../artifacts/06/static.txt)
- [root.txt](../artifacts/06/root.txt)

Capture SHA-256

- `worker.dmp` `f129b2ca690e7387cae5cb92f7213bcfb43fc5bfd539b6d6007e2c5441c6e3ac`

## Figure 6-2

Original analyzer output for the SCD-R2R worker.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-6-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter06)

Archived inputs

- [dump-scd-r2r-dump.sha256](../artifacts/06/dump-scd-r2r-dump.sha256)
- [dump-scd-r2r-heap.txt](../artifacts/06/dump-scd-r2r-heap.txt)
- [dump-scd-r2r-static.txt](../artifacts/06/dump-scd-r2r-static.txt)
- [dump-scd-r2r-root.txt](../artifacts/06/dump-scd-r2r-root.txt)

Capture SHA-256

- `worker.dmp` `c8e7a48b7d74d14a8a5fff74bdef8235e03f3d2a33d86901a1ad028579e5f3ec`

## Figure 6-3

Actual deployment runner output for the four configurations.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-6-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter06)

Archived inputs

- [launches.csv](../artifacts/06/launches.csv)
- [launches.txt](../artifacts/06/launches.txt)
