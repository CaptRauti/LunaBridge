# Deployt Dienst und GUI nacheinander. Erhoeht ausfuehren (Dienst-Neustart braucht Admin).
# Die Einzelprotokolle liegen unter C:\ProgramData\LunaBridge\deploy-ndi.txt bzw. deploy-client.txt.
& (Join-Path $PSScriptRoot 'deploy-ndi.ps1')
& (Join-Path $PSScriptRoot 'deploy-client.ps1')
