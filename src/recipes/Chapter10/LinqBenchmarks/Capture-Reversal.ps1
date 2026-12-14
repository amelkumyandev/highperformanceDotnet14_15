#requires -Version 7.3
param(
    [int] $FirstCpu = 2,
    [int] $SecondCpu = 10,
    [string] $Output = 'replay/reversal'
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
if (!$IsWindows -or ![Environment]::Is64BitProcess) { throw 'Use Windows x64.' }
$root = (Resolve-Path (Join-Path $PSScriptRoot '../../../..')).Path
Push-Location $root
$previousDisasm = $env:DOTNET_JitDisasm
$previousFile = $env:DOTNET_JitStdOutFile
try {
    if ((dotnet --version) -ne '11.0.100') { throw 'Use SDK 11.0.100.' }
    $linq = 'src/recipes/Chapter10/LinqBenchmarks'
    $reader = 'src/recipes/Chapter10/PrefixTraceReader'
    $dll = "$linq/bin/Release/net11.0/LinqBenchmarks.dll"
    $decode = "$reader/bin/Release/net11.0/PrefixTraceReader.dll"
    $out = (New-Item -ItemType Directory -Path $Output -Force).FullName
    if (Get-ChildItem -LiteralPath $out -Filter 'cycles-*') { throw 'Use a fresh output folder.' }
    dotnet tool restore
    foreach ($project in $linq,$reader) {
        dotnet restore $project --locked-mode
        dotnet build $project -c Release --no-restore
    }

    $providers = 'Microsoft-Windows-DotNETRuntime:0x10:5,Chapter10-Reversal:0xFFFFFFFF:5'
    $env:DOTNET_JitDisasm = 'PrefixBenchmarks:Consume *:ToArray'
    foreach ($run in 1..12) {
        $mode = @('AB','Array','Take','Take','Array','AB')[($run-1)%6]
        $cpu = if ($run -le 6) { $FirstCpu } else { $SecondCpu }
        $stem = "$out/cycles-$run"
        $env:DOTNET_JitStdOutFile = "$stem.asm"
        dotnet tool run dotnet-trace -- collect --show-child-io `
            --output "$stem.nettrace" --providers $providers `
            -- dotnet $dll --prefix-reversal $mode $cpu > "$stem.csv"
    }
    Remove-Item Env:DOTNET_JitDisasm,Env:DOTNET_JitStdOutFile
    foreach ($run in 1..12) {
        $stem = "$out/cycles-$run"
        dotnet $decode $stem | Tee-Object -FilePath "$stem.txt"
    }
} finally {
    $env:DOTNET_JitDisasm = $previousDisasm
    $env:DOTNET_JitStdOutFile = $previousFile
    Pop-Location
}
