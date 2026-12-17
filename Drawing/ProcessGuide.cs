using System;
namespace AvInv {

internal static class ProcessGuide
{
    internal static void Load(Action<string, string, string> add)
    {
        add("Obecné", "Text · Úvod", @"Úvodní věta vymezuje vztah společných požadavků k místním údajům na výkrese.
# Proč se používá
Ušetří opakování stejného předpisu u každé hrany, plochy nebo prvku. Společný požadavek musí mít jasný rozsah, aby ho stejně vyložil konstruktér, výrobce i kontrolor.
# Praktický příklad
V obecných poznámkách je uvedeno odjehlení hran. Dvě těsnicí hrany jsou však v detailu A označeny zvláštním požadavkem. Ostatní hrany se zpracují podle obecného předpisu, obě označené podle detailu.
# Meze a rizika
Samostatný úvod neurčuje toleranci ani technologii. Nelze z něj odvodit hodnotu drsnosti nebo přípustnou odchylku. Pokud si dvě konkrétní specifikace odporují, rozpor vyjasni před uvolněním výkresu do výroby.
# Další informace
ISO 129-1 pro zápis rozměrů a textových pokynů a ISO 22081 pro všeobecné specifikace GPS.
https://www.iso.org/standard/64007.html
https://www.iso.org/standard/72514.html");

        add("Obecné", "Text · Jednotky", @"Poznámka potvrzuje, v jaké jednotce číst délkové kóty bez uvedené jednotky.
# Význam
V mechanické konstrukci často používáme milimetry. Úhlové údaje, drsnost a další vlastnosti mohou mít předepsaný vlastní způsob zápisu. Jednotky v dokumentu, modelu, exportu strojních dat a kontrolním programu se musí shodovat nebo být korektně převedeny.
# Praktický příklad
Rozměr 32 znamená 32 mm, zatímco Ra 1,6 podle příslušného systému specifikace povrchu vyjadřuje hodnotu drsnosti v mikrometrech. Model předaný v STEP ověř porovnáním alespoň jednoho známého rozměru.
# Meze a rizika
Převod palců na mm používá faktor 25,4. Označení jednotky proto nesmí být jen vizuální změnou textu. Toleranční údaje a přesnost prezentace nekontroluj pouze podle počtu desetinných míst.
# Další informace
ISO 129-1 popisuje uvádění rozměrů v technické dokumentaci.
https://www.iso.org/standard/64007.html");

        add("Obecné", "Text · Měřítko", @"Měřítko určuje způsob zobrazení tvaru na výkrese. Za výrobní požadavek ber uvedenou kótu a její toleranci.
# Proč je to důležité
Výkres může mít různé měřítko jednotlivých pohledů. PDF se při tisku snadno přizpůsobí velikosti papíru, obrazovky mají jiné zvětšení a některé detaily jsou záměrně zjednodušené.
# Praktický příklad
Příruba na výkrese 1:2 má označený průměr 120 mm. Změřená délka na papíře je přibližně 60 mm. Výrobek se přesto vyrábí na předepsaných 120 mm, i kdyby tisk zmenšil zobrazení ještě o dalších 5 %.
# Meze a rizika
Chybějící výrobní míru z PDF neodvozuj. Pokud má nekótované tvary určovat 3D model, uveď jeho identifikaci a revizi. U šablon 1:1 před použitím ověř kontrolní rastr a samostatně stanov přípustnou chybu.
# Další informace
ISO 5455 definuje měřítka technických výkresů.
https://www.iso.org/obp/ui?_escaped_fragment_=iso%3Astd%3Aiso%3A5455%3Aed-1%3Av1%3Aen");

        add("Obecné", "Text · Model", @"Nekótovaný tvar lze popsat uvolněným 3D modelem, zatímco zvláštní požadavky zůstanou v kótách, poznámkách nebo PMI.
# Co uvést
Jednoznačné číslo dílu, revizi modelu a související výkres. Urči formát dat, konfiguraci a pravidla pro případ rozporu. Rozsah kontrolovaných ploch musí být dohledatelný také po exportu.
# Praktický příklad
Plochy tvarované formy jsou definovány souborem D-105 rev. C. Výkres téhož dílu obsahuje montážní rozměry, rozhraní, profilovou toleranci a drsnost funkčních ploch. Výrobce kontroluje tvar proti téže schválené revizi.
# Meze a rizika
Samotný geometrický model obvykle popisuje nominální tvar. Tolerance, stav povrchu, materiál a rozsah kontroly musí být také předány. Při změně revize ověř nejen název souboru, ale také obsah a konfiguraci. Export neutrálního formátu nemusí zachovat všechny anotace.
# Další informace
ISO 16792:2021 upravuje digitální definici výrobku pro samostatný model i kombinaci modelu s výkresem.
https://www.iso.org/standard/73871.html");

        add("Obecné", "Text · Obecné rozměry", @"Obecné rozměrové tolerance vymezují dovolenou odchylku rozměrů ve stanoveném rozsahu, kterým nebyla přiřazena místní tolerance.
# Výběr a zápis
Uveď normu, vydání, třídu a rozsah použití. ISO 2768:2026 se vztahuje na rozměry velikosti, například průměr válce nebo vzdálenost mezi protilehlými rovinami tvořícími prvek velikosti. U lineárních velikostí pokrývá rozmezí jmenovitých hodnot 0,5 až 4 000 mm. Další druhy vzdáleností vyžadují odpovídající specifikaci.
# Praktický příklad
Na konzole se obvyklé šířky a tloušťky řídí obecnou třídou. Otvor pro ložisko je kótován s individuálním uložením, funkční poloha otvorů je specifikována zvlášť. Vyšší přesnost se tak vyrábí tam, kde přináší funkční hodnotu.
# Meze a rizika
Přísná třída může zdražit upínání, obrábění i měření. Před uvolněním ověř přípustnou odchylku podle rozměrového intervalu v dohodnutém vydání. ISO 2768:2026 nepřebírá rozsah starého ISO 2768-1 beze změn.
# Další informace
https://www.iso.org/standard/85741.html");

        add("Obecné", "Text · Původní třída m", @"Jde o historické označení střední třídy všeobecných tolerancí podle ISO 2768-1:1989.
# Kdy použít
Typicky u starších výkresů nebo zakázek, jejichž smluvní dokumentace výslovně odkazuje na toto vydání. Při výrobě podle původní revize zachovej předepsaný základ kontroly a rozsah.
# Praktický příklad
Pokud zákazník zadává náhradní díl podle výkresu z roku 2010 a výkres uvádí ISO 2768-1:1989, třídu m, zkontroluj jednotlivé netolerované kóty podle tabulek tohoto vydání. Individuální tolerance hřídele nebo závitu zůstávají určující.
# Meze a rizika
Malé m je označení třídy. Nekombinuj je automaticky se starší geometrickou třídou K ani s novým vydáním normy. Při migraci výkresu musí konstruktér ověřit, které druhy rozměrů byly dříve pokryté a jak se mají nově specifikovat.
# Další informace
https://www.iso.org/standard/7748.html
https://www.iso.org/standard/85741.html");

        add("Obecné", "Text · Geometrie", @"Obecná geometrická specifikace omezuje odchylku skutečných ploch a tvarů tam, kde je společná geometrická přesnost konstrukčně potřebná.
# Jak se určuje
ISO 22081:2021 dává pravidla pro všeobecné geometrické a rozměrové specifikace. Geometrický požadavek vyjádři příslušným rámečkem a hodnotou pomocí symbolů GPS. Pro polohu a orientaci zóny použij podle funkce případnou soustavu základen.
# Praktický příklad
Obecná profilová tolerance 0,5 mm vztažená k A, B a C může popsat jednoduché zbývající plochy tělesa. Montážní plocha má vlastní rovinnost a uložení ložiska vlastní toleranční požadavky. Rozsah a výjimky urči podle pravidel příslušné normy.
# Meze a rizika
Všeobecná specifikace podle ISO 22081 není náhradou všech jednotlivých tolerancí. Norma omezuje své použití na integrální prvky, nepokrývá například automaticky všechny rozměry vzdáleností nebo odvozené osy. Toleranční hodnotu stanov podle funkčních vůlí a možností ověření.
# Další informace
https://www.iso.org/standard/72514.html
https://www.iso.org/standard/87855.html");

        add("Obecné", "Text · Základny", @"Základny stanovují idealizovanou geometrickou referenci pro orientování nebo polohování tolerančních zón.
# Proč se používají
Při kontrole musí být díl ustaven reprodukovatelně. Zvol funkční kontaktní plochy nebo osy a stanov jejich pořadí podle toho, jak je výrobek ve skutečnosti ustaven v sestavě. Vztah základny ke skutečnému prvku určuje ISO 5459.
# Praktický příklad
Montážní deska se opírá spodní plochou A o nosník, boční plochou B o doraz a čelem C o třetí doraz. Poloha montážních otvorů je předepsána v této soustavě. Měřicí přípravek se nastaví odpovídajícím způsobem.
# Meze a rizika
Pořadí A, B, C má význam a nelze je libovolně zaměnit. U válcových, kuželových nebo pružných prvků mohou být nutné jiné postupy vytvoření reference. U výkresu samotná poznámka nestačí, základnové symboly a jejich odkazy umísti přímo k příslušným prvkům.
# Další informace
https://www.iso.org/standard/87855.html");

        add("Obecné", "Text · Konečný stav", @"Předpis určuje okamžik výrobního postupu, ke kterému se vztahují rozměry a jejich kontrola.
# Proč se používá
Povlak přidává materiál, kalení mění tvar i strukturu a obrábění materiál odebírá. Pokud výrobní stav neurčíme, může obrobna kontrolovat rozměry před lakováním, zatímco montáž potřebuje konečný stav.
# Praktický příklad
Hřídel má požadovaný průměr v konečném stavu 20 mm. Celý obvod se opatří povlakem o nominální tloušťce 10 µm. Ideální geometrická změna průměru je přibližně 20 µm. Výchozí obráběný rozměr a jeho tolerance se stanoví společně s povlakem.
# Meze a rizika
Skutečná tloušťka vrstvy může kolísat a rozměr nelze bezpečně určit jen z nominální hodnoty. U tepelně zpracovaných dílů stanov přídavky na dokončení. Pokud některá míra platí před konkrétní operací, označ ji místně a vysvětli kontrolní metodu.
# Další informace
https://www.iso.org/standard/64007.html
https://www.iso.org/standard/56851.html");

        add("Obecné", "Text · Atest", @"Doklad o kontrole poskytuje výrobní nebo materiálovou evidenci ve formátu stanoveném objednávkou.
# Druhy dokladů EN 10204
Typ 2.1 deklaruje shodu objednávky bez výsledků zkoušek. Typ 2.2 navíc uvádí výsledky nespecifických kontrol. Typ 3.1 uvádí výsledky konkrétní kontroly výrobku nebo zkušební jednotky a potvrzuje jej pověřený zástupce nezávislý na výrobě. Typ 3.2 přidává potvrzení zástupce odběratele nebo stanoveného inspektora.
# Praktický příklad
Objednávka plechu stanovuje materiál S355J2 a doklad 3.1 podle EN 10204. Příjem ověří předepsanou jakost, dodací stav, číslo tavby a výsledky požadovaných zkoušek. Rozřezané přířezy zůstanou identifikovatelné.
# Meze a rizika
Materiálový doklad automaticky nepotvrzuje drsnost ani rozměry hotového dílu. Další požadované kontroly, návaznost na šarži a kritéria přejímky stanov samostatně v objednávce nebo kontrolním plánu.
# Další informace
https://voith.com/corp-en/INSPECTION_GUIDELINE_FOR_QUALITY_EN.pdf
https://ehi-edelstahl.de/en/inspection-certificate-3-1-en-10204");

        add("Tepelné zpracování", "Text · Kalení", @"Kalení a následné popouštění upravují strukturu oceli a kombinaci tvrdosti, pevnosti a houževnatosti.
# Důvod a postup
Kalení může vytvořit tvrdou strukturu potřebnou pro odolnost proti opotřebení. Popouštění umožňuje nastavit požadovaný kompromis mezi tvrdostí a houževnatostí a snížit pnutí po kalení. Materiál, průřez, geometrie i výchozí stav ovlivňují dosažitelnost.
# Praktický příklad
U kalené nástrojové součásti je možné po ověření vhodné jakosti oceli požadovat 50 až 54 HRC v označených měřicích místech. Po tepelném zpracování následuje dokončovací broušení funkčních ploch a jejich kontrola.
# Meze a rizika
Tvrdost jedné plochy nedokládá vlastnosti celého průřezu. Při prudkém ochlazování mohou vznikat deformace a trhliny, zejména u ostrých přechodů. Pokud funkce vyžaduje houževnatost, pevnost nebo stav jádra, stanov potřebné vlastnosti samostatně.
# Další informace
ISO 15787 pro zápis tepelného zpracování na výkrese.
https://www.iso.org/standard/56851.html
https://www.bodycote.com/what-we-do/precision-heat-treatment/");

        add("Tepelné zpracování", "Text · Cementace", @"Cementování obohacuje povrch vhodné oceli uhlíkem. Po zakalení a popuštění vzniká tvrdá povrchová oblast při zachování odlišných vlastností jádra.
# Co udává CHD
CHD (case hardening depth) je vzdálenost od povrchu k definované mezní tvrdosti v profilu vrstvy. Běžně se pracuje s hranicí 550 HV za podmínek odpovídajících normě. Vydání ISO 18203:2026 obsahuje metodu stanovení hloubky.
# Praktický příklad
Zuby převodového kola vyrobeného z vhodné cementační oceli mají ilustrativně po dokončení CHD 0,8 až 1,2 mm a povrchovou tvrdost 58 až 62 HRC. Měřicí průřez a zkušební kus se stanoví s kalírnou před výrobou.
# Meze a rizika
Hloubka chemického obohacení a hloubka tvrdosti se mohou lišit. Při broušení se část vrstvy odebere. Rozsah CHD proto vztáhni ke konečnému funkčnímu povrchu. Kritické přechody, případný měkký závit a tvrdost jádra urči podle návrhu.
# Další informace
https://www.iso.org/standard/89021.html
https://www.bodycote.com/technical-glossary/");

        add("Tepelné zpracování", "Text · Nitridace", @"Nitridování obohacuje vhodnou ocel dusíkem a může zlepšit odolnost povrchu proti opotřebení a únavě.
# Co udává NHD
NHD vyjadřuje hloubku, kde profil tvrdosti dosáhne definovaného kritéria vzhledem k jádru. Norma ISO 18203 popisuje měření. Případná sloučeninová povrchová vrstva má odlišné vlastnosti a může vyžadovat samostatný limit.
# Praktický příklad
Kluzná plocha strojní součásti má ilustrativně NHD 0,25 až 0,35 mm a požadovanou mikrotvrdost s uvedenou metodou HV. Vzorek z téže šarže se po zpracování vyhodnotí průřezovou řadou vtisků.
# Meze a rizika
Dosažitelná tvrdost a hloubka závisí na chemickém složení, výchozím stavu a procesu. Příliš silná nebo křehká sloučeninová vrstva může ovlivnit kontaktní únavu. I při menších deformacích může vzniknout rozměrový nárůst, který omezuje uložení. Uveď oblast, měřicí zatížení a stav před i po dokončení.
# Další informace
https://www.iso.org/standard/89021.html
https://www.bodycote.com/what-we-do/precision-heat-treatment/");

        add("Tepelné zpracování", "Text · Indukční kalení", @"Indukční ohřev a ochlazení umožňují lokálně zakalit vybrané části strojní součásti.
# Rozsah vrstvy
SHD stanovuje hloubku do definované hodnoty tvrdosti pod povrchem. Pro reprodukovatelný výsledek uveď povrchovou tvrdost, hloubku, hranice kalené oblasti a přípustný přechod do nezakaleného materiálu.
# Praktický příklad
Dva čepy vačkové hřídele jsou podle detailu A lokálně kaleny. Konstruktér zvolí například SHD 1,5 až 2,5 mm po dokončení, pokud ji pro zvolenou ocel ověří technolog. U přechodového rádiusu určí, zda má být zasažen zpevněnou vrstvou.
# Meze a rizika
Tvar induktoru, výkon, frekvence, pohyb a ochlazování ovlivňují průběh tvrdosti. Ostré hrany mohou být přehřáté a mezi kalenými zónami mohou vznikat přechody s nižší tvrdostí. Dosažitelné hodnoty i způsob kontroly dohodni s kalírnou podle konkrétního dílu.
# Další informace
https://www.iso.org/standard/89021.html
https://www.bodycote.com/technical-glossary/");

        add("Tepelné zpracování", "Text · Žíhání", @"Žíhání ke snížení vnitřního pnutí omezuje riziko změny tvaru při následném obrábění a uvolňování zbytkových napětí.
# Kdy je vhodné
Po svařování nebo intenzivním obrábění může v materiálu zůstat nerovnoměrné napětí. Kontrolovaný cyklus se volí v závislosti na jakosti, dřívějším tepelném zpracování, tloušťce, stavu a potřebných materiálových vlastnostech.
# Praktický příklad
Svařovaný rám se nejprve sestaví a hrubuje, provede se schválený cyklus žíhání ke snížení pnutí a teprve poté se dokončí montážní plochy. Před a po cyklu se změří rovinnost a jiné kritické rozměry.
# Meze a rizika
Obecný příkaz žíhat neudává univerzální teplotu ani dobu. Nevhodný cyklus může snížit pevnost dříve zušlechtěné oceli, vyvolat nové deformace nebo změnit povrch. U požárně, tlakově či jinak kritických aplikací použij schválený výrobní postup a požadovanou evidenci.
# Další informace
https://www.bodycote.com/what-we-do/precision-heat-treatment/
https://www.iso.org/standard/56851.html");

        add("Tepelné zpracování", "Text · Výjimky", @"Výjimka z tepelného zpracování vymezuje oblast s odlišným požadovaným stavem.
# Proč se používá
Někdy musí kluzné ložisko nebo ozubení získat vysokou tvrdost, zatímco jiná oblast součásti má zachovat houževnatost, možnost dokončovacího obrábění nebo vlastnosti vhodné pro následnou montáž.
# Praktický příklad
Na cementovaném čepu je závit označen jako oblast chráněná před cementací. Konstruktér vymezí hranici oblasti, přípustný přechod a požadovaný stav závitu. Ochranný postup potvrdí kalírna pro danou geometrii.
# Meze a rizika
Maskování jedné plochy proti difuzi neznamená automaticky, že není tepelně ovlivněna. Uveď cílovou vlastnost, například tvrdost nebo absenci vytvrzené vrstvy, a měřicí místo. Přípustná hranice musí zahrnout technologicky dosažitelné rozšíření přechodové oblasti.
# Další informace
ISO 15787 upravuje uvádění konečného stavu tepelně zpracovaných dílů.
https://www.iso.org/standard/56851.html
https://www.bodycote.com/what-we-do/precision-heat-treatment/");

        add("Tepelné zpracování", "Text · Ověření", @"Kontrola tvrdosti a hloubky upravené vrstvy ověřuje vlastnosti na konkrétních místech dílu nebo reprezentativním vzorku.
# Výběr zkoušky
Rockwell HRC se používá pro odpovídající rozsah tvrdosti a geometrii masivnějších kovových dílů. Vickers HV umožňuje při vhodném zkušebním zatížení hodnotit i profil tvrdosti v průřezu. Označení metody musí být jednoznačné.
# Praktický příklad
U tepelně zpracovaného čepu jsou definována měřicí místa S1 a S2 na broušeném povrchu, přípustný rozsah například 50 až 54 HRC a počet měření dle kontrolního plánu. Hloubku vrstvy v definovaném řezu prokáže vhodná průřezová zkouška podle ISO 18203.
# Meze a rizika
Vtisk zanechá stopu, která může vadit na funkčním povrchu. Musí být dostatečná tloušťka vzorku, odstup od hrany a předchozích vtisků, správná opora i stav povrchu. Různé stupnice tvrdosti nepřepočítávej bez ověřitelného základu pro dané materiály.
# Další informace
https://www.iso.org/standard/83898.html
https://www.iso.org/standard/89021.html");

        add("Povrchy", "Text · Práškový lak", @"Práškový lak se zpravidla nanáší elektrostaticky a následně tepelně vytvrzuje. Jeho ochranné a vzhledové vlastnosti závisí na celé technologii.
# Jak specifikovat
Urči podklad, předúpravu, povlakový systém, odstín, lesk, strukturu a požadovanou tloušťku vrstvy. Do venkovního prostředí vyber systém s vhodnou odolností proti UV záření a korozi. Vytvrzování vychází z teploty součásti a času podle výrobce prášku.
# Praktický příklad
Kryt ovládací skříně má být v odstínu RAL 7016, jemná struktura, polomat. Dodavatel vybere vhodný systém pro podklad a prostředí a navrhne schválenou přípravu. Závity a dosedací plochy jsou určeny k maskování.
# Meze a rizika
Číslo RAL samotné neurčuje ochrannou funkci. V hlubokých koutech může být nános tenký a na funkčních rozměrech může zmenšit vůli. Nedodržení podmínek vytvrzení či odmaštění snižuje přilnavost. Tloušťku a vlastnosti dohodni podle výrobku a ověř předepsanými zkouškami.
# Další informace
https://www.powdercoating.org/page/FAQ
https://www.ral-farben.de/en/all-ral-colours");

        add("Povrchy", "Text · Barevný odstín", @"Odstín popisuje vzhled povrchu při dohodnutých podmínkách. Lesk a struktura jsou samostatné vlastnosti.
# Co uvést
Je-li vybrán RAL CLASSIC, uveď celé číslo a vhodný lesk, popřípadě toleranci lesku nebo referenční vzorek. Při číselné specifikaci lesku uveď dohodnutou geometrii měření. ISO 2813 rozlišuje úhly 20°, 60° a 85° pro odpovídající povlaky.
# Praktický příklad
Kryt a dveře stroje mají odstín RAL 7035 a na hladkých zkušebních deskách požadovaný lesk například 30 ± 5 jednotek při geometrii 60°. Vzhled smontovaných dílů porovnej se schváleným vzorkem za stejných světelných podmínek.
# Meze a rizika
Displej a vytištěný vzorník nemusí odpovídat fyzickému povlaku. Osvětlení a drsnost mění vnímanou barvu. Povlaky s metalickým efektem mohou záviset na směru aplikace a sledování. Hrubě strukturované povlaky nevyhodnocuj metodou určenou pro hladké rovné povrchy bez dohodnuté metodiky.
# Další informace
https://www.ral-farben.de/en/all-ral-colours
https://www.iso.org/standard/56807.html");

        add("Povrchy", "Text · Nátěrový systém", @"Ochranný nátěrový systém kombinuje přípravu podkladu a jednotlivé nátěrové vrstvy pro potřebné provozní prostředí.
# Proč se používá
ISO 12944 pomáhá vybírat ochranu ocelových konstrukcí podle prostředí a očekávané životnosti systému. NDFT vyjadřuje nominální tloušťku suché vrstvy nebo celého systému. Pro vysoce korozivní prostředí a speciální aplikace ověř příslušnou část normy.
# Praktický příklad
Venkovní ocelový držák vystavený městské atmosféře může podle posouzení vyžadovat například prostředí C3. Dodavatel předloží konkrétní kompatibilní základní a vrchní systém, způsob předúpravy a jejich tloušťky. NDFT se stanoví podle schváleného systému, kontrola dle dohodnuté metody.
# Meze a rizika
Samotná kategorie C3 ani jedna tloušťka nepotvrzují životnost. Vnitřní prostory s kondenzací, chemické zatížení, ponoření a venkovní UV expozice se liší. Nedostatečné očištění svarů, ostřiny, slabá vrstva na hranách a příliš velká tloušťka mohou vést k předčasnému poškození. ISO 12944-5 má vymezený rozsah.
# Další informace
https://www.iso.org/standard/12944-5
https://www.iso.org/obp/ui?_escaped_fragment_=iso%3Astd%3Aiso%3A19840%3Aed-2%3Av1%3Aen");

        add("Povrchy", "Text · Příprava povrchu", @"Úprava podkladu odstraňuje nečistoty a vytváří podmínky potřebné pro přilnavost ochranného povlaku.
# Výběr postupu
Podle materiálu a nátěrového systému může zahrnovat odmaštění, mechanické čištění, tryskání, chemickou předúpravu, oplach nebo sušení. ISO 8501-1 umožňuje vizuální hodnocení stupně zarezavění a očištění oceli.
# Praktický příklad
Pro schválený protikorozní systém ocelového rámu je předepsaná příprava tryskáním na Sa 2½. Kromě vizuální čistoty kontrolor ověří dohodnutý profil povrchu, prach a případnou kontaminaci rozpustnými solemi.
# Meze a rizika
Stupeň viditelné čistoty sám o sobě neurčuje profil ani obsah oleje a solí. Stav oceli se může mezi tryskáním a lakováním zhoršit vlivem vlhkosti a času. Chemická předúprava a tryskání musí být kompatibilní s konkrétním materiálem a povlakem.
# Další informace
https://www.iso.org/standard/43426.html
https://www.powdercoating.org/page/FAQ");

        add("Povrchy", "Text · Žárový zinek", @"Při žárovém zinkování se výrobek ponoří do roztaveného zinku, který vytvoří ochranný kovový povlak.
# Co specifikuje norma
ISO 1461:2022 se vztahuje na zinkování příslušných hotových železných a ocelových výrobků ponorem. Pro některé výrobkové skupiny, například spojovací materiál nebo kontinuálně zinkované plechy, existují jiné specifikace.
# Praktický příklad
Svařovaný rám z uzavřených profilů má před zinkováním viditelné, průchodné odvzdušňovací a odtokové otvory. Jejich velikost a polohu dohodne konstruktér se zinkovnou podle orientace při ponoření, profilu a zesílení konstrukce.
# Meze a rizika
Uzavřené dutiny nebo kapalina uvězněná mezi styčnými plochami znamenají závažné nebezpečí. Vznik páry a tlaku může součást roztrhnout. Zinkování může způsobit deformace a nahromadění zinku v koutech. Po zinkování ověř povlak v předepsaných místech a funkční závity či dosedací rozměry.
# Další informace
https://www.iso.org/obp/ui?_escaped_fragment_=iso%3Astd%3Aiso%3A1461%3Aed-4%3Av1%3Aen
https://galvanizeit.org/design-and-fabrication/design-considerations/venting-and-drainage");

        add("Povrchy", "Text · Galvanický zinek", @"Galvanické zinkování vytváří elektrochemicky nanesenou ochrannou vrstvu zinku nebo vhodné zinkové slitiny.
# Jak specifikovat
Uveď podklad, povlakový systém, požadovanou minimální tloušťku a druh pasivace či utěsnění. ISO 19598 popisuje elektrolytické povlaky zinku a zinkových slitin s dodatečnou úpravou bez Cr(VI). Pozor, ISO 2081:2025 má rozsah zaměřený na systémy s Cr(VI).
# Praktický příklad
Ocelové držáky do vnitřního prostředí mají zinek v dohodnuté tloušťkové třídě a bezšestimocnou pasivaci. V kontrolním plánu se stanoví měřicí oblasti, přejímka povrchu a vhodná ochrana závitů.
# Meze a rizika
Elektrolytické procesy a moření mohou u citlivých vysokopevnostních ocelí vyvolat vodíkové zkřehnutí a opožděné lomy. Pro konkrétní pevnost, materiál a použití vyžádej vhodný kvalifikovaný systém a ověř požadavky na odvodíkování. Běžné předepsání tloušťky tuto otázku neřeší. Vrstva může zmenšit montážní vůli.
# Další informace
https://www.iso.org/obp/ui?_escaped_fragment_=iso%3Astd%3Aiso%3A19598%3Aed-1%3Av1%3Aen
https://www.iso.org/standard/88302.html");

        add("Povrchy", "Text · Elox", @"Anodická oxidace vytváří na hliníku povrchovou oxidickou vrstvu. Eloxování může přinést ochranu proti korozi, změnu vzhledu a podle procesu další vlastnosti.
# Co uvést
Stanov vhodnou slitinu a stav, typ povlaku, jeho tloušťku, vzhledovou oblast, odstín a požadavek na utěsnění vrstev. Pro dekorativní a ochranné anodické povlaky je vodítkem ISO 7599.
# Praktický příklad
Hliníkový ovládací panel má přírodní ochranný elox s ilustrativní tloušťkou 15 až 20 µm. Vnitřní vodivé kontakty se maskují, odstín pohledových ploch se porovnává se schváleným vzorkem ze stejné slitiny.
# Meze a rizika
Oxidická vrstva se tvoří částečně v původním materiálu a částečně nad jeho povrchem. Rozměrový nárůst proto závisí na procesu, což je důležité pro přesná uložení a závity. Různé slitiny a tepelné stavy mohou vykazovat různé odstíny. Tvrdý elox a zvláštní funkční povlaky vyžadují odpovídající specifikaci.
# Další informace
https://www.iso.org/standard/70156.html");

        add("Povrchy", "Text · Maskování", @"Maskování vymezuje části dílu, které se nemají opatřit danou povrchovou úpravou.
# Proč je to důležité
Dosedací plochy, vodivé kontakty, závity, přesná uložení, těsnicí plochy a místa potřebná k lepení mohou vyžadovat odlišný stav. Hranice ochrany musí být patrná z pohledu nebo detailu.
# Praktický příklad
Lakovaný držák má čepy a vnitřní závity M8 v označené oblasti bez laku. Dosedací plocha pod zemnicím bodem je maskovaná v rozsahu detailu A. Po aplikaci se ověří závit kalibrem, oblast zakrytí a případně elektrická spojitost.
# Meze a rizika
Nedefinovaný přechod může vytvořit výstupek, zaschlý okraj nebo přerušení ochrany. Odkrytý kov může korodovat, takže jeho následnou ochranu či montáž dohodni. Maskovací materiál a postup musí odolat podmínkám zvoleného chemického nebo tepelného procesu.
# Další informace
https://www.powdercoating.org/page/FAQ
https://www.iso.org/standard/70156.html");

        add("Povrchy", "Text · Konzervace", @"Konzervace chrání citlivý povrch dočasně během skladování, montáže a dopravy.
# Jak vybrat ochranu
Zvaž materiál, prostředí, předpokládanou dobu skladování, možnost kondenzace, balení a další výrobní krok. Dočasné oleje, ochranné fólie a obaly s inhibitory mají odlišné vlastnosti. Dodavatel potřebuje jasný požadavek na aplikaci a případné odstranění.
# Praktický příklad
Broušené ložiskové plochy hřídele se po kontrole ošetří dohodnutým snadno odstranitelným konzervačním přípravkem. Díl se zabalí do odpovídajícího ochranného obalu a před montáží se postupem dodavatele očistí.
# Meze a rizika
Některé zbytky konzervace zhoršují lepení, přilnavost laku, elektrický kontakt nebo čistotu mazacího systému. Dopravní obal může ochranu poškodit nebo zadržet vlhkost. Skutečná doba ochrany závisí na produktu, množství, obalu a podmínkách skladování.
# Další informace
https://www.fuchs.com/fr/en/products/product-program/metal-processing-lubricants/corrosion-1/
https://www.wedolit.com/applications/corrosion-protection");

        add("Odlitky", "Text · Tolerance odlitku", @"ISO 8062-3:2023 stanovuje všeobecné rozměrové a vybrané geometrické tolerance odlitků a stupně přídavků pro obrábění.
# Význam DCTG a GCTG
DCTG je stupeň rozměrových tolerancí odlitku. GCTG vyjadřuje stupeň geometrických tolerancí, pro vlastnosti pokryté normou. Absolutní přípustná odchylka závisí na konkrétní kótě, třídě a pravidlech dané normy.
# Praktický příklad
Pro těleso odlévané do písku může po ověření možností slévárny dokumentace pracovat s třídami například DCTG 10 a GCTG 6, zatímco plochy a rozhraní pro montáž dostanou vlastní kóty po obrábění.
# Meze a rizika
Příliš přísná třída zvyšuje nároky na formu a riziko zmetkovitosti. Norma nepokrývá všeobecně všechny druhy polohových, úhlových nebo geometrických tolerancí, ani nekótovaný 3D model sám o sobě. Urči dělicí rovinu, výjimky a stav, pro který tolerance platí. Kritická rozhraní specifikuj individuálně.
# Další informace
https://www.iso.org/standard/77952.html");

        add("Odlitky", "Text · Přídavky", @"Přídavek na obrábění definuje rezervu materiálu na odlitku, která se odebere při dokončování.
# Význam RMAG a RMA
RMAG je stupeň požadovaného přídavku a RMA jeho konkrétní hodnota podle použitelného rozměru a technologických pravidel. Správný přídavek umožňuje po tolerancích lití a případném posunutí dílu ve stroji obrobit celou funkční plochu.
# Praktický příklad
Příruba pouzdra s oboustranně obráběnými plochami má požadovanou rezervu místně na obou stranách. Pokud slévárna potvrdí vhodnost RMA 5 mm na příslušné ploše, nominální geometrii surového odlitku stanov konstruktér podle pravidel rezervy a tolerance. Zároveň určí upínací základny.
# Meze a rizika
Přídavek nelze libovolně zaměnit s přídavkem na smrštění modelu ani s úkosem. Malá rezerva může nechat na obrobku neobrobené ostrůvky a příliš velká zvyšuje hmotnost, čas a nástrojové opotřebení. Vhodnost ověř s konkrétní slévárnou a obráběním.
# Další informace
https://www.iso.org/standard/77952.html
https://www.sfsa.org/wp-content/uploads/2021/10/s3_old.pdf");

        add("Odlitky", "Text · Dělení", @"Dělicí plocha odděluje části formy. Úkosy mohou usnadnit vyjmutí modelu nebo hotového odlitku podle technologie.
# Proč je poloha důležitá
Dělení ovlivňuje toleranci rozměrů přes rozhraní formy, umístění otřepů, počet jader a složitost formy. Úkos vol podle délky vytažení, technologie a přístupnosti plochy.
# Praktický příklad
U pískového tělesa převodovky se dělicí rovina dohodne mimo kritickou těsnicí plochu. Detail A stanoví směr úkosu a jmenovitou geometrii. U přírub se ověří, že úkos spolu s tolerancí a přídavkem umožní potřebné obrábění.
# Meze a rizika
Příliš malý úkos může poškodit formu při vyjímání modelu. Příliš velký mění hmotnost, stěny a světlosti odlitku. Hodnoty z jedné technologie nepřenášej automaticky na jinou. Dohodni, zda model již obsahuje úkosy a jak se tolerují rozměry kolem dělení.
# Další informace
https://www.sfsa.org/wp-content/uploads/2021/10/s3_old.pdf
https://stpaulfoundry.com/DesignGuide/draft.aspx");

        add("Odlitky", "Text · Čištění", @"Čištění odlitku zahrnuje odstranění zbytků formovacího materiálu, vtoků, nálitků a nadbytečného kovu.
# Jak vymezit požadavek
Způsob dělení a zabroušení se volí podle materiálu a slévárenské technologie. Urči oblasti, kde zbytky vtoků a otřepů vadí funkci, a přípustný výstupek nebo lokální geometrickou odchylku po dokončení.
# Praktický příklad
Na litinové konzole se odstraní zbytky vtoků i dělicí otřepy. Plocha pod montážní podložkou musí zůstat bez zbytků, které by překážely dosednutí. Dovolená odchylka po broušení je určena výkresem nebo kontrolním plánem.
# Meze a rizika
Při nešetrném oddělení nálitku může vzniknout trhlina, vrub či lokální úbytek materiálu. Broušení nesmí bez schválení poškodit tloušťku stěny. Čistý pohledový povrch sám nevylučuje vnitřní vady. U obtížně přístupných dutin ověř požadovaný stav vhodnou kontrolou.
# Další informace
https://www.energy.gov/sites/default/files/2013/11/f4/profile_0.pdf
https://www.reliance-foundry.com/blog/castings-shakeout");

        add("Odlitky", "Text · Vady", @"Předpis přípustnosti vad určuje, které odchylky materiálové celistvosti jsou přijatelné ve stanovených oblastech odlitku.
# Jak volit kontrolu
Vizuální a rozměrová kontrola pomáhají hodnotit povrch a tvar. Kapilární zkouška odhaluje vady otevřené k povrchu a magnetická zkouška je vhodná pro příslušné feromagnetické materiály. Ultrazvukové a radiografické postupy mohou zjišťovat vnitřní necelistvosti. Úspěšnost každé metody závisí na materiálu, oblasti, geometrii a druhu vady.
# Praktický příklad
U nosného odlitku se oddělí zóna silně zatíženého rádiusu, montážní oblast a méně zatížené plochy. Každá zóna dostane konkrétní metodu, rozsah, kvalifikaci kontroly a přejímací úroveň podle dohodnutého předpisu.
# Meze a rizika
Požadavek bez vad bez metody a mezní úrovně je obtížně vyhodnotitelný. Pórovitost, staženiny a trhliny mají různý význam pro pevnost, únavu a těsnost. Oprava svařováním nebo impregnací smí proběhnout pouze podle příslušného schváleného postupu včetně případné opakované kontroly.
# Další informace
https://www.sfsa.org/subject-areas/education/information-for-casting-designers/non-destructive-testing/
https://doi.org/10.31399/asm.tb.imub.t53720293");
    }
}
}
