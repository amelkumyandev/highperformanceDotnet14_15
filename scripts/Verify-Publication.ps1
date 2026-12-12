param(
    [string]$ReplayRoot,
    [string]$Report
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
if ($ReplayRoot) { $ReplayRoot = (Resolve-Path -LiteralPath $ReplayRoot).Path }
if ($Report) { $Report = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Report) }
Push-Location $repo
try {
    $manifest = Get-Content -LiteralPath 'evidence/manifest.json' -Raw | ConvertFrom-Json -AsHashtable
    $headings = @{}
    foreach ($line in Get-Content -LiteralPath 'README.md') {
        if ($line -match '^## Chapter (\d+)\. (.+)$') {
            $headings[$Matches[1]] = 'README.md#' + (($line.Substring(3).ToLowerInvariant() -replace '[^a-z0-9 -]', '') -replace ' ', '-')
        }
    }
    $special = @{
        'figure-4-3' = 'REPRODUCE.md#chapter-4-heap-root'
        'benchmark-8-6' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'figure-8-7' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'figure-8-8' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'verification-8-6' = 'REPRODUCE.md#chapter-8-server-gen-2'
        'benchmark-14-10' = 'REPRODUCE.md#chapter-14-fixed-arrival-sweep'
        'figure-14-10' = 'REPRODUCE.md#chapter-14-fixed-arrival-sweep'
        'benchmark-18-8' = 'REPRODUCE.md#chapter-18-tcp-workflows'
        'figure-18-10' = 'REPRODUCE.md#chapter-18-tcp-workflows'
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
            else { $headings[$section] }
        if (!$guide) { throw "Missing command guide for $($entry.id)." }
        $file, $anchor = $guide -split '#', 2
        if (!$guideCache.ContainsKey($file)) {
            $guideCache[$file] = @(Get-Content -LiteralPath $file | Where-Object { $_ -match '^#+ ' } |
                ForEach-Object { (($_ -replace '^#+ ', '').ToLowerInvariant() -replace '[^a-z0-9 -]', '') -replace ' ', '-' })
        }
        if ($anchor -and $anchor -notin $guideCache[$file]) { throw "Missing heading in $guide." }
        $index = if ($section -match '^\d+$') { 'evidence/index/chapter-{0:D2}.md' -f [int]$section }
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
        if ($load.Count -ne 18 -or $sql.Count -ne 18 -or $gc.Count -ne 14) {
            throw 'The live replay is missing an expected measurement window.'
        }
        if ((Get-Content -LiteralPath (Join-Path $ReplayRoot 'ch14/runtime.txt') -Raw) -notmatch '11\.0\.26\.53018' -or
            (Get-Content -LiteralPath (Join-Path $ReplayRoot 'ch18/environment.txt') -Raw) -notmatch '11\.0\.26\.53018') {
            throw 'The replay runtime build differs from the publication pin.'
        }
        $loadGroups = $arrivals | Group-Object RateBatchesPerSec, Case, Round -AsHashTable -AsString
        foreach ($rate in 8,20,40) {
            foreach ($case in 'Fused8','Staged8Io4Cpu','Staged8Io8Cpu') {
                foreach ($round in 1,2) {
                    $window = @($load.Where({ $_.RateBatchesPerSec -eq $rate -and $_.Case -eq $case -and $_.Round -eq $round }))
                    $batch = @($loadGroups["$rate, $case, $round"])
                    if ($window.Count -ne 1 -or [int]$window[0].OfferedBatches -ne 3 * $rate -or $batch.Count -ne 3 * $rate -or
                        @($batch.Arrival | Select-Object -Unique).Count -ne $batch.Count -or
                        @($batch.Where({ $_.Status -eq 'completed' -and ($_.ItemCompletionMs -split ' ').Count -eq 96 })).Count -ne [int]$window[0].SuccessfulBatches -or
                        @($batch.Where({ $_.Status -eq 'rejected' })).Count -ne [int]$window[0].RejectedBatches -or
                        @($batch.Where({ $_.Status -eq 'failed' })).Count -ne [int]$window[0].FailedBatches) {
                        throw "Invalid load replay: $rate $case round $round."
                    }
                }
            }
        }
        $sqlGroups = $operations | Group-Object Workload, Case, Round -AsHashTable -AsString
        foreach ($workload in 'Read32','Commit128') {
            foreach ($case in 'AdoNet','Dapper','EfCore') {
                foreach ($round in 1..3) {
                    $window = @($sql.Where({ $_.Workload -eq $workload -and $_.Case -eq $case -and $_.Round -eq $round }))
                    $ops = @($sqlGroups["$workload, $case, $round"])
                    if ($window.Count -ne 1 -or [int]$window[0].Operations -ne 120 -or $ops.Count -ne 120 -or
                        @($ops.Operation | Select-Object -Unique).Count -ne $ops.Count -or
                        $ops.Where({ [double]$_.ElapsedUs -le 0 -or [int]$_.Commands -lt 1 }).Count) {
                        throw "Invalid SQL replay: $workload $case round $round."
                    }
                }
            }
        }
        foreach ($round in 1..7) {
            foreach ($mode in 'off','on') {
                $trial = @($gc.Where({ $_.Round -eq $round -and $_.Background -eq $mode }))
                if ($trial.Count -ne 1 -or $trial[0].RuntimeBuild -ne $manifest.runtimeBuild -or
                    ($mode -eq 'on' -and [double]$trial[0].OverlapMs -le 0) -or
                    ($mode -eq 'off' -and [double]$trial[0].OverlapMs -ne 0) -or
                    !(Test-Path -LiteralPath (Join-Path $ReplayRoot "gen2/$($trial[0].Trace)") -PathType Leaf)) {
                    throw "Invalid Gen 2 replay: $mode round $round."
                }
            }
        }
        Write-Host 'Live replay validated for the fixed-arrival, SQL workflow, and Server Gen 2 runs.'
    }
    if ($Report) { $rows | Export-Csv -LiteralPath $Report }
    Write-Host "$($seen.Count) evidence records mapped to command guides and checked against $($manifest.artifacts.Count) artifact hashes."
}
finally {
    Pop-Location
}
