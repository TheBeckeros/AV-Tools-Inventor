param([ValidateSet("All","Modeling","Drawing","Stamp","Pan")][string]$Part="All",[string[]]$Extra=@())
$ErrorActionPreference='Stop'
if (!$IsWindows -or ![Environment]::Is64BitProcess) { throw "Použij Windows x64 a pwsh 7.6 x64." }
if ([Environment]::Version.Major -ne 10) { throw 'Použij PowerShell 7.6 (.NET 10).' }
$root=$PSScriptRoot
$shared="$env:ProgramFiles/dotnet/shared"
$invReference="$env:ProgramFiles/Autodesk/Inventor 2027/Bin/Autodesk.Inventor.Interop.dll"
if(!(Test-Path $invReference)){throw "Chybí knihovna Inventoru 2027: $invReference"}
$refs=foreach($pkg in 'Microsoft.NETCore.App','Microsoft.WindowsDesktop.App'){
 $dir=Get-ChildItem "$shared/$pkg" -Directory -Filter '10.0.*' | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1
 if(!$dir){throw "Chybí $pkg 10.0 x64"}
 Get-ChildItem $dir.FullName -Filter *.dll | Where-Object { $_.Name -match '^(System\.|Microsoft\.|WindowsBase|Presentation|Accessibility|netstandard|mscorlib|UIAutomation|ReachFramework)' -and $_.Name -notmatch 'Native|\.resources\.' } | ForEach-Object FullName
}
$metadata=[Microsoft.CodeAnalysis.MetadataReference[]]@(($refs+$invReference) | ForEach-Object { [Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($_) })
$files=switch($Part){
 {$_ -in "All","Drawing","Stamp"} {Get-ChildItem $root,"$root/Modeling","$root/Drawing","$root/Stamp" -Filter *.cs -File | Where-Object Name -NotMatch "(Smoke|Test)\.cs$"}
 Pan {Get-Item "$root/Navigation.cs"}
 default {Get-ChildItem "$root/$Part" -Filter *.cs -File -Recurse}
}
if(!$files){throw "Žádné zdrojové soubory."}
$trees=[Microsoft.CodeAnalysis.SyntaxTree[]]@((@($files.FullName)+$Extra) | ForEach-Object {
 $p=(Resolve-Path $_).Path
 [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText($p),[Microsoft.CodeAnalysis.CSharp.CSharpParseOptions]::Default,$p)
})
$options=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary).WithOptimizationLevel([Microsoft.CodeAnalysis.OptimizationLevel]::Release).WithPlatform([Microsoft.CodeAnalysis.Platform]::X64)
$c=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create("AVInventor",$trees,$metadata,$options)
$stream=[IO.MemoryStream]::new()
$r=$c.Emit($stream)
$r.Diagnostics | Where-Object Severity -EQ Error | ForEach-Object ToString
if(!$r.Success){throw "Překlad $Part selhal"}
$r.Diagnostics | Where-Object Severity -EQ Warning | ForEach-Object ToString
if($Part -eq 'All' -and !$Extra.Count){
 New-Item "$root/bin" -ItemType Directory -Force | Out-Null
 $temp=Join-Path "$root/bin" ([guid]::NewGuid().ToString()+".tmp")
 [IO.File]::WriteAllBytes($temp,$stream.ToArray())
 [IO.File]::Move($temp,"$root/bin/AVInventor.dll",$true)
 Copy-Item "$root/Drawing/Predpisy.txt" "$root/bin/"
 Copy-Item "$root/AVInventor.addin" "$root/bin/"
}
"OK $Part ($($trees.Count) souborů, $($stream.Length) B)"
