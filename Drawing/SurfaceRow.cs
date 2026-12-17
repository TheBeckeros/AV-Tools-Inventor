using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
namespace AvInv {

public partial class DrawingPane {
 const string ExtraPrefix="AVTOOLS_RoughnessExtra_";
 internal const string SingleFinish="Jen hlavní značka", LegacyFinish="Celá značka v závorce",
  ListFinish="Výjimky v závorce", EmptyFinish="Prázdná značka v závorce";
 static readonly string[] FinishModes={SingleFinish,LegacyFinish,ListFinish,EmptyFinish};

 static string[] ExceptionsFor(string[] v){
  if(v.Length<4||v[2]!=ListFinish)return new string[0];
  return v[3].Split(';').Select(x=>x.Trim().Replace('.',',')).Select(x=>Regex.IsMatch(x,@"^R[az]\s*")?
     x.Substring(0,2)+" "+x.Substring(2).Trim():v[0]+" "+x).ToArray();
 }
 static string FinishId(string s){
  var m=Regex.Match(s,@"^(Ra|Rz) ([0-9]{1,4}(?:[.,][0-9]{1,5})?)$");
  if(!m.Success)return null;
  decimal number=decimal.Parse(m.Groups[2].Value.Replace(',','.'),CultureInfo.InvariantCulture);
  return number<=0?null:m.Groups[1].Value+number.ToString("0.#####",CultureInfo.InvariantCulture);
 }
 internal static string ValidateFinish(string[] v){
  string id=FinishId(v[0]+" "+v[1]);
  if(id==null)return "Zadej kladnou hodnotu v µm.";
  if(v.Length>4&&(v[4].Length!=1+ExceptionsFor(v).Length||!Regex.IsMatch(v[4],"^[012]+$")))return "Zkontroluj volbu úběru.";
  if(v[2]!=ListFinish)return null;
  if(v.Length<4||v[3].Trim()=="")return "Vyber alespoň jednu výjimku.";
  var items=ExceptionsFor(v);
  if(items.Length>5)return "Do jedné řady se vejde nejvýše pět výjimek.";
  var unique=new HashSet<string>{id};
  foreach(string item in items){
   var key=FinishId(item);
   if(key==null)return "Výjimky odděl středníkem, např. 0,8; 1,6; Rz 10.";
   if(!unique.Add(key))return "Každou hodnotu uveď jednou včetně hlavní značky.";
  }
  return null;
 }
 // The old single digit means unrestricted processing, including in AVSET2.
 static string FinishCode(string mode,string methods){
  return methods.All(c=>c=='0')?mode:mode+"T"+methods;
 }
 static string RowMethods(string[] row){
  int count=row.Length-2;
  Require(Regex.IsMatch(row[2],@"^[0-3](T[012]{1,6})?$")&&(row[2].Length==1||row[2].Length==count+2),"Neplatná volba úběru.");
  return row[2].Length==1?new string('0',count):row[2].Substring(2);
 }
 static string[] PackFinish(string[] v){
  var code=Array.IndexOf(FinishModes,v[2]);
  Require(code>=0&&ValidateFinish(v)==null,"Zkontroluj hodnoty drsností.");
  var types=v.Length>4?v[4]:new string('1',1+ExceptionsFor(v).Length);
  Require(types.Length==1+ExceptionsFor(v).Length&&Regex.IsMatch(types,"^[012]+$"),"Vyber úběr pro každou drsnost.");
  return new[]{v[0],v[1].Replace('.',','),FinishCode(code.ToString(),types)}.Concat(ExceptionsFor(v)).ToArray();
 }
 static string[] UnpackFinish(string[] row){
  Require(row.Length>=3&&row[2].Length>0&&(row[2][0]=='2'?row.Length>3:row.Length==3),"Neplatná řada drsností.");
  var methods=RowMethods(row);
  var v=new[]{row[0],row[1],FinishModes[row[2][0]-'0'],String.Join("; ",row.Skip(3)),methods};
  Require(ValidateFinish(v)==null&&SurfaceKey(PackFinish(v))==SurfaceKey(row),"Neplatná drsnost.");
  return v;
 }
 static string FinishText(string[] row){
  return FinishValues(row)+"  ·  úběr "+String.Join(" / ",RowMethods(row).Select(c=>new[]{"volný","povinný","zakázaný"}[c-'0']));
 }
 static string FinishValues(string[] row){
  var main=row[0]+" "+row[1];
  if(row[2][0]=='1')return "( "+main+" ) µm";
  if(row[2][0]=='3')return main+" µm  ( základní značka )";
  return main+(row[2][0]=='2'?"  ( "+String.Join(" · ",row.Skip(3))+" )":"")+" µm";
 }

}
}
