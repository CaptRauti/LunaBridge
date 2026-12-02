# Dev-Dienst (Kamera 1) aus bin\Debug starten, ohne die SCM-Dienste anzufassen.
# Ausgabe in eine Logdatei, damit die Startzeilen pruefbar sind.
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
$p = Start-Process -FilePath $exe -WorkingDirectory $outDir `
    -ArgumentList '--vcam-access', 'current' `
    -RedirectStandardOutput $log -RedirectStandardError "$log.err" -PassThru
Start-Sleep -Seconds 4
Write-Output "gestartet: PID $($p.Id) Session $($p.SessionId)"
Write-Output "--- log ---"
if (Test-Path $log) { Get-Content $log -Tail 12 }
