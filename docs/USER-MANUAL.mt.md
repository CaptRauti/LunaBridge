# LunaBridge — Manwal tal-Utent

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [**Malti**](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Agħżel wieħed mis-sitt stili integrati jew importa fajl .cube. Aġġusta l-intensità tal-effett (0–100 %) għall-kamera virtwali u għall-NDI.

Agħżel stil, itfi t-tqabbil u kklikkja “Apply to virtual camera and NDI”. Biex teditja l-istil, ikklikkja “Disable output and edit”. Jekk ma titfihx qabel, l-istil jibqa’ attiv fuq il-ħruġ sakemm jerġa’ jinbeda s-servizz. L-għodod ta’ monitoraġġ jidhru biss fil-previżjoni.

Dan il-manwal ikopri **it-triq kollha mill-installazzjoni sa stampa li qed timxi**: it-tqabbid tal-kamera,
il-konnessjoni mal-Wi-Fi tagħha, it-tħaddim tal-istampa f'OBS/Teams, il-moviment tar-ras, tieni kamera,
l-aġġornament awtomatiku, is-soluzzjoni tal-problemi u d-disinstallazzjoni. Japplika għal LunaBridge **1.1.5** u verżjonijiet aktar ġodda.

* Kopja stampabbli: `User-Manual.pdf` (tingħata fl-ZIP maġenb dan il-fajl)
* Gwida qasira tal-installazzjoni: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arkitettura u status tal-fażi: [`README.md`](../README.md)

---

## 1. X'inhu LunaBridge

L-**Insta360 Luna Ultra** tibgħat l-istampa diretta tagħha bħala stream HEVC fuq il-**Wi-Fi tagħha stess**
(`192.168.42.1`, TCP `6666`). LunaBridge jirċievi dak l-istream fuq **tieni adapter Wi-Fi**,
jiddekodifika fuq il-GPU u jippubblikah bħala **kamera virtwali**.

| Triq tal-kamera | Isem muri lill-applikazzjonijiet | maħsuba għal |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, applikazzjonijiet Win32 eqdem |

Iż-żewġ toroq juru l-istess stampa. Agħżel kwalunkwe apparat li toffri l-applikazzjoni.

Żewġ programmi huma involuti:

* **Servizz tal-Windows** (`lunabridge-service.exe`) — jippossjedi l-konnessjoni tal-kamera b'mod permanenti. Jaħdem mingħajr
  utent illoggjat u jibda awtomatikament mal-boot.
* **GUI ta' kontroll** (`LunaBridge.Client`) — status, tqabbid, sliders tar-ras, logs, aġġornamenti. Tista' tagħlaq
  it-tieqa f'kull ħin — **l-istampa tibqa'**, għax is-servizz ikompli jaħdem.

---

## 2. Rekwiżiti

| | |
|---|---|
| OS | Windows 10 **2004 jew aktar ġdid** (build 19041) jew Windows 11, 64-bit |
| Diska | ~1 GB ħieles fuq `C:` (programm, ffmpeg, runtime) |
| Drittijiet | **Amministratur għall-installazzjoni biss** (servizz + kamera virtwali) |
| Wi-Fi | **tnejn** adapters Wi-Fi — ara n-nota hawn taħt |
| .NET | **mhux meħtieġ** — l-applikazzjonijiet jiġu bir-runtime tagħhom |

> **Importanti: adapter Wi-Fi wieħed għal kull kamera.** LunaBridge jorbot ma' **adapter wieħed** (`--if-guid`,
> b'`--if-index` bħala fallback) u jżomm il-konnessjoni tiegħu mal-AP tal-kamera b'mod permanenti. Uża
> **tieni** adapter (stick Wi-Fi USB) u ħallih lill-kamera biss. Jekk tqabbad il-kamera fuq
> l-uniku adapter Wi-Fi tal-PC, dak l-adapter jitlef l-internet tiegħu — Windows ma jistax ikun fin-
> network tad-dar/uffiċċju u fin-network tal-kamera fl-istess ħin.
>
> **Il-binding isegwi l-interface GUID tal-adapter, mhux in-numru tiegħu.** Windows jassenja n-numru
> (`--if-index`) mill-ġdid f'kull bidu — wara reboot, reinstallazzjoni tad-driver jew plugġar mill-ġdid tal-
> istick USB l-istess adapter jista' f'daqqa jġorr wieħed differenti, u s-servizz ma jsibux aktar
> ("kein Adapter mit ifIndex …", l-istampa tibqa' sewda). Il-GUID ma jinbidilx. L-installer
> għalhekk jikteb it-tnejn fis-servizz; installazzjoni eqdem li taf biss `--if-index` tiġi
> aġġornata waħedha fil-ġirja li jmiss.

---

## 3. Installazzjoni

1. Niżżel `LunaBridge-<version>-win-x64.zip` mill-
   [paġna tar-rilaxx](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Iġbor f'folder **permanenti**, eż. `C:\Tools\LunaBridge-1.1.5`
   (mhux f'`Temp` — l-informazzjoni tad-disinstallazzjoni tipponta hemm).
3. Ikklikkja darbtejn fuq **`Install.cmd`** u kkonferma l-prompt **UAC**.

L-installer jivverifika l-pakkett (SHA256), jikkopja l-fajls lejn `C:\ProgramData\LunaBridge`
(subfolders `app`, `client`, `bin`; is-settings u l-logs jgħixu hemm ukoll), jirreġistra s-servizz tal-Windows
u l-kamera virtwali, u joħloq shortcuts tal-menu Start u tad-desktop. Tidher ukoll entrata
**Apps & Features**. M'hemmx tieni post: il-programm jaħdem kompletament minn
`C:\ProgramData\LunaBridge`, u s-shortcuts jippuntaw hemm ukoll.

> **SmartScreen.** Il-binaries mhumiex iffirmati (l-ebda ċertifikat tal-code-signing). Windows jirrapporta
> "publisher mhux magħruf" mal-ewwel bidu → **Aktar informazzjoni → Mexxi xorta waħda**. Dan hu mistenni.

L-installer huwa bilingwi (Ġermaniż/Ingliż, skont il-lingwa tal-wiri tal-Windows) u ripetibbli:
**l-installazzjoni mill-ZIP mill-ġdid hija t-triq tal-aġġornament** (ara §12).

---

## 4. L-ewwel ġirja

Ordni: **adapter → tqabbid → konnessjoni → stampa**. L-istampa tidher hekk kif il-konnessjoni titla'.

### 4.1 Agħżel il-karta Wi-Fi għall-kamera

1. Ixegħel il-kamera (batterija, mhux biss iċċarġjar).
2. Ibda l-**LunaBridge Client** (menu Start) → **Issettjar…**
3. Fil-blokk **"Adapter Wi-Fi għall-konnessjoni tal-kamera"** agħżel it-**tieni** adapter.
   "Uri biss adapters wireless" jaħbi LAN/Bluetooth, "Erġa' għabbi" jerġa' jaqra l-lista.
4. **Issejvja**. Ir-ringiela **Adapter Wi-Fi** tat-tieqa prinċipali issa turi l-adapter magħżul inkluż
   l-`ifIndex` tiegħu — dik hija l-mappa "din il-kamera tinsab fuq dan l-adapter".

Fin-naħa t'isfel tal-istess tieqa, **Lingwa** jaqleb l-interfaċċa (Ġermaniż/Ingliż); il-bidla
tidħol fis-seħħ wara li terġa' tinfetaħ it-tieqa.

Mingħajr karta Wi-Fi magħżula xejn mhu konness: ir-ringiela tal-istat tibqa' fuq
"(l-ebda adapter Wi-Fi magħżul — iftaħ is-Settings)".

### 4.2 Qabbad il-kamera (Bluetooth LE)

Fl-**Issettjar**, il-blokk **"Kamera u tqabbid (Bluetooth LE)"**:

| Qasam/buttuna | Tifsira |
|---|---|
| **Isem BLE** | fakultattiv. Il-kamera tirreklama biss tmiem in-numru tas-serje tagħha, eż. `9SVKRS`. Ħallih vojt = jittieħed l-aktar apparat b'saħħtu li joffri s-servizz `BE80` u jiġi vverifikat kontra l-informazzjoni tal-apparat tiegħu. |
| **SSID tal-kamera** | isem il-Wi-Fi tal-kamera, eż. `Luna Ultra 9SVKRS.OSC`. Jiġi stabbilit waqt it-tqabbid. |
| **Ibda t-tqabbid** | isib il-kamera fuq BLE u jaqra **l-SSID u l-password tal-Wi-Fi** minnha, u jaħżen it-tnejn. |
| **Ikkanċella** | jikkanċella tentattiv ta' tqabbid li jkun għaddej. |
| **Simulazzjoni (mingħajr kamera)** | ġirja tat-test mingħajr radju — soluzzjoni tal-problemi biss. |

**Il-kamera titlob l-approvazzjoni fuq id-display tagħha stess — ikkonferma hemm.** Ir-reġistru tat-tqabbid imbagħad juri eż.
`Imqabbda: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password moqri, 12 karattri)`. Il-password tinħażen
fis-settings u **mhijiex** miktuba fir-reġistru.

### 4.3 Qabbad

1. Fit-tieqa prinċipali agħfas **Qabbad** (jiġri awtomatikament mat-tnedija).
2. Jekk il-Wi-Fi tal-kamera għadha mhux konnessa, **is-servizz jingħaqad magħha waħdu mat-tnedija** (ara §7) —
   jew tagħfas **Qabbad il-Wi-Fi**.
3. **Kanal ta' kontroll: konness (pipe '…')** u **Vidjow: qed jaħdem … fps** jikkonfermaw it-tħaddim.
4. Agħżel il-kamera virtwali f'OBS/Teams/Chrome (§1) — l-istampa hemm.

---

## 5. It-tieqa prinċipali

It-tieqa tista' tiġi rranġata fi tliet modi taħt **Wiċċ** fil-header — **Assistent**, **Cockpit**
u **Studio** (it-tlieta joffru l-istess funzjonijiet; §25 jgħaddi minnhom). Ħdejhom l-iswiċċ tal-**iskema tal-kuluri**
iċekken **Kif Windows** / **Ċar** / **Skur** u jerġa' jpitter it-title bars tal-Windows
flimkien mat-tieqa.

Il-bqija ta' dan il-kapitlu jiddeskrivi l-arranġament **Cockpit**. Il-kontenut tiegħu jinsab wara erba' tabs —
it-tab **Kamera** jżomm il-kontrolli tal-kamera (status, vidjow, reġistrazzjoni, tracking u ras), it-
tab **Stampa** s-settings tal-istampa (§18), it-tab **Dijanjostika** l-istat tal-istampa u tal-
istream, u t-tab **Log** ir-reġistru. L-oqsma tas-servizz u tal-konnessjoni jinsabu fi grupp li jintwew
tagħhom stess **taħt it-tabs** (fl-arranġament **Assistent** kollox ħlief it-tliet
buttuni l-kbar jinsab taħt *Aktar*).

### L-arranġament Assistent

**Assistent** iqiegħed it-tliet azzjonijiet l-aktar komuni quddiem:

| Buttuna | Sottotitlu |
|---|---|
| **Ibda r-reġistrazzjoni** (jew **Waqqaf ir-reġistrazzjoni**, waqt li tkun għaddejja) | *fuq il-karta tal-kamera* / *qed jimxi — waqqaf hawn* |
| **Issejvja l-aħħar sekondi** | *instant replay mill-istampa live* |
| **Allinja r-ras** | *iċċentra, qajjem jew iġbed preset* |

Fuqhom linja tal-istat issegwi l-kamera — `Il-kamera qed tiġi ċċekkjata …`, `Kamera <name> lesta — l-
istampa qed timxi b'<n> fps.`, `Kamera <name> konnessa — l-istampa għadha pendenti.` jew
`Kamera <name> mhix konnessa — "Qabbad il-Wi-Fi" jinsab taħt "Aktar".` Kollox ieħor — ras, presets,
triq tal-istampa, konnessjoni, dijanjostika u l-log — jintwew taħt l-expander **Aktar — ras,
presets, triq tal-istampa, konnessjoni, dijanjostika**. **Cockpit** huwa l-arranġament li jiddeskrivi l-bqija ta'
dan il-kapitlu; **Studio** iqiegħed il-kontroll fuq ix-xellug u preview kbir fuq il-lemin.

### Status

| Ringiela | Tifsira |
|---|---|
| **Servizz** | stat tas-servizz: `Servizz tal-Windows qed jaħdem` / `Servizz tal-Windows waqaf` / `servizz tal-Windows qed jibda …` / `servizz tal-Windows qed jieqaf …` / `l-ebda servizz tal-Windows (build tal-iżvilupp)` |
| **Kanal ta' kontroll** | il-konnessjoni ta' din it-tieqa mas-servizz: `konness (pipe '…')` jew `mhux konness — ibda s-servizz, imbagħad agħfas Qabbad` |
| **Vidjow** | daqs tar-ring, frame rate u frames miktuba tat-triq tal-kamera attiva (`Ring 3×720 · @ 30 fps · 1234 frames miktuba`) |
| **Anglu tar-ras** | l-aħħar pożizzjoni tal-ras moqrija (`roll 0,0° · pitch 0,0° · yaw 0,0°`); qabel l-ewwel "Aqra l-angoli" taqra `(mhux fl-istat — staqsi b'"Aqra l-angoli"')` |
| **Adapter Wi-Fi** | l-adapter marbut + `ifIndex` — dan hu li jiddistingwi żewġ kameras; mingħajr għażla `(l-ebda adapter Wi-Fi magħżul — iftaħ is-Settings)` |
| **Kamera** | kamera mqabbda (isem/numru tas-serje) jew `(mhux imqabbad)` |
| **NDI** | stat tal-output NDI: `attiv (1 receiver)` / `attiv (waiting for receivers)` / `off` / `runtime not found` / `mhux magħruf`. Sakemm ir-runtime jkun nieqes, buttuna **Niżżel ir-NDI runtime** ħdejn il-linja tiftaħ il-paġna uffiċjali (ndi.video). Dettalji: §17. |
| **Ħardwer** | dak li tirrapporta l-**kamera stess**: `batterija 99 % · SD liberu 100 GB minn 128 GB · jista' jirrekordja 1:30 · kamera 38 °C`. Jintwerew biss valuri rrapportati — jekk il-kamera għadha ma bagħtit xejn, taqra `għadha l-ebda rapport mill-kamera` minflok 0. Il-linja ssir **oranġjo** b'batterija taħt 15 %, karta kważi mimlija jew temperatura għolja tas-sensor (reġistrazzjoni hija aħmar, twissija hija oranġjo — toħloqx konfużjoni bejniethom). L-istess valuri jidhru fi `GET /api/status` meta l-endpoint ta' kontroll lokali jkun mixgħul. Dettalji: §20. |
| **Kwalità tal-immaġni** | dak li s-servizz **tassew** jikkalkula: `off`, jew eż. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Il-flags jgħixu fir-reġistrazzjoni tas-servizz u s-servizz biss jafhom — l-app sempliċement tirriflettihom hawn. Servizz wisq antik biex ikun jaf il-qasam jirrapporta `mhux magħruf (servizz anzjani)` minflok linja stmata. Dettalji: §18. |

### Vidjow

* **Agħti lura d-display** — jirritorna d-display tal-kamera; il-live view jieqaf.
* **Erġa' ġib il-vidjow** — iġib lura l-live view wara li jkun irrilaxxat id-display.
* Nota fit-tieqa: id-display tal-kamera u l-istampa live jeskludu lil xulxin fil-build
  attwali ta' LunaBridge. Jekk **it-tnejn fl-istess ħin** huwiex possibbli hija **punt ta' verifika miftuħ** ta' din il-fażi
  tal-proġett (l-app Android tal-kamera tista' tagħmel it-tnejn; għal LunaBridge għadha ma ġietx imkejla). Dettalji: §9.

### Reġistrazzjoni u tracking

| Element | Effett |
|---|---|
| **Ibda r-reġistrazzjoni** / **Waqqaf ir-reġistrazzjoni** | reġistrazzjoni **fuq il-kamera** bl-issettjar magħmul hemmhekk — l-istampa live tibqa' għaddejja. Il-linja **Reġistrazzjoni:** turi `lesta`, `reġistrazzjoni <name>, <n> s` (lampa ħamra) u wara l-waqfa `Reġistrazzjoni salvata: <path>` — dik il-path hija **fuq il-kamera**, mhux fuq il-PC. |
| **Ibda d-Deep Tracking** / **Waqqaf id-Deep Tracking** | bħal pressa waħda fuq il-joystick tal-kamera: il-kamera tfittex is-suġġett waħedha u ssegwih. Il-linja **Deep Tracking:** turi `off` jew `attiv <values>`. |

### Preview dirett fl-app

* **Uri l-preview** juri l-istampa tal-kamera **ġewwa t-tieqa** (l-istess frames bħal f'OBS, imma
  mingħajr ma jintbagħat xejn barra). Il-preview jaqra l-istess memorja tal-immaġni li tuża l-kamera virtwali,
  u għalhekk stream, preview u reġistrazzjoni jaħdmu fl-istess ħin; il-kaxxa segwita tinġibed fuq
  bil-kulur aħmar. Mingħajr stampa tgħid `għad m'hemmx memorja tal-immaġni mis-servizz`.

Reġistrazzjoni, deep tracking u preview fid-dettall: §10.

### Servizzi u konnessjoni (servizz, konnessjoni, kwalità tal-immaġni, ġeometrija)

Dawn il-buttuni u l-oqsma jinsabu fl-arranġamenti **Cockpit** u **Studio** fil-grupp li jintwew
**Servizzi u konnessjoni — servizz, konnessjoni, kwalità tal-istampa, ġeometrija** taħt it-tabs; fl-
**Assistent** huma taħt *Aktar*. It-tab **Dijanjostika** ħdejhom juri l-istat tal-
istampa u tal-istream.

| Buttuna/qasam | Effett |
|---|---|
| **IP tal-kamera** | default `192.168.42.1` — ibdel biss jekk il-kamera twieġeb fuq indirizz ieħor. |
| **Qabbad** | iqabbad din it-tieqa mas-servizz li qed jaħdem (awtomatiku mat-tnedija). |
| **Qabbad il-Wi-Fi** | iqiegħed l-adapter ta' din il-kamera lura fuq il-Wi-Fi tal-kamera mingħajr ma jiftaħ l-issettjar tal-Wi-Fi tal-Windows (juża l-profil tal-Windows salvat). Is-servizz diġà jipprova dan mat-tnedija — il-buttuna hija għal konnessjoni li nqatgħet wara. |
| **Ibda s-servizz** / **Waqqaf is-servizz** | jibda/jwaqqaf is-servizz tal-Windows (it-tnedija tista' teħtieġ drittijiet ta' amministratur). Jekk diġà qed jaħdem, xejn ma jiġri. |
| **Erġa' ibda l-vidjow** | għajnuna ta' emerġenza meta l-istampa tiffriża. |
| **Waqqaf il-vidjow** | itemm it-trasmissjoni live b'mod nadif — il-kamera terġa' tieħu d-display tagħha. |
| **Kwalità tal-immaġni tas-servizz** | drop-down ta' profili lesti (720p kif kien, 1080p Lanczos, b'CAS sharpening jew mingħajru, bil-GPU jew mingħajru, 1440p) flimkien mal-buttuna **Applika**. Il-lista hija ssettjata għall-istat **attwali** tas-servizz: biss meta pipeline *u* daqs tal-istampa jaqblu eżattament ma' profil jiġi ppreżelezzjonat; inkella xejn mhu magħżul u l-linja ta' taħt tgħid dak li jirrapporta s-servizz — profil ippreżelezzjonat b'mod ħażin ikun pretensjoni dwar settjar li mhux qed jitħaddem. **Applika** jitlob drittijiet ta' amministratur (UAC), jerġa' jibda s-servizz (l-istampa taqa' għal ftit sekondi) u jkun disponibbli għall-verżjoni **installata** biss. Dettalji: §18. |

**Istanza waħda għal kull kamera.** Is-servizz normalment jaħdem fl-isfond b'mod awtomatiku.

### Ras tal-kamera

Iġbed slider u ħoll — ir-ras tiċċaqlaq lejn dik il-pożizzjoni. Is-sliders iżommu l-valuri
**mitluba**, ir-ringiela tal-angolu ta' fuq turi l-pożizzjoni **attwali**.

| Element | Tifsira |
|---|---|
| **Pan** | −180° … +180°. 0° hija 'l quddiem, ±180° 'l wara. Bejn madwar −58° u −120° hemm **settur imblukkat** (end stop); il-valuri lil hinn minnu (sa −180°, wara x-xellug) jintlaħqu billi tikklikkja direttament. |
| **Tilt** | −60° … +90°. Taħt −60° ir-ras tiltaqa' mal-end stop tagħha, u għalhekk is-slider jispiċċa hemm. |
| **Lenti** | **Wiesa'** jew **Lenti tele** — liema waħda hija mmuntata. Il-lenti tele ċċaqlaq il-window **kollu** taż-zoom: 4.5× … 22.5× minflok 1× … 15×. Il-firxa tas-slider u l-punti tal-passi jsegwu dan. Il-qari jibqa' fl-iskala tal-lenti stess; is-servizz jikkonvertih għall-kamera (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), inkella l-kamera ma taċċettax il-valur. |
| **Zoom** | 1× … 15× fuq il-lenti wiesa', 4.5× … 22.5× bil-lenti tele. Il-kamera għandha punti tal-passi fissi (wiesa' 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); fil-battal il-firxa hija **kontinwa**. L-istess kmand bħall-zoom bar tal-app (cmd 9). Il-lenti tiżdied bil-mod (ramp) minflok taqbeż — il-linja ta' taħt turi l-valur **moqri lura mill-kamera**, moqri sakemm joqgħod. Il-valuri barra l-window jiġu **injorati** mill-kamera, mhux illimitati — u għalhekk is-slider jispiċċa hemm. |
| **Zoom 1×** (**Zoom 4.5×** bil-lenti tele) | lura għall-bidu tal-window taż-zoom — il-valur li l-kamera nnifisha taqa' lura għalih meta jinbidel il-mod. |
| **Aqra l-angoli** | jaqra l-pożizzjoni kurrenti lura mill-kamera. |
| **Iċ-ċentru (0°/0°/0°)** | jiċċaqlaq lejn il-pożizzjoni ċentrali. |
| **Qajjem ir-ras** | iqajjem ras rieqda. Ras rieqda **tinjora l-kmandi tal-pożizzjoni** u tirrapporta l-ħmerija — qajjem l-ewwel, imbagħad aqra. |
| **Ċaqlaq ir-ras b'mod live waqt li s-slider jinżamm** | ir-ras issegwi waqt li tkun qed tiġbed (max. ~20 kmandi/s); mingħajr il-marka tiċċaqlaq biss meta tħoll. |

Roll (rotazzjoni) **m'għandux funzjoni** fuq dan l-apparat.

### Log

Kull azzjoni u kull tweġiba tas-servizz, inkluża l-awtomazzjoni tal-Wi-Fi. **Ħassar** jikklerja l-pannell,
**Scroll awtomatiku** iżomm l-iktar linja ġdida viżibbli.

### Verżjoni, aġġornament, logs, disinstallazzjoni, għajnuna

| Element | Effett |
|---|---|
| **Verżjoni** | build installat (mill-fajl `VERSION` maġenb l-EXE). |
| **Iċċekkja għal aġġornamenti fil-bidu** / **Iċċekkja issa** | ifittex l-aħħar build fuq GitHub u jinstallah fuq talba (§12). |
| **Għajnuna** | tiftaħ il-gwida qasira ġewwa l-app: sitt passi sal-istampa, għajnuna Wi-Fi, soluzzjoni tal-problemi — flimkien ma' buttuni għal dan il-manwal bħala PDF u għall-folder li jinsab fih. Taħdem mingħajr internet, jiġifieri anki fil-WLAN tal-kamera. |
| **Esporta l-logs (ZIP)…** | jiġbor il-log tal-GUI, is-settings, l-istat tal-kamera, id-data tal-adapter/network u l-logs tas-servizz f'**fajl ZIP wieħed** — dak hu l-attachment għal talba ta' support. |
| **Iddiżinstalla…** | ineħħi s-servizz u l-kamera virtwali; is-settings fi `C:\ProgramData\LunaBridge` jinżammu. |

---

## 6. Tieni kamera (adapter proprju, servizz proprju)

Kull Luna Ultra jkollha **l-adapter Wi-Fi tagħha stess** u **s-servizz tagħha stess**; iż-żewġ kameras huma
`192.168.42.1`, u l-adapter biss (`ifIndex`) jiddistingwihom.

1. Qabbad it-tieni kamera mat-**tieni** adapter (settings, §4.1/§4.2).
2. Mexxi **`Zweite-Kamera.cmd`** mill-ZIP **bħala amministratur**.
   Jistaqsi biss għall-**index tal-adapter** (default `46` = `WLAN 4`) u l-**SSID tat-tieni
   kamera** (Enter = jidderiva mill-profili tal-Windows salvati). Dan joħloq is-servizz
   **`LunaBridge 2`** bil-kamera virtwali `LunaBridge 2 Virtual Camera`.
3. Fis-client aqleb bejn il-kameras fil-parti ta' fuq (**Immaniġġja l-kamera:**) — ir-ringiela **Adapter Wi-Fi**
   turi liema kamera tinsab fuq liema adapter.

> Żewġ kameras fuq **adapter wieħed** ma jaħdmux: Windows jista' jkun fi network wieħed biss għal kull adapter.
> Il-konnessjoni mbagħad taqa' jew it-tqabbid ma jwassal imkien.

Mir-repository (żvilupp) dan huwa
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) b'`-IfIndex` u `-WlanSsid`.

---

## 7. Awtomazzjoni tal-Wi-Fi u konnessjonijiet maqtugħa

Is-servizz jippossjedi l-konnessjoni tal-kamera — anki bejn reboots tal-PC.

**Mat-tnedija tas-servizz:**

1. Il-Wi-Fi tal-kamera **diġà konness** → xejn x'isir, il-log jgħid hekk
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. **Mhux konness** u l-SSID huwa magħruf (`--wlan-ssid`, issettjat mill-installer mit-tqabbid) →
   il-**profil tal-Windows salvat** jiġi konness u s-servizz jistenna l-konnessjoni
   (default sa 20 s, `--wlan-timeout-ms`).
3. **L-ebda** SSID mhu ssettjat → is-servizz jiddervih mill-profili tal-Windows salvati. Jekk **tnejn** networks
   tal-kamera huma salvati **ma jistmax** — il-log jelenka t-tnejn u jsemmi l-iswiċċ:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Waqt li jkun għaddej — l-awtomazzjoni tirrepeti:**

Il-konnessjoni mat-tnedija hija biss l-ewwel tentattiv. **Sakemm ma tasal l-ebda stampa**, is-servizz jerġa' jipprova
**darba kull minuta** (`--wlan-retry-sec`, default `60`; `--no-wlan-retry` jitfih) — hekk tista'
ixegħel il-kamera aktar tard mingħajr ma tagħfas xejn. Waqt li l-istampa tkun għaddejja, is-servizz
ma jistaqsi xejn u ma jikteb xejn.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Biss l-**ewwel** falliment ta' ġirja jġorr il-ħjiel sħiħ; ir-ripetizzjonijiet isemmu r-raġuni biss
(dan il-manwal ma jirrepetix ruħu kull minuta). Ladarba jaħdem, il-linja tal-konnessjoni tidher fil-
log — l-istampa tista' tiġi issa.

**Jekk il-konnessjoni taqa' aktar tard**, il-buttuna **Qabbad il-Wi-Fi** fit-tieqa prinċipali terġa' tikkonnettjaha —
mingħajr l-issettjar tal-Wi-Fi tal-Windows. In-network irid ikun ġie **konness manwalment darba**: Windows
isalva l-profil mal-ewwel tqabbid, u biss profili bħal dawn jistgħu jiġu konnessi mis-servizz.

**Messaġġi fil-log** (dawk importanti — eżattament kif jidhru fit-tieqa):

| Messaġġ | Tifsira / x'għandek tagħmel |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | konnessjoni għaddejja. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | kollox sew, l-ebda azzjoni meħtieġa. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | konnessjoni rnexxiet. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | il-kamera qatt ma ġiet konnessa manwalment fuq dan l-adapter (jew l-SSID huwa żbaljat). In-networks elenkati għandhom ikunu tal-kamera — inkella tkun magħżula l-karta Wi-Fi ħażina. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapter nieqes/diżattivat jew imdaħħal fi PC ieħor. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera mitfi, barra mill-firxa, jew l-AP tagħha għadu ma tela'x. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | qabbad (§4.2) jew daħħal l-SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows irrifjuta l-konnessjoni (eż. profil miksur) — ikkonnettja n-network manwalment darba, imbagħad erġa' pprova. |

Is-**servizz** jirrapporta l-istess awtomazzjoni fil-log tiegħu stess (`C:\ProgramData\LunaBridge\logs`,
prefissat b'`[wlan ]`). Tnejn minn dawn il-linji huma importanti għas-setup, għax jiġru mat-tnedija u
ma jidhrux fit-tieqa:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Aktar linji tas-servizz: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

L-awtomazzjoni **mhijiex sostitut għall-issettjar tal-Windows**: tuża profili eżistenti imma
ma toħloq l-ebda wieħed. Wara l-ewwel tqabbid ma għandekx bżonn aktar il-lista Wi-Fi tal-Windows.
Itfiha b'`--no-wlan`.

---

## 8. Tħaddim mingħajr il-GUI (servizz bl-idejn)

Is-servizz huwa applikazzjoni tal-Windows ordinarja u jista' jinbeda direttament:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

L-iswiċċijiet ewlenin:

| Iswiċċ | Tifsira |
|---|---|
| `--ip` | indirizz tal-kamera, default `192.168.42.1` |
| `--if-index` | **adapter Wi-Fi għal din il-kamera** — mingħajru, żewġ kameras ma jistgħux jiġu distinti. Fallback biss: in-numru jista' jinbidel wara reboot |
| `--if-guid` | **binding stabbli tal-adapter** — interface GUID tal-istess adapter (`Get-NetAdapter \| fl InterfaceGuid`). Jirbaħ fuq `--if-index`; jekk l-adapter ikun nieqes, japplika l-index |
| `--wlan-ssid` / `--wlan-profile` | ikkonnettja n-network tal-kamera (profil) mat-tnedija |
| `--wlan-timeout-ms` (default 20000) / `--no-wlan` | ħin ta' stennija tal-konnessjoni / itfi l-awtomazzjoni |
| `--wlan-retry-sec` (default 60) / `--no-wlan-retry` | erġa' kkonnettja waqt li jkun għaddej / l-ebda ripetizzjoni |
| `--ffmpeg` | path għal `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | kamera virtwali |
| `--no-vcam` | stream/decode biss, l-ebda kamera virtwali (dijanjostika) |
| `--log <file>` | fajl tal-log |
| `--no-rewake` | itfi l-awtomazzjoni tar-re-wake tar-ras (§11) |
| `--no-stall` / `--no-stall-wake` | stall watchdog mitfi / mingħajr is-sellum tal-wake (§9) |
| `--stall-rebuild <n>` | wara n tentattivi falluti, erġa' ibni s-sessjoni TCP (default 6 ≈ 30 s, `0` = mitfi) |
| `--seconds <n>` | oħroġ wara n sekondi (0 = kompli) — għat-testijiet |

Mingħajr `--service` l-istess EXE jaħdem bħala proċess tal-console u jibqa' kontrollabbli mill-GUI.

---

## 9. Display u stampa diretta

* **Agħti lura d-display** jirrilaxxa d-display tal-kamera, **Erġa' ġib il-vidjow** jerġa' jieħdu.
* Malli jibda l-live is-servizz jibgħat il-kmand **118 `{1:5}`** (jiftaħ ir-ras) u **qatt**
  118 `{1:1}` (il-"fold for album" tal-app).
* **Jekk ir-ras xorta tipparkja** (standby, stampa ċatta/griża) is-servizz jinduna bih mill-frames
  dekodifikati hu stess (`ParkedFrameDetector`) u jerġa' jqajjem ir-ras — l-iktar attentat wieħed kull 15 s.
  Itfi b'`--no-rewake`.
* **Jekk l-istampa tieqaf filwaqt li l-kanal ta' kontroll jibqa' jwieġeb** (il-counter `frames=` f'
  `service.log` jieqaf jikber, `connected=True`, u l-kamera tikkonferma kull kmand), it-triq tal-live
  hija mblukkata **ġewwa l-kamera** — mhux ir-ring, mhux il-kamera virtwali, mhux il-Wi-Fi. Is-servizz
  jeskala waħdu, pass wieħed kull 5 s: `cmd 1`, mit-tielet attentat ukoll it-taraġ tal-qajma
  (226/248/118), u minn `--stall-rebuild` (default: is-sitt attentat, jiġifieri wara madwar 30 s)
  **is-sessjoni TCP titwaqqa' u tinbena mill-ġdid**. Sessjoni ġdida biss terġa' tibni t-triq tal-live
  tal-kamera (imkejjel 2026-12-01: waqfien ta' sitt minuti ntemm hekk kif inqajmet sessjoni friska). Kull pass
  jiġi rreġistrat bħala linja `[stall]` (§14); itfi b'`--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Barra minn hekk il-kamera tipparkja waħedha bil-**timer Auto Power Off** tagħha meta ma tkunx qed taħdem l-ebda sessjoni —
  issettjah fuq *Never* fuq l-apparat jekk ir-ras trid tibqa' barra.
* **Punt miftuħ:** jekk id-display tal-kamera u l-vidjow dirett humiex possibbli **fl-istess waqt**.
  Huwa stabbilit li l-app Android tal-kamera tista' tagħmel it-tnejn f'daqqa; għal LunaBridge dan għadu
  ma ġiex imkejjel. In-nota tal-klijent tifformulah bħala **proprjetà tal-apparat** ("Id-display tal-kamera
  stess u l-vidjow dirett jeskludu lil xulxin fuq l-apparat — il-kamera hija mibnija hekk, u
  l-app uffiċjali taġixxi bl-istess mod.") — biss is-sejba ta' **LunaBridge** hija sostnuta
  s'issa; l-istqarrija dwar l-apparat innifsu tibqa' miftuħa sakemm tiġi mkejla.

---

## 10. Reġistrazzjoni, deep tracking u preview dirett

Dawn it-tliet kontrolli jmexxu l-**kamera**, mhux il-PC. Jgħaddu mis-servizz (§5, "kanal ta'
kontroll") — l-app tal-kamera stess **mhijiex** meħtieġa. B'żewġ kameras dejjem japplikaw għal dik
magħżula fil-quċċata: agħżel il-kamera, agħfas **Qabbad**, imbagħad uża l-buttuni.

### Reġistrazzjoni

| Element | Effett |
|---|---|
| **Ibda r-reġistrazzjoni** | tibda r-reġistrazzjoni **fuq il-kamera**; il-vidjow dirett ikompli għaddej |
| **Waqqaf ir-reġistrazzjoni** | itemmha u tirrapporta l-isem tal-fajl; il-fajl jibqa' fuq il-kamera |
| **Reġistrazzjoni:** | linja tal-istat b'lampa: `lesta` (lampa griża), `reġistrazzjoni <name>, <n> s` (lampa **ħamra**), wara l-waqfien `Reġistrazzjoni salvata: <path>` (lampa griża) |

* **Ir-reġistrazzjoni sseħħ fuq il-kamera, bl-issettjar magħmul hemmhekk** (riżoluzzjoni, frame rate,
  format). LunaBridge tibgħat biss "start"/"stop" — **m'hemmx** issettjar tar-reġistrazzjoni fl-app.
  Jekk trid 4K jew frame rate differenti, issettjah fuq il-kamera.
* **Il-vidjow dirett u r-reġistrazzjoni ma jeskludux lil xulxin** (imkejjel 2026-12-04: ~30 fps bla
  bidla waqt ir-reġistrazzjoni, is-sessjoni tibqa' miftuħa). L-istampa li tmur lejn l-OBS tibqa' għaddejja.
* **Il-fajl jinsab fuq il-karta tal-memorja tal-kamera, mhux fuq il-PC.** Il-passa murija hija
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — apposta ma teżistix fis-sistema tal-fajls
  ta' Windows. Biex tiksebha: qabbad il-kamera bl-USB jew uża l-app tal-kamera stess.
* **L-isem tal-fajl jasal bħala messaġġ separat**, madwar tliet sekondi **wara** l-kmand tal-waqfien —
  mhux bħala tweġiba tiegħu. Linja vojta għal ftit mhijiex żball.
* Meta ma tkunx għaddejja reġistrazzjoni, il-waqfien jirrapporta `Ir-reġistrazzjoni ma sseħħx (…)`; il-kmand
  imbagħad ma jagħmel xejn.

### Deep tracking

| Element | Effett |
|---|---|
| **Ibda d-Deep Tracking** | bħal **pressa waħda fuq il-joystick tal-kamera**: il-kamera tfittex is-suġġett waħedha u ssegwih |
| **Waqqaf id-Deep Tracking** | iwaqqaf is-segwitu |
| **Deep Tracking:** | `mitfi` jew `attiv <values>` bil-valuri rrapportati mill-kamera (`x=0.43 y=0.32 w=0.11 h=0.25`, kollha 0…1, relattivi għall-istampa) |

* **Sejbien, mhux għażla manwali.** Il-kamera ssib is-suġġett permezz tad-detezzjoni tal-oġġetti/wiċċ.
  Li tpinġi kaxxa bl-idejn (tagħżel mira) hija ħaġa differenti u mhijiex użata hawn.
* **Wara l-waqfien il-kamera tibqa' tinduna** u tirrapporta kaxxa — imma **ma tibqax issegwi
  s-suġġett**. Il-linja tal-istat terġa' lura għal `mitfi`. Li taqra "kaxxa ġejja" bħala "it-tracking għaddej"
  tagħtik tracking imwaqqaf b'mod ħażin.
* Eżatt wara l-konnessjoni, il-bidu jista' jiġi **kmieni wisq**; il-kamera tirrifjutah b'raġuni
  (`It-tracking ma jaqbadx (…)`). Erġa' agħfas biss.
* Il-kaxxa segwita tinġibed bħala **frejm aħmar** fil-preview dirett (hawn taħt) — biss waqt li jkun
  għaddej it-tracking.

### Preview dirett fl-app

* **Uri l-preview** juri l-istampa tal-kamera **ġewwa t-tieqa** (madwar 230 px għoli) — biex tiċċekkja
  l-framing, il-fokus u t-tracking mingħajr ma taqleb għall-OBS.
* Il-preview jaqra **l-istess memorja tal-immaġni li timla l-kamera virtwali**; ma jagħmilx **talba
  oħra tal-vidjow** lill-kamera (il-kamera twarrab talba oħra). Għalhekk il-istream, il-preview
  u r-reġistrazzjoni jgħaddu fl-istess waqt.
* Jekk jgħid `għad m'hemmx memorja tal-immaġni mis-servizz`, għadha ma nbniet l-ebda stampa — il-preview
  u l-istream jaslu flimkien. L-istampa tintwera biss, **mhux** issejvjata u mhux mibgħuta mkien; dak
  li jirċievu l-OBS/Teams hija l-istess sekwenza ta' frames.
* Il-linji tal-log tas-servizz jibqgħu bil-**Ġermaniż** anki fl-app bil-Malti (`service.log`), eż.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Ngħixu mar-ras

* Ras rieqda: agħfas **Qajjem ir-ras** l-ewwel, imbagħad **Aqra l-angli** — il-**valur moqri lura** huwa
  l-prova, mhux it-tweġiba għall-kmand.
* Wara perjodu itwal ta' mistrieħ il-kamera tipparkja waħedha; is-servizz iqajjimha fl-istampa li jmiss (§9).
* Il-pożizzjonijiet jingħataw fi gradi; jintlaħqu pan −180…+180° (settur imblukkat −58…−120°),
  tilt −60…+90°, roll mingħajr funzjoni.

---

## 12. Aġġornament

* **Awtomatiku:** "Iċċekkja għal aġġornamenti fil-bidu" (default) jiċċekkja l-paġna tar-rilaxx ta'
  GitHub. Jekk teżisti build aktar ġdida tinġibed, il-**checksum SHA256** tagħha jiġi vverifikat, l-arkivju
  jitħall u l-installer jinbeda bl-UAC. LunaBridge titwaqqaf qabel u terġa' tibda wara. L-issettjar f'
  `C:\ProgramData\LunaBridge` jinżamm.
* **Manwali:** niżżel iż-ZIP il-ġdida, ħollha, wettaq `Install.cmd` — l-installer jirrikonoxxi l-
  installazzjoni eżistenti u jżomm ir-rabtiet tal-adapter (`--if-guid`, flimkien ma' `--if-index` bħala
  l-fallback) u l-mira tal-Wi-Fi (`--wlan-ssid`). Jekk l-installazzjoni eżistenti taf biss `--if-index`,
  l-installer jiddeduċi l-GUID minnu waqt li l-adapter jibqa' jwieġeb taħt dak in-numru.
  Fajls identiċi fil-byte ma jiġux mittiefsa, u għalhekk l-aġġornament fuq installazzjoni li qed taħdem jaħdem.
* **Nuqqas ta' qbil fil-checksum** → **xejn** ma jiġi installat (protezzjoni kontra downloads miksura). Niżżel
  iż-ZIP mill-paġna tar-rilaxx mill-ġdid.

---

## 13. Diżinstallazzjoni

* **Iddiżinstalla…** fil-klijent (tneħħi s-servizz u l-kamera virtwali) **jew**
* **`Uninstall.cmd`** miż-ZIP mħollija **bħala amministratur** **jew**
* **Apps & Features** → *LunaBridge*.

L-issettjar, il-logs u t-tqabbid tal-kamera maħżun jgħixu f'`C:\ProgramData\LunaBridge` u jinżammu
apposta — għat-tneħħija kompluta ħassar dak il-folder manwalment.

---

## 14. Logs, dijanjostika, appoġġ

**`Diagnose.cmd`** (fiż-ZIP) jiġbor rapport tal-istat tal-PC (build ta' Windows, servizzi,
adapters, kamera virtwali) u jiktbu ħdejn l-iskript. **Esporta l-logs (ZIP)…** fil-klijent
jiġbor barra minn hekk il-log tal-GUI, is-settings, l-istat tal-kamera u l-logs tas-servizz.

Għal talba ta' appoġġ jekk jogħġbok waħħal **ZIP wieħed** tal-esportazzjoni u ddikjara:

1. liema pass ifalli (installazzjoni / tqabbid / Wi-Fi / stampa / kamera virtwali),
2. liema build tal-kamera (numru tas-serje) u liema adapter (il-linja `Adapter Wi-Fi`),
3. il-messaġġ tal-log **kelma b'kelma** — għal problemi tal-Wi-Fi il-linja minn §7 (is-servizz jirreġistra bil-Ġermaniż).

---

## 15. Soluzzjoni tal-problemi

| Sintomu | Kawża probabbli | Rimedju |
|---|---|---|
| `Kanal ta' kontroll: mhux konness` | is-servizz mhux qed jaħdem | **Ibda s-servizz** (amministratur), imbagħad **Qabbad**. |
| L-ebda stampa fl-OBS/Teams | apparat ħażin magħżul, jew is-servizz waqaf | iċċekkja l-lista tal-apparati (§1), **Erġa' ibda l-vidjow**. |
| L-istampa tibqa' sewda, ir-ras mitwija | il-kamera fi standby | **Qajjem ir-ras**, issettja `Auto Power Off` fuq *Never*. |
| It-tqabbid ma jsib xejn | il-kamera mitfija / il-BLE okkupat / isem ħażin | ixgħel il-kamera, ħassar l-isem BLE, **Ibda t-tqabbid** mill-ġdid. |
| It-tqabbid jirnexxi imma l-ebda stampa | in-network tal-kamera mhux konness | agħfas **Qabbad il-Wi-Fi**, iċċekkja l-linji tal-log f'§7. |
| Il-Wi-Fi jaqa' wara l-istandby | iffrankar tal-enerġija tal-adapter | Device Manager → **Power Management**: neħħi l-marka minn "Allow the computer to turn off this device". |
| L-internet spiċċa waqt li l-kamera qed taħdem | il-kamera fuq l-uniku adapter Wi-Fi | uża **tieni adapter** (§2). |
| It-tieni kamera ma tagħtix stampa | l-istess adapter, l-istess ring | adapter proprju + servizz proprju (§6). |
| Il-kamera virtwali nieqsa wara aġġornament | il-filtru mhux reġistrat | wettaq `Install.cmd` mill-ġdid (amministratur). |
| L-istampa mgħawġa, rduppjata diversi drabi, griża (OBS/Teams/Zoom) | l-istream tal-kamera u r-ring kellhom daqsijiet differenti — il-filtru huwa mibni għal 1280×720 fiss | **Installa l-aġġornament** (§12): mis-1.1.7 is-servizz jiskala l-istream għad-daqs tar-ring (miġbud sa 1.1.8 — ara r-ringiela li jmiss). Jekk ir-ring xorta ma jaqbilx, il-filtru juri **iswed** minflok stampa mċaqilqa u `service.log` isemmi ż-żewġ daqsijiet ("WARNUNG: Ring liefert …") — esporta l-logs (§14). |
| L-istampa tieqaf, il-kanal ta' kontroll iwieġeb, `frames=` f'`service.log` jieqaf jikber | il-kamera ma tagħti l-ebda vidjow f'din is-sessjoni — it-triq tal-live tagħha hija mblukkata (mhux problema ta' Wi-Fi, ring jew filtru) | Mill-**1.1.8** is-servizz jistenna madwar 30 s u jerġa' jibni s-sessjoni TCP hu stess (§9); qabel dan **Erġa' ibda l-vidjow** jew erġa' ibda s-servizz. Traċċa: linji `[stall]` fil-log (§14). |
| L-istampa miġbuda għall-ġenb jew imgeżżra vertikalment (aspect ratio ħażin fl-OBS/Teams/Zoom) | il-kamera ma tistreamjax 16:9 (eż. 4:3 jew portrait), filwaqt li r-ring u l-filtru huma fissi fuq 1280×720. Sa **1.1.8** ffmpeg **ġebbed** l-istream bil-qawwa għal 1280×720 | **Installa 1.1.10** (§12): is-servizz jiskala billi jżomm l-aspect ratio u jimla l-bqija b'**strixxi suwed** — l-istampa mbagħad tkun korretta, b'iswed fuq il-ġnub (jew fuq/isfel). Traċċa: `[stat ] Hinweis: Kamera streamt WxH …` f'`service.log` (§14). |
| Xejn mhu ċar | — | **Esporta l-logs (ZIP)…** u §14. |

---

## 16. Fajls fil-pakkett

| Fajl | Skop |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | installazzjoni / diżinstallazzjoni (amministratur) |
| `Install-LunaBridge.ps1` | l-installer li jsejjaħ `Install.cmd` |
| `Zweite-Kamera.cmd` | joħloq it-tieni servizz għat-tieni kamera |
| `install-lunabridge2.ps1` | l-iskript warajh (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | rapport tal-istat tal-PC |
| `Set-LunaBridgeQuality.ps1` | jibdel il-kwalità tal-immaġni ta' servizz (flags + restart); ukoll dak li ssejjaħ il-buttuna **Applika** fl-app (§18) |
| `VERSION` | il-verżjoni tal-pakkett (il-klijent juriha wkoll) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | dan il-manwal bħala PDF |
| `README-INSTALL.md` / `.en.md` | gwida qasira tal-installazzjoni |
| `THIRD-PARTY.md` / `.en.md` | liċenzji tal-komponenti ta' partijiet terzi miġbura |
| `payload\` | programmi, ffmpeg, kamera virtwali; `payload\client\help\` iżomm il-PDFs li tiftaħ il-buttuna tal-Għajnuna |
| `payload\checksums.sha256` | checksums tal-fajls kollha tal-pakkett (l-installer jivverifika kontrahom) |

## 17. Il-ħruġ NDI (OBS, vMix, DistroAV)

Kull servizz barra minn hekk iħabbar l-istampa tiegħu fuq in-network bħala **sors NDI** — l-ebda
software żejjed, l-ebda stream ieħor mill-kamera. Is-sors jissejjaħ

    MACHINENAME (LunaBridge)        camera 1
    MACHINENAME (LunaBridge 2)      camera 2

L-isem qabel il-parentesi huwa l-isem tal-magna ta' Windows; jiġi min-NDI runtime, mhux
minn LunaBridge. Dik l-istringa eżatta hija dik li tagħżel fl-OBS (DistroAV/NDI) jew f'vMix.

**Spiża:** l-ebda, sakemm ħadd ma jħares. B'ebda riċevitur imwaħħal is-servizz ma jikkopja l-ebda frame
u ma jibgħat xejn; biss meta jikkonnettja riċevitur jinqara r-ring. Ħares il-linja **NDI:** fit-
tieqa prinċipali:

| Werrej | Tifsira |
|---|---|
| `attiv (1 receiver)` | riċevitur imwaħħal, il-frames qed jiċċirkolaw |
| `attiv (waiting for receivers)` | is-sors huwa mħabbar, ħadd mhu qed iħares |
| `off` | il-ħruġ NDI mitfi (`--no-ndi`) |
| `runtime not found` | in-NDI runtime nieqes fuq dan il-PC (b'xejn minn ndi.video) |
| `mhux magħruf` | is-servizz eqdem minn din il-funzjoni |

**Rekwiżit:** in-NDI runtime bla ħlas (NDI 5 jew 6, "NDI Runtime" minn ndi.video) fuq il-magna li
taħdem is-servizz. Mingħajru LunaBridge tibqa' taħdem bla bidla — biss il-linja NDI tirrapporta
`runtime not found`. Sakemm ikun hekk, it-tieqa prinċipali turi buttuna **Niżżel ir-NDI runtime**
ħdejn il-linja NDI; tiftaħ il-paġna uffiċjali tat-tniżżil (ndi.video). L-NDI Tools jinkludu r-runtime
u huma b'xejn. Ir-riċevituri NDI għandhom ifittxu fuq il-LAN/WLAN normali — mhux fis-
subnet AP iżolat tal-kamera stess `192.168.42.0/24`.

**Itfi jew ibdel l-isem** — bħall-isem tal-kamera virtwali, issettjar tal-ħin tal-installazzjoni:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # no NDI source
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # different source name
```

Mingħajr argumenti l-NDI huwa **on** u jġorr l-isem tal-kamera virtwali (`--vcam-name`), jiġifieri
`LunaBridge` jew `LunaBridge 2`. L-issettjar jgħix fir-reġistrazzjoni tas-servizz; li tibdlu aktar
tard ifisser li terġa' tħaddem l-iskript tal-installazzjoni bħala amministratur.

**Żewġ kameras, żewġ sorsi:** il-kamera 1 u l-kamera 2 jaħdmu bħala servizzi separati b'rings
separati (`LunaBridgeFrames`, `LunaBridgeFrames2`) — u għalhekk fl-OBS jidhru żewġ apparati NDI
indipendenti, li kull wieħed jista' jiġi maqbud waħdu.

## 18. Kwalità tal-immaġni (skalar, GPU, sharpening)

Il-kamera tibgħat **720p fuq il-Wi-Fi**. Is-servizz jiddekodifika l-HEVC u jqiegħed frames NV12 fir-ring
kondiviż li l-kamera virtwali, il-preview u l-NDI jaqraw minnu. *Kif* jagħmel dan huwa issettjar
tas-servizz: id-default huwa eżattament l-imġiba li kellek, u fuq talba jiskala b'Lanczos,
jiddekodifika fuq il-GPU u jxejjen b'mod adattiv għall-kuntrast.

| Swiċċ | Valuri | Default |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= imġiba antika) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | daqs imħabbar (ring, kamera virtwali, NDI) | `1280` / `720` |

**Overhead u mirja (`--flip`, `--mirror`).** `--flip on` idawwar l-istampa b'180° — għal
kameras imdendla rasek 'l isfel minn truss jew boom. Hija rotazzjoni vera, mhux mirja ta' assi:
is-servizz jikkalkula `hflip,vflip`. `--mirror on` jagħmel mirja orizzontalment (`hflip`), għal teleprompters
u rigs tal-mirja. It-tnejn joqogħdu **qabel** ir-ring kondiviż, u għalhekk jiġu kkalkulati darba u mbagħad ikunu tajbin għall-
kamera virtwali, l-NDI u l-preview fl-istess waqt — mhux tliet darbiet.

Fl-app iż-żewġ swiċċijiet jinsabu taħt **Servizzi u konnessjoni → Ġeometrija tal-istampa** ("Dawwar 180° (immuntar overhead jew fuq arblu)" u
"Irrifletti orizzontalment"), bil-buttuna **Applika l-ġeometrija** eżatt taħthom. Bħall-iskalar u
s-sharpening jappartjenu għar-reġistrazzjoni tas-servizz, imma għandhom il-buttuna tagħhom stess: **Applika
l-ġeometrija** tiktib **biss** `--flip`/`--mirror` u terġa' tibda s-servizz (UAC) — id-daqs, it-tkabbir u
s-sharpness jibqgħu kif inhuma, għax l-iskript iġorr swiċċijiet li mhumiex mogħtija mir-
reġistrazzjoni eżistenti. Il-buttuna **Applika** fil-blokk tal-kwalità ta' fuq tiktib il-ġeometrija flimkien
mal-profil magħżul. Iż-żewġ buttuni jerġgħu jibdew is-servizz u jeħtieġu drittijiet ta' amministratur. Sakemm
il-ġeometrija tas-servizz li qed jaħdem hija mhux magħrufa s-swiċċijiet huma msakkra — aħjar tħallihom weħidhom
milli tħassar xi rotazzjoni eżistenti bil-aċċident.

**Pan/tilt isegwu r-rotazzjoni.** B'stampa mdawra l-app taqleb id-direzzjoni tas-slider u tal-presets
awtomatikament, u għalhekk "xellug" verament imur xellug. B'stampa rriflessa l-assi orizzontali
huwa maqlub; b'180° iż-żewġ assi. Dan ikopri s-sliders, il-buttuni tal-vleġeġ u l-presets — preset
maħżun dejjem imexxi fl-istess post fl-istampa, tkun liema tkun il-ġeometrija li qed taħdem.

**Nota prattika dwar `--hwdec cuda`:** bid-dekodifikatur tal-hardware l-frames dekodifikati jiġu kkopjati lura
mill-VRAM għar-RAM tas-sistema (`hwdownload`) qabel ma jaslu għar-ring kondiviż `LunaBridgeFrames` u l-NDI. Fuq
iGPU dgħajfa, żewġ kameras li jaħdmu `--hwdec` ifissru li dan il-qari lura jimxi darbtejn fuq l-istess bus PCIe —
għal 720p30, dekodifikatur tal-CPU pur (`off`) jista' jagħti tagħbija tal-bus inqas u frame rates aktar stabbli minn `--hwdec`.

**Tibdilha fl-app:** *Servizzi u konnessjoni → Kwalità tal-immaġni tas-servizz* → agħżel profil → **Applika**.
Il-lista hija ssettjata fuq l-istat **attwali** (ara §5): jekk il-pipeline *u* d-daqs ma jaqblu ma' l-ebda profil, xejn
mhu preselezzjonat u l-linja ta' taħt tgħid x'inhu jirrapporta tassew is-servizz. **Applika** jeħtieġ
drittijiet ta' amministratur (UAC) u jerġa' jibda s-servizz — l-istampa taqa' għal ftit sekondi. **Wara, il-preview,
il-kamera virtwali u l-NDI jaqbdu d-daqs il-ġdid tal-istampa waħidhom** — l-app m'għandhiex bżonn
restart; il-preview jerġa' jinbena għad-daqs il-ġdid. L-entrata tal-kamera f'
Teams/OBS tibqa'; il-kamera virtwali **mhijiex** maħluqa mill-ġdid, għax li toħloqha mill-ġdid iħalli
entrati doppji.

**Tibdilha fit-terminal** (l-istess skript li ssejjaħ il-buttuna):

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

L-iskript jeħtieġ **drittijiet ta' amministratur** (jikteb fir-reġistrazzjoni tas-servizz). Ibiddel biss
il-flags tal-kwalità; l-isem tal-kamera, l-adapter Wi-Fi, l-isem NDI u kollox ieħor fir-reġistrazzjoni
jibqgħu kif kienu. Jirreġistra f'`C:\ProgramData\LunaBridge\quality.log`.

**Fil-ħin tal-installazzjoni jew l-aġġornament** `Install-LunaBridge.ps1` jaċċetta l-istess issettjar (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). An
aġġornament **mingħajr** dawk is-swiċċijiet iżomm dak li kellu s-servizz diġà — l-issettjar jgħaddi mill-aġġornamenti,
u d-diżinstallazzjoni tneħħih mas-servizz.

**Żewġ noti onesti.** L-upscaling ma jivvinta l-ebda dettall: is-sors jibqa' 720p, u l-vantaġġ huwa *pass* wieħed
tajjeb ta' skalar b'Lanczos minflok ieħor irħis ġewwa Teams jew OBS, flimkien ma' sharpening CAS
kontra t-trattament artab li jħalli l-kompressjoni tal-Wi-Fi. 1440p/2160p jagħmlu l-istampa akbar, mhux
aħjar. U l-flags **iridu** jaqblu mad-daqs tal-istampa tar-ring — u għalhekk il-kamera virtwali taqra
d-daqs mill-header tar-ring u tħabbar eżattament dak li jipproduċi s-servizz; daqs mibdul
bl-idejn mingħajr restart tas-servizz jagħtik l-ebda stampa.

**Żewġ kameras:** l-issettjar jappartjeni lil servizz *wieħed* kull wieħed. Għall-kamera 2 agħżel is-servizz `LunaBridge2`
(`-ServiceName LunaBridge2`), jew ibdel il-kamera fil-lista tal-kameras tal-app — il-lista mbagħad
turi l-valuri ta' dik il-kamera.

---

## 19. Presets, Stream Deck/Companion u tally

### Presets (pożizzjonijiet fissi tal-kamera)

Sitt slots għal kull kamera. Kull slot hija buttuna fil-bar fuq l-assi: **klikk tax-xellug iġib**,
**klikk tal-lemin** jiftaħ il-menu (iġib, issejvja/ħassar, ibdel l-isem, ħassar). Il-buttuna **Pożizzjoni
attwali għal slot…** tissejvja l-pożizzjoni attwali fuq slot magħżula.

Preset jiftakar **pan, tilt, il-pass taż-zoom u l-lenti** (wiesa' jew tele). Il-lenti tiġi mmexxija l-ewwel,
għax il-lenti tele tiċċaqlaq il-window kollu taż-zoom — "6×" mil-lenti wiesa' hija
daqs tal-istampa differenti wara. Il-pass taż-zoom jiġi applikat biss meta jidħol fil-firxa tal-lenti mħabbra;
inkella ż-zoom jibqa' kif inhu u l-moviment ikun xorta korrett.

**Dak li jiġi maħżun hija kejl.** Meta jissejvja, l-app taqra l-anglu lura mill-kamera
minflok ma tieħu l-pożizzjoni tas-slider: is-slider huwa l-aħħar *kmand*, u ras rieqda qatt
ma eżegwietu. Wara moviment bl-idejn fuq il-gimbal l-ebda preset ma jibqa' jaqbel mal-anglu attwali —
l-enfasi tas-slot mbagħad tisparixxi waħedha minflok ma tibqa' tiddi.

Il-presets jappartjenu **lill-kamera**, mhux lill-lista: jinħażnu taħt l-isem tal-pipe tas-servizz.
Żewġ kameras għalhekk għandhom settijiet separati, u li tbiddel isem kamera fl-UI ma jtellifhomx.
Jgħixu f'`settings.json` ħdejn l-issettjar l-ieħor.

| Tasti | Effett |
|---|---|
| `Ctrl+1` … `Ctrl+6` | iġib il-preset 1–6 (ukoll in-numeric keypad) |
| `Ctrl+R` | ibda/waqqaf ir-reġistrazzjoni |

Il-shortcuts jaħdmu sakemm it-tieqa prinċipali jkollha l-fokus — tkun liema tkun il-qasam magħżula.

### Endpoint ta' kontroll lokali (Stream Deck, Companion)

Servizz HTTP żgħir fuq **`127.0.0.1`**, **off** b'mod default. Ixgħlu fl-**Issettjar**
("Endpoint ta' kontroll lokali", port default **17823**). Jisma' biss fuq il-loopback, u għalhekk
ma jintlaħaqx minn barra; programm li jiftaħ port jagħmel dan biss fuq talba espliċita.

| Sejħa | Effett |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | iġib il-preset |
| `POST /api/recording/start` | ibda r-reġistrazzjoni |
| `POST /api/recording/stop` | waqqaf ir-reġistrazzjoni |
| `POST /api/recording/toggle` | aqleb ir-reġistrazzjoni |
| `POST /api/tracking/toggle` | aqleb id-deep tracking |
| `POST /api/patrol/start` | ibda l-pattulja (punti tat-tmiem u veloċità mill-issettjar) |
| `POST /api/patrol/stop` | itemm il-pattulja (mhux pawsa — kontroll mill-bogħod m'għandux buttuna tal-kontinwazzjoni) |
| `POST /api/patrol/toggle` | aqleb il-pattulja |
| `POST /api/replay/save` | issejvja l-buffer tal-instant-replay |
| `GET /api/status` | l-istat bħala JSON |

It-tweġibiet huma JSON — l-iżbalji wkoll, u għalhekk `curl | jq` ma jifxklux fuq paġna HTML. Passa mhux
magħrufa tagħti `404`, verb ħażin `405` (a `GET /api/recording/start` ma jaqleb xejn), preset barra minn 1–6
`400`. L-istat jiġi mill-istess poll li turi t-tieqa; il-kmandi jaġġornawh minnufih, u għalhekk
query eżatt wara `POST` ma tirrapportax l-istat ta' qabel. L-oqsma li s-servizz ma jafx
jiġu **mitluqa** mill-JSON minflok ma jirrapportaw `0` — "mhux magħruf" u "0 %" huma
stqarrijiet differenti.

```powershell
# look
curl.exe -s http://127.0.0.1:17823/api/status | jq

# recall preset 3, toggle recording
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrol on and off again
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

F'**Bitfocus Companion** buttuna *Generic HTTP* b'`POST` għal
`http://127.0.0.1:17823/api/preset/3` hija biżżejjed; qasam tal-istat jaqra `GET /api/status` u juri
eż. `Recording` jew `Tally`. **Nota:** `/api/replay/save` jikteb is-sekondi fil-buffer bħala clip fuq
id-diska — is-**servizz** irid jaħdem b'`--replay-seconds <seconds>` għal dan. Mingħajr buffer is-sejħa
twieġeb b'mod onest `409` b'raġuni (`der Dienst läuft ohne Instant-Replay-Puffer`) minflok ma
tirrapporta suċċess; il-passa miktuba tinsab f'`Detail`. Ara l-kapitlu 24.

### Indikazzjoni tar-reġistrazzjoni u tat-tally

Fuq l-istampa tal-preview l-app turi dak li jirrappurtaw il-kamera u r-riċevitur NDI:

| Indikazzjoni | Tifsira |
|---|---|
| qafas aħmar + `REC` | il-kamera qed tirrekordja |
| qafas aħdar + `PROGRAM` | riċevitur NDI għandu l-istampa fuq l-arja (OBS DistroAV, vMix, TriCaster) |
| qafas oranġjo + `PREVIEW` | riċevitur NDI qed juriha fil-preview |

It-tally ġej minn `NDIlib_send_get_tally` fis-sender NDI tas-servizz u jidher ukoll fi
`GET /api/status` (qasam `Tally`). Jekk ir-runtime NDI hija neqsa jew is-servizz ma jgħid xejn dwar
it-tally, l-app ma turi **l-ebda** qafas: qafas aħdar ikun hawn dikjarazzjoni, u “ħadd mhu qed
jirrekordja” u “ma nafx” mhumiex l-istess ħaġa.

---

## 20. Telemetrija tal-ħardwer tal-kamera (batterija, karta SD, temperatura)

Il-linja **Ħardwer:** fil-linja tal-istat turi dak li tirrapporta l-kamera dwarha nfisha — mhux dak li
LunaBridge tassumi:

| Qari | Sors ġewwa l-kamera |
|---|---|
| `batterija 99 %` | notifika 8195/8196 (`BatteryInfo.level`); mingħajr qasam tal-iskala l-valur diġà huwa perċentwal |
| `fuq il-kurrent` | `power_type = ADAPTER_` fl-istess messaġġ — dan hu operazzjoni mill-mejn |
| `batterija 31 °C` | `BatteryInfo.temperature`, jekk il-kamera tibgħatha |
| `SD liberu 100 GB minn 128 GB` | tweġiba għal `cmd 166` (`GetStorageResp`) jew notifika 8198 |
| `l-ebda karta SD`, `Karta SD mimlija`, `Karta SD mhux ifformattjata`, … | `card_state` mit-tweġiba stess |
| `jista' jirrekordja 1:30` | notifika 8225 (`StorageEncRemainInfo.record_time`, qasam 1) |
| `kamera 38 °C` | notifika 8214 (`TempState.value`), b'`sħuna!` fuq `HIGH`/`HIGH_SHUTDOWN` |

**X'inhu apposta ma jintweriex.** Jekk il-kamera għadha ma rrappurtatx, il-linja taqra
`għadha l-ebda rapport mill-kamera` — mhux 0. Id-differenza hija importanti: batterija ta' 0 % irritrapportata tfisser “wasal
biex tmut”, rapport nieqes tfisser “ma nafx”. Wirja li tgħaqqad it-tnejn ikollha twaqqaf
reġistrazzjoni li għadha għaddejja. Għall-istess raġuni `GET /api/status` **tħalli barra** l-oqsma mhux magħrufa
għal kollox minflok ma tibgħathom bħala 0 jew sostitut null.

**Kulur.** Il-linja ssir **oranġjo** meta l-batterija tinżel taħt 15 %, inqas minn 5 % tal-karta tkun
liberu, l-istat tal-karta ma jippermettix reġistrazzjoni, jew it-temperatura tirrapporta `HIGH`. Oranġjo huwa
twissija; reġistrazzjoni nfisha hija **aħmar** (ara §19). Skript tal-kontroll jista' jaqra l-istess valuri minn
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Għaliex il-livell tal-karta jiġi mistħarreġ.** Il-batterija tasal waħedha (8195); il-livell tal-karta le —
in-notifika 8198 tinxtegħel biss fuq bidla (karta tidħol/titlaq, formattjar), filwaqt li l-fajl ikompli jikber
waqt reġistrazzjoni. Is-servizz għalhekk jistaqsi `cmd 166` kull 30 sekonda sakemm il-konnessjoni tkun attiva,
għalhekk il-valur ikun għall-aktar nofs minuta qadim.

**Stadju tal-verifikazzjoni.** In-numri tal-oqsma u l-valuri tal-enum ġejjin mid-dump tal-APK; id-dekoder
huwa mwaħħal ma' qbid eżatt fil-byte ta' messaġġ tal-batterija reali u kopert minn testijiet unitarji
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). It-tqabbil tal-valuri **murija** ma' kamera
li qed taħdem (batterija, karta, temperatura) għadu pendenti — sakemm isir: il-linja turi biss dak li
ġie rrappurtat, imma jekk il-kamera tassew tibgħat kull valur mhux imkejjel.

## 21. L-irbit tal-Wi-Fi tal-kamera ma' adapter wieħed biss

Taħt **Adapter Wi-Fi** fl-issettjar hemm buttuna **Ibbinda l-profil ma' dan l-adapter biss**. Hija
tikteb il-profil Wi-Fi tal-Windows tal-kamera fuq l-adapter magħżul u **tneħħiha minn kull
adapter wireless ieħor** — il-pass li inkella tikteb bl-idejn fil-lista Wi-Fi tal-Windows: fittex
l-SSID, daħħal il-password, u tittama li l-karta integrata ma ssibx il-kamera l-ewwel.

**Għaliex it-tindif huwa tabilħaqq il-punt.** Profil issejvjat mingħajr `interface=` jiġi offrut fuq
**kull** adapter wireless. Windows imbagħad jippreferi l-AP tal-kamera (192.168.42.x) minflok in-network
tad-dar hekk kif ikun fil-firxa — il-konnessjoni tal-internet taqa' f'nofs reġistrazzjoni mingħajr
raġuni viżibbli. Fuq magna b'tliet adapters wireless (integrata, żewġ USB) il-profil tal-kamera
għalhekk jispiċċa fuq it-tlieta kollha, għalkemm jappartjeni għal wieħed. Dan huwa l-każ normali wara bidla.

**Minn fejn ġejjin l-SSID u l-password.** Mit-**tqabbid** (§4). Mingħajrha l-buttuna ma tikteb l-ebda
profil u tgħid hekk. Adapter LAN ma jistax iġorr profil Wi-Fi; jekk wieħed ikun fil-lista l-buttuna
tirrifjuta, minflok ma tipproduċi żball netsh li jidher bħal problema vera.

**Qari tal-log.** Kull linja ġġorr tip u riżultat:

| Tip | ifisser |
|---|---|
| `Preflight` | iċċekkjat jew imnaddaf **qabel** il-kitba (jinkludi s-sostituzzjoni ta' profil qadim) |
| `OtherAdapter` | profil imneħħi minn adapter ieħor (jew: ma kienx preżenti hemm) |
| `Import` | profil miktub fuq l-adapter magħżul — għall-utenti kollha, biex is-servizz jista' jingħaqad |
| `Verify` | listi tal-profil **moqrija lura** — din il-linja biss tiddeċiedi |

Ir-raġuni għall-aħħar linja: `netsh wlan add profile` jirrapporta “successful” anke meta ma joħroġ xejn
utli minnu, u l-exit code tiegħu mhux affidabbli. Għalhekk `Import/Ok` mhuwiex prova. Lest ifisser
`Verify/Ok` fuq l-adapter fil-mira **u** `Verify/Ok` fuq kull wieħed ieħor.

**Sostituzzjoni ta' profil — u x'jagħmel differenti l-buttuna tat-tieqa prinċipali.** Il-buttuna tal-issettjar
tissostitwixxi profil eżistenti; il-Wi-Fi tal-kamera li qed taħdem taqa' għal ftit. Ir-raġunament: il-password
mill-kamera hija awtorevoli, profil minn tqabbid aktar kmieni jġorr il-key qadima u jfalli
b'“ma jistax jikkonnettja” filwaqt li kollox jidher issettjat. Il-buttuna **Qabbad il-Wi-Fi** fit-tieqa prinċipali
taħdem differenti: toħloq profil **nieqes** (l-istess sekwenza, imbagħad tingħaqad mill-ġdid) imma tħalli wieħed
**eżistenti** fil-kwiet — għalhekk konnessjoni li qed taħdem ma tinqeridx b'klikk. Tissettja xi ħaġa biss meta
l-adapter ikun dak **marbut fl-issettjar**: biss imbagħad l-SSID, l-adapter u l-GUID tal-adapter
jappartjenu flimkien b'mod dimostrabbli. Għat-tieni kamera s-servizz biss jaf l-adapter tagħha — xejn ma
jiġi miktub hemm, minflok ma jitqiegħed il-profil tal-ewwel kamera fuq l-adapter ħażin.

**Il-lista tal-għażla turi biss karti li jistgħu jġorru profil.** L-adapters virtwali `LAN-Verbindung*`
li Windows iqiegħed ħdejn kull karta Wi-Fi (Wi-Fi Direct) jirrapportaw bħala wireless imma mhumiex
fil-lista: profil fuq adapter bħal dan qatt ma jintuża. Dak li jibqa' fil-lista huwa dak li jgħodd — il-
karta integrata u d-dongles USB.

**X'ma tagħmilx il-buttuna.** Ma tinstalla l-ebda driver, ma tibdel l-isem ta' l-ebda adapter u ma tmissx it-
tqabbid BLE. Is-**servizz** jaqbad l-adapter magħżul biss meta **tissejvja** l-issettjar (jorbot bi
`--if-guid`, ara §8).

**Stadju tal-verifikazzjoni.** Is-sekwenza hija ttestjata kontra `netsh` simulat
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): ordni, tindif tal-adapters l-oħra,
sostituzzjoni u l-passi tal-verifikazzjoni. Imkejla fuq setup reali (2026-12-05, tliet adapters
wireless): wara l-irbit, il-kamera 1 (`WLAN 3`) iġġorr eżattament `Luna Ultra XXXXXX.OSC`,
il-kamera 2 (`WLAN 4`) eżattament `Luna Ultra 9SVKRS.OSC`, u l-karta tal-internet (`WLAN 2`)
**ma** ġġorr l-ebda profil Luna; iż-żewġ servizzi jirrapportaw `connected=True` b'30 fps wara.
Dak li jibqa' mhux imkejjel huwa l-każ “ibdel il-karta u orboth minnufih” — hemm l-**ordni** hija
pprovata, l-imġiba ta' Windows meta timporta fuq adapter USB **għadu kemm daħal** mhix.

## 22. Kif toħroġ ir-reġistrazzjonijiet mill-karta tal-memorja tal-kamera

Il-buttuna **Rekordings…** fl-intestatura tat-tieqa prinċipali (ħdejn **Issettjar**) tiftaħ il-
browser tal-clips: il-vidjows li jinsabu fuq il-karta **ġewwa l-kamera** — ħares lejhom u ġibhom fuq
il-PC mingħajr ma tneħħi l-karta.

| Kolonna | Sors |
|---|---|
| `Fajl` | `GET_FILE_LIST` (cmd 13) — **ringiela waħda** għal kull reġistrazzjoni, għalkemm żewġ fajls jinsabu fuq il-karta (ara hawn taħt) |
| `Irrekordjat` | `GET_FILEINFO_LIST` (cmd 38); jekk il-kamera tibqa' siekta, meħud mill-**isem tal-fajl** tal-kamera — immarkat `(mill-isem tal-fajl)` |
| `Tul` | cmd 38 biss — inkella `–`, qatt ma jiġi stmat |
| `Daqs` | tweġiba tal-header tas-servizz tal-fajls tal-kamera, mimlija wara li tintwera l-lista |

**Il-lista tiġi permezz tas-servizz; id-download imur dritt lejn il-kamera.** Il-kamera tippermetti
eżattament **klijent wieħed** ta' kontroll: jekk il-browser jikkonnettja t-tieni darba, il-kamera twaqqa'
is-sessjoni live li qed taħdem (imkejjel 2026-12-06 — l-istampa mietet). Il-lista tinġieb għalhekk
mis-**servizz** fis-sessjoni tiegħu stess (cmd 13/38 fuq il-kanal ta' kontroll); il-fajls infushom biss
imorru dirett lejn il-kamera, permezz tas-servizz tal-fajls HTTP tagħha (`192.168.42.1`). Dak is-
servizz jappoġġa wkoll firxiet ta' byte (Range).

**Żewġ fajls, reġistrazzjoni waħda.** Ħdejn kull reġistrazzjoni l-kamera taħżen `VID_*.mp4` u l-
kopja tiegħu b'riżoluzzjoni baxxa `LRV_*.lrv` (il-materjal tal-preview tal-app tal-mowbajl) — l-istess timestamp fuq
it-tnejn. Il-browser jgħaqqadhom f'**ringiela waħda**; il-fajl reali `VID_*.mp4` huwa dak muri u mniżżel.

**Għaliex id-daqs jeħtieġ dawra.** `HEAD` jiġi mgħodni b'`405 Not Allowed` (nginx 1.24.0) —
mistoqsija tad-daqs tal-header biss ma teżistix hemm. Għalhekk tintbagħat talba għal **byte wieħed**
(`Range: bytes=0-0`); il-kamera twieġeb `206 Partial Content` b'
`Content-Range: bytes 0-0/<total size>`. Il-body qatt ma jinqara — huma biss l-headers li jaqsmu l-
wire. Id-daqsijiet jinġiebu **wara** li l-lista tkun fuq (sitta kull darba), għalhekk kamera li
ma tirrapportax tul ma żżommx il-lista; mingħajr tweġiba d-daqs jibqa' `mhux magħruf`.

**Tniżżil.** Agħżel folder fil-mira (default: il-folder Videos tal-utent), imbagħad **Niżżel kollha…** jew
**Niżżel l-għażla…**. B'xejn magħżul, **Niżżel l-għażla…** tniżżel kollox. Il-fajls jiġu
issejvjati **wieħed wara l-ieħor** — il-kamera għandha tkompli tistrimja waqt il-kitba:

- Il-fajl jinġieb l-ewwel miktub f'`<target>.part` u jingħata isem ġdid biss wara l-aħħar byte. Twaqqif ta' xogħol
  (kamera telqet) għalhekk iħalli `.part` **mhux mitmum** b'mod ovvju u qatt nofs MP4 li jidher komplut.
  **Ikkanċella** tagħmel eżattament hekk — il-`.part` jibqa' bħala evidenza.
- Isem li diġà jintuża jingħata ` (1)` miżjud: download qatt ma jissostitwixxi reġistrazzjoni
  eżistenti.
- Kull fajl jiġi rrappurtat waħdu, qatt bħala batch: fajl li jfalli f'nofs il-lista ma jgħaddix
  bħala suċċess. Fl-aħħar il-linja taqra `x minn y issejvjati f'<folder>` flimkien man-numru ta' fallimenti.

**Xejn fuq il-karta ma jinbidel.** M'hemmx tħassir, l-ebda bidla ta' isem u l-ebda sostituzzjoni hawn — qari u
tniżżil biss.

**Stadju tal-verifikazzjoni.** Imkejjel kontra l-kamera reali (2026-12-06, kamera 1, karta reali li
fiha 39 reġistrazzjonijiet): `cmd 13` jirritorna 78 entrati (`VID_*.mp4` + `LRV_*.lrv` għal kull reġistrazzjoni),
`cmd 38` jibqa' siekta — għalhekk id-data ġejja mill-ismijiet tal-fajls u t-**tul** jibqa'
miftuħ. Download fuq l-istess triq sar live: **53.4 MB**, eżatt fil-byte tad-daqs li l-kamera ħabbret
fi `Content-Range`. Kopert minn testijiet unitarji
(`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`, `LunaClipDownloadTests.cs`: raggruppar, bini tal-isem, kolliżjoni tal-isem, fluss tal-`.part`) u l-iswiċċijiet tal-`LunaBridge.Probe`
`--filelist`, `--filesize`, `--download`.

**X'inhu apposta għadu neqes.** It-**thumbnails** mill-pipeline tal-estensjoni **mhumiex**
implimentati — il-lista turi isem, data, tul u daqs, l-ebda still frame. U sakemm il-kamera
ma twieġebx cmd 38, il-kolonna `Tul` tibqa' vojta; dik hija proprjetà tal-kamera, mhux
ommissjoni.

---

## 23. Pattulja u offset tat-tracking

Żewġ biċċiet għall-istampa li jappartjenu flimkien: il-kamera għandha **tiċċaqlaq waħedha** (pan 'il
quddiem u lura bejn żewġ pożizzjonijiet) — u filwaqt li ssegwi persuna, dik il-persuna għandha tinsab
**mhux eżatt fiċ-ċentru** imma kkomposta sewwa fil-frame. It-tnejn jinsabu fit-tab **Kamera** tat-tieqa
prinċipali (taħt *Aktar* fl-arranġament Assistent).

### Pattulja (“pattulja bla xkiel”)

Żewġ pożizzjonijiet issejvjati, 'il quddiem u lura bejniethom — bil-mod u uniformi, mhux b'qabżiet. Il-punti
tat-tmiem huma **slots tal-preset**: agħżel *minn* u *sa* (1–6), flimkien ma' `speed` fi gradi kull sekonda
u `dwell per end` f'sekondi. **Ibda l-pattulja** tibda, **Waqqaf il-pattulja** itemmha.

| Qasam | Firxa | Default |
|---|---|---|
| Veloċità | 0.5 … 60 °/s (taħt dan tibqa' wieqfa, fuq dan huwa qabża) | 6 |
| Waqfa f'kull tarf | 0 … 3600 s | 3 |

**Għaliex ma toqgħodx tħabbat.** Il-pattulja tmexxi **stick virtwali** tal-kamera (`cmd 226 MOVE`
b'payload `VirtualRC`, rilaxxat b'`VirtualRC` vojt) minflok ma tagħqad angoli fil-mira. Katina ta'
miri tibda ramp-in/ramp-out ġdid għal kull pass wieħed u tidher bħal stepper motor; imbuttatura ta'
stick hija kmand ta' **rate**, u r-ras tivvjaġġa bla xkiel sakemm tiġi rilaxxata. Ir-rata tal-iskambju
ġiet imkejla fuq l-apparat (2026-12-07): stick 10 → **0.68 °/s**, stick 30 → **2.05 °/s**, stick 60 →
**4.13 °/s**, jiġifieri lineari b'**0.0688 °/s kull unità tal-stick**. Jekk il-kamera tirrifjuta l-kmand tas-
sewqan, il-log jgħid hekk (`Pattulja: il-kamera rrifjutat il-kmand tas-sewqan (<reason>) — il-pattulja
għaddejja, imma mhux bla xkiel.`) minflok ma tippretendi li l-pattulja hija bla xkiel.

**Żomm minflok tikkumbatti.** Kwalunkwe moviment manwali tar-ras — **iċ-ċentru**, is-sejħa lura ta' preset, ġibda
fuq slider tal-assi — **iżżomm** il-pattulja minflok ma żewġ postijiet jirregolaw kontra xulxin. L-istess
jiġri hekk kif **deep tracking** jinxtegħel: ir-ras tiġi meħtieġa mbagħad. Fiż-żewġ każi l-linja tal-istat
tgħid *għaliex* inżammet (“moviment manwali”, “it-tracking qiegħed jimxi”). Klikk wieħed fuq **Waqqaf il-pattulja**
jerġa' jibda fl-istess post, it-tieni wieħed itemmha għal kollox.

**X'ma jaħdimx.** Waqt li l-pattulja tkun għaddejja, il-punti tat-tmiem, il-veloċità u l-waqfa huma **msakkra**
(il-bidla tagħhom f'nofs il-ħidma tgħawweġ il-loop ta' kontroll li jkun għaddej nofsha). *Minn* u *sa* ma jistgħux
ikunu l-istess post, u slot vojt jiġi rrappurtat minflok ma jiġi mmexxi lejh bil-kwiet. Il-pattulja
tappartjeni għall-**kamera** — l-issettjar tagħha jgħix fi `settings.json` taħt l-isem tal-kanal tas-servizz,
u bidla fil-kanal teħodha (u żżomm pattulja li tkun għaddejja).

### Offset tat-tracking (kompożizzjoni waqt id-deep tracking)

Id-deep tracking jiċċentra l-persuna segwita waħdu. Għar-regola tat-tliet terzi, madankollu, il-persuna
għandha tinsab **ħdejn** iċ-ċentru. Il-kaxxa tal-verifika **Żomm il-persuna f'dan il-post** tixgħel dan,
l-isliders `X` (lemin/xellug) u `Y` (fuq/isfel) jistabbilixxu l-post, u **Pożizzjonijiet fissi** toffri l-
istess disa' postijiet bħall-app Insta360.

**Il-post jiġi stabbilit darba; il-kamera żżommu hi stess.** Bidla tibgħat `cmd 244 SET_PRESET_COMPOSITION`
**darba** — il-kmand iġorr il-**punt** li fuqu għandu joqgħod iċ-ċentru tal-persuna (frazzjoni tal-frame,
ara hawn taħt) flimkien mal-ġeometrija tal-**marker** tal-app (`0.0591 × 0.1051`); minn hemm 'il quddiem
il-loop ta' kontroll tal-kamera stess jagħmel is-segwitu. M'hemmx aktar loop magħluq fil-PC: build aktar
kmieni bagħat passi żgħar ta' angolu fuq tick ta' 250 ms, u dawk it-ticks inqraw mill-kamera bħala bidu
ġdid tal-kontrollur tagħha stess u għamlu l-istampa tixxengel. Il-kamera qatt ma tirrapporta l-
kompożizzjoni lura (m'hemmx messaġġ `8318`), għalhekk l-interfaċċa tara l-`0x85` kaxxa tat-tracking hi
stess biex tara jekk il-post tassew wasalx.

**L-offset huwa fi frazzjonijiet tal-frame, mhux fi gradi.** `X = 0.15` ifisser “lejn il-lemin b'0.15
tal-wisa' tal-frame” — u dan jibqa' l-istess kompożizzjoni kemm jekk tkun fuq il-lenti wiesgħa kemm jekk
f'22× tele; fi gradi l-istess valur ikun stampa kompletament differenti meta tkun izzumjat. L-isliders
jmexxu ±0.45 (f'0.45 il-persuna toqgħod kważi fit-tarf) u huma default 0. **Pożizzjonijiet fissi**
jistabbilixxi l-isliders għal wieħed minn disa' postijiet; imbagħad jiġi mibgħut permezz tal-istess
kalkolu eżatt bħal fine-tuning ħieles.

| Pożizzjoni fissa | x | y |
|---|---|---|
| Xellug | 0.267 | 0.447 |
| Ċentru | 0.470 | 0.447 |
| Lemin | 0.674 | 0.447 |
| Fuq ix-xellug | 0.267 | 0.224 |
| Fuq | 0.470 | 0.224 |
| Fuq il-lemin | 0.674 | 0.224 |
| Isfel ix-xellug | 0.267 | 0.671 |
| Isfel | 0.470 | 0.671 |
| Isfel il-lemin | 0.674 | 0.671 |

(x lejn il-lemin, y 'l isfel; dawn huma d-disa' punti tal-grid tal-app bħala frazzjonijiet tal-frame.)

**Il-linja tal-istat** taħt il-blokka tgħid fejn jinsab il-post:

| Linja | Tifsira |
|---|---|
| `Offset mitfi.` | il-kaxxa tal-verifika hija vojta. |
| `L-ebda offset — il-kamera tiċċentra waħedha.` | mixgħul, imma X u Y huma 0. |
| `Qed jistenna d-deep tracking (il-kaxxa trid tkun fuq).` | mixgħul, imma l-ebda kaxxa tat-tracking għadha. |
| `Il-post qed jiġi stabbilit …` | il-kmand qiegħed fit-triq. |
| `Qed iżomm <spot> — il-kamera reġgħet irrangat il-qafas (<n>× stabbilit).` | il-kaxxa tat-tracking marret fuq il-post. |
| `Stabbilit: <spot> (<n>×) — il-kamera għadha ma rrangatx il-qafas b'mod viżibbli.` | mibgħut, imma l-kaxxa ma ċċaqalqitx (għadha). |
| `Il-kamera ma kkonfermatx il-post — jipprova mill-ġdid dalwaqt (mhux bir-ritmu tal-loop, biex l-istampa tibqa' stabbli).` | sett fallut jiġi pprubat mill-ġdid b'pawżi li jikbru (0.6 s, imbagħad sa 4 s), mhux fuq it-tick tal-loop. |

**Imkejjel fuq l-apparat (2026-12-07).** Bil-mira f'`x 0.267 / y 0.447` il-kaxxa tas-suġġett
marret minn `0.400 / 0.191` għal `0.149 / 0.111` u qagħdet biċ-ċentru tagħha f'`0.295 / 0.454` —
il-post mitlub, fil-limitu ta' mija tal-frame. Ir-ringiela ta' fuq (`y 0.223`) tiġi mwaħħla mat-tarf tal-frame
meta l-kaxxa tal-persuna tkun twila: il-marker ma jistax jilħaqha u l-kamera twaħħlu mal-quċċata — dik
hija l-imġiba tal-kamera nfisha, mhux tort fil-klijent, u hija wkoll dak li turi l-app. Għax il-kamera
qatt ma tirrapporta l-kompożizzjoni lura (l-ebda `8318`), “aċċettat” mhuwiex “miżmum”, u huwa għalhekk li
l-interfaċċa tara l-kaxxa tat-tracking hi stess u tikteb “reġgħet irrangat il-qafas” jew “għadha ma
rrangatx il-qafas b'mod viżibbli”. U t-tarf tax-xellug mhuwiex il-post: il-kmand irid il-punt
**ċentrali** — li tibgħat id-daqs tal-persuna minflok il-marker tagħmel il-kmand jidher li ma jagħmel xejn.

### Permezz tal-endpoint ta' kontroll lokali

`POST /api/patrol/start`, `/api/patrol/stop` u `/api/patrol/toggle` iqalbu l-pattulja (§19). Fi
`GET /api/status` l-istat tagħhom jidher bħala l-oqsma **`Patrol`** (“Pattulja slot 1 ↔ slot 3 …”,
nieqes meta l-pattulja tkun mitfija) u **`TrackingOffset`** (“X +0.15 / Y 0”, nieqes mingħajr offset
għaddej) — hekk kmamar tal-kontroll jistgħu jiddistingwu “mitfi” minn “is-servizz ma jafx dak il-qasam”.

### Stadju tal-verifikazzjoni

It-tnejn huma koperti minn **testijiet unitarji** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): l-triq dritta u l-ħin tal-pattulja, id-dawran u l-waqfa, il-pawża
furzata, u l-kalkolu tal-post tal-offset u t-transizzjonijiet tal-istat.

**Imkejjel fuq l-apparat (2026-12-07).** L-iskambju tal-stick tal-pattulja huwa lineari b'**0.0688 °/s
kull unità tal-stick** (stick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), u l-offset ġie mkejjel kontra
persuna reali: bil-mira f'`x 0.267 / y 0.447` il-kaxxa qagħdet biċ-ċentru tagħha f'`0.295 / 0.454`.
Dak li jibqa' miftuħ huwa li dawn huma kejl waħdieni — jekk l-istess jgħoddx għal kull framing u
kull persuna huwa l-pass tal-kejl li jmiss, mhux riżultat mitmum.

---

## 24. Instant replay fuq il-PC

L-aħħar sekondi tal-kamera jinsabu fil-memorja tas-servizz u jistgħu jinkitbu fuq id-diska bħala clip bil-
pressa ta' buttuna — mingħajr ma tmiss il-kamera u mingħajr ma tinterrompi r-reġistrazzjoni.

### Kif tixgħelu

Il-buffer huwa **mitfi b'mod default** (jiswa memorja; min ma jeħtieġux m'għandux iħallas għalih).
Is-servizz jixgħelu b'żewġ switches:

| Switch | Tifsira |
|---|---|
| `--replay-seconds <n>` | tul tal-window f'sekondi; `0` (default) ifisser **mitfi** |
| `--replay-dir <folder>` | folder fil-mira; default huwa `Clips` ħdejn l-exe tas-servizz |

Dak li jiġi mibuffer huwa d-data tal-istampa **kkodifikata** (HEVC), mhux il-frames dekodifikati: 30 sekonda
huma ftit megabytes minflok diversi gigabytes. Is-salvataġġ biss jipperpakka mill-ġdid, ma **jagħmilx encode
mill-ġdid** — il-clip huwa bit for bit dak li kkonsenja l-kamera.

### Salvataġġ

Tliet modi kif tagħmel l-istess ħaġa:

* Il-buttuna **Salva r-replay** fil-blokka *Reġistrazzjoni* tal-app (viżibbli hekk kif is-servizz jaħdem
  b'buffer; mingħajr buffer il-blokka ma tintweriex għal kollox).
* Is-shortcut **`Ctrl+Shift+R`** (`Ctrl+R` waħdu għadu jbiddel ir-reġistrazzjoni).
* `POST /api/replay/save` permezz tal-endpoint ta' kontroll lokali (§19) — eż. minn Stream Deck jew Companion.

Il-clip dejjem jibda minn **keyframe**, għalhekk huwa dekodabbli mill-ewwel frame tiegħu. L-isem tal-
fajl iġorr il-mument tas-salvataġġ (`Replay_2026-12-06_11-04-33.mp4`) — u dan huwa dak li n-nies ifissru
b'“bħalissa stess”. Il-buffer **mhux** imnaddaf mas-salvataġġ: żewġ replays wara xulxin huma mossa normali,
it-tieni ma jistax jiġi vojt.

Taħt il-buttuna l-app turi kemm huwa mibuffer bħalissa (`28,4 s / 41,2 MB mibuffer
(tieqa 30 s)`), it-triq tal-aħħar clip miktub — jew ir-raġuni li għaliha falla l-aħħar tentattiv (eż.
“il-buffer huwa vojt”, eżatt wara bidu).

### Stadju tal-verifikazzjoni

Il-buffer u r-remux huma koperti minn **testijiet unitarji** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
tieqa u limitu ta' byte, il-qtugħ fil-keyframe, talba iqsar, u clip mingħajr keyframe (imbagħad
jiġi mmarkat bħala tali). Test wieħed imexxi r-remux **b'ffmpeg reali** fuq il-fajl tat-test u jipprova
l-fajl lura (ffprobe jirrapporta HEVC 1280×720, tħaddima sħiħa ta' decode tiġi kompluta).

**Għadha ma ġiet triggerjata l-ebda replay kontra kamera reali** — dak huwa l-pass tal-kejl li jmiss.

---

## 25. Interfaċċa, dinja tal-kuluri u reset

### It-tliet arranġamenti

Il-klijent jista' jiġi rranġat mill-ġdid taħt **Wiċċ** fl-intestatura — **Assistent**, **Cockpit** u
**Studio**. It-tlieta jsejħu l-**istess funzjonijiet**; jiddifferixxi biss l-arranġament, u l-għażla
tiftakar.

| Arranġament | X'juri |
|---|---|
| **Assistent** | it-tliet azzjonijiet komuni quddiem — **Ibda r-rekording** (sottotitlu *fuq il-karta tal-kamera*, jew **Waqqaf ir-rekording**, *qed jimxi — waqqaf hawn*), **Issejvja l-aħħar sekondi** (*instant replay mill-istampa live*) u **Allinja r-ras** (*iċċentra, qajjem jew iġib preset*). Linja tal-istat issegwi l-kamera (`Il-kamera qed tiġi ċċekkjata …`, `Kamera <name> lesta — l-istampa qed timxi b'<n> fps.`, `Kamera <name> konnessa — l-istampa għadha pendenti.`, `Kamera <name> mhix konnessa — “Qabbad Wi-Fi” jinsab taħt “Aktar”.`). Kollox ieħor jinsab taħt l-expander **Aktar — ras, presets, triq tal-istampa, konnessjoni, dijanjostika**. |
| **Cockpit** | il-bord sħiħ — il-kontenut wara t-tabs **Kamera**, **Stampa**, **Dijanostika** u **Log**. Dan huwa l-arranġament li jiddeskrivi §5. |
| **Studio** | kontroll fuq ix-xellug, preview live kbir fuq il-lemin. |

### Id-dinja tal-kuluri

Is-switch tal-**dinja tal-kuluri** jinsab fl-intestatura (tooltip `Ibdel l-iskema tal-kuluri (attwalment: …)`) u
jdur **Kif Windows**, **Ċar** u **Skur**. Fid-dinja skura l-**title bars** tal-Windows huma
miġbuda flimkien mat-tieqa — inkella strixxa jgħajjat tkun fuq tieqa skura. It-tema hija
applikata qabel ma tinġibed l-ewwel tieqa, għalhekk xejn ma jteptep abjad mal-bidu.

### Reset għal kull tieqa

Kull tieqa tal-issettjar għandha buttuna **Irrisettja**. Tpoġġi **l-oqsma ta' dik it-tieqa** lura għall-
valuri default tagħhom — xejn aktar. Tistaqsi l-ewwel: *“Erġa' ġib kull qasam f'din it-tieqa għall-valur
default tiegħu? It-tqabbid mal-kamera jinżamm.”* L-akkoppjament tal-kamera **jinżamm** (il-key Wi-Fi,
il-kamera mqabbda, l-adapter magħżul), u **xejn ma jiġi miktub sakemm tagħfas Issejvja** — il-log imbagħad
jaqra *“L-oqsma tħaddew lura għall-valuri default tagħhom — għadhom mhux issejvjati.”* Reset li ma
ridtx tista' xorta titwarrab billi tagħlaq it-tieqa mingħajr ma tissejvja.

Għat-tieqa prinċipali ara §5; għall-pattulja u l-kompożizzjoni tat-tracking ara §23.

---

LunaBridge huwa proġett indipendenti, mhux affiljat ma' Insta360 (Arashi Vision Inc.).
“Insta360” u “Luna” huma trademarks ta' Arashi Vision Inc., użati hawn għall-identifikazzjoni biss.
Liċenzja: Apache-2.0.
