$ErrorActionPreference = 'Stop'

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
if (!(Test-Path -LiteralPath $vswhere)) {
    throw 'Install the Visual Studio C++ build tools and Windows SDK.'
}
$installation = & $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if (!$installation) {
    throw 'Install the Visual Studio x64 C++ build tools and Windows SDK.'
}

$vcvars = Join-Path $installation 'VC/Auxiliary/Build/vcvars64.bat'
$output = Join-Path $PSScriptRoot 'obj'
New-Item -ItemType Directory -Path $output -Force | Out-Null
$source = Join-Path $PSScriptRoot 'chapter15_native.c'
$library = Join-Path $output 'chapter15_native.dll'

Push-Location -LiteralPath $output
try {
    $compile = 'call "{0}" >nul && cl.exe /nologo /Bv /O2 /LD /MT /TC /W4 /WX "{1}" /Fe:"{2}"' -f $vcvars, $source, $library
    & cmd.exe /d /c $compile
    if ($LASTEXITCODE -ne 0) {
        throw "The x64 native build exited with code $LASTEXITCODE."
    }
}
finally {
    Pop-Location
}
