# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [**Gaeilge**](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Roghnaigh ceann de shé stíl ionsuite nó iompórtáil comhad .cube. Socraigh déine na héifeachta (0–100 %) don cheamara fíorúil agus do NDI.

**Do Insta360 Luna Ultra mar ghnáth-cheamara Windows — thar Wi-Fi, gan cárta gabhála, gan HDMI, gan
fón sa lúb.** Pictiúr *agus* rialú ar an ríomhaire ag an am céanna, sna bogearraí a úsáideann tú
cheana: gimbal, zúmáil le rogha lionsa, nochtadh, iarmheáchan bán, taifeadadh, rianú domhain, réamhamharc beo.

> Tionscadal neamhspleách. Níl baint, tacaíocht ná formhuiniú aige ó Insta360
> (Arashi Vision Inc.). Is trádmharcanna de chuid Arashi Vision Inc. iad "Insta360" agus "Luna",
> a úsáidtear anseo chun sainaithne amháin. Ní úsáidtear aon SDK Insta360.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge ar Windows" width="640">
</p>

## Cad a thugann sé duit

**Do cheamara i ngach aip a úsáideann tú cheana.** Seoltar an pictiúr beo amach mar cheamara fíorúil
(Media Foundation agus DirectShow) agus mar fhoinse NDI — Teams, Zoom, OBS, aip Ceamara Windows,
Chrome/Edge, vMix. Gan cárta gabhála, gan HDMI, gan fón.

**Rialú iomlán ón deasc.** Gimbal (luascadh/claonadh), barra zúmála le rogha lionsa (leathan 1–15×, teile
4.5–22.5×), fuinneog teilí, nochtadh agus iarmheáchan bán, tosú/stop taifeadta agus rianú domhain — ón
gcliant, ní ó aip fóin an cheamara.

**Áiteanna seasta ar bhrú amháin.** Sé réamhshocrú in aghaidh an cheamara (luascadh, claonadh, céim zúmála agus lionsa in aon cheann) ar
`Ctrl+1` … `Ctrl+6`, móide endpoint HTTP áitiúil ar féidir le Stream Deck nó Bitfocus Companion é a thiomáint.

**Ritheann an taifeadadh ar an gceamara, ní ar an ríomhaire.** Tosaigh agus stop ón gclianta; sroicheann an comhad
cárta an cheamara féin leis na socruithe atá cumraithe ansin, agus leanann an pictiúr beo ar aghaidh
(tomhaiste: gan athrú ~30 fps).

**Níl na soicindí deireanacha imithe.** Scríobhann **Sábháil athsheinm** (`Ctrl+Shift+R`) na soicindí deireanacha ón
gcuimhne go dtí an diosca — gan teagmháil leis an gceamara agus gan cur isteach ar an taifeadadh.

**Rianú is féidir leat a fhíorú — agus áit a choinníonn an ceamara é féin.** Iompraíonn tosú/stop mar a bheadh brú
ar chnaipe an luamháin, agus tarraingíonn an réamhamharc san fheidhmchlár an bosca rianta i dearg. Le linn rianú domhain
cuirtear an duine atá á leanúint ar cheann de na **naoi n-áit seasta** d'aip Insta360 — nó ar aon áit
a shocraíonn tú **i bhfráinsí pictiúir** (`±0.45`) — agus **coinníonn an ceamara ansin iad lena lúb rialaithe
féin**. Luascann **Patról** go réidh idir dhá áit shábháilte; cuireann gluaiseacht de láimh nó rianú a chur ar siúl
ar stad é, atosaíonn an cnaipe céanna é.

**Cadhnra, cárta agus teocht ar aon súil amháin.** Taispeánann an líne stádais an rud a thuairiscigh an ceamara
i ndáiríre — leibhéal cadhnra, príomhlíonra, spás saor, an t-am taifeadta atá fágtha, teocht an bhraiteora — nó "níl aon tuairisc
ón gceamara fós" in ionad 0 % cumtha, agus iompaíonn sé oráiste faoi bhun 15 % cadhnra, ar chárta beagnach
lán nó ar bhraiteoir te.

**Gearrthóga ón gcárta gan é a bhaint amach.** Liostaíonn an brabhsálaí gearrthóg (**Taifeadtaí…**) na físeáin ar
chárta cuimhne an cheamara — dáta, fad, méid — agus íoslódálann sé iad thar sheirbhís comhad Wi-Fi
an cheamara féin. Ní dhéantar teagmháil le haon rud ar an gcárta: gan scriosadh, gan forscríobh.

**Pictiúr níos géire san áit a shocraíonn tú é.** Casann upscaling Lanczos, díchódáil GPU, géarú agus denoise
orthu mar phróifíl in aghaidh an cheamara (Seirbhísí & nasc → Cáilíocht íomhá). Seolann an ceamara 720p
thar Wi-Fi; má scáláiltear uair amháin é, i gceart, sula bhfeiceann an aip é, breathnaíonn sé níos fearr agus caitheann sé níos lú CPU.

