[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [ValidateRange(1, 100)]
    [int]$Repetitions = 5,
    [ValidateRange(1, 65536)]
    [int]$DatasetMiB = 32,
    [string]$Duration = '00:00:05',
    [int]$Seed = 424242,
    [ValidateSet('baseline-256', 'large-hot-values')]
    [string]$PayloadProfile = 'baseline-256',
    [switch]$NoBuild,
    [string]$Output
)

. (Join-Path $PSScriptRoot 'common.ps1')

try {
    $startedUtc = [DateTimeOffset]::UtcNow
    Enter-RepositoryRoot
    Initialize-ArtifactDirectories
    $project = 'load/ManagedVsOffHeap.CoreLoadHarness/ManagedVsOffHeap.CoreLoadHarness.csproj'
    Assert-Path $project 'Core comparison harness project'
    $durationSeconds = ConvertTo-DurationSeconds -Duration $Duration
    if ($durationSeconds -lt 1) { throw 'Duration must be at least one second.' }
    if ([string]::IsNullOrWhiteSpace($Output)) {
        $Output = 'artifacts/load/core-comparison/' + [DateTimeOffset]::UtcNow.ToString('yyyyMMddTHHmmssZ') + "-$PID"
    }

    $outputPath = New-ArtifactRunDirectory -Path $Output
    Write-EnvironmentMetadata -OutputDirectory $outputPath
    Set-Stage "Run $Repetitions randomized managed/off-heap pairs for $PayloadProfile"
    $arguments = @('run', '-c', $Configuration, '--project', $project)
    if ($NoBuild) { $arguments += '--no-build' }
    $arguments += @(
        '--', '--profile', 'ci-smoke', '--modes', 'managed-gc,off-heap',
        '--repetitions', $Repetitions, '--dataset-mib', $DatasetMiB,
        '--duration', $Duration, '--seed', $Seed, '--payload-profile', $PayloadProfile,
        '--output', $outputPath
    )
    Invoke-Checked dotnet @arguments

    Set-Stage "Validate $PayloadProfile paired result matrix"
    $summaryPath = Join-Path $outputPath 'core-load-summary.json'
    Assert-Path $summaryPath 'Core-load summary'
    $results = @(Get-Content -LiteralPath $summaryPath -Raw | ConvertFrom-Json)
    $expectedResultCount = 2 * $Repetitions
    if ($results.Count -ne $expectedResultCount) {
        throw "Expected $expectedResultCount child results for $PayloadProfile, found $($results.Count)."
    }

    $expectedDatasetBytes = $DatasetMiB * 1024L * 1024L
    $expectedPayloadSizes = if ($PayloadProfile -eq 'baseline-256') {
        @(256)
    } else {
        @(8192, 16384, 65536, 131072, 262144, 524288, 1048576)
    }

    foreach ($repetition in 0..($Repetitions - 1)) {
        $pair = @($results | Where-Object { [int]$_.Repetition -eq $repetition })
        if ($pair.Count -ne 2 -or @($pair.Mode | Sort-Object -Unique).Count -ne 2) {
            throw "Repetition $repetition does not contain exactly one managed-gc and one off-heap result."
        }
        if (@($pair | Where-Object { $_.Mode -notin @('managed-gc', 'off-heap') }).Count -ne 0) {
            throw "Repetition $repetition contains an unexpected ownership mode."
        }
        if (@($pair | Where-Object { [long]$_.Errors -ne 0 }).Count -ne 0) {
            throw "Repetition $repetition contains operation errors."
        }
        if (@($pair | Where-Object {
            $_.PayloadProfile -ne $PayloadProfile -or
            [long]$_.DatasetBytes -ne $expectedDatasetBytes -or
            [int]$_.Seed -ne $Seed -or
            [long]$_.PreloadItemCount -le 0 -or
            [long]$_.Operations -le 0
        }).Count -ne 0) {
            throw "Repetition $repetition contains mismatched or incomplete configuration."
        }
        if (@($pair.PreloadItemCount | Sort-Object -Unique).Count -ne 1) {
            throw "Repetition $repetition uses different preload item counts between modes."
        }
        foreach ($result in $pair) {
            $payloadDifference = @(Compare-Object $expectedPayloadSizes @($result.PayloadSizesBytes))
            if ($payloadDifference.Count -ne 0) {
                throw "Repetition $repetition mode $($result.Mode) has the wrong payload catalog."
            }
        }
    }

    $preloadItemCounts = @($results.PreloadItemCount | Sort-Object -Unique)
    if ($preloadItemCounts.Count -ne 1) {
        throw "The $PayloadProfile repetitions used inconsistent preload item counts."
    }

    [ordered]@{
        schemaVersion = 4
        startedUtc = $startedUtc.ToString('O')
        completedUtc = [DateTimeOffset]::UtcNow.ToString('O')
        status = 'PASS'
        evidenceClass = 'E3-controlled-same-host'
        modes = @('managed-gc', 'off-heap')
        repetitions = $Repetitions
        datasetMiB = $DatasetMiB
        duration = $Duration
        seed = $Seed
        payloadProfile = $PayloadProfile
        payloadSizesBytes = $expectedPayloadSizes
        validatedChildResults = $results.Count
        validatedPairs = $Repetitions
        preloadItemCount = $preloadItemCounts[0]
        zeroErrorResults = @($results | Where-Object { [long]$_.Errors -eq 0 }).Count
        output = $Output.Replace('\', '/')
    } | ConvertTo-Json -Depth 4 |
        Set-Content -LiteralPath (Join-Path $outputPath 'wrapper-run-manifest.json') -Encoding utf8

    Write-Host "`nCORE COMPARISON: PASS"
    exit 0
}
catch {
    Write-Error "CORE COMPARISON: FAIL at stage '$script:CurrentStage'. $($_.Exception.Message)"
    exit 1
}
