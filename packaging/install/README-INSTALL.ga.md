# LunaBridge — Suiteáil ar ríomhaire Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [**Gaeilge**](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

Iompaíonn LunaBridge an **Insta360 Luna Ultra** ina ghnáthcheamara Windows. Tarraingíonn an ríomhaire
an sruth beo ón gceamara thar Wi-Fi, díchódaíonn sé ar an nGPU é agus
foilsíonn sé i **dhá** áit é:

| Conair an cheamara | Ainm sna feidhmchláir | ceaptha do |
|---|---|---|
| **Media Foundation** (ceamara fíorúil nua-aimseartha) | `LunaBridge (Windows Virtual Camera)` | Teams, Ceamara, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, feidhmchláir Win32 níos sine |

Taispeánann an dá cheann an pictiúr céanna. Roghnaigh an ceann a thairgeann d'fheidhmchlár.

---

## 1. Riachtanais

* Windows 10 **2004 nó níos nuaí** (build 19041) nó Windows 11 — níl aon
  cheamara fíorúil Media Foundation ag builds níos sine
* Ríomhaire 64-giotán, ~1 GB saor ar C:\
* Cearta riarthóra **don suiteáil amháin** (seirbhís Windows + clárú COM)
* Ceamara curtha ar siúl, an ríomhaire ceangailte le **Wi-Fi féin** an cheamara (`Luna Ultra … OSC`)
* Níl aon .NET ag teastáil — seoltar a rithchóras féin leis na feidhmchláir

> **Tugann Windows rabhadh ar an tosú:** níl na comhaid sínithe (níl aon
> teastas sínithe comhaid). Tuairiscíonn SmartScreen "foilsitheoir anaithnid" — "Tuilleadh eolais" →
> "Rith mar sin féin". Táthar ag súil leis seo.

## 2. Suiteáil

1. Bain an ZIP as a chéile i bhfillteán **buan**, m.sh. `C:\Temp\LunaBridge-<Version>`
   (oibríonn suiteáil go díreach as an ZIP, ach ansin pointálann an t-eolas díshuiteála
   isteach sa bhfillteán sealadach).
2. Déchliceáil **`Install.cmd`** → deimhnigh an leid UAC.
3. Fan go gcríochnaíonn sé (`=== installation succeeded ===`). Scríobhtar an logáil
   chuig `C:\ProgramData\LunaBridge\install.log`.

An rud a dhéanann an suiteálaí:

