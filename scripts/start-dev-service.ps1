# Dev-Dienst (Kamera 1) aus bin\Debug starten, ohne die SCM-Dienste anzufassen.
# Ausgabe in eine Logdatei, damit die Startzeilen pruefbar sind.
#
# Kamera 1 ist "Luna Ultra XXXXXX.OSC" an Adapter E076D542-5CB9-4781-B498-A8702205FD78 (WLAN 3) - so
# startet auch der installierte Dienst LunaBridge. Seit dem zweiten Dienst (LunaBridge2, Kamera 2
# "Luna Ultra 9SVKRS.OSC", WLAN 4) sind ZWEI Kamera-WLANs gespeichert; ohne --wlan-ssid raet der Dienst nicht,
# laesst den Adapter stehen und der Link kommt nie hoch ("mehrere Kamera-WLANs gespeichert ... nicht
# eindeutig", connected=False - gemessen 03.12.2026). Darum SSID und Adapter-GUID hier fest.
#
# Der Aufruf kehrt zurueck, sobald der Dienst laeuft - er wartet NICHT auf dessen Ende.
param(
    [string]$WlanSsid = 'Luna Ultra XXXXXX.OSC',
    [string]$IfGuid   = 'E076D542-5CB9-4781-B498-A8702205FD78'
)

$exe = 'C:\Users\stefa\source\repos\LunaBridge\src\LunaBridge.Service\bin\Debug\net8.0-windows10.0.19041.0\lunabridge-service.exe'
$log = 'C:\ProgramData\LunaBridge\dev-service.log'
if (-not (Test-Path $exe)) { Write-Output "FEHLT: $exe"; exit 1 }

# Die nativen Artefakte der virtuellen Kamera werden nur in Release gebaut; ohne sie meldet der
# Debug-Dienst "[vcam] WARNUNG: 'LunaBridgeVcamHost.dll' nicht gefunden" und OBS/Teams sehen
# nichts. Also einmal daneben kopieren, damit der Dev-Lauf dasselbe kann wie der Dienst.
$repo = 'C:\Users\stefa\source\repos\LunaBridge'
$outDir = Split-Path $exe
foreach ($n in @(
    @{ Src = "$repo\native\LunaBridge.VcamHost\x64\Release\LunaBridgeVcamHost.dll";        Dst = 'LunaBridgeVcamHost.dll' },
    @{ Src = "$repo\native\LunaBridge.MediaSource\x64\Release\LunaBridgeMediaSource.dll";  Dst = 'LunaBridgeMediaSource.dll' }))
{
    if ((Test-Path $n.Src) -and -not (Test-Path (Join-Path $outDir $n.Dst))) {
        Copy-Item $n.Src (Join-Path $outDir $n.Dst)
        Write-Output "kopiert: $($n.Dst)"
    }
}

Get-Process lunabridge-service -ErrorAction SilentlyContinue |
    Where-Object { $_.SessionId -eq 1 } |
    ForEach-Object { Write-Output "laeuft schon: PID $($_.Id)"; exit 0 }
$svcArgs = @('--vcam-access', 'current', '--wlan-ssid', "`"$WlanSsid`"", '--if-guid', $IfGuid)
$p = Start-Process -FilePath $exe -WorkingDirectory $outDir `
    -ArgumentList $svcArgs `
    -RedirectStandardOutput $log -RedirectStandardError "$log.err" -PassThru
Start-Sleep -Seconds 6
Write-Output "gestartet: PID $($p.Id) Session $($p.SessionId) SSID '$WlanSsid'"
Write-Output "--- log ($log) ---"

# Der Dienst haelt die Logdatei offen; ein normales Get-Content kann daran haengen bleiben - der
# Startaufruf lief damit in den Timeout, obwohl der Dienst lief (gemessen 03.12.2026). Darum ReadWrite.
try {
    $fs = [System.IO.File]::Open($log, 'Open', 'Read', 'ReadWrite')
    $sr = New-Object System.IO.StreamReader($fs)
    $text = $sr.ReadToEnd(); $sr.Close(); $fs.Close()
    (($text -split "`r?`n") | Where-Object { $_ -ne '' } | Select-Object -Last 15) -join "`n"
} catch {
    Write-Output "Log nicht lesbar: $($_.Exception.Message)"
}
