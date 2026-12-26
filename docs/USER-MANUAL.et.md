# LunaBridge — Kasutusjuhend

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [**Eesti**](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Vali üks kuuest sisseehitatud pildistiilist või impordi .cube-fail. Reguleeri virtuaalkaamera ja NDI väljundi efekti tugevust vahemikus 0–100 %.

Vali pildistiil, lülita võrdlus välja ja klõpsa nupul „Apply to virtual camera and NDI“. Muutmiseks klõpsa nupul „Disable output and edit“. Pildistiil jääb väljundis aktiivseks kuni teenuse taaskäivitamiseni. Pildi jälgimise abivahendid on nähtavad ainult eelvaates.

See juhend katab **kogu tee paigaldusest töötava pildini**: kaamera sidumine, selle Wi-Fi-ga liitumine,
pildi suunamine OBS-i/Teamsi, pea liigutamine, teine kaamera, automaatne värskendus,
tõrkeotsing ja desinstallimine. See kehtib LunaBridge **1.1.5** ja uuemate versioonide kohta.

* Prinditav versioon: `User-Manual.pdf` (tuleb ZIP-iga selle faili kõrval)
* Lühike paigaldusjuhend: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arhitektuur ja faasi olek: [`README.md`](../README.md)

---

## 1. Mis on LunaBridge

**Insta360 Luna Ultra** saadab oma otsepildi HEVC-voona üle **oma Wi-Fi** (`192.168.42.1`,
TCP `6666`). LunaBridge võtab selle voo vastu **teisel Wi-Fi-adapteril**,
dekodeerib selle graafikaprotsessoril ja avaldab selle **virtuaalkaamerana**.

| Kaamera tee | Rakendustele näidatav nimi | mõeldud |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, vanemad Win32-rakendused |

Mõlemad teed näitavad sama pilti. Vali seade, mida rakendus pakub.

Kaasatud on kaks programmi:

* **Windowsi teenus** (`lunabridge-service.exe`) — haldab kaameraühendust püsivalt.
  Töötab ilma sisselogitud kasutajata ja käivitub alglaadimisel automaatselt.
* **Juhtimisliides** (`LunaBridge.Client`) — olek, sidumine, pea liugurid, logid, värskendused.
  Akna võid igal ajal sulgeda — **pilt jääb alles**, sest teenus jätkab töötamist.

---

## 2. Nõuded

| | |
|---|---|
| OS | Windows 10 **2004 või uuem** (build 19041) või Windows 11, 64-bitine |
| Ketas | ~1 GB vaba `C:`-l (programm, ffmpeg, runtime) |
| Õigused | **Administraatoriõigused ainult paigaldamiseks** (teenus + virtuaalkaamera) |
| Wi-Fi | **kaks** Wi-Fi-adapterit — vt märkust allpool |
| .NET | **pole vajalik** — rakendused tulevad koos oma runtime'iga |

> **Tähtis: üks Wi-Fi-adapter iga kaamera kohta.** LunaBridge seotakse **ühe** adapteriga
> (`--if-guid`, varulahendusena `--if-index`) ja hoiab oma ühendust kaamera pääsupunktiga
> püsivalt. Kasuta **teist** adapterit (USB Wi-Fi-pulk) ja jäta see ainult kaamerale.
> Kui seod kaamera arvuti ainsa Wi-Fi-adapteri kaudu, kaotab see adapter oma internetiühenduse
> — Windows ei saa olla korraga nii kodu-/kontorivõrgus kui ka kaamera võrgus.
>
> **Sidumine järgib adapteri liidese GUID-i, mitte selle numbrit.** Windows määrab numbri
> (`--if-index`) iga käivitamise juures uuesti — pärast taaskäivitust, draiveri uuesti
> paigaldamist või USB-pulga uuesti ühendamist võib samal adapteril ootamatult
> olla teine number ja teenus ei leia seda enam ("kein Adapter mit ifIndex …", pilt jääb
> mustaks). GUID ei muutu. Seetõttu kirjutab paigaldaja teenusesse mõlemad; vanem
> paigaldus, mis teab ainult `--if-index`-it, uuendatakse järgmisel käivitamisel ise.

---

## 3. Paigaldamine

1. Laadi alla `LunaBridge-<version>-win-x64.zip` [väljaande lehelt](https://github.com/CaptRauti/LunaBridge/releases/latest).
   
2. Pakenda lahti **püsivasse** kausta, nt `C:\Tools\LunaBridge-1.1.5`
   (mitte `Temp`-i — desinstallimisteave osutab sinna).
3. Topeltklõpsa **`Install.cmd`**-l ja kinnita **UAC** küsimus.

Paigaldaja kontrollib paketti (SHA256), kopeerib failid asukohta `C:\ProgramData\LunaBridge`
(alamkaustad `app`, `client`, `bin`; seaded ja logid asuvad samuti seal),
registreerib Windowsi teenuse ja virtuaalkaamera ning loob Start-menüü ja töölaua
otseteed. Ilmub ka kirje **Rakendused ja funktsioonid**. Teist asukohta pole: programm
töötab täielikult `C:\ProgramData\LunaBridge`-st ja otseteed osutavad sinna.

> **SmartScreen.** Binaarfailid on allkirjastamata (koodiallkirjastamise sertifikaat puudub). Windows teatab
> esmakordsel käivitamisel "tundmatu avaldaja" → **Rohkem teavet → Käivita ikkagi**. See on ootuspärane.

Paigaldaja on kakskeelne (saksa/inglise, lähtudes Windowsi kuvakeelest)
ja korratav: **ZIP-ist uuesti paigaldamine on värskendustee** (vt §12).

---

## 4. Esimene käivitamine

Järjekord: **adapter → sidumine → ühendamine → pilt**. Pilt ilmub kohe, kui ühendus on loodud.

### 4.1 Vali kaamerale Wi-Fi-kaart

1. Lülita kaamera sisse (akutoitel, mitte ainult laadimisrežiimis).
2. Käivita **LunaBridge Client** (Start-menüüst) → **Seaded…**
3. Vali plokis **„Wi-Fi-adapter kaamera ühenduse jaoks“** **teine** adapter. „Näita ainult
   traadita adaptereid“ peidab LAN-i/Bluetoothi, „Laadi uuesti“ loeb nimekirja uuesti.
4. **Salvesta**. Põhiakna rida **Wi-Fi adapter** näitab nüüd valitud adapterit koos
   `ifIndex`-iga — see on vastendus „see kaamera on selle adapteri küljes“.

Sama akna allosas vahetab **Keel** liidest (saksa/inglise);
muudatus jõustub pärast akna uuesti avamist.

Ilma valitud Wi-Fi-kaardita pole midagi ühendatud: olekurida
jääb „(ühtegi Wi-Fi-adapterit pole valitud — ava seaded)“.

### 4.2 Kaamera sidumine (Bluetooth LE)

Menüüs **Seaded**, plokk **„Kaamera ja sidumine (Bluetooth LE)“**:

| Väli/nupp | Tähendus |
|---|---|
| **BLE-nimi** | valikuline. Kaamera edastab ainult oma seerianumbri lõpu, nt `9SVKRS`. Tühjaks jätmine = võetakse tugevaim seade, mis pakub teenust `BE80`, ja seda kontrollitakse selle seadmeinfo järgi. |
| **Kaamera SSID** | kaamera Wi-Fi nimi, nt `Luna Ultra 9SVKRS.OSC`. Määratakse sidumise ajal. |
| **Alusta sidumist** | leiab kaamera BLE kaudu ja loeb sealt välja **SSID ja Wi-Fi parooli**, salvestades mõlemad. |
| **Loobu** | katkestab käimasoleva sidumiskatse. |
| **Simulatsioon (ilma kaamerata)** | proovikäivitus ilma raadiomoodulita — ainult tõrkeotsinguks. |

**Kaamera küsib kinnitust oma ekraanil — kinnita seal.** Seejärel näitab sidumise
logi nt `Seotud: … · S/N … · Wi-Fi „Luna Ultra …OSC“ (parool loetud, 12 tähemärki)`.
Parool salvestatakse seadetesse ja seda **ei** kirjutata logisse.

### 4.3 Ühendamine

1. Vajuta põhiaknas **Ühenda** (toimub käivitamisel automaatselt).
2. Kui kaamera Wi-Fi pole veel ühendatud, **ühendab teenus selle
   käivitamisel ise** (vt §7) — või vajutad **Ühenda Wi-Fi**.
3. **Juhtkanal: ühendatud (pipe '…')** ja **Pilt: töötab … fps** kinnitavad töötamist.
4. Vali virtuaalkaamera OBS-is/Teamsis/Chromes (§1) — pilt on olemas.

---

## 5. Põhiaken

Akent saab päises jaotises **Pind** paigutada kolmel viisil — **Assistent**,
**Cockpit** ja **Stuudio** (kõik kolm pakuvad samu funktsioone; §25 vaatab
need läbi). Selle kõrval vahetab **värviskeemi** lüliti **Nagu Windows**
/ **Hele** / **Tume** ja värvib ümber nii Windowsi tiitliribad kui ka akna.

Ülejäänud osa sellest peatükist kirjeldab **Cockpit**-paigutust. Selle sisu asub
nelja vahekaardi taga — vahekaart **Kaamera** sisaldab kaamera juhtelemente
(olek, pilt, salvestamine, jälgimine ja pea), vahekaart **Pilt** pildiseadeid (§18),
vahekaart **Diagnoos** pildi ja voo olekut ning vahekaart **Logi** logi.
Teenuse ja ühenduse väljad asuvad eraldi kokkuklapitavas rühmas **vahekaartide
all** (**Assistent**-paigutuses on kõik peale kolme suure nupu *Rohkem* all).

### Assistent-paigutus

**Assistent** toob esiplaanile kolm kõige tavalisemat toimingut:

| Nupp | Alapealkiri |
|---|---|
| **Alusta salvestamist** (või **Peata salvestamine**, kui see töötab) | *kaamera kaardile* / *töötab — lõpeta siin* |
| **Salvesta viimased sekundid** | *hetkeline kordus otsepildist* |
| **Joonda pea** | *tsentreeri, ärata või liigu eelseadmesse* |

Nende kohal jälgib olekurida kaamerat — `Kaamerat kontrollitakse …`, `Kaamera <name> on valmis
— pilt töötab <n> fps.`, `Kaamera <name> on ühendatud — pilt on veel ootel.` või `Kaamera
<name> pole ühendatud — „Ühenda Wi-Fi-ga“ on „Rohkem“ all.` Kõik muu — pea, eelseaded, pildirada,
ühendus, diagnoosimine ja logi — on kokku klapitud avaja **Rohkem — pea, eelseaded,
pildirada, ühendus, diagnoosimine** all. **Cockpit** on paigutus, mida ülejäänud osa sellest
peatükist kirjeldab; **Stuudio** asetab juhtimise vasakule ja suure eelvaate paremale.

### Olek

| Rida | Tähendus |
|---|---|
| **Teenus** | teenuse olek: `Windowsi teenus töötab` / `Windowsi teenus peatatud` / `Windowsi teenus käivitub …` / `Windowsi teenus peatub …` / `Windowsi teenust pole (arendusversioon)` |
| **Juhtkanal** | selle akna ühendus teenusega: `ühendatud (pipe '…')` või `pole ühendatud — käivita teenus, seejärel klõpsa „Ühenda“` |
| **Pilt** | aktiivse kaameratee ringi suurus, kaadrisagedus ja kirjutatud kaadrid (`Ring 3×720 · @ 30 fps · 1234 kaadrit kirjutatud`) |
| **Pea nurk** | viimati loetud pea asend (`roll 0,0° · pitch 0,0° · yaw 0,0°`); enne esimest „Loe nurgad“ on seal `(pole olekus — küsi „Loe nurgad“)` |
| **Wi-Fi adapter** | seotud adapter + `ifIndex` — just see eristab kahte kaamerat; valiku puudumisel `(ühtegi Wi-Fi-adapterit pole valitud — ava seaded)` |
| **Kaamera** | seotud kaamera (nimi/seerianumber) või `(pole seotud)` |
| **NDI** | NDI-väljundi olek: `aktiivne (1 receiver)` / `aktiivne (waiting for receivers)` / `off` / `runtime not found` / `teadmata`. Kui runtime puudub, avab rea kõrval olev nupp **Laadi alla NDI runtime** ametliku lehe (ndi.video). Üksikasjad: §17. |
| **Riistvara** | mida **kaamera ise** teatab: `aku 99 % · SD vaba 100 GB / 128 GB · salvestatav 1:30 · kaamera 38 °C`. Näidatakse ainult teatatud väärtusi — kui kaamera pole veel midagi saatnud, on seal `kaamerast pole veel teadet`, mitte 0. Rida muutub **oranžiks**, kui aku on alla 15 %, kaart on peaaegu täis või sensori temperatuur on kõrge (salvestamine on punane, hoiatus oranž — ära aja neid segi). Samad väärtused ilmuvad ka `GET /api/status` all, kui kohalik juhtimis-endpoint on sisse lülitatud. Üksikasjad: §20. |
| **Pildikvaliteet** | mida teenus **tegelikult** arvutab: `off` või nt `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Lipud asuvad teenuse registreeringus ja neid teab ainult teenus — rakendus ainult peegeldab neid siin. Liiga vana teenus, mis seda välja ei tunne, teatab `tundmatu (vanem teenus)`, mitte oletatud rea. Üksikasjad: §18. |

### Pilt

* **Anna kuvar tagasi** — annab kaamera kuvarile tagasi; otsepilt peatub.
* **Võta pilt tagasi** — toob otsepildi tagasi pärast seda, kui kuvar anti tagasi.
* Märkus aknas: kaamera kuvar ja otsepilt välistavad praeguses LunaBridge'i versioonis teineteist.
  Kas **mõlemad korraga** on võimalikud, on selle projektifaasi **lahtine kontrollpunkt** (kaamera
  Androidi rakendus suudab mõlemat; LunaBridge'i puhul pole seda veel mõõdetud). Üksikasjad: §9.

### Salvestamine ja jälgimine

| Element | Mõju |
|---|---|
| **Alusta salvestamist** / **Peata salvestamine** | salvestamine **kaameras** seal määratud seadetega — otsepilt jookseb edasi. Rida **Salvestamine:** näitab `valmis`, `salvestamine: <name>, <n> s` (lamp punane) ja pärast peatamist `Salvestis salvestatud: <path>` — see tee on **kaameras**, mitte arvutis. |
| **Alusta Deep Trackingut** / **Peata Deep Tracking** | nagu üks vajutus kaamera juhtkangile: kaamera otsib motiivi ise ja järgib seda. Rida **Deep Tracking:** näitab `off` või `aktiivne <values>`. |

### Otsevaade rakenduses

* **Näita eelvaadet** kuvab kaamera pildi **akna sees** (samad kaadrid nagu OBS-is, kuid
  midagi ei saadeta välja). Eelvaade loeb sama pildimälu, mida kasutab virtuaalkaamera,
  mistõttu voog, eelvaade ja salvestamine töötavad korraga; jälgitud kast joonistatakse
  peale punaselt. Pildi puudumisel on seal `teenusest pole veel pildimälu`.

Salvestamine, sügav jälgimine ja eelvaade üksikasjalikult: §10.

### Teenused & ühendus (teenus, ühendus, pildikvaliteet, geomeetria)

Need nupud ja väljad asuvad **Cockpit**- ja **Stuudio**-paigutuses kokkuklapitavas
rühmas **Teenused & ühendus — teenus, ühendus, pildikvaliteet,
geomeetria** vahekaartide all; **Assistent**-paigutuses on need *Rohkem*
all. Nende kõrval olev vahekaart **Diagnoos** näitab pildi ja voo olekut.

| Nupp/väli | Mõju |
|---|---|
| **Kaamera IP** | vaikeväärtus `192.168.42.1` — muuda ainult siis, kui kaamera vastab mõnel muul aadressil. |
| **Ühenda** | ühendab selle akna töötava teenusega (käivitamisel automaatselt). |
| **Ühenda Wi-Fi** | paneb selle kaamera adapteri tagasi kaamera Wi-Fi-võrku, avamata Windowsi Wi-Fi seadeid (kasutab salvestatud Windowsi profiili). Teenus proovib seda juba käivitamisel — nupp on hiljem katkenud ühenduse jaoks. |
| **Käivita teenus** / **Peata teenus** | käivitab/peatab Windowsi teenuse (käivitamine võib nõuda administraatori õigusi). Kui see juba töötab, ei juhtu midagi. |
| **Taaskäivita pilt** | esmaabi, kui pilt hangub. |
| **Peata pilt** | lõpetab otseülekande puhtalt — kaamera saab oma kuvarile tagasi. |
| **Teenuse pildikvaliteet** | valmistehtud profiilide rippmenüü (720p nagu varem, 1080p Lanczos, CAS-teravdusega/ilma, GPU-ga/ilma, 1440p) pluss nupp **Rakenda**. Nimekiri on seatud teenuse **tegelikule** olekule: valituks osutub see ainult siis, kui nii pipeline *kui ka* pildi suurus vastavad mõnele profiilile täpselt; vastasel juhul pole midagi valitud ja allolev rida ütleb, mida teenus teatab — valesti eelvalitud profiil oleks väide seade kohta, mis ei tööta. **Rakenda** küsib administraatori õigusi (UAC), taaskäivitab teenuse (pilt katkeb mõneks sekundiks) ja on saadaval ainult **paigaldatud** versioonile. Üksikasjad: §18. |

**Üks eksemplar iga kaamera kohta.** Teenus töötab tavaliselt automaatselt taustal.

### Kaamera pea

Lohista liugurit ja lase lahti — pea liigub sellesse asendisse. Liugurid hoiavad
**sihtväärtusi**, ülal olev nurkade rida näitab **tegelikku** asendit.

| Element | Tähendus |
|---|---|
| **Pööre** | −180° … +180°. 0° on ette, ±180° taha. Umbes −58° ja −120° vahel on **blokeeritud sektor** (lõpp-tõkis); sellest kaugemal olevad väärtused (kuni −180°, vasak tagakülg) on otse klõpsates kättesaadavad. |
| **Kalle** | −60° … +90°. Alla −60° jookseb pea vastu oma lõpp-tõkist, seetõttu lõpeb liugur seal. |
| **Objektiiv** | **Lainurk** või **Teleobjektiiv** — milline on peal. Teleobjektiiv nihutab **tervet** suumivahemikku: 4.5× … 22.5×, mitte 1× … 15×. Liuguri vahemik ja astmepunktid järgivad seda. Näit jääb objektiivi enda skaalasse; teenus teisendab selle kaamera jaoks (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), muidu ei võta kaamera väärtust vastu. |
| **Suum** | 1× … 15× lainurgas, teleobjektiiviga 4.5× … 22.5×. Kaameral on fikseeritud astmepunktid (lainurk 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); vahepeal on vahemik **sujuv**. Sama käsk nagu rakenduse suumiriba (cmd 9). Objektiiv liigub sujuvalt, mitte hüppega — allolev rida näitab väärtust, mis on **kaamerast tagasi loetud**, loetakse kuni see paika jääb. Väljaspool vahemikku olevaid väärtusi **ignoreerib** kaamera, ei piira — seetõttu lõpeb liugur seal. |
| **Suum 1×** (**Suum 4.5×** teleobjektiiviga) | tagasi suumivahemiku algusesse — väärtus, millele kaamera ise režiimi vahetusel langeb. |
| **Loe nurgad** | loeb praeguse asendi kaamerast tagasi. |
| **Keskasend (0°/0°/0°)** | viib keskasendisse. |
| **Ärata pea** | äratab magava pea. Magav pea **eirab asendikäske** ja teatab jama — kõigepealt äratada, seejärel lugeda. |
| **Liiguta pead reaalajas, kui liugurit hoitakse** | pea järgib, kuni lohistad (max ~20 käsku/s); ilma linnukeseta liigub alles siis, kui lahti lased. |

Pöörlemisel (rotatsioonil) **pole** sellel seadmel **funktsiooni**.

### Logi

Iga toiming ja iga teenuse vastus, sealhulgas Wi-Fi automatiseerimine. **Tühjenda**
tühjendab paani, **Automaatne kerimine** hoiab uusima rea nähtaval.

### Versioon, värskendus, logid, desinstallimine, abi

| Element | Mõju |
|---|---|
| **Versioon** | paigaldatud versioon (`VERSION` failist EXE kõrval). |
| **Otsi käivitamisel värskendusi** / **Kontrolli kohe** | otsib GitHubist uusima versiooni ja paigaldab selle soovi korral (§12). |
| **Abi** | avab rakendusesisese lühijuhendi: kuus sammu pildini, Wi-Fi abi, tõrkeotsing — pluss nupud selle juhendi PDF-ina ja kausta jaoks, kus see asub. Töötab ilma internetita, st ka kaamera WLAN-is. |
| **Ekspordi logid (ZIP)…** | kogub GUI logi, seaded, kaamera oleku, adapteri-/võrguandmed ja teenuse logid **ühte ZIP-faili** — see on manus tugiteenuse taotlusele. |
| **Desinstalli…** | eemaldab teenuse ja virtuaalkaamera; seaded asukohas `C:\ProgramData\LunaBridge` jäävad alles. |

---

## 6. Teine kaamera (oma adapter, oma teenus)

Iga Luna Ultra saab **oma Wi-Fi-adapteri** ja **oma teenuse**; mõlemad
kaamerad on `192.168.42.1`, neid eristab ainult adapter (`ifIndex`).

1. Seo teine kaamera **teise** adapteriga (seaded, §4.1/§4.2).
2. Käivita ZIP-ist **`Zweite-Kamera.cmd`** **administraatorina**. See küsib ainult
   **adapteri indeksit** (vaikeväärtus `46` = `WLAN 4`) ja **teise kaamera
   SSID-d** (Enter = tuleta salvestatud Windowsi profiilidest). See loob teenuse
   **`LunaBridge 2`** virtuaalkaameraga `LunaBridge 2 Virtual Camera`.
3. Klõpsa kliendis ülaosas kaamerate vahel (**Kaamera haldamine:**) — rida
   **Wi-Fi adapter** näitab, milline kaamera on millise adapteri küljes.

> Kaks kaamerat **ühe** adapteri küljes ei tööta: Windows saab olla ainult ühes
> võrgus adapteri kohta. Siis ühendus katkeb või sidumine ei vii kuhugi.

Hoidlast (arendus) on see [`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1)
koos `-IfIndex` ja `-WlanSsid`-iga.

---

## 7. Wi-Fi automatiseerimine ja katkenud ühendused

Teenus haldab kaameraühendust — ka üle arvuti taaskäivituste.

**Teenuse käivitamisel:**

1. Kaamera Wi-Fi on **juba ühendatud** → pole midagi teha, logi ütleb seda
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. See **pole ühendatud** ja SSID on teada (`--wlan-ssid`, paigaldaja määras
   selle sidumisest) → liitutakse **salvestatud Windowsi profiiliga**
   ja teenus ootab ühendust (vaikimisi kuni 20 s, `--wlan-timeout-ms`).
3. SSID-d **pole** määratud → teenus tuletab selle salvestatud Windowsi profiilidest. Kui on salvestatud
   **kaks** kaameravõrku, siis see **ei arva** — logi loetleb mõlemad ja nimetab lüliti:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Töötamise ajal — automatiseerimine kordub:**

Käivitamisel liitumine on ainult esimene katse. **Niikaua kui pilti ei saabu**,
proovib teenus uuesti **kord minutis** (`--wlan-retry-sec`, vaikeväärtus `60`; `--no-wlan-retry`
lülitab selle välja) — nii saad kaamera hiljem sisse lülitada,
ilma et midagi vajutaksid. Kui pilt jookseb, ei küsi ega kirjuta teenus midagi.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Ainult **esimene** tõrge ühe jooksu jooksul kannab täisvihjet; kordused
nimetavad ainult põhjuse (see juhend ei korda end iga minut). Kui
see töötab, ilmub logisse ühendatud rida — pilt võib nüüd tulla.

**Kui ühendus hiljem katkeb**, ühendab põhiaknas nupp **Ühenda Wi-Fi** selle uuesti — ilma
Windowsi Wi-Fi seadeteta. Võrguga peab olema **üks kord käsitsi liitutud**: Windows salvestab
profiili esmakordsel sidumisel ja ainult selliste profiilidega saab teenus liituda.

**Teated logis** (tähtsamad — täpselt nii, nagu aknas näidatakse):

| Teade | Tähendus / mida teha |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | liitumine käib. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | kõik korras, midagi pole vaja teha. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | liitumine õnnestus. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kaameraga pole sellel adapteril kunagi käsitsi liitutud (või on SSID valesti kirjutatud). Loetletud võrgud peavad kuuluma kaamerale — muidu on valitud vale Wi-Fi-kaart. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapter puudub/välja lülitatud või on ühendatud teise arvutisse. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kaamera väljas, levialast väljas või selle AP pole veel üleval. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | seo (§4.2) või sisesta SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows keeldus liitumisest (nt katkine profiil) — liitu võrguga üks kord käsitsi, seejärel proovi uuesti. |

**Teenus** teatab sama automatiseerimist oma logis (`C:\ProgramData\LunaBridge\logs`,
eesliitega `[wlan ]`). Kaks neist ridadest on seadistamise
jaoks olulised, sest need juhtuvad käivitamisel ega **ilmu** aknas:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Edasised teenuse read: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatiseerimine **ei asenda Windowsi seadeid**: see kasutab olemasolevaid
profiile, kuid ei loo ühtegi. Pärast esimest sidumist pole sul Windowsi
Wi-Fi nimekirja enam vaja. Lülita see välja valikuga `--no-wlan`.

---

## 8. Töötamine ilma GUI-ta (teenus käsitsi)

Teenus on tavaline Windowsi rakendus ja seda saab otse käivitada:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Peamised lülitid:

| Lüliti | Tähendus |
|---|---|
| `--ip` | kaamera aadress, vaikeväärtus `192.168.42.1` |
| `--if-index` | **selle kaamera Wi-Fi-adapter** — ilma selleta ei saa kahte kaamerat eristada. Ainult varulahendus: number võib pärast taaskäivitust muutuda |
| `--if-guid` | **püsiv adapterisidumine** — sama adapteri liidese GUID (`Get-NetAdapter \| fl InterfaceGuid`). Võidab `--if-index`-i; kui adapter puudub, kehtib indeks |
| `--wlan-ssid` / `--wlan-profile` | liitumine kaameravõrguga (profiil) käivitamisel |
| `--wlan-timeout-ms` (vaikeväärtus 20000) / `--no-wlan` | liitumise ooteaeg / lülita automatiseerimine välja |
| `--wlan-retry-sec` (vaikeväärtus 60) / `--no-wlan-retry` | korda liitumist töötamise ajal / kordust pole |
| `--ffmpeg` | tee `ffmpeg.exe`-ni (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuaalkaamera |
| `--no-vcam` | ainult voog/dekodeerimine, virtuaalkaamerat pole (diagnostika) |
| `--log <file>` | logifail |
| `--no-rewake` | lülita pea uuesti äratamise automatiseerimine välja (§11) |
| `--no-stall` / `--no-stall-wake` | hangumise valve väljas / ilma äratamise redelita (§9) |
| `--stall-rebuild <n>` | pärast n ebaõnnestunud katset ehita TCP-sessioon uuesti üles (vaikeväärtus 6 ≈ 30 s, `0` = off) |
| `--seconds <n>` | välju n sekundi pärast (0 = jätka töötamist) — testide jaoks |

Ilma `--service`-ita töötab sama EXE konsooliprotsessina ja jääb GUI poolt juhitavaks.

---

## 9. Kuvar ja otsepilt

* **Anna kuvar tagasi** vabastab kaamera kuvari, **Võta pilt tagasi** võtab selle tagasi.
* Otsepildi käivitamisel saadab teenus käsu **118 `{1:5}`** (pea lahti voltida) ja **mitte kunagi**
  118 `{1:1}` (rakenduse „albumiks voltimine“).
* **Kui pea läheb ikkagi parkasendisse** (ooterežiim, ühtlane/hall pilt), tuvastab teenus selle dekodeeritud
  kaadritest ise (`ParkedFrameDetector`) ja äratab pea uuesti — maksimaalselt üks katse iga 15 s järel.
  Keela valikuga `--no-rewake`.
* **Kui pilt hangub, samal ajal kui juhtkanal vastab jätkuvalt** (`frames=` loendur failis
  `service.log` lakkab kasvamast, `connected=True` ja kaamera kinnitab iga käsku), on otsepildi tee
  kinni jäänud **kaamera sees** — mitte ring, mitte virtuaalne kaamera, mitte Wi-Fi. Teenus
  astmestab ise, üks samm iga 5 s järel: `cmd 1`, alates kolmandast katsest ka äratamisredel
  (226/248/118), ja alates `--stall-rebuild` (vaikimisi: kuues katse, st umbes 30 s pärast)
  **TCP-sessioon suletakse ja ehitatakse uuesti üles**. Ainult uus sessioon ehitab kaamera otsepildi tee uuesti üles
  (mõõdetud 2026-12-01: kuueminutiline hangumine lõppes kohe, kui värske sessioon oli üleval). Iga samm
  logitakse `[stall]` reana (§14); keela valikutega `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Kaamera läheb lisaks ise parki oma **Auto Power Off** taimeril, kui ükski sessioon ei tööta —
  sea see seadmes väärtusele *Never*, kui pea peab väljas püsima.
* **Avatud kontrollpunkt:** kas kaamera kuvar ja otsepilt on võimalikud **üheaegselt**.
  On kindlaks tehtud, et kaamera Androidi-rakendus suudab mõlemat korraga; LunaBridge'i puhul ei ole seda
  mõõdetud. Kliendi märkus sõnastab selle **seadme omadusena** („Kaamera oma kuvar ja otsepilt
  välistavad seadmes teineteist — nii on kaamera ehitatud ja ka ametlik rakendus käitub
  samamoodi.“) — seni on põhjendatud ainult **LunaBridge**'i leid;
  väide seadme enda kohta jääb lahtiseks, kuni seda mõõdetakse.

---

## 10. Salvestamine, sügav jälgimine ja otsevaade

Need kolm juhtelementi juhivad **kaamerat**, mitte arvutit. Need käivad läbi teenuse (§5, „juhtkanal“) —
kaamera enda rakendust **ei** ole vaja. Kahe kaameraga kehtivad need alati sellele,
mis on ülal valitud: vali kaamera, vajuta **Ühenda**, seejärel kasuta nuppe.

### Salvestamine

| Element | Mõju |
|---|---|
| **Alusta salvestamist** | alustab salvestamist **kaameras**; otsepilt jookseb edasi |
| **Peata salvestamine** | lõpetab selle ja teatab faili nime; fail jääb kaamerasse |
| **Salvestamine:** | olekurida lambiga: `valmis` (lamp hall), `salvestamine: <name>, <n> s` (lamp **punane**), pärast peatamist `Salvestis salvestatud: <path>` (lamp hall) |

* **Salvestamine toimub kaameras, seal tehtud seadetega** (eraldusvõime, kaadrisagedus,
  formaat). LunaBridge saadab ainult „start“/„stop“ — rakenduses **pole** ühtegi salvestusseadet.
  Kui soovid 4K-d või teistsugust kaadrisagedust, sea see kaameras.
* **Otsepilt ja salvestamine ei välista teineteist** (mõõdetud 2026-12-04: muutumatu ~30 fps
  salvestamise ajal, sessioon püsib üleval). OBS-i minev pilt jookseb edasi.
* **Fail on kaamera mälukaardil, mitte arvutis.** Näidatud tee on
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — see ei eksisteeri Windowsi failisüsteemis meelega.
  Selle kättesaamiseks: ühenda kaamera USB kaudu või kasuta kaamera enda rakendust.
* **Faili nimi saabub eraldi sõnumina**, umbes kolm sekundit **pärast** peatamiskäsku —
  mitte selle vastusena. Hetkeks tühi rida ei ole viga.
* Kui salvestamine ei tööta, teatab peatamine `Salvestamine ei tööta (…)`; käsk ei tee
  siis midagi.

### Sügav jälgimine

| Element | Mõju |
|---|---|
| **Alusta Deep Trackingut** | nagu **üks vajutus kaamera juhtkangile**: kaamera otsib motiivi ise ja järgib seda |
| **Peata Deep Tracking** | peatab järgimise |
| **Deep Tracking:** | `off` või `aktiivne <values>` kaamera teatatud väärtustega (`x=0.43 y=0.32 w=0.11 h=0.25`, kõik 0…1, pildi suhtes) |

* **Tuvastamine, mitte käsitsi valimine.** Kaamera leiab motiivi objekti-/näotuvastuse abil.
  Kasti käsitsi joonistamine (sihtmärgi valimine) on eri asi ja seda siin ei kasutata.
* **Pärast peatamist jätkab kaamera tuvastamist** ja teatab kasti — aga **ei järgi enam
  motiivi**. Olekurida läheb tagasi väärtusele `off`. Kui tõlgendada „kast tuleb“ tähenduses „jälgimine töötab“,
  mõistetakse peatatud jälgimist valesti.
* Vahetult pärast ühendamist võib käivitamine tulla **liiga vara**; kaamera keeldub sellest põhjusega
  (`Jälgimine ei rakendu (…)`). Vajuta lihtsalt uuesti.
* Jälgitud kast joonistatakse otsevaates (allpool) **punase raamina** — ainult jälgimise
  ajal.

### Otsevaade rakenduses

* **Näita eelvaadet** kuvab kaamera pildi **akna sees** (umbes 230 px kõrge) — et kontrollida
  kadreeringut, fookust ja jälgimist ilma OBS-i lülitumata.
* Eelvaade loeb **sama pildimälu, mida virtuaalne kaamera täidab**; see **ei tee teist pildi-
  päringut** kaamerale (kaamera viskaks teise päringu kõrvale). Seetõttu jooksevad voog, eelvaade
  ja salvestamine üheaegselt.
* Kui seal on `teenusest pole veel pildimälu`, pole pilti veel üles ehitatud — eelvaade ja
  voog saabuvad koos. Pilti ainult kuvatakse, seda **ei** salvestata ega saadeta kuhugi; see, mida
  OBS/Teams saavad, on sama kaadrijada.
* Teenuse logiread jäävad **saksakeelseks** ka eestikeelses rakenduses (`service.log`), nt
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Kaamera peaga toimetulek

* Magav pea: vajuta esmalt **Ärata pea**, seejärel **Loe nurgad** — **tagasiloetud väärtus** on
  tõestus, mitte käsu vastus.
* Pikema jõudeaja järel läheb kaamera ise parki; teenus äratab selle järgmise pildi juures (§9).
* Asendid on kraadides; kättesaadavad on pööre −180…+180° (blokeeritud sektor −58…−120°),
  kalle −60…+90°, pöörlemine ei tööta.

---

## 12. Värskendus

* **Automaatne:** „Otsi käivitamisel värskendusi“ (vaikimisi) kontrollib GitHubi väljaande lehte. Kui
  uuem versioon on olemas, laaditakse see alla, kontrollitakse selle **SHA256-kontrollsummat**, arhiiv pakendatakse lahti ja
  paigaldaja käivitatakse UAC-iga. LunaBridge peatatakse enne ja käivitatakse seejärel uuesti. Seaded failis
  `C:\ProgramData\LunaBridge` säilitatakse.
* **Käsitsi:** laadi alla uus ZIP, pakenda lahti, käivita `Install.cmd` — paigaldaja tunneb olemasoleva
  paigalduse ära ning säilitab adapteri sidumise (`--if-guid`, pluss `--if-index` varuvariandina) ja Wi-Fi-
  sihtmärgi (`--wlan-ssid`). Kui olemasolev paigaldus teab ainult `--if-index`-i, tuletab paigaldaja
  sellest GUID-i, kuni adapter vastab endiselt selle numbri all.
  Bait-identsed failid jäävad puutumata, mistõttu värskendamine töötava paigalduse peale toimib.
* **Kontrollsumma ei klapi** → **midagi** ei paigaldata (kaitse katkiste allalaadimiste eest). Laadi
  ZIP väljaande lehelt uuesti alla.

---

## 13. Desinstallimine

* **Desinstalli…** kliendis (eemaldab teenuse ja virtuaalkaamera) **või**
* **`Uninstall.cmd`** lahtipakitud ZIP-ist **administraatorina** **või**
* **Rakendused ja funktsioonid** → *LunaBridge*.

Seaded, logid ja salvestatud kaamera sidumine asuvad kaustas `C:\ProgramData\LunaBridge` ja neid hoitakse
meelega — täielikuks eemaldamiseks kustuta see kaust käsitsi.

---

## 14. Logid, diagnostika, tugi

**`Diagnose.cmd`** (ZIP-is) kogub arvuti olekuraporti (Windowsi versioon, teenused,
adapterid, virtuaalne kaamera) ja kirjutab selle skripti kõrvale. **Ekspordi logid (ZIP)…** kliendis
kogub lisaks GUI-logi, seaded, kaamera oleku ja teenuse logid.

Tugitaotluse jaoks lisa palun **üks** eksporditud ZIP ja märgi:

1. milline samm ebaõnnestub (paigaldus / sidumine / Wi-Fi / pilt / virtuaalkaamera),
2. milline kaamera versioon (seerianumber) ja milline adapter (rida `Wi-Fi adapter`),
3. logiteade **sõna-sõnalt** — Wi-Fi-probleemide korral rida §7-st (teenus logib saksa keeles).

---

## 15. Tõrkeotsing

| Sümptom | Tõenäoline põhjus | Abinõu |
|---|---|---|
| `Juhtkanal: pole ühendatud` | teenus ei tööta | **Käivita teenus** (administraator), seejärel **Ühenda**. |
| Pilti pole OBS-is/Teamsis | valitud on vale seade või teenus on peatatud | kontrolli seadmete loendit (§1), **Taaskäivita pilt**. |
| Pilt jääb mustaks, pea kokku volditud | kaamera on ooterežiimis | **Ärata pea**, sea `Auto Power Off` väärtusele *Never*. |
| Sidumine ei leia midagi | kaamera väljas / BLE hõivatud / vale nimi | lülita kaamera sisse, tühjenda BLE-nimi, **Alusta sidumist** uuesti. |
| Sidumine õnnestub, aga pilti pole | kaamera võrk pole ühendatud | vajuta **Ühenda Wi-Fi**, kontrolli logiridu §7-s. |
| Wi-Fi katkeb pärast ooterežiimi | adapteri energiasääst | Seadmehaldur → **Toitehaldus**: eemalda linnuke „Luba arvutil see seade välja lülitada“. |
| Internet kaob, kui kaamera töötab | kaamera ainsal Wi-Fi-adapteril | kasuta **teist adapterit** (§2). |
| Teine kaamera ei anna pilti | sama adapter, sama ring | oma adapter + oma teenus (§6). |
| Virtuaalne kaamera puudub pärast värskendust | filter pole registreeritud | käivita `Install.cmd` uuesti (administraator). |
| Pilt on viltu, mitu korda kahekordistunud, hall (OBS/Teams/Zoom) | kaamera voog ja ring olid eri suurusega — filter on ehitatud fikseeritud 1280×720 jaoks | **Paigalda värskendus** (§12): alates 1.1.7 skaleerib teenus voo ringi suurusele (venitatud kuni 1.1.8 — vt järgmist rida). Kui ring ikkagi ei klapi, näitab filter nihutatud pildi asemel **musta** ja `service.log` nimetab mõlemat suurust ("WARNUNG: Ring liefert …") — ekspordi logid (§14). |
| Pilt hangub, juhtkanal vastab, `frames=` failis `service.log` lakkab kasvamast | kaamera ei anna sellel sessioonil videot — selle otsepildi tee on kinni jäänud (mitte Wi-Fi, ringi ega filtri probleem) | Alates **1.1.8** ootab teenus umbes 30 s ja ehitab TCP-sessiooni ise uuesti üles (§9); enne seda **Taaskäivita pilt** või käivita teenus uuesti. Jälg: `[stall]` read logis (§14). |
| Pilt on külgsuunas venitatud või vertikaalselt kokku surutud (vale kuvasuhe OBS-is/Teamsis/Zoomis) | kaamera ei voogesta 16:9 (nt 4:3 või portree), samal ajal kui ring ja filter on fikseeritud 1280×720 juures. Kuni **1.1.8** venitas ffmpeg voo jõuliselt 1280×720 peale | **Paigalda 1.1.10** (§12): teenus skaleerib kuvasuhet säilitades ja täidab ülejäänu **mustade ribadega** — pilt on siis õige, must külgedel (või ülal/all). Jälg: `[stat ] Hinweis: Kamera streamt WxH …` failis `service.log` (§14). |
| Miski pole selge | — | **Ekspordi logid (ZIP)…** ja §14. |

---

## 16. Paketis olevad failid

| Fail | Otstarve |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | paigalda / desinstalli (administraator) |
| `Install-LunaBridge.ps1` | paigaldaja, mille `Install.cmd` välja kutsub |
| `Zweite-Kamera.cmd` | loob teise kaamera jaoks teise teenuse |
| `install-lunabridge2.ps1` | selle taga olev skript (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | arvuti olekuraport |
| `Set-LunaBridgeQuality.ps1` | muudab teenuse pildikvaliteeti (lülitid + taaskäivitus); sama, mida kutsub rakenduse nupp **Rakenda** (§18) |
| `VERSION` | paketi versioon (klient näitab seda samuti) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | see juhend PDF-ina |
| `README-INSTALL.md` / `.en.md` | lühike paigaldusjuhend |
| `THIRD-PARTY.md` / `.en.md` | kaasatud kolmandate osapoolte komponentide litsentsid |
| `payload\` | programmid, ffmpeg, virtuaalne kaamera; `payload\client\help\` sisaldab PDF-e, mille avab nupp Abi |
| `payload\checksums.sha256` | kõigi paketi failide kontrollsummad (paigaldaja kontrollib nende vastu) |

## 17. NDI-väljund (OBS, vMix, DistroAV)

Iga teenus teavitab lisaks oma pilti võrgus **NDI-allikana** — ilma lisa-
tarkvarata, ilma teise voona kaamerast. Allika nimi on

    MACHINENAME (LunaBridge)        kaamera 1
    MACHINENAME (LunaBridge 2)      kaamera 2

Sulgudes eelnev nimi on Windowsi masina nimi; see tuleb NDI-runtime'ist, mitte
LunaBridge'ist. Just selle sõne validki OBS-is (DistroAV/NDI) või vMix-is.

**Kulu:** puudub, kuni keegi ei vaata. Kui ükski vastuvõtja pole ühendatud, ei kopeeri teenus ühtki kaadrit
üldse ega saada midagi; alles siis, kui vastuvõtja ühendub, loetakse ringi. Jälgi rida **NDI:**
peaaknas:

| Kuvatav | Tähendus |
|---|---|
| `aktiivne (1 receiver)` | vastuvõtja on ühendatud, kaadrid liiguvad |
| `aktiivne (waiting for receivers)` | allikas on teada antud, keegi ei vaata |
| `off` | NDI-väljund keelatud (`--no-ndi`) |
| `runtime not found` | NDI-runtime puudub selles arvutis (tasuta saidilt ndi.video) |
| `teadmata` | teenus on sellest funktsioonist vanem |

**Nõue:** tasuta NDI-runtime (NDI 5 või 6, „NDI Runtime“ saidilt ndi.video) masinas, mis
käitab teenust. Ilma selleta töötab LunaBridge muutumatult edasi — ainult NDI-rida teatab
`runtime not found`. Nii kaua, kui see nii on, näitab peaaken nuppu **Laadi alla NDI runtime**
NDI-rea kõrval; see avab ametliku allalaadimislehe (ndi.video). NDI Tools sisaldab runtime'i
ja on tasuta. NDI-vastuvõtjad peavad otsima tavalisest LAN/WLAN-ist — mitte kaamera enda isoleeritud
AP-alamvõrgust `192.168.42.0/24`.

**Keela või nimeta ümber** — nagu virtuaalse kaamera nimi, on see paigaldusaegne säte:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # NDI-allikat pole
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # teistsugune allika nimi
```

Ilma argumentideta on NDI **on** ja kannab virtuaalse kaamera nime (`--vcam-name`), st
`LunaBridge` või `LunaBridge 2`. Säte asub teenuse registreeringus; hilisem muutmine
tähendab installiskripti uuesti käivitamist administraatorina.

**Kaks kaamerat, kaks allikat:** kaamera 1 ja kaamera 2 töötavad eraldi teenustena eraldi ringidega
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — seetõttu ilmub OBS-is kaks sõltumatut NDI-seadet,
millest igaüht saab eraldi haarata.

## 18. Pildikvaliteet (skaleerimine, GPU, teravdamine)

Kaamera saadab **720p Wi-Fi kaudu**. Teenus dekodeerib HEVC-d ja paneb NV12-kaadrid jagatud
ringi, millest loevad virtuaalne kaamera, eelvaade ja NDI. *Kuidas* see seda teeb, on teenuse
säte: vaikimisi on täpselt see käitumine, mis sul oli, ja soovi korral skaleerib see Lanczos'ega,
dekodeerib GPU-l ja teravdab kontrastile kohandudes.

| Lüliti | Väärtused | Vaikimisi |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= vana käitumine) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | teatatud suurus (ring, virtuaalne kaamera, NDI) | `1280` / `720` |

**Ülesriputatud kinnitus ja peegeldamine (`--flip`, `--mirror`).** `--flip on` pöörab pilti 180° —
kaameratele, mis ripuvad tagurpidi fermi või kraana otsas. See on tõeline pööramine, mitte teljepeegeldus:
teenus arvutab `hflip,vflip`. `--mirror on` peegeldab horisontaalselt (`hflip`), teleprompteri ja
peegelstendide jaoks. Mõlemad asuvad **enne** jagatud ringi, seega arvutatakse need üks kord ja on siis õiged
virtuaalse kaamera, NDI ja eelvaate jaoks üheaegselt — mitte kolm korda.

Rakenduses asuvad need kaks lülitit jaotises **Teenused & ühendus → Pildi geomeetria** („Pööra 180° (ülesriputatud või kraana kinnitus)“ ja
„Peegelda horisontaalselt“), nupp **Rakenda geomeetria** asub otse nende all. Nagu skaleerimine ja
teravdamine kuuluvad need teenuse registreeringusse, aga neil on oma nupp: **Rakenda
geomeetria** kirjutab **ainult** `--flip`/`--mirror` ja taaskäivitab teenuse (UAC) — suurus, skaleerimine ja
teravdamine jäävad samaks, sest skript kannab üle lülitid, mida ette ei anta, olemasolevast
registreeringust. Nupp **Rakenda** ülalpool olevas kvaliteediblokis kirjutab geomeetria koos
valitud profiiliga. Mõlemad nupud taaskäivitavad teenuse ja vajavad administraatori õigusi. Nii kaua,
kui töötava teenuse geomeetria on teadmata, on lülitid lukustatud — parem jätta need puutumata
kui kogemata olemasolev pööramine tühistada.

**Pööre ja kalle järgivad pööramist.** Pööratud pildi korral pöörab rakendus liuguri ja eelseade
suuna automaatselt ümber, nii et „vasak“ läheb tõesti vasakule. Peegeldatud pildi korral on risttelg
ümberpööratud; 180° korral mõlemad teljed. See hõlmab liugureid, nooleklahve ja eelseadeid — salvestatud
eelseade viib alati pildil samasse kohta, ükskõik milline geomeetria parajasti töötab.

**Praktiline märkus `--hwdec cuda` kohta:** riistvaralise dekodeerimise korral kopeeritakse dekodeeritud kaadrid tagasi
VRAM-ist süsteemi RAM-i (`hwdownload`), enne kui need jõuavad jagatud ringi `LunaBridgeFrames` ja NDI-ni. Nõrgal
iGPU-l tähendab kaks `--hwdec`-iga töötavat kaamerat, et see tagasilugemine jookseb kaks korda üle sama PCIe siini — 720p30 puhul
võib puhas CPU-dekodeerimine (`off`) anda väiksema siinikoormuse ja ühtlasema kaadrisageduse kui `--hwdec`.

**Muutmine rakenduses:** *Teenused & ühendus → Teenuse pildikvaliteet* → vali profiil → **Rakenda**.
Loend on seatud **tegelikule** olekule (vt §5): kui torujuhe *ja* suurus ei vasta ühelegi profiilile, ei ole midagi
eelvalitud ja allolev rida ütleb, mida teenus tegelikult teatab. **Rakenda** vajab administraatori
õigusi (UAC) ja taaskäivitab teenuse — pilt katkeb mõneks sekundiks. **Seejärel võtavad eelvaade,
virtuaalne kaamera ja NDI uue pildisuuruse ise üles** — rakendus ei vaja
taaskäivitust; eelvaade ehitab end uuele suurusele ise üles. Kaamera kirje
Teamsis/OBS-is jääb alles; virtuaalset kaamerat **ei** looda uuesti, sest uuesti loomine jätaks
dubleerivad kirjed.

**Muutmine terminalis** (sama skript, mille nupp välja kutsub):

```powershell
# 1080p, Lanczos, GPU-dekodeerimine
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS-teravdamine
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# vaata, ära muuda midagi
.\Set-LunaBridgeQuality.ps1 -DryRun

# tagasi vaikeväärtuse juurde (720p, filtriteta)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# ilma taaskäivituseta (uued lülitid rakenduvad järgmisel teenuse käivitamisel)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skript vajab **administraatori õigusi** (see kirjutab teenuse registreeringusse). See muudab ainult
kvaliteedilüliteid; kaamera nimi, Wi-Fi-adapter, NDI-nimi ja kõik muu registreeringus jäävad
endiseks. See logib faili `C:\ProgramData\LunaBridge\quality.log`.

**Paigaldamise või värskendamise ajal** võtab `Install-LunaBridge.ps1` vastu samad sätted (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Värskendus
**ilma** nende lülititeta säilitab selle, mis teenusel juba oli — säte elab värskendustest üle,
ja desinstallimine eemaldab selle koos teenusega.

**Kaks ausat märkust.** Ülesskaleerimine ei leiuta detaile: allikas jääb 720p-ks ja võit on *üks* hea
skaleerimissamm Lanczos'ega teise, odava sammu asemel Teamsis või OBS-is, pluss CAS-teravdamine
Wi-Fi tihenduse jäetud pehmuse vastu. 1440p/2160p teevad pildi suuremaks, mitte
paremaks. Ja lülitid **peavad** vastama ringi pildisuurusele — seetõttu loeb virtuaalne kaamera
suuruse ringi päisest ja teatab täpselt seda, mida teenus toodab; käsitsi ilma teenuse
taaskäivituseta muudetud suurus annab sulle pildita jäämise.

**Kaks kaamerat:** säte kuulub kummagi jaoks *ühele* teenusele. Kaamera 2 jaoks vali
teenus `LunaBridge2` (`-ServiceName LunaBridge2`), või lülita kaamerat rakenduse kaameraloendis — loend näitab siis
selle kaamera väärtusi.

---

## 19. Eelseaded, Stream Deck/Companion ja tally

### Eelseaded (fikseeritud kaamerakohad)

Iga kaamera kohta kuus pesa. Iga pesa on nupp telgede kohal oleval ribal: **vasakklõps liigub asendisse**,
**paremklõps** avab menüü (liigu asendisse, salvesta/kirjuta üle, nimeta ümber, kustuta). Nupp **Praegune asend pessa…**
salvestab praeguse asendi valitud pessa.

Eelseade jätab meelde **pöörde, kalde, suumiastme ja objektiivi** (lainurk või tele). Objektiivi juhitakse esimesena,
sest teleobjektiiv nihutab tervet suumivahemikku — „6×“ lainurgast on hoopis teine
pildisuurus. Suumiastet rakendatakse ainult siis, kui see sobib teatatud objektiivi vahemikku;
muidu jääb suum endiseks ja liikumine on siiski õige.

**Salvestatav on mõõtmistulemus.** Salvestamisel loeb rakendus nurga kaamerast tagasi,
selle asemel et võtta liuguri asend: liugur on viimane *käsk* ja magav pea ei ole seda kunagi
täitnud. Pärast käsitsi liigutamist gimbalil ei vasta ükski eelseade enam tegelikule nurgale —
pesa esiletõst kaob siis ise, selle asemel et edasi hõõguda.

Eelseaded kuuluvad **kaamerale**, mitte loendile: need salvestatakse teenuse pipe-nime alla.
Kahel kaameral on seega eraldi komplektid ja kaamera ümbernimetamine kasutajaliideses ei kaota neid. Need
asuvad failis `settings.json` teiste seadete kõrval.

| Klahv | Mõju |
|---|---|
| `Ctrl+1` … `Ctrl+6` | liigu eelseadmesse 1–6 (ka numbriklahvistik) |
| `Ctrl+R` | lülita salvestamine sisse/välja |

Kiirklahvid töötavad seni, kuni peaaknal on fookus — ükskõik milline väli on valitud.

### Kohalik juhtimis-endpoint (Stream Deck, Companion)

Väike HTTP-teenus aadressil **`127.0.0.1`**, vaikimisi **off**. Lülita see sisse jaotises **Seaded**
(„Kohalik juhtimis-endpoint“, vaikimisi port **17823**). See kuulab ainult loopback'i, seega pole see
väljast kättesaadav; programm, mis avab pordi, teeb seda ainult selgesõnalise taotluse peale.

| Kutse | Mõju |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | liigu eelseadmesse |
| `POST /api/recording/start` | alusta salvestamist |
| `POST /api/recording/stop` | peata salvestamine |
| `POST /api/recording/toggle` | lülita salvestamine sisse/välja |
| `POST /api/tracking/toggle` | lülita sügav jälgimine sisse/välja |
| `POST /api/patrol/start` | käivita patrull (lõpp-punktid ja kiirus seadetest) |
| `POST /api/patrol/stop` | lõpeta patrull (mitte paus — puldil pole jätkamise nuppu) |
| `POST /api/patrol/toggle` | lülita patrull sisse/välja |
| `POST /api/replay/save` | salvesta hetkkorduse puhver |
| `GET /api/status` | olek JSON-ina |

Vastused on JSON — ka vead, nii et `curl | jq` ei takerdu HTML-lehele. Tundmatu tee annab
`404`, vale verb `405` (a `GET /api/recording/start` ei lülita midagi), eelseade väljaspool 1–6
annab `400`. Olek pärineb samast küsitlusest, mida aken näitab; käsud uuendavad seda kohe, seega
päring vahetult pärast `POST`-i ei teata eelmist olekut. Väljad, mida teenus ei tunne,
**jäetakse** JSON-ist välja, selle asemel et teatada `0` — „teadmata“ ja „0 %“ on erinevad
väited.

```powershell
# vaata
curl.exe -s http://127.0.0.1:17823/api/status | jq

# liigu eelseadmesse 3, lülita salvestamine
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrull sisse ja uuesti välja
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

Jaotises **Bitfocus Companion** piisab *Generic HTTP* nupust, mille `POST` suundub
aadressile `http://127.0.0.1:17823/api/preset/3`; olekuväli loeb `GET /api/status` ja näitab
nt `Recording` või `Tally`. **Märkus:** `/api/replay/save` kirjutab puhverdatud sekundid kettale klipina —
selleks peab **teenus** töötama valikuga `--replay-seconds <seconds>`. Ilma puhvrita annab kutse
ausalt `409` koos põhjendusega (`der Dienst läuft ohne Instant-Replay-Puffer`), selle asemel et
teatada õnnestumist; kirjutatud tee on väljas `Detail`. Vt peatükk 24.

### Salvestamise ja tally näitamine

Eelvaate pildil näitab rakendus, mida teatavad kaamera ja NDI vastuvõtja:

| Näit | Tähendus |
|---|---|
| punane raam + `REC` | kaamera salvestab |
| roheline raam + `PROGRAMM` | ühel NDI vastuvõtjal on pilt eetris (OBS DistroAV, vMix, TriCaster) |
| oranž raam + `EELVAADE` | üks NDI vastuvõtja näitab seda eelvaates |

Tally pärineb teenuse NDI-saatjast funktsioonist `NDIlib_send_get_tally` ja ilmub ka
väljal `GET /api/status` (väli `Tally`). Kui NDI-runtime puudub või teenus ei ütle tally kohta
midagi, ei näita rakendus **ühtki** raami: roheline raam oleks siin väide ning „keegi ei
salvesta“ ja „ma ei tea“ ei ole sama asi.

---

## 20. Kaamera riistvaratelemeetria (aku, SD-kaart, temperatuur)

Rida **Riistvara:** olekuribal näitab, mida kaamera ise enda kohta teatab — mitte seda, mida
LunaBridge eeldab:

| Näit | Allikas kaamera sees |
|---|---|
| `aku 99 %` | teade 8195/8196 (`BatteryInfo.level`); skaalavälja puudumisel on väärtus juba protsent |
| `vooluvõrgus` | `power_type = ADAPTER_` samas sõnumis — see on vooluvõrgust töötamine |
| `aku 31 °C` | `BatteryInfo.temperature`, kui kaamera seda saadab |
| `SD vaba 100 GB / 128 GB` | vastus käsule `cmd 166` (`GetStorageResp`) või teade 8198 |
| `SD-kaart puudub`, `SD-kaart on täis`, `SD-kaart on vormindamata`, … | `card_state` samast vastusest |
| `salvestatav 1:30` | teade 8225 (`StorageEncRemainInfo.record_time`, väli 1) |
| `kaamera 38 °C` | teade 8214 (`TempState.value`), `HIGH`/`HIGH_SHUTDOWN` korral `kuum!` |

**Mida teadlikult ei näidata.** Kui kaamera pole veel teatanud, on real
`kaamerast pole veel teadet` — mitte 0. Vahe on oluline: teatatud 0 % aku tähendab „kohe
sureb“, puuduv teade tähendab „ma ei tea“. Kuva, mis ajab need kaks segamini, katkestaks
salvestamise, mis veel töötab. Samal põhjusel **jätab** `GET /api/status` tundmatud väljad
üldse välja, selle asemel et saata need 0 või null-asendajana.

**Värv.** Rida muutub **oranžiks**, kui aku langeb alla 15 %, kaardil on vaba alla 5 %,
kaardi olek ei luba salvestada või temperatuur teatab `HIGH`. Oranž on hoiatus; salvestamine
ise on **punane** (vt §19). Juhtimisskript saab samu väärtusi lugeda
aadressilt `/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Miks kaardi taset küsitletakse.** Aku saabub iseenesest (8195); kaardi tase ei saabu —
teade 8198 vallandub ainult muutuse korral (kaart sisse/välja, vormindamine), samal ajal kui
fail salvestamise ajal kasvab. Seetõttu küsib teenus iga 30 sekundi järel `cmd 166`, kuni
ühendus on üleval, nii et väärtus on kõige rohkem pool minutit vana.

**Kontrollimise seis.** Väljanumbrid ja loendi väärtused pärinevad APK-dumpist; dekooder on
kinnitatud päris aku-sõnumi bait-täpse salvestise külge ja kaetud üksustestidega
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). **Näidatud** väärtuste võrdlemine
töötava kaameraga (aku, kaart, temperatuur) on veel tegemata — seni näitab rida ainult
teatatut, kuid kas kaamera tõesti iga väärtust saadab, ei ole mõõdetud.

## 21. Kaamera Wi-Fi sidumine täpselt ühe adapteriga

Seadetes **Wi-Fi-adapteri** all on nupp **Seo profiil ainult selle adapteriga**. See
kirjutab kaamera Windowsi Wi-Fi-profiili valitud adapterile ja **eemaldab selle kõigilt teistelt
traadita adapteritelt** — samm, mille sa muidu trükiksid käsitsi Windowsi Wi-Fi loendisse: otsi
SSID üles, sisesta parool ja looda, et sisseehitatud kaart ei leia kaamerat esimesena.

**Miks koristamine on tegelik mõte.** Ilma `interface=` salvestatud profiili pakutakse
**igale** traadita adapterile. Windows eelistab siis kaamera AP-d (192.168.42.x) koduvõrgule nii
pea kui see on levialas — internetiühendus katkeb salvestamise keskel ilma nähtava
põhjuseta. Masinas, kus on kolm traadita adapterit (sisseehitatud, kaks USB), satub kaamera
profiil seetõttu kõigile kolmele, kuigi see kuulub ühele. See on vahetuse järel tavaline juhtum.

**Kust SSID ja parool tulevad.** **Sidumisest** (§4). Ilma selleta ei kirjuta nupp ühtki
profiili ja ütleb seda. LAN-adapter ei saa Wi-Fi-profiili kanda; kui üks on loendis, keeldub
nupp, selle asemel et tekitada netsh-viga, mis näeb välja nagu tõeline probleem.

**Logi lugemine.** Iga rida kannab liiki ja tulemust:

| Liik | tähendab |
|---|---|
| `Preflight` | kontrollitud või koristatud **enne** kirjutamist (sealhulgas vana profiili asendamine) |
| `OtherAdapter` | profiil eemaldati teiselt adapterilt (või: polnud seal olemas) |
| `Import` | profiil kirjutati valitud adapterile — kõigile kasutajatele, et teenus saaks liituda |
| `Verify` | profiili loendid **loetud tagasi** — ainult see rida otsustab |

Viimase rea põhjus: `netsh wlan add profile` teatab „edukas“ ka siis, kui sellest ei tulnud
midagi kasutatavat, ja selle väljumiskood on ebausaldusväärne. Seega `Import/Ok` ei ole
tõestus. Valmis tähendab `Verify/Ok` sihtadapteril **ja** `Verify/Ok` igal teisel.

**Profiili asendamine — ja mida peaakna nupp teisiti teeb.** Seadete nupp asendab olemasoleva
profiili; töötava kaamera Wi-Fi katkeb hetkeks. Põhjendus: kaamera parool on autoriteetne,
varasemast sidumisest pärinev profiil kannab vana võtit ja ebaõnnestub „ei saa ühendust“-iga,
kuigi kõik näib olevat seadistatud. Peaakna nupp **Ühenda Wi-Fi** töötab teisiti: see loob
**puuduva** profiili (sama jada, seejärel liitub uuesti), kuid jätab **olemasoleva** puutumata —
nii ei lammutata töötavat ühendust klõpsuga. See seadistab midagi ainult siis, kui adapter on
**seadetes seotud** oma: alles siis kuuluvad SSID, adapter ja adapteri GUID tõestatavalt
kokku. Teise kaamera puhul teab selle adapterit ainult teenus — sinna ei kirjutata midagi,
selle asemel et panna esimese kaamera profiil vale adapteri peale.

**Valikuloend näitab ainult kaarte, mis suudavad profiili kanda.** Virtuaalsed
`LAN-Verbindung*` adapterid, mille Windows paneb iga Wi-Fi-kaardi kõrvale (Wi-Fi Direct),
teatavad end traadita, kuid pole loendis: profiili sellisel adapteril ei kasutata kunagi.
Loendis jääb alles see, mis loeb — sisseehitatud kaart ja USB-pulgad.

**Mida nupp ei tee.** See ei paigalda ühtki draiverit, ei nimeta ühtki adapterit ümber ega puutu
BLE-sidumist. **Teenus** võtab valitud adapteri üle alles siis, kui sa seaded **salvestad** (see
seob end `--if-guid` järgi, vt §8).

**Kontrollimise seis.** Jada on testitud simuleeritud `netsh` vastu
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): järjekord, teiste adapterite
koristamine, asendamine ja kontrollsammud. Mõõdetud päris seadistuses (2026-12-05, kolm traadita
adapterit): pärast sidumist kannab kaamera 1 (`WLAN 3`) täpselt `Luna Ultra XXXXXX.OSC`, kaamera 2
(`WLAN 4`) täpselt `Luna Ultra 9SVKRS.OSC`, ja internetikaart (`WLAN 2`) **ei kanna** ühtki Luna
profiili; mõlemad teenused teatavad pärast seda 30 fps juures `connected=True`. Mõõtmata jääb
„vaheta kaart ja seo kohe“ juhtum — seal on tõestatud **järjekord**, Windowsi käitumine
**värskelt ühendatud** USB-adapterile importimisel ei ole.

## 22. Salvestiste toomine kaamera mälukaardilt

Nupp **Salvestised…** peaakna päises (**Seaded** kõrval) avab klippide brauseri: videod, mis
asuvad kaardil **kaamera sees** — vaata neid ja tõmba need arvutisse ilma kaarti
eemaldamata.

| Veerg | Allikas |
|---|---|
| `Fail` | `GET_FILE_LIST` (cmd 13) — **üks** rida salvestise kohta, kuigi kaardil on kaks faili (vt allpool) |
| `Salvestatud` | `GET_FILEINFO_LIST` (cmd 38); kui kaamera vaikib, võetud kaamera **failinimest** — märgitud `(failinimest)` |
| `Pikkus` | ainult cmd 38 — muidu `–`, kunagi ei oletata |
| `Suurus` | kaamera failiteenuse päisevastus, täidetakse pärast loendi kuvamist |

**Loend tuleb teenuse kaudu; allalaadimine läheb otse kaamerale.** Kaamera lubab
täpselt **üht** juhtkliendi: kui brauser ühenduks teist korda, katkestaks kaamera
töötava otseühenduse (mõõdetud 2026-12-06 — pilt suri). Seetõttu hangib loendi
**teenus** oma seansis (cmd 13/38 juhtkanali kaudu); ainult failid ise lähevad
otse kaamerale, selle HTTP-failiteenuse kaudu (`192.168.42.1`). See teenus toetab ka
baitivahemikke (Range).

**Kaks faili, üks salvestis.** Iga salvestise kõrvale salvestab kaamera `VID_*.mp4` ja selle
madala eraldusvõimega koopia `LRV_*.lrv` (telefonirakenduse eelvaatematerjal) — mõlemal sama
ajatempel. Brauser ühendab need **üheks** reaks; näidatakse ja laaditakse alla päris faili
`VID_*.mp4`.

**Miks suurus vajab ümbersõitu.** `HEAD`-le vastatakse `405 Not Allowed` (nginx 1.24.0) —
ainult päistega suuruse päringut seal ei ole. Seetõttu saadetakse päring **ühe** baidi kohta
(`Range: bytes=0-0`); kaamera vastab `206 Partial Content` koos
`Content-Range: bytes 0-0/<total size>`. Keha ei loeta kunagi — üle traadi lähevad ainult
päised. Suurused hangitakse **pärast** loendi kuvamist (korraga kuus), nii et kaamera, mis
pikkust ei teata, ei hoia loendit kinni; vastuse puudumisel jääb suuruseks `teadmata`.

**Allalaadimine.** Vali sihtkaust (vaikeväärtus: kasutaja Videod kaust), seejärel **Laadi alla
kõik…** või **Laadi alla valik…**. Kui midagi pole valitud, laadib **Laadi alla valik…** alla
kõik. Failid salvestatakse **üksteise järel** — kaamera peaks kirjutamise ajal edasi voogedastama:

- Fail kirjutatakse esmalt `<target>.part` kujule ja nimetatakse ümber alles pärast viimast
  baiti. Katkestamine (kaamera kadus) jätab seetõttu ilmselgelt **lõpetamata** `.part`-i ja
  mitte kunagi pooleldi MP4, mis näib terviklikuna. **Loobu** teeb täpselt seda — `.part` jääb
  alles tõendina.
- Nimi, mis on juba võetud, saab lõppu ` (1)`: allalaadimine ei kirjuta kunagi olemasolevat
  salvestist üle.
- Iga failist teatatakse eraldi, mitte partiina: loendi keskel ebaõnnestuv fail ei lähe läbi
  õnnestununa. Lõpuks on real `x/y salvestatud kausta <folder>` pluss ebaõnnestumiste arv.

**Kaardil ei muudeta midagi.** Siin ei ole kustutamist, ümbernimetamist ega ülekirjutamist —
ainult lugemine ja allalaadimine.

**Kontrollimise seis.** Mõõdetud päris kaamera vastu (2026-12-06, kaamera 1, päris kaart 39
salvestisega): `cmd 13` tagastab 78 kirjet (`VID_*.mp4` + `LRV_*.lrv` salvestise kohta), `cmd 38`
vaikib — seetõttu tuleb kuupäev failinimedest ja **pikkus** jääb lahtiseks. Allalaadimine sama
teed pidi viidi läbi reaalajas: **53.4 MB**, bait-täpselt see suurus, mida kaamera teatas
(`Content-Range`). Kaetud üksustestidega (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: rühmitamine, nime ehitamine, nimekonflikt, `.part` voog) ja
`LunaBridge.Probe` lülitid `--filelist`, `--filesize`, `--download`.

**Mida teadlikult veel puudub.** Laienduskonveieri **pisipildid** on **implementeerimata** —
loend näitab nime, kuupäeva, pikkust ja suurust, mitte kaadripilti. Ja kuni kaamera ei vasta
cmd 38-le, jääb veerg `Pikkus` tühjaks; see on kaamera omadus, mitte vahelejätmine.

---

## 23. Patrull ja jälgimise nihe

Kaks pildi juurde kuuluvat osa, mis kuuluvad kokku: kaamera peaks **liikuma iseenesest** (pöörab
kahe asendi vahel edasi-tagasi) — ja kui see järgib inimest, peaks see inimene asetsema **mitte
täpselt keskel**, vaid korralikult kaadris komponeeritult. Mõlemad asuvad peaakna vahekaardil
**Kaamera** (Assistendi paigutuses *Rohkem* all).

### Patrull („sujuv patrull“)

Kaks salvestatud asendit, nende vahel edasi-tagasi — aeglaselt ja ühtlaselt, mitte hüpetega.
Lõpp-punktid on **eelseadete pesad**: vali *alates* ja *kuni* (1–6), pluss `kiirus` kraadides
sekundis ja `peatumine otstes` sekundites. **Käivita patrull** alustab, **Peata patrull** lõpetab.

| Väli | Vahemik | Vaikeväärtus |
|---|---|---|
| Kiirus | 0.5 … 60 °/s (sellest allapoole seisab paigal, ülespoole on hüpe) | 6 |
| Peatumine otstes | 0 … 3600 s | 3 |

**Miks see ei takerdu.** Patrull ajab kaamera **virtuaalset kangi** (`cmd 226 MOVE` koos
`VirtualRC` lastiga, vabastatuna tühja `VirtualRC`-ga) selle asemel et aheldada sihtnurki.
Sihtmärkide ahel käivitab iga üksiku sammu jaoks uue sisse-/väljasõidu ja näeb välja nagu
samm-mootor; kangivajutus on **kiirus**-käsk ja pea liigub sujuvalt kuni vabastamiseni.
Vahetuskurss mõõdeti seadmes (2026-12-07): kang 10 → **0.68 °/s**, kang 30 → **2.05 °/s**, kang 60 →
**4.13 °/s**, st lineaarne **0.0688 °/s kangiühiku kohta**. Kui kaamera lükkab ajamiskäsu tagasi,
ütleb logi seda (`Patrull: kaamera keeldus ajamiskäsust (<reason>) — patrull töötab, kuid mitte
sujuvalt.`) selle asemel et teeselda, et patrull on sujuv.

**Hoia, mitte võitle.** Iga käsitsi pea liigutamine — **Keskasend**, eelseade
tagasikutsumine, tõmme telje liuguril — **hoiab** patrulli selle asemel et kaks kohta
üksteise vastu reguleerida. Sama juhtub niipea, kui **sügav jälgimine** sisse lülitub: siis on
pead vaja. Mõlemal juhul ütleb olekurida, *miks* see peatati („pea käsitsi liigutamine“, „jälgimine
töötab“). Üks klõps nupul **Peata patrull** jätkab samast kohast, teine lõpetab selle jäädavalt.

**Mis ei tööta.** Kuni patrull töötab, on lõpp-punktid, kiirus ja peatumine **lukustatud**
(nende muutmine töötamise ajal painutaks töötavat juhtimistsüklit poolelt). *Alates* ja *kuni*
ei tohi olla sama koht ja tühjast pesast teatatakse selle asemel et sinna vaikselt sõita. Patrull
kuulub **kaamerale** — selle säte elab `settings.json`-is teenuse kanalinime all ja kanali
vahetus võtab selle üle (ja peatab töötava patrulli).

### Jälgimise nihe (kadreering sügava jälgimise ajal)

Sügav jälgimine tsentreerib jälgitud isiku ise. Kolmandike reegli jaoks peaks isik aga asetsema
**keskme kõrval**. Märkeruut **Hoia isikut sellel kohal** lülitab selle sisse, liugurid
`X` (paremale/vasakule) ja `Y` (üles/alla) seavad koha ning **Fikseeritud asukohad** pakub
samas üheksat kohta nagu Insta360 rakendus.

**Koht seatakse üks kord; kaamera hoiab seda ise.** Muudatus saadab
`cmd 244 SET_PRESET_COMPOSITION` **üks kord** — käsk kannab **punkti**, millel isiku keskpunkt
peaks asetsema (kaadri murdosa, vt allpool) koos rakenduse **markeri** geomeetriaga
(`0.0591 × 0.1051`); edaspidi teeb järgimise kaamera oma juhtimistsükkel. Arvutis ei ole enam
suletud ahelat: varasem koostis saatis väikeseid nurgasamme 250 ms taktil ja need taktid
loeti kaamera jaoks tema enda regulaatori värske algusena ning panid pildi värisema. Kaamera ei
teata kadreeringut kunagi tagasi (puudub `8318` sõnum), seetõttu jälgib liides ise `0x85`
jälgimiskasti, et näha, kas koht tegelikult kohale jõudis.

**Nihe on kaadri murdosades, mitte kraadides.** `X = 0.15` tähendab „paremale 0.15 võrra
kaadri laiusest“ — ja see jääb samaks kadreeringuks nii lainurgal kui 22× teleobjektiivil;
kraadides oleks sama väärtus sisse suumituna hoopis teine pilt. Liugurid liiguvad ±0.45
(0.45 juures asetseb isik peaaegu serval) ja vaikeväärtus on 0. **Fikseeritud asukohad** seab
liugurid ühele üheksast kohast; see saadetakse seejärel läbi täpselt sama arvutuse nagu vaba
peenhäälestus.

| Fikseeritud asukoht | x | y |
|---|---|---|
| Vasakul | 0.267 | 0.447 |
| Keskel | 0.470 | 0.447 |
| Paremal | 0.674 | 0.447 |
| Ülal vasakul | 0.267 | 0.224 |
| Ülal | 0.470 | 0.224 |
| Ülal paremal | 0.674 | 0.224 |
| All vasakul | 0.267 | 0.671 |
| All | 0.470 | 0.671 |
| All paremal | 0.674 | 0.671 |

(x paremale, y alla; need on rakenduse üheksa ruudupunkti kaadri murdosadena.)

**Olekurida** ploki all ütleb, kus koht asetseb:

| Rida | Tähendus |
|---|---|
| `Nihe väljas.` | märkeruut on tühi. |
| `Nihet pole — kaamera tsentreerib ise.` | sees, kuid X ja Y on 0. |
| `Ootab sügavat jälgimist (kast peab olema üleval).` | sees, kuid jälgimiskasti veel pole. |
| `Kohta seatakse …` | käsk on teel. |
| `Hoiab <spot> — kaamera on ümber kadreerinud (<n>× seatud).` | jälgimiskast liikus kohale. |
| `Seatud: <spot> (<n>×) — kaamera pole veel märgatavalt ümber kadreerinud.` | saadetud, kuid kast pole (veel) liikunud. |
| `Kaamera ei kinnitanud kohta — uus katse peagi (mitte tsükli taktis, et pilt püsiks ühtlane).` | ebaõnnestunud seadmine proovitakse uuesti kasvavate pausidega (0.6 s, seejärel kuni 4 s), mitte tsükli taktil. |

**Mõõdetud seadmes (2026-12-07).** Sihtmärgiga `x 0.267 / y 0.447` liikus subjekti kast
asendist `0.400 / 0.191` asendisse `0.149 / 0.111` ja settis keskpunktiga `0.295 / 0.454` —
soovitud koht, sajandiku täpsusega kaadrist. Ülemine rida (`y 0.223`) on kaadri serva juures
kinni kiilutud, kui isiku kast on pikk: marker ei ulatu sinna ja kaamera klammerdab selle
ülaserva — see on kaamera enda käitumine, mitte kliendi viga, ja just seda näitab ka
rakendus. Kuna kaamera ei teata kadreeringut kunagi tagasi (puudub `8318`), ei tähenda
„vastu võetud“ „hoitud“, mistõttu liides jälgib jälgimiskasti ise ja kirjutab „on ümber
kadreerinud“ või „pole veel märgatavalt ümber kadreerinud“. Ja vasak serv ei ole koht: käsk
soovib **keskpunkti** — isiku suuruse saatmine markeri asemel paneb käsu näima, et see ei tee
midagi.

### Kohaliku juhtimis-endpointi kaudu

`POST /api/patrol/start`, `/api/patrol/stop` ja `/api/patrol/toggle` lülitavad patrulli (§19). Aadressil
`GET /api/status` ilmub nende olek väljadena **`Patrol`** („Patrullib pessa 1 ↔ pessa 3 …“, puudub,
kui patrull on väljas) ja **`TrackingOffset`** („X +0.15 / Y 0“, puudub ilma töötava nihketa) —
nii saab juhtimisruum eristada „väljas“ olekust „teenus ei tea seda välja“.

### Kontrollimise seis

Mõlemad on kaetud **üksustestidega** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): patrulli sirgus ja ajastus, pööramine ja peatumine, sunnitud
paus ning nihke kohaarvutus ja olekusiirded.

**Mõõdetud seadmes (2026-12-07).** Patrulli kangi vahetus on lineaarne **0.0688 °/s kangiühiku
kohta** (kang 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), ja nihet mõõdeti päris inimese vastu:
sihtmärgiga `x 0.267 / y 0.447` settis kast keskpunktiga `0.295 / 0.454`.
Lahtiseks jääb, et need on üksikmõõtmised — kas sama kehtib iga kadreeringu ja iga inimese
kohta, on järgmine mõõtmiste samm, mitte valmis tulemus.

---

## 24. Hetkkordus arvutis

Kaamera viimased sekundid asuvad teenuse mälus ja neid saab nupuvajutusel kettale klipina
kirjutada — kaamerat puutumata ja salvestamist katkestamata.

### Sisselülitamine

Puhver on **vaikimisi väljas** (see maksab mälu; kellel seda vaja pole, ei peaks selle eest
maksma). Teenus lubab selle kahe lülitiga:

| Lüliti | Tähendus |
|---|---|
| `--replay-seconds <n>` | akna pikkus sekundites; `0` (vaikeväärtus) tähendab **väljas** |
| `--replay-dir <folder>` | sihtkaust; vaikeväärtus on `Clips` teenuse exe kõrval |

Puhverdatakse **kodeeritud** pildiandmeid (HEVC), mitte dekodeeritud kaadreid: 30 sekundit on
mõned megabaidid, mitte mitu gigabaiti. Salvestamine ainult pakendab ümber, see **ei
kodeeri uuesti** — klip on bitt-biti see, mida kaamera edastas.

### Salvestamine

Kolm viisi sama asja teha:

* Nupp **Salvesta kordus** rakenduse *Salvestamine* plokis (nähtav niipea, kui teenus töötab
  puhvriga; ilma puhvrita ei näidata plokki üldse).
* Kiirklahv **`Ctrl+Shift+R`** (üksi `Ctrl+R` lülitab endiselt salvestamist).
* `POST /api/replay/save` kohaliku juhtimis-endpointi kaudu (§19) — nt Stream Deck-ist või Companionist.

Klip algab alati **võtmekaadrist**, seega on see oma esimesest kaadrist dekodeeritav. Failinimi
kannab salvestamise hetke (`Replay_2026-12-06_11-04-33.mp4`) — mida inimesed mõtlevad „just
praegu“ all. Puhvrit **ei** tühjendata salvestamisel: kaks kordust järjest on tavaline käik,
teine ei tohi tühjalt esile tulla.

Nupu all näitab rakendus, kui palju on praegu puhverdatud (`28,4 s / 41,2 MB puhverdatud
(aken 30 s)`), viimase kirjutatud klipi tee — või põhjuse, miks viimane katse ebaõnnestus (nt
„puhver on tühi“, kohe pärast käivitust).

### Kontrollimise seis

Puhver ja ümberpakendamine on kaetud **üksustestidega** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
aken ja baidi ülempiir, lõikamine võtmekaadril, lühem päring ja klip ilma võtmekaadrita (see
märgitakse siis sellisena). Üks test ajab ümberpakendamise **päris ffmpeg-iga** üle testfaili ja
uurib faili tagasi (ffprobe teatab HEVC 1280×720, täielik dekodeerimisjooks läbib).

**Ühtki kordust ei ole veel päris kaamera vastu vallandatud** — see on järgmine mõõtmiste samm.

---

## 25. Liides, värvimaailm ja lähtestamine

### Kolm paigutust

Klienti saab ümber paigutada päises **Pind** all — **Assistent**, **Cockpit** ja
**Stuudio**. Kõik kolm kutsuvad **samu funktsioone**; erineb ainult paigutus ja valik
jäetakse meelde.

| Paigutus | Mida näitab |
|---|---|
| **Assistent** | kolm tavalisemat toimingut ees — **Alusta salvestamist** (alapealkiri *kaamera kaardile*, või **Lõpeta salvestamine**, *töötab — lõpeta siin*), **Salvesta viimased sekundid** (*hetkeline kordus otsepildist*) ja **Joonda pea** (*tsentreeri, ärata või liigu eelseadmesse*). Olekurida jälgib kaamerat (`Kaamerat kontrollitakse …`, `Kaamera <name> on valmis — pilt töötab <n> fps.`, `Kaamera <name> on ühendatud — pilt on veel ootel.`, `Kaamera <name> pole ühendatud — „Ühenda Wi-Fi-ga“ on „Rohkem“ all.`). Kõik muu asub laiendaja **Rohkem — pea, eelseaded, pildirada, ühendus, diagnoosimine** all. |
| **Cockpit** | täislaud — vahekaartide **Kaamera**, **Pilt**, **Diagnoos** ja **Logi** taga olev sisu. See on paigutus, mida kirjeldab §5. |
| **Stuudio** | juhtimine vasakul, suur otsepilt paremal. |

### Värvimaailm

Lüliti **värvimaailm** asub päises (kohtspikker `Vaheta värviskeemi (praegu: …)`) ja
tsüklitab **Nagu Windows**, **Hele** ja **Tume**. Tumedas maailmas värvitakse Windowsi
**tiitliribad** koos aknaga — muidu asetseks ere riba tumeda akna kohal. Teema
rakendatakse enne esimese akna joonistamist, nii et käivitamisel ei vilguta midagi valgena.

### Akna kaupa lähtestamine

Igal seadete aknal on nupp **Lähtesta**. See seab **selle akna väljad** tagasi
vaikeväärtustele — mitte midagi muud. See küsib esmalt: *„Taastada kõik selle akna väljad
vaikeväärtustele? Sidumine kaameraga säilib.“* Kaamera sidumine **säilib** (Wi-Fi-võti,
seotud kaamera, valitud adapter) ja **midagi ei kirjutata enne, kui vajutad Salvesta** — logi
loeb siis *„Väljad taastatud vaikeväärtustele — veel pole salvestatud.“* Lähtestamise, mida
sa ei mõelnud, saab siiski ära visata, sulgedes akna ilma salvestamata.

Peaakna kohta vt §5; patrulli ja jälgimise kadreeringu kohta vt §23.

---

LunaBridge on sõltumatu projekt, mis ei ole seotud Insta360-iga (Arashi Vision Inc.).
„Insta360“ ja „Luna“ on Arashi Vision Inc. kaubamärgid, mida kasutatakse siin ainult
identifitseerimiseks. Litsents: Apache-2.0.
