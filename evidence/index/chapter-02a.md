# Chapter 2A evidence

## Dynamic PGO and interface dispatch

The [runnable lab](../../src/recipes/Chapter02A/RuntimeLab) targets `net11.0` and C# 15. The first and repeat campaigns both used SDK 11.0.100 and .NET 11.0.0 build 11.0.26.53018 on Windows x64, with concurrent workstation GC. Each campaign ran four cases with three launches per case. Each operation scored 1,024 values through an interface-typed receiver expression, and setup verified a checksum of 526848 for both inputs. Setup constructed the receiver array before timing. [Exact settings and commands](../../REPRODUCE.md#chapter-2a-inside-coreclr) · [Fixture](../artifacts/02a/fixture.txt) · [Verification](../artifacts/02a/verification.json)

Dynamic PGO reduced the measured mean in both receiver mixes in both runs. The means varied between runs. The result concerns one synchronous call site and two controlled type mixes. Read the repeat separately and use the raw launch and iteration measurements for dispersion.

| Evidence | First campaign | Repeat |
| --- | --- | --- |
| Summary CSV | [Report](../artifacts/02a/dispatch-first.csv) | [Report](../artifacts/02a/dispatch-repeat.csv) |
| BenchmarkDotNet report | [Report](../artifacts/02a/dispatch-first.md) | [Report](../artifacts/02a/dispatch-repeat.md) |
| Launch and iteration measurements | [CSV](../artifacts/02a/dispatch-first-measurements.csv) | [CSV](../artifacts/02a/dispatch-repeat-measurements.csv) |
| Tool console capture | [Log](../artifacts/02a/dispatch-first-console.txt) | [Log](../artifacts/02a/dispatch-repeat-console.txt) |

## Runtime evidence

In the separate disassembly process, the PGO-off final Tier 1 bodies both contained 61 bytes of native instructions. With PGO enabled the Mono capture had 94 bytes and the Mixed capture had 87. Each PGO-on capture shows a MethodTable comparison, inlined addition on the matching path, and an interface fallback. These are observations from particular code versions on this build. The PGO-on bodies are larger despite their lower measured means. [Microsoft RyuJIT design](https://github.com/dotnet/runtime/blob/v11.0.0/docs/design/coreclr/jit/ryujit-overview.md)

| Inspection | Mono | Mixed |
| --- | --- | --- |
| PGO off | [Disassembly](../artifacts/02a/jit-mono-0.txt) | [Disassembly](../artifacts/02a/jit-mixed-0.txt) |
| PGO on | [Disassembly](../artifacts/02a/jit-mono-1.txt) | [Disassembly](../artifacts/02a/jit-mixed-1.txt) |

The held Heap dump contained 512 individual owner objects totaling 12,288 shallow bytes, plus their 4,120-byte owner array. SOS found the selected owner through that array and displayed its byte-array field. Its static-variable label beside the array was inconsistent with the fixture, so ownership was checked against the object chain and the explicit root in source. In the second dump from the same process, the exact owner MethodTable returned no instances after the fixture cleared the root and collected Gen 2. A string query in the same analysis served as a positive control. The raw dumps remain local. [Fixture phases](../artifacts/02a/held-fixture.txt) · [Held heap analysis](../artifacts/02a/heap-held.txt) · [Cleared heap analysis](../artifacts/02a/heap-cleared-control.txt) · [Capture commands](../../REPRODUCE.md#verify-the-retaining-root-and-its-release)

## Figures

[BenchmarkDotNet console excerpt](../artifacts/02a/benchmark-report.png) · [Tier 1 disassembly excerpt](../artifacts/02a/jit-evidence.png) · [SOS output excerpts](../artifacts/02a/heap-evidence.png)

## .NET 11 runtime audit

A fresh checkout of the numbered recipe reproduced both checksums on SDK 11.0.100 and Windows x64 CoreCLR build 11.0.26.53018. All four benchmark cases completed, with 12 process launches and 120 timed workload iterations. The observed means per 1,024-value batch were 1,281.5 ns and 499.0 ns for Mono, and 1,651.8 ns and 667.8 ns for Mixed, in PGO-off and PGO-on order. MemoryDiagnoser reported 0 B per measured batch in all four cases. The original campaigns remain above. [Audit report](../artifacts/02a/dispatch-audit.csv) · [Iterations](../artifacts/02a/dispatch-audit-measurements.csv) · [Run log](../artifacts/02a/dispatch-audit-console.txt) · [Verified capture details](../artifacts/02a/audit-verification.json)

The non-OSR Tier 1 PGO-off body used an indirect call through an interface dispatch cell. That runtime dispatch path can cache a resolved target. With PGO on, the JIT added a type check and inlined arithmetic on its matching path, retaining the interface dispatch cell on a mismatch. The Mixed PGO-on body was 96 bytes in the audit and 87 bytes in the original inspection, with the same guard and fallback mechanism. Each listing describes a particular captured body. [Microsoft CoreCLR virtual stub dispatch design](https://github.com/dotnet/runtime/blob/v11.0.0/docs/design/coreclr/botr/virtual-stub-dispatch.md) · [Audit Mixed PGO off](../artifacts/02a/audit-jit-mixed-0.txt) · [Audit Mixed PGO on](../artifacts/02a/audit-jit-mixed-1.txt)

In both audit dumps, SOS identified the same `CoreClrLab.BufferOwner` MethodTable and reported runtime build 11.0.26.53018. The first dump retained 512 owners through the array. The exact MethodTable search returned no owner addresses after the root was cleared and Gen 2 collected. The second dump returned strings for the positive control. [Runtime and MethodTable in both dumps](../artifacts/02a/audit-heap-runtime-identity.txt) · [Retaining path](../artifacts/02a/audit-heap-held.txt) · [Cleared heap](../artifacts/02a/audit-heap-cleared-control.txt) · [Fixture phases](../artifacts/02a/audit-held-fixture.txt)