**Trí leagan amach — ceann do gach tasc.** Cuireann *Cúntóir* na trí rud a dhéanann tú i ndáiríre chun tosaigh
(taifeadadh, sábháil na soicindí deireanacha, ailínigh an ceann) agus filleann sé gach rud eile faoi *Tuilleadh*; is é *Cockpit*
an clár iomlán le cluaisíní don cheamara, don phictiúr, do dhiagnóisic agus don logáil; coinníonn *Stiúideo* an rialú ar chlé
agus réamhamharc mór ar dheis. Cuimhnítear ar an **domhan dathanna** (Meaitseáil Windows, Geal, Dorcha), barraí
teidil dorcha san áireamh.

**Ritheann sé gan duine.** Ceanglaíonn an tseirbhís le Wi-Fi sábháilte an cheamara ar an tosú agus athdhéanann sé an ceangal uair
sa nóiméad fad nach dtagann aon phictiúr; má stopann frámaí ar feadh nóiméad atógann sé an seisiún, agus múscailtear
ceann atá páirceáilte go huathoibríoch.

**Dhá cheamara, dhá oiriúnóir, dhá fhoinse.** Faigheann gach Luna Ultra a oiriúnóir Wi-Fi féin agus a
sheirbhís féin — dhá cheamara fhíorúla agus dhá fhoinse NDI, a ngabhtar go neamhspleách iad. Dhá uillinn gan
switcher agus gan dara ríomhaire.

**Saor agus oscailte.** Apache-2.0, gan SDK Insta360, gan cuntas, gan teiliméadracht. Windows 10 2004+ nó
Windows 11, 64-giotán, **gan aon suiteáil .NET** — iompraíonn an pacáiste a rithchóras féin. Oibríonn an **Chabhair**
san fheidhmchlár gan idirlíon (tá tú ar Wi-Fi an cheamara, tar éis an tsaoil), agus bailíonn **Easpórtáil logaí (ZIP)**
gach rud a theastaíonn d'iarratas tacaíochta in aon chomhad amháin.

## Cén fáth gur fiú tacú leis

