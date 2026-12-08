<#
.SYNOPSIS
  Bedienungsanleitung als PDF bauen (Markdown-Quelle -> HTML -> Chromium-Druck).

.DESCRIPTION
  Quelle der Doku ist EINE Datei je Sprache:
    docs\BEDIENUNGSANLEITUNG.md  ->  docs\Bedienungsanleitung.pdf
    docs\USER-MANUAL.md          ->  docs\User-Manual.pdf

  Das Rendern macht der Drucker von Edge/Chrome (--print-to-pdf): der versteht
  Seitenumbrueche, Tabellen und Umlaute zuverlaessig und ist auf jedem Windows
  schon vorhanden. Zusaetzliche Software (pandoc, LaTeX) ist nicht noetig -
  gebraucht werden nur python (Modul "markdown") und Edge oder Chrome.

  build-release.ps1 ruft dieses Skript selbst auf, damit im ZIP nie eine
  veraltete Anleitung landet.

.PARAMETER OutDir
  Zielordner der PDFs (Standard: docs im Repo).

.PARAMETER Force
  PDF auch dann neu drucken, wenn sie schon aktueller ist als die Markdown-Quelle.
  Ohne -Force bleibt eine vorhandene, neuere PDF stehen (sie ist nicht byte-stabil,
  jeder Druck traegt einen Zeitstempel).

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File packaging\build-docs.ps1
#>
#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$OutDir,
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path $PSScriptRoot -Parent
if (-not $OutDir) { $OutDir = Join-Path $RepoRoot 'docs' }

function Fail([string]$Message) { Write-Host "ERROR: $Message" -ForegroundColor Red; exit 1 }
function Step([string]$Message) { Write-Host ''; Write-Host "== $Message" -ForegroundColor Cyan }

# --- Werkzeuge finden ---------------------------------------------------------
$python = $null
foreach ($cand in @('python', 'py', 'python3')) {
    $cmd = Get-Command $cand -ErrorAction SilentlyContinue
    if ($cmd) {
        $probe = & $cand -c 'import markdown,sys; print(sys.version.split()[0])' 2>&1
        if ($LASTEXITCODE -eq 0) { $python = $cand; break }
    }
}
if (-not $python) {
    Fail 'python with the module "markdown" not found. Install with:  pip install markdown'
}

$browser = $null
foreach ($cand in @(
        (Join-Path ${env:ProgramFiles} 'Microsoft\Edge\Application\msedge.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Microsoft\Edge\Application\msedge.exe'),
        (Join-Path ${env:ProgramFiles} 'Google\Chrome\Application\chrome.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Google\Chrome\Application\chrome.exe'))) {
    if ($cand -and (Test-Path $cand)) { $browser = $cand; break }
}
if (-not $browser) { Fail 'Edge or Chrome not found (needed for PDF printing).' }

Write-Host "python : $python"
Write-Host "printer: $browser" -ForegroundColor DarkGray

# --- Dokumente -----------------------------------------------------------------
# Name der PDF = so, wie sie im ZIP beim Nutzer liegen soll.
# Deutsch und Englisch behalten ihre gewachsenen Namen (die Hilfe im Client und die Links in den
# READMEs zeigen darauf); jede weitere Sprache liegt als docs\USER-MANUAL.<code>.md daneben und
# wird als User-Manual.<code>.pdf gedruckt. Der Titel ist die erste Ueberschrift der Quelle,
# damit er nicht zweimal gepflegt wird.
$docs = @(
    @{ Md = 'docs\BEDIENUNGSANLEITUNG.md'; Pdf = 'Bedienungsanleitung.pdf'; Title = 'LunaBridge — Bedienungsanleitung' },
    @{ Md = 'docs\USER-MANUAL.md';         Pdf = 'User-Manual.pdf';         Title = 'LunaBridge — User Manual' }
)

