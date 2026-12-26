# LunaBridge — Användarhandbok

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [**Svenska**](USER-MANUAL.sv.md)

**Studio 1.3.0** — Välj en av sex inbyggda bildstilar eller importera en .cube-fil. Ställ in styrkan (0–100 %) och använd bildstilen för den virtuella kameran och NDI-utgången.

Välj en bildstil, stäng av jämförelsen och klicka på ”Apply to virtual camera and NDI”. Klicka på ”Disable output and edit” för att redigera bildstilen. Bildstilen förblir aktiv på utgångarna tills tjänsten startas om. Hjälpmedlen för bildkontroll visas bara i förhandsvisningen.

Denna handbok täcker **hela vägen från installation till en körande bild**: att parkoppla kameran,
ansluta till dess Wi-Fi, mata in bilden i OBS/Teams, röra huvudet, en andra kamera,
automatisk uppdatering, felsökning och avinstallation. Den gäller LunaBridge **1.1.5** och nyare.

* Utskriftsbar kopia: `User-Manual.pdf` (medföljer i ZIP-filen bredvid denna fil)
* Kort installationsguide: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arkitektur och fasstatus: [`README.md`](../README.md)

---

## 1. Vad LunaBridge är

**Insta360 Luna Ultra** skickar sin livebild som en HEVC-ström över sitt **eget Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge tar emot strömmen på en **andra Wi-Fi-adapter**,
avkodar den på GPU:n och publicerar den som en **virtuell kamera**.

| Kameraväg | Namn som visas för program | avsett för |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, äldre Win32-program |

Båda vägarna visar samma bild. Välj vilken enhet som helst som programmet erbjuder.

Två program är inblandade:

* **Windows-tjänst** (`lunabridge-service.exe`) — äger kamerakopplingen permanent. Kör utan inloggad
  användare och startar automatiskt vid start.
* **Styr-GUI** (`LunaBridge.Client`) — status, parkoppling, huvudreglage, loggar, uppdateringar. Du kan stänga
  fönstret när som helst — **bilden finns kvar**, eftersom tjänsten fortsätter köra.

---

## 2. Krav

| | |
|---|---|
| OS | Windows 10 **2004 eller nyare** (build 19041) eller Windows 11, 64-bit |
| Disk | ~1 GB fritt på `C:` (program, ffmpeg, runtime) |
| Rättigheter | **Administratör endast för installationen** (tjänst + virtuell kamera) |
| Wi-Fi | **två** Wi-Fi-adapter — se noten nedan |
| .NET | **krävs inte** — programmen medför sin egen runtime |

> **Viktigt: en Wi-Fi-adapter per kamera.** LunaBridge binder sig till **en** adapter (`--if-guid`,
> med `--if-index` som reserv) och håller sin förbindelse till kamerans AP permanent. Använd en
> **andra** adapter (USB Wi-Fi-sticka) och låt den sköta kameran själv. Om du parkopplar kameran över
> datorns enda Wi-Fi-adapter förlorar den adaptern sin internetanslutning — Windows kan inte vara i
> hem-/kontorsnätet och kameranätet samtidigt.
>
> **Bindningen följer adapterns gränssnitts-GUID, inte dess nummer.** Windows tilldelar numret
> (`--if-index`) på nytt vid varje start — efter en omstart, en ominstallation av drivrutinen eller
> när USB-stickan kopplas in igen kan samma adapter plötsligt bära ett annat nummer, och tjänsten
> hittar den inte längre ("kein Adapter mit ifIndex …", bilden förblir svart). GUID:en ändras inte.
> Installationsprogrammet skriver därför båda till tjänsten; en äldre installation som bara känner
> till `--if-index` uppgraderas av sig själv vid nästa körning.

---

## 3. Installation

