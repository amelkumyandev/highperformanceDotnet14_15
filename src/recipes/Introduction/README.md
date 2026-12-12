# Introduction listings

Each listing is a standalone console project. The examples use the same code and project settings as the book, with implicit usings and nullable reference types enabled.

| Listing and source | Target framework | C# `LangVersion` | Project and feature settings | Expected output |
| --- | --- | --- | --- | --- |
| 1. [Read a UTF-8 payload from a pipe](net10.0/PipeJson/Program.cs) | `net10.0` | `14.0` | [`PipeJson.csproj`](net10.0/PipeJson/PipeJson.csproj) | `42` |
| 2. [Keep every requested name with LeftJoin](net10.0/LeftJoin/Program.cs) | `net10.0` | `14.0` | [`LeftJoin.csproj`](net10.0/LeftJoin/LeftJoin.csproj) | `cache: 64`<br>`queue: 1` |
| 3. [Enable Runtime Async for one project](net11.0/RuntimeAsync/Program.cs) | `net11.0` | `15.0` | [`RuntimeAsync.csproj`](net11.0/RuntimeAsync/RuntimeAsync.csproj) `Features=runtime-async=on` | `42` |
| 4. [Write JSON Lines and borrow the output buffer](net11.0/JsonLines/Program.cs) | `net11.0` | `15.0` | [`JsonLines.csproj`](net11.0/JsonLines/JsonLines.csproj) | `3`<br>`5` |
| 5. [Keep unmatched names on both sides with FullJoin](net11.0/FullJoin/Program.cs) | `net11.0` | `15.0` | [`FullJoin.csproj`](net11.0/FullJoin/FullJoin.csproj) | `cache / cache`<br>`queue / missing`<br>`missing / worker` |
| 6. [Call a span extension directly on an array](net10.0/SpanExtension/Program.cs) | `net10.0` | `14.0` | [`SpanExtension.csproj`](net10.0/SpanExtension/SpanExtension.csproj) | `16` |
| 7. [Validate in a property and skip a null assignment](net10.0/FieldNull/Program.cs) | `net10.0` | `14.0` | [`FieldNull.csproj`](net10.0/FieldNull/FieldNull.csproj) | `0` |
| 8. [Pass a comparer in a collection expression](net11.0/CollectionArguments/Program.cs) | `net11.0` | `15.0` | [`CollectionArguments.csproj`](net11.0/CollectionArguments/CollectionArguments.csproj) | `1` |
| 9. [Handle union cases and default](net11.0/Union/Program.cs) | `net11.0` | `15.0` | [`Union.csproj`](net11.0/Union/Union.csproj) | `hit 42`, then `uninitialized` |
| 10. [Use a narrow unsafe expression](net11.0/MemorySafety/Program.cs) | `net11.0` | `preview` | [`MemorySafety.csproj`](net11.0/MemorySafety/MemorySafety.csproj) `Features=updated-memory-safety-rules`, `AllowUnsafeBlocks=true` | `42` |

Listing 10 opts into updated memory-safety rules. Enforcement at an assembly boundary depends on the caller's mode. An updated caller honors an updated member's `unsafe` modifier and still requires an unsafe context for a legacy signature with pointer types. A legacy caller can ignore the modifier on an updated pointer-free signature. [Microsoft’s compiler option and compatibility rules](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/language#enable-the-updated-memory-safety-rules)

## Run a listing

Install the SDKs for the listings you want to run. The versions below match the Windows x64 verification. Use the [.NET install scripts](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-install-script) for isolated installations.

| Target | SDK | Runtime |
| --- | --- | --- |
| `net10.0` | `10.0.300` | `10.0.8` |
| `net11.0` | `11.0.100` | `11.0.0` |

From the repository root, enter the listing's project directory before running the CLI so it uses the intended SDK pin. For Listing 1:

```powershell
Set-Location ./src/recipes/Introduction/net10.0/PipeJson
dotnet --version
dotnet restore --locked-mode
dotnet run -c Release --no-restore
```

For the other listings, enter the directory containing the corresponding project in the table. If you installed the SDK in an isolated directory, put that installation first on `PATH` and set `DOTNET_ROOT_X64` to it on Windows x64. The projects pin the runtime and disable roll-forward. Building the repository-wide solution from the root uses the root SDK pin. [SDK selection](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) · [Runtime selection](https://learn.microsoft.com/en-us/dotnet/core/versions/selection)
