$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Windows.Forms
. "$PSScriptRoot/../build.ps1" -Extra @("$PSScriptRoot/DrawingSmoke.cs")
[void][Reflection.Assembly]::LoadFrom("$env:ProgramFiles/Autodesk/Inventor 2027/Bin/Autodesk.Inventor.Interop.dll")
$testDir=Join-Path $env:TEMP ("AVDrawing-"+[guid]::NewGuid())
New-Item $testDir -ItemType Directory | Out-Null
Copy-Item "$PSScriptRoot/../Drawing/Predpisy.txt" $testDir
[IO.File]::WriteAllBytes("$testDir/AVInventor.dll",$stream.ToArray())
$dll=[Reflection.Assembly]::LoadFrom("$testDir/AVInventor.dll")
. "$PSScriptRoot/Connect.ps1"
$result=$dll.GetType('AvInv.DrawingSmoke').GetMethod('Run').Invoke($null,@($inv))
$result
if($result -match 'Exception:'){throw 'Drawing smoke failed'}
