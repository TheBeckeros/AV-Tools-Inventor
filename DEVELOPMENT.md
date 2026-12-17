# Předání projektu AV Tools pro Inventor

## Sestavení z čistého klonu

Na Windows x64 nainstaluj Inventor 2027 do standardní cesty, PowerShell 7.6 x64 a .NET Desktop Runtime 10 x64. Referenční prostředí používalo Inventor Professional 2027.2. V příkazech níže je aktuální složkou kořen klonu.

```powershell
git clone https://github.com/TheBeckeros/AV-Tools-Inventor.git
Set-Location AV-Tools-Inventor
pwsh -NoProfile -File ./build.ps1
pwsh -NoProfile -File ./tests/Modeling.ps1
pwsh -NoProfile -File ./tests/Offline.ps1
pwsh -NoProfile -File ./package.ps1
```

build.ps1 používá Roslyn z pwsh a sestavuje x64 DLL bez projektu Visual Studia a bez NuGetu. Načítá runtime knihovny z %ProgramFiles%\dotnet\shared a Autodesk.Inventor.Interop.dll z %ProgramFiles%\Autodesk\Inventor 2027\Bin. Tam je i Autodesk.Inventor.Interop.xml pro ověření API. Vlastní zdroje se berou přímo z kořene, Drawing, Modeling a Stamp. Vnořené složky se při běžném sestavení nezahrnou. Testy přes -Extra se překládají do paměti. Při změnách závislostí zkontroluj i dílčí překlady Modeling a Pan.

Výstup bin obsahuje DLL, manifest a Predpisy.txt. package.ps1 vytvoří dist/AV-Tools-Inventor-2027-3.3.0.zip, zkontroluje shodu SHA-256 jednotlivých souborů a odmítne přepsat starší balíček. Při změně verze aktualizuj Host.cs, název balíčku v package.ps1 a odkazy v README. Pro běžnou aktualizaci zachovej GUID z AVInventor.addin, Host.cs, install.ps1 a tests/Connect.ps1.

Po ukončení Inventoru spusť Instalovat.cmd. Instalace je pro aktuálního uživatele v %APPDATA%\Autodesk\Inventor 2027\Addins. Manifest ukazuje na AVInventor\AVInventor.dll. Ověř v Add-In Manageru položku AV Tools, ve výkresu ověř pravý panel a po restartu nastavení automatického načítání. Knihovna je nepodepsaná. Odinstalovat.cmd zachovává uživatelská data.

## Mapa zdrojů

| Soubory | Úloha a místa citlivá na změnu |
| --- | --- |
| Host.cs, Icons.cs | Server implementuje ApplicationAddInServer. Aktivuje dokovatelné okno, pás karet a Toolbox. Při deaktivaci odpojuje události a uvolňuje ovládací prvky. |
| Navigation.cs, SettingsUI.cs | Posun pravým tlačítkem, připojení k HWND pohledu, převod souřadnic kamery, správa předvoleb. Posun se pozastavuje při umístění značky. |
| Modeling/Pane.cs, Ui.cs, Jobs.cs | Karty modelování a štětec. STOP, změna dokumentu a skrytí panelu musí zastavit aktivní režim. |
| Modeling/Logic.cs, ColorFeatures.cs, InvUtil.cs | Palety, seskupování, výskyty, proxy a vzhledy. Při aktualizaci existujícího Finish použij kopii definice. |
| Modeling/Visibility.cs, ToolFeatures.cs | Viditelnost, plocha pro lakování, odhad spotřeby a zavírání ostatních oken. Otestuj ochranu neuložené práce ručně. |
| Drawing/DrawingPane.cs, Workspace.cs, Selection.cs | Části jedné partial class. Řídí aktivní list, změny mimo panel, výběr, vracení změn a umístění nad razítko. |
| Drawing/Recipes.cs, Generator.cs, Predpisy.txt, Favorites.cs | Recepty, textové položky, hvězdičky a sady. Katalog vyžaduje čtyři sloupce oddělené znakem svislé čáry. |
| Drawing/InventorMarks.cs, SurfaceRow.cs, FinishUI.cs | Značky, výběr geometrie, myš a nativní příkazy. Drsnost ISO 21920 používá SurfaceProfileUpperTolerance, starší ISO používá FirstRequirement. |
| Drawing/Encyclopedia.cs, HelpWindow.cs, FieldHelp.cs, soubory Guide | Offline nápověda, F1 a odkazy. Platnost technických údajů vždy ověř pro konkrétní vydání normy. |
| Profile.cs, Stamp/AvTitle.cs, Stamp/StampPane.cs, Stamp/DrawingPdf.cs | Lokální styly, razítko, iProperties, šest formátů a vícelistové PDF. Interní geometrie Inventoru je v cm. Pro převod mm na cm děl deseti. |
| Drawing/Preferences.cs, Modeling/Settings.cs | Sdílený formát .avsettings, oddělené cílové cesty popsané v README. Při chybějícím modelovacím profilu se čtou původní AV-Tools. |

