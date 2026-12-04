#Requires -Version 5.1
<#
.SYNOPSIS
  Installiert LunaBridge vollstaendig: beide virtuellen Kamera-Endpunkte und den Dienst.

.DESCRIPTION
  LunaBridge stellt zwei Endpunkte bereit, die denselben Frame-Ring
  (Global\LunaBridgeFrames) lesen:

    1. DirectShow-Filter  "LunaBridge Virtual Camera"  -> OBS, ffmpeg, Zoom, ...
    2. Media-Foundation-Kamera "LunaBridge"            -> Teams, Windows-Kamera-App, ...

  Beide werden hier registriert. Den MF-Endpunkt WIRT der Dienst selbst
  (LunaBridgeVcamHost.dll im Dienstprozess): MFVirtualCameraLifetime_Session bindet
  die Kamera an den erzeugenden Prozess, und der Dienst laeuft dauerhaft als
  LocalSystem - damit braucht es keine separate VCamSample.exe mehr, und
  LocalSystem hat zugleich SeCreateGlobalPrivilege fuer den globalen Ring.

  Das Skript ist idempotent und raeumt die alte VCamSample-Installation weg
  (Task LunaBridge_VCamSample, HKLM-Registrierung der alten Media-Source).

.PARAMETER SkipBuild
  Ueberspringt das Bauen von nativem Code und .NET-Projekt.

.PARAMETER Uninstall
  Entfernt Dienst, Registrierungen und deployte Dateien.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File scripts\install-lunabridge.ps1
  powershell -ExecutionPolicy Bypass -File scripts\install-lunabridge.ps1 -Uninstall

.NOTES
  Muss ERHOEHT laufen (HKLM/ HKCR-Registrierung, Dienst, Frame-Server-Host).
#>
[CmdletBinding()]
param(
    [switch]$SkipBuild,
    [switch]$Uninstall,
    [string]$WlanSsid = '',
    [string]$RepoRoot = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'

# --- Konstanten ---------------------------------------------------------------
$InstallDir   = 'C:\ProgramData\LunaBridge'
$AppDir       = Join-Path $InstallDir 'app'
$BinDir       = Join-Path $InstallDir 'bin'
$LogPath      = Join-Path $InstallDir 'install.log'

$ServiceName  = 'LunaBridge'
$OldTaskName  = 'LunaBridge_VCamSample'
$OldSpikeDir  = 'C:\ProgramData\VCamSpike'

$MediaSourceDll = 'LunaBridgeMediaSource.dll'
$VcamHostDll    = 'LunaBridgeVcamHost.dll'
$FilterAx       = 'lunabridge_virtualcam.ax'   # kanonischer Zielname; der Build rotiert nur im Repo
$FilterFriendly = 'LunaBridge Virtual Camera'
$FilterClsid    = '{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}'

$MediaSourceClsid = '{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}'
$VcamFriendly     = 'LunaBridge'

$MsBuild = 'C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe'

# --- Logging ------------------------------------------------------------------
New-Item -ItemType Directory -Force -Path $InstallDir, $AppDir, $BinDir | Out-Null

function Write-Log {
    param([string]$Message, [string]$Level = 'INFO')
    $line = '{0} [{1,-5}] {2}' -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'), $Level, $Message
    Write-Host $line
    Add-Content -Path $LogPath -Value $line
}

function Assert-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    $isAdmin = ([Security.Principal.WindowsPrincipal]$id).IsInRole(
        [Security.Principal.WindowsBuiltInRole]::Administrator)
    if (-not $isAdmin) {
        throw 'Dieses Skript braucht erhoehte Rechte. Bitte PowerShell als Administrator starten.'
    }
}

function Test-RegistryKey([string]$Path) {
    # NICHT "Registry::" voranstellen: das ergaebe "Registry::HKLM:\..." und ist ungueltig,
    # Test-Path liefert dann immer $false. "HKLM:\..." und "HKCR:\..." loest PowerShell
    # direkt ueber den Registry-Provider auf.
    return Test-Path -Path $Path -ErrorAction SilentlyContinue
}

