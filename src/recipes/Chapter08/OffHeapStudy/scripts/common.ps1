Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

$script:RepositoryRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$script:CurrentStage = 'initialization'

function Enter-RepositoryRoot {
    Set-Location -LiteralPath $script:RepositoryRoot
}

function Set-Stage {
    param([Parameter(Mandatory)][string]$Name)

    $script:CurrentStage = $Name
    Write-Host "`n==> $Name"
}

function Invoke-Checked {
    param(
        [Parameter(Mandatory)][string]$Executable,
        [Parameter(ValueFromRemainingArguments)][string[]]$Arguments
    )

    & $Executable @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Command failed with exit code ${LASTEXITCODE}: $Executable $($Arguments -join ' ')"
    }
}

function Assert-Path {
    param(
        [Parameter(Mandatory)][string]$Path,
        [Parameter(Mandatory)][string]$Description
    )

    if (-not (Test-Path -LiteralPath $Path)) {
        throw "$Description was not found at '$Path'."
    }
}

function Initialize-ArtifactDirectories {
    $directories = @(
        'artifacts/build',
        'artifacts/test',
        'artifacts/coverage',
        'artifacts/coyote',
        'artifacts/benchmarks',
        'artifacts/load',
        'artifacts/traces',
        'artifacts/dumps',
        'artifacts/reports'
    )

    foreach ($directory in $directories) {
        New-Item -ItemType Directory -Path (Join-Path $script:RepositoryRoot $directory) -Force | Out-Null
    }
}

function Resolve-ArtifactPath {
    param([Parameter(Mandatory)][string]$Path)

    if ([System.IO.Path]::IsPathRooted($Path)) {
        throw "Artifact paths must be repository-relative: '$Path'."
    }

    $artifactRoot = [System.IO.Path]::GetFullPath((Join-Path $script:RepositoryRoot 'artifacts'))
    $fullPath = [System.IO.Path]::GetFullPath((Join-Path $script:RepositoryRoot $Path))
    if (-not $fullPath.StartsWith(
        $artifactRoot + [System.IO.Path]::DirectorySeparatorChar,
        [StringComparison]::OrdinalIgnoreCase)) {
        throw "Artifact path must resolve below artifacts/: '$Path'."
    }

    return $fullPath
}

function New-ArtifactRunDirectory {
    param([Parameter(Mandatory)][string]$Path)

    $fullPath = Resolve-ArtifactPath -Path $Path
    if (Test-Path -LiteralPath $fullPath) {
        throw "Raw evidence directory already exists and will not be overwritten: '$Path'."
    }

    New-Item -ItemType Directory -Path $fullPath | Out-Null
    return $fullPath
}

function Get-ProjectLockFiles {
    return @(Get-ChildItem -Path $script:RepositoryRoot -Filter 'packages.lock.json' -Recurse -File |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj|artifacts)[\\/]' })
}

function Assert-AllProjectsHaveLockFiles {
    $projects = @(Get-ChildItem -Path $script:RepositoryRoot -Filter '*.csproj' -Recurse -File |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj|artifacts)[\\/]' })
    if ($projects.Count -eq 0) {
        throw 'No project files were found.'
    }

    $missing = @($projects | Where-Object {
        -not (Test-Path -LiteralPath (Join-Path $_.DirectoryName 'packages.lock.json'))
    })
    if ($missing.Count -gt 0) {
        $paths = $missing.FullName -join [Environment]::NewLine
        throw "Package lock files are missing for these projects:$([Environment]::NewLine)$paths"
    }
}

function Invoke-ProjectRestore {
    param(
        [Parameter(Mandatory)][string]$Target,
        [switch]$RequireLockFiles
    )

    if ($RequireLockFiles) {
        Assert-AllProjectsHaveLockFiles
        Invoke-Checked dotnet restore $Target --locked-mode
        return
    }

    $targetDirectory = Split-Path -Parent (Join-Path $script:RepositoryRoot $Target)
    $hasLock = Test-Path -LiteralPath (Join-Path $targetDirectory 'packages.lock.json')
    if (-not $hasLock) {
        Invoke-Checked dotnet restore $Target --use-lock-file
    }
    Invoke-Checked dotnet restore $Target --locked-mode
}

