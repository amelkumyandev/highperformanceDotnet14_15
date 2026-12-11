[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [Alias('Pid')]
    [ValidateRange(1, [int]::MaxValue)]
    [int]$ProcessId,
    [Parameter(Mandatory)]
    [Alias('Host')]
    [ValidateSet('quote-managed', 'quote-offheap', 'cache-managed', 'cache-offheap')]
    [string]$TargetHost,
    [string]$Duration = '00:05:00',
    [string]$Output
)

. (Join-Path $PSScriptRoot 'common.ps1')

$counters = $null
$trace = $null
$perf = $null

function Start-ArgumentListProcess {
    param(
        [Parameter(Mandatory)][string]$FileName,
        [Parameter(Mandatory)][string[]]$ArgumentList
    )

    $startInfo = [System.Diagnostics.ProcessStartInfo]::new()
    $startInfo.FileName = $FileName
    $startInfo.WorkingDirectory = $script:RepositoryRoot
    $startInfo.UseShellExecute = $false
    foreach ($argument in $ArgumentList) { $startInfo.ArgumentList.Add($argument) }
    $process = [System.Diagnostics.Process]::new()
    $process.StartInfo = $startInfo
    if (-not $process.Start()) { throw "Failed to start $FileName." }
    return $process
}

function Copy-TextSnapshot {
    param([string]$Source, [string]$Destination)
    if (Test-Path -LiteralPath $Source) {
        Get-Content -LiteralPath $Source -Raw | Set-Content -LiteralPath $Destination -Encoding utf8
    }
}

function Get-ProcessCgroupV2Directory {
    param([Parameter(Mandatory)][int]$Id)

    $line = Get-Content -LiteralPath "/proc/$Id/cgroup" -ErrorAction SilentlyContinue |
        Where-Object { $_ -match '^0::' } |
        Select-Object -First 1
    if (-not $line) { return $null }
    $relativePath = $line.Substring(3).TrimStart('/')
    $directory = Join-Path '/sys/fs/cgroup' $relativePath
    if (Test-Path -LiteralPath $directory -PathType Container) { return $directory }
    return $null
}

