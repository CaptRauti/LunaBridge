#Requires -Version 5.1
<#
.SYNOPSIS
  Installiert LunaBridge auf diesem PC: virtuelle Kamera (DirectShow + Media
  Foundation), Hintergrunddienst und Steuer-Client - ohne dass etwas gebaut
  werden muss. Alle Binaries liegen fertig im Ordner "payload".

.DESCRIPTION
  Der Installer ist idempotent (mehrfach ausfuehrbar) und macht genau das:

    1. prueft Windows-Version (Windows 10 2004+ = Build 19041), x64 und die
       Vollstaendigkeit des Payloads (inkl. SHA256 gegen checksums.sha256)
    2. stoppt einen laufenden Dienst und den Frame-Server-Host
    3. kopiert die Dateien nach C:\ProgramData\LunaBridge
       (app\ = Dienst, client\ = Steuer-Client, bin\ffmpeg.exe, .ax, MF-DLL)
    4. registriert beide Kamerapfade per regsvr32 + maschinenweite Filter-Schluessel
    5. legt den Dienst "LunaBridge" an (Autostart, Neustart bei Absturz) und startet ihn
    6. legt Verknuepfungen an und traegt sich in "Apps & Features" ein

  Alles wird nach <InstallDir>\install.log protokolliert.

.PARAMETER DryRun
  Prueft nur Payload, Hashes und Voraussetzungen und zeigt an, was getan wuerde.
  Braucht KEINE Administratorrechte und aendert nichts.

.PARAMETER Ip
  Adresse der Kamera im eigenen WLAN (Standard 192.168.42.1). Aendern laesst sie
  sich spaeter durch erneutes Ausfuehren mit -Ip.

.PARAMETER Uninstall
  Entfernt Dienst, Registrierungen und Verknuepfungen. Logs und Einstellungen
  bleiben liegen, ausser -Purge ist gesetzt.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1          # installieren
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -DryRun  # nur pruefen
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -Ip 192.168.42.2
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -Uninstall
#>
[CmdletBinding()]
param(
    [string]$InstallDir = 'C:\ProgramData\LunaBridge',
    [string]$Ip         = '192.168.42.1',
    [string]$VcamName   = 'LunaBridge',
    [switch]$Uninstall,
    [switch]$Purge,
    [switch]$DryRun,
    [switch]$NoShortcuts,
    [string]$LogPath
)

$ErrorActionPreference = 'Stop'

# --- Konstanten (identisch zur Entwickler-Installation im Repo) ---------------
$AppDir       = Join-Path $InstallDir 'app'
$ClientDir    = Join-Path $InstallDir 'client'
$BinDir       = Join-Path $InstallDir 'bin'
$PayloadRoot  = Join-Path $PSScriptRoot 'payload'

$ServiceName  = 'LunaBridge'
$DisplayName  = 'LunaBridge (Insta360 Luna Ultra)'
$OldTaskName  = 'LunaBridge_VCamSample'
$OldSpikeDir  = 'C:\ProgramData\VCamSpike'
$OldClsid     = '{3cad447d-f283-4af4-a3b2-6f5363309f52}'

$MediaSourceDll = 'LunaBridgeMediaSource.dll'
$VcamHostDll    = 'LunaBridgeVcamHost.dll'
$FilterAx       = 'lunabridge_virtualcam.ax'
$FilterFriendly = 'LunaBridge Virtual Camera'
$FilterClsid    = '{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}'
$MediaSourceClsid = '{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}'
$VcamCategoryClsid = '{860BB310-5D01-11d0-BD3B-00A0C911CE86}'   # VideoInputDeviceCategory

$UninstallKey = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\LunaBridge'

if (-not $LogPath) {
    $LogPath = if (Test-Path $InstallDir) { Join-Path $InstallDir 'install.log' }
               else { Join-Path $env:TEMP 'lunabridge-install.log' }
}

$script:Problems = 0

