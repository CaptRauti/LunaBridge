# LunaBridge — Lietotāja rokasgrāmata

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [**Latviešu**](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Izvēlieties kādu no sešiem iebūvētajiem attēla stiliem vai importējiet .cube failu. Pielāgojiet efekta intensitāti (0–100 %) virtuālās kameras un NDI izvadei.

Izvēlieties stilu, izslēdziet salīdzināšanu un noklikšķiniet uz “Apply to virtual camera and NDI”. Lai rediģētu stilu, noklikšķiniet uz “Disable output and edit”. Ja stilu neizslēgsiet agrāk, tas tiks lietots izvades attēlam līdz pakalpojuma restartēšanai. Attēla pārraudzības rīki ir redzami tikai priekšskatījumā.

Šī rokasgrāmata aptver **visu ceļu no instalācijas līdz darbojošam attēlam**: kameras sapārošanu,
pievienošanos tās Wi-Fi, attēla padevi uz OBS/Teams, galvas kustību, otru kameru,
automātisko atjaunināšanu, problēmu novēršanu un atinstalēšanu. Tā attiecas uz LunaBridge **1.1.5** un jaunākām versijām.

* Drukājama kopija: `User-Manual.pdf` (ir iekļauta ZIP arhīvā blakus šim failam)
* Īsa instalācijas pamācība: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arhitektūra un fāzes statuss: [`README.md`](../README.md)

---

## 1. Kas ir LunaBridge

**Insta360 Luna Ultra** raida savu tiešraides attēlu kā HEVC straumi pa savu **pašas Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge saņem šo straumi **otrā Wi-Fi adapterī**,
atkodē to uz GPU un publicē kā **virtuālo kameru**.

| Kameras ceļš | Programmām rādītais nosaukums | paredzēts |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, vecākas Win32 programmas |

Abi ceļi rāda to pašu attēlu. Izvēlieties to ierīci, ko programma piedāvā.

Iesaistītas divas programmas:

* **Windows pakalpojums** (`lunabridge-service.exe`) — pastāvīgi pārvalda kameras savienojumu. Darbojas bez
  pierakstīta lietotāja un startē automātiski sistēmas palaišanas laikā.
* **Vadības GUI** (`LunaBridge.Client`) — statuss, sapārošana, galvas slīdņi, žurnāli, atjauninājumi. Logu drīkst
  aizvērt jebkurā brīdī — **attēls paliek**, jo pakalpojums turpina darboties.

---

## 2. Prasības

| | |
|---|---|
| OS | Windows 10 **2004 vai jaunāka** (būvējums 19041) vai Windows 11, 64 bitu |
| Disks | ~1 GB brīvs uz `C:` (programma, ffmpeg, runtime) |
| Tiesības | **Administratora tiesības tikai instalācijai** (pakalpojums + virtuālā kamera) |
| Wi-Fi | **divi** Wi-Fi adapteri — skatīt piezīmi zemāk |
| .NET | **nav nepieciešams** — programmas piegādā savu runtime |

> **Svarīgi: viens Wi-Fi adapteris katrai kamerai.** LunaBridge piesaistās pie **viena** adaptera (`--if-guid`,
> ar `--if-index` kā rezerves variantu) un pastāvīgi uztur savienojumu ar kameras piekļuves punktu. Izmantojiet
> **otru** adapteri (USB Wi-Fi adapteri) un atstājiet to tikai kamerai. Ja sapārojat kameru pa vienīgo
> datora Wi-Fi adapteri, tas zaudē internetu — Windows nevar vienlaikus atrasties mājas/biroja tīklā
> un kameras tīklā.
>
> **Piesaiste seko adaptera saskarnes GUID, nevis tā numuram.** Windows katrā palaišanā piešķir numuru
> (`--if-index`) no jauna — pēc pārstartēšanas, draivera pārinstalēšanas vai USB adaptera atkārtotas
> pievienošanas tam pašam adapterim pēkšņi var būt cits numurs, un pakalpojums to vairs neatrod
> („kein Adapter mit ifIndex …", attēls paliek melns). GUID nemainās. Tāpēc instalētājs ieraksta
> pakalpojumā abus; vecāka instalācija, kas zina tikai `--if-index`, tiek automātiski atjaunināta
> nākamajā palaišanā.

---

## 3. Instalācija

1. Lejupielādējiet `LunaBridge-<version>-win-x64.zip` no
   [laidienu lapas](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Izpakojiet **pastāvīgā** mapē, piem., `C:\Tools\LunaBridge-1.1.5`
   (nevis `Temp` — tur norāda atinstalēšanas informācija).
3. Veiciet dubultklikšķi uz **`Install.cmd`** un apstipriniet **UAC** pieprasījumu.

Instalētājs pārbauda pakotni (SHA256), kopē failus uz `C:\ProgramData\LunaBridge`
(apakšmapes `app`, `client`, `bin`; tur atrodas arī iestatījumi un žurnāli), reģistrē Windows pakalpojumu
un virtuālo kameru, kā arī izveido sākuma izvēlnes un darbvirsmas saīsnes. Parādās arī ieraksts
**Programmas un līdzekļi**. Otras atrašanās vietas nav: programma darbojas pilnībā no
`C:\ProgramData\LunaBridge`, un arī saīsnes norāda turp.

> **SmartScreen.** Binārie faili nav parakstīti (nav koda parakstīšanas sertifikāta). Windows pirmajā palaišanā
> ziņo „nezināms izdevējs" → **Papildu informācija → Palaist tik un tā**. Tas ir gaidīts.

Instalētājs ir divvalodīgs (vācu/angļu, atbilstoši Windows saskarnes valodai) un atkārtojams:
**atkārtota instalācija no ZIP arhīva ir atjaunināšanas ceļš** (skatīt §12).

---

## 4. Pirmā palaišana

Secība: **adapteris → sapārošana → savienojums → attēls**. Attēls parādās, tiklīdz savienojums ir izveidots.

### 4.1 Kameras Wi-Fi kartes izvēle

1. Ieslēdziet kameru (ar akumulatoru, nevis tikai uzlādes režīmā).
2. Palaidiet **LunaBridge Client** (sākuma izvēlnē) → **Iestatījumi…**
3. Blokā **„Wi-Fi adapteris kameras savienojumam"** izvēlieties **otro** adapteri.
   „Rādīt tikai bezvadu adapterus" paslēpj LAN/Bluetooth, „Pārlādēt" nolasa sarakstu no jauna.
4. **Saglabāt**. Galvenā loga rinda **Wi-Fi adapteris** tagad rāda izvēlēto adapteri kopā ar tā
   `ifIndex` — tas ir „šī kamera atrodas uz šī adaptera" kartējums.

Tā paša loga apakšā **Valoda** pārslēdz saskarni (vācu/angļu); izmaiņas stājas spēkā pēc loga atkārtotas
atvēršanas.

Bez izvēlētas Wi-Fi kartes nekas netiek savienots: statusa rinda paliek
„(nav atlasīts Wi-Fi adapteris — atvērt iestatījumus)".

### 4.2 Kameras sapārošana (Bluetooth LE)

**Iestatījumos**, blokā **„Kamera un sapārošana (Bluetooth LE)"**:

| Lauks/poga | Nozīme |
|---|---|
| **BLE nosaukums** | neobligāts. Kamera reklamē tikai sava sērijas numura beigu daļu, piem., `9SVKRS`. Atstājiet tukšu = tiek ņemta spēcīgākā ierīce ar servisu `BE80` un pārbaudīta pēc tās ierīces informācijas. |
| **Kameras SSID** | kameras Wi-Fi nosaukums, piem., `Luna Ultra 9SVKRS.OSC`. Tiek iestatīts sapārošanas laikā. |
| **Sākt sapārošanu** | atrod kameru pa BLE un nolasa no tās **SSID un Wi-Fi paroli**, saglabājot abus. |
| **Atcelt** | atceļ notiekošu sapārošanas mēģinājumu. |
| **Simulācija (bez kameras)** | testa palaišana bez radio — tikai problēmu novēršanai. |

**Kamera savā displejā lūdz apstiprinājumu — apstipriniet tur.** Sapārošanas žurnāls pēc tam rāda, piem.,
`Sapārots: … · S/N … · Wi-Fi „Luna Ultra …OSC" (parole nolasīta, 12 rakstzīmes)`. Parole tiek saglabāta
iestatījumos un **netiek** ierakstīta žurnālā.

### 4.3 Savienošana

1. Galvenajā logā nospiediet **Savienot** (notiek automātiski palaišanas laikā).
2. Ja kameras Wi-Fi vēl nav savienots, **pakalpojums pievienojas tam pats palaišanas laikā** (skatīt §7) —
   vai arī nospiediet **Savienot Wi-Fi**.
3. **Vadības kanāls: savienots (Pipe '…')** un **Attēls: darbojas … fps** apstiprina darbību.
4. OBS/Teams/Chrome izvēlieties virtuālo kameru (§1) — attēls ir klāt.

---

## 5. Galvenais logs

Logu var sakārtot trīs veidos, galvenē zem **Virsma** — **Palīgs**, **Kokpits** un **Studija**
(visi trīs piedāvā tās pašas funkcijas; §25 tos izskata). Blakus tam **krāsu shēmas** pārslēgs
cikliski maina **Kā Windows** / **Gaišs** / **Tumšs** un pārkrāso Windows virsrakstu joslas
kopā ar logu.

Pārējā šīs nodaļas daļa apraksta **Kokpita** izkārtojumu. Tā saturs atrodas aiz četrām cilnēm — cilnē
**Kamera** ir kameras vadīklas (statuss, attēls, ieraksts, izsekošana un galva), cilnē **Attēls** — attēla
iestatījumi (§18), cilnē **Diagnostika** — attēla un straumes stāvoklis, bet cilnē **Žurnāls** — žurnāls.
Pakalpojuma un savienojuma lauki atrodas atsevišķā sakļaujamā grupā
**zem cilnēm** (**Palīga** izkārtojumā viss, izņemot trīs lielās pogas, atrodas
sadaļā *Vairāk*).

### Palīga izkārtojums

**Palīgs** izvirza priekšplānā trīs biežākās darbības:

| Poga | Apakšvirsraksts |
|---|---|
| **Sākt ierakstīšanu** (vai **Apturēt ierakstīšanu**, kamēr tas notiek) | *kameras kartē* / *darbojas — apturēt šeit* |
| **Saglabāt pēdējās sekundes** | *tūlītējs atkārtojums no tiešraides attēla* |
| **Izlīdzināt galvu** | *centrēt, pamodināt vai izsaukt presetu* |

Virs tām statusa rinda seko kamerai — `Kamera tiek pārbaudīta …`, `Kamera <name> ir gatava — attēls
darbojas ar <n> fps.`, `Kamera <name> ir savienota — attēls vēl nav parādījies.` vai
`Kamera <name> nav savienota — „Savienot Wi-Fi" atrodas sadaļā „Vairāk".` Viss pārējais — galva, preseti,
attēla ceļš, savienojums, diagnostika un žurnāls — ir sakļauts izvēršamajā sadaļā
**Vairāk — galva, preseti, attēla ceļš, savienojums, diagnostika**. **Kokpits** ir izkārtojums, ko apraksta
pārējā šīs nodaļas daļa; **Studija** novieto vadību pa kreisi un lielu priekšskatījumu pa labi.

### Statuss

| Rinda | Nozīme |
|---|---|
| **Pakalpojums** | pakalpojuma stāvoklis: `Windows pakalpojums darbojas` / `Windows pakalpojums apturēts` / `Windows pakalpojums tiek palaists …` / `Windows pakalpojums tiek apturēts …` / `nav Windows pakalpojuma (izstrādes būvējums)` |
| **Vadības kanāls** | šī loga saite ar pakalpojumu: `savienots (Pipe '…')` vai `nav savienots — palaidiet pakalpojumu, tad noklikšķiniet uz „Savienot"` |
| **Attēls** | gredzena izmērs, kadru ātrums un ierakstītie kadri aktīvajā kameras ceļā (`Ring 3×720 · @ 30 fps · 1234 kadri ierakstīti`) |
| **Galvas leņķis** | pēdējā nolasītā galvas pozīcija (`roll 0,0° · pitch 0,0° · yaw 0,0°`); pirms pirmās „Nolasīt leņķus" tā rāda `(nav statusā — vaicāt ar „Lasīt leņķus")` |
| **Wi-Fi adapteris** | piesaistītais adapteris + `ifIndex` — pēc tā atšķir divas kameras; bez izvēles `(nav atlasīts Wi-Fi adapteris — atvērt iestatījumus)` |
| **Kamera** | sapārotā kamera (nosaukums/sērijas numurs) vai `(nav sapārots)` |
| **NDI** | NDI izvades stāvoklis: `aktīvs (1 receiver)` / `aktīvs (waiting for receivers)` / `off` / `runtime not found` / `nezināms`. Kamēr runtime trūkst, poga **Lejupielādēt NDI runtime** blakus rindai atver oficiālo lapu (ndi.video). Sīkāk: §17. |
| **Aparatūra** | ko ziņo **pati kamera**: `akumulators 99 % · SD brīvs 100 GB no 128 GB · var ierakstīt 1:30 · kamera 38 °C`. Tiek parādītas tikai ziņotās vērtības — ja kamera vēl neko nav nosūtījusi, tur ir rakstīts `vēl nav ziņojuma no kameras`, nevis 0. Rinda kļūst **oranža**, ja akumulators ir zem 15 %, karte ir gandrīz pilna vai sensora temperatūra ir augsta (ieraksts ir sarkans, brīdinājums ir oranžs — tos nedrīkst sajaukt). Tās pašas vērtības parādās `GET /api/status`, kamēr vietējais vadības endpoint ir ieslēgts. Sīkāk: §20. |
| **Attēla kvalitāte** | ko pakalpojums **patiesībā** aprēķina: `off` vai, piem., `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Karodziņi glabājas pakalpojuma reģistrācijā, un tos zina tikai pakalpojums — lietotne tos šeit tikai atspoguļo. Pārāk vecs pakalpojums, kas nezina šo lauku, ziņo `nezināms (vecāks serviss)`, nevis minētu rindu. Sīkāk: §18. |

### Attēls

* **Atgriezt displeju** — atdod kameras displeju atpakaļ; tiešraides skats tiek pauzēts.
* **Atgūt attēlu** — atgriež tiešraides skatu pēc displeja atdošanas.
* Piezīme logā: kameras displejs un tiešraides attēls pašreizējā
  LunaBridge būvējumā viens otru izslēdz. Vai **abi vienlaikus** ir iespējami, ir **atklāts pārbaudes punkts** šai projekta
  fāzei (kameras Android lietotne prot abus; LunaBridge tas vēl nav mērīts). Sīkāk: §9.

### Ieraksts un izsekošana

| Elements | Iedarbība |
|---|---|
| **Sākt ierakstu** / **Apturēt ierakstu** | ieraksts **kamerā** ar tur iestatītajām vērtībām — tiešraides attēls turpina darboties. Rinda **Ieraksts:** rāda `gatavs`, `ieraksts <name>, <n> s` (lampa sarkana) un pēc apstāšanas `Ieraksts saglabāts: <path>` — šis ceļš ir **kamerā**, nevis datorā. |
| **Sākt Deep Tracking** / **Apturēt Deep Tracking** | kā viens spiediens uz kameras kursorsviras: kamera pati meklē objektu un seko tam. Rinda **Deep Tracking:** rāda `off` vai `aktīvs <values>`. |

### Tiešraides priekšskatījums lietotnē

* **Rādīt priekšskatījumu** rāda kameras attēlu **logā** (tos pašus kadrus kā OBS, bet
  neko neizsūtot). Priekšskatījums nolasa to pašu attēla atmiņu, ko izmanto virtuālā kamera,
  tāpēc straume, priekšskatījums un ieraksts darbojas vienlaikus; izsekotais taisnstūris tiek uzzīmēts virsū
  sarkanā krāsā. Bez attēla tas rāda `vēl nav attēla atmiņas no pakalpojuma`.

Ieraksts, Deep Tracking un priekšskatījums sīkāk: §10.

### Pakalpojumi un savienojums (pakalpojums, savienojums, attēla kvalitāte, ģeometrija)

Šīs pogas un lauki atrodas **Kokpita** un **Studijas** izkārtojumos sakļaujamā grupā
**Pakalpojumi un savienojums — pakalpojums, savienojums, attēla kvalitāte, ģeometrija** zem cilnēm;
**Palīgā** tie atrodas sadaļā *Vairāk*. Blakus esošā cilne **Diagnostika** rāda attēla un straumes
stāvokli.

| Poga/lauks | Iedarbība |
|---|---|
| **Kameras IP** | noklusējums `192.168.42.1` — mainiet tikai tad, ja kamera atbild uz citu adresi. |
| **Savienot** | savieno šo logu ar darbojošos pakalpojumu (automātiski palaišanas laikā). |
| **Savienot Wi-Fi** | atgriež šīs kameras adapteri kameras Wi-Fi tīklā, neatverot Windows Wi-Fi iestatījumus (izmanto saglabāto Windows profilu). Pakalpojums to mēģina jau palaišanas laikā — poga ir paredzēta vēlāk pārrautam savienojumam. |
| **Palaist pakalpojumu** / **Apturēt pakalpojumu** | palaiž/aptur Windows pakalpojumu (palaišanai var būt nepieciešamas administratora tiesības). Ja tas jau darbojas, nekas nenotiek. |
| **Restartēt attēlu** | pirmā palīdzība, ja attēls sastingst. |
| **Apturēt attēlu** | tīri pārtrauc tiešraides pārraidi — kamera atgūst savu displeju. |
| **Servisa attēla kvalitāte** | nolaižamais saraksts ar gataviem profiliem (720p kā līdz šim, 1080p Lanczos, ar/bez CAS asināšanas, ar/bez GPU, 1440p) plus poga **Lietot**. Saraksts tiek iestatīts atbilstoši pakalpojuma **faktiskajam** stāvoklim: profils tiek iepriekš atlasīts tikai tad, ja konveijers *un* attēla izmērs precīzi atbilst profilam; citādi nekas netiek atlasīts, un rinda zemāk pasaka, ko pakalpojums ziņo — nepareizi iepriekš atlasīts profils būtu apgalvojums par iestatījumu, kas nedarbojas. **Lietot** pieprasa administratora tiesības (UAC), restartē pakalpojumu (attēls pazūd uz dažām sekundēm) un ir pieejama tikai **instalētajai** versijai. Sīkāk: §18. |

**Viena instance katrai kamerai.** Pakalpojums parasti darbojas automātiski fonā.

### Kameras galva

Velciet slīdni un atlaidiet — galva pārvietojas uz šo pozīciju. Slīdņi notur **pieprasītās**
vērtības, leņķu rinda virs tiem rāda **faktisko** stāvokli.

| Elements | Nozīme |
|---|---|
| **Panoramēšana** | −180° … +180°. 0° ir skats uz priekšu, ±180° — atpakaļ. Aptuveni starp −58° un −120° ir **bloķēts sektors** (atdurve); vērtības aiz tā (līdz −180°, kreisā aizmugure) ir sasniedzamas ar tiešu klikšķi. |
| **Slīpums** | −60° … +90°. Zem −60° galva atduras pret atdurvi, tāpēc slīdnis tur beidzas. |
| **Objektīvs** | **Platais** vai **Teleobjektīvs** — kurš ir uzstādīts. Teleobjektīvs pārbīda **visu** tālummaiņas logu: 4,5× … 22,5× nevis 1× … 15×. Slīdņa diapazons un atskaites punkti tam seko. Nolasījums paliek objektīva paša skalā; pakalpojums to pārveido kamerai (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), citādi kamera vērtību nepieņem. |
| **Tālummaiņa** | 1× … 15× ar plato objektīvu, 4,5× … 22,5× ar teleobjektīvu. Kamerai ir fiksēti soļu punkti (platais 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); starp tiem diapazons ir **nepārtraukts**. Tā pati komanda, ko izmanto lietotnes tālummaiņas josla (cmd 9). Objektīvs pārvietojas pakāpeniski, nevis lec — rinda zemāk rāda vērtību, kas **nolasīta atpakaļ no kameras**, lasot līdz tā nostabilizējas. Vērtības ārpus loga kamera **ignorē**, nevis ierobežo — tāpēc slīdnis tur beidzas. |
| **Tālummaiņa 1×** (**Tālummaiņa 4,5×** ar teleobjektīvu) | atpakaļ uz tālummaiņas loga sākumu — vērtība, uz kuru kamera pati atgriežas režīma maiņas laikā. |
| **Nolasīt leņķus** | nolasa pašreizējo pozīciju atpakaļ no kameras. |
| **Centrs (0°/0°/0°)** | pārvieto uz vidējo stāvokli. |
| **Pamodināt galvu** | pamodina guļošu galvu. Guļoša galva **ignorē pozīcijas komandas** un ziņo aplamas vērtības — vispirms pamodiniet, tad nolasiet. |
| **Kustina galvu tiešraidē, kamēr slīdnis tiek turēts** | galva seko, kamēr velkat (maks. ~20 komandas/s); bez atzīmes tā pārvietojas tikai tad, kad atlaižat. |

Roll (rotācija) šai ierīcei **nav funkcijas**.

### Žurnāls

Katra darbība un katra pakalpojuma atbilde, tostarp Wi-Fi automatizācija. **Notīrīt** notīra rūti,
**Automātiskā ritināšana** notur redzamu jaunāko rindu.

### Versija, atjauninājumi, žurnāli, atinstalēšana, palīdzība

| Elements | Iedarbība |
|---|---|
| **Versija** | instalētais būvējums (no `VERSION` faila blakus EXE). |
| **Pārbaudīt atjauninājumus palaišanas laikā** / **Pārbaudīt tagad** | meklē jaunāko būvējumu GitHub un pēc pieprasījuma to instalē (§12). |
| **Palīdzība** | atver īso pamācību lietotnē: seši soļi līdz attēlam, Wi-Fi palīdzība, problēmu novēršana — plus pogas šai rokasgrāmatai kā PDF un mapei, kur tā atrodas. Darbojas bez interneta, t.i., arī kameras WLAN. |
| **Eksportēt žurnālus (ZIP)…** | apkopo GUI žurnālu, iestatījumus, kameras statusu, adaptera/tīkla datus un pakalpojuma žurnālus **vienā ZIP failā** — tas ir pielikums atbalsta pieprasījumam. |
| **Atinstalēt…** | noņem pakalpojumu un virtuālo kameru; iestatījumi mapē `C:\ProgramData\LunaBridge` tiek saglabāti. |

---

## 6. Otrā kamera (savs adapteris, savs pakalpojums)

Katra Luna Ultra iegūst **savu Wi-Fi adapteri** un **savu pakalpojumu**; abas kameras ir
`192.168.42.1`, tās atšķir tikai adapteris (`ifIndex`).

1. Sapārojiet otro kameru ar **otro** adapteri (iestatījumi, §4.1/§4.2).
2. Palaidiet **`Zweite-Kamera.cmd`** no ZIP arhīva **kā administratoram**.
   Tas jautā tikai **adaptera indeksu** (noklusējums `46` = `WLAN 4`) un **otrās kameras
   SSID** (Enter = atvasināt no saglabātajiem Windows profiliem). Tas izveido pakalpojumu
   **`LunaBridge 2`** ar virtuālo kameru `LunaBridge 2 Virtual Camera`.
3. Klientā pārslēdzieties starp kamerām augšpusē (**Pārvaldīt kameru:**) — rinda
   **Wi-Fi adapteris** parāda, kura kamera atrodas uz kura adaptera.

> Divas kameras uz **viena** adaptera nedarbojas: Windows var atrasties tikai vienā tīklā uz vienu adapteri.
> Savienojums tad pārtrūkst vai sapārošana nenotiek.

No repozitorija (izstrāde) tas ir [`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1)
ar `-IfIndex` un `-WlanSsid`.

---

## 7. Wi-Fi automatizācija un pārrauti savienojumi

Pakalpojums pārvalda kameras savienojumu — arī pāri datora pārstartēšanām.

**Pakalpojuma palaišanas laikā:**

1. Kameras Wi-Fi **jau ir savienots** → nekas nav jādara, žurnāls to norāda
   („… ist auf 'WLAN 3' bereits verbunden.").
2. Tas **nav savienots** un SSID ir zināms (`--wlan-ssid`, ko instalētājs iestata no
   sapārošanas) → tiek izveidots savienojums ar **saglabāto Windows profilu**, un pakalpojums gaida
   savienojumu (noklusējums līdz 20 s, `--wlan-timeout-ms`).
3. SSID **nav** iestatīts → pakalpojums to atvasina no saglabātajiem Windows profiliem. Ja ir saglabāti
   **divi** kameras tīkli, tas **nemin** — žurnāls uzskaita abus un nosauc slēdzi:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Darbības laikā — automatizācija atkārtojas:**

Savienojuma izveide palaišanas laikā ir tikai pirmais mēģinājums. **Kamēr vien neienāk attēls**,
pakalpojums mēģina vēlreiz **reizi minūtē** (`--wlan-retry-sec`, noklusējums `60`; `--no-wlan-retry`
to izslēdz) — tāpēc kameru var ieslēgt vēlāk, neko nespiežot. Kamēr attēls darbojas, pakalpojums
neko nejautā un neko neraksta.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Tikai **pirmais** kļūdas gadījums vienā ciklā satur pilnu mājienu; atkārtojumi nosauc tikai iemeslu
(šī rokasgrāmata neatkārtojas katru minūti). Kad tas nostrādā, žurnālā parādās savienotā rinda —
attēls tagad var nākt.

**Ja savienojums pārtrūkst vēlāk**, poga **Savienot Wi-Fi** galvenajā logā to atjauno — bez
Windows Wi-Fi iestatījumiem. Tīklam **vienreiz ir jābūt pievienotam manuāli**: Windows saglabā
profilu pirmajā sapārošanā, un pakalpojums var pievienoties tikai šādiem profiliem.

**Ziņojumi žurnālā** (svarīgākie — tieši tā, kā rādīts logā):

| Ziņojums | Nozīme / ko darīt |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | notiek pievienošanās. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | viss kārtībā, nekas nav jādara. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | pievienošanās izdevās. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kamera nekad nav manuāli pievienota šim adapterim (vai SSID ir nepareizi uzrakstīts). Uzskaitītajiem tīkliem ir jāpieder kamerai — citādi ir izvēlēta nepareizā Wi-Fi karte. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapteris trūkst/ir atspējots vai iesprausts citā datorā. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera ir izslēgta, ārpus uztveršanas zonas vai tās piekļuves punkts vēl nav aktivizēts. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | sapārojiet (§4.2) vai ievadiet SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows atteicās pievienoties (piem., bojāts profils) — pievienojieties tīklam manuāli vienreiz, tad mēģiniet vēlreiz. |

**Pakalpojums** ziņo to pašu automatizāciju savā žurnālā (`C:\ProgramData\LunaBridge\logs`,
ar prefiksu `[wlan ]`). Divas no šīm rindām ir svarīgas iestatīšanai, jo tās notiek palaišanas laikā
un **neparādās** logā:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Citas pakalpojuma rindas: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatizācija **neaizstāj Windows iestatījumus**: tā izmanto esošos profilus, bet nevienu neizveido.
Pēc pirmās sapārošanas Windows Wi-Fi saraksts vairs nav nepieciešams.
Izslēdziet to ar `--no-wlan`.

---

## 8. Darbs bez saskarnes (pakalpojums manuāli)

Pakalpojums ir parasta Windows programma, un to var palaist tieši:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Galvenie slēdži:

| Slēdzis | Nozīme |
|---|---|
| `--ip` | kameras adrese, noklusējums `192.168.42.1` |
| `--if-index` | **Wi-Fi adapteris šai kamerai** — bez tā divas kameras nevar atšķirt. Tikai rezerves variants: numurs var mainīties pēc pārstartēšanas |
| `--if-guid` | **stabila adaptera piesaiste** — tā paša adaptera saskarnes GUID (`Get-NetAdapter \| fl InterfaceGuid`). Uzvar pār `--if-index`; ja adapteris trūkst, tiek izmantots indekss |
| `--wlan-ssid` / `--wlan-profile` | pievienoties kameras tīklam (profilam) palaišanas laikā |
| `--wlan-timeout-ms` (noklusējums 20000) / `--no-wlan` | savienojuma gaidīšanas laiks / izslēgt automatizāciju |
| `--wlan-retry-sec` (noklusējums 60) / `--no-wlan-retry` | atkārtot savienojumu darbības laikā / bez atkārtošanas |
| `--ffmpeg` | ceļš uz `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuālā kamera |
| `--no-vcam` | tikai straume/atkodēšana, bez virtuālās kameras (diagnostika) |
| `--log <file>` | žurnāla fails |
| `--no-rewake` | izslēgt galvas atkārtotas pamodināšanas automatizāciju (§11) |
| `--no-stall` / `--no-stall-wake` | sastingšanas watchdog izslēgts / bez pamodināšanas kāpnēm (§9) |
| `--stall-rebuild <n>` | pēc n neveiksmīgiem mēģinājumiem pārbūvēt TCP sesiju (noklusējums 6 ≈ 30 s, `0` = izslēgts) |
| `--seconds <n>` | beigt pēc n sekundēm (0 = turpināt darboties) — testiem |

Bez `--service` tas pats EXE darbojas kā konsoles process un paliek vadāms no GUI.

---

## 9. Displejs un tiešraides attēls

* **Atgriezt displeju** atbrīvo kameras displeju, **Atgūt attēlu** to paņem atpakaļ.
* Tiešraides sākšanas laikā pakalpojums nosūta komandu **118 `{1:5}`** (izlocīt galvu) un **nekad**
  118 `{1:1}` (lietotnes „salocīt albumam“).
* **Ja galva tomēr novietojas** (gaidstāve, plakans/pelēkains attēls), pakalpojums to nosaka pats pēc dekodētajiem
  kadriem (`ParkedFrameDetector`) un atkal pamodina galvu — ne vairāk kā viens mēģinājums ik pēc 15 s.
  Izslēdzams ar `--no-rewake`.
* **Ja attēls sastingst, kamēr vadības kanāls turpina atbildēt** (skaitītājs `frames=` failā
  `service.log` pārstāj pieaugt, `connected=True` un kamera apstiprina katru komandu), tiešraides ceļš
  ir iestrēdzis **kameras iekšienē** — nevis Ring, ne virtuālajā kamerā, ne Wi-Fi. Pakalpojums
  pats pastiprina darbības, viens solis ik pēc 5 s: `cmd 1`, no trešā mēģinājuma arī pamošanas kāpnes
  (226/248/118), un no `--stall-rebuild` (noklusējums: sestais mēģinājums, t. i., pēc apmēram 30 s)
  **TCP sesija tiek pārtraukta un izveidota no jauna**. Tikai jauna sesija atjauno kameras tiešraides ceļu
  (mērīts 2026-12-01: sešas minūtes ilgs sastingums beidzās, tiklīdz bija izveidota jauna sesija). Katrs solis tiek
  reģistrēts žurnālā kā `[stall]` rinda (14.§); izslēdzams ar `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Kamera turklāt pati novietojas pēc sava **Auto Power Off** taimera, kad nav aktīvas sesijas —
  ierīcē iestatiet to uz *Never*, ja galvai jāpaliek izlocītai.
* **Atklāts pārbaudāmais jautājums:** vai kameras displejs un tiešraides attēls ir iespējami **vienlaikus**.
  Ir noskaidrots, ka kameras Android lietotne prot abus vienlaikus; LunaBridge tas nav
  mērīts. Klienta piezīme to formulē kā **ierīces īpašību** („Kameras pašas displejs
  un tiešraides video ierīcē viens otru izslēdz — tā kamera ir veidota, un
  oficiālā lietotne darbojas tāpat.“) — pagaidām ir pamatots tikai **LunaBridge** atradums;
  apgalvojums par pašu ierīci paliek atklāts, līdz tas tiek izmērīts.

---

## 10. Ieraksts, Deep Tracking un tiešraides priekšskatījums

Šīs trīs vadīklas vada **kameru**, nevis datoru. Tās darbojas caur pakalpojumu (5.§, „vadības
kanāls“) — kameras pašas lietotne **nav** nepieciešama. Ar divām kamerām tās vienmēr attiecas uz augšā
izvēlēto: izvēlieties kameru, nospiediet **Savienot**, pēc tam izmantojiet pogas.

### Ieraksts

| Elements | Ietekme |
|---|---|
| **Sākt ierakstu** | sāk ierakstu **kamerā**; tiešraides attēls turpina darboties |
| **Apturēt ierakstu** | beidz to un paziņo faila nosaukumu; fails paliek kamerā |
| **Ieraksts:** | stāvokļa rinda ar lampiņu: `gatavs` (lampiņa pelēka), `ieraksts <name>, <n> s` (lampiņa **sarkana**), pēc apturēšanas `Ieraksts saglabāts: <path>` (lampiņa pelēka) |

* **Ieraksts notiek kamerā ar tur iestatītajām vērtībām** (izšķirtspēja, kadru ātrums,
  formāts). LunaBridge nosūta tikai „sākt“/„apturēt“ — lietotnē **nav** ieraksta iestatījumu.
  Ja vēlaties 4K vai citu kadru ātrumu, iestatiet to kamerā.
* **Tiešraides attēls un ieraksts viens otru neizslēdz** (mērīts 2026-12-04: nemainīgi ~30 fps
  ieraksta laikā, sesija paliek aktīva). Attēls, kas iet uz OBS, turpina darboties.
* **Fails atrodas kameras atmiņas kartē, nevis datorā.** Parādītais ceļš ir
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — tas apzināti neeksistē Windows failu
  sistēmā. Lai to iegūtu: pievienojiet kameru ar USB vai izmantojiet kameras pašas lietotni.
* **Faila nosaukums pienāk kā atsevišķs ziņojums**, apmēram trīs sekundes **pēc** apturēšanas komandas —
  nevis kā tās atbilde. Īslaicīgi tukša rinda nav kļūda.
* Ja ieraksts nenotiek, apturēšana ziņo `Ieraksts nenotiek (…)`; komanda tad neko
  neizdara.

### Deep Tracking

| Elements | Ietekme |
|---|---|
| **Sākt Deep Tracking** | kā **viens spiediens uz kameras kursorsviras**: kamera pati meklē objektu un seko tam |
| **Apturēt Deep Tracking** | aptur sekošanu |
| **Deep Tracking:** | `izslēgts` vai `aktīvs <values>` ar kameras ziņotajām vērtībām (`x=0.43 y=0.32 w=0.11 h=0.25`, visas 0…1, attiecībā pret attēlu) |

* **Noteikšana, nevis manuāla izvēle.** Kamera atrod objektu ar objektu/seju noteikšanu.
  Taisnstūra zīmēšana ar roku (mērķa izvēle) ir kas cits, un šeit to neizmanto.
* **Pēc apturēšanas kamera turpina noteikt** un ziņo taisnstūri — bet tā **vairs neseko
  objektam**. Stāvokļa rinda atgriežas pie `izslēgts`. „Taisnstūris nāk“ lasīšana kā „izsekošana darbojas“
  rada nepareizu priekšstatu par apturētu izsekošanu.
* Tūlīt pēc savienošanas sākšana var notikt **pārāk agri**; kamera to noraida ar iemeslu
  (`Izsekošana neieslēdzas (…)`). Vienkārši nospiediet vēlreiz.
* Izsekotais taisnstūris tiešraides priekšskatījumā (zemāk) tiek uzzīmēts kā **sarkans rāmis** — tikai tad, kamēr izsekošana
  darbojas.

### Tiešraides priekšskatījums lietotnē

* **Rādīt priekšskatījumu** parāda kameras attēlu **loga iekšienē** (apmēram 230 px augstu) — lai pārbaudītu
  kadrējumu, fokusu un izsekošanu, nepārslēdzoties uz OBS.
* Priekšskatījums nolasa **to pašu attēla atmiņu, ko aizpilda virtuālā kamera**; tas **neveic otru video
  pieprasījumu** kamerai (kamera otru pieprasījumu noraidītu). Tāpēc straume, priekšskatījums
  un ieraksts darbojas vienlaikus.
* Ja tiek rādīts `vēl nav attēla atmiņas no pakalpojuma`, attēls vēl nav izveidots — priekšskatījums un
  straume pienāk kopā. Attēls tiek tikai parādīts, **nevis** saglabāts un nekur netiek sūtīts; tas, ko
  saņem OBS/Teams, ir tā pati kadru secība.
* Pakalpojuma žurnāla rindas paliek **vācu valodā** arī angļu lietotnē (`service.log`), piem.,
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Dzīve ar galvu

* Guļoša galva: vispirms nospiediet **Pamodināt galvu**, tad **Nolasīt leņķus** — **atpakaļ nolasītā vērtība** ir
  pierādījums, nevis komandas atbilde.
* Pēc ilgāka dīkstāves perioda kamera pati novietojas; pakalpojums to pamodina pie nākamā attēla (9.§).
* Pozīcijas tiek norādītas grādos; sasniedzami ir panoramēšana −180…+180° (bloķēts sektors −58…−120°),
  slīpums −60…+90°, griešana bez funkcijas.

---

## 12. Atjaunināšana

* **Automātiski:** „Pārbaudīt atjauninājumus palaišanas laikā“ (noklusējums) pārbauda GitHub laidienu lapu. Ja ir
  jaunāks būvējums, tas tiek lejupielādēts, tā **SHA256 kontrolsumma** pārbaudīta, arhīvs izpakots un
  instalētājs palaists ar UAC. LunaBridge pirms tam tiek apturēta un pēc tam restartēta. Iestatījumi mapē
  `C:\ProgramData\LunaBridge` tiek saglabāti.
* **Manuāli:** lejupielādējiet jauno ZIP, izpakojiet, palaidiet `Install.cmd` — instalētājs atpazīst esošo
  instalāciju un saglabā adaptera piesaisti (`--if-guid`, kā rezervi arī `--if-index`) un Wi-Fi
  mērķi (`--wlan-ssid`). Ja esošā instalācija zina tikai `--if-index`, instalētājs
  no tā atvasina GUID, kamēr adapters vēl atbild ar šo numuru.
  Baitu ziņā identiski faili netiek aiztikti, tāpēc atjaunināšana virsū darbojošai instalācijai darbojas.
* **Kontrolsummas neatbilstība** → **nekas** netiek instalēts (aizsardzība pret bojātām lejupielādēm). Lejupielādējiet
  ZIP no laidienu lapas vēlreiz.

---

## 13. Atinstalēšana

* **Atinstalēt…** klientā (noņem pakalpojumu un virtuālo kameru) **vai**
* **`Uninstall.cmd`** no izpakotā ZIP **ar administratora tiesībām** **vai**
* **Programmas un līdzekļi** → *LunaBridge*.

Iestatījumi, žurnāli un saglabātā kameras sapārošana atrodas mapē `C:\ProgramData\LunaBridge` un apzināti tiek
saglabāti — pilnīgai noņemšanai dzēsiet šo mapi manuāli.

---

## 14. Žurnāli, diagnostika, atbalsts

**`Diagnose.cmd`** (arhīvā) apkopo datora statusa pārskatu (Windows būvējums, pakalpojumi,
adapteri, virtuālā kamera) un ieraksta to blakus skriptam. **Eksportēt žurnālus (ZIP)…** klientā
papildus apkopo GUI žurnālu, iestatījumus, kameras statusu un pakalpojuma žurnālus.

Atbalsta pieprasījumam, lūdzu, pievienojiet **vienu** eksporta ZIP un norādiet:

1. kurš solis neizdodas (instalācija / sapārošana / Wi-Fi / attēls / virtuālā kamera),
2. kurš kameras būvējums (sērijas numurs) un kurš adapteris (rinda `Wi-Fi adapteris`),
3. žurnāla ziņojumu **burtiski** — Wi-Fi problēmām rindu no 7.§ (pakalpojums reģistrē žurnālā vācu valodā).

---

## 15. Problēmu novēršana

| Simptoms | Iespējamais cēlonis | Risinājums |
|---|---|---|
| `Vadības kanāls: nav savienots` | pakalpojums nedarbojas | **Palaist pakalpojumu** (administratora tiesības), pēc tam **Savienot**. |
| Nav attēla OBS/Teams | izvēlēta nepareiza ierīce vai pakalpojums apturēts | pārbaudiet ierīču sarakstu (1.§), **Restartēt attēlu**. |
| Attēls paliek melns, galva salocīta | kamera gaidstāvē | **Pamodināt galvu**, iestatiet `Auto Power Off` uz *Never*. |
| Sapārošana neko neatrod | kamera izslēgta / BLE aizņemts / nepareizs nosaukums | ieslēdziet kameru, notīriet BLE nosaukumu, **Sākt sapārošanu** vēlreiz. |
| Sapārošana izdodas, bet nav attēla | kameras tīkls nav savienots | nospiediet **Savienot Wi-Fi**, pārbaudiet žurnāla rindas 7.§. |
| Wi-Fi atkrīt pēc gaidstāves | adaptera enerģijas taupīšana | Ierīču pārvaldnieks → **Barošanas pārvaldība**: noņemiet atzīmi „Atļaut datoram izslēgt šo ierīci“. |
| Internets pazūd, kamēr darbojas kamera | kamera uz vienīgā Wi-Fi adaptera | izmantojiet **otru adapteri** (2.§). |
| Otrā kamera nenodod attēlu | tas pats adapters, tas pats Ring | savs adapters + savs pakalpojums (6.§). |
| Pēc atjaunināšanas trūkst virtuālās kameras | filtrs nav reģistrēts | palaidiet `Install.cmd` vēlreiz (administratora tiesības). |
| Attēls šķībs, vairākkārt dubultots, pelēks (OBS/Teams/Zoom) | kameras straumei un Ring bija dažādi izmēri — filtrs ir veidots fiksētam 1280×720 | **Instalējiet atjauninājumu** (12.§): no 1.1.7 pakalpojums mērogo straumi uz Ring izmēru (izstiepts līdz 1.1.8 — skatiet nākamo rindu). Ja Ring joprojām neatbilst, filtrs rāda **melnu**, nevis nobīdītu attēlu, un `service.log` nosauc abus izmērus („WARNUNG: Ring liefert …“) — eksportējiet žurnālus (14.§). |
| Attēls sastingst, vadības kanāls atbild, `frames=` failā `service.log` pārstāj pieaugt | kamera šajā sesijā nenodod video — tās tiešraides ceļš ir iestrēdzis (nevis Wi-Fi, Ring vai filtra problēma) | No **1.1.8** pakalpojums nogaida apmēram 30 s un pats atjauno TCP sesiju (9.§); pirms tam **Restartēt attēlu** vai restartējiet pakalpojumu. Izsekošana: `[stall]` rindas žurnālā (14.§). |
| Attēls izstiepts sāniski vai saspiests vertikāli (nepareiza malu attiecība OBS/Teams/Zoom) | kamera nestraumo 16:9 (piem., 4:3 vai portrets), kamēr Ring un filtrs ir fiksēti pie 1280×720. Līdz **1.1.8** ffmpeg straumi **stingri izstiepa** līdz 1280×720 | **Instalējiet 1.1.10** (12.§): pakalpojums mērogo, saglabājot malu attiecību, un pārējo aizpilda ar **melnām joslām** — attēls tad ir pareizs, ar melnu malās (vai augšā/apakšā). Izsekošana: `[stat ] Hinweis: Kamera streamt WxH …` failā `service.log` (14.§). |
| Nekas nav skaidrs | — | **Eksportēt žurnālus (ZIP)…** un 14.§. |

---

## 16. Faili komplektā

| Fails | Mērķis |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | instalēšana / atinstalēšana (administratora tiesības) |
| `Install-LunaBridge.ps1` | instalētājs, ko izsauc `Install.cmd` |
| `Zweite-Kamera.cmd` | izveido otru pakalpojumu otrajai kamerai |
| `install-lunabridge2.ps1` | skripts aiz tā (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | datora statusa pārskats |
| `Set-LunaBridgeQuality.ps1` | maina pakalpojuma attēla kvalitāti (karodziņi + restarts); arī to, ko izsauc lietotnes poga **Lietot** (18.§) |
| `VERSION` | komplekta versija (to rāda arī klients) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | šī rokasgrāmata kā PDF |
| `README-INSTALL.md` / `.en.md` | īsa instalēšanas pamācība |
| `THIRD-PARTY.md` / `.en.md` | komplektā iekļauto trešo pušu komponentu licences |
| `payload\` | programmas, ffmpeg, virtuālā kamera; `payload\client\help\` satur PDF failus, ko atver poga Palīdzība |
| `payload\checksums.sha256` | visu komplekta failu kontrolsummas (instalētājs pārbauda pret tām) |

## 17. NDI izvade (OBS, vMix, DistroAV)

Katrs pakalpojums savu attēlu papildus paziņo tīklā kā **NDI avotu** — bez papildu
programmatūras, bez otras straumes no kameras. Avots tiek saukts

    MACHINENAME (LunaBridge)        1. kamera
    MACHINENAME (LunaBridge 2)      2. kamera

Nosaukums pirms iekavām ir Windows datora nosaukums; tas nāk no NDI runtime, nevis no
LunaBridge. Tieši šo virkni jūs izvēlaties OBS (DistroAV/NDI) vai vMix.

**Izmaksas:** nav, kamēr vien neviens neskatās. Ja nav pievienots neviens uztvērējs, pakalpojums vispār nekopē nevienu
kadru un neko nesūta; tikai tad, kad uztvērējs pievienojas, tiek lasīts Ring. Vērojiet **NDI:** rindu
galvenajā logā:

| Rādījums | Nozīme |
|---|---|
| `aktīvs (1 receiver)` | uztvērējs ir pievienots, kadri plūst |
| `aktīvs (waiting for receivers)` | avots tiek paziņots, neviens neskatās |
| `off` | NDI izvade izslēgta (`--no-ndi`) |
| `runtime not found` | šajā datorā trūkst NDI runtime (bezmaksas no ndi.video) |
| `nezināms` | pakalpojums ir vecāks par šo funkciju |

**Priekšnoteikums:** bezmaksas NDI runtime (NDI 5 vai 6, „NDI Runtime“ no ndi.video) datorā, kas
palaiž pakalpojumu. Bez tā LunaBridge turpina darboties nemainīgi — tikai NDI rinda ziņo
`runtime not found`. Kamēr tas tā ir, galvenajā logā blakus NDI rindai ir poga **Lejupielādēt NDI runtime**;
tā atver oficiālo lejupielādes lapu (ndi.video). NDI Tools ietver runtime
un ir bezmaksas. NDI uztvērējiem jāmeklē parastajā LAN/WLAN tīklā — nevis pašas kameras izolētajā
AP apakštīklā `192.168.42.0/24`.

**Izslēgšana vai pārdēvēšana** — tāpat kā virtuālās kameras nosaukums, iestatījums instalēšanas laikā:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # nav NDI avota
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # cits avota nosaukums
```

Bez argumentiem NDI ir **ieslēgts** un nes virtuālās kameras nosaukumu (`--vcam-name`), t. i.,
`LunaBridge` vai `LunaBridge 2`. Iestatījums atrodas pakalpojuma reģistrācijā; tā maiņa vēlāk
nozīmē instalēšanas skripta palaišanu vēlreiz ar administratora tiesībām.

**Divas kameras, divi avoti:** 1. kamera un 2. kamera darbojas kā atsevišķi pakalpojumi ar atsevišķiem Ring
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — tāpēc OBS parādās divas neatkarīgas NDI ierīces,
no kurām katru var uztvert atsevišķi.

## 18. Attēla kvalitāte (mērogošana, GPU, asināšana)

Kamera sūta **720p pa Wi-Fi**. Pakalpojums dekodē HEVC un ievieto NV12 kadrus koplietotajā
Ring, no kura lasa virtuālā kamera, priekšskatījums un NDI. *Kā* tas notiek, ir pakalpojuma
iestatījums: noklusējums ir tieši tā uzvedība, kas jums bija, un pēc pieprasījuma tas mērogo ar Lanczos,
dekodē GPU un asina kontrastu adaptīvi.

| Slēdzis | Vērtības | Noklusējums |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= vecā uzvedība) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | paziņotais izmērs (Ring, virtuālā kamera, NDI) | `1280` / `720` |

**Virsgalvas un spoguļošana (`--flip`, `--mirror`).** `--flip on` pagriež attēlu par 180° — kamerām,
kas karājas otrādi no kopnes vai strēles. Tā ir īsta pagriešana, nevis asu spoguļošana:
pakalpojums aprēķina `hflip,vflip`. `--mirror on` spoguļo horizontāli (`hflip`), telepromptera un
spoguļu uzstādījumiem. Abi darbojas **pirms** koplietotā Ring, tāpēc tie tiek aprēķināti vienreiz un tad ir pareizi
virtuālajai kamerai, NDI un priekšskatījumam vienlaikus — nevis trīs reizes.

Lietotnē abi slēdži atrodas sadaļā **Pakalpojumi un savienojums → Attēla ģeometrija** („Pagriezt par 180° (virsgalvas vai uz statņa)“ un
„Spoguļot horizontāli“), un poga **Lietot ģeometriju** atrodas tieši zem tiem. Tāpat kā mērogošana un
asināšana, tie pieder pakalpojuma reģistrācijai, bet tiem ir sava poga: **Lietot
ģeometriju** ieraksta **tikai** `--flip`/`--mirror` un restartē pakalpojumu (UAC) — izmērs, mērogošana un
asināšana paliek kā ir, jo skripts pārņem slēdžus, kas nav norādīti, no
esošās reģistrācijas. Poga **Lietot** augstāk esošajā kvalitātes blokā ieraksta ģeometriju kopā
ar izvēlēto profilu. Abas pogas restartē pakalpojumu un prasa administratora tiesības. Kamēr
darbojošā pakalpojuma ģeometrija nav zināma, slēdži ir bloķēti — labāk tos atstāt mierā,
nekā nejauši atcelt esošu pagriešanu.

**Panoramēšana/slīpums seko pagriešanai.** Ar pagrieztu attēlu lietotne automātiski apgriež slīdņa un preseta
virzienu, tāpēc „pa kreisi“ patiešām iet pa kreisi. Ar spoguļotu attēlu horizontālā ass ir
apgriezta; ar 180° abas asis. Tas attiecas uz slīdņiem, bulttaustiņiem un presetiem — saglabāts
presets vienmēr pārved uz to pašu vietu attēlā neatkarīgi no tā, kāda ģeometrija darbojas.

**Praktiska piezīme par `--hwdec cuda`:** ar aparatūras dekodēšanu dekodētie kadri tiek nokopēti atpakaļ no
VRAM sistēmas RAM (`hwdownload`), pirms tie sasniedz koplietoto Ring `LunaBridgeFrames` un NDI. Uz
vāja iGPU divas kameras ar `--hwdec` nozīmē, ka šī atpakaļlasīšana notiek divreiz pa vienu un to pašu PCIe kopni —
720p30 tīra CPU dekodēšana (`off`) var dot mazāku kopnes noslodzi un vienmērīgāku kadru ātrumu nekā `--hwdec`.

**Maiņa lietotnē:** *Pakalpojumi un savienojums → Servisa attēla kvalitāte* → izvēlieties profilu → **Lietot**.
Saraksts ir iestatīts uz **faktisko** stāvokli (skatiet 5.§): ja konveijers *un* izmērs neatbilst nevienam profilam, nekas nav
iepriekš atlasīts, un rinda zemāk norāda, ko pakalpojums patiešām ziņo. **Lietot** prasa administratora
tiesības (UAC) un restartē pakalpojumu — attēls uz dažām sekundēm pazūd. **Pēc tam priekšskatījums,
virtuālā kamera un NDI paši pārņem jauno attēla izmēru** — lietotnei nav nepieciešams
restarts; priekšskatījums pats pārbūvējas uz jauno izmēru. Kameras ieraksts
Teams/OBS paliek; virtuālā kamera **netiek** izveidota no jauna, jo tās atkārtota izveide atstātu
dublētus ierakstus.

**Maiņa terminālī** (tas pats skripts, ko izsauc poga):

```powershell
# 1080p, Lanczos, GPU dekodēšana
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS asināšana
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# apskatīt, neko nemainīt
.\Set-LunaBridgeQuality.ps1 -DryRun

# atpakaļ uz noklusējumu (720p, bez filtriem)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# bez restarta (jaunie karodziņi stājas spēkā pie nākamās pakalpojuma palaišanas)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skriptam nepieciešamas **administratora tiesības** (tas raksta pakalpojuma reģistrācijā). Tas maina tikai
kvalitātes karodziņus; kameras nosaukums, Wi-Fi adapteris, NDI nosaukums un viss pārējais reģistrācijā paliek
kā bija. Tas reģistrē žurnālā uz `C:\ProgramData\LunaBridge\quality.log`.

**Instalēšanas vai atjaunināšanas laikā** `Install-LunaBridge.ps1` pieņem tos pašus iestatījumus (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`).
Atjauninājums **bez** šiem slēdžiem saglabā to, kas pakalpojumam jau bija — iestatījums pārdzīvo atjauninājumus,
un atinstalēšana to noņem kopā ar pakalpojumu.

**Divas godīgas piezīmes.** Mērogošana neatklāj nekādu detaļu: avots paliek 720p, un ieguvums ir *viens* labs
mērogošanas solis ar Lanczos, nevis otrs, lēts solis Teams vai OBS iekšienē, plus CAS asināšana
pret mīkstumu, ko atstāj Wi-Fi kompresija. 1440p/2160p padara attēlu lielāku, ne
labāku. Un karodziņiem **jāatbilst** Ring attēla izmēram — tāpēc virtuālā kamera nolasa
izmēru no Ring galvenes un paziņo tieši to, ko ražo pakalpojums; manuāli mainīts
izmērs bez pakalpojuma restarta nedod attēlu.

**Divas kameras:** iestatījums pieder *katram* pakalpojumam atsevišķi. 2. kamerai izvēlieties pakalpojumu `LunaBridge2`
(`-ServiceName LunaBridge2`) vai pārslēdziet kameru lietotnes kameras sarakstā — tad saraksts
rāda šīs kameras vērtības.

---

## 19. Preseti, Stream Deck/Companion un tally

### Preseti (fiksētas kameras pozīcijas)

Seši sloti katrai kamerai. Katrs slots ir poga joslā virs asīm: **ar kreiso klikšķi izsauc**,
**ar labo klikšķi** atver izvēlni (izsaukt, saglabāt/pārrakstīt, pārdēvēt, notīrīt). Poga **Pašreizējā pozīcija
uz slot…** saglabā pašreizējo pozīciju izvēlētajā slotā.

Presets atceras **panoramēšanu, slīpumu, tālummaiņas soli un objektīvu** (platais vai tele). Vispirms tiek vadīts objektīvs,
jo teleobjektīvs pārbīda visu tālummaiņas logu — „6×“ ar plato objektīvu pēc tam ir cits
attēla izmērs. Tālummaiņas solis tiek piemērots tikai tad, ja tas iekļaujas paziņotā objektīva diapazonā;
citādi tālummaiņa paliek kā ir, un kustība joprojām ir pareiza.

**Saglabātais ir mērījums.** Saglabājot lietotne nolasa leņķi atpakaļ no kameras
tā vietā, lai ņemtu slīdņa pozīciju: slīdnis ir pēdējā *komanda*, un guļoša galva to nekad
neizpildīja. Pēc manuālas kustības uz gimbala neviens presets vairs neatbilst faktiskajam leņķim —
slota izcelšana tad pati pazūd, nevis turpina mirdzēt.

Preseti pieder **kamerai**, nevis sarakstam: tie tiek glabāti zem pakalpojuma caurules nosaukuma.
Tāpēc divām kamerām ir atsevišķi kopumi, un kameras pārdēvēšana saskarnē tos nezaudē. Tie
atrodas `settings.json` blakus citiem iestatījumiem.

| Taustiņš | Ietekme |
|---|---|
| `Ctrl+1` … `Ctrl+6` | izsauc presetu 1–6 (arī ciparu tastatūra) |
| `Ctrl+R` | sāk/aptur ierakstīšanu |

Īsinājumtaustiņi darbojas, kamēr vien galvenajam logam ir fokuss — neatkarīgi no tā, kurš lauks ir atlasīts.

### Vietējais vadības endpoint (Stream Deck, Companion)

Neliels HTTP pakalpojums uz **`127.0.0.1`**, pēc noklusējuma **izslēgts**. Ieslēdziet to **Iestatījumos**
(„Vietējais vadības endpoint“, noklusējuma ports **17823**). Tas klausās tikai uz loopback, tāpēc nav
sasniedzams no ārpuses; programma, kas atver portu, to dara tikai pēc skaidra pieprasījuma.

| Izsaukums | Ietekme |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | izsauc presetu |
| `POST /api/recording/start` | sāk ierakstīšanu |
| `POST /api/recording/stop` | aptur ierakstīšanu |
| `POST /api/recording/toggle` | pārslēdz ierakstīšanu |
| `POST /api/tracking/toggle` | pārslēdz Deep Tracking |
| `POST /api/patrol/start` | sāk patrolu (galapunkti un ātrums no iestatījumiem) |
| `POST /api/patrol/stop` | beidz patrolu (nevis pauze — tālvadības pultij nav turpināšanas pogas) |
| `POST /api/patrol/toggle` | pārslēdz patrolu |
| `POST /api/replay/save` | saglabā tūlītējā atkārtojuma buferi |
| `GET /api/status` | stāvoklis kā JSON |

Atbildes ir JSON — arī kļūdas, tāpēc `curl | jq` neaizrijas ar HTML lapu. Nezināms ceļš dod
`404`, nepareizs darbības vārds `405` (`GET /api/recording/start` neko nepārslēdz), presets ārpus 1–6 dod
`400`. Statuss nāk no tā paša aptaujas, ko rāda logs; komandas to atjaunina uzreiz, tāpēc
vaicājums tūlīt pēc `POST` neziņo stāvokli no pirms tam. Lauki, ko pakalpojums nezina,
tiek **izlaisti** no JSON, nevis ziņoti kā `0` — „nezināms“ un „0 %“ ir dažādi
apgalvojumi.

```powershell
# apskatīt
curl.exe -s http://127.0.0.1:17823/api/status | jq

# izsaukt presetu 3, pārslēgt ierakstīšanu
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrola ieslēgt un atkal izslēgt
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

**Bitfocus Companion** pietiek ar *Generic HTTP* pogu ar `POST` uz
`http://127.0.0.1:17823/api/preset/3`; statusa lauks nolasa `GET /api/status` un rāda
piem., `Recording` vai `Tally`. **Piezīme:** `/api/replay/save` ieraksta buferētās sekundes kā klipu
diskā — tam **pakalpojumam** jādarbojas ar `--replay-seconds <seconds>`. Bez bufera izsaukums
godīgi atbild `409` ar iemeslu (`der Dienst läuft ohne Instant-Replay-Puffer`), nevis
ziņo par panākumu; ierakstītais ceļš ir `Detail`. Skatiet 24. nodaļu.

### Ierakstīšanas un tally norādes

Priekšskatījuma attēlā lietotne rāda to, ko ziņo kamera un NDI uztvērējs:

| Norāde | Nozīme |
|---|---|
| sarkans rāmis + `REC` | kamera ieraksta |
| zaļš rāmis + `PROGRAMMA` | NDI uztvērējam attēls ir ēterā (OBS DistroAV, vMix, TriCaster) |
| oranžs rāmis + `PRIEKŠSKATĪJUMS` | NDI uztvērējs rāda to priekšskatījumā |

Tally nāk no `NDIlib_send_get_tally` pakalpojuma NDI sūtītājā un parādās arī
`GET /api/status` (lauks `Tally`). Ja NDI runtime trūkst vai pakalpojums par
tally neziņo neko, lietotne **ne**rāda rāmi: zaļš rāmis šeit būtu apgalvojums, un „neviens
neuzņem" un „es nezinu" nav viens un tas pats.

---

## 20. Kameras aparatūras telemetrija (akumulators, SD karte, temperatūra)

Rinda **Aparatūra:** statusa joslā rāda to, ko kamera ziņo par sevi — nevis to, ko
LunaBridge pieņem:

| Rādījums | Avots kameras iekšienē |
|---|---|
| `akumulators 99 %` | paziņojums 8195/8196 (`BatteryInfo.level`); bez skalas lauka vērtība jau ir procentos |
| `pie tīkla` | `power_type = ADAPTER_` tajā pašā ziņojumā — tas ir darbs no elektrotīkla |
| `akumulators 31 °C` | `BatteryInfo.temperature`, ja kamera to sūta |
| `SD brīvs 100 GB no 128 GB` | atbilde uz `cmd 166` (`GetStorageResp`) vai paziņojums 8198 |
| `nav SD kartes`, `SD karte pilna`, `SD karte nav formatēta`, … | `card_state` no tās pašas atbildes |
| `var ierakstīt 1:30` | paziņojums 8225 (`StorageEncRemainInfo.record_time`, lauks 1) |
| `kamera 38 °C` | paziņojums 8214 (`TempState.value`), ar `karsta!` uz `HIGH`/`HIGH_SHUTDOWN` |

**Kas apzināti netiek rādīts.** Ja kamera vēl nav ziņojusi, rinda skan
`vēl nav ziņojuma no kameras` — nevis 0. Atšķirība ir svarīga: ziņots 0 % akumulators nozīmē „drīz
beigsies", trūkstošs ziņojums nozīmē „es nezinu". Displejs, kas abus sapludina, pārtrauktu
ierakstu, kas vēl notiek. Tā paša iemesla dēļ `GET /api/status` nezināmus laukus **izlaiž** pavisam,
nevis sūta tos kā 0 vai null aizstājēju.

**Krāsa.** Rinda kļūst **oranža**, kad akumulators nokrītas zem 15 %, brīva ir mazāk par 5 % kartes,
kartes stāvoklis nepieļauj ierakstīšanu vai temperatūra ziņo `HIGH`. Oranžs ir
brīdinājums; pats ieraksts ir **sarkans** (sk. §19). Vadības skripts var nolasīt tās pašas vērtības no
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Kāpēc kartes līmenis tiek aptaujāts.** Akumulators pienāk pats (8195); kartes līmenis — nē:
paziņojums 8198 nostrādā tikai pie izmaiņām (karte ievietota/izņemta, formatēšana), savukārt fails
ieraksta laikā turpina augt. Tāpēc pakalpojums, kamēr vien saite ir aktīva, ik pēc 30 sekundēm jautā `cmd 166`, tāpēc
vērtība ir ne vecāka par pusminūti.

**Pārbaudes stāvoklis.** Lauku numuri un enum vērtības nāk no APK izgūtajiem datiem; dekodētājs ir
piesaistīts burtiski precīzam reāla akumulatora ziņojuma uztvērumam un pārklāts ar vienību testiem
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). **Parādīto** vērtību salīdzināšana ar
darbojošos kameru (akumulators, karte, temperatūra) vēl ir jāveic — līdz tam: rinda rāda tikai
to, kas tika ziņots, bet vai kamera patiešām sūta katru vērtību, nav izmērīts.

