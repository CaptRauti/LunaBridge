#Requires -Version 5.1
<#
.SYNOPSIS
  Baut das LunaBridge-Release-Archiv: native Komponenten (Release x64), drei
  .NET-Anwendungen self-contained und daraus ein ZIP mit Installer.

.DESCRIPTION
  Ergebnis: packaging\out\LunaBridge-<Version>-win-x64.zip
  Ist das Alt-Archiv durch einen anderen Prozess gesperrt (frisch geschriebene
  Archive haelt der Virenscanner oft noch offen), weicht der Bau auf
  LunaBridge-<Version>-win-x64-<HHmmss>.zip aus, statt abzubrechen.

  Inhalt des ZIPs:
    Install.cmd, Uninstall.cmd, Diagnose.cmd, Zweite-Kamera.cmd, Install-LunaBridge.ps1,
    install-lunabridge2.ps1 (zweite Kamera, eigener Dienst je WLAN-Adapter),
    README-INSTALL.md / README-INSTALL.en.md, THIRD-PARTY.md / THIRD-PARTY.en.md,
    VERSION
    payload\  app\  client\  bin\ffmpeg.exe  lunabridge_virtualcam.ax
              LunaBridgeMediaSource.dll  checksums.sha256

  Self-contained heisst: der Ziel-PC braucht KEIN .NET. Die virtuellen Kameras
  brauchen nur, was Windows mitbringt (Media Foundation / DirectShow).

.PARAMETER TestPackage
  Separater Ordner unter out, vorhandene PDFs und native Dateien unveraendert verwenden.

.PARAMETER Version
  Versionsbezeichnung (Standard: Datum JJJJ.MM.TT). Landet in VERSION, im
  Apps-Eintrag und im Dateinamen.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 0.1.0
#>
[CmdletBinding()]
param(
    [string]$Version = (Get-Date -Format 'yyyy.MM.dd'),
    [switch]$SkipNative,
    [switch]$SkipPublish,
    [switch]$TestPackage
)

$ErrorActionPreference = 'Stop'
$RepoRoot    = Split-Path -Parent $PSScriptRoot
$StagingRoot = Join-Path $PSScriptRoot 'staging'
$OutDir      = Join-Path $PSScriptRoot 'out'
if ($TestPackage) {
    if ($SkipPublish) { throw 'TestPackage requires a fresh publish' }
    $SkipNative = $true
    $OutDir = Join-Path $OutDir ('test-' + [guid]::NewGuid().ToString('N'))
    $StagingRoot = Join-Path $OutDir 'staging'
}
$Payload = Join-Path $StagingRoot 'payload'

$MsBuild = 'C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe'
$FilterAx = 'lunabridge_virtualcam.ax'
$MediaSourceDll = 'LunaBridgeMediaSource.dll'
$VcamHostDll = 'LunaBridgeVcamHost.dll'

function Step([string]$Text) { Write-Host "`n=== $Text ===" -ForegroundColor Cyan }
function Fail([string]$Text) { throw $Text }

Step 'cleanup'
# Nur die Ordner leeren, die wirklich neu erzeugt werden - so kann man mit
# -SkipNative -SkipPublish auch aus einem fertigen Payload neu packen.
New-Item -ItemType Directory -Force -Path (Join-Path $Payload 'app'),
    (Join-Path $Payload 'client'), (Join-Path $Payload 'bin') | Out-Null
if (-not $SkipPublish) {
    foreach ($d in @('app', 'client')) {
        Get-ChildItem (Join-Path $Payload $d) -Force -ErrorAction SilentlyContinue |
            Remove-Item -Recurse -Force
    }
}