# --- Logging -------------------------------------------------------------------
function Write-Log {
    param([string]$Message, [string]$Level = 'INFO')
    $line = '{0} [{1,-5}] {2}' -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'), $Level, $Message
    Write-Host $line
    try { Add-Content -Path $LogPath -Value $line -ErrorAction Stop } catch { }
    if ($Level -eq 'FEHL') { $script:Problems++ }
}

function Assert-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    if (-not ([Security.Principal.WindowsPrincipal]$id).IsInRole(
              [Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw 'Dieser Schritt braucht Administratorrechte. Install.cmd startet sich selbst erhoeht - bitte die UAC-Abfrage bestaetigen.'
    }
}

function Test-RegistryKey([string]$Path) {
    # NICHT "Registry::" voranstellen - "HKLM:\..." loest PowerShell direkt auf.
    return Test-Path -Path $Path -ErrorAction SilentlyContinue
}

function Invoke-Regsvr32 {
    # regsvr32 ist GUI-Subsystem: $LASTEXITCODE bleibt $null, auch bei Erfolg.
    # Nur Start-Process -PassThru liefert den echten Exitcode.
    param([Parameter(Mandatory)][string]$Path, [switch]$Unregister)
    if (-not (Test-Path $Path)) { throw "regsvr32: Datei fehlt: $Path" }
    $argv = @()
    if ($Unregister) { $argv += '/u' }
    $argv += @('/s', $Path)
    # regsvr32 gibt 0 (ok) oder 3 (DllRegisterServer schlug fehl) zurueck.
    return (Start-Process regsvr32.exe -ArgumentList $argv -Wait -PassThru -NoNewWindow).ExitCode
}

# --- 1) Payload und Voraussetzungen -------------------------------------------
function Test-Payload {
    Write-Log '--- Payload ---'
    if (-not (Test-Path $PayloadRoot)) { throw "Payload-Ordner fehlt: $PayloadRoot" }

    $required = @(
        "app\lunabridge-service.exe",
        "app\$VcamHostDll",
        "app\LunaBridge.Core.dll",
        "client\LunaBridge.Client.exe",
        "bin\ffmpeg.exe",
        $FilterAx,
        $MediaSourceDll
    )
    foreach ($rel in $required) {
        $p = Join-Path $PayloadRoot $rel
        if (Test-Path $p) {
            Write-Log ("  ok    {0,-38} {1,10:N0} B" -f $rel, (Get-Item $p).Length)
        } else {
            Write-Log "  FEHLT $rel" 'FEHL'
        }
    }

    $sumFile = Join-Path $PayloadRoot 'checksums.sha256'
    if (Test-Path $sumFile) {
        $bad = 0
        foreach ($line in Get-Content $sumFile) {
            if ($line -notmatch '^([0-9a-fA-F]{64})\s+\*?(.+)$') { continue }
            $want = $Matches[1].ToLower(); $rel = $Matches[2].Trim()
            $file = Join-Path $PayloadRoot $rel
            if (-not (Test-Path $file)) { Write-Log "  Hash: Datei fehlt: $rel" 'FEHL'; $bad++; continue }
            $got = (Get-FileHash $file -Algorithm SHA256).Hash.ToLower()
            if ($got -ne $want) { Write-Log "  Hash stimmt nicht: $rel" 'FEHL'; $bad++ }
        }
        if ($bad -eq 0) { Write-Log '  alle SHA256 stimmen' } else { Write-Log "  $bad Hash-Abweichungen" 'FEHL' }
    } else {
        Write-Log '  checksums.sha256 fehlt (uebersprungen)' 'WARN'
    }
}

function Test-Prereqs {
    Write-Log '--- Voraussetzungen ---'

    if (-not [Environment]::Is64BitOperatingSystem) {
        throw 'LunaBridge gibt es nur fuer 64-bit-Windows.'
    }
    Write-Log '  Windows: x64 ok'

    $build = [int](Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion').CurrentBuildNumber
    Write-Log ("  Windows-Build: {0} ({1})" -f $build,
        (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion').DisplayVersion)
    if ($build -lt 19041) {
        throw "Windows 10 2004 (Build 19041) oder neuer noetig - gefunden: $build."
    }
    Write-Log '  Windows-Build ok (virtuelle Media-Foundation-Kamera verfuegbar)'

    # Bluetooth ist optional (nur fuer das Aufwecken/Pairen der Kamera), WLAN nicht.
    $bt = Get-Service -Name bthserv -ErrorAction SilentlyContinue
    if ($bt) { Write-Log "  Bluetooth-Dienst: $($bt.Status)" }
    else { Write-Log '  Bluetooth-Dienst nicht gefunden - Kamera-Aufwecken per BLE nicht moeglich (WLAN-Betrieb geht)' 'WARN' }
}

# --- 2) Altes wegraeumen -------------------------------------------------------
function Remove-LegacyInstall {
    Write-Log '--- Altlasten ---'

    $task = Get-ScheduledTask -TaskName $OldTaskName -ErrorAction SilentlyContinue
    if ($task) { Unregister-ScheduledTask -TaskName $OldTaskName -Confirm:$false; Write-Log "Task $OldTaskName entfernt" }
    else { Write-Log "Task $OldTaskName war nicht vorhanden" }

    $oldDll = Join-Path $OldSpikeDir 'VCamSampleSource.dll'
    if (Test-Path $oldDll) { Write-Log "alte Media-Source abgemeldet (exit=$(Invoke-Regsvr32 -Path $oldDll -Unregister))" }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$OldClsid") {
        Remove-Item -Path "HKLM:\SOFTWARE\Classes\CLSID\$OldClsid" -Recurse -Force
        Write-Log 'alte Media-Source-CLSID aus HKLM entfernt'
    }

    Get-Process -Name 'VCamSample' -ErrorAction SilentlyContinue | ForEach-Object {
        Stop-Process -Id $_.Id -Force; Write-Log "VCamSample.exe (PID $($_.Id)) beendet"
    }
}

function Stop-ExistingService {
    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $svc) { Write-Log "Dienst $ServiceName lief nicht"; return }
    if ($svc.Status -ne 'Stopped') {
        Stop-Service $ServiceName -Force
        $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(20))
        Write-Log "Dienst $ServiceName gestoppt"
    } else { Write-Log "Dienst $ServiceName war schon gestoppt" }

    Start-Sleep -Seconds 2
    Get-Process -Name 'lunabridge-service' -ErrorAction SilentlyContinue | ForEach-Object {
        Stop-Process -Id $_.Id -Force; Write-Log "haengender Dienstprozess PID $($_.Id) hart beendet" 'WARN'
    }
}

# --- 3) Dateien ---------------------------------------------------------------
function Copy-Payload {
    Write-Log '--- Dateien ---'
    New-Item -ItemType Directory -Force -Path $InstallDir, $AppDir, $ClientDir, $BinDir | Out-Null

    Copy-Item (Join-Path $PayloadRoot 'app\*')    $AppDir    -Recurse -Force
    Copy-Item (Join-Path $PayloadRoot 'client\*') $ClientDir -Recurse -Force
    Copy-Item (Join-Path $PayloadRoot 'bin\ffmpeg.exe') (Join-Path $BinDir 'ffmpeg.exe') -Force
    Copy-Item (Join-Path $PayloadRoot $FilterAx)       (Join-Path $InstallDir $FilterAx) -Force
    Copy-Item (Join-Path $PayloadRoot $MediaSourceDll) (Join-Path $InstallDir $MediaSourceDll) -Force

    foreach ($f in @($FilterAx, $MediaSourceDll)) {
        $dst = Join-Path $InstallDir $f
        Write-Log ("  {0,-30} {1,10:N0} B  sha256 {2}" -f $f, (Get-Item $dst).Length,
            (Get-FileHash $dst).Hash.Substring(0, 16))
    }
    Write-Log ("  app\  (Dienst)   {0,10:N0} B" -f (Get-ChildItem $AppDir -Recurse -File | Measure-Object Length -Sum).Sum)
    Write-Log ("  client\ (Client) {0,10:N0} B" -f (Get-ChildItem $ClientDir -Recurse -File | Measure-Object Length -Sum).Sum)

    # Der Frame Server laeuft als LocalService, der DirectShow-Host als angemeldeter
    # Benutzer - beide muessen die beiden DLLs laden koennen.
    foreach ($f in @($FilterAx, $MediaSourceDll)) {
        & icacls (Join-Path $InstallDir $f) /grant '*S-1-1-0:(RX)' | Out-Null
    }
    Write-Log '  ACL: Jeder:(RX) auf Filter und Media-Source'

    # Alte rotierende Filterkopien sind nach dem Neu-Registrieren tot.
    Get-ChildItem -Path $InstallDir -Filter 'lunabridge_virtualcam_r*.ax' -ErrorAction SilentlyContinue |
        ForEach-Object { Remove-Item $_.FullName -Force -ErrorAction SilentlyContinue }

    $verSrc = Join-Path $PayloadRoot 'VERSION'
    if (Test-Path $verSrc) {
        Copy-Item $verSrc (Join-Path $InstallDir 'VERSION') -Force
        Write-Log ("  Version: {0}" -f (Get-Content $verSrc -First 1))
    }
}

# --- 4) Registrieren ----------------------------------------------------------
function Write-FilterKeysMachineWide {
    # regsvr32 schreibt ueber HKEY_CLASSES_ROOT; je nach Token kann das in
    # HKCU\Software\Classes landen - die Kamera waere dann nur fuer einen Benutzer
    # sichtbar. Deshalb dieselben Werte zusaetzlich explizit nach HKLM.
    $ax      = Join-Path $InstallDir $FilterAx
    $base    = "HKLM\Software\Classes\CLSID\$FilterClsid"
    $catBase = "HKLM\Software\Classes\CLSID\$VcamCategoryClsid\Instance\$FilterClsid"
    $basePs  = "HKLM:\Software\Classes\CLSID\$FilterClsid"

    & reg.exe add $base /ve /d $FilterFriendly /f | Out-Null
    & reg.exe add "$base\InprocServer32" /ve /d $ax /f | Out-Null
    & reg.exe add "$base\InprocServer32" /v ThreadingModel /d 'Both' /f | Out-Null
    & reg.exe add $catBase /v CLSID /d $FilterClsid /f | Out-Null
    & reg.exe add $catBase /v FriendlyName /d $FilterFriendly /f | Out-Null
    & reg.exe add $catBase /v Merit /t REG_DWORD /d 0x00200000 /f | Out-Null

    if (-not (Test-RegistryKey "$basePs\InprocServer32")) {
        throw 'Filter-Schluessel konnten nicht nach HKLM geschrieben werden'
    }
    Write-Log "  Filter maschinenweit: $((Get-ItemProperty "$basePs\InprocServer32").'(default)')"
}

function Register-Endpoints {
    Write-Log '--- Registrierung ---'

    $ms = Join-Path $InstallDir $MediaSourceDll
    $code = Invoke-Regsvr32 -Path $ms
    if ($code -ne 0) { throw "regsvr32 (Media-Source) exit=$code" }
    if (-not (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid\InprocServer32")) {
        throw "Media-Source nicht registriert: HKLM\SOFTWARE\Classes\CLSID\$MediaSourceClsid fehlt"
    }
    Write-Log "  Media-Source registriert: $MediaSourceClsid"

    $ax = Join-Path $InstallDir $FilterAx
    $code = Invoke-Regsvr32 -Path $ax
    if ($code -ne 0) { throw "regsvr32 (DirectShow-Filter) exit=$code" }
    Write-FilterKeysMachineWide
    $registered = (Get-ItemProperty "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid\InprocServer32").'(default)'
    Write-Log "  DirectShow-Filter registriert: $FilterClsid -> $registered"
    if ($registered -ne $ax) { Write-Log "Filter zeigt auf '$registered' statt '$ax'" 'WARN' }
}

function Register-Service {
    Write-Log '--- Dienst ---'

    $exe = Join-Path $AppDir 'lunabridge-service.exe'
    if (-not (Test-Path $exe)) { throw "Dienst-EXE fehlt: $exe" }

    $existing = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($existing) {
        if ($existing.Status -ne 'Stopped') { Stop-Service $ServiceName -Force; Start-Sleep -Seconds 2 }
        & sc.exe delete $ServiceName | Out-Null
        Start-Sleep -Seconds 1
        Write-Log '  alte Dienstregistrierung entfernt'
    }

    # --vcam-access all: die Kamera muss in der Benutzersitzung sichtbar sein, nicht in
    # der LocalSystem-Sitzung. --vcam-lifetime session: die Kamera lebt, solange der
    # Dienst laeuft (er laeuft dauerhaft).
    $ffmpeg = Join-Path $BinDir 'ffmpeg.exe'
    $binPath = '"{0}" --service --ip {1} --ffmpeg "{2}" --vcam-name {3} --vcam-lifetime session --vcam-access all' `
               -f $exe, $Ip, $ffmpeg, $VcamName

    & sc.exe create $ServiceName binPath= $binPath start= auto obj= LocalSystem DisplayName= $DisplayName | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "sc create fehlgeschlagen (exit=$LASTEXITCODE) - laeuft das Skript erhoeht?" }
    & sc.exe description $ServiceName 'Liest den Luna-Ultra-Livestream (TCP 6666), dekodiert nach NV12 und veroeffentlicht den Ring Global\LunaBridgeFrames fuer den DirectShow-Filter und die Media-Foundation-Kamera.' | Out-Null
    & sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/15000/restart/60000 | Out-Null
    Write-Log "  Dienst angelegt: $binPath"

    Restart-FrameServerHost

    & sc.exe start $ServiceName | Out-Null
    Start-Sleep -Seconds 6
    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $svc -or $svc.Status -ne 'Running') { throw "Dienst laeuft nicht (Status: $($svc.Status))" }
    $proc = Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object -First 1
    if ($proc) {
        $owner = Invoke-CimMethod -InputObject $proc -MethodName GetOwner
        Write-Log ("  Dienst laeuft: PID {0}, Konto {1}\{2}, Sitzung {3}" -f
            $proc.ProcessId, $owner.Domain, $owner.User, $proc.SessionId)
    }
}

function Restart-FrameServerHost {
    # Der Host hat die Media-Source geladen; ohne Neustart bleibt die alte DLL im Prozess.
    $fs = Get-CimInstance Win32_Service -Filter "Name='FrameServer'" -ErrorAction SilentlyContinue
    if ($fs -and $fs.ProcessId -gt 0) {
        try {
            Stop-Process -Id $fs.ProcessId -Force
            Write-Log "  Frame-Server-Host (PID $($fs.ProcessId)) beendet - laedt die DLL beim naechsten Zugriff neu"
            Start-Sleep -Seconds 2
        } catch { Write-Log "  Frame-Server-Host-Stop fehlgeschlagen: $($_.Exception.Message)" 'WARN' }
    } else { Write-Log '  Frame-Server-Host lief nicht' }
}

# --- 5) Verknuepfungen und Apps-Eintrag ---------------------------------------
function New-Shortcuts {
    if ($NoShortcuts) { Write-Log '--- Verknuepfungen uebersprungen (-NoShortcuts) ---'; return }
    Write-Log '--- Verknuepfungen ---'

    $preferred = Join-Path $ClientDir 'LunaBridge.Client.exe'
    $clientExe = if (Test-Path $preferred) { Get-Item $preferred }
                 else {
                     Get-ChildItem -Path $ClientDir -Filter '*.exe' -ErrorAction SilentlyContinue |
                         Where-Object { $_.Name -notlike '*createdump*' } | Select-Object -First 1
                 }
    if (-not $clientExe) { Write-Log '  Client-EXE nicht gefunden - keine Verknuepfung' 'WARN'; return }

    $shell = New-Object -ComObject WScript.Shell
    $targets = @(
        (Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\LunaBridge.lnk'),
        (Join-Path $env:PUBLIC 'Desktop\LunaBridge.lnk')
    )
    foreach ($lnk in $targets) {
        $s = $shell.CreateShortcut($lnk)
        $s.TargetPath       = $clientExe.FullName
        $s.WorkingDirectory = $ClientDir
        $s.Description      = 'LunaBridge - Luna Ultra als Windows-Kamera'
        $s.Save()
        Write-Log "  $lnk"
    }
}

function Write-UninstallEntry {
    $ps = Join-Path $PSScriptRoot 'Install-LunaBridge.ps1'
    & reg.exe add $UninstallKey /ve /d 'LunaBridge' /f | Out-Null
    & reg.exe add $UninstallKey /v DisplayName /d 'LunaBridge (Insta360 Luna Ultra)' /f | Out-Null
    $ver = (Get-Content (Join-Path $PayloadRoot 'VERSION') -First 1 -ErrorAction SilentlyContinue)
    & reg.exe add $UninstallKey /v DisplayVersion /d "$ver" /f | Out-Null
    & reg.exe add $UninstallKey /v Publisher /d 'LunaBridge-Projekt' /f | Out-Null
    & reg.exe add $UninstallKey /v InstallLocation /d $InstallDir /f | Out-Null
    & reg.exe add $UninstallKey /v UninstallString /t REG_SZ /d "powershell.exe -ExecutionPolicy Bypass -File `"$ps`" -Uninstall" /f | Out-Null
    Write-Log 'in "Apps & Features" eingetragen'
}

# --- 6) Verifikation ----------------------------------------------------------
function Test-Installation {
    Write-Log '--- Verifikation ---'
    $ok = $true

    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($svc -and $svc.Status -eq 'Running') { Write-Log '  Dienst: laeuft' }
    else { Write-Log "  Dienst: NICHT in Ordnung ($($svc.Status))" 'FEHL'; $ok = $false }

    foreach ($pair in @(
        @{ Name = 'Media-Foundation-Kamera'; Key = "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid\InprocServer32" },
        @{ Name = 'DirectShow-Filter';       Key = "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid\InprocServer32" })) {
        if (Test-RegistryKey $pair.Key) { Write-Log "  $($pair.Name): registriert" }
        else { Write-Log "  $($pair.Name): FEHLT" 'FEHL'; $ok = $false }
    }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$OldClsid") { Write-Log '  alte VCamSample-CLSID: noch da' 'WARN' }
    else { Write-Log '  alte VCamSample-CLSID: entfernt' }
    if (Get-ScheduledTask -TaskName $OldTaskName -ErrorAction SilentlyContinue) { Write-Log "  Task ${OldTaskName}: noch da" 'WARN' }

    $log = Join-Path $InstallDir 'service.log'
    if (Test-Path $log) {
        $vcam = Get-Content $log -Tail 80 | Select-String -Pattern '\[vcam\]'
        if ($vcam) {
            $vcam | Select-Object -Last 3 | ForEach-Object { Write-Log ('  service.log | ' + $_.Line.Trim()) }
            if ($vcam | Select-String -Pattern 'WARNUNG') { Write-Log '  virtuelle Kamera meldet eine Warnung' 'WARN' }
        } else { Write-Log '  service.log: noch keine [vcam]-Zeile (Dienst startet evtl. noch)' 'WARN' }
    } else { Write-Log '  service.log fehlt noch' 'WARN' }

    Write-Log '--- So geht es weiter ---'
    Write-Log '  1. Kamera einschalten (eigenes WLAN "Luna Ultra ... OSC" am PC verbinden).'
    Write-Log '  2. LunaBridge-Client starten -> Status ansehen, ggf. Kamera aufwecken/paaren.'
    Write-Log '  3. In OBS/Zoom/Teams als Kamera waehlen:'
    Write-Log "     DirectShow  : \"$FilterFriendly\"   (OBS, ffmpeg, aeltere Win32-Apps)"
    Write-Log "     Media Found.: \"$VcamName (Windows virtuelle Kamera)\"   (Teams, Kamera-App, Chrome)"
    Write-Log '  Diagnose: scripts\check.ps1 bzw. <InstallDir>\service.log'

    return $ok
}

# --- Uninstall ----------------------------------------------------------------
function Invoke-Uninstall {
    Write-Log '--- Deinstallation ---'

    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($svc) {
        if ($svc.Status -ne 'Stopped') { Stop-Service $ServiceName -Force -ErrorAction SilentlyContinue; Start-Sleep -Seconds 2 }
        Get-Process -Name 'lunabridge-service' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
        & sc.exe delete $ServiceName | Out-Null
        Write-Log "  Dienst $ServiceName entfernt"
    } else { Write-Log "  Dienst $ServiceName war nicht installiert" }

    $ax = Join-Path $InstallDir $FilterAx
    if (Test-Path $ax) { Write-Log "  DirectShow-Filter abgemeldet (exit=$(Invoke-Regsvr32 -Path $ax -Unregister))" }
    $ms = Join-Path $InstallDir $MediaSourceDll
    if (Test-Path $ms) { Write-Log "  Media-Source abgemeldet (exit=$(Invoke-Regsvr32 -Path $ms -Unregister))" }

    foreach ($key in @("HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid",
                       "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid",
                       "HKLM:\SOFTWARE\Classes\CLSID\$VcamCategoryClsid\Instance\$FilterClsid",
                       $UninstallKey)) {
        if (Test-RegistryKey $key) { Remove-Item -Path $key -Recurse -Force; Write-Log "  $key entfernt" }
    }

    foreach ($lnk in @((Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\LunaBridge.lnk'),
                       (Join-Path $env:PUBLIC 'Desktop\LunaBridge.lnk'))) {
        if (Test-Path $lnk) { Remove-Item $lnk -Force; Write-Log "  $lnk entfernt" }
    }

    foreach ($dir in @($AppDir, $ClientDir)) {
        if (Test-Path $dir) { Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue; Write-Log "  $dir entfernt" }
    }

    if ($Purge -and (Test-Path $InstallDir)) {
        Remove-Item $InstallDir -Recurse -Force -ErrorAction SilentlyContinue
        Write-Log "  $InstallDir komplett entfernt (-Purge)"
    } else {
        Write-Log "  Logs/Einstellungen bleiben in $InstallDir (komplett weg mit -Purge)"
    }
    Write-Log '--- Deinstallation fertig ---'
}

# --- Ablauf -------------------------------------------------------------------
Write-Log ('=== Install-LunaBridge.ps1 (DryRun={0}, Uninstall={1}, Ip={2}) ===' -f $DryRun, $Uninstall, $Ip)
Write-Log "Protokoll: $LogPath"

if ($DryRun) {
    Write-Log '--- DryRun: es wird nichts geaendert ---'
    Test-Prereqs
    Test-Payload
    Write-Log ('geplantes Ziel:   {0}' -f $InstallDir)
    Write-Log ('geplanter Dienst: {0}  binPath: "{1}" --service --ip {2} --ffmpeg "{3}" --vcam-name {4} --vcam-lifetime session --vcam-access all' `
        -f $ServiceName, (Join-Path $AppDir 'lunabridge-service.exe'), $Ip, (Join-Path $BinDir 'ffmpeg.exe'), $VcamName)
    Write-Log ('geplante Registrierung: {0} und {1} (HKLM\SOFTWARE\Classes\CLSID)' -f $FilterClsid, $MediaSourceClsid)
    Write-Log ('Probleme: {0}' -f $script:Problems)
    if ($script:Problems -gt 0) { exit 1 }
    Write-Log '=== DryRun ok ==='
    exit 0
}

Assert-Admin

if ($Uninstall) { Invoke-Uninstall; exit 0 }

Test-Prereqs
Test-Payload
Stop-ExistingService
Remove-LegacyInstall
Copy-Payload
Register-Endpoints
Register-Service
New-Shortcuts
Write-UninstallEntry

$ok = Test-Installation
Write-Log ($(if ($ok) { '=== Installation erfolgreich ===' } else { '=== Installation mit Warnungen beendet ===' }))
if (-not $ok) { exit 1 }
