# High Performance .NET

Companion projects for *High Performance .NET: Recipes and Thoughts for .NET 10, 11, and C# 14, 15* by Armen Melkumyan.

Open `HighPerformanceDotNet.slnx` in your IDE or build the full solution with SDK 11.0.100. The main recipe projects target net11.0 and request runtime 11.0.0. The 14 imported projects for Chapter 8's off-heap study target net10.0 and keep the original C# 14 settings. The projects use checked-in NuGet lock files. [SDK selection](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) · [NuGet lock files](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files#locking-dependencies) · [Runtime selection](https://learn.microsoft.com/en-us/dotnet/core/versions/selection)

The [ten introduction listings](src/recipes/Introduction/README.md) include runnable source, the exact .NET and C# settings, and expected output for each example.
The [commands from the book](LISTING-COMMANDS.md) collect listing-specific commands and configuration alongside their companion projects.

Use the [reproduction guide](REPRODUCE.md) for the pinned toolchain, benchmark and heap commands, and the chapter-by-chapter command index.
The [community talk comparisons](REPRODUCE.md#replay-the-community-talk-comparisons) cover inlining, array windows, transient records, large shared rentals, and sequential field order.
Use the [artifact walkthrough](READ-ARTIFACTS.md) to read the GC timeline, request trace, heap, and SQL plan examples.
Find each result by its label in the [evidence index](EVIDENCE.md).
The [GC, representation, and threading comparisons](#gc-representation-and-threading-comparisons) run additional cases for Chapters 5, 7, 8, 9, 12, and 14.

```powershell
pwsh -NoProfile -File ./Verify.ps1
```

On Windows x64, the verifier uses PowerShell 7, runs a locked restore and Release build, then checks the recipes and evidence hashes. The report records passes, failures, and specific missing prerequisites. Use `-DotNet PATH` for an isolated .NET 11 SDK and `-OffHeapDotNet PATH` for the study's isolated SDK 10.0.300. Run with `-RequireAll` to treat skipped checks as a failed verification. For a four-case .NET 11 BenchmarkDotNet smoke run, add `-BenchmarkSmoke` from a comma-free checkout. Each chapter gives the settings for its timing jobs.

```sh
dotnet restore HighPerformanceDotNet.slnx --locked-mode
dotnet build HighPerformanceDotNet.slnx -c Release --no-restore
```

When intentionally changing a package, regenerate and review the lock files with `dotnet restore HighPerformanceDotNet.slnx --use-lock-file --force-evaluate -p:RestoreLockedMode=false`, then run the verifier again. [NuGet locked mode](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-restore#options)

## Chapter 1. Decide What Performance Means for the System

The operating budget worksheet counts every distinct event that becomes durable during the 10-second window for goodput. Deadline compliance follows the distinct valid events first offered during that window until their own deadlines, including deadlines after the window closes. An initial send plus three retries is four attempts for the same event ID. [Microsoft’s retry pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/retry)

```sh
dotnet run --project src/recipes/Chapter01/OperatingBudget -c Release
dotnet run --project src/recipes/Chapter01/OperatingBudget -c Release -- --more-completions
```

The second invocation changes the durable completion count in the window from 7,950 to 8,050. It holds the offered cohort of 8,000 events and the 7,920 on-time outcomes fixed. The CPU inputs are illustrative. For a live comparison, sum the changes in the process CPU metric’s user and system modes over the observation window, and sample its working set separately. [Microsoft’s .NET runtime metrics](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/built-in-metrics-runtime)

The queueing model compares a client that submits after each completion with one that submits at fixed intervals. It uses simulated time and reports how much work finishes by the cutoff and how long requests take after the queue drains.

```sh
dotnet run --project src/recipes/Chapter01/QueueModel -c Release
dotnet run --project src/recipes/Chapter01/QueueModel -c Release -- --fixed-15
```

The second run sets the fixed arrival interval to 15 milliseconds, which matches the worker’s service time.

Run these deterministic exercises with SDK 11.0.100, targeting net11.0 with C# 15 and runtime 11.0.0. Their output describes the model and its input values.

## Chapter 2. Build Experiments That Survive Repetition

`FieldParsingBenchmarks` compares substring and span parsing of the same fixed-width field. Setup checks each parsed ID against the generated value and verifies the total and edge cases. The package version is pinned to the prerelease used by the [.NET team’s .NET 11 performance article](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-11/).

```sh
dotnet run --project src/recipes/Chapter02/FieldParsingBenchmarks -c Release -- --verify
dotnet run --project src/recipes/Chapter02/FieldParsingBenchmarks -c Release -- --filter "*" --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 200
```

Keep the report and log under `BenchmarkDotNet.Artifacts` with the results.

Each `StartupProbe` parent measures five fresh children up to a readiness marker, then measures one warm batch. Save five parent logs to reproduce the chapter’s 25 readiness samples and five warm batches. Each log includes its parent PID. The operating-system caches are left in place. [Microsoft’s Stopwatch frequency reference](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch.frequency?view=net-11.0)

```powershell
dotnet build src/recipes/Chapter02/StartupProbe -c Release
$probe = 'src/recipes/Chapter02/StartupProbe/bin/Release/net11.0/StartupProbe.dll'
$runs = Join-Path $env:TEMP ('startup-' + (New-Guid).ToString('N'))
New-Item -ItemType Directory -Path $runs | Out-Null
foreach ($group in 1..5) {
  dotnet exec --fx-version 11.0.0 $probe |
    Tee-Object -FilePath "$runs/parent-$group.txt"
  if ($LASTEXITCODE -ne 0) { throw "Startup group $group failed." }
}
```

Both projects target net11.0. The book used SDK 11.0.100, C# 15 and runtime 11.0.0 for substring versus span and for the startup probe.

## Chapter 2A. Inside CoreCLR

The [RuntimeLab](src/recipes/Chapter02A/RuntimeLab) accompanies Chapter 2A. It targets `net11.0` and C# 15. Use SDK 11.0.100 and runtime 11.0.0. The captured run used Windows x64 CoreCLR build 11.0.26.53018. The fixture verifies the same checksum for its single-type and alternating-type receiver mixes. [Replay the benchmarks and heap diagnostics](REPRODUCE.md#chapter-2a-inside-coreclr) · [Measured evidence](evidence/index/chapter-02a.md)

## Chapter 3. Follow C# From Source to Machine Code

`IlAndMetadata` reads the IL of a small generic array access, resolves its element type token, and checks the result with both value and reference types.

```sh
dotnet run --project src/recipes/Chapter03/IlAndMetadata -c Release
dotnet run --project src/recipes/Chapter03/IlAndMetadata -c Release -- --verify-unload
```

The unload probe loads the sample into a collectible context, requests unloading, and uses a weak reference to check that the context became unreachable after collection. [Microsoft’s assembly unloadability guide](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)

`TieringAudit` checks the sum of a deterministic batch of payload sizes. `loop` makes one long call so you can look for on-stack replacement. `calls` makes repeated short calls so you can compare the code versions produced during that process lifetime.

Run this capture in a fresh PowerShell session from the repository root. Keep the emitted headers with the logs.

```powershell
$project = 'src/recipes/Chapter03/TieringAudit'
dotnet build $project -c Release
$env:DOTNET_JitDisasm = 'PacketAccounting:SumPayloadBytes'
dotnet run --project $project -c Release --no-build -- loop > tiered.log
dotnet run --project $project -c Release --no-build -- calls > calls.log
$env:DOTNET_TieredCompilation = '0'
dotnet run --project $project -c Release --no-build -- loop > fullopts.log
Remove-Item Env:DOTNET_JitDisasm, Env:DOTNET_TieredCompilation
```

Both projects target net11.0. Use SDK 11.0.100, C# 15 and runtime 11.0.0 to reproduce the diagnostic. Compare the default tiered, tiering-disabled, and ReadyToRun settings on this target.

## Chapter 4. Revisit the Cost of Abstraction

`AbstractionBenchmarks` checks and measures array iteration across receiver types, boxed and constrained value calls, readonly receivers, and a local versus retained reference. Each benchmark checks its expected result during setup.

```powershell
$project = 'src/recipes/Chapter04/AbstractionBenchmarks'
dotnet run --project $project -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
dotnet run --project $project -c Release -- --inspect
```

Run the timed methods on net11.0 with SDK 11.0.100, C# 15 and runtime 11.0.0. Keep the job settings and the original CSV and HTML reports.

To reproduce the separate heap investigation, run `dotnet run --project $project -c Release -- --retain-boxes` and leave the sample waiting. Install Microsoft’s `dotnet-dump` and use the process ID printed by the sample. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```powershell
$samplePid = Read-Host 'Enter the PID printed by the sample'
dotnet-dump collect -p $samplePid --type Heap -o chapter04.dmp
dotnet-dump analyze chapter04.dmp
```

Enter `dumpheap -stat -type Chapter04Reading` and `dumpheap -short -type Chapter04Reading` at the analyzer prompt. Run `gcroot` with an address from the second command. Exit the analyzer, then press Enter in the waiting sample.

## Chapter 5. Design APIs for Data, References, and Ownership

`SpanMigration` compares calls that explicitly select the enumerable or span overload with the implicit receiver on .NET 11. Inspection resolves the selected methods from IL and passes a null array through the same implicit receiver syntax. Inspect all three language versions on the same target. C# 13 selects the enumerable overload, which throws for a null array in this example. C# 14 and 15 select the span overload and return zero for the resulting empty span. If your API distinguishes null from empty, check for null before converting to a span. [Microsoft’s overload resolution compatibility note](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/10.0/csharp-overload-resolution)

```powershell
$span = 'src/recipes/Chapter05/SpanMigration'
dotnet run --project $span -c Release -p:LangVersion=13.0 -- --inspect
dotnet run --project $span -c Release -p:LangVersion=14.0 -- --inspect
dotnet run --project $span -c Release -p:LangVersion=15.0 -- --inspect
dotnet run --project $span -c Release -p:LangVersion=15.0 -- --filter "*" --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
```

`DataOwnership` targets .NET 11 and uses C# 15 collection expression arguments and unions. Its setup validates set membership, comparers and result checksums. The inspection mode also prints the capacities actually used by the sets.

```powershell
$ownership = 'src/recipes/Chapter05/DataOwnership'
dotnet run --project $ownership -c Release -- --inspect
dotnet run --project $ownership -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
```

For the separate heap comparison, run each mode and leave the process waiting while you collect its dump. Use the printed PID and a separate filename for each dump. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```powershell
dotnet run --project $ownership -c Release -- --retain borrow
dotnet run --project $ownership -c Release -- --retain copy
```

In a second terminal, run `dotnet-dump collect -p <PID> --type Heap -o <file>` with the PID and filename filled in. Use `dotnet-dump analyze <file>`, then `dumpheap -stat -type Chapter05Cell[]` and `dumpheap -short -type Chapter05Cell[]`. Use `gcroot` with a listed object address. Exit the analyzer, then press Enter in the sample.

## Chapter 6. Choose JIT, ReadyToRun, or Native AOT

`DeploymentWorker` deserializes and totals a small source-generated JSON batch. `DeploymentBenchmarks` starts the actual published executables, checks their results, rotates the run order, and verifies the .NET 11 servicing build before exporting any results. The per-launch CSV records that identity alongside the timings. A fresh process can use the host's existing filesystem cache.

On Windows x64, install SDK 11.0.100 into an isolated directory as shown in the reproduction guide. Native AOT requires the supported Visual Studio C++ workload and Windows SDK. The script creates a fresh output folder and checks .NET 11.0.0 build 11.0.26.53018. It pins the framework-dependent apphost to that SDK's shared runtime for the experiment. Self-contained JIT, ReadyToRun, and Native AOT use their published runtime components. [Microsoft’s Native AOT prerequisites](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/) · [Microsoft’s runtime selection reference](https://learn.microsoft.com/en-us/dotnet/core/versions/selection)

```powershell
$dotnetRoot = $env:DOTNET_ROOT_X64  # Directory of the isolated SDK from REPRODUCE.md
$destination = Join-Path $env:TEMP ('hpnet-deployment-' + (New-Guid).ToString('N'))
& ./src/recipes/Chapter06/Measure-Deployments.ps1 `
  -DotNetRoot $dotnetRoot -Output $destination -Rounds 8
```

For a separate managed heap capture, start the `SCD-JIT` or `SCD-R2R` worker executable and enter `FIRST` after `READY`. Enter `HOLD` after `FIRST 528`. In a second terminal, use the printed PID with `dotnet-dump collect -p PID --type Heap -o deployment.dmp`, substituting the actual numeric PID. In `dotnet-dump analyze deployment.dmp`, run `name2ee DeploymentWorker.dll DeploymentWorker`, then `dumpclass` with its reported method-table address. Use the address in the `latest` field with `dumpobj` and `gcroot` to check the four-item array. Enter `EXIT` in the worker after the capture. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 7. Explain Where Memory Goes

`PinningBenchmarks` compares an ordinary allocation pinned during a synchronous native call with a directly pinned allocation. Both cases allocate, copy, and compare the same number of bytes. The native comparator is Windows x64 Universal CRT `memcmp`, so run the worker on Windows x64. Use SDK 11.0.100 and runtime 11.0.0 for both pinning strategies.

```powershell
$sample = 'src/recipes/Chapter07/PinningBenchmarks'
$reader = 'src/recipes/Chapter07/PinningTraceReader'
dotnet run --project $sample -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
```

For the separate collection trace, install Microsoft `dotnet-trace`. Build the sample and point the trace collector at the built worker. The trace reader displays only the interval between the sample’s markers. [Microsoft’s dotnet-trace guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-trace)

```powershell
dotnet build $sample -c Release
$worker = "$sample/bin/Release/net11.0/PinningBenchmarks.dll"
$capture = Join-Path $env:TEMP 'chapter07-pinning.nettrace'
dotnet-trace collect --output $capture --show-child-io `
  --providers 'Microsoft-Windows-DotNETRuntime:0x3:5,Chapter07-Pinning:0xFFFFFFFFFFFFFFFF:4' `
  -- dotnet $worker --trace
dotnet run --project $reader -c Release -- $capture
```

For a separate managed heap capture, run `dotnet run --project $sample -c Release -- --hold` and leave the worker waiting. Collect the heap with `dotnet-dump collect -p PID --type Heap -o pinning.dmp` using the printed PID. In the analyzer, run `name2ee PinningBenchmarks.dll PinningProbe` and pass the reported method table to `dumpclass`. Run `dumpobj` and `gcwhere` on the array addresses in the four static fields. Press Enter in the sample when the capture is complete. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 8. Diagnose GC and Memory Pressure

`MemoryPressureLab` runs an allocation burst against a fixed-size ring and compares the cost of stores to an older reference array with the time of a separate collection. Both projects target net11.0. Use SDK 11.0.100 and runtime 11.0.0 across heap budgets, source ages, and pooling strategies.

[Reproduce the LOH sweep and CompactOnce comparison](REPRODUCE.md#chapter-8-loh-sweeping-and-compaction). The same alternating live and dead buffers feed both blocking Gen 2 collections. The trace reader matches survivor address changes against the runtime's movement ranges.

Run the following in PowerShell 7. The driver starts a fresh sample process per limit, clears inherited GC overrides and checks the effective cap and GC flavor. The 24 MiB case reports elapsed time to allocation failure when it cannot finish. [Microsoft’s GC configuration reference](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/garbage-collector#heap-hard-limit)

```powershell
$lab = 'src/recipes/Chapter08/MemoryPressureLab'
dotnet build $lab -c Release
$app = "$lab/bin/Release/net11.0/MemoryPressureLab.dll"
$runs = Join-Path $env:TEMP ('gc-ceilings-' + (New-Guid).ToString('N'))
& "$lab/Compare-Ceilings.ps1" -Dll $app -Output $runs
dotnet $app --stores old
dotnet $app --stores young
```

For the separate collection trace, install Microsoft `dotnet-trace`. The reader pairs suspension and restart events inside the sample's phase markers. [Microsoft’s dotnet-trace guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-trace)

```powershell
$trace = Join-Path $env:TEMP 'chapter08-stores.nettrace'
dotnet-trace collect --output $trace --show-child-io `
  --providers 'Microsoft-Windows-DotNETRuntime:0x1:5,Chapter08-Memory:0xFFFFFFFFFFFFFFFF:4' `
  -- dotnet $app --stores young
dotnet $app --read-trace $trace
```

### Server Gen 2 with background GC off and on

Use PowerShell 7, the x64 .NET 11.0.100 SDK with the .NET 11.0.0 runtime, and a host with at least four logical processors. This experiment uses the same warmed reference graph and checksummed traversal in both cases. The baseline disables background GC. The other case enables it. Each process requests a nonblocking Gen 2 collection, and the reader verifies the collection type from the trace. The script alternates case order and writes the raw `.nettrace` files, decoded events, worker settings, and `samples.csv` to a new output directory. [Microsoft’s background GC reference](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/background-gc) · [Microsoft’s GC events reference](https://learn.microsoft.com/en-us/dotnet/fundamentals/diagnostics/runtime-garbage-collection-events)

```powershell
$lab = 'src/recipes/Chapter08/MemoryPressureLab'
$tools = Join-Path $env:TEMP 'chapter08-gen2-tools'
dotnet tool install dotnet-trace --version 10.0.750501 --tool-path $tools --allow-roll-forward
dotnet build $lab -c Release -p:LangVersion=15.0
$app = "$lab/bin/Release/net11.0/MemoryPressureLab.dll"
$output = Join-Path $env:TEMP ('chapter08-gen2-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
& "$lab/Compare-ServerGen2.ps1" -Dll $app -Output $output `
  -DotNet (Get-Command dotnet).Source -TraceTool "$tools/dotnet-trace.exe" -Repeats 7
```

Both cases use `DOTNET_gcServer=1`, `DOTNET_PROCESSOR_COUNT=4`, `DOTNET_GCHeapCount=4`, `DOTNET_GCDynamicAdaptationMode=0`, and `GCLatencyMode.Interactive`. The baseline sets `DOTNET_gcConcurrent=0`. The background case sets `DOTNET_gcConcurrent=1`. `GcMs` measures `GCStart` through `GCStop`. `PauseMs` sums complete runtime suspension windows. `OverlapMs` is the intersection of the collection and traversal intervals. These are durations for an induced collection in a traced workload. [Microsoft’s GC configuration reference](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/garbage-collector) · [Microsoft’s `GC.Collect` reference](https://learn.microsoft.com/en-us/dotnet/api/system.gc.collect?view=net-11.0)

`PoolingBenchmarks` compares owned, pooled, and cleared pooled arrays. Setup validates that all three return the same checksum. Keep the original BenchmarkDotNet reports with your results.

```powershell
$bench = 'src/recipes/Chapter08/PoolingBenchmarks'
dotnet run --project $bench -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
```

To inspect retained arrays, run `dotnet run --project $bench -c Release -- --hold owned` and then repeat with `--hold pooled`. For each waiting sample, use its printed PID with `dotnet-dump collect -p PID --type Heap -o FILE`, substituting the actual PID and a different filename for each mode. In `dotnet-dump analyze FILE`, use `dumpheap -stat -type Chapter08Cell[]` and select the exact `Chapter08Cell[]` method table if similarly named types appear. Use `dumpheap -short -mt METHOD_TABLE` to get the object addresses, then `gcroot -nostacks OBJECT_ADDRESS` to inspect the pool root. Press Enter in the sample to exit after capture. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

### Packed managed and off-heap cache study

Chapter 8.6 compares two implementations of the same binary time-to-live cache. One uses packed managed arrays and the other uses native payload pages. The study keeps its original .NET 10.0.8 runtime and C# 14. Both API hosts, the load and microbenchmark harnesses, and the tests are included in the solution. [Run the study](src/recipes/Chapter08/OffHeapStudy/README.md) · [Study evidence](evidence/index/chapter-08.md#benchmark-result-table-8-7)

## Chapter 9. Choose Data Structures by Access Pattern

`CollectionBenchmarks` compares pre-sized and growing dictionaries with a frozen dictionary built from the same input. The lookup job measures warmed, single-threaded string probes. The verification mode checks each expected hit and value through string and span lookups and verifies duplicate and empty input behavior. Use SDK 11.0.100 and runtime 11.0.0 for all collection cases.

```powershell
$bench = 'src/recipes/Chapter09/CollectionBenchmarks'
dotnet run --project $bench -c Release -- --verify
dotnet run --project $bench -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

To inspect a retained snapshot, run `dotnet run --project $bench -c Release -- --hold dictionary`. In another terminal, use the sample's printed PID with `dotnet-dump collect -p PID --type Heap -o dictionary.dmp`. Repeat with `--hold frozen` and write to `frozen.dmp`. Press Enter in each sample after capture. Open each dump with `dotnet-dump analyze FILE` and run the following commands, substituting the reported method table and object address. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```text
name2ee CollectionBenchmarks.dll SnapshotProbe
dumpclass METHOD_TABLE
dumpobj RETAINED_ADDRESS
gcroot -nostacks RETAINED_ADDRESS
```

Use the `retained` field's value as the snapshot address. To inspect storage, run `dumpobj` on the backing array addresses shown in the snapshot fields. A value-type field can be inspected with `dumpvc` using its method table and address. Field names and concrete frozen dictionary types vary with the runtime and the input keys.

## Chapter 10. Understand the Cost of a LINQ Query

`LinqBenchmarks` compares membership on a list and a projected array, two ways to materialize the same ordered projection, and sequential LINQ versus four-way PLINQ for two amounts of work per item. The verification mode also checks deferred replay, ordered PLINQ results, and cancellation. Use SDK 11.0.100 and runtime 11.0.0 for all membership, materialization and scoring cases.

```powershell
$bench = 'src/recipes/Chapter10/LinqBenchmarks'
dotnet run --project $bench -c Release -- --verify
dotnet run --project $bench -c Release -- `
  --filter "*MembershipBenchmarks*" "*MaterializationBenchmarks*" "*ParallelBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

The [enumeration and materialization lab](REPRODUCE.md#chapter-10-replay-or-materialize-a-projection) compares one and four passes, and verifies when the underlying iterator is read.

For the separate heap exercise, start `dotnet run --project $bench -c Release -- --hold deferred`. Collect a heap dump from the PID printed by the waiting process with `dotnet-dump collect -p PID --type Heap -o deferred.dmp`. Repeat using `--hold materialized` and write to `materialized.dmp`. Press Enter in each sample after capture. Open each dump with `dotnet-dump analyze FILE`. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```text
name2ee LinqBenchmarks.dll PipelineProbe
dumpclass METHOD_TABLE
dumpobj RETAINED_ADDRESS
gcroot -nostacks RETAINED_ADDRESS
dumpheap -stat -type Chapter10Reading[]
```

Use the reported method table and the value of the `retained` field. In the deferred capture, use `dumpobj` on the source array address shown by the iterator. In the materialized capture, the retained object itself is the projected array. Compare the object lengths, shallow sizes, and root paths.

## Chapter 11. Account for CPU and Memory Limits

`CpuMemoryBenchmarks` compares scans of equivalent array-of-structs and struct-of-arrays layouts. It also checks the same unsigned checksum with scalar, portable vector, and hardware-dispatched paths. The verification mode checks all record fields and exercises short inputs, tails, and offset spans. Use SDK 11.0.100 and runtime 11.0.0 for both layout and checksum benchmarks.

```powershell
$bench = 'src/recipes/Chapter11/CpuMemoryBenchmarks'
dotnet run --project $bench -c Release -- --verify
dotnet run --project $bench -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

Use a dedicated terminal to test the scalar fallback. Save or clear the override before running the default benchmark again. The verifier prints the process architecture, enabled instruction sets, vector width, and selected path. [Microsoft’s SIMD and hardware intrinsics guide](https://learn.microsoft.com/en-us/dotnet/standard/simd)

```powershell
$env:DOTNET_EnableHWIntrinsic = '0'
try {
    dotnet run --project $bench -c Release -- --verify
}
finally {
    Remove-Item Env:DOTNET_EnableHWIntrinsic -ErrorAction SilentlyContinue
}
```

To compare the layouts in two real heaps, start the sample with `--hold rows` and then with `--hold columns`. Use each waiting process’s PID with `dotnet-dump collect -p PID --type Heap -o FILE`, substituting the actual PID and a separate filename for each mode. Press Enter after collecting each dump. In `dotnet-dump analyze FILE`, run `name2ee CpuMemoryBenchmarks.dll LayoutProbe`, `dumpclass METHOD_TABLE`, and `dumpobj RETAINED_ADDRESS`. `gcroot -nostacks RETAINED_ADDRESS` verifies the root. In the column layout, inspect each array address shown by the holder’s fields with `dumpobj`. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

On Windows, `wpr -pmcsources` lists possible profiling sources on the host. An available source still needs a recording and a way to attribute measurements to the workload. [Microsoft’s hardware event recording guide](https://learn.microsoft.com/en-us/windows-hardware/test/wpt/recording-pmu-events)

## Chapter 12. Quantify Async Costs and ThreadPool Behavior

Use SDK 11.0.100 and runtime 11.0.0 to compare default application lowering with the Runtime Async opt-in. Both timed projects compile the same source. The verifier checks immediate completion, suspension, cancellation and the original exception for both Task and ValueTask. Its untimed ambient-state check calls an async helper with an incomplete gate, sets a different `AsyncLocal<string?>` value before releasing the gate, and confirms the resumed helper and caller see their respective values. The helper uses `ConfigureAwait(false)`. Run verification and inspection for both projects. Inspection reports the actual lowering of the helper. [Microsoft’s Runtime Async guidance](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/runtime#runtime-async) · [Microsoft’s AsyncLocal documentation](https://learn.microsoft.com/en-us/dotnet/api/system.threading.asynclocal-1?view=net-11.0)

```powershell
$chapter = 'src/recipes/Chapter12'
foreach ($name in 'AsyncBenchmarks.Net11', 'RuntimeAsyncBenchmarks') {
    dotnet run --project "$chapter/$name" -c Release -- --verify
    dotnet run --project "$chapter/$name" -c Release -- --inspect
}
$project = "$chapter/AsyncBenchmarks.Net11" # Or RuntimeAsyncBenchmarks
dotnet run --project $project -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

The bounded ThreadPool demonstration runs as a separate process. Both modes queue the same probe behind four requests. The controller releases the gate out of band. Add `--hold` after either mode to wait for Enter before release while collecting a stack or dump. [Microsoft’s ThreadPool starvation guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-threadpool-starvation)

```powershell
dotnet run --project $project -c Release -- --pool await
dotnet run --project $project -c Release -- --pool block
```

For the heap comparison, use the default .NET 11 project and start it with `--heap pending`, then repeat with `--heap completed`. Each process prints its PID and waits for Enter. Capture its heap using `dotnet-dump collect -p PID --type Heap -o FILE`, substituting the printed PID and a different file for each mode. In the analyzer, run `dumpheap -stat -type Chapter12Cell[]`, then `dumpheap -short -mt METHOD_TABLE` for any exact array match. Run `gcroot -nostacks OBJECT_ADDRESS` to inspect the owner. Use `clrstack -all` on a dump from `--pool block --hold` to see the blocked workers. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

To record the verification phases, build the default .NET 11 project, then launch the built worker with `dotnet-trace`. Repeat with the Runtime Async project and a different capture filename to compare both profiles. [Microsoft’s dotnet-trace guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-trace)

```powershell
$project = "$chapter/AsyncBenchmarks.Net11"
dotnet build $project -c Release
$worker = "$project/bin/Release/net11.0/AsyncBenchmarks.Net11.dll"
$trace = Join-Path $env:TEMP 'chapter12-default.nettrace'
dotnet-trace collect --output $trace --providers 'Chapter12-Async:0xFFFFFFFFFFFFFFFF:4' `
  -- dotnet $worker --verify
dotnet $worker --read-trace $trace
```

## Chapter 13. Make CPU Parallelism Pay for Itself

`ParallelBenchmarks` compares a sequential checksum with bounded parallel reductions using 64-, 1,024-, and 8,192-item ranges. Both the evenly distributed and front-loaded workloads use the same checksum in all their variants. A second benchmark compares packed and spaced counters written by the same four dedicated workers. The verifier checks range coverage, cancellation, exceptions, and each worker’s final counter value. Use SDK 11.0.100 and runtime 11.0.0 for all partition and counter cases.

```powershell
$bench = 'src/recipes/Chapter13/ParallelBenchmarks'
dotnet run --project $bench -c Release -- --verify
dotnet run --project $bench -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

For the heap comparison, start the sample with `--hold packed` and then with `--hold spaced`. In another terminal, collect each waiting process with `dotnet-dump collect -p PID --type Heap -o FILE`, substituting the printed PID and a different filename for each mode. Press Enter in the sample after capture. In each analyzer session, follow the static field to the block and then to its `Slots` array. Compare the counter addresses printed by the live sample against the line size reported for the host. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump) [Windows cache descriptor](https://learn.microsoft.com/en-us/windows/win32/api/winnt/ns-winnt-cache_descriptor)

```text
name2ee ParallelBenchmarks.dll CounterProbe
dumpclass METHOD_TABLE
dumpobj RETAINED_ADDRESS
dumpobj SLOTS_ARRAY_ADDRESS
gcroot -nostacks SLOTS_ARRAY_ADDRESS
```

## Chapter 14. Coordinate Concurrency Under Load

The [concurrency and parallelism comparison](src/recipes/Chapter14/WorkloadComparison/README.md) runs real loopback HTTP and a fetch-and-compress pipeline. It includes the output verifier, BenchmarkDotNet jobs, and an instrumented pass for latency, CPU time, and in-flight counts.

`ConcurrencyBenchmarks` compares matching reservation operations protected by Monitor and `System.Threading.Lock`. The queue benchmark delivers the same 16,384 values in FIFO order using an unbounded channel or a bounded channel in Wait mode. The verifier exercises immediate rejection, all three drop modes, cancellation, and faulted completion. Use SDK 11.0.100 and runtime 11.0.0 for all reservation and queue cases.

Keep the gate's compile-time type as `Lock` when using a specialized lock. An `object` reference to that same instance uses Monitor when passed to a `lock` statement. The two paths can enter independently, so shared state requires one consistent locking mechanism. [Microsoft’s lock semantics diagnostics](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/lock-semantics)

```powershell
$bench = 'src/recipes/Chapter14/ConcurrencyBenchmarks'
dotnet run --project $bench -c Release -- --verify
dotnet run --project $bench -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

In the separate retention example, start the sample with `--hold bounded` and then with `--hold unbounded`. Use each printed PID with `dotnet-dump collect -p PID --type Heap -o FILE`. Give the captures different filenames, then press Enter in each sample to verify the queued sequence drains. The bounded case deliberately has one waiting writer in addition to the items in its buffer. [Microsoft’s channels guide](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels) [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

The fixture reports successful writes while the consumer is held. It reads `ChannelReader.Count` only when the reader supports `CanCount`. In the analyzer, use `dumpheap -stat -type Chapter14Message` and select the exact message type’s method table. With `dumpheap -short -mt METHOD_TABLE`, find an object address. Use `dumpobj OBJECT_ADDRESS` to inspect its sequence and `gcroot -nostacks OBJECT_ADDRESS` for the root path. To confirm the owner, use `name2ee ConcurrencyBenchmarks.dll ChannelProbe` followed by `dumpclass METHOD_TABLE`. [Microsoft’s ChannelReader.CanCount reference](https://learn.microsoft.com/en-us/dotnet/api/system.threading.channels.channelreader-1.cancount?view=net-10.0)

## Chapter 15. Cross the Native Boundary Deliberately

This Windows x64 experiment uses SDK 11.0.100 and runtime 11.0.0. Run the commands from the root of a checkout whose full path contains no commas, so BenchmarkDotNet's generated MSBuild project can pass its output paths. Build the native DLL with the Visual Studio x64 C++ build tools and Windows SDK, then build and verify the managed fixture. Every timed method computes the same unsigned checksum. The cases compare a managed loop with per-item imports, pinned native batches, and copying into a reusable native allocation.

```powershell
$recipe = 'src/recipes/Chapter15'
& "$recipe/native/build-native.ps1"
$project = "$recipe/InteropBenchmarks"
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

Run `--hold pin` and `--hold copy` in separate processes for the heap inspection. Capture each PID while the worker waits and press Enter after collection. In SOS, `name2ee InteropBenchmarks.dll InteropProbe` and `dumpclass METHOD_TABLE` locate the static array or owner. Use `dumpobj ADDRESS` and `gcroot -nostacks ADDRESS` to inspect the held object. The displayed native payload size comes from the fixture’s allocation request. The dump describes the managed owner and its handle. [Microsoft’s native interoperability guidance](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/best-practices) [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 16. Move Data Through Files, Sockets, and Pipelines

`IoBenchmarks` targets .NET 11. Use SDK 11.0.100 and the .NET and ASP.NET Core 11.0.0 runtimes to reproduce the chapter runs. Run these commands from the root of a checkout whose full path contains no commas.

```powershell
$project = 'src/recipes/Chapter16/IoBenchmarks'
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*PipelineBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
dotnet run --project $project -c Release --no-build -- --filter "*CompressionBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
dotnet run --project $project -c Release --no-build -- --filter "*ConnectionBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --invocationCount 64 --unrollFactor 1
```

The JSON verifier compares each decoded ID and value in order. A separate finite pipe verifies that a flush waits at the pause threshold and resumes after the reader consumes a full record. The HTTP cases make sequential HTTP/1.1 requests to an in-process Kestrel server on IPv4 loopback and verify connection IDs and response bytes. The compression cases encode two 65,536-byte payloads with Gzip, Brotli, and Zstandard. The verifier decodes every output outside timing. [Microsoft’s pipelines guide](https://learn.microsoft.com/en-us/dotnet/standard/io/pipelines) [Microsoft’s HttpClient guidance](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines) [Microsoft’s .NET 11 library notes](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries)

For the heap experiment, run `--hold borrow` and `--hold flatten` in separate processes. Collect the printed PID with `dotnet-dump collect -p PID --type Heap -o FILE` while each worker waits. Press Enter afterward to release the pipe. Use `name2ee IoBenchmarks.dll PipelineProbe` and `dumpclass METHOD_TABLE` to locate the static holder, then `dumpobj ADDRESS` and `gcroot -nostacks ADDRESS` for the holder and each non-null byte array. Keep the captured dump files local. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 17. Build a Measurable ASP.NET Core Request Path

`RequestBenchmarks` uses SDK 11.0.100 and the .NET and ASP.NET Core 11.0.0 shared frameworks. Run from the root of a checkout whose full path contains no commas. The protocol experiment requires QUIC support and binds two Kestrel HTTPS endpoints to dynamically assigned IPv4 loopback ports. The fixture generates its own short-lived certificate and pins its fingerprint for the test. Each fresh request creates and disposes its own handler and connection pool inside the timed operation. Reused requests share a warmed client. Both paths require the exact HTTP version and verify Kestrel connection IDs on every timed request. [Microsoft’s HttpClient guidance](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines)

```powershell
$project = 'src/recipes/Chapter17/RequestBenchmarks'
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*BurstBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 12 --invocationCount 128 --unrollFactor 1
dotnet run --project $project -c Release --no-build -- --filter "*ProtocolBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 12 --invocationCount 128 --unrollFactor 1
```

The burst cases make eight concurrent HTTP/1.1 requests with an equal response body in both cases. A barrier keeps all eight buffers in use before any response is sent. The verifier interrupts an active request, retires the failed host, and verifies a fresh host. Run `--recovery 8` and `--recovery 2` in separate processes to capture the warm burst samples and pool counters before, after, and one second after the batch sequence.

For the heap experiment, run `--hold 8` and `--hold 2` separately. In a second terminal use the printed PID with `dotnet-dump collect -p PID --type Heap -o FILE`. Press Enter in each worker after collection. In SOS, `name2ee RequestBenchmarks.dll BurstProbe` and `dumpclass METHOD_TABLE` locate the pool. Use `dumpobj POOL_ADDRESS`, `dumparray SLOTS_ADDRESS`, and `dumpobj BUFFER_ADDRESS` to verify the pool's arrays. Trace a buffer through the owner with `gcroot -nostacks BUFFER_ADDRESS`. [Microsoft’s Kestrel HTTP/3 guide](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/http3?view=aspnetcore-11.0) [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 18. Measure Data Access Where It Executes

The [EF Core, Dapper, and ADO.NET comparison](src/recipes/Chapter18/DataAccessComparison/README.md) includes the fixture check and four .NET 11 benchmark suites for a single lookup, grouped reads, buffered and streamed reads, and transactional inserts.

The [EF Core related-data lab](REPRODUCE.md#chapter-18-load-related-rows-with-ef-core) checks the SQL command counts and compares lazy, eager single-query, eager split-query, explicit, and projected results on the same seeded orders.

Use Windows x64 with SQL Server 2025 Express LocalDB, `SqlLocalDB`, `sqlcmd`, SDK 11.0.100, and runtime 11.0.0. Run from the root of a checkout whose full path contains no commas. The project pins EF Core SQL Server 11.0.0 and Microsoft.Data.SqlClient 7.1.1. Its private LocalDB instance and database are both named `HPNetChapter18`. Create the instance once for the fixture. The setup script creates and seeds only the chapter database. [Microsoft’s LocalDB guide](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb?view=sql-server-ver17)

```powershell
SqlLocalDB create HPNetChapter18 17.0 -s
$recipe = 'src/recipes/Chapter18'
$project = "$recipe/DataAccessBenchmarks"
sqlcmd -S '(localdb)\HPNetChapter18' -E -C -b -i "$recipe/setup.sql"
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*CollectionBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
dotnet run --project $project -c Release --no-build -- --filter "*ProjectionBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
dotnet run --project $project -c Release --no-build -- --filter "*WriteBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --invocationCount 8 --unrollFactor 1
```

Run `--plans PATH` using the same project to save the actual EF command text, parameters, SQL Server execution plans and logical reads. The benchmark setup checks compatibility level 170, SIMPLE recovery, delayed durability disabled, Read Committed Snapshot disabled, and the LocalDB named pipe. The write verifier compares all committed rows and checks rollback after a duplicate key. It also interrupts the caller after a real commit, checks that a rollback failure leaves the original exception intact, and reconciles the 128 rows on a new connection. The timed batch sizes share one 128-row transaction each. [Microsoft’s EF Core performance diagnosis guide](https://learn.microsoft.com/en-us/ef/core/performance/performance-diagnosis) · [Microsoft’s commit outcome guidance](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency#transaction-commit-failure-and-the-idempotency-issue)

For the heap experiment, run `--hold buffered` and `--hold streamed` in separate processes. Capture each printed PID with `dotnet-dump collect -p PID --type Heap -o FILE` from another terminal, then press Enter to release the held rows. The streaming worker verifies the rest of the query after the capture. In SOS, use `dumpheap -stat -type OrderSummary` for the exact DTO type and `name2ee DataAccessBenchmarks.dll ReadLifetimeProbe` followed by `dumpclass METHOD_TABLE` to locate its owner. Trace an individual object with `dumpobj ADDRESS` and `gcroot -nostacks ADDRESS`. Keep raw dumps local. [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 19. Control Latency Across Service Boundaries

Use SDK 11.0.100, the .NET and ASP.NET Core 11.0.0 runtimes, and a local Linux Docker engine. Run from the root of a checkout whose full path contains no commas. The HTTP recipes bind Kestrel to IPv4 loopback. The messaging recipe uses a dedicated, temporary RabbitMQ 4.2.2 broker. The connection credentials below are for this local fixture, and only its AMQP port is published on loopback.

```powershell
$image = 'rabbitmq:4.2.2@sha256:3b98915b2524f4a035b6168bd8bb9dc290da4940929b4f65c2b1a79f1fdd660f'
$boot = 'umask 077; openssl rand -hex 32 > /var/lib/rabbitmq/.erlang.cookie; exec rabbitmq-server'
docker run -d --name hpnet-chapter19-live --cpus 2 --memory 512m --user '999:999' `
  --tmpfs '/var/lib/rabbitmq:rw,uid=999,gid=999,mode=0700' -p '127.0.0.1:5679:5672' `
  -e RABBITMQ_DEFAULT_USER=hpnetchapter19 -e RABBITMQ_DEFAULT_PASS=chapter19-local-fixture `
  --entrypoint sh $image -c $boot
docker exec hpnet-chapter19-live rabbitmq-diagnostics -q ping
```

Once the broker reports a successful ping, build and run the verifier. The cache verifier waits for real expiration and counts origin requests. The retry verifier checks HTTP status, bytes and attempts, including a 504 after the gateway deadline, caller cancellation, and a dependency 400 returned without retry. The single-owner workload keeps the existing five-second deadline and allows retries only at the gateway. The broker verifier drains a queue with each credit and acknowledgment policy and checks a real redelivery. [Microsoft’s retry pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/retry)

```powershell
$project = 'src/recipes/Chapter19/BoundaryBenchmarks'
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*CacheBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 12 --invocationCount 1 --unrollFactor 1
dotnet run --project $project -c Release --no-build -- --filter "*RetryBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 12 --iterationTime 100
dotnet run --project $project -c Release --no-build -- --filter "*BrokerBenchmarks*" `
  --launchCount 3 --warmupCount 4 --iterationCount 12 --invocationCount 1 --unrollFactor 1
```

For the managed heap experiment, run `--hold 1` and `--hold 32` in separate processes. Each worker retains owned copies of delivered messages while it withholds acknowledgments. In another terminal capture its printed PID with `dotnet-dump collect -p PID --type Heap -o FILE`. Press Enter afterward to drain and verify all 32 messages. In SOS, use `name2ee BoundaryBenchmarks.dll DeliveryProbe`, `dumpclass METHOD_TABLE`, `dumparray ARRAY_ADDRESS`, and `gcroot -nostacks PAYLOAD_ADDRESS` to find the archive's corresponding root. [Microsoft’s RabbitMQ example](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/multi-container-microservice-net-applications/rabbitmq-event-bus-development-test-environment) [Microsoft’s dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 20. Investigate a Production Regression

The sample compares rebuilding a catalog index for every HTTP quote with reading one shared snapshot. It also compares three ActivitySource listener settings and two reply-retention policies. Build with .NET SDK 11.0.100. Use a checkout path without commas for BenchmarkDotNet's generated MSBuild paths. Each suite uses its own run so that diagnostics can be collected separately.

```powershell
$project = 'src/recipes/Chapter20/RegressionBenchmarks'
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify

foreach ($suite in @('Sampling', 'Request', 'Retention')) {
  dotnet run --project $project -c Release --no-build -- --filter "*${suite}Benchmarks*" `
    --launchCount 3 --warmupCount 4 --iterationCount 12 --iterationTime 100
}
```

Use the built DLL and diagnostic tools from Microsoft. Capture one mode at a time. The separate exercise warms the same HTTP workload in each process. It writes the first request's span triplet in each of the first eight waves when the span listener is enabled. [dotnet-trace](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-trace)

```powershell
$dll = "$project/bin/Release/net11.0/RegressionBenchmarks.dll"
foreach ($mode in @('rebuild', 'reuse')) {
  dotnet-trace collect --profile 'gc-verbose,dotnet-sampled-thread-time' `
    --providers 'Chapter20-Regression:0x1:4' --show-child-io --format Speedscope `
    --output "$mode.nettrace" -- dotnet $dll --exercise $mode spans
  dotnet $dll --read-trace "$mode.nettrace"
  dotnet-trace report "$mode.nettrace" topN --inclusive -n 30
}
```

To collect counters in a separate run, start `dotnet $dll --exercise rebuild plain` and attach to its printed PID from another terminal. Repeat with `reuse` and a different CSV output filename. [dotnet-counters](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-counters)

```powershell
$runtime = 'System.Runtime[dotnet.process.cpu.time,dotnet.gc.heap.total_allocated,' +
  'dotnet.gc.last_collection.heap.size,dotnet.gc.pause.time,dotnet.thread_pool.queue.length,' +
  'dotnet.thread_pool.thread.count,dotnet.monitor.lock_contentions,dotnet.process.memory.working_set]'
dotnet-counters collect -p WORKER_PID --counters "$runtime,Microsoft.AspNetCore.Hosting" `
  --refresh-interval 1 --duration 00:00:00:11 --format csv -o runtime.csv
```

For the live heap comparison, run `dotnet $dll --hold all` and then `dotnet $dll --hold latest32` in separate processes. Collect both captures from another terminal while each worker waits. Substitute its printed PID and use different filenames for the second run. Press Enter in the worker after collection. [dotnet-dump](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump) · [dotnet-gcdump](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-gcdump)

```powershell
dotnet-dump collect -p WORKER_PID --type Heap -o replies.dmp
dotnet-gcdump collect -p WORKER_PID -o replies.gcdump
dotnet-gcdump report replies.gcdump
dotnet-dump analyze replies.dmp
```

In SOS, use `name2ee RegressionBenchmarks.dll RetentionBenchmarks` and `dumpclass` to locate the static store. Run `dumpheap -stat -type OwnedReply`, then `dumpheap -short -mt METHOD_TABLE` to find an instance. Inspect that object's body address with `dumpobj` and use `gcroot -nostacks BODY_ADDRESS` to trace the payload through its owner.

## Chapter 21. Case Studies and Decisions Under Load

These examples use the same deterministic meter readings across a live SignalR feed, three codec round trips, and two loopback streaming paths. The fourth suite compares a hand-written delimiter scan with the cached SearchValues API. Use SDK 11.0.100 and a checkout path without commas for the generated benchmark paths.

```powershell
$project = 'src/recipes/Chapter21/CaseStudyBenchmarks'
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --feed-sample

dotnet run --project $project -c Release --no-build -- --filter '*FeedBenchmarks*' `
  --launchCount 3 --warmupCount 4 --iterationCount 12 --invocationCount 1 --unrollFactor 1
foreach ($suite in @('Codec', 'Transport', 'Search')) {
  dotnet run --project $project -c Release --no-build -- --filter "*${suite}Benchmarks*" `
    --launchCount 3 --warmupCount 4 --iterationCount 12 --iterationTime 100
}
```

The first SignalR benchmark waits for every slow-client acknowledgment. The second permits skipped updates on that client while verifying its latest reading and full delivery to the fast client. The feed sample records the fast client's completion and reconciles the slow client's acknowledgments and skipped sequences. The functional verifier cancels a wave after its readers start, verifies recovery with a second wave, and checks that canceling partial startup closes the connected client and listener. [Microsoft’s channels guide](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)

For the separate intake experiment, start the dedicated RabbitMQ 4.2.2 fixture using the Docker command in [Chapter 19](#chapter-19-control-latency-across-service-boundaries), then use a new journal path. The sample reads back the journal, checks a deliberate requeue and redelivery, drains the queue, and serves those same records over a slow gRPC stream. [Microsoft's RabbitMQ example](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/multi-container-microservice-net-applications/rabbitmq-event-bus-development-test-environment) · [gRPC performance guidance](https://learn.microsoft.com/en-us/aspnet/core/grpc/performance?view=aspnetcore-11.0)

```powershell
$journal = Join-Path $env:TEMP ("reading-" + [guid]::NewGuid() + ".bin")
dotnet run --project $project -c Release --no-build -- --flow $journal
$canceled = Join-Path $env:TEMP ("reading-canceled-" + [guid]::NewGuid() + ".bin")
dotnet run --project $project -c Release --no-build -- --verify-flow-cancellation $canceled
```

The cancellation probe stops after the first real publisher confirmation. It joins the producer and journal stage, then checks the single complete journal record and the broker's ready count. [Microsoft’s FileStream.Flush reference](https://learn.microsoft.com/en-us/dotnet/api/system.io.filestream.flush?view=net-11.0)

For the heap comparison, run `dotnet run --project $project -c Release --no-build -- --hold json` and then `dotnet run --project $project -c Release --no-build -- --hold protobuf` in separate processes. Collect each worker's heap from a second terminal while it waits. Press Enter after collection. [Microsoft's dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```powershell
dotnet-dump collect -p WORKER_PID --type Heap -o encoding.dmp
dotnet-dump analyze encoding.dmp
```

In SOS, run `name2ee CaseStudyBenchmarks.dll CodecBenchmarks`, then `dumpclass METHOD_TABLE` to find the static staging array. Use `dumparray ARRAY_ADDRESS` and `dumpobj WRAPPER_ADDRESS` to find a payload. Use `dumpobj PAYLOAD_ADDRESS` and `gcroot -nostacks PAYLOAD_ADDRESS` to verify its size and root.


## GC, representation, and threading comparisons

Use SDK 11.0.100, .NET 11.0.0, and a comma-free checkout path. Use the pinned setup in [Reproduce a Result](REPRODUCE.md#install-and-pin-the-toolchain). All comparisons build for net11.0. Run the commands in PowerShell from the checkout root. The BenchmarkDotNet jobs use fresh launches at the same runtime. Run the jobs serially for the recorded settings.

```powershell
dotnet build HighPerformanceDotNet.slnx -c Release
$job = @('--launchCount', '3', '--warmupCount', '3',
         '--iterationCount', '6', '--iterationTime', '70')

$data = 'src/recipes/Chapter05/DataOwnership'
dotnet run --project $data -c Release --no-build -- --inspect
dotnet run --project $data -c Release --no-build -- --filter '*RepresentationBenchmarks*' @job

$pointer = 'src/recipes/Chapter07/PinningBenchmarks'
dotnet run --project $pointer -c Release --no-build -- --verify-pointer
dotnet run --project $pointer -c Release --no-build -- --filter '*PointerAccessBenchmarks*' @job

$gc = 'src/recipes/Chapter08/MemoryPressureLab'
& "$gc/Compare-GcModes.ps1" -Dll "$gc/bin/Release/net11.0/MemoryPressureLab.dll" `
  -Output "$PWD/gc-mode-results.json" -Repeats 5

$collections = 'src/recipes/Chapter09/CollectionBenchmarks'
dotnet run --project $collections -c Release --no-build -- --verify-concurrent
dotnet run --project $collections -c Release --no-build -- --filter `
  '*CounterCollectionBenchmarks*' '*ProducerQueueBenchmarks*' '*FrozenSetBenchmarks*' @job

$tasks = 'src/recipes/Chapter12/AsyncBenchmarks.Net11'
dotnet run --project $tasks -c Release --no-build -- --verify-schedulers
dotnet run --project $tasks -c Release --no-build -- --filter '*TaskSchedulingBenchmarks*' @job

$sync = 'src/recipes/Chapter14/ConcurrencyBenchmarks'
dotnet run --project $sync -c Release --no-build -- --verify-primitives
dotnet run --project $sync -c Release --no-build -- --filter `
  '*ExclusiveUpdateBenchmarks*' '*SharedReadBenchmarks*' '*VolatilePublicationBenchmarks*' @job
```

The GC runner rotates case order and runs each sample in a new process. It sets the runtime's processor count to four, requests one GC configuration per sample, and preserves allocation, elapsed time, cumulative pause time, generation counts, and effective configuration. Summarize its JSON separately for the 32,768-block and 2,048-block workloads. The no-GC case uses a verified allocation region in the smaller workload.

For the Chapter 5 heap contrast, run `dotnet run --project $data -c Release --no-build -- --hold-representation class`. Repeat in a fresh process with `struct`. Collect each printed PID while the worker is waiting, using the [heap capture steps](REPRODUCE.md#capture-the-matching-live-heaps). In SOS, use `dumpheap -stat -type RepresentationBenchmarks+` and compare the reference array with its objects against the value array. Use a different dump file per case and release each worker with Enter after collection.

The concurrent cases verify every key total or per-producer item sequence. The frozen set uses identical probes and comparers for both representations. The shared-read fixture has four readers and no writers. The volatile cases use an acknowledged single-producer and single-consumer exchange. Each result belongs to its own operation and contention pattern.
