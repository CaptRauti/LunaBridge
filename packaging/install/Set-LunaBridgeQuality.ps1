<#
.SYNOPSIS
  Setzt oder entfernt die Bildqualitaets-Flags im binPath eines installierten
  LunaBridge-Dienstes und startet den Dienst neu - ohne die Kamera-Registrierung,
  die Adapterbindung oder den Ringnamen anzufassen.

.DESCRIPTION
  Die Qualitaetsoptionen (--width/--height, --upscale, --upscale-algo, --hwdec,
  --sharpen, --sharpen-strength, --denoise) liest der Dienst beim Start, sie
  stehen also in seiner Registrierung. Dieses Skript aendert AUSSCHLIESSLICH diese
  Flags:

    * Wer einen Schalter nicht angibt (-Upscale '' usw.), behaelt ihn aus der
      vorhandenen Registrierung. Nur -ResetQuality loescht alle Qualitaetsflags
      (der Dienst faehrt dann wieder die Vorgabe: 1280x720, keine Filter).
    * 'off' bei -Upscale/-Hwdec/-Sharpen/-Denoise entfernt genau diesen Flag.
    * Alles andere im binPath (IP, --if-index/--if-guid, --wlan-ssid, --ffmpeg,
      --ring, --vcam-*, --log, --control-pipe) bleibt unveraendert.

  Danach wird der Dienst gestoppt und neu gestartet: erst der Neustart macht die
  Aenderung wirksam, und dabei startet der Bildstrom einmal neu.

  Gedacht ist das Skript fuer die App (Einstellungen -> Bildqualitaet) und fuer
  ein einzelnes Nachziehen am Terminal. Fuer eine frische Installation oder ein
  Update nimmt man weiter Install-LunaBridge.ps1 mit denselben Schaltern - der
  uebernimmt die Werte analog, damit ein Update die Einstellung nicht verliert.

.PARAMETER ServiceName
  LunaBridge (erste Kamera, Vorgabe) oder LunaBridge2 (zweite Kamera).

.PARAMETER Width / Height
  Groesse des Bildes. Beide zusammen angeben; ohne Angabe bleibt die vorhandene
  Groesse, mit -ResetQuality faellt sie auf die Vorgabe des Dienstes zurueck.

.PARAMETER Upscale
  cpu | cuda | vulkan | off ('' = behalten).

.PARAMETER UpscaleAlgo
  lanczos | ewa_lanczos | bicubic | bilinear | spline | nearest ('' = behalten).

.PARAMETER Hwdec
  cuda | off ('' = behalten).

.PARAMETER Sharpen / SharpenStrength
  cas | unsharp | off; Staerke 0.1 .. 2.0 (Vorgabe 0.5). '' / -1 = behalten.

.PARAMETER Denoise
  hqdn3d | off ('' = behalten).

.PARAMETER Flip / Mirror
  Geometrie des fertigen Bildes: -Flip on dreht um 180° (Ueberkopf-/Galgenmontage),
  -Mirror on spiegelt horizontal. '' = behalten, 'off' = entfernen. Die Drehung passiert im
  ffmpeg-Kindprozess vor dem Ring, gilt also fuer virtuelle Kamera, NDI und Vorschau zugleich.

.PARAMETER ResetQuality
  Alle Qualitaetsflags entfernen (Standardpfad).

.PARAMETER DryRun
  Nur zeigen, was geschrieben wuerde - nichts aendern, keinen Dienst anfassen.

.PARAMETER NoRestart
  Flags schreiben, Dienst aber nicht neu starten (wirkt beim naechsten Start).

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
  powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -ServiceName LunaBridge2 -Sharpen cas -SharpenStrength 0.4
  powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -ResetQuality
#>
[CmdletBinding()]
param(
    [ValidateSet('LunaBridge', 'LunaBridge2')][string]$ServiceName = 'LunaBridge',
    [ValidateRange(0, 3840)][int]$Width = 0,
    [ValidateRange(0, 2160)][int]$Height = 0,
    [ValidateSet('', 'off', 'cpu', 'cuda', 'vulkan')][string]$Upscale = '',
    [ValidateSet('', 'off', 'lanczos', 'ewa_lanczos', 'bicubic', 'bilinear', 'spline', 'nearest')][string]$UpscaleAlgo = '',
    [ValidateSet('', 'off', 'cuda')][string]$Hwdec = '',
    [ValidateSet('', 'off', 'cas', 'unsharp')][string]$Sharpen = '',
    [ValidateRange(-1.0, 2.0)][double]$SharpenStrength = -1,
    [ValidateSet('', 'off', 'hqdn3d')][string]$Denoise = '',
    # Geometrie (Block A): '' = behalten, 'on' = setzen, 'off' = entfernen.
    [ValidateSet('', 'off', 'on')][string]$Flip = '',
    [ValidateSet('', 'off', 'on')][string]$Mirror = '',
    [switch]$ResetQuality,
    [switch]$DryRun,
    [switch]$NoRestart
)

$ErrorActionPreference = 'Stop'

