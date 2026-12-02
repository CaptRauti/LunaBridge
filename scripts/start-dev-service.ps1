# Dev-Dienst (Kamera 1) aus bin\Debug starten, ohne die SCM-Dienste anzufassen.
# Ausgabe in eine Logdatei, damit die Startzeilen pruefbar sind.
$exe = 'C:\Users\stefa\source\repos\LunaBridge\src\LunaBridge.Service\bin\Debug\net8.0-windows10.0.19041.0\lunabridge-service.exe'
$log = 'C:\ProgramData\LunaBridge\dev-service.log'
if (-not (Test-Path $exe)) { Write-Output "FEHLT: $exe"; exit 1 }
Get-Process lunabridge-service -ErrorAction SilentlyContinue |
    Where-Object { $_.SessionId -eq 1 } |
    ForEach-Object { Write-Output "laeuft schon: PID $($_.Id)"; exit 0 }
$p = Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) `
    -RedirectStandardOutput $log -RedirectStandardError "$log.err" -PassThru
Start-Sleep -Seconds 4
Write-Output "gestartet: PID $($p.Id) Session $($p.SessionId)"
Write-Output "--- log ---"
if (Test-Path $log) { Get-Content $log -Tail 12 }
