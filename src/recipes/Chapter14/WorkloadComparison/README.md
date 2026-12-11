# Chapter 14 concurrency and parallelism comparison

Run on Windows x64 with .NET SDK 11.0.100 and the .NET and ASP.NET Core 11.0.0 shared frameworks. Keep the checkout path short and free of commas. The project targets `net11.0` with C# 15 and locks BenchmarkDotNet 0.16.0-preview.1.

From the checkout root, use a new artifacts directory.

```powershell
& './src/recipes/Chapter14/WorkloadComparison/Run-Comparison.ps1' -Artifacts 'C:\hpnet\ch14-results'
```

The fixture serves 96 deterministic 32 KiB payloads over real HTTP/1.1 on an ephemeral IPv4 loopback port. Kestrel and the client run in the same process. There is no injected service delay. A reused HttpClient permits up to 96 connections in every case. Each operation starts one 96-item batch with a 30-second cancellation deadline and consumes every response.

The I/O suite varies the number of active fetches. The mixed suite uses the same fetches and Brotli quality 7 with a 22-bit window. The staged pipeline uses a channel with eight queue slots in wait mode. Verification checks every HTTP byte, decompression, every indexed result against its baseline, and the configured bounds on HTTP and compression activity.

The two BenchmarkDotNet jobs measure complete batches and managed allocations. The script also runs an instrumented pass on the same workload. It collects completion time from batch release for each item, wall-clock batch time, combined client and server process CPU time, and observed HTTP and compression peaks. The instrumented pass uses four warm-up rounds and 20 recorded rounds per case, rotating case order. Its timestamps and counters are outside the BenchmarkDotNet runs.

[Chapter 14 measured evidence](../../../../evidence/index/chapter-14.md) · [Microsoft's async guidance](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/async-scenarios) · [Microsoft's channel reference](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
