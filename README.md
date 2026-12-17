# AV Tools 3.3 pro Autodesk Inventor Professional 2027

**Český doplněk pro Inventor 2027 · Windows x64 · experimentální verze 3.3.0**

[Stáhnout instalační ZIP](https://github.com/TheBeckeros/AV-Tools-Inventor/releases/download/v3.3.0/AV-Tools-Inventor-2027-3.3.0.zip) · [Vývoj a testy](https://github.com/TheBeckeros/AV-Tools-Inventor/blob/main/DEVELOPMENT.md) · [Předání pro AI](https://github.com/TheBeckeros/AV-Tools-Inventor/blob/main/AGENTS.md)

**Známý problém s výkonem.** Při používání bylo hlášeno výrazné sekání Inventoru. Vliv doplňku zatím nebyl prokázán. Pro první vyzkoušení nech automatické načítání vypnuté a pracuj na kopii dokumentu. Pokud se odezva zhorší, vypni v Nastavení posun pravým tlačítkem. Pro úplné srovnání v Tools → Add-Ins → AV Tools zruš Loaded/Unloaded i Load Automatically a restartuj Inventor.

Stažený zdrojový archiv z tlačítka Code neobsahuje zkompilovanou knihovnu. Pro instalaci použij ZIP z Releases. Při vývoji ze zdrojů nejdřív spusť v kořeni projektu v PowerShellu 7.6 x64 příkaz `./build.ps1`. Potřebuješ místní instalaci Inventoru 2027 a .NET Desktop Runtime 10 x64. Projekt nevyžaduje SOLIDWORKS, Codex ani externí službu AI.

Veřejná varianta používá obecný popisek AV Tools. Autora nastav v předvolbách razítka. Doplněk má stejný identifikátor jako původní lokální port, proto instalací aktualizuješ jeho existující kopii.

Doplněk vychází z AV Tools 3.3.0 pro SOLIDWORKS. Používá rozhraní Inventoru 2027 pro Windows x64. Vlastní vazby skic jsou z této verze vynechané. Ve skupině Prvky lze stále měnit viditelnost skic.

## Instalace a otevření

1. Rozbal celý ZIP a při zavřeném Inventoru spusť Instalovat.cmd. Instalátor zapisuje jen do uživatelské složky doplňků Inventoru 2027. Po instalaci můžeš rozbalenou kopii přemístit.
2. Otevři Inventor a zkontroluj Tools → Add-Ins → AV Tools. Knihovna není digitálně podepsaná. Pokud se zobrazí Blocked, zkontroluj původ souboru a cestu. Pouze pokud souboru důvěřuješ, zruš u AV Tools volbu Block, zaškrtni Loaded/Unloaded a podle potřeby Load Automatically a potvrď OK. Nastavení ostatních doplňků se nemění.
3. Otevři díl, sestavu nebo výkres. Panel najdeš napravo. Když ho zavřeš, zobrazíš ho znovu přes Add-Ins → AV Tools. Na domovské obrazovce bez dokumentu může být skrytý.
4. Odinstalovat.cmd při zavřeném Inventoru odebere tento doplněk. Uživatelská nastavení zůstanou.

## Modelování

- Barvy přiřazují vzhled tělesům nebo výskytům sestavy. Před barvením zkontroluj, zda bude změna platit jen v sestavě, nebo také ve zdrojovém dílu.
- Štětec reaguje na výběry v modelu. Pro barvení plochy pouze v sestavě vznikne nativní prvek Finish, který se při přebarvení aktualizuje. STOP ukončí režim.
- Prvky ovládají viditelnost a filtr objektů. Nástroje počítají plochu k lakování a odhad spotřeby. Zkontroluj mezní průměr otvorů, počet vrstev a vydatnost barvy. K dispozici je i zavření ostatních oken.

## Výkres

- Začni metrickou šablonou ISO. Přes ČSN/ISO použij profil AV pro první kvadrant, mm, kg, stupně, text 3,5 mm, kóty a drsnost ISO 21920. Vlastní styly vznikají ve výkresu. Automatické použití na nové výkresy lze zapnout v Nastavení.
- V Razítku vyber A4 svisle či vodorovně, A3, A2, A1 nebo A0 a použij formát AV. Změní se velikost listu a nahradí stávající rámeček a razítko. Zkontroluj rozmístění pohledů. AV 04 / 02 má 180 × 58 mm.
- Doplň údaje a použij razítko. Údaje z modelu vycházejí z prvního pohledu na listu. Obnovují se při použití razítka a exportu přes AV Tools. Nejsou průběžně propojené se všemi změnami modelu. U dlouhých údajů kontroluj přesah přes pole.
- Generátor obsahuje formuláře, textový katalog, oblíbené položky a sady. F1 otevře encyklopedii. Vlož jednotlivou poznámku nebo sestav výběr a použij jej na listu. Před změnou listu rozpracované údaje ulož.
- Pro místní značku nejdřív vyber odpovídající hranu. Umístění ukončí Esc nebo STOP. V nabídce Ω jsou příkazy Inventoru. U základny dokonči označení v nativním dialogu.
- Kontrola výkresu je orientační. Před vydáním ověř normy, kóty, tolerance a kolize textu a značek s geometrií. Ne všechny varianty svarů a interaktivního umístění byly ověřeny.
- PDF vyexportuje všechny listy přes překladač Inventoru. Shift při kliknutí nabídne cílovou cestu. Výstup se dále neupravuje.

## Nastavení

Posun pravým tlačítkem má citlivost 25–300 % a práh 1–20 px. Shift s pravým tlačítkem ponechá nativní ovládání. Obrácení kolečka je globální předvolba Inventoru.

Přes soubor .avsettings můžeš přenést výchozí hodnoty, výběr generátoru, oblíbené sady, modelování a navigaci z AV Tools. Před importem si stávající nastavení exportuj. Po restartu se přepíšou stejnojmenné předvolby. Není-li nastavení modelování Inventoru dosud uloženo, použije se jako výchozí stávající profil AV-Tools.

Výkresové předvolby jsou v %LOCALAPPDATA%\AV Inventor, navigace a Inventor.log v %LOCALAPPDATA%\AV-Inventor a předvolby modelování v %APPDATA%\AV-Inventor. Soubory a registrace doplňku SOLIDWORKS zůstávají oddělené.
