# LunaBridge — Naudotojo vadovas

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [**Lietuvių**](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Pasirinkite vieną iš šešių integruotų vaizdo stilių arba importuokite .cube failą. Nustatykite virtualiosios kameros ir NDI išvesties efekto stiprumą (0–100 %).

Pasirinkite stilių, išjunkite palyginimą ir spustelėkite „Apply to virtual camera and NDI“. Norėdami redaguoti stilių, spustelėkite „Disable output and edit“. Jei stiliaus neišjungsite anksčiau, jis bus taikomas išvesties vaizdui, kol paslauga bus paleista iš naujo. Vaizdo stebėjimo priemonės matomos tik peržiūros lange.

Šis vadovas apima **visą kelią nuo įdiegimo iki veikiančio vaizdo**: kameros susiejimą,
prisijungimą prie jos Wi-Fi, vaizdo perdavimą į OBS/Teams, galvutės judinimą, antrą kamerą,
automatinį naujinimą, trikčių šalinimą ir pašalinimą. Jis taikomas LunaBridge **1.1.5** ir naujesnėms versijoms.

* Spausdinama versija: `User-Manual.pdf` (pateikiama ZIP archyve šalia šio failo)
* Trumpas diegimo vadovas: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architektūra ir etapo būsena: [`README.md`](../README.md)

---

## 1. Kas yra LunaBridge

**Insta360 Luna Ultra** siunčia savo tiesioginį vaizdą kaip HEVC srautą per **savo paties Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge priima tą srautą **antrame Wi-Fi adapteryje**,
dekoduoja jį GPU ir paskelbia kaip **virtualią kamerą**.

| Kameros kelias | Programoms rodomas pavadinimas | skirta |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, senesnės Win32 programos |

Abu keliai rodo tą patį vaizdą. Pasirinkite tą įrenginį, kurį siūlo programa.

Dalyvauja dvi programos:

* **Windows tarnyba** (`lunabridge-service.exe`) — visam laikui valdo kameros ryšį. Veikia be
  prisijungusio naudotojo ir automatiškai paleidžiama įjungus kompiuterį.
* **Valdymo GUI** (`LunaBridge.Client`) — būsena, susiejimas, galvutės slankikliai, žurnalai, naujinimai. Langą galite uždaryti
  bet kada — **vaizdas lieka**, nes tarnyba tebeveikia.

---

## 2. Reikalavimai

| | |
|---|---|
| OS | Windows 10 **2004 ar naujesnė** (build 19041) arba Windows 11, 64 bitų |
| Diskas | ~1 GB laisvos vietos `C:` (programa, ffmpeg, runtime) |
| Teisės | **Administratoriaus teisės reikalingos tik įdiegimui** (tarnyba + virtuali kamera) |
| Wi-Fi | **du** Wi-Fi adapteriai — žr. pastabą žemiau |
| .NET | **nereikia** — programos pateikiamos su savo runtime |

> **Svarbu: vienas Wi-Fi adapteris vienai kamerai.** LunaBridge prisiriša prie **vieno** adapterio (`--if-guid`,
> o `--if-index` naudojamas kaip atsarginis variantas) ir visam laikui palaiko ryšį su kameros prieigos tašku. Naudokite
> **antrą** adapterį (USB Wi-Fi raktą) ir palikite jį vien kamerai. Jei susiejate kamerą per
> vienintelį kompiuterio Wi-Fi adapterį, tas adapteris netenka interneto — Windows negali vienu metu būti
> namų/biuro tinkle ir kameros tinkle.
>
> **Prisirišimas seka adapterio sąsajos GUID, o ne jo numerį.** Windows numerį (`--if-index`) priskiria
> iš naujo kiekvieną kartą paleidus — po perkrovimo, tvarkyklės įdiegimo iš naujo ar USB
> rakto ištraukimo tas pats adapteris gali staiga turėti kitą, ir tarnyba jo neberanda („kein Adapter
> mit ifIndex …“, vaizdas lieka juodas). GUID nesikeičia. Todėl diegimo programa įrašo abu
> į tarnybą; senesnis diegimas, žinantis tik `--if-index`, savaime atnaujinamas per kitą
> paleidimą.

---

## 3. Įdiegimas

1. Atsisiųskite `LunaBridge-<version>-win-x64.zip` iš
   [laidų puslapio](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Išpakuokite į **nuolatinį** aplanką, pvz., `C:\Tools\LunaBridge-1.1.5`
   (ne į `Temp` — ten nurodo pašalinimo informacija).
3. Dukart spustelėkite **`Install.cmd`** ir patvirtinkite **UAC** užklausą.

Diegimo programa patikrina paketą (SHA256), nukopijuoja failus į `C:\ProgramData\LunaBridge`
(poaplankiai `app`, `client`, `bin`; ten taip pat laikomi nustatymai ir žurnalai), užregistruoja Windows tarnybą
ir virtualią kamerą bei sukuria nuorodas „Start“ meniu ir darbalaukyje. Taip pat atsiranda įrašas
**Programos ir funkcijos**. Antros vietos nėra: programa veikia visiškai iš
`C:\ProgramData\LunaBridge`, ir nuorodos rodo ten pat.

> **SmartScreen.** Dvejetainiai failai nepasirašyti (nėra kodų pasirašymo sertifikato). Windows praneša
> „nežinomas leidėjas“ pirmą kartą paleidus → **Daugiau informacijos → Vykdyti bet kokiu atveju**. Tai normalu.

Diegimo programa yra dvikalbė (vokiečių/anglų, atsižvelgiant į Windows sąsajos kalbą) ir kartojama:
**pakartotinis diegimas iš ZIP yra naujinimo būdas** (žr. §12).

---

## 4. Pirmasis paleidimas

Tvarka: **adapteris → susiejimas → prisijungimas → vaizdas**. Vaizdas atsiranda, kai tik užmezgamas ryšys.

### 4.1 Kameros Wi-Fi adapterio pasirinkimas

1. Įjunkite kamerą (su baterija, ne vien tik įkrovimo režimu).
2. Paleiskite **LunaBridge Client** (meniu „Start“) → **Nustatymai…**
3. Skiltyje **„Wi-Fi adapteris kameros ryšiui“** pasirinkite **antrą** adapterį.
   „Rodyti tik belaidžius adapterius“ paslepia LAN/Bluetooth, „Įkelti iš naujo“ iš naujo nuskaito sąrašą.
4. **Išsaugoti**. Pagrindinio lango eilutėje **Wi-Fi adapteris** dabar rodomas pasirinktas adapteris su jo
   `ifIndex` — tai susiejimas „ši kamera naudoja šį adapterį“.

To paties lango apačioje **Kalba** perjungia sąsają (vokiečių/anglų); pakeitimas įsigalioja
iš naujo atidarius langą.

Nepasirinkus Wi-Fi plokštės nieko neprijungiama: būsenos eilutė lieka
„(nepasirinktas Wi-Fi adapteris — atidarykite nustatymus)“.

### 4.2 Kameros susiejimas (Bluetooth LE)

**Nustatymuose** skiltyje **„Kamera ir susiejimas (Bluetooth LE)“**:

| Laukas/mygtukas | Reikšmė |
|---|---|
| **BLE pavadinimas** | neprivaloma. Kamera skelbia tik savo serijos numerio pabaigą, pvz., `9SVKRS`. Palikite tuščią = imamas stipriausias įrenginys, siūlantis paslaugą `BE80`, ir patikrinamas pagal savo įrenginio informaciją. |
| **Kameros SSID** | kameros Wi-Fi pavadinimas, pvz., `Luna Ultra 9SVKRS.OSC`. Nustatomas susiejimo metu. |
| **Pradėti susiejimą** | suranda kamerą per BLE ir nuskaito iš jos **SSID ir Wi-Fi slaptažodį**, išsaugodamas abu. |
| **Atšaukti** | atšaukia vykstantį susiejimo bandymą. |
| **Simuliacija (be kameros)** | bandomasis paleidimas be radijo ryšio — tik trikčių šalinimui. |

**Kamera prašo patvirtinimo savo ekrane — patvirtinkite ten.** Tada susiejimo žurnale rodoma, pvz.,
`Susieta: … · S/N … · Wi-Fi „Luna Ultra …OSC“ (slaptažodis nuskaitytas, 12 simbolių)`. Slaptažodis saugomas
nustatymuose ir **nėra** įrašomas į žurnalą.

### 4.3 Prisijungimas

1. Pagrindiniame lange spauskite **Prisijungti** (atsitinka automatiškai paleidžiant).
2. Jei kameros Wi-Fi dar neprijungtas, **tarnyba pati prie jo prisijungia paleidimo metu** (žr. §7) —
   arba spauskite **Prisijungti prie Wi-Fi**.
3. **Valdymo kanalas: prisijungta (pipe '…')** ir **Vaizdas: veikia … fps** patvirtina veikimą.
4. Pasirinkite virtualią kamerą OBS/Teams/Chrome (§1) — vaizdas yra.

---

## 5. Pagrindinis langas

Langą galima išdėstyti trimis būdais per **Sąsaja** antraštėje — **Asistentas**, **Cockpit**
ir **Studija** (visi trys siūlo tas pačias funkcijas; §25 juos apžvelgia). Šalia esantis **spalvų schemos**
jungiklis perjungia **Kaip Windows** / **Šviesi** / **Tamsi** ir perdažo Windows langų antraštes
kartu su langu.

Likusi šio skyriaus dalis aprašo **Cockpit** išdėstymą. Jo turinys yra už keturių kortelių —
**Kamera** kortelėje yra kameros valdikliai (būsena, vaizdas, įrašymas, sekimas ir galvutė),
**Vaizdas** kortelėje — vaizdo nustatymai (§18), **Diagnostika** kortelėje — vaizdo ir
srauto būsena, o **Žurnalas** kortelėje — žurnalas. Tarnybos ir ryšio laukai yra atskiroje sulankstomoje grupėje
**po kortelėmis** (**Asistentas** išdėstyme viskas, išskyrus tris didelius
mygtukus, yra po *Daugiau*).

### Išdėstymas „Asistentas“

**Asistentas** priešakyje pateikia tris dažniausius veiksmus:

| Mygtukas | Paantraštė |
|---|---|
| **Pradėti įrašymą** (arba **Baigti įrašymą**, kol jis vyksta) | *į kameros kortelę* / *vyksta — baigti čia* |
| **Išsaugoti paskutines sekundes** | *momentinis pakartojimas iš tiesioginio vaizdo* |
| **Sulyginti galvutę** | *centruoti, pažadinti ar nustatyti Preset* |

Virš jų būsenos eilutė seka kamerą — `Tikrinama kamera …`, `Kamera <name> paruošta — vaizdas
veikia <n> fps.`, `Kamera <name> prijungta — vaizdo dar laukiama.` arba
`Kamera <name> neprijungta — „Prijungti Wi-Fi“ yra po „Daugiau“.` Visa kita — galvutė, Preset,
vaizdo kelias, ryšys, diagnostika ir žurnalas — sulankstyta po išskleidikliu **Daugiau — galvutė,**
**Preset, vaizdo kelias, ryšys, diagnostika**. **Cockpit** yra išdėstymas, kurį aprašo likusi
šio skyriaus dalis; **Studija** valdiklius pateikia kairėje, o didelę peržiūrą — dešinėje.

### Būsena

| Eilutė | Reikšmė |
|---|---|
| **Tarnyba** | tarnybos būsena: `Windows tarnyba veikia` / `Windows tarnyba sustabdyta` / `paleidžiama Windows tarnyba …` / `stabdoma Windows tarnyba …` / `nėra Windows tarnybos (kūrimo versija)` |
| **Valdymo kanalas** | šio lango ryšys su tarnyba: `prisijungta (pipe '…')` arba `neprisijungta — paleiskite tarnybą, tada spauskite „Prisijungti“` |
| **Vaizdas** | aktyvaus kameros kelio žiedo dydis, kadrų dažnis ir įrašyti kadrai (`Ring 3×720 · @ 30 fps · 1234 kadrų įrašyta`) |
| **Galvutės kampas** | paskutinė nuskaityta galvutės padėtis (`roll 0,0° · pitch 0,0° · yaw 0,0°`); prieš pirmą „Skaityti kampus“ rašoma `(nėra būsenoje — užklauskite „Skaityti kampus“)` |
| **Wi-Fi adapteris** | prisirišęs adapteris + `ifIndex` — tai atskiria dvi kameras; be pasirinkimo `(nepasirinktas Wi-Fi adapteris — atidarykite nustatymus)` |
| **Kamera** | susieta kamera (pavadinimas/serijos numeris) arba `(nesusieta)` |
| **NDI** | NDI išvesties būsena: `aktyvu (1 receiver)` / `aktyvu (waiting for receivers)` / `off` / `runtime not found` / `nežinoma`. Kol trūksta runtime, šalia eilutės esantis mygtukas **Atsisiųsti NDI runtime** atveria oficialų puslapį (ndi.video). Išsamiau: §17. |
| **Techninė įranga** | ką praneša **pati kamera**: `baterija 99 % · SD laisva 100 GB iš 128 GB · galima įrašyti 1:30 · kamera 38 °C`. Rodomos tik praneštos reikšmės — jei kamera dar nieko nesiuntė, rašoma `kol kas nėra kameros pranešimo`, o ne 0. Eilutė pasidaro **oranžinė**, kai baterija žemiau 15 %, kortelė beveik pilna arba aukšta jutiklio temperatūra (įrašymas yra raudonas, įspėjimas — oranžinis; nepainiokite jų). Tos pačios reikšmės rodomos `GET /api/status`, kai įjungtas vietinis valdymo endpoint. Išsamiau: §20. |
| **Vaizdo kokybė** | ką tarnyba **iš tikrųjų** apskaičiuoja: `off` arba, pvz., `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Vėliavėlės yra tarnybos registracijoje ir jas žino tik tarnyba — programėlė jas čia tik atspindi. Per sena tarnyba, nežinanti šio lauko, praneša `nežinoma (senesnė paslauga)`, o ne spėjamą eilutę. Išsamiau: §18. |

### Vaizdas

* **Grąžinti ekraną** — grąžina kameros ekraną; tiesioginis vaizdas pristabdomas.
* **Susigrąžinti vaizdą** — sugrąžina tiesioginį vaizdą po to, kai ekranas buvo grąžintas.
* Pastaba lange: kameros ekranas ir tiesioginis vaizdas šioje LunaBridge versijoje vienas kitą
  išstumia. Ar **abu vienu metu** įmanomi, yra **atviras patikros punktas** šiame projekto
  etape (kameros „Android“ programėlė gali abu; „LunaBridge“ tai dar neišmatuota). Išsamiau: §9.

### Įrašymas ir sekimas

| Elementas | Poveikis |
|---|---|
| **Pradėti įrašymą** / **Stabdyti įrašymą** | įrašymas **kameroje** su ten nustatytais parametrais — tiesioginis vaizdas tęsiasi. Eilutė **Įrašymas:** rodo `parengta`, `Įrašoma: <name>, <n> s` (lemputė raudona), o sustabdžius — `Įrašymas išsaugotas: <path>` — tas kelias yra **kameroje**, ne kompiuteryje. |
| **Pradėti Deep Tracking** / **Stabdyti Deep Tracking** | kaip vienas kameros vairalazdės paspaudimas: kamera pati suranda objektą ir jį seka. Eilutė **Deep Tracking:** rodo `off` arba `aktyvu <values>`. |

### Tiesioginė peržiūra programėlėje

* **Rodyti peržiūrą** rodo kameros vaizdą **lango viduje** (tuos pačius kadrus kaip OBS, bet
  nieko neišsiunčiant). Peržiūra skaito tą pačią vaizdo atmintį kaip virtuali kamera,
  todėl srautas, peržiūra ir įrašymas vyksta vienu metu; sekamas stačiakampis nubrėžiamas viršuje
  raudonai. Be vaizdo rašoma `vaizdo atminties iš tarnybos dar nėra`.

Įrašymas, Deep Tracking ir peržiūra išsamiau: §10.

### Paslaugos ir ryšys (paslauga, ryšys, vaizdo kokybė, geometrija)

Šie mygtukai ir laukai **Cockpit** ir **Studijos** išdėstymuose yra sulankstomoje grupėje
**Paslaugos ir ryšys — paslauga, ryšys, vaizdo kokybė, geometrija** po kortelėmis; **Asistentas**
išdėstyme jie yra po *Daugiau*. Šalia esanti **Diagnostika** kortelė rodo vaizdo
ir srauto būseną.

| Mygtukas/laukas | Poveikis |
|---|---|
| **Kameros IP** | numatytoji `192.168.42.1` — keiskite tik jei kamera atsako kitu adresu. |
| **Prisijungti** | sujungia šį langą su veikiančia tarnyba (automatiškai paleidžiant). |
| **Prisijungti prie Wi-Fi** | grąžina šios kameros adapterį prie kameros Wi-Fi neatidarant Windows Wi-Fi nustatymų (naudojamas išsaugotas Windows profilis). Tarnyba tai jau bando paleidimo metu — mygtukas skirtas vėliau nutrūkusiam ryšiui. |
| **Paleisti tarnybą** / **Stabdyti tarnybą** | paleidžia/stabdo Windows tarnybą (paleisti gali prireikti administratoriaus teisių). Jei ji jau veikia, nieko neatsitinka. |
| **Paleisti vaizdą iš naujo** | skubioji pagalba, kai vaizdas užšąla. |
| **Stabdyti vaizdą** | švariai užbaigia tiesioginį perdavimą — kamera atgauna savo ekraną. |
| **Paslaugos vaizdo kokybė** | paruoštų profilių išskleidžiamasis sąrašas (720p kaip anksčiau, 1080p Lanczos, su CAS ryškinimu / be jo, su GPU / be jo, 1440p) ir mygtukas **Taikyti**. Sąrašas nustatomas pagal **tikrąją** tarnybos būseną: iš anksto parenkamas tik tada, kai pipeline *ir* vaizdo dydis tiksliai atitinka profilį; kitu atveju nieko nepažymima, o eilutė žemiau pasako, ką praneša tarnyba — klaidingai iš anksto parinktas profilis būtų teiginys apie nustatymą, kuris neveikia. **Taikyti** prašo administratoriaus teisių (UAC), paleidžia tarnybą iš naujo (vaizdas kelioms sekundėms nutrūksta) ir galimas tik **įdiegtai** versijai. Išsamiau: §18. |

**Viena instancija vienai kamerai.** Tarnyba paprastai automatiškai veikia fone.

### Kameros galvutė

Vilkite slankiklį ir paleiskite — galvutė pasislinks į tą padėtį. Slankikliai laiko **nurodytas**
reikšmes, o kampų eilutė viršuje rodo **tikrąją** padėtį.

| Elementas | Reikšmė |
|---|---|
| **Paslinkimas** | −180° … +180°. 0° — į priekį, ±180° — atgal. Maždaug tarp −58° ir −120° yra **užblokuotas sektorius** (ribotuvas); už jo esančios reikšmės (iki −180°, kairė galinė pusė) pasiekiamos spustelėjus tiesiogiai. |
| **Pakreipimas** | −60° … +90°. Žemiau −60° galvutė atsiremia į ribotuvą, todėl slankiklis ten ir baigiasi. |
| **Objektyvas** | **Plačiakampis** arba **Tele objektyvas** — kuris uždėtas. Tele objektyvas pastumia **visą** mastelio intervalą: 4,5× … 22,5× vietoj 1× … 15×. Nuo to priklauso slankiklio intervalas ir atraminiai taškai. Rodmuo lieka objektyvo pačiame mastelyje; tarnyba jį konvertuoja kamerai (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), kitaip kamera reikšmės nepriima. |
| **Zoom** | 1× … 15× su plačiakampiu, 4,5× … 22,5× su tele objektyvu. Kamera turi fiksuotus šuolio taškus (plačiakampis 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); tarpuose intervalas yra **tolygus**. Ta pati komanda kaip programėlės zoom juostos (cmd 9). Objektyvas keičiasi tolygiai, o ne šokteli — eilutė žemiau rodo reikšmę, **nuskaitytą atgal iš kameros**, skaitomą tol, kol ji nusistovi. Už intervalo esančias reikšmes kamera **ignoruoja**, o ne apriboja — todėl slankiklis ten ir baigiasi. |
| **Zoom 1×** (**Zoom 4,5×** su tele objektyvu) | atgal į mastelio intervalo pradžią — reikšmė, į kurią pati kamera grįžta pakeitus režimą. |
| **Skaityti kampus** | nuskaito esamą padėtį atgal iš kameros. |
| **Centras (0°/0°/0°)** | nustato į vidurinę padėtį. |
| **Pažadinti galvutę** | pažadina miegančią galvutę. Mieganti galvutė **ignoruoja padėties komandas** ir praneša nesąmones — pirmiausia pažadinkite, tada skaitykite. |
| **Judinti galvutą tiesiogiai, kol laikomas slankiklis** | galvutė seka, kol tempiate (maks. ~20 komandų/s); be varnelės ji juda tik atleidus. |

Pasukimas (rotacija) šiame įrenginyje **neturi funkcijos**.

### Žurnalas

Kiekvienas veiksmas ir kiekvienas tarnybos atsakymas, įskaitant Wi-Fi automatiką. **Išvalyti** išvalo sritį,
**Slinkti automatiškai** palaiko naujausią eilutę matomą.

### Versija, naujinimas, žurnalai, pašalinimas, pagalba

| Elementas | Poveikis |
|---|---|
| **Versija** | įdiegta laida (iš `VERSION` failo šalia EXE). |
| **Tikrinti naujinimus paleidžiant** / **Tikrinti dabar** | ieško naujausios laidos GitHub ir prireikus ją įdiegia (§12). |
| **Pagalba** | atidaro trumpą vadovą programėlėje: šeši žingsniai iki vaizdo, Wi-Fi pagalba, trikčių šalinimas — be to, mygtukus šiam vadovui kaip PDF ir aplankui, kuriame jis yra. Veikia be interneto, t. y. ir kameros WLAN. |
| **Eksportuoti žurnalus (ZIP)…** | surenka GUI žurnalą, nustatymus, kameros būseną, adapterio/tinklo duomenis ir tarnybos žurnalus į **vieną ZIP failą** — tai priedas palaikymo užklausai. |
| **Pašalinti…** | pašalina tarnybą ir virtualią kamerą; nustatymai `C:\ProgramData\LunaBridge` išsaugomi. |

---

## 6. Antra kamera (savas adapteris, sava tarnyba)

Kiekviena Luna Ultra gauna **savo Wi-Fi adapterį** ir **savą tarnybą**; abi kameros yra
`192.168.42.1`, jas atskiria tik adapteris (`ifIndex`).

1. Susiekite antrą kamerą su **antru** adapteriu (nustatymai, §4.1/§4.2).
2. Paleiskite **`Zweite-Kamera.cmd`** iš ZIP **kaip administratorius**.
   Jis prašo tik **adapterio indekso** (numatytasis `46` = `WLAN 4`) ir **antros
   kameros SSID** (Enter = išvesti iš išsaugotų Windows profilių). Taip sukuriama tarnyba
   **`LunaBridge 2`** su virtualia kamera `LunaBridge 2 Virtual Camera`.
3. Kliente viršuje perjunkite tarp kamerų (**Valdyti kamerą:**) — eilutė **Wi-Fi adapteris**
   rodo, kuri kamera naudoja kurį adapterį.

> Dvi kameros ant **vieno** adapterio neveikia: Windows gali būti tik viename tinkle per adapterį.
> Tada ryšys nutrūksta arba susiejimas niekur neveda.

Iš saugyklos (kūrimui) tai yra
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) su `-IfIndex` ir `-WlanSsid`.

---

## 7. Wi-Fi automatika ir nutrūkę ryšiai

Tarnyba valdo kameros ryšį — taip pat ir po kompiuterio perkrovimų.

**Paleidus tarnybą:**

1. Kameros Wi-Fi **jau prijungtas** → nieko daryti nereikia, žurnalas tai praneša
   („… jau buvo prisijungęs prie 'WLAN 3'.“).
2. Ji **neprijungta**, o SSID žinomas (`--wlan-ssid`, diegimo programos nustatytas susiejimo
   metu) → prisijungiama prie **išsaugoto Windows profilio** ir tarnyba laukia ryšio
   (numatytai iki 20 s, `--wlan-timeout-ms`).
3. SSID **nenustatytas** → tarnyba jį išveda iš išsaugotų Windows profilių. Jei išsaugoti
   **du** kameros tinklai, ji **nespėlioja** — žurnalas išvardija abu ir nurodo jungiklį:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Veikiant — automatika kartojasi:**

Prisijungimas paleidimo metu yra tik pirmas bandymas. **Kol neateina vaizdas**, tarnyba bando
dar kartą **kartą per minutę** (`--wlan-retry-sec`, numatytai `60`; `--no-wlan-retry` tai išjungia) — taigi
galite vėliau įjungti kamerą nieko nespausdami. Kol vaizdas veikia, tarnyba
nieko neprašo ir nieko nerašo.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Tik **pirmoji** paleidimo klaida rodo visą užuominą; pakartojimai nurodo tik
priežastį (šis vadovas nesikartoja kas minutę). Kai tik pavyks, žurnale atsiranda
prisijungimo eilutė — dabar vaizdas gali ateiti.

**Jei ryšys vėliau nutrūksta**, mygtukas **Prisijungti prie Wi-Fi** pagrindiniame lange jį atkuria —
be Windows Wi-Fi nustatymų. Tinklas turi būti **kartą prijungtas rankiniu būdu**: Windows
išsaugo profilį susiejant pirmą kartą, ir tik tokius profilius tarnyba gali prijungti.

**Pranešimai žurnale** (svarbiausieji — tiksliai taip, kaip rodoma lange):

| Pranešimas | Reikšmė / ką daryti |
|---|---|
| `WLAN: jungiamasi prie '<ssid>' per <Adresse> …` | prisijungiama. |
| `WLAN: '<ssid>' jau buvo prisijungęs prie <Adresse>.` | viskas gerai, nieko daryti nereikia. |
| `WLAN: '<ssid>' prisijungė prie <Adresse> (x,x s).` | prisijungta sėkmingai. |
| `WLAN neprisijungta: nėra išsaugoto Windows profilio '<ssid>'. Yra: … — vieną kartą prijunkite kamerą rankiniu būdu.` | kamera niekada nebuvo prijungta rankiniu būdu per šį adapterį (arba SSID parašytas neteisingai). Išvardyti tinklai turi priklausyti kamerai — kitaip pasirinkta netinkama Wi-Fi plokštė. |
| `WLAN neprisijungta: nerastas belaidis adapteris (sąsajos: …).` | adapterio nėra / jis išjungtas arba prijungtas prie kito kompiuterio. |
| `WLAN '<ssid>' neprisijungė per x s — ar kamera įjungta ir ryšio zonoje?` | kamera išjungta, už ryšio zonos arba jos prieigos taškas dar nepakeltas. |
| `WLAN: nenustatytas kameros SSID — nustatykite jį nustatymuose.` | susiekite (§4.2) arba įveskite SSID. |
| `WLAN ryšys nepavyko: <Grund>` | Windows atsisakė prisijungti (pvz., sugadintas profilis) — prijunkite tinklą rankiniu būdu, tada bandykite dar kartą. |

**Tarnyba** tą pačią automatiką praneša savo žurnale (`C:\ProgramData\LunaBridge\logs`,
su priešdėliu `[wlan ]`). Dvi iš tų eilučių svarbios nustatymui, nes jos atsiranda paleidimo
metu ir **nepasirodo** lange:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Further service lines: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatika **nepakeičia Windows nustatymų**: ji naudoja esamus profilius, bet
nekuria nė vieno. Po pirmojo susiejimo Windows Wi-Fi sąrašo nebereikia.
Išjunkite ją su `--no-wlan`.

---

## 8. Paleidimas be GUI (tarnyba rankiniu būdu)

Tarnyba yra įprasta Windows programa, ją galima paleisti tiesiogiai:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Pagrindiniai jungikliai:

| Jungiklis | Reikšmė |
|---|---|
| `--ip` | kameros adresas, numatytasis `192.168.42.1` |
| `--if-index` | **šios kameros Wi-Fi adapteris** — be jo dviejų kamerų neįmanoma atskirti. Tik atsarginis variantas: numeris gali pasikeisti po perkrovimo |
| `--if-guid` | **stabilus adapterio prisirišimas** — to paties adapterio sąsajos GUID (`Get-NetAdapter \| fl InterfaceGuid`). Viršija `--if-index`; jei adapterio nėra, taikomas indeksas |
| `--wlan-ssid` / `--wlan-profile` | prisijungti prie kameros tinklo (profilio) paleidimo metu |
| `--wlan-timeout-ms` (numatytai 20000) / `--no-wlan` | prisijungimo laukimo laikas / automatikos išjungimas |
| `--wlan-retry-sec` (numatytai 60) / `--no-wlan-retry` | kartoti prisijungimą veikiant / be kartojimo |
| `--ffmpeg` | kelias iki `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuali kamera |
| `--no-vcam` | tik srautas/dekodavimas, be virtualios kameros (diagnostika) |
| `--log <file>` | žurnalo failas |
| `--no-rewake` | išjungti galvutės pakartotinio pažadinimo automatiką (§11) |
| `--no-stall` / `--no-stall-wake` | strigimo stebėtojas išjungtas / be pažadinimo laiptelių (§9) |
| `--stall-rebuild <n>` | po n nepavykusių bandymų atkurti TCP sesiją (numatytai 6 ≈ 30 s, `0` = išjungta) |
| `--seconds <n>` | baigti po n sekundžių (0 = toliau veikti) — testams |

Be `--service` tas pats EXE veikia kaip konsolės procesas ir lieka valdomas GUI.

---

## 9. Ekranas ir tiesioginis vaizdas

* **Grąžinti ekraną** atlaisvina kameros ekraną, **Susigrąžinti vaizdą** jį susigrąžina.
* Paleidus tiesioginį vaizdą tarnyba siunčia komandą **118 `{1:5}`** (išskleisti galvutę) ir **niekada**
  118 `{1:1}` (programėlės „sulankstyti albumui“).
* **Jei galvutė vis tiek nusilenkia** (budėjimas, plokščias/pilkas vaizdas), tarnyba tai aptinka iš dekoduotų
  kadrų (`ParkedFrameDetector`) ir vėl pažadina galvutę — daugiausia vienas bandymas kas 15 s.
  Išjungiama su `--no-rewake`.
* **Jei vaizdas užstringa, o valdymo kanalas toliau atsako** (skaitiklis `frames=` faile
  `service.log` nebedidėja, `connected=True`, ir kamera patvirtina kiekvieną komandą), tiesioginis kelias
  užstrigęs **kameros viduje** — ne ringas, ne virtuali kamera, ne Wi-Fi. Tarnyba
  eskaluoja savarankiškai, po vieną žingsnį kas 5 s: `cmd 1`, nuo trečio bandymo taip pat žadinimo
  kopėčios (226/248/118), o nuo `--stall-rebuild` (numatyta: šeštas bandymas, t. y. maždaug po 30 s)
  **TCP sesija nutraukiama ir sukuriama iš naujo**. Tik nauja sesija atkuria tiesioginį kameros kelią
  (matuota 2026-12-01: šešių minučių strigtis baigėsi, kai tik buvo sukurta nauja sesija). Kiekvienas
  žingsnis registruojamas kaip `[stall]` eilutė (§14); išjungiama su `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Be to, kamera nusilenkia pagal savo **Auto Power Off** laikmatį, kai neveikia jokia sesija —
  nustatykite jį į *Never* įrenginyje, jei galvutė turi likti ištiesta.
* **Atviras patikros punktas:** ar kameros ekranas ir tiesioginis vaizdas įmanomi **vienu metu**.
  Nustatyta, kad kameros „Android“ programėlė gali abu iš karto; su LunaBridge tai nebuvo
  matuota. Kliento pastaba tai įvardija kaip **įrenginio savybę** („Kameros ekranas ir tiesioginis
  vaizdas įrenginyje vienas kitą išstumia — taip kamera sukonstruota, ir oficiali programėlė
  elgiasi taip pat.“) — kol kas pagrįsta tik **LunaBridge** išvada;
  teiginys apie patį įrenginį lieka atviras, kol jis nebus išmatuotas.

---

## 10. Įrašymas, Deep Tracking ir tiesioginė peržiūra

Šie trys valdikliai valdo **kamerą**, o ne kompiuterį. Jie eina per tarnybą (§5, „valdymo
kanalas“) — pačios kameros programėlės **nereikia**. Su dviem kameromis jie visada taikomi tai, kuri
pasirinkta viršuje: pasirinkite kamerą, spauskite **Prisijungti**, tada naudokitės mygtukais.

### Įrašymas

| Elementas | Poveikis |
|---|---|
| **Pradėti įrašymą** | pradeda įrašymą **kameroje**; tiesioginis vaizdas tęsiasi |
| **Stabdyti įrašymą** | jį baigia ir praneša failo vardą; failas lieka kameroje |
| **Įrašymas:** | būsenos eilutė su lempute: `parengta` (lemputė pilka), `Įrašoma: <name>, <n> s` (lemputė **raudona**), po sustabdymo `Įrašymas išsaugotas: <path>` (lemputė pilka) |

* **Įrašymas vyksta kameroje, su ten nustatytais parametrais** (raiška, kadrų dažnis,
  formatas). LunaBridge tesės „start“/„stop“ — programėlėje **nėra** jokių įrašymo nustatymų.
  Jei norite 4K ar kito kadrų dažnio, nustatykite tai kameroje.
* **Tiesioginis vaizdas ir įrašymas vienas kito neišstumia** (matuota 2026-12-04: nepakitusi ~30 fps
  įrašant, sesija išlieka). Vaizdas, einantis į OBS, tęsiasi.
* **Failas yra kameros atminties kortelėje, o ne kompiuteryje.** Rodomas kelias yra
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — jis sąmoningai neegzistuoja „Windows“ failų
  sistemoje. Norėdami jį gauti: prijunkite kamerą USB jungtimi arba naudokitės pačios kameros programėle.
* **Failo vardas atkeliauja kaip atskiras pranešimas**, maždaug tris sekundes **po** stabdymo komandos —
  o ne kaip jos atsakymas. Trumpam tuščia eilutė nėra klaida.
* Kai įrašymas nevyksta, stabdymas praneša `Įrašymas nevyksta (…)`; tada komanda
  nieko nedaro.

### Deep Tracking

| Elementas | Poveikis |
|---|---|
| **Pradėti Deep Tracking** | kaip **vienas kameros vairalazdės paspaudimas**: kamera pati suranda objektą ir jį seka |
| **Stabdyti Deep Tracking** | stabdo sekimą |
| **Deep Tracking:** | `off` arba `aktyvu <values>` su kameros praneštomis reikšmėmis (`x=0.43 y=0.32 w=0.11 h=0.25`, visos 0…1, vaizdo atžvilgiu) |

* **Aptikimas, o ne rankinis pasirinkimas.** Kamera objektą suranda objektų/veidų aptikimu.
  Stačiakampio braižymas ranka (taikinio pasirinkimas) yra kitas dalykas ir čia nenaudojamas.
* **Po sustabdymo kamera toliau aptinka** ir praneša stačiakampį — bet **objekto nebeseka**.
  Būsenos eilutė grįžta į `off`. Skaitant „ateina stačiakampis“ kaip „vyksta sekimas“
  sustabdytas sekimas suprantamas klaidingai.
* Iškart po prisijungimo paleidimas gali ateiti **per anksti**; kamera jį atmeta su priežastimi
  (`Sekimas neįsijungia (…)`). Tiesiog spauskite dar kartą.
* Sekamas stačiakampis nubrėžiamas kaip **raudonas rėmelis** tiesioginėje peržiūroje (žemiau) — tik kol sekimas
  vyksta.

### Tiesioginė peržiūra programėlėje

* **Rodyti peržiūrą** rodo kameros vaizdą **lango viduje** (apie 230 px aukščio) — kad patikrintumėte
  kadravimą, fokusą ir sekimą nepersijungdami į OBS.
* Peržiūra skaito **tą pačią vaizdo atmintį, kurią užpildo virtuali kamera**; ji **neatlieka antros vaizdo
  užklausos** kamerai (kamera antrą užklausą atmestų). Todėl transliacija, peržiūra
  ir įrašymas veikia vienu metu.
* Jei rodoma `vaizdo atminties iš tarnybos dar nėra`, vaizdas dar nesukurtas — peržiūra ir
  transliacija ateina kartu. Vaizdas tik rodomas, **ne** išsaugomas ir niekur nesiunčiamas; tai, ką
  gauna OBS/Teams, yra ta pati kadrų seka.
* Tarnybos žurnalo eilutės lieka **vokiškos** net angliškoje programėlėje (`service.log`), pvz.,
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Gyvenimas su galvute

* Mieganti galvutė: pirmiausia spauskite **Pažadinti galvutę**, tada **Skaityti kampus** — **atgal nuskaityta reikšmė** yra
  įrodymas, o ne komandos atsakymas.
* Po ilgesnio neveiklumo laikotarpio kamera nusilenkia pati; tarnyba ją pažadina prie kito vaizdo (§9).
* Padėtys nurodomos laipsniais; pasiekiama: paslinkimas −180…+180° (užblokuotas sektorius −58…−120°),
  pakreipimas −60…+90°, pasukimas be funkcijos.

---

## 12. Naujinimas

* **Automatinis:** „Tikrinti naujinimus paleidžiant“ (numatyta) tikrina GitHub laidos puslapį. Jei yra
  naujesnė versija, ji atsisiunčiama, patikrinama jos **SHA256 kontrolinė suma**, archyvas išpakuojamas ir
  diegimo programa paleidžiama su UAC. Prieš tai LunaBridge sustabdoma, o po to vėl paleidžiama. Nustatymai
  `C:\ProgramData\LunaBridge` išsaugomi.
* **Rankinis:** atsisiųskite naują ZIP, išpakuokite, paleiskite `Install.cmd` — diegimo programa atpažįsta esamą
  įdiegimą ir išlaiko adapterio susiejimą (`--if-guid`, o `--if-index` kaip atsarginį variantą) ir Wi-Fi
  tikslą (`--wlan-ssid`). Jei esamas įdiegimas žino tik `--if-index`, diegimo programa
  iš jo išveda GUID, kol adapteris vis dar atsako tuo numeriu.
  Baitais identiški failai neliečiami, todėl naujinimas virš veikiančio įdiegimo veikia.
* **Kontrolinės sumos nesutapimas** → **nieko** neįdiegiama (apsauga nuo sugadintų atsisiuntimų). Atsisiųskite
  ZIP iš laidos puslapio dar kartą.

---

## 13. Pašalinimas

* **Pašalinti…** kliente (pašalina tarnybą ir virtualią kamerą) **arba**
* **`Uninstall.cmd`** iš išpakuoto ZIP **kaip administratorius** **arba**
* **Programos ir funkcijos** → *LunaBridge*.

Nustatymai, žurnalai ir išsaugotas kameros susiejimas yra `C:\ProgramData\LunaBridge` ir sąmoningai
išlaikomi — norėdami pašalinti visiškai, ištrinkite tą aplanką rankiniu būdu.

---

## 14. Žurnalai, diagnostika, pagalba

**`Diagnose.cmd`** (esančio ZIP) surenka kompiuterio būsenos ataskaitą („Windows“ versija, tarnybos,
adapteriai, virtuali kamera) ir įrašo ją šalia scenarijaus. **Eksportuoti žurnalus (ZIP)…** kliente
papildomai surenka GUI žurnalą, nustatymus, kameros būseną ir tarnybos žurnalus.

Kreipdamiesi pagalbos, pridėkite **vieną** eksporto ZIP ir nurodykite:

1. kuris žingsnis nepavyksta (įdiegimas / susiejimas / Wi-Fi / vaizdas / virtuali kamera),
2. kuri kameros versija (serijos numeris) ir kuris adapteris (eilutė `Wi-Fi adapteris`),
3. žurnalo pranešimą **pažodžiui** — dėl Wi-Fi problemų eilutę iš §7 (tarnyba registruoja vokiškai).

---

## 15. Trikčių šalinimas

| Simptomas | Tikėtina priežastis | Sprendimas |
|---|---|---|
| `Valdymo kanalas: neprisijungta` | tarnyba neveikia | **Paleisti tarnybą** (administratorius), tada **Prisijungti**. |
| Nėra vaizdo OBS/Teams | pasirinktas netinkamas įrenginys arba tarnyba sustabdyta | patikrinkite įrenginių sąrašą (§1), **Paleisti vaizdą iš naujo**. |
| Vaizdas lieka juodas, galvutė sulenkta | kamera budėjimo režime | **Pažadinti galvutę**, nustatykite `Auto Power Off` į *Never*. |
| Susiejimas nieko neranda | kamera išjungta / BLE užimtas / neteisingas pavadinimas | įjunkite kamerą, išvalykite BLE pavadinimą, **Pradėti susiejimą** iš naujo. |
| Susiejimas pavyksta, bet nėra vaizdo | kameros tinklas neprisijungęs | spauskite **Prisijungti prie Wi-Fi**, patikrinkite žurnalo eilutes §7. |
| Wi-Fi nutrūksta po budėjimo | adapterio energijos taupymas | Įrenginių tvarkyklė → **Maitinimo valdymas**: nuimkite „Leisti kompiuteriui išjungti šį įrenginį“. |
| Dingo internetas, kai veikia kamera | kamera vieninteliame Wi-Fi adapteryje | naudokite **antrą adapterį** (§2). |
| Antra kamera neduoda vaizdo | tas pats adapteris, tas pats ringas | savas adapteris + sava tarnyba (§6). |
| Po naujinimo trūksta virtualios kameros | filtras neužregistruotas | paleiskite `Install.cmd` dar kartą (administratorius). |
| Vaizdas iškreiptas, kelis kartus padvigubintas, pilkas (OBS/Teams/Zoom) | kameros srautas ir ringas buvo skirtingų dydžių — filtras sukurtas fiksuotam 1280×720 | **Įdiekite naujinimą** (§12): nuo 1.1.7 tarnyba keičia srauto mastelį pagal ringo dydį (iki 1.1.8 ištempiama — žr. kitą eilutę). Jei ringas vis tiek nesutampa, filtras rodo **juodą** vaizdą vietoj paslinkto ir `service.log` nurodo abu dydžius („WARNUNG: Ring liefert …“) — eksportuokite žurnalus (§14). |
| Vaizdas užstringa, valdymo kanalas atsako, `frames=` faile `service.log` nebedidėja | kamera šioje sesijoje neduoda vaizdo — jos tiesioginis kelias užstrigęs (ne Wi-Fi, ringo ar filtro problema) | Nuo **1.1.8** tarnyba palaukia apie 30 s ir pati atkuria TCP sesiją (§9); prieš tai **Paleisti vaizdą iš naujo** arba paleiskite tarnybą iš naujo. Pėdsakas: `[stall]` eilutės žurnale (§14). |
| Vaizdas ištemptas į šonus ar suspaustas vertikaliai (neteisingas kraštinių santykis OBS/Teams/Zoom) | kamera netransliuoja 16:9 (pvz., 4:3 arba statmenas), o ringas ir filtras fiksuoti ties 1280×720. Iki **1.1.8** ffmpeg **ištempdavo** srautą iki 1280×720 | **Įdiekite 1.1.10** (§12): tarnyba keičia mastelį išlaikydama kraštinių santykį, o likusią dalį užpildo **juodomis juostomis** — tada vaizdas taisyklingas, su juoda spalva šonuose (arba viršuje/apačioje). Pėdsakas: `[stat ] Hinweis: Kamera streamt WxH …` faile `service.log` (§14). |
| Niekas neaišku | — | **Eksportuoti žurnalus (ZIP)…** ir §14. |

---

## 16. Failai pakete

| Failas | Paskirtis |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | įdiegti / pašalinti (administratorius) |
| `Install-LunaBridge.ps1` | diegimo programa, kurią kviečia `Install.cmd` |
| `Zweite-Kamera.cmd` | sukurti antrą tarnybą antrai kamerai |
| `install-lunabridge2.ps1` | už to slypintis scenarijus (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | kompiuterio būsenos ataskaita |
| `Set-LunaBridgeQuality.ps1` | pakeisti tarnybos vaizdo kokybę (vėliavėlės + paleidimas iš naujo); taip pat tai, ką kviečia programėlės mygtukas **Taikyti** (§18) |
| `VERSION` | paketo versija (klientas ją taip pat rodo) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | šis vadovas kaip PDF |
| `README-INSTALL.md` / `.en.md` | trumpas diegimo vadovas |
| `THIRD-PARTY.md` / `.en.md` | pridėtų trečiųjų šalių komponentų licencijos |
| `payload\` | programos, ffmpeg, virtuali kamera; `payload\client\help\` saugo PDF failus, kuriuos atidaro mygtukas Pagalba |
| `payload\checksums.sha256` | visų paketo failų kontrolinės sumos (diegimo programa pagal jas tikrina) |

## 17. NDI išvestis (OBS, vMix, DistroAV)

Kiekviena tarnyba papildomai skelbia savo vaizdą tinkle kaip **NDI šaltinį** — jokios papildomos
programinės įrangos, jokio antro srauto iš kameros. Šaltinis vadinamas

    MACHINENAME (LunaBridge)        kamera 1
    MACHINENAME (LunaBridge 2)      kamera 2

Vardas prieš skliaustus yra „Windows“ kompiuterio vardas; jis ateina iš NDI runtime, o ne iš
LunaBridge. Būtent šią tikslią eilutę renkatės OBS (DistroAV/NDI) arba vMix.

**Kaina:** jokios, kol niekas nežiūri. Kai neprijungtas nė vienas imtuvas, tarnyba nenukopijuoja nė vieno
kadro ir nieko nesiunčia; ringas nuskaitomas tik tada, kai prisijungia imtuvas. Stebėkite **NDI:** eilutę
pagrindiniame lange:

| Rodmuo | Reikšmė |
|---|---|
| `aktyvu (1 receiver)` | prijungtas imtuvas, kadrai eina |
| `aktyvu (waiting for receivers)` | šaltinis paskelbtas, niekas nežiūri |
| `off` | NDI išvestis išjungta (`--no-ndi`) |
| `runtime not found` | šiame kompiuteryje trūksta NDI runtime (nemokama iš ndi.video) |
| `nežinoma` | tarnyba senesnė už šią funkciją |

**Sąlyga:** nemokama NDI runtime (NDI 5 arba 6, „NDI Runtime“ iš ndi.video) kompiuteryje, kuriame
veikia tarnyba. Be jos LunaBridge veikia nepakitusiai — tik NDI eilutė praneša
`runtime not found`. Kol taip yra, pagrindiniame lange šalia NDI eilutės rodomas mygtukas **Atsisiųsti NDI runtime**
; jis atidaro oficialų atsisiuntimo puslapį (ndi.video). NDI Tools apima runtime
ir yra nemokami. NDI imtuvai turi ieškoti įprastame LAN/WLAN — o ne pačios kameros izoliuotame
AP potinkyje `192.168.42.0/24`.

**Išjungimas arba pervadinimas** — kaip ir virtualios kameros vardas, įdiegimo metu nustatomas parametras:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # no NDI source
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # different source name
```

Be argumentų NDI yra **on** ir turi virtualios kameros vardą (`--vcam-name`), t. y.
`LunaBridge` arba `LunaBridge 2`. Nustatymas gyvena tarnybos registracijoje; norint jį pakeisti vėliau,
reikia vėl paleisti diegimo scenarijų kaip administratoriui.

**Dvi kameros, du šaltiniai:** 1 kamera ir 2 kamera veikia kaip atskiros tarnybos su atskirais ringais
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — todėl OBS atsiranda du nepriklausomi NDI įrenginiai,
kiekvieną kurių galima fiksuoti atskirai.

## 18. Vaizdo kokybė (mastelis, GPU, ryškinimas)

Kamera siunčia **720p per Wi-Fi**. Tarnyba dekoduoja HEVC ir deda NV12 kadrus į bendrą
ringą, iš kurio skaito virtuali kamera, peržiūra ir NDI. *Kaip* ji tai daro, yra tarnybos
nustatymas: numatytasis tiksliai atitinka ankstesnį elgesį, o paprašius ji keičia mastelį su Lanczos,
dekoduoja GPU ir ryškina adaptyviai pagal kontrastą.

| Jungiklis | Reikšmės | Numatyta |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= senas elgesys) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | skelbiamas dydis (ringas, virtuali kamera, NDI) | `1280` / `720` |

**Apvertimas ir atspindys (`--flip`, `--mirror`).** `--flip on` pasuka vaizdą 180° — skirtas
kameroms, pakabintoms aukštyn kojomis ant santvaros ar strėlės. Tai tikras pasukimas, o ne ašies atspindys:
tarnyba apskaičiuoja `hflip,vflip`. `--mirror on` atspindi horizontaliai (`hflip`), skirtas
teleprompterio ir veidrodinėms sąrankoms. Abu veikia **prieš** bendrą ringą, todėl apskaičiuojami vieną kartą ir
tada iškart tinka virtualiai kamerai, NDI ir peržiūrai vienu metu — o ne tris kartus.

Programėlėje du jungikliai yra po **Paslaugos ir ryšys → Vaizdo geometrija** („Pasukti 180° (montavimas virš galvos arba ant strėlės)“ ir
„Atspindėti horizontaliai“), o mygtukas **Taikyti geometriją** yra iškart po jais. Kaip ir mastelis bei
ryškinimas, jie priklauso tarnybos registracijai, bet turi savo mygtuką: **Taikyti
geometriją** įrašo **tik** `--flip`/`--mirror` ir paleidžia tarnybą iš naujo (UAC) — dydis, didinimas ir
ryškinimas lieka tokie, kokie yra, nes scenarijus perima jungiklius, kurie nenurodyti, iš
esamos registracijos. Mygtukas **Taikyti** aukščiau esančiame kokybės bloke įrašo geometriją kartu
su pasirinktu profiliu. Abu mygtukai paleidžia tarnybą iš naujo ir reikalauja administratoriaus teisių. Kol
veikiančios tarnybos geometrija nežinoma, jungikliai užrakinti — geriau jų neliesti
nei netyčia atšaukti esamą pasukimą.

**Paslinkimas/pakreipimas seka pasukimą.** Esant pasuktam vaizdui programėlė automatiškai apverčia slankiklio ir Preset
kryptį, todėl „kairė“ tikrai eina į kairę. Esant atspindėtam vaizdui horizontali ašis
apverčiama; esant 180° — abi ašys. Tai apima slankiklius, rodyklių klavišus ir Preset — išsaugotas
Preset visada nukreipia į tą pačią vietą vaizde, kad ir kokia geometrija veiktų.

**Praktinė pastaba dėl `--hwdec cuda`:** naudojant aparatinį dekodavimą, dekoduoti kadrai nukopijuojami atgal iš
VRAM į sistemos RAM (`hwdownload`), kol pasiekia bendrą ringą `LunaBridgeFrames` ir NDI. Silpname
iGPU dvi kameros, veikiančios su `--hwdec`, reiškia, kad šis nuskaitymas atliekamas du kartus per tą pačią PCIe magistralę — esant
720p30 grynai CPU dekodavimas (`off`) gali duoti mažesnį magistralės apkrovimą ir stabilesnį kadrų dažnį nei `--hwdec`.

**Keitimas programėlėje:** *Paslaugos ir ryšys → Paslaugos vaizdo kokybė* → pasirinkite profilį → **Taikyti**.
Sąrašas nustatomas pagal **tikrąją** būseną (žr. §5): jei politika *ir* dydis neatitinka jokio profilio, niekas
nepažymima iš anksto, o eilutė žemiau nurodo, ką tarnyba iš tikrųjų praneša. **Taikyti** reikia administratoriaus
teisių (UAC) ir paleidžia tarnybą iš naujo — vaizdas dingsta kelioms sekundėms. **Po to peržiūra,
virtuali kamera ir NDI patys perima naują vaizdo dydį** — programėlės nereikia
paleisti iš naujo; peržiūra pati atsistato į naują dydį. Kameros įrašas
Teams/OBS išlieka; virtuali kamera **ne**kuriama iš naujo, nes ją sukūrus iš naujo liktų
dubliuoti įrašai.

**Keitimas terminale** (tas pats scenarijus, kurį kviečia mygtukas):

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

Scenarijui reikia **administratoriaus teisių** (jis rašo į tarnybos registraciją). Jis keičia tik
kokybės vėliavėles; kameros vardas, Wi-Fi adapteris, NDI vardas ir visa kita registracijoje lieka
kaip buvę. Jis registruoja į `C:\ProgramData\LunaBridge\quality.log`.

**Įdiegimo arba naujinimo metu** `Install-LunaBridge.ps1` priima tuos pačius nustatymus (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`).
Naujinimas **be** tų jungiklių išlaiko tai, ką tarnyba jau turėjo — nustatymas išgyvena naujinimus,
o pašalinimas jį panaikina kartu su tarnyba.

**Dvi sąžiningos pastabos.** Didinimas neišgalvoja detalių: šaltinis lieka 720p, o laimėjimas yra *vienas* geras
mastelio keitimo žingsnis su Lanczos, o ne antras pigus Teams ar OBS viduje, be to, CAS ryškinimas
prieš švelnumą, kurį palieka Wi-Fi suspaudimas. 1440p/2160p padaro vaizdą didesnį, o ne
geresnį. Ir vėliavėlės **turi** atitikti ringo vaizdo dydį — todėl virtuali kamera nuskaito
dydį iš ringo antraštės ir skelbia būtent tai, ką sukuria tarnyba; ranka pakeistas dydis
be tarnybos paleidimo iš naujo duoda jums jokio vaizdo.

**Dvi kameros:** nustatymas priklauso *vienai* tarnybai. Kamerai 2 pasirinkite tarnybą `LunaBridge2`
(`-ServiceName LunaBridge2`) arba perjunkite kamerą programėlės kamerų sąraše — tada sąrašas
rodo tos kameros reikšmes.

---

## 19. Preset, Stream Deck/Companion ir Tally

### Preset (fiksuotos kameros padėtys)

Šeši lizdai kamerai. Kiekvienas lizdas yra mygtukas juostoje virš ašių: **kairysis paspaudimas nustato**,
**dešinysis paspaudimas** atidaro meniu (nustatyti, išsaugoti/perrašyti, pervadinti, ištrinti). Mygtukas **Dabartinę padėtį į lizdą…**
išsaugo dabartinę padėtį pasirinktame lizde.

Preset įsimena **paslinkimą, pakreipimą, zoom žingsnį ir objektyvą** (plataus kampo arba tele). Objektyvas nustatomas pirmiausia,
nes tele objektyvas pastumia visą mastelio intervalą — „6×“ su plataus kampo objektyvu po to yra kitas
vaizdo dydis. Zoom žingsnis taikomas tik tada, kai telpa į skelbiamo objektyvo intervalą;
kitu atveju zoom lieka toks, koks yra, o judesys vis tiek teisingas.

**Saugoma tai, kas išmatuota.** Išsaugodama programėlė nuskaito kampą atgal iš kameros
o ne ima slankiklio padėtį: slankiklis yra paskutinė *komanda*, o mieganti galvutė jos niekada
neįvykdė. Po rankinio judesio ant gimbalo nė vienas Preset nebeatitinka tikrojo kampo —
tada lizdo paryškinimas pats išnyksta, o ne šviečia toliau.

Preset priklauso **kamerai**, o ne sąrašui: jie saugomi pagal tarnybos pipe vardą.
Todėl dvi kameros turi atskirus rinkinius, o kameros pervadinimas sąsajoje jų nepražudo. Jie
gyvena `settings.json` šalia kitų nustatymų.

| Klavišas | Poveikis |
|---|---|
| `Ctrl+1` … `Ctrl+6` | nustatyti Preset 1–6 (taip pat skaitmeninė klaviatūra) |
| `Ctrl+R` | pradėti/stabdyti įrašymą |

Spartieji klavišai veikia tol, kol pagrindinis langas aktyvus — kad ir koks laukas pasirinktas.

### Vietinis valdymo Endpoint (Stream Deck, Companion)

Maža HTTP tarnyba **`127.0.0.1`** adresu, pagal numatytuosius nustatymus **off**. Įjunkite ją **Nustatymuose**
(„Vietinis valdymo Endpoint“, numatytasis prievadas **17823**). Ji klausosi tik loopback sąsajoje, todėl
nepasiekiama iš išorės; programa, atidaranti prievadą, tai daro tik aiškiai paprašius.

| Kreipinys | Poveikis |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | nustatyti Preset |
| `POST /api/recording/start` | pradėti įrašymą |
| `POST /api/recording/stop` | stabdyti įrašymą |
| `POST /api/recording/toggle` | perjungti įrašymą |
| `POST /api/tracking/toggle` | perjungti Deep Tracking |
| `POST /api/patrol/start` | pradėti sukiojimą (galutiniai taškai ir greitis iš nustatymų) |
| `POST /api/patrol/stop` | baigti sukiojimą (o ne pristabdyti — nuotolinio valdymo pultas neturi tęsimo mygtuko) |
| `POST /api/patrol/toggle` | perjungti sukiojimą |
| `POST /api/replay/save` | išsaugoti momentinio kartojimo buferį |
| `GET /api/status` | būsena kaip JSON |

Atsakymai yra JSON — taip pat ir klaidos, todėl `curl | jq` neužstringa ties HTML puslapiu. Nežinomas kelias duoda
`404`, neteisingas veiksmažodis `405` (`GET /api/recording/start` nieko neperjungia), Preset už 1–6
`400`. Būsena ateina iš to paties apklausimo, kurį rodo langas; komandos ją atnaujina iš karto, todėl
užklausa iškart po `POST` nepraneša ankstesnės būsenos. Laukai, kurių tarnyba nežino,
**praleidžiami** JSON faile, o ne pranešami kaip `0` — „nežinoma“ ir „0 %“ yra skirtingi
teiginiai.

```powershell
# look
curl.exe -s http://127.0.0.1:17823/api/status | jq

# recall preset 3, toggle recording
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrol on and off again
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

**Bitfocus Companion** pakanka *Generic HTTP* mygtuko su `POST` į
`http://127.0.0.1:17823/api/preset/3`; būsenos laukas skaito `GET /api/status` ir rodo
pvz., `Recording` arba `Tally`. **Pastaba:** `/api/replay/save` įrašo buferyje esančias sekundes kaip klipą
diske — tam **tarnyba** turi veikti su `--replay-seconds <seconds>`. Be buferio kreipinys
sąžiningai atsako `409` su priežastimi (`der Dienst läuft ohne Instant-Replay-Puffer`), o ne
praneša sėkmę; įrašytas kelias yra `Detail`. Žr. 24 skyrių.

### Įrašymo ir Tally indikacija

Peržiūros vaizde programėlė rodo, ką praneša kamera ir NDI imtuvas:

| Indikacija | Reikšmė |
|---|---|
| raudonas rėmelis + `REC` | kamera įrašo |
| žalias rėmelis + `PROGRAMA` | NDI imtuvas turi vaizdą eteryje (OBS DistroAV, vMix, TriCaster) |
| oranžinis rėmelis + `PERŽIŪRA` | NDI imtuvas rodo jį peržiūroje |

Tally ateina iš `NDIlib_send_get_tally`, esančio paslaugos NDI siuntėjuje, ir taip pat rodomas
`GET /api/status` (laukas `Tally`). Jei NDI vykdymo aplinka neįdiegta arba paslauga nieko nepraneša
apie Tally, programėlė **nerodo** rėmelio: žalias rėmelis čia būtų teiginys, o „niekas neįrašo“ ir
„nežinau“ nėra tas pats.

---

## 20. Kameros techninės įrangos telemetrija (baterija, SD kortelė, temperatūra)

**Techninė įranga:** eilutė būsenos juostoje rodo, ką kamera praneša apie save — o ne tai, ką
LunaBridge daro prielaidą:

| Rodmuo | Šaltinis kameros viduje |
|---|---|
| `baterija 99 %` | pranešimas 8195/8196 (`BatteryInfo.level`); be skalės lauko reikšmė jau yra procentinė |
| `iš tinklo` | `power_type = ADAPTER_` tame pačiame pranešime — tai maitinimas iš tinklo |
| `baterija 31 °C` | `BatteryInfo.temperature`, jei kamera jį siunčia |
| `SD laisva 100 GB iš 128 GB` | atsakymas į `cmd 166` (`GetStorageResp`) arba pranešimas 8198 |
| `nėra SD kortelės`, `SD kortelė pilna`, `SD kortelė nesuformatuota`, … | `card_state` iš to paties atsakymo |
| `galima įrašyti 1:30` | pranešimas 8225 (`StorageEncRemainInfo.record_time`, 1 laukas) |
| `kamera 38 °C` | pranešimas 8214 (`TempState.value`), su `karšta!`, kai `HIGH`/`HIGH_SHUTDOWN` |

**Ko sąmoningai nerodoma.** Jei kamera dar nepranešė, eilutė skamba taip:
`kol kas nėra kameros pranešimo` — o ne 0. Skirtumas svarbus: praneštas 0 % baterijos reiškia „beveik
nebeveikia“, o trūkstamas pranešimas reiškia „nežinau“. Rodinys, kuris abu sutapatina, nutrauktų
vis dar vykstantį įrašymą. Dėl tos pačios priežasties `GET /api/status` nežinomus laukus **visai
praleidžia**, o ne siunčia juos kaip 0 ar tuščią reikšmę.

**Spalva.** Eilutė pasidaro **oranžinė**, kai baterija nukrenta žemiau 15 %, kai kortelėje liko mažiau
nei 5 % laisvos vietos, kai kortelės būsena neleidžia įrašyti arba kai temperatūra praneša `HIGH`.
Oranžinė yra įspėjimas; pats įrašymas yra **raudonas** (žr. §19). Valdymo scenarijus tas pačias
reikšmes gali nuskaityti iš `/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`,
`SdTotalBytes`, `SdRemainingSeconds`, `Temperature`).

**Kodėl kortelės lygis užklausiamas periodiškai.** Baterija ateina pati (8195); kortelės lygis — ne.
Pranešimas 8198 suveikia tik pasikeitus (kortelė įdėta/išimta, formatavimas), o failas įrašymo metu
nuolat auga. Todėl paslauga, kol ryšys veikia, kas 30 sekundžių klausia `cmd 166`, taip reikšmė yra
ne senesnė nei pusė minutės.

**Patikros būsena.** Laukų numeriai ir enum reikšmės imti iš APK išpiltinio; dekoderis pririštas prie
baitas-tikslaus tikro baterijos pranešimo fiksavimo ir padengtas vienetiniais testais
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). **Rodomų** reikšmių palyginimas su veikiančia
kamera (baterija, kortelė, temperatūra) dar neatiktas — iki tol: eilutė rodo tik tai, kas buvo
pranešta, bet ar kamera iš tikrųjų siunčia kiekvieną reikšmę, nėra išmatuota.

