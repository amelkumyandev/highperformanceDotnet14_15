param(
    [string]$Path = (Join-Path $PSScriptRoot '../evidence/artifacts/14/isolated-pacer/arrivals.csv'),
    [ValidateRange(1, 60000)][int]$DeadlineMs = 200
)
$ErrorActionPreference = 'Stop'
$culture = [Globalization.CultureInfo]::InvariantCulture
$rows = Import-Csv -LiteralPath $Path | Where-Object RateBatchesPerSec -eq '40'
foreach ($policy in 'Fused8','Staged8Io4Cpu','Staged8Io8Cpu') {
    $caseRows = @($rows | Where-Object Case -eq $policy)
    if ($caseRows.Count -ne 480) { throw "Expected 480 arrivals for $policy." }
    foreach ($round in '1','2','3','All') {
        $window = @($caseRows | Where-Object { $round -eq 'All' -or $_.Round -eq $round })
        $seen = [Collections.Generic.HashSet[string]]::new()
        $items = [Collections.Generic.List[double]]::new()
        $done = $rejected = $failed = $onTime = 0
        foreach ($row in $window) {
            if ($row.Round -notin '1','2','3' -or $row.Arrival -notmatch '^[0-9]+$' -or
                [int]$row.Arrival -ge 160 -or !$seen.Add("$($row.Round)/$([int]$row.Arrival)")) {
                throw "Invalid or repeated arrival in $policy."
            }
            if ($row.Status -eq 'completed') {
                $times = $row.ItemCompletionMs.Split(' ')
                if ($times.Count -ne 96) { throw 'A completed batch needs 96 times.' }
                $done++
                $last = 0.0
                foreach ($value in $times) {
                    $ms = [double]::Parse($value, $culture)
                    if (![double]::IsFinite($ms) -or $ms -lt 0) { throw 'Invalid item time.' }
                    $items.Add($ms)
                    $last = [Math]::Max($last, $ms)
                }
                if ($last -le $DeadlineMs) { $onTime++ }
            } elseif ($row.Status -eq 'rejected') { $rejected++ }
            elseif ($row.Status -eq 'failed') { $failed++ }
            else { throw "Unknown arrival status $($row.Status)." }
        }
        $items.Sort()
        $rank = [int][Math]::Ceiling(0.95 * $items.Count)
        [pscustomobject]@{
            Case = $policy
            Round = $round
            Offered = $window.Count
            Done = $done
            Rejected = $rejected
            Failed = $failed
            P95ms = if ($rank) { $items[$rank - 1].ToString('F2', $culture) } else { 'n/a' }
            DeadlineMs = $DeadlineMs
            OnTime = $onTime
        }
    }
}
