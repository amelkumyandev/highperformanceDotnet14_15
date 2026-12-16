#requires -Version 7.3
param([int] $Cpu = 2, [string] $Output = 'replay/tiering', [switch] $ProfiledOnly)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (!$IsWindows -or ![Environment]::Is64BitProcess) { throw 'Use Windows x64.' }
$settings = @{
    P = @('1','1') # tiering with dynamic PGO
    T = @('1','0') # tiering without dynamic PGO
    F = @('0','0') # no tiering, no dynamic PGO
}
$orders = 'PTF','TFP','FPT','FTP','TPF','PFT'
if ($ProfiledOnly) { $orders = @('PPP') * 6 }
$names = 'TieredCompilation','TieredPGO','ReadyToRun','JitDisasm','JitStdOutFile'
$old = @{}
foreach ($name in $names) { $old[$name] = [Environment]::GetEnvironmentVariable("DOTNET_$name") }
Push-Location (Resolve-Path "$PSScriptRoot/../../../..")
try {
    if ((dotnet --version) -ne '11.0.100') { throw 'Use SDK 11.0.100.' }
    $out = (New-Item -ItemType Directory -Path $Output -Force).FullName
    if (Get-ChildItem -LiteralPath $out -Filter 'cycles-*') { throw 'Choose a fresh folder.' }
    dotnet tool restore
    dotnet restore $PSScriptRoot --locked-mode
    dotnet build $PSScriptRoot -c Release --no-restore
    $dll = "$PSScriptRoot/bin/Release/net11.0/LinqBenchmarks.dll"
    $providers = 'Microsoft-Windows-DotNETRuntime:0x10:5,Chapter10-Reversal:0xFFFFFFFF:5'
    $env:DOTNET_ReadyToRun = '1'
    $env:DOTNET_JitDisasm = 'PrefixBenchmarks:Consume *:ToArray'
    'Run,Round,Setting,TieredCompilation,TieredPGO,ReadyToRun,Cpu' | Set-Content "$out/cases.csv"
    $run = 0
    foreach ($order in $orders) {
        foreach ($key in $order.ToCharArray()) {
            $round = 1 + [math]::Floor($run / 3)
            $run++
            $stem = "$out/cycles-$run"
            $env:DOTNET_TieredCompilation, $env:DOTNET_TieredPGO = $settings[[string]$key]
            $env:DOTNET_JitStdOutFile = "$stem.asm"
            "$run,$round,$key,$env:DOTNET_TieredCompilation,$env:DOTNET_TieredPGO,1,$Cpu" |
                Add-Content "$out/cases.csv"
            dotnet tool run dotnet-trace -- collect --show-child-io `
                --output "$stem.nettrace" --providers $providers `
                -- dotnet $dll --prefix-reversal Array $Cpu > "$stem.csv"
        }
    }
} finally {
    foreach ($name in $names) { [Environment]::SetEnvironmentVariable("DOTNET_$name", $old[$name]) }
    Pop-Location
}