## 21. Kameros Wi-Fi susiejimas tik su vienu adapteriu

Nustatymuose po **Wi-Fi adapteris** yra mygtukas **Susieti profilį tik su šiuo adapteriu**. Jis
įrašo kameros Windows Wi-Fi profilį į pasirinktą adapterį ir **pašalina jį iš visų kitų belaidžių
adapterių** — tai žingsnis, kurį kitaip tektų ranka įvesti per Windows Wi-Fi sąrašą: ieškoti SSID,
įvesti slaptažodį ir tikėtis, kad integruota plokštė nepirmoji ras kameros.

**Kodėl išvalymas ir yra esmė.** Profilis, įrašytas be `interface=`, siūlomas **visuose**
belaidžiuose adapteriuose. Tada Windows, kai tik kamera patenka į ryšio zoną, teikia pirmenybę
kameros prieigos taškui (192.168.42.x), o ne namų tinklui — interneto ryšys nutrūksta įrašymo
viduryje be jokios matomos priežasties. Kompiuteryje su trimis belaidžiais adapteriais (integruotu,
dviem USB) kameros profilis todėl atsiduria visuose trijuose, nors priklauso vienam. Tai įprastas
atvejis po pakeitimo.

**Iš kur imami SSID ir slaptažodis.** Iš **susiejimo** (§4). Be jo mygtukas neįrašo jokio profilio ir
tai pasako. LAN adapteris negali turėti Wi-Fi profilio; jei toks yra sąraše, mygtukas atsisako, užuot
sukėlęs netsh klaidą, kuri atrodytų kaip tikra problema.

