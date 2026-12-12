# Commands from the book

These listings accompany [High Performance .NET](README.md). Start from a clone of this repository. Follow the relevant chapter’s setup before running a listing that uses an earlier variable, a live process, or a capture file. Use the [pinned toolchain](REPRODUCE.md#install-and-pin-the-toolchain) and run the steps in chapter order. For SOS listings, enter commands at the dump analyzer prompt and substitute addresses from your capture.

## Chapter 1. Decide What Performance Means for the System

[Chapter 1 setup and projects](README.md#chapter-1-decide-what-performance-means-for-the-system)

### Run the operating budget worksheet

Companion source [Program.cs](src/recipes/Chapter01/OperatingBudget/Program.cs).

```powershell
dotnet run --project src/recipes/Chapter01/OperatingBudget -c Release
```

### Run QueueModel

Companion source [Program.cs](src/recipes/Chapter01/QueueModel/Program.cs).

```powershell
dotnet run --project src/recipes/Chapter01/QueueModel -c Release
```

### Observe counters and collect a trace for the same process

```powershell
dotnet-counters monitor --process-id 1234 --counters System.Runtime,Microsoft.AspNetCore.Hosting
dotnet-trace collect --process-id 1234
```

## Chapter 2. Build Experiments That Survive Repetition

[Chapter 2 setup and projects](README.md#chapter-2-build-experiments-that-survive-repetition)

### Run the field-parsing benchmark

Companion source [Program.cs](src/recipes/Chapter02/FieldParsingBenchmarks/Program.cs).

```powershell
$recipe = 'src/recipes/Chapter02/FieldParsingBenchmarks'
dotnet run --project $recipe -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 200
```

### Replay the StartupProbe group

Companion source [Program.cs](src/recipes/Chapter02/StartupProbe/Program.cs).

```powershell
dotnet build src/recipes/Chapter02/StartupProbe -c Release
$probe = 'src/recipes/Chapter02/StartupProbe/bin/Release/net11.0/StartupProbe.dll'
$runs = Join-Path $env:TEMP ('startup-' + (New-Guid).ToString('N'))
New-Item -ItemType Directory -Path $runs | Out-Null
foreach ($group in 1..5) {
    dotnet exec --fx-version 11.0.0 $probe | Tee-Object "$runs/parent-$group.txt"
    if ($LASTEXITCODE -ne 0) { throw "Startup group $group failed." }
}
```

## Chapter 3. Follow C# From Source to Machine Code

[Chapter 3 setup and projects](README.md#chapter-3-follow-c-from-source-to-machine-code)

### Run the metadata example

Companion source [Program.cs](src/recipes/Chapter03/IlAndMetadata/Program.cs).

```powershell
dotnet run --project src/recipes/Chapter03/IlAndMetadata -c Release
```

### Listing 3-5. Publish the same ReadyToRun source for Windows x64 and Arm64

Companion source [Program.cs](src/recipes/Chapter03/TieringAudit/Program.cs).

```powershell
$project = 'src/recipes/Chapter03/TieringAudit'
dotnet publish $project -c Release -r win-x64 `
    --no-self-contained -p:PublishReadyToRun=true -o .\r2r-win-x64
dotnet publish $project -c Release -r win-arm64 `
    --no-self-contained -p:PublishReadyToRun=true -o .\r2r-win-arm64
```

### Listing 3-6. ReadyToRun baseline on Windows x64

Companion source [Program.cs](src/recipes/Chapter03/TieringAudit/Program.cs).

```powershell
$env:DOTNET_ROOT_X64 = Split-Path (Get-Command dotnet).Source
Remove-Item Env:DOTNET_TieredCompilation -ErrorAction SilentlyContinue
Remove-Item Env:DOTNET_ReadyToRun -ErrorAction SilentlyContinue
$env:DOTNET_JitDisasm = 'PacketAccounting:SumPayloadBytes'
.\r2r-win-x64\TieringAudit.exe loop > r2r-default.log
```

### Listing 3-7. ReadyToRun disabled on the same Windows x64 executable

Companion source [Program.cs](src/recipes/Chapter03/TieringAudit/Program.cs).

```powershell
$env:DOTNET_JitDisasm = 'PacketAccounting:SumPayloadBytes'
$env:DOTNET_ReadyToRun = '0'
.\r2r-win-x64\TieringAudit.exe loop > r2r-disabled.log
Remove-Item Env:DOTNET_ReadyToRun, Env:DOTNET_JitDisasm
Remove-Item Env:DOTNET_ROOT_X64
```

### Listing 3-10. One long call with default tiering (baseline)

Companion source [TieringAudit.csproj](src/recipes/Chapter03/TieringAudit/TieringAudit.csproj).

```powershell
$project = 'src/recipes/Chapter03/TieringAudit'
dotnet build $project -c Release
$env:DOTNET_JitDisasm = 'PacketAccounting:SumPayloadBytes'
Remove-Item Env:DOTNET_TieredCompilation -ErrorAction SilentlyContinue
dotnet run --project $project -c Release --no-build -- loop > tiered.log
```

### Listing 3-11. One long call, tiering disabled

Companion source [Program.cs](src/recipes/Chapter03/TieringAudit/Program.cs).

```powershell
$env:DOTNET_JitDisasm = 'PacketAccounting:SumPayloadBytes'
$env:DOTNET_TieredCompilation = '0'
dotnet run --project $project -c Release --no-build -- loop > fullopts.log
Remove-Item Env:DOTNET_TieredCompilation
```

### Listing 3-12. Repeated short calls with default tiering

Companion source [Program.cs](src/recipes/Chapter03/TieringAudit/Program.cs).

```powershell
$env:DOTNET_JitDisasm = 'PacketAccounting:SumPayloadBytes'
Remove-Item Env:DOTNET_TieredCompilation -ErrorAction SilentlyContinue
dotnet run --project $project -c Release --no-build -- calls > calls.log
Remove-Item Env:DOTNET_JitDisasm
```

## Chapter 4. Revisit the Cost of Abstraction

[Chapter 4 setup and projects](README.md#chapter-4-revisit-the-cost-of-abstraction)

### Listing 4-12. Focused FullOpts inspection of the two readonly-reference paths

Companion source [AbstractionBenchmarks.csproj](src/recipes/Chapter04/AbstractionBenchmarks/AbstractionBenchmarks.csproj).

```powershell
$env:DOTNET_TieredCompilation = '0'
$env:DOTNET_JitDisasm = '*ReadThrough*'
dotnet run --project $project -c Release --no-build -- --inspect
Remove-Item Env:DOTNET_TieredCompilation, Env:DOTNET_JitDisasm
```

### Listing 4-15. Run the sample and collect its heap in PowerShell

Companion source [AbstractionBenchmarks.csproj](src/recipes/Chapter04/AbstractionBenchmarks/AbstractionBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release -- --retain-boxes

# In a second terminal, leave the sample waiting.
$samplePid = Read-Host 'Enter the PID printed by the sample'
dotnet-dump collect -p $samplePid --type Heap -o chapter04.dmp
dotnet-dump analyze chapter04.dmp
```

### Listing 4-16. Inspect boxed readings and the retaining field in SOS

Companion source [AbstractionBenchmarks.csproj](src/recipes/Chapter04/AbstractionBenchmarks/AbstractionBenchmarks.csproj).

```
dumpheap -stat -type Chapter04Reading
dumpheap -short -type Chapter04Reading
gcroot -nostacks <address>
name2ee AbstractionBenchmarks.dll RetentionSample
dumpclass <methodTable>
```

## Chapter 5. Design APIs for Data, References, and Ownership

[Chapter 5 setup and projects](README.md#chapter-5-design-apis-for-data-references-and-ownership)

### Listing 5-2. Borrow and copy in separate .NET 11 processes

Companion source [DataOwnership.csproj](src/recipes/Chapter05/DataOwnership/DataOwnership.csproj).

```powershell
$owner = 'src/recipes/Chapter05/DataOwnership'
dotnet run --project $owner -c Release -- --retain borrow
dotnet run --project $owner -c Release -- --retain copy
```

### Listing 5-4. Compiler setting for the separate binding diagnosis

Companion source [SpanMigration.csproj](src/recipes/Chapter05/SpanMigration/SpanMigration.csproj).

```xml
<LangVersion>13.0</LangVersion>
```

### Listing 5-5. C# 15 language mode used for timing

Companion source [SpanMigration.csproj](src/recipes/Chapter05/SpanMigration/SpanMigration.csproj).

```xml
<LangVersion>15.0</LangVersion>
```

### Listing 5-6. Inspect the selected overload and run the measured methods

Companion source [Program.cs](src/recipes/Chapter05/SpanMigration/Program.cs).

```powershell
dotnet run --project .\SpanMigration.csproj -c Release -p:LangVersion=13.0 -- --inspect
dotnet run --project .\SpanMigration.csproj -c Release -p:LangVersion=14.0 -- --inspect
dotnet run --project .\SpanMigration.csproj -c Release -p:LangVersion=15.0 -- --inspect
dotnet run --project .\SpanMigration.csproj -c Release -p:LangVersion=15.0 -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
```

### Listing 5-13. Inspect and run both DataOwnership benchmark families

Companion source [DataOwnership.csproj](src/recipes/Chapter05/DataOwnership/DataOwnership.csproj).

```powershell
$owner = 'src/recipes/Chapter05/DataOwnership'
dotnet run --project $owner -c Release -- --inspect
dotnet run --project $owner -c Release -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
```

### Listing 5-23. Verify and run the .NET 11 benchmark

Companion source [DataOwnership.csproj](src/recipes/Chapter05/DataOwnership/DataOwnership.csproj).

```powershell
$p = 'src/recipes/Chapter05/DataOwnership'
dotnet build $p -c Release
dotnet run --project $p -c Release --no-build -- --inspect
dotnet run --project $p -c Release --no-build -- --filter `
  '*RepresentationBenchmarks*' `
  --launchCount 3 --warmupCount 3 --iterationCount 6 --iterationTime 70
```

### Listing 5-24. Hold and inspect each representation in a separate process

Companion source [DataOwnership.csproj](src/recipes/Chapter05/DataOwnership/DataOwnership.csproj).

```powershell
$p = 'src/recipes/Chapter05/DataOwnership'
dotnet run --project $p -c Release --no-build -- --hold-representation class
# From a second shell, collect the waiting PID printed by the worker.
dotnet-dump collect -p PID --type Heap -o representation-class.dmp
dotnet-dump analyze representation-class.dmp
dumpheap -stat -type RepresentationBenchmarks
# Repeat with struct and a separate dump filename.
```

## Chapter 6. Choose JIT, ReadyToRun, or Native AOT

[Chapter 6 setup and projects](README.md#chapter-6-choose-jit-readytorun-or-native-aot)

### Listing 6-10. Run all four published cases, eight launches each

Companion source [Measure-Deployments.ps1](src/recipes/Chapter06/Measure-Deployments.ps1).

```powershell
$dotnetRoot = $env:DOTNET_ROOT_X64
$dest = Join-Path $env:TEMP ('hpnet-deployment-' + (New-Guid).ToString('N'))
& ./src/recipes/Chapter06/Measure-Deployments.ps1 `
  -DotNetRoot $dotnetRoot -Output $dest -Rounds 8
```

## Chapter 7. Explain Where Memory Goes

[Chapter 7 setup and projects](README.md#chapter-7-explain-where-memory-goes)

### Listing 7-6. Shared BenchmarkDotNet command for all four cases

Companion source [PinningBenchmarks.csproj](src/recipes/Chapter07/PinningBenchmarks/PinningBenchmarks.csproj).

```powershell
$project = 'src/recipes/Chapter07/PinningBenchmarks'
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 5 --iterationCount 12 --iterationTime 125
```

### Listing 7-9. Capture and read the EventPipe interval

Companion source [Program.cs](src/recipes/Chapter07/PinningBenchmarks/Program.cs), [Program.cs](src/recipes/Chapter07/PinningTraceReader/Program.cs).

```powershell
$tfm = 'net11.0'
$sample = "$project/bin/Release/$tfm/PinningBenchmarks.dll"
dotnet-trace collect --output pinning.nettrace --show-child-io `
  --providers 'Microsoft-Windows-DotNETRuntime:0x3:5,Chapter07-Pinning:0xFFFFFFFFFFFFFFFF:4' `
  -- dotnet $sample --trace
dotnet run --project src/recipes/Chapter07/PinningTraceReader `
  -c Release -- pinning.nettrace
```

### Listing 7-10. Hold the sample and collect its heap in PowerShell

Companion source [Program.cs](src/recipes/Chapter07/PinningBenchmarks/Program.cs).

```powershell
dotnet $sample --hold

# In a second terminal, while the sample is waiting.
$samplePid = Read-Host 'Enter the PID printed by the sample'
dotnet-dump collect -p $samplePid --type Heap -o pinning.dmp
dotnet-dump analyze pinning.dmp
```

### Listing 7-11. Match the static fields to the heap map in SOS

Companion source [Program.cs](src/recipes/Chapter07/PinningBenchmarks/Program.cs).

```
name2ee PinningBenchmarks.dll PinningProbe
dumpclass <methodTable>
dumpobj <arrayAddress>
gcwhere <arrayAddress>
gcroot -nostacks <ordinaryArrayAddress>
```

### Listing 7-13. Verify and run the .NET 11 benchmark

Companion source [PinningBenchmarks.csproj](src/recipes/Chapter07/PinningBenchmarks/PinningBenchmarks.csproj).

```powershell
$p = 'src/recipes/Chapter07/PinningBenchmarks'
dotnet build $p -c Release
dotnet run --project $p -c Release --no-build -- --verify-pointer
dotnet run --project $p -c Release --no-build -- --filter `
  '*PointerAccessBenchmarks*' `
  --launchCount 3 --warmupCount 3 --iterationCount 6 --iterationTime 70
```

## Chapter 8. Diagnose GC and Memory Pressure

[Chapter 8 setup and projects](README.md#chapter-8-diagnose-gc-and-memory-pressure)

### Listing 8-1. Shared Release build and runtime target for MemoryPressureLab

Companion source [MemoryPressureLab.csproj](src/recipes/Chapter08/MemoryPressureLab/MemoryPressureLab.csproj).

```powershell
$lab = 'src/recipes/Chapter08/MemoryPressureLab'
$tfm = 'net11.0'
dotnet build $lab -c Release
$app = "$lab/bin/Release/$tfm/MemoryPressureLab.dll"
```

### Listing 8-3. Default GC heap limit baseline

Companion source [Compare-Ceilings.ps1](src/recipes/Chapter08/MemoryPressureLab/Compare-Ceilings.ps1).

```powershell
$out = Join-Path $env:TEMP ('gc-ceilings-' + (New-Guid).ToString('N'))
& "$lab/Compare-Ceilings.ps1" -Dll $app -Output $out
```

### Listing 8-4. A 64 MiB GC heap limit

Companion source [Compare-Ceilings.ps1](src/recipes/Chapter08/MemoryPressureLab/Compare-Ceilings.ps1).

```powershell
# Cap64MiB child
$start.Environment['DOTNET_GCHeapHardLimit'] = '0x4000000'
```

### Listing 8-5. A 24 MiB GC heap limit

Companion source [Compare-Ceilings.ps1](src/recipes/Chapter08/MemoryPressureLab/Compare-Ceilings.ps1).

```powershell
# Cap24MiB child
$start.Environment['DOTNET_GCHeapHardLimit'] = '0x1800000'
```

### Listing 8-11. Separate x64 FullOpts inspection of the store method

Companion source [Program.cs](src/recipes/Chapter08/MemoryPressureLab/Program.cs).

```powershell
$env:DOTNET_TieredCompilation = '0'
$env:DOTNET_JitDisasm = 'Stores:Write'
dotnet $app --stores young
Remove-Item Env:DOTNET_TieredCompilation, Env:DOTNET_JitDisasm
```

### Listing 8-12. The 64 MiB runtime configuration used only for the traced burst

Companion source [Compare-Ceilings.ps1](src/recipes/Chapter08/MemoryPressureLab/Compare-Ceilings.ps1).

```json
{
  "runtimeOptions": {
    "tfm": "net11.0",
    "framework": {
      "name": "Microsoft.NETCore.App",
      "version": "11.0.0"
    },
    "configProperties": {
      "System.Reflection.Metadata.MetadataUpdater.IsSupported": false,
      "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization": false,
      "System.GC.HeapHardLimit": 67108864
    }
  }
}
```

### Listing 8-13. Capture and read both .NET 11 suspension traces

Companion source [PauseReader.cs](src/recipes/Chapter08/MemoryPressureLab/PauseReader.cs).

```powershell
$providers = 'Microsoft-Windows-DotNETRuntime:0x1:5,' +
             'Chapter08-Memory:0xFFFFFFFFFFFFFFFF:4'
dotnet-trace collect --output ceiling64.nettrace --show-child-io --providers $providers `
  -- dotnet exec --runtimeconfig ceiling64-trace.runtimeconfig.json $app --ceiling
dotnet $app --read-trace ceiling64.nettrace

dotnet-trace collect --output stores.nettrace --show-child-io --providers $providers `
  -- dotnet $app --stores young
dotnet $app --read-trace stores.nettrace
```

### Listing 8-15. Hold the owned and pooled fixtures for separate heap captures

Companion source [PoolingBenchmarks.csproj](src/recipes/Chapter08/PoolingBenchmarks/PoolingBenchmarks.csproj).

```powershell
$bench = 'src/recipes/Chapter08/PoolingBenchmarks'
dotnet run --project $bench -c Release -- --hold owned
dotnet run --project $bench -c Release -- --hold pooled

# In the second terminal, set the file name for the case being captured.
$mode = 'owned' # Use 'pooled' for the other process.
$samplePid = Read-Host 'Enter the PID printed by the worker'
dotnet-dump collect -p $samplePid --type Heap -o "$mode.dmp"
dotnet-dump analyze "$mode.dmp"
```

### Listing 8-16. Count and trace the retained pool arrays in SOS

Companion source [Program.cs](src/recipes/Chapter08/PoolingBenchmarks/Program.cs).

```
dumpheap -stat -type Chapter08Cell[]
dumpheap -short -mt <exactChapter08CellArrayMethodTable>
gcroot -nostacks <arrayAddress>
name2ee PoolingBenchmarks.dll RetentionProbe
dumpclass <retentionProbeMethodTable>
```

### Listing 8-25. Run the nine configurations and preserve raw results

Companion source [Compare-GcModes.ps1](src/recipes/Chapter08/MemoryPressureLab/Compare-GcModes.ps1).

```powershell
$p = 'src/recipes/Chapter08/MemoryPressureLab'
dotnet build $p -c Release
& "$p/Compare-GcModes.ps1" -Dll "$p/bin/Release/net11.0/MemoryPressureLab.dll" `
  -Output "$PWD/gc-mode-results.json" -Repeats 5
```

### Listing 8-29. Build, capture and decode the two cases

Companion source [Compare-ServerGen2.ps1](src/recipes/Chapter08/MemoryPressureLab/Compare-ServerGen2.ps1), [ServerGen2Trace.cs](src/recipes/Chapter08/MemoryPressureLab/ServerGen2Trace.cs).

```powershell
$lab = 'src/recipes/Chapter08/MemoryPressureLab'
$tools = Join-Path $env:TEMP 'chapter08-gen2-tools'
dotnet tool install dotnet-trace --version 10.0.750501 `
  --tool-path $tools --allow-roll-forward
dotnet build $lab -c Release -p:LangVersion=15.0
$app = "$lab/bin/Release/net11.0/MemoryPressureLab.dll"
$output = Join-Path $env:TEMP 'chapter08-gen2-run'
& "$lab/Compare-ServerGen2.ps1" -Dll $app -Output $output `
  -DotNet (Get-Command dotnet).Source `
  -TraceTool "$tools/dotnet-trace.exe" -Repeats 7
```

### Listing 8-33. Replay the paired capacity workload

Companion source [run-capacity.ps1](src/recipes/Chapter08/OffHeapStudy/scripts/run-capacity.ps1), [Program.cs](src/recipes/Chapter08/OffHeapStudy/load/ManagedVsOffHeap.CoreLoadHarness/Program.cs).

```powershell
& ./scripts/run-capacity.ps1 -DatasetGiB '1,5' -Repetitions 5 `
    -Duration '00:00:10' -NoBuild
```

## Chapter 9. Choose Data Structures by Access Pattern

[Chapter 9 setup and projects](README.md#chapter-9-choose-data-structures-by-access-pattern)

### Listing 9-8. Reproduce both families and verify the fixtures

Companion source [CollectionBenchmarks.csproj](src/recipes/Chapter09/CollectionBenchmarks/CollectionBenchmarks.csproj).

```powershell
$project = 'src/recipes/Chapter09/CollectionBenchmarks'
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

### Listing 9-15. Hold and capture the two snapshot cases in separate processes

Companion source [CollectionBenchmarks.csproj](src/recipes/Chapter09/CollectionBenchmarks/CollectionBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --hold dictionary
dotnet run --project $project -c Release --no-build -- --hold frozen

# In the second terminal, while one worker is waiting.
$mode = 'dictionary' # Use 'frozen' for the other process.
$samplePid = Read-Host 'Enter the PID shown by the worker'
dotnet-dump collect -p $samplePid --type Heap -o "$mode.dmp"
dotnet-dump analyze "$mode.dmp"
```

### Listing 9-16. Verify the snapshot root and inspect backing objects in SOS

Companion source [CollectionBenchmarks.csproj](src/recipes/Chapter09/CollectionBenchmarks/CollectionBenchmarks.csproj).

```
name2ee CollectionBenchmarks.dll SnapshotProbe
dumpclass <probeMethodTable>
dumpobj <retainedAddress>
gcroot -nostacks <retainedAddress>
dumpvc <hashTableMethodTable> <hashTableValueAddress>
dumpobj <arrayAddress>
```

### Listing 9-18. Verify and run the .NET 11 benchmark

Companion source [CollectionBenchmarks.csproj](src/recipes/Chapter09/CollectionBenchmarks/CollectionBenchmarks.csproj).

```powershell
$p = 'src/recipes/Chapter09/CollectionBenchmarks'
dotnet build $p -c Release
dotnet run --project $p -c Release --no-build -- --verify-concurrent
dotnet run --project $p -c Release --no-build -- --filter `
  '*CounterCollectionBenchmarks*' '*ProducerQueueBenchmarks*' '*FrozenSetBenchmarks*' `
  --launchCount 3 --warmupCount 3 --iterationCount 6 --iterationTime 70
```

## Chapter 10. Understand the Cost of a LINQ Query

[Chapter 10 setup and projects](README.md#chapter-10-understand-the-cost-of-a-linq-query)

### Listing 10-2. Verify and run all three benchmark groups

Companion source [LinqBenchmarks.csproj](src/recipes/Chapter10/LinqBenchmarks/LinqBenchmarks.csproj).

```powershell
$project = 'src/recipes/Chapter10/LinqBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

### Listing 10-12. Hold and capture the two cases in separate processes

Companion source [LinqBenchmarks.csproj](src/recipes/Chapter10/LinqBenchmarks/LinqBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --hold deferred
dotnet run --project $project -c Release --no-build -- --hold materialized

# In the second terminal, with one worker waiting.
$mode = 'deferred' # Use 'materialized' for the other capture.
$samplePid = Read-Host 'Enter the PID shown by the worker'
dotnet-dump collect -p $samplePid --type Heap -o "$mode.dmp"
dotnet-dump analyze "$mode.dmp"
```

### Listing 10-13. Inspect the held objects and source array in SOS

Companion source [LinqBenchmarks.csproj](src/recipes/Chapter10/LinqBenchmarks/LinqBenchmarks.csproj).

```
name2ee LinqBenchmarks.dll PipelineProbe
dumpclass <probeMethodTable>
dumpobj <retainedAddress>
gcroot -nostacks <retainedAddress>
dumpheap -stat -type Chapter10Reading[]
dumpobj <sourceAddress>
gcroot -nostacks <sourceAddress>
```

## Chapter 11. Account for CPU and Memory Limits

[Chapter 11 setup and projects](README.md#chapter-11-account-for-cpu-and-memory-limits)

### Listing 11-2. Verify and run both benchmark groups

Companion source [CpuMemoryBenchmarks.csproj](src/recipes/Chapter11/CpuMemoryBenchmarks/CpuMemoryBenchmarks.csproj).

```powershell
$project = 'src/recipes/Chapter11/CpuMemoryBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

### Listing 11-9. Capture the two layouts in separate processes

Companion source [CpuMemoryBenchmarks.csproj](src/recipes/Chapter11/CpuMemoryBenchmarks/CpuMemoryBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --hold rows
dotnet run --project $project -c Release --no-build -- --hold columns

# In the second terminal, with one worker waiting.
$mode = 'rows' # Use 'columns' for the other capture.
$samplePid = Read-Host 'Enter the PID shown by the worker'
dotnet-dump collect -p $samplePid --type Heap -o "$mode.dmp"
dotnet-dump analyze "$mode.dmp"
```

### Listing 11-10. Inspect the root, object sizes, and element counts in SOS

Companion source [CpuMemoryBenchmarks.csproj](src/recipes/Chapter11/CpuMemoryBenchmarks/CpuMemoryBenchmarks.csproj).

```
name2ee CpuMemoryBenchmarks.dll LayoutProbe
dumpclass <probeMethodTable>
dumpobj <retainedAddress>
gcroot -nostacks <retainedAddress>
dumpobj <arrayAddress>
```

### Listing 11-16. Confirm portable vector and scalar dispatch

Companion source [CpuMemoryBenchmarks.csproj](src/recipes/Chapter11/CpuMemoryBenchmarks/CpuMemoryBenchmarks.csproj).

```powershell
# In one session, disable AVX2 only.
$env:DOTNET_EnableAVX2 = '0'
dotnet run --project $project -c Release --no-build -- --verify

# In another session, disable all hardware intrinsics.
$env:DOTNET_EnableHWIntrinsic = '0'
dotnet run --project $project -c Release --no-build -- --verify
```

### Listing 11-17. Capture a separate FullOpts listing for SumAvx2

Companion source [CpuMemoryBenchmarks.csproj](src/recipes/Chapter11/CpuMemoryBenchmarks/CpuMemoryBenchmarks.csproj).

```powershell
$env:DOTNET_TieredCompilation = '0'
$env:DOTNET_JitDisasm = 'SimdChecksums:SumAvx2'
dotnet run --project $project -c Release --no-build -- --verify
```

### Listing 11-18. List the event sources available to WPR

```powershell
wpr -pmcsources
```

## Chapter 12. Quantify Async Costs and ThreadPool Behavior

[Chapter 12 setup and projects](README.md#chapter-12-quantify-async-costs-and-threadpool-behavior)

### Listing 12-9. Verify and benchmark each build separately

Companion source [AsyncBenchmarks.Net11.csproj](src/recipes/Chapter12/AsyncBenchmarks.Net11/AsyncBenchmarks.Net11.csproj), [RuntimeAsyncBenchmarks.csproj](src/recipes/Chapter12/RuntimeAsyncBenchmarks/RuntimeAsyncBenchmarks.csproj).

```powershell
$recipe = 'src/recipes/Chapter12'
$project = "$recipe/AsyncBenchmarks.Net11/AsyncBenchmarks.Net11.csproj"
# $project = "$recipe/RuntimeAsyncBenchmarks/RuntimeAsyncBenchmarks.csproj"
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

### Listing 12-10. Hold the pending and completed operations and collect their dumps

Companion source [Diagnostics.cs](src/recipes/Chapter12/AsyncBenchmarks/Diagnostics.cs).

```powershell
dotnet run --project $project -c Release --no-build -- --heap pending
dotnet run --project $project -c Release --no-build -- --heap completed

# In the second terminal, while the worker waits.
$mode = 'pending' # Use 'completed' for the other capture.
$samplePid = Read-Host 'Enter the PID shown by the worker'
dotnet-dump collect -p $samplePid --type Heap -o "$mode.dmp"
dotnet-dump analyze "$mode.dmp"
```

### Listing 12-11. Find the rooted task and check the payload in SOS

Companion source [Diagnostics.cs](src/recipes/Chapter12/AsyncBenchmarks/Diagnostics.cs).

```
name2ee AsyncBenchmarks.Net11.dll HeapProbe
dumpclass <probeMethodTable>
dumpobj <retainedAddress>
gcroot -nostacks <retainedAddress>
dumpheap -stat -type Chapter12Cell[]
dumpheap -short -mt <payloadMethodTable>
dumpobj <payloadAddress>
gcroot -nostacks <payloadAddress>
```

### Listing 12-12. Observe the queue and capture held worker stacks

Companion source [Diagnostics.cs](src/recipes/Chapter12/AsyncBenchmarks/Diagnostics.cs).

```powershell
dotnet run --project $project -c Release --no-build -- --pool await
dotnet run --project $project -c Release --no-build -- --pool block
dotnet run --project $project -c Release --no-build -- --pool block --hold

# Collect from the held process in a second terminal.
$samplePid = Read-Host 'Enter the PID shown by the worker'
dotnet-dump collect -p $samplePid --type Heap -o pool.dmp
dotnet-dump analyze pool.dmp -c "clrstack -all" -c exit
```

### Listing 12-13. Collect and decode the verifier’s EventPipe markers

Companion source [Program.cs](src/recipes/Chapter12/AsyncBenchmarks/Program.cs).

```powershell
dotnet-trace collect --providers Chapter12-Async:0x0:4 -o verification.nettrace `
  -- dotnet $assembly --verify
dotnet $assembly --read-trace verification.nettrace
```

### Listing 12-14. Inspect each .NET 11 Release assembly

Companion source [Program.cs](src/recipes/Chapter12/AsyncBenchmarks/Program.cs).

```powershell
dotnet $assembly --inspect
```

### Listing 12-17. Verify and run the .NET 11 benchmark

Companion source [TaskSchedulingBenchmarks.cs](src/recipes/Chapter12/AsyncBenchmarks/TaskSchedulingBenchmarks.cs).

```powershell
$p = 'src/recipes/Chapter12/AsyncBenchmarks.Net11'
dotnet build $p -c Release
dotnet run --project $p -c Release --no-build -- --verify-schedulers
dotnet run --project $p -c Release --no-build -- --filter `
  '*TaskSchedulingBenchmarks*' `
  --launchCount 3 --warmupCount 3 --iterationCount 6 --iterationTime 70
```

## Chapter 13. Make CPU Parallelism Pay for Itself

[Chapter 13 setup and projects](README.md#chapter-13-make-cpu-parallelism-pay-for-itself)

### Listing 13-3. Verify and run both benchmark groups

Companion source [ParallelBenchmarks.csproj](src/recipes/Chapter13/ParallelBenchmarks/ParallelBenchmarks.csproj).

```powershell
$project = 'src/recipes/Chapter13/ParallelBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

### Listing 13-14. Capture the two held counter layouts

Companion source [ParallelBenchmarks.csproj](src/recipes/Chapter13/ParallelBenchmarks/ParallelBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --hold packed
dotnet run --project $project -c Release --no-build -- --hold spaced

# In the second terminal, while the worker waits.
$mode = 'packed' # Use 'spaced' for the other capture.
$samplePid = Read-Host 'Enter the PID shown by the worker'
dotnet-dump collect -p $samplePid --type Heap -o "$mode.dmp"
dotnet-dump analyze "$mode.dmp"
```

### Listing 13-15. Inspect the owner, array, root, and heap region in SOS

Companion source [ParallelBenchmarks.csproj](src/recipes/Chapter13/ParallelBenchmarks/ParallelBenchmarks.csproj).

```
name2ee ParallelBenchmarks.dll CounterProbe
dumpclass <probeMethodTable>
dumpobj <retainedAddress>
dumpobj <slotsAddress>
gcroot -nostacks <slotsAddress>
gcwhere <slotsAddress>
```

## Chapter 14. Coordinate Concurrency Under Load

[Chapter 14 setup and projects](README.md#chapter-14-coordinate-concurrency-under-load)

### Listing 14-2. Verify and run both benchmark groups

Companion source [ConcurrencyBenchmarks.csproj](src/recipes/Chapter14/ConcurrencyBenchmarks/ConcurrencyBenchmarks.csproj).

```powershell
$project = 'src/recipes/Chapter14/ConcurrencyBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

### Listing 14-15. Hold each channel and capture the managed heap

Companion source [ConcurrencyBenchmarks.csproj](src/recipes/Chapter14/ConcurrencyBenchmarks/ConcurrencyBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --hold bounded
dotnet run --project $project -c Release --no-build -- --hold unbounded

# In the second terminal, while the worker waits.
$mode = 'bounded' # Use 'unbounded' for the other capture.
$samplePid = Read-Host 'Enter the PID shown by the worker'
dotnet-dump collect -p $samplePid --type Heap -o "$mode.dmp"
dotnet-dump analyze "$mode.dmp"
```

### Listing 14-16. Count messages and verify their channel roots in SOS

Companion source [ConcurrencyBenchmarks.csproj](src/recipes/Chapter14/ConcurrencyBenchmarks/ConcurrencyBenchmarks.csproj).

```
name2ee ConcurrencyBenchmarks.dll ChannelProbe
dumpclass <probeMethodTable>
dumpheap -stat -type Chapter14Message
dumpheap -short -mt <messageMethodTable>
dumpobj <selectedMessageAddress>
gcroot -nostacks <selectedMessageAddress>
```

### Listing 14-21. Verify and run the .NET 11 benchmark

Companion source [ConcurrencyBenchmarks.csproj](src/recipes/Chapter14/ConcurrencyBenchmarks/ConcurrencyBenchmarks.csproj).

```powershell
$p = 'src/recipes/Chapter14/ConcurrencyBenchmarks'
dotnet build $p -c Release
dotnet run --project $p -c Release --no-build -- --verify-primitives
dotnet run --project $p -c Release --no-build -- --filter `
  '*ExclusiveUpdateBenchmarks*' '*SharedReadBenchmarks*' '*VolatilePublicationBenchmarks*' `
  --launchCount 3 --warmupCount 3 --iterationCount 6 --iterationTime 70
```

## Chapter 15. Cross the Native Boundary Deliberately

[Chapter 15 setup and projects](README.md#chapter-15-cross-the-native-boundary-deliberately)

### Listing 15-12. Exact project and native compiler settings

Companion source [InteropBenchmarks.csproj](src/recipes/Chapter15/InteropBenchmarks/InteropBenchmarks.csproj), [build-native.ps1](src/recipes/Chapter15/native/build-native.ps1).

```xml
<TargetFramework>net11.0</TargetFramework>
<AllowUnsafeBlocks>true</AllowUnsafeBlocks>
<PackageReference Include="BenchmarkDotNet"
```

```powershell
                  Version="0.16.0-preview.1" />
cl.exe /nologo /Bv /O2 /LD /MT /TC /W4 /WX
```

### Listing 15-13. Verify equivalence and run all twelve cases

Companion source [InteropBenchmarks.csproj](src/recipes/Chapter15/InteropBenchmarks/InteropBenchmarks.csproj), [build-native.ps1](src/recipes/Chapter15/native/build-native.ps1).

```powershell
$recipe = 'src/recipes/Chapter15'
& "$recipe/native/build-native.ps1"
$project = "$recipe/InteropBenchmarks"
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
dotnet run --project $project -c Release --no-build -- --filter "*" `
  --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100
```

### Listing 15-14. Hold each worker while capturing the real managed heap

Companion source [InteropBenchmarks.csproj](src/recipes/Chapter15/InteropBenchmarks/InteropBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --hold pin
dotnet-dump collect -p PIN_PID --type Heap -o pin.dmp
dotnet run --project $project -c Release --no-build -- --hold copy
dotnet-dump collect -p COPY_PID --type Heap -o copy.dmp
dotnet-dump analyze pin.dmp
dotnet-dump analyze copy.dmp
```

### Listing 15-15. Locate the owner, object, and pinned handle in SOS

Companion source [InteropBenchmarks.csproj](src/recipes/Chapter15/InteropBenchmarks/InteropBenchmarks.csproj).

```
name2ee InteropBenchmarks.dll InteropProbe
dumpclass METHOD_TABLE
dumpobj OBJECT_ADDRESS
gcroot -nostacks OBJECT_ADDRESS
gchandles
```

## Chapter 16. Move Data Through Files, Sockets, and Pipelines

[Chapter 16 setup and projects](README.md#chapter-16-move-data-through-files-sockets-and-pipelines)

### Listing 16-1. Project settings, build, and functional verification

Companion source [IoBenchmarks.csproj](src/recipes/Chapter16/IoBenchmarks/IoBenchmarks.csproj).

```xml
<TargetFramework>net11.0</TargetFramework>
<FrameworkReference Include="Microsoft.AspNetCore.App" />
<PackageReference Include="BenchmarkDotNet" Version="0.16.0-preview.1" />
```

```powershell
$project = 'src/recipes/Chapter16/IoBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
```

### Listing 16-2. Exact PipelineBenchmarks command

Companion source [PipelineBenchmarks.cs](src/recipes/Chapter16/IoBenchmarks/PipelineBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*PipelineBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 10 --iterationTime 100
```

### Listing 16-9. Hold each real pipe read and collect its heap

Companion source [IoBenchmarks.csproj](src/recipes/Chapter16/IoBenchmarks/IoBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --hold borrow
dotnet-dump collect -p BORROW_PID --type Heap -o borrow.dmp
dotnet run --project $project -c Release --no-build -- --hold flatten
dotnet-dump collect -p FLATTEN_PID --type Heap -o flatten.dmp
dotnet-dump analyze borrow.dmp
dotnet-dump analyze flatten.dmp
```

### Listing 16-10. Trace the held buffer in SOS

Companion source [IoBenchmarks.csproj](src/recipes/Chapter16/IoBenchmarks/IoBenchmarks.csproj).

```
name2ee IoBenchmarks.dll PipelineProbe
dumpclass METHOD_TABLE
dumpobj HOLDER_ADDRESS
dumpobj ARRAY_ADDRESS
gcroot -nostacks ARRAY_ADDRESS
```

### Listing 16-14. Exact ConnectionBenchmarks command

Companion source [ConnectionBenchmarks.cs](src/recipes/Chapter16/IoBenchmarks/ConnectionBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*ConnectionBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 10 --invocationCount 64 --unrollFactor 1
```

### Listing 16-18. Exact CompressionBenchmarks command

Companion source [CompressionBenchmarks.cs](src/recipes/Chapter16/IoBenchmarks/CompressionBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*CompressionBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 10 --iterationTime 100
```

## Chapter 17. Build a Measurable ASP.NET Core Request Path

[Chapter 17 setup and projects](README.md#chapter-17-build-a-measurable-aspnet-core-request-path)

### Listing 17-1. Exact project settings, Release build, and verifier

Companion source [RequestBenchmarks.csproj](src/recipes/Chapter17/RequestBenchmarks/RequestBenchmarks.csproj).

```xml
<TargetFramework>net11.0</TargetFramework>
<FrameworkReference Include="Microsoft.AspNetCore.App" />
<PackageReference Include="BenchmarkDotNet" Version="0.16.0-preview.1" />
```

```powershell
$project = 'src/recipes/Chapter17/RequestBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
```

### Listing 17-8. Exact BurstBenchmarks command

Companion source [BurstBenchmarks.cs](src/recipes/Chapter17/RequestBenchmarks/BurstBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*BurstBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --invocationCount 128 --unrollFactor 1
```

### Listing 17-9. Run the recovery probes and hold each actual heap

Companion source [RequestBenchmarks.csproj](src/recipes/Chapter17/RequestBenchmarks/RequestBenchmarks.csproj).

```powershell
dotnet run --project $project -c Release --no-build -- --recovery 8
dotnet run --project $project -c Release --no-build -- --recovery 2
dotnet run --project $project -c Release --no-build -- --hold 8
dotnet-dump collect -p EIGHT_PID --type Heap -o retain-eight.dmp
dotnet run --project $project -c Release --no-build -- --hold 2
dotnet-dump collect -p TWO_PID --type Heap -o retain-two.dmp
```

### Listing 17-10. Trace the arrays the real pool still owns

Companion source [RequestBenchmarks.csproj](src/recipes/Chapter17/RequestBenchmarks/RequestBenchmarks.csproj).

```
name2ee RequestBenchmarks.dll BurstProbe
dumpclass METHOD_TABLE
dumpobj POOL_ADDRESS
dumparray SLOTS_ADDRESS
dumpobj BUFFER_ADDRESS
gcroot -nostacks BUFFER_ADDRESS
gcwhere BUFFER_ADDRESS
```

### Listing 17-16. Exact ProtocolBenchmarks command

Companion source [ProtocolBenchmarks.cs](src/recipes/Chapter17/RequestBenchmarks/ProtocolBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*ProtocolBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --invocationCount 128 --unrollFactor 1
```

## Chapter 18. Measure Data Access Where It Executes

[Chapter 18 setup and projects](README.md#chapter-18-measure-data-access-where-it-executes)

### Listing 18-1. Private LocalDB fixture, Release build, and verification

Companion source [ChapterDb.cs](src/recipes/Chapter18/DataAccessBenchmarks/ChapterDb.cs), [Program.cs](src/recipes/Chapter18/DataAccessBenchmarks/Program.cs).

```powershell
SqlLocalDB create HPNetChapter18 17.0 -s
$recipe = 'src/recipes/Chapter18'
$project = "$recipe/DataAccessBenchmarks"
sqlcmd -S '(localdb)\HPNetChapter18' -E -C -b -i "$recipe/setup.sql"
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
```

### Listing 18-4. Exact CollectionBenchmarks command

Companion source [CollectionBenchmarks.cs](src/recipes/Chapter18/DataAccessBenchmarks/CollectionBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*CollectionBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 10 --iterationTime 100
```

### Listing 18-6. Exact ProjectionBenchmarks command

Companion source [ProjectionBenchmarks.cs](src/recipes/Chapter18/DataAccessBenchmarks/ProjectionBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*ProjectionBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 10 --iterationTime 100
```

### Listing 18-7. Save the actual generated commands, plans, and read counts

Companion source [SqlPlanProbe.cs](src/recipes/Chapter18/DataAccessBenchmarks/SqlPlanProbe.cs).

```powershell
$plans = Join-Path (Get-Location) "BenchmarkDotNet.Artifacts/chapter18-plans"
dotnet run --project $project -c Release --no-build -- --plans $plans
```

### Listing 18-8. Capture the actual buffered and streaming managed heaps

Companion source [ReadLifetimeProbe.cs](src/recipes/Chapter18/DataAccessBenchmarks/ReadLifetimeProbe.cs).

```powershell
dotnet run --project $project -c Release --no-build -- --hold buffered
dotnet-dump collect -p BUFFERED_PID --type Heap -o buffered.dmp
dotnet run --project $project -c Release --no-build -- --hold streamed
dotnet-dump collect -p STREAMED_PID --type Heap -o streamed.dmp
```

### Listing 18-9. Locate the holder, list or current item, and managed root

Companion source [ReadLifetimeProbe.cs](src/recipes/Chapter18/DataAccessBenchmarks/ReadLifetimeProbe.cs).

```
dumpheap -stat -type OrderSummary
name2ee DataAccessBenchmarks.dll ReadLifetimeProbe
dumpclass METHOD_TABLE
dumpobj HOLDER_ADDRESS
dumpobj ROW_ADDRESS
gcroot -nostacks ROW_ADDRESS
```

### Listing 18-13. Exact WriteBenchmarks command

Companion source [WriteBenchmarks.cs](src/recipes/Chapter18/DataAccessBenchmarks/WriteBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*WriteBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 10 --invocationCount 8 --unrollFactor 1
```

## Chapter 19. Control Latency Across Service Boundaries

[Chapter 19 setup and projects](README.md#chapter-19-control-latency-across-service-boundaries)

### Listing 19-1. Exact build and verification commands

Companion source [BoundaryBenchmarks.csproj](src/recipes/Chapter19/BoundaryBenchmarks/BoundaryBenchmarks.csproj).

```xml
<TargetFramework>net11.0</TargetFramework>
<FrameworkReference Include="Microsoft.AspNetCore.App" />
<PackageReference Include="BenchmarkDotNet" Version="0.16.0-preview.1" />
<PackageReference Include="RabbitMQ.Client" Version="7.2.0" />
```

```powershell
$project = 'src/recipes/Chapter19/BoundaryBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
```

### Listing 19-7. Exact CacheBenchmarks job

Companion source [CacheBenchmarks.cs](src/recipes/Chapter19/BoundaryBenchmarks/CacheBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*CacheBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --invocationCount 1 --unrollFactor 1
```

### Listing 19-12. Exact RetryBenchmarks job

Companion source [RetryBenchmarks.cs](src/recipes/Chapter19/BoundaryBenchmarks/RetryBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*RetryBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --iterationTime 100
```

### Listing 19-13. Exact local broker configuration on a Linux Docker engine

Companion source [BrokerBenchmarks.cs](src/recipes/Chapter19/BoundaryBenchmarks/BrokerBenchmarks.cs).

```powershell
$digest = 'sha256:3b98915b2524f4a035b6168bd8bb9dc290da4940929b4f65c2b1a79f1fdd660f'
$image = "rabbitmq:4.2.2@$digest"
$boot = 'umask 077; openssl rand -hex 32 > /var/lib/rabbitmq/.erlang.cookie; exec rabbitmq-server'
docker run -d --name hpnet-chapter19-live --cpus 2 --memory 512m `
  --user "999:999" --tmpfs "/var/lib/rabbitmq:rw,uid=999,gid=999,mode=0700" `
  -p "127.0.0.1:5679:5672" -e RABBITMQ_DEFAULT_USER=hpnetchapter19 `
  -e RABBITMQ_DEFAULT_PASS=chapter19-local-fixture --entrypoint sh $image -c $boot
docker exec hpnet-chapter19-live rabbitmq-diagnostics -q ping
docker exec hpnet-chapter19-live rabbitmq-diagnostics -q server_version
```

### Listing 19-17. Payload bytes and exact broker job

Companion source [BrokerBenchmarks.cs](src/recipes/Chapter19/BoundaryBenchmarks/BrokerBenchmarks.cs).

```csharp
private static byte[] CreatePayload(int index)
{
    var bytes = new byte[PayloadBytes];
    bytes.AsSpan(sizeof(int)).Fill(149);
    BinaryPrimitives.WriteInt32LittleEndian(bytes, index);
    return bytes;
}

```

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*BrokerBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --invocationCount 1 --unrollFactor 1
```

### Listing 19-18. Capture both live delivery windows

Companion source [DeliveryProbe.cs](src/recipes/Chapter19/BoundaryBenchmarks/DeliveryProbe.cs).

```powershell
dotnet run --project $project -c Release --no-build -- --hold 1
dotnet-dump collect -p WINDOW_ONE_PID --type Heap -o prefetch-one.dmp
dotnet run --project $project -c Release --no-build -- --hold 32
dotnet-dump collect -p WINDOW_32_PID --type Heap -o prefetch-32.dmp
```

### Listing 19-19. Trace the application-owned delivery bodies in SOS

Companion source [DeliveryProbe.cs](src/recipes/Chapter19/BoundaryBenchmarks/DeliveryProbe.cs).

```
dumpheap -stat -type RetainedDelivery
name2ee BoundaryBenchmarks.dll DeliveryProbe
dumpclass METHOD_TABLE
dumparray ARRAY_ADDRESS
dumpobj DELIVERY_ADDRESS
dumpobj PAYLOAD_ADDRESS
gcroot -nostacks PAYLOAD_ADDRESS
```

## Chapter 20. Investigate a Production Regression

[Chapter 20 setup and projects](README.md#chapter-20-investigate-a-production-regression)

### Listing 20-1. Exact live counter settings

```powershell
$runtime = "System.Runtime[dotnet.process.cpu.time,dotnet.gc.heap.total_allocated," +
  "dotnet.gc.last_collection.heap.size,dotnet.gc.pause.time,dotnet.thread_pool.queue.length," +
  "dotnet.thread_pool.thread.count,dotnet.monitor.lock_contentions," +
  "dotnet.process.memory.working_set]"
$meters = "$runtime,Microsoft.AspNetCore.Hosting"
dotnet-counters collect -p WORKER_PID --counters $meters `
  --refresh-interval 1 --duration 00:00:00:11 --format csv -o runtime.csv
```

### Listing 20-2. Exact .NET 11 build, configuration, and verifier

Companion source [RegressionBenchmarks.csproj](src/recipes/Chapter20/RegressionBenchmarks/RegressionBenchmarks.csproj).

```xml
<TargetFramework>net11.0</TargetFramework>
<FrameworkReference Include="Microsoft.AspNetCore.App" />
<PackageReference Include="BenchmarkDotNet" Version="0.16.0-preview.1" />
<PackageReference Include="Microsoft.Diagnostics.Tracing.TraceEvent" Version="3.2.4" />
```

```powershell
$project = 'src/recipes/Chapter20/RegressionBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
```

### Listing 20-5. Exact SamplingBenchmarks job

Companion source [SamplingBenchmarks.cs](src/recipes/Chapter20/RegressionBenchmarks/SamplingBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*SamplingBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --iterationTime 100
```

### Listing 20-10. Exact RequestBenchmarks job

Companion source [RequestBenchmarks.cs](src/recipes/Chapter20/RegressionBenchmarks/RequestBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*RequestBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --iterationTime 100
```

### Listing 20-13. Capture the regression and repair in separate EventPipe traces

Companion source [RequestBenchmarks.cs](src/recipes/Chapter20/RegressionBenchmarks/RequestBenchmarks.cs), [TraceReader.cs](src/recipes/Chapter20/RegressionBenchmarks/TraceReader.cs).

```powershell
$dll = "$project/bin/Release/net11.0/RegressionBenchmarks.dll"
$profiles = "gc-verbose,dotnet-sampled-thread-time"
$provider = "Chapter20-Regression:0x1:4"
foreach ($mode in @("rebuild", "reuse")) {
  dotnet-trace collect --profile $profiles --providers $provider --show-child-io `
    --format Speedscope --output "$mode.nettrace" -- dotnet $dll --exercise $mode spans
  dotnet $dll --verify-trace "$mode.nettrace"
  dotnet-trace report "$mode.nettrace" topN --inclusive -n 30
}
```

### Listing 20-16. Exact RetentionBenchmarks job

Companion source [RetentionBenchmarks.cs](src/recipes/Chapter20/RegressionBenchmarks/RetentionBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*RetentionBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --iterationTime 100
```

### Listing 20-18. Collect the heap and GC graph from each printed PID

Companion source [RetentionBenchmarks.cs](src/recipes/Chapter20/RegressionBenchmarks/RetentionBenchmarks.cs).

```powershell
dotnet $dll --hold all
dotnet-dump collect -p ALL_PID --type Heap -o all.dmp
dotnet-gcdump collect -p ALL_PID -o all.gcdump
dotnet $dll --hold latest32
dotnet-dump collect -p LATEST_PID --type Heap -o latest32.dmp
dotnet-gcdump collect -p LATEST_PID -o latest32.gcdump
```

### Listing 20-19. Trace one retained body through its references in SOS

Companion source [RetentionBenchmarks.cs](src/recipes/Chapter20/RegressionBenchmarks/RetentionBenchmarks.cs).

```
name2ee RegressionBenchmarks.dll RetentionBenchmarks
dumpclass OWNER_METHOD_TABLE
dumpobj STORE_ADDRESS
dumpheap -stat -type OwnedReply
dumpheap -short -mt OWNED_REPLY_METHOD_TABLE
dumpobj REPLY_ADDRESS
dumpobj BODY_ADDRESS
gcroot -nostacks BODY_ADDRESS
```

## Chapter 21. Case Studies and Decisions Under Load

[Chapter 21 setup and projects](README.md#chapter-21-case-studies-and-decisions-under-load)

### Listing 21-1. Exact build and live journal experiment

Companion source [FlowProbe.cs](src/recipes/Chapter21/CaseStudyBenchmarks/FlowProbe.cs), [CaseStudyBenchmarks.csproj](src/recipes/Chapter21/CaseStudyBenchmarks/CaseStudyBenchmarks.csproj).

```xml
<TargetFramework>net11.0</TargetFramework>
<FrameworkReference Include="Microsoft.AspNetCore.App" />
<PackageReference Include="Apache.Avro" Version="1.12.1" />
<PackageReference Include="BenchmarkDotNet" Version="0.16.0-preview.1" />
<PackageReference Include="Google.Protobuf" Version="3.33.5" />
<PackageReference Include="Grpc.AspNetCore" Version="2.76.0" />
<PackageReference Include="Microsoft.AspNetCore.SignalR.Client" Version="11.0.0" />
<PackageReference Include="RabbitMQ.Client" Version="7.2.0" />
<Protobuf Include="reading.proto" />
```

```powershell
$project = 'src/recipes/Chapter21/CaseStudyBenchmarks'
dotnet --version
dotnet build $project -c Release
dotnet run --project $project -c Release --no-build -- --verify
$journal = Join-Path $env:TEMP ("reading-" + [guid]::NewGuid() + ".bin")
dotnet run --project $project -c Release --no-build -- --flow $journal
$canceled = Join-Path $env:TEMP ("reading-canceled-" + (New-Guid) + ".bin")
dotnet run --project $project -c Release --no-build -- `
  --verify-flow-cancellation $canceled
```

### Listing 21-8. Exact FeedBenchmarks job

Companion source [FeedBenchmarks.cs](src/recipes/Chapter21/CaseStudyBenchmarks/FeedBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*FeedBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --invocationCount 1 --unrollFactor 1
```

### Listing 21-15. Exact CodecBenchmarks job

Companion source [CodecBenchmarks.cs](src/recipes/Chapter21/CaseStudyBenchmarks/CodecBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*CodecBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --iterationTime 100
```

### Listing 21-22. Exact TransportBenchmarks job

Companion source [TransportBenchmarks.cs](src/recipes/Chapter21/CaseStudyBenchmarks/TransportBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*TransportBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --iterationTime 100
```

### Listing 21-24. Capture the two actual held heaps

Companion source [CodecBenchmarks.cs](src/recipes/Chapter21/CaseStudyBenchmarks/CodecBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- --hold json
dotnet-dump collect -p JSON_PID --type Heap -o json.dmp
dotnet run --project $project -c Release --no-build -- --hold protobuf
dotnet-dump collect -p PROTOBUF_PID --type Heap -o protobuf.dmp
```

### Listing 21-25. Extract the encoded payload sizes and root chain with SOS

Companion source [CaseStudyBenchmarks.csproj](src/recipes/Chapter21/CaseStudyBenchmarks/CaseStudyBenchmarks.csproj).

```
name2ee CaseStudyBenchmarks.dll CodecBenchmarks
dumpclass OWNER_METHOD_TABLE
dumparray STAGING_ARRAY_ADDRESS
dumpobj WRAPPER_ADDRESS
dumpobj PAYLOAD_ADDRESS
dumpheap -stat -type WireBuffer
gcroot -nostacks PAYLOAD_ADDRESS
```

### Listing 21-27. Exact SearchBenchmarks job

Companion source [SearchBenchmarks.cs](src/recipes/Chapter21/CaseStudyBenchmarks/SearchBenchmarks.cs).

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter "*SearchBenchmarks*" --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --iterationTime 100
```

## Appendix B. Read a Performance Artifact

[Appendix B reproduction guide](READ-ARTIFACTS.md)

### Listing B-2. Capture the tiered JIT output from the book’s loop

Companion source [Program.cs](src/recipes/Chapter03/TieringAudit/Program.cs).

```powershell
$project = 'src/recipes/Chapter03/TieringAudit'
dotnet build $project -c Release
$env:DOTNET_TieredCompilation = '1'
$env:DOTNET_JitDisasm = 'PacketAccounting:SumPayloadBytes'
dotnet run --project $project -c Release --no-build -- loop > loop.txt
Remove-Item Env:DOTNET_JitDisasm, Env:DOTNET_TieredCompilation
```

### Listing B-4. Inspect the live reply type after collection

Companion source [RetentionBenchmarks.cs](src/recipes/Chapter20/RegressionBenchmarks/RetentionBenchmarks.cs).

```
eeversion
dumpheap -stat -type OwnedReply
dumpheap -short -mt METHOD_TABLE
dumpobj REPLY_ADDRESS
dumpobj BODY_ADDRESS
gcroot -nostacks BODY_ADDRESS
```
