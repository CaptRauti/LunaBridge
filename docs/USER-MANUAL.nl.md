# LunaBridge — Gebruikershandleiding

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [**Nederlands**](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Kies uit zes ingebouwde looks of importeer een .cube-bestand. Stel de sterkte in (0–100 %) en pas de look toe op de virtuele camera en NDI.

Kies een look, schakel de vergelijking uit en klik op ‘Apply to virtual camera and NDI’. Klik op ‘Disable output and edit’ om de look te bewerken. De look blijft actief op de uitgangen totdat de service opnieuw wordt gestart. De monitorhulpmiddelen zijn alleen zichtbaar in het voorbeeld.

Deze handleiding behandelt **het hele traject van installatie tot een lopend beeld**: de camera koppelen,
verbinding maken met zijn Wi-Fi, het beeld naar OBS/Teams brengen, de kop bewegen, een tweede camera,
automatische updates, probleemoplossing en verwijderen. Ze geldt voor LunaBridge **1.1.5** en nieuwer.

* Afdrukbare versie: `User-Manual.pdf` (wordt meegeleverd in de ZIP naast dit bestand)
* Korte installatiegids: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architectuur en fasestatus: [`README.md`](../README.md)

---

## 1. Wat LunaBridge is

De **Insta360 Luna Ultra** stuurt zijn livebeeld als een HEVC-stream via zijn **eigen Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge ontvangt die stream op een **tweede Wi-Fi-adapter**,
decodeert hem op de GPU en publiceert hem als een **virtuele camera**.

| Camerapad | Naam die aan toepassingen wordt getoond | bedoeld voor |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, oudere Win32-apps |

Beide paden tonen hetzelfde beeld. Kies het apparaat dat de toepassing aanbiedt.

Er zijn twee programma's bij betrokken:

* **Windows-service** (`lunabridge-service.exe`) — bezit de cameroverbinding permanent. Draait zonder
  aangemelde gebruiker en start automatisch bij het opstarten.
* **Bedienings-GUI** (`LunaBridge.Client`) — status, koppeling, schuifregelaars voor de kop, logboeken, updates. Je mag
  het venster op elk moment sluiten — **het beeld blijft**, omdat de service blijft draaien.

---

## 2. Vereisten

| | | |
|---|---|---|
| Besturingssysteem | Windows 10 **2004 of nieuwer** (build 19041) of Windows 11, 64-bits |
| Schijf | ~1 GB vrij op `C:` (programma, ffmpeg, runtime) |
| Rechten | **Beheerder alleen voor de installatie** (service + virtuele camera) |
| Wi-Fi | **twee** Wi-Fi-adapters — zie de opmerking hieronder |
| .NET | **niet vereist** — de toepassingen leveren hun runtime mee |

> **Belangrijk: één Wi-Fi-adapter per camera.** LunaBridge bindt aan **één** adapter (`--if-guid`,
> met `--if-index` als terugvaloptie) en houdt zijn verbinding met het AP van de camera permanent in
> stand. Gebruik een **tweede** adapter (USB-wifi-stick) en laat die uitsluitend aan de camera.
> Als je de camera via de enige Wi-Fi-adapter van de pc koppelt, verliest die adapter zijn
> internet — Windows kan niet tegelijk in het thuis-/kantoornetwerk en in het cameranetwerk zitten.
>
> **De binding volgt de interface-GUID van de adapter, niet zijn nummer.** Windows kent het nummer
> (`--if-index`) bij elke start opnieuw toe — na een herstart, een herinstallatie van een stuurprogramma
> of het opnieuw aansluiten van de USB-stick kan dezelfde adapter plotseling een ander nummer dragen,
> en de service vindt hem niet meer ("kein Adapter mit ifIndex …", het beeld blijft zwart). De GUID
> verandert niet. De installator schrijft daarom beide in de service; een oudere installatie die alleen
> `--if-index` kent, wordt bij de volgende uitvoering vanzelf bijgewerkt.

---

## 3. Installatie

1. Download `LunaBridge-<version>-win-x64.zip` van de
   [releasepagina](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Pak uit in een **blijvende** map, bijv. `C:\Tools\LunaBridge-1.1.5`
   (niet in `Temp` — de verwijderingsinformatie wijst daarheen).
3. Dubbelklik op **`Install.cmd`** en bevestig de **UAC**-vraag.

De installator verifieert het pakket (SHA256), kopieert de bestanden naar `C:\ProgramData\LunaBridge`
(submappen `app`, `client`, `bin`; instellingen en logboeken staan daar ook), registreert de Windows-service
en de virtuele camera, en maakt snelkoppelingen in het startmenu en op het bureaublad. Ook verschijnt er
een vermelding onder **Apps en onderdelen**. Er is geen tweede locatie: het programma draait volledig vanuit
`C:\ProgramData\LunaBridge`, en daar wijzen de snelkoppelingen ook naartoe.

> **SmartScreen.** De binaries zijn niet ondertekend (geen code-signingcertificaat). Windows meldt bij
> de eerste start een "onbekende uitgever" → **Meer informatie → Toch uitvoeren**. Dit is te verwachten.

De installator is tweetalig (Duits/Engels, volgens de weergavetaal van Windows) en herhaalbaar:
**opnieuw installeren vanuit de ZIP is de updateweg** (zie §12).

---

## 4. Eerste start

Volgorde: **adapter → koppeling → verbinden → beeld**. Het beeld verschijnt zodra de verbinding tot stand is.

### 4.1 Kies de Wi-Fi-kaart voor de camera

1. Zet de camera aan (accu, niet alleen opladen).
2. Start de **LunaBridge Client** (startmenu) → **Instellingen…**
3. Kies in het blok **"Wi-Fi-adapter voor de cameraverbinding"** de **tweede** adapter.
   "Alleen draadloze adapters weergeven" verbergt LAN/Bluetooth, "Opnieuw laden" leest de lijst opnieuw in.
4. **Opslaan**. De regel **Wi-Fi-adapter** in het hoofdvenster toont nu de gekozen adapter inclusief zijn
   `ifIndex` — dat is de koppeling "deze camera zit op deze adapter".

Onderaan hetzelfde venster schakelt **Taal** de interface (Duits/Engels); de wijziging
wordt van kracht nadat het venster opnieuw is geopend.

Zonder gekozen Wi-Fi-kaart wordt er niets verbonden: de statusregel blijft op
"(geen Wi-Fi-adapter geselecteerd — instellingen openen)" staan.

### 4.2 De camera koppelen (Bluetooth LE)

In **Instellingen**, blok **"Camera en koppeling (Bluetooth LE)"**:

| Veld/knop | Betekenis |
|---|---|
| **BLE-naam** | optioneel. De camera meldt alleen het einde van zijn serienummer, bijv. `9SVKRS`. Leeg laten = het sterkste apparaat met service `BE80` wordt genomen en aan de hand van zijn apparaatinfo geverifieerd. |
| **Camera-SSID** | naam van de camera-Wi-Fi, bijv. `Luna Ultra 9SVKRS.OSC`. Wordt tijdens de koppeling ingesteld. |
| **Koppeling starten** | vindt de camera via BLE en leest **SSID en Wi-Fi-wachtwoord** eruit, en slaat beide op. |
| **Annuleren** | annuleert een lopende koppelpoging. |
| **Simulatie (zonder camera)** | testrun zonder radio — alleen voor probleemoplossing. |

**De camera vraagt op zijn eigen display om goedkeuring — bevestig daar.** Het koppelingslogboek toont daarna bijv.
`Gekoppeld: … · S/N … · Wi-Fi „Luna Ultra …OSC” (wachtwoord gelezen, 12 tekens)`. Het wachtwoord wordt in de instellingen
opgeslagen en wordt **niet** naar het logboek geschreven.

### 4.3 Verbinden

1. Druk in het hoofdvenster op **Verbinden** (gebeurt automatisch bij het starten).
2. Als de camera-Wi-Fi nog niet is verbonden, **maakt de service er zelf verbinding mee bij het starten** (zie §7) —
   of je drukt op **Wi-Fi verbinden**.
3. **Besturingskanaal: verbonden (pipe '…')** en **Beeld: actief … fps** bevestigen de werking.
4. Selecteer de virtuele camera in OBS/Teams/Chrome (§1) — het beeld staat er.

---

## 5. Het hoofdvenster

Het venster kan op drie manieren worden geschikt onder **Oppervlak** in de koptekst — **Assistent**, **Cockpit**
en **Studio** (alle drie bieden dezelfde functies; §25 behandelt ze). Daarnaast wisselt de schakelaar voor de
**kleurenwereld** tussen **Zoals Windows** / **Licht** / **Donker** en tekent de titelbalken van Windows
samen met het venster opnieuw.

De rest van dit hoofdstuk beschrijft de **Cockpit**-schikking. De inhoud zit achter vier tabbladen —
het tabblad **Camera** bevat de camerabediening (status, beeld, opname, tracking en kop), het
tabblad **Beeld** de beeldinstellingen (§18), het tabblad **Diagnose** de toestand van het beeld en de
stream, en het tabblad **Log** het logboek. De service- en verbindingsvelden zitten in een eigen
uitklapbare groep **onder de tabbladen** (in de **Assistent**-schikking staat alles behalve de drie grote
knoppen onder *Meer*).

### De Assistent-schikking

**Assistent** zet de drie meest voorkomende acties vooraan:

| Knop | Ondertitel |
|---|---|
| **Opname starten** (of **Opname stoppen**, terwijl die loopt) | *op de kaart van de camera* / *loopt — hier stoppen* |
| **Laatste seconden opslaan** | *instant replay van het lopende beeld* |
| **Kop uitlijnen** | *centreren, wekken of preset aanvaren* |

Daarboven volgt een statusregel de camera — `Camera wordt gecontroleerd …`, `Camera <name> is klaar — het beeld loopt op <n> fps.`, `Camera <name> is verbonden — het beeld volgt nog.` of
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Al het overige — kop, presets,
beeldpad, verbinding, diagnose en het logboek — zit opgevouwen onder de uitklapper **Meer — kop,
presets, beeldpad, verbinding, diagnose**. **Cockpit** is de schikking die de rest van dit
hoofdstuk beschrijft; **Studio** zet de bediening links en een groot voorbeeld rechts.

### Status

| Regel | Betekenis |
|---|---|
| **Service** | servicestatus: `Windows-service actief` / `Windows-service gestopt` / `Windows-service wordt gestart …` / `Windows-service wordt gestopt …` / `geen Windows-service (ontwikkelbuild)` |
| **Besturingskanaal** | de verbinding van dit venster met de service: `verbonden (pipe '…')` of `niet verbonden — start de service en klik dan op Verbinden` |
| **Beeld** | ringgrootte, framesnelheid en weggeschreven frames van het actieve camerapad (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Kophoek** | laatst gelezen kopositie (`roll 0,0° · pitch 0,0° · yaw 0,0°`); vóór de eerste "Hoeken lezen" staat er `(not in status — query with "Read angles")` |
| **Wi-Fi-adapter** | de gebonden adapter + `ifIndex` — dit is wat twee camera's van elkaar onderscheidt; zonder selectie `(geen Wi-Fi-adapter geselecteerd — instellingen openen)` |
| **Camera** | gekoppelde camera (naam/serienummer) of `(niet gekoppeld)` |
| **NDI** | NDI-uitvoerstatus: `actief (1 receiver)` / `actief (waiting for receivers)` / `off` / `runtime not found` / `onbekend`. Zolang de runtime ontbreekt, opent een knop **NDI-runtime downloaden** naast de regel de officiële pagina (ndi.video). Details: §17. |
| **Hardware** | wat de **camera zelf** meldt: `accu 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Alleen gemelde waarden worden getoond — heeft de camera nog niets gestuurd, dan staat er `nog geen melding van de camera` in plaats van een 0. De regel wordt **oranje** bij een accu onder 15 %, een bijna volle kaart of een hoge sensortemperatuur (een opname is rood, een waarschuwing is oranje — haal ze niet door elkaar). Dezelfde waarden verschijnen in `GET /api/status` zolang het lokale bedienings-endpoint aan staat. Details: §20. |
| **Beeldkwaliteit** | wat de service **werkelijk** berekent: `off`, of bijv. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. De schakelaars staan in de serviceregistratie en alleen de service kent ze — de app geeft ze hier alleen weer. Een service die te oud is om het veld te kennen, meldt `onbekend (oudere service)` in plaats van een gegokte regel. Details: §18. |

### Beeld

* **Display teruggeven** — geeft het display van de camera terug; het livebeeld pauzeert.
* **Beeld terughalen** — haalt het livebeeld terug nadat het display is teruggegeven.
* Opmerking in het venster: cameradisplay en livebeeld sluiten elkaar in de huidige
  LunaBridge-build uit. Of **beide tegelijk** mogelijk is, is een **open controlepunt** van deze
  projectfase (de Android-app van de camera kan beide; voor LunaBridge is het nog niet gemeten). Details: §9.

### Opname en tracking

| Element | Werking |
|---|---|
| **Opname starten** / **Opname stoppen** | opname **op de camera** met de daar ingestelde waarden — het livebeeld blijft lopen. De regel **Opname:** toont `gereed`, `opname loopt: <name>, <n> s` (lampje rood) en na het stoppen `Opname opgeslagen: <path>` — dat pad staat **op de camera**, niet op de pc. |
| **Deep tracking starten** / **Deep tracking stoppen** | als één druk op de joystick van de camera: de camera zoekt zelf het onderwerp en volgt het. De regel **Deep tracking:** toont `off` of `actief <values>`. |

### Live-voorbeeld in de app

* **Voorbeeld tonen** toont het camerabeeld **in het venster** (dezelfde frames als in OBS, maar
  zonder iets naar buiten te sturen). Het voorbeeld leest hetzelfde beeldgeheugen als de virtuele camera,
  en daarom lopen stream, voorbeeld en opname tegelijk; de gevolgde rechthoek wordt er in het rood
  overheen getekend. Zonder beeld staat er `nog geen beeldgeheugen van de service`.

Opname, deep tracking en voorbeeld in detail: §10.

### Services en verbinding (service, verbinding, beeldkwaliteit, geometrie)

Deze knoppen en velden zitten in de **Cockpit**- en **Studio**-schikking in de uitklapbare groep
**Services en verbinding — service, verbinding, beeldkwaliteit, geometrie** onder de tabbladen; in de
**Assistent** staan ze onder *Meer*. Het tabblad **Diagnose** ernaast toont de toestand van het
beeld en de stream.

| Knop/veld | Werking |
|---|---|
| **Camera-IP** | standaard `192.168.42.1` — wijzig alleen als de camera op een ander adres antwoordt. |
| **Verbinden** | verbindt dit venster met de actieve service (automatisch bij het starten). |
| **Wi-Fi verbinden** | brengt de adapter van deze camera terug op de camera-Wi-Fi zonder de Windows Wi-Fi-instellingen te openen (gebruikt het opgeslagen Windows-profiel). De service probeert dit al bij het starten — de knop is voor een verbinding die later wegviel. |
| **Service starten** / **Service stoppen** | start/stopt de Windows-service (starten kan beheerdersrechten vereisen). Als die al loopt, gebeurt er niets. |
| **Beeld opnieuw starten** | eerste hulp wanneer het beeld vastloopt. |
| **Beeld stoppen** | beëindigt de live-uitzending netjes — de camera krijgt zijn display terug. |
| **Beeldkwaliteit van de service** | een keuzelijst met kant-en-klare profielen (720p zoals voorheen, 1080p Lanczos, met/zonder CAS-verscherping, met/zonder GPU, 1440p) plus de knop **Toepassen**. De lijst staat op de **werkelijke** toestand van de service: alleen wanneer pipeline *en* beeldformaat exact met een profiel overeenkomen, is het vooraf geselecteerd; anders is er niets geselecteerd en zegt de regel eronder wat de service meldt — een verkeerd voorgeselecteerd profiel zou een bewering zijn over een instelling die niet draait. **Toepassen** vraagt om beheerdersrechten (UAC), start de service opnieuw (het beeld valt enkele seconden weg) en is alleen beschikbaar voor de **geïnstalleerde** versie. Details: §18. |

**Eén exemplaar per camera.** De service draait normaal automatisch op de achtergrond.

### Camerakop

Sleep een schuifregelaar en laat los — de kop gaat naar die positie. De regelaars houden de **doel**waarden
vast, de hoekregel erboven toont de **werkelijke** positie.

| Element | Betekenis |
|---|---|
| **Pannen** | −180° … +180°. 0° kijkt naar voren, ±180° naar achteren. Tussen ongeveer −58° en −120° ligt een **geblokkeerde sector** (aanslag); waarden daarachter (tot −180°, linksachter) zijn bereikbaar door direct te klikken. |
| **Kantelen** | −60° … +90°. Onder −60° loopt de kop tegen zijn aanslag, daarom eindigt de regelaar daar. |
| **Objectief** | **Groothoek** of **Telelens** — welk objectief is gemonteerd. De telelens verschuift het **hele** zoomvenster: 4.5× … 22.5× in plaats van 1× … 15×. Het bereik en de ankerpunten van de regelaar volgen dit. De uitlezing blijft in de eigen schaal van het objectief; de service rekent die om voor de camera (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), anders accepteert de camera de waarde niet. |
| **Zoom** | 1× … 15× op de groothoek, 4.5× … 22.5× met de telelens. De camera heeft vaste sprongpunten (groothoek 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); daartussen is het bereik **traploos**. Hetzelfde commando als de zoombalk van de app (cmd 9). De lens loopt geleidelijk aan in plaats van te springen — de regel eronder toont de waarde die **terug uit de camera is gelezen**, gelezen tot die tot stilstand komt. Waarden buiten het venster worden door de camera **genegeerd**, niet begrensd — daarom eindigt de regelaar daar. |
| **Zoom 1×** (**Zoom 4.5×** met de telelens) | terug naar het begin van het zoomvenster — de waarde waar de camera zelf op terugvalt bij een moduswijziging. |
| **Hoeken lezen** | leest de huidige positie terug uit de camera. |
| **Midden (0°/0°/0°)** | beweegt naar de middenstand. |
| **Kop wekken** | wekt een slapende kop. Een slapende kop **negeert positie-opdrachten** en meldt onzin — eerst wekken, dan lezen. |
| **De kop live bewegen terwijl de schuifregelaar wordt vastgehouden** | de kop volgt terwijl je sleept (max. ~20 opdrachten/s); zonder het vinkje beweegt hij pas als je loslaat. |

Rollen (rotatie) heeft **geen functie** op dit toestel.

### Logboek

Elke actie en elk antwoord van de service, inclusief de Wi-Fi-automatisering. **Wissen** leegt het deelvenster,
**Automatisch scrollen** houdt de nieuwste regel zichtbaar.

### Versie, update, logs, verwijderen, help

| Element | Werking |
|---|---|
| **Versie** | geïnstalleerde build (uit het bestand `VERSION` naast de EXE). |
| **Bij het opstarten naar updates zoeken** / **Nu controleren** | zoekt de nieuwste build op GitHub en installeert die op verzoek (§12). |
| **Help** | opent de korte gids in de app: zes stappen naar een beeld, Wi-Fi-hulp, probleemoplossing — plus knoppen voor deze handleiding als PDF en voor de map waarin die staat. Werkt zonder internet, dus ook in het camera-WLAN. |
| **Logs exporteren (ZIP)…** | verzamelt het GUI-logboek, de instellingen, de camerastatus, adapter-/netwerkgegevens en de servicelogs in **één ZIP-bestand** — dat is de bijlage voor een supportverzoek. |
| **Verwijderen…** | verwijdert de service en de virtuele camera; de instellingen in `C:\ProgramData\LunaBridge` blijven behouden. |

---

## 6. Een tweede camera (eigen adapter, eigen service)

Elke Luna Ultra krijgt **zijn eigen Wi-Fi-adapter** en **zijn eigen service**; beide camera's zijn
`192.168.42.1`, alleen de adapter (`ifIndex`) onderscheidt ze.

1. Koppel de tweede camera aan de **tweede** adapter (instellingen, §4.1/§4.2).
2. Voer **`Zweite-Kamera.cmd`** uit de ZIP **als beheerder** uit.
   Die vraagt alleen om de **adapterindex** (standaard `46` = `WLAN 4`) en de **SSID van de tweede
   camera** (Enter = afleiden uit de opgeslagen Windows-profielen). Dit maakt de service
   **`LunaBridge 2`** met de virtuele camera `LunaBridge 2 Virtual Camera`.
3. Wissel in de client bovenaan tussen camera's (**Camera beheren:**) — de regel **Wi-Fi-adapter**
   toont welke camera op welke adapter zit.

> Twee camera's op **één** adapter werken niet: Windows kan per adapter maar in één netwerk zitten.
> De verbinding valt dan weg of de koppeling komt nergens uit.

Vanuit de repository (ontwikkeling) is dit
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) met `-IfIndex` en `-WlanSsid`.

---

## 7. Wi-Fi-automatisering en weggevallen verbindingen

De service bezit de cameroverbinding — ook over herstarts van de pc heen.

**Bij het starten van de service:**

1. Camera-Wi-Fi is **al verbonden** → niets te doen, het logboek zegt het
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. Die is **niet verbonden** en de SSID is bekend (`--wlan-ssid`, door de installator ingesteld op basis van de
   koppeling) → er wordt verbinding gemaakt met het **opgeslagen Windows-profiel** en de service wacht op de verbinding
   (standaard tot 20 s, `--wlan-timeout-ms`).
3. Er is **geen** SSID ingesteld → de service leidt die af uit de opgeslagen Windows-profielen. Zijn er **twee**
   cameranetwerken opgeslagen, dan **gokt** hij niet — het logboek somt beide op en noemt de schakelaar:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Tijdens het draaien — de automatisering herhaalt zich:**

Het verbinden bij het starten is slechts de eerste poging. **Zolang er geen beeld binnenkomt**, probeert
de service het **eens per minuut** opnieuw (`--wlan-retry-sec`, standaard `60`; `--no-wlan-retry` schakelt het uit) — zo
kun je de camera later aanzetten zonder iets in te drukken. Zolang het beeld loopt, vraagt de service
niets en schrijft niets.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Alleen de **eerste** mislukking van een reeks bevat de volledige hint; de herhalingen noemen alleen de reden
(deze handleiding herhaalt zich niet elke minuut). Zodra het werkt, verschijnt de verbindingsregel in het
logboek — het beeld kan nu komen.

**Valt de verbinding later weg**, dan herstelt de knop **Wi-Fi verbinden** in het hoofdvenster die —
zonder de Windows Wi-Fi-instellingen. Er moet **één keer handmatig** verbinding met het netwerk zijn gemaakt: Windows
slaat het profiel bij de eerste koppeling op, en alleen zulke profielen kan de service verbinden.

**Meldingen in het logboek** (de belangrijke — precies zoals ze in het venster staan):

| Melding | Betekenis / wat te doen |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | verbinding wordt gemaakt. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | alles in orde, geen actie nodig. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | verbinding geslaagd. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | de camera is nooit handmatig op deze adapter verbonden (of de SSID is verkeerd gespeld). De opgesomde netwerken moeten bij de camera horen — anders is de verkeerde Wi-Fi-kaart geselecteerd. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapter ontbreekt/uitgeschakeld of zit in een andere pc. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | camera uit, buiten bereik, of zijn AP staat nog niet. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | koppel (§4.2) of voer de SSID in. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows weigerde de verbinding (bijv. een kapot profiel) — maak één keer handmatig verbinding met het netwerk en probeer het daarna opnieuw. |

De **service** meldt dezelfde automatisering in zijn eigen logboek (`C:\ProgramData\LunaBridge\logs`,
voorafgegaan door `[wlan ]`). Twee van die regels zijn van belang voor de installatie, omdat ze bij het starten
gebeuren en **niet** in het venster verschijnen:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Verdere serviceregels: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

De automatisering is **geen vervanging van de Windows-instellingen**: ze gebruikt bestaande profielen maar
maakt er geen aan. Na de eerste koppeling heb je de Windows Wi-Fi-lijst niet meer nodig.
Schakel haar uit met `--no-wlan`.

---

## 8. Draaien zonder de GUI (service handmatig)

De service is een gewone Windows-toepassing en kan direct worden gestart:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

De belangrijkste schakelaars:

| Schakelaar | Betekenis |
|---|---|
| `--ip` | camera-adres, standaard `192.168.42.1` |
| `--if-index` | **Wi-Fi-adapter voor deze camera** — zonder deze kunnen twee camera's niet van elkaar worden onderscheiden. Alleen terugvaloptie: het nummer kan na een herstart veranderen |
| `--if-guid` | **stabiele adapterbinding** — interface-GUID van dezelfde adapter (`Get-NetAdapter \| fl InterfaceGuid`). Wint van `--if-index`; ontbreekt de adapter, dan geldt de index |
| `--wlan-ssid` / `--wlan-profile` | maak bij het starten verbinding met het cameranetwerk (profiel) |
| `--wlan-timeout-ms` (standaard 20000) / `--no-wlan` | wachttijd voor de verbinding / de automatisering uitschakelen |
| `--wlan-retry-sec` (standaard 60) / `--no-wlan-retry` | de verbinding tijdens het draaien herhalen / geen herhaling |
| `--ffmpeg` | pad naar `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuele camera |
| `--no-vcam` | alleen streamen/decoderen, geen virtuele camera (diagnose) |
| `--log <file>` | logbestand |
| `--no-rewake` | de automatische herwekk-actie van de kop uitschakelen (§11) |
| `--no-stall` / `--no-stall-wake` | stilstand-bewaker uit / zonder de wekkakeladder (§9) |
| `--stall-rebuild <n>` | na n mislukte pogingen de TCP-sessie opnieuw opbouwen (standaard 6 ≈ 30 s, `0` = uit) |
| `--seconds <n>` | na n seconden afsluiten (0 = blijven draaien) — voor tests |

Zonder `--service` draait dezelfde EXE als consoleproces en blijft bestuurbaar via de GUI.

---

## 9. Display en livebeeld

* **Display teruggeven** geeft het display van de camera vrij, **Beeld terughalen** neemt het weer over.
* Bij het starten van live stuurt de service opdracht **118 `{1:5}`** (de kop uitklappen) en **nooit**
  118 `{1:1}` (het "inklap voor album" van de app).
* **Als de kop zich toch parkeert** (standby, vlak/grijs beeld) herkent de service dit aan de gedecodeerde
  frames zelf (`ParkedFrameDetector`) en wekt de kop opnieuw — hoogstens één poging per 15 s.
  Uitschakelen met `--no-rewake`.
* **Als het beeld vastloopt terwijl het besturingskanaal blijft antwoorden** (de teller `frames=` in
  `service.log` stopt met groeien, `connected=True`, en de camera bevestigt elke opdracht), zit het livepad
  **in de camera** vast — niet de ring, niet de virtuele camera, niet Wi-Fi. De service
  escaleert vanzelf, één stap per 5 s: `cmd 1`, vanaf de derde poging ook de wekklim
  (226/248/118), en vanaf `--stall-rebuild` (standaard: de zesde poging, dus na ongeveer 30 s) wordt de
  **TCP-sessie losgelaten en opnieuw opgebouwd**. Alleen een nieuwe sessie bouwt het livepad van de camera opnieuw op
  (gemeten 2026-12-01: een stilstand van zes minuten eindigde zodra een verse sessie er was). Elke stap wordt
  als regel `[stall]` gelogd (§14); uitschakelen met `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* De camera parkeert daarnaast vanzelf op zijn eigen **Auto Power Off**-timer wanneer er geen sessie loopt —
  stel die op het toestel in op *Nooit* als de kop uit moet blijven.
* **Open controlepunt:** of cameradisplay en livebeeld **tegelijk** mogelijk zijn.
  Vast staat dat de Android-app van de camera beide tegelijk kan; voor LunaBridge is dit niet
  gemeten. De notitie van de klant formuleert het als een **eigenschap van het toestel** ("Het eigen display van de camera
  en het livebeeld sluiten elkaar op het toestel uit — zo is de camera gebouwd en de
  officiële app gedraagt zich hetzelfde.") — tot nu toe is alleen de bevinding over **LunaBridge** onderbouwd;
  de uitspraak over het toestel zelf blijft open tot die is gemeten.

---

## 10. Opname, deep tracking en live-voorbeeld

Deze drie bedieningen sturen de **camera** aan, niet de pc. Ze lopen via de service (§5, "besturings-
kanaal") — de eigen app van de camera is **niet** nodig. Met twee camera's gelden ze altijd voor de
camera die bovenaan is geselecteerd: selecteer de camera, druk op **Verbinden** en gebruik dan de knoppen.

### Opname

| Element | Effect |
|---|---|
| **Opname starten** | start de opname **op de camera**; het livebeeld blijft lopen |
| **Opname stoppen** | beëindigt de opname en meldt de bestandsnaam; het bestand blijft op de camera |
| **Opname:** | statusregel met een lampje: `gereed` (lampje grijs), `opname loopt: <name>, <n> s` (lampje **rood**), na het stoppen `Opname opgeslagen: <path>` (lampje grijs) |

* **De opname loopt op de camera, met de daar ingestelde waarden** (resolutie, framesnelheid,
  formaat). LunaBridge stuurt alleen "start"/"stop" — er zijn **geen** opname-instellingen in de app.
  Wil je 4K of een andere framesnelheid, stel die dan op de camera in.
* **Livebeeld en opname sluiten elkaar niet uit** (gemeten 2026-12-04: ongewijzigd ~30 fps
  tijdens de opname, de sessie blijft bestaan). Het beeld naar OBS blijft lopen.
* **Het bestand staat op de geheugenkaart van de camera, niet op de pc.** Het getoonde pad is
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — het bestaat met opzet niet in het Windows-bestands-
  systeem. Om het te verkrijgen: sluit de camera via USB aan of gebruik de eigen app van de camera.
* **De bestandsnaam komt als apart bericht**, ongeveer drie seconden **na** het stop-commando —
  niet als antwoord daarop. Een kort lege regel is geen fout.
* Als er geen opname loopt, meldt het stoppen `Opname loopt niet (…)`; het commando doet dan
  niets.

### Deep tracking

| Element | Effect |
|---|---|
| **Deep tracking starten** | als **één druk op de joystick van de camera**: de camera zoekt zelf het onderwerp en volgt het |
| **Deep tracking stoppen** | stopt het volgen |
| **Deep tracking:** | `off` of `actief <values>` met de waarden die de camera meldt (`x=0.43 y=0.32 w=0.11 h=0.25`, alle 0…1, ten opzichte van het beeld) |

* **Detectie, geen handmatige selectie.** De camera vindt het onderwerp via object-/gezichtsdetectie.
  Zelf een kader tekenen (een doel kiezen) is iets anders en wordt hier niet gebruikt.
* **Na het stoppen blijft de camera detecteren** en meldt een kader — maar **volgt het onderwerp niet
  meer**. De statusregel gaat terug naar `off`. "Er komt een kader" lezen als "tracking loopt"
  geeft een gestopte tracking verkeerd weer.
* Vlak na het verbinden kan het starten **te vroeg** komen; de camera weigert het met een reden
  (`Tracking grijpt niet (…)`). Druk gewoon opnieuw.
* Het gevolgde kader wordt als **rood kader** in het live-voorbeeld (hieronder) getekend — alleen terwijl tracking
  loopt.

### Live-voorbeeld in de app

* **Voorbeeld tonen** toont het camerabeeld **in het venster** (ongeveer 230 px hoog) — om
  kader, scherpstelling en tracking te controleren zonder naar OBS te wisselen.
* Het voorbeeld leest **hetzelfde beeldgeheugen dat de virtuele camera vult**; het doet **geen tweede
  beeldopvraag** aan de camera (de camera zou een tweede verzoek laten vallen). Daarom lopen stream, voorbeeld
  en opname tegelijk.
* Als er `nog geen beeldgeheugen van de service` staat, is er nog geen beeld opgebouwd — voorbeeld en
  stream komen samen. Het beeld wordt alleen getoond, **niet** opgeslagen en nergens naartoe gestuurd; wat
  OBS/Teams ontvangen is dezelfde reeks frames.
* Servicelogregels blijven **Duits**, ook in de Engelse app (`service.log`), bijv.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Leven met de kop

* Slapende kop: druk eerst op **Kop wekken**, dan op **Hoeken lezen** — de **teruggelezen
  waarde** is het bewijs, niet het antwoord op het commando.
* Na een langere periode van inactiviteit parkeert de camera zichzelf; de service wekt haar bij het volgende beeld (§9).
* Posities worden in graden gegeven; bereikbaar zijn pan −180…+180° (geblokkeerde sector −58…−120°),
  tilt −60…+90°, roll zonder functie.

---

## 12. Update

* **Automatisch:** "Bij het opstarten naar updates zoeken" (standaard) controleert de GitHub-releasepagina. Als er
  een nieuwere build bestaat, wordt die gedownload, de **SHA256-controlesom** geverifieerd, het archief uitgepakt en de
  installer met UAC gestart. LunaBridge wordt vooraf gestopt en daarna opnieuw gestart. Instellingen in
  `C:\ProgramData\LunaBridge` blijven behouden.
* **Handmatig:** download de nieuwe ZIP, pak uit, voer `Install.cmd` uit — de installer herkent de bestaande
  installatie en behoudt de adapterbinding (`--if-guid`, plus `--if-index` als terugvaloptie) en het Wi-Fi-
  doel (`--wlan-ssid`). Als de bestaande installatie alleen `--if-index` kent, leidt de installer
  daar de GUID uit af terwijl de adapter nog onder dat nummer antwoordt.
  Byte-identieke bestanden worden niet aangeraakt, daarom werkt bijwerken over een lopende installatie.
* **Controlesom komt niet overeen** → er wordt **niets** geïnstalleerd (bescherming tegen kapotte downloads). Download de
  ZIP opnieuw van de releasepagina.

---

## 13. Verwijderen

* **Verwijderen…** in de client (verwijdert service en virtuele camera) **of**
* **`Uninstall.cmd`** uit de uitgepakte ZIP **als administrator** **of**
* **Apps en onderdelen** → *LunaBridge*.

Instellingen, logs en de opgeslagen camerakoppeling staan in `C:\ProgramData\LunaBridge` en blijven met opzet
bewaard — voor een volledige verwijdering verwijdert u die map handmatig.

---

## 14. Logs, diagnose, ondersteuning

**`Diagnose.cmd`** (in de ZIP) verzamelt een statusrapport van de pc (Windows-build, services,
adapters, virtuele camera) en schrijft het naast het script. **Logs exporteren (ZIP)…** in de client
verzamelt daarnaast het GUI-logboek, de instellingen, de camerastatus en de servicelogs.

Voor een ondersteuningsverzoek voegt u **één** export-ZIP bij en vermeldt u:

1. welke stap mislukt (installatie / koppeling / Wi-Fi / beeld / virtuele camera),
2. welke camera-build (serienummer) en welke adapter (de regel `Wi-Fi adapter`),
3. de logmelding **letterlijk** — bij Wi-Fi-problemen de regel uit §7 (de service logt in het Duits).

---

## 15. Probleemoplossing

| Symptoom | Waarschijnlijke oorzaak | Oplossing |
|---|---|---|
| `Control channel: not connected` | service loopt niet | **Service starten** (administrator), daarna **Verbinden**. |
| Geen beeld in OBS/Teams | verkeerd apparaat geselecteerd, of service gestopt | controleer de apparatenlijst (§1), **Beeld opnieuw starten**. |
| Beeld blijft zwart, kop ingeklapt | camera in standby | **Kop wekken**, stel `Auto Power Off` in op *Nooit*. |
| Koppeling vindt niets | camera uit / BLE bezet / verkeerde naam | zet de camera aan, maak de BLE-naam leeg, **Koppeling starten** opnieuw. |
| Koppeling lukt maar geen beeld | cameranetwerk niet verbonden | druk op **Wi-Fi verbinden**, controleer de logregels in §7. |
| Wi-Fi valt weg na standby | energiebesparing van de adapter | Apparaatbeheer → **Energiebeheer**: schakel "De computer mag dit apparaat uitschakelen om energie te besparen" uit. |
| Internet weg terwijl de camera loopt | camera op de enige Wi-Fi-adapter | gebruik een **tweede adapter** (§2). |
| Tweede camera levert geen beeld | dezelfde adapter, dezelfde ring | eigen adapter + eigen service (§6). |
| Virtuele camera ontbreekt na een update | filter niet geregistreerd | voer `Install.cmd` opnieuw uit (administrator). |
| Beeld scheef, meerdere keren verdubbeld, grijs (OBS/Teams/Zoom) | camerastream en ring hadden verschillende formaten — het filter is gebouwd voor een vaste 1280×720 | **Installeer de update** (§12): vanaf 1.1.7 schaalt de service de stream naar het ringformaat (uitgerekt tot 1.1.8 — zie de volgende rij). Als de ring nog steeds niet klopt, toont het filter **zwart** in plaats van een verschoven beeld en noemt `service.log` beide formaten ("WARNUNG: Ring liefert …") — exporteer de logs (§14). |
| Beeld loopt vast, besturingskanaal antwoordt, `frames=` in `service.log` stopt met groeien | camera levert geen video op deze sessie — haar livepad zit vast (geen Wi-Fi-, ring- of filterprobleem) | Vanaf **1.1.8** wacht de service ongeveer 30 s en bouwt de TCP-sessie zelf opnieuw op (§9); daarvoor **Beeld opnieuw starten** of de service opnieuw starten. Spoor: regels `[stall]` in het log (§14). |
| Beeld horizontaal uitgerekt of verticaal samengedrukt (verkeerde beeldverhouding in OBS/Teams/Zoom) | de camera streamt niet 16:9 (bijv. 4:3 of portret), terwijl ring en filter vast op 1280×720 staan. Tot **1.1.8** **rekte** ffmpeg de stream hard uit naar 1280×720 | **Installeer 1.1.10** (§12): de service schaalt met behoud van beeldverhouding en vult de rest op met **zwarte balken** — het beeld is dan correct, met zwart aan de zijkanten (of boven/onder). Spoor: `[stat ] Hinweis: Kamera streamt WxH …` in `service.log` (§14). |
| Niets is duidelijk | — | **Logs exporteren (ZIP)…** en §14. |

---

## 16. Bestanden in het pakket

| Bestand | Doel |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | installeren / verwijderen (administrator) |
| `Install-LunaBridge.ps1` | de installer die `Install.cmd` aanroept |
| `Zweite-Kamera.cmd` | de tweede service voor de tweede camera aanmaken |
| `install-lunabridge2.ps1` | het script daarachter (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | statusrapport van de pc |
| `Set-LunaBridgeQuality.ps1` | de beeldkwaliteit van een service wijzigen (flags + herstart); ook wat de knop **Toepassen** in de app aanroept (§18) |
| `VERSION` | versie van het pakket (de client toont die ook) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | deze handleiding als PDF |
| `README-INSTALL.md` / `.en.md` | korte installatiehandleiding |
| `THIRD-PARTY.md` / `.en.md` | licenties van de meegeleverde componenten van derden |
| `payload\` | programma's, ffmpeg, virtuele camera; `payload\client\help\` bevat de PDF's die de Help-knop opent |
| `payload\checksums.sha256` | controlesommen van alle pakketbestanden (de installer verifieert daartegen) |

## 17. NDI-uitvoer (OBS, vMix, DistroAV)

Elke service meldt zijn beeld daarnaast op het netwerk aan als **NDI-bron** — geen extra
software, geen tweede stream van de camera. De bron heet

    MACHINENAME (LunaBridge)        camera 1
    MACHINENAME (LunaBridge 2)      camera 2

De naam vóór de haakjes is de Windows-machinenaam; die komt van de NDI-runtime, niet van
LunaBridge. Precies die tekenreeks kiest u in OBS (DistroAV/NDI) of vMix.

**Kosten:** geen, zolang niemand kijkt. Zolang er geen ontvanger is aangesloten kopieert de service geen enkel
frame en verstuurt niets; pas wanneer een ontvanger verbindt wordt de ring gelezen. Let op de regel **NDI:** in
het hoofdvenster:

| Weergave | Betekenis |
|---|---|
| `actief (1 receiver)` | een ontvanger is aangesloten, er stromen frames |
| `actief (waiting for receivers)` | de bron is aangekondigd, niemand kijkt |
| `off` | NDI-uitvoer uitgeschakeld (`--no-ndi`) |
| `runtime not found` | de NDI-runtime ontbreekt op deze pc (gratis van ndi.video) |
| `onbekend` | de service is ouder dan deze functie |

**Vereiste:** de gratis NDI-runtime (NDI 5 of 6, "NDI Runtime" van ndi.video) op de machine die
de service uitvoert. Zonder die blijft LunaBridge ongewijzigd werken — alleen de NDI-regel meldt
`runtime not found`. Zolang dat het geval is, toont het hoofdvenster een knop **NDI-runtime downloaden**
naast de NDI-regel; die opent de officiële downloadpagina (ndi.video). De NDI Tools bevatten de runtime
en zijn gratis. NDI-ontvangers moeten op het normale LAN/WLAN zoeken — niet in het eigen geïsoleerde
AP-subnet van de camera `192.168.42.0/24`.

**Uitschakelen of hernoemen** — net als de naam van de virtuele camera een instelling bij de installatie:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # geen NDI-bron
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # andere bronnaam
```

Zonder argumenten staat NDI **aan** en draagt de naam van de virtuele camera (`--vcam-name`), dus
`LunaBridge` of `LunaBridge 2`. De instelling staat in de serviceregistratie; die later wijzigen
betekent het installatiescript opnieuw als administrator uitvoeren.

**Twee camera's, twee bronnen:** camera 1 en camera 2 lopen als aparte services met aparte ringen
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — daarom verschijnen er twee onafhankelijke NDI-apparaten in OBS,
die elk afzonderlijk kunnen worden opgenomen.

## 18. Beeldkwaliteit (schalen, GPU, verscherpen)

De camera stuurt **720p via Wi-Fi**. De service decodeert HEVC en plaatst NV12-frames in de gedeelde
ring waaruit de virtuele camera, het voorbeeld en NDI lezen. *Hoe* dat gebeurt, is een service-
instelling: de standaard is precies het gedrag dat u had, en op verzoek schaalt de service met Lanczos,
decodeert op de GPU en verscherpt contrastadaptief.

| Schakelaar | Waarden | Standaard |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= oud gedrag) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | aangekondigd formaat (ring, virtuele camera, NDI) | `1280` / `720` |

**Overhead en spiegel (`--flip`, `--mirror`).** `--flip on` draait het beeld 180° — voor
camera's die ondersteboven aan een truss of een galg hangen. Het is een echte rotatie, geen as-
spiegeling: de service berekent `hflip,vflip`. `--mirror on` spiegelt horizontaal (`hflip`), voor teleprompter en
spiegelopstellingen. Beide zitten **vóór** de gedeelde ring, dus ze worden één keer berekend en zijn dan tegelijk juist voor
de virtuele camera, NDI en het voorbeeld — niet drie keer.

In de app staan de twee schakelaars onder **Services & verbinding → Beeldgeometrie** ("180° draaien (overhead- of galgmontage)" en
"Horizontaal spiegelen"), met de knop **Geometrie toepassen** direct eronder. Net als schalen en
verscherpen horen ze bij de serviceregistratie, maar ze hebben hun eigen knop: **Geometrie
toepassen** schrijft **alleen** `--flip`/`--mirror` en start de service opnieuw (UAC) — grootte, opschaling en
verscherping blijven zoals ze zijn, omdat het script schakelaars die niet zijn opgegeven overneemt uit de
bestaande registratie. De knop **Toepassen** in het kwaliteitsblok hierboven schrijft de geometrie samen
met het geselecteerde profiel. Beide knoppen starten de service opnieuw en vereisen beheerdersrechten. Zolang
de geometrie van de lopende service onbekend is, blijven de schakelaars vergrendeld — beter om ze met rust
te laten dan per ongeluk een bestaande rotatie te annuleren.

**Pan/tilt volgen de rotatie.** Bij een gedraaid beeld keert de app de richting van de schuifregelaar en de presets
automatisch om, zodat "links" ook echt naar links gaat. Bij een gespiegeld beeld is de horizontale as
omgekeerd; bij 180° beide assen. Dit geldt voor de schuifregelaars, de pijltoetsen en de presets — een opgeslagen
preset vaart altijd naar dezelfde plek in het beeld, welke geometrie er ook loopt.

**Praktische opmerking over `--hwdec cuda`:** bij hardware-decoding worden de gedecodeerde frames teruggekopieerd van
VRAM naar het systeemgeheugen (`hwdownload`) voordat ze de gedeelde ring `LunaBridgeFrames` en NDI bereiken. Op een
zwakke iGPU betekent dit bij twee camera's met `--hwdec` dat deze terugleesactie tweemaal over dezelfde PCIe-bus loopt — voor
720p30 kan pure CPU-decoding (`off`) een lagere busbelasting en stabielere framesnelheden geven dan `--hwdec`.

**In de app wijzigen:** *Services & verbinding → Beeldkwaliteit van de service* → kies een profiel → **Toepassen**.
De lijst staat op de **werkelijke** toestand (zie §5): als pipeline *en* grootte met geen enkel profiel
overeenkomen, is er niets vooraf geselecteerd en zegt de regel eronder wat de service werkelijk meldt. **Toepassen** vereist beheerders-
rechten (UAC) en start de service opnieuw — het beeld valt enkele seconden weg. **Daarna nemen voorbeeld,
virtuele camera en NDI het nieuwe beeldformaat vanzelf over** — de app hoeft niet opnieuw te worden
gestart; het voorbeeld bouwt zichzelf op naar het nieuwe formaat. De camera-invoer in
Teams/OBS blijft; de virtuele camera wordt **niet** opnieuw aangemaakt, want dat zou
dubbele vermeldingen achterlaten.

**In een terminal wijzigen** (hetzelfde script dat de knop aanroept):

```powershell
# 1080p, Lanczos, GPU-decoding
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS-verscherping
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# kijken, niets wijzigen
.\Set-LunaBridgeQuality.ps1 -DryRun

# terug naar de standaard (720p, zonder filters)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# zonder herstart (de nieuwe flags gelden bij de volgende servicestart)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Het script vereist **beheerdersrechten** (het schrijft naar de serviceregistratie). Het wijzigt alleen
de kwaliteitsflags; cameranaam, Wi-Fi-adapter, NDI-naam en al het andere in de registratie blijven
zoals ze waren. Het logt naar `C:\ProgramData\LunaBridge\quality.log`.

**Bij het installeren of bijwerken** accepteert `Install-LunaBridge.ps1` dezelfde instellingen (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Een
update **zonder** die schakelaars behoudt wat de service al had — de instelling overleeft updates,
en bij het verwijderen verdwijnt ze samen met de service.

**Twee eerlijke opmerkingen.** Opschalen verzint geen detail: de bron blijft 720p, en de winst is *één* goede
schaalstap met Lanczos in plaats van een tweede, goedkope binnen Teams of OBS, plus CAS-verscherping
tegen de zachtheid die Wi-Fi-compressie achterlaat. 1440p/2160p maken het beeld groter, niet
beter. En de flags **moeten** overeenkomen met het beeldformaat van de ring — daarom leest de virtuele camera
het formaat uit de ring-header en meldt precies wat de service produceert; een formaat dat met de hand wordt gewijzigd
zonder serviccherstart geeft u geen beeld.

**Twee camera's:** de instelling hoort bij *één* service. Kies voor camera 2 de service `LunaBridge2`
(`-ServiceName LunaBridge2`), of schakel de camera om in de cameralijst van de app — de lijst toont
dan de waarden van die camera.

---

## 19. Presets, Stream Deck/Companion en tally

### Presets (vaste cameraposities)

Zes slots per camera. Elke slot is een knop in de balk boven de assen: **linkermuisklik vaart aan**,
**rechtsklik** opent het menu (aanvaren, opslaan/overschrijven, naam wijzigen, wissen). De knop **Positie
opslaan** slaat de huidige positie op een gekozen slot op.

Een preset onthoudt **pan, tilt, zoomstap en objectief** (groothoek of tele). Het objectief wordt eerst
aangestuurd, omdat de telelens het hele zoomvenster verschuift — een "6×" van de groothoek is daarna een ander
beeldformaat. De zoomstap wordt alleen toegepast als die binnen het bereik van het aangekondigde objectief past;
anders blijft de zoom zoals die is en is de beweging toch correct.

**Wat wordt opgeslagen is een meting.** Bij het opslaan leest de app de hoek terug uit de camera
in plaats van de stand van de schuifregelaar te nemen: de regelaar is het laatste *commando*, en een slapende kop heeft
dat nooit uitgevoerd. Na een handmatige beweging op de gimbal komt geen enkele preset meer overeen met de werkelijke hoek — de
markering van de slot verdwijnt dan vanzelf in plaats van te blijven branden.

Presets horen **bij de camera**, niet bij de lijst: ze worden opgeslagen onder de pipenaam van de service.
Twee camera's hebben dus aparte sets, en het hernoemen van een camera in de UI laat ze niet verloren gaan. Ze
staan in `settings.json` naast de andere instellingen.

| Toets | Effect |
|---|---|
| `Ctrl+1` … `Ctrl+6` | preset 1–6 aanvaren (ook op het numerieke toetsenblok) |
| `Ctrl+R` | opname starten/stoppen |

De sneltoetsen werken zolang het hoofdvenster focus heeft — welk veld er ook is geselecteerd.

### Lokaal bedienings-endpoint (Stream Deck, Companion)

Een kleine HTTP-dienst op **`127.0.0.1`**, standaard **uit**. Schakel die in bij de **Instellingen**
("Lokaal bedienings-endpoint", standaardpoort **17823**). Hij luistert alleen op de loopback, dus van buitenaf is hij niet
bereikbaar; een programma dat een poort opent doet dat alleen op een expliciet verzoek.

| Aanroep | Effect |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | preset aanvaren |
| `POST /api/recording/start` | opname starten |
| `POST /api/recording/stop` | opname stoppen |
| `POST /api/recording/toggle` | opname omschakelen |
| `POST /api/tracking/toggle` | deep tracking omschakelen |
| `POST /api/patrol/start` | de pendelbeweging starten (eindpunten en snelheid uit de instellingen) |
| `POST /api/patrol/stop` | de pendelbeweging beëindigen (niet pauzeren — een afstandsbediening heeft geen hervatknop) |
| `POST /api/patrol/toggle` | de pendelbeweging omschakelen |
| `POST /api/replay/save` | de instant-replay-buffer opslaan |
| `GET /api/status` | status als JSON |

Antwoorden zijn JSON — fouten ook, zodat `curl | jq` niet struikelt over een HTML-pagina. Een onbekend pad geeft
`404`, een verkeerd werkwoord `405` (een `GET /api/recording/start` schakelt niets om), een preset buiten 1–6
`400`. De status komt uit dezelfde poll die het venster toont; commando's werken die direct bij, dus een
query vlak na een `POST` meldt niet de toestand van daarvoor. Velden die de service niet kent,
worden **weggelaten** uit de JSON in plaats van `0` te melden — "onbekend" en "0 %" zijn verschillende
uitspraken.

```powershell
# kijken
curl.exe -s http://127.0.0.1:17823/api/status | jq

# preset 3 aanvaren, opname omschakelen
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# pendelbeweging aan en weer uit
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

In **Bitfocus Companion** volstaat een *Generic HTTP*-knop met `POST` naar
`http://127.0.0.1:17823/api/preset/3`; een statusveld leest `GET /api/status` en toont
bijv. `Recording` of `Tally`. **Let op:** `/api/replay/save` schrijft de gebufferde seconden naar een clip op
schijf — de **service** moet daarvoor met `--replay-seconds <seconds>` lopen. Zonder buffer antwoordt de aanroep
eerlijk `409` met een reden (`der Dienst läuft ohne Instant-Replay-Puffer`) in plaats van
succes te melden; het geschreven pad staat in `Detail`. Zie hoofdstuk 24.

### Opname en tally-indicatie

Op het voorbeeldbeeld toont de app wat de camera en de NDI-ontvanger melden:

| Indicatie | Betekenis |
|---|---|
| rood kader + `REC` | de camera neemt op |
| groen kader + `PROGRAMMA` | een NDI-ontvanger heeft het beeld op zender (OBS DistroAV, vMix, TriCaster) |
| oranje kader + `PREVIEW` | een NDI-ontvanger toont het in voorbeeld |

De tally komt uit `NDIlib_send_get_tally` in de NDI-verzender van de service en verschijnt ook in
`GET /api/status` (veld `Tally`). Ontbreekt de NDI-runtime of meldt de service niets over
de tally, dan toont de app **geen** kader: een groen kader zou hier een bewering zijn, en „niemand neemt het
beeld af" en „ik weet het niet" zijn niet hetzelfde.

---

## 20. Hardwaretelemetrie van de camera (accu, SD-kaart, temperatuur)

De regel **Hardware:** in de statusbalk toont wat de camera over zichzelf meldt — niet wat
LunaBridge aanneemt:

| Meting | Bron in de camera |
|---|---|
| `accu 99 %` | melding 8195/8196 (`BatteryInfo.level`); zonder schaalveld is de waarde al een percentage |
| `op netstroom` | `power_type = ADAPTER_` in hetzelfde bericht — dat is netstroombedrijf |
| `accu 31 °C` | `BatteryInfo.temperature`, als de camera die stuurt |
| `SD vrij 100 GB van 128 GB` | antwoord op `cmd 166` (`GetStorageResp`) of melding 8198 |
| `geen SD-kaart`, `SD-kaart vol`, `SD-kaart niet geformatteerd`, … | `card_state` uit hetzelfde antwoord |
| `opneembaar 1:30` | melding 8225 (`StorageEncRemainInfo.record_time`, veld 1) |
| `camera 38 °C` | melding 8214 (`TempState.value`), met `heet!` bij `HIGH`/`HIGH_SHUTDOWN` |

**Wat bewust niet wordt getoond.** Heeft de camera nog niets gemeld, dan staat er
`nog geen melding van de camera` — niet 0. Het verschil is belangrijk: een gemelde accu van 0 % betekent „bijna
leeg", een ontbrekende melding betekent „ik weet het niet". Een weergave die beide op één hoop
gooit, zou een opname afbreken die nog loopt. Om dezelfde reden **laat** `GET /api/status` onbekende velden
volledig **weg** in plaats van ze als 0 of een null-plaatsvervanger te sturen.

**Kleur.** De regel wordt **oranje** wanneer de accu onder 15 % zakt, minder dan 5 % van de kaart
vrij is, de kaartstatus opnemen niet toestaat, of de temperatuur `HIGH` meldt. Oranje is een
waarschuwing; een opname zelf is **rood** (zie §19). Een besturingsscript kan dezelfde waarden uit
`/api/status` lezen (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Waarom het kaartniveau wordt opgevraagd.** De accu komt vanzelf binnen (8195); het kaartniveau niet —
melding 8198 komt alleen bij een wijziging (kaart in/uit, formatteren), terwijl het bestand tijdens een
opname blijft groeien. De service vraagt daarom elke 30 seconden `cmd 166` op zolang de verbinding actief is, zodat
de waarde hoogstens een halve minuut oud is.

**Verificatiestatus.** De veldnummers en enumwaarden komen uit de APK-dump; de decoder is
vastgezet op een byte-exacte opname van een echt accubericht en gedekt door unit tests
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Het vergelijken van de **getoonde** waarden met een
draaiende camera (accu, kaart, temperatuur) staat nog open — tot dan geldt: de regel toont alleen
wat gemeld is, maar of de camera werkelijk elke waarde stuurt, is niet gemeten.

## 21. De camera-Wi-Fi aan precies één adapter binden

Onder **Wi-Fi-adapter** in de instellingen staat een knop **Profiel uitsluitend aan deze adapter binden**. Die
schrijft het Windows-Wi-Fi-profiel van de camera naar de geselecteerde adapter en **verwijdert het van elke andere
draadloze adapter** — de stap die je anders met de hand in de Windows-Wi-Fi-lijst zou typen: naar de
SSID zoeken, het wachtwoord invoeren en hopen dat de ingebouwde kaart de camera niet als eerste vindt.

**Waarom het opruimen het eigenlijke punt is.** Een profiel dat zonder `interface=` is opgeslagen, wordt op
**elke** draadloze adapter aangeboden. Windows verkiest dan het camera-AP (192.168.42.x) boven het thuisnetwerk zodra
dat binnen bereik is — de internetverbinding valt midden in een opname weg zonder zichtbare
oorzaak. Op een machine met drie draadloze adapters (ingebouwd, twee USB) belandt het cameraprofiel daardoor
op alle drie, hoewel het op één thuishoort. Dat is het normale geval na een wissel.

**Waar SSID en wachtwoord vandaan komen.** Uit de **koppeling** (§4). Zonder die koppeling schrijft de knop geen
profiel en zegt dat ook. Een LAN-adapter kan geen Wi-Fi-profiel dragen; staat die in de lijst, dan weigert de knop,
in plaats van een netsh-fout te produceren die op een echt probleem lijkt.

**Het logboek lezen.** Elke regel heeft een soort en een uitkomst:

| Soort | betekent |
|---|---|
| `Preflight` | gecontroleerd of opgeruimd **vóór** het schrijven (inclusief vervangen van een oud profiel) |
| `OtherAdapter` | profiel van een andere adapter verwijderd (of: was daar niet aanwezig) |
| `Import` | profiel naar de gekozen adapter geschreven — voor alle gebruikers, zodat de service kan verbinden |
| `Verify` | profiellijsten **teruggelezen** — alleen deze regel beslist |

De reden voor die laatste regel: `netsh wlan add profile` meldt „geslaagd" zelfs wanneer er niets bruikbaars
uit voortkwam, en de exitcode is onbetrouwbaar. Een `Import/Ok` is daarom geen bewijs. Klaar betekent
`Verify/Ok` op de doeltadapter **en** `Verify/Ok` op elke andere.

**Een profiel vervangen — en wat de knop in het hoofdvenster anders doet.** De knop in de instellingen
vervangt een bestaand profiel; de lopende camera-Wi-Fi valt kort weg. De gedachte: het wachtwoord
van de camera is maatgevend, een profiel uit een eerdere koppeling draagt de oude sleutel en mislukt
met „kan geen verbinding maken" terwijl alles ingesteld lijkt. De knop **Wi-Fi verbinden** in het hoofdvenster
werkt anders: die maakt een **ontbrekend** profiel aan (zelfde volgorde, daarna opnieuw verbinden) maar laat een
**bestaand** profiel met rust — zodat een lopende verbinding niet door één klik wordt verbroken. Hij stelt alleen
iets in wanneer de adapter degene is die **in de instellingen is gebonden**: alleen dan horen SSID, adapter en adapter-GUID
aantoonbaar bij elkaar. Voor een tweede camera kent alleen de service de adapter — daar wordt niets
geschreven, in plaats van het profiel van de eerste camera op de verkeerde adapter te zetten.

**De keuzelijst toont alleen kaarten die een profiel kunnen dragen.** De virtuele `LAN-Verbindung*`-adapters
die Windows naast elke Wi-Fi-kaart zet (Wi-Fi Direct) melden zich als draadloos maar staan niet in de
lijst: een profiel op zo'n adapter wordt nooit gebruikt. Wat in de lijst overblijft, is wat ertoe doet — de
ingebouwde kaart en de USB-dongles.

**Wat de knop niet doet.** Hij installeert geen stuurprogramma, hernoemt geen adapter en raakt de BLE-koppeling niet aan. De
**service** neemt de gekozen adapter pas over wanneer je de instellingen **opslaat** (hij bindt via
`--if-guid`, zie §8).

**Verificatiestatus.** De volgorde is getest tegen een gesimuleerde `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): volgorde, het opruimen van de andere adapters,
vervanging en de verificatiestappen. Gemeten op een echte opstelling (2026-12-05, drie draadloze
adapters): na het binden draagt camera 1 (`WLAN 3`) precies `Luna Ultra XXXXXX.OSC`, camera 2
(`WLAN 4`) precies `Luna Ultra 9SVKRS.OSC`, en de internetkaart (`WLAN 2`) draagt **geen** Luna-
profiel; beide services melden daarna `connected=True` bij 30 fps. Wat ongemeten blijft, is het
geval „kaart omwisselen en meteen binden" — daar is de **volgorde** bewezen, het gedrag van Windows bij
het importeren op een **pas aangesloten** USB-adapter niet.

## 22. Opnamen van de geheugenkaart van de camera halen

De knop **Opnamen…** in de kop van het hoofdvenster (naast **Instellingen**) opent de clipbrowser: de
video's die op de kaart **in de camera** staan — bekijk ze en haal ze naar de
pc zonder de kaart te verwijderen.

| Kolom | Bron |
|---|---|
| `Bestand` | `GET_FILE_LIST` (cmd 13) — **één** rij per opname, ook al staan er twee bestanden op de kaart (zie hieronder) |
| `Opgenomen` | `GET_FILEINFO_LIST` (cmd 38); als de camera zwijgt, overgenomen uit de **bestandsnaam** van de camera — gemarkeerd met `(from the file name)` |
| `Lengte` | alleen cmd 38 — anders `–`, nooit geraden |
| `Grootte` | antwoord in de header van de bestandsdienst van de camera, ingevuld nadat de lijst is getoond |

**De lijst komt via de service; de download gaat rechtstreeks naar de camera.** De camera staat
precies **één** besturingsclient toe: als de browser een tweede keer verbinding zou maken, zou de camera de
lopende livesessie laten vallen (gemeten 2026-12-06 — het beeld viel weg). De lijst wordt daarom door de
**service** in zijn eigen sessie opgehaald (cmd 13/38 via het besturingskanaal); alleen de bestanden zelf gaan
rechtstreeks naar de camera, via zijn HTTP-bestandsdienst (`192.168.42.1`). Die dienst ondersteunt ook byte-
bereiken (Range).

**Twee bestanden, één opname.** Naast elke opname bewaart de camera `VID_*.mp4` en de
lageresolutiekopie `LRV_*.lrv` (het voorbeeldmateriaal van de telefoon-app) — dezelfde tijdstempel op beide. De
browser voegt ze samen tot **één** rij; het echte bestand `VID_*.mp4` is wat wordt getoond en gedownload.

**Waarom de grootte een omweg nodig heeft.** Op `HEAD` antwoordt de camera met `405 Not Allowed` (nginx 1.24.0) — een
query van alleen headers voor de grootte bestaat daar niet. Daarom wordt een verzoek om **één** byte gestuurd
(`Range: bytes=0-0`); de camera antwoordt met `206 Partial Content` en
`Content-Range: bytes 0-0/<total size>`. De body wordt nooit gelezen — alleen headers gaan over de lijn. Groottes
worden **nadat** de lijst er staat opgehaald (zes tegelijk), zodat een camera die geen lengte meldt de
lijst niet ophoudt; zonder antwoord blijft de grootte `onbekend`.

**Downloaden.** Kies een doelmap (standaard: de map Video's van de gebruiker), en dan **Alles downloaden…** of
**Selectie downloaden…**. Zonder selectie downloadt **Selectie downloaden…** alles. Bestanden worden
**na elkaar** opgeslagen — de camera moet tijdens het schrijven blijven streamen:

- Het bestand wordt eerst naar `<target>.part` geschreven en pas na de laatste byte hernoemd. Een afbreking (camera
  weg) laat dus een duidelijk **onvoltooid** `.part` achter en nooit een halve MP4 die compleet lijkt.
  **Annuleren** doet precies dat — het `.part` blijft staan als bewijs.
- Een naam die al bezet is, krijgt ` (1)` erachter: een download overschrijft nooit een bestaande
  opname.
- Elk bestand wordt afzonderlijk gemeld, nooit als batch: een bestand dat midden in de lijst mislukt, geldt niet als
  geslaagd. Aan het eind staat er `x of y saved to <folder>` plus het aantal mislukkingen.

**Op de kaart wordt niets gewijzigd.** Er is hier geen verwijderen, geen hernoemen en geen
overschrijven — alleen lezen en downloaden.

**Verificatiestatus.** Gemeten tegen de echte camera (2026-12-06, camera 1, echte kaart met
39 opnamen): `cmd 13` levert 78 items op (`VID_*.mp4` + `LRV_*.lrv` per opname), `cmd 38` blijft
zwijgen — daarom komt de datum uit de bestandsnamen en blijft de **lengte** open. Een download over hetzelfde
pad is live uitgevoerd: **53.4 MB**, byte-exact de grootte die de camera in `Content-Range` aankondigde.
Gedekt door unit tests (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: groepering, naamopbouw, naamconflict, `.part`-verloop) en de
schakelaars `--filelist`, `--filesize`, `--download` van `LunaBridge.Probe`.

**Wat bewust nog ontbreekt.** De **miniaturen** uit de extensie-pijplijn zijn **niet**
geïmplementeerd — de lijst toont naam, datum, lengte en grootte, geen stilstaand beeld. En zolang de camera
cmd 38 niet beantwoordt, blijft de kolom `Lengte` leeg; dat is een eigenschap van de camera, geen
weglating.

---

## 23. Pendelbeweging en tracking-offset

Twee onderdelen voor het beeld die bij elkaar horen: de camera moet **uit zichzelf bewegen** (heen en weer pannen
tussen twee posities) — en terwijl die een persoon volgt, moet die persoon **niet dood in het
midden** zitten maar goed in het kader gecomponeerd. Beide staan in het tabblad **Camera** van het hoofdvenster (onder
*Meer* in de schikking Assistent).

### Pendelbeweging („vloeiende pendelbeweging")

Twee opgeslagen posities, heen en weer daartussen — langzaam en gelijkmatig, niet in sprongen. De eindpunten zijn
**preset-slots**: kies *van* en *tot* (1–6), plus `speed` in graden per seconde en `dwell per end`
in seconden. **Pendelbeweging starten** begint, **Pendelbeweging stoppen** beëindigt haar.

| Veld | Bereik | Standaard |
|---|---|---|
| Snelheid | 0.5 … 60 °/s (daaronder staat hij stil, daarboven is het een sprong) | 6 |
| Stop aan elk uiteinde | 0 … 3600 s | 3 |

**Waarom het niet hakkelt.** De pendelbeweging stuurt de **virtuele stick** van de camera aan (`cmd 226 MOVE` met een
`VirtualRC`-payload, vrijgegeven met een lege `VirtualRC`) in plaats van doelhoeken aan elkaar te rijgen. Een keten van
doelen start voor elke afzonderlijke stap een nieuwe ramp-in/ramp-out en ziet eruit als een stappenmotor; een stick-
uitslag is een **snelheids**opdracht, en de kop beweegt vloeiend tot die wordt vrijgegeven. De overzetverhouding is
op het toestel gemeten (2026-12-07): stick 10 → **0.68 °/s**, stick 30 → **2.05 °/s**, stick 60 →
**4.13 °/s**, dus lineair met **0.0688 °/s per stick-eenheid**. Als de camera de rijopdracht weigert,
zegt het log dat (`Pendelbeweging: de camera heeft de rijdopdracht geweigerd (<reason>) — de beweging loopt, maar niet vloeiend.`) in plaats van te doen alsof de pendelbeweging vloeiend is.

**Vasthouden in plaats van tegenvechten.** Elke handmatige beweging van de kop — **midden**, een preset aanvaren, een ruk aan een
as-schuifregelaar — **houdt** de pendelbeweging tegen in plaats van dat twee plekken tegen elkaar in regelen. Hetzelfde
gebeurt zodra **deep tracking** inschakelt: dan is de kop nodig. In beide gevallen zegt de statusregel *waarom*
die werd tegengehouden („ingreep aan de kop", „tracking loopt"). Eén klik op **Pendelbeweging stoppen** hervat
op dezelfde plek, een tweede beëindigt haar definitief.

**Wat niet werkt.** Terwijl de pendelbeweging loopt, zijn eindpunten, snelheid en stop **vergrendeld** (ze midden
in de beweging wijzigen zou de lopende regellus half ombuigen). *Van* en *tot* mogen niet dezelfde
plek zijn, en een leeg slot wordt gemeld in plaats van er stilletjes naartoe te rijden. De pendelbeweging hoort bij de
**camera** — de instelling staat in `settings.json` onder de kanaalnaam van de service, en een kanaalwissel
neemt haar over (en houdt een lopende pendelbeweging tegen).

### Tracking-offset (compositie tijdens deep tracking)

Deep tracking centreert de gevolgde persoon zelf. Voor de regel van derden moet de persoon echter
**naast** het midden staan. Het selectievakje **Persoon op deze plek houden** schakelt dit in, de
`X` (rechts/links) en `Y` (omhoog/omlaag) schuifregelaars stellen de plek in, en **Vaste posities** biedt dezelfde negen
plekken als de Insta360-app.

**De plek wordt één keer ingesteld; de camera houdt die zelf.** Een wijziging stuurt `cmd 244 SET_PRESET_COMPOSITION`
**één keer** — de opdracht draagt het **punt** waarop het midden van de persoon moet zitten (een kadedeel, zie
hieronder) samen met de **markergeometrie** van de app (`0.0591 × 0.1051`); daarna doet de eigen
regellus van de camera het volgen. Er is geen gesloten lus in de pc meer: een eerdere build stuurde
kleine hoekstappen op een tick van 250 ms, en die ticks las de camera als een nieuwe start van zijn eigen
regelaar en liet het beeld schokken. De camera meldt de compositie nooit terug (er is geen
`8318`-bericht), dus kijkt de interface zelf naar het tracking-kader `0x85` om te zien of de plek
werkelijk is geland.

**De offset is in kadefracties, niet in graden.** `X = 0.15` betekent „naar rechts met 0.15 van
de kaderbreedte" — en dat blijft dezelfde compositie of je nu op de groothoek zit of op 22×
tele; in graden zou dezelfde waarde bij inzoomen een compleet ander beeld zijn. De schuifregelaars
lopen van ±0.45 (bij 0.45 zit de persoon bijna tegen de rand) en staan standaard op 0. **Vaste posities** zet de
schuifregelaars op een van negen plekken; die wordt daarna via exact dezelfde berekening verzonden als vrije
fijnafstelling.

| Vaste positie | x | y |
|---|---|---|
| Links | 0.267 | 0.447 |
| Midden | 0.470 | 0.447 |
| Rechts | 0.674 | 0.447 |
| Linksboven | 0.267 | 0.224 |
| Boven | 0.470 | 0.224 |
| Rechtsboven | 0.674 | 0.224 |
| Linksonder | 0.267 | 0.671 |
| Onder | 0.470 | 0.671 |
| Rechtsonder | 0.674 | 0.671 |

(x naar rechts, y omlaag; dit zijn de negen rasterpunten van de app als kadefracties.)

**De statusregel** onder het blok zegt waar de plek staat:

| Regel | Betekenis |
|---|---|
| `Offset uit.` | het selectievakje is uitgeschakeld. |
| `Geen offset — de camera centreert zelf.` | ingeschakeld, maar X en Y zijn 0. |
| `Wacht op deep tracking (het kader moet zichtbaar zijn).` | ingeschakeld, maar nog geen tracking-kader. |
| `Plek wordt ingesteld …` | de opdracht is onderweg. |
| `Houdt <spot> — de camera heeft opnieuw gekaderd (<n>× ingesteld).` | het tracking-kader is naar de plek verschoven. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | verzonden, maar het kader is (nog) niet verschoven. |
| `De camera heeft de plek niet bevestigd — nieuwe poging volgt binnenkort (niet in het ritme van de lus, zodat het beeld niet schokt).` | een mislukte instelling wordt opnieuw geprobeerd met groeiende pauzes (0.6 s, dan tot 4 s), niet op de tick van de lus. |

**Op het toestel gemeten (2026-12-07).** Met het doel op `x 0.267 / y 0.447` verschoof het onderwerpkader
van `0.400 / 0.191` naar `0.149 / 0.111` en kwam tot rust met zijn midden op `0.295 / 0.454` — de gevraagde
plek, binnen een honderdste van het kader. De bovenste rij (`y 0.223`) wordt tegen de kaderrand geklemd wanneer het
persoonskader hoog is: de markering kan die niet bereiken en de camera pint die bovenaan vast — dat is het
eigen gedrag van de camera, geen fout in de client, en het is wat de app ook toont. Omdat de
camera de compositie nooit terugmeldt (geen `8318`), is „geaccepteerd" niet „vastgehouden", en daarom
kijkt de interface zelf naar het tracking-kader en schrijft „heeft opnieuw gekaderd" of „nog niet merkbaar
opnieuw gekaderd". En de linkerrand is niet de plek: de opdracht wil het **midden**punt —
de grootte van de persoon sturen in plaats van de markering laat de opdracht lijken alsof die niets doet.

### Via het lokale bedienings-endpoint

`POST /api/patrol/start`, `/api/patrol/stop` en `/api/patrol/toggle` schakelen de pendelbeweging (§19). In
`GET /api/status` verschijnt hun status als de velden **`Patrol`** („Pendelt slot 1 ↔ slot 3 …", afwezig
wanneer de pendelbeweging uit staat) en **`TrackingOffset`** („X +0.15 / Y 0", afwezig zonder lopende offset) —
zodat een regiekamer „uit" kan onderscheiden van „de service kent dat veld niet".

### Verificatiestatus

Beide zijn gedekt door **unit tests** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): de rechtuitheid en timing van de pendelbeweging, het keren en het stoppen, de geforceerde
pauze, en de plekberekening en toestandsovergangen van de offset.

**Op het toestel gemeten (2026-12-07).** De stick-overzetting van de pendelbeweging is lineair met **0.0688 °/s per
stick-eenheid** (stick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), en de offset is tegen een echt
persoon gemeten: met het doel op `x 0.267 / y 0.447` kwam het kader tot rust met zijn midden op `0.295 / 0.454`.
Wat open blijft, is dat dit losse metingen zijn — of hetzelfde geldt voor elk kader en
elke persoon is de volgende meetstap, geen afgerond resultaat.

---

## 24. Instant replay op de pc

De laatste seconden van de camera zitten in het geheugen van de service en kunnen met één knopdruk als clip naar de
schijf worden geschreven — zonder de camera aan te raken en zonder de opname te onderbreken.

### Inschakelen

De buffer staat **standaard uit** (die kost geheugen; wie hem niet nodig heeft, zou er niet voor moeten betalen).
De service schakelt hem in met twee schakelaars:

| Schakelaar | Betekenis |
|---|---|
| `--replay-seconds <n>` | vensterlengte in seconden; `0` (standaard) betekent **uit** |
| `--replay-dir <folder>` | doelmap; standaard is `Clips` naast de service-exe |

Wat wordt gebufferd zijn de **gecodeerde** beeldgegevens (HEVC), niet de gedecodeerde frames: 30 seconden zijn een paar
megabyte in plaats van meerdere gigabytes. Opslaan verpakt alleen opnieuw, het **codeert niet opnieuw** — de clip
is bit voor bit wat de camera leverde.

### Opslaan

Drie manieren om hetzelfde te doen:

* De knop **Replay opslaan** in het blok *Opname* van de app (zichtbaar zodra de service draait
  met een buffer; zonder buffer wordt het blok helemaal niet getoond).
* De sneltoets **`Ctrl+Shift+R`** (`Ctrl+R` alleen schakelt nog steeds de opname om).
* `POST /api/replay/save` via het lokale bedienings-endpoint (§19) — bijv. vanaf Stream Deck of Companion.

De clip begint altijd bij een **keyframe**, zodat die vanaf zijn eerste frame decodeerbaar is. De bestandsnaam
draagt het moment van opslaan (`Replay_2026-12-06_11-04-33.mp4`) — wat mensen bedoelen met „net
nu". De buffer wordt bij het opslaan **niet** geleegd: twee replays direct na elkaar zijn een normale handeling, de tweede
mag niet leeg uitvallen.

Onder de knop toont de app hoeveel er momenteel gebufferd is (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), het pad van de laatst weggeschreven clip — of de reden waarom de laatste poging mislukte (bijv.
„de buffer is leeg", direct na een start).

### Verificatiestatus

De buffer en de remux zijn gedekt door **unit tests** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
venster en byte-plafond, de knip bij het keyframe, een kortere aanvraag en een clip zonder keyframe (die wordt dan
als zodanig gemarkeerd). Eén test stuurt de remux **met echte ffmpeg** over het testbestand en
probeert het bestand terug (ffprobe meldt HEVC 1280×720, een volledige decoderingsrun wordt voltooid).

**Er is nog geen replay tegen een echte camera uitgevoerd** — dat is de volgende meetstap.

---

## 25. Interface, kleurenwereld en resetten

### De drie schikkingen

De client kan onder **Oppervlak** in de kop opnieuw worden geschikt — **Assistent**, **Cockpit** en
**Studio**. Alle drie roepen de **zelfde functies** aan; alleen de schikking verschilt, en de keuze wordt
onthouden.

| Schikking | Wat die toont |
|---|---|
| **Assistent** | de drie meest voorkomende acties vooraan — **Opname starten** (ondertitel *op de kaart van de camera*, of **Opname stoppen**, *loopt — hier stoppen*), **Laatste seconden opslaan** (*instant replay van het lopende beeld*) en **Kop uitlijnen** (*centreren, wekken of preset aanvaren*). Een statusregel volgt de camera (`Camera wordt gecontroleerd …`, `Camera <name> is klaar — het beeld loopt op <n> fps.`, `Camera <name> is verbonden — het beeld volgt nog.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Al het andere zit onder de uitklapper **Meer — kop, presets, beeldpad, verbinding, diagnose**. |
| **Cockpit** | het volledige bord — de inhoud achter de tabbladen **Camera**, **Beeld**, **Diagnose** en **Log**. Dit is de schikking die §5 beschrijft. |
| **Studio** | bediening links, een groot live-voorbeeld rechts. |

### De kleurenwereld

De schakelaar **kleurenwereld** zit in de kop (tooltip `Kleurenschema wisselen (huidig: …)`) en
wisselt tussen **Zoals Windows**, **Licht** en **Donker**. In de donkere wereld worden de Windows-**titelbalken**
mee geschilderd met het venster — anders zou er een heldere strook boven een donker venster staan. Het thema wordt
toegepast voordat het eerste venster wordt getekend, zodat er bij het starten niets wit flitst.

### Resetten per venster

Elk instellingenvenster heeft een knop **Resetten**. Die zet **de velden van dat venster** terug op hun
standaardwaarde — niets anders. Hij vraagt eerst: *„Alle velden in dit venster terugzetten op de standaardwaarde? De
koppeling met de camera blijft behouden."* De camerakoppeling wordt **behouden** (de Wi-Fi-sleutel, de gekoppelde
camera, de gekozen adapter), en **er wordt pas geschreven als u op Opslaan drukt** — het log leest dan
*„Velden teruggezet op de standaardwaarde — nog niet opgeslagen."* Een reset die u niet bedoelde, kunt u nog
weggooien door het venster te sluiten zonder op te slaan.

Voor het hoofdvenster zie §5; voor de pendelbeweging en de tracking-compositie zie §23.

---

LunaBridge is een onafhankelijk project en is niet verbonden aan Insta360 (Arashi Vision Inc.).
„Insta360" en „Luna" zijn handelsmerken van Arashi Vision Inc., hier alleen gebruikt ter identificatie.
Licentie: Apache-2.0.