## Zkoušky a hranice ověření

Modeling.ps1 bez parametrů kontroluje čistou logiku. Offline.ps1 testuje předvolby, odmítnutí nepovolené cesty, absenci vlastních vazeb a vykreslení panelů. I při těchto testech je potřeba lokální Interop. Použij čistý testovací profil, protože inicializace předvoleb může zpracovat dříve naplánovaný import.

Pro živé testy otevři jedinou instanci Inventoru bez rozpracované práce a bez modálních dialogů. Skripty přistupují k Inventoru přes ROT a vytvářejí vlastní dočasné dokumenty. Spouštěj je samostatně. Před ProfileLive sestav bin.

```powershell
pwsh -NoProfile -File ./tests/Modeling.ps1 -Live
pwsh -NoProfile -File ./tests/DrawingLive.ps1
pwsh -NoProfile -File ./tests/ProfileLive.ps1
pwsh -NoProfile -File ./tests/StampLive.ps1
pwsh -NoProfile -File ./tests/PanLive.ps1
```

- Při původním portu se v Inventoru 2027.2 ověřilo barvení dílů, těles, výskytů a ploch, opakovaný Finish, viditelnost, plocha a iProperty. Po vyřazení vazeb se počet testů změnil.
- Ve výkresu se ověřily samostatné i víceřádkové poznámky, čtení drsnosti Ra 3,2 a výjimky, rámeček tolerance, hrana, koutový svar, dostupnost příkazu základny a audit. Základna vyžaduje dokončení v nativním dialogu.
- Profil byl aplikován dvakrát. Test razítka prošel formáty A4 na výšku i na šířku, A3, A2, A1 a A0. Výstup tests/AV-StampSmoke.pdf obsahuje A4 a A3. Ručně ověř diakritiku, dlouhá pole a stránkování. PanLive kontroluje matematiku kamery pro posun 50 a −25 px, nikoli odezvu myši.
- Toto jsou výsledky výchozí lokální implementace. Veřejná varianta má anonymizovaný popisek razítka a výchozího autora. Před vydáním další verze zopakuj živé testy. Chybí úplné pokrytí všech variant svarů, skutečného umísťování kurzorem, přepínání monitorů s různým DPI a dlouhodobé zátěže.

## Otevřený problém s výkonem

Po aktivaci panelu bylo hlášeno výrazné sekání. V původní relaci byl doplněk následně vypnut a po restartu ověřeno Activated=False a LoadAutomatically=False. Neexistuje srovnávací měření ani potvrzení, že vypnutí potíže odstranilo. Při jednom ukončení staršího sestavení se v Inventor.log objevilo E_FAIL při DockableWindow.Delete. Souvislost se zpomalením není známá.

1. Použij stejný počítač, napájení, velikost okna, DPI a stejný lokální díl, sestavu a výkres. Zaznamenej počet objektů, verzi Inventoru a další aktivní doplňky. Neměň současně nastavení grafiky ani napájení.
2. Porovnej po čerstvém startu tři režimy. Nejprve úplně vypnutý AV Tools, poté aktivní doplněk s vypnutým posunem a nakonec zapnutý posun. Skrytí panelu ani STOP nenahrazuje deaktivaci.
3. Po zahřátí třikrát zopakuj 30 sekund nečinnosti, přibližování, posun, výběr, přechod mezi dokumenty a vypnutí doplňku. Sleduj CPU procesu, prodlevu reakce, dlouhé pauzy a jejich četnost. V zápisu odděl první načtení od ustáleného provozu.
4. K měření použij Stopwatch a agregované statistiky. V Host.cs se RefreshDoc volá po 350 ms, DrawingPane.CheckContext po 500 ms a NavigationController.Refresh po 300 ms. Tracker po 15 ms se používá při tažení. Zkontroluj četnost volání COM, opakované čtení razítka, překreslování kamery, zachycení myši a odpojení obsluhy při změně HWND. Při měření nezapisuj každý pohyb na disk.
5. Teprve podle výsledku zvaž přechod na události, zastavení práce na skryté kartě nebo omezení překreslení. Ověř návrat kontextového menu při krátkém kliknutí, Shift, Esc, STOP, přepnutí listu a opakované načtení. K výsledku připoj anonymizované hodnoty před a po změně.

Pro první příspěvek vytvoř vlastní fork a větev s jedinou změnou. V pull requestu uveď reprodukci, výsledky a omezení. Neodesílej uživatelské dokumenty ani celé osobní logy.
