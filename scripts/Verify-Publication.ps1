param(
    [string]$ReplayRoot,
    [string]$Report,
    [string]$DotNet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$oldRoot, $oldX64, $oldRoll = $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:DOTNET_ROLL_FORWARD
if ($ReplayRoot) { $ReplayRoot = (Resolve-Path -LiteralPath $ReplayRoot).Path }
if ($Report) { $Report = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Report) }
Push-Location $repo
try {
    $manifest = Get-Content -LiteralPath 'evidence/manifest.json' -Raw | ConvertFrom-Json -AsHashtable
    $headings = @{}
    foreach ($line in Get-Content -LiteralPath 'README.md') {
        if ($line -match '^## Chapter (\d+[A-Z]?)\. (.+)$') {
            $headings[$Matches[1]] = 'README.md#' + (($line.Substring(3).ToLowerInvariant() -replace '[^a-z0-9 -]', '') -replace ' ', '-')
        }
    }
    $special = @{
        'benchmark-10-6' = 'REPRODUCE.md#chapter-10-investigate-the-cost-of-a-full-prefix'
        'benchmark-10-7' = 'REPRODUCE.md#chapter-10-investigate-the-cost-of-a-full-prefix'
        'figure-10-8' = 'REPRODUCE.md#chapter-10-investigate-the-cost-of-a-full-prefix'
        'figure-10-9' = 'REPRODUCE.md#chapter-10-investigate-the-cost-of-a-full-prefix'
        'diagnostic-10-prefix' = 'REPRODUCE.md#chapter-10-investigate-the-cost-of-a-full-prefix'
        'benchmark-10-5' = 'REPRODUCE.md#chapter-10-stop-after-the-requested-matches'
        'figure-10-7' = 'REPRODUCE.md#chapter-10-stop-after-the-requested-matches'
        'verification-12-join' = 'REPRODUCE.md#chapter-12-cancel-the-wait-and-observe-the-join'
        'figure-4-3' = 'REPRODUCE.md#chapter-4-heap-root'
        'benchmark-8-6' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'figure-8-7' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'figure-8-8' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'verification-8-6' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'benchmark-8-10' = 'REPRODUCE.md#chapter-8-loh-sweeping-and-compaction'
        'figure-8-12' = 'REPRODUCE.md#chapter-8-loh-sweeping-and-compaction'
        'figure-8-13' = 'REPRODUCE.md#chapter-8-loh-sweeping-and-compaction'
        'benchmark-10-4' = 'REPRODUCE.md#chapter-10-replay-or-materialize-a-projection'
        'figure-10-6' = 'REPRODUCE.md#chapter-10-replay-or-materialize-a-projection'
        'benchmark-14-10' = 'REPRODUCE.md#chapter-14-fixed-arrival-sweep'
        'benchmark-14-11' = 'REPRODUCE.md#chapter-14-fixed-arrival-sweep'
        'figure-14-10' = 'REPRODUCE.md#chapter-14-fixed-arrival-sweep'
        'benchmark-18-8' = 'REPRODUCE.md#chapter-18-tcp-workflows'
        'benchmark-18-9' = 'REPRODUCE.md#chapter-18-tcp-workflows'
        'figure-18-10' = 'REPRODUCE.md#chapter-18-tcp-workflows'
        'figure-18-11' = 'REPRODUCE.md#chapter-18-tcp-workflows'
        'arrival-14-windows' = 'REPRODUCE.md#chapter-14-compare-individual-arrival-windows'
        'verification-14-handoff' = 'REPRODUCE.md#chapter-14-who-returns-the-header'
        'benchmark-18-11' = 'REPRODUCE.md#chapter-18-sparse-order-details'
        'figure-18-13' = 'REPRODUCE.md#chapter-18-sparse-order-details'
        'benchmark-18-10' = 'REPRODUCE.md#chapter-18-load-related-rows-with-ef-core'
        'diagnostic-18-2' = 'REPRODUCE.md#chapter-18-load-related-rows-with-ef-core'
        'figure-18-12' = 'REPRODUCE.md#chapter-18-load-related-rows-with-ef-core'
        'verification-a-14-18' = 'REPRODUCE.md#reproduce-the-chapter-14-and-chapter-18-comparisons'
    }
    foreach ($id in 'benchmark-14-6','benchmark-14-7','benchmark-14-8','benchmark-14-9','figure-14-8','figure-14-9') {
        $special[$id] = 'REPRODUCE.md#chapter-14-http-concurrency-and-staged-cpu-work'
    }
    foreach ($id in 'benchmark-18-4','benchmark-18-5','benchmark-18-6','benchmark-18-7','figure-18-6','figure-18-7','figure-18-8','figure-18-9') {
        $special[$id] = 'REPRODUCE.md#chapter-18-ef-core-dapper-and-adonet'
    }
    foreach ($id in 'benchmark-3-1','figure-3-2','diagnostic-3-2','benchmark-5-5','benchmark-5-6','figure-5-6','figure-5-7','benchmark-8-9','figure-8-11','benchmark-11-3','figure-11-5','diagnostic-11-2') {
        $special[$id] = 'REPRODUCE.md#replay-the-community-talk-comparisons'
    }

    foreach ($path in $manifest.artifacts.Keys) {
        if ($path -notmatch '^evidence/(artifacts|tables)/[a-zA-Z0-9_./-]+$' -or ($path -split '/') -contains '..') {
            throw "Invalid indexed evidence path: $path."
        }
        if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $manifest.artifacts[$path].sha256) {
            throw "Evidence hash differs: $path."
        }
    }
    $seen = [Collections.Generic.HashSet[string]]::new()
    $guideCache = @{}
    $rows = foreach ($entry in $manifest.records) {
        if (!$seen.Add($entry.id) -or $entry.recipeRevision -notmatch '^[0-9a-f]{40}$') {
            throw "Invalid or duplicate record: $($entry.id)."
        }
        foreach ($path in @($entry.record) + $entry.inputs) {
            if (!$manifest.artifacts.Contains($path)) { throw "Unindexed evidence: $path." }
        }
        $section = ($entry.id -split '-')[1]
        $guide = if ($special.ContainsKey($entry.id)) { $special[$entry.id] }
            elseif ($entry.sourceRepository) { 'src/recipes/Chapter08/OffHeapStudy/README.md' }
            elseif ($section -eq 'a') {
                if ($entry.id -in 'figure-a-2','figure-a-3') { 'REPRODUCE.md#capture-the-matching-live-heaps' }
                else { 'REPRODUCE.md#run-the-chapter-21-benchmarks' }
            }
            elseif ($section -eq 'b') { 'evidence/index/appendix-b.md' }
            elseif ($section -eq '2a') { 'REPRODUCE.md#chapter-2a-inside-coreclr' }
            else { $headings[$section] }
        if (!$guide) { throw "Missing command guide for $($entry.id)." }
        $file, $anchor = $guide -split '#', 2
        if (!$guideCache.ContainsKey($file)) {
            $guideCache[$file] = @(Get-Content -LiteralPath $file | Where-Object { $_ -match '^#+ ' } |
                ForEach-Object { (($_ -replace '^#+ ', '').ToLowerInvariant() -replace '[^a-z0-9 -]', '') -replace ' ', '-' })
        }
        if ($anchor -and $anchor -notin $guideCache[$file]) { throw "Missing heading in $guide." }
        $index = if ($section -match '^\d+$') { 'evidence/index/chapter-{0:D2}.md' -f [int]$section }
            elseif ($section -eq '2a') { 'evidence/index/chapter-02a.md' }
            else { "evidence/index/appendix-$section.md" }
        if (!(Test-Path -LiteralPath $index -PathType Leaf)) { throw "Missing evidence index: $index." }
        $source = if ($entry.sourceRepository) { $entry.sourceRepository }
            else { 'https://github.com/amelkumyandev/highperformanceDotnet14_15' }
        [pscustomobject]@{
            Case = $entry.label
            CommandGuide = $guide
            EvidenceIndex = $index
            Artifact = $entry.record
            Source = "$source/tree/$($entry.recipeRevision)"
            RuntimeBuild = $entry.runtimeBuild ?? $manifest.runtimeBuild
        }
    }

    if ($ReplayRoot) {
        $load = @(Import-Csv -LiteralPath (Join-Path $ReplayRoot 'ch14/sweep.csv'))
        $arrivals = @(Import-Csv -LiteralPath (Join-Path $ReplayRoot 'ch14/arrivals.csv'))
        $sql = @(Import-Csv -LiteralPath (Join-Path $ReplayRoot 'ch18/workflows.csv'))
        $operations = @(Import-Csv -LiteralPath (Join-Path $ReplayRoot 'ch18/operations.csv'))
        $gc = @(Import-Csv -LiteralPath (Join-Path $ReplayRoot 'gen2/samples.csv'))
        if ($load.Count -ne 27 -or $sql.Count -ne 36 -or $gc.Count -ne 14) {
            throw 'The live replay is missing an expected measurement window.'
        }
        if ((Get-Content -LiteralPath (Join-Path $ReplayRoot 'ch14/runtime.txt') -Raw) -notmatch '11\.0\.26\.53018' -or
            (Get-Content -LiteralPath (Join-Path $ReplayRoot 'ch18/environment.txt') -Raw) -notmatch '11\.0\.26\.53018') {
            throw 'The replay runtime build differs from the publication pin.'
        }
        $isolation = Get-Content -LiteralPath (Join-Path $ReplayRoot 'ch14/isolation.txt') -Raw
        if ($isolation -notmatch '^Payload PID (\d+); worker PID (\d+); pacer PID (\d+)\. Pacer affinity 0x([0-9A-F]+); workload and payload affinity 0x([0-9A-F]+)\.$' -or
            @($Matches[1..3] | Select-Object -Unique).Count -ne 3 -or
            ([Convert]::ToUInt64($Matches[4],16) -band [Convert]::ToUInt64($Matches[5],16)) -ne 0) {
            throw 'The load generator isolation record differs from the fixture.'
        }
        $loadGroups = $arrivals | Group-Object RateBatchesPerSec, Case, Round -AsHashTable -AsString
        foreach ($rate in 8,20,40) {
            foreach ($case in 'Fused8','Staged8Io4Cpu','Staged8Io8Cpu') {
                foreach ($round in 1..3) {
                    $window = @($load.Where({ $_.RateBatchesPerSec -eq $rate -and $_.Case -eq $case -and $_.Round -eq $round }))
                    $batch = @($loadGroups["$rate, $case, $round"])
                    if ($window.Count -ne 1 -or [int]$window[0].OfferedBatches -ne 4 * $rate -or $batch.Count -ne 4 * $rate -or
                        @($batch.Arrival | Select-Object -Unique).Count -ne $batch.Count -or
                        @($batch.Where({ $_.Status -eq 'completed' -and ($_.ItemCompletionMs -split ' ').Count -eq 96 })).Count -ne [int]$window[0].SuccessfulBatches -or
                        @($batch.Where({ $_.Status -eq 'rejected' })).Count -ne [int]$window[0].RejectedBatches -or
                        @($batch.Where({ [double]$_.PacerLagMs -lt 0 -or [double]$_.ReceiveLagMs -lt 0 })).Count -ne 0 -or
                        @($batch.Where({ $_.Status -eq 'failed' })).Count -ne [int]$window[0].FailedBatches) {
                        throw "Invalid load replay: $rate $case round $round."
                    }
                }
            }
        }
        $control = @(Import-Csv -LiteralPath (Join-Path $ReplayRoot 'ch18/calibration.csv'))
        if ($control.Count -lt 3 -or $control[-1].Ready -ne 'True') { throw 'The SQL preflight did not qualify.' }
        $recent = $control | Select-Object -Last 3
        $medians = $recent.MedianUs | ForEach-Object { [double]$_ } | Measure-Object -Minimum -Maximum
        if ($medians.Maximum -gt 2 * $medians.Minimum -or $recent.Where({ [double]$_.P95Us -gt 20000 }).Count) {
            throw 'The SQL preflight metrics are outside the prescribed band.'
        }
        $sqlGroups = $operations | Group-Object Connections, Workload, Case, Round -AsHashTable -AsString
        foreach ($connections in 1,4) {
            foreach ($workload in 'Read32','Commit128') {
                foreach ($case in 'AdoNet','Dapper','EfCore') {
                    foreach ($round in 1..3) {
                        $window = @($sql.Where({ $_.Connections -eq $connections -and $_.Workload -eq $workload -and $_.Case -eq $case -and $_.Round -eq $round }))
                        $ops = @($sqlGroups["$connections, $workload, $case, $round"])
                        $expectedCommands = if ($workload -eq 'Commit128' -and $case -eq 'EfCore') { 4 } else { 1 }
                        if ($window.Count -ne 1 -or [int]$window[0].Operations -ne 160 -or $ops.Count -ne 160 -or
                            @($ops | Group-Object Session, Operation).Count -ne $ops.Count -or
                            @($ops.Session | Select-Object -Unique).Count -ne $connections -or
                            $ops.Where({ [double]$_.ElapsedUs -le 0 -or [int]$_.Commands -ne $expectedCommands }).Count) {
                            throw "Invalid SQL replay: $connections connection(s), $workload $case round $round."
                        }
                        $before = [double]$window[0].ControlBeforeMedianUs
                        $after = [double]$window[0].ControlAfterMedianUs
                        $steady = [Math]::Max($before,$after) -le 2 * [Math]::Min($before,$after) -and
                            [double]$window[0].ControlBeforeP95Us -le 20000 -and [double]$window[0].ControlAfterP95Us -le 20000
                        if ($window[0].ControlStable -ne $steady.ToString()) {
                            throw "SQL control flag disagrees with the recorded values: $connections $workload $case round $round."
                        }
                    }
                }
            }
        }

        $hostPath = (Get-Command $DotNet -CommandType Application | Select-Object -First 1).Source
        $env:DOTNET_ROOT = Split-Path $hostPath
        $env:DOTNET_ROOT_X64 = $env:DOTNET_ROOT
        $env:DOTNET_ROLL_FORWARD = 'Disable'
        $corelib = Join-Path $env:DOTNET_ROOT 'shared/Microsoft.NETCore.App/11.0.0/System.Private.CoreLib.dll'
        if ((& $hostPath --version) -ne $manifest.sdk -or
            [Diagnostics.FileVersionInfo]::GetVersionInfo($corelib).FileVersion -ne $manifest.runtimeBuild) {
            throw 'Use the pinned SDK and runtime build to decode the replay traces.'
        }
        $project = 'src/recipes/Chapter08/MemoryPressureLab'
        & $hostPath restore $project --locked-mode | Out-Host
        if ($LASTEXITCODE) { throw 'Trace reader locked restore failed.' }
        & $hostPath build $project -c Release --no-restore | Out-Host
        if ($LASTEXITCODE) { throw 'Trace reader build failed.' }
        $reader = Join-Path $project 'bin/Release/net11.0/MemoryPressureLab.dll'
        $traceHashes = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
        $number = '\d+(?:\.\d+)?'
        $metrics = "(?m)^Result: wall=($number); gc=($number); overlap=($number); pause=($number); windows=(\d+)\s*$"
        $values = [Globalization.CultureInfo]::InvariantCulture
        foreach ($round in 1..7) {
            foreach ($mode in 'off','on') {
                $trial = @($gc.Where({ $_.Round -eq $round -and $_.Background -eq $mode }))
                $name = 'server-gen2-{0}-{1:D2}.nettrace' -f $mode,$round
                $capture = Join-Path $ReplayRoot "gen2/$name"
                if ($trial.Count -ne 1 -or $trial[0].RuntimeBuild -ne $manifest.runtimeBuild -or
                    $trial[0].Trace -cne $name -or !(Test-Path -LiteralPath $capture -PathType Leaf)) {
                    throw "Invalid Gen 2 replay: $mode round $round."
                }
                $decoded = & $hostPath exec --fx-version 11.0.0 $reader --read-server-gen2 $capture $mode
                if ($LASTEXITCODE -or ($decoded -join "`n") -notmatch $metrics) {
                    throw "The trace contents do not prove the expected Gen 2 result for $name."
                }
                if (!$traceHashes.Add((Get-FileHash -LiteralPath $capture).Hash)) {
                    throw "Duplicate Gen 2 capture: $name."
                }
                $columns = 'WallMs','GcMs','OverlapMs','PauseMs','PauseWindows'
                for ($i = 0; $i -lt $columns.Length; $i++) {
                    $recorded = [double]::Parse($trial[0].PSObject.Properties[$columns[$i]].Value, $values)
                    $actual = [double]::Parse($Matches[$i + 1], $values)
                    if ([math]::Abs($recorded - $actual) -gt 0.0000005) {
                        throw "Decoded $($columns[$i]) differs from samples.csv for $name."
                    }
                }
            }
        }
        Write-Host 'Live replay validated for the isolated-pacer and SQL workflow windows. Decoded 14 Gen 2 captures and matched their events and values to samples.csv.'
    }
    if ($Report) { $rows | Export-Csv -LiteralPath $Report }
    Write-Host "$($seen.Count) evidence records mapped to command guides and checked against $($manifest.artifacts.Count) artifact hashes."
}
finally {
    $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:DOTNET_ROLL_FORWARD = $oldRoot, $oldX64, $oldRoll
    Pop-Location
}
