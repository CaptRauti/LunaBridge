<#
  start-bridge.ps1 - LunaBridge-Bildkette starten und pruefen (idempotent).

  Reihenfolge: Service (genau EINE Instanz) -> Live-Control-GUI -> VCamSample
  (Ring -> virtuelle Kamera) -> Consumer (OBS/Zoom/Teams), muss der Benutzer waehlen.

  Hintergrund: VCamSample wird von nichts automatisch gestartet und beendet sich
  ohne Ereignislog-Eintrag. Fehlt er, zeigt OBS kein Bild, obwohl der Service
  sauber mit ~30 fps in den Ring schreibt. Das ist die haeufigste Ursache fuer
  "kein Bild" und die erste Pruefung.
#>
$ErrorActionPreference = 'Continue'
$client = 'C:\Users\stefa\source\repos\LunaBridge\src\LunaBridge.Client\bin\Release\net8.0-windows10.0.19041.0\LunaBridge.Client.exe'
$vcam   = 'C:\Users\stefa\source\repos\vcam-spike\x64\Release\VCamSample.exe'
$pipe   = 'lunabridge-control'

function Get-Running([string]$n) { @(Get-Process $n -ErrorAction SilentlyContinue) }

# 1) Service - nur EINE Instanz darf die Kamerasitzung halten
$svc = Get-Running 'lunabridge-service'
if ($svc.Count -eq 0) {
    Write-Output "1/3 Service laeuft nicht -> sc start LunaBridge (braucht Admin)"
    sc.exe start LunaBridge | Out-Null
    Start-Sleep -Seconds 6
    $svc = Get-Running 'lunabridge-service'
}
if ($svc.Count -gt 1) {
    Write-Output ("1/3 WARNUNG: " + $svc.Count + " Service-Instanzen (IDs " + (($svc | ForEach-Object Id) -join ', ') + ") - zwei Clients schliessen die Kameraseite. Nur eine behalten!")
} elseif ($svc.Count -eq 1) {
    Write-Output ("1/3 Service: PID " + $svc[0].Id)
} else {
    Write-Output "1/3 Service: FEHLT"
}

# 2) Live-Control-GUI - verbindet nur auf Klick
$cl = Get-Running 'LunaBridge.Client'
if ($cl.Count -gt 0) {
    Write-Output ("2/3 Client: PID " + $cl[0].Id + " - im Fenster 'Verbinden' -> 'Live anfordern' (macht die GUI nicht von selbst)")
} else {
    Start-Process $client -WorkingDirectory (Split-Path $client)
    Start-Sleep -Seconds 6
    Write-Output "2/3 Client: gestartet - jetzt im Fenster 'Verbinden' -> 'Live anfordern' klicken"
}

# 3) VCamSample - der Konsument, der den Ring als virtuelle Kamera bereitstellt
$vc = Get-Running 'VCamSample'
if ($vc.Count -gt 0) {
    Write-Output ("3/3 VCamSample: PID " + $vc[0].Id)
} elseif (Test-Path $vcam) {
    Start-Process $vcam -WorkingDirectory (Split-Path $vcam)
    Start-Sleep -Seconds 5
    $vc = Get-Running 'VCamSample'
    if ($vc.Count -gt 0) { Write-Output ("3/3 VCamSample: gestartet PID " + $vc[0].Id) }
    else { Write-Output "3/3 VCamSample: START FEHLGESCHLAGEN - Konsolenfenster pruefen" }
} else {
    Write-Output "3/3 VCamSample: EXE FEHLT ($vcam) - erst vcam-spike bauen"
}

# Beweis: Ring-/Verbindungsstatus ueber die Steuerpipe
try {
    $c = [System.IO.Pipes.NamedPipeClientStream]::new('.', $pipe, [System.IO.Pipes.PipeDirection]::InOut)
    $c.Connect(3000)
    $w = New-Object System.IO.StreamWriter($c); $w.AutoFlush = $true
    $r = New-Object System.IO.StreamReader($c)
    $w.WriteLine('{"Command":"status"}')
    Write-Output ("Status: " + $r.ReadLine())
    $c.Dispose()
} catch {
    Write-Output ("Steuerpipe nicht erreichbar: " + $_.Exception.Message)
}
Write-Output "4/4 Consumer (OBS/Kamera-App) muss ein Bild zeigen - OBS-Statusleiste: '30.00 / 30.00 FPS'."
