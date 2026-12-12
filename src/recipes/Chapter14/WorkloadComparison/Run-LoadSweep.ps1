param(
    [Parameter(Mandatory)][string]$Output,
    [string]$DotNet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
$hostPath = (Get-Command $DotNet -CommandType Application | Select-Object -First 1).Source
$environment = @{
    DOTNET_ROOT = Split-Path $hostPath
    DOTNET_ROOT_X64 = Split-Path $hostPath
    DOTNET_ROLL_FORWARD = 'Disable'
}
$old = @{}
$server = $null
Push-Location (Join-Path $PSScriptRoot '../../../..')
try {
    foreach ($name in $environment.Keys) {
        $old[$name] = [Environment]::GetEnvironmentVariable($name)
        [Environment]::SetEnvironmentVariable($name, $environment[$name])
    }
    if ((& $hostPath --version) -ne '11.0.100') { throw 'Use SDK 11.0.100.' }
    $corelib = Join-Path (Split-Path $hostPath) 'shared/Microsoft.NETCore.App/11.0.0/System.Private.CoreLib.dll'
    $build = [Diagnostics.FileVersionInfo]::GetVersionInfo($corelib).FileVersion
    if ($build -ne '11.0.26.53018') { throw 'Use .NET 11.0.0 build 11.0.26.53018.' }
    $project = Join-Path $PSScriptRoot 'WorkloadComparison.csproj'
    & $hostPath restore $project --locked-mode
    if ($LASTEXITCODE) { throw 'Locked restore failed.' }
    & $hostPath build $project -c Release --no-restore
    if ($LASTEXITCODE) { throw 'Release build failed.' }
    $dll = Join-Path $PSScriptRoot 'bin/Release/net11.0/WorkloadComparison.dll'
    $dir = (New-Item -ItemType Directory -Path $Output).FullName
    & $hostPath --info | Set-Content (Join-Path $dir 'dotnet-info.txt')
    "SDK 11.0.100, .NET 11.0.0 build $build, net11.0, C# 15, Release" |
        Set-Content (Join-Path $dir 'runtime.txt')
    $start = [Diagnostics.ProcessStartInfo]::new($hostPath)
    $start.RedirectStandardInput = $true
    $start.RedirectStandardOutput = $true
    $start.UseShellExecute = $false
    foreach ($argument in @('exec', '--fx-version', '11.0.0', $dll, '--serve')) {
        $start.ArgumentList.Add($argument)
    }
    $server = [Diagnostics.Process]::Start($start)
    $ready = $server.StandardOutput.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(20)).GetAwaiter().GetResult()
    if ($ready -notmatch '^READY (http://127\.0\.0\.1:\d+)$') { throw 'The HTTP fixture did not become ready.' }
    $address = $Matches[1]
    $ready | Set-Content (Join-Path $dir 'server.txt')
    $available = [uint64]$server.ProcessorAffinity.ToInt64()
    $pacerMask = [long](1L -shl [Numerics.BitOperations]::Log2($available))
    $workloadMask = [long]($available -bxor [uint64]$pacerMask)
    if (!$workloadMask) { throw 'The pacing fixture requires at least two available logical processors.' }
    $server.ProcessorAffinity = [IntPtr]$workloadMask
    & $hostPath exec --fx-version 11.0.0 $dll --load-sweep $address $dir $pacerMask $workloadMask $server.Id |
        Tee-Object (Join-Path $dir 'load.txt')
    if ($LASTEXITCODE) { throw 'Load sweep failed.' }
}
finally {
    if ($server) {
        try {
            if (!$server.HasExited) {
                $server.StandardInput.WriteLine()
                if (!$server.WaitForExit(10000)) { $server.Kill() }
            }
        }
        finally { $server.Dispose() }
    }
    foreach ($name in $old.Keys) {
        [Environment]::SetEnvironmentVariable($name, $old[$name])
    }
    Pop-Location
}
