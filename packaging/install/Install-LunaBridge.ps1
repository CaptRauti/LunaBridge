#Requires -Version 5.1
<#
.SYNOPSIS
  Install LunaBridge on this PC: virtual camera (DirectShow + Media Foundation),
  background service and control client - nothing has to be built. All binaries
  are already in the "payload" folder.
  / Installiert LunaBridge auf diesem PC: virtuelle Kamera (DirectShow + Media
  Foundation), Hintergrunddienst und Steuer-Client - ohne dass etwas gebaut
  werden muss. Alle Binaries liegen fertig im Ordner "payload".

.DESCRIPTION
  Language: all messages are kept as a (German, English) pair; the script speaks
  the Windows display language. Force it with -Language de / -Language en.
  / Sprache: alle Meldungen liegen als Paar (deutsch, englisch) vor; das Skript
  spricht die Windows-Anzeigesprache. Erzwingen mit -Language de / -Language en.

  The installer is idempotent (safe to run repeatedly) and does exactly this:

    1. checks the Windows version (Windows 10 2004+ = build 19041), x64 and the
       payload (including SHA256 against checksums.sha256)
    2. stops a running service and the frame server host
    3. copies the files to C:\ProgramData\LunaBridge
       (app\ = service, client\ = control client, bin\ffmpeg.exe, .ax, MF DLL)
    4. registers both camera paths (regsvr32) plus machine-wide filter keys
    5. creates service "LunaBridge" (autostart, restart on crash) and starts it
    6. creates shortcuts and adds itself to "Apps & features"

  Everything is logged to <InstallDir>\install.log.

.PARAMETER DryRun
  Only checks payload, hashes and prerequisites and shows what would be done.
  Needs NO administrator rights and changes nothing.

.PARAMETER Ip
  Address of the camera inside its own WiFi (default 192.168.42.1). Change it
  later by running the installer again with -Ip.

.PARAMETER Uninstall
  Removes service, registrations and shortcuts. Logs and settings stay unless
  -Purge is given.

.PARAMETER IfIndex
  Interface index of the WiFi adapter the camera is bound to (e.g. 39 = WLAN 3).
  Both cameras answer on the same 192.168.42.1, so each one needs its own adapter.
  0 (default) = keep the value of an existing installation, otherwise no binding.
  The index is only a FALLBACK: it is not stable across reboots (Windows hands out
  a new number), which is why -IfGuid is written next to it.

.PARAMETER IfGuid
  Interface GUID of the same adapter (e.g. e076d542-5cb9-4781-b498-a8702205fd78) -
  the stable half of the binding. Without -IfGuid the value of an existing
  installation is kept; if that one only knows --if-index, the GUID is derived from
  it while the adapter still answers under that number.

.PARAMETER WlanSsid
  WiFi profile (SSID) of the camera network. Only needed when two cameras are
  saved and the target cannot be derived unambiguously. Without -WlanSsid the
  value of an existing installation is kept, otherwise the service derives it
  from the saved Windows profiles at startup.

.PARAMETER Width
.PARAMETER Height
  Size of the published video ring. Give BOTH or none; 0 (default) = keep the
  value of an existing installation, otherwise the service's own default
  (1280x720). The camera delivers a 1080p preview; 1920x1080 is the size every
  consumer (Teams, Zoom, OBS) sees. The service writes the size into the registry
  for the camera at startup, so a reader never announces a stale size.

.PARAMETER Upscale
  Scaling of the decoded picture: cpu (default ffmpeg scaler), cuda, vulkan, or
  off. '' (default) = keep the value of an existing installation.

.PARAMETER UpscaleAlgo
  Scaling algorithm (lanczos, ewa_lanczos, bicubic, bilinear, spline). '' = let
  the backend pick its default (lanczos, vulkan: ewa_lanczos).

.PARAMETER Hwdec
  Hardware decoding: cuda (off = software). '' (default) = keep.

.PARAMETER Sharpen
.PARAMETER SharpenStrength
  Sharpening after scaling: cas or unsharp, with -SharpenStrength
  (0.1 .. 2.0, default 0.5). '' / -1 (default) = keep.

.PARAMETER Denoise
  Denoising of the camera picture: hqdn3d. '' (default) = keep.

.PARAMETER Flip / Mirror
  Geometry of the finished picture: -Flip on rotates by 180 degrees (overhead or
  boom mounting), -Mirror on mirrors horizontally. '' (default) = keep,
  'off' = remove. The rotation happens inside the ffmpeg child process, before
  the shared-memory ring, so virtual camera, NDI output and the client preview
  all see the same picture without any extra work.

  All quality switches are meant for capable machines and are OFF unless you ask
  for them: with none of them the service runs exactly the old pipeline
  (byte-identical ffmpeg call). They are stored in the service registration and
  survive later updates of an installation (see
  docs\design\upscaling-and-image-quality.md).

.PARAMETER Language
  auto (default) | de | en - language of all messages.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1          # install
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -DryRun  # check only
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -Ip 192.168.42.2
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -WlanSsid 'Luna Ultra 9SVKRS.OSC'
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -Uninstall
  powershell -ExecutionPolicy Bypass -File .\Install-LunaBridge.ps1 -Language de
#>
[CmdletBinding()]
param(
    [string]$InstallDir = 'C:\ProgramData\LunaBridge',
    [string]$Ip         = '192.168.42.1',
    [string]$VcamName   = 'LunaBridge',
    [int]$IfIndex       = 0,
    [string]$IfGuid     = '',
    [string]$WlanSsid   = '',
    # --- Bildqualitaet / image quality (Vorgaben: 0/'' = uebernehmen) -----------
    [ValidateRange(0, 3840)][int]$Width = 0,
    [ValidateRange(0, 2160)][int]$Height = 0,
    [ValidateSet('', 'off', 'cpu', 'cuda', 'vulkan')][string]$Upscale = '',
    [ValidateSet('', 'lanczos', 'ewa_lanczos', 'bicubic', 'bilinear', 'spline', 'nearest')][string]$UpscaleAlgo = '',
    [ValidateSet('', 'off', 'cuda')][string]$Hwdec = '',
    [ValidateSet('', 'off', 'cas', 'unsharp')][string]$Sharpen = '',
    [ValidateRange(-1.0, 2.0)][double]$SharpenStrength = -1,
    [ValidateSet('', 'off', 'hqdn3d')][string]$Denoise = '',
    # Geometrie: '' = uebernehmen, 'on' = setzen, 'off' = entfernen.
    [ValidateSet('', 'off', 'on')][string]$Flip = '',
    [ValidateSet('', 'off', 'on')][string]$Mirror = '',
    [switch]$ResetQuality,
    [switch]$Uninstall,
    [switch]$Purge,
    [switch]$DryRun,
    [switch]$NoShortcuts,
    [switch]$StartClient,
    [string]$LogPath,
    [ValidateSet('auto', 'de', 'en')][string]$Language = 'auto'
)

$ErrorActionPreference = 'Stop'

# --- Sprache / language -------------------------------------------------------
# Jede Meldung steht als Paar (deutsch, englisch) in $script:Msg. Ausgegeben wird
# die Sprache der Windows-Anzeige, damit auf einem englischen Windows nichts
# Deutsches auftaucht (und umgekehrt).
$script:IsGerman = $false
switch ($Language) {
    'de' { $script:IsGerman = $true }
    'en' { $script:IsGerman = $false }
    default {
        try { $script:IsGerman = ([System.Globalization.CultureInfo]::CurrentUICulture.TwoLetterISOLanguageName -eq 'de') }
        catch { $script:IsGerman = $false }
    }
}

