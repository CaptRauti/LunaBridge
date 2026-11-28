# Diagnose: was macht regsvr32 mit dem Filter, und wo landet die Registrierung?
$out = 'C:\ProgramData\LunaBridge\diag.txt'
"=== diag $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') ===" | Out-File $out -Encoding utf8
"whoami      : $(whoami)" | Out-File $out -Append -Encoding utf8
"erhoeht     : $(([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator))" | Out-File $out -Append -Encoding utf8

$ax = 'C:\ProgramData\LunaBridge\lunabridge_virtualcam.ax'
"ax vorhanden: $(Test-Path $ax)" | Out-File $out -Append -Encoding utf8

$p = Start-Process regsvr32.exe -ArgumentList @('/s', $ax) -Wait -PassThru -NoNewWindow
"regsvr32 exit: $($p.ExitCode)  (0x$('{0:X8}' -f $p.ExitCode))" | Out-File $out -Append -Encoding utf8

$filterClsid = '{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}'
$msClsid     = '{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}'

foreach ($h in 'HKLM:\SOFTWARE\Classes', 'HKCU:\SOFTWARE\Classes') {
    foreach ($pair in @(@('Filter', $filterClsid), @('MediaSource', $msClsid))) {
        $k = "$h\CLSID\$($pair[1])\InprocServer32"
        $exists = Test-Path $k
        "$($pair[0]) $h -> $exists" | Out-File $out -Append -Encoding utf8
        if ($exists) {
            "    Wert: $((Get-ItemProperty $k).'(default)')" | Out-File $out -Append -Encoding utf8
        }
    }
}

# Kategorie-Eintrag (VideoInputDeviceCategory), damit der Enumerator den Filter findet
$cat = '{860BB310-5D01-11d0-BD3B-00A0C911CE86}'
foreach ($h in 'HKLM:\SOFTWARE\Classes', 'HKCU:\SOFTWARE\Classes') {
    $k = "$h\CLSID\$cat\Instance\$filterClsid"
    "Kategorie $h -> $(Test-Path $k)" | Out-File $out -Append -Encoding utf8
}
"=== Ende ===" | Out-File $out -Append -Encoding utf8