| Céim | Sprioc |
|---|---|
| Cóipeáil | `C:\ProgramData\LunaBridge` (`app\` seirbhís, `client\` comhéadan, `bin\ffmpeg.exe`, scagaire, MF DLL) |
| Cláraigh | ceamara Media Foundation + scagaire DirectShow, ar fud an mheaisín i `HKLM\SOFTWARE\Classes\CLSID` |
| Seirbhís | seirbhís Windows `LunaBridge`, uath-thosú, atosú ar thuairt, logáil `service.log` |
| Aicearraí | roghchlár Start + deasc → `LunaBridge-Client` |
| Iontráil | "Aipeanna & gnéithe", in-dhíshuiteála ó shocruithe Windows |

IP ceamara seachas `192.168.42.1`? Ansin i leid ordaithe:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Leanann gach teachtaireacht teanga taispeána Windows. Cuir iallach uirthi le
`-Language de` nó `-Language en`. Mar an gcéanna don seiceáil:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Cáilíocht íomhá (roghnach)

De réir réamhshocraithe seachadann an tseirbhís **720p gan scagairí** — go beacht an pictiúr a bhí agat roimhe seo. Má
theastaíonn níos mó uait, is féidir leat é sin a sholáthar ag am na suiteála (ní shocraíonn sé seo ach bratacha cáilíochta na seirbhíse):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Lascanna: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Coinníonn nuashonrú gan na lascanna seo an socrú atá ann cheana.** Athraítear é
níos déanaí am ar bith sa chliant trí **Seirbhísí & nasc → Cáilíocht íomhá na seirbhíse** (an
script `Set-LunaBridgeQuality.ps1` céanna, leid UAC amháin, atosaítear an tseirbhís). Sonraí: lámhleabhar §18.

### Dara ceamara (roghnach)

Teastaíonn **a chuibheoir Wi-Fi féin** ó gach ceamara — ní féidir le Windows a bheith i do líonra baile/oifige
agus i líonra an cheamara ar an gcuibheoir céanna ag an am céanna. An té a dhéanann péireáil ar an gceamara thar
an t-aon chuibheoir Wi-Fi atá ag an ríomhaire, cailleann sé idirlíon an chuibheora sin.

1. Ceangail an dara cuibheoir Wi-Fi le líonra an dara ceamara (`Luna Ultra … OSC`).
2. Rith **`Zweite-Kamera.cmd`** ón bhfillteán seo (leid UAC amháin). Iarrann sé innéacs an chuibheora
   — glacann Enter le 46. Taispeánann an cliant an t-innéacs sa ró **Cuibheoir Wi-Fi**, nó rith
   `netsh interface ipv4 show interfaces`.
3. Taispeántar ceamara 2 mar **`LunaBridge 2 Virtual Camera`** (DirectShow) nó `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Roghnaigh an ceamara ag barr an chliaint —
   ansin taispeánann an ró **Cuibheoir Wi-Fi** líonra *an cheamara sin* (`WLAN 4 (ifIndex 46)`).

Sa chliant freisin: **Cabhair** (treoir thapa laistigh den aip mar aon leis na PDFanna ón bpacáiste — oibríonn sé
gan idirlíon, i.e. i Wi-Fi an cheamara freisin), **Easpórtáil logaí (ZIP)** do chásanna tacaíochta (logáil,
socruithe, stádas an dá cheamara, sonraí cuibheora/líonra, logaí na seirbhíse), **Seiceáil le haghaidh nuashonruithe ag
an tosú** le *Seiceáil anois*, agus **Díshuiteáil** don tseirbhís agus don cheamara fíorúil.

## 3. An ceamara a cheangal

1. Cuir an ceamara ar siúl (ní thosaíonn a Wi-Fi OSC ach ansin). Ceangail an ríomhaire leis an Wi-Fi
   `Luna Ultra … OSC` **de láimh uair amháin** — is ansin a chruthaíonn Windows an phróifíl, agus ní féidir
   ach próifíl atá ann cheana a úsáid ag an tseirbhís níos déanaí.
2. Tosaigh **`LunaBridge-Client`** (aicearra deisce). **Ceanglaíonn an tseirbhís le Wi-Fi sábháilte an cheamara ar
   an tosú di féin** agus scríobhann sí an toradh chuig an logáil, m.sh.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Más rud é go
   dteipeann air, iompraíonn an logáil rabhadh le leid in urlabhra shimplí, m.sh.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` nó
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (is Gearmáinis iad teachtaireachtaí na seirbhíse).
3. Má **thiteann an nasc níos déanaí**, brúigh **`Ceangail Wi-Fi`** sa chliant — gan socruithe Wi-Fi
   Windows. Teastaíonn líonra a ndearnadh **péireáil de láimh air uair amháin** fós. Ní gá duit
   aon rud a bhrú, áfach: **chomh fada nach dtagann aon phictiúr, déanann an tseirbhís an nasc a athdhéanamh gach
   nóiméad** (múch í le `--wlan-retry-sec 0`). Mar sin is féidir leat an ceamara a chur ar siúl níos déanaí —
   faigheann an tseirbhís é di féin agus logáileann sé
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Taispeánann na rónta ag an mbarr an staid: **Seirbhís**, **Cainéal rialaithe**, **Físeán** (fps, frámaí),
   **Uillinn an chinn**, **Cuibheoir Wi-Fi** (`WLAN 4 (ifIndex 46)`) agus **Ceamara**. Ina dteannta sin na
   cnaipí **Ceangail**, **Tosaigh/Stop seirbhís**, **Atosaigh/Stop físeán**, sleamhnáin an chinn cheamara agus
   **Cabhair** (treoir thapa laistigh den aip, mar aon leis na PDFanna ón bpacáiste seo).

## 4. An ceamara a roghnú in feidhmchlár

* **Teams / Ceamara / brabhsálaí:** ceamara `LunaBridge (Windows Virtual Camera)`
* **OBS:** foinse "Gléas Gabhála Físe" → `LunaBridge Virtual Camera`

Réamhshocruithe (inchoigeartaithe sa dialóg airíonna DirectShow): gile 116,
codarsnacht 128, sáithiú 128. Tá na luachanna ina gcónaí i
`C:\ProgramData\LunaBridge\procamp.txt` agus maireann siad trí atosú.

In **OBS** tá "Cumraigh Físeán" ann freisin le formáid/ráta — gan ghá do
LunaBridge: tagann NV12 i méid an cheamara as an idirbheartaíocht i gcónaí (mar sin taispeánann na
liostaí anuas formáide agus ráta 0 iontráil). Tagann an pictiúr mar atá cumraithe.

## 5. Seiceáil agus diagnóisic

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Taispeánann sé stádas na seirbhíse, cláruithe, comhaid agus na línte deireanacha de logáil na seirbhíse.
Chun an t-ualach iomlán a sheiceáil lena n-áirítear SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Áiteanna úsáideacha nuair a théann rud éigin in abar:

* `C:\ProgramData\LunaBridge\install.log` — an rud a rinne an suiteálaí
* `C:\ProgramData\LunaBridge\service.log` — staid, iarrachtaí nasc, earráidí
* Amharcán Imeachtaí → Logálacha Windows → Córas → foinse `Service Control Manager`

**Ní thaispeántar an ceamara?** Atosaigh an tseirbhís
(`Restart-Service LunaBridge` i leid ordaithe riarthóra) agus atosaigh an
feidhmchlár. Coinníonn Teams/Chrome an ceamara fíorúil faoi ghlas uaireanta tar éis scoir.

## 6. Díshuiteáil

`Uninstall.cmd` (deimhnigh riarthóir) nó Socruithe Windows → Aipeanna → "LunaBridge".
Baineann sé an tseirbhís, an dá chlárú agus na haicearraí.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Fanann logaí, `procamp.txt` agus socruithe de réir réamhshocraithe — áisiúil mura dteastaíonn uait ach
athshuiteáil.

## 7. Teorainneacha aitheanta an leagain seo

* Gan sínithe comhaid → rabhadh SmartScreen don suiteálaí, agus liostaíonn na feidhmchláir
  an ceamara faoi mhonaróir anaithnid.
* **Sruth agus réamhamharc taispeána an cheamara ag an am céanna** fós ina sprioc thionscadail
  oscailte (is féidir le haip Android an cheamara an dá rud a dhéanamh); i mód Wi-Fi ní dhéanann LunaBridge
  ach sruthú.
* Windows 64-giotán amháin; teastaíonn Windows 10 2004+ ón gceamara fíorúil.
* Léitear **cáilíocht íomhá** nuair a **thosaíonn an tseirbhís**: costas atosaithe seirbhíse a bhaineann le hathrú í
  (soicindí beaga gan pictiúr). Is tomhais ffmpeg iad na huimhreacha upscaling/GPU de na
  píblíne iarrthacha, ní thomhaistear tríd an bhfáinne iad; tá `vulkan` curtha i bhfeidhm ach ní thomhaistear ar
  bhosca NVIDIA é.
* Ríomhaire amháin do gach seisiún ceamara: fad a ritheann LunaBridge, níor cheart d'aip an fhóin
  sruthú ag an am céanna.
