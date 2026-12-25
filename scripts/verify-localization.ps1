[CmdletBinding()]
param(
    [string]$Root = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = "Stop"
$errors = [System.Collections.Generic.List[string]]::new()
$warnings = [System.Collections.Generic.List[string]]::new()

function Add-Error([string]$message) {
    $errors.Add($message)
}

function Add-Warning([string]$message) {
    $warnings.Add($message)
}

function Read-KeyedLanguage([string]$languageName, [string]$languageRoot) {
    $file = Join-Path (Join-Path (Join-Path $languageRoot $languageName) "Keyed") "Abysmal.Framework.xml"
    if (-not (Test-Path -LiteralPath $file)) {
        Add-Error "Missing language file: $file"
        return $null
    }

    $map = @{}
    $bytes = [System.IO.File]::ReadAllBytes($file)
    $text = [System.IO.File]::ReadAllText($file)
    $head = $text.Substring(0, [Math]::Min(200, $text.Length))
    $hasUtf16Bom = ($bytes.Length -ge 2) -and (($bytes[0] -eq 0xFF -and $bytes[1] -eq 0xFE) -or ($bytes[0] -eq 0xFE -and $bytes[1] -eq 0xFF))
    $encodingMatch = [regex]::Match($head, 'encoding\s*=\s*["'']([^"'']+)["'']')
    if ($encodingMatch.Success) {
        $declared = $encodingMatch.Groups[1].Value.Trim().ToLowerInvariant()
        if ($declared -match "utf-16" -and -not $hasUtf16Bom) {
            Add-Error "Encoding declaration is utf-16 but file is not UTF-16: $file"
        }
        if ($declared -match "utf-8" -and $hasUtf16Bom) {
            Add-Error "Encoding declaration is utf-8 but file has a UTF-16 BOM: $file"
        }
    }

    try {
        [xml]$xml = $text
    }
    catch {
        Add-Error "Invalid XML in ${file}: $($_.Exception.Message)"
        return $map
    }

    if ($null -eq $xml.LanguageData) {
        Add-Error "Missing LanguageData root in $file"
        return $map
    }

    foreach ($node in $xml.LanguageData.ChildNodes) {
        if ($node.NodeType -ne "Element") { continue }
        $key = $node.Name
        $value = $node.InnerText
        if ([string]::IsNullOrWhiteSpace($value)) {
            Add-Error "Empty translation for '$key' in $file"
        }
        if ($map.ContainsKey($key)) {
            Add-Error "Duplicate key '$key' in $file"
            continue
        }
        $map[$key] = $value
    }

    return $map
}

$languageNames = @("English", "Spanish", "SpanishLatin")
$languageRoot = Join-Path $Root "Languages"
$languageMaps = @{}
$english = $null
$codeKeys = @{}

if (-not (Test-Path -LiteralPath $languageRoot)) {
    Add-Error "Missing Languages directory: $languageRoot"
}
else {
    foreach ($languageName in $languageNames) {
        $languageMaps[$languageName] = Read-KeyedLanguage -languageName $languageName -languageRoot $languageRoot
    }

    $english = $languageMaps["English"]
    if ($null -ne $english) {
        foreach ($languageName in $languageNames) {
            if ($languageName -eq "English") { continue }
            $language = $languageMaps[$languageName]
            if ($null -eq $language) { continue }
            foreach ($key in ($english.Keys | Sort-Object)) {
                if (-not $language.ContainsKey($key)) {
                    Add-Error "Missing '$key' in $languageName"
                }
            }
            foreach ($key in ($language.Keys | Sort-Object)) {
                if (-not $english.ContainsKey($key)) {
                    Add-Error "Orphan key '$key' in $languageName"
                }
            }
        }

        $sourceRoot = Join-Path $Root "Source"
        if (Test-Path -LiteralPath $sourceRoot) {
            $sourceFiles = @(Get-ChildItem -LiteralPath $sourceRoot -Recurse -File -Filter "*.cs" |
                Where-Object { $_.FullName -notmatch '[\\/](obj|bin)[\\/]' } |
                Sort-Object FullName)
            foreach ($file in $sourceFiles) {
                $lines = @(Get-Content -LiteralPath $file.FullName)
                for ($i = 0; $i -lt $lines.Count; $i++) {
                    $line = $lines[$i]
                    foreach ($match in [regex]::Matches($line, 'AbysmalFrameworkText\.T\(\s*"([^"]+)"')) {
                        $codeKeys[$match.Groups[1].Value] = $true
                    }
                    foreach ($match in [regex]::Matches($line, '"([^"]+)"\s*\.Translate\(')) {
                        $codeKeys[$match.Groups[1].Value] = $true
                    }
                    foreach ($match in [regex]::Matches($line, '"(Abysmal\.Framework\.[A-Za-z0-9_.]+)"')) {
                        $codeKeys[$match.Groups[1].Value] = $true
                    }

                    if ($line -match '(Widgets\.Label|Widgets\.ButtonText|Widgets\.CheckboxLabeled|TooltipHandler\.TipRegion|Messages\.Message|new FloatMenuOption)\([^;]*"[^"]{3,}"' -and
                        $line -notmatch 'AbysmalFrameworkText\.T|ConfigText\(|\bT\(|\.Translate\(') {
                        Add-Warning "Possible hardcoded UI string at $($file.FullName):$($i + 1)"
                    }
                }
            }
        }

        foreach ($key in ($codeKeys.Keys | Sort-Object)) {
            if (-not $english.ContainsKey($key)) {
                Add-Error "Code key '$key' is missing from English keyed file"
            }
        }
    }
}

foreach ($warning in ($warnings | Select-Object -First 20)) {
    Write-Host "WARN $warning" -ForegroundColor Yellow
}
if ($warnings.Count -gt 20) {
    Write-Host "WARN ... $($warnings.Count - 20) more" -ForegroundColor Yellow
}

foreach ($errorMessage in $errors) {
    Write-Host "FAIL $errorMessage" -ForegroundColor Red
}

if ($errors.Count -gt 0) {
    Write-Host "Localization verification failed: $($errors.Count) error(s), $($warnings.Count) warning(s)." -ForegroundColor Red
    exit 1
}

$languageCount = @($languageMaps.Values | Where-Object { $null -ne $_ }).Count
$keyCount = if ($null -ne $english) { $english.Count } else { 0 }
Write-Host "Localization verification passed: $languageCount languages, $keyCount keys each, $($codeKeys.Count) code key(s) checked, 0 errors, $($warnings.Count) warning(s)." -ForegroundColor Green