1. Ladda ner `LunaBridge-<version>-win-x64.zip` från
   [releasesidan](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Packa upp i en **permanent** mapp, t.ex. `C:\Tools\LunaBridge-1.1.5`
   (inte i `Temp` — avinstallationsinformationen pekar dit).
3. Dubbelklicka på **`Install.cmd`** och bekräfta **UAC**-frågan.

Installationsprogrammet verifierar paketet (SHA256), kopierar filerna till `C:\ProgramData\LunaBridge`
(undermappar `app`, `client`, `bin`; inställningar och loggar ligger också där), registrerar
Windows-tjänsten och den virtuella kameran samt skapar genvägar i Startmenyn och på skrivbordet. En
post i **Appar och funktioner** visas också. Det finns ingen andra plats: programmet körs helt och
hållet från `C:\ProgramData\LunaBridge`, och genvägarna pekar dit.

> **SmartScreen.** Binärfilerna är osignerade (inget kodsigneringscertifikat). Windows rapporterar
> "okänd utgivare" vid första starten → **Mer information → Kör ändå**. Detta är förväntat.

Installationsprogrammet är tvåspråkigt (tyska/engelska, följer Windows visningsspråk) och kan köras
upprepade gånger: **att installera från ZIP-filen igen är uppdateringsvägen** (se §12).

---

## 4. Första körningen

Ordning: **adapter → parkoppling → anslut → bild**. Bilden visas så snart förbindelsen är uppe.

### 4.1 Välj Wi-Fi-kort för kameran

1. Slå på kameran (batteri, inte endast laddning).
2. Starta **LunaBridge Client** (Startmenyn) → **Inställningar…**
3. I blocket **"Wi-Fi-adapter för kamerakopplingen"** väljer du den **andra** adaptern.
   "Visa endast trådlösa adaptrar" döljer LAN/Bluetooth, "Läs in igen" läser om listan.
4. **Spara**. Huvudfönstrets rad **Wi-Fi-adapter** visar nu den valda adaptern inklusive dess
   `ifIndex` — det är mappningen "den här kameran sitter på den här adaptern".

Längst ner i samma fönster byter **Språk** gränssnitt (tyska/engelska); ändringen
börjar gälla efter att fönstret öppnats igen.

Utan ett valt Wi-Fi-kort ansluts inget: statusraden står kvar vid
"(ingen Wi-Fi-adapter vald — öppna inställningar)".

### 4.2 Parkoppla kameran (Bluetooth LE)

I **Inställningar**, blocket **"Kamera och parkoppling (Bluetooth LE)"**:

| Fält/knapp | Betydelse |
|---|---|
| **BLE-namn** | valfritt. Kameran annonserar bara slutet av sitt serienummer, t.ex. `9SVKRS`. Lämna tomt = den starkaste enheten med tjänst `BE80` tas och verifieras mot sin enhetsinformation. |
| **Kamera-SSID** | namnet på kamerans Wi-Fi, t.ex. `Luna Ultra 9SVKRS.OSC`. Ställs in vid parkopplingen. |
| **Starta parkoppling** | hittar kameran via BLE och läser **SSID och Wi-Fi-lösenord** ur den samt lagrar båda. |
| **Avbryt** | avbryter ett pågående parkopplingsförsök. |
| **Simulering (ingen kamera)** | testkörning utan radio — endast felsökning. |

**Kameran begär godkännande på sin egen display — bekräfta där.** Parkopplingsloggen visar sedan t.ex.
`Paired: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password read, 12 characters)`. Lösenordet lagras
i inställningarna och skrivs **inte** till loggen.

### 4.3 Anslut

1. I huvudfönstret trycker du på **Anslut** (sker automatiskt vid start).
2. Om kamerans Wi-Fi ännu inte är anslutet **ansluter tjänsten det själv vid start** (se §7) —
   eller så trycker du på **Anslut Wi-Fi**.
3. **Styrkanal: ansluten (pipe '…')** och **Bild: kör … fps** bekräftar driften.
4. Välj den virtuella kameran i OBS/Teams/Chrome (§1) — bilden är där.

---

## 5. Huvudfönstret

Fönstret kan arrangeras på tre sätt under **Gränssnitt** i sidhuvudet — **Assistent**, **Cockpit**
och **Studio** (alla tre erbjuder samma funktioner; §25 går igenom dem). Bredvid växlar
**färgvärlden**s omkopplare mellan **Följ Windows** / **Ljust** / **Mörkt** och målar om
Windows titellister tillsammans med fönstret.

Resten av detta kapitel beskriver **Cockpit**-arrangemanget. Innehållet ligger bakom fyra flikar —
fliken **Kamera** innehåller kamerakontrollerna (status, bild, inspelning, spårning och huvud),
fliken **Bild** bildinställningarna (§18), fliken **Diagnostik** bildens och strömmens tillstånd,
och fliken **Logg** loggen. Fälten för tjänst och anslutning ligger i en egen ihopfällbar grupp
**under flikarna** (i **Assistent**-arrangemanget ligger allt utom de tre stora knapparna under *Mer*).

### Assistent-arrangemanget

**Assistent** sätter de tre vanligaste åtgärderna främst:

| Knapp | Underrubrik |
|---|---|
| **Starta inspelning** (eller **Stoppa inspelning** medan den kör) | *till kamerans kort* / *kör — stoppa här* |
| **Spara de sista sekunderna** | *Instant Replay från livebilden* |
| **Rikta in huvudet** | *centrera, väck eller hämta en förinställning* |

Ovanför dem följer en statusrad kameran — `Kameran kontrolleras …`, `Kamera <name> är redo — bilden körs med <n> fps.`, `Kamera <name> är ansluten — bilden återstår ännu.` eller
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Allt annat — huvud, förinställningar,
bildväg, anslutning, diagnostik och loggen — är ihopfällt under expandern **Mer — huvud,
förinställningar, bildväg, anslutning, diagnostik**. **Cockpit** är arrangemanget som resten av detta
kapitel beskriver; **Studio** sätter kontrollen till vänster och en stor förhandsvisning till höger.

### Status

| Rad | Betydelse |
|---|---|
| **Tjänst** | tjänstens tillstånd: `Windows-tjänsten kör` / `Windows-tjänsten stoppad` / `startar Windows-tjänsten …` / `stoppar Windows-tjänsten …` / `ingen Windows-tjänst (utvecklingsversion)` |
| **Styrkanal** | detta fönsters förbindelse till tjänsten: `ansluten (pipe '…')` eller `inte ansluten — starta tjänsten och klicka sedan på Anslut` |
| **Bild** | ringstorlek, bildfrekvens och skrivna bildrutor för den aktiva kameravägen (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Huvudvinkel** | senast lästa huvudposition (`roll 0,0° · pitch 0,0° · yaw 0,0°`); före den första "Läs vinklar" står det `(not in status — query with "Read angles")` |
| **Wi-Fi-adapter** | den bundna adaptern + `ifIndex` — det är detta som skiljer två kameror åt; utan val `(ingen Wi-Fi-adapter vald — öppna inställningar)` |
| **Kamera** | parkopplad kamera (namn/serienummer) eller `(inte ihopparad)` |
| **NDI** | NDI-utgångens tillstånd: `aktiv (1 receiver)` / `aktiv (waiting for receivers)` / `off` / `runtime not found` / `okänd`. Medan runtime saknas öppnar en knapp **Ladda ner NDI-runtime** bredvid raden den officiella sidan (ndi.video). Detaljer: §17. |
| **Hårdvara** | vad **kameran själv** rapporterar: `batteri 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Endast rapporterade värden visas — om kameran ännu inte skickat något står det `ingen rapport från kameran ännu` i stället för en 0. Raden blir **orange** vid ett batteri under 15 %, ett nästan fullt kort eller en hög sensortemperatur (en inspelning är röd, en varning orange — blanda inte ihop dem). Samma värden visas i `GET /api/status` medan den lokala styr-endpointen är på. Detaljer: §20. |
| **Bildkvalitet** | vad tjänsten **faktiskt** beräknar: `off`, eller t.ex. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Flaggorna finns i tjänstens registrering och bara tjänsten känner till dem — appen speglar dem bara här. En tjänst som är för gammal för att känna till fältet rapporterar `okänd (äldre tjänst)` i stället för en gissad rad. Detaljer: §18. |

### Bild

* **Lämna tillbaka displayen** — lämnar tillbaka kamerans display; livebilden pausar.
* **Hämta tillbaka bilden** — tar tillbaka livebilden efter att displayen lämnats tillbaka.
* Not i fönstret: kamerans display och livebilden utesluter varandra i den nuvarande
  LunaBridge-versionen. Huruvida **båda samtidigt** är möjligt är en **öppen kontrollpunkt** i denna
  projektfas (kamerans Android-app kan båda; för LunaBridge har det inte mätts ännu). Detaljer: §9.

### Inspelning och spårning

| Element | Effekt |
|---|---|
| **Starta inspelning** / **Stoppa inspelning** | inspelning **i kameran** med de inställningar som gjorts där — livebilden fortsätter köra. Raden **Inspelning:** visar `redo`, `inspelning <name>, <n> s` (lampa röd) och efter stoppet `Inspelning sparad: <path>` — den sökvägen är **på kameran**, inte på datorn. |
| **Starta Deep Tracking** / **Stoppa Deep Tracking** | som ett tryck på kamerans styrspak: kameran söker själv upp motivet och följer det. Raden **Deep Tracking:** visar `off` eller `aktiv <values>`. |

### Liveförhandsvisning i appen

* **Visa förhandsvisning** visar kamerabilden **inuti fönstret** (samma bildrutor som i OBS, men
  utan att skicka ut något). Förhandsvisningen läser samma bildminne som den virtuella kameran,
  vilket är varför ström, förhandsvisning och inspelning kör samtidigt; den spårade rutan ritas
  ovanpå i rött. Utan bild står det `inget bildminne från tjänsten ännu`.

Inspelning, Deep Tracking och förhandsvisning i detalj: §10.

### Tjänster och anslutning (tjänst, anslutning, bildkvalitet, geometri)

Dessa knappar och fält ligger i **Cockpit**- och **Studio**-arrangemangen i den ihopfällbara gruppen
**Tjänster och anslutning — tjänst, anslutning, bildkvalitet, geometri** under flikarna; i
**Assistent** ligger de under *Mer*. Fliken **Diagnostik** bredvid visar bildens och strömmens
tillstånd.

| Knapp/fält | Effekt |
|---|---|
| **Kamera-IP** | standard `192.168.42.1` — ändra bara om kameran svarar på en annan adress. |
| **Anslut** | ansluter detta fönster till den körande tjänsten (automatiskt vid start). |
| **Anslut Wi-Fi** | lägger tillbaka den här kamerans adapter på kamerans Wi-Fi utan att öppna Windows Wi-Fi-inställningar (använder den sparade Windows-profilen). Tjänsten försöker redan med detta vid start — knappen är till för en förbindelse som tappats senare. |
| **Starta tjänst** / **Stoppa tjänst** | startar/stoppar Windows-tjänsten (start kan kräva administratörsrättigheter). Kör den redan händer inget. |
| **Starta om bilden** | första hjälpen när bilden fryser. |
| **Stoppa bilden** | avslutar livetransmissionen rent — kameran får tillbaka sin display. |
| **Tjänstens bildkvalitet** | en rullgardinslista med färdiga profiler (720p som tidigare, 1080p Lanczos, med/utan CAS-skärpa, med/utan GPU, 1440p) plus knappen **Tillämpa**. Listan ställs in efter tjänstens **faktiska** tillstånd: endast när pipeline *och* bildstorlek matchar en profil exakt förväljs den; annars väljs inget och raden nedanför anger vad tjänsten rapporterar — en felaktigt förvald profil vore ett påstående om en inställning som inte körs. **Tillämpa** begär administratörsrättigheter (UAC), startar om tjänsten (bilden bryts i några sekunder) och är endast tillgänglig för den **installerade** versionen. Detaljer: §18. |

**En instans per kamera.** Tjänsten kör normalt automatiskt i bakgrunden.

### Kamerahuvud

Dra ett reglage och släpp — huvudet rör sig till den positionen. Reglagen håller de **begärda**
värdena, vinkelraden ovanför visar den **faktiska** positionen.

| Element | Betydelse |
|---|---|
| **Panorering** | −180° … +180°. 0° är framåt, ±180° bakåt. Mellan ungefär −58° och −120° finns en **spärrad sektor** (ändläge); värden bortom den (ner till −180°, vänstra baksidan) nås genom att klicka direkt. |
| **Lutning** | −60° … +90°. Under −60° går huvudet mot sitt ändläge, därför slutar reglaget där. |
| **Objektiv** | **Vidvinkel** eller **Teleobjektiv** — vilket som sitter på. Teleobjektivet förskjuter **hela** zoomfönstret: 4,5× … 22,5× i stället för 1× … 15×. Reglagets intervall och stegpunkter följer detta. Avläsningen stannar i objektivets egen skala; tjänsten omvandlar den för kameran (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), annars accepterar kameran inte värdet. |
| **Zoom** | 1× … 15× på vidvinkeln, 4,5× … 22,5× med teleobjektivet. Kameran har fasta stegpunkter (vidvinkel 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); däremellan är intervallet **steglöst**. Samma kommando som appens zoomreglage (cmd 9). Objektivet rampar i stället för att hoppa — raden nedanför visar värdet **återläst från kameran**, läst tills det stabiliserar sig. Värden utanför fönstret **ignoreras** av kameran, inte begränsas — vilket är varför reglaget slutar där. |
| **Zoom 1×** (**Zoom 4,5×** med teleobjektivet) | tillbaka till början av zoomfönstret — värdet som kameran själv faller tillbaka till vid ett lägesbyte. |
| **Läs vinklar** | läser tillbaka den aktuella positionen från kameran. |
| **Mitten (0°/0°/0°)** | går till mittläget. |
| **Väck huvud** | väcker ett sovande huvud. Ett sovande huvud **ignorerar positionskommandon** och rapporterar nonsens — väck först, läs sedan. |
| **Flytta huvudet live medan reglaget hålls** | huvudet följer medan du drar (max. ~20 kommandon/s); utan bocken rör det sig bara när du släpper. |

Roll (rotation) har **ingen funktion** på denna enhet.

### Logg

Varje åtgärd och varje svar från tjänsten, inklusive Wi-Fi-automatiken. **Rensa** rensar rutan,
**Automatisk rullning** håller den nyaste raden synlig.

### Version, uppdatering, loggar, avinstallation, hjälp

| Element | Effekt |
|---|---|
| **Version** | installerad build (från filen `VERSION` bredvid EXE-filen). |
| **Sök efter uppdateringar vid start** / **Kontrollera nu** | söker den nyaste versionen på GitHub och installerar den på begäran (§12). |
| **Hjälp** | öppnar snabbguiden inuti appen: sex steg till en bild, Wi-Fi-hjälp, felsökning — plus knappar för denna handbok som PDF och för mappen den ligger i. Fungerar utan internet, dvs. även i kamerans WLAN. |
| **Exportera loggar (ZIP)…** | samlar GUI-loggen, inställningar, kamerastatus, adapter-/nätverksfakta och tjänsteloggarna i **en ZIP-fil** — det är bilagan för en supportbegäran. |
| **Avinstallera…** | tar bort tjänst och virtuell kamera; inställningarna i `C:\ProgramData\LunaBridge` behålls. |

---

## 6. En andra kamera (egen adapter, egen tjänst)

Varje Luna Ultra får **sin egen Wi-Fi-adapter** och **sin egen tjänst**; båda kamerorna är
`192.168.42.1`, bara adaptern (`ifIndex`) skiljer dem åt.

1. Parkoppla den andra kameran med den **andra** adaptern (inställningar, §4.1/§4.2).
2. Kör **`Zweite-Kamera.cmd`** från ZIP-filen **som administratör**.
   Den frågar bara efter **adapterindex** (standard `46` = `WLAN 4`) och **SSID för den andra
   kameran** (Enter = härled från de sparade Windows-profilerna). Detta skapar tjänsten
   **`LunaBridge 2`** med den virtuella kameran `LunaBridge 2 Virtual Camera`.
3. I klienten växlar du mellan kamerorna högst upp (**Hantera kamera:**) — raden **Wi-Fi-adapter**
   visar vilken kamera som sitter på vilken adapter.

> Två kameror på **en** adapter fungerar inte: Windows kan bara vara i ett nätverk per adapter.
> Förbindelsen tappas då eller så leder parkopplingen ingenstans.

Från kodförrådet (utveckling) är detta
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) med `-IfIndex` och `-WlanSsid`.

---

## 7. Wi-Fi-automatik och tappade förbindelser

Tjänsten äger kamerakopplingen — även över datoromstarter.

**Vid tjänstens start:**

1. Kamerans Wi-Fi är **redan anslutet** → inget att göra, loggen säger det
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. Det är **inte anslutet** och SSID är känt (`--wlan-ssid`, satt av installationsprogrammet från
   parkopplingen) → den **sparade Windows-profilen** ansluts och tjänsten väntar på förbindelsen
   (standard upp till 20 s, `--wlan-timeout-ms`).
3. **Ingen** SSID är satt → tjänsten härleder den från de sparade Windows-profilerna. Om **två** kameranätverk
   är sparade **gissar** den inte — loggen listar båda och namnger kommandot:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Medan den kör — automatiken upprepas:**

Anslutningen vid start är bara det första försöket. **Så länge ingen bild kommer in** försöker
tjänsten igen **en gång i minuten** (`--wlan-retry-sec`, standard `60`; `--no-wlan-retry` stänger
av det) — så du kan slå på kameran senare utan att trycka på något. Medan bilden kör frågar tjänsten
inget och skriver inget.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Endast det **första** misslyckandet i en körning bär den fullständiga ledtråden; upprepningarna
namnger bara orsaken (denna handbok upprepar sig inte varje minut). När det väl fungerar visas den
anslutna raden i loggen — bilden kan komma nu.

**Om förbindelsen tappas senare** återansluter knappen **Anslut Wi-Fi** i huvudfönstret den —
utan Windows Wi-Fi-inställningar. Nätverket måste ha **anslutits manuellt en gång**: Windows
sparar profilen vid den första parkopplingen, och bara sådana profiler kan anslutas av tjänsten.

**Meddelanden i loggen** (de viktiga — precis som de visas i fönstret):

| Meddelande | Betydelse / vad du ska göra |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | anslutning pågår. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | allt bra, ingen åtgärd behövs. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | anslutningen lyckades. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kameran har aldrig anslutits manuellt på denna adapter (eller så är SSID felstavat). De listade nätverken måste tillhöra kameran — annars är fel Wi-Fi-kort valt. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adaptern saknas/inaktiverad eller instoppad i en annan dator. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kameran av, utom räckhåll, eller dess AP är inte uppe ännu. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | parkoppla (§4.2) eller ange SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows nekade anslutningen (t.ex. trasig profil) — anslut nätverket manuellt en gång och försök sedan igen. |

**Tjänsten** rapporterar samma automatiken i sin egen logg (`C:\ProgramData\LunaBridge\logs`,
med prefixet `[wlan ]`). Två av dessa rader är viktiga för installationen, eftersom de inträffar vid
start och **inte** visas i fönstret:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Fler tjänsterader: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatiken är **ingen ersättning för Windows-inställningarna**: den använder befintliga profiler men
skapar inga. Efter den första parkopplingen behöver du inte längre Windows Wi-Fi-listan.
Stäng av den med `--no-wlan`.

---

## 8. Köra utan GUI (tjänsten för hand)

Tjänsten är ett vanligt Windows-program och kan startas direkt:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Huvudväxlarna:

| Växel | Betydelse |
|---|---|
| `--ip` | kameraadress, standard `192.168.42.1` |
| `--if-index` | **Wi-Fi-adapter för denna kamera** — utan den kan två kameror inte skiljas åt. Endast reserv: numret kan ändras efter en omstart |
| `--if-guid` | **stabil adapterbindning** — gränssnitts-GUID för samma adapter (`Get-NetAdapter \| fl InterfaceGuid`). Har företräde framför `--if-index`; om adaptern saknas gäller indexet |
| `--wlan-ssid` / `--wlan-profile` | anslut kameranätverket (profilen) vid start |
| `--wlan-timeout-ms` (standard 20000) / `--no-wlan` | väntetid för anslutning / stäng av automatiken |
| `--wlan-retry-sec` (standard 60) / `--no-wlan-retry` | upprepa anslutningen medan den kör / ingen upprepning |
| `--ffmpeg` | sökväg till `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuell kamera |
| `--no-vcam` | endast ström/avkodning, ingen virtuell kamera (diagnostik) |
| `--log <file>` | loggfil |
| `--no-rewake` | stäng av automatiken för att väcka huvudet igen (§11) |
| `--no-stall` / `--no-stall-wake` | stallvakten av / utan väckningstrappan (§9) |
| `--stall-rebuild <n>` | efter n misslyckade försök, bygg upp TCP-sessionen igen (standard 6 ≈ 30 s, `0` = av) |
| `--seconds <n>` | avsluta efter n sekunder (0 = fortsätt köra) — för tester |

Utan `--service` kör samma EXE som en konsolprocess och förblir styrbar via GUI:t.

---

## 9. Display och livebild

* **Lämna tillbaka displayen** lämnar tillbaka kamerans display, **Hämta tillbaka bilden** hämtar den tillbaka.
* Vid start-live skickar tjänsten kommandot **118 `{1:5}`** (fäll ut huvudet) och **aldrig**
  118 `{1:1}` (appens "fäll ihop för album").
* **Om huvudet ändå parkerar** (standby, platt/grå bild) upptäcker tjänsten det själv utifrån de avkodade
  bildrutorna (`ParkedFrameDetector`) och väcker huvudet igen — högst ett försök var 15:e sekund.
  Stäng av med `--no-rewake`.
* **Om bilden stannar medan styrkanalen fortsätter svara** (`frames=`-räknaren i
  `service.log` slutar växa, `connected=True`, och kameran kvitterar varje kommando), har livevägen
  fastnat **inuti kameran** — inte i ringen, inte i den virtuella kameran, inte i Wi-Fi. Tjänsten
  trappar upp på egen hand, ett steg var 5:e sekund: `cmd 1`, från tredje försöket även väckningsstegen
  (226/248/118), och från `--stall-rebuild` (standard: sjätte försöket, dvs. efter cirka 30 s)
  **kopplas TCP-sessionen ner och byggs upp igen**. Endast en ny session bygger upp kamerans liveväg
  på nytt (mätt 2026-12-01: ett sex minuter långt stopp upphörde så snart en ny session var uppe). Varje steg
  loggas som en `[stall]`-rad (§14); stäng av med `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Dessutom parkerar kameran sig själv med sin **Auto Power Off**-timer när ingen session kör —
  ställ in den på *Aldrig* på enheten om huvudet måste vara ute.
* **Öppen kontrollpunkt:** om kameradisplay och livebild är möjliga **samtidigt**.
  Det är fastställt att kamerans Android-app kan göra båda samtidigt; för LunaBridge har detta inte
  mätts. Klientens not formulerar det som en **enhetsegenskap** ("Kamerans egen display
  och livevideon utesluter varandra på enheten — så är kameran byggd, och den
  officiella appen beter sig likadant.") — bara **LunaBridge**-fyndet stöds så
  här långt; påståendet om själva enheten står öppet till dess att det har mätts.

---

## 10. Inspelning, Deep Tracking och liveförhandsvisning

Dessa tre kontroller styr **kameran**, inte datorn. De går via tjänsten (§5, ”styr-
kanalen”) — kamerans egen app behövs **inte**. Med två kameror gäller de alltid den som
är vald högst upp: välj kameran, tryck **Anslut** och använd sedan knapparna.

### Inspelning

| Element | Effekt |
|---|---|
| **Starta inspelning** | startar inspelningen **på kameran**; livebilden fortsätter köra |
| **Stoppa inspelning** | avslutar den och rapporterar filnamnet; filen ligger kvar på kameran |
| **Inspelning:** | statusrad med en lampa: `redo` (lampan grå), `inspelning <name>, <n> s` (lampan **röd**), efter stoppet `Inspelning sparad: <path>` (lampan grå) |

* **Inspelningen körs på kameran, med de inställningar som gjorts där** (upplösning, bildfrekvens,
  format). LunaBridge skickar bara ”start”/”stopp” — det finns **inga** inspelningsinställningar i appen.
  Om du vill ha 4K eller en annan bildfrekvens, ställ in det på kameran.
* **Livebild och inspelning utesluter inte varandra** (mätt 2026-12-04: oförändrat ~30 fps
  under inspelning, sessionen hålls uppe). Bilden som går till OBS fortsätter köra.
* **Filen ligger på kamerans minneskort, inte på datorn.** Sökvägen som visas är
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — den finns medvetet inte i Windows fil-
  system. För att få den: anslut kameran via USB eller använd kamerans egen app.
* **Filnamnet kommer som ett separat meddelande**, ungefär tre sekunder **efter** stoppkommandot —
  inte som dess svar. En kortvarigt tom rad är inget fel.
* När ingen inspelning kör rapporterar stoppet `Inspelningen kör inte (…)`; kommandot gör
  då ingenting.

### Deep Tracking

| Element | Effekt |
|---|---|
| **Starta Deep Tracking** | som **ett tryck på kamerans styrspak**: kameran söker själv upp motivet och följer det |
| **Stoppa Deep Tracking** | stoppar följningen |
| **Deep Tracking:** | `off` eller `aktiv <values>` med de värden som kameran rapporterar (`x=0.43 y=0.32 w=0.11 h=0.25`, all 0…1, relativt bilden) |

* **Detektering, inte manuellt urval.** Kameran hittar motivet genom objekt-/ansiktsdetektering.
  Att rita en ruta för hand (välja ett mål) är en annan sak och används inte här.
* **Efter stoppet fortsätter kameran detektera** och rapporterar en ruta — men den **följer inte
  längre motivet**. Statusraden går tillbaka till `off`. Att läsa ”en ruta kommer” som ”spårningen kör”
  får en stoppad spårning om bakfoten.
* Direkt efter anslutning kan starten komma **för tidigt**; kameran avvisar den med en orsak
  (`Spårningen tar inte (…)`). Tryck bara igen.
* Den spårade rutan ritas som en **röd ram** i liveförhandsvisningen (nedan) — bara medan spårningen
  kör.

### Liveförhandsvisning i appen

* **Visa förhandsvisning** visar kamerabilden **i fönstret** (cirka 230 px hög) — för att kontrollera
  bildutsnitt, fokus och spårning utan att byta till OBS.
* Förhandsvisningen läser **samma bildminne som den virtuella kameran fyller**; den gör **ingen andra bild-
  begäran** till kameran (kameran skulle kasta bort en andra begäran). Därför kör ström, förhandsvisning
  och inspelning samtidigt.
* Om det står `inget bildminne från tjänsten ännu` har ingen bild byggts än — förhandsvisning och
  ström kommer tillsammans. Bilden visas bara, sparas **inte** och skickas inte någonstans; det
  OBS/Teams tar emot är samma sekvens bildrutor.
* Tjänstens loggrader förblir **tyska** även i den engelska appen (`service.log`), t.ex.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Att leva med huvudet

* Sovande huvud: tryck **Väck huvud** först, sedan **Läs vinklar** — **värdet som läses tillbaka** är
  beviset, inte kommandots svar.
* Efter en längre inaktiv period parkerar kameran sig själv; tjänsten väcker den vid nästa bild (§9).
* Positioner anges i grader; nåbara är panorering −180…+180° (spärrad sektor −58…−120°),
  lutning −60…+90°, roll utan funktion.

---

## 12. Uppdatering

* **Automatiskt:** "Sök efter uppdateringar vid start" (standard) kontrollerar GitHub-sidan för utgåvor. Om en
  nyare version finns laddas den ner, dess **SHA256-kontrollsumma** verifieras, arkivet packas upp och
  installationsprogrammet startas med UAC. LunaBridge stoppas i förväg och startas igen efteråt. Inställningarna i
  `C:\ProgramData\LunaBridge` behålls.
* **Manuellt:** ladda ner den nya ZIP-filen, packa upp, kör `Install.cmd` — installationsprogrammet känner igen den befintliga
  installationen och behåller adapterbindningen (`--if-guid`, plus `--if-index` som reserv) och Wi-Fi-
  målet (`--wlan-ssid`). Om den befintliga installationen bara känner till `--if-index` härleder
  installationsprogrammet GUID:t från det medan adaptern fortfarande svarar under det numret.
  Byte-identiska filer rörs inte, och därför fungerar uppdatering över en körande installation.
* **Kontrollsumman stämmer inte** → **ingenting** installeras (skydd mot trasiga nedladdningar). Ladda ner
  ZIP-filen från utgåvesidan igen.

---

## 13. Avinstallation

* **Avinstallera…** i klienten (tar bort tjänst och virtuell kamera) **eller**
* **`Uninstall.cmd`** från den uppackade ZIP-filen **som administratör** **eller**
* **Appar och funktioner** → *LunaBridge*.

Inställningar, loggar och den sparade kameraparkopplingen ligger i `C:\ProgramData\LunaBridge` och behålls med
avsikt — för att ta bort allt fullständigt radera mappen manuellt.

---

## 14. Loggar, diagnostik, support

**`Diagnose.cmd`** (i ZIP-filen) samlar en statusrapport för datorn (Windows-version, tjänster,
adaptrar, virtuell kamera) och skriver den bredvid skriptet. **Exportera loggar (ZIP)…** i klienten
samlar dessutom gränssnittsloggen, inställningarna, kamerastatus och tjänsteloggarna.

För en supportförfrågan bifoga **en** exporterad ZIP-fil och ange:

1. vilket steg som misslyckas (installation / parkoppling / Wi-Fi / bild / virtuell kamera),
2. vilken kameraversion (serienummer) och vilken adapter (`Wi-Fi adapter`-raden),
3. loggmeddelandet **ordagrant** — vid Wi-Fi-problem raden från §7 (tjänsten loggar på tyska).

---

## 15. Felsökning

| Symtom | Trolig orsak | Åtgärd |
|---|---|---|
| `Control channel: not connected` | tjänsten kör inte | **Starta tjänst** (administratör), därefter **Anslut**. |
| Ingen bild i OBS/Teams | fel enhet vald, eller tjänsten stoppad | kontrollera enhetslistan (§1), **Starta om bilden**. |
| Bilden förblir svart, huvudet ihopfällt | kameran i standby | **Väck huvud**, ställ `Auto Power Off` på *Aldrig*. |
| Parkopplingen hittar inget | kameran av / BLE upptaget / fel namn | slå på kameran, rensa BLE-namnet, **Starta parkoppling** igen. |
| Parkopplingen lyckas men ingen bild | kameranätet inte anslutet | tryck **Anslut Wi-Fi**, kontrollera loggraderna i §7. |
| Wi-Fi tappas efter standby | adapterns energisparläge | Enhetshanteraren → **Energisparläge**: rensa "Tillåt att datorn stänger av den här enheten". |
| Internet borta medan kameran kör | kameran på den enda Wi-Fi-adaptern | använd en **andra adapter** (§2). |
| Andra kameran ger ingen bild | samma adapter, samma ring | egen adapter + egen tjänst (§6). |
| Virtuell kamera saknas efter en uppdatering | filtret inte registrerat | kör `Install.cmd` igen (administratör). |
| Bilden sned, flera gånger dubblerad, grå (OBS/Teams/Zoom) | kameraströmmen och ringen hade olika storlekar — filtret är byggt för en fast 1280×720 | **Installera uppdateringen** (§12): från 1.1.7 skalar tjänsten strömmen till ringens storlek (sträckt fram till 1.1.8 — se nästa rad). Om ringen fortfarande inte stämmer visar filtret **svart** i stället för en förskjuten bild och `service.log` namnger båda storlekarna ("WARNUNG: Ring liefert …") — exportera loggarna (§14). |
| Bilden stannar, styrkanalen svarar, `frames=` i `service.log` slutar växa | kameran levererar ingen video i denna session — dess liveväg har fastnat (inte ett Wi-Fi-, ring- eller filterproblem) | Från **1.1.8** väntar tjänsten cirka 30 s och bygger upp TCP-sessionen igen på egen hand (§9); före det **Starta om bilden** eller starta om tjänsten. Spårning: `[stall]`-rader i loggen (§14). |
| Bilden utsträckt i sidled eller ihopklämd på höjden (fel bildförhållande i OBS/Teams/Zoom) | kameran strömmar inte 16:9 (t.ex. 4:3 eller porträtt), medan ring och filter är fasta på 1280×720. Fram till **1.1.8** **sträckte** ffmpeg strömmen hårt till 1280×720 | **Installera 1.1.10** (§12): tjänsten skalar med bevarat bildförhållande och fyller resten med **svarta kanter** — bilden är då korrekt, med svart vid sidorna (eller upptill/nedtill). Spårning: `[stat ] Hinweis: Kamera streamt WxH …` i `service.log` (§14). |
| Inget är klart | — | **Exportera loggar (ZIP)…** och §14. |

---

## 16. Filer i paketet

| Fil | Syfte |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | installera / avinstallera (administratör) |
| `Install-LunaBridge.ps1` | installationsprogrammet som `Install.cmd` anropar |
| `Zweite-Kamera.cmd` | skapar den andra tjänsten för den andra kameran |
| `install-lunabridge2.ps1` | skriptet bakom det (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | statusrapport för datorn |
| `Set-LunaBridgeQuality.ps1` | ändrar en tjänsts bildkvalitet (flaggor + omstart); även det som **Tillämpa**-knappen i appen anropar (§18) |
| `VERSION` | paketets version (klienten visar den också) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | denna handbok som PDF |
| `README-INSTALL.md` / `.en.md` | kort installationsguide |
| `THIRD-PARTY.md` / `.en.md` | licenser för de medföljande tredjepartskomponenterna |
| `payload\` | program, ffmpeg, virtuell kamera; `payload\client\help\` innehåller de PDF-filer som Hjälp-knappen öppnar |
| `payload\checksums.sha256` | kontrollsummor för alla paketets filer (installationsprogrammet verifierar mot den) |

## 17. NDI-utgång (OBS, vMix, DistroAV)

Varje tjänst annonserar dessutom sin bild i nätverket som en **NDI-källa** — ingen extra
programvara, ingen andra ström från kameran. Källan heter

    MACHINENAME (LunaBridge)        kamera 1
    MACHINENAME (LunaBridge 2)      kamera 2

Namnet före parentesen är Windows-datornamnet; det kommer från NDI-runtimen, inte från
LunaBridge. Exakt den strängen väljer du i OBS (DistroAV/NDI) eller vMix.

**Kostnad:** ingen, så länge ingen tittar. Utan mottagare kopplad kopierar tjänsten inte en enda bildruta
alls och skickar ingenting; först när en mottagare ansluter läses ringen. Håll ögonen på **NDI:**-raden i
huvudfönstret:

| Visning | Betydelse |
|---|---|
| `aktiv (1 receiver)` | en mottagare är kopplad, bildrutor flödar |
| `aktiv (waiting for receivers)` | källan annonseras, ingen tittar |
| `off` | NDI-utgången avstängd (`--no-ndi`) |
| `runtime not found` | NDI-runtimen saknas på denna dator (gratis från ndi.video) |
| `okänd` | tjänsten är äldre än den här funktionen |

**Krav:** den kostnadsfria NDI-runtimen (NDI 5 eller 6, "NDI Runtime" från ndi.video) på den dator som
kör tjänsten. Utan den fortsätter LunaBridge att fungera oförändrat — bara NDI-raden rapporterar
`runtime not found`. Så länge det är fallet visar huvudfönstret en **Ladda ner NDI-runtime**-knapp
intill NDI-raden; den öppnar den officiella nedladdningssidan (ndi.video). NDI Tools innehåller runtimem
och är gratis. NDI-mottagare måste söka i det vanliga LAN/WLAN — inte i kamerans eget isolerade
AP-subnät `192.168.42.0/24`.

**Stäng av eller byt namn** — som den virtuella kamerans namn, en inställning vid installationen:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # ingen NDI-källa
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # annat källnamn
```

Utan argument är NDI **på** och bär den virtuella kamerans namn (`--vcam-name`), dvs.
`LunaBridge` eller `LunaBridge 2`. Inställningen ligger i tjänsteregistreringen; att ändra den senare
innebär att köra installationsskriptet igen som administratör.

**Två kameror, två källor:** kamera 1 och kamera 2 kör som separata tjänster med separata ringar
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — och därför dyker två oberoende NDI-enheter upp i OBS,
var och en av dem kan fångas separat.

## 18. Bildkvalitet (skalning, GPU, skärpa)

Kameran skickar **720p över Wi-Fi**. Tjänsten avkodar HEVC och lägger NV12-bildrutor i den delade
ring som den virtuella kameran, förhandsvisningen och NDI läser från. *Hur* den gör det är en tjänst-
inställning: standardvärdet är exakt det beteende du hade, och på begäran skalar den med Lanczos,
avkodar på GPU:n och skärper kontrastadaptivt.

| Växel | Värden | Standard |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= gammalt beteende) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | annonserad storlek (ring, virtuell kamera, NDI) | `1280` / `720` |

**Tak- eller bommontering och spegling (`--flip`, `--mirror`).** `--flip on` roterar bilden 180° — för
kameror som hänger upp och ner från en truss eller en bom. Det är en riktig rotation, inte en axelspegling:
tjänsten beräknar `hflip,vflip`. `--mirror on` speglar horisontellt (`hflip`), för teleprompter- och
spegelfästen. Båda sitter **före** den delade ringen, så de beräknas en gång och är då rätt för
den virtuella kameran, NDI och förhandsvisningen samtidigt — inte tre gånger.

I appen ligger de två växlarna under **Tjänster och anslutning → Bildgeometri** ("Rotera 180° (tak- eller bommontering)" och
"Spegla horisontellt"), med knappen **Tillämpa geometri** direkt under dem. Som skalning och
skärpa hör de till tjänsteregistreringen, men de har sin egen knapp: **Tillämpa
geometri** skriver **bara** `--flip`/`--mirror` och startar om tjänsten (UAC) — storlek, skalning och
skärpa förblir som de är, eftersom skriptet för över växlar som inte anges från den
befintliga registreringen. **Tillämpa**-knappen i kvalitetsblocket ovan skriver geometrin tillsammans
med den valda profilen. Båda knapparna startar om tjänsten och kräver administratörsrättigheter. Så länge
som den körande tjänstens geometri är okänd är växlarna låsta — bättre att lämna dem i fred
än att av misstag avbryta en befintlig rotation.

**Panorering/lutning följer rotationen.** Med en roterad bild vänder appen automatiskt reglagets och förinställningens
riktning, så att "vänster" verkligen går åt vänster. Med en speglad bild vänds den horisontella axeln;
med 180° båda axlarna. Detta täcker reglagen, piltangenterna och förinställningarna — en sparad
förinställning kör alltid till samma plats i bilden, vilken geometri som än kör.

**Praktisk not om `--hwdec cuda`:** vid hårdvaruavkodning kopieras de avkodade bildrutorna tillbaka från
VRAM till system-RAM (`hwdownload`) innan de når den delade ringen `LunaBridgeFrames` och NDI. På en
svag iGPU innebär två kameror som kör `--hwdec` att denna återläsning körs två gånger över samma PCIe-buss — för
720p30 kan ren CPU-avkodning (`off`) ge lägre bussbelastning och stadigare bildfrekvens än `--hwdec`.

**Ändra det i appen:** *Tjänster och anslutning → Tjänstens bildkvalitet* → välj en profil → **Tillämpa**.
Listan ställs in på det **faktiska** tillståndet (se §5): om pipeline *och* storlek inte matchar någon profil förvalts
ingenting och raden nedan säger vad tjänsten verkligen rapporterar. **Tillämpa** kräver administratörs-
rättigheter (UAC) och startar om tjänsten — bilden tappas i några sekunder. **Efteråt tar förhandsvisningen,
den virtuella kameran och NDI själva upp den nya bildstorleken** — appen behöver ingen
omstart; förhandsvisningen bygger om sig själv till den nya storleken. Kameraposten i
Teams/OBS ligger kvar; den virtuella kameran skapas **inte** på nytt, eftersom en återskapning skulle lämna
kvar dubbletter.

**Ändra det i en terminal** (samma skript som knappen anropar):

```powershell
# 1080p, Lanczos, GPU-avkodning
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS-skärpa
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# titta, ändra ingenting
.\Set-LunaBridgeQuality.ps1 -DryRun

# tillbaka till standard (720p, inga filter)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# utan omstart (de nya flaggorna gäller vid nästa tjänstestart)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skriptet behöver **administratörsrättigheter** (det skriver till tjänsteregistreringen). Det ändrar bara
kvalitetsflaggorna; kameranamn, Wi-Fi-adapter, NDI-namn och allt annat i registreringen förblir
som de var. Det loggar till `C:\ProgramData\LunaBridge\quality.log`.

**Vid installation eller uppdatering** accepterar `Install-LunaBridge.ps1` samma inställningar (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). En
uppdatering **utan** dessa växlar behåller det tjänsten redan hade — inställningen överlever uppdateringar,
och avinstallationen tar bort den tillsammans med tjänsten.

**Två ärliga noter.** Uppskalning hittar inte på någon detalj: källan förblir 720p, och vinsten är *ett* bra
skalsteg med Lanczos i stället för ett andra, billigt, inne i Teams eller OBS, plus CAS-skärpa
mot den mjukhet som Wi-Fi-komprimeringen lämnar efter sig. 1440p/2160p gör bilden större, inte
bättre. Och flaggorna **måste** matcha ringens bildstorlek — och därför läser den virtuella kameran
storleken från ringhuvudet och annonserar exakt det tjänsten producerar; en storlek som ändrats för
hand utan tjänsteomstart ger dig ingen bild.

**Två kameror:** inställningen hör till *en* tjänst var. För kamera 2 välj
`LunaBridge2`-tjänsten (`-ServiceName LunaBridge2`), eller byt kamera i appens kameralista — listan visar
då den kamerans värden.

---

## 19. Förinställningar, Stream Deck/Companion och tally

### Förinställningar (fasta kamerapositioner)

Sex platser per kamera. Varje plats är en knapp i listen ovanför axlarna: **vänsterklick hämtar**,
**högerklick** öppnar menyn (hämta, spara/skriv över, byt namn, rensa). Knappen **Aktuell position
till plats…** sparar den aktuella positionen på en vald plats.

En förinställning kommer ihåg **panorering, lutning, zoomsteg och objektiv** (vidvinkel eller tele). Objektivet ställs in först,
eftersom teleobjektivet förskjuter hela zoomfönstret — ett "6×" från vidvinkeln är en annan
bildstorlek efteråt. Zoomsteget tillämpas bara när det passar det annonserade objektivets intervall;
annars förblir zoomen som den är och rörelsen är fortfarande korrekt.

**Det som sparas är en mätning.** Vid sparandet läser appen tillbaka vinkeln från kameran
i stället för att ta reglagepositionen: reglaget är det senaste *kommandot*, och ett sovande huvud utförde
aldrig det. Efter en handrörelse på gimbalen matchar ingen förinställning den faktiska vinkeln längre —
platsens markering försvinner då av sig själv i stället för att fortsätta lysa.

Förinställningarna tillhör **kameran**, inte listan: de lagras under tjänstens pipe-namn.
Två kameror har därför separata uppsättningar, och att byta namn på en kamera i gränssnittet förlorar dem inte. De
ligger i `settings.json` bredvid de andra inställningarna.

| Tangent | Effekt |
|---|---|
| `Ctrl+1` … `Ctrl+6` | hämtar förinställning 1–6 (numeriskt tangentbord också) |
| `Ctrl+R` | starta/stoppa inspelning |

Kortkommandona fungerar så länge huvudfönstret har fokus — vilket fält som än är valt.

### Lokal styr-endpoint (Stream Deck, Companion)

En liten HTTP-tjänst på **`127.0.0.1`**, **av** som standard. Slå på den i **Inställningarna**
("Lokal styr-endpoint", standardport **17823**). Den lyssnar bara på loopback, så den går inte
att nå utifrån; ett program som öppnar en port gör det bara på en uttrycklig begäran.

| Anrop | Effekt |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | hämtar förinställning |
| `POST /api/recording/start` | startar inspelning |
| `POST /api/recording/stop` | stoppar inspelning |
| `POST /api/recording/toggle` | växlar inspelning |
| `POST /api/tracking/toggle` | växlar Deep Tracking |
| `POST /api/patrol/start` | startar pendlingen (ändpunkter och hastighet från inställningarna) |
| `POST /api/patrol/stop` | avslutar pendlingen (inte paus — en fjärrkontroll har ingen återuppta-knapp) |
| `POST /api/patrol/toggle` | växlar pendlingen |
| `POST /api/replay/save` | sparar instant-replay-bufferten |
| `GET /api/status` | tillstånd som JSON |

Svaren är JSON — felen också, så att `curl | jq` inte kvävs av en HTML-sida. En okänd sökväg ger
`404`, ett felaktigt verb `405` (en `GET /api/recording/start` växlar ingenting), en förinställning utanför 1–6
`400`. Statusen kommer från samma pollning som fönstret visar; kommandon uppdaterar den omedelbart, så en
fråga direkt efter en `POST` rapporterar inte tillståndet från tidigare. Fält som tjänsten inte känner till
**utelämnas** i JSON i stället för att rapporteras som `0` — "okänd" och "0 %" är olika
påståenden.

```powershell
# titta
curl.exe -s http://127.0.0.1:17823/api/status | jq

# hämta förinställning 3, växla inspelning
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# pendling på och av igen
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

I **Bitfocus Companion** räcker en *Generic HTTP*-knapp med `POST` till
`http://127.0.0.1:17823/api/preset/3`; ett statusfält läser `GET /api/status` och visar
t.ex. `Recording` eller `Tally`. **Obs:** `/api/replay/save` skriver de buffrade sekunderna till ett klipp på
disken — **tjänsten** måste köra med `--replay-seconds <seconds>` för det. Utan en buffert svarar anropet
ärligt `409` med en orsak (`der Dienst läuft ohne Instant-Replay-Puffer`) i stället för att
rapportera framgång; den skrivna sökvägen finns i `Detail`. Se kapitel 24.

### Inspelning och tally-indikering

I förhandsvisningsbilden visar appen vad kameran och NDI-mottagaren rapporterar:

| Indikering | Betydelse |
|---|---|
| röd ram + `REC` | kameran spelar in |
| grön ram + `PROGRAM` | en NDI-mottagare har bilden i sändning (OBS DistroAV, vMix, TriCaster) |
| orange ram + `FÖRHANDSVISNING` | en NDI-mottagare visar den i förhandsvisning |

Tallyn kommer från `NDIlib_send_get_tally` i tjänstens NDI-sändare och visas också i
`GET /api/status` (fältet `Tally`). Om NDI-runtimen saknas eller tjänsten inte säger något om
tallyn visar appen **ingen** ram: en grön ram vore ett påstående här, och ”ingen fångar upp”
och ”jag vet inte” är inte samma sak.

---

## 20. Kamerans hårdvarutelemetri (batteri, SD-kort, temperatur)

Raden **Hårdvara:** i statusfältet visar vad kameran rapporterar om sig själv — inte vad
LunaBridge antar:

| Avläsning | Källa inuti kameran |
|---|---|
| `batteri 99 %` | avisering 8195/8196 (`BatteryInfo.level`); utan ett eget skalfält är värdet redan en procentandel |
| `på nät` | `power_type = ADAPTER_` i samma meddelande — det är nätdrift |
| `batteri 31 °C` | `BatteryInfo.temperature`, om kameran skickar den |
| `SD fritt 100 GB av 128 GB` | svar på `cmd 166` (`GetStorageResp`) eller avisering 8198 |
| `inget SD-kort`, `SD-kortet fullt`, `SD-kortet oformaterat`, … | `card_state` från samma svar |
| `kan spela in 1:30` | avisering 8225 (`StorageEncRemainInfo.record_time`, fält 1) |
| `kamera 38 °C` | avisering 8214 (`TempState.value`), med `varm!` vid `HIGH`/`HIGH_SHUTDOWN` |

**Vad som medvetet inte visas.** Om kameran ännu inte har rapporterat står det
`ingen rapport från kameran ännu` i raden — inte 0. Skillnaden spelar roll: ett rapporterat 0 % batteri betyder ”på väg
att dö”, en utebliven rapport betyder ”jag vet inte”. En visning som jämställer de två skulle avbryta en
inspelning som fortfarande kör. Av samma skäl **utelämnar** `GET /api/status` okända fält
helt i stället för att skicka dem som 0 eller en null-ersättare.

**Färg.** Raden blir **orange** när batteriet sjunker under 15 %, mindre än 5 % av kortet är
fritt, kortets tillstånd inte tillåter inspelning eller temperaturen rapporterar `HIGH`. Orange är en
varning; själva inspelningen är **röd** (se §19). Ett styrskript kan läsa samma värden från
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Varför kortnivån efterfrågas.** Batteriet kommer av sig själv (8195); kortnivån gör det inte —
avisering 8198 utlöses bara vid en förändring (kort i/ur, formatering), medan filen fortsätter växa
under en inspelning. Tjänsten frågar därför efter `cmd 166` var 30:e sekund så länge förbindelsen är uppe, så
att värdet är högst en halv minut gammalt.

**Verifieringsstatus.** Fältnumren och uppräkningsvärdena kommer från APK-dumpen; avkodaren är
fäst mot en byte-exakt upptagning av ett riktigt batterimeddelande och täcks av enhetstester
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). En jämförelse av de **visade** värdena mot en
körande kamera (batteri, kort, temperatur) återstår — till dess gäller: raden visar bara
det som rapporterats, men om kameran verkligen skickar alla värden är inte mätt.

