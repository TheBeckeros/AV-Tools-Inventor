using System;
namespace AvInv {

internal static class ShopGuide
{
 internal static void Load(Action<string,string,string> add)
 {
  add("Hrany a drsnost","Text · Odjehlení",@"Otřep vzniká při výstupu nástroje z materiálu, vrtání, stříhání a při dělení plechu. Může vadit montáži, poškodit ruku obsluhy nebo se uvolnit do mechanismu.
# Co přesně předepsat
Vymez všechny hrany nebo konkrétní plochy. U kritických hran stanov největší přípustnou odchylku od teoretické hrany a případně požadovaný tvar. Prostý pokyn k odjehlení neurčuje velikost úběru.
# Příklad
U vrtané montážní desky odjehlit vstup i výstup otvorů. U dosedací plochy a přesného vedení kolíku omezit úběr samostatnou kótou.
# Kontrola a rizika
Kontroluj z obou stran plechu a také v průnicích otvorů. Při ručním broušení lze zvětšit otvor, poškodit dosedací plochu nebo odstranit ochranný povlak. Vnitřní kanál musí být po odjehlení i čistý.
# Další čtení
https://www.iso.org/standard/61328.html");
  add("Hrany a drsnost","Text · Neurčená hrana",@"ISO 13715:2017 umožňuje předepisovat přípustnou odchylku hrany od jejího ideálního průsečíku, když není funkčně důležitý přesný geometrický tvar.
# Jak navrhnout požadavek
Znaménko popisuje přebytek nebo úbytek materiálu ve vztahu k teoretické hraně. U vnějších a vnitřních hran je nutné správně vybrat příslušnou značku a meze. Význam ověř v dohodnutém vydání normy.
# Příklad
U běžné vnější hrany držáku lze po posouzení funkce zvolit přípustný úběr 0 až 0,3 mm. U hrany kroužku těsnění samostatně zakótuj potřebný tvar podle těsnění.
# Kontrola a rizika
Mez −0,3 mm sama neříká, zda vznikne rádius nebo sražení. Pokud je předepsaný rádius nebo úhel skutečně funkční, použij geometrickou kótu. U vnitřních rohů zvaž dostupnost nástroje.
# Další čtení
https://www.iso.org/standard/61328.html");
  add("Hrany a drsnost","Text · Zaoblení",@"Zaoblení vytváří přechod s nenulovým poloměrem. Používá se kvůli bezpečnosti manipulace, ochraně povlaku, snížení poškození součástí a někdy ke změně rozložení napětí.
# Návrh
Obecná poznámka R0,5 max. omezuje největší rádius a musí mít jasný rozsah. Pokud je minimální zaoblení nutné kvůli únavě či krytí povlakem, stanov zároveň nejmenší rádius a potřebnou návaznost.
# Příklad
Na obslužném krytu je možné po ověření výroby zaoblit přístupné hrany. U osazení hřídele pro ložisko je rozhodující také vůle vůči sražené hraně vnitřního kroužku.
# Rizika
Příliš velké zaoblení může zkrátit funkční délku vedení nebo způsobit, že dosedací plochy nedolehnou. Kontroluj profil rádiusovou měrkou nebo vhodným profilovým měřením podle tolerance.
# Další čtení
https://www.iso.org/standard/64007.html");
  add("Hrany a drsnost","Text · Sražení",@"Sražení je definovaný šikmý přechod mezi plochami. Pomáhá při náběhu protikusu, montáži šroubu, odjehlení a ochraně pracovní hrany.
# Kótování
Rozměr typu 0,5 × 45° určuje úběr a úhel. Na jiný úhel, nepravidelný profil či omezenou oblast použij vhodné kóty a jasnou vazbu na konkrétní hranu.
# Příklad
Vstupní hranu otvoru pro běžný montážní šroub lze srazit 0,5 × 45°, pokud tím nepřijdeš o potřebnou délku závitu nebo dosednutí hlavy.
# Kontrola a rizika
U těsnění, tenké stěny, sedla ložiska a přesného vedení může stejná hodnota způsobit kolizi nebo snížit nosnost. Ověř vnější i vnitřní sražení a výjimky všeobecné poznámky.
# Další čtení
https://www.iso.org/standard/61328.html
https://www.iso.org/standard/64007.html");
  add("Hrany a drsnost","Text · Ra 3,2",@"Ra popisuje průměrnou absolutní velikost odchylek profilu vyhodnocené drsnosti. Hodnota 3,2 µm je často používaným požadavkem na běžné obráběné povrchy, jeho vhodnost se však musí odvodit z funkce dílu.
# Jak předpis použít
Vymez, že obecný požadavek platí pro obrobené plochy bez vlastní značky. Na přesná vedení, těsnicí plochy, oblasti povlaku a technologické plochy uveď vlastní specifikaci. Použij značku textury povrchu podle ISO 21920-1.
# Příklad
Na přírubě se stanoví obecné Ra 3,2 µm pro obrobené plochy. Dosedací plocha těsnění dostane vlastní parametr a mez podle výrobce těsnění.
# Rizika
Ra nevystihuje jednotlivé hluboké rýhy ani rozložení vrcholů. Shodné Ra může mít rozdílnou funkční texturu. Kontroluj měřicí směr, filtraci a místní výjimky.
# Další čtení
https://www.iso.org/standard/72196.html
https://www.iso.org/standard/72226.html");
  add("Hrany a drsnost","Text · Drsnost Ra",@"Ra je parametr vyhodnoceného profilu drsnosti založený na střední absolutní odchylce od referenční střední čáry. Běžně se udává v mikrometrech.
# Volba hodnoty
Z požadované funkce odvoď vhodnou drsnost. Povrch vedení, třecí plochy, sedla ložiska a příprava k lepení mají odlišné požadavky. Při výběru zohledni dostupnou technologii a cenu.
# Příklad
Jako příklad specifikace obrobené referenční plochy lze po dohodě uvést Ra 1,6 µm. Konstruktér ověří, že rovinnost a orientace stop vyhovují samostatně.
# Kontrola a rizika
Měř profilometrem na reprezentativních místech a ve stanoveném směru vůči stopám. Nastavení filtrace i vyhodnocení musí odpovídat smluvené normě. Vizuální porovnání se vzorkovnicí je jen orientační.
# Další čtení
https://www.iso.org/standard/72196.html
https://www.iso.org/standard/72226.html");
  add("Hrany a drsnost","Text · Drsnost Rz",@"Rz vyjadřuje výškovou charakteristiku profilu drsnosti, kterou ovlivňují vrcholy a prohlubně. Je užitečný tam, kde extrémnější nerovnosti ovlivňují funkci povrchu.
# Jak zvolit parametr
Rz a Ra hodnotí jinou vlastnost profilu. Stanov přesný parametr a vydání normy. Staré výkresy mohou používat dřívější definici a podmínky výpočtu.
# Příklad
Pro povrch těsnicího průměru zadej hodnotu a případné další parametry podle dokumentace těsnění. Samotné převzetí dřívějšího Ra vynásobeného pevným koeficientem může dát nesprávný limit Rz.
# Kontrola a rizika
Místní vadu ani celý tvar plochy nemusí jediný parametr postihnout. Použij vhodné vzorkování, délku vyhodnocení a filtraci podle platné specifikace. Odliš Rz úpravy povrchu od Rz5 používaného při klasifikaci tepelného řezu.
# Další čtení
https://www.iso.org/standard/72226.html
https://www.iso.org/standard/60321.html");
  add("Hrany a drsnost","Text · Směr stop",@"Směr stop je převládající orientace mikrogeometrie vzniklé při výrobě. Může ovlivnit transport kapaliny, těsnost, otěr i vzhled povrchu.
# Kde dává smysl
Předepisuj jej tam, kde funkce závisí na orientaci tření či na průtoku po povrchu. Značka textury může obsahovat orientaci stop. Musí být jasné, ke které ploše a směru v pohledu patří.
# Příklad
Na ploše pro těsnění pohyblivého prvku zkontroluj požadavek jeho výrobce na strukturu povrchu a orientaci stop. V případě šroubovicových stop na rotujícím hřídeli může vzniknout nežádoucí transport maziva.
# Kontrola a rizika
Směr a velikost drsnosti jsou samostatné charakteristiky. Profilometrem měř ve směru odpovídajícím specifikaci, aby orientace měření výsledek nezkreslila. U povrchu s více směry stop může být nutné několik měření.
# Další čtení
https://www.iso.org/standard/72196.html
https://www.iso.org/standard/72226.html");
  add("Obrábění","Text · Závity",@"Kontrola po konečné úpravě má zajistit, že závit zůstane montovatelný i po povlakování, tepelném zpracování nebo jiném procesu, který mění jeho rozměr a stav povrchu.
# Specifikace
Uveď typ a jmenovitý průměr, stoupání, toleranční třídu, délku záběru a případně směr závitu. U všeobecných metrických závitů řeší toleranční soustavu ISO 965. Kontrolu závitovými kalibry pokrývá ISO 1502.
# Příklad
U pozinkované konzoly s otvorem M8 × 1,25–6H můžeš předepsat kontrolu průchozím a neprůchozím kalibrem po galvanické úpravě. Výběr tolerancí a výrobního postupu je nutné ověřit s dodavatelem.
# Rizika
Vrstva ubírá vůli mezi boky vnitřního a vnějšího závitu, může také vzniknout deformace nebo poškození povlaku při dodatečném přezávitování. Kalibr dokládá geometrickou přijatelnost ve svém rozsahu. Únosnost, funkční hloubku a čistotu ověř zvlášť.
# Další čtení
https://www.iso.org/standard/87889.html
https://www.iso.org/standard/6092.html");
  add("Obrábění","Text · Slepé díry",@"Hloubka závitu ve slepém otvoru má vyjadřovat využitelnou délku úplného profilu, která je potřebná pro zabírající závit protikusu.
# Prostor pro nástroj
Pod využitelným závitem je součástí konstrukce obvykle nedokončený náběh, bezpečná mez nástroje a prostor špičky předvrtání. Délka závisí na závitníku či závitové fréze, materiálu a způsobu odvodu třísek. U slepé díry kontroluj tloušťku zbývajícího dna.
# Příklad
Pro slepý závit M8 s požadovaným úplným profilem 12 mm specifikuj jak použitelnou délku závitu, tak dovolenou hloubku vrtání, pokud je dno funkční. Konkrétní délku náběhu vezmi z dat nástroje.
# Rizika
Šroub může narazit na dno i přesto, že jde rukou zašroubovat. Vytvoří zdánlivý utahovací moment bez potřebné svěrné síly. Kontroluj kalibrem s ověřením funkční hloubky a čistoty díry.
# Další čtení
https://www.sandvik.coromant.com/en-us/tools/threading-tools/tapping-tools/corotap-300
https://www.iso.org/standard/6092.html");
  add("Obrábění","Text · Párové díly",@"Společné dokončení je požadavek, aby vznikly funkční otvor, osa či dosedací plocha ve společném ustavení dvou nebo více konkrétních dílů.
# Kde se používá
U dělených ložiskových domků, spárovaných protikusů a přesných polohovacích kolíků může společné vyvrtávání či vystružování omezit vliv vzájemných montážních odchylek. Předepsané výsledné tolerance stále musí být splněny.
# Příklad
Dva díly přípravku mají v sestavené a dotažené poloze společně dokončené otvory pro polohovací kolíky. Na výkresech odkaž na obě čísla dílu, ustavovací plochy, stav utažení a označení páru.
# Rizika
Páry mohou ztratit zaměnitelnost, což ovlivní servis a skladování. Předepisuj způsob trvalého označení a vzájemnou orientaci. Kontroluj zvoleným měřidlem až ve funkčním ustavení.
# Další čtení
https://www.sandvik.coromant.com/en-gb/knowledge/boring
https://www.iso.org/standard/70137.html");
  add("Obrábění","Text · Broušení",@"Broušení po tepelném zpracování umožňuje dokončit funkční plochu ve výsledném stavu materiálu a zmenšit vliv deformací vzniklých například při kalení.
# Návrh a postup
Uveď, které plochy mají být broušeny, jejich konečný rozměr, geometrické tolerance a drsnost. Před tepelnou úpravou se stanoví přídavek s technologem. U povrchově kalených dílů zohledni také požadovanou zbytkovou hloubku zpevnění.
# Příklad
Průměr čepu pro uložení ložiska se nechá s přídavkem, zakalí a dokončí na rozměr podle tolerovaného uložení. Na výkrese se uvede konečný stav, nikoli libovolná přebroušená hodnota.
# Rizika
Přídavek může chybět při deformaci a nadměrný úběr může odstranit funkční vrstvu. Nevhodné podmínky broušení mohou způsobit tepelné poškození. Podle kritičnosti ověř rozměr, drsnost, tvar a stav povrchu vhodnou kontrolou.
# Další čtení
https://www.iso.org/standard/72196.html
https://www.iso.org/standard/70137.html");
  add("Obrábění","Text · Soustružení",@"Středicí důlky usnadňují opakované ustavení rotační součásti mezi hroty, například pro soustružení a následné broušení.
# Výkres
ISO 6411 popisuje zjednodušené zobrazení středicího otvoru na výkresech. Typ a velikost určuj podle způsobu ustavení. Je třeba odlišit otvor, který musí zůstat, otvor, který může zůstat, a otvor, jehož ponechání je nepřípustné.
# Příklad
Na koncích hřídele se ponechá středicí důlek pro pozdější přebroušení při opravě. Urči povolené provedení, orientaci a potřebnou délku součásti.
# Rizika
Důlek může kolidovat s těsněním, mazacím kanálem nebo šroubem a ovlivnit únavově namáhaný průřez. Chraň jej před poškozením, pokud bude sloužit k dalšímu ustavení. Kontroluj, zda je výkresem určen konečný stav.
# Další čtení
https://www.iso.org/standard/12753.html");
  add("Obrábění","Text · Po svaření",@"Obrobení funkčních ploch až po svařování umožňuje vytvořit společnou polohu a přesné dosednutí po změnách geometrie vzniklých svařovacím teplem a smršťováním.
# Návrh
Uveď plochy, dokončené rozměry a jejich základny. Koordinuj přídavky, volný přístup nástroje a možnost upnutí celého svařence. Podle funkce zvaž technologii ke stabilizaci dílu před dokončením.
# Příklad
Dosedací plochy pro dvě lineární vedení na svařeném rámu se před svařením nechají s přídavkem a po dokončení svařence obrobí v jednom ustavení. Rovinnost a souběžnost se kontroluje vůči funkčním základnám.
# Rizika
Nedostatečný přídavek způsobí neobrobené oblasti. Nevhodné upnutí může stáhnout rám a po uvolnění se chyba vrátí. Pozor na změny průřezu svaru a poškození svarových oblastí. Kontroluj ve stanoveném konečném stavu.
# Další čtení
https://www.twi-global.com/technical-knowledge/job-knowledge/distortion-control-prevention-by-fabrication-techniques-036
https://www.iso.org/standard/70137.html");
  add("Obrábění","Text · Čištění",@"Odstranění třísek, otřepů a zbytků procesních kapalin má zajistit montovatelnost a zabránit jejich přechodu do provozních prostorů.
# Co předepsat
Urči, zda stačí vizuální čistota, nebo funkce vyžaduje měřitelný limit znečištění. U otvorů a kanálů určuj kontrolní místa, způsob ověření a ochranu po vyčištění. Norma ISO 16232 se zaměřuje na částicové znečištění funkčních automobilových součástí. Pro jiná použití stanov vhodnou specifikaci.
# Příklad
Hydraulický rozdělovač má přístupné průchody a slepé křížené vrtané kanály. Po odjehlení stanov proces vypláchnutí, kontrolu požadované čistoty a uzavření otvorů čistými zátkami.
# Rizika
Pohled do vstupu nemusí odhalit třísku v průniku. Zbytky čisticího média mohou poškodit materiál, povlak či těsnění. Pro způsob čištění ověř kompatibilitu se součástí a její následnou funkcí.
# Další čtení
https://www.iso.org/standard/70267.html");
  add("Plech","Text · Laser",@"Laser dělí materiál koncentrovaným zdrojem tepla a pomocným plynem. Hodí se pro konturově členité plechové díly a podle technologie i požadavky na úzkou spáru a přesnou hranu.
# Co je potřeba objednat
Definuj materiál, tloušťku, konečný rozměr, případnou jakost řezu a povrchový stav hrany. Specifikuj technologii laseru tam, kde je funkčně potřebná. ISO 9013:2017/Amd 1:2024 zahrnuje laserové řezy v rozsahu tlouštěk 0,5 až 32 mm podle rozsahu normy.
# Příklad
Z plechu S235JR tloušťky 3 mm se vyřízne montážní deska. Její přesné kolíkové otvory se podle tolerance a schopnosti dodavatele mohou dokončit obráběním.
# Rizika
Je nutné počítat s tepelně ovlivněnou oblastí, případnými oxidy, otřepy a kuželovitostí řezu. U hrany pro nátěr či svaření dohodni potřebnou předúpravu. Tloušťka v rozsahu normy ještě nedokládá dosažitelnost konkrétní tolerance.
# Další čtení
https://www.iso.org/standard/60321.html
https://www.trumpf.com/en_US/solutions/applications/laser-cutting/technology-comparison/");
  add("Plech","Text · Plazma",@"Plazmové dělení používá koncentrovaný paprsek ionizovaného plynu k roztavení elektricky vodivého materiálu. Schopnost dosažení přesnosti závisí na systému, tloušťce, materiálu a režimu.
# Specifikace
Uveď požadovanou geometrii včetně rozměrových tolerancí a případné třídy jakosti řezu. ISO 9013:2017 pokrývá plazmové řezy tlouštěk 0,5 až 150 mm. Uveď dohodnuté vydání a rozsah její aplikace.
# Příklad
Při plazmovém výřezu konstrukčního plechu 12 mm se obvod zhotoví podle výkresu a přesné styčné čelo pro osazení dostane samostatně předepsaný přídavek.
# Rizika
Řez může mít úhlovou odchylku, strusku, změněnou povrchovou vrstvu a tepelnou deformaci. Malé otvory vyžadují zvláštní ověření, případně předvrtání či dokončení jinou technologií. Třída jakosti sama neřeší rovinnost celého výpalku.
# Další čtení
https://www.iso.org/standard/60321.html
https://www.trumpf.com/en_US/solutions/applications/laser-cutting/technology-comparison/");
  add("Plech","Text · Vodní paprsek",@"Při dělení kovu abrazivním vodním paprskem se využívá úběr částicemi v proudu vody. Technologie umožňuje dělit materiály s citlivostí na tepelné ovlivnění.
# Co předepsat
Zadej materiál, tloušťku a požadovanou geometrii řezu. S dodavatelem se dohodni na přípustném zkosení stěny, drsnosti, rozměrech a případném dokončení. ISO 9013 je zaměřena na tepelné metody. Použití pro jinou metodu musí být zvlášť dohodnuto.
# Příklad
Při dělení tepelně citlivé kalené vložky abrazivním paprskem požaduj ověření změny rozměru mezi horní a dolní stranou řezu. Funkční plochu podle potřeby dokonči broušením.
# Rizika
Řezná spára může být kuželovitá a paprsek se při rychlém řezu opožďuje. Mohou zůstat částice abraziva a vlhkost. Zohledni čistotu a ochranu proti korozi. Způsobilost ověř na stejném materiálu a tloušťce.
# Další čtení
https://www.flowwaterjet.com/explore/five-waterjet-terms-you-should-know
https://www.iso.org/standard/60321.html");
  add("Plech","Text · Jakost řezu",@"ISO 9013 rozděluje kvalitu tepelných řezů a stanovuje geometrické charakteristiky a mezní hodnoty pro dané rozsahy tloušťky a technologie.
# Parametry
Při návrhu se posuzuje především odchylka kolmosti nebo úhlu řezu u, výškový parametr povrchu řezu Rz5 a případná rozměrová tolerance výpalku. Vybraný rozsah musí odpovídat danému účelu, dohodnutému vydání normy a schopnostem výrobce.
# Příklad
U plazmového výpalku tloušťky 10 mm lze určit požadovaný rozsah u a Rz5 pro všechny obvodové řezy a samostatnou toleranci šířky. Konkrétní třídy vyber z normových tabulek s výrobcem.
# Limity
Norma má vymezený rozsah pro plamen, plazmu i laser. Rovinnost celého plechu je samostatný požadavek. Označení jakosti samo neříká nic o vhodnosti hrany k následnému svaření, únavě nebo povlakování. Kontroluj řezy podle odpovídajícího postupu a míst měření.
# Další čtení
https://www.iso.org/standard/60321.html");
  add("Plech","Text · Výpalek",@"Výpalek je polotovar získaný dělením plechu. Specifikace obsahuje alespoň identitu materiálu, tloušťku, výsledný tvar a počet kusů.
# Materiál a návaznosti
Důležité jsou stav dodání a požadovaná jakost povrchu, případně povlak. Množství z výkresu koordinuj s kusovníkem a výrobní dávkou. Identifikuj díl a revizi rozvinu, aby se nesmíchaly různé varianty.
# Příklad
Plech S355JR tloušťky 3 mm, čtyři kusy dle kusovníku. Pokud mají být výpalky pozinkovány, urči zda se dělí již povlakovaný plech nebo se nanáší povlak až po vyřezání a ohybu.
# Rizika
Nesprávný materiál mění mechanické vlastnosti a ohýbatelnost. Kombinace různých tlouštěk v jedné dávce může navíc ovlivnit kompenzaci řezu a následné ohýbání. Kontroluj tloušťku, značení, počet, rozměry a dohodnutý povrch.
# Další čtení
https://www.iso.org/standard/60321.html
https://www.iso.org/news/2026/09/ISO9001-2026");
  add("Plech","Text · Rozvin",@"Rozvin je plochá geometrie budoucího ohnutého dílu. Správný rozvin umožní výrobu výpalku a musí odpovídat materiálu, tloušťce a dohodnutým ohýbacím parametrům.
# Export z Inventoru
Exportuj z rozvinu plechového dílu do DXF nebo DWG. Ujednej s výrobou vrstvy řezných obrysů, značení a ohybových čar. Ověř, že ve výřezech nejsou duplicity, přerušené kontury či nechtěná razítka a kóty.
# Příklad
Před výrobou držáku otevři předaný DXF ve čtečce výrobce. Změř kontrolní rozměr 100 mm z původního rozvinu. Hodnota 100 potvrzuje měřítko pouze při správně interpretovaných jednotkách.
# Rizika
Nesprávné jednotky, stará revize, zrcadlení a nesprávné ohybové korekce vedou ke zmetkům. Navazující výroba potřebuje také pohled na ohnutý díl, směry, úhly a technologická data.
# Další čtení
https://help.solidworks.com/2024/english/SolidWorks/sldworks/c_Exporting_to_DXF_or_DWG_Files.htm
https://blogs.solidworks.com/products/solidworks/creating-dxf-files/");
  add("Plech","Text · Ohyby",@"Při ohýbání je materiál na vnější straně natahován a na vnitřní stlačován. Délka rozvinu se odvozuje od neutrální vrstvy a použité technologie.
# Výpočet
V jednoduchém K-modelu je délka oblouku rozvinu BA = π × (R + K × t) × A / 180. R je vnitřní rádius, t je tloušťka, K je poměr polohy neutrální vrstvy k tloušťce a A je úhel ohnutí ve stupních, o který se plech ohne z roviny. Při použití tabulky ohybových úbytků může výrobce pracovat s jinou konvencí.
# Příklad
Pro t = 2 mm, R = 2 mm, K = 0,4 a ohyb 90° vychází BA = 4,40 mm. Geometrii přímých úseků připočti podle zvolené metody. Je to výukový příklad bez potvrzení reálného nástroje.
# Rizika
K-faktor závisí na způsobu ohýbání a materiálu. Přizpůsob tabulku skutečným matricím a měření zkušebního ohybu. Výroba a CAD musí používat stejnou konvenci, aby se přídavek nezapočítal dvakrát.
# Další čtení
https://help.solidworks.com/2026/english/SolidWorks/sldworks/c_K_Factor.htm
https://sendcutsend.com/guidelines/cnc-bending/");
  add("Plech","Text · Poloměr",@"Vnitřní poloměr ohybu ovlivňuje vnější namáhání plechu, výsledné rozměry a prostor pro sestavení. Jeho dosažitelnost souvisí s materiálem, tloušťkou, orientací válcování a nástrojem.
# Specifikace
Urči rádius podle funkce a tabulek výrobce materiálu, poté ho ověř s konkrétním výrobcem ohýbaného dílu. Při kritickém poloměru doplň dovolenou mez a úhel ohybu.
# Příklad
U konzoly z plechu 3 mm má návrh vnitřní R3 kvůli prostoru sousedního dílu. Výrobce potvrdí, zda použitá matrice a jakost oceli dosáhnou této hodnoty bez trhlin a s přijatelným odpružením.
# Rizika
Příliš malý rádius může vyvolat trhliny a poškození povlaku, příliš velký kolizi se sestavou nebo změnu délky rozvinu. Silnější či vysokopevnostní materiály mohou vyžadovat větší poloměr a sílu. Zkontroluj i přechod mezi ohybem a přímými plochami.
# Další čtení
https://sendcutsend.com/guidelines/cnc-bending/
https://www.ssab.com/-/media/files/en/toolox/bending-of-toolox-2023-lowres.pdf");
  add("Plech","Text · Otvory",@"Rozhodnutí, zda vytvořit otvor před ohybem nebo po něm, závisí na funkční poloze, vzdálenosti od ohybové oblasti a výrobní dostupnosti.
# Co přesně říká poznámka
Centrování může být pouhé předznačení nebo vytvoření výchozího otvoru pro další operaci. Musí se určit, zda má po ohybu následovat vrtání či jen kontrola. Otvory v deformační zóně se mohou protáhnout nebo zvlnit.
# Příklad
Průchozí otvor daleko od ohybu se vyřeže současně s výpalkem. Přesná dvojice montážních otvorů poblíž ohybu se může předznačit v rozvinu a dokončit ve funkčním ustavení po ohnutí.
# Rizika
Předem vytvořený otvor může při ohybu ztratit kruhovitost a polohu. Otvor vytvořený po ohybu může vyžadovat speciální přístup nástroje. Dostupná vzdálenost od ohybu závisí na tloušťce, poloměru, nástroji a materiálu. Vhodnost ověř s dodavatelem.
# Další čtení
https://sendcutsend.com/guidelines/bend-deformation/
https://sendcutsend.com/guidelines/cnc-bending/");
  add("Plech","Text · Po ohybu",@"Výsledný ohnutý díl má být kontrolován ve stavu popsaném na výkrese, obvykle po odpružení a bez sil, které by ho do měřeného tvaru deformovaly.
# Co měřit
Stanov základny, úhel, vzdálenosti mezi konkrétními plochami a požadovaný stav. Použij vhodné ustavení a metodu. U tenkých nebo pružných dílů může být nezbytné předepsat podpěry či omezené upnutí.
# Příklad
Držák se po ohnutí na 90° nechá odpružit. Na referenční desce se změří úhel a poloha montážního otvoru vůči funkční dosedací ploše. Výsledky se porovnají s výkresem.
# Rizika
Přidržení dílu rukou nebo příliš silné měřicí ustavení může zakrýt skutečnou odchylku. Odpružení závisí na materiálu a procesu. Pokud bude díl funkční jen v upnuté sestavě, popiš samostatně i zkoušku tohoto stavu.
# Další čtení
https://sendcutsend.com/guidelines/cnc-bending/
https://www.iso.org/standard/70137.html");
  add("Plech","Text · Směr válcování",@"Válcování může způsobit směrovou závislost mechanických vlastností a vzhledu. Orientace ohybu vůči směru válcování může ovlivnit praskání i dosažitelný poloměr.
# Výkres a rozvin
Vyznač šipku a její význam jako směr válcování. Urči, zda se vztahuje k původnímu výpalku, pohledové straně či konkrétnímu ohybu. Při rozvržení dílů na tabuli zachovej dohodnutou orientaci.
# Příklad
Při vícenásobném ohýbání vysokopevnostního plechu ověř u výrobce doporučené minimální rádiusy podél i napříč směrem válcování. Orientaci dílu v rozvinu potvrď se zpracovatelem.
# Rizika
Díl otočený při nástřihu o 90° může mít odlišnou ohýbatelnost. U dílu se dvěma navzájem kolmými ohyby nemusí být možné optimalizovat oba současně. V takovém případě stanov návrhový poloměr podle nepříznivější orientace a ověř zkušební díl.
# Další čtení
https://www.ssab.com/-/media/files/en/toolox/bending-of-toolox-2023-lowres.pdf
https://sendcutsend.com/guidelines/cnc-bending/");
  add("Montáž a kontrola","Text · Moment",@"Utahovací moment je montážní vstup používaný k vytvoření potřebného předpětí šroubového spoje. Předpětí závisí na geometrii šroubu, tření a skutečném postupu utahování.
# Co stanovit
Urči pozice a identické šroubové skupiny, pevnost, materiály, délku záběru, stav mazání a povlaku, druh zajištění, posloupnost a toleranci momentu. Hodnotu odvoď návrhovým výpočtem nebo schválenou specifikací odpovídající konkrétním podmínkám.
# Příklad
U skupiny šroubů příruby se požadované předpětí odvodí z funkčních zatížení a kontroly pevnosti spoje. Potom se stanoví ověřený montážní předpis s křížovou posloupností a specifikovaným mazivem nebo suchým stavem.
# Rizika
Proměnlivé tření způsobuje rozptyl předpětí při stejném momentu. Nevhodná změna mazání může vést k přetížení šroubu nebo nedostatečnému sevření. Kontroluj kalibraci nástroje, stav závitů a postup. Hodnota pro stejný jmenovitý průměr nemusí být přenositelná mezi spoji.
# Další čtení
https://www.nasa.gov/sites/default/files/atoms/files/nasa-std-5020a_w-chg_1_nasa_fastener_standards.pdf");
  add("Montáž a kontrola","Text · Mazání",@"Mazivo snižuje tření a opotřebení, může odvádět teplo, chránit povrch proti korozi a ovlivňuje chování ložiska, vedení či převodu.
# Co předepsat
Identifikuj mazací místo, označení maziva nebo parametry požadované výrobcem, způsob a množství dávkování i interval obnovy. Pro mazivo jsou důležité zatížení, rychlost, provozní teplota, viskozita základového oleje a případná kompatibilita s těsněním a dosavadním mazivem.
# Příklad
U maznice ložiskového tělesa stanov montážní naplnění a domazávání podle konkrétní dokumentace ložiska a provozních podmínek. Zapiš přesná místa a požadavek na čistotu.
# Rizika
Nevhodné mísení maziv, kontaminace, přebytek nebo nedostatek mohou vést ke zvýšené teplotě a poruše. Mazivo v závitu mění podmínky utahování. Před nasazením ověř kompatibilitu a vhodný interval pro skutečný provoz.
# Další čtení
https://www.skf.com/id/products/super-precision-bearings/principles/bearing-selection-process/lubrication/suitable-grease");
  add("Montáž a kontrola","Text · Zajištění",@"Zajištění závitového spoje omezuje nežádoucí otáčení, změnu polohy nebo ztrátu součásti. Musí odpovídat statickým a dynamickým podmínkám, teplotě a potřebě demontáže.
# Výběr řešení
Volba může zahrnovat schválenou zajišťovací hmotu, samojistný prvek, tvarové mechanické zajištění nebo jiný ověřený postup. U chemického zajištění urči konkrétní prostředek, stav povrchu, dávkování, podmínky tuhnutí a montážní moment.
# Příklad
U šroubů servisního krytu posuď použití demontovatelného závitového lepidla podle konkrétního technického listu. Předepnutí spoje a požadovaný moment musí vycházet z podmínek s tímto přípravkem.
# Rizika
Chemické přípravky mohou změnit tření a montážní moment. Materiál či povlak může změnit vytvrzení. Zajištění samo nenahrazuje návrh předpětí a pevnostní kontrolu. U spoje s vysokými následky poruchy je nutné stanovit odpovídající ověření.
# Další čtení
https://next.henkel-adhesives.com/in/en/applications/threadlockers.html
https://www.nasa.gov/sites/default/files/atoms/files/nasa-std-5020a_w-chg_1_nasa_fastener_standards.pdf");
  add("Montáž a kontrola","Text · Značení",@"Identifikace dílu usnadňuje dohledatelnost, rozlišení variant, servis a řízení změn. Značení může obsahovat číslo dílu, revizi a podle požadavků šarži nebo sériové číslo.
# Specifikace
Zvol plochu, velikost, orientaci a metodu, například tisk, laser, gravírování, bodové značení nebo připojený štítek. Urči trvanlivost a největší dovolený zásah do materiálu. Pro strojové čtení stanov druh identifikátoru, kódování i přejímku čitelnosti.
# Příklad
Na nekritické ploše držáku zaveď číslo dílu a revizi s označením oblasti v pohledu. U položek párových dílů doplň společné číslo páru.
# Rizika
Hluboké gravírování nebo oblast tepelného ovlivnění může ovlivnit únavu a korozi. Značení nesmí narušit těsnicí, dosedací nebo měřicí plochy. Po povlakování zkontroluj čitelnost a správnost údajů.
# Další čtení
https://ref.gs1.org/standards/genspecs/
https://www.iso.org/obp/ui?_escaped_fragment_=iso%3Astd%3Aiso-iec%3A29158%3Aed-2%3Av1%3Aen");
  add("Montáž a kontrola","Text · Kontrola",@"Měřicí protokol dokládá, zda byly stanovené vlastnosti součásti ověřeny a s jakým výsledkem. Má být jednoznačně spojen s dílem a vydáním dokumentace.
# Co musí být jasné
Označ kontrolované kóty, jejich limity, základny a stav dílu. Určuj metodu odpovídající toleranci, sledovatelnost měřidla a pravidlo rozhodování. Podle kritičnosti výrobku stanov počet dílů a vzorků.
# Příklad
Při kontrole přesné součásti protokol obsahuje číslo dílu a revizi, identifikaci vzorku, naměřenou hodnotu, předepsanou mez, použitý postup a rozhodnutí o shodě.
# Rizika
Při hodnotě blízko toleranční meze je důležitá nejistota měření. ISO 14253-1 popisuje rozhodovací pravidla zohledňující nejistotu. Rozhodnutí nelze dělat jen podle počtu zobrazených desetinných míst. Změř relevantní geometrii a nepřehlédni samostatné funkční požadavky.
# Další čtení
https://www.iso.org/standard/70137.html");
  add("Montáž a kontrola","Text · Funkce",@"Funkční zkouška ověřuje chování dílu či sestavy ve stanovených podmínkách. Doplňuje rozměrovou kontrolu, protože správná geometrie sama ještě nezaručuje funkci v provozu.
# Návrh zkoušky
Vymez konfiguraci, ustavení, vstupní podmínky, zatížení, rychlost, trvání nebo počet cyklů a konkrétní kritérium úspěchu. Proveď vhodné bezpečnostní posouzení, vyber odpovídající zkušební zařízení a popiš postup při neúspěchu.
# Příklad
Přípravek se zkouší ve všech definovaných polohách s předepsanou zátěží. Měří se průchod celým zdvihem bez váznutí, přípustná odchylka cílové polohy a další funkční parametry podle zadání.
# Rizika
Pokyn bez mezí typu ověřit funkci nedovoluje jednoznačnou přejímku. Úspěch zkoušky bez zatížení nemusí dokazovat funkci v zatíženém provozu. Životnost a mezní stavy vyžadují vlastní ověření. Protokol musí identifikovat podmínky i výsledek.
# Další čtení
https://www.iso.org/standard/70137.html
https://www.iso.org/news/2026/09/ISO9001-2026");
  add("Montáž a kontrola","Text · Balení",@"Balení chrání výrobek proti poškození a znečištění během manipulace, přepravy a případného skladování. Specifikaci odvoď z citlivosti dílu a přepravních podmínek.
# Co předepsat
Urči citlivé plochy, způsob ochrany proti nárazům, vlhkosti a korozi, fixaci, polohu při přepravě a případný zákaz kontaktu s nevhodnými materiály. Doplň způsob identifikace zásilky a potřebné manipulační značky podle ISO 780.
# Příklad
Broušený hřídel vyžaduje ochranu funkčních průměrů vhodnou konzervací a měkkou separací. Závitové konce a otevřené kanály se zakryjí vhodnými čistými chrániči.
# Rizika
Příliš těsné nebo nevhodné balení může poškodit povrchy, uzavřít vlhkost nebo přenést nečistoty do otvorů. Konzervační prostředek musí být kompatibilní s následnou montáží a úpravami. Těžké díly požadují ověřené opření a fixaci vzhledem k manipulaci i zatížení.
# Další čtení
https://www.iso.org/standard/59933.html
https://www.iso.org/standard/70267.html");
 }
}
}
