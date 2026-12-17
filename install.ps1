param([switch]$Remove)
$ErrorActionPreference='Stop'
$base=Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'Autodesk\Inventor 2027\Addins'
$target=Join-Path $base 'AVInventor.addin'
$dir=Join-Path $base 'AVInventor'
$source=Join-Path $PSScriptRoot 'bin'
if(!(Test-Path "$env:ProgramFiles\Autodesk\Inventor 2027\Bin\Autodesk.Inventor.Interop.dll")){throw 'Nenalezen Inventor 2027.'}
if(Test-Path $target){
 $existing=[xml](Get-Content $target -Raw)
 if($existing.Addin.ClassId -ne '{436CA856-4DCB-4B75-A919-26417546A388}'){throw 'Konflikt manifestu AVInventor.'}
}
if($Remove){
 if(Get-Process Inventor -ErrorAction Ignore){throw 'Před odinstalací zavři Inventor.'}
 if(Test-Path $target){Remove-Item -LiteralPath $target}
 foreach($file in 'AVInventor.dll','Predpisy.txt'){
  $p=Join-Path $dir $file
  if(Test-Path $p){Remove-Item -LiteralPath $p}
 }
 return
}
[xml]$manifest=Get-Content -LiteralPath "$source/AVInventor.addin" -Raw -Encoding utf8
if([Reflection.AssemblyName]::GetAssemblyName("$source/AVInventor.dll").Name -ne 'AVInventor'){throw 'Chybí knihovna AVInventor.'}
if(!(Test-Path "$source/Predpisy.txt")){throw 'Chybí katalog předpisů.'}
New-Item $dir -ItemType Directory -Force | Out-Null
foreach($file in 'AVInventor.dll','Predpisy.txt'){
 $p=Join-Path $dir $file
 if((Test-Path $p) -and (Get-FileHash $p).Hash -eq (Get-FileHash "$source/$file").Hash){continue}
 Copy-Item -LiteralPath "$source/$file" -Destination $p -Force
}
$manifest.Addin.Assembly=Join-Path $dir 'AVInventor.dll'
$manifest.Save($target)
"AV Tools pro Inventor 2027 - $target"
