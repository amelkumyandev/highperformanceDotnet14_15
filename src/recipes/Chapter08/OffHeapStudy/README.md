# Packed managed and off-heap cache study

This Chapter 8.6 recipe imports the author's binary time-to-live cache experiment. Both hosts implement the same contract. Managed GC stores payloads in packed byte arrays. Off-heap stores payloads in native pages whose lifetime is managed by SafeHandle. Both retain the index and slot metadata in managed memory.

The imported applications, core harness, microbenchmarks, and tests use net10.0 and C# 14. The archived measurement used SDK 10.0.300 and .NET 10.0.8 build 10.0.826.23019 on Windows x64. The HTTP load project's MessagePack dependency is locked to 2.5.303 for the companion build. This patch is outside the measured cache engines and core harness. [Original experiment source](https://github.com/amelkumyandev/off-heap-memory/tree/6f6c024124d0f39ca6935e467e46f5e35c82fcb7/off-heap%20memory) · [Book evidence](../../../../evidence/index/chapter-08.md#benchmark-result-table-8-7)

## Build and verify on .NET 10

Use an isolated x64 SDK 10.0.300 installation that contains .NET and ASP.NET Core 10.0.8. In a new PowerShell 7 window, set `$sdk10` to that installation directory. Use a comma-free checkout when running BenchmarkDotNet. [Microsoft's .NET install script](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-install-script)

```powershell
$env:DOTNET_ROOT = $sdk10
$env:DOTNET_ROOT_X64 = $sdk10
$env:Path = "$sdk10;$env:Path"
$env:DOTNET_ROLL_FORWARD = 'LatestPatch'
Set-Location src/recipes/Chapter08/OffHeapStudy
dotnet --info
dotnet restore ManagedVsOffHeap.sln --locked-mode
dotnet build ManagedVsOffHeap.sln -c Release --no-restore
dotnet test ManagedVsOffHeap.sln -c Release --no-build --no-restore
```

The root verifier runs the same test suite with the archived differential settings of 50 seeds and 20,000 operations per seed. The standalone test command uses the upstream defaults of 100 seeds and 100,000 operations per seed.

## Reproduce the workload

Run the original hot-read and mutation benchmarks after the Release build. The capacity command matches the archived five paired runs per tier. Each child has a ten-second measured window after preload and a 20,000-operation warm-up. The admission check can reject a tier before allocation if the host lacks headroom. [Microsoft's GC fundamentals](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)

```powershell
& ./scripts/run-microbenchmarks.ps1 -NoBuild
& ./scripts/run-capacity.ps1 -DatasetGiB '1,5' -Repetitions 5 -Duration '00:00:10' -NoBuild
```

Each runner creates a new folder under `artifacts/`. The capacity files preserve each child, randomized pair order, exact preload counts, and process snapshots. The original 10, 25, and 50 GiB plans were rejected by admission control. The short pilot supports a local comparison of ownership and accounting boundaries.
