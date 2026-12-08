# install.ps1 — kopiert das LunaBridge-Stream-Deck-Plugin in den Plugins-Ordner
# und startet die Stream-Deck-App neu, damit sie es registriert.
#
#   powershell -ExecutionPolicy Bypass -File install.ps1
#
# Wichtig: App und Node-Host werden VOR dem Kopieren beendet — solange sie laufen,
# ist der Zielordner gesperrt. Remove-Item bricht dann mit "wird von einem anderen
# Prozess verwendet" ab und lässt den Ordner halb geleert zurück.
param(
  [switch]$NoRestart
)

$ErrorActionPreference = 'Stop'
$uuid = 'com.lunabridge.control'
$src = Join-Path $PSScriptRoot "$uuid.sdPlugin"
$dst = Join-Path $env:APPDATA "Elgato\StreamDeck\Plugins\$uuid.sdPlugin"

if (-not (Test-Path $src)) { throw "Quelle nicht gefunden: $src" }

# Abhängigkeiten sicherstellen, solange noch nichts gesperrt ist
if (-not (Test-Path (Join-Path $src 'node_modules'))) {
  Write-Host "npm install (ws) ..."
  Push-Location $src; npm install --no-audit --no-fund | Out-Null; Pop-Location
}

# 1) App und ihren Node-Host beenden
Write-Host "Beende Stream Deck ..."
Get-Process StreamDeck -ErrorAction SilentlyContinue | Stop-Process -Force
Get-CimInstance Win32_Process -Filter "Name='node.exe'" -ErrorAction SilentlyContinue |
  Where-Object { $_.CommandLine -like "*$uuid*" } |
  ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
Start-Sleep -Seconds 3

# 2) Zielordner entfernen (mit Nachdruck, damit ein halb geleerter Ordner nicht stoppt)
if (Test-Path $dst) {
  for ($i = 1; $i -le 10; $i++) {
    try { Remove-Item -Recurse -Force $dst -ErrorAction Stop; break }
    catch { Start-Sleep -Seconds 1 }
  }
}
if (Test-Path $dst) { throw "Zielordner ist gesperrt: $dst" }

# 3) Kopieren
New-Item -ItemType Directory -Path $dst | Out-Null
Copy-Item -Recurse -Force (Join-Path $src '*') $dst
Write-Host "Kopiert nach $dst"

if ($NoRestart) { Write-Host "Fertig (ohne Neustart)."; exit 0 }

Write-Host "Starte Stream Deck ..."
Start-Process 'C:\Program Files\Elgato\StreamDeck\StreamDeck.exe'
Write-Host "Fertig."
