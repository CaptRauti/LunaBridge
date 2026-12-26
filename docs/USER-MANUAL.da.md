# LunaBridge — Brugervejledning

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [**Dansk**](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Vælg mellem seks indbyggede looks, eller importér en .cube-fil. Justér styrken (0–100 %) for det virtuelle kamera og NDI.

Vælg et look, slå sammenligning fra, og klik på »Apply to virtual camera and NDI«. Klik på »Disable output and edit« for at redigere. Det valgte look forbliver aktivt på udgangen, indtil tjenesten genstartes. Hjælpeværktøjerne til billedkontrol vises kun i forhåndsvisningen.

Denne vejledning dækker **hele vejen fra installation til et kørende billede**: parring af kameraet,
tilslutning til dets Wi-Fi, føring af billedet ind i OBS/Teams, flytning af hovedet, et andet kamera,
automatisk opdatering, fejlfinding og afinstallation. Den gælder for LunaBridge **1.1.5** og nyere.

* Udskriftsvenlig kopi: `User-Manual.pdf` (følger med i ZIP-filen ved siden af denne fil)
* Kort installationsvejledning: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arkitektur og fasestatus: [`README.md`](../README.md)

---

## 1. Hvad LunaBridge er

**Insta360 Luna Ultra** sender sit live-billede som en HEVC-strøm over sit **eget Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge modtager denne strøm på en **anden Wi-Fi-adapter**,
afkoder den på GPU'en og offentliggør den som et **virtuelt kamera**.

| Kameravej | Navn vist til programmer | beregnet til |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, ældre Win32-programmer |

Begge veje viser det samme billede. Vælg den enhed, programmet tilbyder.

To programmer er involveret:

* **Windows-tjeneste** (`lunabridge-service.exe`) — ejer kamerakoblingen permanent. Kører uden en
  logget ind bruger og starter automatisk ved opstart.
* **Styrings-GUI** (`LunaBridge.Client`) — status, parring, hovedskydere, logs, opdateringer. Du kan lukke
  vinduet når som helst — **billedet bliver**, fordi tjenesten fortsætter med at køre.

---

## 2. Krav

| | |
|---|---|
| Styresystem | Windows 10 **2004 eller nyere** (build 19041) eller Windows 11, 64-bit |
| Disk | ~1 GB fri på `C:` (program, ffmpeg, runtime) |
| Rettigheder | **Administrator kun til installation** (tjeneste + virtuelt kamera) |
| Wi-Fi | **to** Wi-Fi-adaptere — se noten nedenfor |
| .NET | **ikke påkrævet** — programmerne leverer deres egen runtime |

> **Vigtigt: én Wi-Fi-adapter pr. kamera.** LunaBridge binder sig til **én** adapter (`--if-guid`,
> med `--if-index` som reserve) og holder sin forbindelse til kameraets AP permanent. Brug en
> **anden** adapter (USB Wi-Fi-stick), og lad den være alene til kameraet. Hvis du parrer kameraet over
> pc'ens eneste Wi-Fi-adapter, mister den adapter sit internet — Windows kan ikke være i
> hjemme-/kontornetværket og kameraets netværk samtidig.
>
> **Bindingen følger adapterens interface-GUID, ikke dens nummer.** Windows tildeler nummeret
> (`--if-index`) på ny ved hver start — efter en genstart, en gentagen driverinstallation eller ny tilslutning af
> USB-sticket kan den samme adapter pludselig bære et andet, og tjenesten finder den ikke længere
> ("kein Adapter mit ifIndex …", billedet forbliver sort). GUID'en ændrer sig ikke. Installationsprogrammet
> skriver derfor begge ind i tjenesten; en ældre installation, der kun kender `--if-index`,
> opgraderes af sig selv ved næste kørsel.

---

## 3. Installation

1. Download `LunaBridge-<version>-win-x64.zip` fra
   [udgivelsessiden](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Pak filerne ud i en **permanent** mappe, f.eks. `C:\Tools\LunaBridge-1.1.5`
   (ikke i `Temp` — afinstallationsoplysningerne peger derhen).
3. Dobbeltklik på **`Install.cmd`** og bekræft **UAC**-meddelelsen.

Installationsprogrammet verificerer pakken (SHA256), kopierer filerne til `C:\ProgramData\LunaBridge`
(undermapperne `app`, `client`, `bin`; indstillinger og logs ligger også der), registrerer Windows-tjenesten
og det virtuelle kamera og opretter genveje i Startmenuen og på skrivebordet. Der vises også en post
under **Apps og funktioner**. Der er ingen anden placering: programmet kører udelukkende fra
`C:\ProgramData\LunaBridge`, og genvejene peger også derhen.

> **SmartScreen.** Binærfilerne er usignerede (intet kodesigneringscertifikat). Windows rapporterer en
> "ukendt udgiver" ved første start → **Flere oplysninger → Kør alligevel**. Det er forventet.

Installationsprogrammet er tosproget (tysk/engelsk, efter Windows' visningssprog) og kan gentages:
**at installere fra ZIP-filen igen er opdateringsvejen** (se §12).

---

## 4. Første kørsel

Rækkefølge: **adapter → parring → forbind → billede**. Billedet vises, så snart forbindelsen er oppe.

### 4.1 Vælg Wi-Fi-kortet til kameraet

1. Tænd kameraet (batteri, ikke kun opladning).
2. Start **LunaBridge Client** (Startmenu) → **Indstillinger…**
3. I blokken **"Wi-Fi-adapter til kameraforbindelsen"** vælges den **anden** adapter.
   "Vis kun trådløse adaptere" skjuler LAN/Bluetooth, "Genindlæs" læser listen igen.
4. **Gem**. Hovedvinduets række **Wi-Fi-adapter** viser nu den valgte adapter inklusive dens
   `ifIndex` — det er tilknytningen "dette kamera sidder på denne adapter".

Nederst i samme vindue skifter **Sprog** brugerfladen (tysk/engelsk); ændringen
træder i kraft, når vinduet åbnes igen.

Uden et valgt Wi-Fi-kort er der ikke noget forbundet: statusrækken bliver stående på
"(ingen Wi-Fi-adapter valgt — åbn indstillinger)".

### 4.2 Par kameraet (Bluetooth LE)

I **Indstillinger**, blokken **"Kamera og parring (Bluetooth LE)"**:

| Felt/knap | Betydning |
|---|---|
| **BLE-navn** | valgfrit. Kameraet annoncerer kun slutningen af sit serienummer, f.eks. `9SVKRS`. Lad stå tom = den stærkeste enhed med tjenesten `BE80` tages og verificeres ud fra sin enhedsinfo. |
| **Kamera-SSID** | navnet på kameraets Wi-Fi, f.eks. `Luna Ultra 9SVKRS.OSC`. Sættes under parringen. |
| **Start parring** | finder kameraet over BLE og læser **SSID og Wi-Fi-adgangskode** ud af det og gemmer begge. |
| **Annuller** | annullerer et igangværende parringsforsøg. |
| **Simulation (uden kamera)** | testkørsel uden radio — kun til fejlfinding. |

**Kameraet beder om godkendelse på sin egen skærm — bekræft der.** Parringsloggen viser derefter f.eks.
`Parret: … · S/N … · Wi-Fi »Luna Ultra …OSC« (adgangskode læst, 12 tegn)`. Adgangskoden gemmes
i indstillingerne og skrives **ikke** til loggen.

### 4.3 Forbind

1. Tryk **Forbind** i hovedvinduet (sker automatisk ved start).
2. Hvis kameraets Wi-Fi endnu ikke er forbundet, **tilslutter tjenesten det selv ved start** (se §7) —
   eller du trykker **Forbind Wi-Fi**.
3. **Styringskanal: forbundet (pipe '…')** og **Billede: kører … fps** bekræfter driften.
4. Vælg det virtuelle kamera i OBS/Teams/Chrome (§1) — billedet er der.

---

## 5. Hovedvinduet

Vinduet kan opbygges på tre måder under **Overflade** i overskriften — **Assistent**, **Cockpit**
og **Studio** (alle tre tilbyder de samme funktioner; §25 gennemgår dem). Ved siden af skifter **farvetema**-
kontakten mellem **Følg Windows** / **Lys** / **Mørk** og tegner Windows-titellinjerne
om sammen med vinduet.

Resten af dette kapitel beskriver opbygningen **Cockpit**. Dets indhold ligger bag fire faner —
fanen **Kamera** indeholder kamerastyringen (status, billede, optagelse, tracking og hoved),
fanen **Billede** billedindstillingerne (§18), fanen **Diagnose** billedets og
strømmens tilstand og fanen **Log** loggen. Felterne til tjeneste og forbindelse ligger i en
sammenklappelig gruppe for sig selv **under fanerne** (i opbygningen **Assistent** ligger alt
undtagen de tre store knapper under *Mere*).

### Opbygningen Assistent

**Assistent** sætter de tre mest almindelige handlinger forrest:

| Knap | Undertitel |
|---|---|
| **Start optagelse** (eller **Stop optagelse**, mens den kører) | *til kameraets kort* / *kører — stop her* |
| **Gem de sidste sekunder** | *instant replay fra det kørende billede* |
| **Justér hovedet** | *centrér, væk, eller kør til et preset* |

Over dem følger en statuslinje kameraet — `Kameraet tjekkes …`, `Kamera <name> er klar — billedet kører med <n> fps.`, `Kamera <name> er forbundet — billedet mangler endnu.` eller
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Alt andet — hoved, presets,
billedvej, forbindelse, diagnostik og loggen — er foldet sammen under udvidelsespanelet **Mere — hoved,
presets, billedvej, forbindelse, diagnostik**. **Cockpit** er den opbygning, resten af dette
kapitel beskriver; **Studio** sætter styringen til venstre og en stor forhåndsvisning til højre.

### Status

| Række | Betydning |
|---|---|
| **Tjeneste** | tjenestetilstand: `Windows-tjenesten kører` / `Windows-tjenesten stoppet` / `starter Windows-tjenesten …` / `stopper Windows-tjenesten …` / `ingen Windows-tjeneste (udviklingsbuild)` |
| **Styringskanal** | dette vindues forbindelse til tjenesten: `forbundet (pipe '…')` eller `ikke forbundet — start tjenesten, og klik derefter på Forbind` |
| **Billede** | ringstørrelse, billedhastighed og skrevne billeder for den aktive kameravej (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Hovedvinkel** | sidst læste hovedposition (`roll 0,0° · pitch 0,0° · yaw 0,0°`); før den første "Læs vinkler" står der `(not in status — query with "Read angles")` |
| **Wi-Fi-adapter** | den bundne adapter + `ifIndex` — det er den, der skelner to kameraer fra hinanden; uden et valg `(ingen Wi-Fi-adapter valgt — åbn indstillinger)` |
| **Kamera** | parret kamera (navn/serienummer) eller `(ikke parret)` |
| **NDI** | NDI-udgangens tilstand: `aktiv (1 receiver)` / `aktiv (waiting for receivers)` / `off` / `runtime not found` / `ukendt`. Mens runtime mangler, åbner knappen **Hent NDI-runtime** ved siden af linjen den officielle side (ndi.video). Detaljer: §17. |
| **Hardware** | hvad **kameraet selv** rapporterer: `batteri 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Der vises kun rapporterede værdier — hvis kameraet endnu ikke har sendt noget, står der `endnu ingen melding fra kameraet` i stedet for et 0. Linjen bliver **orange** ved et batteri under 15 %, et næsten fuldt kort eller en høj sensortemperatur (en optagelse er rød, en advarsel er orange — bland dem ikke sammen). De samme værdier vises i `GET /api/status`, mens det lokale styre-endpoint er slået til. Detaljer: §20. |
| **Billedkvalitet** | hvad tjenesten **faktisk** beregner: `off`, eller f.eks. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Flagene ligger i tjenesteregistreringen, og kun tjenesten kender dem — appen spejler dem kun her. En tjeneste, der er for gammel til at kende feltet, rapporterer `ukendt (ældre tjeneste)` i stedet for en gættet linje. Detaljer: §18. |

### Billede

* **Returnér display** — giver kameraets display tilbage; live-visningen sættes på pause.
* **Hent billedet tilbage** — bringer live-visningen tilbage, efter displayet er givet tilbage.
* Note i vinduet: kameraets display og live-billedet udelukker hinanden i det aktuelle
  LunaBridge-build. Om **begge på én gang** er muligt, er et **åbent kontrolpunkt** i denne projektfase
  (kameraets Android-app kan begge; for LunaBridge er det endnu ikke målt). Detaljer: §9.

### Optagelse og tracking

| Element | Virkning |
|---|---|
| **Start optagelse** / **Stop optagelse** | optagelse **på kameraet** med de indstillinger, der er lavet der — live-billedet fortsætter uforstyrret. Linjen **Optagelse:** viser `klar`, `optager <name>, <n> s` (lampe rød) og efter stop `Optagelse gemt: <path>` — den sti er **på kameraet**, ikke på pc'en. |
| **Start deep tracking** / **Stop deep tracking** | som ét tryk på kameraets joystick: kameraet leder selv efter motivet og følger det. Linjen **Deep tracking:** viser `off` eller `aktiv <values>`. |

### Live-forhåndsvisning i appen

* **Vis forhåndsvisning** viser kameraets billede **inde i vinduet** (de samme billeder som i OBS, men
  uden at sende noget ud). Forhåndsvisningen læser den samme billedhukommelse som det virtuelle kamera,
  og derfor kører strøm, forhåndsvisning og optagelse samtidig; den sporede ramme tegnes ovenpå
  i rødt. Uden et billede står der `endnu ingen billedhukommelse fra tjenesten`.

Optagelse, deep tracking og forhåndsvisning i detaljer: §10.

### Tjenester & forbindelse (tjeneste, forbindelse, billedkvalitet, geometri)

Disse knapper og felter sidder i opbygningerne **Cockpit** og **Studio** i den sammenklappelige gruppe
**Tjenester & forbindelse — tjeneste, forbindelse, billedkvalitet, geometri** under fanerne; i
**Assistent** ligger de under *Mere*. Fanen **Diagnose** ved siden af viser billedets og
strømmens tilstand.

| Knap/felt | Virkning |
|---|---|
| **Kamera-IP** | standard `192.168.42.1` — ændres kun, hvis kameraet svarer på en anden adresse. |
| **Forbind** | forbinder dette vindue med den kørende tjeneste (automatisk ved start). |
| **Forbind Wi-Fi** | sætter dette kameras adapter tilbage på kameraets Wi-Fi uden at åbne Windows' Wi-Fi-indstillinger (bruger den gemte Windows-profil). Tjenesten forsøger det allerede ved start — knappen er til en forbindelse, der er faldet ud senere. |
| **Start tjeneste** / **Stop tjeneste** | starter/stopper Windows-tjenesten (start kan kræve administratorrettigheder). Kører den allerede, sker der intet. |
| **Genstart billedet** | førstehjælp, når billedet fryser. |
| **Stop billedet** | afslutter live-transmissionen rent — kameraet får sit display tilbage. |
| **Tjenestens billedkvalitet** | en rullemenu med færdiglavede profiler (720p som før, 1080p Lanczos, med/uden CAS-skarphed, med/uden GPU, 1440p) plus knappen **Anvend**. Listen er sat til tjenestens **faktiske** tilstand: kun når pipeline *og* billedstørrelse stemmer præcist overens med en profil, forvælges den; ellers er intet valgt, og linjen nedenfor siger, hvad tjenesten rapporterer — en forkert forvalgt profil ville være en påstand om en indstilling, der ikke kører. **Anvend** beder om administratorrettigheder (UAC), genstarter tjenesten (billedet falder ud i nogle sekunder) og er kun tilgængelig for den **installerede** version. Detaljer: §18. |

**Én instans pr. kamera.** Tjenesten kører normalt automatisk i baggrunden.

### Kamerahoved

Træk en skyder og slip — hovedet kører til den position. Skyderne holder de **ønskede**
værdier, vinkellinjen ovenover viser den **faktiske** position.

| Element | Betydning |
|---|---|
| **Panorering** | −180° … +180°. 0° er fremad, ±180° bagud. Mellem cirka −58° og −120° ligger en **spærret sektor** (endestop); værdier bagved (ned til −180°, venstre bagside) kan nås ved at klikke direkte. |
| **Hældning** | −60° … +90°. Under −60° kører hovedet mod sit endestop, så skyderen slutter der. |
| **Objektiv** | **Vidvinkel** eller **Telelinse** — hvilket der er monteret. Telelinsen flytter **hele** zoom-vinduet: 4.5× … 22.5× i stedet for 1× … 15×. Skyderens område og ankerpunkter følger dette. Aflæsningen bliver i objektivets egen skala; tjenesten omregner den til kameraet (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), ellers accepterer kameraet ikke værdien. |
| **Zoom** | 1× … 15× på vidvinklen, 4.5× … 22.5× med telelinsen. Kameraet har faste trin (vidvinkel 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); indimellem er området **trinløst**. Den samme kommando som appens zoomlinje (cmd 9). Objektivet kører i rampe i stedet for at springe — linjen nedenfor viser værdien **læst tilbage fra kameraet**, læst indtil den falder til ro. Værdier uden for vinduet **ignoreres** af kameraet, ikke begrænses — derfor slutter skyderen der. |
| **Zoom 1×** (**Zoom 4.5×** med telelinsen) | tilbage til zoom-vinduets begyndelse — den værdi, kameraet selv falder tilbage til ved et modeskift. |
| **Læs vinkler** | læser den aktuelle position tilbage fra kameraet. |
| **Midte (0°/0°/0°)** | kører til midterstillingen. |
| **Væk hovedet** | vækker et sovende hoved. Et sovende hoved **ignorerer positionskommandoer** og melder fantasiværdier — væk først, læs derefter. |
| **Bevæg hovedet live, mens skyderen holdes** | hovedet følger, mens du trækker (maks. ~20 kommandoer/s); uden markeringen bevæger det sig først, når du slipper. |

Rulning (rotation) har **ingen funktion** på denne enhed.

### Log

Hver handling og hvert tjenestesvar, inklusive Wi-Fi-automatikken. **Ryd** rydder panelet,
**Automatisk rulning** holder den nyeste linje synlig.

### Version, opdatering, logs, afinstallation, hjælp

| Element | Virkning |
|---|---|
| **Version** | installeret build (fra filen `VERSION` ved siden af EXE'en). |
| **Søg efter opdateringer ved start** / **Tjek nu** | søger efter det nyeste build på GitHub og installerer det efter ønske (§12). |
| **Hjælp** | åbner den korte vejledning inde i appen: seks skridt til et billede, Wi-Fi-hjælp, fejlfinding — plus knapper til denne vejledning som PDF og til den mappe, den ligger i. Virker uden internet, altså også i kameraets WLAN. |
| **Eksportér logs (ZIP)…** | samler GUI-log, indstillinger, kamerastatus, adapter-/netværksoplysninger og tjenestelogs i **én ZIP-fil** — det er vedhæftningen til en supportanmodning. |
| **Afinstallér…** | fjerner tjeneste og virtuelt kamera; indstillingerne i `C:\ProgramData\LunaBridge` bevares. |

---

## 6. Et andet kamera (egen adapter, egen tjeneste)

Hver Luna Ultra får **sin egen Wi-Fi-adapter** og **sin egen tjeneste**; begge kameraer er
`192.168.42.1`, kun adapteren (`ifIndex`) skelner dem fra hinanden.

1. Par det andet kamera med den **anden** adapter (indstillinger, §4.1/§4.2).
2. Kør **`Zweite-Kamera.cmd`** fra ZIP-filen **som administrator**.
   Den spørger kun om **adapterindekset** (standard `46` = `WLAN 4`) og **SSID'et for det andet
   kamera** (Enter = udledes fra de gemte Windows-profiler). Dette opretter tjenesten
   **`LunaBridge 2`** med det virtuelle kamera `LunaBridge 2 Virtual Camera`.
3. Skift mellem kameraer øverst i klienten (**Styr kamera:**) — rækken **Wi-Fi-adapter**
   viser, hvilket kamera der sidder på hvilken adapter.

> To kameraer på **én** adapter virker ikke: Windows kan kun være i ét netværk pr. adapter.
> Forbindelsen falder så ud, eller parringen fører ingen vegne.

Fra repositoriet (udvikling) er dette
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) med `-IfIndex` og `-WlanSsid`.

---

## 7. Wi-Fi-automatik og forbindelser, der falder ud

Tjenesten ejer kamerakoblingen — også på tværs af pc-genstart.

**Ved tjenestestart:**

1. Kameraets Wi-Fi er **allerede forbundet** → intet at gøre, loggen siger det
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. Det er **ikke forbundet**, og SSID'et er kendt (`--wlan-ssid`, sat af installationsprogrammet fra
   parringen) → den **gemte Windows-profil** tilsluttes, og tjenesten venter på forbindelsen
   (som standard op til 20 s, `--wlan-timeout-ms`).
3. Der er **intet** SSID sat → tjenesten udleder det fra de gemte Windows-profiler. Hvis **to** kamera-
   netværk er gemt, **gætter den ikke** — loggen oplister begge og angiver skiftet:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Under kørsel — automatikken gentages:**

Tilslutningen ved start er kun det første forsøg. **Så længe der ikke kommer et billede**, prøver tjenesten
igen **én gang i minuttet** (`--wlan-retry-sec`, standard `60`; `--no-wlan-retry` slår det fra) — så du
kan tænde kameraet senere uden at trykke på noget. Mens billedet kører, spørger tjenesten ikke om noget
og skriver intet.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Kun den **første** fejl i en kørsel bærer det fulde hint; gentagelserne nævner kun årsagen
(denne vejledning gentager sig ikke hvert minut). Når det virker, vises den forbundne linje i
loggen — billedet kan komme nu.

**Hvis forbindelsen falder ud senere**, genopretter knappen **Forbind Wi-Fi** i hovedvinduet den —
uden Windows' Wi-Fi-indstillinger. Netværket skal have været **tilsluttet manuelt én gang**: Windows
gemmer profilen ved første parring, og kun sådanne profiler kan tjenesten tilslutte.

**Meddelelser i loggen** (de vigtige — præcis som vist i vinduet):

| Meddelelse | Betydning / hvad du skal gøre |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | tilslutning i gang. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | alt godt, ingen handling nødvendig. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | tilslutning lykkedes. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kameraet er aldrig blevet tilsluttet manuelt på denne adapter (eller SSID'et er stavet forkert). De oplistede netværk skal tilhøre kameraet — ellers er det det forkerte Wi-Fi-kort, der er valgt. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapter mangler/deaktiveret eller sat i en anden pc. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kameraet er slukket, uden for rækkevidde, eller dets AP er endnu ikke oppe. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | par (§4.2), eller indtast SSID'et. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows afviste tilslutningen (f.eks. en ødelagt profil) — tilslut netværket manuelt én gang, og prøv derefter igen. |

**Tjenesten** rapporterer den samme automatik i sin egen log (`C:\ProgramData\LunaBridge\logs`,
med præfikset `[wlan ]`). To af disse linjer er vigtige for opsætningen, fordi de sker ved start og
**ikke** vises i vinduet:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Yderligere tjenestelinjer: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatikken er **ingen erstatning for Windows-indstillingerne**: den bruger eksisterende profiler, men
opretter ingen. Efter den første parring har du ikke længere brug for Windows' Wi-Fi-liste.
Slå den fra med `--no-wlan`.

---

## 8. Kørsel uden GUI (tjeneste i hånden)

Tjenesten er et almindeligt Windows-program og kan startes direkte:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

De vigtigste kontakter:

| Kontakt | Betydning |
|---|---|
| `--ip` | kameraets adresse, standard `192.168.42.1` |
| `--if-index` | **Wi-Fi-adapter til dette kamera** — uden den kan to kameraer ikke skelnes. Kun reserve: nummeret kan ændre sig efter en genstart |
| `--if-guid` | **stabil adapterbinding** — interface-GUID for den samme adapter (`Get-NetAdapter \| fl InterfaceGuid`). Vinder over `--if-index`; hvis adapteren mangler, gælder indekset |
| `--wlan-ssid` / `--wlan-profile` | tilslut kameraets netværk (profil) ved start |
| `--wlan-timeout-ms` (standard 20000) / `--no-wlan` | ventetid for tilslutning / slå automatikken fra |
| `--wlan-retry-sec` (standard 60) / `--no-wlan-retry` | gentag tilslutningen under kørsel / ingen gentagelse |
| `--ffmpeg` | sti til `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuelt kamera |
| `--no-vcam` | kun stream/afkodning, intet virtuelt kamera (diagnostik) |
| `--log <file>` | logfil |
| `--no-rewake` | deaktivér automatikken til at vække hovedet igen (§11) |
| `--no-stall` / `--no-stall-wake` | stall-watchdog fra / uden vække-ladderen (§9) |
| `--stall-rebuild <n>` | efter n mislykkede forsøg genopbygges TCP-sessionen (standard 6 ≈ 30 s, `0` = fra) |
| `--seconds <n>` | afslut efter n sekunder (0 = fortsæt med at køre) — til tests |

Uden `--service` kører den samme EXE som en konsolproces og forbliver styrbar fra GUI'en.

---

## 9. Display og live-billede

* **Returnér display** frigiver kameraets display, **Hent billedet tilbage** tager det tilbage.
* Ved start-live sender tjenesten kommandoen **118 `{1:5}`** (folder hovedet ud) og **aldrig**
  118 `{1:1}` (appens "fold for album").
* **Hvis hovedet alligevel parkerer** (standby, fladt/gråt billede) opdager tjenesten det ud fra de afkodede
  billeder selv (`ParkedFrameDetector`) og vækker hovedet igen — højst ét forsøg hvert 15. s.
  Deaktivér med `--no-rewake`.
* **Hvis billedet står stille, mens styringskanalen fortsat svarer** (tælleren `frames=` i
  `service.log` holder op med at vokse, `connected=True`, og kameraet kvitterer for hver kommando), sidder live-vejen
  fast **inde i kameraet** — ikke ringen, ikke det virtuelle kamera, ikke Wi-Fi. Tjenesten
  eskalerer af sig selv, ét trin hvert 5. s: `cmd 1`, fra det tredje forsøg også vække-stigen
  (226/248/118), og fra `--stall-rebuild` (standard: det sjette forsøg, altså efter ca. 30 s) bliver
  **TCP-sessionen afbrudt og genopbygget**. Kun en ny session genopbygger kameraets live-vej
  (målt 2026-12-01: et seks minutter langt stop sluttede, så snart en frisk session var oppe). Hvert trin
  logges som en `[stall]`-linje (§14); deaktivér med `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Kameraet parkerer desuden selv via sin **Auto Power Off**-timer, når der ikke kører en session —
  sæt den til *Aldrig* på enheden, hvis hovedet skal blive ude.
* **Åbent kontrolpunkt:** om kameraets display og live-billedet er mulige **samtidig**.
  Det er fastslået, at kameraets Android-app kan begge dele på én gang; for LunaBridge er det ikke
  blevet målt. Klientens note formulerer det som en **enhedsegenskab** ("Kameraets eget display
  og live-videoen udelukker hinanden på enheden — sådan er kameraet bygget, og
  den officielle app opfører sig på samme måde.") — kun **LunaBridge**-fundet er understøttet så
  langt; udsagnet om selve enheden forbliver åbent, indtil det er målt.

---

## 10. Optagelse, deep tracking og live-forhåndsvisning

Disse tre knapper styrer **kameraet**, ikke pc'en. De går gennem tjenesten (§5, "styringskanalen")
— kameraets egen app er **ikke** nødvendig. Med to kameraer gælder de altid for det kamera, der er
valgt øverst: vælg kameraet, tryk **Forbind**, brug derefter knapperne.

### Optagelse

| Element | Virkning |
|---|---|
| **Start optagelse** | starter optagelsen **på kameraet**; live-billedet fortsætter |
| **Stop optagelse** | afslutter den og melder filnavnet; filen bliver på kameraet |
| **Optagelse:** | tilstandslinje med en lampe: `klar` (lampe grå), `optager <name>, <n> s` (lampe **rød**), efter stop `Optagelse gemt: <path>` (lampe grå) |

* **Optagelsen kører på kameraet med de indstillinger, der er sat der** (opløsning, billedhastighed,
  format). LunaBridge sender kun "start"/"stop" — der er **ingen** optagelsesindstillinger i appen.
  Hvis du vil have 4K eller en anden billedhastighed, sæt det på kameraet.
* **Live-billedet og optagelsen udelukker ikke hinanden** (målt 2026-12-04: uændret ~30 fps
  under optagelsen, sessionen bliver oppe). Billedet til OBS fortsætter.
* **Filen ligger på kameraets hukommelseskort, ikke på pc'en.** Den viste sti er
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — den findes med vilje ikke i Windows'
  filsystem. For at få den: forbind kameraet via USB, eller brug kameraets egen app.
* **Filnavnet kommer som en separat meddelelse**, cirka tre sekunder **efter** stop-kommandoen —
  ikke som dens svar. En kortvarigt tom linje er ikke en fejl.
* Når der ikke kører en optagelse, melder stop `Optagelsen kører ikke (…)`; kommandoen gør
  derefter intet.

### Deep tracking

| Element | Virkning |
|---|---|
| **Start deep tracking** | som **ét tryk på kameraets joystick**: kameraet leder selv efter motivet og følger det |
| **Stop deep tracking** | stopper følgningen |
| **Deep tracking:** | `off` eller `aktiv <values>` med de værdier, kameraet melder (`x=0.43 y=0.32 w=0.11 h=0.25`, alle 0…1, relative til billedet) |

* **Registrering, ikke manuel valg.** Kameraet finder motivet ved objekt-/ansigtsregistrering.
  At tegne en ramme i hånden (vælge et mål) er noget andet og bruges ikke her.
* **Efter stoppet registrerer kameraet fortsat** og melder en ramme — men det **følger ikke længere
  motivet**. Tilstandslinjen går tilbage til `off`. At læse "der kommer en ramme" som "tracking kører"
  tager fejl af en stoppet tracking.
* Lige efter forbindelsen kan starten komme **for tidligt**; kameraet afviser den med en begrundelse
  (`Tracking aktiveres ikke (…)`). Tryk bare igen.
* Den sporede ramme tegnes som en **rød ramme** i live-forhåndsvisningen (nedenfor) — kun mens trackingen
  kører.

### Live-forhåndsvisning i appen

* **Vis forhåndsvisning** viser kameraets billede **inde i vinduet** (ca. 230 px højt) — for at tjekke
  indramning, fokus og tracking uden at skifte til OBS.
* Forhåndsvisningen læser **den samme billedhukommelse, som det virtuelle kamera fylder**; den laver **ingen anden
  videoforespørgsel** til kameraet (kameraet ville kassere en anden forespørgsel). Derfor kører stream, forhåndsvisning
  og optagelse samtidig.
* Hvis den siger `endnu ingen billedhukommelse fra tjenesten`, er der endnu ikke bygget et billede — forhåndsvisning og
  stream ankommer sammen. Billedet vises kun, **ikke** gemt og sendes ingen steder hen; det,
  OBS/Teams modtager, er den samme sekvens af billeder.
* Tjenestens loglinjer forbliver **tyske**, selv i den engelske app (`service.log`), f.eks.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. At leve med hovedet

* Sovende hoved: tryk **Væk hovedet** først, derefter **Læs vinkler** — den **tilbagelæste værdi** er
  beviset, ikke svaret på kommandoen.
* Efter en længere pause parkerer kameraet sig selv; tjenesten vækker det ved næste billede (§9).
* Positioner angives i grader; opnåelige er panorering −180…+180° (spærret sektor −58…−120°),
  hældning −60…+90°, rulning uden funktion.

---

## 12. Opdatering

* **Automatisk:** "Søg efter opdateringer ved start" (standard) tjekker GitHubs udgivelsesside. Hvis
  der findes en nyere build, hentes den, dens **SHA256-kontrolsum** verificeres, arkivet udpakkes, og
  installationsprogrammet startes med UAC. LunaBridge stoppes forinden og genstartes bagefter. Indstillinger i
  `C:\ProgramData\LunaBridge` bevares.
* **Manuelt:** hent den nye ZIP, udpak, kør `Install.cmd` — installationsprogrammet genkender den
  eksisterende installation og beholder adapterbindingen (`--if-guid`, plus `--if-index` som
  reserve) og Wi-Fi-målet (`--wlan-ssid`). Hvis den eksisterende installation kun kender `--if-index`,
  udleder installationsprogrammet GUID'en fra den, mens adapteren stadig svarer under det nummer.
  Byte-identiske filer røres ikke, hvilket er grunden til, at opdatering oven på en kørende installation virker.
* **Kontrolsum passer ikke** → der installeres **intet** (beskyttelse mod ødelagte downloads). Hent
  ZIP'en fra udgivelsessiden igen.

---

## 13. Afinstallation

* **Afinstallér…** i klienten (fjerner tjenesten og det virtuelle kamera) **eller**
* **`Uninstall.cmd`** fra den udpakkede ZIP **som administrator** **eller**
* **Apps og funktioner** → *LunaBridge*.

Indstillinger, logs og den gemte kamera-parring ligger i `C:\ProgramData\LunaBridge` og bevares med
vilje — for en fuldstændig fjernelse skal du slette den mappe manuelt.

---

## 14. Logs, diagnostik, support

**`Diagnose.cmd`** (i ZIP'en) indsamler en statusrapport for pc'en (Windows-build, tjenester,
adaptere, virtuelt kamera) og skriver den ved siden af scriptet. **Eksportér logs (ZIP)…** i klienten
indsamler desuden GUI-loggen, indstillinger, kamerastatus og tjenestelogs.

Til en supportanmodning bedes du vedhæfte **én** eksport-ZIP og angive:

1. hvilket trin der fejler (installation / parring / Wi-Fi / billede / virtuelt kamera),
2. hvilken kamera-build (serienummer) og hvilken adapter (`Wi-Fi adapter`-linjen),
3. logmeddelelsen **ordret** — for Wi-Fi-problemer linjen fra §7 (tjenesten logger på tysk).

---

## 15. Fejlfinding

| Symptom | Sandsynlig årsag | Afhjælpning |
|---|---|---|
| `Control channel: not connected` | tjenesten kører ikke | **Start tjeneste** (administrator), derefter **Forbind**. |
| Intet billede i OBS/Teams | forkert enhed valgt, eller tjenesten stoppet | tjek enhedslisten (§1), **Genstart billedet**. |
| Billedet forbliver sort, hovedet foldet | kameraet i standby | **Væk hovedet**, sæt `Auto Power Off` til *Aldrig*. |
| Parringen finder intet | kameraet slukket / BLE optaget / forkert navn | tænd kameraet, ryd BLE-navnet, **Start parring** igen. |
| Parringen lykkes, men intet billede | kameraets netværk ikke forbundet | tryk **Forbind Wi-Fi**, tjek loglinjerne i §7. |
| Wi-Fi falder ud efter standby | adapterens strømbesparelse | Enhedshåndtering → **Strømstyring**: fjern markeringen i "Tillad, at computeren slukker for denne enhed". |
| Internet væk, mens kameraet kører | kameraet på den eneste Wi-Fi-adapter | brug en **anden adapter** (§2). |
| Andet kamera leverer intet billede | samme adapter, samme ring | egen adapter + egen tjeneste (§6). |
| Virtuelt kamera mangler efter en opdatering | filteret ikke registreret | kør `Install.cmd` igen (administrator). |
| Billedet skævt, flerdobbelt, gråt (OBS/Teams/Zoom) | kameraets stream og ringen havde forskellige størrelser — filteret er bygget til en fast 1280×720 | **Installér opdateringen** (§12): fra 1.1.7 skalerer tjenesten streamen til ringens størrelse (strakt indtil 1.1.8 — se næste række). Hvis ringen stadig ikke passer, viser filteret **sort** i stedet for et forskudt billede, og `service.log` nævner begge størrelser ("WARNUNG: Ring liefert …") — eksportér loggene (§14). |
| Billedet står stille, styringskanalen svarer, `frames=` i `service.log` holder op med at vokse | kameraet leverer ingen video i denne session — dets live-vej sidder fast (ikke et Wi-Fi-, ring- eller filterproblem) | Fra **1.1.8** venter tjenesten ca. 30 s og genopbygger selv TCP-sessionen (§9); før det **Genstart billedet** eller genstart tjenesten. Spor: `[stall]`-linjer i loggen (§14). |
| Billedet strakt i bredden eller klemt i højden (forkert billedformat i OBS/Teams/Zoom) | kameraet streamer ikke 16:9 (f.eks. 4:3 eller portræt), mens ring og filter er fastsat til 1280×720. Indtil **1.1.8** strakte ffmpeg streamen hårdt til 1280×720 | **Installér 1.1.10** (§12): tjenesten skalerer bevarende på billedformatet og udfylder resten med **sorte bjælker** — billedet er derefter korrekt, med sort i siderne (eller top/bund). Spor: `[stat ] Hinweis: Kamera streamt WxH …` i `service.log` (§14). |
| Intet er klart | — | **Eksportér logs (ZIP)…** og §14. |

---

## 16. Filer i pakken

| Fil | Formål |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | installér / afinstallér (administrator) |
| `Install-LunaBridge.ps1` | det installationsprogram, som `Install.cmd` kalder |
| `Zweite-Kamera.cmd` | opret den anden tjeneste til det andet kamera |
| `install-lunabridge2.ps1` | scriptet bag det (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | statusrapport for pc'en |
| `Set-LunaBridgeQuality.ps1` | ændr billedkvaliteten for en tjeneste (flag + genstart); også det, som **Anvend**-knappen i appen kalder (§18) |
| `VERSION` | versionen af pakken (klienten viser den også) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | denne vejledning som PDF |
| `README-INSTALL.md` / `.en.md` | kort installationsvejledning |
| `THIRD-PARTY.md` / `.en.md` | licenser for de medfølgende tredjepartskomponenter |
| `payload\` | programmer, ffmpeg, virtuelt kamera; `payload\client\help\` indeholder de PDF'er, som Hjælp-knappen åbner |
| `payload\checksums.sha256` | kontrolsummer for alle pakkens filer (installationsprogrammet verificerer mod den) |

## 17. NDI-udgang (OBS, vMix, DistroAV)

Hver tjeneste annoncerer desuden sit billede på netværket som en **NDI-kilde** — ingen ekstra
software, ingen anden stream fra kameraet. Kilden hedder

    MACHINENAME (LunaBridge)        kamera 1
    MACHINENAME (LunaBridge 2)      kamera 2

Navnet før parentesen er Windows-maskinnavnet; det kommer fra NDI-runtime, ikke fra
LunaBridge. Netop den streng vælger du i OBS (DistroAV/NDI) eller vMix.

**Omkostning:** ingen, så længe ingen ser med. Når der ikke er tilsluttet en modtager, kopierer tjenesten
slet ingen billeder og sender intet; først når en modtager forbinder, læses ringen. Hold øje med **NDI:**-linjen i
hovedvinduet:

| Visning | Betydning |
|---|---|
| `aktiv (1 receiver)` | en modtager er tilsluttet, billeder flyder |
| `aktiv (waiting for receivers)` | kilden er annonceret, ingen ser med |
| `off` | NDI-udgangen deaktiveret (`--no-ndi`) |
| `runtime not found` | NDI-runtime mangler på denne pc (gratis fra ndi.video) |
| `ukendt` | tjenesten er ældre end denne funktion |

**Forudsætning:** den gratis NDI-runtime (NDI 5 eller 6, "NDI Runtime" fra ndi.video) på den maskine,
som kører tjenesten. Uden den fungerer LunaBridge uændret — kun NDI-linjen melder
`runtime not found`. Så længe det er tilfældet, viser hovedvinduet en **Hent NDI-runtime**-knap
ved siden af NDI-linjen; den åbner den officielle downloadside (ndi.video). NDI Tools indeholder runtime
og er gratis. NDI-modtagere skal søge på det normale LAN/WLAN — ikke inde i kameraets eget isolerede
AP-subnet `192.168.42.0/24`.

**Deaktivér eller omdøb** — ligesom navnet på det virtuelle kamera en indstilling, der sættes ved installationen:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # no NDI source
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # different source name
```

Uden argumenter er NDI **til** og bærer det virtuelle kameras navn (`--vcam-name`), altså
`LunaBridge` eller `LunaBridge 2`. Indstillingen ligger i tjenesteregistreringen; at ændre den senere
betyder at køre installationsscriptet igen som administrator.

**To kameraer, to kilder:** kamera 1 og kamera 2 kører som separate tjenester med separate ringe
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — hvilket er grunden til, at der dukker to uafhængige NDI-enheder op i OBS,
som hver kan optages for sig.

## 18. Billedkvalitet (skalering, GPU, skarphed)

Kameraet sender **720p over Wi-Fi**. Tjenesten afkoder HEVC og lægger NV12-frames i den delte
ring, som det virtuelle kamera, forhåndsvisningen og NDI læser fra. *Hvordan* den gør det, er en
tjenesteindstilling: standarden er nøjagtig den adfærd, du havde, og på anmodning skalerer den med Lanczos,
afkoder på GPU'en og skærper kontrastadaptivt.

| Kontakt | Værdier | Standard |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= gammel adfærd) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | annonceret størrelse (ring, virtuelt kamera, NDI) | `1280` / `720` |

**Overhead og spejling (`--flip`, `--mirror`).** `--flip on` roterer billedet 180° — til
kameraer, der hænger på hovedet fra en truss eller en bom. Det er en rigtig rotation, ikke et aksespejl:
tjenesten beregner `hflip,vflip`. `--mirror on` spejler vandret (`hflip`), til teleprompter- og
spejlopsætninger. Begge sidder **før** den delte ring, så de beregnes én gang og er derefter korrekte for
det virtuelle kamera, NDI og forhåndsvisningen på samme tid — ikke tre gange.

I appen ligger de to kontakter under **Tjenester & forbindelse → Billedgeometri** ("Rotér 180° (overhead)" og
"Spejl vandret"), med **Anvend geometri**-knappen lige under dem. Ligesom skalering og
skarphed hører de til tjenesteregistreringen, men de har deres egen knap: **Anvend
geometri** skriver **kun** `--flip`/`--mirror` og genstarter tjenesten (UAC) — størrelse, opskalering og
skarphed forbliver som de er, fordi scriptet viderefører kontakter, som ikke er angivet, fra den
eksisterende registrering. **Anvend**-knappen i kvalitetsblokken ovenfor skriver geometrien sammen
med den valgte profil. Begge knapper genstarter tjenesten og kræver administratorrettigheder. Så længe
den kørende tjenestes geometri er ukendt, er kontakterne låst — bedre at lade dem være i fred
end ved et uheld at annullere en eksisterende rotation.

**Panorering/hældning følger rotationen.** Med et roteret billede vender appen automatisk skyderens og presetternes
retning, så "venstre" virkelig går til venstre. Med et spejlet billede vendes den vandrette akse;
ved 180° begge akser. Det dækker skydere, piletaster og presets — et gemt
preset kører altid til det samme sted i billedet, uanset hvilken geometri der kører.

**Praktisk bemærkning om `--hwdec cuda`:** ved hardwareafkodning kopieres de afkodede billeder tilbage fra
VRAM til system-RAM (`hwdownload`), før de når den delte ring `LunaBridgeFrames` og NDI. På en
svag iGPU betyder to kameraer med `--hwdec`, at denne tilbagelæsning kører to gange over den samme PCIe-bus — for
720p30 kan ren CPU-afkodning (`off`) give lavere busbelastning og mere stabile billedhastigheder end `--hwdec`.

**Ændring i appen:** *Tjenester & forbindelse → Tjenestens billedkvalitet* → vælg en profil → **Anvend**.
Listen er sat til den **faktiske** tilstand (se §5): hvis både pipeline *og* størrelse ikke matcher nogen
profil, er intet forvalgt, og linjen nedenfor siger, hvad tjenesten virkelig melder. **Anvend** kræver
administratorrettigheder (UAC) og genstarter tjenesten — billedet falder ud i nogle få sekunder. **Bagefter optager forhåndsvisning,
virtuelt kamera og NDI selv den nye billedstørrelse** — appen behøver ikke en
genstart; forhåndsvisningen genopbygger sig selv til den nye størrelse. Kameraposten i
Teams/OBS forbliver; det virtuelle kamera **genoprettes ikke**, fordi en genoprettelse ville efterlade
dubletposter.

**Ændring i en terminal** (det samme script, som knappen kalder):

```powershell
# 1080p, Lanczos, GPU decoding
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS sharpening
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# look, change nothing
.\Set-LunaBridgeQuality.ps1 -DryRun

# back to the default (720p, no filters)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# without a restart (the new flags apply on the next service start)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Scriptet kræver **administratorrettigheder** (det skriver til tjenesteregistreringen). Det ændrer kun
kvalitetsflaggene; kameranavn, Wi-Fi-adapter, NDI-navn og alt andet i registreringen forbliver
som de var. Det logger til `C:\ProgramData\LunaBridge\quality.log`.

**Ved installation eller opdatering** accepterer `Install-LunaBridge.ps1` de samme indstillinger (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). En
opdatering **uden** disse kontakter beholder det, tjenesten allerede havde — indstillingen overlever opdateringer,
og afinstalleringen fjerner den sammen med tjenesten.

**To ærlige bemærkninger.** Opskalering opfinder ingen detaljer: kilden forbliver 720p, og gevinsten er *ét* godt
skaleringstrin med Lanczos i stedet for et andet, billigt et inde i Teams eller OBS, plus CAS-skarphed
mod den blødhed, som Wi-Fi-komprimeringen efterlader. 1440p/2160p gør billedet større, ikke
bedre. Og flaggene **skal** matche ringens billedstørrelse — hvilket er grunden til, at det virtuelle kamera læser
størrelsen fra ring-headeren og annoncerer nøjagtigt det, tjenesten producerer; en størrelse, der ændres
i hånden uden en tjenestegenstart, giver dig intet billede.

**To kameraer:** indstillingen hører til *én* tjeneste hver. Til kamera 2 vælges
`LunaBridge2`-tjenesten (`-ServiceName LunaBridge2`), eller skift kameraet i appens kameraliste — listen viser
derefter det pågældende kameras værdier.

---

## 19. Presets, Stream Deck/Companion og tally

### Presets (faste kamerapositioner)

Seks slots per kamera. Hvert slot er en knap i bjælken over akserne: **venstreklik kalder op**,
**højreklik** åbner menuen (kald op, gem/overskriv, omdøb, ryd). Knappen **Gem position**
gemmer den aktuelle position på et valgt slot.

Et preset husker **panorering, hældning, zoomtrin og objektiv** (vidvinkel eller tele). Objektivet styres først,
fordi telelinsen flytter hele zoom-vinduet — et "6×" på vidvinklen er en anden
billedstørrelse bagefter. Zoomtrinnet anvendes kun, når det passer til det angivne objektivs område;
ellers forbliver zoomen som den er, og bevægelsen er stadig korrekt.

**Det, der gemmes, er en måling.** Ved lagring læser appen vinklen tilbage fra kameraet
i stedet for at tage skyderens position: skyderen er den sidste *kommando*, og et sovende hoved har aldrig
udført den. Efter en håndbevægelse på gimbalen matcher intet preset længere den faktiske vinkel —
slottets fremhævning forsvinder derefter af sig selv i stedet for at lyse videre.

Presets hører **til kameraet**, ikke til listen: de gemmes under tjenestens pipe-navn.
To kameraer har derfor separate sæt, og at omdøbe et kamera i UI'et mister dem ikke. De
ligger i `settings.json` ved siden af de andre indstillinger.

| Tast | Virkning |
|---|---|
| `Ctrl+1` … `Ctrl+6` | kald preset 1–6 op (også numerisk tastatur) |
| `Ctrl+R` | start/stop optagelse |

Genvejene virker, så længe hovedvinduet har fokus — uanset hvilket felt der er valgt.

### Lokal styre-endpoint (Stream Deck, Companion)

En lille HTTP-tjeneste på **`127.0.0.1`**, **fra** som standard. Tænd for den i **Indstillinger**
("Lokal styre-endpoint", standardport **17823**). Den lytter kun på loopback, så den kan ikke
nås udefra; et program, der åbner en port, gør det kun på en udtrykkelig anmodning.

| Kald | Virkning |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | kald preset op |
| `POST /api/recording/start` | start optagelse |
| `POST /api/recording/stop` | stop optagelse |
| `POST /api/recording/toggle` | skift optagelse |
| `POST /api/tracking/toggle` | skift deep tracking |
| `POST /api/patrol/start` | start kørslen (endepunkter og hastighed fra indstillingerne) |
| `POST /api/patrol/stop` | afslut kørslen (ikke pause — en fjernbetjening har ingen genoptag-knap) |
| `POST /api/patrol/toggle` | skift kørslen |
| `POST /api/replay/save` | gem instant-replay-bufferen |
| `GET /api/status` | tilstand som JSON |

Svarene er JSON — det er fejl også, så `curl | jq` ikke kvæles over en HTML-side. En ukendt sti giver
`404`, et forkert verbum `405` (en `GET /api/recording/start` skifter intet), et preset uden for 1–6
`400`. Statussen kommer fra den samme poll, som vinduet viser; kommandoer opdaterer den straks, så en
forespørgsel lige efter en `POST` rapporterer ikke tilstanden fra før. Felter, som tjenesten ikke kender,
**udelades** af JSON'en i stedet for at rapportere `0` — "ukendt" og "0 %" er forskellige
udsagn.

```powershell
# look
curl.exe -s http://127.0.0.1:17823/api/status | jq

# recall preset 3, toggle recording
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrol on and off again
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

I **Bitfocus Companion** er en *Generic HTTP*-knap med `POST` til
`http://127.0.0.1:17823/api/preset/3` nok; et statusfelt læser `GET /api/status` og viser
f.eks. `Recording` eller `Tally`. **Bemærk:** `/api/replay/save` skriver de bufferlagrede sekunder til et klip på
disken — til det **skal** tjenesten køre med `--replay-seconds <seconds>`. Uden en buffer svarer kaldet
ærligt `409` med en begrundelse (`der Dienst läuft ohne Instant-Replay-Puffer`) i stedet for
at rapportere succes; den skrevne sti står i `Detail`. Se kapitel 24.

### Optagelse og tally-visning

På forhåndsvisningsbilledet viser appen, hvad kameraet og NDI-modtageren melder:

| Visning | Betydning |
|---|---|
| rød ramme + `REC` | kameraet optager |
| grøn ramme + `PROGRAM` | en NDI-modtager har billedet i luften (OBS DistroAV, vMix, TriCaster) |
| orange ramme + `FORHÅNDSVISNING` | en NDI-modtager viser det i forhåndsvisning |

Tallyen kommer fra `NDIlib_send_get_tally` i tjenestens NDI-afsender og vises også i
`GET /api/status` (feltet `Tally`). Hvis NDI-runtime mangler, eller tjenesten ikke melder noget om
tallyen, viser appen **ingen** ramme: en grøn ramme ville være en påstand her, og »ingen optager«
og »det ved jeg ikke« er ikke det samme.

---

## 20. Kamerahardware-telemetri (batteri, SD-kort, temperatur)

Linjen **Hardware:** i statuslinjen viser, hvad kameraet melder om sig selv — ikke hvad
LunaBridge antager:

| Aflæsning | Kilde inde i kameraet |
|---|---|
| `batteri 99 %` | meddelelse 8195/8196 (`BatteryInfo.level`); uden et skala-felt er værdien allerede en procentdel |
| `på netstrøm` | `power_type = ADAPTER_` i samme meddelelse — det er netdrift |
| `batteri 31 °C` | `BatteryInfo.temperature`, hvis kameraet sender den |
| `SD fri 100 GB af 128 GB` | svar på `cmd 166` (`GetStorageResp`) eller meddelelse 8198 |
| `intet SD-kort`, `SD-kort fuldt`, `SD-kort uformateret`, … | `card_state` fra samme svar |
| `kan optage 1:30` | meddelelse 8225 (`StorageEncRemainInfo.record_time`, felt 1) |
| `kamera 38 °C` | meddelelse 8214 (`TempState.value`), med `varmt!` ved `HIGH`/`HIGH_SHUTDOWN` |

**Hvad der bevidst ikke vises.** Hvis kameraet endnu ikke har meldt noget, står der
`endnu ingen melding fra kameraet` i linjen — ikke 0. Forskellen er vigtig: et rapporteret 0 % batteri betyder »ved at
dø«, en manglende melding betyder »det ved jeg ikke«. En visning, der slår de to sammen, ville afbryde en
optagelse, der stadig kører. Af samme grund **udelader** `GET /api/status` ukendte felter
helt i stedet for at sende dem som 0 eller en null-erstatning.

**Farve.** Linjen bliver **orange**, når batteriet falder under 15 %, mindre end 5 % af kortet er
frit, kortets tilstand ikke tillader optagelse, eller temperaturen melder `HIGH`. Orange er en
advarsel; selve optagelsen er **rød** (se §19). Et styrescript kan læse de samme værdier fra
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Hvorfor kortniveauet polles.** Batteriet kommer af sig selv (8195); kortniveauet gør ikke —
meddelelse 8198 udløses kun ved en ændring (kort ind/ud, formatering), mens filen bliver ved med at vokse
under en optagelse. Tjenesten spørger derfor `cmd 166` hvert 30. sekund, så længe forbindelsen er oppe, så
værdien højst er et halvt minut gammel.

**Verifikationsstatus.** Feltnumrene og enum-værdierne kommer fra APK-dumpet; dekoderen er
fastlåst til en byte-præcis optagelse af en rigtig batterimelding og dækket af enhedstests
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). En sammenligning af de **viste** værdier mod et
kørende kamera (batteri, kort, temperatur) mangler stadig — indtil da gælder: linjen viser kun
det, der blev meldt, men om kameraet faktisk sender hver værdi, er ikke målt.

## 21. Binding af kameraets Wi-Fi til præcis én adapter

Under **Wi-Fi-adapter** i indstillingerne findes knappen **Bind profilen til kun denne adapter**. Den
skriver kameraets Windows-Wi-Fi-profil over på den valgte adapter og **fjerner den fra alle andre
trådløse adaptere** — det trin, du ellers ville taste i hånden i Windows' Wi-Fi-liste: led efter
SSID'et, indtast adgangskoden, og håb, at det indbyggede kort ikke finder kameraet først.

**Hvorfor oprydningen er selve pointen.** En profil, der er gemt uden `interface=`, tilbydes på
**enhver** trådløs adapter. Windows foretrækker derefter kameraets AP (192.168.42.x) frem for hjemmenetværket, så
snart det er inden for rækkevidde — internetforbindelsen falder midt i en optagelse uden synlig
årsag. På en maskine med tre trådløse adaptere (indbygget, to USB) ender kameraets profil derfor
på alle tre, selv om den hører til på én. Det er det normale tilfælde efter et bytte.

**Hvor SSID og adgangskode kommer fra.** Fra **parringen** (§4). Uden den skriver knappen ingen
profil og siger det. En LAN-adapter kan ikke bære en Wi-Fi-profil; står en sådan på listen, nægter
knappen i stedet for at frembringe en netsh-fejl, der ser ud som et rigtigt problem.

**Læsning af loggen.** Hver linje bærer en type og et udfald:

| Type | betyder |
|---|---|
| `Preflight` | kontrolleret eller ryddet op **før** skrivning (inkluderer erstatning af en gammel profil) |
| `OtherAdapter` | profilen fjernet fra en anden adapter (eller: var ikke til stede der) |
| `Import` | profilen skrevet til den valgte adapter — for alle brugere, så tjenesten kan tilslutte sig |
| `Verify` | profillister **læst tilbage** — kun denne linje afgør |

Årsagen til den sidste linje: `netsh wlan add profile` melder »successful«, selv når der intet brugbart
kom ud af det, og dens exit-kode er upålidelig. Et `Import/Ok` er derfor ikke bevis. Færdig betyder
`Verify/Ok` på mål-adapteren **og** `Verify/Ok` på enhver anden.

**Erstatning af en profil — og hvad knappen i hovedvinduet gør anderledes.** Indstillingsknappen
erstatter en eksisterende profil; kameraets kørende Wi-Fi falder kortvarigt ud. Ræsonnementet: adgangskoden
fra kameraet er autoritativ, en profil fra en tidligere parring bærer den gamle nøgle og fejler
med »kan ikke forbinde«, mens alt ser opsat ud. Knappen **Forbind Wi-Fi** i hovedvinduet
virker anderledes: den opretter en **manglende** profil (samme sekvens, tilslutter derefter igen), men lader en
**eksisterende** være i fred — så en kørende forbindelse ikke rives ned af et klik. Den sætter kun noget op, når
adapteren er den, der er **bundet i indstillingerne**: kun da hører SSID, adapter og adapter-GUID
beviseligt sammen. For et andet kamera er det kun tjenesten, der kender dets adapter — der skrives intet,
i stedet for at lægge det første kameras profil på den forkerte adapter.

**Valglisten viser kun kort, der kan bære en profil.** De virtuelle `LAN-Verbindung*`-adaptere, som
Windows stiller ved siden af hvert Wi-Fi-kort (Wi-Fi Direct), melder sig som trådløse, men står ikke på
listen: en profil på en sådan adapter bruges aldrig. Det, der bliver tilbage på listen, er det, der betyder noget — det
indbyggede kort og USB-donglerne.

**Hvad knappen ikke gør.** Den installerer ingen driver, omdøber ingen adapter og rører ikke
BLE-parringen. **Tjenesten** overtager først den valgte adapter, når du **gemmer** indstillingerne (den binder via
`--if-guid`, se §8).

**Verifikationsstatus.** Sekvensen er testet mod en simuleret `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): rækkefølgen, oprydningen af de andre adaptere,
erstatningen og verifikationstrinnene. Målt på et rigtigt setup (2026-12-05, tre trådløse
adaptere): efter binding bærer kamera 1 (`WLAN 3`) præcis `Luna Ultra XXXXXX.OSC`, kamera 2
(`WLAN 4`) præcis `Luna Ultra 9SVKRS.OSC`, og internetkortet (`WLAN 2`) bærer **ingen** Luna-
profil; begge tjenester melder `connected=True` ved 30 fps bagefter. Det, der forbliver umålt, er
tilfældet »byt kortet og bind med det samme« — der er **rækkefølgen** bevist, men Windows' opførsel ved
import til en **nyindstukket** USB-adapter er ikke.

## 22. Hentning af optagelser fra kameraets hukommelseskort

Knappen **Optagelser…** i hovedvinduets overskrift (ved siden af **Indstillinger**) åbner
klipbrowseren: de videoer, der ligger på kortet **inde i kameraet** — se dem og træk dem over på
pc'en uden at fjerne kortet.

| Kolonne | Kilde |
|---|---|
| `Fil` | `GET_FILE_LIST` (cmd 13) — **én** række pr. optagelse, selv om der ligger to filer på kortet (se nedenfor) |
| `Optaget` | `GET_FILEINFO_LIST` (cmd 38); hvis kameraet forholder sig tavst, taget fra kameraets **filnavn** — markeret `(from the file name)` |
| `Længde` | kun cmd 38 — ellers `–`, aldrig gættet |
| `Størrelse` | headersvar fra kameraets filtjeneste, udfyldt efter listen er vist |

**Listen kommer gennem tjenesten; downloadet går direkte til kameraet.** Kameraet tillader
præcis **én** styreklient: hvis browseren forbandt en anden gang, ville kameraet droppe
den kørende live-session (målt 2026-12-06 — billedet døde). Listen hentes derfor af
**tjenesten** i dens egen session (cmd 13/38 over styrekanalen); kun filerne selv går
direkte til kameraet, over dets HTTP-filtjeneste (`192.168.42.1`). Den tjeneste understøtter også byte-
områder (Range).

**To filer, én optagelse.** Ved siden af hver optagelse gemmer kameraet `VID_*.mp4` og dens
lavopløsningskopi `LRV_*.lrv` (forhåndsvisningsmaterialet fra telefonappen) — samme tidsstempel på begge. Browseren
slår dem sammen til **én** række; den rigtige fil `VID_*.mp4` er den, der vises og downloades.

**Hvorfor størrelsen kræver en omvej.** `HEAD` besvares med `405 Not Allowed` (nginx 1.24.0) —
en størrelsesforespørgsel kun på headers findes ikke der. Der sendes derfor en forespørgsel efter **én** byte
(`Range: bytes=0-0`); kameraet svarer `206 Partial Content` med
`Content-Range: bytes 0-0/<total size>`. Kroppen læses aldrig — kun headers krydser nettet. Størrelser
hentes **efter** listen er oppe (seks ad gangen), så et kamera, der ikke melder en længde, ikke holder
listen; uden et svar forbliver størrelsen `ukendt`.

**Download.** Vælg en destinationsmappe (standard: brugerens Videomappe), derefter **Download alle…** eller
**Download markering…**. Med intet valgt downloader **Download markering…** alt. Filer gemmes
**efter hinanden** — kameraet bør fortsætte med at streame, mens der skrives:

- Filen skrives først til `<target>.part` og omdøbes først efter den sidste byte. En afbrydelse (kamera
  væk) efterlader derfor en tydeligt **uafsluttet** `.part` og aldrig en halv MP4, der ser komplet ud.
  **Annuller** gør præcis det — `.part` bliver liggende som bevis.
- Et navn, der allerede er taget, får ` (1)` tilføjet: et download overskriver aldrig en eksisterende
  optagelse.
- Hver fil rapporteres for sig, aldrig som en batch: en fil, der fejler midt på listen, går ikke igennem som
  succes. Til sidst står der `x of y saved to <folder>` plus antallet af fejl.

**Intet på kortet ændres.** Der er ingen sletning, ingen omdøbning og ingen overskrivning her — kun
læsning og download.

**Verifikationsstatus.** Målt mod det rigtige kamera (2026-12-06, kamera 1, rigtigt kort med
39 optagelser): `cmd 13` returnerer 78 poster (`VID_*.mp4` + `LRV_*.lrv` pr. optagelse), `cmd 38` forholder sig
tavst — derfor kommer datoen fra filnavnene, og **længden** forbliver åben. Et download ad samme
vej blev gennemført live: **53.4 MB**, byte-præcis den størrelse, kameraet annoncerede i `Content-Range`.
Dækket af enhedstests (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: gruppering, navneopbygning, navnekollision, `.part`-forløb) og
`LunaBridge.Probe`-kontakterne `--filelist`, `--filesize`, `--download`.

**Hvad der bevidst stadig mangler.** **Miniaturebillederne** fra forlængelses-pipelinen er **ikke**
implementeret — listen viser navn, dato, længde og størrelse, intet stillbillede. Og så længe kameraet
ikke svarer på cmd 38, forbliver kolonnen `Længde` tom; det er en egenskab ved kameraet, ikke en
udeladelse.

---

## 23. Pendulkørsel og tracking-forskydning

To ting for billedet, der hører sammen: kameraet skal **bevæge sig af sig selv** (panorere frem og
tilbage mellem to positioner) — og mens det følger en person, skal den person sidde **ikke helt
i midten**, men komponeret ordentligt i billedet. Begge findes i fanen **Kamera** i hovedvinduet (under
*Mere* i Assistent-opbygningen).

### Pendulkørsel (»blød pendulkørsel«)

To gemte positioner, frem og tilbage mellem dem — langsomt og jævnt, ikke i spring. Endepunkterne er
**preset-slots**: vælg *fra* og *til* (1–6), plus `speed` i grader pr. sekund og `dwell per end`
i sekunder. **Start kørsel** begynder, **Stop kørsel** afslutter den.

| Felt | Interval | Standard |
|---|---|---|
| Hastighed | 0.5 … 60 °/s (under det står den stille, over det er et spring) | 6 |
| Stop ved enderne | 0 … 3600 s | 3 |

**Hvorfor den ikke hakker.** Kørslen driver kameraets **virtuelle stick** (`cmd 226 MOVE` med en
`VirtualRC`-payload, frigivet med en tom `VirtualRC`) i stedet for at kæde målvinkler sammen. En kæde af
mål starter en ny ramp-in/ramp-out for hvert eneste trin og ser ud som en stepmotor; et stick-tryk er en
**hastigheds**kommando, og hovedet kører jævnt, indtil det frigives. Omsætningsforholdet blev
målt på enheden (2026-12-07): stick 10 → **0.68 °/s**, stick 30 → **2.05 °/s**, stick 60 →
**4.13 °/s**, dvs. lineært ved **0.0688 °/s pr. stick-enhed**. Hvis kameraet afviser kørekommandoen,
står det i loggen (`Kørsel: kameraet afviste kørekommandoen (<reason>) — kørslen kører, men ikke blødt.`) i stedet for at foregive, at kørslen er blød.

**Hold i stedet for at slås.** Enhver manuel bevægelse af hovedet — **midte**, kørsel til et
preset, et træk i en akseskyder — **sætter kørslen på hold** i stedet for at to steder regulerer mod
hinanden. Det samme sker, så snart **deep tracking** slås til: hovedet er nødvendigt der.
I begge tilfælde angiver tilstandslinjen, *hvorfor* den blev sat på hold (»manuel bevægelse«, »tracking kører«). Et
klik på **Stop kørsel** genoptager samme sted, et andet afslutter den for godt.

**Hvad der ikke virker.** Mens kørslen kører, er endepunkter, hastighed og stop **låst** (at
ændre dem midt i en kørsel ville bøje den kørende reguleringssløjfe halvvejs). *Fra* og *til* må ikke
være samme sted, og et tomt slot rapporteres i stedet for at der stille køres til det. Kørslen hører til
**kameraet** — dens indstilling ligger i `settings.json` under tjenestens kanalnavn, og et
kanalskift overtager den (og sætter en kørende kørsel på hold).

### Tracking-forskydning (billedkomposition under deep tracking)

Deep tracking centrerer selv den sporede person. For tredjedelsreglen bør personen dog stå **ved siden af**
midten. Afkrydsningsfeltet **Hold personen på dette sted** slår dette til,
skyderne `X` (højre/venstre) og `Y` (op/ned) sætter stedet, og **Faste positioner** tilbyder de samme ni
steder som Insta360-appen.

**Stedet sættes én gang; kameraet holder det selv.** En ændring sender `cmd 244 SET_PRESET_COMPOSITION`
**én gang** — kommandoen bærer det **punkt**, personens midte skal sidde på (en billedandel, se
nedenfor) sammen med appens **markør**-geometri (`0.0591 × 0.1051`); derefter udfører kameraets egen
reguleringssløjfe følgearbejdet. Der er ikke længere nogen lukket sløjfe i pc'en: et tidligere build sendte
små vinkelskridt på et 250 ms-takt, og de takter opfattede kameraet som en ny start på dets eget
controller og fik billedet til at ryste. Kameraet melder aldrig kompositionen tilbage (der findes ingen
`8318`-meddelelse), så brugerfladen holder selv øje med `0x85`-trackingrektanglet for at se, om stedet faktisk
landede.

**Forskydningen er i billedandele, ikke i grader.** `X = 0.15` betyder »til højre med 0.15 af
billedbredden« — og den komposition forbliver den samme, uanset om du er på vidvinklen eller på 22×
tele; i grader ville den samme værdi være et helt anderledes billede, når der zoomes ind. Skyderne
går ±0.45 (ved 0.45 sidder personen næsten ude ved kanten) og har 0 som standard. **Faste positioner** sætter
skyderne til et af ni steder; det sendes derefter gennem præcis den samme beregning som fri
finjustering.

| Fast position | x | y |
|---|---|---|
| Venstre | 0.267 | 0.447 |
| Midte | 0.470 | 0.447 |
| Højre | 0.674 | 0.447 |
| Øverst til venstre | 0.267 | 0.224 |
| Øverst | 0.470 | 0.224 |
| Øverst til højre | 0.674 | 0.224 |
| Nederst til venstre | 0.267 | 0.671 |
| Nederst | 0.470 | 0.671 |
| Nederst til højre | 0.674 | 0.671 |

(x til højre, y nedad; disse er appens ni gitterpunkter som billedandele.)

**Tilstandslinjen** under blokken siger, hvor stedet står:

| Linje | Betydning |
|---|---|
| `Forskydning fra.` | afkrydsningsfeltet er ryddet. |
| `Ingen forskydning — kameraet centrerer selv.` | til, men X og Y er 0. |
| `Venter på deep tracking (rektanglet skal stå).` | til, men endnu intet tracking-rektangel. |
| `Stedet sættes …` | kommandoen er på vej. |
| `Holder <spot> — kameraet har indrammet igen (<n>× sat).` | tracking-rektanglet flyttede hen på stedet. |
| `Sat: <spot> (<n>×) — kameraet har endnu ikke synligt indrammet igen.` | sendt, men rektanglet har (endnu) ikke flyttet sig. |
| `Kameraet bekræftede ikke stedet — forsøger igen snart (ikke i sløjfens takt, så billedet forbliver roligt).` | et mislykket forsøg gentages med voksende pauser (0.6 s, derefter op til 4 s), ikke på sløjfens takt. |

**Målt på enheden (2026-12-07).** Med målet på `x 0.267 / y 0.447` flyttede motivrektanglet
fra `0.400 / 0.191` til `0.149 / 0.111` og faldt til ro med sin midte på `0.295 / 0.454` — det ønskede
sted, inden for en hundrededel af billedet. Den øverste række (`y 0.223`) klemmes mod billedkanten, når
personrektanglet er højt: markøren kan ikke nå den, og kameraet fæstner den i toppen — det er
kameraets egen opførsel, ikke en fejl i klienten, og det er, hvad appen også viser. Fordi
kameraet aldrig melder kompositionen tilbage (ingen `8318`), er »accepteret« ikke »holdt«, og derfor
holder brugerfladen selv øje med tracking-rektanglet og skriver »har indrammet igen« eller »ikke synligt
indrammet igen endnu«. Og den venstre kant er ikke stedet: kommandoen vil have **midte**punktet —
at sende personens størrelse i stedet for markøren får kommandoen til at se ud, som om den intet gør.

### Via den lokale styre-endpoint

`POST /api/patrol/start`, `/api/patrol/stop` og `/api/patrol/toggle` skifter kørslen (§19). I
`GET /api/status` vises deres tilstand som felterne **`Patrol`** (»Pendulerer slot 1 ↔ slot 3 …«, fraværende
når kørslen er slået fra) og **`TrackingOffset`** (»X +0.15 / Y 0«, fraværende uden en kørende forskydning) —
så et kontrolrum kan skelne »fra« fra »tjenesten kender ikke det felt«.

### Verifikationsstatus

Begge dækkes af **enhedstests** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): kørselens retlinethed og timing, vending og ophold, den påtvingede
pause samt forskydningens stedberegning og tilstandsovergange.

**Målt på enheden (2026-12-07).** Kørselens stick-omsætning er lineær ved **0.0688 °/s pr.
stick-enhed** (stick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), og forskydningen blev målt mod en rigtig
person: med målet på `x 0.267 / y 0.447` faldt rektanglet til ro med sin midte på `0.295 / 0.454`.
Det, der forbliver åbent, er, at disse er enkeltmålinger — om det samme gælder for hver billedudsnit og
hver person, er det næste måletrin, ikke et færdigt resultat.

---

## 24. Instant replay på pc'en

Kameraets sidste sekunder ligger i tjenestens hukommelse og kan skrives til disken som et klip med
et tryk på en knap — uden at røre kameraet og uden at afbryde optagelsen.

### Slå det til

Bufferen er **slået fra som standard** (den koster hukommelse; den, der ikke har brug for den, skal ikke betale for den).
Tjenesten slår den til med to kontakter:

| Kontakt | Betydning |
|---|---|
| `--replay-seconds <n>` | vindueslængde i sekunder; `0` (standard) betyder **fra** |
| `--replay-dir <folder>` | destinationsmappe; standard er `Clips` ved siden af tjenestens exe |

Det, der bufferes, er de **kodede** billeddata (HEVC), ikke de afkodede billeder: 30 sekunder er nogle
megabyte i stedet for flere gigabyte. Lagring pakker kun om, den **koder ikke om** — klippet
er bit for bit det, kameraet leverede.

### Lagring

Tre måder at gøre det samme på:

* Knappen **Gem replay** i *Optagelse*-blokken i appen (synlig, så snart tjenesten kører
  med en buffer; uden en buffer vises blokken slet ikke).
* Genvejen **`Ctrl+Skift+R`** (`Ctrl+R` alene skifter stadig optagelse).
* `POST /api/replay/save` via den lokale styre-endpoint (§19) — f.eks. fra Stream Deck eller Companion.

Klippet begynder altid ved et **keyframe**, så det kan afkodes fra sin første billede. Filnavnet
bærer lagringstidspunktet (`Replay_2026-12-06_11-04-33.mp4`) — hvilket er, hvad man mener med »lige nu«.
Bufferen **ryddes ikke** ved lagring: to replays lige efter hinanden er et normalt træk, den anden
må ikke komme tom op.

Under knappen viser appen, hvor meget der aktuelt er bufferlagret (`28,4 s / 41,2 MB bufferlagret
(vindue 30 s)`), stien til det senest skrevne klip — eller årsagen til, at det sidste
forsøg mislykkedes (f.eks. »bufferen er tom«, lige efter en start).

### Verifikationsstatus

Bufferen og remuxen dækkes af **enhedstests** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
vindue og byte-loft, snittet ved keyframet, en kortere anmodning og et klip uden keyframe (det
markeres da som sådant). En test kører remuxen **med rigtig ffmpeg** over testfilen og undersøger
filen tilbage (ffprobe melder HEVC 1280×720, en fuld afkodningskørsel gennemføres).

**Ingen replay er endnu blevet udløst mod et rigtigt kamera** — det er det næste måletrin.

---

## 25. Brugerflade, farvetema og nulstilling

### De tre opbygninger

Klienten kan omarrangeres under **Overflade** i overskriften — **Assistent**, **Cockpit** og
**Studio**. Alle tre kalder de **samme funktioner**; kun opbygningen er forskellig, og valget
huskes.

| Opbygning | Hvad den viser |
|---|---|
| **Assistent** | de tre mest almindelige handlinger forrest — **Start optagelse** (undertitel *til kameraets kort*, eller **Stop optagelse**, *kører — stop her*), **Gem de sidste sekunder** (*instant replay fra det kørende billede*) og **Justér hovedet** (*centrér, væk, eller kør til et preset*). En statuslinje følger kameraet (`Kameraet tjekkes …`, `Kamera <name> er klar — billedet kører med <n> fps.`, `Kamera <name> er forbundet — billedet mangler endnu.`, `Kamera <name> er ikke forbundet — »Forbind Wi-Fi« findes under »Mere«.`). Alt andet ligger under udfolder **Mere — hoved, presets, billedvej, forbindelse, diagnostik**. |
| **Cockpit** | hele tavlen — indholdet bag fanerne **Kamera**, **Billede**, **Diagnose** og **Log**. Det er den opbygning, §5 beskriver. |
| **Studio** | styring til venstre, en stor live-forhåndsvisning til højre. |

### Farvetemaet

Kontakten **farvetema** sidder i overskriften (værktøjstip `Skift farvetema (aktuelt: …)`) og
skifter mellem **Følg Windows**, **Lys** og **Mørk**. I det mørke tema males Windows' **titelbjælker**
med sammen med vinduet — ellers ville en lys stribe sidde over et mørkt vindue. Temaet
anvendes, før det første vindue tegnes, så intet blinker hvidt ved start.

### Nulstilling pr. vindue

Hvert indstillingsvindue har en **Nulstil**-knap. Den sætter **felterne i det pågældende vindue** tilbage til deres
standardværdier — intet andet. Den spørger først: *»Gendan alle felter i dette vindue til standardværdien? Parringen
med kameraet bevares.«* Kamerakoblingen **bevares** (Wi-Fi-nøglen, det parrede kamera, den
valgte adapter), og **der skrives intet, før du trykker på Gem** — i loggen står der da *»Felterne er sat tilbage
til standardværdierne — endnu ikke gemt.«* En nulstilling, du ikke mente, kan stadig kastes ved at
lukke vinduet uden at gemme.

For hovedvinduet se §5; for kørslen og tracking-kompositionen se §23.

---

LunaBridge er et uafhængigt projekt, ikke tilknyttet Insta360 (Arashi Vision Inc.).
»Insta360« og »Luna« er varemærker tilhørende Arashi Vision Inc. og bruges her kun til identifikation.
Licens: Apache-2.0.
