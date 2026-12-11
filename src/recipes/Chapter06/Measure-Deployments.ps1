param(
    [Parameter(Mandatory)][string]$DotNetRoot,
    [Parameter(Mandatory)][string]$Output,
    [ValidateRange(1, 100)][int]$Rounds = 8
)

$ErrorActionPreference = 'Stop'
$DotNetRoot = (Resolve-Path -LiteralPath $DotNetRoot).ProviderPath
$dotnet = Join-Path $DotNetRoot 'dotnet.exe'
$runtime = '11.0.0'
$sdk = '11.0.100'
$build = '11.0.26.53018'
$coreLib = Join-Path $DotNetRoot "shared/Microsoft.NETCore.App/$runtime/System.Private.CoreLib.dll"
if (!(Test-Path -LiteralPath $dotnet -PathType Leaf) -or
    !(Test-Path -LiteralPath $coreLib -PathType Leaf) -or
    (Get-Item -LiteralPath $coreLib).VersionInfo.FileVersion -ne $build) {
    throw "Use the isolated x64 SDK containing .NET $runtime build $build."
}

$out = (New-Item -Path $Output -ItemType Directory).FullName
@{ sdk = @{ version = $sdk; rollForward = 'disable' } } | ConvertTo-Json |
    Set-Content -LiteralPath (Join-Path $out 'global.json') -Encoding utf8
$common = @('-r', 'win-x64', "-p:RuntimeFrameworkVersion=$runtime", '-p:RollForward=Disable', '-p:LangVersion=15.0')
$modes = [ordered]@{
    'FDD-JIT' = @('-p:SelfContained=false', '-p:PublishReadyToRun=false', '-p:PublishAot=false')
    'SCD-JIT' = @('-p:SelfContained=true', '-p:PublishReadyToRun=false', '-p:PublishAot=false')
    'SCD-R2R' = @('-p:SelfContained=true', '-p:PublishReadyToRun=true', '-p:PublishAot=false', '-p:PublishReadyToRunComposite=false')
    'NativeAOT' = @('-p:SelfContained=true', '-p:PublishReadyToRun=false', '-p:PublishAot=true')
}

Push-Location -LiteralPath $out
try {
    if ((& $dotnet --version) -ne $sdk) { throw "Expected SDK $sdk." }
    & $dotnet --info | Set-Content -LiteralPath (Join-Path $out 'dotnet-info.txt') -Encoding utf8
    $runner = Join-Path $PSScriptRoot 'DeploymentBenchmarks/DeploymentBenchmarks.csproj'
    & $dotnet build $runner -c Release -o runner -p:LangVersion=15.0
    if ($LASTEXITCODE -ne 0) { throw 'Runner build failed.' }

    $deployments = foreach ($mode in $modes.Keys) {
        "$mode=$(Join-Path $out "$mode/DeploymentWorker.exe")"
    }
    $published = foreach ($mode in $modes.Keys) {
        $source = New-Item -Path "$mode-source" -ItemType Directory
        Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'DeploymentWorker') -File |
            Where-Object Extension -In '.cs', '.csproj' | Copy-Item -Destination $source.FullName
        $project = Join-Path $source.FullName 'DeploymentWorker.csproj'
        $settings = $common + $modes[$mode]
        $destination = Join-Path $out $mode
        & $dotnet restore $project @settings -p:Configuration=Release *> "$mode-restore.txt"
        if ($LASTEXITCODE -ne 0) { throw "Restore failed for $mode. See $mode-restore.txt." }
        $start = [Diagnostics.Stopwatch]::StartNew()
        & $dotnet publish $project -c Release @settings --no-restore -o $destination *> "$mode-publish.txt"
        $milliseconds = $start.Elapsed.TotalMilliseconds
        if ($LASTEXITCODE -ne 0) { throw "Publish failed for $mode. See $mode-publish.txt." }
        $payload = Get-ChildItem -LiteralPath $destination -File -Recurse |
            Where-Object Extension -NE '.pdb' | Measure-Object Length -Sum
        $image = if ($mode -eq 'NativeAOT') { 'DeploymentWorker.exe' } else { 'DeploymentWorker.dll' }
        [pscustomobject]@{
            Mode = $mode
            PublishMs = $milliseconds
            PayloadBytes = $payload.Sum
            MeasuredImage = $image
            ImageSha256 = (Get-FileHash -LiteralPath "$destination/$image").Hash
        }
    }
    & $dotnet exec --fx-version $runtime runner/DeploymentBenchmarks.dll $Rounds "$out/launches.csv" $DotNetRoot @deployments |
        Tee-Object -FilePath "$out/launches.txt"
    if ($LASTEXITCODE -ne 0) { throw 'Deployment verification failed.' }
    $published | Export-Csv -LiteralPath "$out/publish.csv" -Encoding utf8
}
finally {
    Pop-Location
}