function Invoke-Regsvr32 {
    <#
      regsvr32 ist eine GUI-Subsystem-Anwendung: PowerShell setzt $LASTEXITCODE dafuer NICHT
      (er bleibt $null), ein Vergleich wie "$LASTEXITCODE -ne 0" schlaegt also immer fehl -
      auch bei Erfolg. Start-Process -PassThru liefert den echten Exitcode.
    #>
    param(
        [Parameter(Mandatory)][string]$Path,
        [switch]$Unregister
    )
    if (-not (Test-Path $Path)) { throw "regsvr32: Datei fehlt: $Path" }
    $argv = @()
    if ($Unregister) { $argv += '/u' }
    $argv += @('/s', $Path)
    $p = Start-Process regsvr32.exe -ArgumentList $argv -Wait -PassThru -NoNewWindow
    return $p.ExitCode
}

# --- Deinstallation -----------------------------------------------------------
function Invoke-Uninstall {
    Write-Log '--- Deinstallation ---'

    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($svc) {
        if ($svc.Status -ne 'Stopped') {
            Stop-Service $ServiceName -Force -ErrorAction SilentlyContinue
            Start-Sleep -Seconds 2
        }
        & sc.exe delete $ServiceName | Out-Null
        Write-Log "Dienst $ServiceName entfernt"
    } else {
        Write-Log "Dienst $ServiceName war nicht installiert"
    }

    # Virtuelle Kamera aus der systemweiten Registrierung austragen. Der Dienst meldet sie
    # beim Stopp absichtlich NICHT mehr ab (sonst verliert OBS beim Dienst-Neustart seinen
    # Pin), deshalb passiert das hier — vor dem Abmelden der Media-Source-CLSID, denn zum
    # Entfernen braucht MFCreateVirtualCamera die noch registrierte Source.
    $vcamHost = Join-Path $AppDir $VcamHostDll
    if (Test-Path $vcamHost) {
        try {
            Add-Type -Namespace LunaBridgeUninstall -Name Vcam -MemberDefinition @'
[DllImport("LunaBridgeVcamHost.dll", CharSet=CharSet.Unicode, CallingConvention=CallingConvention.StdCall)]
public static extern int LunaBridgeVcamStart(string n, string s, int l, int a);
[DllImport("LunaBridgeVcamHost.dll", CallingConvention=CallingConvention.StdCall)]
public static extern int LunaBridgeVcamStop();
'@ -ErrorAction Stop
            Push-Location $AppDir
            try {
                # Start holt ein Handle auf die bestehende Kamera (kein Duplikat) ...
                $hrStart = [LunaBridgeUninstall.Vcam]::LunaBridgeVcamStart($VcamFriendly, $MediaSourceClsid, 1, 1)
                # ... Stop traegt sie aus der systemweiten Registrierung aus.
                $hrRemove = [LunaBridgeUninstall.Vcam]::LunaBridgeVcamStop()
            } finally { Pop-Location }
            Write-Log ("virtuelle Kamera abgemeldet (Start=0x{0:X8}, Remove=0x{1:X8})" -f $hrStart, $hrRemove)
        } catch {
            Write-Log "virtuelle Kamera konnte nicht abgemeldet werden: $_" 'WARN'
        }
    }

    $ax = Join-Path $InstallDir $FilterAx
    if (Test-Path $ax) {
        Write-Log "DirectShow-Filter abgemeldet (exit=$(Invoke-Regsvr32 -Path $ax -Unregister))"
    }

    $ms = Join-Path $InstallDir $MediaSourceDll
    if (Test-Path $ms) {
        Write-Log "Media-Source abgemeldet (exit=$(Invoke-Regsvr32 -Path $ms -Unregister))"
    }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid") {
        Remove-Item -Path "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid" -Recurse -Force
        Write-Log 'verwaister Media-Source-CLSID aus HKLM entfernt'
    }

    Write-Log 'Dateien bleiben liegen (Logs/Config). Zum Entfernen: Remove-Item -Recurse C:\ProgramData\LunaBridge'
    Write-Log '--- Deinstallation fertig ---'
}

