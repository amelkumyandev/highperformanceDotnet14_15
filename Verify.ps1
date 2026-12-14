# Run the book's functional checks on the recorded Windows x64 toolchain.
[CmdletBinding()]
param(
    [string]$DotNet = 'dotnet',
    [string]$OffHeapDotNet,
    [string]$Output = (Join-Path ([IO.Path]::GetTempPath()) ('hpnet-verify-' + [guid]::NewGuid().ToString('N'))),
    [switch]$RequireAll,
    [switch]$BenchmarkSmoke
)

$ErrorActionPreference = 'Stop'
$sdk = '11.0.100'
$runtime = '11.0.0'
$runtimeBuild = '11.0.26.53018'
$dotnetExe = (Get-Command $DotNet -CommandType Application | Select-Object -First 1).Source
$dotnetRoot = Split-Path -Parent $dotnetExe
$out = (New-Item -ItemType Directory -Path $Output).FullName
$checks = [Collections.Generic.List[object]]::new()
$oldRoot, $oldRootX64, $oldPath = $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:PATH

function Write-Result($name, $status, $detail) {
    $checks.Add([pscustomobject]@{ Check = $name; Status = $status; Detail = $detail })
    Write-Host "$status $name. $detail"
}

function Invoke-Checked($name, $executable, [string[]]$arguments, [string[]]$inputLines) {
    $logPath = Join-Path $out "$name.txt"
    $pinRuntime = $executable -eq $dotnetExe -and $arguments[0] -eq 'exec'
    $rollForward = $env:DOTNET_ROLL_FORWARD
    if ($pinRuntime) { $env:DOTNET_ROLL_FORWARD = 'Disable' }
    try {
        [ordered]@{
            Executable = $executable; Arguments = $arguments; Input = $inputLines
            RollForward = $env:DOTNET_ROLL_FORWARD
        } |
            ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $out "$name-command.json")
        if ($inputLines) {
            $inputLines | & $executable @arguments *> $logPath
        } else {
            & $executable @arguments *> $logPath
        }
        if ($LASTEXITCODE -ne 0) { throw "Exit $LASTEXITCODE. See $logPath." }
    } finally {
        if ($pinRuntime) { $env:DOTNET_ROLL_FORWARD = $rollForward }
    }
    return $logPath
}

function Invoke-Check($name, [scriptblock]$action, [string]$skipReason) {
    if ($skipReason) {
        Write-Result $name Skip $skipReason
        return
    }
    try {
        & $action
        Write-Result $name Pass "See $name.txt."
    } catch {
        Write-Result $name Fail $_.Exception.Message
    }
}

function Recipe-Dll($chapter, $project) {
    $folder = 'Chapter{0:D2}' -f [int]$chapter
    return (Join-Path $PSScriptRoot "src/recipes/$folder/$project/bin/Release/net11.0/$project.dll")
}

function Invoke-Recipe($name, $chapter, $project, [string[]]$options, [string]$expected, [string]$skipReason) {
    Invoke-Check $name {
        $arguments = @('exec', '--fx-version', $runtime, (Recipe-Dll $chapter $project)) + $options
        $log = Invoke-Checked $name $dotnetExe $arguments
        if ($expected -and (Get-Content -LiteralPath $log -Raw) -notmatch $expected) {
            throw "Expected fixture output was missing. See $log."
        }
    } $skipReason
}

function Has-FixtureBroker {
    $client = [Net.Sockets.TcpClient]::new()
    try {
        $client.ConnectAsync('127.0.0.1', 5679).WaitAsync([TimeSpan]::FromSeconds(1)).GetAwaiter().GetResult()
        return $client.Connected
    } catch {
        return $false
    } finally {
        $client.Dispose()
    }
}

