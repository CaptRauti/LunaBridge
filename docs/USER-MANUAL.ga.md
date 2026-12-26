# LunaBridge — Lámhleabhar Úsáideora

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [**Gaeilge**](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Roghnaigh ceann de shé stíl ionsuite nó iompórtáil comhad .cube. Socraigh déine na héifeachta (0–100 %) don cheamara fíorúil agus do NDI.

Roghnaigh stíl, múch an chomparáid agus cliceáil ar “Apply to virtual camera and NDI”. Chun an stíl a chur in eagar, cliceáil ar “Disable output and edit”. Fanann an stíl i bhfeidhm ar an aschur go dtí go n-atosófar an tseirbhís, mura múchann tú í roimhe sin. Ní fheictear na háiseanna monatóireachta ach sa réamhamharc.

Clúdaíonn an lámhleabhar seo **an cosán iomlán ón suiteáil go pictiúr atá ag rith**: an ceamara a phéireáil,
dul isteach ina Wi-Fi, an pictiúr a chothú isteach in OBS/Teams, an ceann a bhogadh, dara ceamara,
uathnuashonrú, fabhtcheartú agus díshuiteáil. Baineann sé le LunaBridge **1.1.5** agus níos nuaí.

* Cóip inphriontáilte: `User-Manual.pdf` (seoltar sa ZIP in aice an chomhaid seo)
* Treoir suiteála ghairid: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Ailtireacht agus stádas céime: [`README.md`](../README.md)

---

## 1. Cad é LunaBridge

Seolann an **Insta360 Luna Ultra** a phictiúr beo mar shruth HEVC thar a **Wi-Fi féin**
(`192.168.42.1`, TCP `6666`). Faigheann LunaBridge an sruth sin ar **dara cuibheoir Wi-Fi**,
díchódaíonn sé ar an GPU é agus foilsíonn sé mar **cheamara fíorúil** é.

| Cosán ceamara | Ainm a thaispeántar d'fheidhmchláir | ceaptha do |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, feidhmchláir Win32 níos sine |

Taispeánann an dá chosán an pictiúr céanna. Roghnaigh cibé gléas a thairgeann an feidhmchlár.

Tá dhá chlár i gceist:

* **Seirbhís Windows** (`lunabridge-service.exe`) — is leis nasc an cheamara go buan. Ritheann sí gan
  úsáideoir logáilte isteach agus tosaíonn sí go huathoibríoch ag an am tosaithe.
* **GUI rialaithe** (`LunaBridge.Client`) — stádas, péireáil, sleamhnáin an chinn, logálacha, nuashonruithe. Is féidir leat
  an fhuinneog a dhúnadh am ar bith — **fanann an pictiúr**, mar go leanann an tseirbhís ag rith.

---

## 2. Riachtanais

| | |
|---|---|
| Córas oibriúcháin | Windows 10 **2004 nó níos nuaí** (build 19041) nó Windows 11, 64-giotán |
| Diosca | ~1 GB saor ar `C:` (clár, ffmpeg, rithchóras) |
| Cearta | **Riarthóir don suiteáil amháin** (seirbhís + ceamara fíorúil) |
| Wi-Fi | **dhá** chuibheoir Wi-Fi — féach an nóta thíos |
| .NET | **ní theastaíonn** — seolann na feidhmchláir a rithchóras |

> **Tábhachtach: cuibheoir Wi-Fi amháin in aghaidh an cheamara.** Ceanglaíonn LunaBridge le **cuibheoir amháin** (`--if-guid`,
> agus `--if-index` mar chúltaca) agus coinníonn sé a nasc le AP an cheamara go buan. Úsáid
> **dara** cuibheoir (slat Wi-Fi USB) agus fág don cheamara é féin é. Má phéireálann tú an ceamara thar
> an t-aon chuibheoir Wi-Fi atá ag an ríomhaire, cailleann an cuibheoir sin a idirlíon — ní féidir le Windows a bheith sa
> líonra baile/oifige agus i líonra an cheamara ag an am céanna.
>
> **Leanann an ceangal GUID comhéadain an chuibheora, ní a uimhir.** Sanntar Windows an uimhir
> (`--if-index`) as an nua gach uair a thosaíonn sé — tar éis atosaithe, athshuiteála tiománaí nó athcheangail an
> tslaite USB, seans go n-iompraíonn an cuibheoir céanna ceann difriúil go tobann, agus ní aimsíonn an tseirbhís é a thuilleadh
> ("kein Adapter mit ifIndex …", fanann an pictiúr dubh). Ní athraíonn an GUID. Scríobhann an suiteálaí
> an dá rud isteach sa tseirbhís mar sin; uasghrádaítear sean-suiteáil nach bhfuil aithne aici ach ar `--if-index` di féin ar an gcéad rith eile.

---

## 3. Suiteáil

1. Íoslódáil `LunaBridge-<version>-win-x64.zip` ón
   [leathanach eisiúna](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Díphacáil isteach i bhfillteán **buan**, m.sh. `C:\Tools\LunaBridge-1.1.5`
   (ní isteach i `Temp` — is ann a threoraíonn an t-eolas díshuiteála).
3. Déchliceáil **`Install.cmd`** agus deimhnigh an leid **UAC**.

Fíoraíonn an suiteálaí an pacáiste (SHA256), cóipeálann sé na comhaid go `C:\ProgramData\LunaBridge`
(foshfillteáin `app`, `client`, `bin`; tá socruithe agus logálacha ann freisin), cláraíonn sé an tseirbhís Windows
agus an ceamara fíorúil, agus cruthaíonn sé aicearraí roghchláir Start agus deisce. Tagann iontráil **Apps & Features**
chun solais freisin. Níl aon dara suíomh ann: ritheann an clár go hiomlán as
`C:\ProgramData\LunaBridge`, agus díríonn na haicearraí ansin freisin.

> **SmartScreen.** Níl na dénárthaigh sínithe (gan aon teastas sínithe cóid). Tuairiscíonn Windows
> "foilsitheoir anaithnid" ar an gcéad tosú → **Tuilleadh eolais → Rith mar sin féin**. Táthar ag súil leis seo.

Tá an suiteálaí dátheangach (Gearmáinis/Béarla, ag leanúint theanga taispeána Windows) agus is féidir é a athdhéanamh:
**is é an suiteáil ón ZIP arís an cosán nuashonraithe** (féach §12).

---

## 4. An chéad rith

Ord: **cuibheoir → péireáil → ceangal → pictiúr**. Tagann an pictiúr chun solais a luaithe a bhíonn an nasc ann.

### 4.1 Roghnaigh an cárta Wi-Fi don cheamara

1. Cuir an ceamara ar siúl (cadhnra, ní luchtú amháin).
2. Tosaigh **LunaBridge Client** (roghchlár Start) → **Socruithe…**
3. Sa bhloc **"Oiriúnóir Wi-Fi do nasc an cheamara"** roghnaigh an **dara** cuibheoir.
   Folaíonn "Ná taispeáin ach oiriúnóirí gan sreang" LAN/Bluetooth, athléann "Athlódáil" an liosta.
4. **Sábháil**. Taispeánann sraith **Cuibheoir Wi-Fi** na príomhfhuinneoige an cuibheoir roghnaithe anois lena
   `ifIndex` — sin é an mapáil "tá an ceamara seo ar an gcuibheoir seo".

Ag bun na fuinneoige céanna, athraíonn **Teanga** an comhéadan (Gearmáinis/Béarla); tagann an t-athrú
i bhfeidhm tar éis an fhuinneog a athoscailt.

Gan cárta Wi-Fi roghnaithe ní bhíonn aon rud ceangailte: fanann an tsraith stádais ag
"(níl aon oiriúnóir Wi-Fi roghnaithe — oscail socruithe)".

### 4.2 Péireáil an ceamara (Bluetooth LE)

I **Socruithe**, bloc **"Ceamara & péireáil (Bluetooth LE)"**:

| Réimse/cnaipe | Brí |
|---|---|
| **Ainm BLE** | roghnach. Ní fhógraíonn an ceamara ach deireadh a uimhreach sraithe, m.sh. `9SVKRS`. Fág folamh = tógtar an gléas is láidre a thairgeann seirbhís `BE80` agus fíoraítear é in aghaidh a fhaisnéis ghléis. |
| **SSID an cheamara** | ainm Wi-Fi an cheamara, m.sh. `Luna Ultra 9SVKRS.OSC`. Socraítear le linn péireála é. |
| **Tosaigh péireáil** | aimsíonn sé an ceamara thar BLE agus léann sé **SSID agus pasfhocal Wi-Fi** amach as, agus stórálann sé an dá rud. |
| **Cealaigh** | cealaíonn sé iarracht péireála atá ag rith. |
| **Insamhladh (gan ceamara)** | rith tástála gan raidió — le haghaidh fabhtcheartaithe amháin. |

**Iarrann an ceamara ceadú ar a thaispeáint féin — deimhnigh ansin é.** Taispeánann loga na péireála ansin m.sh.
`Péireáilte: … · S/N … · Wi-Fi "Luna Ultra …OSC" (pasfhocal léite, 12 charachtar)`. Stóráiltear an pasfhocal
sna socruithe agus **ní** scríobhtar chuig an loga é.

### 4.3 Ceangail

1. Sa phríomhfhuinneog brúigh **Ceangail** (tarlaíonn sé go huathoibríoch ar an tosú).
2. Mura bhfuil Wi-Fi an cheamara ceangailte go fóill, **ceanglaíonn an tseirbhís í féin ar an tosú** (féach §7) —
   nó brúnn tú **Ceangail Wi-Fi**.
3. **Cainéal rialaithe: ceangailte (píopa '…')** agus **Físeán: ag rith … fps** deimhníonn siad an oibríocht.
4. Roghnaigh an ceamara fíorúil in OBS/Teams/Chrome (§1) — tá an pictiúr ann.

---

## 5. An phríomhfhuinneog

Is féidir an fhuinneog a shocrú ar thrí bhealach faoi **Dromchla** sa cheanntásc — **Cúntóir**, **Cockpit**
agus **Stiúideo** (tairgeann an triúr acu na feidhmeanna céanna; téann §25 tríothu). In aice leis, rothaíonn an lasca
**domhan datha** trí **Meaitseáil Windows** / **Geal** / **Dorcha** agus athphéinteálann sé barraí teidil Windows
mar aon leis an bhfuinneog.

Cuireann an chuid eile den chaibidil seo síos ar shocrú **Cockpit**. Tá a inneachar taobh thiar de cheithre chluaisín —
coinníonn an cluaisín **Ceamara** rialtáin an cheamara (stádas, físeán, taifeadadh, rianú agus ceann), an
cluaisín **Pictiúr** na socruithe pictiúir (§18), an cluaisín **Diagnóisic** staid an phictiúir agus an
tsrutha, agus an cluaisín **Logáil** an loga. Tá réimsí na seirbhíse agus an naisc i ngrúpa infhillte
dá gcuid féin **faoi bhun na gcluaisíní** (i socrú **Cúntóir** tá gach rud seachas na trí chnaipe mhóra faoi *Tuilleadh*).

### Socrú an Chúntóra

Cuireann **Cúntóir** na trí ghníomh is coitianta chun tosaigh:

| Cnaipe | Fotheideal |
|---|---|
| **Tosaigh taifeadadh** (nó **Stop taifeadadh**, agus é ag rith) | *ar chárta an cheamara* / *ag rith — stop anseo* |
| **Sábháil na soicindí deireanacha** | *athimirt láithreach ón bpictiúr beo* |
| **Ailínigh an ceann** | *láraigh, múscail nó athghairm réamhshocrú* |

Os a gcionn leanann líne stádais an ceamara — `An ceamara á sheiceáil …`, `Tá ceamara <name> réidh — tá an
pictiúr ag rith ag <n> fps.`, `Tá ceamara <name> ceangailte — tá an pictiúr fós ar feitheamh.` nó
`Níl ceamara <name> ceangailte — tá "Ceangail Wi-Fi" faoi "Tuilleadh".` Tá gach rud eile — ceann, réamhshocruithe,
cosán pictiúir, nasc, diagnóisic agus an loga — fillte faoin leathnóir **Tuilleadh — ceann,
réamhshocruithe, cosán pictiúir, nasc, diagnóisic**. Is é **Cockpit** an socrú a gcuireann an chuid eile den
chaibidil seo síos air; cuireann **Stiúideo** an rialtán ar chlé agus réamhamharc mór ar dheis.

### Stádas

| Sraith | Brí |
|---|---|
| **Seirbhís** | staid seirbhíse: `Seirbhís Windows ag rith` / `Seirbhís Windows stoptha` / `seirbhís Windows ag tosú …` / `seirbhís Windows ag stopadh …` / `níl aon tseirbhís Windows ann (build forbartha)` |
| **Cainéal rialaithe** | nasc na fuinneoige seo leis an tseirbhís: `ceangailte (píopa '…')` nó `níl sé ceangailte — tosaigh an tseirbhís, ansin cliceáil Ceangail` |
| **Físeán** | méid na fáinne, ráta fráma agus frámaí scríofa de chosán an cheamara ghníomhaigh (`Fáinne 3×720 · @ 30 fps · 1234 fráma scríofa`) |
| **Uillinn an chinn** | suíomh deireanach an chinn a léadh (`roll 0,0° · pitch 0,0° · yaw 0,0°`); roimh an chéad "Léigh uillinneacha" léann sé `(níl sé sa stádas — fiosraigh le "Léigh uillinneacha")` |
| **Cuibheoir Wi-Fi** | an cuibheoir ceangailte + `ifIndex` — sin a dhéanann idirdhealú idir dhá cheamara; gan roghnú `(níl aon oiriúnóir Wi-Fi roghnaithe — oscail socruithe)` |
| **Ceamara** | ceamara péireáilte (ainm/sraithuimhir) nó `(níl sé péireáilte)` |
| **NDI** | staid aschurtha NDI: `gníomhach (1 receiver)` / `gníomhach (waiting for receivers)` / `off` / `runtime not found` / `anaithnid`. Fad a bhíonn an rithchóras ar iarraidh, osclaíonn cnaipe **Íoslódáil rithchóras NDI** in aice na líne an leathanach oifigiúil (ndi.video). Sonraí: §17. |
| **Crua-earraí** | an rud a thuairiscíonn **an ceamara féin**: `cadhnra 99 % · SD saor 100 GB as 128 GB · is féidir 1:30 a thaifeadadh · ceamara 38 °C`. Ní thaispeántar ach luachanna a tuairiscíodh — mura bhfuil aon rud seolta ag an gceamara go fóill, léann sé `níl aon tuairisc ón gceamara fós` in ionad 0. Iompaíonn an líne **oráiste** ar chadhnra faoi bhun 15 %, ar chárta beagnach lán nó ar theocht bhraiteora ard (is dearg é taifeadadh, is oráiste é rabhadh — ná measc iad). Taispeántar na luachanna céanna in `GET /api/status` fad a bhíonn an t-endpoint rialaithe áitiúil ar siúl. Sonraí: §20. |
| **Cáilíocht íomhá** | an rud a ríomhann an tseirbhís **i ndáiríre**: `off`, nó m.sh. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Tá na bratacha i gclárú na seirbhíse agus ní bhíonn aithne orthu ach ag an tseirbhís — ní dhéanann an feidhmchlár ach iad a scáthánú anseo. Tuairiscíonn seirbhís atá ró-shean le haithne a bheith aici ar an réimse `anaithnid (seirbhís níos sine)` in ionad líne mheasctha. Sonraí: §18. |

### Físeán

* **Tabhair an taispeáint ar ais** — tugann sé taispeáint an cheamara ar ais; tagann sos ar an bhfíseán beo.
* **Faigh an físeán ar ais** — tugann sé an físeán beo ar ais tar éis an taispeáint a scaoileadh.
* Nóta sa fhuinneog: ní féidir taispeáint an cheamara agus an pictiúr beo a bheith ann le chéile sa
  build reatha de LunaBridge. Cibé an féidir **an dá rud ag an am céanna** is **pointe seiceála oscailte** é de chéim
  an tionscadail seo (is féidir le haip Android an cheamara an dá rud a dhéanamh; i gcás LunaBridge níor tomhaiseadh fós é). Sonraí: §9.

### Taifeadadh & rianú

| Eilimint | Éifeacht |
|---|---|
| **Tosaigh taifeadadh** / **Stop taifeadadh** | taifeadadh **ar an gceamara** leis na socruithe a rinneadh ansin — leanann an pictiúr beo ar aghaidh. Taispeánann an líne **Taifeadadh:** `díomhaoin`, `ag taifeadadh <name>, <n> s` (lampa dearg) agus tar éis an stopadh `Taifeadadh sábháilte: <path>` — tá an cosán sin **ar an gceamara**, ní ar an ríomhaire. |
| **Tosaigh rianú domhain** / **Stop rianú domhain** | cosúil le brú amháin ar luamhán an cheamara: lorgaíonn an ceamara an t-ábhar é féin agus leanann sé é. Taispeánann an líne **Rianú domhain:** `as` nó `gníomhach <values>`. |

### Réamhamharc beo san fheidhmchlár

* **Taispeáin réamhamharc** taispeánann sé pictiúr an cheamara **laistigh den fhuinneog** (na frámaí céanna agus atá in OBS, ach
  gan aon rud a sheoladh amach). Léann an réamhamharc an chuimhne íomhá chéanna leis an gceamara fíorúil,
  agus sin an fáth a ritheann sruth, réamhamharc agus taifeadadh ag an am céanna; tarraingítear an bosca rianta os a chionn
  i ndath dearg. Gan pictiúr deir sé `níl aon chuimhne íomhá ón tseirbhís go fóill`.

Taifeadadh, rianú domhain agus réamhamharc go mion: §10.

### Seirbhísí & nasc (seirbhís, nasc, cáilíocht pictiúir, geoiméadracht)

Tá na cnaipí agus na réimsí seo i socruithe **Cockpit** agus **Stiúideo** sa ghrúpa infhillte
**Seirbhísí & nasc — seirbhís, nasc, cáilíocht pictiúir, geoiméadracht** faoi bhun na gcluaisíní; sa
**Chúntóir** tá siad faoi *Tuilleadh*. Taispeánann an cluaisín **Diagnóisic** ina dteannta staid an
phictiúir agus an tsrutha.

| Cnaipe/réimse | Éifeacht |
|---|---|
| **IP ceamara** | réamhshocrú `192.168.42.1` — ní athraítear ach amháin má fhreagraíonn an ceamara ar sheoladh eile. |
| **Ceangail** | ceanglaíonn sé an fhuinneog seo leis an tseirbhís atá ag rith (go huathoibríoch ar an tosú). |
| **Ceangail Wi-Fi** | cuireann sé cuibheoir an cheamara seo ar ais ar Wi-Fi an cheamara gan socruithe Wi-Fi Windows a oscailt (úsáideann sé an phróifíl Windows sábháilte). Déanann an tseirbhís iarracht é seo ar an tosú cheana féin — is le haghaidh naisc a thit níos déanaí an cnaipe. |
| **Tosaigh seirbhís** / **Stop seirbhís** | tosaíonn/stopann sé an tseirbhís Windows (b'fhéidir go dteastaíonn cearta riarthóra chun tosú). Má tá sí ag rith cheana, ní tharlaíonn aon rud. |
| **Atosaigh físeán** | cabhair tosaigh nuair a reoitear an pictiúr. |
| **Stop físeán** | críochnaíonn sé an tarchur beo go glan — faigheann an ceamara a thaispeáint ar ais. |
| **Cáilíocht íomhá na seirbhíse** | roghchlár anuas de phróifílí réamhdhéanta (720p mar a bhí, 1080p Lanczos, le/gan géarú CAS, le/gan GPU, 1440p) móide an cnaipe **Cuir i bhfeidhm**. Socraítear an liosta de réir staid **iarbhír** na seirbhíse: ní roghnaítear roimh ré ach amháin nuair a mheaitseálann an phíblíne *agus* méid an phictiúir próifíl go beacht; mura ndéanann, ní roghnaítear aon rud agus deir an líne thíos an rud a thuairiscíonn an tseirbhís — bheadh próifíl a roghnaíodh go mícheart ina maíomh faoi shocrú nach bhfuil ag rith. Iarrann **Cuir i bhfeidhm** cearta riarthóra (UAC), atosaíonn sé an tseirbhís (titeann an pictiúr ar feadh cúpla soicind) agus níl sé ar fáil ach don leagan **suiteáilte**. Sonraí: §18. |

**Cás amháin in aghaidh an cheamara.** Ritheann an tseirbhís de ghnáth go huathoibríoch sa chúlra.

### Ceann ceamara

Tarraing sleamhnán agus scaoil é — bogann an ceann chuig an suíomh sin. Coinníonn na sleamhnáin na luachanna
**iarrtha**, taispeánann an tsraith uillinne thuas an suíomh **iarbhír**.

| Eilimint | Brí |
|---|---|
| **Luascadh** | −180° … +180°. Is é 0° an treo chun tosaigh, ±180° an treo chun cúil. Idir thart ar −58° agus −120° tá **earnáil bhacáilte** (stadán); tá na luachanna taobh thall di (síos go −180°, an cúl clé) inrochtana trí chliceáil go díreach. |
| **Claonadh** | −60° … +90°. Faoi bhun −60° téann an ceann in aghaidh a stadáin, agus mar sin críochnaíonn an sleamhnán ansin. |
| **Lionsa** | **Leathan** nó **Teilealionsa** — cé acu atá feistithe. Aistríonn an teilealionsa an fhuinneog zúmála **ar fad**: 4.5× … 22.5× in ionad 1× … 15×. Leanann raon agus pointí céime an tsleamhnáin é seo. Fanann an léamh sa scála atá ag an lionsa féin; tiontaíonn an tseirbhís é don cheamara (teile 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), nó ní ghlacann an ceamara leis an luach. |
| **Zúmáil** | 1× … 15× ar an lionsa leathan, 4.5× … 22.5× leis an teilealionsa. Tá pointí céime seasta ag an gceamara (leathan 1× / 2× / 3× / 6× / 12× / 15×, teile 4.5× / 9× / 13.5× / 18× / 22.5×); eatarthu tá an raon **leanúnach**. An t-ordú céanna le barra zúmála an fheidhmchláir (cmd 9). Rampaíonn an lionsa in ionad léim — taispeánann an líne thíos an luach **a léitear ar ais ón gceamara**, léite go dtí go socraíonn sé. Déanann an ceamara **neamhaird** ar luachanna lasmuigh den fhuinneog, ní chuingrítear iad — agus sin an fáth a gcríochnaíonn an sleamhnán ansin. |
| **Zúmáil 1×** (**Zúmáil 4.5×** leis an teilealionsa) | ar ais go tús na fuinneoige zúmála — an luach a dtéann an ceamara féin ar ais chuige ar athrú móid. |
| **Léigh uillinneacha** | léann sé an suíomh reatha ar ais ón gceamara. |
| **Lár (0°/0°/0°)** | bogann sé chuig an suíomh láir. |
| **Múscail ceann** | múscaíonn sé ceann atá ina chodladh. Déanann ceann ina chodladh **neamhaird ar orduithe suímh** agus tuairiscíonn sé nonsense — múscail ar dtús, ansin léigh. |
| **Bog an ceann beo fad a choinnítear an sleamhnán** | leanann an ceann fad a tharraingíonn tú (uasmhéid ~20 ordú/s); gan an tic ní bhogann sé ach nuair a scaoileann tú é. |

Níl **aon fheidhm** ag an rolla (rothlú) ar an bhfeiste seo.

### Logáil

Gach gníomh agus gach freagra ón tseirbhís, lena n-áirítear an uathoibriú Wi-Fi. Glanann **Glan** an pána,
coinníonn **Scrollaigh go huathoibríoch** an líne is nua le feiceáil.

### Leagan, nuashonrú, logálacha, díshuiteáil, cabhair

| Eilimint | Éifeacht |
|---|---|
| **Leagan** | build suiteáilte (ón gcomhad `VERSION` in aice an EXE). |
| **Seiceáil le haghaidh nuashonruithe ag an tosú** / **Seiceáil anois** | cuardaíonn sé an build is nuaí ar GitHub agus suiteálann sé é ar iarratas (§12). |
| **Cabhair** | osclaíonn sé an treoir thapa laistigh den aip: sé chéim chun pictiúr, cabhair Wi-Fi, fabhtcheartú — móide cnaipí don lámhleabhar seo mar PDF agus don fhillteán ina bhfuil sé. Oibríonn sé gan idirlíon, i.e. i WLAN an cheamara freisin. |
| **Easpórtáil logaí (ZIP)…** | bailíonn sé loga an GUI, socruithe, stádas an cheamara, sonraí cuibheora/líonra agus logálacha na seirbhíse in **aon chomhad ZIP amháin** — sin é an ceangaltán le haghaidh iarratais tacaíochta. |
| **Díshuiteáil…** | baineann sé an tseirbhís agus an ceamara fíorúil; coinnítear na socruithe i `C:\ProgramData\LunaBridge`. |

---

## 6. Dara ceamara (a chuibheoir féin, a sheirbhís féin)

Faigheann gach Luna Ultra **a chuibheoir Wi-Fi féin** agus **a sheirbhís féin**; is é `192.168.42.1` an dá cheamara,
ní dhéanann ach an cuibheoir (`ifIndex`) idirdhealú eatarthu.

1. Péireáil an dara ceamara leis an **dara** cuibheoir (socruithe, §4.1/§4.2).
2. Rith **`Zweite-Kamera.cmd`** ón ZIP **mar riarthóir**.
   Ní iarrann sé ach **innéacs an chuibheora** (réamhshocrú `46` = `WLAN 4`) agus **SSID an dara
   ceamara** (Enter = díorthaigh ó na próifílí Windows sábháilte). Cruthaíonn sé seo an tseirbhís
   **`LunaBridge 2`** leis an gceamara fíorúil `LunaBridge 2 Virtual Camera`.
3. Sa chliant aistrigh idir ceamaraí ag an mbarr (**Bainistigh ceamara:**) — taispeánann an tsraith **Cuibheoir Wi-Fi**
   cén ceamara atá ar cén cuibheoir.

> Ní oibríonn dhá cheamara ar **aon** chuibheoir amháin: ní féidir le Windows a bheith ach i líonra amháin in aghaidh an chuibheora.
> Titeann an nasc ansin nó ní théann an phéireáil aon áit.

Ón stór (forbairt) is é seo
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) le `-IfIndex` agus `-WlanSsid`.

---

## 7. Uathoibriú Wi-Fi agus naisc a thiteann

Is leis an tseirbhís nasc an cheamara — thar atosuithe ríomhaire freisin.

**Ar thosú na seirbhíse:**

1. Tá Wi-Fi an cheamara **ceangailte cheana** → aon rud le déanamh, deir an loga é
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. **Níl sé ceangailte** agus tá an SSID ar eolas (`--wlan-ssid`, socraithe ag an suiteálaí ón
   bpéireáil) → ceanglaítear leis an **bpróifíl Windows sábháilte** agus fanann an tseirbhís ar an nasc
   (réamhshocrú suas go 20 s, `--wlan-timeout-ms`).
3. **Níl** aon SSID socraithe → díorthaíonn an tseirbhís é ó na próifílí Windows sábháilte. Má tá **dhá**
   líonra ceamara sábháilte ní dhéanann sé **buille faoi thuairim** — liostaíonn an loga an dá cheann agus ainmníonn sé an lasca:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Fad a bhíonn sé ag rith — athdhéanann an t-uathoibriú:**

Níl sa cheangal ar an tosú ach an chéad iarracht. **Chomh fada nach dtagann aon phictiúr**, déanann an tseirbhís iarracht
arís **uair sa nóiméad** (`--wlan-retry-sec`, réamhshocrú `60`; múchann `--no-wlan-retry` é) — mar sin is féidir leat
an ceamara a chur ar siúl níos déanaí gan aon rud a bhrú. Fad a bhíonn an pictiúr ag rith, ní iarrann an tseirbhís aon rud agus ní scríobhann sí aon rud.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Ní iompraíonn ach an **chéad** teip de rith an leid iomlán; ní ainmníonn na hathráite ach an chúis
(ní athdhearbhaíonn an lámhleabhar seo é féin gach nóiméad). A luaithe a oibríonn sé, tagann an líne cheangailte chun solais sa
loga — is féidir leis an bpictiúr teacht anois.

**Má thiteann an nasc níos déanaí**, athcheanglaíonn an cnaipe **Ceangail Wi-Fi** sa phríomhfhuinneog é —
gan socruithe Wi-Fi Windows. Caithfidh an líonra a bheith **ceangailte de láimh uair amháin**: sábhálann Windows
an phróifíl ar an gcéad phéireáil, agus ní féidir leis an tseirbhís ach próifílí den sórt sin a cheangal.

**Teachtaireachtaí sa loga** (na cinn thábhachtacha — go beacht mar a thaispeántar sa fhuinneog iad):

| Teachtaireacht | Brí / cad le déanamh |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | ceangal ar siúl. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | gach rud i gceart, ní gá aon rud a dhéanamh. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | d'éirigh leis an gceangal. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | níor ceanglaíodh an ceamara de láimh riamh ar an gcuibheoir seo (nó tá an SSID mílitrithe). Caithfidh na líonraí atá liostaithe a bheith leis an gceamara — nó roghnaítear an cárta Wi-Fi mícheart. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | cuibheoir ar iarraidh/díchumasaithe nó plugáilte isteach i ríomhaire eile. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | ceamara as, as raon, nó níl a AP suas go fóill. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | déan péireáil (§4.2) nó cuir isteach an SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | dhiúltaigh Windows don cheangal (m.sh. próifíl bhriste) — ceangail an líonra de láimh uair amháin, ansin triail arís. |

Tuairiscíonn an **tseirbhís** an t-uathoibriú céanna ina loga féin (`C:\ProgramData\LunaBridge\logs`,
le réimír `[wlan ]`). Tá tábhacht ag dhá cheann de na línte sin don socrú, mar a tharlaíonn siad ar an tosú agus
**ní** thaispeántar sa fhuinneog iad:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Tuilleadh línte seirbhíse: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Ní **ionadaí do shocruithe Windows** é an t-uathoibriú: úsáideann sé próifílí atá ann cheana ach ní
chruthaíonn sé aon cheann. Tar éis na chéad phéireála ní theastaíonn liosta Wi-Fi Windows uait a thuilleadh.
Múch le `--no-wlan` é.

---

## 8. Rith gan an GUI (seirbhís de láimh)

Is gnáthfheidhmchlár Windows í an tseirbhís agus is féidir í a thosú go díreach:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Na príomhlascanna:

| Lasca | Brí |
|---|---|
| `--ip` | seoladh ceamara, réamhshocrú `192.168.42.1` |
| `--if-index` | **cuibheoir Wi-Fi don cheamara seo** — gan é, ní féidir idirdhealú a dhéanamh idir dhá cheamara. Cúltaca amháin: seans go n-athraíonn an uimhir tar éis atosaithe |
| `--if-guid` | **ceangal cuibheora cobhsaí** — GUID comhéadain an chuibheora chéanna (`Get-NetAdapter \| fl InterfaceGuid`). Buaileann sé `--if-index`; má tá an cuibheoir ar iarraidh, cuirtear an t-innéacs i bhfeidhm |
| `--wlan-ssid` / `--wlan-profile` | ceangail le líonra (próifíl) an cheamara ar an tosú |
| `--wlan-timeout-ms` (réamhshocrú 20000) / `--no-wlan` | am feithimh an cheangail / múch an t-uathoibriú |
| `--wlan-retry-sec` (réamhshocrú 60) / `--no-wlan-retry` | athdhéan an ceangal fad a bhíonn sé ag rith / gan athdhéanamh |
| `--ffmpeg` | cosán chuig `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | ceamara fíorúil |
| `--no-vcam` | sruthú/díchódú amháin, gan ceamara fíorúil (diagnóisic) |
| `--log <file>` | comhad loga |
| `--no-rewake` | díchumasaigh uathoibriú athmhúscailte an chinn (§11) |
| `--no-stall` / `--no-stall-wake` | faire reoite as / gan an dréimire múscailte (§9) |
| `--stall-rebuild <n>` | tar éis n iarracht theipthe, atóg an seisiún TCP (réamhshocrú 6 ≈ 30 s, `0` = as) |
| `--seconds <n>` | scoir tar éis n soicind (0 = lean ar aghaidh) — le haghaidh tástálacha |

Gan `--service` ritheann an EXE céanna mar phróiseas consóil agus fanann sé inrialaithe ag an GUI.

---

## 9. Taispeáint agus pictiúr beo

* Scaoileann **Tabhair an taispeáint ar ais** taispeáint an cheamara, tógann **Faigh an físeán ar ais** ar ais arís í.
* Ar thosú an fhíseáin bheo seolann an tseirbhís ordú **118 `{1:5}`** (an ceann a oscailt) agus **riamh**
  118 `{1:1}` ("fillte don albam" an fheidhmchláir).
* **Má pháirceálann an ceann ar aon nós** (fuireachas, pictiúr cothrom/liath) aimsíonn an tseirbhís é ó na frámaí
  díchódáilte féin (`ParkedFrameDetector`) agus dúisíonn sí an ceann arís — iarracht amháin ar a mhéad gach 15 s.
  Díchumasaigh le `--no-rewake`.
* **Má stopann an pictiúr fad a fhreagraíonn an cainéal rialaithe i gcónaí** (stopann an t-áiritheoir `frames=` i
  `service.log` ag fás, `connected=True`, agus aontaíonn an ceamara gach ordú), tá an cosán beo
  sáinnithe **laistigh den cheamara** — ní an fáinne, ní an ceamara fíorúil, ní an Wi-Fi. Déanann an tseirbhís
  é féin a ghrádú, céim amháin gach 5 s: `cmd 1`, ón tríú hiarracht freisin an dréimire dúisithe
  (226/248/118), agus ó `--stall-rebuild` (réamhshocrú: an séú hiarracht, i.e. tar éis thart ar 30 s) scaoiltear
  **an seisiún TCP agus atógtar é**. Ní ath-thógann ach seisiún nua cosán beo an cheamara
  (tomhaiste 2026-12-01: chríochnaigh stad sé nóiméad a luaithe a bhí seisiún úr ann). Logáiltear gach céim
  mar líne `[stall]` (§14); díchumasaigh le `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Páirceálann an ceamara de bhreis air sin as a stuaim féin de réir a amadóra **Auto Power Off** nuair nach bhfuil aon seisiún ag rith —
  socraigh é sin go *Never* ar an bhfeiste más gá don cheann fanacht amuigh.
* **Pointe seiceála oscailte:** an féidir taispeáint an cheamara agus an pictiúr beo a bheith ann **ag an am céanna**.
  Tá sé dearbhaithe gur féidir le feidhmchlár Android an cheamara an dá rud a dhéanamh le chéile; do LunaBridge níor
  tomhaiseadh é seo. Cuireann nóta an chliaint síos air mar **airí de chuid na feiste** ("Ní féidir taispeáint an cheamara féin
  agus an físeán beo a bheith ann le chéile ar an bhfeiste — is amhlaidh atá an ceamara déanta, agus
  iompraíonn an feidhmchlár oifigiúil mar an gcéanna.") — ní thacaítear ach le toradh **LunaBridge** go
  dtí seo; fanann an ráiteas faoin bhfeiste féin oscailte go dtomhaistear é.

---

## 10. Taifeadadh, rianú domhain agus réamhamharc beo

Tiomáineann na trí rialtán seo an **ceamara**, ní an ríomhaire. Téann siad tríd an tseirbhís (§5, "cainéal
rialaithe") — **níl** gá le feidhmchlár an cheamara féin. Le dhá cheamara baineann siad i gcónaí leis an gceann
a roghnaítear ag an mbarr: roghnaigh an ceamara, brúigh **Ceangail**, ansin úsáid na cnaipí.

### Taifeadadh

| Eilimint | Éifeacht |
|---|---|
| **Tosaigh taifeadadh** | tosaíonn an taifeadadh **ar an gceamara**; leanann an pictiúr beo ar aghaidh |
| **Stop taifeadadh** | cuireann sé deireadh leis agus tuairiscíonn sé ainm an chomhaid; fanann an comhad ar an gceamara |
| **Taifeadadh:** | líne stáit le lampa: `díomhaoin` (lampa liath), `ag taifeadadh <name>, <n> s` (lampa **dearg**), tar éis an stopadh `Taifeadadh sábháilte: <path>` (lampa liath) |

* **Ritheann an taifeadadh ar an gceamara, leis na socruithe a dhéantar ansin** (taifeach, ráta fráma,
  formáid). Ní sheolann LunaBridge ach "tosaigh"/"stop" — **níl** aon socruithe taifeadta san fheidhmchlár.
  Más mian leat 4K nó ráta fráma difriúil, socraigh ar an gceamara é.
* **Ní eisiann an pictiúr beo agus an taifeadadh a chéile** (tomhaiste 2026-12-04: ~30 fps gan athrú
  fad atá ag taifeadadh, fanann an seisiún suas). Leanann an pictiúr a théann chuig OBS ar aghaidh.
* **Tá an comhad ar chárta cuimhne an cheamara, ní ar an ríomhaire.** Is é an cosán a thaispeántar
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — ní bhíonn sé ann d'aon ghnó i gcóras comhaid
  Windows. Chun é a fháil: ceangail an ceamara trí USB nó úsáid feidhmchlár an cheamara féin.
* **Tagann ainm an chomhaid mar theachtaireacht ar leith**, thart ar thrí shoicind **tar éis** an ordaithe stoptha —
  ní mar a fhreagra. Ní earráid í líne ghearr fholamh.
* Gan aon taifeadadh ag rith, tuairiscíonn an stopadh `Níl an taifeadadh ag rith (…)`; ansin ní dhéanann an t-ordú
  aon rud.

### Rianú domhain

| Eilimint | Éifeacht |
|---|---|
| **Tosaigh rianú domhain** | cosúil le **brú amháin ar luamhán an cheamara**: lorgaíonn an ceamara an t-ábhar é féin agus leanann sé é |
| **Stop rianú domhain** | stopann an leanúint |
| **Rianú domhain:** | `off` nó `gníomhach <values>` leis na luachanna a thuairiscíonn an ceamara (`x=0.43 y=0.32 w=0.11 h=0.25`, uile 0…1, i gcoibhneas leis an bpictiúr) |

* **Brath, ní roghnú láimhe.** Aimsíonn an ceamara an t-ábhar trí bhrath réad/aghaidhe.
  Is rud eile é bosca a tharraingt de láimh (sprioc a phiocadh) agus ní úsáidtear é anseo.
* **Tar éis an stoptha leanann an ceamara ag brath** agus tuairiscíonn sé bosca — ach **ní leanann sé an
  t-ábhar a thuilleadh**. Filltear an líne stáit ar ais go `off`. Má léitear "tá bosca ag teacht" mar "tá an rianú ag rith"
  measctar rianú stoptha.
* Díreach tar éis ceangal, féadann an tosú teacht **ró-luath**; diúltaíonn an ceamara é le cúis
  (`Ní thosaíonn an rianú (…)`). Ná déan ach brúigh arís.
* Tarraingítear an bosca rianta mar **fhráma dearg** sa réamhamharc beo (thíos) — ach fad a bhíonn an rianú
  ag rith.

### Réamhamharc beo san fheidhmchlár

* Taispeánann **Taispeáin réamhamharc** pictiúr an cheamara **laistigh den fhuinneog** (thart ar 230 px ar airde) — chun
  frámáil, fócas agus rianú a sheiceáil gan aistriú go OBS.
* Léann an réamhamharc **an chuimhne íomhá chéanna a líonann an ceamara fíorúil**; ní dhéanann sé **aon dara
  iarratas físeáin** chuig an gceamara (chaithfeadh an ceamara dara hiarratas i leataobh). Is é sin an fáth a ritheann an sruth, an réamhamharc
  agus an taifeadadh ag an am céanna.
* Má deir sé `níl aon chuimhne íomhá ón tseirbhís go fóill`, níor tógadh aon phictiúr go fóill — tagann an réamhamharc agus
  an sruth le chéile. Ní thaispeántar an pictiúr ach amháin, **ní** shábháiltear é agus ní sheoltar áit ar bith é; is é an rud
  a fhaigheann OBS/Teams an tsraith chéanna frámaí.
* Fanann línte loga na seirbhíse **Gearmáinis** fiú san fheidhmchlár Béarla (`service.log`), m.sh.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Maireachtáil leis an gceann

* Ceann ina chodladh: brúigh **Múscail ceann** ar dtús, ansin **Léigh uillinneacha** — is í an **luach a léitear ar ais**
  an cruthúnas, ní freagra an ordaithe.
* Tar éis tréimhse fholamh níos faide páirceálann an ceamara é féin; dúisíonn an tseirbhís é ar an gcéad phictiúr eile (§9).
* Tugtar suíomhanna i gcéimeanna; sroichte iad pan −180…+180° (earnáil bhacáilte −58…−120°),
  claonadh −60…+90°, rolladh as feidhm.

---

## 12. Nuashonrú

* **Uathoibríoch:** seiceálann "Seiceáil le haghaidh nuashonruithe ag an tosú" (réamhshocrú) leathanach eisiúna GitHub. Má tá
  build níos nua ann íoslódáiltear é, fíoraítear a **sheicsum SHA256**, díphacáiltear an chartlann agus
  tosaítear an suiteálaí le UAC. Stoptar LunaBridge roimhe sin agus atosaítear ina dhiaidh sin é. Coinnítear socruithe i
  `C:\ProgramData\LunaBridge` — coinnítear iad.
* **Láimhe:** íoslódáil an ZIP nua, díphacáil, rith `Install.cmd` — aithníonn an suiteálaí an
  suiteáil atá ann cheana agus coinníonn sé ceangal an chuibheora (`--if-guid`, móide `--if-index` mar chúltaca) agus
  sprioc Wi-Fi (`--wlan-ssid`). Más rud é nach bhfuil aithne ag an suiteáil atá ann cheana ach ar `--if-index`, díorthaíonn an suiteálaí
  an GUID uaidh fad a fhreagraíonn an cuibheoir faoin uimhir sin fós.
  Ní dhéantar teagmháil le comhaid atá comhionann go beartach, agus is é sin an fáth a n-oibríonn nuashonrú thar shuiteáil atá ag rith.
* **Mí-mheaitseáil seicsum** → **ní** shuiteáiltear aon rud (cosaint ar íoslódálacha briste). Íoslódáil an
  ZIP ón leathanach eisiúna arís.

---

## 13. Díshuiteáil

* **Díshuiteáil…** sa chliant (baineann sé an tseirbhís agus an ceamara fíorúil) **nó**
* **`Uninstall.cmd`** ón ZIP a díphacáladh **mar riarthóir** **nó**
* **Aipeanna & Gnéithe** → *LunaBridge*.

Maíonn socruithe, logaí agus an phéireáil cheamara stóráilte i `C:\ProgramData\LunaBridge` agus coinnítear d'aon ghnó
iad — chun iad a bhaint go hiomlán scrios an fillteán sin de láimh.

---

## 14. Logaí, diagnóisic, tacaíocht

**`Diagnose.cmd`** (sa ZIP) bailíonn sé tuarascáil stádais ar an ríomhaire (build Windows, seirbhísí,
cuibheoirí, ceamara fíorúil) agus scríobhann sé in aice leis an script é. Bailíonn **Easpórtáil logaí (ZIP)…** sa chliant
loga an GUI, socruithe, stádas an cheamara agus logaí na seirbhíse de bhreis air sin.

Iarrtar ar iarratas tacaíochta **aon** ZIP easpórtála amháin a cheangal agus a lua:

1. cén chéim a theipeann (suiteáil / péireáil / Wi-Fi / pictiúr / ceamara fíorúil),
2. cén build ceamara (uimhir sraithe) agus cén cuibheoir (an ró `Wi-Fi adapter`),
3. an teachtaireacht loga **ó bhun go barr** — le haghaidh fadhbanna Wi-Fi an líne ó §7 (logálann an tseirbhís i nGearmáinis).

---

## 15. Fabhtcheartú

| Siomptóm | Cúis dóchúil | Leigheas |
|---|---|---|
| `Control channel: not connected` | níl an tseirbhís ag rith | **Tosaigh seirbhís** (riarthóir), ansin **Ceangail**. |
| Gan pictiúr in OBS/Teams | roghnaíodh an gléas mícheart, nó stopadh an tseirbhís | seiceáil liosta na ngléasanna (§1), **Atosaigh físeán**. |
| Fanann an pictiúr dubh, ceann fillte | ceamara i bhfuireachas | **Múscail ceann**, socraigh `Auto Power Off` go *Never*. |
| Ní aimsíonn an phéireáil aon rud | ceamara as / BLE gnóthach / ainm mícheart | cuir an ceamara ar siúl, glan an t-ainm BLE, **Tosaigh péireáil** arís. |
| Éiríonn leis an bpéireáil ach gan pictiúr | níl líonra an cheamara ceangailte | brúigh **Ceangail Wi-Fi**, seiceáil na línte loga i §7. |
| Titeann Wi-Fi tar éis fuireachais | sábháil cumhachta an chuibheora | Bainisteoir Gléas → **Bainistíocht Cumhachta**: glan "Allow the computer to turn off this device". |
| Idirlíon imithe fad a ritheann an ceamara | ceamara ar an aon chuibheoir Wi-Fi amháin | úsáid **dara cuibheoir** (§2). |
| Ní sheachadann an dara ceamara pictiúr | an cuibheoir céanna, an fáinne céanna | cuibheoir féin + seirbhís féin (§6). |
| Ceamara fíorúil ar iarraidh tar éis nuashonraithe | níor cláraíodh an scagaire | rith `Install.cmd` arís (riarthóir). |
| Pictiúr fiarshleamhnaithe, dúbáilte go leor uaireanta, liath (OBS/Teams/Zoom) | bhí méideanna éagsúla ag sruth an cheamara agus an fáinne — tógtar an scagaire do 1280×720 seasta | **Suiteáil an nuashonrú** (§12): ó 1.1.7 scálaíonn an tseirbhís an sruth go méid an fháinne (sínte go dtí 1.1.8 — féach an chéad ró eile). Murar féidir leis an bhfáinne teacht fós, taispeánann an scagaire **dubh** in ionad pictiúir aistrithe agus ainmníonn `service.log` an dá mhéid ("WARNUNG: Ring liefert …") — easpórtáil na logaí (§14). |
| Stopann an pictiúr, freagraíonn an cainéal rialaithe, stopann `frames=` i `service.log` ag fás | ní sheachadann an ceamara aon fhíseán ar an seisiún seo — tá a chosán beo sáinnithe (ní fadhb Wi-Fi, fáinne ná scagaire é) | Ó **1.1.8** fanann an tseirbhís thart ar 30 s agus atógann sí an seisiún TCP í féin (§9); roimhe sin **Atosaigh físeán** nó atosaigh an tseirbhís. Lorg: línte `[stall]` sa loga (§14). |
| Pictiúr sínte go cliathánach nó fáiscthe go hingearach (cóimheas gné mícheart in OBS/Teams/Zoom) | ní shruthaíonn an ceamara 16:9 (m.sh. 4:3 nó portráid), fad atá an fáinne agus an scagaire seasta ag 1280×720. Go dtí **1.1.8** shín ffmpeg an sruth go crua go 1280×720 | **Suiteáil 1.1.10** (§12): scálaíonn an tseirbhís ag caomhnú an chóimheasa gné agus líonann sí an chuid eile le **barraí dubha** — tá an pictiúr ceart ansin, le dubh ar na taoibh (nó barr/bun). Lorg: `[stat ] Hinweis: Kamera streamt WxH …` i `service.log` (§14). |
| Níl aon rud soiléir | — | **Easpórtáil logaí (ZIP)…** agus §14. |

---

## 16. Comhaid sa phacáiste

| Comhad | Cuspóir |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | suiteáil / díshuiteáil (riarthóir) |
| `Install-LunaBridge.ps1` | an suiteálaí a ghlaonn `Install.cmd` air |
| `Zweite-Kamera.cmd` | cruthaigh an dara seirbhís don dara ceamara |
| `install-lunabridge2.ps1` | an script atá taobh thiar de (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | tuarascáil stádais ar an ríomhaire |
| `Set-LunaBridgeQuality.ps1` | athraigh cáilíocht íomhá seirbhíse (lasca + atosú); freisin an rud a ghlaonn an cnaipe **Cuir i bhfeidhm** san fheidhmchlár air (§18) |
| `VERSION` | leagan an phacáiste (taispeánann an cliant é freisin) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | an lámhleabhar seo mar PDF |
| `README-INSTALL.md` / `.en.md` | treoir shuiteála ghearr |
| `THIRD-PARTY.md` / `.en.md` | ceadúnais na gcomhpháirteanna tríú páirtí atá cuimsithe |
| `payload\` | cláir, ffmpeg, ceamara fíorúil; coimeádann `payload\client\help\` na PDFanna a osclaíonn an cnaipe Cabhair |
| `payload\checksums.sha256` | seicsumanna gach comhad sa phacáiste (fíoraíonn an suiteálaí ina aghaidh) |

## 17. Aschur NDI (OBS, vMix, DistroAV)

Fógraíonn gach seirbhís a pictiúr ar an líonra mar **fhoinse NDI** de bhreis air sin — gan aon bhogearraí
breise, gan dara sruth ón gceamara. Tugtar ar an bhfoinse

    MACHINENAME (LunaBridge)        camera 1
    MACHINENAME (LunaBridge 2)      camera 2

Is é an t-ainm roimh na lúibíní ainm meaisín Windows; tagann sé ón amariocht NDI, ní ó
LunaBridge. Is é sin go beacht an téad a phiocann tú in OBS (DistroAV/NDI) nó vMix.

**Costas:** faic, chomh fada nach bhféachann aon duine. Gan aon ghlacadóir ceangailte ní chóipeálann an tseirbhís aon fhráma
ar chor ar bith agus ní sheolann sí aon rud; ní léitear an fáinne ach a luaithe a cheanglaíonn glacadóir. Féach ar an líne **NDI:** sa
phríomh-fhuinneog:

| Taispeáint | Brí |
|---|---|
| `gníomhach (1 receiver)` | tá glacadóir ceangailte, tá frámaí ag sreabhadh |
| `gníomhach (waiting for receivers)` | fógraítear an fhoinse, níl aon duine ag féachaint |
| `off` | aschur NDI díchumasaithe (`--no-ndi`) |
| `runtime not found` | tá an amariocht NDI ar iarraidh ar an ríomhaire seo (saor in aisce ó ndi.video) |
| `anaithnid` | tá an tseirbhís níos sine ná an ghné seo |

**Riachtanas:** an amariocht NDI saor in aisce (NDI 5 nó 6, "NDI Runtime" ó ndi.video) ar an meaisín a
ritheann an tseirbhís. Gan é leanann LunaBridge ag obair gan athrú — ní thuairiscíonn ach an líne NDI
`runtime not found`. Fad atá sé sin amhlaidh, taispeánann an phríomh-fhuinneog cnaipe **Íoslódáil rithchóras NDI**
in aice na líne NDI; osclaíonn sé an leathanach íoslódála oifigiúil (ndi.video). Áirítear an amariocht in NDI Tools
agus tá siad saor in aisce. Caithfidh glacadóirí NDI breathnú ar an ngnáth-LAN/WLAN — ní laistigh d'fholíonra
AP aonraithe an cheamara féin `192.168.42.0/24`.

**Díchumasaigh nó athainmnigh** — cosúil le hainm an cheamara fhíorúil, is socrú ag am suiteála é:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # no NDI source
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # different source name
```

Gan argóintí tá NDI **ar siúl** agus iompraíonn sé ainm an cheamara fhíorúil (`--vcam-name`), i.e.
`LunaBridge` nó `LunaBridge 2`. Maíonn an socrú i gclárú na seirbhíse; athrú níos déanaí
ciallaíonn sé an script suiteála a rith arís mar riarthóir.

**Dhá cheamara, dhá fhoinse:** ritheann ceamara 1 agus ceamara 2 mar sheirbhísí ar leith le fáinní ar leith
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — agus is é sin an fáth a dtagann dhá ghléas NDI neamhspleácha chun solais in OBS,
agus is féidir gach ceann acu a ghabháil as a stuaim féin.

## 18. Cáilíocht íomhá (scálú, GPU, géarú)

Seolann an ceamara **720p thar Wi-Fi**. Díchódaíonn an tseirbhís HEVC agus cuireann sí frámaí NV12 isteach sa
fháinne roinnte a léann an ceamara fíorúil, an réamhamharc agus NDI uaidh. *Conas* a dhéanann sí é sin is socrú
seirbhíse é: is é an réamhshocrú go beacht an t-iompar a bhí agat, agus ar iarratas scálaíonn sé le Lanczos,
díchódaíonn sé ar an GPU agus géaraíonn sé go freasúil don chodarsnacht.

| Lasc | Luachanna | Réamhshocrú |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= sean-iompar) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | méid fógartha (fáinne, ceamara fíorúil, NDI) | `1280` / `720` |

**Ceann thuas agus scáthán (`--flip`, `--mirror`).** Rothlaíonn `--flip on` an pictiúr 180° — do
cheamaranna atá crochta bun os cionn ó thruss nó ó bhoom. Is fíor-rothlú é, ní scáthán aise: ríomhann an
tseirbhís `hflip,vflip`. Scáthánaíonn `--mirror on` go cothrománach (`hflip`), do theileapromptaer agus
do rigí scátháin. Suíonn an dá cheann **roimh** an bhfáinne roinnte, mar sin ríomhtar iad uair amháin agus bíonn siad ceart ansin don
cheamara fíorúil, NDI agus an réamhamharc ag an am céanna — ní trí huaire.

San fheidhmchlár tá an dá lasc faoi **Seirbhísí & nasc → Céimseata pictiúir** ("Rothlaigh 180° (feistiú os cionn nó boom)" agus
"Scáthánaigh go cothrománach"), agus an cnaipe **Cuir céimseata i bhfeidhm** díreach fúthu. Cosúil le scálú agus
géarú is le clárú na seirbhíse iad, ach tá a gcnaipe féin acu: ní scríobhann **Cuir céimseata
i bhfeidhm** ach `--flip`/`--mirror` **amháin** agus atosaíonn sé an tseirbhís (UAC) — fanann méid, méadú agus
géarú mar atá siad, mar go n-iompraíonn an script lasca nach dtugtar ón
gclárú atá ann cheana. Scríobhann an cnaipe **Cuir i bhfeidhm** sa bhloc cáilíochta thuas an chéimseata mar aon
leis an bpróifíl roghnaithe. Atosaíonn an dá chnaipe an tseirbhís agus teastaíonn cearta riarthóra uathu. Chomh fada
agus nach bhfuil céimseata na seirbhíse atá ag rith ar eolas tá na lasca faoi ghlas — fearr iad a fhágáil
i leataobh ná rothlú atá ann cheana a chealú trí thimpiste.

**Leanann pan/claonadh an rothlú.** Le pictiúr rothlaithe aisiompaíonn an feidhmchlár treo an tsleamhnáin agus an réamhshocraithe
go huathoibríoch, ionas go dtéann "clé" go clé i ndáiríre. Le pictiúr scáthánaithe tá an ais chothrománach
aisiompaithe; le 180° tá an dá ais. Clúdaíonn sé seo na sleamhnáin, na heochracha saighead agus na réamhshocruithe — tiomáineann réamhshocrú
stóráilte go dtí an áit chéanna sa phictiúr i gcónaí, cibé céimseata atá ag rith.

**Nóta praiticiúil ar `--hwdec cuda`:** le díchódú crua-earraí cóipeáiltear na frámaí díchódáilte ar ais ó
VRAM isteach i RAM an chórais (`hwdownload`) sula sroicheann siad an fáinne roinnte `LunaBridgeFrames` agus NDI. Ar
iGPU lag, ciallaíonn dhá cheamara ag rith `--hwdec` go ritheann an t-athléamh seo faoi dhó thar an mbus PCIe céanna — do
720p30, is féidir le díchódú CPU íon (`off`) ualach bus níos ísle agus rátaí fráma níos seasta a thabhairt ná `--hwdec`.

**Á athrú san fheidhmchlár:** *Seirbhísí & nasc → Cáilíocht íomhá na seirbhíse* → pioc próifíl → **Cuir i bhfeidhm**.
Socraítear an liosta go dtí an staid **iarbhír** (féach §5): má thagann píblíne *agus* méid le haon phróifíl, ní roghnaítear aon rud
roimh ré agus deir an líne thíos an rud a thuairiscíonn an tseirbhís i ndáiríre. Teastaíonn cearta
riarthóra (UAC) ó **Cuir i bhfeidhm** agus atosaíonn sé an tseirbhís — titeann an pictiúr ar feadh cúpla soicind. **Ina dhiaidh sin tógann an réamhamharc,
an ceamara fíorúil agus NDI an mhéid pictiúir nua chucu féin** — ní theastaíonn atosú ón bhfeidhmchlár;
atógann an réamhamharc é féin chuig an méid nua. Fanann iontráil an cheamara i
Teams/OBS; ní athchruthaítear an ceamara fíorúil, mar go bhfágfadh a athchruthú
iontrálacha dúbailte.

**Á athrú i dteirminéal** (an script céanna a ghlaonn an cnaipe air):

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

Teastaíonn **cearta riarthóra** ón script (scríobhann sé chuig clárú na seirbhíse). Ní athraíonn sé ach
na lasca cáilíochta; fanann ainm an cheamara, an cuibheoir Wi-Fi, an t-ainm NDI agus gach rud eile sa chlárú
mar a bhí siad. Logálann sé chuig `C:\ProgramData\LunaBridge\quality.log`.

**Ag am suiteála nó nuashonraithe** glacann `Install-LunaBridge.ps1` leis na socruithe céanna (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Coinníonn nuashonrú
**gan** na lasca sin an rud a bhí ag an tseirbhís cheana — maireann an socrú trí nuashonruithe,
agus baineann an díshuiteáil é mar aon leis an tseirbhís.

**Dhá nóta macánta.** Ní cheapann an méadú aon mhionsonra: fanann an fhoinse 720p, agus is é an bua *céim* mhaith amháin
scálaithe le Lanczos in ionad dara ceann saor taobh istigh de Teams nó OBS, móide géarú CAS
in aghaidh na boige a fhágann comhbhrú Wi-Fi ina dhiaidh. Déanann 1440p/2160p an pictiúr níos mó, ní
níos fearr. Agus **caithfidh** na lasca teacht le méid pictiúir an fháinne — agus is é sin an fáth a léann an ceamara fíorúil
an méid ó cheanntásc an fháinne agus a fhógraíonn sé go beacht an rud a tháirgeann an tseirbhís; méid a athraítear de
láimh gan atosú seirbhíse ní thugann sé aon phictiúr duit.

**Dhá cheamara:** baineann an socrú le *seirbhís* amháin an ceann. Do cheamara 2 pioc an tseirbhís `LunaBridge2`
(`-ServiceName LunaBridge2`), nó aistrigh an ceamara i liosta ceamara an fheidhmchláir — ansin taispeánann an liosta
luachanna an cheamara sin.

---

## 19. Réamhshocruithe, Stream Deck/Companion agus tally

### Réamhshocruithe (suímh sheasta ceamara)

Sé shliotán in aghaidh an cheamara. Is cnaipe é gach sliotán sa bharra os cionn na n-aiseanna: **athghaireann cliceáil chlé**,
**osclaíonn cliceáil dheas** an roghchlár (athghairm, sábháil/forscríobh, athainmniú, glanadh). Sábhálann an cnaipe **An áit reatha chuig sliotán…**
an áit reatha ar shliotán roghnaithe.

Meabhraíonn réamhshocrú **pan, claonadh, céim zúmála agus lionsa** (leathan nó teile). Tiomáintear an lionsa ar dtús,
mar go n-aistríonn an teilealionsa an fhuinneog zúmála ar fad — is méid pictiúir éagsúil é "6×" ón lionsa leathan
ina dhiaidh sin. Ní chuirtear an chéim zúmála i bhfeidhm ach amháin nuair a oireann sí do raon an lionsa fhógartha;
mura n-oireann, fanann an zúmáil mar atá agus tá an ghluaiseacht fós ceart.

**Tomhas a stóráiltear.** Agus é á shábháil, léann an feidhmchlár an uillinn ar ais ón gceamara
in ionad suíomh an tsleamhnáin a thógáil: is é an sleamhnán an *t-ordú* deireanach, agus níor chuir ceann ina chodladh
i bhfeidhm riamh é. Tar éis gluaiseachta láimhe ar an ngimbal ní thagann aon réamhshocrú leis an uillinn iarbhír a thuilleadh —
ansin imíonn aibhsiú an tsliotáin as a stuaim féin in ionad fanacht ag lonrú.

Baineann réamhshocruithe **leis an gceamara**, ní leis an liosta: stóráiltear iad faoi ainm píopa na seirbhíse.
Mar sin tá tacair ar leith ag dhá cheamara, agus ní chailleann athainmniú ceamara sa chomhéadan iad. Maíonn siad
i `settings.json` in aice leis na socruithe eile.

| Eochair | Éifeacht |
|---|---|
| `Ctrl+1` … `Ctrl+6` | athghairm réamhshocrú 1–6 (eochaircheap uimhriúil freisin) |
| `Ctrl+R` | tosaigh/stop an taifeadadh |

Oibríonn na haicearraí chomh fada agus a bhíonn fócas ag an bpríomh-fhuinneog — cibé réimse atá roghnaithe.

### Endpoint rialaithe áitiúil (Stream Deck, Companion)

Seirbhís bheag HTTP ar **`127.0.0.1`**, **as** de réir réamhshocraithe. Cuir ar siúl é sna **Socruithe**
("Endpoint rialaithe áitiúil", port réamhshocraithe **17823**). Éisteann sé ar an loopback amháin, mar sin
ní féidir teacht air ón taobh amuigh; ní osclaíonn clár a osclaíonn port é ach ar iarratas sainráite.

| Glao | Éifeacht |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | athghairm réamhshocrú |
| `POST /api/recording/start` | tosaigh an taifeadadh |
| `POST /api/recording/stop` | stop an taifeadadh |
| `POST /api/recording/toggle` | malartaigh an taifeadadh |
| `POST /api/tracking/toggle` | malartaigh an rianú domhain |
| `POST /api/patrol/start` | tosaigh an patról (deireadhphointí agus luas ó na socruithe) |
| `POST /api/patrol/stop` | cuir deireadh leis an bpatról (ní sos — níl cnaipe atosaíochta ag aon rialtán cianda) |
| `POST /api/patrol/toggle` | malartaigh an patról |
| `POST /api/replay/save` | sábháil an maolán athsheinm láithrigh |
| `GET /api/status` | staid mar JSON |

Is JSON iad na freagraí — earráidí freisin, ionas nach stróiceann `curl | jq` ar leathanach HTML. Tugann cosán anaithnid
`404`, briathar mícheart `405` (ní mhalartaíonn `GET /api/recording/start` aon rud), réamhshocrú lasmuigh de 1–6
`400`. Tagann an stádas ón bpoll céanna a thaispeánann an fhuinneog; nuashonraíonn orduithe é láithreach, mar sin
ní thuairiscíonn ceist díreach tar éis `POST` an staid a bhí ann roimhe sin. Fágtar réimsí nach bhfuil aithne ag an tseirbhís orthu
**ar lár** sa JSON in ionad `0` a thuairisciú — is ráitis éagsúla iad "anaithnid" agus
"0 %".

```powershell
# look
curl.exe -s http://127.0.0.1:17823/api/status | jq

# recall preset 3, toggle recording
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrol on and off again
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

In **Bitfocus Companion** is leor cnaipe *Generic HTTP* le `POST` chuig
`http://127.0.0.1:17823/api/preset/3`; léann réimse stádais `GET /api/status` agus taispeánann sé
m.sh. `Recording` nó `Tally`. **Nóta:** scríobhann `/api/replay/save` na soicindí maolánaithe chuig gearrthóg ar
an diosca — caithfidh an **tseirbhís** rith le `--replay-seconds <seconds>` chuige sin. Gan maolán freagraíonn an glao
go macánta `409` le cúis (`der Dienst läuft ohne Instant-Replay-Puffer`) in ionad
rath a thuairisciú; tá an cosán scríofa i `Detail`. Féach caibidil 24.

### Táscaire taifeadta agus tally

Ar an bpictiúr réamhamhairc taispeánann an feidhmchlár an rud a thuairiscíonn an ceamara agus an glacadóir NDI:

| Táscaire | Brí |
|---|---|
| fráma dearg + `REC` | tá an ceamara ag taifeadadh |
| fráma glas + `PROGRAM` | tá an pictiúr ar an aer ag glacadóir NDI (OBS DistroAV, vMix, TriCaster) |
| fráma oráiste + `RÉAMHAMHARC` | tá glacadóir NDI á thaispeáint ina réamhamharc |

Tagann an tally ó `NDIlib_send_get_tally` i seoltóir NDI na seirbhíse agus tagann sé chomh maith i
`GET /api/status` (réimse `Tally`). Mura bhfuil an rithchóras NDI ann nó mura ndeir an tseirbhís aon rud faoin
tally, ní thaispeánann an feidhmchlár **aon** fhráma: ba mhaith é fráma glas anseo, agus ní hionann “níl aon
duine ag gabháil” agus “níl a fhios agam”.

---

## 20. Teiliméadracht crua-earraí an cheamara (cadhnra, cárta SD, teocht)

Taispeánann an líne **Crua-earraí:** sa bharra stádais an rud a thuairiscíonn an ceamara faoi féin — ní
an rud a ghlacann LunaBridge leis:

| Léamh | Foinse laistigh den cheamara |
|---|---|
| `cadhnra 99 %` | fógra 8195/8196 (`BatteryInfo.level`); gan réimse scála is céatadán é an luach cheana féin |
| `ar an bpríomhlíonra` | `power_type = ADAPTER_` sa teachtaireacht chéanna — is é sin oibriú ón bpríomhlíonra |
| `cadhnra 31 °C` | `BatteryInfo.temperature`, má sheolann an ceamara é |
| `SD saor 100 GB as 128 GB` | freagra ar `cmd 166` (`GetStorageResp`) nó fógra 8198 |
| `gan cárta SD`, `cárta SD lán`, `cárta SD neamhfhormáidithe`, … | `card_state` ón bhfreagra céanna |
| `is féidir 1:30 a thaifeadadh` | fógra 8225 (`StorageEncRemainInfo.record_time`, réimse 1) |
| `ceamara 38 °C` | fógra 8214 (`TempState.value`), le `te!` ar `HIGH`/`HIGH_SHUTDOWN` |

**Rud nach dtaispeántar d'aon turas é.** Mura bhfuil an ceamara tar éis tuairisciú go fóill, léann an líne
`níl aon tuairisc ón gceamara fós` — ní 0. Tá tábhacht leis an difríocht: ciallaíonn 0 % cadhnra tuairiscithe “ar tí
bás a fháil”, ciallaíonn tuairisc ar iarraidh “níl a fhios agam”. Chuirfeadh taispeáint a mheascfadh an dá rud
deireadh le taifeadadh atá fós ag rith. Ar an gcúis chéanna **fágann** `GET /api/status` réimsí anaithnide
ar lár ar fad in ionad iad a sheoladh mar 0 nó mar ionadaí null.

**Dath.** Iompaíonn an líne **oráiste** nuair a thiteann an cadhnra faoi bhun 15 %, nuair atá níos lú ná 5 % den chárta
saor, nuair nach gceadaíonn staid an chárta taifeadadh, nó nuair a thuairiscíonn an teocht `HIGH`. Is rabhadh é oráiste;
is **dearg** é taifeadadh féin (féach §19). Is féidir le script rialaithe na luachanna céanna a léamh ó
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Cén fáth a ndéantar pobalbhreith ar leibhéal an chárta.** Tagann an cadhnra leis féin (8195); ní thagann leibhéal an chárta —
ní tharlaíonn fógra 8198 ach ar athrú (cárta isteach/amach, formáidiú), agus méadaíonn an comhad i rith taifeadta.
Iarrann an tseirbhís mar sin `cmd 166` gach 30 soicind fad a bhíonn an nasc suas, ionas nach mbíonn an luach
níos sine ná leathnóiméad.

**Staid fíoraithe.** Tagann uimhreacha na réimsí agus luachanna na heanaimh ó dhumpa APK; tá an díchódóir
ceangailte le gabháil beacht-bheartach de theachtaireacht cadhnra fhíor agus clúdaithe le tástálacha aonaid
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Tá comparáid na luachanna **taispeánta** le ceamara
atá ag rith (cadhnra, cárta, teocht) fós gan déanamh — go dtí sin: ní thaispeánann an líne ach
an rud a tuairiscíodh, ach ní thomhaistear an seolann an ceamara gach luach i ndáiríre.

## 21. Wi-Fi an cheamara a cheangal le hoiriúnóir amháin go beacht

Faoi **Oiriúnóir Wi-Fi** sna socruithe tá cnaipe **Ceangail próifíl leis an oiriúnóir seo amháin**. Scríobhann sé
próifíl Wi-Fi Windows an cheamara ar an oiriúnóir roghnaithe agus **baineann sé de gach oiriúnóir gan sreang eile é** — an chéim
a chlóscríobhfá de láimh ar shlí eile isteach i liosta Wi-Fi Windows: cuardaigh an SSID, cuir isteach an pasfhocal, agus bí ag súil
nach bhfaighidh an cárta ionsuite an ceamara ar dtús.

**Cén fáth gurb é an glanadh an pointe i ndáiríre.** Tairgtear próifíl a shábháiltear gan `interface=`
ar **gach** oiriúnóir gan sreang. Is fearr le Windows ansin AP an cheamara (192.168.42.x) thar an líonra baile a
luaithe a bhíonn sé i raon — titeann an nasc idirlín i lár taifeadta gan aon chúis infheicthe. Ar mheaisín le
trí oiriúnóir gan sreang (ionsuite, dhá USB) críochnaíonn próifíl an cheamara mar sin ar an triúr acu, cé gur ar
cheann amháin a bhaineann sí. Sin an gnáthchás i ndiaidh malartaithe.

**Cá as a dtagann SSID agus an pasfhocal.** Ón **bpéireáil** (§4). Gan í ní scríobhann an cnaipe aon
phróifíl agus deir sé é sin. Ní féidir le hoiriúnóir LAN próifíl Wi-Fi a iompar; má tá ceann sa liosta diúltaíonn
an cnaipe, in ionad earráid netsh a chruthú a bhfuil cuma fhíorfhadhb uirthi.

**An logáil a léamh.** Iompraíonn gach líne cineál agus toradh:

| Cineál | ciallaíonn |
|---|---|
| `Preflight` | seiceáilte nó glanta **roimh** scríobh (áirítear próifíl shean a athsholáthar) |
| `OtherAdapter` | baineadh an phróifíl ó oiriúnóir eile (nó: ní raibh sí ann) |
| `Import` | scríobhadh an phróifíl chuig an oiriúnóir roghnaithe — do gach úsáideoir, ionas gur féidir leis an tseirbhís ceangal |
| `Verify` | liostaítear na próifílí **léite ar ais** — ní shocraíonn ach an líne seo |

An chúis atá leis an líne dheireanach: tuairiscíonn `netsh wlan add profile` “successful” fiú nuair nach
dtagann aon rud inúsáidte as, agus tá a chód scortha neamhiontaofa. Ní cruthúnas mar sin é `Import/Ok`. Is
ionann déanta agus `Verify/Ok` ar an oiriúnóir sprice **agus** `Verify/Ok` ar gach ceann eile.

**Próifíl a athsholáthar — agus cad a dhéanann cnaipe na príomhfhuinneoige ar bhealach eile.** Athsholáthraíonn
cnaipe na socruithe próifíl atá ann; titeann Wi-Fi an cheamara atá ag rith go gairid. An réasúnaíocht: tá údarás
ag pasfhocal an cheamara, iompraíonn próifíl ó phéireáil níos luaithe an seaneochair agus teipeann uirthi le “cannot
connect” agus cuma réidh ar gach rud. Oibríonn an cnaipe **Ceangail Wi-Fi** sa phríomhfhuinneog
ar bhealach difriúil: cruthaíonn sé próifíl atá **in easnamh** (an t-ord céanna, ansin ceanglaíonn sé arís) ach fágann sé próifíl
**atá ann** gan bhac — mar sin ní scartar nasc atá ag rith le cliceáil. Ní shocraíonn sé aon rud ach amháin nuair
is é an t-oiriúnóir an ceann atá **ceangailte sna socruithe**: ní bhíonn SSID, oiriúnóir agus GUID an oiriúnóra
le chéile go soiléir ach ansin. Maidir le dara ceamara ní bhíonn a oiriúnóir ar eolas ag an tseirbhís amháin — ní scríobhtar
aon rud ansin, in ionad próifíl an chéad cheamara a chur ar an oiriúnóir mícheart.

**Ní thaispeánann an liosta rogha ach cártaí ar féidir leo próifíl a iompar.** Tuairiscíonn na hoiriúnóirí samhlaíocha
`LAN-Verbindung*` a chuireann Windows in aice le gach cárta Wi-Fi (Wi-Fi Direct) iad féin mar chinn gan sreang ach
níl siad sa liosta: ní úsáidtear próifíl ar oiriúnóir den sórt sin riamh. Is é an rud a fhanann sa liosta an rud a
bhfuil tábhacht leis — an cárta ionsuite agus na donglaí USB.

**Rud nach ndéanann an cnaipe.** Ní shuiteálann sé aon tiománaí, ní athainmníonn sé aon oiriúnóir agus ní bhaineann sé leis an bpéireáil
BLE. Ní thógann an **tseirbhís** an t-oiriúnóir roghnaithe ach amháin nuair a **shábhálann** tú na socruithe (ceanglaíonn sé trí
`--if-guid`, féach §8).

**Staid fíoraithe.** Tástáiltear an t-ord i gcoinne `netsh` ionsamhlaithe
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): ord, glanadh na n-oiriúnóirí eile,
athsholáthar agus na céimeanna fíoraithe. Tomhaiste ar shocrú fíor (2026-12-05, trí oiriúnóir gan sreang): tar éis
ceangail, iompraíonn ceamara 1 (`WLAN 3`) go beacht `Luna Ultra XXXXXX.OSC`, ceamara 2
(`WLAN 4`) go beacht `Luna Ultra 9SVKRS.OSC`, agus ní iompraíonn an cárta idirlín (`WLAN 2`) **aon** phróifíl
Luna; tuairiscíonn an dá sheirbhís `connected=True` ag 30 fps ina dhiaidh sin. Is é an rud a fhanann gan tomhas ná an
cás “malartaigh an cárta agus ceangail láithreach” — ansin tá an **t-ord** cruthaithe, ní bhíonn iompar Windows
nuair a iompórtáiltear chuig oiriúnóir USB **nuachurtha isteach** á chruthú.

## 22. Taifeadtaí a tharraingt de chárta cuimhne an cheamara

Osclaíonn an cnaipe **Taifeadtaí…** i gceanntásc phríomhfhuinneog (in aice le **Socruithe…**) an brabhsálaí gearrthóg:
na físeáin atá ar an gcárta **laistigh den cheamara** — féach orthu agus tarraing chuig an
ríomhaire iad gan an cárta a bhaint amach.

| Colún | Foinse |
|---|---|
| `Comhad` | `GET_FILE_LIST` (cmd 13) — **aon** ró amháin in aghaidh an taifeadta, cé go bhfuil dhá chomhad ar an gcárta (féach thíos) |
| `Taifeadta` | `GET_FILEINFO_LIST` (cmd 38); mura ndeir an ceamara faic, tógtar é ó **ainm comhaid** an cheamara — marcáilte `(ón ainm comhaid)` |
| `Fad` | cmd 38 amháin — murach sin `–`, ní dhéantar buille faoi thuairim riamh |
| `Méid` | freagra ceanntáisc ó sheirbhís comhad an cheamara, líonta isteach tar éis an liosta a thaispeáint |

**Tagann an liosta tríd an tseirbhís; téann an t-íoslódáil go díreach chuig an gceamara.** Ceadaíonn an ceamara
**aon** chliant rialaithe amháin: dá gceanglódh an brabhsálaí an dara huair, scaoilfeadh an ceamara an
seisiún beo atá ag rith (tomhaiste 2026-12-06 — fuair an pictiúr bás). Faightear an liosta mar sin ón
**tseirbhís** ina seisiún féin (cmd 13/38 thar an gcainéal rialaithe); ní théann ach na comhaid féin go
díreach chuig an gceamara, thar a sheirbhís comhad HTTP (`192.168.42.1`). Tacaíonn an tseirbhís sin le raonta
bearta (Range) freisin.

**Dhá chomhad, aon taifeadadh amháin.** In aice le gach taifeadadh stórálann an ceamara `VID_*.mp4` agus a
chóip íseal-rúin `LRV_*.lrv` (ábhar réamhamhairc aip an ghutháin) — an t-amstampa céanna ar an dá cheann. Comhcheanglaíonn an
brabhsálaí iad in **aon** ró amháin; is é an fíorschomhad `VID_*.mp4` an rud a thaispeántar agus a íoslódáiltear.

**Cén fáth a dteastaíonn athbhealach ón méid.** Freagraítear `HEAD` le `405 Not Allowed` (nginx 1.24.0) — a
cheist méide ceanntáisc amháin ní bhíonn sí ann. Seoltar mar sin iarratas ar **aon** bheart amháin
(`Range: bytes=0-0`); freagraíonn an ceamara `206 Partial Content` le
`Content-Range: bytes 0-0/<total size>`. Ní léitear an corp riamh — ní théann ach ceanntásca thar an sreang. Faightear méideanna
**tar éis** an liosta a bheith suas (seisear ag an am), ionas nach gcoinníonn ceamara nach dtuairiscíonn aon fhad
an liosta; gan freagra fanann an méid `anaithnid`.

**Íoslódáil.** Roghnaigh fillteán sprice (réamhshocrú: fillteán Físeáin an úsáideora), ansin **Íoslódáil uile…** nó
**Íoslódáil an rogha…**. Gan aon rud roghnaithe, íoslódálann **Íoslódáil an rogha…** gach rud. Sábháiltear comhaid
**ceann i ndiaidh a chéile** — ba cheart don cheamara sruthú a choinneáil agus tú ag scríobh:

- Scríobhtar an comhad chuig `<target>.part` ar dtús agus ní athainmnítear é ach amháin tar éis an bheart dheireanach. Fágann
  scor (ceamara imithe) mar sin `.part` atá **neamhchríochnaithe** go soiléir agus riamh leath-MP4 a bhfuil cuma iomlán air.
  Déanann **Cealaigh** go beacht é sin — fanann an `.part` mar fhianaise.
- Cuirtear ` (1)` le hainm atá tógtha cheana féin: ní fhorscríobhann íoslódáil taifeadadh atá ann
  riamh.
- Tuairiscítear gach comhad ann féin, riamh mar bhaisc: ní ritheann comhad a theipeann i lár an liosta mar
  rath. Ag an deireadh léann an líne `x as y sábháilte go <folder>` móide líon na dteipeanna.

**Ní athraítear aon rud ar an gcárta.** Níl aon scriosadh, aon athainmniú ná aon fhorscríobh anseo — ní dhéantar ach léamh agus
íoslódáil.

**Staid fíoraithe.** Tomhaiste i gcoinne an cheamara fhíor (2026-12-06, ceamara 1, fíorchárta ar a bhfuil
39 taifeadadh): filleann `cmd 13` 78 iontráil (`VID_*.mp4` + `LRV_*.lrv` in aghaidh an taifeadta), fanann `cmd 38`
ina thost — dá bhrí sin tagann an dáta ó ainmneacha na gcomhad agus fanann an **fad** oscailte. Rinneadh íoslódáil thar an gcosán céanna
go beo: **53.4 MB**, go beacht-bheartach an méid a d'fhógair an ceamara i `Content-Range`.
Clúdaithe le tástálacha aonaid (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: grúpáil, tógáil ainmneacha, imbhuailt ainmneacha, sreabhadh `.part`) agus na
lasca `LunaBridge.Probe` `--filelist`, `--filesize`, `--download`.

**Rud atá fós in easnamh d'aon turas.** Níl na **mionsamhlacha** ón bpíblíne síneadh curtha i
bhfeidhm — taispeánann an liosta ainm, dáta, fad agus méid, gan aon fhráma socraithe. Agus fad nach
bhfreagraíonn an ceamara cmd 38, fanann an colún `Fad` folamh; is airí de chuid an cheamara é sin, ní
easnamh.

---

## 23. Patról agus fritháireamh rianaithe

Dhá phíosa don phictiúr a bhaineann le chéile: ba cheart don cheamara **gluaiseacht leis féin** (luascadh anonn is
anall idir dhá shuíomh) — agus fad a leanann sé duine, ba cheart an duine sin a bheith **ní go beacht
sa lár** ach comhdhéanta i gceart sa fhráma. Tá an dá rud sa chluaisín **Ceamara** de phríomhfhuinneog (faoi
*Tuilleadh* i socrú an Chúntóra).

### Patról (“patról réidh”)

Dhá shuíomh sábháilte, anonn is anall eatarthu — go mall agus go réidh, ní i léimeanna. Is **sliotáin
réamhshocraithe** iad na deireadhphointí: pioc *Ó* agus *go* (1–6), móide `speed` i gcéimeanna in aghaidh an tsoicind agus `dwell per end`
i soicindí. Tosaíonn **Tosaigh patról**, cuireann **Stop patról** deireadh leis.

| Réimse | Raon | Réamhshocrú |
|---|---|---|
| Luas | 0.5 … 60 °/s (faoi bhun sin seasann sé ina staic, os a chionn sin is léim é) | 6 |
| Stopadh ag na foircinn | 0 … 3600 s | 3 |

**Cén fáth nach stadann sé ag spochadh.** Tiomáineann an patról **luamhán samhlaíoch** an cheamara (`cmd 226 MOVE` le
hualaigh `VirtualRC`, scaoilte le `VirtualRC` folamh) in ionad uillinneacha sprice a shlabhrú. Tosaíonn slabhra
spriocanna rampa-isteach/rampa-amach úr do gach céim aonair agus tá cuma mótar céimnithe air; is ordú **ráta** é
brú luamháin, agus téann an ceann go réidh go dtí go scaoiltear é. Tomhaiseadh an ráta malartaithe
ar an bhfeiste (2026-12-07): luamhán 10 → **0.68 °/s**, luamhán 30 → **2.05 °/s**, luamhán 60 →
**4.13 °/s**, i.e. líneach ag **0.0688 °/s in aghaidh an aonaid luamháin**. Má dhiúltaíonn an ceamara an t-ordú tiomána,
deir an logáil é (`Patról: dhiúltaigh an ceamara an t-ordú tiomána (<reason>) — ritheann an patról, ach ní
go réidh.`) in ionad ligean air go bhfuil an patról réidh.

**Coinnigh seachas troid.** Coinníonn aon ghluaiseacht de láimh ar an gceann — **Lár**, réamhshocrú a athghairm, tarraingt ar
shleamhnán ais — an patról **ar stad** in ionad dhá áit a bheith ag rialú in aghaidh a chéile. Tarlaíonn an rud céanna
a luaithe a lasctar **rianú domhain**: teastaíonn an ceann ansin. Sa dá chás deir an líne stáit *cén fáth*
a cuireadh ar stad é (“gluaiseacht de láimh”, “tá an rianú ag rith”). Atosaíonn cliceáil amháin ar **Stop patról** ag an
bpointe céanna, cuireann an dara ceann deireadh leis go deo.

**Rud nach n-oibríonn.** Fad a ritheann an patról, tá deireadhphointí, luas agus stopadh **faoi ghlas** (chuirfeadh athrú orthu i lár an rith
an lúb rialaithe atá ag rith as a riocht leathbhealach). Ní cheart go mbeadh *Ó* agus *go* mar an gcéanna, agus tuairiscítear sliotán folamh
in ionad é a thiomáint go ciúin. Baineann an patról leis an **gceamara** — maireann a shocrú i `settings.json`
faoi ainm cainéil na seirbhíse, agus tógann aistriú cainéil é (agus coinníonn sé patról atá ag rith).

### Fritháireamh rianaithe (comhdhéanamh le linn rianaithe dhomhain)

Láraíonn rianú domhain an duine atá á leanúint leis féin. Chun riail na dtríth, áfach, ba cheart an duine a bheith
**in aice** leis an lár. Lasann an bosca roghnaithe **Coinnigh an duine ag an áit seo** é seo, socraíonn na sleamhnáin
`X` (deas/clé) agus `Y` (suas/síos) an áit, agus tairgeann **Áiteanna seasta** na naoi n-áit chéanna
atá in aip Insta360.

**Socraítear an áit uair amháin; coinníonn an ceamara féin é.** Seolann athrú `cmd 244 SET_PRESET_COMPOSITION`
**uair amháin** — iompraíonn an t-ordú an **pointe** ar cheart lár an duine a bheith air (codán den fhráma, féach
thíos) mar aon le geoiméadracht **mharcálaí** na haipe (`0.0591 × 0.1051`); as sin amach déanann lúb rialaithe an cheamara féin
an leanúint. Níl aon lúb iata sa ríomhaire a thuilleadh: sheol leagan níos luaithe céimeanna beaga uillinne ar thic 250 ms, agus
mhothaigh an ceamara na ticeanna sin mar thosú úr ar a rialaitheoir féin agus chuir siad an pictiúr ag crith. Ní thuairiscíonn an ceamara
an comhdhéanamh ar ais riamh (níl aon teachtaireacht `8318` ann), mar sin féachann an comhéadan ar an mbosca rianaithe `0x85`
féin chun a fheiceáil ar thuirling an áit i ndáiríre.

**Tá an fritháireamh i gcodáin den fhráma, ní i gcéimeanna.** Ciallaíonn `X = 0.15` “ar dheis faoi 0.15 de
leithead an fhráma” — agus fanann an comhdhéanamh céanna cibé an bhfuil tú ar an lionsa leathan nó ag 22×
teile; i gcéimeanna bheadh an luach céanna ina phictiúr iomlán difriúil nuair a zúmáiltear isteach. Ritheann na sleamhnáin
±0.45 (ag 0.45 suíonn an duine beagnach ar an imeall) agus réamhshocraítear go 0 iad. Socraíonn **Áiteanna seasta** na
sleamhnáin ar cheann de naoi n-áit; seoltar ansin tríd an ríomh céanna go beacht é agus atá mín-choigeartú saor.

| Áit sheasta | x | y |
|---|---|---|
| Clé | 0.267 | 0.447 |
| Lár | 0.470 | 0.447 |
| Deas | 0.674 | 0.447 |
| Barr clé | 0.267 | 0.224 |
| Barr | 0.470 | 0.224 |
| Barr deas | 0.674 | 0.224 |
| Bun clé | 0.267 | 0.671 |
| Bun | 0.470 | 0.671 |
| Bun deas | 0.674 | 0.671 |

(x ar dheis, y síos; is iad seo na naoi bpointe greille atá san aip mar chodáin fhráma.)

**An líne stáit** faoi bhun an bhloic a deir cá seasann an áit:

| Líne | Brí |
|---|---|
| `Fritháireamh as.` | tá an bosca roghnaithe glan. |
| `Gan fhritháireamh — láraíonn an ceamara leis féin.` | lasctha, ach tá X agus Y ag 0. |
| `Ag fanacht le Deep Tracking (caithfidh an bosca a bheith ann).` | lasctha, ach níl aon bhosca rianaithe fós. |
| `Áit á socrú …` | tá an t-ordú ar a bhealach. |
| `Ag coinneáil <spot> — tá an ceamara tar éis athfhrámáil (<n>× socraithe).` | bhog an bosca rianaithe ar an áit. |
| `Socraithe: <spot> (<n>×) — níl an ceamara tar éis athfhrámáil go feiceálach go fóill.` | seolta, ach níl an bosca tar éis bogadh (go fóill). |
| `Níor dhearbhaigh an ceamara an áit — iarracht arís go gairid (ní ag ráta na lúibe, ionas go bhfanann an pictiúr seasta).` | déantar iarracht athuair ar shocrú ar theip leis le sosanna méadaitheacha (0.6 s, ansin suas le 4 s), ní ar thic na lúibe. |

**Tomhaiste ar an bhfeiste (2026-12-07).** Agus an sprioc ag `x 0.267 / y 0.447` bhog bosca an duine
ó `0.400 / 0.191` go `0.149 / 0.111` agus shocraigh sé lena lár ag `0.295 / 0.454` — an áit a iarradh, laistigh
de chéadú den fhráma. Tá an tsraith uachtarach (`y 0.223`) clampáilte ar imeall an fhráma nuair atá bosca an duine
ard: ní féidir leis an marcálaí í a shroicheadh agus cuireann an ceamara ar an mbarr í — is iompar an cheamara féin é sin, ní
locht sa chliant, agus is é sin an rud a thaispeánann an feidhmchlár freisin. Toisc nach dtuairiscíonn an
ceamara an comhdhéanamh ar ais riamh (gan `8318`), ní hionann “glactha” agus “coinnithe”, agus sin an fáth a
bhfeachann an comhéadan ar an mbosca rianaithe féin agus a scríobhann sé “tá athfhrámáil déanta” nó “níl athfhrámáil dhéanta go feiceálach go fóill”.
Agus ní hé an t-imeall clé an áit: teastaíonn an pointe **lár** ón ordú — má sheoltar méid an duine in ionad an
mharcálaí, bíonn cuma ar an ordú nach ndéanann sé faic.

### Thar an endpoint rialaithe áitiúil

Malartaíonn `POST /api/patrol/start`, `/api/patrol/stop` agus `/api/patrol/toggle` an patról (§19). I
`GET /api/status` tagann a staid chun solais mar na réimsí **`Patrol`** (“Ag patrólú sliotán 1 ↔ sliotán 3 …”, as
láthair nuair atá an patról as) agus **`TrackingOffset`** (“X +0.15 / Y 0”, as láthair gan fritháireamh atá ag rith) —
ionas gur féidir le seomra rialaithe idirdhealú a dhéanamh idir “as” agus “níl an réimse sin ar eolas ag an tseirbhís”.

### Staid fíoraithe

Tá an dá rud clúdaithe le **tástálacha aonaid** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): dírí agus uainiú an phatróil, casadh agus stopadh, an sos éigeantach, agus
ríomh áite agus aistrithe stáit an fhritháirimh.

**Tomhaiste ar an bhfeiste (2026-12-07).** Tá malartú luamháin an phatróil líneach ag **0.0688 °/s in aghaidh an
aonaid luamháin** (luamhán 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), agus tomhaiseadh an fritháireamh i gcoinne duine
fíor: agus an sprioc ag `x 0.267 / y 0.447` shocraigh an bosca lena lár ag `0.295 / 0.454`.
Is é an rud a fhanann oscailte ná gur tomhais aonair iad seo — cibé an bhfuil an rud céanna fíor do gach frámáil agus
do gach duine is é an chéad chéim tomhais eile é, ní toradh críochnaithe.

---

## 24. Athsheinm láithreach ar an ríomhaire

Suíonn soicindí deireanacha an cheamara i gcuimhne na seirbhíse agus is féidir iad a scríobh chuig diosca mar ghearrthóg ag
brú cnaipe — gan teagmháil leis an gceamara agus gan cur isteach ar an taifeadadh.

### É a chur ar siúl

Tá an maolán **as de réir réamhshocraithe** (caitheann sé cuimhne; níor cheart don té nach dteastaíonn sé uaidh íoc as).
Cumasaíonn an tseirbhís é le dhá lasc:

| Lasc | Brí |
|---|---|
| `--replay-seconds <n>` | fad na fuinneoige i soicindí; ciallaíonn `0` (réamhshocrú) **as** |
| `--replay-dir <folder>` | fillteán sprice; is é `Clips` in aice le exe na seirbhíse an réamhshocrú |

Is é an rud a mhaolánaítear ná na sonraí pictiúir **códaithe** (HEVC), ní na frámaí díchódaithe: is cúpla
méigibheart iad 30 soicind in ionad roinnt gigibheart. Ní dhéanann sábháil ach athphacáistiú, **ní athchódaíonn**
sí — tá an ghearrthóg beart ar bheart mar a sheachaid an ceamara í.

### Sábháil

Trí bhealach chun an rud céanna a dhéanamh:

* An cnaipe **Sábháil athsheinm** sa bhloc *Taifeadadh* den fheidhmchlár (feictear é a luaithe a ritheann an tseirbhís
  le maolán; gan mhaolán ní thaispeántar an bloc ar chor ar bith).
* An t-aicearra **`Ctrl+Shift+R`** (`Ctrl+R` ina aonar a mhalartaíonn an taifeadadh go fóill).
* `POST /api/replay/save` thar an endpoint rialaithe áitiúil (§19) — m.sh. ó Stream Deck nó Companion.

Tosaíonn an ghearrthóg ag **eochairfhráma** i gcónaí, ionas gur féidir í a dhíchódú óna céad fhráma. Iompraíonn
ainm an chomhaid nóiméad an tsábhála (`Replay_2026-12-06_11-04-33.mp4`) — agus sin an rud a chiallaíonn daoine le “anois
díreach”. **Ní** ghlantar an maolán ar shábháil: is gnáthbheart é dhá athsheinm ceann i ndiaidh a chéile, níor cheart don dara ceann
teacht aníos folamh.

Faoi bhun an chnaipe taispeánann an feidhmchlár an méid atá maolánaithe faoi láthair (`28,4 s / 41,2 MB maolánaithe
(fuinneog 30 s)`), cosán na gearrthóige deiridh a scríobhadh — nó an chúis a theip ar an iarracht dheireanach (m.sh.
“tá an maolán folamh”, díreach tar éis tosaithe).

### Staid fíoraithe

Tá an maolán agus an remux clúdaithe le **tástálacha aonaid** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
fuinneog agus uasteorainn beart, an gearradh ag an eochairfhráma, iarratas níos giorra, agus gearrthóg gan
eochairfhráma (marcáilte mar sin ansin). Tiomáineann tástáil amháin an remux **le fíor-ffmpeg** thar an
comhad tástála agus déanann sí probáil ar ais ar an gcomhad (tuairiscíonn ffprobe HEVC 1280×720, críochnaíonn
rith díchódaithe iomlán).

**Níor spreagadh aon athsheinm i gcoinne ceamara fíor go fóill** — sin an chéad chéim tomhais eile.

---

## 25. Comhéadan, saol na ndathanna agus athshocrú

### Na trí shocrú

Is féidir an cliant a athshocrú faoi **Dromchla** sa cheanntásc — **Cúntóir**, **Cockpit** agus
**Stiúideo**. Glaonn an triúr acu ar na **feidhmeanna céanna**; ní bhíonn de dhifríocht ach an socrú, agus
cuimhnítear ar an rogha.

| Socrú | An rud a thaispeánann sé |
|---|---|
| **Cúntóir** | na trí ghníomh is coitianta chun tosaigh — **Tosaigh taifeadadh** (fotheideal *ar chárta an cheamara*, nó **Stop an taifeadadh**, *ag rith — stop anseo*), **Sábháil na soicindí deireanacha** (*athimirt láithreach ón bpictiúr beo*) agus **Ailínigh an ceann** (*láraigh, múscail nó athghairm réamhshocrú*). Rianaíonn líne stáit an ceamara (`An ceamara á sheiceáil …`, `Tá ceamara <name> réidh — tá an pictiúr ag rith ag <n> fps.`, `Tá ceamara <name> ceangailte — tá an pictiúr fós ar feitheamh.`, `Níl ceamara <name> ceangailte — tá “Ceangail Wi-Fi” faoi “Tuilleadh”.`). Suíonn gach rud eile faoin bhforleathnóir **Tuilleadh — ceann, réamhshocruithe, cosán pictiúir, nasc, diagnóisic**. |
| **Cockpit** | an clár iomlán — an t-ábhar taobh thiar de na cluaisíní **Ceamara**, **Pictiúr**, **Diagnóisic** agus **Logáil**. Seo é an socrú a gcuireann §5 síos air. |
| **Stiúideo** | rialú ar chlé, réamhamharc beo mór ar dheis. |

### Saol na ndathanna

Suíonn an lasc **saol na ndathanna** sa cheanntásc (leid uirlise `Athraigh an scéim dathanna (reatha: …)`)
agus rothaíonn sé **Meaitseáil Windows**, **Geal** agus **Dorcha**. Sa saol dorcha péinteáiltear **barraí teidil**
Windows in éineacht leis an bhfuinneog — murach sin bheadh stiall gheal suite os cionn fuinneoige
dorcha. Cuirtear an téama i bhfeidhm sula dtarraingítear an chéad fhuinneog, ionas nach lasann aon rud bán ar thosú.

### Athshocrú in aghaidh na fuinneoige

Tá cnaipe **Athshocraigh** ag gach fuinneog socruithe. Cuireann sé **réimsí na fuinneoige sin** ar ais go dtí a
réamhshocruithe — agus ní dhéanann sé aon rud eile. Fiafraíonn sé ar dtús: *“Athchóirigh gach réimse san fhuinneog seo go dtí a réamhshocrú? Coinneofar an
phéireáil leis an gceamara.”* **Coinnítear** cúpláil an cheamara (eochair Wi-Fi, an ceamara péireáilte, an
t-oiriúnóir roghnaithe), agus **ní scríobhtar aon rud go dtí go bprúnn tú Sábháil** — léann an logáil ansin *“Cuireadh réimsí
ar ais go dtí a réamhshocruithe — níor sábháladh fós iad.”* Is féidir athshocrú nár mheabhraigh tú a chaitheamh amach fós tríd
an bhfuinneog a dhúnadh gan sábháil.

Maidir leis an bpríomhfhuinneog féach §5; maidir leis an bpatról agus comhdhéanamh an rianaithe féach §23.

---

Is tionscadal neamhspleách é LunaBridge, nach bhfuil cleamhnaithe le Insta360 (Arashi Vision Inc.).
Is trádmharcanna de chuid Arashi Vision Inc. iad “Insta360” agus “Luna”, a úsáidtear anseo chun aithint amháin.
Ceadúnas: Apache-2.0.
