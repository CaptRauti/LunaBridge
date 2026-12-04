# Startet beide LunaBridge-Dienste neu (nach Reparatur des app-Verzeichnisses).
# Erhoeht ausfuehren.
$out = 'C:\ProgramData\LunaBridge\start-services.txt'
$elevated = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
"=== start-services $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') elevated=$elevated ===" | Out-File $out -Encoding utf8
if (-not $elevated) { "ABBRUCH: nicht erhoeht" | Out-File $out -Append -Encoding utf8; exit 1 }

foreach ($svc in 'LunaBridge', 'LunaBridge2') {
    try {
        Start-Service $svc
        "started $svc" | Out-File $out -Append -Encoding utf8
    } catch {
        "START ERROR $svc : $($_.Exception.Message)" | Out-File $out -Append -Encoding utf8
    }
}

Start-Sleep -Seconds 8
Get-Service LunaBridge, LunaBridge2 | ForEach-Object { "$($_.Name) = $($_.Status)" | Out-File $out -Append -Encoding utf8 }
"=== fertig ===" | Out-File $out -Append -Encoding utf8
