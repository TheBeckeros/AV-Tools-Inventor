$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
 $path=Join-Path (New-Item -ItemType Directory -Force -Path ./dist).FullName 'AV-Tools-Inventor-2027-3.3.0.zip'
 $files='bin/AVInventor.dll','bin/Predpisy.txt','bin/AVInventor.addin','Instalovat.cmd','Odinstalovat.cmd','install.ps1','README.md'
 $archive=[IO.Compression.ZipFile]::Open($path,[IO.Compression.ZipArchiveMode]::Create)
 try{foreach($file in $files){[void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,(Resolve-Path $file).Path,$file)}}finally{$archive.Dispose()}
 $archive=[IO.Compression.ZipFile]::OpenRead($path)
 try{
 foreach($file in $files){
  $stream=$archive.GetEntry($file).Open()
  try{if((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash $file).Hash){throw "Hash $file"}}finally{$stream.Dispose()}
 }
 }finally{$archive.Dispose()}
 Get-Item $path | Select-Object Name,Length
} finally {Pop-Location}