## 21. Kameras Wi-Fi piesaiste tieši vienam adapterim

Sadaļā **Wi-Fi adapteris** iestatījumos ir poga **Piesaistīt profilu tikai šim adapterim**. Tā
ieraksta kameras Windows Wi-Fi profilu atlasītajā adapterī un **noņem to no visiem citiem
bezvadu adapteriem** — solis, ko citādi ierakstītu ar roku Windows Wi-Fi sarakstā: meklē
SSID, ievadi paroli un ceri, ka iebūvētā karte neatradīs kameru pirmā.

**Kāpēc tīrīšana ir patiesais mērķis.** Profils, kas saglabāts bez `interface=`, tiek piedāvāts
**katrā** bezvadu adapterī. Tad Windows dod priekšroku kameras AP (192.168.42.x) pār mājas tīklu,
tiklīdz tas ir uztveršanas zonā — interneta savienojums pārtrūkst ieraksta vidū bez redzama
iemesla. Tāpēc mašīnā ar trim bezvadu adapteriem (iebūvētais, divi USB) kameras profils nonāk
visos trijos, lai gan tam jābūt vienā. Tas ir parastais gadījums pēc nomaiņas.

**No kurienes nāk SSID un parole.** No **sapārošanas** (§4). Bez tās poga neieraksta
profilu un to pasaka. LAN adapteris nevar pārnēsāt Wi-Fi profilu; ja tāds ir sarakstā, poga
atsakās, nevis rada netsh kļūdu, kas izskatās pēc īstas problēmas.

