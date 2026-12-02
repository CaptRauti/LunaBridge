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
      --if-guid {e076d542-...}                 stabile Adapterbindung (s. u.)
      --ring LunaBridgeFrames2                 zweiter Frame-Ring
      --control-pipe lb-ctl-cam2               eigener Steuer-Pipe
      --vcam-name "LunaBridge 2"               MF-Kamera 2
      --vcam-clsid {9d4e7a22-...}              zweiter Quell-CLSID (Tabelle in dllmain.cpp)

  Beide Kameras sind 192.168.42.1 - die Bindung an den ADAPTER entscheidet,
  welche Kamera gemeint ist. Ohne Bindung waere das Roulette.

  Die Bindung hat zwei Haelften: --if-guid ist stabil (Interface-GUID des Adapters),
  --if-index ist nur der Rueckfall - Windows gibt demselben Adapter nach einem Reboot,
  einer Treiberneuinstallation oder einem USB-Umstecken eine NEUE Nummer (gemessen
  2026-12-02: derselbe Adapter ging von 39 auf 19). Kennt die vorhandene Installation
  nur --if-index, leitet dieses Skript die GUID daraus ab, solange der Adapter noch
  unter der Nummer laeuft.

  Ausserdem: WLAN-Profilprioritaet. Windows roamt sonst still auf ein anderes gespeichertes
  Netz, wenn das Kamera-AP (noch) nicht da ist - der Dienst verbindet dann ins Leere.

.PARAMETER Uninstall
  Entfernt den zweiten Dienst wieder (Dateien bleiben).

.PARAMETER IfIndex
  Adapter-Index der zweiten Kamera (Default 46 = WLAN 4). Nur der RUECKFALL der Bindung -
  die stabile Haelfte ist -IfGuid.

.PARAMETER IfGuid
  Interface-GUID desselben Adapters (z. B. e076d542-5cb9-4781-b498-a8702205fd78). Leer gelassen:
  das Skript uebernimmt die GUID der vorhandenen Installation bzw. leitet sie aus -IfIndex ab.

.PARAMETER WlanSsid
  SSID des Kamera-WLANs (z. B. "Luna Ultra XXXXXX.OSC"). Der Dienst versucht sie beim Start zu
  verbinden. Leer gelassen (Standard): das Skript leitet sie aus den gespeicherten Windows-Profilen
  ab - es nimmt das Luna-Profil, das NICHT das des ersten Dienstes ist. Bleibt dann mehr oder
  weniger als eines uebrig, wird nur gewarnt und der Dienst ohne den Schalter registriert (er kann
  sein WLAN dann nicht selbst nachziehen).

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File scripts\install-lunabridge2.ps1
  powershell -ExecutionPolicy Bypass -File scripts\install-lunabridge2.ps1 -WlanSsid 'Luna Ultra XXXXXX.OSC'
#>
[CmdletBinding()]
param(
    [switch]$Uninstall,
    [int]$IfIndex = 46,
    [string]$IfGuid = '',
    [string]$AdapterLabel = 'WLAN 4',
    [string]$WlanSsid = '',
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
    # ACHTUNG: hier stand bis 01.12.2026 "Select-Object -First 1" - das nahm einfach das ZUERST
    # gelistete Luna-Profil und setzte es auf BEIDEN Adaptern auf Prioritaet 1. Bei zwei Kameras
    # landete so das Netz der ERSTEN Kamera (9SVKRS) auf dem Adapter der zweiten (WLAN 4) und
    # umgekehrt - der zweite Dienst waere in die Wolke der ersten Kamera geraten, sobald beide
    # Kameras an sind. Richtig ist: dieses Geraet bekommt seine eigene SSID ($WlanSsid), das
    # andere Luna-Profil auf dem restlichen Adapter ist die weitere Kamera.
    foreach ($iface in @($AdapterLabel, 'WLAN 3')) {
        $profiles = & netsh wlan show profiles interface="$iface" 2>$null
        if (-not $profiles) { Write-Log "keine WLAN-Profile auf '$iface' sichtbar" 'WARN'; continue }
        $luna = @($profiles | Select-String -Pattern 'Luna' | ForEach-Object { ($_ -split ':', 2)[1].Trim() } |
                 Where-Object { $_ -and $_ -notmatch '^$' })
        if (-not $luna) { Write-Log "kein Luna-Profil auf '$iface' - nach dem Paaren erneut ausfuehren" 'WARN'; continue }

        if ($iface -eq $AdapterLabel -and $WlanSsid -and ($luna -contains $WlanSsid)) {
            $target = $WlanSsid
        }
        else {
            $rest = @($luna | Where-Object { $_ -ne $WlanSsid } | Select-Object -Unique)
            if ($rest.Count -ne 1) {
                Write-Log ("Prioritaet auf '$iface' unveraendert - Profil nicht eindeutig (Netz dieser Kamera: '$WlanSsid', sichtbar: $($luna -join ', '))") 'WARN'
                continue
            }
            $target = $rest[0]
        }

        $out = & netsh wlan set profileorder name="$target" interface="$iface" priority=1 2>&1
        if ($LASTEXITCODE -ne 0) {
            Write-Log ("Prioritaet auf '$iface' NICHT gesetzt: $($out -join ' ') - Installer als Administrator ausfuehren") 'WARN'
        }
        else {
            Write-Log "Prioritaet 1 fuer '$target' auf '$iface' (Netz dieser Kamera: '$WlanSsid')"
        }
    }
}

