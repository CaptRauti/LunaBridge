$filter = '{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}'
$ms     = '{9d4e7a21-3c58-4f6b-b17a-2e648d05c39f}'
$cat    = '{860BB310-5D01-11d0-BD3B-00A0C911CE86}'

foreach ($h in 'HKLM:\SOFTWARE\Classes', 'HKCU:\SOFTWARE\Classes') {
    foreach ($pair in @(@('Filter', $filter), @('MediaSource', $ms))) {
        $name = $pair[0]; $clsid = $pair[1]
        $k = "$h\CLSID\$clsid\InprocServer32"
        if (Test-Path $k) {
            '{0,-12} {1,-28} OK  -> {2}' -f $name, $h, (Get-ItemProperty $k).'(default)'
        } else {
            '{0,-12} {1,-28} fehlt' -f $name, $h
        }
    }
    $kc = "$h\CLSID\$cat\Instance\$filter"
    '{0,-12} {1,-28} {2}' -f 'Kategorie', $h, $(if (Test-Path $kc) { 'OK' } else { 'fehlt' })
}