function Get-RepositorySourceState {
    $commit = 'UNAVAILABLE'
    $dirty = 'UNAVAILABLE'
    $previousNativeErrorPreference = $PSNativeCommandUseErrorActionPreference
    try {
        $PSNativeCommandUseErrorActionPreference = $false
        $commitOutput = (& git rev-parse --verify HEAD 2>$null)
        if ($LASTEXITCODE -eq 0) {
            $commit = ($commitOutput | Select-Object -First 1).Trim()
        }

        $statusOutput = @(& git status --porcelain=v1 --untracked-files=all 2>$null)
        if ($LASTEXITCODE -eq 0) {
            $dirty = if ($statusOutput.Count -eq 0) { 'false' } else { 'true' }
        }
    }
    finally {
        $PSNativeCommandUseErrorActionPreference = $previousNativeErrorPreference
    }

    return [pscustomobject]@{
        Commit = $commit
        Dirty = $dirty
    }
}

function Write-SourceManifest {
    param([Parameter(Mandatory)][string]$OutputDirectory)

    $manifestPath = Join-Path $OutputDirectory 'source-manifest.sha256'
    $relativePaths = @(& rg --files --hidden -g '!artifacts/**' -g '!**/bin/**' -g '!**/obj/**' -g '!.git/**') |
        Sort-Object -CaseSensitive
    if ($LASTEXITCODE -ne 0 -or $relativePaths.Count -eq 0) {
        throw 'Unable to enumerate repository source files for the evidence manifest.'
    }

    $entries = foreach ($relativePath in $relativePaths) {
        $normalizedPath = $relativePath.Replace('\', '/')
        $hash = (Get-FileHash -LiteralPath (Join-Path $script:RepositoryRoot $relativePath) -Algorithm SHA256).Hash.ToLowerInvariant()
        "$hash  $normalizedPath"
    }
    $entries | Set-Content -LiteralPath $manifestPath -Encoding utf8
    return (Get-FileHash -LiteralPath $manifestPath -Algorithm SHA256).Hash.ToLowerInvariant()
}

function Write-EnvironmentMetadata {
    param([Parameter(Mandatory)][string]$OutputDirectory)

    New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
    $sourceState = Get-RepositorySourceState
    $sourceManifestHash = Write-SourceManifest -OutputDirectory $OutputDirectory
    $metadataPath = Join-Path $OutputDirectory 'environment.txt'
    $lines = [System.Collections.Generic.List[string]]::new()
    $lines.Add("utc=$([DateTimeOffset]::UtcNow.ToString('O'))")
    $lines.Add("machine=$([Environment]::MachineName)")
    $lines.Add("os=$([System.Runtime.InteropServices.RuntimeInformation]::OSDescription)")
    $lines.Add("architecture=$([System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture)")
    $lines.Add("processors=$([Environment]::ProcessorCount)")
    $lines.Add("commit=$($sourceState.Commit)")
    $lines.Add("source-dirty=$($sourceState.Dirty)")
    $lines.Add("source-manifest-sha256=$sourceManifestHash")
    $lines | Set-Content -LiteralPath $metadataPath -Encoding utf8
    & dotnet --info *> (Join-Path $OutputDirectory 'dotnet-info.txt')
    if ($LASTEXITCODE -ne 0) {
        throw 'dotnet --info failed while collecting environment metadata.'
    }
}

function Get-MemorySnapshot {
    if ($IsWindows) {
        $operatingSystem = Get-CimInstance -ClassName Win32_OperatingSystem
        $physicalTotalBytes = [int64]$operatingSystem.TotalVisibleMemorySize * 1KB
        $physicalAvailableBytes = [int64]$operatingSystem.FreePhysicalMemory * 1KB
        $commitLimitBytes = [int64]$operatingSystem.TotalVirtualMemorySize * 1KB
        $commitAvailableBytes = [int64]$operatingSystem.FreeVirtualMemory * 1KB
        return [pscustomobject]@{
            CapturedUtc = [DateTimeOffset]::UtcNow.ToString('O')
            PhysicalTotalBytes = $physicalTotalBytes
            PhysicalAvailableBytes = $physicalAvailableBytes
            CommitLimitBytes = $commitLimitBytes
            CommitAvailableBytes = $commitAvailableBytes
            TotalBytes = $physicalTotalBytes
            AvailableBytes = $physicalAvailableBytes
        }
    }

    $values = @{}
    foreach ($line in Get-Content -LiteralPath '/proc/meminfo') {
        if ($line -match '^(MemTotal|MemAvailable|CommitLimit|Committed_AS):\s+(\d+)\s+kB$') {
            $values[$Matches[1]] = [int64]$Matches[2] * 1KB
        }
    }
    if (-not $values.ContainsKey('MemTotal') -or -not $values.ContainsKey('MemAvailable')) {
        throw 'Unable to read total and available memory from /proc/meminfo.'
    }
    $totalBytes = $values.MemTotal
    $availableBytes = $values.MemAvailable
    $commitLimitBytes = if ($values.ContainsKey('CommitLimit')) { $values.CommitLimit } else { $totalBytes }
    $commitAvailableBytes = if ($values.ContainsKey('Committed_AS')) {
        [math]::Max(0, $commitLimitBytes - $values.Committed_AS)
    } else { $availableBytes }
    $cgroupLine = Get-Content -LiteralPath '/proc/self/cgroup' -ErrorAction SilentlyContinue |
        Where-Object { $_ -match '^0::' } |
        Select-Object -First 1
    if ($cgroupLine) {
        $relativePath = $cgroupLine.Substring(3).TrimStart('/')
        $cgroupDirectory = Join-Path '/sys/fs/cgroup' $relativePath
        $maximumPath = Join-Path $cgroupDirectory 'memory.max'
        $currentPath = Join-Path $cgroupDirectory 'memory.current'
        if ((Test-Path -LiteralPath $maximumPath) -and (Test-Path -LiteralPath $currentPath)) {
            $maximumText = (Get-Content -LiteralPath $maximumPath -Raw).Trim()
            $currentText = (Get-Content -LiteralPath $currentPath -Raw).Trim()
            $maximumBytes = 0L
            $currentBytes = 0L
            if ([int64]::TryParse($maximumText, [ref]$maximumBytes) -and [int64]::TryParse($currentText, [ref]$currentBytes)) {
                $totalBytes = [math]::Min($totalBytes, $maximumBytes)
                $availableBytes = [math]::Min($availableBytes, [math]::Max(0, $maximumBytes - $currentBytes))
                $commitLimitBytes = [math]::Min($commitLimitBytes, $maximumBytes)
                $commitAvailableBytes = [math]::Min(
                    $commitAvailableBytes,
                    [math]::Max(0, $maximumBytes - $currentBytes))
            }
        }
    }
    return [pscustomobject]@{
        CapturedUtc = [DateTimeOffset]::UtcNow.ToString('O')
        PhysicalTotalBytes = $totalBytes
        PhysicalAvailableBytes = $availableBytes
        CommitLimitBytes = $commitLimitBytes
        CommitAvailableBytes = $commitAvailableBytes
        TotalBytes = $totalBytes
        AvailableBytes = $availableBytes
    }
}

function Get-CapacityAdmission {
    param(
        [Parameter(Mandatory)][psobject]$LoadPlan,
        [ValidateRange(0, 100)][double]$PhysicalHeadroomPercent = 25,
        [ValidateRange(0, 1024)][double]$MinimumPhysicalHeadroomGiB = 4,
        [ValidateRange(0, 100)][double]$CommitHeadroomPercent = 10,
        [ValidateRange(0, 1024)][double]$MinimumCommitHeadroomGiB = 2
    )

    $gib = [double][math]::Pow(2, 30)
    $engineFootprintBytes = [int64]$LoadPlan.ExpectedReservedBytes + [int64]$LoadPlan.EstimatedControlBytes
    $physicalHeadroomBytes = [int64][math]::Max(
        [math]::Ceiling($MinimumPhysicalHeadroomGiB * $gib),
        [math]::Ceiling($engineFootprintBytes * ($PhysicalHeadroomPercent / 100.0)))
    $commitHeadroomBytes = [int64][math]::Max(
        [math]::Ceiling($MinimumCommitHeadroomGiB * $gib),
        [math]::Ceiling($engineFootprintBytes * ($CommitHeadroomPercent / 100.0)))
    $requiredPhysicalBytes = $engineFootprintBytes + $physicalHeadroomBytes
    $requiredCommitBytes = $engineFootprintBytes + $commitHeadroomBytes
    $memory = Get-MemorySnapshot
    $reasons = [System.Collections.Generic.List[string]]::new()
    if ([int64]$memory.PhysicalTotalBytes -lt $requiredPhysicalBytes) {
        $reasons.Add('PHYSICAL_TOTAL_LIMIT')
    }
    if ([int64]$memory.PhysicalAvailableBytes -lt $requiredPhysicalBytes) {
        $reasons.Add('PHYSICAL_AVAILABLE_LIMIT')
    }
    if ([int64]$memory.CommitLimitBytes -lt $requiredCommitBytes) {
        $reasons.Add('COMMIT_LIMIT')
    }
    if ([int64]$memory.CommitAvailableBytes -lt $requiredCommitBytes) {
        $reasons.Add('COMMIT_AVAILABLE_LIMIT')
    }

    $admitted = $reasons.Count -eq 0
    Write-Host (
        'Capacity admission: logical={0:N2} GiB, records={1:N0}, engine estimate={2:N2} GiB, required free physical={3:N2} GiB/{4:N2} GiB available, required free commit={5:N2} GiB/{6:N2} GiB available, decision={7}' -f
        ([int64]$LoadPlan.LogicalDatasetBytes / $gib),
        [int64]$LoadPlan.PreloadRecordCount,
        ($engineFootprintBytes / $gib),
        ($requiredPhysicalBytes / $gib),
        ([int64]$memory.PhysicalAvailableBytes / $gib),
        ($requiredCommitBytes / $gib),
        ([int64]$memory.CommitAvailableBytes / $gib),
        $(if ($admitted) { 'ADMITTED' } else { 'NOT ADMITTED' }))

    return [pscustomobject][ordered]@{
        schemaVersion = 1
        capturedUtc = $memory.CapturedUtc
        decision = if ($admitted) { 'ADMITTED' } else { 'NOT_ADMITTED' }
        statusIfNotAdmitted = if ($admitted) { $null } else { 'NOT_RUN_INSUFFICIENT_CAPACITY' }
        reasonCodes = @($reasons)
        logicalDatasetBytes = [int64]$LoadPlan.LogicalDatasetBytes
        preloadRecordCount = [int64]$LoadPlan.PreloadRecordCount
        expectedReservedBytes = [int64]$LoadPlan.ExpectedReservedBytes
        estimatedControlBytes = [int64]$LoadPlan.EstimatedControlBytes
        estimatedEngineFootprintBytes = $engineFootprintBytes
        physicalHeadroomPercent = $PhysicalHeadroomPercent
        minimumPhysicalHeadroomBytes = [int64][math]::Ceiling($MinimumPhysicalHeadroomGiB * $gib)
        requiredPhysicalHeadroomBytes = $physicalHeadroomBytes
        requiredPhysicalAvailableBytes = $requiredPhysicalBytes
        physicalTotalBytes = [int64]$memory.PhysicalTotalBytes
        physicalAvailableBytes = [int64]$memory.PhysicalAvailableBytes
        commitHeadroomPercent = $CommitHeadroomPercent
        minimumCommitHeadroomBytes = [int64][math]::Ceiling($MinimumCommitHeadroomGiB * $gib)
        requiredCommitHeadroomBytes = $commitHeadroomBytes
        requiredCommitAvailableBytes = $requiredCommitBytes
        commitLimitBytes = [int64]$memory.CommitLimitBytes
        commitAvailableBytes = [int64]$memory.CommitAvailableBytes
    }
}

function Assert-MemoryHeadroom {
    param(
        [Parameter(Mandatory)][double]$DatasetGiB,
        [double]$HeadroomPercent = 25,
        [double]$MinimumHeadroomGiB = 8
    )

    if ($DatasetGiB -le 0) { throw 'DatasetGiB must be positive.' }
    if ($HeadroomPercent -lt 0) { throw 'HeadroomPercent cannot be negative.' }
    if ($MinimumHeadroomGiB -lt 0) { throw 'MinimumHeadroomGiB cannot be negative.' }

    $gib = [double][math]::Pow(2, 30)
    $datasetBytes = [math]::Ceiling($DatasetGiB * $gib)
    $headroomBytes = [math]::Max(
        [math]::Ceiling($MinimumHeadroomGiB * $gib),
        [math]::Ceiling($datasetBytes * ($HeadroomPercent / 100.0)))
    $requiredBytes = $datasetBytes + $headroomBytes
    $memory = Get-MemorySnapshot

    Write-Host ('Memory preflight: dataset={0:N2} GiB, required available={1:N2} GiB, available={2:N2} GiB, total={3:N2} GiB' -f
        ($datasetBytes / $gib), ($requiredBytes / $gib), ($memory.AvailableBytes / $gib), ($memory.TotalBytes / $gib))

    if ($memory.TotalBytes -lt $requiredBytes -or $memory.AvailableBytes -lt $requiredBytes) {
        throw ('Insufficient RAM and diagnostic headroom. Requested dataset {0:N2} GiB requires {1:N2} GiB currently available; only {2:N2} GiB is available. The dataset will not be reduced.' -f
            ($datasetBytes / $gib), ($requiredBytes / $gib), ($memory.AvailableBytes / $gib))
    }
}

function ConvertTo-DurationSeconds {
    param([Parameter(Mandatory)][string]$Duration)

    $value = [TimeSpan]::Parse($Duration, [System.Globalization.CultureInfo]::InvariantCulture)
    if ($value -le [TimeSpan]::Zero) { throw 'Duration must be positive.' }
    return [int][math]::Ceiling($value.TotalSeconds)
}
