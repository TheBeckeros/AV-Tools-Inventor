. "$PSScriptRoot/Connect.ps1"
[void][Reflection.Assembly]::LoadFrom("$env:ProgramFiles/Autodesk/Inventor 2027/Bin/Autodesk.Inventor.Interop.dll")
. "$PSScriptRoot/../build.ps1" -Part Pan -Extra @("$PSScriptRoot/PanTest.cs")
$test=[Reflection.Assembly]::Load($stream.ToArray())
$test.GetType('AvInv.PanTest').GetMethod('Run').Invoke($null,@($inv))
