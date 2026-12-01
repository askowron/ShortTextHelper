# Builds the Release version of ShortTextHelper and the NSIS installer.
# Output: installer\out\ShortTextHelper-Setup-<version>.exe
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent

# 1. Release build
$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -prerelease -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
if (-not $msbuild) { throw 'MSBuild not found (Visual Studio required).' }
& $msbuild "$root\ShortTextHelper.sln" /p:Configuration=Release /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }

# 2. License for the installer page: CRLF line endings and UTF-8 BOM (NSIS needs the BOM for non-ASCII text)
New-Item -ItemType Directory -Force "$PSScriptRoot\build", "$PSScriptRoot\out" | Out-Null
$license = [IO.File]::ReadAllText("$root\LICENSE") -replace "`r?`n", "`r`n"
[IO.File]::WriteAllText("$PSScriptRoot\build\LICENSE.txt", $license, (New-Object Text.UTF8Encoding $true))

# 3. Installer
$makensis = @("${env:ProgramFiles(x86)}\NSIS\makensis.exe", "$env:ProgramFiles\NSIS\makensis.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $makensis) { throw 'NSIS not found. Install it with: winget install NSIS.NSIS' }
Push-Location $PSScriptRoot
try {
    & $makensis /V2 ShortTextHelper.nsi
    if ($LASTEXITCODE -ne 0) { throw 'makensis failed.' }
}
finally {
    Pop-Location
}

Get-ChildItem "$PSScriptRoot\out\*.exe" | Sort-Object LastWriteTime | Select-Object -Last 1 | ForEach-Object { "Installer: $($_.FullName)" }
