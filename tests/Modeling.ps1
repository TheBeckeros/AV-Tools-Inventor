param([switch]$Live)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Windows.Forms
[void][Reflection.Assembly]::LoadFrom("$env:ProgramFiles/Autodesk/Inventor 2027/Bin/Autodesk.Inventor.Interop.dll")
. "$PSScriptRoot/../build.ps1" -Part Modeling -Extra @("$PSScriptRoot/Modeling/Logic.cs","$PSScriptRoot/Modeling/Live.cs")
$asm=[Reflection.Assembly]::Load($stream.ToArray())
if($asm.GetType('LogicTests').GetMethod('Main',[Reflection.BindingFlags]'Static,NonPublic,Public').Invoke($null,$null) -ne 0){throw 'Logic tests failed'}
if($Live){
 . "$PSScriptRoot/Connect.ps1"
 $out=$asm.GetType('AVInventorModelingSmoke').GetMethod('Run').Invoke($null,@($inv))
 $out
 if($out -match 'FAIL'){throw 'Modeling test failed'}
}
