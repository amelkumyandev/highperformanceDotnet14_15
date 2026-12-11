param([Parameter(Mandatory)][string]$Evidence)

$ErrorActionPreference = 'Stop'
$plan = Import-PowerShellDataFile (Join-Path $PSScriptRoot 'Chapter21Cases.psd1')
if ((Get-Content -LiteralPath (Join-Path $Evidence 'revision.txt') -Raw).Trim() -ne $plan.Revision) {
    throw 'The evidence must come from the worked Chapter 21 revision.'
}
$evidenceRoot = (Get-Item -LiteralPath $Evidence).FullName
$verified = foreach ($suite in 'Feed', 'Codec', 'Transport', 'Search') {
    $folder = Join-Path $evidenceRoot $suite
    $console = Join-Path $folder 'console.log'
    $csv = Join-Path $folder "results/${suite}Benchmarks-report.csv"
    $html = Join-Path $folder "results/${suite}Benchmarks-report.html"
    $log = Get-Content -LiteralPath $console -Raw
    $rows = @(Import-Csv -LiteralPath $csv)
    $expected = $plan.Cases[$suite]
    $job = if ($suite -eq 'Feed') {
        'InvocationCount=1, IterationCount=12, LaunchCount=3, UnrollFactor=1, WarmupCount=4'
    } else {
        'IterationCount=12, IterationTime=100ms, LaunchCount=3, WarmupCount=4'
    }

    $exports = [regex]::Match($log, '(?m)^// \* Export \*\r?\n((?:[ \t]+[^\r\n]+\r?\n)+)')
    $exportedPaths = $exports.Groups[1].Value -split '\r?\n' | ForEach-Object { $_.Trim() }
    if ($csv -notin $exportedPaths -or $html -notin $exportedPaths) {
        throw "$suite reports were not exported to the expected run directory."
    }

    $sections = @([regex]::Split($log, '(?m)^// Benchmark: ') | Select-Object -Skip 1)
    if ($sections.Count -ne $expected.Count -or $rows.Count -ne $expected.Count) {
        throw "Unexpected case count for $suite."
    }
    $summary = @([regex]::Matches($log, '(?m)^\|[^\r\n]+\|[ \t]*\r?$') | ForEach-Object { $_.Value })
    if ($summary.Count -lt 2) { throw "Missing console summary for $suite." }
    $columns = $summary[0].Trim().Trim('|').Split('|').Trim()
    $summaryRows = @($summary | Select-Object -Skip 2 | ForEach-Object {
        $values = $_.Trim().Trim('|').Split('|').Trim()
        $entry = @{}
        for ($i = 0; $i -lt $columns.Count; $i++) { $entry[$columns[$i]] = $values[$i] }
        if ($entry.Method) { $entry }
    })
    if ($summaryRows.Count -ne $expected.Count) { throw "Unexpected console row count for $suite." }
    $seen = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    $caseProof = foreach ($section in $sections) {
        $header = ($section -split '\r?\n', 2)[0]
        $label = [regex]::Match($header, "^${suite}Benchmarks[.](\w+): (\S+?)\((.*)\)( \[Length=\d+\])?$")
        $method = $label.Groups[1].Value
        $jobId = $label.Groups[2].Value
        $parameter = $label.Groups[4].Value
        $case = $method + $parameter
        if ($case -cnotin $expected -or -not $seen.Add($case) -or $label.Groups[3].Value -cne $job) {
            throw "Unexpected or duplicate $suite case: $header"
        }

        $benchmarkName = "${suite}Benchmarks.$method"
        if ($parameter) { $benchmarkName = '"{0}(Length: {1})"' -f $benchmarkName, ($parameter -replace '\D','') }
        $launches = [regex]::Matches($section, '(?ms)^// Execute: ([^\r\n]+)\r?$.*?(?=^// Execute: |^// \* Export \*|\z)')
        if ($launches.Count -ne 3) { throw "Expected three launches for $case." }
        foreach ($launch in $launches) {
            $command = $launch.Groups[1].Value
            if (-not $command.Contains("--benchmarkName $benchmarkName --job `"$job`" ") -or
                [regex]::Matches($launch.Value, '(?m)^// Runtime=').Count -ne 1 -or
                $launch.Value -notmatch ('(?m)^// Runtime=' + [regex]::Escape($plan.Runtime) + ', X64 RyuJIT\b') -or
                $launch.Value -notmatch '(?m)^// GC=Concurrent Workstation\r?$' -or
                [regex]::Matches($launch.Value, '(?m)^// Benchmark Process \d+ has exited with code 0\.\r?$').Count -ne 1 -or
                [regex]::Matches($launch.Value, '(?m)^WorkloadWarmup\s+\d+:').Count -ne 4 -or
                [regex]::Matches($launch.Value, '(?m)^WorkloadActual\s+\d+:').Count -ne 12) {
                throw "Launch settings, iteration count, or process result differs for $case."
            }
        }

        $matchingRows = @($rows | Where-Object {
            $_.Method -ceq $method -and (!$parameter -or " [Length=$($_.Length)]" -ceq $parameter)
        })
        if ($matchingRows.Count -ne 1) { throw "Missing or duplicate CSV row for $case." }
        $row = $matchingRows[0]
        if ($row.Job -cne $jobId -or $row.LaunchCount -ne 3 -or $row.WarmupCount -ne 4 -or
            $row.IterationCount -ne 12 -or $row.Runtime -ne '.NET 11.0' -or
            $row.Mean -notmatch '^\d[\d,.]*\s+\S+s$' -or
            ($suite -eq 'Feed' -and ($row.InvocationCount -ne 1 -or $row.UnrollFactor -ne 1)) -or
            ($suite -ne 'Feed' -and ($row.IterationTime -ne '100ms' -or $row.InvocationCount -ne 'Default'))) {
            throw "CSV job differs for $case."
        }
        $reported = @($summaryRows | Where-Object {
            $_.Method -ceq $method -and (!$parameter -or " [Length=$($_.Length -replace ',','')]" -ceq $parameter)
        })
        if ($reported.Count -ne 1) { throw "Missing or duplicate console row for $case." }
        foreach ($column in 'Mean', 'Error', 'StdDev', 'Allocated') {
            $display = $reported[0][$column] -replace '(?<=\s)[uµ]s$','μs'
            if ($column -eq 'Allocated' -and $display -eq '-') { $display = '0 B' }
            if ($display -cne ($row.$column -replace 'µ','μ')) {
                throw "The console and CSV disagree on $column for $case."
            }
        }
        [ordered]@{ Case = $case; Job = $jobId; Settings = $job; SuccessfulLaunches = $launches.Count; Mean = $row.Mean; Allocated = $row.Allocated }
    }

    [ordered]@{
        Suite = $suite
        Cases = @($caseProof)
        Files = @(Get-FileHash -LiteralPath $console, $csv, $html -Algorithm SHA256 |
            Select-Object Path, Hash)
    }
    Write-Host "$suite verified: $($expected.Count) cases and $($expected.Count * 3) successful .NET 11 launches."
}
[ordered]@{ Revision = $plan.Revision; Runtime = $plan.Runtime; Suites = @($verified) } |
    ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $evidenceRoot 'chapter21-verification.json') -Encoding utf8
