$ErrorActionPreference='Stop'
. "$PSScriptRoot/Connect.ps1"
[void][Reflection.Assembly]::LoadFrom("$env:ProgramFiles/Autodesk/Inventor 2027/Bin/Autodesk.Inventor.Interop.dll")
[void][Reflection.Assembly]::LoadFrom((Resolve-Path "$PSScriptRoot/../bin/AVInventor.dll"))
$path=$inv.FileManager.GetTemplateFile(12292,8962,9735)
if(!$path){throw "Template missing"}
$d=$inv.Documents.Add(12292,$path,$false)
try{
 [AvInv.Profile]::ApplyCom($inv,$d)
 [AvInv.Profile]::ApplyCom($inv,$d)
 $st=$d.StylesManager.ActiveStandardStyle
 $dim=$st.ActiveObjectDefaults.LinearDimensionStyle
 $st.Name
 $st.ActiveObjectDefaults.SurfaceTextureStyle.StandardReferenceType
 if($st.ActiveObjectDefaults.SurfaceTextureStyle.StandardReferenceType -ne [int][Inventor.SurfaceTextureStandardReferenceTypeEnum]::kISO2192012021Standard){throw "Chybná norma drsnosti"}
 $dim | Select-Object Name,Extension,OriginOffset,PartOffset,Spacing,LineWeight
 if(!$st.FirstAngleProjection -or $dim.Name -ne 'AV ČSN ISO 2026' -or $dim.Spacing -ne .7){throw 'Profil neodpovídá.'}
}finally{$d.Close($true)}
