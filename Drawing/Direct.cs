using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Button=System.Windows.Forms.Button;
using ComboBox=System.Windows.Forms.ComboBox;
namespace AvInv {
public partial class DrawingPane {
 const string LibraryName="Značka v textu";
 static readonly string[] tokens={"MOD-DIAM","HOLE-DEPTH","HOLE-SPOT","HOLE-SINK","MOD-SPHDIA","MOD-BOX","MOD-PM","MOD-CTPR","MOD-SLP1","MOD-EP","MOD-MMC","MOD-LMC","MOD-FREES","MOD-CF"};
 static readonly string[] sampleSymbols={"Ø","↧","⌴","⌵","SØ","□","±","▷","⊿","Ⓔ","Ⓜ","Ⓛ","Ⓕ","CF"};
 const string WeldName="Značka svaru", GtolName="Geometrická tolerance", DatumName="Značka základny", EdgeName="Hrany neurčitého tvaru", LocalName="Drsnost u hrany";
 static bool Direct(Recipe r){
  return r!=null && new[]{LibraryName,WeldName,GtolName,DatumName,EdgeName,NativeName,LocalName}.Contains(r.Name);
 }
 static readonly string[] weldKeys={"FILL","BUSQ","BUSV","BUSVBR","BUSU","BUSJ","BUSB","SPOT","SEAM","PLUG","BUSBR","BACK","BUTT","SPOTC","SEAMC"};
 static readonly string[] frameKeys={"STRAIGHT","FLAT","CIRC","CYL","LPROF","SPROF","PARA","PERP","ANGULAR","POSI","CONC","SYMMETRY","SRUN","TRUN"};

 static int Option(Recipe r,int index,string value){return Array.IndexOf(r.Fields[index].Split('|')[2].Split(';'),value);}
 static string SymbolCaption(Recipe r,string[] v){
  if(r.Name==NativeName)return FinishText(PackFinish(v));
  if(r.Name==LocalName)return FinishText(new[]{v[0],v[1],FinishCode("0",v[2])});
  if(r.Name==LibraryName)return sampleSymbols[Option(r,0,v[0])]+" "+v[1];
  if(r.Name==GtolName)return String.Join("  │  ",new[]{v[0],(v[2]=="⌀"?"⌀":"")+v[1]+(v[3]=="Bez"?"":" "+v[3]),v[4],v[5],v[6]}.Where(a=>a!=""));
  if(r.Name==WeldName)return String.Format(r.Pattern,v.Cast<object>().ToArray()).Trim()+(v[5]=="Ano"?" • po obvodu":"")+(v[6]=="Ano"?" • montážní":"")+(v[7]=="Ano"?" • střídavě":"");
  return String.Format(r.Pattern,v.Cast<object>().ToArray());
 }

}
}
