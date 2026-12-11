param(
    [Parameter(Mandatory)][int]$SamplePid,
    [Parameter(Mandatory)][string]$Dll,
    [Parameter(Mandatory)][ValidateSet('json', 'protobuf')][string]$Mode,
    [Parameter(Mandatory)][long]$StartedUtcTicks
)

$ErrorActionPreference = 'Stop'
if (-not [IO.Path]::IsPathFullyQualified($Dll) -or -not (Test-Path -LiteralPath $Dll -PathType Leaf)) {
    throw 'Use the full path to the launched sample DLL.'
}
$process = Get-Process -Id $SamplePid
$worker = Get-CimInstance Win32_Process -Filter "ProcessId = $SamplePid"
$arg = [regex]::Escape($Dll)
$suffix = '\s+exec\s+--fx-version\s+11[.]0[.]0\s+(?:"{0}"|{0})\s+--hold\s+{1}\s*$' -f $arg, $Mode
if ($process.StartTime.ToUniversalTime().Ticks -ne $StartedUtcTicks -or
    $worker.Name -ne 'dotnet.exe' -or $worker.CommandLine -notmatch $suffix -or $process.HasExited) {
    throw 'PID, start time, DLL path, or hold mode differs from the launched worker.'
}

[pscustomobject]@{
    Pid = $SamplePid
    StartedUtc = [datetime]::new($StartedUtcTicks, [DateTimeKind]::Utc).ToString('o')
    Dll = $Dll
    Mode = $Mode
}
