#Requires -Version 5.1
<#
.SYNOPSIS
  Registriert den Autostart-Task fuer VCamSample (idempotent, -Force).

.DESCRIPTION
  Legt den Task 'LunaBridge_VCamSample' an: bei der Anmeldung des Benutzers,
  mit 25 s Verzoegerung (Desktop/Dienst zuerst), Ausfuehrung im Benutzerkonto
  (Interactive, Limited - KEIN Admin noetig, laeuft in der eigenen Sitzung, was
  die Session-Lifetime-Virtual-Camera braucht).

  Der Task ruft scripts\vcam-autostart.ps1 auf; die Idempotenz steckt in
  MultipleInstances=IgnoreNew und zusaetzlich im Skript selbst.

  Deinstallieren: Unregister-ScheduledTask -TaskName LunaBridge_VCamSample
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$TaskName = 'LunaBridge_VCamSample'
$Launcher = Join-Path $PSScriptRoot 'vcam-autostart.ps1'

if (-not (Test-Path $Launcher)) { throw "Launcher fehlt: $Launcher" }

$me = "$env:USERDOMAIN\$env:USERNAME"

$action = New-ScheduledTaskAction -Execute 'powershell.exe' `
    -Argument ('-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "{0}"' -f $Launcher)

$trigger = New-ScheduledTaskTrigger -AtLogOn -User $me
$trigger.Delay = 'PT25S'

$settings = New-ScheduledTaskSettingsSet `
    -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries `
    -ExecutionTimeLimit ([TimeSpan]::Zero) `
    -MultipleInstances IgnoreNew `
    -StartWhenAvailable

$principal = New-ScheduledTaskPrincipal -UserId $me -LogonType Interactive -RunLevel Limited

Register-ScheduledTask -TaskName $TaskName `
    -Action $action -Trigger $trigger -Settings $settings -Principal $principal `
    -Description 'Startet VCamSample (MF-Virtual-Camera-Host) nach der Anmeldung; idempotent.' `
    -Force | Out-Null

Write-Host "registriert: $TaskName"
Get-ScheduledTask -TaskName $TaskName |
    Select-Object TaskName, State, @{n='Trigger';e={($_.Triggers | ForEach-Object { $_.CimClass.CimClassName + ' +' + $_.Delay }) -join ', '}},
                  @{n='RunAs';e={$_.Principal.UserId}}, @{n='RunLevel';e={$_.Principal.RunLevel}} |
    Format-List
