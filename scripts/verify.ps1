[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$RimWorldDir = $env:ABYSMALFRAMEWORK_RIMWORLD_DIR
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
dotnet run --project "Tests\Abysmal.Framework.Tests\Abysmal.Framework.Tests.csproj" -c $Configuration @props
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Verifying localization..."
& (Join-Path $PSScriptRoot "verify-localization.ps1") -Root $root
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

if ($env:ABYSMALFRAMEWORK_SKIP_TOOLING_TESTS -ne "1") {
    Write-Host "Running tooling tests..."
    & sh "Tests/tooling/dev-tooling.test.sh"
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Write-Host "Verification passed."
