using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace AvInv {

internal sealed class GuideChapter {
 internal readonly string Category, Name, Title, Body, Index;
 internal const string Overview="Přehled kategorie";
 internal GuideChapter(string category,string name,string title,string body){
  Category=category;Name=name;Title=title;Body=body;
  Index=DrawingPane.SearchContent(title+" "+name+" "+body);
 }
 public override string ToString(){return Name==Overview?Name:Title;}
 internal static readonly Dictionary<string,string> Processes=new Dictionary<string,string>{
  {"111","111 · Ruční obloukové svařování"},{"121","121 · Pod tavidlem s plným drátem"},
  {"MIG","131 · MIG s plným drátem"},{"Text · MAG","135 · MAG s plným drátem"},
  {"136","136 · MAG s tavidlovou náplní"},{"138","138 · MAG s kovovou náplní"},
  {"Text · TIG","141 · TIG s přídavným materiálem"},{"21","21 · Odporové bodové svařování"},
  {"311","311 · Kyslíko-acetylenové svařování"}
 };
 internal static string Target(Recipe recipe,string process){
  if(recipe.Name=="Metoda svařování"&&!String.IsNullOrWhiteSpace(process)){
   string code=process.Trim().Split(' ')[0];
   foreach(var p in Processes)if(p.Value.StartsWith(code+" · "))return p.Key;
  }
  return recipe.Name;
 }
 static string Id(string cat,string name){return cat+"|"+name;}
 internal static List<GuideChapter> Build(IEnumerable<Recipe> source,IEnumerable<string[]> catalog){
  var articles=new Dictionary<string,string>();
  Action<string,string,string> add=(c,n,t)=>articles.Add(Id(c,n),t.Trim());
  WeldGuide.Load(add);ShopGuide.Load(add);ProcessGuide.Load(add);
  var entries=new List<GuideChapter>();
  var forms=source.ToList();var rows=catalog.ToList();
  foreach(string cat in HelpWindow.Guides.Keys){
   var guide=HelpWindow.Guides[cat];
   var overview=new StringBuilder(guide[1]);
   for(int i=2;i<10;i+=2)overview.Append("\n# "+guide[i]+"\n"+guide[i+1]);
   overview.Append("\n# Příklad\n"+guide[10]);
   entries.Add(new GuideChapter(cat,Overview,guide[0],overview.ToString()));
   foreach(var r in forms.Where(x=>x.Category==cat)){
    string intro;
    if(!articles.TryGetValue(Id(cat,r.Name),out intro))intro=FormArticle(r);
    var b=new StringBuilder(intro);
    if(r.Name=="Metoda svařování")b.Append("\n# Metody v generátoru\n@processes");
    foreach(var field in r.Fields){
     var k=field.Split('|')[0];
     b.Append("\n# "+k+"\n"+FieldHelp.Detail(k,r.Name));
     string example=FieldHelp.Example(k,r.Name);
     if(!String.IsNullOrEmpty(example))b.Append("\n> "+example);
    }
    b.Append("\n# V Generátoru\n"+r.Hint);
    string links=FieldHelp.Source(r.Name,"");
    if(!String.IsNullOrWhiteSpace(links))b.Append("\n# Normové podklady\n"+links);
    entries.Add(new GuideChapter(cat,r.Name,r.Name,b.ToString()));
   }
   if(cat=="Svařence")foreach(var p in Processes){
    var extra=rows.FirstOrDefault(q=>q[0]==cat&&"Text · "+q[1]==p.Key);
    string note=extra==null?"":"\n# Text v Generátoru\n> "+extra[2]+"\n"+extra[3];
    entries.Add(new GuideChapter(cat,p.Key,p.Value,articles[Id(cat,p.Key)]+note));
   }
   foreach(var row in rows.Where(row=>row[0]==cat)){
    string name="Text · "+row[1];
    if(cat=="Svařence"&&Processes.ContainsKey(name))continue;
    var body=articles[Id(cat,name)]+"\n# Text v Generátoru\n> "+row[2]+"\n"+row[3];
    entries.Add(new GuideChapter(cat,name,row[1],body));
   }
  }
  return entries;
 }
 static string FormArticle(Recipe r){
  switch(r.Name){
   case "Kalení a popouštění":return @"Tvrdost vyjadřuje výsledek tepelného zpracování v kontrolovaném místě. Dva průřezy téhož dílu se mohou při ochlazování chovat odlišně.
# Rozhodnutí před předepsáním
Porovnej požadovanou odolnost proti opotřebení s houževnatostí potřebnou při rázu. Ověř prokalitelnost konkrétní oceli pro největší průřez. Měřicí ploška má být přístupná i po dokončení.
# Riziko při přejímce
Výsledek z povrchu tenkého konce hřídele nemusí reprezentovat jádro silného osazení. Je-li rozhodující jádro, dohodni způsob prokázání před výrobou.";
   case "Cementace a kalení":return @"Tvrdý povrch nese kontaktní zatížení. Jádro přenáší zatížení celého průřezu. Obě oblasti proto potřebují vlastní kritéria.
# Kde vrstva skutečně zůstane
Na řezu ukaž pracovní plochy, chráněná místa a stav po konečném broušení. Výsledek na svědečném vzorku musí být přenositelný na díl.
# Riziko záměny
Hloubka chemického obohacení a účinná hloubka podle tvrdosti se mohou lišit. Pro přejímku stanov způsob vyhodnocení profilu a jeho mez.";
   case "Nitridace":return @"Na povrchu může vznikat sloučeninová vrstva, pod ní difuzní oblast. Požadavky na obě části se odvíjejí od kontaktu a mazání.
# Co rozhoduje v provozu
U kluzné plochy posuzuj i drsnost a požadavky na sloučeninovou vrstvu. Při dokončování se může nejtenčí část vrstvy odstranit.
# Kontrolní plán
U přesného čepu porovnej rozměr a házení před zpracováním a po něm. Tvrdost a NHD vyhodnoť na dohodnutém místě.";
   case "Indukční kalení":return @"Poloha induktoru a geometrie součásti ovlivňují tvar zakalené oblasti. Výkres proto musí vymezit aktivní pásmo i přechody.
# Praktický detail
U čepu zakótuj začátek a konec pásma od funkčního čela. Vyznač místa, kde se měří hloubka a tvrdost.
# Riziková místa
Přechod přes vrub, otvor nebo rádius vyžaduje samostatné posouzení. Jediný kontrolní bod na válci neprokazuje průběh vrstvy u osazení.";
   case "Výpalek z plechu":return @"Rozvin, objednaný plech a hotový díl musí mít jednoznačný vztah. Výrobce potřebuje rozlišit konečné hrany a plochy s přídavkem.
# Kontrola dat před předáním
Porovnej jeden známý rozměr mezi výkresem a DXF. Ověř jednotky, počet uzavřených obrysů, duplicity, ohybové čáry i orientaci povrchové úpravy.
# Častá chyba
Dvojí kompenzace řezné spáry změní rozměr otvorů i vnějšího obrysu. Dohodni, zda dodáváš nominální obrys a kdo provádí korekci dráhy.";
   case "Jakost tepelného řezu":return @"Při montáži může rozhodovat sklon řezu, při dalším opracování hloubka stop. Tyto požadavky zadávej nezávisle.
# Příklad rozhodnutí
Dva výpalky mohou mít stejnou šířku, ale rozdílnou spáru po sesazení. Nejdřív prověř kolmost řezných ploch a deformaci plechu. Zpřísnění samotné struktury Rz5 sklon nevyřeší.
# Meze použití
Ověř metodu a tloušťku v dohodnutém vydání ISO 9013. Zvlášť označ přesné otvory, začátek řezu a oblasti, které se budou obrábět.";
   case "Kód jakosti ISO 9013":return @"Tři číslice popisují různé vlastnosti řezu. Při objednání uveď i normu, stav dílu a rozsah dotčených hran.
# Jak číst kód
První pozice označuje rozsah u, druhá rozsah Rz5 a třetí rozměrovou třídu. Číslice jsou odkazy na klasifikaci. Konkrétní číselné meze vyhledej v příslušných tabulkách.
# Kontrola před uvolněním
Je-li předepsána jen jakost plochy, nepřiřazuj automaticky rozměrovou třídu. Při změně tloušťky znovu posuď mezní hodnoty i dosažitelnost procesu.";
   case "Drsnost na listu":return @"Společná značka zjednoduší výkres, pokud je jednoznačné, na které plochy se vztahuje. Odlišné požadavky musí být dohledatelné v pohledech.
# Příklad rozdělení ploch
U litého tělesa odliš volné plochy, obráběnou přírubu a těsnicí sedlo. Každé výjimce přiřaď parametr, mez a povolený způsob výroby.
# Riziko zbytečného obrábění
Obecně vyžadovaný úběr může zasáhnout i plochy, které měly zůstat lité. V náhledu ověř symbol u hlavního požadavku i u výjimek.";
   case "Hrany neurčitého tvaru":return @"U neurčité hrany omezuješ odchylku od teoretického průsečíku. Výrobci ponecháváš volnost ve skutečném tvaru přechodu.
# Kdy použít přesnou kótu
Náběh pro těsnicí kroužek nebo sražení pro zapuštěnou hlavu vyžadují definovanou geometrii. Pokud rozhoduje úhel, délka nebo rádius, zakótuj je.
# Na co si dát pozor
Zvětši místní řez a vyznač si, kde by proti ideálnímu obrysu přibyl nebo chyběl materiál. U vnitřní hrany se obrázek oproti vnější hraně změní.";
   case "Drsnost u hrany":return @"Čára v pohledu zastupuje konkrétní plochu. Odkaz umísti tak, aby se požadavek nedal zaměnit se sousedním osazením.
# Funkční plocha
U čepu rozliš ložiskové sedlo a sousední volný průměr. Jedna značka mezi dvěma obrysovými čarami může být při výrobě vyložena dvěma způsoby.
# Kontrola
Prověř směr stop vůči pohybu, délku dostupnou pro měření i přístup snímače. Po přestavbě pohledu zkontroluj vazbu značky.";
   case "Přechodová hrana":return @"Přechod mezi plochami může řídit kontakt, průtok nebo životnost součásti. Volba předpisu závisí na tom, která část obrysu je funkční.
# Co zakreslit
V místním detailu ukaž navazující plochy, nominální přechod a dovolenou změnu jeho tvaru. Rozliš, zda je podstatný celý profil nebo jen rozsah změny.
# Přejímka
Dohodni, v jakém řezu a vůči kterým plochám se profil posuzuje. Samostatná poznámka bez vazby na detail ponechá místo měření neurčité.";
   case "Textura povrchu Ra nebo Rz":return @"Stejná průměrná drsnost může vzniknout na površích s velmi odlišnými špičkami, rýhami i směrem stop.
# Výběr parametru
Začni mechanismem poruchy. U těsnicí plochy může vadit jediná průběžná rýha i při vyhovujícím Ra. U kluzného vedení zvaž vedle profilu také mazání.
# Porovnatelnost výsledků
Nespoléhej na pevný převod Ra a Rz. Sjednoť podmínky filtrace, směr měření a vyhodnocovanou délku podle platné specifikace.";
   case "Geometrická tolerance":return @"Rámeček musí odpovídat funkci prvku při montáži. Nejdřív si představ, jak bude díl ustaven a co má měřidlo vyhodnotit.
# Příklad rozhodnutí
Na víku může být těsnicí plocha rovinná, ale šikmá vůči montážní ploše. Pokud záleží i na sklonu vůči montážní ploše, posuď rovnoběžnost se základnou.
# Riziko neurčitého zadání
Odkaz ke kótě průměru a odkaz na obrys mohou vymezovat jiný tolerovaný prvek. Při kontrole ověř, zda má být vyhodnocena plocha, osa nebo střední rovina.";
   case "Značka základny":return @"Základnový prvek je skutečná část součásti. Při měření se z něj podle pravidel specifikace odvodí ideální základna.
# Praktická volba
U příruby urči, co ji v sestavě skutečně ustaví. Čelní plocha může řídit dosednutí, středicí průměr polohu a otvor natočení. Prověř potřebné stupně volnosti.
# Riziko při měření
Pořadí základen může změnit výsledek. Zkontroluj, zda se kontrolní přípravek opírá ve stejných funkčních místech jako sestava.";
   case "Rozměrové tolerance ISO 2768:2026":return @"Obecnou třídou pokryj jen rozměry spadající do jejího rozsahu. U funkčních spojů odvoď dovolené odchylky z potřebné vůle.
# Rozměrový řetězec
Dvě nezávislé délky 20 ± 0,2 mm a 30 ± 0,3 mm mohou mít v krajním případě součet 49,5 až 50,5 mm. Třída přijatelná pro každý díl zvlášť proto nemusí vyhovět sestavě.
# Kontrola rozsahu
Odděl velikost prvku od jeho polohy. Ani dvě správně vyrobené díry nezaručí montáž, pokud se jejich osy nevejdou do požadovaného pole.";
   case "Historické tolerance ISO 2768-1:1989":return @"Při převzetí starší dokumentace nejdřív zjisti, které vydání normy bylo součástí dohody s odběratelem.
# Revize výkresu
Vypiš dotčené délky, úhly a hrany. U reprezentativních a funkčních rozměrů porovnej starou a zamýšlenou mez a změnu promítni do kontrolního plánu.
# Riziko při migraci
Samotné přepsání roku v razítku může změnit rozsah požadavků. Zkontroluj i odkazy na geometrické tolerance ve starších kombinovaných zápisech.";
   case "Obecný profil ISO 22081":return @"Obecná specifikace profilu umožňuje společně omezit skupinu ploch. Potřebuješ jednoznačně určenou jmenovitou geometrii a rozsah platnosti.
# Praktické vymezení
Na skříni odděl vnější tvar od ložiskových sedel a montážního čela. Ujasni, jak kontrola ustaví součást a vůči kterému modelu a revizi profil porovná.
# Riziko při přejímce
Volné nejlepší proložení skenu může skrýt posunutí ploch vůči funkčním základnám. Sjednoť vyrovnání dat s požadavkem rámečku.";
   case "Práškový lak":return @"Funkční předpis určuje vzhled i použitelnost dílu po vytvrzení. Odstín sám neurčí strukturu, lesk ani odolnost.
# Kontrola vůle
Při vrstvě 60 µm na každé ze dvou protilehlých stěn drážky se prostor zúží o 0,12 mm. Pro mezní stav počítej s největší přípustnou vrstvou a nejmenší šířkou drážky.
# Riziková místa
Prověř vnitřní rohy, hrany, závity i závěsné body. Hranici maskování zakótuj od plochy, která bude při přípravě přístupná.";
   case "Ochranný nátěrový systém":return @"Životnost závisí na podkladu, přípravě, prostředí i skladbě vrstev. Stejná celková tloušťka může u dvou systémů poskytovat odlišnou ochranu.
# Praktické rozhodnutí
U venkovního rámu prověř místa zadržující vodu, případné působení solí a přístup pro opravy. Vymez přípravu svarů a hran před prvním nátěrem.
# Přejímka
Dohodni kontrolu jednotlivých vrstev a výsledné suché tloušťky. Trvanlivost pro plánování údržby nezaměňuj se smluvní zárukou.";
   case "Značka v textu":return @"Značka v textové poznámce může vypadat jako kóta. Rozhodující je, jestli je její hodnota navázaná na geometrii modelu.
# Příklad změny
Při změně průměru díry z 8 na 10 mm může ručně napsaný popis stále uvádět 8 mm. Pro odvozenou hodnotu použij nativní popis díry a po přestavbě výsledek zkontroluj.
# Kontrola výstupu
Ověř připojení odkazové čáry, vykreslení symbolu po exportu do PDF a čitelnost po tisku. Pozor na záměnu poloměru a průměru.";
   case "Metrický slepý závit":return @"U slepého závitu musí být dost místa pro funkční záběr, neúplné závity i dno otvoru. Řeš nejdelší šroub při nejmenší sevřené tloušťce.
# Příklad kontroly délky
Šroub délky 25 mm prochází paketem dílů celkem 12 mm. Jmenovitě zasahuje 13 mm do otvoru. Je-li plný profil dlouhý jen 12 mm, nelze z těchto údajů potvrdit volné dotažení.
# Co ještě ověřit
Zahrň tolerance délky a tlouštěk, náběh šroubu, sražení ústí i výběh závitníku. Únosnost závitu závisí také na materiálu. Samotné zvětšení hloubky vrtání nemusí prodloužit využitelný profil.
# Riziko provrtání
U šikmé zadní stěny posuď nejtenčí průřez včetně kužele vrtáku. Rozliš, zda kóta míří na konec válcové části, nebo na špičku.";
   case "Obecné tolerance odlitku":return @"U surového odlitku řeš přesnost rozměrů, geometrické odchylky a přídavky odděleně. Zvolený stupeň musí odpovídat konkrétní slévárně a technologii.
# Kde tolerance nestačí
Přesazení v dělicí rovině nebo posun jádra může lokálně ztenčit stěnu. Na takovém místě ověř minimální tloušťku i po obrábění.
# Kontrola dodávky
Uveď, co se měří po odlití, očištění a tepelném zpracování. U funkčních míst použij lokální požadavky a definuj ustavení.";
   case "Přídavek na obrábění odlitku":return @"Přídavek poskytuje materiál pro obrobení funkční plochy. Při tolerančním posouzení musí zbýt materiál i na nejnepříznivějším místě.
# Otvor a vnější plocha
Pro otvor o konečném průměru 60 mm s radiálním přídavkem 3 mm vychází geometricky 54 mm před obráběním. U vnějšího průměru by při stejném přídavku vyšlo 66 mm. Jde o výpočet bez odchylek.
# Riziko při ustavení
Posunutá dutina může mít správný průměr a přesto na jedné straně chybí materiál. Zahrň odchylky polohy jádra a návaznost prvního upnutí.";
   default:throw new InvalidOperationException("Chybí článek pro "+r.Name);
  }
 }
}

}