$script:Msg = @{
    'err.admin'           = @('Dieser Schritt braucht Administratorrechte. Install.cmd startet sich selbst erhoeht - bitte die UAC-Abfrage bestaetigen.',
                              'This step needs administrator rights. Install.cmd re-launches itself elevated - please confirm the UAC prompt.')

    'payload.header'      = @('--- Payload ---', '--- payload ---')
    'payload.dirMissing'  = @('Payload-Ordner fehlt: {0}', 'payload folder missing: {0}')
    'payload.missing'     = @('  FEHLT {0}', '  MISSING {0}')
    'payload.hashMissing' = @('  Hash: Datei fehlt: {0}', '  hash: file missing: {0}')
    'payload.hashBad'     = @('  Hash stimmt nicht: {0}', '  hash mismatch: {0}')
    'payload.hashesOk'    = @('  alle SHA256 stimmen', '  all SHA256 checksums match')
    'payload.hashCount'   = @('  {0} Hash-Abweichungen', '  {0} checksum mismatch(es)')
    'payload.noSums'      = @('  checksums.sha256 fehlt (uebersprungen)', '  checksums.sha256 missing (skipped)')

    'prereq.header'       = @('--- Voraussetzungen ---', '--- prerequisites ---')
    'prereq.not64'        = @('LunaBridge gibt es nur fuer 64-bit-Windows.', 'LunaBridge is available for 64-bit Windows only.')
    'prereq.x64ok'        = @('  Windows: x64 ok', '  Windows: x64 ok')
    'prereq.build'        = @('  Windows-Build: {0} ({1})', '  Windows build: {0} ({1})')
    'prereq.buildOld'     = @('Windows 10 2004 (Build 19041) oder neuer noetig - gefunden: {0}.',
                              'Windows 10 2004 (build 19041) or newer required - found: {0}.')
    'prereq.buildOk'      = @('  Windows-Build ok (virtuelle Media-Foundation-Kamera verfuegbar)',
                              '  Windows build ok (virtual Media Foundation camera available)')
    'prereq.bt'           = @('  Bluetooth-Dienst: {0}', '  Bluetooth service: {0}')
    'prereq.btMissing'    = @('  Bluetooth-Dienst nicht gefunden - Kamera-Aufwecken per BLE nicht moeglich (WLAN-Betrieb geht)',
                              '  Bluetooth service not found - waking the camera via BLE is unavailable (WiFi mode works)')

    'legacy.header'       = @('--- Altlasten ---', '--- legacy installs ---')
    'legacy.task'         = @('Task {0} entfernt', 'scheduled task {0} removed')
    'legacy.taskAbsent'   = @('Task {0} war nicht vorhanden', 'scheduled task {0} was not present')
    'legacy.oldDll'       = @('alte Media-Source abgemeldet (exit={0})', 'old media source unregistered (exit={0})')
    'legacy.clsid'        = @('alte Media-Source-CLSID aus HKLM entfernt', 'old media source CLSID removed from HKLM')
    'legacy.proc'         = @('VCamSample.exe (PID {0}) beendet', 'VCamSample.exe (PID {0}) terminated')

    'svc.wasStopped'      = @('Dienst {0} lief nicht', 'service {0} was not running')
    'svc.stopped'         = @('Dienst {0} gestoppt', 'service {0} stopped')
    'svc.alreadyStopped'  = @('Dienst {0} war schon gestoppt', 'service {0} was already stopped')
    'svc.stopTimeout'     = @('Dienst {0} meldet nicht "gestoppt" - weiter mit dem Kopieren', 'service {0} did not report "stopped" - continuing with the copy')
    'svc.secondRestarted' = @('zweiter Dienst {0} wieder gestartet (lief vor dem Update)', 'second service {0} started again (was running before the update)')
    'svc.hungKilled'      = @('haengender Dienstprozess PID {0} hart beendet', 'hung service process PID {0} killed')
    'svc.header'          = @('--- Dienst ---', '--- service ---')
    'svc.exeMissing'      = @('Dienst-EXE fehlt: {0}', 'service EXE missing: {0}')
    'svc.oldRemoved'      = @('  alte Dienstregistrierung entfernt', '  old service registration removed')
    'svc.ifIndexKept'     = @('  Adapterbindung uebernommen: --if-index {0} (aus der vorhandenen Installation)',
                              '  kept adapter binding: --if-index {0} (from the existing installation)')
    'svc.ifGuidKept'      = @('  Adapterbindung uebernommen: --if-guid {{{0}}} (aus der vorhandenen Installation)',
                              '  kept adapter binding: --if-guid {{{0}}} (from the existing installation)')
    'svc.ifGuidDerived'   = @('  Adapterbindung umgestellt: ifIndex {0} -> --if-guid {{{1}}} (stabil ueber Reboots)',
                              '  adapter binding upgraded: ifIndex {0} -> --if-guid {{{1}}} (stable across reboots)')
    'svc.ifGuidUnknown'   = @('  Adapterbindung bleibt bei --if-index {0}: kein Adapter unter dieser Nummer - --if-guid konnte nicht abgeleitet werden',
                              '  adapter binding stays on --if-index {0}: no adapter under that number - could not derive --if-guid')
    'svc.wlanSsidKept'    = @('  WLAN-Ziel uebernommen: --wlan-ssid "{0}" (aus der vorhandenen Installation)',
                              '  kept Wi-Fi target: --wlan-ssid "{0}" (from the existing installation)')
    'svc.created'         = @('  Dienst angelegt: {0}', '  service created: {0}')
    'svc.pipelineOff'     = @('  Bildqualitaet: aus - der Dienst laeuft den originalen Pfad (unveraendert)', '  image quality: off - the service runs the original path (unchanged)')
    'svc.pipelineKept'    = @('  Bildqualitaet aus der vorhandenen Installation uebernommen: {0}', '  image quality adopted from the existing installation: {0}')
    'svc.pipelineSet'     = @('  Bildqualitaet: {0}', '  image quality: {0}')
    'svc.whPair'          = @('-Width und -Height gehoeren zusammen: entweder beide oder keine (0 = uebernehmen).', '-Width and -Height belong together: give both or neither (0 = keep).')
    'svc.startRight'      = @('  Start-Recht fuer angemeldete Benutzer gesetzt (RP): die Oberflaeche kann den Dienst ohne Admin-Klick starten',
                              '  start right granted to interactive users (RP): the UI can start the service without an admin click')
    'svc.createFail'      = @('sc create fehlgeschlagen (exit={0}) - laeuft das Skript erhoeht?',
                              'sc create failed (exit={0}) - is the script running elevated?')
    'svc.running'         = @('  Dienst laeuft: PID {0}, Konto {1}\{2}, Sitzung {3}',
                              '  service running: PID {0}, account {1}\{2}, session {3}')
    'svc.notRunning'      = @('Dienst laeuft nicht (Status: {0})', 'service is not running (status: {0})')
    'svc.description'     = @('Liest den Luna-Ultra-Livestream (TCP 6666), dekodiert nach NV12 und veroeffentlicht den Ring Global\LunaBridgeFrames fuer den DirectShow-Filter und die Media-Foundation-Kamera.',
                              'Reads the Luna Ultra live stream (TCP 6666), decodes it to NV12 and publishes the ring Global\LunaBridgeFrames for the DirectShow filter and the Media Foundation camera.')

    'fs.killed'           = @('  Frame-Server-Host (PID {0}) beendet - laedt die DLL beim naechsten Zugriff neu',
                              '  frame server host (PID {0}) stopped - reloads the DLL on next access')
    'fs.stopFail'         = @('  Frame-Server-Host-Stop fehlgeschlagen: {0}', '  stopping the frame server host failed: {0}')
    'fs.wasNotRunning'    = @('  Frame-Server-Host lief nicht', '  frame server host was not running')
    'fs.stillLocked'      = @('  Media-Source nach {0} s noch gesperrt - Kopieren versucht es trotzdem',
                              '  media source still locked after {0} s - the copy will try anyway')

    'files.header'        = @('--- Dateien ---', '--- files ---')
    'files.app'           = @('  app\  (Dienst)   {0,10:N0} B', '  app\  (service)  {0,10:N0} B')
    'files.client'        = @('  client\ (Client) {0,10:N0} B', '  client\ (client) {0,10:N0} B')
    'files.acl'           = @('  ACL: Jeder:(RX) auf Filter und Media-Source', '  ACL: Everyone:(RX) on filter and media source')
    'files.version'       = @('  Version: {0}', '  version: {0}')
    'files.scripts'       = @('  Installations-Skripte: {0}', '  installer scripts: {0}')
    'files.retry'         = @('  Kopieren fehlgeschlagen ({0}) - Frame-Server-Host neu starten, ein zweiter Versuch',
                              '  copy failed ({0}) - restarting the frame server host, one retry')
    'files.clientClosed'  = @('  laufende Oberflaeche beendet (PID {0}) - sie hielt die Dateien',
                              '  running UI closed (PID {0}) - it held the files')
    'files.same'          = @('  unveraendert, nicht angefasst: {0}', '  unchanged, left alone: {0}')
    'files.holder'        = @('  Die Datei wird gerade von {0} benutzt - bitte schliessen und die Installation wiederholen.',
                              '  The file is currently in use by {0} - please close it and run the installation again.')
    'files.copyFail'      = @('Kopieren fehlgeschlagen: {0} -> {1}', 'copy failed: {0} -> {1}')

    'reg.header'          = @('--- Registrierung ---', '--- registration ---')
    'reg.msExit'          = @('regsvr32 (Media-Source) exit={0}', 'regsvr32 (media source) exit={0}')
    'reg.msMissing'       = @('Media-Source nicht registriert: HKLM\SOFTWARE\Classes\CLSID\{0} fehlt',
                              'media source not registered: HKLM\SOFTWARE\Classes\CLSID\{0} missing')
    'reg.msOk'            = @('  Media-Source registriert: {0}', '  media source registered: {0}')
    'reg.axExit'          = @('regsvr32 (DirectShow-Filter) exit={0}', 'regsvr32 (DirectShow filter) exit={0}')
    'reg.keysFail'        = @('Filter-Schluessel konnten nicht nach HKLM geschrieben werden',
                              'filter keys could not be written to HKLM')
    'reg.machineWide'     = @('  Filter maschinenweit: {0}', '  filter registered machine-wide: {0}')
    'reg.axOk'            = @('  DirectShow-Filter registriert: {0} -> {1}', '  DirectShow filter registered: {0} -> {1}')
    'reg.axElsewhere'     = @("Filter zeigt auf '{0}' statt '{1}'", "filter points to '{0}' instead of '{1}'")

    'links.skipped'       = @('--- Verknuepfungen uebersprungen (-NoShortcuts) ---', '--- shortcuts skipped (-NoShortcuts) ---')
    'links.header'        = @('--- Verknuepfungen ---', '--- shortcuts ---')
    'links.noClient'      = @('  Client-EXE nicht gefunden - keine Verknuepfung', '  client EXE not found - no shortcut created')
    'links.desc'          = @('LunaBridge - Luna Ultra als Windows-Kamera', 'LunaBridge - Luna Ultra as a Windows camera')
    'apps.entry'          = @('in "Apps & Features" eingetragen', 'added to "Apps & features"')

    'verify.header'       = @('--- Verifikation ---', '--- verification ---')
    'verify.svcOk'        = @('  Dienst: laeuft', '  service: running')
    'verify.svcBad'       = @('  Dienst: NICHT in Ordnung ({0})', '  service: NOT ok ({0})')
    'verify.mfName'       = @('Media-Foundation-Kamera', 'Media Foundation camera')
    'verify.dsName'       = @('DirectShow-Filter', 'DirectShow filter')
    'verify.registered'   = @('  {0}: registriert', '  {0}: registered')
    'verify.keyMissing'   = @('  {0}: FEHLT', '  {0}: MISSING')
    'verify.oldClsidGone' = @('  alte VCamSample-CLSID: entfernt', '  old VCamSample CLSID: removed')
    'verify.oldClsidHere' = @('  alte VCamSample-CLSID: noch da', '  old VCamSample CLSID: still present')
    'verify.oldTaskHere'  = @('  Task {0}: noch da', '  task {0}: still present')
    'verify.vcamWarn'     = @('  virtuelle Kamera meldet eine Warnung', '  virtual camera reports a warning')
    'verify.noVcamLine'   = @('  service.log: noch keine [vcam]-Zeile (Dienst startet evtl. noch)',
                              '  service.log: no [vcam] line yet (the service may still be starting)')
    'verify.noLog'        = @('  service.log fehlt noch', '  service.log does not exist yet')

    'next.header'         = @('--- So geht es weiter ---', '--- next steps ---')
    'next.1'              = @('  1. Kamera einschalten (eigenes WLAN "Luna Ultra ... OSC" am PC verbinden).',
                              '  1. Turn the camera on (connect the PC to its own WiFi "Luna Ultra ... OSC").')
    'next.2'              = @('  2. LunaBridge-Client starten -> Status ansehen, ggf. Kamera aufwecken/paaren.',
                              '  2. Start the LunaBridge client -> check the status, wake/pair the camera if needed.')
    'next.3'              = @('  3. In OBS/Zoom/Teams als Kamera waehlen:', '  3. Pick it as the camera in OBS/Zoom/Teams:')
    'next.ds'             = @('     DirectShow  : "{0}"   (OBS, ffmpeg, aeltere Win32-Apps)',
                              '     DirectShow  : "{0}"   (OBS, ffmpeg, older Win32 apps)')
    'next.mf'             = @('     Media Found.: "{0} (Windows virtuelle Kamera)"   (Teams, Kamera-App, Chrome)',
                              '     Media Found.: "{0} (Windows Virtual Camera)"   (Teams, Camera app, Chrome)')
    'next.diag'           = @('  Diagnose: scripts\check.ps1 bzw. <InstallDir>\service.log',
                              '  diagnostics: scripts\check.ps1 or <InstallDir>\service.log')

    'uninst.header'       = @('--- Deinstallation ---', '--- uninstall ---')
    'uninst.svcRemoved'   = @('  Dienst {0} entfernt', '  service {0} removed')
    'uninst.svcAbsent'    = @('  Dienst {0} war nicht installiert', '  service {0} was not installed')
    'uninst.axUnreg'      = @('  DirectShow-Filter abgemeldet (exit={0})', '  DirectShow filter unregistered (exit={0})')
    'uninst.msUnreg'      = @('  Media-Source abgemeldet (exit={0})', '  media source unregistered (exit={0})')
    'uninst.keyRemoved'   = @('  {0} entfernt', '  {0} removed')
    'uninst.purged'       = @('  {0} komplett entfernt (-Purge)', '  {0} completely removed (-Purge)')
    'uninst.kept'         = @('  Logs/Einstellungen bleiben in {0} (komplett weg mit -Purge)',
                              '  logs and settings remain in {0} (use -Purge to remove them)')
    'uninst.done'         = @('--- Deinstallation fertig ---', '--- uninstall finished ---')

    'run.header'          = @('=== Install-LunaBridge.ps1 (Sprache={0}, DryRun={1}, Uninstall={2}, Ip={3}) ===',
                              '=== Install-LunaBridge.ps1 (language={0}, DryRun={1}, Uninstall={2}, Ip={3}) ===')
    'run.logPath'         = @('Protokoll: {0}', 'log: {0}')
    'dry.header'          = @('--- DryRun: es wird nichts geaendert ---', '--- dry run: nothing will be changed ---')
    'dry.target'          = @('geplantes Ziel:   {0}', 'planned install dir: {0}')
    'dry.service'         = @('geplanter Dienst: {0}  binPath: "{1}" --service --ip {2}{5} --ffmpeg "{3}" --vcam-name {4} --vcam-lifetime session --vcam-access all{6}',
                              'planned service:  {0}  binPath: "{1}" --service --ip {2}{5} --ffmpeg "{3}" --vcam-name {4} --vcam-lifetime session --vcam-access all{6}')
    'dry.quality'         = @('geplante Bildqualitaet: {0}', 'planned image quality: {0}')
    'dry.qualityOff'      = @('geplante Bildqualitaet: aus (originaler Pfad - keine Qualitaetsflags)', 'planned image quality: off (original path - no quality flags)')
    'dry.reg'             = @('geplante Registrierung: {0} und {1} (HKLM\SOFTWARE\Classes\CLSID)',
                              'planned registration: {0} and {1} (HKLM\SOFTWARE\Classes\CLSID)')
    'dry.problems'        = @('Probleme: {0}', 'problems: {0}')
    'dry.ok'              = @('=== DryRun ok ===', '=== dry run ok ===')

    'done.ok'             = @('=== Installation erfolgreich ===', '=== installation succeeded ===')
    'done.warn'           = @('=== Installation mit Warnungen beendet ===', '=== installation finished with warnings ===')
    'done.startClient'    = @('  Oberflaeche gestartet: {0}', '  client started: {0}')
    'done.startClientMissing' = @('  Oberflaeche nicht gefunden: {0}', '  client not found: {0}')
}