## 21. Binda kamera-Wi-Fi till exakt en adapter

Under **Wi-Fi-adapter** i inställningarna finns knappen **Bind endast profilen till den här adaptern**. Den
skriver kamerans Windows-Wi-Fi-profil till den valda adaptern och **tar bort den från alla andra
trådlösa adaptrar** — steget du annars skriver för hand i Windows Wi-Fi-lista: leta
efter SSID:t, ange lösenordet och hoppas att det inbyggda kortet inte hittar kameran först.

**Varför städningen är själva poängen.** En profil som sparats utan `interface=` erbjuds på
**varje** trådlös adapter. Windows föredrar då kamerans AP (192.168.42.x) framför hemnätet så
snart det är inom räckhåll — internetanslutningen bryts mitt i en inspelning utan synlig
orsak. På en dator med tre trådlösa adaptrar (inbyggd, två USB) hamnar kameraprofilen därför
på alla tre, fastän den hör hemma på en. Det är normalfallet efter ett ombyte.

**Varifrån SSID och lösenord kommer.** Från **parkopplingen** (§4). Utan den skriver knappen ingen
profil och säger det. En LAN-adapter kan inte bära en Wi-Fi-profil; finns en sådan i listan
vägrar knappen, i stället för att producera ett netsh-fel som ser ut som ett riktigt problem.