try {
    Enter-RepositoryRoot
    Initialize-ArtifactDirectories
    $durationSeconds = ConvertTo-DurationSeconds -Duration $Duration
    Get-Process -Id $ProcessId -ErrorAction Stop | Out-Null

    if ([string]::IsNullOrWhiteSpace($Output)) {
        $Output = "artifacts/traces/$TargetHost/$([DateTimeOffset]::UtcNow.ToString('yyyyMMddTHHmmssZ'))-$PID"
    }
    $outputPath = New-ArtifactRunDirectory -Path $Output

    Set-Stage 'Restore diagnostic tools and capture metadata'
    Invoke-Checked dotnet tool restore
    Write-EnvironmentMetadata -OutputDirectory $outputPath
    Get-Process -Id $ProcessId | Format-List * | Out-File -LiteralPath (Join-Path $outputPath 'process-before.txt') -Encoding utf8
    "targetHost=$TargetHost`nprocessId=$ProcessId`nduration=$Duration" |
        Set-Content -LiteralPath (Join-Path $outputPath 'diagnostic-request.txt') -Encoding utf8

    if ($IsWindows) {
        Get-CimInstance Win32_PerfRawData_PerfProc_Process |
            Where-Object { $_.IDProcess -eq $ProcessId } |
            Format-List * |
            Out-File -LiteralPath (Join-Path $outputPath 'windows-memory-before.txt') -Encoding utf8
    }
    else {
        Copy-TextSnapshot -Source "/proc/$ProcessId/smaps_rollup" -Destination (Join-Path $outputPath 'smaps-rollup-before.txt')
        $cgroupDirectory = Get-ProcessCgroupV2Directory -Id $ProcessId
        if ($cgroupDirectory) {
            $cgroupDirectory | Set-Content -LiteralPath (Join-Path $outputPath 'cgroup-path.txt') -Encoding utf8
        }
        foreach ($name in @('memory.current', 'memory.stat', 'memory.events', 'memory.pressure', 'memory.numa_stat')) {
            if ($cgroupDirectory) {
                Copy-TextSnapshot -Source (Join-Path $cgroupDirectory $name) -Destination (Join-Path $outputPath "cgroup-$($name.Replace('.', '-'))-before.txt")
            }
        }
    }

    Set-Stage "Collect runtime counters and GC trace for $Duration"
    $counters = Start-ArgumentListProcess -FileName 'dotnet' -ArgumentList @(
        'tool', 'run', 'dotnet-counters', 'collect', '--process-id', "$ProcessId",
        '--counters', 'System.Runtime', '--refresh-interval', '1', '--duration', $Duration,
        '--format', 'json', '-o', (Join-Path $outputPath 'runtime-counters.json')
    )
    $trace = Start-ArgumentListProcess -FileName 'dotnet' -ArgumentList @(
        'tool', 'run', 'dotnet-trace', 'collect', '--process-id', "$ProcessId",
        '--duration', $Duration, '--profile', 'gc-verbose', '-o', (Join-Path $outputPath 'gc-verbose.nettrace')
    )

    $perf = $null
    if (-not $IsWindows -and (Get-Command perf -ErrorAction SilentlyContinue)) {
        $perf = Start-ArgumentListProcess -FileName 'perf' -ArgumentList @(
            'stat', '-o', (Join-Path $outputPath 'perf-stat.txt'),
            '-e', 'cycles,instructions,cache-misses,branch-misses,page-faults,context-switches',
            '-p', "$ProcessId", '--', 'sleep', "$durationSeconds"
        )
    }
    elseif (-not $IsWindows) {
        'perf is not installed; perf-stat was NOT EXECUTED.' | Set-Content -LiteralPath (Join-Path $outputPath 'perf-stat-NOT-EXECUTED.txt') -Encoding utf8
    }

    $counters.WaitForExit()
    $trace.WaitForExit()
    if ($null -ne $perf) { $perf.WaitForExit() }
    if ($counters.ExitCode -ne 0) { throw "dotnet-counters failed with exit code $($counters.ExitCode)." }
    if ($trace.ExitCode -ne 0) { throw "dotnet-trace failed with exit code $($trace.ExitCode)." }
    if ($null -ne $perf -and $perf.ExitCode -ne 0) { throw "perf stat failed with exit code $($perf.ExitCode)." }

    Set-Stage 'Capture post-collection memory snapshots'
    Get-Process -Id $ProcessId -ErrorAction Stop | Format-List * | Out-File -LiteralPath (Join-Path $outputPath 'process-after.txt') -Encoding utf8
    if ($IsWindows) {
        Get-CimInstance Win32_PerfRawData_PerfProc_Process |
            Where-Object { $_.IDProcess -eq $ProcessId } |
            Format-List * |
            Out-File -LiteralPath (Join-Path $outputPath 'windows-memory-after.txt') -Encoding utf8
    }
    else {
        Copy-TextSnapshot -Source "/proc/$ProcessId/smaps_rollup" -Destination (Join-Path $outputPath 'smaps-rollup-after.txt')
        foreach ($name in @('memory.current', 'memory.stat', 'memory.events', 'memory.pressure', 'memory.numa_stat')) {
            if ($cgroupDirectory) {
                Copy-TextSnapshot -Source (Join-Path $cgroupDirectory $name) -Destination (Join-Path $outputPath "cgroup-$($name.Replace('.', '-'))-after.txt")
            }
        }
    }

    Write-Host "`nDIAGNOSTICS: PASS ($TargetHost, PID $ProcessId)"
    Write-Host 'No process dump was taken; full dumps require an explicit separate operator action and reserved headroom.'
    exit 0
}
catch {
    Write-Error "DIAGNOSTICS: FAIL at stage '$script:CurrentStage'. $($_.Exception.Message)"
    exit 1
}
finally {
    foreach ($collector in @($counters, $trace, $perf)) {
        if ($null -eq $collector) { continue }
        try {
            if (-not $collector.HasExited) {
                $collector.Kill($true)
                $collector.WaitForExit()
            }
        }
        finally {
            $collector.Dispose()
        }
    }
}
