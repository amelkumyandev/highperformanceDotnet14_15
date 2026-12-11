param(
    [Parameter(Mandatory)][string]$Dll,
    [Parameter(Mandatory)][string]$Output,
    [string]$DotNet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
$worker = (Resolve-Path -LiteralPath $Dll).Path
$hostPath = (Get-Command $DotNet -CommandType Application | Select-Object -First 1).Source
$path = (New-Item -Path $Output -ItemType Directory).FullName
$caps = [ordered]@{ Default = 0; Cap64MiB = 64MB; Cap24MiB = 24MB }
foreach ($name in $caps.Keys) {
    $limit = $caps[$name]
    $start = [Diagnostics.ProcessStartInfo]::new($hostPath)
    $start.UseShellExecute = $false
    $start.RedirectStandardOutput = $true
    foreach ($key in @($start.Environment.Keys)) {
        if ($key -match '^(COMPlus_|DOTNET_(GC|ROLL_FORWARD))') {
            [void]$start.Environment.Remove($key)
        }
    }
    $start.Environment['DOTNET_gcServer'] = '0'
    $start.Environment['DOTNET_gcConcurrent'] = '1'
    if ($limit -ne 0) {
        $start.Environment['DOTNET_GCHeapHardLimit'] = '0x{0:X}' -f $limit
    }
    foreach ($arg in @('exec','--fx-version','11.0.0',$worker,'--ceiling')) {
        $start.ArgumentList.Add($arg)
    }
    $child = [Diagnostics.Process]::Start($start)
    try {
        $stdout = $child.StandardOutput.ReadToEnd()
        $child.WaitForExit()
        $stdout | Set-Content -LiteralPath (Join-Path $path "$name.txt") -Encoding utf8
        $expected = "Effective GC settings: cap=$limit; server=False; concurrent=True"
        if ($child.ExitCode -ne 0 -or $stdout -notmatch '(?m)^Completed: ') { throw "$name did not produce a complete sample." }
        if ($expected -cnotin ($stdout -split '\r?\n')) {
            throw "Unexpected effective GC configuration for $name."
        }
        "[$name]"
        $stdout.TrimEnd()
    }
    finally {
        $child.Dispose()
    }
}
