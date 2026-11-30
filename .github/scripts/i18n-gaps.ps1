# Listet Übersetzungslücken auf: Texte, die eine Sprache (außer Deutsch und Englisch) noch nicht übersetzt hat und die
# deshalb beim Build aus Englisch ergänzt werden (Directory.Build.targets), dazu fehlende Sprachdaten unter
# StudyScope.Core/Languages/<sprache>/. Liest die .resx direkt, ohne Build. Ergebnis als CSV (Arbeitsliste für Übersetzer).
#
# Art: fehlt = Schlüssel fehlt, leer = Wert leer, wie-en = Wert gleich dem Englischen (neue Sprachen beginnen als Kopie der
# englischen Datei – meist unübersetzt, manchmal gewollt wie 'OK'), zu-lang = kurzer Text (bis 30 Zeichen) mehr als
# anderthalbmal so lang wie das Englische (Hinweis auf abgeschnittene Knöpfe), datei = Sprachdatei fehlt.
#
# Aufruf: pwsh .github/scripts/i18n-gaps.ps1 [-OutputPath i18n-luecken.csv] [-Language fr]
# In GitHub Actions zusätzlich eine Zeile je Sprache in der Job-Zusammenfassung. Bricht nie ab (nur ein Bericht).
param(
    [string]$OutputPath = "i18n-luecken.csv",
    [string]$Language = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$languageFiles = @("language.txt", "dates.txt", "stopwords.txt", "voices.txt", "abbreviations.txt", "piper-voices.txt")

function Read-Resx([string]$path) {
    $result = [ordered]@{}
    [xml]$xml = Get-Content -LiteralPath $path -Raw -Encoding UTF8
    foreach ($data in $xml.root.data) {
        if ($data.type -or $data.mimetype) { continue }
        $result[$data.name] = [string]$data.value
    }
    return $result
}

# Kurze Texte (Knöpfe, Reiter, Beschriftungen bis 30 Zeichen), deren Übersetzung mehr als anderthalbmal so lang ist
# wie das Englische – Hinweis auf abgeschnittene oder umbrechende Beschriftungen, kein Fehler.
function Test-TooLong([string]$english, [string]$translated) {
    if ($english.Length -eq 0 -or $english.Length -gt 30) { return $false }
    return ($translated.Length -gt [Math]::Ceiling($english.Length * 1.5)) -and ($translated.Length -gt $english.Length + 6)
}

function Test-BuildOrTestPath([string]$relative) {
    $parts = $relative -split '[\\/]'
    return ($parts -contains "bin") -or ($parts -contains "obj") -or ($parts[0] -eq "StudyScope.Tests")
}

function Get-CultureOf([string]$stem) {
    $dot = $stem.LastIndexOf('.')
    if ($dot -lt 0) { return $null }
    $name = $stem.Substring($dot + 1)
    try {
        $culture = [System.Globalization.CultureInfo]::GetCultureInfo($name)
        if ($culture.Name.Length -gt 0 -and $culture.Name -eq $name) { return $culture.Name }
    } catch { }
    return $null
}

$rows = [System.Collections.Generic.List[object]]::new()
$stats = @{}
$languages = [System.Collections.Generic.SortedSet[string]]::new()

$files = Get-ChildItem -Path $root -Filter *.resx -Recurse -File |
    Where-Object { -not (Test-BuildOrTestPath ($_.FullName.Substring($root.Length) -replace '^[\\/]+', '')) }

foreach ($neutral in $files | Where-Object { -not (Get-CultureOf $_.BaseName) }) {
    $set = $neutral.BaseName
    $dir = $neutral.DirectoryName
    $englishPath = Join-Path $dir "$set.en.resx"
    if (-not (Test-Path -LiteralPath $englishPath)) { continue }
    $german = Read-Resx $neutral.FullName
    $english = Read-Resx $englishPath

    foreach ($file in $files | Where-Object { $_.DirectoryName -eq $dir -and $_.BaseName -like "$set.*" }) {
        $culture = Get-CultureOf $file.BaseName
        if (-not $culture -or $culture -like "en*") { continue }
        if ($Language -and $culture -ne $Language) { continue }
        [void]$languages.Add($culture)
        if (-not $stats.ContainsKey($culture)) { $stats[$culture] = @{ Total = 0; Missing = 0; Empty = 0; Same = 0; Long = 0 } }
        $translated = Read-Resx $file.FullName
        foreach ($key in $english.Keys) {
            $stats[$culture].Total++
            $kind = $null
            if (-not $translated.Contains($key)) { $kind = "fehlt"; $stats[$culture].Missing++ }
            elseif ([string]::IsNullOrWhiteSpace($translated[$key])) { $kind = "leer"; $stats[$culture].Empty++ }
            elseif ($translated[$key] -ceq $english[$key]) { $kind = "wie-en"; $stats[$culture].Same++ }
            elseif (Test-TooLong $english[$key] $translated[$key]) { $kind = "zu-lang"; $stats[$culture].Long++ }
            if ($kind) {
                $rows.Add([pscustomobject]@{
                    Satz = $set; Schluessel = $key; Sprache = $culture; Art = $kind
                    Deutsch = $german[$key]; Englisch = $english[$key]
                    Uebersetzung = $(if ($translated.Contains($key)) { $translated[$key] } else { "" })
                })
            }
        }
    }
}

$missingFiles = @{}
foreach ($culture in $languages) {
    $code = ([System.Globalization.CultureInfo]::GetCultureInfo($culture)).TwoLetterISOLanguageName
    foreach ($name in $languageFiles) {
        if (-not (Test-Path -LiteralPath (Join-Path $root "StudyScope.Core/Languages/$code/$name"))) {
            $rows.Add([pscustomobject]@{ Satz = "Languages"; Schluessel = $name; Sprache = $code; Art = "datei"; Deutsch = ""; Englisch = ""; Uebersetzung = "" })
            $missingFiles[$culture] = @($missingFiles[$culture]) + $name | Where-Object { $_ }
        }
    }
}

$rows | Export-Csv -LiteralPath $OutputPath -Delimiter ';' -NoTypeInformation -Encoding UTF8

$lines = [System.Collections.Generic.List[string]]::new()
if ($languages.Count -eq 0) {
    $lines.Add("Keine Sprache außer Deutsch und Englisch – keine Lücken möglich.")
}
foreach ($culture in $languages) {
    $s = $stats[$culture]
    $gaps = $s.Missing + $s.Empty
    $line = "${culture}: $gaps von $($s.Total) Texten fehlen (aus Englisch ergänzt), $($s.Same) wie Englisch, $($s.Long) deutlich länger"
    if ($missingFiles[$culture]) { $line += "; Sprachdateien fehlen: $($missingFiles[$culture] -join ', ')" }
    $lines.Add($line)
}
$lines | ForEach-Object { Write-Host $_ }
Write-Host "CSV: $OutputPath ($($rows.Count) Zeilen)"

if ($env:GITHUB_STEP_SUMMARY) {
    $summary = @("## Übersetzungen", "") + ($lines | ForEach-Object { "- $_" }) + @("")
    Add-Content -LiteralPath $env:GITHUB_STEP_SUMMARY -Value $summary -Encoding UTF8
}