**Žurnalo skaitymas.** Kiekviena eilutė turi rūšį ir rezultatą:

| Rūšis | reiškia |
|---|---|
| `Preflight` | patikrinta arba išvalyta **prieš** įrašymą (įskaitant seno profilio pakeitimą) |
| `OtherAdapter` | profilis pašalintas iš kito adapterio (arba: ten jo nebuvo) |
| `Import` | profilis įrašytas į pasirinktą adapterį — visiems naudotojams, kad paslauga galėtų prisijungti |
| `Verify` | profilių sąrašai **nuskaityti atgal** — sprendžia tik ši eilutė |

Paskutinės eilutės priežastis: `netsh wlan add profile` praneša „successful“ net tada, kai iš to
neišėjo nieko naudingo, o jo baigties kodas nepatikimas. Todėl `Import/Ok` nėra įrodymas. Atlikta
reiškia `Verify/Ok` tiksliniame adapteryje **ir** `Verify/Ok` visuose kituose.

**Profilio pakeitimas — ir kuo pagrindinio lango mygtukas elgiasi kitaip.** Nustatymų mygtukas
pakeičia esamą profilį; veikiantis kameros Wi-Fi trumpam nutrūksta. Pagrindimas: kameros slaptažodis
yra lemiamas, ankstesnio susiejimo profilis turi seną raktą ir nepavyksta su „cannot connect“, o
viskas atrodo sukonfigūruota. **Prijungti prie Wi-Fi** mygtukas pagrindiniame lange veikia kitaip: jis
sukuria **trūkstamą** profilį (ta pati seka, paskui vėl prisijungiama), bet **esamą** palieka ramybėje —
taip veikiantis ryšys nėra nutraukiamas vienu paspaudimu. Jis ką nors nustato tik tada, kai adapteris
yra tas, kuris **susietas nustatymuose**: tik tada SSID, adapteris ir adapterio GUID įrodomai priklauso
kartu. Antrai kamerai jos adapterį žino tik paslauga — ten nieko neįrašoma, o ne įrašomas pirmos
kameros profilis į netinkamą adapterį.