**Att läsa loggen.** Varje rad har en typ och ett utfall:

| Typ | betyder |
|---|---|
| `Preflight` | kontrollerat eller städat **före** skrivning (inklusive att en gammal profil ersätts) |
| `OtherAdapter` | profil borttagen från en annan adapter (eller: fanns inte där) |
| `Import` | profil skriven till den valda adaptern — för alla användare, så att tjänsten kan ansluta |
| `Verify` | profillistorna **läses tillbaka** — bara den här raden avgör |

Skälet till den sista raden: `netsh wlan add profile` rapporterar ”lyckades” även när inget användbart
kom ut av det, och dess slutkod är opålitlig. Ett `Import/Ok` är därför inget bevis. Klart betyder
`Verify/Ok` på mål-adaptern **och** `Verify/Ok` på var och en av de andra.

**Att ersätta en profil — och vad huvudfönstrets knapp gör annorlunda.** Inställningsknappen
ersätter en befintlig profil; det körande kamera-Wi-Fi:t tappas kortvarigt. Resonemanget: lösenordet
från kameran är avgörande, en profil från en tidigare parkoppling bär den gamla nyckeln och misslyckas
med ”kan inte ansluta” medan allt ser uppsatt ut. Knappen **Anslut Wi-Fi** i huvudfönstret
fungerar annorlunda: den skapar en **saknad** profil (samma sekvens, ansluter sedan igen) men lämnar en
**befintlig** i fred — så att en körande länk inte rivs ner av ett klick. Den ställer bara in något när
adaptern är den som är **bunden i inställningarna**: bara då hör SSID, adapter och adapter-GUID
bevisligen ihop. För en andra kamera är det bara tjänsten som känner till dess adapter — inget
skrivs där, i stället för att lägga den första kamerans profil på fel adapter.

