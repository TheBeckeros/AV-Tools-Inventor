# Pokyny pro vývoj s AI

Začni soubory README.md a DEVELOPMENT.md. Pracuješ v samostatné veřejné verzi AV Tools pro Autodesk Inventor 2027. Uživatelské rozhraní i dokumentaci udržuj v češtině. Závislosti na původním projektu SOLIDWORKS nejsou potřeba.

## Rozhodnutí, která mají zůstat zachována

- Uživatel výslovně vyřadil rychlé vazby skic. Nevracej kartu Skica, příkazy vazeb ani jejich sledování na pozadí. Viditelnost existujících skic v Prvcích je součástí funkce.
- Odděluj změny vzhledu v sestavě od zápisu do dílu. Plocha pouze v sestavě používá Finish. Při chybě nikdy automaticky nepřecházej na zápis do dílu.
- Pro výkresy preferuj nativní objekty Inventoru. Zachovej českou diakritiku, jednotky a jednoznačnou vazbu na aktivní dokument a list. Před zápisem ověř kontext, při selhání transakci vrať.
- Respektuj uživatelské volby načtení. Sestavení ani testy bez Inventoru nesmí automaticky instalovat nebo aktivovat doplněk. Nepřepisuj bezpečnostní nastavení a nezavírej cizí dokumenty.
- Nevkládej do repozitáře místní cesty, jména autorů výkresů, uživatelská nastavení, přihlašovací údaje, zákaznické modely, exporty ani knihovny Autodesk. Pro ukázky generuj anonymní data.

## Jak začít

1. Zjisti stav přes git status a přečti otevřené issues. Při řešení výkonu nejdřív reprodukuj problém podle DEVELOPMENT.md. Výkonový problém zatím nemá potvrzenou příčinu.
2. Vyber jeden malý, měřitelný zásah. Neprováděj současně rozsáhlý refaktoring hostitele a funkční změny ve výkresech.
3. Proveď sestavení a cílené testy. Každý testovací skript spusť v novém procesu pwsh, aby se nenačetla stará knihovna ze stejného procesu. Testy s Inventorem spouštěj sekvenčně v testovací relaci.
4. V předání uveď verzi Inventoru, změněné chování, výsledky testů a zbývající rizika. Odděluj kompilaci, automatické testy nad API a ověření nainstalovaného panelu. Pokud chybí Windows nebo Inventor, uveď konkrétní neprovedené testy.

## První úkol pro navazujícího asistenta

> Přečti AGENTS.md a DEVELOPMENT.md. Prozkoumej hlášené zpomalení Inventoru 2027.2. Nejprve navrhni a proveď srovnatelné měření bez doplňku, s doplňkem bez posunu a s posunem. Zjisti, jestli se problém týká práce s myší, nečinnosti nebo přepínání dokumentů. Oprav jen doloženou příčinu, zachovej STOP a nevracej vazby skic. Přilož reprodukční kroky, výsledky před a po a testy.
