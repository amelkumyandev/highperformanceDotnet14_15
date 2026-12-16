#requires -Version 7.3
param(
    [Parameter(Mandatory)]
    [ValidateSet('Start','Measure','Stop','Read')]
    [string] $Action,
    [string] $Folder = 'replay/schedule',
    [int] $FirstCpu = 2,
    [int] $SecondCpu = 10
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (!$IsWindows -or ![Environment]::Is64BitProcess) { throw 'Use Windows x64.' }
Push-Location (Resolve-Path "$PSScriptRoot/../../../..")
try {
    $profilePath = 'src/recipes/Chapter18/DataAccessComparison/diagnostics/ch18-scheduler.wprp'
    $profilePath = (Resolve-Path $profilePath).Path
    $etl = [IO.Path]::GetFullPath("$Folder/scheduler.etl", $PWD.Path)
    $wpr = "$env:WINDIR/System32/wpr.exe"
    # Only Start and Stop require an administrator terminal. Keep the system trace local.
    switch ($Action) {
        Start {
            if (Test-Path -LiteralPath $Folder) { throw 'Use a new output directory.' }
            New-Item -ItemType Directory -Path $Folder | Out-Null
            & $wpr -start "$profilePath!HPNetScheduler" -filemode -instancename HPNetCh10
        }
        Measure {
            & "$PSScriptRoot/../LinqBenchmarks/Capture-Reversal.ps1" `
                -FirstCpu $FirstCpu -SecondCpu $SecondCpu -Output $Folder
        }
        Stop {
            & $wpr -stop $etl -instancename HPNetCh10
        }
        Read {
            if ((dotnet --version) -ne '11.0.100') { throw 'Use SDK 11.0.100.' }
            dotnet restore $PSScriptRoot --locked-mode
            dotnet build $PSScriptRoot -c Release --no-restore
            $reader = "$PSScriptRoot/bin/Release/net11.0/PrefixTraceReader.dll"
            dotnet $reader --schedule $Folder $etl |
                Tee-Object -FilePath "$Folder/schedule.txt"
        }
    }
} finally {
    Pop-Location
}