**Vallistan visar bara kort som kan bära en profil.** De virtuella `LAN-Verbindung*`-
adaptrarna som Windows lägger intill varje Wi-Fi-kort (Wi-Fi Direct) rapporterar sig som trådlösa men finns inte i
listan: en profil på en sådan adapter används aldrig. Det som återstår i listan är det som räknas — det
inbyggda kortet och USB-donglarna.

**Vad knappen inte gör.** Den installerar ingen drivrutin, byter inte namn på någon adapter och rör inte BLE-
parkopplingen. **Tjänsten** tar bara upp den valda adaptern när du **sparar** inställningarna (den binder via
`--if-guid`, se §8).

**Verifieringsstatus.** Sekvensen är testad mot en simulerad `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): ordning, städning av de andra adaptrarna,
ersättning och verifieringsstegen. Mätt på en verklig uppsättning (2026-12-05, tre trådlösa
adaptrar): efter bindningen bär kamera 1 (`WLAN 3`) exakt `Luna Ultra XXXXXX.OSC`, kamera 2
(`WLAN 4`) exakt `Luna Ultra 9SVKRS.OSC`, och internetkortet (`WLAN 2`) bär **ingen** Luna-
profil; båda tjänsterna rapporterar `connected=True` vid 30 fps efteråt. Det som förblir omätt är
fallet ”byta kort och binda direkt” — där är **ordningen** bevisad, men Windows beteende vid
import till en **nyinkopplad** USB-adapter är det inte.

## 22. Hämta inspelningar från kamerans minneskort

Knappen **Inspelningar…** i huvudfönstrets sidhuvud (intill **Inställningar**) öppnar
klippbläddraren: videorna som ligger på kortet **i kameran** — titta på dem och dra över dem till
datorn utan att ta ut kortet.

| Kolumn | Källa |
|---|---|
| `Fil` | `GET_FILE_LIST` (cmd 13) — **en** rad per inspelning, fastän två filer ligger på kortet (se nedan) |
| `Inspelad` | `GET_FILEINFO_LIST` (cmd 38); om kameran är tyst, taget från kamerans **filnamn** — markerat `(från filnamnet)` |
| `Längd` | endast cmd 38 — annars `–`, aldrig gissat |
| `Storlek` | huvudsvaret från kamerans filtjänst, ifyllt efter att listan visats |

**Listan kommer via tjänsten; nedladdningen går direkt till kameran.** Kameran tillåter
exakt **en** styrklient: om webbläsaren anslöt en andra gång skulle kameran släppa den
körande live-sessionen (mätt 2026-12-06 — bilden dog). Listan hämtas därför av
**tjänsten** i dess egen session (cmd 13/38 över styrkanalen); bara själva filerna går
direkt till kameran, via dess HTTP-filtjänst (`192.168.42.1`). Den tjänsten stöder också byte-
intervall (Range).

**Två filer, en inspelning.** Intill varje inspelning lagrar kameran `VID_*.mp4` och dess
lågupplösta kopia `LRV_*.lrv` (förhandsvisningsmaterialet från telefonappen) — samma tidsstämpel på båda.
Bläddraren slår ihop dem till **en** rad; den egentliga filen `VID_*.mp4` är det som visas och laddas ner.

**Varför storleken behöver en omväg.** `HEAD` besvaras med `405 Not Allowed` (nginx 1.24.0) — en
storleksfråga enbart via huvudet finns inte där. Därför skickas en begäran om **en** byte
(`Range: bytes=0-0`); kameran svarar `206 Partial Content` med
`Content-Range: bytes 0-0/<total size>`. Kroppen läses aldrig — bara huvudena går över tråden. Storlekarna
hämtas **efter** att listan är uppe (sex åt gången), så en kamera som inte anger någon längd håller inte
kvar listan; utan svar förblir storleken `okänd`.

**Nedladdning.** Välj en målmapp (standard: användarens Videomapp), sedan **Ladda ner alla…** eller
**Ladda ner urval…**. Med inget markerat laddar **Ladda ner urval…** ner allt. Filerna
sparas **en efter en** — kameran ska kunna fortsätta strömma medan det skrivs:

- Filen skrivs först till `<mål>.part` och byter namn först efter den sista byten. Ett avbrott (kameran
  borta) lämnar därför en uppenbart **oavslutad** `.part` och aldrig en halv MP4 som ser komplett ut.
  **Avbryt** gör precis det — `.part` ligger kvar som bevis.
- Ett namn som redan är taget får ` (1)` tillagt: en nedladdning skriver aldrig över en befintlig
  inspelning.
- Varje fil rapporteras för sig, aldrig som ett paket: en fil som misslyckas mitt i listan går inte
  igenom som lyckad. I slutet står det `x av y sparade till <mapp>` plus antalet misslyckanden.

**Inget på kortet ändras.** Det finns ingen radering, inget namnbyte och ingen överskrivning här — bara läsning och
nedladdning.

**Verifieringsstatus.** Mätt mot den verkliga kameran (2026-12-06, kamera 1, riktigt kort med
39 inspelningar): `cmd 13` returnerar 78 poster (`VID_*.mp4` + `LRV_*.lrv` per inspelning), `cmd 38` är
tyst — därför kommer datumet från filnamnen och **längden** förblir öppen. En nedladdning över samma
väg genomfördes live: **53,4 MB**, byte-exakt den storlek kameran angav i `Content-Range`.
Täcks av enhetstester (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: gruppering, namnbygge, namnkonflikt, `.part`-flöde) och
`LunaBridge.Probe`-växlarna `--filelist`, `--filesize`, `--download`.

**Vad som medvetet fortfarande saknas.** **Miniatyrbilderna** från tilläggspipelinen är **inte**
implementerade — listan visar namn, datum, längd och storlek, ingen stillbild. Och så länge kameran
inte svarar på cmd 38 förblir kolumnen `Längd` tom; det är en egenskap hos kameran, inte en
utelämning.

---

## 23. Pendling och tracking-förskjutning

Två bildkomponenter som hör ihop: kameran ska **röra sig av sig själv** (pendla fram och
tillbaka mellan två positioner) — och medan den följer en person ska personen **inte sitta exakt i
mitten** utan komponeras ordentligt i bild. Båda finns i fliken **Kamera** i huvudfönstret (under
*Mer* i arrangemanget Assistent).

### Pendling (”mjuk pendling”)

Två sparade positioner, fram och tillbaka mellan dem — långsamt och jämnt, inte i hopp. Ändpunkterna är
**förinställningsplatser**: välj *från* och *till* (1–6), plus `speed` i grader per sekund och `dwell per end`
i sekunder. **Starta pendling** börjar, **Stoppa pendling** avslutar.

| Fält | Intervall | Standard |
|---|---|---|
| Hastighet | 0,5 … 60 °/s (under det står den stilla, över det är det ett hopp) | 6 |
| Uppehåll vid ändarna | 0 … 3600 s | 3 |

**Varför det inte hackar.** Pendlingen driver kamerans **virtuella styrspak** (`cmd 226 MOVE` med en
`VirtualRC`-last, släppt med en tom `VirtualRC`) i stället för att kedja målvinklar. En kedja av
mål startar en ny in-/utrampning för varje enskilt steg och ser ut som en stegmotor; ett spakdrag
är ett **hastighets**kommando, och huvudet rör sig mjukt tills det släpps. Överföringsförhållandet
mättes vid enheten (2026-12-07): spak 10 → **0,68 °/s**, spak 30 → **2,05 °/s**, spak 60 →
**4,13 °/s**, dvs. linjärt vid **0,0688 °/s per spakenhet**. Om kameran avvisar körkommandot
står det i loggen (`Pendling: kameran avvisade körkommandot (<reason>) — pendlingen kör, men inte
mjukt.`) i stället för att låtsas att pendlingen är mjuk.

**Håll i stället för att kämpa.** Varje manuell rörelse av huvudet — **centrera**, att hämta en förinställning, ett drag i ett
axelreglage — **håller** pendlingen i stället för att två ställen reglerar mot varandra. Samma
sak händer så snart **deep tracking** slås på: huvudet behövs då. I båda fallen säger
tillståndsraden *varför* den hölls (”manuell rörelse”, ”tracking körs”). Ett klick på **Stoppa pendling** återupptar
på samma ställe, ett andra avslutar den helt.

**Vad som inte fungerar.** Medan pendlingen kör är ändpunkter, hastighet och uppehåll **låsta** (att ändra
dem mitt i körningen skulle böja den körande reglerloopen halvvägs). *Från* och *till* får inte vara samma
ställe, och en tom plats rapporteras i stället för att tyst köras till. Pendlingen tillhör
**kameran** — dess inställning ligger i `settings.json` under tjänstens kanalnamn, och ett kanalbyte
tar upp den (och håller en körande pendling).

### Tracking-förskjutning (komposition vid deep tracking)

Deep tracking centrerar den följda personen av sig själv. För tredjedelsregeln bör personen dock
stå **vid sidan av** mitten. Kryssrutan **Håll personen på den här platsen** slår på detta, reglagen
`X` (höger/vänster) och `Y` (upp/ned) ställer in platsen, och **Fasta positioner** erbjuder samma nio
platser som Insta360-appen.

**Platsen ställs in en gång; kameran håller den själv.** En ändring skickar `cmd 244 SET_PRESET_COMPOSITION`
**en gång** — kommandot bär den **punkt** som personens mitt ska sitta på (en bildandel, se
nedan) tillsammans med appens **markör**geometri (`0,0591 × 0,1051`); från och med då sköter kamerans egen
reglerloop efterföljningen. Det finns ingen sluten krets i datorn längre: en tidigare version skickade
små vinkelsteg var 250:e ms, och de ticken uppfattades av kameran som en ny start av dess egen
regulator och fick bilden att hacka. Kameran rapporterar aldrig kompositionen tillbaka (det finns ingen
`8318`-avisering), så gränssnittet bevakar självt `0x85`-trackingrutan för att se om platsen
faktiskt landade.

**Förskjutningen är i bildandelar, inte i grader.** `X = 0,15` betyder ”åt höger med 0,15 av
bildbredden” — och det förblir samma komposition vare sig du är på vidvinkeln eller på 22×
tele; i grader skulle samma värde bli en helt annan bild när man zoomar in. Reglagen
går ±0,45 (vid 0,45 sitter personen nästan vid kanten) och har standardvärdet 0. **Fasta positioner** ställer
reglagen till en av nio platser; den skickas sedan genom exakt samma beräkning som fri
finjustering.

| Fast position | x | y |
|---|---|---|
| Vänster | 0,267 | 0,447 |
| Mitten | 0,470 | 0,447 |
| Höger | 0,674 | 0,447 |
| Övre vänster | 0,267 | 0,224 |
| Uppe | 0,470 | 0,224 |
| Övre höger | 0,674 | 0,224 |
| Nedre vänster | 0,267 | 0,671 |
| Nere | 0,470 | 0,671 |
| Nedre höger | 0,674 | 0,671 |

(x åt höger, y nedåt; dessa är appens nio rutpunkter som bildandelar.)

**Tillståndsraden** under blocket säger var platsen står:

| Rad | Betydelse |
|---|---|
| `Förskjutning av.` | kryssrutan är tom. |
| `Ingen förskjutning — kameran centrerar själv.` | på, men X och Y är 0. |
| `Väntar på deep tracking (rutan måste vara uppe).` | på, men ingen trackingruta än. |
| `Platsen sätts …` | kommandot är på väg. |
| `Håller <spot> — kameran har riktat om (<n>× satt).` | trackingrutan flyttade till platsen. |
| `Satt: <spot> (<n>×) — kameran har ännu inte märkbart riktat om.` | skickat, men rutan har inte flyttat (än). |
| `Kameran bekräftade inte platsen — nytt försök inom kort (inte i loopens takt, så att bilden förblir stadig).` | ett misslyckat försök görs om med växande pauser (0,6 s, sedan upp till 4 s), inte i loopens tick. |

**Mätt vid enheten (2026-12-07).** Med målet på `x 0,267 / y 0,447` flyttade personrutan
från `0,400 / 0,191` till `0,149 / 0,111` och stabiliserade sig med sin mitt på `0,295 / 0,454` — den begärda
platsen, inom en hundradel av bilden. Den övre raden (`y 0,223`) kläms vid bildkanten när
personrutan är hög: markören kan inte nå den och kameran fäster den vid toppen — det är
kamerans eget beteende, inte ett fel i klienten, och det är vad appen visar också. Eftersom
kameran aldrig rapporterar kompositionen tillbaka (ingen `8318`) är ”accepterad” inte ”hållen”, och därför
bevakar gränssnittet trackingrutan självt och skriver ”har riktat om” eller ”inte märkbart riktat om än”.
Och den vänstra kanten är inte platsen: kommandot vill ha **mitt**punkten — att skicka personens
storlek i stället för markören får kommandot att se ut som om det inte gör något.

### Via den lokala styr-endpointen

`POST /api/patrol/start`, `/api/patrol/stop` och `/api/patrol/toggle` växlar pendlingen (§19). I
`GET /api/status` visas deras tillstånd som fälten **`Patrol`** (”Pendlar plats 1 ↔ plats 3 …”, saknas
när pendlingen är av) och **`TrackingOffset`** (”X +0,15 / Y 0”, saknas utan en körande förskjutning) —
så ett kontrollrum kan skilja ”av” från ”tjänsten känner inte till det fältet”.

### Verifieringsstatus

Båda täcks av **enhetstester** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): pendlingens rätlinjighet och tidsförlopp, vändning och uppehåll, den påtvingade
pausen samt förskjutningens platsberäkning och tillståndsövergångar.

**Mätt vid enheten (2026-12-07).** Pendlingens spaköverföring är linjär vid **0,0688 °/s per
spakenhet** (spak 10 → 0,68 °/s, 30 → 2,05, 60 → 4,13), och förskjutningen mättes mot en verklig
person: med målet på `x 0,267 / y 0,447` stabiliserade rutan sig med sin mitt på `0,295 / 0,454`.
Det som förblir öppet är att dessa är enstaka mätningar — om samma sak gäller för varje bildutsnitt och
varje person är nästa mätsteg, inte ett färdigt resultat.

---

## 24. Instant replay på datorn

Kamerans senaste sekunder ligger i tjänstens minne och kan skrivas till disken som ett klipp med
ett knapptryck — utan att röra kameran och utan att avbryta inspelningen.

### Slå på det

Bufferten är **av som standard** (den kostar minne; den som inte behöver den ska inte betala för den).
Tjänsten slår på den med två växlar:

| Växel | Betydelse |
|---|---|
| `--replay-seconds <n>` | fönsterlängd i sekunder; `0` (standard) betyder **av** |
| `--replay-dir <mapp>` | målmapp; standard är `Clips` intill tjänstens exe |

Det som buffras är den **kodade** bilddatan (HEVC), inte de avkodade bildrutorna: 30 sekunder är några
megabyte i stället för flera gigabyte. Att spara paketerar bara om, det **kodar inte om** — klippet
är bit för bit det kameran levererade.

### Spara

Tre sätt att göra samma sak:

* Knappen **Spara repris** i *Inspelning*-blocket i appen (syns så snart tjänsten kör
  med en buffer; utan buffer visas blocket inte alls).
* Kortkommandot **`Ctrl+Skift+R`** (`Ctrl+R` ensamt växlar fortfarande inspelning).
* `POST /api/replay/save` via den lokala styr-endpointen (§19) — t.ex. från Stream Deck eller Companion.

Klippet börjar alltid vid en **nyckelbild**, så det kan avkodas från sin första bildruta. Filnamnet
bär spartidpunkten (`Replay_2026-12-06_11-04-33.mp4`) — vilket är vad man menar med ”nyss”.
Bufferten **töms inte** vid sparandet: två repriser direkt efter varandra är ett normalt drag, den andra
får inte bli tom.

Under knappen visar appen hur mycket som för närvarande är buffrat (`28,4 s / 41,2 MB buffrade
(fönster 30 s)`), sökvägen till det senast skrivna klippet — eller skälet till att det senaste
försöket misslyckades (t.ex. ”bufferten är tom”, direkt efter en start).

### Verifieringsstatus

Bufferten och remuxen täcks av **enhetstester** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
fönster och bytestak, snittet vid nyckelbilden, en kortare begäran och ett klipp utan nyckelbild (det
markeras då som sådant). Ett test kör remuxen **med riktig ffmpeg** över testfilen och undersöker
filen tillbaka (ffprobe rapporterar HEVC 1280×720, en fullständig avkodningskörning går igenom).

**Ingen repris har ännu utlösts mot en verklig kamera** — det är nästa mätsteg.

---

## 25. Gränssnitt, färgschema och återställning

### De tre arrangemangen

Klienten kan arrangeras om under **Gränssnitt** i sidhuvudet — **Assistent**, **Cockpit** och
**Studio**. Alla tre använder **samma funktioner**; bara arrangemanget skiljer sig, och valet
sparas.

| Arrangemang | Vad det visar |
|---|---|
| **Assistent** | de tre vanligaste åtgärderna främst — **Starta inspelning** (undertext *till kamerans kort*, eller **Stoppa inspelning**, *kör — stoppa här*), **Spara de sista sekunderna** (*instant replay från livebilden*) och **Rikta in huvudet** (*centrera, väck eller hämta en förinställning*). En statusrad följer kameran (`Kameran kontrolleras …`, `Kamera <name> är redo — bilden körs med <n> fps.`, `Kamera <name> är ansluten — bilden återstår ännu.`, `Kamera <name> är inte ansluten — ”Anslut Wi-Fi” finns under ”Mer”.`). Allt annat ligger under expanderaren **Mer — huvud, förinställningar, bildväg, anslutning, diagnostik**. |
| **Cockpit** | hela tavlan — innehållet bakom flikarna **Kamera**, **Bild**, **Diagnostik** och **Logg**. Det här är arrangemanget som §5 beskriver. |
| **Studio** | reglage till vänster, en stor liveförhandsvisning till höger. |

### Färgschemat

Växeln för **färgschema** sitter i sidhuvudet (verktygstips `Byt färgschema (aktuellt: …)`) och
växlar **Följ Windows**, **Ljust** och **Mörkt**. I det mörka schemat färgas Windows **titelrader**
tillsammans med fönstret — annars skulle en ljus remsa sitta ovanför ett mörkt fönster. Temat
tillämpas innan det första fönstret ritas, så inget blinkar vitt vid start.

### Återställning per fönster

Varje inställningsfönster har en knapp **Återställ**. Den sätter **fälten i det fönstret** tillbaka till sina
standardvärden — inget annat. Den frågar först: *”Återställ alla fält i detta fönster till standardvärdet? Parkopplingen
med kameran behålls.”* Kamerakopplingen **behålls** (Wi-Fi-nyckeln, den parkopplade kameran, den
valda adaptern), och **inget skrivs förrän du trycker på Spara** — i loggen står det då *”Fälten återställda
till standardvärdena — ännu inte sparade.”* En återställning du inte menade kan fortfarande kastas genom att
stänga fönstret utan att spara.

För huvudfönstret se §5; för pendlingen och tracking-kompositionen se §23.

---

LunaBridge är ett oberoende projekt, inte kopplat till Insta360 (Arashi Vision Inc.).
”Insta360” och ”Luna” är varumärken som tillhör Arashi Vision Inc. och används här endast för att identifiera produkten.
Licens: Apache-2.0.
