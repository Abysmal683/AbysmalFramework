[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$RimWorldDir = $env:ABYSMALFRAMEWORK_RIMWORLD_DIR,
    [switch]$SkipToolingTests
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$props = @()
if (-not [string]::IsNullOrWhiteSpace($RimWorldDir)) {
    $props += "-p:RimWorldDir=$RimWorldDir"
}

Write-Host "Building Abysmal Framework ($Configuration)..."
dotnet build "Source\Abysmal.Framework.csproj" -c $Configuration @props
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Running tests..."
dotnet run --project "Tests\Abysmal.Framework.Tests\Abysmal.Framework.Tests.csproj" -c $Configuration @props | Tee-Object -Variable testOutput | Out-Host
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if ($testOutput -notcontains "All Abysmal Framework tests passed.") {
    Write-Host "Error: console tests exited 0 without the required marker 'All Abysmal Framework tests passed.'." -ForegroundColor Red
    exit 1
}

Write-Host "Verifying localization..."
& (Join-Path $PSScriptRoot "verify-localization.ps1") -Root $root
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

if ($SkipToolingTests) {
    Write-Host "SKIP: tooling regression tests (Tests/tooling/dev-tooling.test.sh) were not run because the caller explicitly passed -SkipToolingTests." -ForegroundColor Yellow
}
else {
    Write-Host "Running tooling tests..."
    & sh "Tests/tooling/dev-tooling.test.sh"
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Write-Host "Verification passed."