**Žurnāla lasīšana.** Katrai rindai ir savs veids un iznākums:

| Veids | nozīmē |
|---|---|
| `Preflight` | pārbaudīts vai notīrīts **pirms** ierakstīšanas (ietver veca profila aizstāšanu) |
| `OtherAdapter` | profils noņemts no cita adaptera (vai: tur nebija) |
| `Import` | profils ierakstīts izvēlētajā adapterī — visiem lietotājiem, lai pakalpojums varētu pievienoties |
| `Verify` | profila saraksti **nolasīti atpakaļ** — tikai šī rinda izšķir |

Pēdējās rindas iemesls: `netsh wlan add profile` ziņo „successful" arī tad, kad nekas lietojams
no tā neiznāca, un tā izejas kods nav uzticams. Tāpēc `Import/Ok` nav pierādījums. Gatavs nozīmē
`Verify/Ok` mērķa adapterī **un** `Verify/Ok` katrā citā.

**Profila aizstāšana — un ko galvenā loga poga dara citādi.** Iestatījumu poga
aizstāj esošu profilu; darbojošais kameras Wi-Fi uz īsu brīdi pārtrūkst. Pamatojums: parole
no kameras ir noteicošā, profils no agrākas sapārošanas satur veco atslēgu un neizdodas
ar „cannot connect", kamēr viss izskatās iestatīts. Poga **Savienot Wi-Fi** galvenajā logā
darbojas citādi: tā izveido **trūkstošu** profilu (tā pati secība, pēc tam atkal pievienojas), bet
**esošu** atstāj mierā — tāpēc klikšķis nenojauc darbojošu saiti. Tā kaut ko iestata tikai tad, kad
adapteris ir tas, kas **piesaistīts iestatījumos**: tikai tad SSID, adapteris un adaptera GUID
pierādāmi pieder kopā. Otrai kamerai tikai pakalpojums zina tās adapteri — tur nekas netiek
ierakstīts, nevis liek pirmās kameras profilu uz nepareizā adaptera.

