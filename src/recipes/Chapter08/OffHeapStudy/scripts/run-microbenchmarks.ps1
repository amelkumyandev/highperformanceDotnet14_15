[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [switch]$NoBuild,
    [string]$Output
)

. (Join-Path $PSScriptRoot 'common.ps1')

try {
    $startedUtc = [DateTimeOffset]::UtcNow
    Enter-RepositoryRoot
    Initialize-ArtifactDirectories
    $project = 'benchmarks/ManagedVsOffHeap.Benchmarks/ManagedVsOffHeap.Benchmarks.csproj'
    Assert-Path $project 'Benchmark project'
    if ([string]::IsNullOrWhiteSpace($Output)) {
        $Output = 'artifacts/benchmarks/' + [DateTimeOffset]::UtcNow.ToString('yyyyMMddTHHmmssZ') + "-$PID"
    }
    $runDirectory = New-ArtifactRunDirectory -Path $Output
    Write-EnvironmentMetadata -OutputDirectory $runDirectory

    $groups = [ordered]@{
        BinaryTtlCache = '*BinaryTtlCache*Benchmarks*'
    }
    foreach ($entry in $groups.GetEnumerator()) {
        Set-Stage "Microbenchmark group: $($entry.Key)"
        $groupOutput = Join-Path $runDirectory $entry.Key
        New-Item -ItemType Directory -Path $groupOutput -Force | Out-Null
        $arguments = @('run', '-c', $Configuration, '--project', $project)
        if ($NoBuild) { $arguments += '--no-build' }
        $arguments += @('--', '--filter', $entry.Value, '--artifacts', $groupOutput)
        Invoke-Checked dotnet @arguments
    }

    Set-Stage 'Validate complete BenchmarkDotNet result matrix'
    $benchmarkReports = @(Get-ChildItem -LiteralPath $runDirectory -Filter '*report-full.json' -Recurse -File)
    if ($benchmarkReports.Count -ne 2) {
        throw "Expected two BenchmarkDotNet full JSON reports, found $($benchmarkReports.Count)."
    }

    $benchmarkRecords = @($benchmarkReports | ForEach-Object {
        $report = Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json
        @($report.Benchmarks)
    })
    if ($benchmarkRecords.Count -ne 22) {
        throw "Expected 22 BenchmarkDotNet cases, found $($benchmarkRecords.Count)."
    }

    $incompleteRecords = @($benchmarkRecords | Where-Object {
        $null -eq $_.Statistics -or [int]$_.Statistics.N -le 0
    })
    if ($incompleteRecords.Count -ne 0) {
        throw "BenchmarkDotNet produced $($incompleteRecords.Count) case(s) without measured statistics."
    }

    $expectedPayloadBytes = @(64, 4096, 8192, 16384, 65536, 131072, 262144, 524288, 1048576)
    foreach ($mode in @('ManagedGc', 'OffHeap')) {
        foreach ($payloadBytes in $expectedPayloadBytes) {
            $matches = @($benchmarkRecords | Where-Object {
                $parameters = @($_.Parameters -split '&')
                $_.Method -eq 'ReadHotSetByPayloadSize' -and
                $parameters -contains "Mode=$mode" -and
                $parameters -contains "PayloadBytes=$payloadBytes"
            })
            if ($matches.Count -ne 1) {
                throw "Expected one read benchmark for mode=$mode and payload=$payloadBytes; found $($matches.Count)."
            }
        }

        foreach ($method in @('Replace256BHotSet', 'RemoveAndReuse256B')) {
            $matches = @($benchmarkRecords | Where-Object {
                $parameters = @($_.Parameters -split '&')
                $_.Method -eq $method -and $parameters -contains "Mode=$mode"
            })
            if ($matches.Count -ne 1) {
                throw "Expected one $method benchmark for mode=$mode; found $($matches.Count)."
            }
        }
    }

    [ordered]@{
        schemaVersion = 3
        startedUtc = $startedUtc.ToString('O')
        completedUtc = [DateTimeOffset]::UtcNow.ToString('O')
        status = 'PASS'
        configuration = $Configuration
        evidenceClass = 'E3-engineering'
        comparison = 'one cache contract; managed-gc versus off-heap ownership'
        groups = @($groups.Keys)
        reportFiles = $benchmarkReports.Count
        benchmarkCases = $benchmarkRecords.Count
        logicalManagedOffHeapPairs = 11
        readPayloadSizesBytes = $expectedPayloadBytes
        output = $Output.Replace('\\', '/')
    } | ConvertTo-Json -Depth 3 |
        Set-Content -LiteralPath (Join-Path $runDirectory 'wrapper-run-manifest.json') -Encoding utf8

    Write-Host "`nMICROBENCHMARKS: PASS"
    exit 0
}
catch {
    Write-Error "MICROBENCHMARKS: FAIL at stage '$script:CurrentStage'. $($_.Exception.Message)"
    exit 1
}
