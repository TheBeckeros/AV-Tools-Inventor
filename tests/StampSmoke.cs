using System;
using I=Inventor;
namespace AvInv {
 public static class StampSmoke {
 public static string Run(object application, string path) {
  var app=(I.Application)application; I.DrawingDocument doc=null; string stage="template";
  try {
   string template=app.FileManager.GetTemplateFile(I.DocumentTypeEnum.kDrawingDocumentObject,I.SystemOfMeasureEnum.kMetricSystemOfMeasure,I.DraftingStandardEnum.kISO_DraftingStandard);
   stage="documents add"; doc=(I.DrawingDocument)app.Documents.Add(I.DocumentTypeEnum.kDrawingDocumentObject,template,true);
   stage="profile"; AvInv.Profile.Apply(app,doc); stage="active sheet"; var sheet=doc.ActiveSheet;
   if(!doc.StylesManager.ActiveStandardStyle.FirstAngleProjection) doc.StylesManager.ActiveStandardStyle.FirstAngleProjection=true;
   stage="format"; AvTitle.Transaction(app,doc,"AV Test",()=> {
    AvTitle.Write(doc,"Číslo","AV-INV-01"); AvTitle.Write(doc,"Název","Příruba ložiska");
    AvTitle.Write(doc,"Revize","A"); AvTitle.Write(doc,"Polotovar","Tyč Ø125 × 45");
    AvTitle.ApplyFormat(app,doc,sheet,"A4 V");
   });
   if(!AvTitle.HasAvTitle(doc)) throw new Exception("AV not found");
   stage="tolerance"; AvTitle.SetTolerance(doc,"ISO 2768:2026 / m");
   stage="second sheet"; var other=doc.Sheets.Add(I.DrawingSheetSizeEnum.kA3DrawingSheetSize,I.PageOrientationTypeEnum.kLandscapePageOrientation,"AV Test 2");other.Activate();
   stage="second format";
   foreach (var f in new[] { ("A4 H",29.7,21.0),("A2",59.4,42.0),("A1",84.1,59.4),("A0",118.9,84.1),("A3",42.0,29.7) }) {
    stage="format "+f.Item1; AvTitle.Transaction(app,doc,"AV test "+f.Item1,()=>AvTitle.ApplyFormat(app,doc,other,f.Item1));
    if(Math.Abs(other.Width-f.Item2)>.01 || Math.Abs(other.Height-f.Item3)>.01)throw new Exception("Wrong sheet format "+other.Width+"×"+other.Height);
   }
   stage="pdf export"; DrawingPdf.ExportTo(app,doc,path);
   return $"A4 {sheet.Width}×{sheet.Height}, title {sheet.TitleBlock.RangeBox.MinPoint.X},{sheet.TitleBlock.RangeBox.MinPoint.Y} - {sheet.TitleBlock.RangeBox.MaxPoint.X},{sheet.TitleBlock.RangeBox.MaxPoint.Y}; A3 {other.Width}×{other.Height}, title {other.TitleBlock.RangeBox.MinPoint.X},{other.TitleBlock.RangeBox.MinPoint.Y} - {other.TitleBlock.RangeBox.MaxPoint.X},{other.TitleBlock.RangeBox.MaxPoint.Y}; PDF={path}";
  } catch(Exception e) { throw new Exception(stage+": "+e.ToString(),e); } finally { doc?.Close(true); }
 }
 }
}
