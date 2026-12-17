using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using Inv=Inventor;
namespace AvInv;

internal sealed partial class Toolbox
{
    void AddPreferences(FlowLayoutPanel box)
    {
        void Title(string text)=>box.Controls.Add(new Label{Text=text,AutoSize=true,Padding=new Padding(0,12,0,3)});
        void Button(string text,Action action){
            var control=new Button{Text=text,AutoSize=true,Padding=new Padding(5,2,5,2)};
            control.Click+=(s,e)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message,"AV Tools");}};
            box.Controls.Add(control);
        }
        Title("PŘENOS NASTAVENÍ");
        if(!string.IsNullOrEmpty(AvPreferences.ImportError))Title(AvPreferences.ImportError);
        Button("Exportovat předvolby…",()=>{
            using var f=new SaveFileDialog{Filter="Předvolby AV|*.avsettings",FileName="AV-Inventor.avsettings"};
            if(f.ShowDialog(this)==DialogResult.OK)AvPreferences.Export(f.FileName,app.DisplayOptions.ReverseZoomDirection);
        });
        Button("Importovat předvolby…",()=>{
            using var f=new OpenFileDialog{Filter="Předvolby AV|*.avsettings"};
            if(f.ShowDialog(this)!=DialogResult.OK)return;
            if(MessageBox.Show(this,"Po restartu se přepíšou stejnojmenné předvolby včetně případného směru kolečka v Inventoru. Pokračovat?",
                "AV Tools",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            AvPreferences.ScheduleImport(f.FileName);
            MessageBox.Show(this,"Import proběhne při příštím spuštění Inventoru.","AV Tools");
        });
        Title("VÝCHOZÍ ÚDAJE VÝKRESU");
        var auto=new CheckBox{AutoSize=true,Text="Profil AV ČSN ISO pro nové výkresy",Checked=AvPreferences.AutoProfile};
        auto.CheckedChanged+=(s,e)=>AvPreferences.AutoProfile=auto.Checked;
        box.Controls.Add(auto);
        var caps=new CheckBox{AutoSize=true,Text="Velká písmena (zachovat jednotky)",Checked=AvPreferences.DefaultCaps};
        var jump=new CheckBox{AutoSize=true,Text="Po přidání přejít do výběru",Checked=AvPreferences.JumpToSelection};
        box.Controls.Add(caps);box.Controls.Add(jump);
        var inputs=new Dictionary<string,TextBox>();
        foreach(var key in AvTitle.Fields){
            Title(key);
            var input=new TextBox{Width=(int)(285*DeviceDpi/96f),Text=AvPreferences.TitleDefault(key)};
            inputs.Add(key,input);box.Controls.Add(input);
        }
        Button("Uložit výchozí údaje",()=>{
            var values=new Dictionary<string,string>();
            foreach(var pair in inputs)values.Add(pair.Key,pair.Value.Text);
            AvPreferences.SaveDefaults(caps.Checked,jump.Checked,values);
            MessageBox.Show(this,"Předvolby uloženy.","AV Tools");
        });
    }
}