$InstallDir = 'C:\ProgramData\LunaBridge'
$LogPath    = Join-Path $InstallDir 'quality.log'
$ExitPath   = Join-Path $InstallDir 'quality.exit'   # Exit-Code fuer den Aufrufer (App): mit
                                                     # RunAs laesst sich $LASTEXITCODE nicht lesen.

function Write-Log([string]$text) {
    $line = '{0}  {1}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'), $text
    if (Test-Path $InstallDir) { Add-Content -Path $LogPath -Value $line -Encoding UTF8 }
    Write-Host $line
}

function Set-Result([int]$code) {
    try { Set-Content -Path $ExitPath -Value $code -Encoding ASCII } catch { }
    exit $code
}

# --- Rechte: ImagePath schreiben braucht Admin -------------------------------
$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin -and -not $DryRun) {
    Write-Log "FEHLER/ERROR: $ServiceName - Adminrechte noetig / administrator rights required."
    Set-Result 2
}

# --- Ist der Dienst ueberhaupt da? ------------------------------------------
$key = "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName"
$oldBin = (Get-ItemProperty $key -Name ImagePath -ErrorAction SilentlyContinue).ImagePath
if (-not $oldBin) {
    Write-Log "FEHLER/ERROR: $ServiceName ist nicht registriert / is not registered."
    Set-Result 3
}

# --- Neue Flags bestimmen ---------------------------------------------------
if (($Width -gt 0) -xor ($Height -gt 0)) {
    Write-Log 'FEHLER/ERROR: -Width und -Height gehoeren zusammen (beide oder keine).'
    Set-Result 4
}

function OldFlag([string]$pattern) {
    $m = [regex]::Match($oldBin, $pattern)
    if ($m.Success) { return $m.Groups[1].Value }
    return ''
}

$qualityFlags = @('--width', '--height', '--upscale', '--upscale-algo', '--hwdec', '--sharpen', '--sharpen-strength', '--denoise')

# Geometrie-Schalter stehen OHNE Wert im binPath ('--flip', nicht '--flip on'). Beim Streichen darf
# das Muster deshalb nicht das naechste Flag fressen: '--flip --mirror' muss zu '--mirror' werden.
# Die Negativ-Vorausschau (?!-{2}) haelt an jeder Flag-Grenze an; ein manuell geschriebenes
# '--flip on' wird trotzdem mitentfernt (der Dienst akzeptiert beide Schreibweisen).
$switchFlags = @('--flip', '--mirror')

# binPath ohne Qualitaetsflags - daran wird neu angebaut, damit nichts doppelt steht.
$base = $oldBin
foreach ($f in $qualityFlags) { $base = [regex]::Replace($base, ('\s*' + [regex]::Escape($f) + '\s+\S+'), '') }
foreach ($f in $switchFlags)  { $base = [regex]::Replace($base, ('\s*' + [regex]::Escape($f) + '(\s+(?!-{2})\S+)?'), '') }
$base = $base.TrimEnd()

$newArgs = ''
$text = @()

if ($ResetQuality) {
    # Nur was ausdruecklich angegeben wurde; ohne Angaben bleibt der Dienst auf der Vorgabe.
    Write-Log 'Bildqualitaet zuruecksetzen / resetting image quality (alle Flags entfernt).'
} else {
    $gw = $Width
    $gh = $Height
    if ($gw -le 0) {
        $ow = OldFlag '--width\s+(\d+)'
        $oh = OldFlag '--height\s+(\d+)'
        if ($ow -and $oh) { $gw = [int]$ow; $gh = [int]$oh }
    }
    if ($gw -gt 0) {
        $newArgs += ' --width {0} --height {1}' -f $gw, $gh
        $text += ('{0}x{1}' -f $gw, $gh)
    }
    foreach ($t in @(
        @{ Flag = '--upscale';      Given = $Upscale;     Pattern = '--upscale\s+(\S+)';      Label = 'upscale' },
        @{ Flag = '--upscale-algo'; Given = $UpscaleAlgo; Pattern = '--upscale-algo\s+(\S+)'; Label = 'algo' },
        @{ Flag = '--hwdec';        Given = $Hwdec;       Pattern = '--hwdec\s+(\S+)';        Label = 'hwdec' },
        @{ Flag = '--sharpen';      Given = $Sharpen;     Pattern = '--sharpen\s+(\S+)';      Label = 'sharpen' },
        @{ Flag = '--denoise';      Given = $Denoise;     Pattern = '--denoise\s+(\S+)';      Label = 'denoise' })) {
        $v = $t.Given
        if (-not $v) { $v = OldFlag $t.Pattern }
        if (-not $v -or $v -eq 'off') { continue }
        $newArgs += ' {0} {1}' -f $t.Flag, $v
        $text += ('{0}={1}' -f $t.Label, $v)
    }
    if ($SharpenStrength -ge 0) {
        $inv = $SharpenStrength.ToString([System.Globalization.CultureInfo]::InvariantCulture)
        $newArgs += ' --sharpen-strength {0}' -f $inv
        $text += ('sharpen-strength={0}' -f $inv)
    }
}

