[CmdletBinding()]
param(
    [string]$DatasetGiB = '1,5,10,25,50',
    [ValidateSet('Pilot', 'Qualification')]
    [string]$StudyProfile = 'Pilot',
    [string]$Duration = '00:00:10',
    [ValidateRange(1, 100)]
    [int]$Repetitions = 1,
    [int]$Seed = 424242,
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [string]$Output,
    [ValidateRange(0, 100)]
    [int]$PhysicalHeadroomPercent = 25,
    [ValidateRange(0, 1024)]
    [int]$MinimumPhysicalHeadroomGiB = 4,
    [ValidateRange(0, 100)]
    [int]$CommitHeadroomPercent = 10,
    [ValidateRange(0, 1024)]
    [int]$MinimumCommitHeadroomGiB = 2,
    [switch]$PlanOnly,
    [switch]$RequireAllDatasets,
    [switch]$NoBuild
)

. (Join-Path $PSScriptRoot 'common.ps1')

$startedUtc = [DateTimeOffset]::UtcNow
$outputPath = $null
$datasetOutcomes = [System.Collections.Generic.List[object]]::new()
$datasets = @()

function Write-CapacityManifest {
    param(
        [Parameter(Mandatory)][ValidateSet('PASS', 'FAIL')][string]$Status,
        [string]$FailureStage,
        [string]$FailureMessage
    )

    if ($null -eq $script:outputPath -or -not (Test-Path -LiteralPath $script:outputPath)) {
        return
    }

    $outcomes = @($script:datasetOutcomes)
    $executed = @($outcomes | Where-Object { $_.status -eq 'EXECUTED_PASS' })
    $capacitySkipped = @($outcomes | Where-Object { $_.status -eq 'NOT_RUN_INSUFFICIENT_CAPACITY' })
    $planOnlySkipped = @($outcomes | Where-Object { $_.status -eq 'NOT_RUN_PLAN_ONLY' })
    $matrixComplete = $outcomes.Count -eq $script:datasets.Count -and
        $capacitySkipped.Count -eq 0 -and
        $planOnlySkipped.Count -eq 0 -and
        $Status -eq 'PASS'
    $evidenceClass = if ($script:PlanOnly) {
        'E0-planned-only'
    } elseif ($script:StudyProfile -eq 'Qualification' -and $matrixComplete) {
        'E4-candidate-target-host-qualification'
    } elseif ($script:Repetitions -ge 5) {
        'E3-controlled-local-capacity'
    } else {
        'E1-local-capacity-pilot'
    }

    $manifest = [ordered]@{
        schemaVersion = 3
        experimentRevision = 7
        startedUtc = $script:startedUtc.ToString('O')
        completedUtc = [DateTimeOffset]::UtcNow.ToString('O')
        status = $Status
        executionStatus = if ($Status -eq 'FAIL') {
            'FAILED'
        } elseif ($script:PlanOnly) {
            'PLAN_ONLY'
        } elseif ($matrixComplete) {
            'COMPLETE'
        } elseif ($executed.Count -gt 0) {
            'PARTIAL_WITH_DECLARED_CAPACITY_SKIPS'
        } else {
            'NO_DATASETS_ADMITTED'
        }
        failedStage = if ($Status -eq 'FAIL') { $FailureStage } else { $null }
        failureMessage = if ($Status -eq 'FAIL') { $FailureMessage } else { $null }
        evidenceClass = $evidenceClass
        performanceRankingAllowed = $script:StudyProfile -eq 'Qualification' -and
            $matrixComplete -and $script:Repetitions -ge 5
        matrixComplete = $matrixComplete
        comparison = 'one binary TTL cache contract; managed-gc versus off-heap payload ownership'
        payloadProfile = 'capacity-fixed-1k'
        fixedPayloadBytes = 1024
        estimatedControlBytesPerRecord = 384
        requestedDatasetsGiB = $script:datasets
        executedDatasetsGiB = @($executed | ForEach-Object { $_.datasetGiB })
        notRunInsufficientCapacityGiB = @($capacitySkipped | ForEach-Object { $_.datasetGiB })
        planOnlyDatasetsGiB = @($planOnlySkipped | ForEach-Object { $_.datasetGiB })
        studyProfile = $script:StudyProfile
        duration = $script:Duration
        repetitions = $script:Repetitions
        seed = $script:Seed
        admissionPolicy = [ordered]@{
            physicalHeadroomPercent = $script:PhysicalHeadroomPercent
            minimumPhysicalHeadroomGiB = $script:MinimumPhysicalHeadroomGiB
            commitHeadroomPercent = $script:CommitHeadroomPercent
            minimumCommitHeadroomGiB = $script:MinimumCommitHeadroomGiB
            noSilentDownscaling = $true
            noPagingAsSuccess = $true
            evaluatedBeforeEachDataset = $true
        }
        datasets = $outcomes
        output = $script:Output.Replace('\', '/')
    }
    $manifest | ConvertTo-Json -Depth 12 |
        Set-Content -LiteralPath (Join-Path $script:outputPath 'wrapper-run-manifest.json') -Encoding utf8
}

try {
    Enter-RepositoryRoot
    Initialize-ArtifactDirectories
    $project = 'load/ManagedVsOffHeap.CoreLoadHarness/ManagedVsOffHeap.CoreLoadHarness.csproj'
    Assert-Path $project 'Core load harness project'
    $durationSeconds = ConvertTo-DurationSeconds -Duration $Duration
    if ($StudyProfile -eq 'Qualification') {
        if ($durationSeconds -lt 7200) {
            throw 'Qualification duration must be at least 02:00:00.'
        }
        if ($Repetitions -lt 5) {
            throw 'Qualification requires at least five paired repetitions.'
        }
    }

    $datasets = @($DatasetGiB.Split(',', [StringSplitOptions]::RemoveEmptyEntries) | ForEach-Object {
        $parsed = 0
        if (-not [int]::TryParse($_.Trim(), [ref]$parsed) -or $parsed -le 0 -or $parsed -gt 2047) {
            throw "Invalid dataset size: $_"
        }
        $parsed
    })
    if ($datasets.Count -eq 0) { throw 'At least one capacity dataset is required.' }
    if (@($datasets | Sort-Object -Unique).Count -ne $datasets.Count) {
        throw 'Capacity dataset sizes must be unique.'
    }

    if ([string]::IsNullOrWhiteSpace($Output)) {
        $Output = 'artifacts/load/capacity/' + [DateTimeOffset]::UtcNow.ToString('yyyyMMddTHHmmssZ') + "-$PID"
    }
    $outputPath = New-ArtifactRunDirectory -Path $Output
    Write-EnvironmentMetadata -OutputDirectory $outputPath

    if (-not $NoBuild) {
        Set-Stage 'Build capacity harness'
        Invoke-ProjectRestore -Target $project
        Invoke-Checked dotnet build $project -c $Configuration --no-restore -warnaserror
    }

    foreach ($dataset in $datasets) {
        $datasetOutput = Join-Path $outputPath ("{0}GiB" -f $dataset)
        New-Item -ItemType Directory -Path $datasetOutput -Force | Out-Null
        $datasetOutputRelative = "$($Output.Replace('\', '/'))/$($dataset)GiB"
        $datasetMiB = [int]($dataset * 1024)
        $datasetSeed = [int]($Seed + $dataset)

        Set-Stage "Plan and admit $dataset GiB capacity case"
        $planArguments = @(
            'run', '-c', $Configuration, '--project', $project, '--no-build', '--',
            '--profile', 'ci-smoke', '--payload-profile', 'capacity-fixed-1k',
            '--dataset-mib', $datasetMiB, '--seed', $datasetSeed,
            '--plan-only', 'true', '--output', $datasetOutput
        )
        Invoke-Checked dotnet @planArguments
        $planPath = Join-Path $datasetOutput 'load-plan.json'
        Assert-Path $planPath "$dataset GiB load plan"
        $plan = Get-Content -LiteralPath $planPath -Raw | ConvertFrom-Json
        if ($plan.PayloadProfile -ne 'capacity-fixed-1k' -or
            [long]$plan.LogicalDatasetBytes -ne $dataset * 1GB -or
            [int]$plan.PayloadSizesBytes[0] -ne 1024 -or
            @($plan.PayloadSizesBytes).Count -ne 1 -or
            [long]$plan.PreloadRecordCount -ne $dataset * 1MB) {
            throw "$dataset GiB load plan does not match the frozen fixed-1-KiB capacity profile."
        }

        $admission = Get-CapacityAdmission `
            -LoadPlan $plan `
            -PhysicalHeadroomPercent $PhysicalHeadroomPercent `
            -MinimumPhysicalHeadroomGiB $MinimumPhysicalHeadroomGiB `
            -CommitHeadroomPercent $CommitHeadroomPercent `
            -MinimumCommitHeadroomGiB $MinimumCommitHeadroomGiB
        $admission | ConvertTo-Json -Depth 6 |
            Set-Content -LiteralPath (Join-Path $datasetOutput 'admission.json') -Encoding utf8

        if ($admission.decision -ne 'ADMITTED') {
            $datasetOutcomes.Add([pscustomobject][ordered]@{
                datasetGiB = $dataset
                logicalDatasetBytes = [long]$plan.LogicalDatasetBytes
                preloadRecordCount = [long]$plan.PreloadRecordCount
                payloadBytes = 1024
                expectedReservedBytes = [long]$plan.ExpectedReservedBytes
                estimatedControlBytes = [long]$plan.EstimatedControlBytes
                status = 'NOT_RUN_INSUFFICIENT_CAPACITY'
                reasonCodes = @($admission.reasonCodes)
                plan = "$datasetOutputRelative/load-plan.json"
                admission = "$datasetOutputRelative/admission.json"
                result = $null
            })
            continue
        }

        if ($PlanOnly) {
            $datasetOutcomes.Add([pscustomobject][ordered]@{
                datasetGiB = $dataset
                logicalDatasetBytes = [long]$plan.LogicalDatasetBytes
                preloadRecordCount = [long]$plan.PreloadRecordCount
                payloadBytes = 1024
                expectedReservedBytes = [long]$plan.ExpectedReservedBytes
                estimatedControlBytes = [long]$plan.EstimatedControlBytes
                status = 'NOT_RUN_PLAN_ONLY'
                reasonCodes = @()
                plan = "$datasetOutputRelative/load-plan.json"
                admission = "$datasetOutputRelative/admission.json"
                result = $null
            })
            continue
        }

        Set-Stage "Execute $dataset GiB capacity case: $Repetitions randomized pair(s)"
        $harnessProfile = if ($StudyProfile -eq 'Qualification') { 'soak' } else { 'standard' }
        $arguments = @(
            'run', '-c', $Configuration, '--project', $project, '--no-build', '--',
            '--profile', $harnessProfile, '--modes', 'managed-gc,off-heap',
            '--repetitions', $Repetitions, '--dataset-mib', $datasetMiB,
            '--duration', $Duration, '--seed', $datasetSeed,
            '--payload-profile', 'capacity-fixed-1k', '--output', $datasetOutput
        )
        Invoke-Checked dotnet @arguments

        $summaryPath = Join-Path $datasetOutput 'core-load-summary.json'
        Assert-Path $summaryPath "$dataset GiB core-load summary"
        $results = @(Get-Content -LiteralPath $summaryPath -Raw | ConvertFrom-Json)
        $expectedResultCount = 2 * $Repetitions
        if ($results.Count -ne $expectedResultCount) {
            throw "Expected $expectedResultCount child results for $dataset GiB, found $($results.Count)."
        }
        foreach ($repetition in 0..($Repetitions - 1)) {
            $pair = @($results | Where-Object { [int]$_.Repetition -eq $repetition })
            if ($pair.Count -ne 2 -or @($pair.Mode | Sort-Object -Unique).Count -ne 2) {
                throw "$dataset GiB repetition $repetition is not one complete ownership pair."
            }
            if (@($pair | Where-Object {
                $_.Mode -notin @('managed-gc', 'off-heap') -or
                [long]$_.Errors -ne 0 -or
                $_.PayloadProfile -ne 'capacity-fixed-1k' -or
                [long]$_.DatasetBytes -ne [long]$plan.LogicalDatasetBytes -or
                [long]$_.PreloadItemCount -ne [long]$plan.PreloadRecordCount -or
                [long]$_.CacheByteBudget -ne [long]$plan.CacheByteBudget -or
                [long]$_.ExpectedReservedBytes -ne [long]$plan.ExpectedReservedBytes -or
                [long]$_.PreloadMetrics.ItemCount -ne [long]$plan.PreloadRecordCount -or
                [long]$_.PreloadMetrics.Storage.LogicalBytes -ne [long]$plan.LogicalDatasetBytes -or
                [long]$_.PreloadMetrics.Storage.LiveBytes -ne [long]$plan.ExpectedLiveBytes -or
                [long]$_.PreloadMetrics.Storage.ReservedBytes -ne [long]$plan.ExpectedReservedBytes -or
                [long]$_.Operations -le 0
            }).Count -ne 0) {
                throw "$dataset GiB repetition $repetition contains an error or violates its load plan."
            }
        }

        [ordered]@{
            schemaVersion = 1
            status = 'PASS'
            datasetGiB = $dataset
            validatedPairs = $Repetitions
            validatedChildResults = $results.Count
            zeroErrorResults = @($results | Where-Object { [long]$_.Errors -eq 0 }).Count
            logicalDatasetBytes = [long]$plan.LogicalDatasetBytes
            preloadRecordCount = [long]$plan.PreloadRecordCount
            payloadBytes = 1024
            loadPlan = "$datasetOutputRelative/load-plan.json"
            admission = "$datasetOutputRelative/admission.json"
            rawSummary = "$datasetOutputRelative/core-load-summary.json"
        } | ConvertTo-Json -Depth 5 |
            Set-Content -LiteralPath (Join-Path $datasetOutput 'validated-capacity-result.json') -Encoding utf8

        $datasetOutcomes.Add([pscustomobject][ordered]@{
            datasetGiB = $dataset
            logicalDatasetBytes = [long]$plan.LogicalDatasetBytes
            preloadRecordCount = [long]$plan.PreloadRecordCount
            payloadBytes = 1024
            expectedReservedBytes = [long]$plan.ExpectedReservedBytes
            estimatedControlBytes = [long]$plan.EstimatedControlBytes
            status = 'EXECUTED_PASS'
            reasonCodes = @()
            plan = "$datasetOutputRelative/load-plan.json"
            admission = "$datasetOutputRelative/admission.json"
            result = "$datasetOutputRelative/validated-capacity-result.json"
        })
    }

    Write-CapacityManifest -Status PASS
    $notAdmittedCount = @($datasetOutcomes | Where-Object { $_.status -eq 'NOT_RUN_INSUFFICIENT_CAPACITY' }).Count
    if ($RequireAllDatasets -and $notAdmittedCount -ne 0) {
        throw "$notAdmittedCount requested dataset(s) did not pass capacity admission."
    }

    $executedCount = @($datasetOutcomes | Where-Object { $_.status -eq 'EXECUTED_PASS' }).Count
    Write-Host "`nCAPACITY STUDY: PASS ($executedCount executed; $notAdmittedCount not run for insufficient capacity)"
    exit 0
}
catch {
    try { Write-CapacityManifest -Status FAIL -FailureStage $script:CurrentStage -FailureMessage $_.Exception.Message }
    catch { Write-Warning "Unable to write capacity failure manifest: $($_.Exception.Message)" }
    Write-Error "CAPACITY STUDY: FAIL at stage '$script:CurrentStage'. $($_.Exception.Message)"
    exit 1
}
