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
$toolVersion = & $tracePath --version
if ($LASTEXITCODE -ne 0 -or $toolVersion -notmatch '^10\.0\.750501(\+|$)') {
    throw 'This experiment uses dotnet-trace 10.0.750501.'
}
$outputPath = (New-Item -Path $Output -ItemType Directory).FullName
$providers = 'Microsoft-Windows-DotNETRuntime:0x400001:5,Chapter08-Memory:0xFFFFFFFFFFFFFFFF:4'
$numberFormat = [Globalization.CultureInfo]::InvariantCulture
$pattern = '(?m)^Result: gc=([\d.]+); pause=([\d.]+); moved=(\d+)\s*$'

$samples = foreach ($round in 1..$Repeats) {
    $cases = if ($round % 2 -eq 1) { 'default', 'compact-once' } else { 'compact-once', 'default' }
    foreach ($case in $cases) {
        $stem = 'loh-{0}-{1:D2}' -f $case, $round
        $traceFile = Join-Path $outputPath "$stem.nettrace"
        $workerFile = Join-Path $outputPath "$stem.worker.json"
        $start = [Diagnostics.ProcessStartInfo]::new($tracePath)
        $start.UseShellExecute = $false
        $start.RedirectStandardOutput = $true
        $start.RedirectStandardError = $true
        foreach ($name in @($start.Environment.Keys)) {
            if ($name -match '^(COMPlus_|DOTNET_(GC|PROCESSOR_COUNT$|ROLL_FORWARD|Tiered|TC_|ReadyToRun$|EnableEventPipe$))') {
                [void]$start.Environment.Remove($name)
            }
        }
        $start.Environment['DOTNET_gcServer'] = '0'
        $start.Environment['DOTNET_gcConcurrent'] = '0'
        $start.Environment['DOTNET_PROCESSOR_COUNT'] = '4'
        $start.Environment['DOTNET_GCDynamicAdaptationMode'] = '0'
        foreach ($value in @('collect', '--providers', $providers, '--buffering-mode', 'Block',
                '--rundown:false', '--output', $traceFile, '--show-child-io',
                '--', $hostPath, 'exec', '--fx-version', '11.0.0', $Dll, '--loh', $case)) {
            $start.ArgumentList.Add($value)
        }
        $collector = [Diagnostics.Process]::Start($start)
        try {
            $stdout = $collector.StandardOutput.ReadToEndAsync()
            $stderr = $collector.StandardError.ReadToEndAsync()
            $collector.WaitForExit()
            $stdout.GetAwaiter().GetResult() | Set-Content -LiteralPath $workerFile -Encoding utf8
            $errors = $stderr.GetAwaiter().GetResult()
            if ($collector.ExitCode -ne 0) { throw "Collection failed for $stem. $errors" }
        }
        finally {
            $collector.Dispose()
        }

        $worker = Get-Content -LiteralPath $workerFile -Raw | ConvertFrom-Json
        $expected = if ($case -eq 'default') { 'Default' } else { 'CompactOnce' }
        if ($worker.Policy -ne $expected -or $worker.PolicyAfter -ne 'Default' -or
            $worker.Runtime -ne '.NET 11.0.0' -or $worker.RuntimeBuild -ne '11.0.26.53018' -or
            $worker.Architecture -ne 'X64' -or $worker.Processors -ne 4 -or
            $worker.Server -or $worker.Latency -ne 'Batch' -or $worker.Configuration.ConcurrentGC -or
            $worker.Configuration.GCDynamicAdaptationMode -ne 0 -or
            $worker.Configuration.LOHThreshold -ne 85000 -or $worker.Configuration.HeapCount -ne 1 -or
            $worker.BufferCount -ne 384 -or $worker.BufferBytes -ne 262144 -or $worker.Survivors -ne 192 -or
            $worker.Checksum -ne 5305532416L) {
            throw "The runtime configuration or survivor contract differed for $stem."
        }
        $decoded = & $hostPath exec --fx-version 11.0.0 $Dll --read-loh $traceFile $workerFile
        $decoded | Set-Content -LiteralPath (Join-Path $outputPath "$stem.events.txt") -Encoding utf8
        if ($LASTEXITCODE -ne 0 -or ($decoded -join "`n") -notmatch $pattern) {
            throw "Trace verification failed for $stem."
        }
        [pscustomobject]@{
            Round = $round
            Policy = $expected
            CollectMs = $worker.CollectMs
            GcMs = [double]::Parse($Matches[1], $numberFormat)
            PauseMs = [double]::Parse($Matches[2], $numberFormat)
            LohBeforeBytes = $worker.LohBeforeBytes
            LohAfterBytes = $worker.LohAfterBytes
            LohFragmentedBeforeBytes = $worker.LohFragmentedBeforeBytes
            LohFragmentedAfterBytes = $worker.LohFragmentedAfterBytes
            Moved = [int]$Matches[3]
            Checksum = $worker.Checksum
            RuntimeBuild = $worker.RuntimeBuild
            Trace = "$stem.nettrace"
        }
    }
}
foreach ($pair in ($samples | Group-Object Round)) {
    if ($pair.Count -ne 2 -or
        $pair.Group[0].LohBeforeBytes -ne $pair.Group[1].LohBeforeBytes -or
        $pair.Group[0].LohFragmentedBeforeBytes -ne $pair.Group[1].LohFragmentedBeforeBytes) {
        throw "The initial LOH size or fragmentation differed in round $($pair.Name)."
    }
}
$samples | Export-Csv -LiteralPath (Join-Path $outputPath 'samples.csv') -Encoding utf8
$samples | Format-Table -AutoSize