if (-not $SkipNative) {
    Step 'native release x64 (media source, VcamHost)'
    foreach ($proj in @('native\LunaBridge.MediaSource\LunaBridgeMediaSource.vcxproj',
                        'native\LunaBridge.VcamHost\LunaBridgeVcamHost.vcxproj')) {
        $full = Join-Path $RepoRoot $proj
        Write-Host "  $proj"
        & $MsBuild $full -p:Configuration=Release -p:Platform=x64 -m -v:minimal -nologo
        if ($LASTEXITCODE -ne 0) { Fail "MSBuild failed for $proj (exit=$LASTEXITCODE)" }
    }

    Step 'DirectShow filter (.ax)'
    Push-Location (Join-Path $RepoRoot 'native\LunaBridge.VirtualCam')
    try {
        & cmd /c build.bat
        if ($LASTEXITCODE -ne 0) { Fail "build.bat failed (exit=$LASTEXITCODE)" }
    } finally { Pop-Location }
}

if (-not $SkipPublish) {
    Step 'dotnet publish (self-contained, win-x64)'
    Push-Location $RepoRoot
    try {
        foreach ($pair in @(@{ P = 'src\LunaBridge.Service\LunaBridge.Service.csproj'; O = 'app' },
                            @{ P = 'src\LunaBridge.Client\LunaBridge.Client.csproj';   O = 'client' },
                            @{ P = 'tools\LunaBridge.Mixer\LunaBridge.Mixer.csproj'; O = 'client\mixer' })) {
            Write-Host "  $($pair.P) -> payload\$($pair.O)"
            # -p:Version stempelt die Assembly-Version. Ohne sie tragen die Binaerdateien die
            # Standardversion 1.0.0 aus dem SDK: jedes Diagnoseprotokoll, jeder Ausnahmetext und
            # jede Anzeige, die nicht auf die VERSION-Datei schaut, meldete dann eine falsche Fassung.
            & dotnet publish $pair.P -c Release -r win-x64 --self-contained true `
                -p:Version=$Version `
                -o (Join-Path $Payload $pair.O) --nologo -v minimal
            if ($LASTEXITCODE -ne 0) { Fail "dotnet publish failed for $($pair.P)" }
        }
    } finally { Pop-Location }
}

Step 'assemble payload'
# Director laeuft im Client. Nur die optionale CLI braucht den separaten Publish.
foreach ($suffix in 'exe','dll','deps.json','runtimeconfig.json') {
    if (-not (Test-Path (Join-Path $Payload "client\mixer\LunaBridge.Mixer.$suffix"))) {
        Fail 'Mixer publish incomplete - rebuild without -SkipPublish'
    }
}
# Debug-Symbole und PDBs gehoeren nicht in ein Release.
Get-ChildItem -Path $Payload -Recurse -Include '*.pdb', '*.xml', '*createdump.exe' |
    Remove-Item -Force -ErrorAction SilentlyContinue
Get-ChildItem -Path (Join-Path $Payload 'app') -Filter 'lunabridge-service*' |
    Where-Object { $_.Extension -eq '' } | Out-Null