# --- Build --------------------------------------------------------------------
function Invoke-Build {
    Write-Log '--- Build ---'

    if (-not (Test-Path $MsBuild)) {
        throw "MSBuild nicht gefunden: $MsBuild"
    }

    foreach ($proj in @(
        'native\LunaBridge.MediaSource\LunaBridgeMediaSource.vcxproj',
        'native\LunaBridge.VcamHost\LunaBridgeVcamHost.vcxproj')) {
        $full = Join-Path $RepoRoot $proj
        Write-Log "baue $proj"
        & $MsBuild $full -p:Configuration=Release -p:Platform=x64 -m -v:minimal -nologo
        if ($LASTEXITCODE -ne 0) { throw "MSBuild fehlgeschlagen fuer $proj (exit=$LASTEXITCODE)" }
    }

    Write-Log 'publiziere LunaBridge.Service'
    Push-Location $RepoRoot
    try {
        & dotnet publish 'src\LunaBridge.Service\LunaBridge.Service.csproj' -c Release -o $AppDir --nologo -v minimal
        if ($LASTEXITCODE -ne 0) { throw "dotnet publish fehlgeschlagen (exit=$LASTEXITCODE)" }
    } finally {
        Pop-Location
    }

    Write-Log 'Build fertig'
}

# --- Alte Installation aufraeumen ---------------------------------------------
function Remove-LegacyInstall {
    Write-Log '--- Altlasten (VCamSample) ---'

    $task = Get-ScheduledTask -TaskName $OldTaskName -ErrorAction SilentlyContinue
    if ($task) {
        Unregister-ScheduledTask -TaskName $OldTaskName -Confirm:$false
        Write-Log "Task $OldTaskName entfernt"
    } else {
        Write-Log "Task $OldTaskName war nicht vorhanden"
    }

    $oldDll = Join-Path $OldSpikeDir 'VCamSampleSource.dll'
    if (Test-Path $oldDll) {
        Write-Log "alte Media-Source abgemeldet (exit=$(Invoke-Regsvr32 -Path $oldDll -Unregister))"
    }

    # Die alte CLSID kann auch dann noch in HKLM stehen, wenn die DLL schon weg ist.
    $oldClsid = '{3cad447d-f283-4af4-a3b2-6f5363309f52}'
    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$oldClsid") {
        Remove-Item -Path "HKLM:\SOFTWARE\Classes\CLSID\$oldClsid" -Recurse -Force
        Write-Log 'alte Media-Source-CLSID aus HKLM entfernt'
    }

    # Laufende VCamSample.exe beenden - sie wuerde die alte Kamera weiter anbieten.
    Get-Process -Name 'VCamSample' -ErrorAction SilentlyContinue | ForEach-Object {
        Stop-Process -Id $_.Id -Force
        Write-Log "VCamSample.exe (PID $($_.Id)) beendet"
    }
}

# --- Laufenden Dienst anhalten -------------------------------------------------
function Stop-ExistingService {
    # Muss VOR Build und Copy-Payload laufen: der laufende Dienst haelt
    # lunabridge-service.dll und LunaBridge.Core.dll in app\ gesperrt, sonst
    # scheitert dotnet publish mit MSB3027 ("being used by another process").
    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $svc) {
        Write-Log "Dienst $ServiceName lief nicht"
        return
    }
    if ($svc.Status -ne 'Stopped') {
        Stop-Service $ServiceName -Force
        $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(20))
        Write-Log "Dienst $ServiceName gestoppt"
    } else {
        Write-Log "Dienst $ServiceName war schon gestoppt"
    }

    # Der Dienstprozess raeumt die Kamera beim Herunterfahren selbst ab (VirtualCameraHost.Dispose).
    # Falls er haengt, bliebe die MF-Kamera registriert - dann hart nachfassen.
    Start-Sleep -Seconds 2
    $left = Get-Process -Name 'lunabridge-service' -ErrorAction SilentlyContinue
    if ($left) {
        $left | ForEach-Object {
            Stop-Process -Id $_.Id -Force
            Write-Log "haengender Dienstprozess PID $($_.Id) hart beendet" 'WARN'
        }
    }
}

# --- Dateien deployen ---------------------------------------------------------
function Copy-Payload {
    Write-Log '--- Dateien ---'

    # Der Filter-Build rotiert den Dateinamen (lunabridge_virtualcam_rN.ax), sobald eine
    # geladene .ax die alte Datei sperrt. Im Ziel gibt es deshalb EINEN kanonischen Namen -
    # die COM-Registrierung zeigt darauf und bleibt ueber Rebuilds stabil.
    $filterSrc = Get-ChildItem -Path (Join-Path $RepoRoot 'native\LunaBridge.VirtualCam\build') `
                    -Filter 'lunabridge_virtualcam*.ax' -ErrorAction SilentlyContinue |
                 Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $filterSrc) {
        throw 'DirectShow-Filter (.ax) nicht gefunden - zuerst native\LunaBridge.VirtualCam\build.bat ausfuehren'
    }
    Write-Log ("DirectShow-Filter: neueste .ax = {0} (Stand {1})" -f
        $filterSrc.Name, $filterSrc.LastWriteTime.ToString('yyyy-MM-dd HH:mm'))

    $pairs = @(
        @{ Src = Join-Path $RepoRoot "native\LunaBridge.MediaSource\x64\Release\$MediaSourceDll"; Dst = Join-Path $InstallDir $MediaSourceDll; Acl = $true  },
        @{ Src = Join-Path $RepoRoot "native\LunaBridge.VcamHost\x64\Release\$VcamHostDll";       Dst = Join-Path $AppDir $VcamHostDll;       Acl = $false },
        @{ Src = $filterSrc.FullName;                                                                Dst = Join-Path $InstallDir $FilterAx;      Acl = $true  }
    )

    foreach ($p in $pairs) {
        if (-not (Test-Path $p.Src)) { throw "Quelle fehlt: $($p.Src)" }
        Copy-Item $p.Src $p.Dst -Force
        $hSrc = (Get-FileHash $p.Src).Hash
        $hDst = (Get-FileHash $p.Dst).Hash
        Write-Log ("{0} -> {1} ({2} B, Gleichstand={3})" -f
            (Split-Path -Leaf $p.Src), $p.Dst, (Get-Item $p.Dst).Length, ($hSrc -eq $hDst))
        if ($hSrc -ne $hDst) { throw "Kopie ungleich fuer $($p.Dst)" }
    }

    # Der Frame Server laeuft als NT AUTHORITY\LocalService und der DirectShow-Host
    # als der angemeldete Benutzer - beide muessen die DLLs laden koennen.
    foreach ($f in @((Join-Path $InstallDir $MediaSourceDll), (Join-Path $InstallDir $FilterAx))) {
        & icacls $f /grant '*S-1-1-0:(RX)' | Out-Null
    }
    Write-Log 'ACL: Jeder:(RX) auf Media-Source und Filter gesetzt'

    # Frueher lag der Filter unter rotierenden Namen (lunabridge_virtualcam_rN.ax) im
    # Zielverzeichnis; die alte COM-Registrierung kann noch darauf zeigen. Nach dem
    # Neu-Registrieren sind diese Kopien tot und nur noch verwirrend.
    Get-ChildItem -Path $InstallDir -Filter 'lunabridge_virtualcam_r*.ax' -ErrorAction SilentlyContinue |
        ForEach-Object {
            Remove-Item $_.FullName -Force -ErrorAction SilentlyContinue
            if (-not (Test-Path $_.FullName)) { Write-Log "alte Filter-Kopie entfernt: $($_.Name)" }
        }

    # ffmpeg: LocalSystem sieht den Benutzer-PATH nicht.
    $ffDst = Join-Path $BinDir 'ffmpeg.exe'
    if (-not (Test-Path $ffDst)) {
        $ffSrc = Get-ChildItem -Path "$env:LOCALAPPDATA\Microsoft\WinGet\Packages" -Recurse `
                    -Filter 'ffmpeg.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($ffSrc) {
            Copy-Item $ffSrc.FullName $ffDst -Force
            Write-Log "ffmpeg -> $ffDst"
        } else {
            Write-Log 'WARNUNG: ffmpeg.exe nicht gefunden - Dienst braucht --ffmpeg <pfad>' 'WARN'
        }
    } else {
        Write-Log "ffmpeg schon vorhanden: $ffDst"
    }
}

