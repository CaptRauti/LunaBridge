# Testet, ob die virtuelle Kamera einen Dienst-Neustart ueberlebt (lifetime=System).
# Ohne Kamera-Hardware testbar: das Geraet muss auch bei GESTOPPTEM Dienst in der
# DirectShow-Liste stehen bleiben. Muss erhoeht laufen.
$ffmpeg = 'C:\ProgramData\LunaBridge\bin\ffmpeg.exe'
$out = 'C:\ProgramData\LunaBridge\vcam-restart-test.txt'
function W([string]$m) { $m; $m | Out-File $out -Append -Encoding utf8 }
function Devices { (& $ffmpeg -hide_banner -list_devices true -f dshow -i dummy 2>&1 | Select-String 'Windows virtuelle Kamera') -join ' /// ' }

"=== vcam-restart-test $(Get-Date -Format 'HH:mm:ss') ===" | Out-File $out -Encoding utf8
$fail = 0
foreach ($name in @('LunaBridge', 'LunaBridge2')) {
    W "--- $name ---"
    W ("Kommandos: " + ((Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object -ExpandProperty CommandLine) -join ' || '))
    $before = Devices; W "vorher   : $before"
    $s = Get-Service $name; $was = $s.Status
    if ($was -ne 'Stopped') { Stop-Service $name -Force; $s.WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Stopped, [TimeSpan]::FromSeconds(30)) }
    Start-Sleep -Seconds 3
    $stopped = Devices; W "gestoppt : $stopped"
    $lbl = if ($name -eq 'LunaBridge') { 'LunaBridge (' } else { 'LunaBridge 2 (' }
    if ($stopped -like "*$lbl*") { W "  -> Kamera hat den Stop UEBERLEBT" } else { W "  -> FEHLER: Kamera war beim Stop weg"; $fail++ }
    Start-Service $name; (Get-Service $name).WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Running, [TimeSpan]::FromSeconds(60)); Start-Sleep -Seconds 6
    $after = Devices; W "nach Start: $after"
    if ($after -like "*$lbl*") { W "  -> Kamera wieder da (kein Duplikat erwartet)" } else { W "  -> FEHLER: Kamera fehlt nach Start"; $fail++ }
}
W "fehler=$fail"
W '=== Ende ==='
