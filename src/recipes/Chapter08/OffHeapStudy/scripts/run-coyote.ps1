[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [ValidateRange(1000, [int]::MaxValue)]
    [int]$Iterations = 1000,
    [switch]$NoRestore,
    [string]$Output
)

. (Join-Path $PSScriptRoot 'common.ps1')

try {
    $startedUtc = [DateTimeOffset]::UtcNow
    Enter-RepositoryRoot
    Initialize-ArtifactDirectories
    $project = 'tests/Integration/Concurrency.Coyote/Concurrency.Coyote.csproj'
    Assert-Path $project 'Coyote concurrency project'

    Set-Stage 'Restore Coyote tool and project'
    Invoke-Checked dotnet tool restore
    if (-not $NoRestore) {
        Invoke-ProjectRestore -Target $project
    }

    Set-Stage "Build Coyote project ($Configuration)"
    $buildArguments = @('build', $project, '-c', $Configuration, '-warnaserror')
    if ($NoRestore) { $buildArguments += '--no-restore' }
    Invoke-Checked dotnet @buildArguments

    if ([string]::IsNullOrWhiteSpace($Output)) {
        $Output = 'artifacts/coyote/' + [DateTimeOffset]::UtcNow.ToString('yyyyMMddTHHmmssZ') + "-$PID"
    }
    $runDirectory = New-ArtifactRunDirectory -Path $Output
    Write-EnvironmentMetadata -OutputDirectory $runDirectory

    Set-Stage "Run $Iterations Coyote schedules"
    $coyoteOutput = Join-Path $runDirectory 'output'
    New-Item -ItemType Directory -Path $coyoteOutput -Force | Out-Null
    $modelCount = 6
    $schedulesPerModel = [int][Math]::Ceiling($Iterations / [double]$modelCount)
    $executedSchedules = $schedulesPerModel * $modelCount
    $previousScheduleCount = $env:COYOTE_SCHEDULES_PER_MODEL
    $previousOutputDirectory = $env:COYOTE_OUTPUT_DIRECTORY
    try {
        $env:COYOTE_SCHEDULES_PER_MODEL = $schedulesPerModel.ToString([Globalization.CultureInfo]::InvariantCulture)
        $env:COYOTE_OUTPUT_DIRECTORY = $coyoteOutput
        $testArguments = @(
            'test', $project, '-c', $Configuration, '--no-build',
            '--filter', 'FullyQualifiedName~CoyoteControlPlaneTests',
            '--results-directory', $runDirectory,
            '--logger', 'trx;LogFileName=coyote-tests.trx'
        )
        Invoke-Checked dotnet @testArguments
    }
    finally {
        $env:COYOTE_SCHEDULES_PER_MODEL = $previousScheduleCount
        $env:COYOTE_OUTPUT_DIRECTORY = $previousOutputDirectory
    }

    $traceFiles = @(Get-ChildItem -Path $runDirectory -Filter '*.trace' -Recurse -File)
    $replayPath = Join-Path $runDirectory 'replay-commands.txt'
    if ($traceFiles.Count -gt 0) {
        $commands = foreach ($trace in $traceFiles) {
            "`$env:COYOTE_REPLAY_TRACE='$($trace.FullName)'; dotnet test $project -c $Configuration --filter 'FullyQualifiedName~<model-name>'"
        }
        $commands | Set-Content -LiteralPath $replayPath -Encoding utf8
        Write-Host 'Coyote replay commands:'
        $commands | ForEach-Object { Write-Host $_ }
    }
    else {
        "No failure trace was emitted. Future traces include a sibling model-specific replay file." |
            Set-Content -LiteralPath $replayPath -Encoding utf8
    }

    @(
        "requested-schedules=$Iterations",
        "models=$modelCount",
        "schedules-per-model=$schedulesPerModel",
        "executed-schedules=$executedSchedules",
        "execution=in-process TestingEngine (.NET 10 compatible)"
    ) | Set-Content -LiteralPath (Join-Path $runDirectory 'schedule-manifest.txt') -Encoding utf8

    [ordered]@{
        schemaVersion = 1
        startedUtc = $startedUtc.ToString('O')
        completedUtc = [DateTimeOffset]::UtcNow.ToString('O')
        status = 'PASS'
        configuration = $Configuration
        requestedSchedules = $Iterations
        executedSchedules = $executedSchedules
        output = $Output.Replace('\\', '/')
    } | ConvertTo-Json -Depth 3 |
        Set-Content -LiteralPath (Join-Path $runDirectory 'wrapper-run-manifest.json') -Encoding utf8

    Write-Host "`nCOYOTE: PASS ($executedSchedules schedules)"
    exit 0
}
catch {
    Write-Error "COYOTE: FAIL at stage '$script:CurrentStage'. $($_.Exception.Message)"
    exit 1
}
