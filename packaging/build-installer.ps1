#Requires -Version 5.1
param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [string]$Zip,
    [string]$Output,
    [ValidatePattern('^[0-9a-fA-F]{40}$')][string]$Thumbprint,
    [uri]$TimestampServer
)
$ErrorActionPreference = 'Stop'
if (!$Zip) { $Zip = "$PSScriptRoot\out\LunaBridge-$Version-win-x64.zip" }
if (!$Output) { $Output = "$PSScriptRoot\out\setup" }
if ($Thumbprint) {
    if ($TimestampServer.Scheme -notin 'http','https') { throw 'Specify -TimestampServer for signing' }
    $cert = Get-Item "Cert:\CurrentUser\My\$Thumbprint" -CodeSigningCert
    if (!$cert.HasPrivateKey) { throw 'Code signing key unavailable' }
} elseif ($TimestampServer) { throw 'Missing -Thumbprint' }
$Zip = (Get-Item -LiteralPath $Zip).FullName
$expected = ((Get-Content -LiteralPath "$Zip.sha256" -First 1) -split '\s+')[0]
if ((Get-FileHash -LiteralPath $Zip).Hash -ne $expected) { throw 'Release SHA256 mismatch' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($Zip)
try {
    foreach ($entry in $archive.Entries) {
        $name = $entry.FullName.Replace('\','/')
        if ($name -match '^/|:|(^|/)\.\.(/|$)') { throw "Unsafe path: $name" }
        if ($name -in 'VERSION','payload/VERSION','payload/app/VERSION','payload/client/VERSION') {
            $reader = [IO.StreamReader]::new($entry.Open())
            try { if ($reader.ReadToEnd().Trim() -ne $Version) { throw "Wrong version: $name" } }
            finally { $reader.Dispose() }
        }
    }
    $names = $archive.Entries.FullName -replace '\\','/'
    foreach ($item in 'VERSION','payload/VERSION','payload/app/VERSION','payload/client/VERSION','Install-LunaBridge.ps1','payload/bin/ffmpeg.exe') {
        if ($item -notin $names) { throw "Missing $item" }
    }
} finally { $archive.Dispose() }
$Output = (New-Item -ItemType Directory -Force $Output).FullName
$work = (New-Item -ItemType Directory (Join-Path $Output ([guid]::NewGuid()))).FullName
try {
    $id = 'CaptRauti.LunaBridge'
    $file = "LunaBridge-$Version-Setup-x64.exe"
    $exe = Join-Path $work $file
    Set-Content "$work\Version.cs" "[assembly:System.Reflection.AssemblyVersion(`"$Version.0`")]" -Encoding ASCII
    & "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /optimize+ /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/resource:$Zip,release.zip" "/out:$exe" "$work\Version.cs" "$PSScriptRoot\Setup.cs"
    if ($LASTEXITCODE) { throw 'Setup build failed' }
    if ($Thumbprint) {
        $null = Set-AuthenticodeSignature -FilePath $exe -Certificate $cert -HashAlgorithm SHA256 -TimestampServer $TimestampServer.AbsoluteUri
        $sig = Get-AuthenticodeSignature $exe
        if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Thumbprint -ne $Thumbprint -or !$sig.TimeStamperCertificate) { throw 'Signature verification failed' }
    } else { Write-Warning 'Unsigned setup' }
    $hash = (Get-FileHash $exe).Hash
    Set-Content "$exe.sha256" "$hash  $file" -Encoding ASCII
    $manifest = "$work\$id.yaml"
    @"
PackageIdentifier: $id
PackageVersion: '$Version'
PackageLocale: en-US
Publisher: LunaBridge-Projekt
PackageName: LunaBridge (Insta360 Luna Ultra)
License: Apache-2.0
ShortDescription: Use an Insta360 Luna Ultra as a Windows camera.
InstallerType: exe
Scope: machine
UpgradeBehavior: install
InstallerSwitches:
  Silent: /quiet
  SilentWithProgress: /quiet
Installers:
  - Architecture: x64
    InstallerUrl: https://github.com/CaptRauti/LunaBridge/releases/download/v$Version/$file
    InstallerSha256: $hash
ManifestType: singleton
ManifestVersion: 1.6.0
"@ | Set-Content $manifest -Encoding ASCII
    & winget validate --manifest $manifest --disable-interactivity
    if ($LASTEXITCODE) { throw 'winget validation failed' }
    if ("    InstallerSha256: $((Get-FileHash $exe).Hash)" -cnotin (Get-Content $manifest)) { throw 'Manifest hash mismatch' }
    Remove-Item "$work\Version.cs"
    $target = Join-Path $Output $Version
    if (Test-Path $target) { throw "Output already exists: $target" }
    [IO.Directory]::Move($work,$target)
    Write-Host "$target\$file SHA256 $hash"
} finally { if (Test-Path $work) { Remove-Item $work -Recurse -Force } }
