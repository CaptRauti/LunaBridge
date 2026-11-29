#Requires -Version 5.1
<#
.SYNOPSIS
  Registriert die ZWEITE Kamera (Luna 2) als eigenen Windows-Dienst fuer den Autostart.

.DESCRIPTION
  install-lunabridge.ps1 installiert genau EINEN Dienst ("LunaBridge", Kamera an WLAN 3,
  Ring LunaBridgeFrames, MF-Kamera "LunaBridge"). Dieses Skript ergaenzt die zweite
  Instanz als eigenen Dienst ("LunaBridge2"), damit nach einem Reboot beide Kameras
  ohne Handgriff laufen:

    Dienst LunaBridge2
      --ip 192.168.42.1 --if-index 46          Socket an WLAN 4 (Realtek 8812AU)
      --ring LunaBridgeFrames2                 zweiter Frame-Ring
      --control-pipe lb-ctl-cam2               eigener Steuer-Pipe
      --vcam-name "LunaBridge 2"               MF-Kamera 2
      --vcam-clsid {9d4e7a22-...}              zweiter Quell-CLSID (Tabelle in dllmain.cpp)

  Beide Kameras sind 192.168.42.1 - die Bindung an den ADAPTER (ifIndex) entscheidet,
  welche Kamera gemeint ist. Ohne --if-index waere das Roulette.

  Ausserdem: WLAN-Profilprioritaet. Windows roamt sonst still auf ein anderes gespeichertes
  Netz, wenn das Kamera-AP (noch) nicht da ist - der Dienst verbindet dann ins Leere.

.PARAMETER Uninstall
  Entfernt den zweiten Dienst wieder (Dateien bleiben).

.PARAMETER IfIndex
  Adapter-Index der zweiten Kamera (Default 46 = WLAN 4).

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File scripts\install-lunabridge2.ps1
#>
[CmdletBinding()]
param(
    [switch]$Uninstall,
    [int]$IfIndex = 46,
    [string]$AdapterLabel = 'WLAN 4',
    [string]$RepoRoot = ''
)

$ErrorActionPreference = 'Stop'

# $PSScriptRoot ist im param()-Default noch LEER. Split-Path wirft dann "leere Zeichenfolge" und
# das Skript stirbt VOR der ersten Logzeile (gemessen 2026-11-29, Exit 1 ohne install2.log).
if ([string]::IsNullOrWhiteSpace($RepoRoot)) { $RepoRoot = Split-Path -Parent $PSCommandPath }

$InstallDir   = 'C:\ProgramData\LunaBridge'
$AppDir       = Join-Path $InstallDir 'app'
$BinDir       = Join-Path $InstallDir 'bin'
$LogPath      = Join-Path $InstallDir 'install2.log'

$ServiceName  = 'LunaBridge2'
$Service1Name = 'LunaBridge'

$Ring         = 'LunaBridgeFrames2'
$ControlPipe  = 'lb-ctl-cam2'
$VcamFriendly = 'LunaBridge 2'
$VcamClsid    = '{9d4e7a22-3c58-4f6b-b17a-2e648d05c39f}'
$ServiceLog   = Join-Path $InstallDir 'service2.log'

function Write-Log {
    param([string]$Message, [string]$Level = 'INFO')
    $line = '{0} [{1,-5}] {2}' -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'), $Level, $Message
    Write-Host $line
    Add-Content -Path $LogPath -Value $line
}

