# Publishes the app and builds the installer (requires Inno Setup's iscc.exe on PATH)
$ErrorActionPreference = 'Stop'

$projectRoot = Resolve-Path "$PSScriptRoot\.."
$publishDir = Join-Path $projectRoot "bin/Release/publish/win-x64"
$distDir = Join-Path $projectRoot "dist"

Write-Host "Publishing app to $publishDir" -ForegroundColor Cyan
& dotnet publish "$projectRoot\GestureControlUI.csproj" -c Release -r win-x64 -p:PublishSingleFile=true -p:SelfContained=true -p:IncludeAllContentForSelfExtract=true -o "$publishDir"

if (-not (Get-Command iscc.exe -ErrorAction SilentlyContinue)) {
    Write-Error "Inno Setup 'iscc.exe' not found. Install Inno Setup 6 and ensure iscc.exe is on PATH."
}

if (-not (Test-Path $distDir)) { New-Item -ItemType Directory -Path $distDir | Out-Null }

Write-Host "Building installer..." -ForegroundColor Cyan
& iscc.exe "$PSScriptRoot\GestureControlUI.iss" /DPublishDir="$publishDir" /DDistDir="$distDir"
Write-Host "Done. Check $distDir for GestureControlUI-Setup.exe" -ForegroundColor Green
