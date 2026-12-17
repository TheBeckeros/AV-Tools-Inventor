using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Inv=Inventor;

[assembly: ComVisible(false)]
[assembly: System.Reflection.AssemblyVersion("3.3.0.0")]
namespace AvInv;

[Guid("436CA856-4DCB-4B75-A919-26417546A388"), ComVisible(true)]
public sealed class Server : Inv.ApplicationAddInServer
{
    const string Id="{436CA856-4DCB-4B75-A919-26417546A388}";
    Inv.Application app;
    Inv.DockableWindow window;
    Toolbox pane;
    Inv.ButtonDefinition show;
    readonly List<Inv.RibbonPanel> panels=new();
    public object Automation => null;
    public void ExecuteCommand(int id) { Open(null); }
    internal static void Log(object value)
    {
        try {
            string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AV-Inventor");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir,"Inventor.log"), DateTime.Now.ToString("s")+" "+value+Environment.NewLine);
        } catch { }
    }
    public void Activate(Inv.ApplicationAddInSite site,bool firstTime)
    {
        try {
            app=site.Application;
            Log("Start "+app.SoftwareVersion.DisplayVersion);
            var ui=app.UserInterfaceManager;
            window=ui.DockableWindows.Add(Id,"AVInvToolsPane","AV Tools  ·  3.3");
            pane=new Toolbox(app,window);
            window.AddChild(pane.Handle.ToInt32());
            window.SetMinimumSize((int)(354*pane.DeviceDpi/96f),320);
            if(!window.IsCustomized) {
                window.DockingState=Inv.DockingStateEnum.kDockRight;
                window.Width=(int)(440*pane.DeviceDpi/96.0);
            }
            window.ShowVisibilityCheckBox=true;
            window.Visible=true;
            var defs=app.CommandManager.ControlDefinitions;
            show=Icons.Add(defs,Id,"AV Tools","AVInvShow","av","Modelování, výkresy a navigace");
            show.OnExecute+=Open;
            foreach(string env in new[]{"Part","Assembly","Drawing","ZeroDoc","Presentation"}) {
                AddButton(env,"id_AddInsTab",show);
            }
            Log("Ready "+panels.Count+" panels");
        } catch(Exception e) { Log(e); Deactivate(); throw; }
    }
    void AddButton(string env,string tab,Inv.ButtonDefinition button)
    {
        try {
            var list=app.UserInterfaceManager.Ribbons[env].RibbonTabs[tab].RibbonPanels;
            var name="AVInvPanel"+env+tab;
            Inv.RibbonPanel p;
            try { p=list[name]; } catch { p=null; }
            p??=list.Add("AV Tools",name,Id);
            panels.Add(p);
            foreach(Inv.CommandControl c in p.CommandControls) if(c.InternalName==button.InternalName)return;
            p.CommandControls.AddButton(button,false,true);
        } catch(Exception e){ Log(env+" "+tab+" "+e); }
    }
    void Open(Inv.NameValueMap args) { if(window!=null) window.Visible=true; }
    public void Deactivate()
    {
        void Clean(Action a){try{a();}catch(Exception e){Log(e);}}
        if(show!=null) Clean(()=>show.OnExecute-=Open);
        foreach(var p in panels) Clean(()=>p.Delete());
        panels.Clear();
        Clean(()=>show?.Delete());
        Clean(()=>pane?.Dispose());
        Clean(()=>window?.Delete());
        pane=null; window=null; show=null; app=null;
        Log("Stop");
    }
}

