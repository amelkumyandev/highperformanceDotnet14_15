param(
    [Parameter(Mandatory)][string]$Dll,
    [Parameter(Mandatory)][string]$Output,
    [ValidateRange(1, 20)][int]$Repeats = 5
)

$ErrorActionPreference = 'Stop'
$hostPath = (Get-Command dotnet -CommandType Application | Select-Object -First 1).Source
$Dll = (Resolve-Path -LiteralPath $Dll).ProviderPath
$cases = @(
    @{ Name = 'WorkstationBackground'; Server = 0; Concurrent = 1; Latency = 'Interactive'; Blocks = 8192 },
    @{ Name = 'WorkstationBlocking';   Server = 0; Concurrent = 0; Latency = 'Interactive'; Blocks = 8192 },
    @{ Name = 'ServerBackground';      Server = 1; Concurrent = 1; Latency = 'Interactive'; Blocks = 8192 },
    @{ Name = 'ServerBlocking';        Server = 1; Concurrent = 0; Latency = 'Interactive'; Blocks = 8192 },
    @{ Name = 'Batch';                 Server = 0; Concurrent = 1; Latency = 'Batch'; Blocks = 8192 },
    @{ Name = 'LowLatency';            Server = 0; Concurrent = 1; Latency = 'LowLatency'; Blocks = 8192 },
    @{ Name = 'SustainedLowLatency';   Server = 0; Concurrent = 1; Latency = 'SustainedLowLatency'; Blocks = 8192 },
    @{ Name = 'SmallInteractive';      Server = 0; Concurrent = 1; Latency = 'Interactive'; Blocks = 512 },
    @{ Name = 'SmallNoGCRegion';       Server = 0; Concurrent = 1; Latency = 'NoGCRegion'; Blocks = 512 }
)

$samples = foreach ($round in 0..($Repeats - 1)) {
    for ($i = 0; $i -lt $cases.Count; $i++) {
        $case = $cases[($round + $i) % $cases.Count]
        $start = [Diagnostics.ProcessStartInfo]::new($hostPath)
        $start.UseShellExecute = $false
        $start.RedirectStandardOutput = $true
        $start.WorkingDirectory = Split-Path -Parent $Dll
        foreach ($name in @($start.Environment.Keys)) {
            if ($name -match '^(COMPlus_|DOTNET_GC|DOTNET_PROCESSOR_COUNT$|DOTNET_ROLL_FORWARD)') {
                [void]$start.Environment.Remove($name)
            }
        }
        $start.Environment['DOTNET_PROCESSOR_COUNT'] = '4'
        $start.Environment['DOTNET_ROLL_FORWARD'] = 'Disable'
        $start.Environment['DOTNET_gcServer'] = [string]$case.Server
        $start.Environment['DOTNET_gcConcurrent'] = [string]$case.Concurrent
        $start.Environment['DOTNET_GCDynamicAdaptationMode'] = '0'
        foreach ($argument in @('exec', '--fx-version', '11.0.0', $Dll, '--mode-probe', $case.Latency, [string]$case.Blocks)) {
            $start.ArgumentList.Add($argument)
        }
        $worker = [Diagnostics.Process]::Start($start)
        try {
            $stdout = $worker.StandardOutput.ReadToEnd()
            $worker.WaitForExit()
            if ($worker.ExitCode -ne 0) { throw "GC probe $($case.Name) failed." }
            $sample = ConvertFrom-Json -InputObject $stdout
            if ($sample.Runtime -ne '.NET 11.0.0' -or $sample.Server -ne [bool]$case.Server -or
                $sample.Latency -ne $case.Latency -or $sample.Processors -ne 4 -or
                $sample.ConcurrentRequested -ne [string]$case.Concurrent -or
                $sample.Configuration.ConcurrentGC -ne [bool]$case.Concurrent -or
                $sample.Configuration.GCDynamicAdaptationMode -ne 0 -or
                $sample.Blocks -ne 4 * $case.Blocks -or !$sample.RuntimeBuild) {
                throw "GC probe $($case.Name) reported unexpected settings."
            }
            $sample | Add-Member -NotePropertyName Case -NotePropertyValue $case.Name -PassThru |
                Add-Member -NotePropertyName Round -NotePropertyValue ($round + 1) -PassThru
        }
        finally {
            $worker.Dispose()
        }
    }
}
if (@($samples.RuntimeBuild | Select-Object -Unique).Count -ne 1) { throw 'Runtime builds differed.' }
$samples | ConvertTo-Json -Depth 8 -AsArray | Set-Content -LiteralPath $Output -Encoding utf8
