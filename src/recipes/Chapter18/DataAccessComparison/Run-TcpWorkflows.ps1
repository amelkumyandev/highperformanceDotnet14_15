param(
    [Parameter(Mandatory)][string]$Output,
    [string]$DotNet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
if (!$env:HPNET_CH18_TCP) { throw 'Set HPNET_CH18_TCP for the dedicated TCP SQL Server fixture.' }
$hostPath = (Get-Command $DotNet -CommandType Application | Select-Object -First 1).Source
$oldRoot, $oldX64, $oldRoll = $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:DOTNET_ROLL_FORWARD
Push-Location (Join-Path $PSScriptRoot '../../../..')
try {
    $env:DOTNET_ROOT = Split-Path $hostPath
    $env:DOTNET_ROOT_X64 = $env:DOTNET_ROOT
    $env:DOTNET_ROLL_FORWARD = 'Disable'
    if ((& $hostPath --version) -ne '11.0.100') { throw 'Use SDK 11.0.100.' }
    $project = Join-Path $PSScriptRoot 'DataAccessComparison.csproj'
    & $hostPath restore $project --locked-mode
    if ($LASTEXITCODE) { throw 'Locked restore failed.' }
    & $hostPath build $project -c Release --no-restore
    if ($LASTEXITCODE) { throw 'Release build failed.' }
    $dll = Join-Path $PSScriptRoot 'bin/Release/net11.0/DataAccessComparison.dll'
    $dir = (New-Item -ItemType Directory -Path $Output).FullName
    & $hostPath --info | Set-Content (Join-Path $dir 'dotnet-info.txt')
    & $hostPath exec --fx-version 11.0.0 $dll --tcp-workflows $dir |
        Tee-Object (Join-Path $dir 'workflows.log')
    if ($LASTEXITCODE) { throw 'TCP workflow measurement failed.' }
}
finally {
    $env:DOTNET_ROOT, $env:DOTNET_ROOT_X64, $env:DOTNET_ROLL_FORWARD = $oldRoot, $oldX64, $oldRoll
    Pop-Location
}
