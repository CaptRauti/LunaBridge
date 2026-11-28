param(
    [Parameter(Mandatory = $true, Position = 0)][string]$Request,
    [int]$TimeoutMs = 5000
)

# Sendet eine Anfrage an den Steuer-Pipe des laufenden LunaBridge-Dienstes und gibt die
# Antwortzeile aus. Format: Newline-JSON, siehe LunaControlProtocol.cs.
$pipeName = 'lunabridge-control'

$pipe = New-Object System.IO.Pipes.NamedPipeClientStream(
    '.', $pipeName, [System.IO.Pipes.PipeDirection]::InOut)
try {
    $pipe.Connect($TimeoutMs)
} catch {
    Write-Output "PIPE-FEHLER: $($_.Exception.Message)"
    exit 1
}

$utf8 = New-Object System.Text.UTF8Encoding($false)
$writer = New-Object System.IO.StreamWriter($pipe, $utf8)
$writer.AutoFlush = $true
$reader = New-Object System.IO.StreamReader($pipe, $utf8)

try {
    $writer.WriteLine($Request)
    $line = $reader.ReadLine()
    if ($null -eq $line) { Write-Output 'LEERE ANTWORT (Pipe geschlossen)' }
    else { Write-Output $line }
} finally {
    $writer.Dispose()
    $reader.Dispose()
    $pipe.Dispose()
}
