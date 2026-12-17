using System;
namespace AvInv {

internal static class WeldGuide
{
    internal static void Load(Action<string, string, string> add)
    {
        add("Svařence", "Značka svaru", @"Značka svaru překládá konstrukční požadavek na svarový spoj do jednoznačné grafické informace pro výrobu a kontrolu.

# Jak se čte
Šipka označuje místo spoje. Na referenční čáře leží základní symbol, rozměry a případné doplňující značky. ISO 2553 rozlišuje systém A s dvojicí referenčních čar a systém B s jedinou čarou. U každého se následně určuje strana svaru podle jeho pravidel. Doplňující údaje mohou vymezit svar po obvodu, montážní svar, úpravu tvaru a odkaz na postup svařování.

# Koutový svar
Rozměr a vyjadřuje jmenovitou tloušťku hrdla a z délku odvěsny. Pro ideální rovnostranný pravoúhlý kout bez navýšení průvaru platí a = z/√2. Například z 6 mm odpovídá teoretickému a přibližně 4,24 mm. Skutečná účinná tloušťka závisí na provedení, průvaru a pravidlech návrhového předpisu.

# Délka, přerušení a úpravy
Při přerušovaných svarech vymez počet, délku úseků a mezery podle ISO 2553. Těsnicí spoj může vyžadovat souvislý svar. Svar z obou stran může mít různé rozměry nebo uspořádání. Pokud je předepsán výsledek zabroušení, vyznač jej graficky a stanov podmínky povrchu.

# Příklad pro výkres
Plech přivařený k základně pomocí koutového svaru může mít značku a4 s délkou 80 mm a umístěním na straně šipky. Hodnoty jsou pouze ukázkou zápisu. Velikost musí vycházet z návrhu spoje, provozního zatížení, únavy a technologické proveditelnosti.

# Odborné podklady
ISO 2553:2019
https://www.iso.org/standard/72740.html");

        add("Svařence", "Metoda svařování", @"Číslo svařovací metody dle ISO 4063 označuje technologii spojování a usnadňuje její jednoznačnou identifikaci v mezinárodní dokumentaci.

# Běžné procesy
111 ruční obloukové svařování obalenou elektrodou, 121 svařování pod tavidlem s plným drátem, 131 MIG plným drátem v inertním plynu, 135 MAG plným drátem v aktivním plynu, 136 MAG s tavidlovým trubičkovým drátem a 138 MAG s kovovým trubičkovým drátem. Dále 141 TIG s plným přídavným materiálem, 21 odporové bodové svařování a 311 svařování kyslíko-acetylenovým plamenem.

# Proč proces stanovovat
Výběr ovlivňuje vnesené teplo, mechanické vlastnosti spoje, průvar, vznik vad, přístup, produktivitu, cenu, deformace a způsob kontroly. Na sériovém rámu může být vhodný jiný proces než při opravě nepřístupné konstrukce. Materiál, požadovaná jakost, schválený WPS a možnosti pracoviště jsou pro rozhodnutí určující.

# Příklad
Poznámka Metoda 135 dle ISO 4063 může identifikovat proces pro výrobu ocelového rámu. Připoj samostatný požadavek na konkrétní WPS, pokud jej dokumentace vyžaduje. Náhrada procesem 138 může přinést změny v oblasti kvalifikace a kontroly.

# Odborné podklady
ISO 4063:2023
https://www.iso.org/standard/75108.html
TWI, klasifikace metod
https://www.twi-global.com/technical-knowledge/job-knowledge/welding-and-joining-process-classification-001");

        add("Svařence", "Obecné tolerance svařence", @"Obecné tolerance zjednodušují výkres svařence tam, kde jednotlivé rozměry a geometrické vlastnosti nepotřebují vlastní předpis. ISO 13920 se používá pro příslušné svařované celky.

# Třídy a rozsah
Třídy A až D patří délkovým a úhlovým rozměrům. Třídy E až H patří přímosti, rovinnosti a rovnoběžnosti v rozsahu normy. Přesná mez závisí na zvolené třídě, posuzovaném rozměru a příslušné tabulce. Třídy se volí samostatně podle funkce a způsobilosti výroby.

# Výrobní stav
Během svařování vedou lokální ohřev a smrštění k úhlovým deformacím, průhybu a změnám délky. Výsledek závisí na uspořádání spoje, pořadí svarů, upnutí a vneseném teple. Uveď, jestli se tolerance posuzují po svaření, po rovnání, nebo v konečném stavu. Funkční plochy po obrábění mohou vyžadovat výrazně odlišné meze.

# Příklad
Pro svařený rám může výkres po ověření výroby obsahovat ISO 13920 BF pro určený výrobní stav. Přesnou polohu ložiskových uložení a rovnoběžnost frézovaných dosedacích ploch stanov individuálně.

# Kontrola
Před měřením zajisti definované uložení a měřicí podmínky vhodné pro rozměr a tuhost výrobku. Zbytečně přísná obecná třída může zvýšit potřebu rovnání nebo obrábění.

# Odborný podklad
ISO 13920:2023
https://www.iso.org/standard/86032.html");

        add("Svařence", "Značky svarů a WPS", @"Grafická značka svaru popisuje požadovaný spoj. WPS (Welding Procedure Specification) je související výrobní postup, podle kterého se svařování provádí.

# Značka a dokumentace
Na výkrese označ místo a geometrii svaru, případně velikost, délku, umístění a další požadavky. Používej zvolený systém ISO 2553 konzistentně. Označ skupiny svarů, pokud jejich výrobní podmínky vyžadují různé postupy.

# Obsah WPS
Postup stanovuje důležité proměnné, například základní a přídavný materiál, tloušťku, typ spoje, metodu, polohu, ochranný plyn, elektrické parametry, případné teploty, pořadí a další technologické podmínky. Kvalifikace postupu posuzuje jeho použitelnost v určeném rozsahu. Záznam o kvalifikaci se označuje WPQR. Proces kvalifikace určuje příslušná norma a požadavky zakázky.

# Praktický příklad
Svary S1 až S4 dle WPS-01 rev. B. Svary S5 a S6 dle WPS-02 rev. A. Takový předpis umožňuje dohledání výroby i případnou revizi. Platnost WPS ověř před výrobou, zejména při změně materiálu, tloušťky, procesu a polohy.

# Podklady
ISO 2553:2019
https://www.iso.org/standard/72740.html
ISO 15609-1:2019
https://www.iso.org/standard/75556.html
ISO 15614-1:2017, kvalifikace svařování ocelí a příslušných slitin niklu
https://www.iso.org/standard/51792.html");

        add("Svařence", "Kvalita a vizuální kontrola", @"Požadovaná úroveň kvality určuje přijatelnost příslušných nedokonalostí svaru. Vizuální zkoušení popisuje způsob jejich zjišťování na přístupném povrchu.

# Volba normy
ISO 5817:2023 stanovuje stupně kvality pro vymezené tavně svařované spoje u oceli, niklu a titanu a jejich slitin. ISO 10042:2018 se používá pro příslušné obloukově svařované spoje hliníku a jeho slitin. Rozsah normy a materiál je nutné ověřit. Úrovně B, C a D představují různé požadavky na přípustné nedokonalosti, nejpřísnější je obecně B.

# Provedení kontroly
ISO 17637 popisuje vizuální zkoušení svarů a může sloužit i ke kontrole spoje před svařením. Sleduje se například tvar a rozměr svaru, příprava spoje, zjevné trhliny a povrchové vady. Hodnocení výsledků vyžaduje správně stanovená kritéria přijatelnosti a vhodné podmínky kontroly.

# Praktický příklad
Předepisuje-li projekt pro svary S1–S3 konkrétní stupeň kvality C a 100% vizuální kontrolu, kontrolní protokol uvede identifikaci spojů, zjištění, rozhodnutí a odpovídající kritéria. Při důležité vnitřní celistvosti může být potřebná další metoda NDT podle schváleného kontrolního plánu.

# Podklady
https://www.iso.org/standard/80209.html
https://www.iso.org/standard/70566.html
https://www.iso.org/standard/67259.html
https://www.iso.org/standard/85705.html");

        add("Svařence", "Text · Značky", @"Používej normové grafické značky svarů, které jednoznačně odkazují na spoj a obsahují předepsané informace.

# Systémy značení
ISO 2553 rozlišuje systém A se souvislou a čárkovanou referenční čárou a systém B s jednou referenční čárou. Oba mají vlastní pravidla pro stranu svaru. Značka svaru zobrazuje typ spoje, velikost, délku a případně požadavky na svar po obvodu, montážní svar či povrch.

# Příklad
U koutového svaru může rozměr a4 znamenat požadované hrdlo 4 mm. U ideální geometrie rovnostranného pravoúhlého koutu odpovídá přibližně odvěsně z5,66. Zvolení a či z vychází z konstrukčního záměru a schváleného návrhu.

# Na co dát pozor
Zkontroluj směr šipky a místo jejího ukončení. Text o značení dle ISO 2553 doplň samotnými značkami v pohledech. U svárů s různými rozměry vyznač jejich rozsahy samostatně.

# Podklad
https://www.iso.org/standard/72740.html");

        add("Svařence", "Text · Postup", @"Výkresový odkaz na WPS spojuje požadavek konstruktéra s řízeným svařovacím postupem.

# Rozsah WPS
Mezi parametry patří materiály a tloušťky, geometrie spoje, metoda svařování, přídavný materiál, ochranná atmosféra, poloha, nastavení zařízení, předehřev, mezivrstvová teplota a další požadavky podle daného procesu. Výrobce musí mít postup dostupný a schválený v rozsahu vyžadovaném zakázkou.

# Kvalifikace
Řada ISO 15607 popisuje rámec specifikace a kvalifikace. ISO 15609-1 stanoví obsah WPS pro obloukové svařování. ISO 15614-1 upravuje kvalifikaci zkouškou pro příslušné oceli a slitiny niklu. Pro hliník platí odpovídající samostatná část. Způsobilost svářeče se posuzuje podle použitelných kvalifikačních pravidel.

# Příklad
Svařovat dle WPS-07 rev. C. V dokumentaci musí být zřejmé, že WPS-07 rev. C skutečně odpovídá spojům uvedeným ve výkresu. Po změně výrobních podmínek posuď platnost dokumentů.

# Podklady
https://www.iso.org/standard/75556.html
https://www.iso.org/standard/51792.html");

        add("Svařence", "Text · TIG", @"TIG s plným přídavným materiálem se označuje číslem 141 podle ISO 4063. Vhodně se využívá tam, kde je důležitá přesná kontrola tepla a tavné lázně.

# Princip
Elektrický oblouk vychází z netavící se wolframové elektrody. Oblouk a lázeň jsou chráněny inertní atmosférou, obvykle argonem nebo směsí argonu a helia. Přídavný materiál se dodává odděleně. Svařování TIG bez přídavného materiálu používá jiné označení podle ISO 4063.

# Použití
Nerezové potrubí a tenké plechy, kořenové vrstvy svaru, hliníkové konstrukce a jiné aplikace s náročným řízením svarové lázně. Pomalá rychlost ukládání kovu může být nevýhodou při vyplňování velkých objemů svaru.

# Limity a rizika
Požaduj správné nastavení proudu, polarity a plynu podle WPS. U kořene nerezového svaru může být nutné chránit druhou stranu spoje vhodným plynem. Kontaminace elektrody, nečistoty nebo nedostatečná plynová ochrana mohou způsobit vady. Rizikem je UV záření, elektrický proud a vznik ozonu i při relativně malé viditelné kouřivosti.

# Příklad
Proces 141 pro kořen nerezové trubky s použitelným WPS, zatímco výplňové vrstvy mohou používat jiný kvalifikovaný postup.

# Podklady
https://www.iso.org/standard/75108.html
https://www.twi-global.com/technical-knowledge/job-knowledge/tungsten-inert-gas-tig-or-gta-welding-006
https://www.hse.gov.uk/welding/welding-controls.htm");

        add("Svařence", "Text · MAG", @"MAG znamená svařování tavící se elektrodou v aktivním ochranném plynu. Nejběžnější varianta s plným drátem má dle ISO 4063 číslo 135.

# Jak funguje
Podavač vede drát svařovacím hořákem do oblasti oblouku a plyn chrání proces od okolní atmosféry. Aktivní složka plynu, například CO₂ nebo O₂, ovlivňuje chování oblouku, smáčení svarové lázně a metalurgii. Běžným použitím jsou nelegované oceli. Zvol směs dle materiálu a WPS, nikoli pouze podle dostupnosti plynové láhve.

# Přenos kovu a použití
Zkratový, kapkový, sprchový a řízený pulzní přenos mají různé rozsahy použití. Zkratový přenos umožňuje nižší průměrný výkon, ale při nevhodném nastavení hrozí neprovaření. Sprchový využívá příslušnou směs plynu a vyšší proud. Pulzní má širší možnosti řízení vneseného tepla. Svařovací postup stanoví konkrétní oblast parametrů.

# Výhody a omezení
MAG je vhodný pro výrobu ocelových rámů, držáků i automatizaci. Produktivitu omezuje dostupnost spoje, poloha, příprava a plynová ochrana. Změny směsi, drátu nebo přenosu ovlivňují svařovací výsledek a musí se posoudit v rámci kvalifikace. Trubičkové dráty s tavidlovou a kovovou náplní mají čísla 136 a 138.

# Příklad a rizika
U série ocelových držáků s opakujícími se koutovými svary může proces 135 zkrátit čas práce. Svar musí přesto splnit průvar, velikost, jakost a kontrolu. Používej účinné odsávání, vhodnou ochranu zraku a kůže a řízená protipožární opatření.

# Podklady
https://www.iso.org/standard/75108.html
https://www.iso.org/standard/39569.html
https://www.twi-global.com/technical-knowledge/faqs/faq-what-is-mig-mag-welding
https://www.hse.gov.uk/welding/protect-your-workers/avoid-reduce-exposure.htm");

        add("Svařence", "Text · Jiná metoda", @"ISO 4063 používá číselné označení procesů, aby pojmenování technologie zůstalo jednoznačné napříč jazyky a dokumenty.

# Použití
Vyhledej skutečný proces a přesnou variantu v platné edici normy. Číslo 131 znamená MIG s plným drátem, 135 MAG s plným drátem a 138 MAG s kovovou náplní. 21 označuje odporové bodové svařování a 311 kyslíko-acetylenové svařování.

# Proč záleží na přesnosti
Konkrétní varianty mají jiné přídavné materiály, povahu ochranného prostředí, výkonnost a omezení. Číselný údaj je základem volby technologie, k dokonalému výstupu potřebuje navazující specifikaci spoje a výrobní postup.

# Příklad
Metoda 121 dle ISO 4063 pro stanovené dlouhé svarové spoje s odpovídajícím WPS pod tavidlem.

# Podklad
https://www.iso.org/standard/75108.html");

        add("Svařence", "Text · Kvalita", @"Stupeň kvality podle ISO 5817 stanoví soubor požadavků na přípustné nedokonalosti v příslušných tavně svařovaných spojích.

# Jak volit stupeň
Úrovně B, C a D mají různou přísnost pro druhy nedokonalostí zahrnuté v normě. Úroveň B má obecně nejpřísnější meze. Volbu odvoď z výpočtu, provozního zatížení, důsledků poruchy, konstrukčního předpisu a zajištění kvality. U únavově namáhaných dílů často rozhodují další specifická pravidla.

# Praktický dopad
Přísnější požadavky mohou vyžadovat změny přípravy svaru, procesu, kvalifikace, četnosti kontroly nebo oprav. Kritický svar může potřebovat odlišnou úroveň než vedlejší nekritický spoj. Zvláště označ, které svary předpis zahrnuje.

# Příklad
Svary S1 a S2, stupeň C dle ISO 5817:2023. Uvedená úroveň je jen příkladem zápisu. Předepsaná jakost musí vycházet ze skutečného návrhu. Pro příslušné hliníkové spoje posuď ISO 10042.

# Podklady
https://www.iso.org/standard/80209.html
https://www.iso.org/standard/70566.html");

        add("Svařence", "Text · Tolerance", @"Obecné tolerance svařence podle ISO 13920 stanovují přípustné rozměrové a vybrané geometrické odchylky především pro požadavky bez individuální specifikace.

# Jak se zapisují
Třídu délkových a úhlových rozměrů (A až D) kombinuješ s třídou přímosti, rovinnosti a rovnoběžnosti (E až H), pokud požaduješ obě oblasti v jejich příslušném rozsahu. Mez odchylky určíš v normě podle rozměru a požadavku.

# Souvislost s výrobou
Při svařování vznikají deformace z nerovnoměrného ohřevu a smrštění. Dosažitelné tolerance závisejí na tuhosti, upnutí, pořadí svařování, přístupu a způsobu rovnání. Přísná tolerance na obrobenou plochu nemusí být dosažitelná ve stavu po svaření.

# Příklad
ISO 13920 BF, stav po svaření a rovnání. Funkční plochy s přesnějším rozměrem mají v pohledech vlastní předpis. Třídy stanov podle funkce a ověřené způsobilosti dílny.

# Podklad
https://www.iso.org/standard/86032.html");

        add("Svařence", "Text · Vizuální kontrola", @"VT je vizuální zkoušení přístupných částí svarového spoje. ISO 17637 popisuje pravidla zkoušení příslušných tavných svarů v kovech.

# Co se kontroluje
Podle kontrolního plánu je možné zkoumat přípravu spoje před svařením, provedení práce a konečný povrch. Po svaření se posuzují například viditelné trhliny, rozměry svaru, tvar, zápaly, přetečení a povrchová pórovitost. Vhodná je dobrá viditelnost, dostupnost, patřičná měřidla a kvalifikované provedení.

# Limity
Vizuální zkoušení má přístup k viditelnému povrchu. Pro požadavky na vnitřní celistvost se zvažují vhodné další metody. Normu samotného zkoušení doplň kritérii přijatelnosti a skutečným rozsahem.

# Příklad
Vizuální kontrola svarů S1–S5 v rozsahu 100 % dle ISO 17637, hodnocení podle stanoveného předpisu a příslušné úrovně kvality. Výsledek zaznamenej do kontrolního protokolu.

# Podklady
https://www.iso.org/standard/67259.html
https://www.iso.org/standard/85705.html");

        add("Svařence", "Text · NDT", @"Nedestruktivní zkoušení (NDT) vyhledává příslušné nedokonalosti nebo ověřuje vlastnosti, aniž by bylo nutné zkoušený výrobek zničit.

# Výběr metody
VT hodnotí přístupný povrch. PT používá kapilární princip k odhalení vad s otevřením na povrch neporézního materiálu. MT hledá příslušné povrchové a těsně podpovrchové vady u feromagnetických materiálů. UT využívá ultrazvuk pro detekci vhodně orientovaných vnitřních nedokonalostí. RT používá radiografii, která je vhodná pro některé objemové vady. Konkrétní schopnost detekce závisí na geometrii, přístupu, tloušťce, materiálu a použité technice.

# Rozsah a hodnocení
ISO 17635:2025 slouží k výběru postupů pro svary kovových materiálů. Rozsah urči podle funkce, provozních důsledků a závazných požadavků. Úrovně přijatelnosti jednotlivých zkušebních metod se volí podle vhodných norem a projektu. Nelze je jednoduše zaměnit se stupni kvality dle ISO 5817.

# Příklad
Na mapě svarů vyznač, které spoje mají VT a které následně UT. Na výkrese uveď odkaz na plán kontrol a příslušná kritéria. Protokol umožní dohledat místo zkoušení, výsledek a případnou opravu včetně opakované kontroly.

# Rizika
RT vyžaduje odborné zajištění ochrany před ionizujícím zářením. Chemické prostředky PT a postupy spojené s přípravou povrchu musí mít vlastní bezpečnostní podmínky.

# Podklady
https://www.iso.org/standard/85705.html
https://www.iso.org/standard/67259.html");

        add("Svařence", "Text · Čištění", @"Očištění svarů po svaření pomáhá zajistit kontrolovatelnost povrchu, správnou montáž a připravenost k následné povrchové úpravě.

# Co odstranit
Strusku z vhodných procesů odstraň také před další vrstvou svaru. Rozstřik může vadit kontrole, bezpečné manipulaci, pohybu součástí nebo nátěru. U korozivzdorných ocelí může být potřebná vhodná úprava teplotního zabarvení a ochrana před kontaminací běžnou ocelí.

# Praktický příklad
U ocelového rámu určeného k lakování odstraň rozstřik a zbytky strusky v předepsaném rozsahu. Stav před nátěrem kontroluj podle technologického plánu. U nerezové konstrukce používej prostředky a nástroje schválené pro příslušný materiál.

# Rizika
Broušení vytváří prach, jiskry a riziko odletujících částic. Nevhodné chemické čištění, například některé mořicí pasty, může být mimořádně nebezpečné. Předepsaný postup, bezpečnostní list, kvalifikované pracoviště a potřebná ochrana jsou nezbytné.

# Oprava vady
Odstranění nečistot neřeší samo o sobě trhlinu nebo nedostatečné provaření. Zjištěnou vadu vyřeš podle schváleného opravného postupu a následné kontroly.

# Podklady
https://www.hse.gov.uk/Welding/post-weld-cleaning.htm
https://www.hse.gov.uk/welding/welding-controls.htm");

        add("Svařence", "Text · Zabroušení", @"Předepsané zabroušení mění výsledný povrch nebo geometrii svaru. Může pomoci při montáži, povrchové úpravě nebo ovlivnit únavové chování.

# Rozliš účel
Zabroušení do roviny s přilehlým materiálem se používá u určitých tupých spojů, jestliže je to vyžadováno jejich funkcí. Úprava přechodu u paty svaru může snížit místní koncentraci napětí při správně navrženém a kvalifikovaném postupu. Oba úkony mají rozdílné cíle a podmínky.

# Co kontrolovat
Zachovej požadovaný průřez nosného spoje, základní materiál a předepsanou geometrii. Neřízené broušení může odstranit příliš mnoho materiálu, vytvořit vrub, zanechat stopy orientované nepříznivě vzhledem k zatížení nebo zakrýt vadu. Po dokončení stav zkontroluj podle stanoveného postupu.

# Příklad
Svary S1 a S2 zabrousit do roviny pouze v detailu A, při zachování předepsaného průřezu. Vymez oblast, požadovaný výsledný tvar i kontrolní podmínky. Únavovou výhodu posuď podle příslušného návrhového předpisu.

# Podklady
https://www.iso.org/standard/72740.html
https://www.twi-global.com/technical-knowledge/faqs/faq-are-there-any-methods-of-improving-the-fatigue-strength-of-welded-joints");

        add("Svařence", "MIG", @"MIG (Metal Inert Gas) je obloukové svařování tavící se drátovou elektrodou v inertním ochranném plynu. Číslo 131 podle ISO 4063 označuje variantu s plným drátem. Často se používá pro hliník a jeho slitiny i pro další vhodné neželezné materiály.

# MIG versus MAG
Obě technologie mají podobné vybavení. U MIG je ochranná atmosféra inertní, typicky argon nebo směs argonu a helia. U MAG je atmosféra metalurgicky aktivní, například směs Ar/CO₂ nebo CO₂. Rozdíl ovlivňuje chemii lázně, tvar a stabilitu oblouku, přenos kovu, průvar a vlastnosti svaru. Pro běžnou nelegovanou ocel je častější proces MAG 135. Označení stroje MIG/MAG nepostačuje k určení konkrétní metody.

# Princip hořáku a zdroje
Drát z cívky podávají kladky přes vodicí vložku do kontaktní špičky. Kontaktní špička přenáší svařovací proud do drátu a plynová hubice vytváří ochrannou atmosféru. Drát taje v elektrickém oblouku a doplňuje kov tavné lázně. Typický zdroj s přibližně konstantním napětím reaguje na kolísání délky oblouku. V nastaveném pracovním rozsahu rychlost podávání drátu významně souvisí se svařovacím proudem a napětí s délkou oblouku. Na tvar svaru má dopad rychlost posuvu hořáku, jeho geometrie vůči spoji, délka volného drátu, plynová ochrana a provedení spoje.

# Typy přenosu kovu
Zkratový přenos probíhá opakovaným kontaktem drátu s lázní. Může vyhovovat menšímu tepelnému příkonu, ale nesprávná kombinace parametrů může způsobovat rozstřik a nespojitost natavení. Kapkový přenos pracuje s většími kapkami a může být nestabilní. Sprchový přenos využívá účinný přenos malých kapek bez opakovaných zkratů, ovšem vyžaduje vhodný plyn, proud a podmínky. Pulzní režim využívá krátkých proudových špiček, které umožňují řízené oddělování kapek s nižším průměrným proudem. Výhody závisí na materiálu, drátu, plynu a dostupném řízení zdroje. Sprchový a pulzní režim jsou běžnou volbou například pro kvalitní svařování hliníku v odpovídajících rozsazích.

# Hliník a jeho specifika
Oxidická vrstva hliníku má odlišné tavné vlastnosti od základního materiálu a povrchová vlhkost, mastnota i jiné nečistoty mohou přispívat k pórovitosti. Hliníkové slitiny vedou značné množství tepla do okolí a při svařování se roztahují a smršťují. U některých slitin je riziko trhlin za tuhnutí nebo změn mechanických vlastností v tepelně ovlivněné oblasti. Použij přídavný drát vhodný ke konkrétní slitině a provozní funkci. Přípravu povrchu, skladování drátu a plynové podmínky definuj v postupu.

Měkký hliníkový drát vyžaduje vhodné podávací zařízení a vedení. U delšího vedení se často volí tažně-tlačné zařízení nebo cívka v hořáku. Nepravidelný posuv může zhoršit stabilitu oblouku a ochranu lázně. Při změně slitiny drátu je třeba znovu posoudit svařitelnost, požadované vlastnosti a platnost WPS.

# Vnesené teplo a rozměrové důsledky
Při orientačním porovnání ustálených procesů lze energii oblouku na jednotku délky vypočítat jako E = U × I × 60 / (1000 × v), kde U je napětí ve V, I proud v A a v rychlost v mm/min. Při 20 V, 150 A a 300 mm/min vychází E = 0,60 kJ/mm. Jde o výpočetní ukázku, ne o doporučené nastavení. Pro odhad vneseného tepla zohledni účinnost procesu podle použitého předpisu. U pulzního řízení je důležité použít vhodný způsob stanovení energie podle charakteru průběhu proudu a napětí.

Vnesené teplo ovlivňuje deformace spoje, průběh tvrdosti, mikrostrukturu i rychlost chladnutí. Pro nosné hliníkové díly může být nutné do výpočtu zahrnout snížené vlastnosti tepelně ovlivněné oblasti. Pevnost základní slitiny v dodacím stavu není automaticky pevností svaru nebo celé sestavy.

# Navrhování spoje a kontrola
Urči vhodný typ spoje, přístup hořáku, prostor pro vedení svářeče nebo robota, přípravu hran, sestavení, ochranu lázně a způsob kontroly. Pro koutový svar stanov skutečný účinný průřez podle zatížení. U kritických spojů musí kontrolní plán pokrýt relevantní povrchové nebo vnitřní nedokonalosti.

Příkladem vady je pórovitost vznikající vlivem kontaminace, nevhodné plynové atmosféry či kolísání posuvu. Dalším rizikem je nedostatečné natavení, nadměrné vyboulení nebo zápaly a trhliny. Zjištěná vada se řeší kvalifikovaným opravným postupem, nikoli změnou nastavení bez posouzení. Pro příslušné hliníkové obloukové svary je jedním z podkladů kvality ISO 10042.

# Praktický příklad
Hliníkový profil připojený k plechu může vyžadovat proces 131, přídavný drát posouzený pro danou slitinu, definovanou geometrii svaru a řízení velikosti tavné lázně. Zvol ověřený WPS pro skutečnou tloušťku, typ spoje a polohu. Nejprve ověř funkci a rozměrové důsledky na reprezentativním dílu či při kvalifikaci. Pro změnu na pulzní režim se posuzuje její dopad na výrobní postup.

# Bezpečnost
Hrozí expozice svařovacím aerosolům a plynům, UV záření, popálení, elektrický úraz a požár. Inertní ochranný plyn může vytěsňovat kyslík na špatně větraných místech. Zajisti posouzení rizik, účinné odsávání, ochranu zraku, pokožky, dýchacích cest podle podmínek práce a bezpečné zacházení s tlakovými láhvemi. Ani nevýrazný kouř neznamená nulovou expozici.

# Podklady a další čtení
ISO 4063, čísla procesů
https://www.iso.org/standard/75108.html
ISO 14175, klasifikace ochranných plynů
https://www.iso.org/standard/39569.html
TWI, MIG a MAG
https://www.twi-global.com/technical-knowledge/faqs/faq-what-is-mig-mag-welding
TWI, charakteristika a použití MIG
https://www.twi-global.com/technical-knowledge/job-knowledge/mig-welding-004
TWI, zdroje, podávání drátu a nastavení
https://www.twi-global.com/technical-knowledge/job-knowledge/equipment-for-mig-welding-015
TWI, pulzní MIG/MAG
https://www.twi-global.com/technical-knowledge/faqs/faq-what-is-pulsed-mig-mag-welding-and-what-are-its-advantages-over-conventional-mig-mag-processes
TWI, energie oblouku a vnesené teplo
https://www.twi-global.com/technical-knowledge/faqs/faq-what-is-the-difference-between-heat-input-and-arc-energy
TWI, svařitelnost hliníku
https://www.twi-global.com/technical-knowledge/job-knowledge/weldability-of-materials-aluminium-alloys-021
TWI, pórovitost hliníkových svarů
https://www.twi-global.com/technical-knowledge/faqs/faq-i-keep-getting-porosity-when-welding-aluminium-any-advice
ISO 10042, úrovně kvality
https://www.iso.org/standard/70566.html
HSE, řízení rizik
https://www.hse.gov.uk/welding/welding-controls.htm");

        add("Svařence", "111", @"Ruční obloukové svařování obalenou elektrodou (MMA, SMAW) má číslo 111 dle ISO 4063. Pro svou jednoduchou přenosnost je vhodné například při určitých montážích, opravách a kusové výrobě.

# Princip
Oblouk se udržuje mezi kovovým jádrem elektrody a svařovaným dílem. Jádro se taví a přechází do svaru. Obal se rozkládá, přispívá k ochraně tavné lázně, stabilitě oblouku, metalurgii svaru a vytváří strusku. Výrobce určuje vhodný proud, polaritu, polohu, skladování a podmínky používání konkrétní elektrody.

# Druhy elektrod a omezení
Rutilové elektrody mívají příznivé pracovní vlastnosti a snadné odstraňování strusky. Bazické elektrody lze používat tam, kde jsou žádoucí vhodné mechanické vlastnosti a nízký difuzní vodík, ale musí být správně skladované a používané. Potřeba předehřevu vychází z materiálu, tloušťky, sevření, vneseného tepla a požadovaného režimu. Nedostatečné řízení vodíku může přispívat ke zpožděnému vzniku trhlin.

# Výhody a nevýhody
Elektrodový proces nevyžaduje ochrannou plynovou lahev a zařízení bývá mobilní. Práce je přerušována výměnou elektrody a odstraněním strusky. Produktivita bývá nižší než u mechanizovaného podávání drátu. Hrozí například vměstky strusky při vícevrstvém svařování, vady v místech navazování a značná expozice dýmům.

# Příklad
Montáž ocelového pomocného rámu na místě, kde není vhodné používat plynovou ochranu. Vyber konkrétní elektrodu dle ověřeného WPS, proveď potřebnou kontrolu a bezpečně odstraň strusku před navazující vrstvou. Použij odpovídající ochranu proti dýmům, oblouku a požáru.

# Podklady
https://www.iso.org/standard/75108.html
https://www.twi-global.com/technical-knowledge/job-knowledge/the-manual-metal-arc-process-mma-welding-002
https://www.twi-global.com/technical-knowledge/job-knowledge/defects-hydrogen-cracks-in-steels-prevention-and-best-practice-046
https://www.hse.gov.uk/welding/welding-controls.htm");

        add("Svařence", "136", @"Proces 136 je MAG svařování trubičkovým drátem s tavidlovou náplní a aktivním ochranným plynem. Patří k procesům označovaným jako gas-shielded FCAW.

# Princip
Trubičkový drát obsahuje složky, které ovlivňují stabilitu oblouku, metalurgii a tvorbu strusky. Externí ochranný plyn nadále chrání oblast oblouku a lázně. Proces 136 vyžaduje odpovídající plynovou ochranu. Samoochranné svařování vhodným drátem bez externího plynu je jiná procesní varianta.

# Využití
Lze dosahovat vysoké rychlosti ukládání svarového kovu u vhodných materiálů, poloh a tlouštěk. Některé dráty mají tavidla a struskové vlastnosti vhodné pro práci v polohách. Konkrétní typ drátu, ochranný plyn, proud a podávací systém vycházejí z WPS a dokumentace výrobce.

# Limity a vady
Strusku odstraň před další vrstvou. Nepříznivé nastavení může přispívat k uzavření strusky ve svaru, nedostatečnému natavení, pórovitosti nebo změnám geometrie. U trubičkových drátů kontroluj kompatibilitu podávacích kladek a vedení. Důležité je vhodné skladování pro řízení vodíku v materiálu.

# Příklad a bezpečnost
Větší svarové spoje na ocelové konstrukci, kde vhodný proces 136 umožní vyšší produktivitu. Před nasazením musí být ověřeny mechanické vlastnosti, postup, poloha, kontrola a přístup pro odstranění strusky. Výrazná tvorba svařovacích aerosolů vyžaduje efektivní řízení expozice.

# Podklady
https://www.iso.org/standard/75108.html
https://www.twi-global.com/technical-knowledge/faqs/flux-cored-arc-welding-fcaw
https://www.twi-global.com/technical-knowledge/job-knowledge/welding-consumables-part-4-085
https://www.hse.gov.uk/welding/protect-your-workers/avoid-reduce-exposure.htm");

        add("Svařence", "138", @"Proces 138 je MAG svařování trubičkovým drátem s převážně kovovou náplní v aktivním ochranném plynu. Je známý také jako MCAW.

# Rozdíl od 135 a 136
Proces 135 používá plný drát a 136 drát s tavidlovou náplní. Kovová náplň u 138 umožňuje přizpůsobit složení přídavného kovu. U vhodných typů vzniká jen omezený objem zbytků proti mnoha tavidlovým drátům. Konkrétní vlastnosti určuje výrobce drátu a podmínky procesu.

# Produktivita a limity
Kovové náplně mohou být výhodné pro opakované dlouhé svary, vhodné polohy, mechanizaci a vyšší rychlost ukládání materiálu. Úspora závisí na celém výrobním cyklu, využití zdroje, ceně drátu, případném čištění a zmetkovitosti. Chování oblouku a tvar průvaru mohou být odlišné od plného drátu.

# Příklad
Dlouhé koutové spoje opakované ocelové konstrukce v robotizované buňce. Před přechodem z 135 na 138 ověř přípustný drát, ochranný plyn, parametry, dostupnost spoje, požadované mechanické vlastnosti a platnost kvalifikace procesu.

# Rizika
Při nesprávné přípravě či řízení hrozí nedostatečné natavení, nepravidelný průvar, pórovitost a další vady. I zde jsou nutné odsávání dýmů a ochranná opatření kolem oblouku a automatizovaného pracoviště.

# Podklady
https://www.iso.org/standard/75108.html
https://www.twi-global.com/technical-knowledge/job-knowledge/welding-consumables-part-4-085
https://www.esab.com/ca/nam_en/esab-university/articles/advantages-and-disadvantages-of-metal-cored-wires/
https://www.hse.gov.uk/welding/welding-controls.htm");

        add("Svařence", "121", @"Proces 121 označuje obloukové svařování pod tavidlem s plným drátem dle ISO 4063. SAW je běžně mechanizovaná metoda pro delší spoje a větší objemy svarového kovu.

# Princip
Svařovací oblouk hoří mezi průběžně podávaným drátem a dílem pod vrstvou granulovaného tavidla. Tavidlo tvoří ochrannou atmosféru a strusku, přispívá ke stabilitě oblouku, metalurgii a výslednému tvaru svaru. Je důležité zvolit vhodnou kombinaci drátu a tavidla.

# Použití a omezení
Dlouhé tupé a koutové svary na nosnících, potrubí nebo větších plechových konstrukcích, pokud lze dodržet potřebnou polohu a podmínky. Tavidlo musí zůstat bezpečně umístěné nad svařovanou oblastí. Proces bývá produktivní, ale vyžaduje řízený posuv, přípravu, manipulaci s tavidlem a odstranění strusky.

# Vnesené teplo a kontrola
Při vysokých výkonech kontroluj vnesené teplo, průvar, deformace, tuhost, mechanické vlastnosti a tepelně ovlivněnou oblast. Při vícevrstvém svaru zajisti vyčištění mezi vrstvami. Před použitím recyklovaného tavidla ověř podmínky příslušného systému.

# Příklad
Podélný svar svařovaného nosníku s přístupem v poloze schválené pro SAW. Výrobní postup stanovuje drát, tavidlo, geometrii, konkrétní parametry, teplotní podmínky a posuv. Pro nosný spoj platí také odpovídající návrh a kontrolní plán.

# Podklady
https://www.iso.org/standard/75108.html
https://www.twi-global.com/technical-knowledge/faqs/faq-what-is-submerged-arc-welding
https://www.twi-global.com/technical-knowledge/faqs/faq-how-can-i-raise-the-productivity-of-my-sa-submerged-arc-welding-operations");

        add("Svařence", "21", @"Proces 21 označuje odporové bodové svařování. Používá se například ke spojování překrytých plechů v sériové výrobě.

# Princip
Elektrody přitlačují plechy k sobě a krátkodobě jimi prochází vysoký elektrický proud. Odporové teplo v oblasti styku vytvoří svarovou čočku. Síla přítlaku, svařovací proud, čas, stav elektrod a materiál plechů ovlivňují výsledný bod. Samostatný přídavný materiál není u běžného procesu potřeba.

# Návrh spoje
Urči počet bodů, jejich polohu, rozteč, vzdálenost od hran a geometrii překrytí. Ověř prostor pro elektrody a přístup z obou stran. Zatížení jednotlivých bodů závisí na tuhosti, geometrii a směru sil. Požadovanou únosnost stanov výpočtem a zkouškami dle příslušného předpisu.

# Kontrola a vady
Při nedostatečném proudu, nevhodném časování či přítlaku může být čočka příliš malá. Nadměrná energie může vyvolat výstřik taveniny. Kontroluj parametry procesu, stav a opotřebení elektrod i případné vlivy povlaků plechů. Ověřená metoda zkoušení může zahrnovat destruktivní nebo nedestruktivní vyhodnocení podle účelu a kontrolního plánu.

# Příklad a bezpečnost
Sériový plechový kryt spojený přes definované překrytí několika body. Pozice, vzdálenosti a požadované zkoušky jsou stanovené ve výrobní dokumentaci. Zajišťuje se ochrana před sevřením, výstřikem roztaveného kovu, teplem a elektrickým nebezpečím.

# Podklady
https://www.iso.org/standard/75108.html
https://www.twi-global.com/technical-knowledge/faqs/faq-how-can-i-monitor-the-quality-of-resistance-spot-welds
https://www.twi-global.com/technical-knowledge/faqs/faq-how-can-i-minimise-weld-splash-for-resistance-spot-weld-quality-and-safety-reasons");

        add("Svařence", "311", @"Proces 311 označuje kyslíko-acetylenové svařování, tedy spojování plamenem vzniklým spalováním acetylenu v kyslíku.

# Princip a použití
Hořák ohřívá hrany svařovaných kovů na teplotu potřebnou ke spojení tavením. Podle provedení se samostatně přivádí přídavný materiál. Proces umožňuje práci bez elektrického oblouku a bývá použitelný v některých opravách, při práci s tenčími ocelovými součástmi či specifických aplikacích.

# Omezení
Plamen obecně poskytuje méně koncentrované teplo než řada obloukových procesů, což může ovlivnit rychlost, velikost tepelně ovlivněné oblasti a deformace. Vhodnost pro konkrétní slitinu a požadavky na vlastnosti spoje posuď podle technologie a příslušného postupu. Svařování 311 je jiný proces než řezání kyslíkem a tvrdé pájení.

# Příklad
Oprava vybraného tenkostěnného ocelového prvku podle schváleného opravného postupu, pokud je tento proces z hlediska materiálu, přístupu a požadovaných vlastností prokazatelně vhodný.

# Bezpečnost
Manipulace s kyslíkem a acetylenem představuje vážná rizika požáru, výbuchu a tlakových zařízení. Kyslíkové části musí být chráněny před nevhodnými látkami včetně oleje a mastnoty. Zajisti odpovídající zařízení, ochranu proti zpětnému šlehnutí, kontrolu těsnosti a skladování lahví podle pravidel pracovního místa. Práci smí provádět způsobilá osoba s předepsanými ochrannými a protipožárními opatřeními.

# Podklady
https://www.iso.org/standard/75108.html
https://www.twi-global.com/technical-knowledge/faqs/faq-what-is-oxy-fuel-welding
https://www.twi-global.com/technical-knowledge/job-knowledge/health-safety-and-accident-prevention-oxyacetylene-welding-cutting-and-heating-027");
    }
}
}
