$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Windows.Forms
[void][Reflection.Assembly]::LoadFrom("$env:ProgramFiles/Autodesk/Inventor 2027/Bin/Autodesk.Inventor.Interop.dll")
$dll=[Reflection.Assembly]::LoadFrom((Resolve-Path "$PSScriptRoot/../bin/AVInventor.dll"))
if($dll.GetTypes() | Where-Object Name -Match "^(SketchTab|RelationJob|RelFloat|RelIcons)$"){throw "Vazby skic nejsou v rozsahu projektu."}
$flags=[Reflection.BindingFlags]'Static,Public,NonPublic,Instance'
$pref=$dll.GetType("AvInv.AvPreferences")
$test=Join-Path $env:TEMP ("AVInvTest"+[guid]::NewGuid()+".avsettings")
$pref.GetMethod("Export",$flags).Invoke($null,@([string]$test,$false))
$data=$pref.GetMethod("ReadPackage",$flags).Invoke($null,@([string]$test))
if($data.Keys -match 'AV-SW|AV-Tools'){throw 'Shared path!'}
$data.Keys
if($data.Count -lt 3){throw 'Missing preferences'}
$xml=[xml](Get-Content $test -Raw)
$xml.DocumentElement.FirstChild.SetAttribute('name','drawing/FavoriteSets/../file.avset')
$xml.Save($test)
$rejected=$false
try{$pref.GetMethod("ReadPackage",$flags).Invoke($null,@([string]$test))}catch{$rejected=$true}
if(!$rejected){throw 'Invalid entry accepted'}
[IO.File]::Delete($test)
foreach($name in 'DrawingPane','ModelPane'){
 $t=$dll.GetType("AvInv.$name")
 $p=$t.GetConstructors()[0].Invoke([object[]]@($null))
 try{
  $p.Size=[Drawing.Size]::new(440,840)
  $p.CreateControl()
  $bmp=[Drawing.Bitmap]::new(440,840)
  $p.DrawToBitmap($bmp,$p.ClientRectangle)
  $bmp.Save("$PSScriptRoot/$name.png")
  $bmp.Dispose()
  "$name OK"
 } finally {$p.Dispose()}
}