# --- Registrieren -------------------------------------------------------------
function Register-Endpoints {
    Write-Log '--- Registrierung ---'

    # 1) Media Foundation: in-proc COM-Server in HKLM (der Frame Server laeuft in Sitzung 0).
    $ms = Join-Path $InstallDir $MediaSourceDll
    $code = Invoke-Regsvr32 -Path $ms
    if ($code -ne 0) { throw "regsvr32 (Media-Source) exit=$code" }
    if (-not (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid\InprocServer32")) {
        throw "Media-Source wurde nicht registriert: HKLM\SOFTWARE\Classes\CLSID\$MediaSourceClsid fehlt"
    }
    Write-Log "Media-Source registriert: $MediaSourceClsid -> $ms"

    # 2) DirectShow-Filter: HKCR + FilterMapper2 (VideoInputDeviceCategory).
    $ax = Join-Path $InstallDir $FilterAx
    $code = Invoke-Regsvr32 -Path $ax
    if ($code -ne 0) { throw "regsvr32 (DirectShow-Filter) exit=$code" }
    Write-FilterKeysMachineWide
    if (-not (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid\InprocServer32")) {
        throw "DirectShow-Filter wurde nicht registriert: HKCR\CLSID\$FilterClsid fehlt"
    }
    $registered = (Get-ItemProperty "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid\InprocServer32").'(default)'
    Write-Log "DirectShow-Filter registriert: $FilterClsid -> $registered"
    if ($registered -ne $ax) {
        Write-Log "WARNUNG: Filter zeigt auf '$registered' statt auf '$ax' - alte Registrierung?" 'WARN'
    }
}

function Write-FilterKeysMachineWide {
    # regsvr32 schreibt ueber HKEY_CLASSES_ROOT. Wohin das faellt, haengt vom Token ab -
    # in dieser Umgebung landet es in HKCU\Software\Classes, die Kamera waere also nur
    # fuer einen Benutzer sichtbar. Deshalb werden die Schluessel zusaetzlich explizit
    # maschinenweit gesetzt (dieselben Werte, die register-user.bat fuer HKCU schreibt).
    $ax      = Join-Path $InstallDir $FilterAx
    $cat     = '{860BB310-5D01-11d0-BD3B-00A0C911CE86}'   # CLSID_VideoInputDeviceCategory
    # reg.exe erwartet "HKLM\..." (ohne Doppelpunkt), Test-Path dagegen "HKLM:\...".
    $base    = "HKLM\Software\Classes\CLSID\$FilterClsid"
    $catBase = "HKLM\Software\Classes\CLSID\$cat\Instance\$FilterClsid"
    $basePs  = "HKLM:\Software\Classes\CLSID\$FilterClsid"

    & reg.exe add $base /ve /d $FilterFriendly /f | Out-Null
    & reg.exe add "$base\InprocServer32" /ve /d $ax /f | Out-Null
    & reg.exe add "$base\InprocServer32" /v ThreadingModel /d 'Both' /f | Out-Null
    & reg.exe add $catBase /v CLSID /d $FilterClsid /f | Out-Null
    & reg.exe add $catBase /v FriendlyName /d $FilterFriendly /f | Out-Null
    & reg.exe add $catBase /v Merit /t REG_DWORD /d 0x00200000 /f | Out-Null

    if (Test-RegistryKey "$basePs\InprocServer32") {
        Write-Log "Filter-Schluessel maschinenweit gesetzt: $((Get-ItemProperty "$basePs\InprocServer32").'(default)')"
    } else {
        throw "Filter-Schluessel konnten nicht nach HKLM geschrieben werden"
    }
}

function Restart-FrameServerHost {
    # Der Host hat die Media-Source geladen; ohne Neustart bleibt die alte DLL im Prozess.
    $fs = Get-CimInstance Win32_Service -Filter "Name='FrameServer'" -ErrorAction SilentlyContinue
    if ($fs -and $fs.ProcessId -gt 0) {
        try {
            Stop-Process -Id $fs.ProcessId -Force
            Write-Log "Frame-Server-Host (PID $($fs.ProcessId)) beendet - laedt die DLL beim naechsten Zugriff neu"
            Start-Sleep -Seconds 2
        } catch {
            Write-Log "Frame-Server-Host-Stop fehlgeschlagen: $($_.Exception.Message)" 'WARN'
        }
    } else {
        Write-Log 'Frame-Server-Host lief nicht'
    }
}

function Register-Service {
    Write-Log '--- Dienst ---'

    $exe = Join-Path $AppDir 'lunabridge-service.exe'
    if (-not (Test-Path $exe)) { throw "Dienst-EXE fehlt: $exe" }

    $existing = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($existing) {
        if ($existing.Status -ne 'Stopped') {
            Stop-Service $ServiceName -Force
            Start-Sleep -Seconds 2
        }
        & sc.exe delete $ServiceName | Out-Null
        Start-Sleep -Seconds 1
        Write-Log 'alte Dienstregistrierung entfernt'
    }

    # --vcam-access all + --vcam-lifetime system: die Kamera ist in jeder Benutzersitzung
    # sichtbar (nicht nur in der LocalSystem-Sitzung des Dienstes) und bleibt registriert,
    # wenn der Dienst neue startet. Mit 'session' stirbt das Geraet unter laufendem OBS
    # und OBS friert auf dem letzten Bild ein. Abgemeldet wird sie bei der Deinstallation.
    $ffmpeg = Join-Path $BinDir 'ffmpeg.exe'
    # WLAN-Ziel: der Dienst verbindet dieses Netz beim Start selbst (Details: docs\BEDIENUNGSANLEITUNG.md).
    $wlanArg = if ($WlanSsid) { ' --wlan-ssid "{0}"' -f $WlanSsid } else { '' }
    $binPath = '"{0}" --service --ip 192.168.42.1 --ffmpeg "{1}" --vcam-name {2} --vcam-lifetime system --vcam-access all{3}' `
                -f $exe, $ffmpeg, $VcamFriendly, $wlanArg

    # sc.exe legt einen binPath mit eigenen Anfuehrungszeichen nicht an: die von PowerShell erzeugte
    # Quotierung laesst sc.exe mit Exit 1639 abbrechen, sobald --wlan-ssid ein Ziel mit Leerzeichen
    # traegt - der Dienst stand danach NIE im SCM, waehrend das Skript "Dienst registriert" loggte.
    # New-Service schreibt den Pfad ohne Parser dazwischen (wie in install-lunabridge2.ps1).
    New-Service -Name $ServiceName -BinaryPathName $binPath `
                -DisplayName 'LunaBridge (Insta360 Luna Ultra)' -StartupType Automatic -ErrorAction Stop
    Start-Sleep -Seconds 1
    if (-not (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue)) { throw 'sc create fehlgeschlagen' }
    & sc.exe description $ServiceName 'Liest den Luna-Ultra-Livestream (TCP 6666), dekodiert nach NV12 und veroeffentlicht den Ring Global\LunaBridgeFrames fuer den DirectShow-Filter und die Media-Foundation-Kamera.' | Out-Null
    & sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/15000/restart/60000 | Out-Null
    Write-Log "Dienst registriert: $binPath"

    & sc.exe start $ServiceName | Out-Null
    Start-Sleep -Seconds 6

    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $svc -or $svc.Status -ne 'Running') {
        throw "Dienst laeuft nicht (Status: $($svc.Status))"
    }
    $proc = Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object -First 1
    if ($proc) {
        $owner = Invoke-CimMethod -InputObject $proc -MethodName GetOwner
        Write-Log ("Dienst laeuft: PID {0}, Konto {1}\{2}, Sitzung {3}" -f
            $proc.ProcessId, $owner.Domain, $owner.User, $proc.SessionId)
    }
}

# --- Verifikation -------------------------------------------------------------
function Test-Installation {
    Write-Log '--- Verifikation ---'
    $ok = $true

    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($svc -and $svc.Status -eq 'Running') { Write-Log 'Dienst: laeuft' }
    else { Write-Log "Dienst: NICHT in Ordnung ($($svc.Status))" 'FEHL'; $ok = $false }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid\InprocServer32") {
        Write-Log 'MF-Media-Source: registriert'
    } else { Write-Log 'MF-Media-Source: FEHLT' 'FEHL'; $ok = $false }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid\InprocServer32") {
        Write-Log 'DirectShow-Filter: registriert'
    } else { Write-Log 'DirectShow-Filter: FEHLT' 'FEHL'; $ok = $false }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\{3cad447d-f283-4af4-a3b2-6f5363309f52}") {
        Write-Log 'alte VCamSample-CLSID: noch vorhanden' 'WARN'
    } else { Write-Log 'alte VCamSample-CLSID: entfernt' }

    if (Get-ScheduledTask -TaskName $OldTaskName -ErrorAction SilentlyContinue) {
        Write-Log "Task ${OldTaskName}: noch vorhanden" 'WARN'
    } else { Write-Log "Task ${OldTaskName}: entfernt" }

    $log = Join-Path $InstallDir 'service.log'
    if (Test-Path $log) {
        $vcamLines = Get-Content $log -Tail 60 | Select-String -Pattern '\[vcam\]'
        if ($vcamLines) {
            $vcamLines | Select-Object -Last 3 | ForEach-Object { Write-Log ("service.log | " + $_.Line.Trim()) }
            if ($vcamLines | Select-String -Pattern 'WARNUNG') {
                Write-Log 'virtuelle Kamera meldet eine Warnung - Details oben' 'WARN'
                $ok = $false
            }
        } else {
            Write-Log 'service.log: noch keine [vcam]-Zeile (Dienst evtl. noch am Starten)' 'WARN'
        }
    } else { Write-Log 'service.log fehlt noch' 'WARN' }

    Write-Log '--- Hinweis ---'
    Write-Log 'Die MF-Kamera erscheint als "LunaBridge (Windows virtuelle Kamera)".'
    Write-Log 'Sichtbarkeit in Teams/Kamera-App bitte von Hand pruefen - das laesst sich'
    Write-Log 'hier nicht messen. Der DirectShow-Filter heisst "LunaBridge Virtual Camera".'

    return $ok
}

# --- Ablauf -------------------------------------------------------------------
Assert-Admin
Write-Log ('=== install-lunabridge.ps1 gestartet (Repo: {0}) ===' -f $RepoRoot)

if ($Uninstall) {
    Invoke-Uninstall
    exit 0
}

# Reihenfolge ist tragend: der laufende Dienst sperrt lunabridge-service.dll und
# LunaBridge.Core.dll in app\, der Frame-Server-Host sperrt die Media-Source in
# ProgramData\. Beide Prozesse muessen VOR Build und Kopieren weg sein, sonst
# scheitert dotnet publish mit MSB3027 ("being used by another process").
Stop-ExistingService
Remove-LegacyInstall
Restart-FrameServerHost

if (-not $SkipBuild) { Invoke-Build }
else { Write-Log 'Build uebersprungen (-SkipBuild)' }

Copy-Payload
Register-Endpoints
Register-Service

$ok = Test-Installation
Write-Log ($(if ($ok) { '=== Installation erfolgreich ===' } else { '=== Installation mit Warnungen beendet ===' }))
if (-not $ok) { exit 1 }