function Tr {
    param([Parameter(Mandatory)][string]$Key, [object[]]$Arg)
    $entry = $script:Msg[$Key]
    if (-not $entry) { return $Key }
    $text = if ($script:IsGerman) { $entry[0] } else { $entry[1] }
    # Achtung: NICHT "if ($Arg)" - ein einelementiges Array mit 0/$null/$false
    # wird von PowerShell zu $false konvertiert und {0} bliebe stehen.
    if ($null -ne $Arg) { return ($text -f $Arg) }
    return $text
}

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

# Zweite Kamera (scripts\install-lunabridge2.ps1): eigener Dienst auf derselben Binary, eigener
# Quell-CLSID. Beim Update muessen BEIDE Dienste stehen - sonst sperrt die laufende zweite Instanz
# die lunabridge-service.exe, und das Kopieren scheitert an der gesperrten Datei.
$Service2Name      = 'LunaBridge2'
$MediaSource2Clsid = '{9d4e7a22-3c58-4f6b-b17a-2e648d05c39f}'

# Kopie der Installations-Skripte in der Installation selbst: nur so zeigt der Eintrag in
# "Apps & Features" auf einen Pfad, den der Anwender nicht weg-raeumt.
$InstallScriptDir  = Join-Path $InstallDir 'install'
$script:SecondWasRunning = $false

