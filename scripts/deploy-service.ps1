# Deployt den neu gebauten Dienst nach C:\ProgramData\LunaBridge\app und startet ihn neu.
# Muss erhoeht laufen (die DLLs sind im laufenden Prozess gesperrt).
#
# NICHT MEHR BENUTZEN. Dieses Skript kopiert die AUSGABE AUS bin\Debug - die ist
# framework-dependent (runtimeconfig ohne "includedFrameworks"), das Zielverzeichnis app\ ist
# aber self-contained. Danach startet der Dienst nicht mehr: "You must install or update .NET to
# run this application. No frameworks were found." Ausserdem kennt es nur den ersten Dienst.
# Richtig ist scripts\deploy-ndi.ps1 (publiziert self-contained, stoppt und startet beide Dienste).
Write-Error 'deploy-service.ps1 ist veraltet - bitte scripts\deploy-ndi.ps1 verwenden (self-contained, beide Dienste).'
exit 1

$out = 'C:\ProgramData\LunaBridge\deploy-out.txt'
$src = 'C:\Users\stefa\source\repos\LunaBridge\src\LunaBridge.Service\bin\Debug\net8.0-windows10.0.19041.0'
$dst = 'C:\ProgramData\LunaBridge\app'

"=== deploy $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') ===" | Out-File $out -Encoding utf8
"elevated: $(([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))" | Out-File $out -Append -Encoding utf8

try {
    $svc = Get-Service LunaBridge -ErrorAction Stop
    if ($svc.Status -ne 'Stopped') {
        Stop-Service LunaBridge -Force
        $svc.WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Stopped, [TimeSpan]::FromSeconds(25))
        "service stopped" | Out-File $out -Append -Encoding utf8
    } else {
        "service was already stopped" | Out-File $out -Append -Encoding utf8
    }
} catch {
    "stop error: $($_.Exception.Message)" | Out-File $out -Append -Encoding utf8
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
        "COPY ERROR $f : $($_.Exception.Message)" | Out-File $out -Append -Encoding utf8
    }
}
"files copied" | Out-File $out -Append -Encoding utf8

try {
    Start-Service LunaBridge
    Start-Sleep -Seconds 8
    $s = Get-Service LunaBridge
    "service: $($s.Status)" | Out-File $out -Append -Encoding utf8
} catch {
    "start error: $($_.Exception.Message)" | Out-File $out -Append -Encoding utf8
}

"Core.dll in target: $((Get-Item (Join-Path $dst 'LunaBridge.Core.dll')).LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))" | Out-File $out -Append -Encoding utf8
"service.exe in target: $((Get-Item (Join-Path $dst 'lunabridge-service.exe')).LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))" | Out-File $out -Append -Encoding utf8
"=== end ===" | Out-File $out -Append -Encoding utf8
