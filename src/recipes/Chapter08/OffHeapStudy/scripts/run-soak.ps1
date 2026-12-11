[CmdletBinding()]
param(
    [ValidateRange(1, 1048576)]
    [int]$DatasetMiB = 8192,
    [string]$Duration = '02:00:00',
    [ValidateRange(1, 100)]
    [int]$Repetitions = 5,
    [int]$Seed = 424242,
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [string]$Output,
    [switch]$NoBuild
)

. (Join-Path $PSScriptRoot 'common.ps1')

try {
    Enter-RepositoryRoot
    Initialize-ArtifactDirectories
    $project = 'load/ManagedVsOffHeap.CoreLoadHarness/ManagedVsOffHeap.CoreLoadHarness.csproj'
    Assert-Path $project 'Core load harness project'
    if ((ConvertTo-DurationSeconds -Duration $Duration) -lt 7200) {
        throw 'Soak duration must be at least 02:00:00.'
    }

    $datasetGiB = [int][Math]::Ceiling($DatasetMiB / 1024.0)
    Set-Stage 'Soak memory preflight'
    Assert-MemoryHeadroom -DatasetGiB $datasetGiB
    if ([string]::IsNullOrWhiteSpace($Output)) {
        $Output = 'artifacts/load/soak/' + [DateTimeOffset]::UtcNow.ToString('yyyyMMddTHHmmssZ') + "-$PID"
    }
    $outputPath = New-ArtifactRunDirectory -Path $Output
    Write-EnvironmentMetadata -OutputDirectory $outputPath

    Set-Stage "Run $Repetitions randomized two-mode soak pairs"
    $arguments = @('run', '-c', $Configuration, '--project', $project)
    if ($NoBuild) { $arguments += '--no-build' }
    $arguments += @(
        '--', '--profile', 'soak', '--modes', 'managed-gc,off-heap',
        '--repetitions', $Repetitions, '--dataset-mib', $DatasetMiB,
        '--duration', $Duration, '--seed', $Seed, '--output', $outputPath
    )
    Invoke-Checked dotnet @arguments

    [ordered]@{
        schemaVersion = 2
        completedUtc = [DateTimeOffset]::UtcNow.ToString('O')
        status = 'PASS'
        evidenceClass = 'E4-candidate'
        comparison = 'one cache contract; managed-gc versus off-heap'
        modes = @('managed-gc', 'off-heap')
        datasetMiB = $DatasetMiB
        duration = $Duration
        repetitions = $Repetitions
        seed = $Seed
        output = $Output.Replace('\', '/')
    } | ConvertTo-Json -Depth 4 |
        Set-Content -LiteralPath (Join-Path $outputPath 'wrapper-run-manifest.json') -Encoding utf8

    Write-Host "`nSOAK: PASS"
    exit 0
}
catch {
    Write-Error "SOAK: FAIL at stage '$script:CurrentStage'. $($_.Exception.Message)"
    exit 1
}