$filterSrc = Get-ChildItem -Path (Join-Path $RepoRoot 'native\LunaBridge.VirtualCam\build') `
                -Filter 'lunabridge_virtualcam*.ax' | Sort-Object LastWriteTime -Descending |
                Select-Object -First 1
if (-not $filterSrc) { Fail 'no .ax found - run native\LunaBridge.VirtualCam\build.bat' }

# build.bat rotiert den Ausgabenamen, wenn die alte .ax noch geladen ist
# (z. B. von OBS), und die frisch gebaute Datei unterscheidet sich von der
# installierten nur durch den eingebauten Build-Stempel. Ausgeliefert wird das
# Binary, das auf dem Entwicklungsrechner schon nachgewiesen laeuft - so ist
# "verifiziert" und "im Release" dieselbe Datei.
$deployed = 'C:\ProgramData\LunaBridge\lunabridge_virtualcam.ax'
$chosen = $filterSrc
if (Test-Path $deployed) {
    $a = [IO.File]::ReadAllBytes($deployed); $b = [IO.File]::ReadAllBytes($filterSrc.FullName)
    if ($a.Length -eq $b.Length) {
        $diff = 0
        for ($i = 0; $i -lt $a.Length; $i++) { if ($a[$i] -ne $b[$i]) { $diff++ } }
        if ($diff -le 8) {
            $chosen = Get-Item $deployed
            Write-Host ("  fresh build {0} differs in {1} byte(s) (build stamp) - the verified binary is used" -f $filterSrc.Name, $diff)
        } else {
            Write-Host ("  NOTE: fresh build differs in {0} bytes from the installed one - the fresh build is used" -f $diff) -ForegroundColor Yellow
        }
    }
}
Copy-Item $chosen.FullName (Join-Path $Payload $FilterAx) -Force
Write-Host ("  Filter: {0} ({1})  sha256 {2}" -f $chosen.Name, $chosen.LastWriteTime,
    (Get-FileHash $chosen.FullName -Algorithm SHA256).Hash.Substring(0, 16))

$msDll = Join-Path $RepoRoot "native\LunaBridge.MediaSource\x64\Release\$MediaSourceDll"
$vcHost = Join-Path $RepoRoot "native\LunaBridge.VcamHost\x64\Release\$VcamHostDll"
foreach ($p in @(@{ S = $msDll; D = (Join-Path $Payload $MediaSourceDll) },
                 @{ S = $vcHost; D = (Join-Path $Payload 'app') })) {
    if (-not (Test-Path $p.S)) { Fail "source missing: $($p.S)" }
    Copy-Item $p.S $p.D -Force
    Write-Host "  $(Split-Path -Leaf $p.S) -> $($p.D)"
}

# ffmpeg: freier Static-Build. Er wird mitgeliefert, damit der Ziel-PC nichts
# nachinstallieren muss (LocalSystem sieht keinen Benutzer-PATH).
$ffDst = Join-Path $Payload 'bin\ffmpeg.exe'
$candidates = @(
    'C:\ProgramData\LunaBridge\bin\ffmpeg.exe',
    (Get-ChildItem "$env:LOCALAPPDATA\Microsoft\WinGet\Packages" -Recurse -Filter 'ffmpeg.exe' -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty FullName)
) | Where-Object { $_ -and (Test-Path $_) }
if ($candidates.Count -eq 0) {
    Fail 'ffmpeg.exe not found. Install with:  winget install Gyan.FFmpeg   (or place ffmpeg.exe into payload\bin\)'
}
Copy-Item ($candidates[0]) $ffDst -Force
Write-Host "  ffmpeg: $($candidates[0]) -> $($ffDst)"

# Installer-Beigaben
Copy-Item (Join-Path $PSScriptRoot 'install\*') $StagingRoot -Force
# Zweite Kamera: eigener Dienst auf einem zweiten WLAN-Adapter. Das Skript gehoert ins Paket,
# sonst koennte der Anwender die zweite Kamera nur aus dem Quellbaum heraus einrichten.
Copy-Item (Join-Path $RepoRoot 'scripts\install-lunabridge2.ps1') $StagingRoot -Force
Set-Content -Path (Join-Path $Payload 'VERSION') -Value $Version -Encoding ASCII
Set-Content -Path (Join-Path $StagingRoot 'VERSION') -Value $Version -Encoding ASCII
# Auch NEBEN die Programme: LunaVersion liest die Datei direkt neben der laufenden EXE. Ohne sie
# meldet der Client die Assembly-Version - die Versionsanzeige waere falsch und die Update-Pruefung
# wuerde dieselbe Fassung immer wieder anbieten.
Set-Content -Path (Join-Path $Payload 'app\VERSION') -Value $Version -Encoding ASCII
Set-Content -Path (Join-Path $Payload 'client\VERSION') -Value $Version -Encoding ASCII

Step 'manual (PDF)'
# Die Anleitungen liegen ZWEIMAL im Paket: im Wurzelverzeichnis (damit man sie schon vor der
# Installation lesen kann) und neben dem Client unter help\ — von dort oeffnet sie der
# Hilfe-Knopf im Programm (HelpWindow sucht help\Bedienungsanleitung.pdf, help\User-Manual.pdf
# bzw. help\User-Manual.<code>.pdf fuer die uebrigen Sprachen).
# Seit 1.2.10 gibt es je Amtssprache der EU ein Handbuch; die Liste kommt aus docs\*.pdf, damit
# eine neue Sprache nur dort auftauchen muss.
$manualDe = Join-Path $RepoRoot 'docs\Bedienungsanleitung.pdf'
$manualEn = Join-Path $RepoRoot 'docs\User-Manual.pdf'
# Erst bauen, damit nie eine veraltete Anleitung im ZIP landet. Fehlt das Werkzeug
# (python+markdown, Edge/Chrome), gilt eine bereits vorhandene PDF; gibt es die auch nicht,
# bricht der Bau ab — ein Release ohne Anleitung ist keines.
$docsScript = Join-Path $PSScriptRoot 'build-docs.ps1'
if (-not $TestPackage) { & $docsScript }
if (-not (Test-Path $manualDe) -or -not (Test-Path $manualEn)) {
    Fail "manual missing: $manualDe / $manualEn (build-docs.ps1 could not create it)"
}
$manuals = @(Get-ChildItem (Join-Path $RepoRoot 'docs') -Filter '*.pdf' | Sort-Object Name)
if ($manuals.Count -lt 2) { Fail "manuals missing in docs\ ($($manuals.Count) PDF found)" }
$helpDir = Join-Path $Payload 'client\help'
New-Item -ItemType Directory -Force -Path $helpDir | Out-Null
foreach ($pdf in $manuals) {
    Copy-Item $pdf.FullName $StagingRoot -Force
    Copy-Item $pdf.FullName $helpDir -Force
}
Write-Host ("  {0} manual(s) -> archive root and payload\client\help" -f $manuals.Count)

Step 'checksums'
$sums = Get-ChildItem -Path $Payload -Recurse -File |
        Where-Object { $_.Name -ne 'checksums.sha256' } |
        Sort-Object FullName |
        ForEach-Object {
            $rel = $_.FullName.Substring($Payload.Length + 1).Replace('\', '/')
            '{0}  {1}' -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLower(), $rel
        }
Set-Content -Path (Join-Path $Payload 'checksums.sha256') -Value $sums -Encoding ASCII
Write-Host "  $($sums.Count) files"

Step 'archive'
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$zip = Join-Path $OutDir "LunaBridge-$Version-win-x64.zip"
if (Test-Path $zip) {
    try {
        Remove-Item $zip -Force -ErrorAction Stop
    }
    catch {
        # Der Virenscanner haelt frisch geschriebene Archive oft noch offen, und ein
        # gesperrtes Alt-Archiv darf den Bau nicht abbrechen. Deshalb weicht der Bau
        # auf einen eindeutigen Dateinamen aus.
        $zip = Join-Path $OutDir ("LunaBridge-$Version-win-x64-{0}.zip" -f [DateTime]::Now.ToString('HHmmss'))
        Write-Warning "old archive locked (another process) - new archive: $zip"
    }
}
Compress-Archive -Path (Join-Path $StagingRoot '*') -DestinationPath $zip -CompressionLevel Optimal
$size = (Get-Item $zip).Length
$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLower()
Write-Host ("`nDONE: {0}  ({1:N1} MB)" -f $zip, ($size / 1MB)) -ForegroundColor Green
Write-Host ("SHA256: {0}" -f $hash)
# Das Nachbar-Asset ist Pflicht, nicht Kuer: der Client laedt beim Selbst-Update genau
# "<Archiv>.sha256" herunter und bricht ab, wenn es fehlt (UpdateChecker.VerifyAsync).
# Deshalb gehoert es zu JEDEM Release hochgeladen - zusammen mit dem Archiv.
$shaFile = "$zip.sha256"
Set-Content -Path $shaFile -Value ("{0}  {1}" -f $hash, (Split-Path $zip -Leaf)) -Encoding ASCII
Write-Host ("checksum: {0}" -f $shaFile)
Write-Host ("content: {0} files" -f (Get-ChildItem $StagingRoot -Recurse -File).Count)
