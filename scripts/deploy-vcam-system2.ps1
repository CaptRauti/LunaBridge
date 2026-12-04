# Deployt den LunaBridge-Dienst korrekt nach C:\ProgramData\LunaBridge\app und stellt beide
# Dienste auf --vcam-lifetime system.
#
# Wichtig (Lehre aus dem kaputten Deploy am 04.12.): C:\ProgramData\LunaBridge\app ist eine
# SELF-CONTAINED-Installation (coreclr.dll, hostfxr.dll, mscordaccore_amd64_amd64_8.0.31...).
# Liegt hostfxr.dll neben der exe, sucht der Host die Runtime NUR im App-Verzeichnis. Eine
# framework-abhaengige runtimeconfig.json (aus bin\Debug oder bin\Release) laesst den Dienst
# deshalb mit "No frameworks were found" sterben -> SCM-Fehler 1053/7009. Immer mit
#   dotnet publish -c Release -r win-x64 --self-contained true
# publizieren, niemals einzelne Dateien aus bin\ hineinkopieren.
#
# Muss erhoeht laufen. Protokoll: C:\ProgramData\LunaBridge\deploy-vcam-system.txt
$out = 'C:\ProgramData\LunaBridge\deploy-vcam-system.txt'
$proj = 'C:\Users\stefa\source\repos\LunaBridge\src\LunaBridge.Service\LunaBridge.Service.csproj'
$native = 'C:\Users\stefa\source\repos\LunaBridge\native\LunaBridge.VcamHost\x64\Release\LunaBridgeVcamHost.dll'
$dst = 'C:\ProgramData\LunaBridge\app'
$ffmpeg = 'C:\ProgramData\LunaBridge\bin\ffmpeg.exe'
$services = @('LunaBridge2', 'LunaBridge')

function W([string]$m) { $m | Out-File $out -Append -Encoding utf8 }

"=== deploy-vcam-system $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') ===" | Out-File $out -Encoding utf8
$elev = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
W "erhoeht: $elev"
if (-not $elev) { W 'ABBRUCH: muss erhoeht laufen'; exit 1 }

# 1) Dienste stoppen
foreach ($name in $services) {
    try {
        $s = Get-Service $name -ErrorAction Stop
        $was = $s.Status
        if ($s.Status -ne 'Stopped') {
            Stop-Service $name -Force
            $s.WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Stopped, [TimeSpan]::FromSeconds(30))
        }
        W "$name gestoppt (war $was)"
    } catch { W "Stop-Fehler $name : $($_.Exception.Message)" }
}
Start-Sleep -Seconds 2
W ("Dienste jetzt: " + ((Get-Service $services -ErrorAction SilentlyContinue | ForEach-Object { $_.Name + '=' + $_.Status }) -join ', '))

# 2) Self-contained publizieren (siehe Kopfkommentar)
$pub = 'C:\ProgramData\LunaBridge\publish-tmp'
Remove-Item $pub -Recurse -Force -ErrorAction SilentlyContinue
$log = & dotnet publish $proj -c Release -r win-x64 --self-contained true -o $pub --nologo -v minimal 2>&1
W "publish exit=$LASTEXITCODE"
if ($LASTEXITCODE -ne 0) { W ($log | Select-Object -Last 25 | Out-String); W 'ABBRUCH: publish fehlgeschlagen'; exit 1 }

# 3) Publish-Ergebnis uebernehmen
$count = 0
Get-ChildItem $pub -Recurse -Force | ForEach-Object {
    $rel = $_.FullName.Substring($pub.Length + 1)
    $target = Join-Path $dst $rel
    if ($_.PSIsContainer) { New-Item -ItemType Directory -Path $target -Force | Out-Null }
    else {
        New-Item -ItemType Directory -Path (Split-Path $target -Parent) -Force | Out-Null
        Copy-Item $_.FullName $target -Force
        $count++
    }
}
Copy-Item $native (Join-Path $dst 'LunaBridgeVcamHost.dll') -Force
W "publish uebernommen (Dateien: $count)"
Remove-Item $pub -Recurse -Force -ErrorAction SilentlyContinue

# 4) ImagePath: --vcam-lifetime session -> system. Roh aus der Registry lesen, damit die
#    Maskierung der Argumente (z. B. --vcam-name \"LunaBridge 2\") unveraendert bleibt.
$key = 'HKLM:\SYSTEM\CurrentControlSet\Services'
foreach ($name in $services) {
    try {
        $old = (Get-ItemProperty -Path (Join-Path $key $name) -Name ImagePath -ErrorAction Stop).ImagePath
        if ($old -notmatch '--vcam-lifetime') { W "$name : kein --vcam-lifetime im ImagePath"; continue }
        $new = $old -replace '--vcam-lifetime session', '--vcam-lifetime system'
        if ($new -eq $old) { W "$name : ImagePath steht schon auf system" }
        else { Set-ItemProperty -Path (Join-Path $key $name) -Name ImagePath -Value $new -Type ExpandString; W "$name : ImagePath session -> system" }
    } catch { W "ImagePath-Fehler $name : $($_.Exception.Message)" }
}

# 5) Dienste starten und Status abwarten
foreach ($name in $services) {
    try {
        Start-Service $name
        (Get-Service $name).WaitForStatus([System.ServiceProcess.ServiceControllerStatus]::Running, [TimeSpan]::FromSeconds(60))
        W "$name laeuft"
    } catch { W "Start-Fehler $name : $($_.Exception.Message) | Status=$((Get-Service $name -ErrorAction SilentlyContinue).Status)" }
}

Start-Sleep -Seconds 4
W "VcamHost im Ziel: $((Get-Item (Join-Path $dst 'LunaBridgeVcamHost.dll')).LastWriteTime.ToString('yyyy-MM-dd HH:mm:ss'))"
try {
    $devs = & $ffmpeg -hide_banner -list_devices true -f dshow -i dummy 2>&1 | Select-String '"LunaBridge'
    W "Kameras: $($devs -join ' | ')"
} catch { W "Geräteliste fehlgeschlagen: $($_.Exception.Message)" }
W '=== Ende ==='