function Resolve-WlanSsid {
    # Die zweite Kamera hat eine ANDERE SSID als die erste. Ohne --wlan-ssid kann der Dienst sein
    # WLAN nicht selbst nachziehen: er meldet dann nur "zwei Kamera-Profile gespeichert, bitte
    # --wlan-ssid angeben" und laesst den Adapter stehen (gemessen 2026-12-01 - die Dienste
    # LunaBridge und LunaBridge2 liefen BEIDE ohne den Schalter, das WLAN hing nur an der
    # Handverbindung von damals).
    # Beim Installieren ist die Zuordnung eindeutig: die SSID, die auf DIESEM Adapter ($AdapterLabel)
    # gerade verbunden ist. Nur wenn das nicht geht, wird ausgeschlossen (Profil minus die Netze der
    # anderen verbundenen Adapter); bleibt dann nicht genau eines uebrig, wird nur gewarnt.
    if ($WlanSsid) { return $WlanSsid }

    $status = @{}
    $current = ''
    foreach ($line in (& netsh wlan show interfaces)) {
        if ($line -match '^\s*Name\s*:\s*(.+)$')   { $current = $Matches[1].Trim(); continue }
        if (-not $current)                         { continue }
        if ($line -match '^\s*Status\s*:\s*(.+)$') { $status["$current|status"] = $Matches[1].Trim(); continue }
        if ($line -match '^\s*SSID\s*:\s*(.+)$')   { $status["$current|ssid"]   = $Matches[1].Trim(); continue }
    }

    $here = $status["$AdapterLabel|ssid"]
    $hereStatus = $status["$AdapterLabel|status"]
    if ($here -and $here -like 'Luna*' -and $hereStatus -match 'Verbunden|Connected') {
        Write-Log "SSID auf '$AdapterLabel' erkannt: '$here'"
        return $here
    }

    $profiles = & netsh wlan show profiles interface="$AdapterLabel" 2>$null
    $luna = @($profiles | Select-String -Pattern 'Luna' |
              ForEach-Object { ($_ -split ':', 2)[1].Trim() } | Where-Object { $_ })
    $otherNets = @($status.Keys | Where-Object { $_ -like '*|ssid' } |
                   ForEach-Object { $status[$_] } | Where-Object { $_ })
    $others = @($luna | Where-Object { $otherNets -notcontains $_ } | Select-Object -Unique)
    if ($others.Count -eq 1) {
        Write-Log "'$AdapterLabel' ist nicht verbunden - SSID aus den Profilen abgeleitet: '$($others[0])'"
        return $others[0]
    }

    Write-Log ("SSID nicht eindeutig ableitbar ('$AdapterLabel' SSID '$here', Status '$hereStatus', gespeicherte Luna-Profile: $($luna -join ', ')) - bitte -WlanSsid angeben") 'WARN'
    return ''
}

function Get-AdapterGuidForIndex([int]$index) {
    # Interface-GUID zu einer ifIndex (Get-NetAdapter); '' wenn das Modul oder der Adapter fehlt.
    if ($index -le 0) { return '' }
    try {
        $adapter = Get-NetAdapter -ErrorAction Stop | Where-Object { $_.ifIndex -eq $index } | Select-Object -First 1
        if ($adapter) { return ([string]$adapter.InterfaceGuid).Trim('{', '}') }
    } catch { }
    return ''
}

function Resolve-IfGuid {
    # Stabile Haelfte der Adapterbindung (siehe Kopfkommentar): -IfGuid schlaegt alles, sonst wird die
    # GUID der vorhandenen Installation uebernommen, sonst aus -IfIndex abgeleitet.
    if ($IfGuid) { return ([string]$IfGuid).Trim('{', '}') }
    $oldBin = (Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName" -Name ImagePath -ErrorAction SilentlyContinue).ImagePath
    if ($oldBin -match '--if-guid\s+"?\{?([0-9a-fA-F-]{36})\}?"?') {
        Write-Log ("Adapterbindung uebernommen: --if-guid {$($Matches[1])} (aus der vorhandenen Installation)")
        return $Matches[1]
    }
    $derived = Get-AdapterGuidForIndex $IfIndex
    if ($derived) { Write-Log "Adapterbindung umgestellt: ifIndex $IfIndex -> --if-guid {$derived} (stabil ueber Reboots)" }
    else { Write-Log "Adapterbindung bleibt bei --if-index $IfIndex - kein Adapter unter dieser Nummer, --if-guid nicht ableitbar" 'WARN' }
    return $derived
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

$WlanSsid = Resolve-WlanSsid
$wlanArg = if ($WlanSsid) { ' --wlan-ssid "{0}"' -f $WlanSsid } else { '' }
# --if-guid neben --if-index: die GUID bindet (stabil ueber Reboots), der Index bleibt als Rueckfall.
$IfGuidResolved = Resolve-IfGuid
$guidArg = if ($IfGuidResolved) { ' --if-guid "{0}"' -f $IfGuidResolved } else { '' }
$binPath = '"{0}" --service --ip 192.168.42.1 --if-index {1}{2}{3} --ffmpeg "{4}" --ring {5} --control-pipe {6} --vcam-name "{7}" --vcam-clsid {8} --vcam-lifetime session --vcam-access all --log "{9}"' `
           -f $exe, $IfIndex, $guidArg, $wlanArg, $ffmpeg, $Ring, $ControlPipe, $VcamFriendly, $VcamClsid, $ServiceLog

# sc.exe kann diesen binPath nicht anlegen: er enthaelt den Anzeigenamen der zweiten MF-Kamera
# in Anfuehrungszeichen (`--vcam-name "LunaBridge 2"`), und die von PowerShell erzeugte Quotierung
# laesst sc.exe mit Exit 1639 ("ungueltige Argumente") abbrechen - der Dienst stand deshalb NIE im
# SCM, obwohl das Skript "Dienst registriert" loggte (gemessen 2026-11-29 und erneut 2026-11-30;
# der Dienst der ersten Kamera hat keinen Namen mit Leerzeichen und geht mit sc.exe durch).
# New-Service schreibt den Pfad ohne Parser dazwischen.
New-Service -Name $ServiceName -BinaryPathName $binPath `
            -DisplayName 'LunaBridge 2 (Insta360 Luna Ultra)' -StartupType Automatic -ErrorAction Stop
Start-Sleep -Seconds 1
if (-not (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue)) {
    Write-Log 'Dienst wurde nicht angelegt - Abbruch' 'FEHL'
    exit 1
}
Write-Log ("Dienst registriert: {0}" -f (Get-CimInstance Win32_Service -Filter ("Name='{0}'" -f $ServiceName)).PathName)

& sc.exe description $ServiceName 'Zweite Luna-Ultra-Kamera (Adapter-gebunden per ifIndex). Liest TCP 6666, dekodiert nach NV12 und veroeffentlicht Global\LunaBridgeFrames2 fuer die MF-Kamera "LunaBridge 2".' | Out-Null
& sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/15000/restart/60000 | Out-Null
& sc.exe config $ServiceName start= delayed-auto | Out-Null   # erst nach dem Netz: die WLAN-Zuordnung braucht laenger als der Dienststart

# Start-Recht (RP) fuer angemeldete Benutzer - wie beim Dienst der ersten Kamera, damit die
# Oberflaeche starten kann, ohne dass jemand erhoeht nachklickt.
$sddl2 = ((& sc.exe sdshow $ServiceName) | Where-Object { $_ -match '\S' } | Select-Object -First 1)
if ($sddl2) { $sddl2 = $sddl2.Trim() }
if ($sddl2 -and $sddl2 -notmatch '\(A;;RP;;;IU\)') {
    $dacl2 = if ($sddl2 -match 'S:') { $sddl2.Substring(0, $sddl2.IndexOf('S:')) } else { $sddl2 }
    & sc.exe sdset $ServiceName ($dacl2 + '(A;;RP;;;IU)') | Out-Null
    Write-Log ("DACL jetzt: {0}" -f (((& sc.exe sdshow $ServiceName) | Where-Object { $_ -match '\S' } | Select-Object -First 1)))
}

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
