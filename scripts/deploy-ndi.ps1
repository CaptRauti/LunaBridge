# Deployt den Dienst nach C:\ProgramData\LunaBridge\app und startet beide Dienste neu.
#
# WICHTIG: Das app-Verzeichnis ist eine SELF-CONTAINED-Installation (eigene coreclr.dll,
# hostfxr.dll, runtimeconfig mit "includedFrameworks"). Ein Kopieren der Ausgabe aus
# bin\Debug (framework-dependent, runtimeconfig mit "framework") macht den Dienst
# startunfaehig: "You must install or update .NET to run this application. No frameworks
# were found." Deshalb wird hier korrekt self-contained publiziert und das komplette
# Publish-Verzeichnis uebernommen.
#
# Erhoeht ausfuehren (Dienst-Neustart braucht Admin).
$out      = 'C:\ProgramData\LunaBridge\deploy-ndi.txt'
$repo     = 'C:\Users\stefa\source\repos\LunaBridge'
$project  = Join-Path $repo 'src\LunaBridge.Service\LunaBridge.Service.csproj'
$dst      = 'C:\ProgramData\LunaBridge\app'
$stage    = Join-Path $env:TEMP ('lunabridge-publish-' + (Get-Date -Format 'HHmmss'))
$services = @('LunaBridge', 'LunaBridge2')

function Log($m) { $m | Out-File $out -Append -Encoding utf8 }

$elevated = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
"=== deploy-ndi $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') elevated=$elevated ===" | Out-File $out -Encoding utf8
if (-not $elevated) { Log 'ABBRUCH: nicht erhoeht'; exit 1 }

# 1. Self-contained publizieren - gleiche Parameter wie packaging\build-release.ps1.
Log "publish -> $stage"
& dotnet publish $project -c Release -r win-x64 --self-contained true -o $stage 2>&1 | Out-File $out -Append -Encoding utf8
if ($LASTEXITCODE -ne 0) { Log "ABBRUCH: dotnet publish fehlgeschlagen ($LASTEXITCODE)"; exit 1 }

# 2. Sicherheitsnetz: das Ergebnis MUSS self-contained sein.
$rc = Join-Path $stage 'lunabridge-service.runtimeconfig.json'
if (-not (Select-String -Path $rc -Pattern 'includedFrameworks' -Quiet)) {
    Log 'ABBRUCH: Publish ist nicht self-contained (includedFrameworks fehlt) - app-Verzeichnis unveraendert'
    exit 1
}

# 3. Dienste stoppen.
foreach ($svc in $services) {
    try {
        $s = Get-Service $svc -ErrorAction Stop
        if ($s.Status -ne 'Stopped') {
            Stop-Service $svc -Force
            $s.WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Stopped, [TimeSpan]::FromSeconds(30))
        }
        Log "stopped $svc"
    } catch { Log "STOP ERROR $svc : $($_.Exception.Message)" }
}
Start-Sleep -Seconds 2

# 4. Publish-Verzeichnis uebernehmen. Bewusst /E statt /MIR: das Publish-Ergebnis enthaelt
#    NICHT alle Dateien, die im app-Verzeichnis leben muessen - LunaBridgeVcamHost.dll (die
#    virtuelle Kamera, von der Media-Foundation-Registrierung aus app\ geladen) und VERSION
#    kommen aus dem Paketbau bzw. dem Installer dazu. Mit /MIR loescht der Deploy sie, und die
#    virtuelle Kamera ist danach ohne Fehlermeldung kaputt. Veraltete Dateien bleiben dafuer
#    liegen - das ist der harmlosere Fehler.
& robocopy $stage $dst /E /NFL /NDL /NJH /NJS /NP | Out-Null
Log "robocopy exit=$LASTEXITCODE (0-7 = ok)"

# 5. Starten.
foreach ($svc in $services) {
    try { Start-Service $svc; Log "started $svc" }
    catch { Log "START ERROR $svc : $($_.Exception.Message)" }
}

Start-Sleep -Seconds 8
Get-Service $services | ForEach-Object { Log "$($_.Name) = $($_.Status)" }
Log "deployed Core.dll: $((Get-Item (Join-Path $dst 'LunaBridge.Core.dll')).LastWriteTime)"
Log '=== fertig ==='
Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue
