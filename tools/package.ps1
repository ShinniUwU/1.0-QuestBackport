# Build the mod and pack it as a drag-and-drop zip (SPT_Runtime/user/mods/<mod>).
# usage: powershell -File tools\package.ps1 [-Version 0.5.0]
param(
    [string]$Version = "0.5.0"
)
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot
$modName = "ShinnisQuestsBackport"
$dist = Join-Path $root "dist"
$modDir = Join-Path $dist "SPT_Runtime\user\mods\$modName"

dotnet build (Join-Path $root "src") -c Release -nologo -v q
if ($LASTEXITCODE) { throw "dotnet build failed" }

if (Test-Path $modDir) { Remove-Item -Recurse -Force $modDir }
New-Item -ItemType Directory -Force $modDir | Out-Null
Copy-Item -Recurse (Join-Path $root "src\db") (Join-Path $modDir "db")
Copy-Item (Join-Path $root "src\bin\Release\$modName.dll") $modDir
Copy-Item (Join-Path $root "src\config.json") $modDir

$zip = Join-Path $dist "$modName-$Version.zip"
if (Test-Path $zip) { Remove-Item $zip }
# tar.exe (bsdtar, ships with Windows) writes "/" separators; Compress-Archive on PS 5.1 writes "\" and breaks Linux servers
Push-Location $dist; tar.exe -a -c -f $zip SPT_Runtime; Pop-Location
if ($LASTEXITCODE) { throw "zip failed" }
"packed $zip"
