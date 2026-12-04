# Deployt die GUI nach C:\ProgramData\LunaBridge\client und startet sie neu.
# Ruehrt die Dienste NICHT an - die Kamera-Feeds und NDI-Empfaenger laufen weiter.
#
# Wie beim Dienst gilt: das client-Verzeichnis ist SELF-CONTAINED (eigene coreclr.dll,
# runtimeconfig mit "includedFrameworks"). Nie die framework-dependent Ausgabe aus bin\Debug
# darueber kopieren, sonst startet die GUI nicht mehr.
$out     = 'C:\ProgramData\LunaBridge\deploy-client.txt'
$repo    = 'C:\Users\stefa\source\repos\LunaBridge'
$project = Join-Path $repo 'src\LunaBridge.Client\LunaBridge.Client.csproj'
$dst     = 'C:\ProgramData\LunaBridge\client'
$stage   = Join-Path $env:TEMP ('lunabridge-client-' + (Get-Date -Format 'HHmmss'))

function Log($m) { $m | Out-File $out -Append -Encoding utf8 }
"=== deploy-client $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') ===" | Out-File $out -Encoding utf8

# 1. Self-contained publizieren.
Log "publish -> $stage"
& dotnet publish $project -c Release -r win-x64 --self-contained true -o $stage 2>&1 | Out-File $out -Append -Encoding utf8
if ($LASTEXITCODE -ne 0) { Log "ABBRUCH: dotnet publish fehlgeschlagen ($LASTEXITCODE)"; exit 1 }

# 2. Sicherheitsnetz.
$rc = Join-Path $stage 'LunaBridge.Client.runtimeconfig.json'
if (-not (Select-String -Path $rc -Pattern 'includedFrameworks' -Quiet)) {
    Log 'ABBRUCH: Publish ist nicht self-contained - client-Verzeichnis unveraendert'
    exit 1
}

# 3. Nur die GUI beenden (die Dienste bleiben an).
Get-Process LunaBridge.Client -ErrorAction SilentlyContinue | ForEach-Object {
    Log "beende Client PID $($_.Id)"
    $_.CloseMainWindow() | Out-Null
    Start-Sleep -Seconds 2
    if (-not $_.HasExited) { $_.Kill() }
    $_.WaitForExit(10000) | Out-Null
}
Start-Sleep -Seconds 1

# 4. Uebernehmen.
& robocopy $stage $dst /MIR /NFL /NDL /NJH /NJS /NP | Out-Null
Log "robocopy exit=$LASTEXITCODE (0-7 = ok)"

# 5. GUI wieder starten.
try {
    Start-Process (Join-Path $dst 'LunaBridge.Client.exe')
    Log "Client gestartet"
} catch { Log "START ERROR: $($_.Exception.Message)" }

Log "deployed Client.dll: $((Get-Item (Join-Path $dst 'LunaBridge.Client.dll')).LastWriteTime)"
Log '=== fertig ==='
Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue
