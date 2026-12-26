#Requires -Version 5.1
param(
    [Parameter(Mandatory)][version]$From,
    [Parameter(Mandatory)][version]$To
)
$ErrorActionPreference = 'Stop'
if ($From -ge $To) { throw 'Expected an upgrade' }
if (([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole('Administrator')) { throw 'Run without elevation' }
$root = (New-Item -ItemType Directory "$PSScriptRoot\out\test setup $([guid]::NewGuid())").FullName
$InstallDir = "$root\isolated"
$AppDir = "$InstallDir\app"
$ClientDir = "$InstallDir\client"
$BinDir = "$InstallDir\bin"
$InstallScriptDir = "$InstallDir\install"
$FilterAx = 'lunabridge_virtualcam.ax'
$MediaSourceDll = 'LunaBridgeMediaSource.dll'
# No live installer entry point, process management or ACL changes.
function Write-Log {}
function Tr { $args[0] }
function icacls {}
function Get-Process { throw 'Unexpected copy retry' }
function Stop-Process { throw 'Process operations prohibited' }
function Restart-FrameServerHost { throw 'Service operations prohibited' }
function Apply-Release($version) {
    $package = "$root\pkg-$version"
    $PayloadRoot = "$package\payload"
    # Load only the repository copy routine; bind PSScriptRoot to the extracted package.
    $errors = $null
    $ast = [Management.Automation.Language.Parser]::ParseFile("$PSScriptRoot\install\Install-LunaBridge.ps1", [ref]$null, [ref]$errors)
    $copy = $ast.Find({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Copy-Payload' }, $true)
    if ($errors -or !$copy) { throw 'Cannot isolate Copy-Payload' }
    Set-Content "$package\copy-only.ps1" ($copy.Extent.Text + "`r`nCopy-Payload") -Encoding UTF8
    & "$package\copy-only.ps1"
    foreach ($rel in 'VERSION','app\VERSION','client\VERSION') {
        if ((Get-Content "$InstallDir\$rel" -First 1) -ne "$version") { throw "Wrong $rel" }
    }
    foreach ($src in (Get-ChildItem "$PayloadRoot\app","$PayloadRoot\client","$PayloadRoot\bin\ffmpeg.exe","$PayloadRoot\$FilterAx","$PayloadRoot\$MediaSourceDll" -File -Recurse)) {
        $dest = $InstallDir + $src.FullName.Substring($PayloadRoot.Length)
        if ((Get-FileHash $src.FullName).Hash -ne (Get-FileHash $dest).Hash) { throw "Mismatch: $dest" }
    }
    if ((Get-FileHash "$InstallScriptDir\Install-LunaBridge.ps1").Hash -ne (Get-FileHash "$package\Install-LunaBridge.ps1").Hash) { throw 'Uninstaller mismatch' }
    if ((Get-Content "$InstallDir\keep.txt") -ne 'preserve') { throw 'Lost user data' }
    Write-Host "Verified payload $version"
}
try {
    foreach ($v in $From,$To) {
        & "$PSScriptRoot\build-installer.ps1" -Version $v -Output $root
        & "$root\$v\LunaBridge-$v-Setup-x64.exe" /extract "$root\pkg-$v"
        if ($LASTEXITCODE) { throw 'Extraction failed' }
    }
    New-Item -ItemType Directory $InstallDir | Out-Null
    Set-Content "$InstallDir\keep.txt" 'preserve'
    Apply-Release $From
    Apply-Release $To
    Apply-Release $From
} finally { Remove-Item -LiteralPath $root -Recurse -Force }