**Izvēles saraksts rāda tikai kartes, kas var pārnēsāt profilu.** Virtuālie `LAN-Verbindung*`
adapteri, ko Windows liek blakus katrai Wi-Fi kartei (Wi-Fi Direct), ziņo kā bezvadu, bet nav
sarakstā: profils uz šāda adaptera nekad netiek izmantots. Sarakstā paliek tas, kam ir nozīme —
iebūvētā karte un USB dongles.

**Ko poga nedara.** Tā neinstalē draiveri, nepārdēvē adapteri un neaiztiek BLE
sapārošanu. **Pakalpojums** izvēlēto adapteri pārņem tikai tad, kad **saglabājat** iestatījumus (tas piesaistās pēc
`--if-guid`, sk. §8).

**Pārbaudes stāvoklis.** Secība ir pārbaudīta pret simulētu `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): secība, citu adapteru tīrīšana,
aizstāšana un pārbaudes soļi. Izmērīts reālā iestatījumā (2026-12-05, trīs bezvadu
adapteri): pēc piesaistes kamera 1 (`WLAN 3`) pārnēsā tieši `Luna Ultra XXXXXX.OSC`, kamera 2
(`WLAN 4`) tieši `Luna Ultra 9SVKRS.OSC`, un interneta karte (`WLAN 2`) nepārnēsā **nevienu** Luna
profilu; abi pakalpojumi pēc tam ziņo `connected=True` ar 30 fps. Neizmērīts paliek
„nomainīt karti un piesaistīt uzreiz" gadījums — tur ir pierādīta **secība**, bet Windows
uzvedība, importējot uz **tikko pieslēgtu** USB adapteri, nav.

## 22. Ierakstu iegūšana no kameras atmiņas kartes

Poga **Ieraksti…** galvenā loga galvenē (blakus **Iestatījumi…**) atver klipu
pārlūku: video, kas atrodas uz kartes **kameras iekšienē** — apskatiet tos un pārvelciet tos uz
datoru, neizņemot karti.

| Kolonna | Avots |
|---|---|
| `Fails` | `GET_FILE_LIST` (cmd 13) — **viena** rinda uz ierakstu, lai gan uz kartes atrodas divi faili (sk. zemāk) |
| `Ierakstīts` | `GET_FILEINFO_LIST` (cmd 38); ja kamera klusē, ņemts no kameras **faila nosaukuma** — atzīmēts `(no faila nosaukuma)` |
| `Ilgums` | tikai cmd 38 — citādi `–`, nekad nav minēts |
| `Izmērs` | kameras failu pakalpojuma galvenes atbilde, aizpildīts pēc saraksta parādīšanas |

**Saraksts nāk caur pakalpojumu; lejupielāde iet tieši uz kameru.** Kamera pieļauj
tieši **vienu** vadības klientu: ja pārlūks pievienotos otro reizi, kamera nomestu
darbojošo tiešraides sesiju (mērīts 2026-12-06 — attēls nomira). Tāpēc sarakstu iegūst
**pakalpojums** savā sesijā (cmd 13/38 pa vadības kanālu); tikai paši faili iet
tieši uz kameru, pa tās HTTP failu pakalpojumu (`192.168.42.1`). Šis pakalpojums arī atbalsta baitu
diapazonus (Range).

**Divi faili, viens ieraksts.** Blakus katram ierakstam kamera glabā `VID_*.mp4` un tā
mazās izšķirtspējas kopiju `LRV_*.lrv` (tālruņa lietotnes priekšskatījuma materiāls) — abiem viens un tas pats laikspiedols.
Pārlūks tos apvieno **vienā** rindā; īstais fails `VID_*.mp4` ir tas, kas tiek rādīts un lejupielādēts.

**Kāpēc izmēram vajag apkārtceļu.** Uz `HEAD` tiek atbildēts ar `405 Not Allowed` (nginx 1.24.0) —
tikai galvenes izmēra vaicājuma tur nav. Tāpēc tiek sūts pieprasījums pēc **viena** baita
(`Range: bytes=0-0`); kamera atbild `206 Partial Content` ar
`Content-Range: bytes 0-0/<total size>`. Korpuss nekad netiek lasīts — pa vadu iet tikai galvenes. Izmēri
tiek iegūti **pēc** tam, kad saraksts ir augšā (pa sešiem reizē), tāpēc kamera, kas neziņo garumu, netur
sarakstu; bez atbildes izmērs paliek `nezināms`.

**Lejupielāde.** Izvēlieties mērķa mapi (pēc noklusējuma: lietotāja Videos mape), tad **Lejupielādēt visu…** vai
**Lejupielādēt atlasi…**. Ja nekas nav atlasīts, **Lejupielādēt atlasi…** lejupielādē visu. Faili tiek
saglabāti **viens pēc otra** — kamerai ierakstīšanas laikā jāturpina straumēt:

- Fails vispirms tiek ierakstīts `<target>.part` un pārdēvēts tikai pēc pēdējā baita. Pārtraukums (kamera
  pazuda) tāpēc atstāj acīmredzami **nepabeigtu** `.part` un nekad pusgatavu MP4, kas izskatās pabeigts.
  **Atcelt** dara tieši to — `.part` paliek kā pierādījums.
- Nosaukumam, kas jau aizņemts, tiek pievienots ` (1)`: lejupielāde nekad nepārraksta esošu
  ierakstu.
- Katrs fails tiek ziņots atsevišķi, nekad kā partija: fails, kas neizdodas saraksta vidū, nepalaižas kā
  veiksme. Beigās rinda skan `x no y saglabāti uz <folder>` plus neveiksmju skaits.

**Uz kartes nekas netiek mainīts.** Šeit nav ne dzēšanas, ne pārdēvēšanas, ne pārrakstīšanas — tikai lasīšana un
lejupielāde.

**Pārbaudes stāvoklis.** Mērīts pret reālo kameru (2026-12-06, kamera 1, reāla karte ar
39 ierakstiem): `cmd 13` atgriež 78 ierakstus (`VID_*.mp4` + `LRV_*.lrv` uz ierakstu), `cmd 38` paliek
kluss — tāpēc datums nāk no failu nosaukumiem un **ilgums** paliek atvērts. Lejupielāde pa to pašu
ceļu tika veikta tiešraidē: **53.4 MB**, burtiski precīzi tāds izmērs, kādu kamera paziņoja `Content-Range`.
Pārklāts ar vienību testiem (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: grupēšana, nosaukumu veidošana, nosaukumu sadursme, `.part` plūsma) un
`LunaBridge.Probe` slēdžiem `--filelist`, `--filesize`, `--download`.

**Kas apzināti vēl trūkst.** **Sīktēli** no paplašinājumu konveijera **nav**
ieviesti — saraksts rāda nosaukumu, datumu, ilgumu un izmēru, nekādu kadru. Un kamēr kamera
neatbild uz cmd 38, kolonna `Ilgums` paliek tukša; tā ir kameras īpašība, nevis
izlaidums.

---

## 23. Patrola un izsekošanas nobīde

Divi gabali attēlam, kas pieder kopā: kamerai **jākustas pašai** (panoramēšana šurp un
turp starp divām pozīcijām) — un, kamēr tā seko personai, šai personai jābūt **nevis tieši
centrā**, bet pienācīgi komponētai kadrā. Abi atrodas galvenā loga cilnē **Kamera** (sadaļā
*Vairāk* Palīga izkārtojumā).

### Patrola („vienmērīga patrola")

Divas saglabātas pozīcijas, šurp un turp starp tām — lēni un vienmērīgi, nevis lēcienos. Galapunkti ir
**preset sloti**: izvēlieties *no* un *līdz* (1–6), plus `speed` grādos sekundē un `dwell per end`
sekundēs. **Sākt patrolu** sāk, **Apturēt patrolu** to beidz.

| Lauks | Diapazons | Noklusējums |
|---|---|---|
| Ātrums | 0.5 … 60 °/s (zem tā tā stāv uz vietas, virs tā tas ir lēciens) | 6 |
| Pietura galapunktos | 0 … 3600 s | 3 |

**Kāpēc tā neraujas.** Patrola dzen kameras **virtuālo kursorsviru** (`cmd 226 MOVE` ar
`VirtualRC` kravu, atlaista ar tukšu `VirtualRC`) nevis ķēdē mērķa leņķus. Mērķu ķēde
katram atsevišķam solim sāk jaunu piebraukšanu/atbraukšanu un izskatās pēc soļu motora; kursorsviras
spiediens ir **ātruma** komanda, un galva pārvietojas vienmērīgi, līdz to atlaiž. Apmaiņas ātrums tika
izmērīts ierīcē (2026-12-07): kursorsvira 10 → **0.68 °/s**, kursorsvira 30 → **2.05 °/s**, kursorsvira 60 →
**4.13 °/s**, t. i., lineāri ar **0.0688 °/s uz kursorsviras vienību**. Ja kamera noraida kustības komandu,
žurnāls to pasaka (`Patrola: kamera noraidīja kustības komandu (<reason>) — patrola darbojas, bet ne
vienmērīgi.`) nevis izliekas, ka patrola ir vienmērīga.

**Noturēt, nevis cīnīties.** Jebkura manuāla galvas kustība — **centrs**, preseta izsaukšana, vilkšana aiz
ass slīdņa — **aptur** patrolu, nevis divas vietas regulē viena pret otru. Tas pats
notiek, tiklīdz ieslēdzas **Deep Tracking**: tad galva ir vajadzīga. Abos gadījumos stāvokļa
rinda pasaka, *kāpēc* tā tika apturēta („manuāla galvas kustība", „darbojas izsekošana"). Viens klikšķis uz **Apturēt patrolu** atsāk
tajā pašā vietā, otrais to beidz pavisam.

**Kas nestrādā.** Kamēr patrola darbojas, galapunkti, ātrums un pietura ir **bloķēti** (to
maiņa darbības laikā saliektu darbojošos vadības cilpu pusceļā). *No* un *līdz* nedrīkst būt tā pati
vieta, un tukšs slots tiek ziņots, nevis klusām uz to tiek braukts. Patrola pieder
**kamerai** — tās iestatījums glabājas `settings.json` zem pakalpojuma kanāla nosaukuma, un kanāla
maiņa to pārņem (un aptur darbojošos patrolu).

### Izsekošanas nobīde (kadrējums Deep Tracking laikā)

Deep tracking pati centrē izsekoto personu. Trešdaļu likumam gan personai jābūt
**blakus** centram. Izvēles rūtiņa **Noturēt personu šajā vietā** to ieslēdz,
slīdņi `X` (pa labi/pa kreisi) un `Y` (uz augšu/uz leju) iestata vietu, un **Fiksētas pozīcijas** piedāvā tās pašas deviņas
vietas kā Insta360 lietotne.

**Vieta tiek iestatīta vienreiz; kamera to notur pati.** Izmaiņa nosūta `cmd 244 SET_PRESET_COMPOSITION`
**vienreiz** — komanda satur **punktu**, uz kura jāatrodas personas centram (kadra daļa, sk.
zemāk), kopā ar lietotnes **marķiera** ģeometriju (`0.0591 × 0.1051`); no tā brīža sekošanu veic pašas kameras
vadības cilpa. Datorā vairs nav slēgtas cilpas: agrāks būvējums sūtīja
mazus leņķa soļus ar 250 ms takti, un šie takti kamerai likās kā jauns tās paša
regulatora sākums un lika attēlam trīcēt. Kamera nekad neziņo kadrējumu atpakaļ (nav
`8318` ziņojuma), tāpēc saskarne pati vēro `0x85` izsekošanas taisnstūri, lai redzētu, vai vieta
patiešām ir trāpīta.

**Nobīde ir kadra daļās, nevis grādos.** `X = 0.15` nozīmē „pa labi par 0.15 no
kadra platuma" — un tas paliek tas pats kadrējums gan ar plato objektīvu, gan pie 22×
teleobjektīva; grādos tā pati vērtība būtu pavisam cits attēls, tuvinot. Slīdņi
darbojas ±0.45 (pie 0.45 persona atrodas gandrīz pie malas) un pēc noklusējuma ir 0. **Fiksētas pozīcijas** iestata
slīdņus uz vienu no deviņām vietām; tas pēc tam tiek nosūtīts caur tieši to pašu aprēķinu kā brīvā
precizēšana.

| Fiksētā pozīcija | x | y |
|---|---|---|
| Pa kreisi | 0.267 | 0.447 |
| Centrā | 0.470 | 0.447 |
| Pa labi | 0.674 | 0.447 |
| Augšā pa kreisi | 0.267 | 0.224 |
| Augšā | 0.470 | 0.224 |
| Augšā pa labi | 0.674 | 0.224 |
| Apakšā pa kreisi | 0.267 | 0.671 |
| Apakšā | 0.470 | 0.671 |
| Apakšā pa labi | 0.674 | 0.671 |

(x pa labi, y uz leju; tie ir lietotnes deviņi režģa punkti kā kadra daļas.)

**Stāvokļa rinda** zem bloka pasaka, kur vieta atrodas:

| Rinda | Nozīme |
|---|---|
| `Nobīde izslēgta.` | izvēles rūtiņa nav atzīmēta. |
| `Nav nobīdes — kamera centrē pati.` | ieslēgts, bet X un Y ir 0. |
| `Gaida Deep Tracking (taisnstūrim ir jābūt redzamam).` | ieslēgts, bet vēl nav izsekošanas taisnstūra. |
| `Vieta tiek iestatīta …` | komanda ir ceļā. |
| `Notur <spot> — kamera ir pārkadrējusi (<n>× iestatīts).` | izsekošanas taisnstūris pārvietojās uz vietu. |
| `Iestatīts: <spot> (<n>×) — kamera vēl nav manāmi pārkadrējusi.` | nosūtīts, bet taisnstūris (vēl) nav pārvietojies. |
| `Kamera neapstiprināja vietu — drīz tiks mēģināts vēlreiz (nevis cilpas ritmā, lai attēls paliktu stabils).` | neizdevies iestatījums tiek mēģināts vēlreiz ar augošām pauzēm (0.6 s, tad līdz 4 s), nevis ar cilpas takti. |

**Mērīts ierīcē (2026-12-07).** Ar mērķi pie `x 0.267 / y 0.447` subjekta taisnstūris pārvietojās
no `0.400 / 0.191` uz `0.149 / 0.111` un nostājās ar savu centru pie `0.295 / 0.454` — pieprasītā
vieta, simtdaļas kadra robežās. Augšējā rinda (`y 0.223`) tiek piegriezta pie kadra malas, kad
personas taisnstūris ir garš: marķieris to nevar sasniegt un kamera to piesprauž pie augšas — tā ir
pašas kameras uzvedība, nevis klienta kļūda, un to rāda arī lietotne. Tā kā
kamera nekad neziņo kadrējumu atpakaļ (nav `8318`), „pieņemts" nav „noturēts", tāpēc
saskarne pati vēro izsekošanas taisnstūri un raksta „ir pārkadrējusi" vai „vēl nav manāmi pārkadrējusi".
Un kreisā mala nav vieta: komanda grib **centra** punktu — sūtot personas
izmēru marķiera vietā, komanda izskatās, it kā tā neko nedara.

### Pa vietējo vadības endpoint

`POST /api/patrol/start`, `/api/patrol/stop` un `/api/patrol/toggle` pārslēdz patrolu (§19).
`GET /api/status` to stāvoklis parādās kā lauki **`Patrol`** („Patrolē starp slotu 1 ↔ slotu 3 …", nav,
kad patrola ir izslēgta) un **`TrackingOffset`** („X +0.15 / Y 0", nav bez darbojošas nobīdes) —
tāpēc vadības telpa var atšķirt „izslēgts" no „pakalpojums nezina šo lauku".

### Pārbaudes stāvoklis

Abi ir pārklāti ar **vienību testiem** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): patrolas taisnums un laiks, pagriešanās un apstāšanās, piespiedu
pauze, un nobīdes vietas aprēķins un stāvokļu pārejas.

**Mērīts ierīcē (2026-12-07).** Patrolas kursorsviras apmaiņa ir lineāra ar **0.0688 °/s uz
kursorsviras vienību** (kursorsvira 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), un nobīde tika mērīta pret reālu
personu: ar mērķi pie `x 0.267 / y 0.447` taisnstūris nostājās ar savu centru pie `0.295 / 0.454`.
Atvērts paliek tas, ka tie ir atsevišķi mērījumi — vai tas pats attiecas uz katru kadrējumu un
katru personu, ir nākamais mērīšanas solis, nevis pabeigts rezultāts.

---

## 24. Tūlītējais atkārtojums datorā

Kameras pēdējās sekundes atrodas pakalpojuma atmiņā un var tikt ierakstītas diskā kā klips ar
pogu spiedienu — neaiztiekot kameru un nepārtraucot ierakstu.

### Ieslēgšana

Buferis pēc noklusējuma ir **izslēgts** (tas aizņem atmiņu; kam tas nav vajadzīgs, tam par to nav jāmaksā).
Pakalpojums to ieslēdz ar diviem slēdžiem:

| Slēdzis | Nozīme |
|---|---|
| `--replay-seconds <n>` | loga garums sekundēs; `0` (noklusējums) nozīmē **izslēgts** |
| `--replay-dir <folder>` | mērķa mape; noklusējums ir `Clips` blakus pakalpojuma exe |

Buferēts tiek **kodētie** attēla dati (HEVC), nevis dekodētie kadri: 30 sekundes ir daži
megabaiti, nevis vairāki gigabaiti. Saglabāšana tikai pārkomplektē, tā **nepārkodē** atkārtoti — klips
ir bits uz bitu tieši tas, ko kamera nodeva.

### Saglabāšana

Trīs veidi, kā izdarīt vienu un to pašu:

* Poga **Saglabāt atkārtojumu** lietotnes *Ieraksts* blokā (redzama, tiklīdz pakalpojums darbojas
  ar buferi; bez bufera bloks netiek rādīts vispār).
* Saīsne **`Ctrl+Shift+R`** (`Ctrl+R` vien pats joprojām pārslēdz ierakstu).
* `POST /api/replay/save` pa vietējo vadības endpoint (§19) — piem., no Stream Deck vai Companion.

Klips vienmēr sākas ar **atslēgkadru**, tāpēc tas ir dekodējams no sava pirmā kadra. Faila nosaukums
satur saglabāšanas brīdi (`Replay_2026-12-06_11-04-33.mp4`) — ko cilvēki domā ar „tikko".
Buferis saglabāšanas laikā **netiek** notīrīts: divi atkārtojumi pēc kārtas ir parasta kustība, otrajam
nedrīkst būt tukšam.

Zem pogas lietotne rāda, cik daudz pašlaik ir buferēts (`28,4 s / 41,2 MB buferēti
(logs 30 s)`), pēdējā ierakstītā klipa ceļu — vai iemeslu, kāpēc pēdējais mēģinājums neizdevās (piem.,
„buferis ir tukšs", tūlīt pēc starta).

### Verifikācijas statuss

Buferis un remux ir pārklāti ar **vienību testiem** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
logs un baitu griesti, griezums pie atslēgkadra, īsāks pieprasījums, un klips bez atslēgkadra (tas
tad tiek atzīmēts kā tāds). Viens tests dzen remux **ar reālu ffmpeg** pāri testa failam un pārbauda
failu atpakaļ (ffprobe ziņo HEVC 1280×720, pilns dekodēšanas cikls noslēdzas).

**Pret reālu kameru vēl nav iedarbināts neviens atkārtojums** — tas ir nākamais mērīšanas solis.

---

## 25. Saskarne, krāsu pasaule un atiestatīšana

### Trīs izkārtojumi

Klientu var pārkārtot sadaļā **Virsma** galvenē — **Palīgs**, **Kokpits** un
**Studija**. Visi trīs izsauc **tās pašas funkcijas**; atšķiras tikai izkārtojums, un izvēle tiek
atcerēta.

| Izkārtojums | Ko tas rāda |
|---|---|
| **Palīgs** | trīs biežākās darbības priekšplānā — **Sākt ierakstīšanu** (apakšvirsraksts *kameras kartē*, vai **Apturēt ierakstīšanu**, *darbojas — apturēt šeit*), **Saglabāt pēdējās sekundes** (*tūlītējs atkārtojums no tiešraides attēla*) un **Izlīdzināt galvu** (*centrēt, pamodināt vai izsaukt presetu*). Statusa rinda seko kamerai (`Kamera tiek pārbaudīta …`, `Kamera <name> ir gatava — attēls darbojas ar <n> fps.`, `Kamera <name> ir savienota — attēls vēl nav parādījies.`, `Kamera <name> nav savienota — „Savienot Wi-Fi" atrodas sadaļā „Vairāk".`). Viss pārējais atrodas paplašinātājā **Vairāk — galva, preseti, attēla ceļš, savienojums, diagnostika**. |
| **Kokpits** | pilnais panelis — saturs aiz cilnēm **Kamera**, **Attēls**, **Diagnostika** un **Žurnāls**. Tas ir izkārtojums, ko apraksta §5. |
| **Studija** | vadība pa kreisi, liels tiešraides priekšskatījums pa labi. |

### Krāsu pasaule

Slēdzis **krāsu pasaule** atrodas galvenē (rīka padoms `Pārslēgt krāsu shēmu (pašlaik: …)`) un
cikliski pārslēdz **Kā Windows**, **Gaišs** un **Tumšs**. Tumšajā pasaulē Windows **virsrakstu joslas** tiek
iekrāsotas kopā ar logu — citādi virs tumša loga atrastos gaiša josla. Tēma tiek
lietota pirms pirmā loga uzzīmēšanas, tāpēc starta laikā nekas neuzmirdz baltā.

### Atiestatīšana katram logam

Katram iestatījumu logam ir poga **Atiestatīt**. Tā atgriež **šī loga laukus** to
noklusējuma vērtībās — neko citu. Tā vispirms jautā: *„Atjaunot visus šī loga laukus uz noklusējuma vērtībām? Sapārošana
ar kameru tiek saglabāta."* Kameras piesaiste tiek **saglabāta** (Wi-Fi atslēga, sapārotā kamera,
izvēlētais adapteris), un **nekas netiek saglabāts, pirms nenospiežat Saglabāt** — žurnāls tad skan *„Lauki atiestatīti uz
noklusējuma vērtībām — vēl nav saglabāti."* Neapdomātu atiestatīšanu joprojām var atcelt, aizverot logu
nesaglabājot.

Par galveno logu sk. §5; par patrolu un izsekošanas kadrējumu sk. §23.

---

LunaBridge ir neatkarīgs projekts, kas nav saistīts ar Insta360 (Arashi Vision Inc.).
„Insta360" un „Luna" ir Arashi Vision Inc. preču zīmes, šeit izmantotas tikai identifikācijai.
Licence: Apache-2.0.
