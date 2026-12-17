using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace AvInv {

internal sealed class Encyclopedia : Form {
 readonly Color navy=Color.FromArgb(25,49,71),accent=Color.FromArgb(0,98,165),muted=Color.FromArgb(62,83,101),pale=Color.FromArgb(240,246,251);
 readonly List<GuideChapter> book;
 readonly List<Font> fonts=new List<Font>();
 readonly List<Control> anchors=new List<Control>();
 readonly Stack<GuideChapter> history=new Stack<GuideChapter>();
 readonly ComboBox area=new ComboBox(),jump=new ComboBox();
 readonly TextBox query=new TextBox();
 readonly Button back=new Button(),close=new Button(),erase=new Button();
 readonly ListBox menu=new ListBox();
 readonly Panel side=new Panel(),bar=new Panel(),scroll=new Panel{AutoScroll=true},page=new Panel();
 readonly Label topics=new Label(),searchLabel=new Label(),place=new Label();
 readonly float scale;
 readonly Font normal,strong,heading,main,small;
 bool changing,laying;
 internal GuideChapter Current{get;private set;}
 int Px(int n){return (int)Math.Round(n*scale);}
 Font Face(float n,bool bold=false){
  var f=new Font("Segoe UI",scale*n,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);fonts.Add(f);return f;
 }
 protected override void Dispose(bool disposing){
  base.Dispose(disposing);
  if(disposing)foreach(var f in fonts)f.Dispose();
 }
 internal Encyclopedia(List<GuideChapter> chapters,string category,string target,Size available,float dpi=0){
  book=chapters;Text="AV Tools   /   Technická encyklopedie";ShowInTaskbar=false;
  MinimizeBox=false;StartPosition=FormStartPosition.CenterParent;AutoScaleMode=AutoScaleMode.None;
  if(dpi>0)scale=dpi;else using(var g=CreateGraphics())scale=g.DpiX/96f;
  Font=normal=Face(14);strong=Face(14,true);heading=Face(17,true);main=Face(25,true);small=Face(12,true);
  BackColor=Color.White;ForeColor=navy;
  side.BackColor=Color.FromArgb(244,247,250);bar.BackColor=Color.White;
  Controls.AddRange(new Control[]{side,bar,scroll});scroll.Controls.Add(page);
  side.Controls.AddRange(new Control[]{topics,area,searchLabel,query,erase,menu});
  bar.Controls.AddRange(new Control[]{back,place,jump,close});
  topics.Text="KATEGORIE";searchLabel.Text="HLEDAT V KATEGORII";place.Text="V ČLÁNKU";
  foreach(var l in new[]{topics,searchLabel,place}){l.Font=small;l.ForeColor=muted;l.TextAlign=ContentAlignment.MiddleLeft;}
  foreach(var c in new[]{area,jump}){c.DropDownStyle=ComboBoxStyle.DropDownList;c.IntegralHeight=false;c.DropDownHeight=Px(330);c.DropDownWidth=Px(370);}
  foreach(var b in new[]{back,erase,close}){b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.ForeColor=accent;b.Font=strong;b.BackColor=pale;}
  close.Text="Zavřít";close.BackColor=accent;close.ForeColor=Color.White;close.DialogResult=DialogResult.Cancel;CancelButton=close;
  erase.Text="×";erase.AccessibleName="Vymazat hledání";erase.Click+=(s,e)=>{query.Clear();query.Focus();};
  back.Text="‹  Zpět";back.Click+=(s,e)=>GoBack();
  query.AccessibleName="Vyhledat v kategorii";menu.AccessibleName="Podkategorie";area.AccessibleName="Kategorie";jump.AccessibleName="Přejít na část článku";
  area.Items.AddRange(book.Select(x=>x.Category).Distinct().ToArray());
  menu.IntegralHeight=false;menu.BorderStyle=BorderStyle.None;menu.BackColor=side.BackColor;menu.DrawMode=DrawMode.OwnerDrawVariable;
  menu.MeasureItem+=(s,e)=>{
   if(e.Index<0||e.Index>=menu.Items.Count)return;
   e.ItemHeight=Math.Max(Px(34),Measure(menu.Items[e.Index].ToString(),normal,menu.ClientSize.Width-Px(41))+Px(13));
  };
  menu.DrawItem+=(s,e)=>{
   if(e.Index<0||e.Index>=menu.Items.Count)return;
   bool selected=(e.State&DrawItemState.Selected)!=0;
   var rect=e.Bounds;
   using(var fill=new SolidBrush(selected?Color.FromArgb(216,235,251):menu.BackColor))e.Graphics.FillRectangle(fill,rect);
   if(selected)using(var c=new SolidBrush(accent))e.Graphics.FillRectangle(c,rect.Left,rect.Top,Px(3),rect.Height);
   rect.Inflate(-Px(11),-1);
   var entry=(GuideChapter)menu.Items[e.Index];var face=entry.Name==GuideChapter.Overview?strong:normal;
   int h=Measure(entry.ToString(),face,rect.Width);
   rect.Y+=Math.Max(0,(rect.Height-h)/2);
   TextRenderer.DrawText(e.Graphics,entry.ToString(),face,rect,selected?accent:navy,flags);
   if(menu.Focused&&(e.State&DrawItemState.Focus)!=0)e.DrawFocusRectangle();
  };
  menu.SelectedIndexChanged+=(s,e)=>{if(!changing&&menu.SelectedItem!=null)Read((GuideChapter)menu.SelectedItem,true);};
  area.SelectedIndexChanged+=(s,e)=>{if(!changing){changing=true;query.Clear();changing=false;Filter(null);}};
  query.TextChanged+=(s,e)=>{if(!changing)Filter(Current);};
  jump.SelectionChangeCommitted+=(s,e)=>Jump(jump.SelectedIndex);
  scroll.Scroll+=(s,e)=>{
   if(laying||anchors.Count==0||jump.DroppedDown)return;
   int y=-scroll.AutoScrollPosition.Y+Px(24);
   int pos=anchors.FindLastIndex(a=>a.Top<=y);
   if(pos>=0&&pos<jump.Items.Count)jump.SelectedIndex=pos;
  };
  query.KeyDown+=(s,e)=>{if((e.KeyCode==Keys.Down||e.KeyCode==Keys.Enter)&&menu.Items.Count>0){e.SuppressKeyPress=true;menu.Focus();}};
  Resize+=(s,e)=>Arrange();
  ClientSize=new Size(Math.Min(Px(1090),available.Width-Px(36)),Math.Min(Px(815),available.Height-Px(66)));
  MinimumSize=new Size(Math.Min(Width,Px(740)),Math.Min(Height,Px(420)));
  Arrange();
  OpenChapter(book.First(x=>x.Category==category&&x.Name==target),false);
  Shown+=(s,e)=>{Arrange();menu.Focus();};
 }
 const TextFormatFlags flags=TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl;
 static int Measure(string t,Font f,int w){
  return TextRenderer.MeasureText(t,f,new Size(Math.Max(10,w),20000),flags).Height;
 }
 void Arrange(){
  int width=ClientSize.Width,height=ClientSize.Height;
  int sw=Px(285),pad=Px(15),rw=width-sw;
  side.SetBounds(0,0,sw,height);
  topics.SetBounds(pad,Px(10),sw-2*pad,Px(22));area.SetBounds(pad,Px(35),sw-2*pad,Px(29));
  searchLabel.SetBounds(pad,Px(69),sw-2*pad,Px(20));
  query.SetBounds(pad,Px(92),sw-2*pad-Px(29),Px(26));erase.SetBounds(sw-pad-Px(26),Px(91),Px(26),Px(26));
  menu.SetBounds(Px(5),Px(131),sw-Px(10),Math.Max(1,height-Px(140)));
  bar.SetBounds(sw,0,rw,Px(56));back.SetBounds(Px(16),Px(11),Px(73),Px(32));
  bool full=rw>Px(580);place.Visible=full;place.SetBounds(Px(109),Px(11),Px(77),Px(32));
  int x=full?Px(192):Px(100);
  jump.SetBounds(x,Px(15),Math.Max(Px(88),rw-x-Px(117)),Px(30));
  close.SetBounds(rw-Px(102),Px(11),Px(84),Px(32));
  scroll.SetBounds(sw,Px(56),rw,Math.Max(10,height-Px(56)));LayoutPage();
 }
 internal void OpenChapter(GuideChapter item,bool remember=true){
  changing=true;area.SelectedItem=item.Category;query.Clear();changing=false;
  Filter(item,remember);
 }
 void GoBack(){if(history.Count>0)OpenChapter(history.Pop(),false);}
 void Filter(GuideChapter preferred,bool remember=true){
  string[] terms=DrawingPane.SearchContent(query.Text).Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
  var list=book.Where(c=>c.Category==area.Text&&terms.All(t=>c.Index.Contains(t))).ToArray();
  changing=true;menu.BeginUpdate();
  try{
   menu.Items.Clear();menu.Items.AddRange(list);
   menu.SelectedIndex=preferred!=null&&list.Contains(preferred)?Array.IndexOf(list,preferred):list.Length==0?-1:0;
   if(menu.SelectedIndex>0)menu.TopIndex=Math.Max(0,menu.SelectedIndex-5);
  }finally{menu.EndUpdate();changing=false;}
  searchLabel.Text=terms.Length==0?"HLEDAT V KATEGORII":"VÝSLEDKY   ·   "+list.Length;
  Read(menu.SelectedItem as GuideChapter,remember);
 }
 internal void Jump(int i){
  if(i<0||i>=anchors.Count)return;
  scroll.AutoScrollPosition=new Point(0,Math.Max(0,anchors[i].Top-Px(12)));
  jump.SelectedIndex=i;
  scroll.Focus();
 }
 protected override bool ProcessCmdKey(ref Message msg,Keys key){
  if(key==(Keys.Control|Keys.F)){query.Focus();query.SelectAll();return true;}
  if(key==(Keys.Alt|Keys.Left)){GoBack();return true;}
  if(key==Keys.PageDown||key==Keys.PageUp){
   scroll.AutoScrollPosition=new Point(0,Math.Max(0,-scroll.AutoScrollPosition.Y+(key==Keys.PageDown?1:-1)*(scroll.Height-Px(40))));
   return true;
  }
  return base.ProcessCmdKey(ref msg,key);
 }
 Label Line(string t,Font f,Color color,int gap){
  var l=new Label{Text=t,UseMnemonic=false,Font=f,ForeColor=color,Tag=gap};page.Controls.Add(l);return l;
 }
 void Link(string title,Action action){
  var l=new LinkLabel{Text=title,UseMnemonic=false,Font=normal,LinkColor=accent,ActiveLinkColor=navy,Tag=8,LinkBehavior=LinkBehavior.HoverUnderline};
  l.LinkClicked+=(s,e)=>action();page.Controls.Add(l);
 }
 void LayoutPage(){
  if(laying||page.Controls.Count==0)return;
  laying=true;page.SuspendLayout();
  try{
   int w=Math.Min(Px(865),scroll.Width-SystemInformation.VerticalScrollBarWidth-3),pad=Px(25),cw=Math.Max(50,w-pad*2),y=0;
   foreach(Control c in page.Controls){
    y+=Px((int)c.Tag);
    int h=c is Label?Measure(c.Text,c.Font,cw-c.Padding.Horizontal-4)+c.Padding.Vertical+Px(3):Math.Min(Px(185),(int)(cw*.255));
    c.SetBounds(pad,y,cw,h);y+=h;
   }
   page.Size=new Size(w,y+Px(35));page.Left=Math.Max(0,(scroll.ClientSize.Width-w)/2);
  }finally{page.ResumeLayout();laying=false;}
 }
 void Read(GuideChapter item,bool remember){
  if(remember&&Current!=null&&Current!=item)history.Push(Current);
  Current=item;back.Enabled=history.Count>0;
  scroll.AutoScrollPosition=Point.Empty;page.SuspendLayout();
  try{
   while(page.Controls.Count>0)page.Controls[0].Dispose();
   anchors.Clear();jump.Items.Clear();jump.Enabled=item!=null;
   if(item==null){Line("Žádný článek neodpovídá hledání.",heading,navy,26);Line("Zkrať dotaz nebo vyber jinou kategorii.",normal,muted,12);return;}
   var tag=Line(item.Category.ToUpperInvariant()+"    /    "+(item.Name==GuideChapter.Overview?"PŘEHLED":item.Name.StartsWith("Text · ")?"TEXTOVÝ PŘEDPIS":"TECHNICKÁ ENCYKLOPEDIE"),small,accent,10);
   anchors.Add(tag);jump.Items.Add("Začátek článku");
   Line(item.Title,main,navy,4);
   bool first=true;string linkTitle=null;
   foreach(string raw in item.Body.Split('\n')){
    string t=raw.Trim();if(t=="")continue;
    if(linkTitle!=null&&!t.StartsWith("https://")){Line(linkTitle,normal,navy,6);linkTitle=null;}
    if(t.StartsWith("# ")){
     var name=t.Substring(2).Trim();
     bool warning=Regex.IsMatch(name,"rizik|bezpečnost|pozor|chyby|omezení",RegexOptions.IgnoreCase);
     var c=Line(name,heading,warning?Color.FromArgb(153,64,14):navy,20);anchors.Add(c);jump.Items.Add(name);
     if(item.Name=="MIG"&&name=="Typy přenosu kovu")
       page.Controls.Add(new TransferDiagram{Tag=10,BackColor=pale,AccessibleName="Čtyři režimy přenosu kovu při MIG"});
    }else if(t=="@processes"){
     foreach(var p in GuideChapter.Processes){
      var chapter=book.First(c=>c.Category==item.Category&&c.Name==p.Key);
      Link(chapter.Title+"   ›",()=>OpenChapter(chapter));
     }
    }else if(t.StartsWith("> ")){
     var l=Line(t.Substring(2),normal,navy,9);l.BackColor=pale;l.Padding=new Padding(Px(12),Px(9),Px(12),Px(9));
    }else if(t.StartsWith("https://")){
     Uri url;
     if(!Uri.TryCreate(t,UriKind.Absolute,out url)||url.Scheme!="https")continue;
     string host=url.Host.Replace("www.","");
     string path=Uri.UnescapeDataString(url.Segments.Last().Trim('/')).Replace("-"," ").Replace(".html","").Replace(".pdf","");
     if(host=="iso.org"&&path=="ui")path=Uri.UnescapeDataString(url.Query).Split('=').Last().Replace("iso:std:iso:","ISO ");
     if(host=="iso.org"){
      if(path=="87889")path="ISO 965-1 · Tolerance metrických závitů";
      if(path=="6092")path="ISO 1502 · Závitové kalibry";
      if(path=="60321")path="ISO 9013 · Tepelné řezání";
      if(path=="72196")path="ISO 21920-1 · Značení textury povrchu";
      if(path=="72226")path="ISO 21920-2 · Parametry textury";
      if(path=="77952")path="ISO 8062-3 · Tolerance a přídavky odlitků";
     }
     string label=linkTitle??(host+"  /  "+path);
     linkTitle=null;
     Link(label+"  ↗",()=>{try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url.AbsoluteUri){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(this,ex.Message);}});
    }else{
     if(!first&&Regex.IsMatch(t,@"^(ISO |TWI,|HSE,|EN ISO )")&&t.Length<104&&!t.EndsWith(".")){linkTitle=t;continue;}
     if(t.Length>475&&!first){
      int split=t.IndexOf(". ",t.Length/3,StringComparison.Ordinal);
      if(split>=0&&split<t.Length-90){Line(t.Substring(0,split+1),normal,navy,6);t=t.Substring(split+2);}
     }
     Line(t,normal,first?muted:navy,first?9:6);
     if(first){
      var art=Figure(item);
      if(art!=null){art.Tag=15;art.BackColor=pale;art.AccessibleName=item.Title;page.Controls.Add(art);}
      first=false;
     }
    }
   }
   if(linkTitle!=null)Line(linkTitle,normal,navy,6);
   if(item.Category=="Svařence"&&GuideChapter.Processes.ContainsKey(item.Name))
    Link("Všechny metody svařování   ›",()=>OpenChapter(book.First(c=>c.Name=="Metoda svařování")));
   if(item.Name!=GuideChapter.Overview){
    var other=book.First(c=>c.Name==GuideChapter.Overview&&c.Category==item.Category);
    Link("Přehled kategorie · "+item.Category+"   ›",()=>OpenChapter(other));
   }
   jump.SelectedIndex=0;
  }finally{page.ResumeLayout();LayoutPage();scroll.AutoScrollPosition=Point.Empty;}
 }
 static Control Figure(GuideChapter item){
  if(item.Name==GuideChapter.Overview)return new GuideDrawing(item.Category);
  if(item.Category=="Svařence"&&new[]{"MIG","Text · MAG","Text · TIG","136","138"}.Contains(item.Name))return new TorchDiagram(item.Name);
  if(item.Category=="Obrábění"&&Regex.IsMatch(item.Name,"Závity|slepý závit|Slepé díry"))return new GuideDrawing(item.Category);
  if(item.Category=="Plech"&&Regex.IsMatch(item.Name,"řezu|9013|Plazma|Laser"))return new GuideDrawing(item.Category);
  if(item.Category=="Hrany a drsnost"&&Regex.IsMatch(item.Name,"Drsnost|Textura|Ra "))return new GuideDrawing(item.Category);
  if(item.Name=="Značka svaru"||item.Name=="Geometrická tolerance"||item.Name=="Značka základny"||
     item.Name=="Práškový lak"||item.Name=="Přídavek na obrábění odlitku"||item.Name=="Cementace a kalení"||item.Name=="Indukční kalení"||item.Name=="Nitridace")
   return new GuideDrawing(item.Category);
  return null;
 }
}