function Assert-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    if (-not ([Security.Principal.WindowsPrincipal]$id).IsInRole(
            [Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw 'Dieses Skript braucht erhoehte Rechte (Dienst anlegen).'
    }
}

function Stop-OwnInstance {
    # Die von Hand gestartete zweite Instanz (falls noch aktiv) wuerde Port/Pipe/Kamera halten.
    # Der Dienst-Prozess der ERSTEN Kamera bleibt unangetastet!
    $svc1 = Get-CimInstance Win32_Service -Filter "Name='$Service1Name'" -ErrorAction SilentlyContinue
    foreach ($p in (Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" -ErrorAction SilentlyContinue)) {
        if ($svc1 -and $p.ProcessId -eq $svc1.ProcessId) { continue }
        Write-Log "beende laufende Zweitinstanz PID $($p.ProcessId)"
        Stop-Process -Id $p.ProcessId -Force -ErrorAction SilentlyContinue
    }
    Start-Sleep -Seconds 3
}

function Remove-Service2 {
    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $svc) { Write-Log "Dienst $ServiceName war nicht installiert"; return }
    if ($svc.Status -ne 'Stopped') {
        Stop-Service $ServiceName -Force -ErrorAction SilentlyContinue
        Start-Sleep -Seconds 3
    }
    & sc.exe delete $ServiceName | Out-Null
    Start-Sleep -Seconds 1
    Write-Log "alte Registrierung von $ServiceName entfernt"
}

function Set-LunaProfilePriority {
    # Ohne Prioritaet roamt Windows auf ein anderes gespeichertes Netz, wenn das Kamera-AP
    # (noch) fehlt - der Dienst verbindet dann in die falsche Wolke (gemessen 2026-11-29).
    foreach ($iface in @($AdapterLabel, 'WLAN 3')) {
        $profiles = & netsh wlan show profiles interface="$iface" 2>$null
        if (-not $profiles) { Write-Log "keine WLAN-Profile auf '$iface' sichtbar" 'WARN'; continue }
        $luna = ($profiles | Select-String -Pattern 'Luna' | ForEach-Object { ($_ -split ':', 2)[1].Trim() } |
                 Where-Object { $_ -and $_ -notmatch '^$' }) | Select-Object -First 1
        if (-not $luna) { Write-Log "kein Luna-Profil auf '$iface' - nach dem Paaren erneut ausfuehren" 'WARN'; continue }
        & netsh wlan set profileorder name="$luna" interface="$iface" priority=1 | Out-Null
        Write-Log "Prioritaet 1 fuer '$luna' auf '$iface'"
    }
}

Assert-Admin
Write-Log ('=== install-lunabridge2.ps1 gestartet (ifIndex {0}, Repo {1}) ===' -f $IfIndex, $RepoRoot)

if ($Uninstall) {
    Stop-OwnInstance
    Remove-Service2
    Write-Log '=== zweiter Dienst entfernt ==='
    exit 0
}

$exe = Join-Path $AppDir 'lunabridge-service.exe'
if (-not (Test-Path $exe)) { throw "Dienst-EXE fehlt: $exe (zuerst scripts\install-lunabridge.ps1 ausfuehren)" }
$ffmpeg = Join-Path $BinDir 'ffmpeg.exe'
if (-not (Test-Path $ffmpeg)) { throw "ffmpeg fehlt: $ffmpeg" }

# Die zweite MF-Kamera braucht ihren eigenen Quell-CLSID in der Registry. Die Media-Source
# registriert beide CLSIDs (Tabelle in native\LunaBridge.MediaSource\dllmain.cpp).
foreach ($c in @($VcamClsid, '{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}')) {
    if (Test-Path "HKLM:\SOFTWARE\Classes\CLSID\$c\InprocServer32") {
        Write-Log "Quell-CLSID registriert: $c"
    } else {
        throw "Quell-CLSID $c fehlt in HKLM - Media-Source zuerst mit regsvr32 registrieren (install-lunabridge.ps1)"
    }
}

Stop-OwnInstance
Remove-Service2

$binPath = '"{0}" --service --ip 192.168.42.1 --if-index {1} --ffmpeg "{2}" --ring {3} --control-pipe {4} --vcam-name "{5}" --vcam-clsid {6} --vcam-lifetime session --vcam-access all --log "{7}"' `
           -f $exe, $IfIndex, $ffmpeg, $Ring, $ControlPipe, $VcamFriendly, $VcamClsid, $ServiceLog

& sc.exe create $ServiceName binPath= $binPath start= auto obj= LocalSystem DisplayName= '"LunaBridge 2 (Insta360 Luna Ultra)"'
# sc.exe meldet Fehler nur ueber den Exitcode. Ohne diese Pruefung galt der Dienst als
# registriert, obwohl im SCM nichts stand (gemessen 2026-11-29: DisplayName mit Leerzeichen
# zerlegte sc, das Skript loggte "Dienst registriert" und lief in den 60-s-Timeout).
if ($LASTEXITCODE -ne 0) {
    Write-Log "sc create fehlgeschlagen (Exit $LASTEXITCODE) - Dienst NICHT registriert" 'FEHL'
    exit 1
}
& sc.exe description $ServiceName 'Zweite Luna-Ultra-Kamera (Adapter-gebunden per ifIndex). Liest TCP 6666, dekodiert nach NV12 und veroeffentlicht Global\LunaBridgeFrames2 fuer die MF-Kamera "LunaBridge 2".' | Out-Null
& sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/15000/restart/60000 | Out-Null
& sc.exe config $ServiceName start= delayed-auto | Out-Null   # erst nach dem Netz: die WLAN-Zuordnung braucht laenger als der Dienststart
Write-Log "Dienst registriert: $binPath"

Set-LunaProfilePriority

& sc.exe start $ServiceName | Out-Null
Write-Log 'Dienst gestartet - warte auf Verbindung ...'

$ok = $false
for ($i = 1; $i -le 12; $i++) {
    Start-Sleep -Seconds 5
    if (-not (Test-Path $ServiceLog)) { continue }
    $tail = Get-Content $ServiceLog -Tail 60 -ErrorAction SilentlyContinue
    $pin  = $tail | Select-String -Pattern "socket pinned: IP_UNICAST_IF=$IfIndex" | Select-Object -Last 1
    $vcam = $tail | Select-String -Pattern '\[vcam\].*laeuft' | Select-Object -Last 1
    $fps  = $tail | Select-String -Pattern 'decoded \d+,\d+ fps' | Select-Object -Last 1
    if ($pin) { Write-Log ("Log | " + $pin.Line.Trim()); $ok = $true }
    if ($vcam) { Write-Log ("Log | " + $vcam.Line.Trim()) }
    if ($fps) { Write-Log ("Log | " + $fps.Line.Trim()) }
    if ($ok -and $vcam) { break }
}

$svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if (-not $svc -or $svc.Status -ne 'Running') {
    Write-Log "Dienst laeuft NICHT (Status $($svc.Status))" 'FEHL'
    exit 1
}
Write-Log "Dienst ${ServiceName}: $($svc.Status), Starttyp $((Get-CimInstance Win32_Service -Filter "Name='$ServiceName'").StartMode)"

if (-not $ok) {
    Write-Log "keine 'socket pinned: IP_UNICAST_IF=$IfIndex'-Zeile im Log - laeuft die richtige Kamera?" 'WARN'
    Write-Log '=== mit Warnungen beendet ===' 'WARN'
    exit 1
}

Write-Log '=== zweiter Dienst laeuft (Autostart: delayed-auto) ==='
