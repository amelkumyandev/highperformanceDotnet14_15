# Appendix A evidence

[Evidence index](../../EVIDENCE.md)

[Reproduction and diagnostic commands](../../REPRODUCE.md)

## Benchmark Result Table A-1

Fresh encode-and-decode run on .NET 11.

Match the method and parameter tuple, then read the displayed statistics from that export. Change unit presentation only where the table header specifies it. [Exhibit or displayed values](../tables/benchmark-a-1.csv) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [CodecBenchmarks-report.csv](../artifacts/a/CodecBenchmarks-report.csv)

## Figure A-1

Actual codec report from the verified reproduction.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-a-1.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [CodecBenchmarks-report.csv](../artifacts/a/CodecBenchmarks-report.csv)

## Figure A-2

Actual .NET 11 JSON heap captured during reproduction.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-a-2.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [json-sos.txt](../artifacts/a/json-sos.txt)
- [json-root.txt](../artifacts/a/json-root.txt)
- [json-sha256.txt](../artifacts/a/json-sha256.txt)

Capture SHA-256

- `json.dmp` `66868b86868ab5f3538e1f87b3f320ceee5e1d9c5a20757e87203c5e11718d41`

## Figure A-3

Actual .NET 11 Protobuf heap captured during reproduction.

Archived output for this exhibit. See the corresponding chapter for the capture settings and workload. [Exhibit or displayed values](../artifacts/figures/figure-a-3.png) · [Published recipe revision](https://github.com/amelkumyandev/highperformanceDotnet14_15/tree/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/src/recipes/Chapter21)

Archived inputs

- [protobuf-sos.txt](../artifacts/a/protobuf-sos.txt)
- [protobuf-root.txt](../artifacts/a/protobuf-root.txt)
- [protobuf-sha256.txt](../artifacts/a/protobuf-sha256.txt)

Capture SHA-256

- `protobuf.dmp` `44b6161e14a560e1b7e0da86f2786c7ac383ae068313ac4b05ac1dfb7601c0a4`

## Chapter 14 and Chapter 18 reproduction

The Appendix A commands completed from a fresh public GitHub clone of `d227f4fff078b756976daf2a8110a2948b994ce0` on Windows x64 with SDK 11.0.100, C# 15, and .NET and ASP.NET Core 11.0.0. All benchmark children reported runtime build 11.0.26.53018 and concurrent Workstation GC. The checkout's comparison sources, shared fixtures, and toolchain pins matched the source revisions recorded for the chapter results. [Replay commands](../../REPRODUCE.md#reproduce-the-chapter-14-and-chapter-18-comparisons)

| Workload | Benchmark cases | Successful child launches | Verified output |
| --- | ---: | ---: | --- |
| Chapter 14 HTTP I/O and mixed pipelines | 9 | 27 | 96 valid payloads per case and matching compressed output. The separate instrumented pass recorded 180 batches and 17,280 item observations. |
| Chapter 18 reads and committed batches | 27 | 81 | Expected ordered reads, exact committed values, and zero rows after rollback on LocalDB 17.0.4025.3. |

Every benchmark case completed its three launches, with four warm-up iterations and ten measured iterations per launch. The LocalDB setup script ran against the dedicated Chapter 18 instance, which was already installed. The verification checks the case list, runtime, settings, and completion. The replay records its own timings alongside the published chapter evidence.

- [Verification record and case list](../artifacts/a/ch14-ch18-replay/verification.json)
- [Chapter 14 fixture, exports, logs, and instrumented observations](../artifacts/a/ch14-ch18-replay/chapter14)
- [Chapter 18 fixture, exports, and logs](../artifacts/a/ch14-ch18-replay/chapter18)