internal sealed class TorchDiagram:Control {
 readonly string method;
 internal TorchDiagram(string m){method=m;DoubleBuffered=true;ResizeRedraw=true;}
 protected override void OnPaint(PaintEventArgs e){
  base.OnPaint(e);
  var g=e.Graphics;var z=Math.Min(Width/740f,Height/180f);
  if(z<=0)return;
  g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
  g.TranslateTransform((Width-740*z)/2,(Height-180*z)/2);g.ScaleTransform(z,z);
  bool tig=method=="Text · TIG";
  using(var ink=new Pen(Color.FromArgb(32,59,80),2))
  using(var light=new Pen(Color.FromArgb(75,144,191),1.6f))
  using(var gas=new SolidBrush(Color.FromArgb(182,224,246)))
  using(var hot=new SolidBrush(Color.FromArgb(215,92,24)))
  using(var f=new Font("Segoe UI",15,FontStyle.Regular,GraphicsUnit.Pixel))
  using(var strong=new Font("Segoe UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
  using(var hatch=new HatchBrush(HatchStyle.ForwardDiagonal,Color.FromArgb(179,197,211),Color.FromArgb(226,234,242))){
   g.FillPolygon(gas,new[]{new Point(311,48),new Point(390,48),new Point(427,136),new Point(275,136)});
   g.FillRectangle(hatch,178,136,343,29);g.DrawRectangle(ink,178,136,343,29);
   g.FillEllipse(hot,311,126,78,20);
   g.FillPolygon(Brushes.Orange,new[]{new Point(348,105),new Point(352,105),new Point(367,131),new Point(333,131)});
   g.DrawLines(ink,new[]{new Point(309,82),new Point(293,22),new Point(407,22),new Point(391,82)});
   g.FillRectangle(Brushes.SlateGray,335,23,30,51);g.DrawRectangle(ink,335,23,30,51);
   g.FillRectangle(ink.Brush,347,5,6,101);
   if(tig)g.DrawLine(ink,450,93,371,126);
   g.DrawLines(light,new[]{new Point(345,13),new Point(250,13),new Point(225,35)});
   g.DrawLine(light,216,35,225,35);
   g.DrawString(tig?"Wolframová elektroda":method=="136"?"Drát s tavidlem":method=="138"?"Drát s kovovou náplní":"Podávaný plný drát",strong,ink.Brush,23,23);
   g.DrawLine(light,216,77,306,77);g.DrawString("Plynová hubice",f,ink.Brush,23,65);
   g.DrawLine(light,216,114,340,114);g.DrawString("Elektrický oblouk",f,ink.Brush,23,102);
   g.DrawLine(light,382,56,493,38);g.DrawString(method=="MIG"||tig?"Inertní ochranný plyn":"Aktivní ochranný plyn",strong,ink.Brush,501,26);
   if(tig){g.DrawLine(light,451,93,493,82);g.DrawString("Přídavný drát",f,ink.Brush,501,70);}
   else{g.DrawLine(light,364,71,493,82);g.DrawString("Kontaktní průvlak",f,ink.Brush,501,70);}
   g.DrawLine(light,384,133,493,116);g.DrawString("Svarová lázeň",f,ink.Brush,501,104);
   g.DrawString("Základní materiál",f,ink.Brush,533,141);
  }
 }
}


internal sealed class TransferDiagram:Control {
 internal TransferDiagram(){DoubleBuffered=true;ResizeRedraw=true;}
 protected override void OnPaint(PaintEventArgs e){
  base.OnPaint(e);
  var g=e.Graphics;var z=Math.Min(Width/740f,Height/180f);
  if(z<=0)return;
  g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
  g.TranslateTransform((Width-740*z)/2,(Height-180*z)/2);g.ScaleTransform(z,z);
  using(var ink=new SolidBrush(Color.FromArgb(32,59,80)))
  using(var melt=new SolidBrush(Color.FromArgb(208,79,15)))
  using(var line=new Pen(Color.FromArgb(17,107,165),2))
  using(var f=new Font("Segoe UI",13,GraphicsUnit.Pixel))
  using(var title=new Font("Segoe UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
  using(var center=new StringFormat{Alignment=StringAlignment.Center}){
   for(int i=0;i<4;i++){
    int x=92+185*i;
    g.DrawString(new[]{"Zkratový","Kapkový","Sprchový","Pulzní"}[i],title,ink,x,10,center);
    g.FillRectangle(ink,x-6,43,12,i==0?59:25);
    g.FillRectangle(Brushes.LightSteelBlue,x-54,117,108,11);
    g.FillEllipse(melt,x-33,107,66,14);
    if(i==0){g.FillEllipse(melt,x-8,96,16,19);}
    if(i==1){g.FillEllipse(melt,x-12,76,24,24);}
    if(i==2){for(int j=0;j<4;j++)g.FillEllipse(melt,x-3,69+j*10,6,6);}
    if(i==3){
     g.FillEllipse(melt,x-6,81,12,12);
     g.DrawLines(line,new[]{new Point(x+15,67),new Point(x+26,67),new Point(x+26,48),new Point(x+38,48),new Point(x+38,67),new Point(x+53,67)});
    }
    g.DrawString(new[]{"Dotyk drátu s lázní","Velké kapky","Proud jemných kapek","Řízení pulzy proudu"}[i],f,ink,x,141,center);
   }
  }
 }
}
}
