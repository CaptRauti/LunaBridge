# Stellt beide LunaBridge-Dienste auf MFVirtualCameraLifetime_System um, verteilt den neu
# gebauten Dienst und die neue LunaBridgeVcamHost.dll (mit LunaBridgeVcamDetach).
#
# Warum: mit --vcam-lifetime session haengt die virtuelle Kamera am Dienstprozess. Jeder
# Dienst-Neustart reisst das Geraet unter laufendem OBS weg -> OBS friert auf dem letzten
# Bild ein. Mit lifetime=System bleibt das Geraet registriert, OBS behaelt seinen Pin und
# das Bild laeuft nach dem Neustart von selbst weiter.
#
# Muss erhoeht laufen. Ergebnis steht in C:\ProgramData\LunaBridge\deploy-vcam-system.txt.
$out = 'C:\ProgramData\LunaBridge\deploy-vcam-system.txt'
$src = 'C:\Users\stefa\source\repos\LunaBridge\src\LunaBridge.Service\bin\Debug\net8.0-windows10.0.19041.0'
$native = 'C:\Users\stefa\source\repos\LunaBridge\native\LunaBridge.VcamHost\x64\Release\LunaBridgeVcamHost.dll'
$dst = 'C:\ProgramData\LunaBridge\app'
$ffmpeg = 'C:\ProgramData\LunaBridge\bin\ffmpeg.exe'
$services = @('LunaBridge2', 'LunaBridge')
$files = @(
    'lunabridge-service.exe', 'lunabridge-service.dll', 'lunabridge-service.pdb',
    'lunabridge-service.deps.json', 'lunabridge-service.runtimeconfig.json',
    'LunaBridge.Core.dll', 'LunaBridge.Core.pdb', 'LunaBridgeVcamHost.dll'
)

function W([string]$m) { $m | Out-File $out -Append -Encoding utf8 }

"=== deploy-vcam-system $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') ===" | Out-File $out -Encoding utf8
$elev = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
W "erhoeht: $elev"
if (-not $elev) { W 'ABBRUCH: muss erhoeht laufen'; exit 1 }

# 1) Dienste stoppen
foreach ($name in $services) {
    try {
        $s = Get-Service $name -ErrorAction Stop
        if ($s.Status -ne 'Stopped') {
            Stop-Service $name -Force
            $s.WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Stopped, [TimeSpan]::FromSeconds(25))
            W "$name gestoppt (war $($s.Status))"
        } else { W "$name war bereits gestoppt" }
    } catch { W "Stop-Fehler $name : $($_.Exception.Message)" }
}
Start-Sleep -Seconds 2

# 2) Dateien kopieren (inkl. der neuen VcamHost-DLL mit Detach-Export)
foreach ($f in $files) {
    $from = if ($f -eq 'LunaBridgeVcamHost.dll') { $native } else { Join-Path $src $f }
    try { Copy-Item $from (Join-Path $dst $f) -Force -ErrorAction Stop }
    catch { W "KOPIER-FEHLER $f : $($_.Exception.Message)" }
}
W 'Dateien kopiert'

# 3) Startbefehl umstellen: --vcam-lifetime session -> system.
#    ImagePath kommt roh aus der Registry, damit die Maskierung der Argumente
#    (z. B. --vcam-name \"LunaBridge 2\") unveraendert bleibt - sc.exe verbiegt sie.
$key = 'HKLM:\SYSTEM\CurrentControlSet\Services'
foreach ($name in $services) {
    try {
        $old = (Get-ItemProperty -Path (Join-Path $key $name) -Name ImagePath -ErrorAction Stop).ImagePath
        if ($old -notmatch '--vcam-lifetime') { W "$name : kein --vcam-lifetime im ImagePath - unveraendert"; continue }
        $new = $old -replace '--vcam-lifetime session', '--vcam-lifetime system'
        if ($new -eq $old) { W "$name : ImagePath steht schon auf system" }
        else {
            Set-ItemProperty -Path (Join-Path $key $name) -Name ImagePath -Value $new -Type ExpandString
            W "$name : ImagePath umgestellt (session -> system)"
        }
    } catch { W "ImagePath-Fehler $name : $($_.Exception.Message)" }
}

# 4) Dienste starten
foreach ($name in $services) {
    try {
        Start-Service $name
        Start-Sleep -Seconds 6
        W "$name : $((Get-Service $name).Status)"
    } catch { W "Start-Fehler $name : $($_.Exception.Message)" }
}

Start-Sleep -Seconds 3
W "VcamHost im Ziel: $((Get-Item (Join-Path $dst 'LunaBridgeVcamHost.dll')).LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))"
try {
    $devs = & $ffmpeg -hide_banner -list_devices true -f dshow -i dummy 2>&1 | Select-String '"LunaBridge'
    W "Kameras: $($devs -join ' | ')"
} catch { W "Geräteliste fehlgeschlagen: $($_.Exception.Message)" }
W '=== Ende ==='
