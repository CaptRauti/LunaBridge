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
    W ("commands: " + ((Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object -ExpandProperty CommandLine) -join ' || '))
    $before = Devices; W "before   : $before"
    $s = Get-Service $name; $was = $s.Status
    if ($was -ne 'Stopped') { Stop-Service $name -Force; $s.WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Stopped, [TimeSpan]::FromSeconds(30)) }
    Start-Sleep -Seconds 3
    $stopped = Devices; W "stopped  : $stopped"
    $lbl = if ($name -eq 'LunaBridge') { 'LunaBridge (' } else { 'LunaBridge 2 (' }
    if ($stopped -like "*$lbl*") { W "  -> camera survived the stop" } else { W "  -> ERROR: camera was gone during the stop"; $fail++ }
    Start-Service $name; (Get-Service $name).WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Running, [TimeSpan]::FromSeconds(60)); Start-Sleep -Seconds 6
    $after = Devices; W "after start: $after"
    if ($after -like "*$lbl*") { W "  -> camera is back (no duplicate expected)" } else { W "  -> ERROR: camera missing after start"; $fail++ }
}
W "errors=$fail"
W '=== end ==='
