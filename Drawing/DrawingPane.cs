using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Globalization;
using Inv=Inventor;

namespace AvInv {
public partial class DrawingPane : UserControl {
 static readonly Color ink=Color.FromArgb(33,33,33),accent=Color.FromArgb(0,120,199);
 const string ToleranceKey="Všeobecné tolerance";
 const string NoteTag="AVToolsPrescriptions", SurfaceTag="AVToolsRoughness";
 readonly Inv.Application sw;
 Inv.DrawingDocument doc;
 Inv.Sheet sheet;
 readonly StampPane stamp;
 readonly Timer contextTimer;
 string title="", initial="";
 bool modernTitle,hasAvTitle,loadedCaps;
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr window);
 float dpi=1f;
 readonly List<string[]> catalog;
 CheckBox caps=new CheckBox{Text="Velká písmena (zachovat jednotky)",AutoSize=true};
 TextBox phrase=new TextBox(),draft=new TextBox();
 Label status=new Label{Dock=DockStyle.Fill,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft};
 Deck pages=new Deck{Dock=DockStyle.Fill};
 public bool IsPlacing=>PlacementActive||NativeActive();
 static string canon(string s)=>(s??"").Replace("\r","").Trim();
 public DrawingPane(dynamic app) {
  sw=(Inv.Application)app;
  try {if(sw!=null)dpi=Math.Max(1f,GetDpiForWindow(new IntPtr(sw.MainFrameHWND))/96f);}
  catch(System.Runtime.InteropServices.COMException){}
  Size=new Size(500,900);
  AutoScaleMode=AutoScaleMode.None;
  Font=new Font("Segoe UI",12.5f*dpi,FontStyle.Regular,GraphicsUnit.Pixel);
  string root=Path.GetDirectoryName(typeof(DrawingPane).Assembly.Location);
  string path=Path.Combine(root,"Predpisy.txt");
  if(!File.Exists(path)) path=Path.Combine(root,"Drawing","Predpisy.txt");
  catalog=File.ReadAllLines(path).Where(x=>x.Length>0&&!x.StartsWith("#")).Select(x=>x.Split('|')).ToList();
  Require(catalog.All(x=>x.Length==4),"Chyba katalogu předpisů.");
  AvPreferences.Initialize();
  caps.Checked=AvPreferences.DefaultCaps;
  stamp=new StampPane(app);
  Shell();
  caps.CheckedChanged+=(o,e)=>{RenderQueue();RefreshPreview();};
  contextTimer=new Timer{Interval=500};
  contextTimer.Tick+=(o,e)=>Safe(CheckContext);
  contextTimer.Start();
  Disposed+=(o,e)=>{Stop();contextTimer.Dispose();};
  if(sw!=null)Safe(Reload);
 }
 void CheckContext() {
  var active=sw.ActiveDocument as Inv.DrawingDocument;
  if(active==doc&&(active==null||active.ActiveSheet.InternalName==sheet?.InternalName)){
   if(active!=null)hasAvTitle=modernTitle=StampPane.HasAvTitle(active);
   return;
  }
  Stop();
  if(Dirty()) {
   Message("Změnil se dokument nebo list. Před použitím načti aktivní výkres.",true);
   return;
  }
  Reload();
 }
 public void Stop(){CancelMarkPlacement();StopNative();}
 public void RefreshDocument(){Safe(CheckContext);}
 bool Add(){
  string val=canon(phrase.Text);
  string compact=CompactTolerance(val);
  if(modernTitle&&compact!=null){
   stamp.StageTolerance(compact);
   Message("Tolerance je vyplněna v razítku.");
   return true;
  }
  AddText(val,Regex.IsMatch(val,@"^(Obecná geometrická|Všeobecné (rozměrové )?tolerance|Obecné rozměrové tolerance)",RegexOptions.IgnoreCase)?1:0);
  if(!ValidToleranceClass(val))Message("Ověř třídu ISO 2768 podle vydání normy a zadání.",true);
  return false;
 }
 void Reload(){
  var active=sw.ActiveDocument as Inv.DrawingDocument;
  doc=active;sheet=active?.ActiveSheet;
  title=doc?.DisplayName??"";
  hasAvTitle=modernTitle=doc!=null&&StampPane.HasAvTitle(doc);
  var note=doc==null?null:Find();
  initial=note==null?"":canon(note.Text);
  draft.Text=initial;
  caps.Checked=AvPreferences.DefaultCaps;
  loadedCaps=caps.Checked;
  if(sheet!=null&&sheet.AttributeSets.NameIsUsed["AVToolsCaps"])
      caps.Checked=(string)sheet.AttributeSets["AVToolsCaps"]["State"].Value=="1";
  loadedCaps=caps.Checked;
  contextLabel.Text=doc==null?"Bez aktivního výkresu":title+" • "+sheet.Name;
  stamp.RefreshDocument();
  LoadSet();
  UpdatePrimary();
  Message(doc==null?"Otevři výkres a vyber list.":"Načteno. Vyber předpis nebo uprav razítko.");
 }
 void Guard(){
  Require(doc!=null&&sw.ActiveDocument==doc&&doc.ActiveSheet.InternalName==sheet?.InternalName,"Změnil se list. Načti aktivní výkres.");
  Require(!PlacementActive,"Nejdřív umísti značku nebo stiskni Esc.");
  var current=Find();
  Require((current==null?"":canon(current.Text))==initial,"Poznámka byla změněna mimo panel. Obnov list.");
 }
 Inv.GeneralNote Find(){
  var found=sheet.DrawingNotes.GeneralNotes.Cast<Inv.GeneralNote>().Where(n=>n.AttributeSets.NameIsUsed[NoteTag]).ToArray();
  Require(found.Length<=1,"Více bloků AV na listu. Zkontroluj kopie.");
  return found.FirstOrDefault();
 }
 static void TagObject(Inv.AttributeSets sets,string tag,string data){
  var set=sets.NameIsUsed[tag]?sets[tag]:sets.Add(tag);
  if(set.NameIsUsed["Data"])set["Data"].Value=data;
  else set.Add("Data",Inv.ValueTypeEnum.kStringType,data);
 }
 static string Attrib(Inv.AttributeSets sets,string tag){
  return sets.NameIsUsed[tag]?(string)sets[tag]["Data"].Value:null;
 }
 string[] ReadSurface(Inv.DrawingDocument d,Inv.Sheet h){
  var marks=h.SurfaceTextureSymbols.Cast<Inv.SurfaceTextureSymbol>()
   .Where(n=>n.AttributeSets.NameIsUsed[SurfaceTag]).ToArray();
  if(marks.Length==0)return null;
  Require(marks.Length==1,"Na listu je více skupin drsnosti AV.");
  var row=Attrib(marks[0].AttributeSets,SurfaceTag).Split('|');
  UnpackFinish(row);
  string ReadValue(Inv.SurfaceTextureSymbol surface,string fallback){
   string actual=SurfaceText(surface);
   if(actual==null)return fallback;
   var match=Regex.Match(actual,@"^\s*(Ra|Rz)\s*([0-9]+(?:[.,][0-9]+)?)\s*$",RegexOptions.IgnoreCase);
   Require(match.Success,"Změněná drsnost není v podporovaném formátu Ra nebo Rz s jednou hodnotou. Zkontroluj skupinu AV.");
   string parameter=String.Equals(match.Groups[1].Value,"Ra",StringComparison.OrdinalIgnoreCase)?"Ra":"Rz";
   return parameter+" "+match.Groups[2].Value.Replace('.',',');
  }
  string main=ReadValue(marks[0],row[0]+" "+row[1]);
  row[0]=main.Substring(0,2);row[1]=main.Substring(3);
  var extras=h.SurfaceTextureSymbols.Cast<Inv.SurfaceTextureSymbol>().Where(n=>n.AttributeSets.NameIsUsed[SurfaceTag+"Extra"]).OrderBy(n=>n.Position.X).ToArray();
  int expected=row[2][0]=='3'?1:row.Length-3;
  Require(extras.Length==expected,"Změnil se počet výjimek drsnosti AV.");
  int method=Array.IndexOf(roughnessTypes,marks[0].Definition.SurfaceTextureType);
  Require(method>=0,"Neznámý typ úběru hlavní značky drsnosti.");
  string methods=method.ToString();
  for(int i=0;i<extras.Length;i++){
   if(row[2][0]=='3'){
    Require(String.IsNullOrEmpty(SurfaceText(extras[i])),"Prázdná značka výjimky obsahuje hodnotu.");
   }else{
    row[i+3]=ReadValue(extras[i],row[i+3]);
    method=Array.IndexOf(roughnessTypes,extras[i].Definition.SurfaceTextureType);
    Require(method>=0,"Neznámý typ úběru výjimky drsnosti.");
    methods+=method.ToString();
   }
  }
  row[2]=FinishCode(row[2].Substring(0,1),methods);
  UnpackFinish(row);
  return row;
 }
 void DeleteSurface(){
  foreach(var native in sheet.SurfaceTextureSymbols.Cast<Inv.SurfaceTextureSymbol>().Where(x=>(x.AttributeSets.NameIsUsed[SurfaceTag]||x.AttributeSets.NameIsUsed[SurfaceTag+"Extra"])).ToList())native.Delete();
  foreach(var note in sheet.DrawingNotes.GeneralNotes.Cast<Inv.GeneralNote>().Where(x=>x.AttributeSets.NameIsUsed[SurfaceTag]||x.AttributeSets.NameIsUsed[SurfaceTag+"Extra"]).ToList())note.Delete();
 }
 Inv.Point2d SheetPoint(double x,double y)=>sw.TransientGeometry.CreatePoint2d(x,y);
 static string FormatNote(string text)=>System.Security.SecurityElement.Escape(text).Replace("\r","").Replace("\n","<Br/>");
 Inv.TextStyle NoteStyle(){
  var original=doc.StylesManager.ActiveStandardStyle.ActiveObjectDefaults.GeneralNoteStyle;
  var style=doc.StylesManager.TextStyles.Cast<Inv.TextStyle>().FirstOrDefault(t=>t.Name=="AV Tools - Poznámka")
    ??(Inv.TextStyle)original.Copy("AV Tools - Poznámka");
  style.FontSize=.35;
  style.HorizontalJustification=Inv.HorizontalTextAlignmentEnum.kAlignTextLeft;
  style.VerticalJustification=Inv.VerticalTextAlignmentEnum.kAlignTextUpper;
  return style;
 }
 Inv.Point2d Spot(int rows,bool surface=false,bool standalone=false,double contentWidth=18) {
  // Inventor drawing units are centimetres.
  double width=Math.Min(contentWidth,sheet.Width-2);
  double height=Math.Max(1.0,rows*.65);
  double y=sheet.TitleBlock==null?2:sheet.TitleBlock.RangeBox.MaxPoint.Y+.7;
  if(surface)y+=1.2;
  var bounds=new List<RectangleF>();
  foreach(Inv.DrawingView v in sheet.DrawingViews)
   bounds.Add(new RectangleF((float)(v.Position.X-v.Width/2),(float)(v.Position.Y-v.Height/2),(float)v.Width,(float)v.Height));
  foreach(Inv.GeneralNote n in sheet.DrawingNotes.GeneralNotes)
  {
   if(!standalone&&n.AttributeSets.NameIsUsed[NoteTag])continue;
   if(!standalone&&n.AttributeSets.NameIsUsed[SurfaceTag])continue;
   var box=n.RangeBox;
   bounds.Add(new RectangleF((float)box.MinPoint.X,(float)box.MinPoint.Y,(float)(box.MaxPoint.X-box.MinPoint.X),(float)(box.MaxPoint.Y-box.MinPoint.Y)));
  }
  Action<Inv.Box2d> addBox=box=>bounds.Add(new RectangleF((float)box.MinPoint.X,(float)box.MinPoint.Y,(float)(box.MaxPoint.X-box.MinPoint.X),(float)(box.MaxPoint.Y-box.MinPoint.Y)));
  Action<Inv.Point2d,float,float> addAnchor=(p,w,h)=>bounds.Add(new RectangleF((float)p.X-.5f,(float)p.Y-.5f,w,h));
  foreach(Inv.PartsList item in sheet.PartsLists)addBox(item.RangeBox);
  foreach(Inv.CustomTable item in sheet.CustomTables)addBox(item.RangeBox);
  foreach(Inv.RevisionTable item in sheet.RevisionTables)addBox(item.RangeBox);
  foreach(Inv.HoleTable item in sheet.HoleTables)addBox(item.RangeBox);
  foreach(Inv.LeaderNote item in sheet.DrawingNotes.LeaderNotes)addBox(item.RangeBox);
  foreach(Inv.DrawingDimension item in sheet.DrawingDimensions){try{addBox(item.Text.RangeBox);}catch(System.Runtime.InteropServices.COMException){}}
  foreach(Inv.SketchedSymbol item in sheet.SketchedSymbols)addBox(item.RangeBox);
  foreach(Inv.Balloon item in sheet.Balloons)addAnchor(item.Position,1.5f,1.5f);
  foreach(Inv.DrawingWeldingSymbol item in sheet.WeldingSymbols)addAnchor(item.Position,6f,2.5f);
  foreach(Inv.FeatureControlFrame item in sheet.FeatureControlFrames)addAnchor(item.Position,6f,2f);
  foreach(Inv.EdgeSymbol item in sheet.EdgeSymbols)addAnchor(item.Position,3f,2f);
  foreach(Inv.SurfaceTextureSymbol n in sheet.SurfaceTextureSymbols)
  {
   if(!standalone&&(n.AttributeSets.NameIsUsed[SurfaceTag]||n.AttributeSets.NameIsUsed[SurfaceTag+"Extra"]))continue;
   bounds.Add(new RectangleF((float)n.Position.X-.5f,(float)n.Position.Y-.5f,4f,1.5f));
  }
  for(double yy=y;yy+height<sheet.Height-1;yy+=.75){
   for(double x=Math.Max(1,sheet.Width-width-1);x>=1;x-=2) {
    var candidate=new RectangleF((float)x,(float)yy,(float)width,(float)height);
    if(!bounds.Any(b=>{b.Inflate(.25f,.25f);return candidate.IntersectsWith(b);}))return SheetPoint(x,yy+height);
   }
  }
  throw new InvalidOperationException("Na listu není volné místo nad razítkem. Přesuň pohled nebo poznámky.");
 }
 void Apply(){
  Guard();
  var tol=queue.Where(x=>x.Enabled&&x.Surface==null&&modernTitle&&CompactTolerance(x.Text)!=null).ToList();
  if(tol.Select(x=>CompactTolerance(x.Text)).Distinct().Count()>1)throw new InvalidOperationException("Vyber jedinou všeobecnou toleranci.");
  string text=String.Join("\n",queue.Where(x=>x.Enabled&&x.Surface==null&&!tol.Contains(x)).Select(x=>x.Text));
  Require(!Regex.IsMatch(text,@"[\[\]<>$]"),"Doplň parametry předpisu.");
  string titleTolerance=modernTitle?(tol.Count>0?CompactTolerance(tol[0].Text):AvTitle.Read(doc,ToleranceKey)):"";
  Require(!modernTitle||ToleranceStandard(titleTolerance)==""||!ToleranceNotesContain(text,ToleranceStandard(titleTolerance)),
      "Stejná norma je uvedená v razítku i v předpisu. Zkontroluj rozsah.");
  string data=Wrap(caps.Checked?Upper(text):text,62);
  var surface=queue.FirstOrDefault(x=>x.Enabled&&x.Surface!=null);
  Require(SurfaceKey(originalSurface)==SurfaceKey(ReadSurface(doc,sheet)),"Drsnost byla změněna. Načti výkres.");
  if((initial!=""&&data==""||originalSurface!=null&&surface==null)&&MessageBox.Show(this,"Odebrat vypnuté předpisy nebo drsnost z listu?","AV Tools",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
  var tx=sw.TransactionManager.StartTransaction((Inv._Document)doc,"AV Tools – předpisy");
  try{
   var note=Find();
   if(data==""){if(note!=null)note.Delete();}
   else {
    var p=Spot(data.Split('\n').Length,surface!=null);
    if(note==null)note=sheet.DrawingNotes.GeneralNotes.AddFitted(p,FormatNote(data),NoteStyle());
    else note.FormattedText=FormatNote(data);
    note.Position=p;TagObject(note.AttributeSets,NoteTag,"1");
   }
   if(SurfaceKey(surface?.Surface)!=SurfaceKey(originalSurface)){
    DeleteSurface();
    if(surface!=null)PutSummary(surface.Surface);
   }
   if(tol.Count>0){AvTitle.Write(doc,ToleranceKey,CompactTolerance(tol[0].Text));AvTitle.UpdateTitles(doc);}
   var set=sheet.AttributeSets.NameIsUsed["AVToolsCaps"]?sheet.AttributeSets["AVToolsCaps"]:sheet.AttributeSets.Add("AVToolsCaps");
   string cap=caps.Checked?"1":"0";
   if(set.NameIsUsed["State"])set["State"].Value=cap;
   else set.Add("State",Inv.ValueTypeEnum.kStringType,cap);
   tx.End();
  } catch {tx.Abort();throw;}
  queue.RemoveAll(x=>tol.Contains(x));
  try{RememberSet();}catch{}
  doc.Update2(true);
  Reload();
  Message("Použito. Zkontroluj umístění a ulož výkres.",!ValidToleranceClass(text));
 }
 void ExportPdf(){DrawingPdf.Export(sw,(ModifierKeys&Keys.Shift)!=0);}
 string AuditDocument(Inv.DrawingDocument d){
  var std=d.StylesManager.ActiveStandardStyle;
  var czech=CultureInfo.GetCultureInfo("cs-CZ");
  var report=new List<string>{
   "Výkres: "+d.DisplayName,
   "List: "+sheet.Name+" • "+(sheet.Width*10).ToString("0.#",czech)+" × "+(sheet.Height*10).ToString("0.#",czech)+" mm",
   "Výkresová norma: "+std.Name+" / "+std.InternationalStandardReference,
   "Promítání: "+(std.FirstAngleProjection?"první kvadrant":"třetí kvadrant"),
   "Jednotky: "+std.LinearUnits+" • desetinný oddělovač "+std.DecimalMarkerType,
   "Razítko: "+(sheet.TitleBlock==null?"CHYBÍ":sheet.TitleBlock.Name),
   "Počet kót: "+sheet.DrawingDimensions.Count,
   "Počet textových poznámek: "+sheet.DrawingNotes.Count,
   "Počet tabulek: "+(sheet.PartsLists.Count+sheet.CustomTables.Count+sheet.RevisionTables.Count+sheet.HoleTables.Count)+" / kusovníky "+sheet.PartsLists.Count,
   "Počet značek drsnosti: "+sheet.SurfaceTextureSymbols.Count,
   "Počet svarových značek: "+sheet.WeldingSymbols.Count,
   "Počet rámečků tolerance: "+sheet.FeatureControlFrames.Count
  };
  foreach(Inv.DrawingView view in sheet.DrawingViews)report.Add("Pohled: "+view.Name+" | "+view.ScaleString);
  var findings=new List<string>();
  if(!std.Name.ToUpperInvariant().Contains("ISO"))findings.Add("Pro nový český výkres ověř profil ISO a pravidla zakázky.");
  if(!std.FirstAngleProjection)findings.Add("Ověř shodu promítání se značkou v razítku.");
  if(std.LinearUnits!=Inv.UnitsTypeEnum.kMillimeterLengthUnits)findings.Add("Zkontroluj jednotky výkresu a formulářů AV.");
  if(sheet.TitleBlock==null)findings.Add("Na listu chybí razítko.");
  if(modernTitle){
   string tolerance=AvTitle.Read(d,ToleranceKey);
   if(!ValidToleranceClass(tolerance))findings.Add("Ověř třídu všeobecné tolerance podle smluveného vydání normy.");
   if(ToleranceStandard(tolerance)!=""&&ToleranceNotesContain(initial,ToleranceStandard(tolerance)))findings.Add("Stejná norma je uvedená v razítku i předpisu.");
  }
  if(!ValidToleranceClass(initial))findings.Add("Třídu ISO 2768 ověř podle úplné normy.");
  if(Regex.IsMatch(initial,@"elox",RegexOptions.IgnoreCase)&&Regex.IsMatch(initial,@"\bS[0-9]{3}[A-Z]",RegexOptions.IgnoreCase))findings.Add("Předpis kombinuje eloxování a označení oceli. Ověř materiál a povlak.");
  foreach(Inv.SurfaceTextureSymbol surface in sheet.SurfaceTextureSymbols){
   var definition=surface.Definition;
   if(definition.StandardReference.ToString().Contains("1302")){findings.Add("Značky textury používají ISO 1302. Ověř požadované vydání normy.");break;}
  }
  report.Add("");
  report.Add(findings.Count==0?"Základní kontrola bez nálezu.":"Ke kontrole");
  report.AddRange(findings.Select(x=>"• "+x));
  report.Add("Ručně ověř úplnost kót a tolerancí, vhodnost značek, razítko, návaznost na výběr a kolize s geometrií.");
  return String.Join("\r\n",report);
 }
 Button DrawingAction(string title,int id,Action callback){return Btn(title,callback);}
 void ProfileDialog(){Guard();stamp.ShowProfile();}
 static bool ValidToleranceClass(string text){
  foreach(Match m in Regex.Matches(text??"", @"ISO\s+2768:2026(?:,?\s+třída\s+|\s*/\s*)([\p{L}]+)",RegexOptions.IgnoreCase))
   if(!Regex.IsMatch(m.Groups[1].Value,@"^[fmcv]$"))return false;
  return true;
 }
 static string CompactTolerance(string value){
  var text=Regex.Replace(canon(value),@"\s+"," ");
  var current=Regex.Match(text,@"^Všeobecné tolerance lineárních a úhlových rozměrů velikosti dle ISO 2768:2026, třída ([fmcv]), rozsah (?:všechny )?jednotlivě netolerované rozměry velikosti\.$",RegexOptions.IgnoreCase);
  if(current.Success&&Regex.IsMatch(current.Groups[1].Value,@"^[fmcv]$"))return "ISO 2768:2026 / "+current.Groups[1].Value;
  var legacy=Regex.Match(text,@"^Všeobecné rozměrové tolerance dle ISO 2768-1:1989, třída ([fmcv]), rozsah (?:všechny )?jednotlivě netolerované (?:prvky|rozměry)\.$",RegexOptions.IgnoreCase);
  if(!legacy.Success)legacy=Regex.Match(text,@"^Netolerované délkové a úhlové rozměry dle ISO 2768-1:1989, třída ([fmcv])\.$",RegexOptions.IgnoreCase);
  if(legacy.Success&&Regex.IsMatch(legacy.Groups[1].Value,@"^[fmcv]$"))return "ISO 2768-1:1989 / "+legacy.Groups[1].Value;
  return null;
 }
 static string ToleranceStandard(string value){
  var match=Regex.Match(value??"", @"\bISO\s+2768(?:-1)?(?::\d{4})?\b",RegexOptions.IgnoreCase);
  return match.Success?match.Value:"";
 }
 static bool ToleranceNotesContain(string text,string norm){
  return Regex.IsMatch(Regex.Replace(text,@"\s+"," "),Regex.Escape(norm)+@"(?![\d:-])",RegexOptions.IgnoreCase);
 }
 static string Upper(string s){
 return Regex.Replace(s,@"[\p{L}]+(?:·[\p{L}]+)*",m=>{
 string w=m.Value;
 if(w.Length==1&&Regex.IsMatch(s.Substring(0,m.Index),@"(?:třída |TŘÍDA |rozsah |ROZSAH )$"))return w;
 if(Regex.IsMatch(w,@"^(?:kg|g|mg|t|µg|µm|μm|nm|mm|cm|dm|m|km|l|ml|s|ms|min|h|Hz|kHz|MHz|GHz|kW|W|MW|kN|N|Nm|N·m|N·mm|mA|mV|kV|mW|mPa|bar|mbar|Pa|kPa|MPa|GPa|J|kJ|K|°C|Ra|Rz|Rp|Rm|Rt|RSm|Rmr|µ|ks|ot|rad|daN|pH|HV|HRC|mmHg|rpm|kWh|Wh|dB|mol|mmol|ns|µs|mg|mL|mT|mN|μg|µl|mΩ|kΩ|mmHg|rev)$")||Regex.IsMatch(s.Substring(Math.Max(0,m.Index-5),Math.Min(5,m.Index)),@"(?:2768-|\d)$")&&w.Length==1)return w;
 if(Regex.IsMatch(w,@"^(?:[a-z]?[A-Z][a-z]+){2,}$")&&Regex.IsMatch(s.Substring(Math.Max(0,m.Index-1),Math.Min(1,m.Index)),@"[0-9]"))return w;
 return w.ToUpperInvariant();});}
 static void Require(bool ok,string msg){if(!ok)throw new Exception(msg);}
 static string Wrap(string data,int max=45){
 var lines=new List<string>();
 foreach(string row in canon(data).Split('\n')){
 string line="";
 foreach(string w in row.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries)){
 Require(w.Length<=max,"Příliš dlouhé slovo. Rozděl text.");
 if(line.Length>0&&line.Length+w.Length>=max){lines.Add(line);line="";}
 line+=(line==""?"":" ")+w;}
 if(line!="")lines.Add(line);}
 Require(lines.Count<=20,"Nad razítko vlož maximálně 20 řádků.");
 return String.Join("\r\n",lines);}
 void Message(string text,bool err=false){status.ForeColor=err?Color.Firebrick:accent;status.Text=text;}
 void Safe(Action a){try{a();}catch(Exception e){Message(e.Message,true);}}
 Button Btn(string label,Action action,bool main=false){
 var b=new Button{Text=label,Dock=DockStyle.Fill,FlatStyle=FlatStyle.Flat,BackColor=main?accent:Color.FromArgb(243,243,243),ForeColor=main?Color.White:ink};
 b.FlatAppearance.BorderSize=main?0:1;b.FlatAppearance.BorderColor=Color.FromArgb(202,202,202);b.FlatAppearance.MouseOverBackColor=main?Color.FromArgb(0,92,160):Color.FromArgb(218,237,253);b.Click+=(o,e)=>Safe(action);return b;}
 TableLayoutPanel Grid(Control parent,params int[] rows){
 var g=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=rows.Length,Margin=Padding.Empty};
 g.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
 foreach(int row in rows)g.RowStyles.Add(new RowStyle(row>0?SizeType.Absolute:SizeType.Percent,row>0?row*dpi:Math.Abs(row)));
 parent.Controls.Add(g);return g;}
 Panel Page(string name){var p=new Panel{AccessibleName=name,BackColor=Color.White,Padding=new Padding(1,Px(5),1,0),Dock=DockStyle.Fill,Visible=false,AutoScroll=true};pages.TabPages.Add(p);pages.Controls.Add(p);return p;}

}}