$UninstallKey = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\LunaBridge'

if (-not $LogPath) {
    $LogPath = if (Test-Path $InstallDir) { Join-Path $InstallDir 'install.log' }
               else { Join-Path $env:TEMP 'lunabridge-install.log' }
}

$script:Problems = 0
$script:LevelErr = if ($script:IsGerman) { 'FEHL' } else { 'ERR ' }

# --- Logging -------------------------------------------------------------------
function Write-Log {
    param([string]$Message, [string]$Level = 'INFO')
    $line = '{0} [{1,-5}] {2}' -f (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'), $Level, $Message
    Write-Host $line
    try { Add-Content -Path $LogPath -Value $line -ErrorAction Stop } catch { }
    if ($Level -eq $script:LevelErr) { $script:Problems++ }
}

function Assert-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    if (-not ([Security.Principal.WindowsPrincipal]$id).IsInRole(
              [Security.Principal.WindowsBuiltInRole]::Administrator)) {
        throw (Tr 'err.admin')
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
    if (-not (Test-Path $Path)) { throw "regsvr32: $Path" }
    $argv = @()
    if ($Unregister) { $argv += '/u' }
    $argv += @('/s', $Path)
    # regsvr32 gibt 0 (ok) oder 3 (DllRegisterServer schlug fehl) zurueck.
    return (Start-Process regsvr32.exe -ArgumentList $argv -Wait -PassThru -NoNewWindow).ExitCode
}

# --- 1) Payload und Voraussetzungen -------------------------------------------
function Test-Payload {
    Write-Log (Tr 'payload.header')
    if (-not (Test-Path $PayloadRoot)) { throw (Tr 'payload.dirMissing' @($PayloadRoot)) }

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
            Write-Log (Tr 'payload.missing' @($rel)) $script:LevelErr
        }
    }

    $sumFile = Join-Path $PayloadRoot 'checksums.sha256'
    if (Test-Path $sumFile) {
        $bad = 0
        foreach ($line in Get-Content $sumFile) {
            if ($line -notmatch '^([0-9a-fA-F]{64})\s+\*?(.+)$') { continue }
            $want = $Matches[1].ToLower(); $rel = $Matches[2].Trim()
            $file = Join-Path $PayloadRoot $rel
            if (-not (Test-Path $file)) { Write-Log (Tr 'payload.hashMissing' @($rel)) $script:LevelErr; $bad++; continue }
            $got = (Get-FileHash $file -Algorithm SHA256).Hash.ToLower()
            if ($got -ne $want) { Write-Log (Tr 'payload.hashBad' @($rel)) $script:LevelErr; $bad++ }
        }
        if ($bad -eq 0) { Write-Log (Tr 'payload.hashesOk') }
        else { Write-Log (Tr 'payload.hashCount' @($bad)) $script:LevelErr }
    } else {
        Write-Log (Tr 'payload.noSums') 'WARN'
    }
}

