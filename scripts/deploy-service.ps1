# Deployt den neu gebauten Dienst nach C:\ProgramData\LunaBridge\app und startet ihn neu.
# Muss erhoeht laufen (die DLLs sind im laufenden Prozess gesperrt).
$out = 'C:\ProgramData\LunaBridge\deploy-out.txt'
$src = 'C:\Users\stefa\source\repos\LunaBridge\src\LunaBridge.Service\bin\Debug\net8.0-windows10.0.19041.0'
$dst = 'C:\ProgramData\LunaBridge\app'

"=== deploy $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') ===" | Out-File $out -Encoding utf8
"erhoeht: $(([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))" | Out-File $out -Append -Encoding utf8

try {
    $svc = Get-Service LunaBridge -ErrorAction Stop
    if ($svc.Status -ne 'Stopped') {
        Stop-Service LunaBridge -Force
        $svc.WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Stopped, [TimeSpan]::FromSeconds(25))
        "Dienst gestoppt" | Out-File $out -Append -Encoding utf8
    } else {
        "Dienst war bereits gestoppt" | Out-File $out -Append -Encoding utf8
    }
} catch {
    "Stop-Fehler: $($_.Exception.Message)" | Out-File $out -Append -Encoding utf8
}

Start-Sleep -Seconds 2

$files = @(
    'lunabridge-service.exe', 'lunabridge-service.dll', 'lunabridge-service.pdb',
    'lunabridge-service.deps.json', 'lunabridge-service.runtimeconfig.json',
    'LunaBridge.Core.dll', 'LunaBridge.Core.pdb'
)
foreach ($f in $files) {
    try {
        Copy-Item (Join-Path $src $f) (Join-Path $dst $f) -Force -ErrorAction Stop
    } catch {
        "KOPIER-FEHLER $f : $($_.Exception.Message)" | Out-File $out -Append -Encoding utf8
    }
}
"Dateien kopiert" | Out-File $out -Append -Encoding utf8

try {
    Start-Service LunaBridge
    Start-Sleep -Seconds 8
    $s = Get-Service LunaBridge
    "Dienst: $($s.Status)" | Out-File $out -Append -Encoding utf8
} catch {
    "Start-Fehler: $($_.Exception.Message)" | Out-File $out -Append -Encoding utf8
}

"Core.dll im Ziel: $((Get-Item (Join-Path $dst 'LunaBridge.Core.dll')).LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))" | Out-File $out -Append -Encoding utf8
"service.exe im Ziel: $((Get-Item (Join-Path $dst 'lunabridge-service.exe')).LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))" | Out-File $out -Append -Encoding utf8
"=== Ende ===" | Out-File $out -Append -Encoding utf8
