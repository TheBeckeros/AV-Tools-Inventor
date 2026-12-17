using System;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using Inv=Inventor;
namespace AvInv{
public static class DrawingSmoke {
 static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
 public static string Run(object application) {
  var app=(Inv.Application)application;
  Inv.DrawingDocument doc=null;
  DrawingPane pane=null;
  var result=new List<string>();
  try{
   var template=app.FileManager.GetTemplateFile(Inv.DocumentTypeEnum.kDrawingDocumentObject,Inv.SystemOfMeasureEnum.kMetricSystemOfMeasure,Inv.DraftingStandardEnum.kISO_DraftingStandard);
   doc=(Inv.DrawingDocument)app.Documents.Add(Inv.DocumentTypeEnum.kDrawingDocumentObject,template,true);
   pane=new DrawingPane(app);
   var h=doc.ActiveSheet;
   var type=typeof(DrawingPane);
   var forms=(Recipe[])type.GetField("forms",Flags).GetValue(pane);
   Action<string,Action> test=(name,action)=>{
     try{action();result.Add(name+": OK");}catch(Exception ex){result.Add(name+": "+(ex.InnerException??ex).ToString());}
   };
   Action<string,object[]> call=(name,args)=>type.GetMethod(name,Flags).Invoke(pane,args);
   var status=(System.Windows.Forms.Label)type.GetField("status",Flags).GetValue(pane);
   result.Add("UI constructed: "+status.Text);
   var p=app.TransientGeometry.CreatePoint2d(10,15);
   test("Direct GeneralNote",()=>{var note=h.DrawingNotes.GeneralNotes.AddFitted(p,"AV direct");result.Add("Direct note: "+note.Text);note.Delete();});

   test("GeneralNote",()=>{call("InsertStandaloneNote",new object[]{"AV TEST 5 mm"});if(h.DrawingNotes.GeneralNotes.Count<1)throw new Exception("No note created");});
   test("SurfaceTextureSymbols",()=>{call("PutSummary",new object[]{new[]{"Ra","3,2","0T1"}});if(h.SurfaceTextureSymbols.Count<1)throw new Exception("No surface texture created");var def=h.SurfaceTextureSymbols[h.SurfaceTextureSymbols.Count].Definition;if(def is Inv.SurfaceTextureISODefinition iso){var value=iso.StandardReference==Inv.SurfaceTextureStandardReferenceTypeEnum.kISO2192012021Standard?iso.SurfaceProfileUpperTolerance:iso.FirstRequirement; result.Add("Created ISO requirement: "+value);if(value!="Ra 3,2")throw new Exception("Incorrect surface requirement: "+value);}});
   test("Read summary",()=>{var row=(string[])type.GetMethod("ReadSurface",Flags).Invoke(pane,new object[]{doc,h});if(row[0]!="Ra"||row[1]!="3,2")throw new Exception("Managed value differs");});
   test("Summary with exception",()=>{call("DeleteSurface",Array.Empty<object>());call("PutSummary",new object[]{new[]{"Ra","3,2","2T12","Ra 1,6"}});if(h.SurfaceTextureSymbols.Count!=2)throw new Exception("Wrong count");call("ReadSurface",new object[]{doc,h});});
   test("Blank exception",()=>{call("DeleteSurface",Array.Empty<object>());call("PutSummary",new object[]{new[]{"Ra","3,2","3T1"}});if(h.SurfaceTextureSymbols.Count!=2)throw new Exception("Wrong count");});
   test("Apply and reload multiline queue",()=>{
    call("DeleteSurface",Array.Empty<object>());call("Reload",Array.Empty<object>());
    call("AddText",new object[]{"AV test první řádek",0});
    call("AddText",new object[]{"AV test druhý řádek 5 mm",0});
    call("Apply",Array.Empty<object>());
    var block=h.DrawingNotes.GeneralNotes.Cast<Inv.GeneralNote>().FirstOrDefault(n=>n.AttributeSets.NameIsUsed["AVToolsPrescriptions"]);
    if(block==null||!block.Text.Contains("druhý řádek"))throw new Exception("Managed note missing");
    call("Reload",Array.Empty<object>());
   });
   test("FeatureControlFrame",()=>{call("Geometric",new object[]{p,null,forms.First(x=>x.Name=="Geometrická tolerance"),new[]{"Rovnoběžnost","0,1","Bez ⌀","Bez","A","","","Volný rámeček"}});if(h.FeatureControlFrames.Count<1)throw new Exception("No FCF created");});
   test("EdgeSymbol",()=>{call("Edge",new object[]{p,null,new[]{"Obecně na listu","-","0,2"}});if(h.EdgeSymbols.Count<1)throw new Exception("No edge symbol created");});
   test("DrawingWeldingSymbol",()=>{call("Weld",new object[]{p,null,forms.First(x=>x.Name=="Značka svaru"),new[]{"Koutový","Na straně šipky","a3","30","","Ne","Ne","Ne"}});if(h.WeldingSymbols.Count<1)throw new Exception("No weld symbol created");});
   test("Datum native definition",()=>{var cmd=app.CommandManager.ControlDefinitions["DrawingDatumIdentifierSymbolCmd"];if(cmd==null)throw new Exception("Command unavailable");});
   test("Audit",()=>result.Add((string)type.GetMethod("AuditDocument",Flags).Invoke(pane,new object[]{doc})));

   return String.Join("\r\n",result);
  }finally{pane?.Dispose();doc?.Close(true);}
 }
}
}