foreach ($extra in (Get-ChildItem (Join-Path $RepoRoot 'docs') -Filter 'USER-MANUAL.*.md' -ErrorAction SilentlyContinue | Sort-Object Name)) {
    $code = $extra.BaseName.Substring('USER-MANUAL.'.Length)
    $head = (Get-Content $extra.FullName -TotalCount 20 | Where-Object { $_ -match '^#\s' } | Select-Object -First 1)
    if (-not $head) { $head = "# LunaBridge — User Manual ($code)" }
    $docs += @{ Md = ('docs\' + $extra.Name); Pdf = ("User-Manual.$code.pdf"); Title = $head.TrimStart('#', ' ') }
}

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$tmp = Join-Path ([IO.Path]::GetTempPath()) ("lunabridge-docs-" + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Force -Path $tmp | Out-Null

try {
    foreach ($d in $docs) {
        Step "PDF: $($d.Pdf)"
        $md = Join-Path $RepoRoot $d.Md
        if (-not (Test-Path $md)) { Fail "source missing: $md" }

        $html = Join-Path $tmp ([IO.Path]::GetFileNameWithoutExtension($d.Pdf) + '.html')
        & $python (Join-Path $PSScriptRoot 'md2html.py') $md $html $d.Title
        if ($LASTEXITCODE -ne 0 -or -not (Test-Path $html)) { Fail "HTML generation failed: $md" }

        $pdf = Join-Path $OutDir $d.Pdf
        # Nicht neu drucken, wenn die PDF schon aktueller ist als die Markdown-Quelle: der Drucker
        # von Edge/Chrome schreibt Zeitstempel in die Datei, also liefert jeder Lauf andere Bytes.
        # Ohne diesen Vergleich waere nach jedem Release-Bau das Arbeitsverzeichnis schmutzig und
        # die PDF im ZIP liesse sich nicht mehr mit der committeten vergleichen (2026-12-05).
        if (-not $Force -and (Test-Path $pdf) -and
            (Get-Item $pdf).LastWriteTime -gt (Get-Item $md).LastWriteTime) {
            Write-Host ("  {0}  ist aktueller als die Quelle - nicht neu gedruckt (-Force erzwingt)" -f $d.Pdf) -ForegroundColor DarkGray
            continue
        }
        Remove-Item $pdf -ErrorAction SilentlyContinue
        # Eigenes Benutzerprofil: ein laufendes Edge darf nicht stoeren und das
        # Profil des Anwenders wird nicht angefasst.
        $profile = Join-Path $tmp 'profile'
        $url = 'file:///' + ($html -replace '\\', '/')
        # "$var" per Interpolation, NICHT per + - eine Verkettung im Array-Literal
        # zerlegt PowerShell in zwei Argumente und Edge meldet dann
        # "Multiple targets are not supported in headless mode." (2026-11-30 erlebt).
        $browserArgs = @('--headless=new', '--disable-gpu', '--no-first-run', '--no-pdf-header-footer',
                         '--virtual-time-budget=8000',
                         "--user-data-dir=$profile",
                         "--print-to-pdf=$pdf",
                         $url)
        # Chromium schreibt Fortschritt/Warnungen nach stderr. Mit
        # $ErrorActionPreference='Stop' macht PowerShell daraus einen Abbruch,
        # deshalb hier bewusst 'Continue' - und danach auf die Datei pruefen.
        $prevEap = $ErrorActionPreference
        $ErrorActionPreference = 'Continue'
        & $browser @browserArgs 2>&1 | Out-Null
        $ErrorActionPreference = $prevEap

        for ($i = 0; $i -lt 20 -and -not (Test-Path $pdf); $i++) { Start-Sleep -Milliseconds 500 }
        if (-not (Test-Path $pdf)) { Fail "PDF was not written: $pdf" }
        $size = (Get-Item $pdf).Length
        if ($size -lt 20kb) { Fail "PDF is suspiciously small ($size bytes) - $pdf" }
        Write-Host ("  {0}  ({1:N0} kB)" -f $pdf, ($size / 1kb)) -ForegroundColor Green
    }
} finally {
    Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
}

Step 'done'
Write-Host "PDFs are in: $OutDir"
