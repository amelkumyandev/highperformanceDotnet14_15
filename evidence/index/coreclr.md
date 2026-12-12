# Inside CoreCLR evidence

## Dynamic PGO and interface dispatch

The [runnable lab](../../src/recipes/CoreClr/RuntimeLab) targets `net11.0` and C# 15. The first and repeat campaigns both used SDK 11.0.100 and .NET 11.0.0 build 11.0.26.53018 on Windows x64, with concurrent workstation GC. Each campaign ran four cases with three launches per case. The fixture performed 1,024 interface calls per operation and checked a checksum of 526848 for both inputs. Setup constructed the receiver array before timing. [Exact settings and commands](../../REPRODUCE.md#inside-coreclr) · [Fixture](../artifacts/coreclr/fixture.txt) · [Verification](../artifacts/coreclr/verification.json)

Dynamic PGO reduced the measured mean in both receiver mixes in both runs. The means varied between runs. The result concerns one synchronous call site and two controlled type mixes. Read the repeat separately and use the raw launch and iteration measurements for dispersion.

| Evidence | First campaign | Repeat |
| --- | --- | --- |
| Summary CSV | [Report](../artifacts/coreclr/dispatch-first.csv) | [Report](../artifacts/coreclr/dispatch-repeat.csv) |
| BenchmarkDotNet report | [Report](../artifacts/coreclr/dispatch-first.md) | [Report](../artifacts/coreclr/dispatch-repeat.md) |
| Launch and iteration measurements | [CSV](../artifacts/coreclr/dispatch-first-measurements.csv) | [CSV](../artifacts/coreclr/dispatch-repeat-measurements.csv) |
| Tool console capture | [Log](../artifacts/coreclr/dispatch-first-console.txt) | [Log](../artifacts/coreclr/dispatch-repeat-console.txt) |

## Runtime evidence

In the separate disassembly process, the PGO-off final Tier 1 bodies both contained 61 bytes of native instructions. With PGO enabled the Mono capture had 94 bytes and the Mixed capture had 87. Each PGO-on capture shows a MethodTable comparison, inlined addition on the matching path, and an interface fallback. These are observations from particular code versions on this build. The PGO-on bodies are larger despite their lower measured means. [Microsoft RyuJIT design](https://github.com/dotnet/runtime/blob/v11.0.0/docs/design/coreclr/jit/ryujit-overview.md)

| Inspection | Mono | Mixed |
| --- | --- | --- |
| PGO off | [Disassembly](../artifacts/coreclr/jit-mono-0.txt) | [Disassembly](../artifacts/coreclr/jit-mixed-0.txt) |
| PGO on | [Disassembly](../artifacts/coreclr/jit-mono-1.txt) | [Disassembly](../artifacts/coreclr/jit-mixed-1.txt) |

The held Heap dump contained 512 individual owner objects totaling 12,288 shallow bytes, plus their 4,120-byte owner array. SOS found the selected owner through that array and displayed its byte-array field. Its static-variable label beside the array was inconsistent with the fixture, so ownership was checked against the object chain and the explicit root in source. In the second dump from the same process, the exact owner MethodTable returned no instances after the fixture cleared the root and collected Gen 2. A string query in the same analysis served as a positive control. The raw dumps remain local. [Fixture phases](../artifacts/coreclr/held-fixture.txt) · [Held heap analysis](../artifacts/coreclr/heap-held.txt) · [Cleared heap analysis](../artifacts/coreclr/heap-cleared-control.txt) · [Capture commands](../../REPRODUCE.md#verify-the-retaining-root-and-its-release)

## Figures

[BenchmarkDotNet console excerpt](../artifacts/coreclr/benchmark-report.png) · [Tier 1 disassembly excerpt](../artifacts/coreclr/jit-evidence.png) · [SOS output excerpts](../artifacts/coreclr/heap-evidence.png)
