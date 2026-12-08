# LunaBridge op de Stream Deck

[Deutsch](README.de.md) | [English](README.md) | [Español](README.es.md) | [Français](README.fr.md) | [Italiano](README.it.md) | [**Nederlands**](README.nl.md) | [Polski](README.pl.md)

Zeven toetsen voor de LunaBridge-client: opname, diepe tracking, pendelvaart, de replay opslaan, de
zes PTZ-presets, een statustoets en een die het venster van de client naar voren haalt. Alles loopt
over het lokale stuurpunt van de client op `http://127.0.0.1:17823` — geen wolk, geen account, geen
tweede programma.

> Onafhankelijk projekt. Niet verbonden met Elgato of Insta360 (Arashi Vision Inc.), ook niet door hen
> goedgekeurd of gedragen. De namen zijn merken van hun houders en staan hier alleen ter aanduiding.

## Wat je nodig hebt

- Windows 10 of 11, 64 bit.
- **Stream Deck-software 6.5 of nieuwer** van Elgato, met een aangesloten deck.
- LunaBridge geïnstalleerd **en aan de gang** op dezelfde pc — met de client praat deze plugin. De
  camera doet hier niet ter zake, de client wel.

## Installatie

1. `com.lunabridge.control.streamDeckPlugin` van de
   [release-pagina](https://github.com/CaptRauti/LunaBridge/releases) halen.
2. **Dubbelklik op het bestand.** Stream Deck biedt aan de plugin te installeren — bevestigen.
3. Rechts in de aktielijst verschijnt de kategorie **LunaBridge**. De gewenste toetsen naar het deck
   slepen.

Dat is de hele installatie: er is geen eigen installatieprogramma en er zijn geen
beheerdersrechten nodig, het bestand installeert zichzelf. **Het is niet ondertekend**, dus Windows
SmartScreen waarschuwt één keer — *Meer informatie* → *Toch uitvoeren* is het verwachte antwoord.

Wie de map met de hand kopieert, moet **Stream Deck volledig afsluiten en opnieuw starten**: de app
leest de plugins-map alleen bij het starten.

## De zeven toetsen

De etiketten in de app zijn Duits; deze tabel zegt wat elke toets doet.

| Toets in de app | Eén druk doet | Toestand |
| --- | --- | --- |
| **Aufnahme** (opname) | opname op de camera starten / stoppen | rood zolang de camera opneemt |
| **Tracking** | diepe tracking aan / uit | blauw zolang de tracking loopt |
| **Pendelfahrt** (pendelvaart) | pendelen tussen de twee opgeslagen posities aan / uit | geel zolang het loopt |
| **Replay speichern** | de laatste seconden uit het geheugen van de dienst als clip schrijven | knippert 2 s |
| **Preset** | naar preset N gaan | — (N staat in de instellingen) |
| **Status** | alleen weergave; een druk ververst meteen | titel `86% REC TRK`; waarschuwingsbeeld onder 15 % accu of zolang de camera niet verbonden is |
| **LunaBridge öffnen** | het venster van de client naar voren halen; start de client als hij niet loopt | — (pad in de instellingen) |

Toestand en titels komen van de lopende client: de plugin leest het stuurpunt meteen na elke druk en
daarna één keer per seconde zolang een toets zichtbaar is. Is de client niet bereikbaar, dan wordt de
statustoets grijs en houden de titels hun laatste waarde.

Een klik op een toets in de app opent rechts het **eigenschappenvenster**: daar staan **Endpoint**
(standaard `http://127.0.0.1:17823`) en **Client path** (één instelling voor alle toetsen), plus het
presetnummer voor de preset-toets.

## Instellingen

- **Endpoint** — alleen wijzigen als de client ergens anders luistert. Zonder schuine streep op het
  eind.
- **Client path** — de toets *LunaBridge öffnen* heeft hem alleen nodig als de client op een
  ongewone plek is geïnstalleerd.

Zonder ingevuld clientpad zoekt de plugin
`%ProgramData%\LunaBridge\client\LunaBridge.Client.exe` (daar legt de LunaBridge-installer hem neer),
daarna `%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. Vindt hij niets, dan toont de toets
**`Pfad fehlt`** in plaats van stil niets te doen.

## Als iets niet werkt

| Wat je ziet | Oorzaak en raad |
| --- | --- |
| de statustoets zegt **offline** | de client loopt niet, of het stuurpunt klopt niet. Start LunaBridge, druk opnieuw. |
| de kategorie **LunaBridge** ontbreekt | Stream Deck heeft de plugins-map niet gelezen. Stream Deck volledig afsluiten en opnieuw starten. |
| een toets toont `Pfad fehlt` | geen clientpad ingevuld en geen gevonden. In het eigenschappenvenster invullen. |
| de toetsen reageren, de camera doet niets | de client loopt maar is niet met de camera verbonden. Kijk bij de LunaBridge-client, niet bij het deck. |
| een preset-toets doet niets | geen presetnummer ingesteld, of die preset is leeg op de camera. |

## Deinstallatie

Verwijder de plugin in de pluginlijst van Stream Deck zelf, of — met Stream Deck afgesloten — wis de
map `%APPDATA%\Elgato\StreamDeck\Plugins\com.lunabridge.control.sdPlugin`.

## Goed om te weten

- De toetsetiketten zijn in elke taal **Duits**, omdat de plugin Duitse etiketten meebrengt; de tabel
  hierboven vertaalt ze. Vertaalde etiketten zijn een volgende stap, geen belofte.
- Bouwen, testen en vrijgeven van de plugin: [DEVELOPMENT.md](DEVELOPMENT.md) (Duits).

## Licentie

Apache-2.0, zoals LunaBridge zelf — zie [LICENSE](../../LICENSE).