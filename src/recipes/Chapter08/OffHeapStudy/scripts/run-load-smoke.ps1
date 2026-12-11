[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [int]$Seed = 424242,
    [switch]$NoBuild,
    [string]$Output
)

. (Join-Path $PSScriptRoot 'common.ps1')

try {
    $startedUtc = [DateTimeOffset]::UtcNow
    Enter-RepositoryRoot
    Initialize-ArtifactDirectories
    $project = 'load/ManagedVsOffHeap.LoadTests/ManagedVsOffHeap.LoadTests.csproj'
    Assert-Path $project 'HTTP load-test project'
    if ([string]::IsNullOrWhiteSpace($Output)) {
        $Output = 'artifacts/load/ci-smoke/' + [DateTimeOffset]::UtcNow.ToString('yyyyMMddTHHmmssZ') + "-$PID"
    }
    $outputPath = New-ArtifactRunDirectory -Path $Output
    Write-EnvironmentMetadata -OutputDirectory $outputPath

    Set-Stage 'Run ci-smoke load profile'
    $arguments = @('run', '-c', $Configuration, '--project', $project)
    if ($NoBuild) { $arguments += '--no-build' }
    $arguments += @('--', '--profile', 'ci-smoke', '--modes', 'managed-gc,off-heap', '--seed', $Seed, '--output', $outputPath)
    Invoke-Checked dotnet @arguments

    Set-Stage 'Validate HTTP mode and large-payload result matrix'
    $expectedPayloadSizes = @(8192, 16384, 65536, 131072, 262144, 524288, 1048576)
    $resultFiles = @(Get-ChildItem -LiteralPath $outputPath -Filter 'http-smoke-result.json' -Recurse -File)
    if ($resultFiles.Count -ne 2) {
        throw "Expected two HTTP smoke result files, found $($resultFiles.Count)."
    }
    $results = @($resultFiles | ForEach-Object {
        Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json
    })
    foreach ($mode in @('managed-gc', 'off-heap')) {
        $modeResults = @($results | Where-Object { $_.Mode -eq $mode })
        if ($modeResults.Count -ne 1) {
            throw "Expected one HTTP smoke result for $mode, found $($modeResults.Count)."
        }
        $result = $modeResults[0]
        if ([int]$result.Errors -ne 0 -or [int]$result.Operations -le 0) {
            throw "HTTP smoke result for $mode is incomplete or contains errors."
        }
        if ([int]$result.LargePayloadRoundTrips -ne $expectedPayloadSizes.Count) {
            throw "HTTP smoke result for $mode recorded $($result.LargePayloadRoundTrips) large round trips instead of $($expectedPayloadSizes.Count)."
        }
        $payloadDifference = @(Compare-Object $expectedPayloadSizes @($result.LargePayloadSizesBytes))
        if ($payloadDifference.Count -ne 0) {
            throw "HTTP smoke result for $mode has the wrong large-payload catalog."
        }
        if ([bool]$result.PerformanceRankingAllowed) {
            throw "HTTP smoke result for $mode incorrectly permits performance ranking."
        }
    }

    [ordered]@{
        schemaVersion = 3
        startedUtc = $startedUtc.ToString('O')
        completedUtc = [DateTimeOffset]::UtcNow.ToString('O')
        status = 'PASS'
        configuration = $Configuration
        evidenceClass = 'E1-smoke'
        profile = 'ci-smoke'
        seed = $Seed
        modes = @('managed-gc', 'off-heap')
        largePayloadSizesBytes = $expectedPayloadSizes
        requiredLargePayloadRoundTripsPerMode = 7
        validatedModes = $results.Count
        validatedLargePayloadRoundTrips = ($results | Measure-Object -Property LargePayloadRoundTrips -Sum).Sum
        interpretation = 'HTTP wiring and error smoke only; not a performance ranking'
        output = $Output.Replace('\\', '/')
    } | ConvertTo-Json -Depth 3 |
        Set-Content -LiteralPath (Join-Path $outputPath 'wrapper-run-manifest.json') -Encoding utf8

    Write-Host "`nSMOKE LOAD: PASS"
    exit 0
}
catch {
    Write-Error "SMOKE LOAD: FAIL at stage '$script:CurrentStage'. $($_.Exception.Message)"
    exit 1
}