**Pasirinkimų sąrašas rodo tik tas plokštes, kurios gali turėti profilį.** Virtualūs `LAN-Verbindung*`
adapteriai, kuriuos Windows prideda prie kiekvienos Wi-Fi plokštės (Wi-Fi Direct), praneša esą
belaidžiai, bet sąraše jų nėra: profilis tokiame adapteryje niekada nebūna naudojamas. Sąraše lieka
tai, kas svarbu — integruota plokštė ir USB adapteriai.

**Ko mygtukas nedaro.** Jis neįdiegia jokios tvarkyklės, nepervardija jokio adapterio ir nepaliečia BLE
susiejimo. **Paslauga** pasirenka pasirinktą adapterį tik tada, kai **išsaugote** nustatymus (ji
prisiriša pagal `--if-guid`, žr. §8).

**Patikros būsena.** Seka testuojama su imituotu `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): tvarka, kitų adapterių išvalymas, pakeitimas
ir patikros žingsniai. Išmatuota realioje sąrankoje (2026-12-05, trys belaidžiai adapteriai): po
susiejimo 1 kamera (`WLAN 3`) turi būtent `Luna Ultra XXXXXX.OSC`, 2 kamera (`WLAN 4`) būtent
`Luna Ultra 9SVKRS.OSC`, o interneto plokštė (`WLAN 2`) **neturi** jokio Luna profilio; abi paslaugos
po to praneša `connected=True` esant 30 fps. Neišmatuotas lieka atvejis „pakeisk plokštę ir susiek
iš karto“ — ten įrodyta **tvarka**, o ne Windows elgsena importuojant į **ką tik prijungtą** USB
adapterį.

## 22. Įrašymų perkėlimas iš kameros atminties kortelės

**Įrašymai…** mygtukas pagrindinio lango antraštėje (šalia **Nustatymai**) atveria klipų naršyklę:
vaizdo įrašai, esantys kortelėje **kameros viduje** — juos apžiūrėkite ir perkelkite į kompiuterį,
neišimdami kortelės.

| Stulpelis | Šaltinis |
|---|---|
| `Failas` | `GET_FILE_LIST` (cmd 13) — **viena** eilutė vienam įrašymui, nors kortelėje yra du failai (žr. toliau) |
| `Įrašyta` | `GET_FILEINFO_LIST` (cmd 38); jei kamera tyli, imama iš kameros **failo vardo** — pažymima `(iš failo vardo)` |
| `Trukmė` | tik cmd 38 — kitaip `–`, niekada neatspėjama |
| `Dydis` | kameros failų tarnybos antraštės atsakymas, įrašomas po to, kai sąrašas parodytas |

**Sąrašas ateina per paslaugą; atsisiuntimas vyksta tiesiai į kamerą.** Kamera leidžia lygiai **vieną**
valdymo klientą: jei naršyklė prisijungtų antrą kartą, kamera nutrauktų veikiančią tiesioginę sesiją
(išmatuota 2026-12-06 — vaizdas žuvo). Todėl sąrašą gauna **paslauga** savo sesijoje (cmd 13/38 valdymo
kanalu); tik patys failai keliauja tiesiai į kamerą, per jos HTTP failų tarnybą (`192.168.42.1`). Ta
tarnyba taip pat palaiko baitų intervalus (Range).

**Du failai, vienas įrašymas.** Prie kiekvieno įrašymo kamera laiko `VID_*.mp4` ir jo mažos raiškos
kopiją `LRV_*.lrv` (telefono programėlės peržiūros medžiagą) — abiejų laiko žyma ta pati. Naršyklė
sujungia juos į **vieną** eilutę; rodomas ir atsisiunčiamas tikrasis failas `VID_*.mp4`.

**Kodėl dydžiui reikia apylankos.** Į `HEAD` atsakoma `405 Not Allowed` (nginx 1.24.0) — vien tik
antraštės dydžio užklausos ten nėra. Todėl siunčiama **vieno** baito užklausa
(`Range: bytes=0-0`); kamera atsako `206 Partial Content` su
`Content-Range: bytes 0-0/<total size>`. Turinys niekada neskaitomas — per tinklą keliauja tik
antraštės. Dydžiai imami **po** to, kai sąrašas jau parodytas (po šešis vienu metu), todėl kamera,
kuri nepraneša trukmės, nesulaiko sąrašo; be atsakymo dydis lieka `nežinoma`.

**Atsisiuntimas.** Pasirinkite tikslo aplanką (numatytasis: naudotojo aplankas „Videos“), tada
**Atsisiųsti visus…** arba **Atsisiųsti pasirinktus…**. Kai nieko nepasirinkta, **Atsisiųsti
pasirinktus…** atsisiunčia viską. Failai išsaugomi **vienas po kito** — kamera turėtų ir toliau
transliuoti, kol rašoma:

- Failas pirmiausia įrašomas į `<target>.part` ir pervardijamas tik po paskutinio baito. Todėl
  nutraukimas (dinkus kamerai) palieka akivaizdžiai **nebaigtą** `.part`, o niekada pusės MP4, kuris
  atrodo baigtas. **Atšaukti** padaro būtent tai — `.part` lieka kaip įrodymas.
- Jau užimtas vardas gauna priedą ` (1)`: atsisiuntimas niekada neperrašo esamo įrašymo.
- Kiekvienas failas pranešamas atskirai, niekada kaip paketas: sąrašo viduryje nepavykęs failas
  neprilyginamas sėkmei. Pabaigoje eilutė skamba taip: `x iš y išsaugota į <folder>` ir dar nurodomas
  nepavykusių skaičius.

**Kortelėje niekas nekeičiama.** Čia nėra nei trynimo, nei pervadinimo, nei perrašymo — tik skaitymas
ir atsisiuntimas.

**Patikros būsena.** Išmatuota su tikra kamera (2026-12-06, 1 kamera, tikra kortelė su 39 įrašymais):
`cmd 13` grąžina 78 įrašus (`VID_*.mp4` + `LRV_*.lrv` vienam įrašymui), `cmd 38` tyli — todėl data
imama iš failų vardų, o **trukmė** lieka atvira. Atsisiuntimas tuo pačiu keliu buvo atliktas tiesiogiai:
**53.4 MB**, baitas-tiksliai toks, kokį kamera paskelbė `Content-Range`. Padengta vienetiniais testais
(`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`, `LunaClipDownloadTests.cs`: grupavimas, vardo
sudarymas, vardo sutapimas, `.part` eiga) ir `LunaBridge.Probe` jungikliais `--filelist`, `--filesize`,
`--download`.

**Ko sąmoningai dar trūksta.** **Miniatiūros** iš plėtinio konvejerio **neįgyvendintos** — sąrašas
rodo vardą, datą, trukmę ir dydį, jokio kadro. Ir kol kamera neatsako į cmd 38, stulpelis `Trukmė`
lieka tuščias; tai kameros savybė, o ne praleidimas.

---

## 23. Sukiojimas ir sekimo poslinkis

Du vaizdo elementai, kurie priklauso kartu: kamera turėtų **judėti pati** (paslinkti pirmyn ir atgal
tarp dviejų padėčių) — o kol ji seka asmenį, tas asmuo turėtų būti **ne visai centre**, o tinkamai
sukomponuotas kadre. Abu yra pagrindinio lango **Kamera** skirtuke (asistento išdėstyme — po
*Daugiau*).

### Sukiojimas („tolygus sukiojimas“)

Dvi išsaugotos padėtys, pirmyn ir atgal tarp jų — lėtai ir tolygiai, ne šuoliais. Galutiniai taškai
yra **Preset lizdai**: pasirinkite *Nuo* ir *iki* (1–6), be to `speed` laipsniais per sekundę ir
`dwell per end` sekundėmis. **Pradėti sukiojimą** pradeda, **Stabdyti sukiojimą** jį užbaigia.

| Laukas | Intervalas | Numatytasis |
|---|---|---|
| Greitis | 0.5 … 60 °/s (žemiau – stovi vietoje, aukščiau – šuolis) | 6 |
| Sustojimas kiekviename gale | 0 … 3600 s | 3 |

**Kodėl jis nevirpa.** Sukiojimas varo kameros **virtualią vairalazdę** (`cmd 226 MOVE` su `VirtualRC`
kroviniu, atleidžiamas tuščiu `VirtualRC`), o ne grandžia tikslinių kampų. Tikslinių taškų grandinė
kiekvienam žingsniui paleidžia naują įsibėgėjimą/sulėtėjimą ir atrodo kaip žingsninis variklis;
vairalazdės paspaudimas yra **greičio** komanda, ir galvutė juda tolygiai, kol paleidžiama. Sąveikos
greitis buvo išmatuotas įrenginyje (2026-12-07): vairalazdė 10 → **0.68 °/s**, vairalazdė 30 →
**2.05 °/s**, vairalazdė 60 → **4.13 °/s**, t. y. tiesiškai **0.0688 °/s vienai vairalazdės vienetai**.
Jei kamera atmeta vairavimo komandą, žurnalas tai pasako (`Sukiojimas: kamera atmetė vairavimo
komandą (<reason>) — sukiojimas vyksta, bet ne sklandžiai.`), o ne apsimeta, kad sukiojimas tolygus.

**Sustabdyti, o ne kovoti.** Bet koks rankinis galvutės pasukimas — **centravimas**, Preset nustatymas,
paslinkimo ašies slankiklio patraukimas — **sustabdo** sukiojimą, o ne du dalykai reguliuoja vienas
prieš kitą. Tas pats įvyksta, kai tik įsijungia **Deep Tracking**: tada galvutė reikalinga. Abiem
atvejais būsenos eilutė pasako, *kodėl* jis buvo sustabdytas („rankinis galvutės pasukimas“, „vyksta
Tracking“). Vienas paspaudimas ant **Stabdyti sukiojimą** tęsia toje pačioje vietoje, antras jį visam
laikui užbaigia.

**Kas neveikia.** Kol sukiojimas vyksta, galutiniai taškai, greitis ir sustojimas yra **užrakinti**
(juos keisti vykstant reikštų pusėje pakreipti veikiančią valdymo kilpą). *Nuo* ir *iki* negali būti
ta pati vieta, o tuščias lizdas pranešamas, o ne tyliai į jį nuvažiuojama. Sukiojimas priklauso
**kamerai** — jo nustatymas saugomas `settings.json` pagal paslaugos kanalo pavadinimą, o pakeitus
kanalą jis perimamas (ir sustabdo veikiantį sukiojimą).

### Sekimo poslinkis (komponavimas vykstant Deep Tracking)

Deep Tracking pats centreoja sekamą asmenį. Tačiau pagal trečdalių taisyklę asmuo turėtų stovėti
**šalia** centro. **Laikyti asmenį šioje vietoje** žymimasis langelis tai įjungia, `X` (dešinėn/kairėn)
ir `Y` (aukštyn/žemyn) slankikliai nustato vietą, o **Fiksuotos padėtys** siūlo tas pačias devynias
vietas kaip „Insta360“ programėlė.

**Vieta nustatoma vieną kartą; kamera ją laiko pati.** Pakeitimas **kartą** nusiunčia
`cmd 244 SET_PRESET_COMPOSITION` — komanda neša **tašką**, ant kurio turėtų sėdėti asmens centras
(kadro dalis, žr. toliau), kartu su programėlės **žymeklio** geometrija (`0.0591 × 0.1051`); nuo tada
seka pačios kameros valdymo kilpa. Kompiuteryje nebėra jokios uždaros kilpos: ankstesnė laida siuntė
mažus kampo žingsnius kas 250 ms, o tie taktai kamerai atrodė kaip naujas jos pačios valdiklio
paleidimas ir privertė vaizdą virpėti. Kamera niekada nepraneša komponavimo atgal (nėra `8318`
pranešimo), todėl sąsaja pati stebi `0x85` sekimo stačiakampį, ar vieta tikrai nusileido.

**Poslinkis yra kadro dalimis, o ne laipsniais.** `X = 0.15` reiškia „į dešinę 0.15 kadro pločio“ — ir
toks komponavimas išlieka toks pat, nesvarbu, ar esate su plačiakampiu objektyvu, ar ties 22× tele;
laipsniais ta pati reikšmė priartinus būtų visiškai kitas vaizdas. Slankikliai eina ±0.45 (esant 0.45
asmuo sėdi beveik prie pat krašto), o numatytoji reikšmė yra 0. **Fiksuotos padėtys** nustato
slankiklius į vieną iš devynių vietų; tada siunčiama lygiai tuo pačiu skaičiavimu kaip ir laisvas
tikslus derinimas.

| Fiksuota padėtis | x | y |
|---|---|---|
| Kairė | 0.267 | 0.447 |
| Centras | 0.470 | 0.447 |
| Dešinė | 0.674 | 0.447 |
| Viršuje kairėje | 0.267 | 0.224 |
| Viršus | 0.470 | 0.224 |
| Viršuje dešinėje | 0.674 | 0.224 |
| Apačioje kairėje | 0.267 | 0.671 |
| Apačia | 0.470 | 0.671 |
| Apačioje dešinėje | 0.674 | 0.671 |

(x į dešinę, y žemyn; tai programėlės devyni tinklelio taškai kadro dalimis.)

**Būsenos eilutė** po bloku pasako, kur vieta yra:

| Eilutė | Reikšmė |
|---|---|
| `Poslinkis išjungtas.` | žymimasis langelis atžymėtas. |
| `Nėra poslinkio — kamera centruoja pati.` | įjungta, bet X ir Y yra 0. |
| `Laukiama Deep Tracking (stačiakampis turi stovėti).` | įjungta, bet sekimo stačiakampio dar nėra. |
| `Nustatoma vieta …` | komanda kelyje. |
| `Laiko <spot> — kamera iš naujo sukomponavo (<n>× nustatyta).` | sekimo stačiakampis pasislinko į vietą. |
| `Nustatyta: <spot> (<n>×) — kamera dar pastebimai nesukomponavo iš naujo.` | išsiųsta, bet stačiakampis dar nepasislinko. |
| `Kamera nepatvirtino vietos — netrukus bus bandoma vėl (ne kilpos tempu, kad vaizdas nevirpėtų).` | nepavykęs nustatymas kartojamas su didėjančiomis pauzėmis (0.6 s, paskui iki 4 s), o ne kilpos taktu. |

**Išmatuota įrenginyje (2026-12-07).** Kai tikslas buvo `x 0.267 / y 0.447`, objekto stačiakampis
pasislinko iš `0.400 / 0.191` į `0.149 / 0.111` ir nusistovėjo su centru `0.295 / 0.454` — prašytoje
vietoje, per šimtąją kadro dalį. Viršutinė eilutė (`y 0.223`) atsiremia į kadro kraštą, kai asmens
stačiakampis aukštas: žymeklis jos nepasiekia, ir kamera jį prisega viršuje — tai pačios kameros
elgsena, o ne kliento klaida, ir būtent taip rodo ir programėlė. Kadangi kamera niekada nepraneša
komponavimo atgal (nėra `8318`), „priimta“ nėra „laikoma“, todėl sąsaja pati stebi sekimo stačiakampį
ir rašo „iš naujo sukomponavo“ arba „dar pastebimai nesukomponavo iš naujo“. O kairysis kraštas nėra
vieta: komandai reikia **centro** taško — nusiuntus asmens dydį vietoj žymeklio, atrodo, kad komanda
nieko nedaro.

### Per vietinį valdymo Endpoint

`POST /api/patrol/start`, `/api/patrol/stop` ir `/api/patrol/toggle` perjungia sukiojimą (§19).
`GET /api/status` jų būsena rodoma kaip laukai **`Patrol`** („Sukiojasi lizdas 1 ↔ lizdas 3 …“, nėra,
kai sukiojimas išjungtas) ir **`TrackingOffset`** („X +0.15 / Y 0“, nėra be veikiančio poslinkio) —
taigi valdymo pultas gali atskirti „išjungta“ nuo „paslauga nežino to lauko“.

### Patikros būsena

Abu padengti **vienetiniais testais** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): sukiojimo tiesumas ir laikas, posūkis ir sustojimas, priverstinė pauzė bei
poslinkio vietos skaičiavimas ir būsenų perėjimai.

**Išmatuota įrenginyje (2026-12-07).** Sukiojimo vairalazdės sąveika tiesinė, **0.0688 °/s vienai
vairalazdės vienetai** (vairalazdė 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), o poslinkis buvo išmatuotas
su tikru asmeniu: kai tikslas buvo `x 0.267 / y 0.447`, stačiakampis nusistovėjo su centru
`0.295 / 0.454`. Lieka atvira tai, kad tai pavieniai matavimai — ar tas pats galioja kiekvienam kadrui
ir kiekvienam asmeniui, yra kitas matavimo žingsnis, o ne baigtas rezultatas.

---

## 24. Momentinis pakartojimas kompiuteryje

Paskutinės kameros sekundės laikosi paslaugos atmintyje ir vienu mygtuko paspaudimu gali būti
įrašytos į diską kaip klipas — neliečiant kameros ir nenutraukiant įrašymo.

### Įjungimas

Buferis **numatytai išjungtas** (jis kainuoja atmintį; kas jo nereikia, neturėtų už jį mokėti).
Paslauga jį įjungia dviem jungikliais:

| Jungiklis | Reikšmė |
|---|---|
| `--replay-seconds <n>` | lango ilgis sekundėmis; `0` (numatytoji) reiškia **išjungta** |
| `--replay-dir <folder>` | tikslo aplankas; numatytasis yra `Clips` šalia paslaugos exe |

Buferyje laikomi **koduoti** vaizdo duomenys (HEVC), o ne iškoduoti kadrai: 30 sekundžių yra keli
megabaitai, o ne keli gigabaitai. Išsaugant tik perpakuojama, **nėra iš naujo koduojama** — klipas yra
baitas į baitą toks, kokį pateikė kamera.

### Išsaugojimas

Trys būdai padaryti tą patį:

* **Išsaugoti kartojimą** mygtukas programėlės *Įrašymo* bloke (rodomas, kai tik paslauga veikia su
  buferiu; be buferio blokas visai nerodomas).
* Spartusis klavišas **`Ctrl+Shift+R`** (vien tik `Ctrl+R` vis dar perjungia įrašymą).
* `POST /api/replay/save` per vietinį valdymo Endpoint (§19) — pvz., iš Stream Deck ar Companion.

Klipas visada prasideda **raktiniu kadru**, todėl jis dekoduojamas nuo pirmo kadro. Failo vardas neša
išsaugojimo momentą (`Replay_2026-12-06_11-04-33.mp4`) — būtent tai žmonės turi omenyje sakydami
„ką tik“. Buferis išsaugojimo metu **neišvalomas**: du pakartojimai vienas po kito yra įprastas
veiksmas, antrasis neturi išeiti tuščias.

Po mygtuku programėlė rodo, kiek šiuo metu yra buferyje (`28,4 s / 41,2 MB buferyje
(langas 30 s)`), paskutinio įrašyto klipo kelią — arba priežastį, kodėl paskutinis bandymas nepavyko
(pvz., „buferis tuščias“, iškart po paleidimo).

### Patikros būsena

Buferis ir perpakavimas padengti **vienetiniais testais**
(`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`): langas ir baitų riba, kirpimas ties raktiniu
kadru, trumpesnė užklausa ir klipas be raktinio kadro (tada jis taip ir pažymimas). Vienas testas varo
perpakavimą **su tikru ffmpeg** per testo failą ir patikrina failą atgal (ffprobe praneša HEVC
1280×720, visas dekodavimo paleidimas užbaigiamas).

**Joks pakartojimas dar nebuvo paleistas su tikra kamera** — tai kitas matavimo žingsnis.

---

## 25. Sąsaja, spalvų schema ir atkūrimas

### Trys išdėstymai

Klientą galima perdėstyti antraštėje po **Sąsaja** — **Asistentas**, **Cockpit** ir **Studija**. Visi
trys kviečia **tas pačias funkcijas**; skiriasi tik išdėstymas, o pasirinkimas įsimenamas.

| Išdėstymas | Ką rodo |
|---|---|
| **Asistentas** | trys dažniausi veiksmai priekyje — **Pradėti įrašymą** (paantraštė *į kameros kortelę* arba **Stabdyti įrašymą**, *vyksta — baigti čia*), **Išsaugoti paskutines sekundes** (*momentinis pakartojimas iš tiesioginio vaizdo*) ir **Sulyginti galvutę** (*centruoti, pažadinti ar nustatyti Preset*). Būsenos eilutė seka kamerą (`Tikrinama kamera …`, `Kamera <name> paruošta — vaizdas veikia <n> fps.`, `Kamera <name> prijungta — vaizdo dar laukiama.`, `Kamera <name> neprijungta — „Prijungti Wi-Fi“ yra po „Daugiau“.`). Visa kita yra po išskleidėju **Daugiau — galvutė, Preset, vaizdo kelias, ryšys, diagnostika**. |
| **Cockpit** | visa lenta — turinys už skirtukų **Kamera**, **Vaizdas**, **Diagnostika** ir **Žurnalas**. Tai §5 aprašytas išdėstymas. |
| **Studija** | valdymas kairėje, didelis tiesioginis vaizdas dešinėje. |

### Spalvų schema

**Spalvų schemos** perjungiklis yra antraštėje (patarimas `Perjungti spalvų schemą (dabartinė: …)`) ir
cikliškai perjungia **Kaip Windows**, **Šviesi** ir **Tamsi**. Tamsioje schemoje Windows **pavadinimų
juostos** nudažomos kartu su langu — kitaip virš tamsaus lango liktų šviesi juosta. Tema pritaikoma
prieš nubraižant pirmą langą, todėl paleidžiant niekas neblyksi balta.

### Kiekvieno lango atkūrimas

Kiekvienas nustatymų langas turi **Atkurti** mygtuką. Jis grąžina **to lango laukus** į numatytąsias
reikšmes — ir nieko daugiau. Pirmiausia jis klausia: *„Grąžinti visus šio lango laukus į numatytąsias
reikšmes? Susiejimas su kamera išlieka.“* Kameros susiejimas yra **išlaikomas** (Wi-Fi raktas,
susieta kamera, pasirinktas adapteris), ir **niekas neįrašoma, kol nepaspaudžiate Išsaugoti** — tada
žurnale rašoma *„Laukai grąžinti į numatytąsias reikšmes — dar neišsaugota.“* Netyčinį atkūrimą vis
dar galima atmesti užveriant langą neišsaugojus.

Apie pagrindinį langą žr. §5; apie sukiojimą ir sekimo komponavimą žr. §23.

---

LunaBridge yra nepriklausomas projektas, nesusijęs su Insta360 (Arashi Vision Inc.).
„Insta360“ ir „Luna“ yra Arashi Vision Inc. prekių ženklai, čia naudojami tik identifikavimui.
Licencija: Apache-2.0.
