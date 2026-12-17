using System;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Windows.Forms;
using Inv=Inventor;
namespace AvInv {
public partial class DrawingPane {
 string nativeCommand;
 Inv.InteractionEvents placement;
 Inv.MouseEvents placementMouse;
 Action<Inv.Point2d> placementAction;
 bool PlacementActive=>placement!=null;
 bool NativeActive(){
  return sw!=null&&nativeCommand!=null&&String.Equals(sw.CommandManager.ActiveCommand,nativeCommand,StringComparison.OrdinalIgnoreCase);
 }
 void StopNative(){
  if(NativeActive())sw.CommandManager.StopActiveCommand();
  nativeCommand=null;
 }
 void BeginPlacement(Action<Inv.Point2d> action){
  Require(!PlacementActive,"Nejdřív ukonči umístění.");
  placement=sw.CommandManager.CreateInteractionEvents();
  placementMouse=placement.MouseEvents;
  placementAction=action;
  placementMouse.OnMouseClick+=PlacementClick;
  placement.OnTerminate+=PlacementTerminated;
  placement.StatusBarText="AV Tools: klikni na list pro umístění, Esc nebo pravé tlačítko zruší.";
  try{placement.Start();PlacementControls(false);Message("Klikni na list pro umístění. Esc zruší příkaz.");}
  catch {CancelMarkPlacement();throw;}
 }
 void PlacementClick(Inv.MouseButtonEnum button,Inv.ShiftStateEnum shift,Inv.Point model,Inv.Point2d screen,Inv.View view){
  if(button==Inv.MouseButtonEnum.kRightMouseButton){CancelMarkPlacement();return;}
  if(button!=Inv.MouseButtonEnum.kLeftMouseButton)return;
  var action=placementAction;
  var point=SheetPoint(model.X,model.Y);
  CancelMarkPlacement();
  Safe(()=>{
   Guard();
   Require(point.X>=0&&point.X<=sheet.Width&&point.Y>=0&&point.Y<=sheet.Height,"Klikni uvnitř výkresového listu.");
   action(point);
   doc.Update2(true);
   Message("Značka vložena. Zkontroluj její polohu.");
  });
 }
 void PlacementTerminated(){EndPlacement(false);}
 void CancelMarkPlacement(){EndPlacement(true);}
 void EndPlacement(bool stop){
  var events=placement;
  var mouse=placementMouse;
  placement=null;placementMouse=null;placementAction=null;
  if(events==null)return;
  try{if(mouse!=null)mouse.OnMouseClick-=PlacementClick;events.OnTerminate-=PlacementTerminated;if(stop)events.Stop();}
  finally{if(!IsDisposed)PlacementControls(true);}
 }
 void PlacementControls(bool enabled){
  pages.Enabled=enabled;nativeMenu.Enabled=enabled;
  foreach(var button in navigation)button.Enabled=enabled;
  UpdatePrimary();
 }
 bool UsesCursor()=>Direct(current)&&current.Name!=NativeName;
 Inv.ObjectCollection Leader(Inv.Point2d p,Inv.GeometryIntent intent=null){
  var points=sw.TransientObjects.CreateObjectCollection();
  points.Add(p);if(intent!=null)points.Add(intent);
  return points;
 }
 Inv.GeometryIntent Intent(){
  Require(doc.SelectSet.Count==1,"Vyber jeden prvek v pohledu.");
  object value=doc.SelectSet[1];
  if(value is Inv.DrawingCurveSegment segment)value=segment.Parent;
  try{return sheet.CreateGeometryIntent(value);}
  catch{throw new InvalidOperationException("Vyber hranu nebo vhodnou kótu ve výkresovém pohledu.");}
 }
 static readonly Inv.SurfaceTextureTypeEnum[] roughnessTypes={
  Inv.SurfaceTextureTypeEnum.kBasicSurfaceType,
  Inv.SurfaceTextureTypeEnum.kMaterialRemovalRequiredSurfaceType,
  Inv.SurfaceTextureTypeEnum.kMaterialRemovalProhibitedSurfaceType};
 Inv.SurfaceTextureSymbol SurfaceMark(Inv.Point2d p,string text,int process,Inv.GeometryIntent intent=null,bool majority=false){
  var definition=sheet.SurfaceTextureSymbols.CreateDefinition();
  definition.SurfaceTextureType=roughnessTypes[process];
  definition.IsMajority=majority;
  // Inventor uses a distinct definition for each surface texture standard.
  try{
   if(definition is Inv.SurfaceTextureISODefinition iso){
    if(iso.StandardReference==Inv.SurfaceTextureStandardReferenceTypeEnum.kISO2192012021Standard)iso.SurfaceProfileUpperTolerance=text;
    else iso.FirstRequirement=text;
   }
   else if(definition is Inv.SurfaceTextureDINDefinition din)din.FirstRequirement=text;
   else if(definition is Inv.SurfaceTextureANSIDefinition ansi)ansi.MaximumRoughness=text;
   else return sheet.SurfaceTextureSymbols.Add(Leader(p,intent),roughnessTypes[process],Majority:majority,MaximumRoughness:text);
   return sheet.SurfaceTextureSymbols.AddByDefinition(Leader(p,intent),definition);
  }catch(System.Runtime.InteropServices.COMException) when(definition.StandardReference!=Inv.SurfaceTextureStandardReferenceTypeEnum.kISO2192012021Standard){
   return sheet.SurfaceTextureSymbols.Add(Leader(p,intent),roughnessTypes[process],Majority:majority,MaximumRoughness:text);
  }
 }
 static string SurfaceText(Inv.SurfaceTextureSymbol surface){
  var definition=surface.Definition;
  if(definition is Inv.SurfaceTextureISODefinition iso)
   return iso.StandardReference==Inv.SurfaceTextureStandardReferenceTypeEnum.kISO2192012021Standard?iso.SurfaceProfileUpperTolerance:iso.FirstRequirement;
  if(definition is Inv.SurfaceTextureDINDefinition din)return din.FirstRequirement;
  if(definition is Inv.SurfaceTextureANSIDefinition ansi)return ansi.MaximumRoughness;
  return null;
 }
 Inv.TextStyle ParenthesisStyle(){
  var original=NoteStyle();
  var style=doc.StylesManager.TextStyles.Cast<Inv.TextStyle>().FirstOrDefault(t=>t.Name=="AV Tools - Závorky drsnosti")
    ??(Inv.TextStyle)original.Copy("AV Tools - Závorky drsnosti");
  style.FontSize=.9;
  return style;
 }
 void Parenthesis(double x,double y,string text){
  var note=sheet.DrawingNotes.GeneralNotes.AddFitted(SheetPoint(x,y+.6),text,ParenthesisStyle());
  TagObject(note.AttributeSets,SurfaceTag+"Extra","1");
 }
 void PutSummary(string[] row){
  var v=UnpackFinish(row);
  var methods=RowMethods(row);
  var extras=row[2][0]=='3'?new[]{""}:row.Skip(3).ToArray();
  double Pitch(string text)=>Math.Max(2.4,1.3+text.Length*.2);
  string mainText=v[0]+" "+v[1];
  double required=Pitch(mainText)+extras.Sum(Pitch)+(row[2][0]=='0'?0:1.6);
  Require(required<sheet.Width-2,"Řada drsností se nevejde na list. Zvol méně výjimek nebo větší formát.");
  var p=Spot(1,contentWidth:required);
  double x=p.X;
  if(row[2][0]=='1'){Parenthesis(x,p.Y,"(");x+=.8;}
  var main=SurfaceMark(SheetPoint(x,p.Y),mainText,methods[0]-'0');
  TagObject(main.AttributeSets,SurfaceTag,SurfaceKey(row));
  x+=Pitch(mainText);
  if(row[2][0]=='1')Parenthesis(x,p.Y,")");
  if(row[2][0]=='2'||row[2][0]=='3'){
   Parenthesis(x,p.Y,"(");x+=.8;
   foreach(var entry in extras){
    var mark=SurfaceMark(SheetPoint(x,p.Y),entry,row[2][0]=='3'?0:methods[Array.IndexOf(extras,entry)+1]-'0');
    TagObject(mark.AttributeSets,SurfaceTag+"Extra","1");
    x+=Pitch(entry);
   }
   Parenthesis(x,p.Y,")");
  }
 }
 void QuickSurface(string[] v){
  Require(SurfaceKey(ReadSurface(doc,sheet))==SurfaceKey(originalSurface),"Drsnost byla mezitím změněna.");
  var tx=sw.TransactionManager.StartTransaction((Inv._Document)doc,"AV Tools – drsnost");
  try{DeleteSurface();PutSummary(PackFinish(v));tx.End();}catch{tx.Abort();throw;}
  originalSurface=ReadSurface(doc,sheet);
  bool pending=changed;SetSurface(v);changed=pending;if(!pending)RememberSet();
  Message("Drsnost vložena.");
 }
 static readonly Inv.GeometricCharacteristicEnum[] characteristic={
  Inv.GeometricCharacteristicEnum.kStraightness,Inv.GeometricCharacteristicEnum.kFlatness,Inv.GeometricCharacteristicEnum.kCircularity,Inv.GeometricCharacteristicEnum.kCylindricity,
  Inv.GeometricCharacteristicEnum.kProfileOfAnyLine,Inv.GeometricCharacteristicEnum.kProfileOfAnySurface,Inv.GeometricCharacteristicEnum.kParallelism,Inv.GeometricCharacteristicEnum.kPerpendicularity,
  Inv.GeometricCharacteristicEnum.kAngularity,Inv.GeometricCharacteristicEnum.kPosition,Inv.GeometricCharacteristicEnum.kConcentricityAndCoaxiality,
  Inv.GeometricCharacteristicEnum.kSymmetry,Inv.GeometricCharacteristicEnum.kCircularRunout,Inv.GeometricCharacteristicEnum.kTotalRunout
 };
 static readonly Inv.WeldSymbolTypeEnum[] weldTypes={
  Inv.WeldSymbolTypeEnum.kFilletWeldSymbolType,Inv.WeldSymbolTypeEnum.kSquareGrooveOrSquareButtWeldSymbolType,Inv.WeldSymbolTypeEnum.kVGrooveOrButtWeldSymbolType,
  Inv.WeldSymbolTypeEnum.kVButtWeldWithBroadRootFaceSymbolType,Inv.WeldSymbolTypeEnum.kUGrooveOrButtWeldSymbolType,Inv.WeldSymbolTypeEnum.kJGrooveOrButtWeldSymbolType,
  Inv.WeldSymbolTypeEnum.kBevelGrooveOrButtWeldSymbolType,Inv.WeldSymbolTypeEnum.kSpotOrProjectionWeldSymbolType,Inv.WeldSymbolTypeEnum.kSeamWeldSymbolType,
  Inv.WeldSymbolTypeEnum.kPlugWeldSymbolType,Inv.WeldSymbolTypeEnum.kBevelButtWeldWithBroadRootFaceSymbolType,Inv.WeldSymbolTypeEnum.kBackOrBackingOrBeadWeldSymbolType,
  Inv.WeldSymbolTypeEnum.kSimplifiedButtWeldSymbolType,Inv.WeldSymbolTypeEnum.kSpotWeldOnReferenceLineWeldSymbolType,Inv.WeldSymbolTypeEnum.kSeamWeldOnReferenceLineWeldSymbolType};
 void Weld(Inv.Point2d p,Inv.GeometryIntent intent,Recipe recipe,string[] v){
  var definitions=sheet.WeldingSymbols.CreateDefinitions();
  var def=definitions.Add();
  def.AllAroundSymbol=v[5]=="Ano";def.FieldWeldingSymbol=v[6]=="Ano";
  def.TailNote=v[4];def.StaggerType=v[7]=="Ano"?Inv.StaggerTypeEnum.kISOMoveWeldStagger:Inv.StaggerTypeEnum.kNoWeldStagger;
  Action<Inv.WeldSymbol> setup=s=>{
   s.WeldSymbolType=(int)weldTypes[Option(recipe,0,v[0])];
   s.SizeOrStrength=v[2];s.Length=v[3];
   var intermittent=Regex.Match(v[3],@"^([1-9][0-9]*)\s*[xX×]\s*([0-9]+(?:[.,][0-9]+)?)\s*\(([0-9]+(?:[.,][0-9]+)?)\)$");
   if(intermittent.Success){s.Number=intermittent.Groups[1].Value;s.Length=intermittent.Groups[2].Value;s.Spacing=intermittent.Groups[3].Value;}

  };
  int side=Option(recipe,1,v[1]);
  if(side==0||side==2)setup(def.WeldSymbolOne);
  if(side==1||side==2)setup(def.WeldSymbolTwo);
  sheet.WeldingSymbols.Add(Leader(p,intent),definitions);
 }
 void Geometric(Inv.Point2d p,Inv.GeometryIntent intent,Recipe recipe,string[] v){
  var rows=sheet.FeatureControlFrames.CreateFeatureControlFrameRows();
  string tolerance=(v[2]=="⌀"?"⌀":"")+v[1]+(v[3]=="Bez"?"":v[3]=="M"?"Ⓜ":"Ⓛ");
  rows.Add(characteristic[Option(recipe,0,v[0])],tolerance,"",v[4],v[5],v[6]);
  sheet.FeatureControlFrames.Add(Leader(p,intent),rows);
 }
 void Edge(Inv.Point2d p,Inv.GeometryIntent intent,string[] v){
  var definition=sheet.EdgeSymbols.CreateDefinition(Inv.EdgeSymbolValuePositionTypeEnum.kEdgeSymbolValueDirectionUndefined,Inv.EdgeSymbolIndicationTypeEnum.kAllEdgesIndicationType);
  definition.UndefinedValue=v[1]+v[2];
  sheet.EdgeSymbols.Add(Leader(p,intent),definition);
 }
 void InsertDirect(bool forceAutomatic=false){
  Guard();
  var r=current;var v=Values();
  Require(validRecipe&&r.Validate(v)==null,"Zkontroluj hodnoty.");
  if(r.Name==NativeName){QuickSurface(v);return;}
  if(r.Name==DatumName){RunNative("Základna");Message("Umísti základnu nativním příkazem Inventoru a nastav označení "+v[0]+".");return;}
  bool local=r.Name==GtolName?v[7]!="Volný rámeček":r.Name==EdgeName?v[0]=="Vybraná hrana":r.Name==LibraryName?v[2]=="Vybraný prvek":true;
  var intent=local?Intent():null;
  Action<Inv.Point2d> insert=p=>{
   var transaction=sw.TransactionManager.StartTransaction((Inv._Document)doc,"AV Tools – značka");
   try{
    switch(r.Name){
     case LocalName: SurfaceMark(p,v[0]+" "+v[1],v[2][0]-'0',intent);break;
     case WeldName: Weld(p,intent,r,v);break;
     case GtolName: Geometric(p,intent,r,v);break;
     case EdgeName: Edge(p,intent,v);break;

     case LibraryName:
      string note=sampleSymbols[Option(r,0,v[0])]+" "+v[1];
      if(local)sheet.DrawingNotes.LeaderNotes.Add(Leader(p,intent),FormatNote(note));
      else sheet.DrawingNotes.GeneralNotes.AddFitted(p,FormatNote(note),NoteStyle());
      break;
    }
    transaction.End();
   }catch{transaction.Abort();throw;}
  };
  if(forceAutomatic||!UsesCursor())insert(Spot(1));
  else BeginPlacement(insert);
 }
 void InsertRecipeNow(){
  Guard();
  Require(current!=null&&!Direct(current)&&validRecipe&&current.Validate(Values())==null,"Vyber platný textový předpis.");
  InsertStandaloneNote(Formatted());
 }
 void InsertStandaloneNote(string text){
  Guard();
  Require(!String.IsNullOrWhiteSpace(text)&&!Regex.IsMatch(text,@"[\[\]<>$]"),"Doplň údaje předpisu.");
  var data=Wrap(caps.Checked?Upper(text):text,62);
  sheet.DrawingNotes.GeneralNotes.AddFitted(Spot(data.Split('\n').Length,standalone:true),FormatNote(data),NoteStyle());
  doc.Update2(true);
  Message("Samostatná poznámka vložena na list.");
 }
 internal static bool NativeWeldLengthValid(string length){
  decimal val;
  if(decimal.TryParse(length.Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out val)&&val>0)return true;
  return Regex.IsMatch(length,@"^[1-9][0-9]*\s*[xX×]\s*[0-9]+(?:[.,][0-9]+)?\s*\([0-9]+(?:[.,][0-9]+)?\)$");
 }
 public static string ValidateEdgeMark(string sign,string amount){
  decimal val;
  if(!new[]{"+","-","−","±"}.Contains(sign))return "Vyber znaménko: + přesah, – úbytek nebo ± obojí.";
  return decimal.TryParse(amount.Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out val)&&val>0?null:"Zadej kladnou velikost mezní odchylky v mm.";
 }
 static readonly Dictionary<string,string[]> nativeIds=new Dictionary<string,string[]>{
  {"Značka svaru",new[]{"DrawingWeldingSymbolCmd","DrawingWeldSymbolCmd"}},{"Geometrická tolerance",new[]{"DrawingFeatureControlFrameCmd"}},{"Dílčí základna",new[]{"DrawingDatumTargetCircleCmd"}},{"Housenka svaru",new[]{"DrawingCaterpillarWeldCmd"}},{"Zakončení svaru",new[]{"DrawingWeldEndTreatmentCmd"}},
  {"Základna",new[]{"DrawingDatumIdentifierSymbolCmd"}},{"Drsnost povrchu",new[]{"DrawingSurfaceTextureSymbolCmd"}},
  {"Popis díry",new[]{"DrawingHoleThreadNotesCmd"}},{"Závity",new[]{"DrawingHoleThreadNotesCmd"}},
  {"Slepé díry",new[]{"DrawingHoleThreadNotesCmd"}},{"Otvory",new[]{"DrawingHoleThreadNotesCmd"}},
  {"Sražení",new[]{"DrawingChamferNoteCmd"}},{"Směr stop",new[]{"DrawingSurfaceTextureSymbolCmd"}},
  {"Značka středu",new[]{"DrawingCentermarkCmd","DrawingCenterMarkCmd"}},{"Osa",new[]{"DrawingCenterlineCmd"}},
  {"Pozice kusovníku",new[]{"DrawingBalloonCmd"}},{"Sdružené pozice",new[]{"DrawingBalloonAllCmd"}},{"Hrany neurčitého tvaru",new[]{"DrawingEdgeSymbolCmd"}},{"Značka revize",new[]{"DrawingRevisionTagCmd"}},{"Revizní obláček",new[]{"DrawingRevisionCloudCmd"}},
  {"Lomená odkazová čára",new[]{"DrawingLeaderTextCmd","DrawingLeaderNoteCmd"}}
 };
 void RunNative(string name){
  Guard();
  Require(nativeIds.ContainsKey(name),"Příkaz Inventoru není k dispozici.");
  var choices=nativeIds[name];
  var commands=sw.CommandManager.ControlDefinitions.Cast<Inv.ControlDefinition>().ToList();
  var command=commands.FirstOrDefault(c=>choices.Contains(c.InternalName,StringComparer.OrdinalIgnoreCase));
  if(command==null){
   var roots=choices.Select(x=>x.Replace("Cmd","")).ToArray();
   command=commands.FirstOrDefault(c=>roots.Any(z=>c.InternalName.IndexOf(z,StringComparison.OrdinalIgnoreCase)>=0));
  }
  Require(command!=null,"Příkaz v aktivní verzi Inventoru nebyl nalezen. Použij kartu Poznámka.");
  nativeCommand=command.InternalName;command.Execute();Message("Dokonči příkaz v Inventoru • "+name);
 }
 Button NativeCommands(){
  var menu=new ContextMenuStrip{Font=Font};
  var button=Btn("Ω ▾",()=>{});
  button.Disposed+=(o,e)=>menu.Dispose();
  foreach(var item in nativeIds.Keys.Where(x=>!new[]{"Závity","Slepé díry","Otvory","Směr stop"}.Contains(x))){
   string name=item;menu.Items.Add(name,null,(o,e)=>Safe(()=>RunNative(name)));
  }
  button.Click+=(o,e)=>menu.Show(button,new System.Drawing.Point(0,0),ToolStripDropDownDirection.AboveRight);
  return button;
 }
}
}
