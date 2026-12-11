# Chapter 21 evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../README.md#chapter-21-case-studies-and-decisions-under-load)

## Benchmark Result Table 21-1

Complete a 24-reading SignalR wave under two policies.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-21-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter21)

Archived inputs

- [FeedBenchmarks-report.csv](../artifacts/21/FeedBenchmarks-report.csv)

## Benchmark Result Table 21-2

Encode and decode the same 128 readings.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-21-2.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [CodecBenchmarks-report.csv](../artifacts/21/CodecBenchmarks-report.csv)

## Benchmark Result Table 21-3

Deliver 128 Protobuf records over two streaming paths.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-21-3.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [TransportBenchmarks-report.csv](../artifacts/21/TransportBenchmarks-report.csv)

## Benchmark Result Table 21-4

Find the same late delimiter in two byte buffers.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-21-4.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [SearchBenchmarks-report.csv](../artifacts/21/SearchBenchmarks-report.csv)

## Figure 21-1

Actual intake, RabbitMQ redelivery and slow gRPC verification.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-21-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter21)

Archived inputs

- [chapter21-flow.txt](../artifacts/21/chapter21-flow.txt)
- [chapter21-flow-cancel.txt](../artifacts/21/chapter21-flow-cancel.txt)

## Figure 21-2

Actual BenchmarkDotNet report for the SignalR policies.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-21-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/2bcbf276d3f27373a414bf937a75a2ccbb5a6677/src/recipes/Chapter21)

Archived inputs

- [FeedBenchmarks-report.csv](../artifacts/21/FeedBenchmarks-report.csv)

## Figure 21-3

Actual BenchmarkDotNet report for JSON, Protobuf, and Avro.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-21-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [CodecBenchmarks-report.csv](../artifacts/21/CodecBenchmarks-report.csv)

## Figure 21-4

Actual BenchmarkDotNet report for HTTP/1.1 and gRPC over HTTP/2.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-21-4.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [TransportBenchmarks-report.csv](../artifacts/21/TransportBenchmarks-report.csv)

## Figure 21-5

Actual .NET 11 heap capture for JSON staging.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-21-5.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [heap.txt](../artifacts/21/heap.txt)
- [static.txt](../artifacts/21/static.txt)
- [type.txt](../artifacts/21/type.txt)
- [root.txt](../artifacts/21/root.txt)

Capture SHA-256

- `sample.dmp` `6f6ae94e4563e24d8981cad0aca94d386e993b07ae52014ef9a1bfe7cbe21d21`

## Figure 21-6

Actual .NET 11 heap capture for Protobuf staging.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-21-6.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [dump-protobuf-heap.txt](../artifacts/21/dump-protobuf-heap.txt)
- [dump-protobuf-static.txt](../artifacts/21/dump-protobuf-static.txt)
- [dump-protobuf-type.txt](../artifacts/21/dump-protobuf-type.txt)
- [dump-protobuf-root.txt](../artifacts/21/dump-protobuf-root.txt)

Capture SHA-256

- `sample.dmp` `c7f39d22094cf866691e0b04d2dfb8b0a5b6443f5031cd51586b7c60a165853e`

## Figure 21-7

Actual BenchmarkDotNet report for all four delimiter cases.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-21-7.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [SearchBenchmarks-report.csv](../artifacts/21/SearchBenchmarks-report.csv)