# --- Geometrie: --flip (180°, Ueberkopf-/Galgenmontage), --mirror ------------
# Steht AUSSERHALB der beiden Zweige: -ResetQuality raeumt die Bildqualitaet weg, aber wer
# dabei -Flip on sagt, will die Drehung behalten. Innerhalb des else-Zweigs waere genau das
# stillschweigend verlorengegangen - der Dienst haette sich neu gestartet und das Bild waere
# ungedreht zurueckgekommen, ohne dass irgendwo ein Fehler stand.
# Ohne Wert schreiben heisst "an" - das ist die Form, die der Dienst liest (--flip bzw.
# --flip on sind gleichwertig). 'off' laesst den Schalter weg; der Wert 'on' im binPath
# waere unnoetiger Text.
foreach ($t in @(
    @{ Flag = '--flip';   Given = $Flip;   Pattern = '--flip(\s+(?!-{2})\S+)?';   Label = 'flip' },
    @{ Flag = '--mirror'; Given = $Mirror; Pattern = '--mirror(\s+(?!-{2})\S+)?'; Label = 'mirror' })) {
    $v = $t.Given
    if (-not $v) {
        # Beim Zuruecksetzen gibt es nichts zu uebernehmen: dort gilt nur, was ausdruecklich kommt.
        if (-not $ResetQuality -and $oldBin -match $t.Pattern) { $v = 'on' }
    }
    if (-not $v -or $v -eq 'off') { continue }
    $newArgs += ' {0}' -f $t.Flag
    $text += ('{0}={1}' -f $t.Label, $v)
}

$binPath = ($base + $newArgs).Trim()
$label = if ($text.Count -gt 0) { $text -join ' ' } else { 'aus/off (originaler Pfad)' }

if ($binPath -eq $oldBin) {
    Write-Log "$ServiceName : unveraendert / unchanged ($label)."
    if (-not $DryRun -and -not $NoRestart) {
        # Nichts zu schreiben - aber der Aufrufer erwartet einen laufenden Dienst.
        Write-Log "$ServiceName : Status wird geprueft / checking status."
    }
    Set-Result 0
}

Write-Log "$ServiceName : Bildqualitaet/image quality -> $label"
Write-Log "  vorher/before: $oldBin"
Write-Log "  nachher/after: $binPath"

if ($DryRun) {
    Write-Log 'DryRun: nichts geaendert / nothing changed.'
    Set-Result 0
}

# --- Schreiben --------------------------------------------------------------
# ImagePath direkt setzen - NICHT ueber sc.exe: PowerShell 5.1 escapet eingebettete
# Anfuehrungszeichen beim Aufruf nativer Programme nicht. Aus --wlan-ssid "Luna Ultra X.OSC"
# wurden dadurch zwei Argumente, sc.exe brach mit seiner Syntax-Hilfe ab, und der Dienst startete
# anschliessend mit dem unveraenderten ImagePath wieder hoch. Die Registrierung nimmt den Wert
# dagegen unveraendert auf (REG_EXPAND_SZ wie sc.exe); der Dienstemanager liest ImagePath bei
# jedem Start neu. Der Rueckvergleich unten ist die Bedingung fuer "geschrieben".
$svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
$wasRunning = ($svc -and $svc.Status -eq 'Running')
if ($wasRunning -and -not $NoRestart) {
    Write-Log "$ServiceName : stoppen / stopping."
    Stop-Service -Name $ServiceName -Force -ErrorAction SilentlyContinue
    (Get-Service -Name $ServiceName).WaitForStatus('Stopped', [TimeSpan]::FromSeconds(30))
}

try {
    $rk = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Services\$ServiceName", $true)
    if (-not $rk) { throw "Schluessel nicht zu oeffnen / cannot open key" }
    $rk.SetValue('ImagePath', $binPath, [Microsoft.Win32.RegistryValueKind]::ExpandString)
    $rk.Close()
} catch {
    Write-Log "FEHLER/ERROR: ImagePath schreiben fehlgeschlagen / failed: $_"
    if ($wasRunning) { Start-Service -Name $ServiceName -ErrorAction SilentlyContinue }
    Set-Result 5
}

$written = (Get-ItemProperty $key -Name ImagePath).ImagePath
if ($written -ne $binPath) {
    Write-Log "FEHLER/ERROR: ImagePath nicht uebernommen / not applied. gelesen/read: $written"
    if ($wasRunning) { Start-Service -Name $ServiceName -ErrorAction SilentlyContinue }
    Set-Result 5
}
Write-Log "$ServiceName : binPath geschrieben / written."

if ($wasRunning -and -not $NoRestart) {
    Write-Log "$ServiceName : starten / starting."
    Start-Service -Name $ServiceName
    (Get-Service -Name $ServiceName).WaitForStatus('Running', [TimeSpan]::FromSeconds(45))
    Write-Log "$ServiceName : laeuft / running."
}

Write-Log "$ServiceName : fertig / done."
Set-Result 0
