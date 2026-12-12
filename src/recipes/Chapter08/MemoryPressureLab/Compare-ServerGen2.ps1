param(
    [Parameter(Mandatory)][string]$Dll,
    [Parameter(Mandatory)][string]$Output,
    [string]$DotNet = 'dotnet',
    [string]$TraceTool = 'dotnet-trace',
    [ValidateRange(1, 20)][int]$Repeats = 7
)

$ErrorActionPreference = 'Stop'
$Dll = (Resolve-Path -LiteralPath $Dll).ProviderPath
$hostPath = (Get-Command $DotNet -CommandType Application | Select-Object -First 1).Source
$tracePath = (Get-Command $TraceTool -CommandType Application | Select-Object -First 1).Source
$oldRollForward = $env:DOTNET_ROLL_FORWARD
try {
    $env:DOTNET_ROLL_FORWARD = 'LatestMajor'
    $toolVersion = & $tracePath --version
    if ($LASTEXITCODE -ne 0 -or $toolVersion -notmatch '^10\.0\.750501(\+|$)') {
        throw 'This experiment uses dotnet-trace 10.0.750501.'
    }
}
finally {
    $env:DOTNET_ROLL_FORWARD = $oldRollForward
}
$outputPath = (New-Item -Path $Output -ItemType Directory).FullName
$providers = 'Microsoft-Windows-DotNETRuntime:0x1:5,Chapter08-Memory:0xFFFFFFFFFFFFFFFF:4'
$numberFormat = [Globalization.CultureInfo]::InvariantCulture
$valuesPattern = '(?m)^Result: wall=([\d.]+); gc=([\d.]+); overlap=([\d.]+); pause=([\d.]+); windows=(\d+)\s*$'

$samples = foreach ($round in 1..$Repeats) {
    $modes = if ($round % 2 -eq 1) { 'off', 'on' } else { 'on', 'off' }
    foreach ($mode in $modes) {
        $enabled = $mode -eq 'on'
        $stem = 'server-gen2-{0}-{1:D2}' -f $mode, $round
        $file = Join-Path $outputPath "$stem.nettrace"
        $start = [Diagnostics.ProcessStartInfo]::new($tracePath)
        $start.UseShellExecute = $false
        $start.RedirectStandardOutput = $true
        $start.RedirectStandardError = $true
        foreach ($name in @($start.Environment.Keys)) {
            if ($name -match '^(COMPlus_|DOTNET_(GC|PROCESSOR_COUNT$|ROLL_FORWARD|Tiered|TC_|ReadyToRun$|EnableEventPipe$))') {
                [void]$start.Environment.Remove($name)
            }
        }
        $start.Environment['DOTNET_gcServer'] = '1'
        $start.Environment['DOTNET_gcConcurrent'] = [string][int]$enabled
        $start.Environment['DOTNET_PROCESSOR_COUNT'] = '4'
        $start.Environment['DOTNET_GCDynamicAdaptationMode'] = '0'
        $start.Environment['DOTNET_GCHeapCount'] = '4'
        foreach ($argument in @('collect', '--providers', $providers, '--output', $file, '--show-child-io',
                '--', $hostPath, 'exec', '--fx-version', '11.0.0', $Dll, '--server-gen2', $mode)) {
            $start.ArgumentList.Add($argument)
        }
        $collector = [Diagnostics.Process]::Start($start)
        try {
            $captureOutput = $collector.StandardOutput.ReadToEndAsync()
            $captureErrors = $collector.StandardError.ReadToEndAsync()
            $collector.WaitForExit()
            $stdout = $captureOutput.GetAwaiter().GetResult()
            $stderr = $captureErrors.GetAwaiter().GetResult()
            $stdout | Set-Content -LiteralPath (Join-Path $outputPath "$stem.worker.json") -Encoding utf8
            if ($stderr) { $stderr | Set-Content -LiteralPath (Join-Path $outputPath "$stem.stderr.txt") -Encoding utf8 }
            if ($collector.ExitCode -ne 0) { throw "Trace capture failed for $stem. $stderr" }
        }
        finally {
            $collector.Dispose()
        }

        $worker = ConvertFrom-Json -InputObject $stdout
        if ($worker.Runtime -ne '.NET 11.0.0' -or !$worker.RuntimeBuild -or !$worker.Server -or
            $worker.Processors -ne 4 -or $worker.Latency -ne 'Interactive' -or
            $worker.Configuration.ConcurrentGC -ne $enabled -or $worker.Configuration.HeapCount -ne 4 -or
            $worker.Configuration.GCDynamicAdaptationMode -ne 0 -or $worker.Gen2Collections -ne 1 -or
            $worker.Nodes -ne 1048576 -or $worker.Visits -ne 3145728 -or $worker.Checksum -ne 2473896443907L) {
            throw "Worker configuration or checksum differed for $stem."
        }
        $decoded = & $hostPath exec --fx-version 11.0.0 $Dll --read-server-gen2 $file $mode
        $decoded | Set-Content -LiteralPath (Join-Path $outputPath "$stem.events.txt") -Encoding utf8
        if ($LASTEXITCODE -ne 0 -or ($decoded -join "`n") -notmatch $valuesPattern) {
            throw "Trace verification failed for $stem."
        }

        [pscustomobject]@{
            Round = $round
            Background = $mode
            WallMs = [double]::Parse($Matches[1], $numberFormat)
            GcMs = [double]::Parse($Matches[2], $numberFormat)
            OverlapMs = [double]::Parse($Matches[3], $numberFormat)
            PauseMs = [double]::Parse($Matches[4], $numberFormat)
            PauseWindows = [int]$Matches[5]
            RuntimeBuild = $worker.RuntimeBuild
            Trace = "$stem.nettrace"
        }
    }
}
if (@($samples.RuntimeBuild | Select-Object -Unique).Count -ne 1) { throw 'Runtime builds differed.' }
$samples | Export-Csv -LiteralPath (Join-Path $outputPath 'samples.csv') -Encoding utf8
$samples | Format-Table -AutoSize
