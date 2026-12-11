# Reproduce a Result

Start with the chapter and the result label. The links below open the reproduction commands at the corresponding .NET 11 companion revisions. Keep the workload, runtime build and benchmark settings together when you record a result.

## Install and pin the toolchain

Use PowerShell on Windows x64 for the worked example. Install Git and allow the .NET CLI to restore the published packages. Start with a new run directory. The pinned SDK supplies both .NET 11.0.0 shared frameworks used by the example. [Microsoft's .NET install-script reference](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-install-script) · [SDK selection with global.json](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)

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

## Run the Chapter 21 benchmarks

Clone the measured revision, build in Release and run the fixture verifier. The verifier checks exact round-trip outputs, HTTP streaming, SignalR sequence accounting and delimiter results. The two timed streaming paths listen locally. RabbitMQ is needed for the separate `--flow` probe in Chapter 21.

The worked run below retains its original revision. Use the updated companion commands for the [Chapter 6 runtime gate](README.md#chapter-6-choose-jit-readytorun-or-native-aot), [Chapter 18 commit check](README.md#chapter-18-measure-data-access-where-it-executes), and [Chapter 21 shutdown checks and revised SignalR timings](README.md#chapter-21-case-studies-and-decisions-under-load).

```powershell
$revision = 'fa22fcdccf73cae581a76f65c0b59812b2c9f7cd'
git clone 'https://github.com/amelkumyandev/highperformanceDotnet14_15.git' $repo
if ($LASTEXITCODE -ne 0) { throw 'Clone failed.' }
Set-Location $repo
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

Each suite uses its own process launches. The four jobs run 11 cases with three launches per case.

```powershell
dotnet run --project $project -c Release --no-build -- `
  --filter '*FeedBenchmarks*' --launchCount 3 --warmupCount 4 `
  --iterationCount 12 --invocationCount 1 --unrollFactor 1 |
  Tee-Object (Join-Path $evidence 'Feed-run.log')
if ($LASTEXITCODE -ne 0) { throw 'Feed benchmark failed.' }
foreach ($suite in @('Codec', 'Transport', 'Search')) {
  dotnet run --project $project -c Release --no-build -- `
    --filter "*${suite}Benchmarks*" --launchCount 3 --warmupCount 4 `
    --iterationCount 12 --iterationTime 100 |
    Tee-Object (Join-Path $evidence "$suite-run.log")
  if ($LASTEXITCODE -ne 0) { throw "$suite benchmark failed." }
}
```

Keep the raw reports and confirm that the expected cases ran. Benchmark time and allocation are fresh observations of your environment. Check the process runtime, exits, row names, units, workload sizes and job settings before comparing with the book.

```powershell
$reports = Join-Path $repo 'BenchmarkDotNet.Artifacts'
Copy-Item $reports (Join-Path $evidence 'BenchmarkDotNet.Artifacts') -Recurse
$csv = Join-Path $reports 'results/CodecBenchmarks-report.csv'
Import-Csv $csv | Select-Object Method, Mean, Error, StdDev, Allocated
Select-String -Path (Join-Path $evidence '*-run.log') `
  -Pattern '^// Runtime=', '^// GC=', 'has exited with code 0', 'MinIterationTime'

$cases = [ordered]@{ Feed = 2; Codec = 3; Transport = 2; Search = 4 }
foreach ($suite in $cases.Keys) {
  $csv = Join-Path $reports "results/${suite}Benchmarks-report.csv"
  $rows = @(Import-Csv $csv)
  $log = Join-Path $evidence "$suite-run.log"
  $exits = @(Select-String -Path $log 'has exited with code 0')
  $runtime = @(Select-String -Path $log '^// Runtime=\.NET 11\.0\.0 \(11\.0\.0, 11\.0\.26\.53018\)')
  if ($rows.Count -ne $cases[$suite] -or ($rows | Where-Object Mean -eq 'NA') -or
      $exits.Count -ne 3 * $cases[$suite] -or $runtime.Count -ne $exits.Count) {
    throw "Incomplete or mismatched $suite run."
  }
}
```

## Capture the matching live heaps

Install the pinned collector into the run directory. Run one worker mode at a time. The worker prints a PID and waits for Enter. Repeat with `$mode = 'protobuf'` after releasing the JSON worker. [Microsoft's dotnet-dump guide](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

```powershell
$tools = Join-Path $run 'tools'
dotnet tool install dotnet-dump --tool-path $tools --version 10.0.750501
if ($LASTEXITCODE -ne 0) { throw 'dotnet-dump installation failed.' }
$dumper = Join-Path $tools 'dotnet-dump.exe'
& $dumper --version | Tee-Object (Join-Path $evidence 'dotnet-dump-version.txt')

$mode = 'json'
$caseBuild = Split-Path -Parent $project
$dll = Join-Path $caseBuild 'bin/Release/net11.0/CaseStudyBenchmarks.dll'
dotnet exec --fx-version 11.0.0 $dll --hold $mode
```

In a second PowerShell window, enter the printed run directory, the running mode and the worker PID. Wait for the collection to finish before pressing Enter in the worker.

```powershell
$run = Read-Host 'Run directory printed above'
$sdk = Join-Path $run 'dotnet'
$env:DOTNET_ROOT = $sdk
$env:DOTNET_ROOT_X64 = $sdk
$evidence = Join-Path $run 'evidence'
$dumper = Join-Path $run 'tools/dotnet-dump.exe'
$mode = Read-Host 'Mode (json or protobuf)'
if ($mode -notin @('json', 'protobuf')) { throw 'Unknown hold mode.' }
$samplePid = [int](Read-Host 'PID printed by the waiting worker')
$worker = Get-CimInstance Win32_Process -Filter "ProcessId = $samplePid"
if ($worker.CommandLine -notmatch "CaseStudyBenchmarks[.]dll.*--hold\s+$mode\b") {
  throw 'PID does not match the expected sample and mode.'
}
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

## Chapter commands

| Chapter at the companion revision | Procedures |
| --- | --- |
| [Chapter 1. Decide What Performance Means for the System](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-1-decide-what-performance-means-for-the-system) | Deterministic operating budget and arrival model |
| [Chapter 2. Build Experiments That Survive Repetition](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-2-build-experiments-that-survive-repetition) | Parsing benchmark and startup processes |
| [Chapter 3. Follow C# From Source to Machine Code](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-3-follow-c-from-source-to-machine-code) | IL and JIT diagnostic commands |
| [Chapter 4. Revisit the Cost of Abstraction](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-4-revisit-the-cost-of-abstraction) | Array, boxing and escape benchmarks, plus the retained boxes |
| [Chapter 5. Design APIs for Data, References, and Ownership](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-5-design-apis-for-data-references-and-ownership) | Span overload lanes and data ownership benchmarks, plus heaps |
| [Chapter 6. Choose JIT, ReadyToRun, or Native AOT](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-6-choose-jit-readytorun-or-native-aot) | Publish variants, measured worker phases, and CoreCLR heaps |
| [Chapter 7. Explain Where Memory Goes](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-7-explain-where-memory-goes) | Native comparison, pinning trace and heap |
| [Chapter 8. Diagnose GC and Memory Pressure](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-8-diagnose-gc-and-memory-pressure) | Pooling, retention, GC limits and store probes |
| [Chapter 9. Choose Data Structures by Access Pattern](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-9-choose-data-structures-by-access-pattern) | Collection workloads and snapshot heaps |
| [Chapter 10. Understand the Cost of a LINQ Query](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-10-understand-the-cost-of-a-linq-query) | LINQ workloads and iterator heaps |
| [Chapter 11. Account for CPU and Memory Limits](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-11-account-for-cpu-and-memory-limits) | Memory layout, SIMD and retained layouts |
| [Chapter 12. Quantify Async Costs and ThreadPool Behavior](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-12-quantify-async-costs-and-threadpool-behavior) | Default and opt-in compiler settings on the same runtime, traces and heaps |
| [Chapter 13. Make CPU Parallelism Pay for Itself](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-13-make-cpu-parallelism-pay-for-itself) | CPU partitioning and false-sharing benchmarks, plus live heaps |
| [Chapter 14. Coordinate Concurrency Under Load](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4bf7c27e08cc954d55b7d5d11df1c17cb03d3efe/README.md#chapter-14-coordinate-concurrency-under-load) | Reservations, bounded channels and heap captures |
| [Chapter 15. Cross the Native Boundary Deliberately](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/774585b1744f26e3540761d9cab05e00052d9b06/README.md#chapter-15-cross-the-native-boundary-deliberately) | Native DLL build, interop benchmarks and heaps |
| [Chapter 16. Move Data Through Files, Sockets, and Pipelines](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/2db28f3674e886eecf9e90cda5db4c7bdab3568a/README.md#chapter-16-move-data-through-files-sockets-and-pipelines) | Pipeline, compression and connection settings with heap captures |
| [Chapter 17. Build a Measurable ASP.NET Core Request Path](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/8e46a6ed184eb8a7ca70a5006822dcb27a4f6581/README.md#chapter-17-build-a-measurable-aspnet-core-request-path) | Real request bursts, protocol setup and buffer heaps |
| [Chapter 18. Measure Data Access Where It Executes](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/e7ab2f1aa90f1d0aecf4b8711bff7880fe67a196/README.md#chapter-18-measure-data-access-where-it-executes) | SQL Server LocalDB setup, plan replay, benchmarks and heaps |
| [Chapter 19. Control Latency Across Service Boundaries](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/4afc00f1d4fecacd9ddbd47181ed6610fa77341f/README.md#chapter-19-control-latency-across-service-boundaries) | Local RabbitMQ setup, cache/retry/broker benchmarks and heaps |
| [Chapter 20. Investigate a Production Regression](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/b1dc1689d554948b9486d4f43716c39d8e2fdc19/README.md#chapter-20-investigate-a-production-regression) | Regression and sampling benchmarks, EventPipe and heap captures |
| [Chapter 21. Case Studies and Decisions Under Load](https://github.com/amelkumyandev/highperformanceDotnet14_15/blob/fa22fcdccf73cae581a76f65c0b59812b2c9f7cd/README.md#chapter-21-case-studies-and-decisions-under-load) | SignalR, codecs, transports, search and heap captures |