Push-Location -LiteralPath $PSScriptRoot
try {
    $env:DOTNET_ROOT = $dotnetRoot
    $env:DOTNET_ROOT_X64 = $dotnetRoot
    $env:PATH = "$dotnetRoot$([IO.Path]::PathSeparator)$oldPath"
    $x64 = [Runtime.InteropServices.RuntimeInformation]::OSArchitecture -eq 'X64'
    if (!$IsWindows -or !$x64) { throw 'Use PowerShell 7 on Windows x64 for this book verification.' }
    $selected = & $dotnetExe --version
    if ($LASTEXITCODE -ne 0 -or $selected -ne $sdk) { throw "Expected SDK $sdk. See REPRODUCE.md for setup." }
    $core = Join-Path $dotnetRoot "shared/Microsoft.NETCore.App/$runtime/System.Private.CoreLib.dll"
    $aspnet = Join-Path $dotnetRoot "shared/Microsoft.AspNetCore.App/$runtime/Microsoft.AspNetCore.App.deps.json"
    if (!(Test-Path -LiteralPath $core -PathType Leaf) -or
        (Get-Item -LiteralPath $core).VersionInfo.FileVersion -ne $runtimeBuild -or
        !(Test-Path -LiteralPath $aspnet -PathType Leaf)) {
        throw "Expected .NET $runtime build $runtimeBuild and ASP.NET Core $runtime in $dotnetRoot."
    }
    $null = Invoke-Checked 'dotnet-info' $dotnetExe @('--info')
    if ((Get-Content -LiteralPath (Join-Path $out 'dotnet-info.txt') -Raw) -notmatch '(?m)^\s*RID:\s+win-x64\s*$') {
        throw 'Use the Windows x64 .NET SDK.'
    }
    $git = Get-Command git -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($git) { & $git.Source rev-parse HEAD 2>$null | Set-Content -LiteralPath (Join-Path $out 'revision.txt') }
    Write-Host "SDK $sdk. CoreCLR $runtime build $runtimeBuild. Logs in $out."

    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $cpp = if (Test-Path -LiteralPath $vswhere) {
        & $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
    }
    $native = Join-Path $PSScriptRoot 'src/recipes/Chapter15/native/build-native.ps1'
    $nativeSkip = if (!$cpp) { 'Visual Studio x64 C++ build tools and Windows SDK are required.' }
    Invoke-Check '15-native-build' {
        & $native *> (Join-Path $out '15-native-build.txt')
    } $nativeSkip
    $null = Invoke-Checked 'restore' $dotnetExe @('restore', 'HighPerformanceDotNet.slnx', '--locked-mode')
    $null = Invoke-Checked 'release-build' $dotnetExe @('build', 'HighPerformanceDotNet.slnx', '-c', 'Release', '--no-restore')

    Invoke-Recipe '01-budget' 01 OperatingBudget @() 'Goodput: 795 events/s'
    Invoke-Recipe '01-budget-adjusted' 01 OperatingBudget @('--more-completions') 'Goodput: 805 events/s'
    Invoke-Recipe '01-queue-model' 01 QueueModel @() 'Fixed arrivals: 10 submitted, 6 complete by cutoff, p99 after drain = 60 ms'
    Invoke-Recipe '02-fields' 02 FieldParsingBenchmarks @('--verify')
    Invoke-Recipe '02-startup' 02 StartupProbe @() 'Warm batch: 50000 calls'
    Invoke-Recipe '03-il' 03 IlAndMetadata @() 'ldelem'
    Invoke-Recipe '03-unload' 03 IlAndMetadata @('--verify-unload')
    Invoke-Recipe '03-tiering' 03 TieringAudit @('loop') 'Payload bytes: 67633152'
    Invoke-Recipe '03-inlining' 03 InliningBenchmarks @('--verify') 'same checksum'
    Invoke-Recipe '04-abstraction' 04 AbstractionBenchmarks @('--inspect')
    Invoke-Recipe '05-ownership' 05 DataOwnership @('--inspect')
    Invoke-Recipe '05-span' 05 SpanMigration @('--inspect') 'Null array: 0\.'
    Invoke-Check '06-worker' {
        $log = Invoke-Checked '06-worker' $dotnetExe @('exec', '--fx-version', $runtime, (Recipe-Dll 06 DeploymentWorker)) @('FIRST', 'WARM', 'EXIT')
        $observed = Get-Content -LiteralPath $log -Raw
        foreach ($line in 'FIRST 528', 'WARM 50000 26400000', "build=$runtimeBuild X64") {
            if (!$observed.Contains($line)) { throw "Deployment worker output did not contain $line." }
        }
    }
    Invoke-Recipe '07-pinning' 07 PinningBenchmarks @('--verify')
    Invoke-Recipe '08-heap-budget' 08 MemoryPressureLab @('--ceiling') 'Completed: 1024/1024'
    Invoke-Recipe '08-pooling' 08 PoolingBenchmarks @('--verify')
    Invoke-Recipe '08-reference-stores' 08 MemoryPressureLab @('--stores','young')
    $studyExe = if ($OffHeapDotNet) {
        (Get-Command $OffHeapDotNet -CommandType Application | Select-Object -First 1).Source
    } else {
        $dotnetExe
    }
    $studySdk = Split-Path -Parent $studyExe
    $studyCore = Join-Path $studySdk 'shared/Microsoft.NETCore.App/10.0.8/System.Private.CoreLib.dll'
    $studySkip = if (!$OffHeapDotNet -and !(Test-Path -LiteralPath $studyCore)) {
        'Use -OffHeapDotNet with the original study SDK 10.0.300 to run the .NET 10 test suite.'
    }
    Invoke-Check '08-off-heap-study' {
        $studyPath = Join-Path $PSScriptRoot 'src/recipes/Chapter08/OffHeapStudy'
        $bookRoot, $bookRootX64, $bookPath = $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:PATH
        $bookRollForward = $env:DOTNET_ROLL_FORWARD
        $oldSeeds, $oldOperations = $env:DIFFERENTIAL_SEEDS, $env:DIFFERENTIAL_OPERATIONS
        Push-Location -LiteralPath $studyPath
        try {
            $env:DOTNET_ROOT = $studySdk
            $env:DOTNET_ROOT_X64 = $studySdk
            $env:PATH = "$studySdk$([IO.Path]::PathSeparator)$bookPath"
            $env:DOTNET_ROLL_FORWARD = 'LatestPatch'
            $studyRuntimes = @(& $studyExe --list-runtimes)
            $runtimeLanes = @($studyRuntimes | Where-Object { $_ -match '^Microsoft\.(NETCore|AspNetCore)\.App 10\.0\.' })
            if ((& $studyExe --version) -ne '10.0.300' -or
                !(Test-Path -LiteralPath $studyCore) -or
                (Get-Item -LiteralPath $studyCore).VersionInfo.FileVersion -ne '10.0.826.23019' -or
                $runtimeLanes.Count -ne 2 -or ($runtimeLanes | Where-Object { $_ -notmatch ' 10\.0\.8 ' })) {
                throw 'Use an isolated SDK 10.0.300 installation with .NET and ASP.NET Core runtime 10.0.8.'
            }
            $solution = 'ManagedVsOffHeap.sln'
            $null = Invoke-Checked '08-off-heap-restore' $studyExe @('restore',$solution,'--locked-mode')
            $null = Invoke-Checked '08-off-heap-build' $studyExe @('build',$solution,'-c','Release','--no-restore')
            # Match the published differential verification campaign.
            $env:DIFFERENTIAL_SEEDS = '50'
            $env:DIFFERENTIAL_OPERATIONS = '20000'
            $null = Invoke-Checked '08-off-heap-study' $studyExe @('test',$solution,'-c','Release','--no-build','--no-restore')
        } finally {
            $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:PATH = $bookRoot, $bookRootX64, $bookPath
            $env:DOTNET_ROLL_FORWARD = $bookRollForward
            $env:DIFFERENTIAL_SEEDS, $env:DIFFERENTIAL_OPERATIONS = $oldSeeds, $oldOperations
            Pop-Location
        }
    } $studySkip
    Invoke-Recipe '09-collections' 09 CollectionBenchmarks @('--verify')
    Invoke-Recipe '09-concurrent-collections' 09 CollectionBenchmarks @('--verify-concurrent')
    Invoke-Recipe '10-linq' 10 LinqBenchmarks @('--verify')
    Invoke-Recipe '10-prefix-all' 10 LinqBenchmarks @('--prefix-probe','BufferAll') 'BufferAll operations=32768 sum=206326202368'
    Invoke-Recipe '10-prefix-limit' 10 LinqBenchmarks @('--prefix-probe','BufferPrefix') 'BufferPrefix operations=32768 sum=206326202368'
    Invoke-Recipe '10-prefix' 10 LinqBenchmarks @('--prefix') 'BufferPrefix needed=1024 matches=1024 predicates=4093'
    Invoke-Recipe '10-enumeration' 10 LinqBenchmarks @('--enumeration') 'Two list passes total=72; cumulative source reads=5'
    Invoke-Recipe '11-layout-and-simd' 11 CpuMemoryBenchmarks @('--verify')
    Invoke-Recipe '12-default-async' 12 AsyncBenchmarks.Net11 @('--verify') 'AsyncLocal flow verified across suspension with ConfigureAwait\(false\)\.'
    Invoke-Recipe '12-runtime-async' 12 RuntimeAsyncBenchmarks @('--verify') 'AsyncLocal flow verified across suspension with ConfigureAwait\(false\)\.'
    Invoke-Recipe '12-schedulers' 12 AsyncBenchmarks.Net11 @('--verify-schedulers')
    Invoke-Recipe '12-join' 12 AsyncBenchmarks.Net11 @('--verify-join') 'Control canceled\. No faults\.'
    Invoke-Recipe '13-parallel' 13 ParallelBenchmarks @('--verify')
    Invoke-Recipe '14-channels-and-locks' 14 ConcurrencyBenchmarks @('--verify')
    Invoke-Recipe '14-owned-handoff' 14 ConcurrencyBenchmarks @('--verify-handoff') 'Verified copied header'
    Invoke-Recipe '14-synchronization' 14 ConcurrencyBenchmarks @('--verify-primitives')
    Invoke-Recipe '14-workload-comparison' 14 WorkloadComparison @('--verify') 'VERIFIED Staged8Io4Cpu items=96'
    Invoke-Recipe '15-interop' 15 InteropBenchmarks @('--verify') '' $nativeSkip
    Invoke-Recipe '16-io' 16 IoBenchmarks @('--verify')
    Invoke-Recipe '17-burst' 17 RequestBenchmarks @('--verify-burst')
    & $dotnetExe exec --fx-version $runtime (Recipe-Dll 17 RequestBenchmarks) --check-quic
    $quicStatus = $LASTEXITCODE
    $quicSkip = if ($quicStatus -eq 3) { 'MsQuic and local QUIC support are required for the exact HTTP/3 case.' }
    if ($quicStatus -notin 0,3) { Write-Result '17-quic-check' Fail "Unexpected exit $quicStatus." }
    else { Invoke-Recipe '17-protocols' 17 RequestBenchmarks @('--verify-protocols') '' $quicSkip }
    $localDb = Get-Command SqlLocalDB -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    $dbSkip = if (!$localDb -or !((& $localDb.Source info) -contains 'HPNetChapter18')) {
        'Start and seed the dedicated SQL Server LocalDB instance using the Chapter 18 setup.'
    }
    Invoke-Recipe '18-localdb' 18 DataAccessBenchmarks @('--verify') 'COMMIT-CHECK' $dbSkip
    Invoke-Recipe '18-sparse-loading' 18 DataAccessBenchmarks @('--sparse') 'EagerSingle: expanded=32; orders=32; sync=0; async=1' $dbSkip
    Invoke-Recipe '18-related-loading' 18 DataAccessBenchmarks @('--loading') 'LazyNavigation: orders=32; reader commands=33; sync=32; async=1' $dbSkip
    Invoke-Recipe '18-comparison' 18 DataAccessComparison @('--verify') 'WRITE EF Core committed-rows=128 rolled-back-rows=0' $dbSkip
    Invoke-Recipe '19-http' 19 BoundaryBenchmarks @('--verify-http')
    $brokerSkip = if (!(Has-FixtureBroker)) { 'Start the Chapter 19 RabbitMQ fixture on 127.0.0.1:5679.' }
    Invoke-Recipe '19-rabbitmq' 19 BoundaryBenchmarks @('--verify-broker') '' $brokerSkip
    Invoke-Recipe '20-regression' 20 RegressionBenchmarks @('--verify')
    Invoke-Recipe '21-case-studies' 21 CaseStudyBenchmarks @('--verify')
    Invoke-Recipe '21-delivery' 21 CaseStudyBenchmarks @('--flow',(Join-Path $out 'flow.bin')) '' $brokerSkip
    Invoke-Recipe '21-cancellation' 21 CaseStudyBenchmarks @('--verify-flow-cancellation',(Join-Path $out 'cancellation.bin')) '' $brokerSkip

    Invoke-Check 'diagnostic-tools' {
        $null = Invoke-Checked 'diagnostic-tools' $dotnetExe @('tool','restore')
    }
    if ($checks[-1].Status -eq 'Pass') {
        Invoke-Check '07-pinning-trace' {
            $trace = Join-Path $out 'pinning.nettrace'
            $worker = Recipe-Dll 07 PinningBenchmarks
            $null = Invoke-Checked '07-pinning-collect' $dotnetExe @(
                'tool','run','dotnet-trace','--','collect','--output',$trace,'--show-child-io',
                '--providers','Microsoft-Windows-DotNETRuntime:0x3:5,Chapter07-Pinning:0xFFFFFFFFFFFFFFFF:4',
                '--',$dotnetExe,'exec','--fx-version',$runtime,$worker,'--trace'
            )
            $null = Invoke-Checked '07-pinning-trace' $dotnetExe @(
                'exec','--fx-version',$runtime,(Recipe-Dll 07 PinningTraceReader),$trace
            )
        }
    }

    Invoke-Check 'evidence-index' {
        $manifest = Get-Content -LiteralPath 'evidence/manifest.json' -Raw | ConvertFrom-Json -AsHashtable
        if ($manifest.runtimeBuild -ne $runtimeBuild -or $manifest.sdk -ne $sdk) {
            throw 'The evidence index lists a different runtime build or SDK.'
        }
        $ids = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
        foreach ($record in $manifest.records) {
            if (!$ids.Add($record.id) -or $record.recipeRevision -notmatch '^[0-9a-f]{40}$') {
                throw "Invalid or duplicate evidence entry $($record.id)."
            }
            foreach ($path in @($record.record) + $record.inputs) {
                if (!$manifest.artifacts.Contains($path)) { throw "Unindexed artifact: $path." }
            }
        }
        foreach ($path in $manifest.artifacts.Keys) {
            if ($path -notmatch '^evidence/(artifacts|tables)/[a-zA-Z0-9_./-]+$' -or ($path -split '/') -contains '..') {
                throw "Invalid artifact path: $path."
            }
            $hash = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
            if ($hash -ne $manifest.artifacts[$path].sha256) { throw "Artifact hash differs: $path." }
        }
        "$($ids.Count) records verified against $($manifest.artifacts.Count) artifact hashes." |
            Set-Content -LiteralPath (Join-Path $out 'evidence-index.txt')
    }

    if ($BenchmarkSmoke) {
        $smokeSkip = if ($PSScriptRoot.Contains(',')) { 'Use a comma-free checkout for the generated BenchmarkDotNet project.' }
        Invoke-Check '02-benchmark-smoke' {
            $artifact = Join-Path $out 'benchmark'
            $log = Invoke-Checked '02-benchmark-smoke' $dotnetExe @(
                'exec','--fx-version',$runtime,(Recipe-Dll 02 FieldParsingBenchmarks),
                '--filter','*FieldParsingBenchmarks*','--launchCount','1','--warmupCount','3',
                '--iterationCount','6','--iterationTime','100','--artifacts',$artifact
            )
            $observed = Get-Content -LiteralPath $log -Raw
            $rows = @(Import-Csv -LiteralPath (Join-Path $artifact 'results/FieldParsingBenchmarks-report.csv'))
            $keys = @($rows | ForEach-Object { "$($_.Method):$($_.Count)" })
            if ($rows.Count -ne 4 -or (Compare-Object $keys @('Substring:16','Span:16','Substring:256','Span:256')) -or
                ($rows | Where-Object { $_.Mean -eq 'NA' -or $_.Runtime -ne '.NET 11.0' }) -or
                [regex]::Matches($observed, '(?m)^// Benchmark Process \d+ has exited with code 0\.').Count -ne 4 -or
                [regex]::Matches($observed, "(?m)^// Runtime=\.NET 11\.0\.0 \(11\.0\.0, $([regex]::Escape($runtimeBuild))\)").Count -ne 4) {
                throw "The benchmark cases, exits or runtime differ. See $log."
            }
        } $smokeSkip
    }
}
catch {
    Write-Result 'setup' Fail $_.Exception.Message
}
finally {
    $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:PATH = $oldRoot, $oldRootX64, $oldPath
    Pop-Location
}

$checks | Export-Csv -LiteralPath (Join-Path $out 'verification.csv')
$failed = @($checks.Where({ $_.Status -eq 'Fail' })).Count
$skipped = @($checks.Where({ $_.Status -eq 'Skip' })).Count
Write-Host "$($checks.Count - $failed - $skipped) passed, $failed failed, $skipped skipped. $out"
if ($failed -or ($RequireAll -and $skipped)) { exit 1 }
