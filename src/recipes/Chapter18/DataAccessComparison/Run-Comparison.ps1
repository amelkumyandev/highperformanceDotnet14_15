param(
    [Parameter(Mandatory)]
    [string] $Artifacts
)

$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '../../../..')
try {
    if ((dotnet --version) -ne '11.0.100') { throw 'Use .NET SDK 11.0.100.' }
    $Artifacts = [IO.Path]::GetFullPath($Artifacts)
    if (Test-Path -LiteralPath $Artifacts) { throw 'Choose a new artifacts directory.' }
    New-Item -ItemType Directory -Path $Artifacts | Out-Null

    $project = Join-Path $PSScriptRoot 'DataAccessComparison.csproj'
    dotnet restore $project --locked-mode
    if ($LASTEXITCODE) { throw 'Locked restore failed.' }
    dotnet build $project -c Release --no-restore
    if ($LASTEXITCODE) { throw 'Release build failed.' }

    $dll = Join-Path $PSScriptRoot 'bin/Release/net11.0/DataAccessComparison.dll'
    dotnet exec --fx-version 11.0.0 $dll --verify |
        Tee-Object (Join-Path $Artifacts 'verify.txt')
    if ($LASTEXITCODE) { throw 'Fixture verification failed.' }

    foreach ($suite in 'PointRead', 'AggregateRead', 'LineRead', 'Commit') {
        $dir = Join-Path $Artifacts $suite
        New-Item -ItemType Directory -Path $dir | Out-Null
        $job = if ($suite -eq 'Commit') {
            @('--invocationCount', '32', '--unrollFactor', '1')
        } else {
            @('--iterationTime', '100')
        }
        dotnet exec --fx-version 11.0.0 $dll --filter "*${suite}Benchmarks*" `
            --launchCount 3 --warmupCount 4 --iterationCount 10 @job --artifacts $dir |
            Tee-Object (Join-Path $dir 'console.log')
        if ($LASTEXITCODE) { throw "$suite benchmarks failed." }
    }
} finally {
    Pop-Location
}