function Test-Prereqs {
    Write-Log (Tr 'prereq.header')

    if (-not [Environment]::Is64BitOperatingSystem) {
        throw (Tr 'prereq.not64')
    }
    Write-Log (Tr 'prereq.x64ok')

    $build = [int](Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion').CurrentBuildNumber
    Write-Log (Tr 'prereq.build' @($build,
        (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion').DisplayVersion))
    if ($build -lt 19041) {
        throw (Tr 'prereq.buildOld' @($build))
    }
    Write-Log (Tr 'prereq.buildOk')

    # Bluetooth ist optional (nur fuer das Aufwecken/Pairen der Kamera), WLAN nicht.
    $bt = Get-Service -Name bthserv -ErrorAction SilentlyContinue
    if ($bt) { Write-Log (Tr 'prereq.bt' @($bt.Status)) }
    else { Write-Log (Tr 'prereq.btMissing') 'WARN' }
}

# --- 2) Altes wegraeumen -------------------------------------------------------
function Remove-LegacyInstall {
    Write-Log (Tr 'legacy.header')

    $task = Get-ScheduledTask -TaskName $OldTaskName -ErrorAction SilentlyContinue
    if ($task) { Unregister-ScheduledTask -TaskName $OldTaskName -Confirm:$false; Write-Log (Tr 'legacy.task' @($OldTaskName)) }
    else { Write-Log (Tr 'legacy.taskAbsent' @($OldTaskName)) }

    $oldDll = Join-Path $OldSpikeDir 'VCamSampleSource.dll'
    if (Test-Path $oldDll) { Write-Log (Tr 'legacy.oldDll' @((Invoke-Regsvr32 -Path $oldDll -Unregister))) }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$OldClsid") {
        Remove-Item -Path "HKLM:\SOFTWARE\Classes\CLSID\$OldClsid" -Recurse -Force
        Write-Log (Tr 'legacy.clsid')
    }

    Get-Process -Name 'VCamSample' -ErrorAction SilentlyContinue | ForEach-Object {
        Stop-Process -Id $_.Id -Force; Write-Log (Tr 'legacy.proc' @($_.Id))
    }
}

function Stop-ExistingService {
    # Beide Dienste: Kamera 2 ist ein eigener Dienst auf derselben EXE. Laeuft er weiter, ist
    # lunabridge-service.exe gesperrt und Copy-Payload bricht ab - der haeufigste Fehlschlag
    # bei einem Update auf einer Maschine mit zwei Kameras.
    foreach ($name in @($ServiceName, $Service2Name)) {
        $svc = Get-Service -Name $name -ErrorAction SilentlyContinue
        if (-not $svc) { Write-Log (Tr 'svc.wasStopped' @($name)); continue }
        if ($name -eq $Service2Name) { $script:SecondWasRunning = ($svc.Status -ne 'Stopped') }
        if ($svc.Status -ne 'Stopped') {
            Stop-Service $name -Force
            try { $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(20)) }
            catch { Write-Log (Tr 'svc.stopTimeout' @($name)) 'WARN' }
            Write-Log (Tr 'svc.stopped' @($name))
        } else { Write-Log (Tr 'svc.alreadyStopped' @($name)) }
    }

    Start-Sleep -Seconds 2
    Get-Process -Name 'lunabridge-service' -ErrorAction SilentlyContinue | ForEach-Object {
        Stop-Process -Id $_.Id -Force; Write-Log (Tr 'svc.hungKilled' @($_.Id)) 'WARN'
    }

    # Der Frame-Server-Host haelt LunaBridgeMediaSource.dll und LunaBridgeVcamHost.dll offen.
    # Laeuft er weiter, scheitert schon das Kopieren von app\* mit "wird von einem anderen
    # Prozess verwendet" - deshalb hier beenden, VOR Copy-Payload.
    Restart-FrameServerHost
}

# --- 3) Dateien ---------------------------------------------------------------
function Copy-Payload {
    Write-Log (Tr 'files.header')
    New-Item -ItemType Directory -Force -Path $InstallDir, $AppDir, $ClientDir, $BinDir | Out-Null

    # Eine noch offene Datei darf das Update nicht abbrechen: einmal Frame-Server-Host neu
    # starten und wiederholen, danach mit klarer Meldung aufgeben.
    $copies = @(
        @{ Src = (Join-Path $PayloadRoot 'app\*');         Dst = $AppDir;                              Recurse = $true  },
        @{ Src = (Join-Path $PayloadRoot 'client\*');      Dst = $ClientDir;                           Recurse = $true  },
        @{ Src = (Join-Path $PayloadRoot 'bin\ffmpeg.exe'); Dst = (Join-Path $BinDir 'ffmpeg.exe');      Recurse = $false },
        @{ Src = (Join-Path $PayloadRoot $FilterAx);        Dst = (Join-Path $InstallDir $FilterAx);     Recurse = $false },
        @{ Src = (Join-Path $PayloadRoot $MediaSourceDll);  Dst = (Join-Path $InstallDir $MediaSourceDll); Recurse = $false }
    )
    foreach ($c in $copies) {
        # Erst vergleichen, dann kopieren. Eine unveraenderte Datei wird NICHT angefasst: eine
        # geladene .ax laesst sich nicht ueberschreiben, solange OBS laeuft - und das Kopieren
        # bringt ohnehin nichts. Am 2026-11-29 brach der 1.1.2-Lauf genau daran ab.
        $gleich = $false
        try {
            if ($c.Recurse) {
                $basis = (Split-Path $c.Src).TrimEnd('\')
                $gleich = $true
                foreach ($src in (Get-ChildItem $c.Src -Recurse -File)) {
                    $ziel = Join-Path $c.Dst $src.FullName.Substring($basis.Length).TrimStart('\')
                    if (-not (Test-Path $ziel) -or (Get-FileHash $src.FullName).Hash -ne (Get-FileHash $ziel).Hash) {
                        $gleich = $false
                        break
                    }
                }
            } elseif (Test-Path $c.Dst) {
                $gleich = (Get-FileHash $c.Src).Hash -eq (Get-FileHash $c.Dst).Hash
            }
        } catch { $gleich = $false }

        if ($gleich) {
            Write-Log (Tr 'files.same' @($c.Dst))
            continue
        }

        $ok = $false
        for ($versuch = 1; $versuch -le 2 -and -not $ok; $versuch++) {
            try {
                if ($c.Recurse) { Copy-Item $c.Src $c.Dst -Recurse -Force } else { Copy-Item $c.Src $c.Dst -Force }
                $ok = $true
            } catch {
                if ($versuch -eq 1) {
                    Write-Log (Tr 'files.retry' @($_.Exception.Message)) 'WARN'
                    # Haelt die Oberflaeche die Dateien (client\*), hilft der Frame-Server-Neustart
                    # nicht - sie muss weg, sonst schlaegt auch der zweite Versuch fehl.
                    Get-Process -Name 'LunaBridge.Client' -ErrorAction SilentlyContinue | ForEach-Object {
                        Stop-Process -Id $_.Id -Force
                        Write-Log (Tr 'files.clientClosed' @($_.Id)) 'WARN'
                    }
                    Restart-FrameServerHost
                    Start-Sleep -Seconds 3
                } else {
                    # ERST ins Log, dann werfen: sonst endet ein Update ohne eine Zeile Grund
                    # (genau das passierte am 2026-11-29 bei 1.1.2 - das Log brach mitten im
                    # Kopieren ab und niemand wusste warum).
                    $msg = Tr 'files.copyFail' @($c.Src, $_.Exception.Message)
                    $halter = Get-FileHolder $c.Dst
                    if ($halter) { $msg += ' ' + (Tr 'files.holder' @($halter)) }
                    Write-Log $msg $script:LevelErr
                    throw $msg
                }
            }
        }
    }

    foreach ($f in @($FilterAx, $MediaSourceDll)) {
        $dst = Join-Path $InstallDir $f
        Write-Log ("  {0,-30} {1,10:N0} B  sha256 {2}" -f $f, (Get-Item $dst).Length,
            (Get-FileHash $dst).Hash.Substring(0, 16))
    }
    Write-Log (Tr 'files.app'    @((Get-ChildItem $AppDir    -Recurse -File | Measure-Object Length -Sum).Sum))
    Write-Log (Tr 'files.client' @((Get-ChildItem $ClientDir -Recurse -File | Measure-Object Length -Sum).Sum))

    # Der Frame Server laeuft als LocalService, der DirectShow-Host als angemeldeter
    # Benutzer - beide muessen die beiden DLLs laden koennen.
    foreach ($f in @($FilterAx, $MediaSourceDll)) {
        & icacls (Join-Path $InstallDir $f) /grant '*S-1-1-0:(RX)' | Out-Null
    }
    Write-Log (Tr 'files.acl')

    # Alte rotierende Filterkopien sind nach dem Neu-Registrieren tot.
    Get-ChildItem -Path $InstallDir -Filter 'lunabridge_virtualcam_r*.ax' -ErrorAction SilentlyContinue |
        ForEach-Object { Remove-Item $_.FullName -Force -ErrorAction SilentlyContinue }

    $verSrc = Join-Path $PayloadRoot 'VERSION'
    if (Test-Path $verSrc) {
        Copy-Item $verSrc (Join-Path $InstallDir 'VERSION') -Force
        Write-Log (Tr 'files.version' @((Get-Content $verSrc -First 1)))
    }

    # Die Skripte mitkopieren, die "Apps & Features" und der Deinstallations-Knopf der Oberflaeche
    # aufrufen. Der Download-Ordner ist schnell geloescht - dann liefe die Deinstallation ins Leere.
    # Set-LunaBridgeQuality.ps1 gehoert dazu: der Knopf "Bildqualitaet -> Anwenden" der App ruft es
    # auf, und es muss auch dann da sein, wenn der Download-Ordner laengst weg ist.
    New-Item -ItemType Directory -Force -Path $InstallScriptDir | Out-Null
    foreach ($name in @('Install-LunaBridge.ps1', 'Install.cmd', 'Uninstall.cmd', 'Diagnose.cmd',
                        'Set-LunaBridgeQuality.ps1', 'README-INSTALL.md')) {
        $src = Join-Path $PSScriptRoot $name
        if (Test-Path $src) { Copy-Item $src (Join-Path $InstallScriptDir $name) -Force }
    }
    Write-Log (Tr 'files.scripts' @($InstallScriptDir))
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
        throw (Tr 'reg.keysFail')
    }
    Write-Log (Tr 'reg.machineWide' @((Get-ItemProperty "$basePs\InprocServer32").'(default)'))
}

function Register-Endpoints {
    Write-Log (Tr 'reg.header')

    $ms = Join-Path $InstallDir $MediaSourceDll
    $code = Invoke-Regsvr32 -Path $ms
    if ($code -ne 0) { throw (Tr 'reg.msExit' @($code)) }
    if (-not (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid\InprocServer32")) {
        throw (Tr 'reg.msMissing' @($MediaSourceClsid))
    }
    Write-Log (Tr 'reg.msOk' @($MediaSourceClsid))

    $ax = Join-Path $InstallDir $FilterAx
    $code = Invoke-Regsvr32 -Path $ax
    if ($code -ne 0) { throw (Tr 'reg.axExit' @($code)) }
    Write-FilterKeysMachineWide
    $registered = (Get-ItemProperty "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid\InprocServer32").'(default)'
    Write-Log (Tr 'reg.axOk' @($FilterClsid, $registered))
    if ($registered -ne $ax) { Write-Log (Tr 'reg.axElsewhere' @($registered, $ax)) 'WARN' }
}

function Resolve-IfIndex {
    # Adapterbindung: die Kamera haengt ueber --if-index an EINEM WLAN-Adapter (beide Kameras
    # antworten unter 192.168.42.1). Fehlt die Zeile, laesst Windows raten, welcher Adapter
    # gemeint ist. Ohne -IfIndex wird der Wert der vorhandenen Installation uebernommen, damit
    # ein Update die Bindung nicht verliert.
    if ($IfIndex -gt 0) { return $IfIndex }
    $oldBin = (Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName" -Name ImagePath -ErrorAction SilentlyContinue).ImagePath
    if ($oldBin -match '--if-index\s+(\d+)') {
        Write-Log (Tr 'svc.ifIndexKept' @([int]$Matches[1]))
        return [int]$Matches[1]
    }
    return 0
}

function Get-AdapterGuidForIndex([int]$index) {
    # Interface-GUID zu einer ifIndex. Get-NetAdapter ist der einzige Weg von PowerShell aus; fehlt
    # das Modul oder der Adapter, kommt '' zurueck (der Aufrufer behaelt dann --if-index).
    if ($index -le 0) { return '' }
    try {
        $adapter = Get-NetAdapter -ErrorAction Stop | Where-Object { $_.ifIndex -eq $index } | Select-Object -First 1
        if ($adapter) { return ([string]$adapter.InterfaceGuid).Trim('{', '}') }
    } catch { }
    return ''
}

function Resolve-IfGuid {
    # Stabile Haelfte der Adapterbindung. Die ifIndex ist es NICHT: Windows gibt demselben Adapter
    # nach einem Reboot, einer Treiberneuinstallation oder einem USB-Umstecken eine neue Nummer
    # (gemessen 2026-12-02: derselbe TP-Link-Adapter ging von 39 auf 19) - der Dienst meldet danach
    # "kein Adapter mit ifIndex n" bei frames=0, obwohl der Adapter laeuft. Die GUID ueberlebt das.
    # Reihenfolge: -IfGuid schlaegt alles; sonst die GUID der vorhandenen Installation; kennt die nur
    # --if-index, wird die GUID daraus abgeleitet, solange der Adapter noch unter der Nummer laeuft
    # (so wird eine Altinstallation beim naechsten Update umgestellt, ohne dass jemand sie eintippt).
    if ($IfGuid) { return ([string]$IfGuid).Trim('{', '}') }
    $oldBin = (Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName" -Name ImagePath -ErrorAction SilentlyContinue).ImagePath
    if ($oldBin -match '--if-guid\s+"?\{?([0-9a-fA-F-]{36})\}?"?') {
        Write-Log (Tr 'svc.ifGuidKept' @($Matches[1]))
        return $Matches[1]
    }
    $index = if ($IfIndex -gt 0) { $IfIndex }
             elseif ($oldBin -match '--if-index\s+(\d+)') { [int]$Matches[1] }
             else { 0 }
    $derived = Get-AdapterGuidForIndex $index
    if ($derived) { Write-Log (Tr 'svc.ifGuidDerived' @($index, $derived)) }
    else { Write-Log (Tr 'svc.ifGuidUnknown' @($index)) 'WARN' }
    return $derived
}

function Resolve-WlanSsid {
    # WLAN-Ziel des Dienstes. Ohne -WlanSsid uebernimmt ein Update das Ziel der vorhandenen
    # Installation; fehlt es ganz, leitet der Dienst es beim Start aus den gespeicherten
    # Windows-Profilen ab (und sagt im Log, wenn das nicht eindeutig ist).
    if ($WlanSsid) { return $WlanSsid }
    $oldBin = (Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName" -Name ImagePath -ErrorAction SilentlyContinue).ImagePath
    if ($oldBin -match '--wlan-ssid\s+"([^"]+)"') {
        Write-Log (Tr 'svc.wlanSsidKept' @($Matches[1]))
        return $Matches[1]
    }
    return ''
}

function Resolve-Quality {
    # Was der Decoder tun soll, steckt im binPath des Dienstes (--upscale, --hwdec, --sharpen,
    # --denoise, --width/--height). Wer hier nichts angibt, BEHAELT die vorhandene Einstellung:
    # sonst setzte jedes Update eine eingestellte Bildqualitaet stillschweigend auf "aus" zurueck
    # (dieselbe Uebernahme wie bei --if-guid/--wlan-ssid).
    # Rueckgabe: @{ Args = ' --width ...'; Text = 'width=1920 ...'; Kept = $true|$false }
    if (($Width -gt 0) -xor ($Height -gt 0)) { throw (Tr 'svc.whPair') }

    $oldBin = (Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName" -Name ImagePath -ErrorAction SilentlyContinue).ImagePath
    if (-not $oldBin) { $oldBin = '' }
    # -ResetQuality: nichts uebernehmen, alles auf die Vorgabe des Dienstes zurueck.
    if ($ResetQuality) { $oldBin = '' }

    function OldFlag([string]$pattern) {
        # Wert des Flags aus der vorhandenen Registrierung; '' wenn er dort nicht steht.
        $m = [regex]::Match($oldBin, $pattern)
        if ($m.Success) { return $m.Groups[1].Value }
        return ''
    }

    $args = ''
    $text = @()
    $kept = $false

    # --- Groesse: ein Paar, beide oder keine -----------------------------------
    $gw = $Width
    $gh = $Height
    if ($gw -le 0) {
        $ow = OldFlag '--width\s+(\d+)'
        $oh = OldFlag '--height\s+(\d+)'
        if ($ow -and $oh) { $gw = [int]$ow; $gh = [int]$oh; $kept = $true }
    }
    if ($gw -gt 0) {
        $args += ' --width {0} --height {1}' -f $gw, $gh
        $text += ('{0}x{1}' -f $gw, $gh)
    }

    # --- Schalter: angegeben schlaegt uebernommen; 'off' entfernt den Flag ----
    foreach ($t in @(
        @{ Flag = '--upscale';        Given = $Upscale;     Pattern = '--upscale\s+(\S+)';       Label = 'upscale' },
        @{ Flag = '--upscale-algo';   Given = $UpscaleAlgo; Pattern = '--upscale-algo\s+(\S+)';  Label = 'algo' },
        @{ Flag = '--hwdec';          Given = $Hwdec;       Pattern = '--hwdec\s+(\S+)';         Label = 'hwdec' },
        @{ Flag = '--sharpen';        Given = $Sharpen;     Pattern = '--sharpen\s+(\S+)';       Label = 'sharpen' },
        @{ Flag = '--denoise';        Given = $Denoise;     Pattern = '--denoise\s+(\S+)';       Label = 'denoise' })) {

        $v = $t.Given
        if (-not $v) {
            $v = OldFlag $t.Pattern
            if ($v) { $kept = $true }
        }
        if (-not $v -or $v -eq 'off') { continue }   # 'off' = Flag weg, der Dienst faehrt die Vorgabe
        $args += ' {0} {1}' -f $t.Flag, $v
        $text += ('{0}={1}' -f $t.Label, $v)
    }

    # --- Schaerfestaerke gehoert zu --sharpen/-unsharp ------------------------
    if ($SharpenStrength -ge 0) {
        $args += ' --sharpen-strength {0}' -f $SharpenStrength.ToString([System.Globalization.CultureInfo]::InvariantCulture)
        $text += ('sharpen-strength={0}' -f $SharpenStrength.ToString([System.Globalization.CultureInfo]::InvariantCulture))
    }

    # --- Geometrie: --flip / --mirror stehen OHNE Wert im binPath --------------
    # Ein Schalter ohne Wert laesst sich nicht mit dem Muster '--flip\s+(\S+)' auslesen, und beim
    # Streichen darf das Muster nicht das naechste Flag fressen ('--flip --mirror'): die
    # Negativ-Vorausschau (?!-{2}) haelt an jeder Flag-Grenze an. Der Wert 'on'/'off' ist nur die
    # Schreibweise des Skripts - der Dienst akzeptiert beides (--flip und --flip on).
    foreach ($t in @(
        @{ Flag = '--flip';   Given = $Flip;   Pattern = '--flip(\s+(?!-{2})\S+)?';   Label = 'flip' },
        @{ Flag = '--mirror'; Given = $Mirror; Pattern = '--mirror(\s+(?!-{2})\S+)?'; Label = 'mirror' })) {

        $v = $t.Given
        if (-not $v) {
            if ($oldBin -match $t.Pattern) { $v = 'on'; $kept = $true }
        }
        if (-not $v -or $v -eq 'off') { continue }
        $args += ' {0}' -f $t.Flag
        $text += ('{0}={1}' -f $t.Label, $v)
    }

    $label = if ($text.Count -gt 0) { $text -join ' ' } else { '' }
    return @{ Args = $args; Text = $label; Kept = $kept }
}

function Register-Service {
    Write-Log (Tr 'svc.header')

    $exe = Join-Path $AppDir 'lunabridge-service.exe'
    if (-not (Test-Path $exe)) { throw (Tr 'svc.exeMissing' @($exe)) }

    $IfIndex = Resolve-IfIndex
    $IfGuid  = Resolve-IfGuid
    $WlanTarget = Resolve-WlanSsid
    # Bildqualitaet VOR dem Loeschen der alten Registrierung aufloesen: Resolve-Quality liest die
    # Schalter (--width/--upscale/...) aus dem vorhandenen binPath. Stand der Aufruf hinter
    # `sc.exe delete`, war der alte Pfad weg und jedes Update setzte die eingestellte
    # Bildqualitaet stillschweigend auf "aus" zurueck (gemessen 2026-12-05 an v1.2.0).
    $quality = Resolve-Quality

    $existing = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($existing) {
        if ($existing.Status -ne 'Stopped') { Stop-Service $ServiceName -Force; Start-Sleep -Seconds 2 }
        & sc.exe delete $ServiceName | Out-Null
        Start-Sleep -Seconds 1
        Write-Log (Tr 'svc.oldRemoved')
    }

    # --vcam-access all: die Kamera muss in der Benutzersitzung sichtbar sein, nicht in
    # der LocalSystem-Sitzung. --vcam-lifetime session: die Kamera lebt, solange der
    # Dienst laeuft (er laeuft dauerhaft).
    # WLAN-Ziel: mit SSID kennt der Dienst sein Netz auch dann, wenn zwei Kameras gespeichert
    # sind. Ohne --wlan-ssid leitet er es beim Start aus den Windows-Profilen ab.
    $ffmpeg = Join-Path $BinDir 'ffmpeg.exe'
    $ifArg = if ($IfIndex -gt 0) { ' --if-index {0}' -f $IfIndex } else { '' }
    # --if-guid direkt neben --if-index: die GUID bindet (stabil), der Index bleibt als Rueckfall,
    # falls der Adapter einmal nicht da ist - und damit ein Update die Bindung nie verliert.
    $guidArg = if ($IfGuid) { ' --if-guid "{0}"' -f $IfGuid } else { '' }
    $wlanArg = if ($WlanTarget) { ' --wlan-ssid "{0}"' -f $WlanTarget } else { '' }
    # Bildqualitaet und Groesse: angegebene Schalter, sonst die Werte der vorhandenen
    # Installation - aufgeloest oben, VOR dem Entfernen der alten Registrierung (siehe Resolve-Quality).
    $binPath = '"{0}" --service --ip {1}{2} --ffmpeg "{3}" --vcam-name {4} --vcam-lifetime session --vcam-access all{5}' `
               -f $exe, $Ip, ($ifArg + $guidArg + $wlanArg), $ffmpeg, $VcamName, $quality.Args

    if ($quality.Text) {
        if ($quality.Kept) { Write-Log (Tr 'svc.pipelineKept' @($quality.Text)) }
        else { Write-Log (Tr 'svc.pipelineSet' @($quality.Text)) }
    } else {
        Write-Log (Tr 'svc.pipelineOff')
    }

    # sc.exe legt einen binPath mit eigenen Anfuehrungszeichen nicht an: die von PowerShell erzeugte
    # Quotierung laesst sc.exe mit Exit 1639 abbrechen (gemessen 2026-12-01, sobald --wlan-ssid ein
    # Ziel mit Leerzeichen traegt - der Dienst stand danach NIE im SCM, obwohl das Skript bis zur
    # Registrierung kam). New-Service schreibt den Pfad ohne Parser dazwischen; gleiche Begruendung
    # wie in install-lunabridge2.ps1 (dort fuer den Anzeigenamen der zweiten Kamera).
    New-Service -Name $ServiceName -BinaryPathName $binPath -DisplayName $DisplayName -StartupType Automatic -ErrorAction Stop
    Start-Sleep -Seconds 1
    if (-not (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue)) { throw (Tr 'svc.createFail' @('-')) }
    & sc.exe description $ServiceName (Tr 'svc.description') | Out-Null
    & sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/15000/restart/60000 | Out-Null

    # Start-Recht (RP) fuer angemeldete Benutzer: die Oberflaeche soll den Dienst starten koennen,
    # ohne dass jemand erhoeht nachklickt. Bewusst NUR Starten - Stoppen und Konfigurieren bleiben
    # Administratoren vorbehalten, der Dienst laeuft immerhin als LocalSystem.
    # Ohne diesen Eintrag steht in der Oberflaeche "Zugriff verweigert" (gemessen 2026-11-29).
    # sc.exe stellt der SDDL eine Leerzeile voran - ohne Filter faengt man die und setzt nie etwas.
    $sddl = ((& sc.exe sdshow $ServiceName) | Where-Object { $_ -match '\S' } | Select-Object -First 1)
    if ($sddl) { $sddl = $sddl.Trim() }
    if ($sddl -and $sddl -notmatch '\(A;;RP;;;IU\)') {
        # Ein eventuelles SACL (S:) muss hinter der DACL bleiben.
        $dacl = if ($sddl -match 'S:') { $sddl.Substring(0, $sddl.IndexOf('S:')) } else { $sddl }
        & sc.exe sdset $ServiceName ($dacl + '(A;;RP;;;IU)') | Out-Null
        Write-Log (Tr 'svc.startRight')
    }

    Write-Log (Tr 'svc.created' @($binPath))

    Restart-FrameServerHost

    & sc.exe start $ServiceName | Out-Null
    Start-Sleep -Seconds 6
    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if (-not $svc -or $svc.Status -ne 'Running') { throw (Tr 'svc.notRunning' @($svc.Status)) }
    $proc = Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object -First 1
    if ($proc) {
        $owner = Invoke-CimMethod -InputObject $proc -MethodName GetOwner
        Write-Log (Tr 'svc.running' @($proc.ProcessId, $owner.Domain, $owner.User, $proc.SessionId))
    }
}

function Get-FileHolder([string]$Path) {
    # Wer haelt die Datei? OBS laedt den DirectShow-Filter und laesst sich weder durch einen
    # Frame-Server-Neustart noch durch Geduld bewegen (gemessen 2026-11-29: genau daran brach
    # der 1.1.2-Lauf ab). Der Name gehoert in die Meldung, sonst raetselt der Anwender.
    $names = @()
    foreach ($p in (Get-Process -ErrorAction SilentlyContinue)) {
        try {
            if ($p.Modules | Where-Object { $_.FileName -eq $Path }) {
                $names += ('{0} (PID {1})' -f $p.ProcessName, $p.Id)
            }
        } catch { }
    }
    return ($names -join ', ')
}

function Restart-FrameServerHost {
    # Der Host hat die Media-Source geladen; ohne Neustart bleibt die alte DLL im Prozess.
    $fs = Get-CimInstance Win32_Service -Filter "Name='FrameServer'" -ErrorAction SilentlyContinue
    if ($fs -and $fs.ProcessId -gt 0) {
        try {
            Stop-Process -Id $fs.ProcessId -Force
            Write-Log (Tr 'fs.killed' @($fs.ProcessId))
        } catch { Write-Log (Tr 'fs.stopFail' @($_.Exception.Message)) 'WARN' }
    } else { Write-Log (Tr 'fs.wasNotRunning') }

    # Erst weiter, wenn die DLL wirklich frei ist - sonst kopiert der naechste Schritt in eine
    # noch offene Datei.
    $dll = Join-Path $InstallDir $MediaSourceDll
    for ($i = 1; $i -le 20; $i++) {
        if (-not (Test-Path $dll)) { return }
        try { $h = [System.IO.File]::Open($dll, 'Open', 'ReadWrite', 'None'); $h.Close(); return }
        catch { Start-Sleep -Milliseconds 500 }
    }
    Write-Log (Tr 'fs.stillLocked' @(10)) 'WARN'
}

# --- 5) Verknuepfungen und Apps-Eintrag ---------------------------------------
function New-Shortcuts {
    if ($NoShortcuts) { Write-Log (Tr 'links.skipped'); return }
    Write-Log (Tr 'links.header')

    $preferred = Join-Path $ClientDir 'LunaBridge.Client.exe'
    $clientExe = if (Test-Path $preferred) { Get-Item $preferred }
                 else {
                     Get-ChildItem -Path $ClientDir -Filter '*.exe' -ErrorAction SilentlyContinue |
                         Where-Object { $_.Name -notlike '*createdump*' } | Select-Object -First 1
                 }
    if (-not $clientExe) { Write-Log (Tr 'links.noClient') 'WARN'; return }

    $shell = New-Object -ComObject WScript.Shell
    $targets = @(
        (Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\LunaBridge.lnk'),
        (Join-Path $env:PUBLIC 'Desktop\LunaBridge.lnk')
    )
    foreach ($lnk in $targets) {
        $s = $shell.CreateShortcut($lnk)
        $s.TargetPath       = $clientExe.FullName
        $s.WorkingDirectory = $ClientDir
        $s.Description      = (Tr 'links.desc')
        $s.Save()
        Write-Log "  $lnk"
    }
}

function Write-UninstallEntry {
    # Bevorzugt die Kopie in der Installation: der Ordner, aus dem installiert wurde, kann
    # geloescht werden - dann liefe die Deinstallation ins Leere.
    $ps = Join-Path $InstallScriptDir 'Install-LunaBridge.ps1'
    if (-not (Test-Path $ps)) { $ps = Join-Path $PSScriptRoot 'Install-LunaBridge.ps1' }
    # reg.exe versteht den PowerShell-Pfad HKLM:\... NICHT - es antwortete mit "Ungueltiger
    # Schluesselname" und der Eintrag fehlte deshalb in ALLEN bisherigen Installationen
    # (gemessen 2026-11-29: HKLM und HKCU waren leer, in "Apps & Features" stand nichts).
    New-Item -Path $UninstallKey -Force | Out-Null
    Set-ItemProperty -Path $UninstallKey -Name '(default)'      -Value 'LunaBridge' -Force
    Set-ItemProperty -Path $UninstallKey -Name 'DisplayName'    -Value 'LunaBridge (Insta360 Luna Ultra)' -Force
    $ver = (Get-Content (Join-Path $PayloadRoot 'VERSION') -First 1 -ErrorAction SilentlyContinue)
    if (-not $ver) { $ver = (Get-Content (Join-Path $InstallDir 'VERSION') -First 1 -ErrorAction SilentlyContinue) }
    Set-ItemProperty -Path $UninstallKey -Name 'DisplayVersion'  -Value "$ver" -Force
    Set-ItemProperty -Path $UninstallKey -Name 'Publisher'       -Value 'LunaBridge-Projekt' -Force
    Set-ItemProperty -Path $UninstallKey -Name 'InstallLocation' -Value $InstallDir -Force
    Set-ItemProperty -Path $UninstallKey -Name 'UninstallString' -Value ("powershell.exe -ExecutionPolicy Bypass -File `"$ps`" -Uninstall") -Force
    Write-Log (Tr 'apps.entry')
}

# --- 6) Verifikation ----------------------------------------------------------
function Test-Installation {
    Write-Log (Tr 'verify.header')
    $ok = $true

    $svc = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($svc -and $svc.Status -eq 'Running') { Write-Log (Tr 'verify.svcOk') }
    else { Write-Log (Tr 'verify.svcBad' @($svc.Status)) $script:LevelErr; $ok = $false }

    foreach ($pair in @(
        @{ Name = (Tr 'verify.mfName'); Key = "HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid\InprocServer32" },
        @{ Name = (Tr 'verify.dsName'); Key = "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid\InprocServer32" })) {
        if (Test-RegistryKey $pair.Key) { Write-Log (Tr 'verify.registered' @($pair.Name)) }
        else { Write-Log (Tr 'verify.keyMissing' @($pair.Name)) $script:LevelErr; $ok = $false }
    }

    if (Test-RegistryKey "HKLM:\SOFTWARE\Classes\CLSID\$OldClsid") { Write-Log (Tr 'verify.oldClsidHere') 'WARN' }
    else { Write-Log (Tr 'verify.oldClsidGone') }
    if (Get-ScheduledTask -TaskName $OldTaskName -ErrorAction SilentlyContinue) { Write-Log (Tr 'verify.oldTaskHere' @($OldTaskName)) 'WARN' }

    $log = Join-Path $InstallDir 'service.log'
    if (Test-Path $log) {
        $vcam = Get-Content $log -Tail 80 | Select-String -Pattern '\[vcam\]'
        if ($vcam) {
            $vcam | Select-Object -Last 3 | ForEach-Object { Write-Log ('  service.log | ' + $_.Line.Trim()) }
            if ($vcam | Select-String -Pattern 'WARNUNG|WARNING') { Write-Log (Tr 'verify.vcamWarn') 'WARN' }
        } else { Write-Log (Tr 'verify.noVcamLine') 'WARN' }
    } else { Write-Log (Tr 'verify.noLog') 'WARN' }

    Write-Log (Tr 'next.header')
    Write-Log (Tr 'next.1')
    Write-Log (Tr 'next.2')
    Write-Log (Tr 'next.3')
    Write-Log (Tr 'next.ds' @($FilterFriendly))
    Write-Log (Tr 'next.mf' @($VcamName))
    Write-Log (Tr 'next.diag')

    return $ok
}

# --- Uninstall ----------------------------------------------------------------
function Invoke-Uninstall {
    Write-Log (Tr 'uninst.header')

    foreach ($name in @($ServiceName, $Service2Name)) {
        $svc = Get-Service -Name $name -ErrorAction SilentlyContinue
        if (-not $svc) { Write-Log (Tr 'uninst.svcAbsent' @($name)); continue }
        if ($svc.Status -ne 'Stopped') { Stop-Service $name -Force -ErrorAction SilentlyContinue; Start-Sleep -Seconds 2 }
        & sc.exe delete $name | Out-Null
        Write-Log (Tr 'uninst.svcRemoved' @($name))
    }
    Get-Process -Name 'lunabridge-service' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue

    $ax = Join-Path $InstallDir $FilterAx
    if (Test-Path $ax) { Write-Log (Tr 'uninst.axUnreg' @((Invoke-Regsvr32 -Path $ax -Unregister))) }
    $ms = Join-Path $InstallDir $MediaSourceDll
    if (Test-Path $ms) { Write-Log (Tr 'uninst.msUnreg' @((Invoke-Regsvr32 -Path $ms -Unregister))) }

    foreach ($key in @("HKLM:\SOFTWARE\Classes\CLSID\$MediaSourceClsid",
                       "HKLM:\SOFTWARE\Classes\CLSID\$MediaSource2Clsid",
                       "HKLM:\SOFTWARE\Classes\CLSID\$FilterClsid",
                       "HKLM:\SOFTWARE\Classes\CLSID\$VcamCategoryClsid\Instance\$FilterClsid",
                       $UninstallKey)) {
        if (Test-RegistryKey $key) { Remove-Item -Path $key -Recurse -Force; Write-Log (Tr 'uninst.keyRemoved' @($key)) }
    }

    foreach ($lnk in @((Join-Path $env:ProgramData 'Microsoft\Windows\Start Menu\Programs\LunaBridge.lnk'),
                       (Join-Path $env:PUBLIC 'Desktop\LunaBridge.lnk'))) {
        if (Test-Path $lnk) { Remove-Item $lnk -Force; Write-Log (Tr 'uninst.keyRemoved' @($lnk)) }
    }

    # bin\ und install\ gehoeren mit dazu: das Deinstallations-Skript selbst liegt in install\,
    # es laeuft weiter (PowerShell hat es schon gelesen), die Ordner sind danach leer.
    foreach ($dir in @($AppDir, $ClientDir, $BinDir, $InstallScriptDir)) {
        if (Test-Path $dir) { Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue; Write-Log (Tr 'uninst.keyRemoved' @($dir)) }
    }

    if ($Purge -and (Test-Path $InstallDir)) {
        Remove-Item $InstallDir -Recurse -Force -ErrorAction SilentlyContinue
        Write-Log (Tr 'uninst.purged' @($InstallDir))
    } else {
        Write-Log (Tr 'uninst.kept' @($InstallDir))
    }
    Write-Log (Tr 'uninst.done')
}

# --- Ablauf -------------------------------------------------------------------
$langLabel = if ($script:IsGerman) { 'de' } else { 'en' }
Write-Log (Tr 'run.header' @($langLabel, $DryRun, $Uninstall, $Ip))
Write-Log (Tr 'run.logPath' @($LogPath))

if ($DryRun) {
    Write-Log (Tr 'dry.header')
    Test-Prereqs
    Test-Payload
    Write-Log (Tr 'dry.target' @($InstallDir))
    $ifIdx = Resolve-IfIndex
    $ifArg = if ($ifIdx -gt 0) { ' --if-index {0}' -f $ifIdx } else { '' }
    $ifG   = Resolve-IfGuid
    $guidArg = if ($ifG) { ' --if-guid "{0}"' -f $ifG } else { '' }
    $wlanDry = Resolve-WlanSsid
    $wlanArg = if ($wlanDry) { ' --wlan-ssid "{0}"' -f $wlanDry } else { '' }
    $qualityDry = Resolve-Quality
    Write-Log (Tr 'dry.service' @($ServiceName, (Join-Path $AppDir 'lunabridge-service.exe'), $Ip,
        (Join-Path $BinDir 'ffmpeg.exe'), $VcamName, ($ifArg + $guidArg + $wlanArg), $qualityDry.Args))
    if ($qualityDry.Text) { Write-Log (Tr 'dry.quality' @($qualityDry.Text)) }
    else { Write-Log (Tr 'dry.qualityOff') }
    Write-Log (Tr 'dry.reg' @($FilterClsid, $MediaSourceClsid))
    Write-Log (Tr 'dry.problems' @($script:Problems))
    if ($script:Problems -gt 0) { exit 1 }
    Write-Log (Tr 'dry.ok')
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

# Kamera 2 lief vor dem Update: wieder starten, sonst waere das Update fuer den Anwender ein
# Rueckschritt (der Dienst ist eigenstaendig, dieses Skript kennt nur seinen Namen).
if ($script:SecondWasRunning) {
    & sc.exe start $Service2Name | Out-Null
    Start-Sleep -Seconds 3
    Write-Log (Tr 'svc.secondRestarted' @($Service2Name))
}

New-Shortcuts
Write-UninstallEntry

$ok = Test-Installation
Write-Log ($(if ($ok) { Tr 'done.ok' } else { Tr 'done.warn' }))

# Nach einem Update die Oberflaeche wieder starten: der Aufrufer (die Oberflaeche selbst) hat sie
# beendet, damit ihre EXE nicht gesperrt ist.
if ($StartClient) {
    $clientExe = Join-Path $ClientDir 'LunaBridge.Client.exe'
    if (Test-Path $clientExe) {
        Write-Log (Tr 'done.startClient' @($clientExe))
        Start-Process -FilePath $clientExe -WorkingDirectory $ClientDir
    } else { Write-Log (Tr 'done.startClientMissing' @($clientExe)) 'WARN' }
}

if (-not $ok) { exit 1 }