Is ceamara maith é an Luna Ultra nach labhraíonn ach le haip fóin Insta360 murach sin — tugann an tionscadal
seo don ríomhaire é. Tomhaiseadh gach rud anseo ar chrua-earraí fíora in ionad buille faoi thuairim: díscríobhadh
an sruth, fiosraíodh na horduithe ar an gceamara, agus is é an rud a tháinig ar ais a bhíonn sna huimhreacha
sa README seo (féach [Stádas](#status)). Tionscadal aon-duine atá ann, níl aon díoltóir taobh thiar de, agus fanann
sé neamhspleách d'aon ghnó.

Má shábhálann sé cárta gabhála, dara duine ag an gceann nó tógáil millte duit, is féidir leat rud éigin
a thabhairt ar ais:

- **[Ceannaigh cupán caife dom](https://buymeacoffee.com/captrauti)** — nasc leathanaigh baile an stóir seo.
- **Tabhair réalta dó agus inis do dhaoine eile é.** I gcás uirlise mar seo, is é réalta an fógra.
- **Tuairiscigh cad a théann in abar, agus conas a ritheann do chóras.** Sáraíonn ZIP loga agus cur síos
  buille faoi thuairim — is iad tuairiscí ó chrua-earraí eile an t-aon bhealach a bhfanann na huimhreacha anseo macánta.

Tá gach rud teicniúil — suiteáil, prótacal, ailtireacht, tomhais — thíos.


## Íoslódáil & suiteáil

Windows 10 2004+ nó Windows 11, 64-giotán. **Ní theastaíonn aon suiteáil .NET** — iompraíonn an pacáiste
a rithchóras féin.

1. Íoslódáil `LunaBridge-<version>-win-x64.zip` ón
   [eisiúint is nuaí](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Díphacáil go fillteán buan é agus rith **`Install.cmd`** (leid UAC amháin).
3. Ceangail le AP Wi-Fi an cheamara (`Luna Ultra … OSC`) agus tosaigh **LunaBridge Client** — nó brúigh
   **Ceangail Wi-Fi** sa chliant. Má tá an ceamara ina phróifíl Wi-Fi shábháilte cheana, ceanglaíonn an tseirbhís
   léi féin é a luaithe a thosaíonn sí agus scríobhann sí an toradh chuig an logáil.

> **Tábhachtach: nasc Wi-Fi amháin in aghaidh an cheamara.** Ceanglaíonn LunaBridge le **haon** oiriúnóir Wi-Fi
> (`--if-index`) agus coinníonn sé a nasc le pointe rochtana an cheamara suas go buan. Úsáid
> **dara** hoiriúnóir (maide Wi-Fi USB) chuige sin agus fág don cheamara é féin é. Cibé duine
> a phéireálann an ceamara thar aon oiriúnóir Wi-Fi amháin an ríomhaire, cailleann sé idirlíon an oiriúnóra sin: ní féidir le Windows
> a bheith i do líonra baile/oifige agus i líonra an cheamara ar an oiriúnóir céanna ag an am
> céanna. Féach [Dhá cheamara, dhá oiriúnóir](#two-cameras-two-adapters).

Roghnaigh an ceamara i d'aip:

| Tomhaltóir | Gléas |
| --- | --- |
| Teams, aip Ceamara, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, aipeanna Win32 níos sine | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` do cheamara 2 (NDI; teastaíonn an rithchóras NDI saor in aisce, féach [Aschur NDI](#ndi-output)) |

Sa chliant: bailíonn **Easpórtáil logaí (ZIP)** logáil an GUI, socruithe, stádas an dá
cheamara, fíricí faoin oiriúnóir/líonra agus logálacha na seirbhíse in aon chomhad amháin d'iarratais tacaíochta.
Faigheann **Seiceáil le haghaidh nuashonruithe ag an tosú** (móide *Seiceáil anois*) eisiúintí nua ó GitHub, agus
baineann **Díshuiteáil** an tseirbhís agus an ceamara fíorúil arís. Coinníonn an rogha
**Bog an ceann beo fad a choinnítear an sleamhnán** an gimbal ag leanúint an tsleamhnáin go díreach —
gan í ní bhogann an ceann ach amháin nuair a scaoileann tú.

**Mhaith le fios:** ceanglaíonn an tseirbhís le próifíl Wi-Fi shábháilte an cheamara léi féin ar an tosú agus athdhéanann sé
an ceangal uair sa nóiméad fad nach dtagann aon phictiúr — mar sin is féidir an ceamara a chur ar siúl i bhfad tar éis an ríomhaire.
Déanann **Ceangail Wi-Fi** sa chliant an rud céanna ar iarratas, agus osclaíonn **Cabhair** treoir sé chéim laistigh
den aip; oibríonn sé ar Wi-Fi an cheamara, áit nach bhfuil aon idirlíon.

Tá na dénártha gan síniú, mar sin tabharfaidh SmartScreen rabhadh uair amháin — rud a bhfuiltear ag súil leis.
Treoracha céim ar chéim, diagnóisic agus díshuiteáil: [treoir suiteála (Béarla)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Lámhleabhar oibriúcháin iomlán (ó shuiteáil go díshuiteáil, gach fuinneog agus teachtaireacht):
[**Lámhleabhar Úsáideora (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
seoltar an dá cheann sa chartlann eisiúna agus in aice leis an gcliant i `help\`.

An chartlann eisiúna a atógáil tú féin:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Dhá cheamara, dhá oiriúnóir

Faigheann gach Luna Ultra **a oiriúnóir Wi-Fi féin** agus **a sheirbhís féin**. Freagraíonn an dá cheamara ar
`192.168.42.1` — is é an t-aon rud a dhealaíonn iad ná an t-oiriúnóir (`ifIndex`) a bhfuil an tseirbhís
ceangailte leis.

1. Ceangail leis an gcéad cheamara leis an gcéad oiriúnóir, rith `Install.cmd` (ceamara 1 → ceamara
   fíorúil `LunaBridge Virtual Camera`).
2. Ceangail leis an dara ceamara leis an dara hoiriúnóir, ansin rith
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **ardaith**
   (ceamara 2 → `LunaBridge 2 Virtual Camera`).
3. I gcliant LunaBridge roghnaigh an ceamara ag an mbarr: taispeánann an tsraith **Oiriúnóir Wi-Fi** cén
   líonra a bhfuil *an* ceamara sin air (`WLAN 4 (ifIndex 46)`) ionas nach féidir dhá cheamara a mheascadh.

Má roinneann dhá cheamara aon oiriúnóir amháin, teipeann an phéireáil nó titeann an nasc físeáin — teastaíonn
a nasc féin ó gach ceamara.

## Aschur NDI

Fógraíonn gach seirbhís a pictiúr freisin mar **fhoinse NDI** ar an líonra — gan bogearraí breise, gan
dara sruth ón gceamara:

    MACHINENAME (LunaBridge)      ceamara 1
    MACHINENAME (LunaBridge 2)    ceamara 2

Tagann réimír ainm an mheaisín ón rithchóras NDI, ní ó LunaBridge. Teastaíonn an rithchóras NDI
saor in aisce (NDI 5 nó 6, ó ndi.video) ar an meaisín a ritheann an tseirbhís; gan é ritheann an tseirbhís
gan athrú agus léann líne **NDI:** an chliaint `runtime not found` — osclaíonn cnaipe **Íoslódáil rithchóras NDI**
in aice na líne sin an leathanach oifigiúil. Gan aon ghlacadóir ceangailte ní chóipeálann an tseirbhís
aon fhráma agus ní sheolann sí rud ar bith — ní léitear an fháinne ach amháin a luaithe a cheanglaíonn glacadóir.
Díchumasaíonn `--no-ndi` an t-aschur, athainmníonn `--ndi-name` é (suiteálaí: `-NoNdi`, `-NdiName`). Sonraí:
rannán 17 den lámhleabhar. Caithfidh glacadóirí NDI féachaint ar an ngnáth-LAN/WLAN — ní laistigh
d'fholíonra aonraithe AP an cheamara féin `192.168.42.0/24`.

## Cáilíocht íomhá (upscaling, díchódáil GPU, géarú)

Dearadh, tomhais agus an rud a fágadh ar lár: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Seolann an ceamara 720p thar Wi-Fi; díchódaíonn an tseirbhís HEVC agus scríobhann sí frámaí NV12 isteach san fháinne
roinnte a léann an ceamara fíorúil agus NDI. Is socrú na seirbhíse é **conas** a tharlaíonn sin, ní cosán
cóid seasta:

| Socrú seirbhíse | Luachanna | Réamhshocrú |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= an t-iompar a bhí ann roimhe) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | céimseata foilsithe (fáinne, ceamara fíorúil, NDI) | `1280` / `720` |

**Nóta praiticiúil faoi `--hwdec cuda`:** le díchódáil crua-earraí cóipeáiltear na frámaí díchódáilte ar ais
ó VRAM go RAM an chórais (`hwdownload`) sula sroicheann siad an fháinne roinnte `LunaBridgeFrames` agus NDI. Ar
iGPU lag, ciallaíonn dhá cheamara ag rith `--hwdec` go ritheann an t-athléamh seo faoi dhó thar an mbus PCIe céanna — do
720p30, is féidir le díchódáil CPU íon (`off`) ualach bus níos ísle agus rátaí fráma níos seasta a thabhairt ná `--hwdec`.

Tarlaíonn gach rud laistigh de phróiseas linbh ffmpeg (an slabhra `-vf` agus na roghanna hwaccel). Gan aon
spleáchas dúchasach nua, gan cuimhne GPU san fháinne: scríobhann ffmpeg fós fráma NV12 amháin den
mhéid sprice chuig `pipe:1`.

**Atáirgeann na réamhshocruithe an t-iompar a bhí ann roimhe beart ar bheart.** Déanann tástáil aonaid comparáid
idir liosta iomlán argóintí `VideoPipelineOptions.Default` agus an ceann a bhí sreangaithe go crua roimhe, ionas
nach féidir le "aon rud roghnaithe" an pictiúr a athrú go ciúin.

### Cad a cheannaíonn sé (tomhaiste ar an mbosca forbartha, HEVC 720p → 1080p, am CPU in aghaidh an fhráma)

| Cosán | CPU/fhráma |
|---|---|
| passthrough 720p (gan scálú) | ~1.2 ms |
| CPU `scale` bilinear *(an seanchonách)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ uaslódáil/íoslódáil) | 0.9 ms |
| NVDEC díchódáil + `scale_cuda` | 0.53 ms |
| díchódáil bhogearraí + CPU lanczos | 8.5 ms |

Dhá nóta mhacánta. Ní cheapann upscaling aon mhionsonra — fanann an fhoinse 720p, agus is é an gnóthachan *céim*
scálaithe mhaith amháin le Lanczos in ionad dara céim shaor taobh istigh de Teams nó OBS, móide géarú CAS
in aghaidh na boige a fhágann comhbhrú Wi-Fi ina dhiaidh. Agus déanann aschur 1440p/2160p an pictiúr
níos mó, ní níos fearr.

### Á athrú

* **Sa chliant:** *Seirbhísí & nasc → Cáilíocht íomhá na seirbhíse*, roghnaigh próifíl, **Cuir i bhfeidhm**. Glaonn
  an cnaipe ar `Set-LunaBridgeQuality.ps1`, a athscríobhann ach na bratacha cáilíochta i gclárú na seirbhíse
  (`sc.exe config`) agus atosaíonn sé an tseirbhís. Ní dhéantar teagmháil le clárú an cheamara fhíorúil
  riamh — chruthódh a athchruthú iontrálacha dúblacha in Teams agus Zoom. Taispeánann an cárta stádais
  faoi **Cáilíocht íomhá:** an rud a thuairiscíonn an tseirbhís; seirbhís atá ró-shean chun an réimse
  a bheith ar eolas aici ní thuairiscíonn sí rud ar bith agus deir an aip é sin in ionad buille faoi thuairim.
* **I dteirminéal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — baineann `-ResetQuality` gach bratach, ní phriontálann `-DryRun` ach amháin, scríobhann `-NoRestart` gan atosú.
* **Ag am suiteála nó nuashonraithe:** glacann `Install-LunaBridge.ps1` leis na lasca céanna (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); coinníonn
  nuashonrú gan iad an rud a bhí ag an tseirbhís cheana.

Iarrann Windows cearta (UAC) don athrú próifíle, mar go bhfuil clárú na seirbhíse suite i
`HKLM\SYSTEM\CurrentControlSet\Services`. Suíonn an phróifíl ansin freisin, mar sin maireann sí trí nuashonruithe
agus imíonn sí leis an tseirbhís ar dhíshuiteáil.

### Cén fáth a leanann an ceamara fíorúil

Ba ghaiste é `--width/--height` roimhe seo: bhí an fháinne agus scagaire DirectShow sreangaithe go crua go 1280x720, mar sin
chiallaigh fáinne níos mó gur léadh gach fráma mar shlisne aistrithe (staighrí trasnúla, íomhánna taibhse, cróma
i bplána luma = liathscála). Tógann scagaire DirectShow agus foinse Media Foundation araon an chéimseata
ón **cheanntásc fáinne** anois agus fógraíonn siad go beacht an rud a tháirgeann an tseirbhís, ag titim
ar ais go 1280x720 fad nach bhfuil aon fháinne ag rith.

## Cén fáth a bhfuil sé seo indéanta

Labhraíonn an ceamara a phrótacal Bluetooth agus Wi-Fi féin. Is é a thógann an tionscadal seo an
**taobh Windows**: seirbhís chúlra a shealbhaíonn nasc an cheamara agus gléas ceamara
fhíorúil a úsáideann é.

## Ailtireacht

```
[Luna Ultra] --BLE (BE80/81/82)--> [Controller service]   wake / pair / decrypt Wi-Fi credentials
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Controller service]  TCP 6666: UCD2 handshake + live
                                          |
                                UCD2 demux -> HEVC Annex-B access units
                                          |
                                decode (ffmpeg child: CPU or NVDEC) -> NV12 frames,
                                optional Lanczos scale + CAS sharpen (see "Image quality")
                                          |
                                shared-memory ring buffer  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow filter DLL]  reads frames, presents a capture device
```

* **Seirbhís an rialaitheora** — an táirgeoir. Sealbhaíonn sí an nasc raidió, déanann sí an handshake
  UCD2, scartaíonn sí frámaí meán cineál-1, díchódaíonn sí iad, agus scríobhann sí frámaí chuig
  maolán fáinne roinnte.
* **Scagaire an cheamara fhíorúil** — scagaire foinse DirectShow tanaí atá cláraithe le
  `regsvr32`. Ritheann sé laistigh de phróiseas an aip a úsáideann é agus léann sé frámaí ón
  maolán fáinne. Is é seo an tsamhail chéanna a úsáideann OBS Virtual Camera, agus sin an fáth
  a dtagann an ceamara chun solais i ngach tomhaltóir DirectShow.
* **Píblíne físeáin** — is próiseas linbh ffmpeg é an chéim díchódála, cumraithe ag
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Is socruithe seirbhíse iad a bhratacha
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); is iad na réamhshocruithe an phíblíne
  a bhí sreangaithe go crua roimhe, fíoraithe ag tástáil aonad. Athraíonn an cliant iad in
  *Seirbhísí & nasc → Cáilíocht íomhá na seirbhíse* trí `Set-LunaBridgeQuality.ps1`.

**Líonrú:** ceanglaíonn **dara hoiriúnóir Wi-Fi tiomnaithe** le AP an cheamara agus
iompraíonn sé bealach `192.168.42.0/24`, ionas go gcoinníonn an príomhoiriúnóir an t-idirlíon/LAN.

## Stádas

| Céim | Raon feidhme | Staid |
| --- | --- | --- |
| 0 | Codec UCD2, seicsum, freastalaí ceamara bréige, tástálacha prótacail | ✅ déanta |
| 1 | Bootstrap BLE (múscailt, handshake P-256/AES-GCM, dintiúir Wi-Fi) | ✅ fíoraithe (ceamara fíor) |
| 2 | Ceangal Wi-Fi ar an 2ú hoiriúnóir + seisiún TCP | ✅ fíoraithe (ceamara fíor) |
| 3 | Tosú beo, demux HEVC, fíorú in aghaidh an cheamara fhír | ✅ fíoraithe (ceamara fíor) |
| 4 | Díchódáil go frámaí, fáinne cuimhne roinnte | ✅ fíoraithe (ceamara fíor, 720p30) |
| 5 | Scagaire ceamara fhíorúil DirectShow | ✅ fíoraithe (ceamara fíor, gabháil ffmpeg) |
| 6 | Pacáistiú seirbhíse, cumraíocht, cainéal rialaithe | ✅ seirbhís Windows suiteáilte, beo 720p30 |
| 7 | Athchóiriú GUI, uathbheo ar cheangal, sleamhnáin ghimbal, suiteálaí | ✅ déanta (pacáiste 0.1.0 eisithe) |
| 8 | Dara ceamara (seirbhís amháin in aghaidh an oiriúnóra), easpórtáil loga (ZIP), uathnuashonrú, díshuiteáil ón GUI, sleamhnán beo | ✅ déanta (pacáiste 1.1.0) |
| 9 | Uathcheangal Wi-Fi ag tosú na seirbhíse, cnaipe athcheangail Wi-Fi, cabhair san aip, lámhleabhair mar PDF sa chartlann | ✅ déanta (1.1.5) |
| 10 | Athdhéan an ceangal Wi-Fi gach nóiméad fad nach dtagann aon phictiúr (is féidir an ceamara a chur ar siúl níos déanaí) | ✅ déanta (1.1.6) |
| 11 | Éilliú pictiúir ón gceamara fíorúil: scálaíonn an tseirbhís go méid na fáinne, seiceálann an scagaire ceanntásc na fáinne agus filleann sé dubh in ionad pictiúr aistrithe | ✅ déanta (1.1.7) |
| 12 | Cneasaitheann stad é féin: gan aon fhráma ar feadh nóiméad, atógann an tseirbhís an seisiún léi féin | ✅ déanta (1.1.8) |
| 13 | Suiteálaí: ní bhristear ceamara 1 a thuilleadh le `-WlanSsid` ina bhfuil spásanna, agus maireann `--if-index` trí chlárú na seirbhíse | ✅ déanta (1.1.9) |
| 14 | Scálú a choinníonn an cóimheas gné isteach san fháinne (barraí dubha in ionad pictiúr sínte) | ✅ déanta (1.1.10) |
| 15 | Críochnaíonn péireáil BLE in ionad scor le `earráid` | ✅ déanta (1.1.11) |
| 16 | Maireann ceangal an oiriúnóra trí atosú (GUID an chomhéadain in ionad uimhir an oiriúnóra) | ✅ déanta (1.1.12) |
| 17 | Barra zúmála agus rogha lionsa (leathan 1–15×, teile 4.5–22.5×), fuinneog teilí | ✅ déanta (1.1.13) |
| 18 | Rialú ceamara ón ríomhaire: taifeadadh, rianú domhain, réamhamharc beo san aip, agus ainm comhaid taifeadta | ✅ déanta (1.1.14) |
| 19 | Maireann an ceamara fíorúil trí atosú na seirbhíse (cuirtear an fháinne shean in ionad an ghléis a éirí marbh) | ✅ déanta (1.1.15) |
| 20 | Aschur NDI: fógraíonn gach seirbhís a pictiúr mar a foinse NDI féin (OBS/DistroAV, vMix) | ✅ déanta (1.1.15) |
| 21 | Cáilíocht íomhá ar an tseirbhís: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, céimseata ó cheanntásc na fáinne, próifílí sa chliant | ✅ déanta (1.2.3) |
| 22 | Rialú stiúideo: sé réamhshocrú PTZ (cliant, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, frámaí tally taifeadta agus NDI | ✅ déanta (1.2.4) |
| 23 | Teiliméadracht chrua-earraí: cadhnra, oibriú ón bpríomhlíonra, spás cárta, am taifeadta atá fágtha agus teocht sa líne stádais agus in `/api/status` | ✅ déanta (1.2.4) |
| 24 | Ceangal oiriúnóra, dara babhta: réitíonn an nasc GUID an chomhéadain arís roimh **gach** iarracht cheangail (tomhaiste 2026-12-05: bhog an dongle céanna ó ifIndex 19 go 20, nasc marbh gur atosaíodh an tseirbhís); diúltaítear do `--if-index` gan oiriúnóir Wi-Fi in ionad bás le "An invalid argument" | ✅ déanta (1.2.4) |
| 25 | Ceangal próifíle sa draoi socraithe: scríobhann **Ceangail próifíl leis an oiriúnóir seo amháin** próifíl Wi-Fi an cheamara go heisiach chuig an oiriúnóir roghnaithe (`interface=`, `user=all`, `autoSwitch=false`) agus glanann sé ó gach oiriúnóir gan sreang eile í (tomhaiste 2026-12-05: níl aon phróifíl Luna ag an oiriúnóir idirlín ina dhiaidh, an dá shruth ar ais ag 30 fps) | ✅ déanta (1.2.4) |
| 26 | Ní thairgtear a thuilleadh oiriúnóirí fíorúla Wi-Fi Direct sa liosta oiriúnóirí (tuairiscíonn siad go bhfuil siad gan sreang ach ní féidir leo próifíl a iompar riamh), agus glanann ceangal próifíle i ndáil leis an oiriúnóir **roghnaithe** in ionad an GUID stóráilte — murach sin d'fhanfadh an t-oiriúnóir a bhí ceangailte roimhe le próifíl an cheamara | ✅ déanta (1.2.4) |
| 27 | Feidhmíonn na lasca céimseata ar a gcnaipe féin **Cuir céimseata i bhfeidhm** (ní scríobhadh siad rud ar bith roimhe go brúfaí Cuir i bhfeidhm an bhloc cáilíochta, rud a léadh mar "gan fheidhm"), agus ní dhúnann sliotán réamhshocraithe ainmnithe an cliant a thuilleadh (chaith `{}` i bpatrún formáide agus é á tharraingt) | ✅ déanta (1.2.5) |
| 28 | Brabhsálaí gearrthóg: liostaíonn an cnaipe **Taifeadtaí…** na físeáin ar chárta cuimhne an cheamara (`GET_FILE_LIST` cmd 13 trí sheisiún **reatha** na seirbhíse, `.mp4` + `.lrv` cónasctha in aon taifeadadh amháin), faigheann sé an méid trí cheanntásc raoin (`HEAD` freagraíonn `405`), íoslódálann sé ceann i ndiaidh a chéile thar sheirbhís comhad an cheamara agus fágann sé comhad scortha mar `.part` in ionad leath-MP4 a chur amach mar rud iomlán (tomhaiste 2026-12-06: 53.4 MB beart-go-beart, d'fhan `cmd 38` ina thost → dáta ó ainm an chomhaid) | ✅ déanta (1.2.6) |
| 29 | Patról agus fritháireamh rianaithe: gluaiseacht réidh idir dhá shliotán réamhshocraithe (céimeanna 100 ms ón am a chuaigh thart i ndáiríre, scartar sos éigeantach, coinníonn an patról ar aon ghluaiseacht de láimh agus nuair a chasann rianú air) móide fritháireamh comhdhéanaimh i **bhfráinsí pictiúir** (±0.45) le linn rianú domhain (`/api/patrol/*`, `Patrol`/`TrackingOffset` in `/api/status`) | 🟡 patról tomhaiste in aghaidh an cheamara (2026-12-06: bogann an ceann go seasta 0 ↔ 47° i ~9 s = 6°/s, 3 s coinnithe ag an dá cheann, timthriall amháin 22 s, `/api/patrol/start` agus `/stop` araon `200`) — rinneadh an fritháireamh rianaithe a **athoibriú i 1.2.8**: ní leantar an áit a thuilleadh le lúb uillinne ar thaobh an chliaint (chroithfeadh sé sin) ach socraítear ar an gceamara féin é (`cmd 244 SET_PRESET_COMPOSITION`, pointe do **lár** an duine móide marcóir an aip `0.0591 × 0.1051`), a choinníonn ansin é lena lúb féin; naoi n-áit seasta mar an aip, sleamhnáin shaora i bhfráinsí pictiúir; tomhaiste ag an bhfeiste 2026-12-07 (sprioc `0.267/0.447` → lár an duine `0.295/0.454`, an tsraith uachtarach clampáilte ag imeall an fhráma do dhuine ard) (1.2.8) |
| 30 | Athsheinm láithreach ar an ríomhaire: suíonn na soicindí deireanacha i gcuimhne na seirbhíse agus scríobhtar chuig gearrthóg iad ar bhrú cnaipí (`--replay-seconds`, cnaipe **Sábháil athsheinm** nó `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` in `/api/status`); athmhúscailt go MP4/hvc1 gan athdhíchódáil | ✅ spreagtha in aghaidh an cheamara (2026-12-06, `--replay-seconds 15`): coinníonn an ghearrthóg 14.95 s / 448 fráma agus díchódaíonn sé gan earráidí (hvc1, 1280×720, 29.97 fps); tháinig locht ar an loighic mhaoláin chun solais leis sin atá ceartaithe anois — thosaigh `Take()` ag an eochairfhráma is nuaí in ionad an chinn is sine laistigh den fhuinneog, mar sin ní raibh ach 0.0 s / 1.3 s sa ghearrthóg (1.2.8) |

| 31 | Comhéadan: trí leagan amach (**Cúntóir** — trí chnaipe mhóra chun tosaigh, an chuid eile faoi *Tuilleadh* —, **Cockpit** — an clár iomlán le cluaisíní don cheamara/pictiúr/diagnóisic/logáil —, **Stiúideo** — rialú ar chlé, réamhamharc mór ar dheis), **domhan dathanna** (córas/geal/dorcha, barraí teidil dorcha, cuirtear i bhfeidhm é roimh an gcéad fhuinneog) agus **Athshocraigh go réamhshocruithe** i ngach fuinneog socruithe (réimsí na fuinneoige sin amháin, an nasc ceamara coinnithe, ní scríobhtar ach amháin ar *Sábháil*) | ✅ déanta (1.2.8) |
| 32 | Cúpláil agus ceangal WLAN: tar éis péireála, ceanglaítear próifíl WLAN Windows an cheamara le **haon** oiriúnóir amháin agus baintear ó gach ceann eile í; tuairiscítear próifíl ceamara choigríche ar an oiriúnóir sprice in ionad a húsáid go ciúin (is é `192.168.42.1` an dá cheamara, ní dhealaíonn ach an t-oiriúnóir iad); socraítear rath trí stór na próifíle a athléamh, mar go dtuairiscíonn netsh "successful" fiú nuair nár sábháladh rud ar bith. Ceartaíodh dhá locht comhéadain leis: athcheanglaíonn athrú an cheamara an réamhamharc (roimhe seo d'fhan an ceamara roimhe ag péinteáil isteach san íomhá roinnte agus gan aon stádas fós ag an gceann nua — pictiúr cheamara 2 i bpróifíl cheamara 1 agus a sheirbhís síos), agus suíonn **Easpórtáil logaí** anois sa chos freisin in aice le *Seiceáil le haghaidh nuashonruithe* agus *Díshuiteáil* (inrochtana sna trí leagan amach ar fad) | ✅ déanta (1.2.9) |

Fíoraítear céimeanna 0–5 in aghaidh Luna Ultra fíor: bootstrap BLE agus ceangal Wi-Fi ar
na crua-earraí fíora, ansin demux HEVC beo, díchódáil (720p30) isteach san
fháinne roinnte agus gabháil ffmpeg ón gceamara fhíorúil DirectShow.

**Oibríonn ceamaraí iomadúla:** gach ceann lena sheirbhís féin ar a oiriúnóir féin — féach
[Dhá cheamara, dhá oiriúnóir](#two-cameras-two-adapters); dearadh in
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Nuair a thagann an pictiúr claonta nó gan dath

Staighrí trasnúla, taibhsí fritháirithe faoi roinnt uaireanta, liathscála le ton datha: ní fadhb formáide
OBS é seo, agus ní féidir le dialóg airíonna an cheamara é a cheartú. Is é an chúis **mícheangal céimseata
idir an fháinne agus cibé a léann é**: léann léitheoir a ghlacann le méid eile (nó stríoc sraithe) ná
mar a scríobhann an fháinne i ndáiríre gach fráma mar shlisne mhícheart.

Ó ceartaíodh an scálú:

- scálaíonn ffmpeg an sruth **ag coinneáil an chóimheas gné** go méid na fáinne
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), ionas go bhfanann an pictiúr
  ceart fiú nuair a sheachadann an ceamara rud éigin eile. Faightear **barraí dubha** iad siúd a bhfuil sruth nach 16:9 é;
  go dtí 1.1.8 síneadh é ina ionad (pictiúr saofa, tuairiscithe 1 Nollaig 2026). Leanann géire
  méid an tsrutha; logálann an tseirbhís `Hinweis` leis an dá mhéid agus treo na mbarraí an chéad
  uair a bhíonn difríocht eatarthu.
- Léann an scagaire ceanntásc na fáinne agus, ó 1.2.1, fógraíonn sé **go beacht an méid a scríobhann an fháinne**
  (ag titim ar ais go 1280×720 fad nach ritheann aon fháinne). Má tá an ceanntásc fós gan teacht leis an rud a thairgeann
  an scagaire, filleann sé **dubh** agus logálann sé an chúis in ionad íomhá aistrithe a thaispeáint. Mar sin tagann
  méid a athraítear trí `--width/--height` i bhfeidhm gan an ceamara a athshuiteáil.

Seiceáil ar mheaisín an tástálaí:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Scríobhann dhá phróiseas `lunabridge-service.exe` (ceann i seisiún 0 mar an tseirbhís, ceann tosaithe de láimh i
seisiún 1) isteach san fháinne chéanna agus táirgeann siad frámaí stróicthe le bandaí díláithrithe — ní fadhb
chéimseata í sin ach oibriú dúbailte.

## Tógáil & tástáil

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Sláinteachas seisiúin (cén fáth a bhfanann an gimbal ina dhúiseacht)

Páirceálann an ceann - díríonn sé síos, pictiúr cothrom/liath - aon uair nach gcoinníonn aon rud é: sin
staid fuireachais an cheamara, agus ar firmware reatha ní fhorleathnaíonn tosú beo lom é
a thuilleadh. Mar sin déanann an tseirbhís

* seolann sé **cmd 118 `{1:5}`** roimh gach tosú beo (arís tar éis gach athcheangail), agus
  ní sheolann sé **118 `{1:1}`** riamh, arb é sin comhartha "fill le haghaidh albaim" an aip;
* aimsíonn sé an staid pháirceáilte ó na frámaí díchódáilte féin: faireann `ParkedFrameDetector`
  leathadh luma agus, tar éis ~50 fráma cothrom, múscailíonn sé an ceann arís agus atosaíonn sé an beo
  (ráta-teoranta go hiarracht amháin in aghaidh 15 s; múchann `--no-rewake` é);
* seolann sé **cmd 2** (stop beo) ar mhúchadh glan, mar a fhágann an aip seisiún.

Páirceálann an ceamara fós ar a amadóir féin **Auto Power Off** a luaithe nach bhfuil aon seisiún ag rith -
socraigh go *Never* é ar an bhfeiste más gá don cheann fanacht amuigh.

## Rith an ceamara bréige (gan crua-earraí)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Rith an ceamara fíorúil (gan crua-earraí)

```bash
# 1. mock camera: loop the HEVC fixture as UCD2 access units
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. producer: camera link -> HEVC demux -> decode -> NV12 shared-memory ring
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. build + register the filter (per-user, no admin required)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. consume it
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

Léann an scagaire an fháinne (`LunaBridgeFrames`) agus déanann sé an fráma is nuaí a athdhéanamh ag
25 fps; gan aon táirgeoir ag rith seachadann sé dubh in ionad an graf a stopadh.
Conradh idir an dá thaobh: `[0..4096) header + slots × (stride × height × 3/2)`
beart, draíocht `'LBR1'` — caithfidh `src/LunaBridge.Core/Video/FrameRing.cs` agus
struchtúr `RingHeader` sa scagaire fanacht ar aon dul.

**Maitrís tomhaltóirí (an rud a fheiceann an gléas i ndáiríre):** ffmpeg/DirectShow ✅ fíoraithe.
Ní fheiceann tomhaltóirí Media Foundation amháin (Chrome, Ceamara Windows 11) scagaire
DirectShow amháin — sin é an fáth a bhfuil cosán ceamara fhíorúil MF ann.

## Leagan amach

```
src/LunaBridge.Core/      UCD2 codec, checksum, protobuf, Annex-B, protocol types
src/LunaBridge.Mock/      fake Luna Ultra server (UCD2 + media streaming)
src/LunaBridge.Mock.Cli/  runnable mock
src/LunaBridge.Probe/     bring-up CLI: probe a real camera (TCP 6666, live capture)
src/LunaBridge.Service/   Windows service: camera link, decode, frame ring, control pipe
src/LunaBridge.Client/    WPF control app (status, live, gimbal)
native/                   DirectShow virtual-camera filter (C++) + Media Foundation source
packaging/install/        installer, updater, Set-LunaBridgeQuality.ps1 (service image quality)
tests/LunaBridge.Core.Tests/
scripts/                  install/uninstall helpers (services, autostart)
```

## Creidiúintí

Eolas prótacail agus tagairtí poiblí:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — codec BLE/TCP, handshake P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — lámhleabhar prótacail, doiciméadú ar an amharc beo agus ar na meáin (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — ID orduithe tomhaiste agus gabhálacha.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — scéimre protobuf an phobail.

## Tacaíocht

Tá LunaBridge saor in aisce agus fanfaidh sé saor in aisce. Má shábháil sé fón sa lúb duit, is féidir leat
cupán caife a cheannach dom — sin é a choinníonn obair an phrótacail ag dul:

[![Ceannaigh cupán caife dom](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Ceadúnas

Apache-2.0 — féach [LICENSE](../../LICENSE). Cóipcheart 2026 CaptRauti.