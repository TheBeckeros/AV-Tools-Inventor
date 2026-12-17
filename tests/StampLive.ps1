$ErrorActionPreference='Stop'
. "$PSScriptRoot/../build.ps1" -Extra @("$PSScriptRoot/StampSmoke.cs")
[void][Reflection.Assembly]::LoadFrom("$env:ProgramFiles/Autodesk/Inventor 2027/Bin/Autodesk.Inventor.Interop.dll")
$asm=[Reflection.Assembly]::Load($stream.ToArray())
. "$PSScriptRoot/Connect.ps1"
$asm.GetType('AvInv.StampSmoke').GetMethod('Run').Invoke($null,@($inv,[string](Join-Path $PSScriptRoot 'AV-StampSmoke.pdf')))