internal sealed partial class Toolbox : UserControl
{
    readonly Inv.Application app;
    readonly Inv.DockableWindow window;
    readonly ModelPane model;
    readonly DrawingPane drawing;
    readonly NavigationController pan;
    readonly Timer timer=new(){Interval=350};
    readonly Button[] buttons=new Button[3];
    readonly Control[] pages;
    readonly Label status=new(){AutoSize=true,ForeColor=Color.DimGray};
    readonly CheckBox wheel=new(){Text="Obrátit směr kolečka v Inventoru",AutoSize=true};
    Inv.ApplicationEvents events;
    void OnNew(Inv._Document doc,Inv.EventTimingEnum when,Inv.NameValueMap context,out Inv.HandlingCodeEnum handling)
    {
        handling=Inv.HandlingCodeEnum.kEventNotHandled;
        try {
            if(when!=Inv.EventTimingEnum.kAfter || doc is not Inv.DrawingDocument drawingDoc || !AvPreferences.AutoProfile || !IsHandleCreated)return;
            BeginInvoke(new Action(()=>{
                if(IsDisposed)return;
                try {
                    if(drawingDoc.FullFileName=="" && drawingDoc.Views.Count>0 && drawingDoc.IsModifiable){
                        Profile.Apply(app,drawingDoc);
                        drawing.RefreshDocument();
                    }
                } catch(Exception ex) {
                    Server.Log(ex);
                    app.StatusBarText="AV Tools – automatický profil se nepodařilo použít. "+ex.Message;
                }
            }));
        }catch(Exception e){Server.Log(e);}
    }
    Inv._Document last;
    int mode=-1,previous;
    bool visible,sync;
    public Toolbox(Inv.Application application, Inv.DockableWindow host)
    {
        app=application;
        window=host;
        Font=new Font("Segoe UI",9f);
        BackColor=Color.White;
        Size=new Size(440,880);
        AvPreferences.Initialize();
        if(AvPreferences.ImportedReverseWheel() is bool reverse){
            app.DisplayOptions.ReverseZoomDirection=reverse;
            AvPreferences.ConfirmReverseWheel();
        }
        model=new ModelPane(app);
        drawing=new DrawingPane(app);
        pan=new NavigationController(app,()=>drawing.IsPlacing);
        pages=new Control[]{model,drawing,Settings()};
        var header=new TableLayoutPanel{Dock=DockStyle.Top,Height=(int)(34*DeviceDpi/96f),ColumnCount=4,RowCount=1,BackColor=Color.FromArgb(235,238,240)};
        foreach(var percent in new[]{34,24,26,16})header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,percent));
        for(int i=0;i<4;i++) {
            int k=i;
            var b=new Button{Dock=DockStyle.Fill,FlatStyle=FlatStyle.Flat,Text=new[]{"Modelování","Výkres","Nastavení","STOP"}[i],
                Margin=new Padding(0,0,1,0),ForeColor=i==3?Color.Firebrick:Color.FromArgb(35,51,65),AutoEllipsis=true};
            b.FlatAppearance.BorderSize=0;
            if(i==3)b.Click+=(s,e)=>Stop();
            else { buttons[i]=b; b.Click+=(s,e)=>Switch(k==2&&mode==2?previous:k); }
            header.Controls.Add(b,i,0);
        }
        foreach(var p in pages){p.Visible=false;p.Dock=DockStyle.Fill;Controls.Add(p);}
        Controls.Add(header);
        Switch(0);
        events=app.ApplicationEvents;
        events.OnNewDocument+=OnNew;
        timer.Tick+=(s,e)=>RefreshDoc();
        RefreshDoc();
        timer.Start();
    }
    public void Stop()
    {
        try {model.Stop();}catch(Exception e){Server.Log(e);}
        try {drawing.Stop();}catch(Exception e){Server.Log(e);}
    }
    void Switch(int index)
    {
        if(mode==index)return;
        if(mode>=0)Stop();
        mode=index;
        if(mode!=2)previous=mode;
        for(int i=0;i<3;i++){
            pages[i].Visible=i==mode;
            buttons[i].BackColor=i==mode?Color.White:Color.FromArgb(235,238,240);
            buttons[i].ForeColor=i==mode?Color.FromArgb(0,107,166):Color.FromArgb(35,51,65);
        }
        if(index==2) {
            sync=true;
            try {wheel.Checked=app.DisplayOptions.ReverseZoomDirection;}finally{sync=false;}
        }
    }
    void RefreshDoc()
    {
        try {
            bool now=window.Visible;
            if(!now&&visible)Stop();
            visible=now;
            var doc=app.ActiveDocument;
            if(!ReferenceEquals(last,doc)){
                Stop();
                last=doc;
                model.OnActiveDocChanged();
                drawing.RefreshDocument();
                if(doc!=null)Switch(doc.DocumentType==Inv.DocumentTypeEnum.kDrawingDocumentObject?1:0);
            }
            if(mode==2 && status.Text!=pan.Description)status.Text=pan.Description;
        } catch(COMException) { }
    }
    Control Settings()
    {
        var box=new FlowLayoutPanel{FlowDirection=FlowDirection.TopDown,AutoScroll=true,WrapContents=false,Padding=new Padding(12)};
        var active=new CheckBox{Text="Posun pravým tlačítkem",AutoSize=true,Checked=pan.Settings.Enabled};
        var speed=new NumericUpDown{Minimum=25,Maximum=300,Increment=5,Value=pan.Settings.Sensitivity};
        var distance=new NumericUpDown{Minimum=1,Maximum=20,Value=pan.Settings.ClickTolerance};
        var reset=new Button{Text="Obnovit výchozí posun",AutoSize=true};
        void Title(string text)=>box.Controls.Add(new Label{Text=text,AutoSize=true,Padding=new Padding(0,12,0,4)});
        Title("NAVIGACE");
        box.Controls.Add(active);
        Title("Citlivost posunu (%)");
        box.Controls.Add(speed);
        Title("Tolerance kliknutí (px)");
        box.Controls.Add(distance);
        box.Controls.Add(reset);
        box.Controls.Add(status);
        Title("PŘIBLÍŽENÍ");
        box.Controls.Add(wheel);
        Title("Shift + pravé tlačítko zachová ovládání Inventoru.");
        void Save(object sender,EventArgs args){
            try {pan.Configure(new NavigationSettings(active.Checked,(int)speed.Value,(int)distance.Value));}
            catch(Exception e){MessageBox.Show(e.Message,"AV Tools");}
        }
        active.CheckedChanged+=Save;speed.ValueChanged+=Save;distance.ValueChanged+=Save;
        reset.Click+=(s,e)=>{active.Checked=true;speed.Value=100;distance.Value=2;};
        wheel.CheckedChanged+=(s,e)=>{if(!sync)app.DisplayOptions.ReverseZoomDirection=wheel.Checked;};
        AddPreferences(box);
        return box;
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing&&!IsDisposed){timer.Dispose();Stop();pan?.Dispose();if(events!=null)events.OnNewDocument-=OnNew;}
        base.Dispose(disposing);
    }
}
