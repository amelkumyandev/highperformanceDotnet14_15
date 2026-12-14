# Reproduce a Result

Start with the chapter and the result label. The links below open the reproduction commands at the corresponding .NET 11 companion revisions. Keep the workload, runtime build and benchmark settings together when you record a result.

Use the [evidence index](EVIDENCE.md) to locate the book's recorded table, figure, or diagnostic inputs. For an end-to-end check of the current checkout, run [the repository verifier](README.md).

Chapter 8.6 uses the [original .NET 10 cache study toolchain](src/recipes/Chapter08/OffHeapStudy/README.md). Its comparison and reproduction use SDK 10.0.300 and runtime 10.0.8.

## Install and pin the toolchain

Use PowerShell 7 on Windows x64 for the worked example. Install Git and allow the .NET CLI to restore the published packages. Start with a new run directory. The pinned SDK supplies both .NET 11.0.0 shared frameworks used by the example. [Microsoft's .NET install-script reference](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-install-script) · [SDK selection with global.json](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)

```powershell
$ErrorActionPreference = 'Stop'
$run = Join-Path $env:TEMP ('hpnet-appendix-a-' + (New-Guid).ToString('N'))
$sdk = Join-Path $run 'dotnet'
$repo = Join-Path $run 'book'
$evidence = Join-Path $run 'evidence'
New-Item -ItemType Directory -Path $run, $evidence | Out-Null
if ($run -match ',') { throw 'Choose a run directory without commas.' }
$run

$install = Join-Path $run 'dotnet-install.ps1'
Invoke-WebRequest 'https://dot.net/v1/dotnet-install.ps1' -OutFile $install
& $install -Version '11.0.100' -Architecture x64 -InstallDir $sdk -NoPath
$env:DOTNET_ROOT = $sdk
$env:DOTNET_ROOT_X64 = $sdk
$env:Path = "$sdk;$env:Path"
Set-Location $run
dotnet new globaljson --sdk-version 11.0.100 --roll-forward disable
if ($LASTEXITCODE -ne 0) { throw 'SDK pin creation failed.' }
if ((dotnet --version) -ne '11.0.100') { throw 'Wrong SDK.' }
dotnet --info | Set-Content (Join-Path $evidence 'dotnet-info.txt')
dotnet --list-runtimes | Tee-Object (Join-Path $evidence 'runtimes.txt')
```

## Verify your first recipe

From the companion checkout root on SDK 11.0.100, run the Chapter 2 parsing fixture check. The project targets `net11.0` and uses C# 15. The check needs the SDK and restored packages.

```powershell
$recipe = 'src/recipes/Chapter02/FieldParsingBenchmarks'
dotnet run --project $recipe -c Release -- --verify
```

```text
Verified all 16 fields with both parsers.
Verified all 256 fields with both parsers.
```

The two lines confirm that the substring and span parsers returned the expected values for both batch sizes. The `--verify` path runs the fixture checks. Use the [Chapter 2 benchmark commands](README.md#chapter-2-build-experiments-that-survive-repetition) when you are ready to time the comparison.

## Run the Chapter 21 benchmarks

Clone the measured revision, build in Release and run the fixture verifier. The verifier checks exact round-trip outputs, HTTP streaming, SignalR sequence accounting and delimiter results. The two timed streaming paths listen locally. RabbitMQ is needed for the separate `--flow` probe in Chapter 21.

The worked run below retains its original revision. Use the updated companion commands for the [Chapter 6 runtime gate](README.md#chapter-6-choose-jit-readytorun-or-native-aot), [Chapter 18 commit check](README.md#chapter-18-measure-data-access-where-it-executes), and [Chapter 21 shutdown checks and revised SignalR timings](README.md#chapter-21-case-studies-and-decisions-under-load).

```powershell
$revision = 'fa22fcdccf73cae581a76f65c0b59812b2c9f7cd'
git clone 'https://github.com/amelkumyandev/highperformanceDotnet14_15.git' $repo
if ($LASTEXITCODE -ne 0) { throw 'Clone failed.' }
Set-Location $repo
$checks = Join-Path $run 'checks'
Copy-Item 'scripts/appendix-a' $checks -Recurse
git rev-parse HEAD | Set-Content (Join-Path $evidence 'checks-revision.txt')
git switch --detach $revision
if ($LASTEXITCODE -ne 0) { throw 'Revision checkout failed.' }
if ((git rev-parse HEAD) -ne $revision) { throw 'Wrong revision.' }
git rev-parse HEAD | Set-Content (Join-Path $evidence 'revision.txt')
if (git status --porcelain) { throw 'Expected a clean checkout.' }

$project = 'src/recipes/Chapter21/CaseStudyBenchmarks/CaseStudyBenchmarks.csproj'
dotnet build HighPerformanceDotNet.slnx -c Release |
  Tee-Object (Join-Path $evidence 'solution-build.txt')
if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }
dotnet msbuild $project -p:Configuration=Release `
  -getProperty:TargetFramework,LangVersion,Configuration,Optimize |
  Set-Content (Join-Path $evidence 'project-settings.json')
if ($LASTEXITCODE -ne 0) { throw 'Project settings check failed.' }
dotnet run --project $project -c Release --no-build -- --verify |
  Tee-Object (Join-Path $evidence 'verify.txt')
if ($LASTEXITCODE -ne 0) { throw 'Fixture verification failed.' }
```

Each suite uses a fresh artifacts directory. All eleven cases run three launches each with four warmups and twelve measured iterations. The feed uses one invocation per iteration. The other jobs use a 100 ms iteration target with automatic invocation counts.

```powershell
foreach ($suite in @('Feed', 'Codec', 'Transport', 'Search')) {
  $artifacts = Join-Path $evidence $suite
  New-Item -ItemType Directory -Path $artifacts | Out-Null
  $job = if ($suite -eq 'Feed') {
    @('--invocationCount','1','--unrollFactor','1')
  } else { @('--iterationTime','100') }
  dotnet run --project $project -c Release --no-build -- `
    --filter "*${suite}Benchmarks*" --launchCount 3 --warmupCount 4 `
    --iterationCount 12 @job --artifacts $artifacts |
    Tee-Object (Join-Path $artifacts 'console.log')
  if ($LASTEXITCODE -ne 0) { throw "$suite benchmark failed." }
}
```

The verifier checks each method and parameter tuple against the case manifest. It checks the job settings, warmups, measured iterations, runtime and exit in each launch, then matches the CSV row to the console summary. It records the source revision and SHA-256 fingerprints of the console, CSV and HTML. Run the check before moving the evidence because the console names the original export paths.

```powershell
$csv = Join-Path $evidence 'Codec/results/CodecBenchmarks-report.csv'
Import-Csv $csv | Select-Object Method, Mean, Error, StdDev, Allocated
```

```powershell
& (Join-Path $checks 'Confirm-Chapter21Run.ps1') -Evidence $evidence
Get-Content (Join-Path $evidence 'chapter21-verification.json')
```

Matched cases and settings make the timing comparison interpretable. Host load, processor operation and OS scheduling can still differ. The same JSON case averaged 35.00 µs in Chapter 21 and 71.49 µs in the original Appendix A replay, with 39.73 KB allocated in both. The measurements establish the variation.

## Capture the matching live heaps

Install the pinned collector into the run directory. The worker opens in its own window, prints READY and its PID, and waits for Enter. The launcher records its PID, full DLL path and UTC start time. Repeat with `$mode = 'protobuf'` after releasing the JSON worker. [Microsoft's dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```powershell
$tools = Join-Path $run 'tools'
dotnet tool install dotnet-dump --tool-path $tools --version 10.0.750501
if ($LASTEXITCODE -ne 0) { throw 'dotnet-dump installation failed.' }
$dumper = Join-Path $tools 'dotnet-dump.exe'
& $dumper --version | Tee-Object (Join-Path $evidence 'dotnet-dump-version.txt')

$mode = 'json'
$dll = (Get-Item (Join-Path (Split-Path -Parent $project) `
  'bin/Release/net11.0/CaseStudyBenchmarks.dll')).FullName
$arguments = @('exec','--fx-version','11.0.0',('"{0}"' -f $dll),'--hold',$mode)
$held = Start-Process (Join-Path $sdk 'dotnet.exe') -ArgumentList $arguments -PassThru
[ordered]@{
  Pid = $held.Id; Dll = $dll; Mode = $mode
  StartedUtcTicks = $held.StartTime.ToUniversalTime().Ticks
} | ConvertTo-Json | Set-Content (Join-Path $evidence "$mode-worker.json")
```

In a second PowerShell window, enter the printed run directory and mode. Match the READY PID to the launch receipt. The check verifies the live process start time, full DLL path and mode immediately before collection. Keep the worker waiting until collection finishes. [Win32_Process](https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/win32-process) · [Process.StartTime](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.starttime)

```powershell
$ErrorActionPreference = 'Stop'
$run = Read-Host 'Run directory printed above'
$sdk = Join-Path $run 'dotnet'
$env:DOTNET_ROOT = $sdk
$env:DOTNET_ROOT_X64 = $sdk
$evidence = Join-Path $run 'evidence'
$dumper = Join-Path $run 'tools/dotnet-dump.exe'
$mode = Read-Host 'Mode (json or protobuf)'
if ($mode -notin @('json','protobuf')) { throw 'Unknown hold mode.' }
$held = Get-Content (Join-Path $evidence "$mode-worker.json") -Raw | ConvertFrom-Json
$samplePid = [int](Read-Host 'PID printed by the READY worker')
if ($samplePid -ne $held.Pid -or $mode -ne $held.Mode) { throw 'Worker differs from receipt.' }
$check = Join-Path $run 'checks/Confirm-HeapWorker.ps1'
& $check -SamplePid $samplePid -Dll $held.Dll -Mode $mode -StartedUtcTicks $held.StartedUtcTicks
$dumpFile = Join-Path $evidence "$mode.dmp"
& $dumper collect -p $samplePid --type Heap -o $dumpFile
if ($LASTEXITCODE -ne 0) { throw 'Heap capture failed.' }
Get-FileHash $dumpFile -Algorithm SHA256 |
  Format-List | Out-File (Join-Path $evidence "$mode-sha256.txt")
```

With the captured file in the second window, print the runtime and heap statistics, then open the interactive analyzer.

```powershell
& $dumper analyze $dumpFile -c 'eeversion' `
  -c 'dumpheap -stat -type WireBuffer' -c exit |
  Tee-Object (Join-Path $evidence "$mode-sos.txt")
if ($LASTEXITCODE -ne 0) { throw 'SOS analysis failed.' }
& $dumper analyze $dumpFile
```

Use the actual addresses reported in the analyzer in place of the capitalized values. Inspect the static owner and a sample payload. Both workers hold 64 owned batches covering 8,192 readings. The JSON and Protobuf arrays contain 10,323 and 3,659 data bytes per batch, respectively. The object addresses identify objects within their own dumps.

```text
name2ee CaseStudyBenchmarks.dll CodecBenchmarks
dumpclass OWNER_METHOD_TABLE
dumparray STAGING_ARRAY_ADDRESS
dumpobj WRAPPER_ADDRESS
dumpobj PAYLOAD_ADDRESS
gcroot -nostacks PAYLOAD_ADDRESS
exit
```

## Record the run

Keep the raw process logs, CSV and HTML reports, verified output, project settings, resolved packages and hardware and OS information. Keep raw dumps in controlled storage and share the necessary SOS excerpts when appropriate. [Microsoft's dump guidance](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dumps)

```powershell
$os = Get-CimInstance Win32_OperatingSystem
$cpu = Get-CimInstance Win32_Processor
$os | Select-Object Caption, Version, BuildNumber, OSArchitecture, FreePhysicalMemory |
  Format-List | Out-File (Join-Path $evidence 'host.txt')
$cpu | Select-Object Name, NumberOfCores, NumberOfLogicalProcessors |
  Format-List | Out-File (Join-Path $evidence 'host.txt') -Append
powercfg /GETACTIVESCHEME | Out-File (Join-Path $evidence 'host.txt') -Append
Get-Item Env:DOTNET_ROOT, Env:DOTNET_ROOT_X64 |
  Format-List | Out-File (Join-Path $evidence 'host.txt') -Append
$caseBuild = Split-Path -Parent $project
Copy-Item (Join-Path $caseBuild 'obj/project.assets.json') $evidence
Copy-Item (Join-Path $caseBuild 'bin/Release/net11.0/CaseStudyBenchmarks.runtimeconfig.json') $evidence
```

Read the outputs with the [Appendix B artifact walkthrough](READ-ARTIFACTS.md).

## Replay the community talk comparisons

From a comma-free checkout, put the pinned Windows x64 SDK 11.0.100 first on PATH and set `DOTNET_ROOT_X64` to its installation directory. Build Release with the checked-in lock files. Each timed case uses .NET 11.0.0 build 11.0.26.53018 with three launches, four warmups, and ten iterations per launch with a 100 ms target. The evidence uses the HTML report and verified console records.

```powershell
dotnet restore HighPerformanceDotNet.slnx --locked-mode
dotnet build HighPerformanceDotNet.slnx -c Release --no-restore
$out = Join-Path $env:TEMP ('hpnet-talk-' + [guid]::NewGuid().ToString('N'))
$suites = @(
    @{ Chapter='03'; Project='InliningBenchmarks'; Filter='InliningBenchmarks' }
    @{ Chapter='05'; Project='DataOwnership'; Filter='WindowBenchmarks' }
    @{ Chapter='05'; Project='DataOwnership'; Filter='TransientValueBenchmarks' }
    @{ Chapter='08'; Project='PoolingBenchmarks'; Filter='LargeBufferBenchmarks' }
    @{ Chapter='11'; Project='CpuMemoryBenchmarks'; Filter='FieldOrderBenchmarks' }
)
foreach ($suite in $suites) {
    $folder = 'src/recipes/Chapter' + $suite.Chapter + '/' + $suite.Project
    $dll = "$folder/bin/Release/net11.0/$($suite.Project).dll"
    dotnet exec --fx-version 11.0.0 $dll --filter "*$($suite.Filter)*" `
        --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100 `
        --artifacts (Join-Path $out $suite.Filter)
    if ($LASTEXITCODE) { throw "Failed to run $($suite.Filter)." }
}
```

For the separate optimized inlining capture, set `DOTNET_TieredCompilation=0` and `DOTNET_JitDisasm=InliningBenchmarks:*Loop` in a new shell. Run `dotnet exec --fx-version 11.0.0 src/recipes/Chapter03/InliningBenchmarks/bin/Release/net11.0/InliningBenchmarks.dll --verify` there. The timings used the default tiering policy.

[Inlining evidence](evidence/index/chapter-03.md#benchmark-result-table-3-1) · [Window and value evidence](evidence/index/chapter-05.md#benchmark-result-table-5-5) · [Rental evidence](evidence/index/chapter-08.md#benchmark-result-table-8-9) · [Field-order evidence](evidence/index/chapter-11.md#benchmark-result-table-11-3)

## Reproduce the Chapter 14 and Chapter 18 comparisons

Use the PowerShell 7 session and pinned SDK directory `$sdk` from the toolchain section. Both projects use SDK 11.0.100, C# 15, `net11.0`, and Release builds with locked dependencies. The runners pass `--fx-version 11.0.0`, and the environment below disables runtime roll-forward. Clone to a short, comma-free path outside the earlier worked example so the generated Chapter 18 benchmark executables can load SqlClient's native library. [Microsoft's SDK selection reference](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)

```powershell
$ErrorActionPreference = 'Stop'
$folder = 'hpa' + [IO.Path]::GetRandomFileName().Split('.')[0]
$comparisonRoot = Join-Path $env:USERPROFILE $folder
$comparisonRepo = Join-Path $comparisonRoot 'book'
$comparisonRevision = 'd227f4fff078b756976daf2a8110a2948b994ce0'
$comparisonEvidence = Join-Path $comparisonRoot 'results'
New-Item -ItemType Directory -Path $comparisonRoot, $comparisonEvidence | Out-Null
$url = 'https://github.com/amelkumyandev/highperformanceDotnet14_15.git'
git clone $url $comparisonRepo
if ($LASTEXITCODE) { throw 'Clone failed.' }
Set-Location $comparisonRepo
git switch --detach $comparisonRevision
if ($LASTEXITCODE -or (git rev-parse HEAD) -ne $comparisonRevision) {
    throw 'Wrong revision.'
}
if (git status --porcelain) { throw 'Expected a clean checkout.' }

$env:DOTNET_ROOT = $sdk
$env:DOTNET_ROOT_X64 = $sdk
$env:DOTNET_ROLL_FORWARD = 'Disable'
$env:Path = "$sdk;$env:Path"
if ((dotnet --version) -ne '11.0.100') { throw 'Wrong SDK.' }
dotnet --list-runtimes | Tee-Object (Join-Path $comparisonEvidence 'runtimes.txt')
```

### Chapter 14. HTTP concurrency and staged CPU work

Benchmark Result Tables 14-6 through 14-9 use the same 96-item HTTP fixture. The runner verifies the received bytes and compression output, runs `IoBenchmarks` and `MixedBenchmarks`, and then collects the instrumented observations. The BenchmarkDotNet jobs use three launches, four warm-ups, ten measured iterations, and a 200 ms iteration target. The separate instrumented pass uses four warm-up and 20 recorded batches per case. [Chapter 14 runner](src/recipes/Chapter14/WorkloadComparison/Run-Comparison.ps1) · [Chapter 14 evidence](evidence/index/chapter-14.md#compare-concurrency-and-cpu-parallelism)

```powershell
$chapter14 = Join-Path $comparisonEvidence 'chapter14'
& './src/recipes/Chapter14/WorkloadComparison/Run-Comparison.ps1' -Artifacts $chapter14
```

### Chapter 18. EF Core, Dapper, and ADO.NET

Use SQL Server 2025 Express LocalDB and `sqlcmd` on Windows x64. The measured fixture used LocalDB 17.0.4025.3. The setup targets the dedicated `HPNetChapter18` database. The runner verifies read results and commit and rollback behavior before running the four suites for Benchmark Result Tables 18-4 through 18-7. Each case uses three launches, four warm-ups, and ten measured iterations. The three read jobs use a 100 ms iteration target. The commit job uses 32 invocations per iteration and an unroll factor of one. [Microsoft's LocalDB guide](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb?view=sql-server-ver17) · [Chapter 18 runner](src/recipes/Chapter18/DataAccessComparison/Run-Comparison.ps1) · [Chapter 18 evidence](evidence/index/chapter-18.md#ef-core-dapper-and-adonet-comparison)

```powershell
if ((& SqlLocalDB info) -notcontains 'HPNetChapter18') {
    SqlLocalDB create HPNetChapter18 17.0
    if ($LASTEXITCODE) { throw 'LocalDB creation failed.' }
}
SqlLocalDB start HPNetChapter18
if ($LASTEXITCODE) { throw 'LocalDB start failed.' }
sqlcmd -S '(localdb)\HPNetChapter18' -E -C -b -i 'src/recipes/Chapter18/setup.sql'
if ($LASTEXITCODE) { throw 'LocalDB setup failed.' }

$chapter18 = Join-Path $comparisonEvidence 'chapter18'
& './src/recipes/Chapter18/DataAccessComparison/Run-Comparison.ps1' -Artifacts $chapter18
```

For each job, open the raw CSV under its `results` directory. Keep its `console.log` and the top-level `verify.txt`. Keep Chapter 14's `observations.csv` with the latency, throughput, and CPU results. Compare the case and its settings before comparing the new timings to the book. [Fresh-clone verification](evidence/index/appendix-a.md#chapter-14-and-chapter-18-reproduction)

```powershell
foreach ($suite in 'Io', 'Mixed') {
    $csv = Join-Path $chapter14 "$suite/results/${suite}Benchmarks-report.csv"
    Import-Csv $csv | Select-Object Method, Mean, Error, StdDev, Allocated
}
foreach ($suite in 'PointRead', 'AggregateRead', 'LineRead', 'Commit') {
    $csv = Join-Path $chapter18 "$suite/results/${suite}Benchmarks-report.csv"
    Import-Csv $csv | Select-Object Method, Rows, Mean, Error, StdDev, Allocated
}
```
## Chapter 2A. Inside CoreCLR

Use SDK 11.0.100, runtime 11.0.0, and a checkout path without commas, which the generated BenchmarkDotNet MSBuild command otherwise treats as property separators. The lab targets `net11.0`, uses C# 15, and restores the locked BenchmarkDotNet 0.16.0-preview.1 package. Run from the repository root in a fresh PowerShell session. The archived Windows x64 runs used CoreCLR build 11.0.26.53018. [CoreCLR evidence](evidence/index/chapter-02a.md)

```powershell
$project = './src/recipes/Chapter02A/RuntimeLab'
dotnet restore $project --locked-mode
dotnet build $project -c Release --no-restore
$dll = "$project/bin/Release/net11.0/RuntimeLab.dll"
dotnet exec --fx-version 11.0.0 $dll --verify

$out = New-Item -ItemType Directory -Force ./replay/chapter-02a/bench
$env:DOTNET_ROLL_FORWARD = 'Disable'
try {
    dotnet run --project $project -c Release --no-build -- `
        --filter '*DispatchBatch*' --artifacts $out.FullName |
        Tee-Object -FilePath "$out/console.txt"
    if ($LASTEXITCODE -ne 0 -or
        !(Select-String -LiteralPath "$out/console.txt" -SimpleMatch 'executed benchmarks: 4' -Quiet)) {
        throw 'Expected four executed Chapter 2A benchmark cases.'
    }
} finally {
    Remove-Item Env:DOTNET_ROLL_FORWARD
}
```

Expect the checksum 526848 for each receiver mix. Check the run log for four executed cases and the pinned runtime under both jobs. Each pair compares `PgoOff` with `PgoOn` on the same 1,024-element input. The recorded repeat used the identical command with a different artifacts path.

### Inspect the generated method bodies

Run the inspection separately from benchmarking. Keep the full output so you can distinguish the non-OSR Tier 1 body from earlier bodies. The checksum for each inspection is 21073920000. [Microsoft compilation settings](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/compilation)

```powershell
$out = New-Item -ItemType Directory -Force ./replay/chapter-02a/jit
$env:DOTNET_TieredCompilation = '1'
$env:DOTNET_TC_QuickJit = '1'
$env:DOTNET_TC_QuickJitForLoops = '1'
$env:DOTNET_ReadyToRun = '0'
$env:DOTNET_JitDisasm = 'CoreClrLab.DispatchKernel:Sum'
foreach ($mix in 'Mono', 'Mixed') {
    foreach ($pgo in '0', '1') {
        $env:DOTNET_TieredPGO = $pgo
        dotnet exec --fx-version 11.0.0 $dll --inspect $mix > "$out/jit-$mix-$pgo.txt"
    }
}
Remove-Item Env:DOTNET_TieredCompilation, Env:DOTNET_TC_QuickJit, Env:DOTNET_TC_QuickJitForLoops, `
    Env:DOTNET_ReadyToRun, Env:DOTNET_JitDisasm, Env:DOTNET_TieredPGO
```

### Verify the retaining root and its release

Run the fixture in one terminal. In a second terminal install the pinned tool, then set `$workerId` to the PID the fixture printed. Capture the first dump while the root is held. Use the MethodTable for the individual `CoreClrLab.BufferOwner` row in the statistics. Do not choose the array's MethodTable. Set `$methodTable` from that row, then set `$address` to one instance address from the exact-type search. A root path should include the owner array and the selected owner. [Microsoft dotnet-dump documentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```powershell
# Fixture terminal
dotnet exec --fx-version 11.0.0 $dll --hold
```

```powershell
# Diagnostic terminal
dotnet tool install dotnet-dump --version 10.0.750501 --tool-path ./replay/tools
$out = New-Item -ItemType Directory -Force ./replay/chapter-02a/heap
$tool = './replay/tools/dotnet-dump'
$workerId = Read-Host 'Fixture PID'
& $tool collect -p $workerId --type Heap -o "$out/held.dmp"
& $tool analyze "$out/held.dmp" -c 'dumpheap -stat -type CoreClrLab.BufferOwner' -c 'exit'
$methodTable = Read-Host 'MethodTable for CoreClrLab.BufferOwner'
& $tool analyze "$out/held.dmp" -c "dumpheap -mt $methodTable -short" -c 'exit'
$address = Read-Host 'BufferOwner object address'
& $tool analyze "$out/held.dmp" -c "gcroot -nostacks $address" -c "dumpobj $address" -c 'exit'
```

Press Enter once in the fixture terminal. Wait for the root-clear and collection message. Capture the second dump from the same PID while the worker is still waiting. The exact-type search should return no object addresses. The positive control should still report strings. In the runtime audit, `eeversion` and `name2ee RuntimeLab.dll CoreClrLab.BufferOwner` verified the runtime build and the same owner MethodTable in both dumps. Press Enter in the fixture terminal when the captures are complete. Keep raw dumps local.

```powershell
& $tool collect -p $workerId --type Heap -o "$out/cleared.dmp"
& $tool analyze "$out/cleared.dmp" -c "dumpheap -mt $methodTable -short" `
    -c 'dumpheap -stat -type System.String' -c 'exit'
```

## Chapter 4 heap root

Use the pinned toolchain above and PowerShell 7. The worker keeps its boxed readings alive while you capture it. Run these two blocks in separate terminals in the same checkout. Substitute the actual printed PID and the addresses SOS returns.

```powershell
dotnet tool restore
dotnet run --project src/recipes/Chapter04/AbstractionBenchmarks -c Release -- --retain-boxes
```

```powershell
$samplePid = Read-Host 'PID printed by the retained-box worker'
dotnet tool run dotnet-dump -- collect -p $samplePid --type Heap -o chapter04.dmp
dotnet tool run dotnet-dump -- analyze chapter04.dmp
```

Run `dumpheap -stat -type Chapter04Reading`, then `dumpheap -short -type Chapter04Reading`. Use one resulting address in `gcroot -nostacks ADDRESS`. The switch excludes stack roots from this owner walk. Use `name2ee AbstractionBenchmarks.dll RetentionSample` and `dumpclass METHOD_TABLE`, then compare the array address with the value in `RetentionSample.retained`. Keep heap files local and redact local paths from published transcripts. [Microsoft SOS commands](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Chapter 8 Server Gen 2

Use the same .NET 11 toolchain. Install the pinned trace collector into a new directory. The seven rounds alternate mode order. The reader requires positive overlap in the background case and collection completion before traversal in the blocking case.

```powershell
$gcProject = './src/recipes/Chapter08/MemoryPressureLab'
dotnet restore $gcProject --locked-mode
dotnet build $gcProject -c Release --no-restore
dotnet tool install dotnet-trace --version 10.0.750501 --tool-path ./gen2-tools --allow-roll-forward
& "$gcProject/Compare-ServerGen2.ps1" -Dll "$gcProject/bin/Release/net11.0/MemoryPressureLab.dll" `
    -TraceTool ./gen2-tools/dotnet-trace.exe -Output ./replay/gen2 -Repeats 7
```

## Chapter 8 LOH sweeping and compaction

Use PowerShell 7 on Windows x64 with SDK 11.0.100 and runtime 11.0.0 build 11.0.26.53018. Put that SDK's `dotnet` on PATH and point DOTNET_ROOT at its installation directory. The driver starts a fresh process per case and alternates order across seven pairs. Both use one Workstation GC heap, background GC off, Batch latency, DATAS off, four visible logical processors, and the default 85,000-byte LOH threshold. Both allocate and fill 384 arrays of 256 KiB, then release the even slots. Only the measured call's LOH policy changes. [Microsoft's LOH compaction API](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.gcsettings.largeobjectheapcompactionmode?view=net-11.0)

```powershell
$lab = './src/recipes/Chapter08/MemoryPressureLab'
dotnet restore $lab --locked-mode
dotnet build $lab -c Release --no-restore -p:LangVersion=15.0
$tools = Join-Path $env:TEMP ('loh-tools-' + (New-Guid).ToString('N'))
dotnet tool install dotnet-trace --version 10.0.750501 --tool-path $tools --allow-roll-forward
$runs = Join-Path $env:TEMP ('loh-runs-' + (New-Guid).ToString('N'))
$app = "$lab/bin/Release/net11.0/MemoryPressureLab.dll"
& "$lab/Compare-LohCompaction.ps1" -Dll $app -Output $runs -TraceTool "$tools/dotnet-trace.exe" -Repeats 7
```

The runner writes each raw trace, worker JSON, decoded events, and a combined CSV. To read the same published pair from the archive, substitute these paths with the corresponding local run files if needed. The reader checks the blocking Gen 2 window, the LOH size, and the address changes covered by runtime movement records. [Microsoft's GC event reference](https://learn.microsoft.com/en-us/dotnet/fundamentals/diagnostics/runtime-garbage-collection-events)

```powershell
$archive = './evidence/artifacts/08/loh'
foreach ($case in 'default', 'compact-once') {
    dotnet exec --fx-version 11.0.0 $app --read-loh "$archive/loh-$case-01.nettrace" "$archive/loh-$case-01.worker.json"
}
```

## Chapter 14 fixed arrival sweep

The Windows runner starts three processes. A process affinity mask restricts the arrival generator to one logical processor, where it sends timestamped releases through a named pipe. The workload process applies admission, fetches the payloads, and runs compression. A Kestrel process serves the fixture bodies. These two processes exclude the generator's logical processor from their masks. Windows can still schedule other work on that processor. Use a host with at least two available logical processors. The shared high-resolution Windows clock lets the reader separate generator lateness from pipe delivery and receiving delay. [Windows process affinity](https://learn.microsoft.com/windows/win32/api/winbase/nf-winbase-setprocessaffinitymask) · [Windows high-resolution time stamps](https://learn.microsoft.com/windows/win32/sysinfo/acquiring-high-resolution-time-stamps)

The runner records 96-item batches at 8, 20 and 40 scheduled arrivals per second. Every window lasts four seconds plus drain, with four warm-up batches and a maximum of four admitted batches outstanding. Each policy runs three windows at each rate, rotating case order. The staged paths have eight fetchers and an eight-slot queue. Their encoder limits are four and eight. The fused path has eight shared workers per batch.

```powershell
New-Item -ItemType Directory -Path ./replay -Force | Out-Null
& ./src/recipes/Chapter14/WorkloadComparison/Run-LoadSweep.ps1 -Output ./replay/ch14
```

Keep `sweep.csv`, `arrivals.csv`, `isolation.txt`, `runtime.txt`, and `load.txt`. Item p95 is from scheduled arrival to item completion among successful batches. Arrivals rejected by the admission cap stay visible in the offered count. Queue depth is the largest sampled per-batch channel occupancy after a write. Pacer lag is the time from the scheduled release to the timestamp immediately before the pipe write. Receive lag starts at that timestamp and ends when the workload loop reads the release. The CPU column includes the workload process and excludes the separate generator and payload server.

## Chapter 18 TCP workflows

The comparison uses SQL Server 2025 Developer build 17.0.5075.4 in a dedicated Linux container. The recorded image is pinned by digest. The Windows client connects over TCP, with an isolated loopback port and a certificate accepted for this fixture. Use a private fixture password meeting SQL Server's password rules. The database setup seeds disposable book data. [Microsoft SQL Server container setup](https://learn.microsoft.com/sql/linux/install-upgrade/quickstart-install-docker)

```powershell
$image = 'mcr.microsoft.com/mssql/server@sha256:8b39805405ae65bd6342cc9e848ee8fe33f7af819b85899654610c368ebfb901'
$secret = Read-Host 'SQL Server fixture password' -AsSecureString
$env:MSSQL_SA_PASSWORD = [Net.NetworkCredential]::new('', $secret).Password
docker run --rm -d --name hpnet-ch18-tcp-audit -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD `
    -e MSSQL_PID=Developer --cpus 4 -p 127.0.0.1:15433:1433 $image
$env:SQLCMDPASSWORD = $env:MSSQL_SA_PASSWORD
```

Wait until the readiness query succeeds, then seed the dedicated database. Every timed write saves the same 128 rows in a Read Committed transaction. The verifier checks that an explicit rollback leaves zero rows and checks each committed value before the run's rows are removed.

```powershell
docker exec -e SQLCMDPASSWORD hpnet-ch18-tcp-audit /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -Q 'SELECT @@VERSION'
docker cp src/recipes/Chapter18/setup.sql hpnet-ch18-tcp-audit:/tmp/hpnet-setup.sql
docker exec -e SQLCMDPASSWORD hpnet-ch18-tcp-audit /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -i /tmp/hpnet-setup.sql
$connection = [Data.Common.DbConnectionStringBuilder]::new()
$connection['Server'] = 'tcp:127.0.0.1,15433'
$connection['Database'] = 'HpNetChapter18'
$connection['User ID'] = 'sa'
$connection['Password'] = $env:MSSQL_SA_PASSWORD
$connection['Encrypt'] = 'True'
$connection['TrustServerCertificate'] = 'True'
$env:HPNET_CH18_TCP = $connection.ConnectionString
& ./src/recipes/Chapter18/DataAccessComparison/Run-TcpWorkflows.ps1 -Output ./replay/ch18
```

Before timing, run sample blocks of 24 `SELECT 1` operations on a separate control connection. The harness proceeds after three consecutive blocks with p95 at or below 20 ms and the largest median within twice the smallest. It then measures one or four open workload connections with 24 warm-ups per connection, 160 measured operations in total per window, and three rotated windows per case. It brackets every timed window with control queries and marks drift in the export while retaining every window.

Keep the per-operation file, per-round summary, calibration, and session waits. The procedure captures workload-session SQL CPU and wait deltas and client process CPU. It counts application data commands separately from transaction control and validation. When finished, stop the dedicated container with `docker stop hpnet-ch18-tcp-audit` and clear the three fixture environment variables. [SQL Server session wait statistics](https://learn.microsoft.com/sql/relational-databases/system-dynamic-management-objects/sys-dm-exec-session-wait-stats-transact-sql?view=sql-server-ver17)

For a diagnostic pass, follow the same fixture with [matched SQL, client, Linux, and elevated Windows TCP and scheduling traces](evidence/index/chapter-18.md#elevated-windows-traces). The trace evidence includes the Windows capture settings and before-and-after requests for each naturally flagged window. For the next boundary, use the [Windows proxy and Linux guest handoff capture](evidence/index/chapter-18.md#windows-proxy-to-linux-guest-handoff).

## Verify publication evidence

The first command checks the archive and writes the evidence-to-recipe mapping to `publication-archive.csv`. Run the second command after the three procedures above have written to `./replay`. It verifies the new measurement windows, case identities, and runtime builds. It builds the trace reader with locked dependencies, opens each raw Gen 2 trace, checks the collection type and ordering, and compares the decoded values to `samples.csv`. Keep `publication-replay.log` with the captures. The redirection sends the checker's information messages to `Tee-Object`, which saves them to the log and displays them. Pass `-DotNet PATH` if the pinned SDK is outside `PATH`. [PowerShell output streams](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_redirection?view=powershell-7.5) · [Tee-Object](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/tee-object?view=powershell-7.5)

```powershell
./scripts/Verify-Publication.ps1 -Report ./publication-archive.csv
./scripts/Verify-Publication.ps1 -ReplayRoot ./replay 6>&1 |
    Tee-Object -FilePath ./publication-replay.log
```

## Chapter commands

| Chapter at the companion revision | Procedures |
| --- | --- |
| [Chapter 1. Decide What Performance Means for the System](README.md#chapter-1-decide-what-performance-means-for-the-system) | Both deterministic operating-budget cases and the arrival model |
| [Chapter 2. Build Experiments That Survive Repetition](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-2-build-experiments-that-survive-repetition) | Parsing benchmark and startup processes |
| [Chapter 2A. Inside CoreCLR](README.md#chapter-2a-inside-coreclr) | [Dispatch benchmark, JIT disassembly, and two heap captures](#chapter-2a-inside-coreclr) |
| [Chapter 3. Follow C# From Source to Machine Code](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-3-follow-c-from-source-to-machine-code) | IL and JIT diagnostic commands |
| [Chapter 4. Revisit the Cost of Abstraction](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-4-revisit-the-cost-of-abstraction) | Array, boxing and escape benchmarks, plus the retained boxes |
| [Chapter 5. Design APIs for Data, References, and Ownership](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-5-design-apis-for-data-references-and-ownership) | Span overload lanes and data ownership benchmarks, plus heaps |
| [Chapter 6. Choose JIT, ReadyToRun, or Native AOT](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-6-choose-jit-readytorun-or-native-aot) | Publish variants, measured worker phases, and CoreCLR heaps |
| [Chapter 7. Explain Where Memory Goes](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-7-explain-where-memory-goes) | Native comparison, pinning trace and heap |
| [Chapter 8. Diagnose GC and Memory Pressure](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-8-diagnose-gc-and-memory-pressure) | Pooling, retention, GC limits and store probes |
| [Chapter 9. Choose Data Structures by Access Pattern](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-9-choose-data-structures-by-access-pattern) | Collection workloads and snapshot heaps |
| [Chapter 10. Understand the Cost of a LINQ Query](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-10-understand-the-cost-of-a-linq-query) | LINQ workloads and iterator heaps. [Replay or materialize a projection](#chapter-10-replay-or-materialize-a-projection) |
| [Chapter 11. Account for CPU and Memory Limits](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-11-account-for-cpu-and-memory-limits) | Memory layout, SIMD and retained layouts |
| [Chapter 12. Quantify Async Costs and ThreadPool Behavior](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-12-quantify-async-costs-and-threadpool-behavior) | Default and opt-in compiler settings on the same runtime, traces and heaps |
| [Chapter 13. Make CPU Parallelism Pay for Itself](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-13-make-cpu-parallelism-pay-for-itself) | CPU partitioning and false-sharing benchmarks, plus live heaps |
| [Chapter 14. Coordinate Concurrency Under Load](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-14-coordinate-concurrency-under-load) | Reservations, bounded channels and heap captures. [Replay the HTTP and mixed comparisons](#chapter-14-http-concurrency-and-staged-cpu-work) |
| [Chapter 15. Cross the Native Boundary Deliberately](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/774585b1744f26e3540761d9cab05e00052d9b06/README.md#chapter-15-cross-the-native-boundary-deliberately) | Native DLL build, interop benchmarks and heaps |
| [Chapter 16. Move Data Through Files, Sockets, and Pipelines](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/2db28f3674e886eecf9e90cda5db4c7bdab3568a/README.md#chapter-16-move-data-through-files-sockets-and-pipelines) | Pipeline, compression and connection settings with heap captures |
| [Chapter 17. Build a Measurable ASP.NET Core Request Path](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/8e46a6ed184eb8a7ca70a5006822dcb27a4f6581/README.md#chapter-17-build-a-measurable-aspnet-core-request-path) | Real request bursts, protocol setup and buffer heaps |
| [Chapter 18. Measure Data Access Where It Executes](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/README.md#chapter-18-measure-data-access-where-it-executes) | SQL Server LocalDB setup, plan replay, benchmarks and heaps. [Replay the data-access comparison](#chapter-18-ef-core-dapper-and-adonet). [Compare ways to load related data](#chapter-18-load-related-rows-with-ef-core) |
| [Chapter 19. Control Latency Across Service Boundaries](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/README.md#chapter-19-control-latency-across-service-boundaries) | Local RabbitMQ setup, cache/retry/broker benchmarks and heaps |
| [Chapter 20. Investigate a Production Regression](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/b1dc1689d554948b9486d4f43716c39d8e2fdc19/README.md#chapter-20-investigate-a-production-regression) | Regression and sampling benchmarks, EventPipe and heap captures |
| [Chapter 21. Case Studies and Decisions Under Load](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/README.md#chapter-21-case-studies-and-decisions-under-load) | SignalR, codecs, transports, search and heap captures |

## Chapter 10. Replay or materialize a projection

Use SDK 11.0.100, runtime 11.0.0, and a checkout path without commas. The project targets `net11.0` with C# 15. Run from the checkout root. [Recorded results](evidence/index/chapter-10.md#benchmark-result-table-10-4)

```powershell
$linq = 'src/recipes/Chapter10/LinqBenchmarks'
dotnet restore $linq --locked-mode
dotnet build $linq -c Release --no-restore
dotnet run --project $linq -c Release --no-build -- --enumeration
dotnet run --project $linq -c Release --no-build -- --filter '*EnumerationBenchmarks*' `
    --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100 `
    --artifacts ./replay/ch10-enumeration
```

The observer prints first value 16 after two source reads, then a list containing 16 and 20 after five cumulative reads. Two passes over the list give a total of 72 and leave the source-read count at five.

## Chapter 18. Load related rows with EF Core

Prepare the private `HPNetChapter18` LocalDB instance by following the [Chapter 18 setup](README.md#chapter-18-measure-data-access-where-it-executes). Use SDK 11.0.100 and runtime 11.0.0 on Windows x64. The comparison uses the pinned EF Core SQL Server provider and captured data from LocalDB 17.0.4025.3. [Recorded results](evidence/index/chapter-18.md#benchmark-result-table-18-10)

```powershell
$loading = 'src/recipes/Chapter18/DataAccessBenchmarks'
dotnet restore $loading --locked-mode
dotnet build $loading -c Release --no-restore
dotnet run --project $loading -c Release --no-build -- --loading
dotnet run --project $loading -c Release --no-build -- --filter '*RelatedLoadingBenchmarks*' `
    --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100 `
    --artifacts ./replay/ch18-loading
```

The command-count run validates all 32 ordered summaries and records 33, 1, 2, 33 and 1 reader commands for `LazyNavigation`, `EagerSingle`, `EagerSplit`, `ExplicitPerOrder` and `ProjectedTotals` respectively. It includes a separate interceptor and stays outside the timed job. Neither command changes the seeded rows.

## Chapter 14. Who returns the header

From the edition checkout on SDK 11.0.100, run the [ownership exercise](src/recipes/Chapter14/ConcurrencyBenchmarks/PooledHandoff.cs). It also tests the copied header from Chapter 5. This is a correctness check.

```powershell
$channels = 'src/recipes/Chapter14/ConcurrencyBenchmarks'
dotnet restore $channels --locked-mode
dotnet run --project $channels -c Release --no-restore -- --verify-handoff
```

The producer clears its own source after copying, then checks the copy before disposal. With an owned item, rejection or a canceled pending write leaves cleanup with the producer. The drop callback releases the evicted item. The consumer disposes the item it took even when canceled. The coordinator drains the remainder after the producer and consumer stop. See [ArrayPool.Return](https://learn.microsoft.com/en-us/dotnet/api/system.buffers.arraypool-1.return?view=net-11.0), [buffer ownership](https://learn.microsoft.com/en-us/dotnet/standard/memory-and-spans/memory-t-usage-guidelines) and [channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels).

## Chapter 14. Compare individual arrival windows

Run this PowerShell 7 command from the repository root. It reads the preserved Chapter 14 arrivals. Use `-Path ./replay/ch14/arrivals.csv` to analyze a fresh sweep with the same settings.

```powershell
./scripts/Read-ArrivalWindows.ps1 -DeadlineMs 200 | Format-Table -AutoSize
```

The [reader](scripts/Read-ArrivalWindows.ps1) pools the 96 item times from each completed batch within a window and takes the value at rank ceil(0.95 × item count), counting from one. The All row recomputes that rank over all three windows. OnTime counts batches whose last item finished within the illustrative deadline from scheduled release. Divide by Offered to keep rejected and failed batches in the denominator. [Recorded windows](evidence/index/chapter-14.md#arrival-windows)

## Chapter 18. Sparse order details

Use the [LocalDB setup](README.md#chapter-18-measure-data-access-where-it-executes) and a short, comma-free path on Windows x64. The pinned .NET 11 job reads the existing seeded database. It uses the same 32 tracked orders with six lines each. Each operation creates and disposes its own context. Only the first N rows get a total. Every other row must return null for Units. Setup checks all 32 ordered values against the seed formula. The separate verifier also counts synchronous and asynchronous reader executions and prints each distinct SQL shape.

```powershell
$loading = 'src/recipes/Chapter18/DataAccessBenchmarks'
dotnet restore $loading --locked-mode
dotnet build $loading -c Release --no-restore
dotnet run --project $loading -c Release --no-build -- --sparse
dotnet run --project $loading -c Release --no-build -- --filter '*SparseLoadingBenchmarks*' `
    --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100 `
    --artifacts ./replay/ch18-sparse
```

Compare [the three methods](src/recipes/Chapter18/DataAccessBenchmarks/SparseLoadingBenchmarks.cs) within each Expanded value. ExplicitPerOrder is the baseline. It uses 1 + N asynchronous readers. LazyNavigation uses one asynchronous root reader and N synchronous detail readers. EagerSingle reads all lines in one asynchronous query. These are complete application paths. They vary query shape, data volume and sync versus async work. See [Table 18-11](evidence/index/chapter-18.md#benchmark-result-table-18-11) and [Microsoft's guidance on related data](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying#beware-of-lazy-loading).

## Chapter 10. Stop after the requested matches

Use the edition checkout at a path without commas, SDK 11.0.100, net11.0, C# 15 and runtime 11.0.0. Run from the repository root in PowerShell.

```powershell
$linq = 'src/recipes/Chapter10/LinqBenchmarks'
dotnet restore $linq --locked-mode
dotnet build $linq -c Release --no-restore
dotnet run --project $linq -c Release --no-build -- --prefix
dotnet run --project $linq -c Release --no-build -- --filter '*PrefixBenchmarks*' `
    --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100 `
    --artifacts ./replay/ch10-prefix
```

Compare [StreamPrefix, BufferAll and BufferPrefix](src/recipes/Chapter10/LinqBenchmarks/PrefixBenchmarks.cs) at the same Needed value. Setup checks the ordered answers and sums. The independent predicate counter runs only under --prefix. [Table 10-5 and original report](evidence/index/chapter-10.md#benchmark-result-table-10-5)

## Chapter 12. Cancel the wait and observe the join

Use the same toolchain. Run this untimed [join check](src/recipes/Chapter12/AsyncBenchmarks/JoinProbe.cs) from the repository root.

```powershell
foreach ($name in 'AsyncBenchmarks.Net11', 'RuntimeAsyncBenchmarks') {
    $p = "src/recipes/Chapter12/$name"
    dotnet restore $p --locked-mode
    dotnet build $p -c Release --no-restore
    dotnet run --project $p -c Release --no-build -- --verify-join
}
```

Both builds must observe the canceled wait, the two original exceptions on the completed join and a canceled control. [Recorded output](evidence/index/chapter-12.md#join-verification)

## Chapter 10. Investigate the cost of a full prefix

Use a fresh, comma-free Windows x64 path, SDK 11.0.100, net11.0, C# 15, Release and .NET 11.0.0 build 11.0.26.53018. Use PowerShell 7 at the root with the pinned SDK on PATH, DOTNET_ROOT pointing to that installation, roll-forward disabled and no JIT overrides. Keep diagnostic runs separate. [Results and captures](evidence/index/chapter-10.md#benchmark-result-table-10-6)

### Time the three pairs

```powershell
$linq = 'src/recipes/Chapter10/LinqBenchmarks'
dotnet restore $linq --locked-mode
dotnet build $linq -c Release --no-restore
dotnet run --project $linq -c Release --no-build -- --prefix
dotnet run --project $linq -c Release --no-build -- --filter '*PrefixCostBenchmarks*' `
    --launchCount 3 --warmupCount 4 --iterationCount 10 --iterationTime 100 `
    --artifacts ./replay/ch10-cost
```

Run the last command again with an empty output directory for a repeat. Move the original results aside before reusing the same path. Each of the [six cases](src/recipes/Chapter10/LinqBenchmarks/PrefixCostBenchmarks.cs) uses exactly 1,024 matches from 4,096 readings or the saved equivalent. BuildAll, ReadTake and BufferAll are the baselines within Build, Read and Whole. The read baseline includes making the Take wrapper. Setup checks ordered results and sums.

### Alternate the complete methods within a process

```powershell
$dll = "$linq/bin/Release/net11.0/LinqBenchmarks.dll"
$out = './replay/prefix-probe'
New-Item -Type Directory -Force $out | Out-Null
foreach ($run in 1..3) {
    dotnet $dll --prefix-pairs > "$out/pairs-$run.csv"
    if ($LASTEXITCODE) { throw "Pairs failed in process $run" }
}
```

[PrefixPairs](src/recipes/Chapter10/LinqBenchmarks/PrefixPairs.cs) warms each side four times and alternates which side goes first. Each interval contains 8,192 calls. For each process, sort the twelve differences BufferPrefix_ns minus BufferAll_ns and average the two middle differences. Keep the processes separate. This test shares the consumer in one process, unlike the isolated benchmark cases.

### Capture and check allocation ticks

```powershell
dotnet tool restore
$dll = "$linq/bin/Release/net11.0/LinqBenchmarks.dll"
$out = './replay/prefix-probe'
New-Item -Type Directory -Force $out | Out-Null
foreach ($case in 'BufferAll','BufferPrefix') {
    $trace = "$out/$case.nettrace"
    dotnet tool run dotnet-trace -- collect --rundown false --show-child-io --output $trace `
        --providers 'Microsoft-Windows-DotNETRuntime:0x1:5,Chapter10-Prefix:0xFFFFFFFF:5' `
        -- dotnet $dll --prefix-probe $case
    if ($LASTEXITCODE) { throw "Collection failed for $case" }
    dotnet $dll --prefix-trace $case $trace
    if ($LASTEXITCODE) { throw "Trace check failed for $case" }
}
```

[PrefixProbe](src/recipes/Chapter10/LinqBenchmarks/PrefixProbe.cs) validates the checksum. Its reader requires both case markers on the same thread, allocation samples and no lost events. Each case warms 32,768 calls and measures another 32,768. The current-thread byte count excludes the marker writes. GCAllocationTick identifies the object that crossed a sampling threshold. Sample counts vary and do not enumerate the allocations. With rundown disabled these captures serve the event reader, not a symbolized stack analysis. Check a trace for local paths before sharing it.

### Inspect the optimized loops

Use new output names or a fresh directory for each capture. The first command block invokes the same two workloads separately. The second records three further diagnostic processes with the shared consumer. Keep those timings separate from the uninstrumented pairs.

```powershell
$env:DOTNET_JitDisasm = '*:ToArray'
try {
    foreach ($case in 'BufferAll','BufferPrefix') {
        $env:DOTNET_JitStdOutFile = "$out/$case.asm"
        dotnet $dll --prefix-probe $case
        if ($LASTEXITCODE) { throw "Probe failed for $case" }
    }
} finally {
    Remove-Item Env:DOTNET_JitDisasm,Env:DOTNET_JitStdOutFile
}
$env:DOTNET_JitDisasm = '*:ToArray *:Consume'
try {
    foreach ($run in 1..3) {
        $env:DOTNET_JitStdOutFile = "$out/shared-$run.asm"
        dotnet $dll --prefix-pairs > "$out/shared-$run.csv"
        if ($LASTEXITCODE) { throw "Disassembly failed for process $run" }
    }
} finally {
    Remove-Item Env:DOTNET_JitDisasm,Env:DOTNET_JitStdOutFile
}
```

Look for the Tier1 parameterless ToArray bodies on ArrayWhereSelectIterator and IEnumerableSkipTakeIterator. Setup exercises both paths, so finding a method name alone cannot identify a measured interval. Check the receiver, code version and loop. Tiering and code layout can vary. See [Microsoft on allocation events](https://learn.microsoft.com/en-us/dotnet/fundamentals/diagnostics/runtime-garbage-collection-events) and [the allocation counter](https://learn.microsoft.com/en-us/dotnet/api/system.gc.getallocatedbytesforcurrentthread?view=net-11.0).
