#Requires -Version 5.1
<#
.SYNOPSIS
  Startet VCamSample.exe (den Media-Foundation-Virtual-Camera-Host) idempotent.

.DESCRIPTION
  Wird vom geplanten Task 'LunaBridge_VCamSample' bei der Anmeldung aufgerufen
  (der Trigger traegt die Verzoegerung, dieses Skript nicht - so laesst sich der
  Task von Hand sofort testen).

  Ohne VCamSample laeuft der Dienst mit ~30 fps in den Ring, aber OBS/Browser
  sehen KEIN Bild: VCamSample ist der Konsument, der den Ring als virtuelle
  Kamera bereitstellt. Er wird von nichts anderem gestartet und beendet sich
  ohne Ereignislog-Eintrag - daher dieser Autostart.

  Log: %LOCALAPPDATA%\LunaBridge\vcam-autostart.log
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Continue'
$Exe    = 'C:\Users\stefa\source\repos\vcam-spike\x64\Release\VCamSample.exe'
$LogDir = Join-Path $env:LOCALAPPDATA 'LunaBridge'
$Log    = Join-Path $LogDir 'vcam-autostart.log'

if (-not (Test-Path $LogDir)) { New-Item -ItemType Directory -Path $LogDir -Force | Out-Null }
function Write-Log([string]$Message) {
    "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')  $Message" | Add-Content -Path $Log -Encoding UTF8
}

$running = Get-Process -Name 'VCamSample' -ErrorAction SilentlyContinue
if ($running) {
    Write-Log "schon aktiv (PID $($running[0].Id)) - nichts zu tun"
    exit 0
}

if (-not (Test-Path $Exe)) {
    Write-Log "FEHLER: $Exe nicht gefunden"
    exit 2
}

# Minimiert starten: das Konsolenfenster ist der einzige Statusanzeiger, soll aber
# nicht den Desktop belegen - in der Taskleiste bleibt es erreichbar.
Start-Process -FilePath $Exe -WorkingDirectory (Split-Path $Exe -Parent) -WindowStyle Minimized
Start-Sleep -Seconds 2

$p = Get-Process -Name 'VCamSample' -ErrorAction SilentlyContinue
if ($p) {
    Write-Log "gestartet (PID $($p[0].Id), minimiert)"
    exit 0
}
Write-Log 'FEHLER: Startkommando lief, aber kein Prozess danach'
exit 3
