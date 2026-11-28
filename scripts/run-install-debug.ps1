# Hilfsskript: fuehrt den Installer aus und schreibt ALLES (auch die Ausnahme) in eine Datei.
# Nur zum Diagnostizieren - der normale Weg ist install-lunabridge.ps1 direkt.
$ErrorActionPreference = 'Continue'
$out = 'C:\ProgramData\LunaBridge\install-console5.txt'
$installer = 'C:\Users\stefa\source\repos\LunaBridge\scripts\install-lunabridge.ps1'

try {
    & $installer -SkipBuild *>&1 | Out-File -FilePath $out -Encoding utf8
    "`n=== Installer ohne Ausnahme durchgelaufen ===" | Out-File -FilePath $out -Append -Encoding utf8
} catch {
    "`n=== AUSNAHME ===" | Out-File -FilePath $out -Append -Encoding utf8
    ('Meldung : ' + $_.Exception.Message) | Out-File -FilePath $out -Append -Encoding utf8
    ('Typ     : ' + $_.Exception.GetType().FullName) | Out-File -FilePath $out -Append -Encoding utf8
    ('Zeile   : ' + $_.InvocationInfo.ScriptLineNumber) | Out-File -FilePath $out -Append -Encoding utf8
    ('Code    : ' + $_.InvocationInfo.Line.Trim()) | Out-File -FilePath $out -Append -Encoding utf8
    ('Stack   : ' + $_.ScriptStackTrace) | Out-File -FilePath $out -Append -Encoding utf8
}
