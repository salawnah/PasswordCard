# Builds installer\output\PasswordCard-Setup-<version>.exe. Needs the .NET SDK with the MAUI workload, and Inno Setup 6.
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot '..\PasswordCard.csproj'
$publish = Join-Path $PSScriptRoot 'publish'
$version = ([xml](Get-Content $project)).SelectSingleNode('//ApplicationDisplayVersion').InnerText

$iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe", "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe", "$env:ProgramFiles\Inno Setup 6\ISCC.exe") |
    Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 was not found.' }

if (Test-Path $publish) { Remove-Item $publish -Recurse -Force }
# Self-contained: the .NET runtime and the Windows App SDK go in the folder, so the PC needs nothing installed.
dotnet publish $project -f net10.0-windows10.0.19041.0 -c Release -r win-x64 --self-contained true -p:WindowsAppSDKSelfContained=true -o $publish
if ($LASTEXITCODE -ne 0) { throw 'Publishing the app failed.' }

& $iscc /Qp "/DAppVersion=$version" "/DPublishDir=$publish" (Join-Path $PSScriptRoot 'PasswordCard.iss')
if ($LASTEXITCODE -ne 0) { throw 'Building the installer failed.' }
Remove-Item $publish -Recurse -Force
Get-Item (Join-Path $PSScriptRoot "output\PasswordCard-Setup-$version.exe")
