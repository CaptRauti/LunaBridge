# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [**Suomi**](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Valitse jokin kuudesta valmiista kuvatyylistä tai tuo .cube-tiedosto. Säädä tyylin voimakkuutta (0–100 %) virtuaalikameran ja NDI:n lähtökuvassa.

**Insta360 Luna Ultra tavallisena Windows-kamerana — Wi-Fi:n yli, ilman kaappauskorttia, ilman
HDMI:tä, ilman puhelinta ketjussa.** Kuva *ja* hallinta tietokoneella samaan aikaan, ohjelmistoissa
joita jo käytät: gimbaali, zoom objektiivin valinnalla, valotus, valkotasapaino, tallennus, Deep
Tracking, suora esikatselu.

> Itsenäinen projekti. Ei Insta360:n (Arashi Vision Inc.) kanssa sidoksissa, sen hyväksymä eikä
> tukema. "Insta360" ja "Luna" ovat Arashi Vision Inc.:n tavaramerkkejä, joita käytetään tässä
> vain tunnistamiseen. Insta360 SDK:ta ei käytetä.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge Windowsissa" width="640">
</p>

## Mitä se antaa sinulle

**Kamerasi kaikissa ohjelmissa, joita jo käytät.** Suora kuva lähtee virtuaalikamerana
(Media Foundation ja DirectShow) ja NDI-lähteenä — Teams, Zoom, OBS, Windowsin Kamera-sovellus,
Chrome/Edge, vMix. Ei kaappauskorttia, ei HDMI:tä, ei puhelinta.

**Täysi hallinta työpöydältä.** Gimbaali (panorointi/kallistus), zoom-palkki objektiivin valinnalla
(laajakulma 1–15×, tele 4,5–22,5×), tele-ikkuna, valotus ja valkotasapaino, tallennuksen
aloitus/lopetus ja Deep Tracking — asiakasohjelmasta, ei kameran puhelinsovelluksesta.

**Kiinteät asennot yhdellä painalluksella.** Kuusi esiasetusta kameraa kohti (panorointi, kallistus,
zoom-askel ja objektiivi yhdessä) näppäimissä `Ctrl+1` … `Ctrl+6`, sekä paikallinen HTTP-rajapinta,
jota Stream Deck tai Bitfocus Companion voi ohjata.

**Tallennus tapahtuu kamerassa, ei tietokoneella.** Aloita ja lopeta asiakasohjelmasta; tiedosto
päätyy kameran omalle kortille siellä määritetyillä asetuksilla, ja suora kuva jatkuu samalla
(mitattu: ennallaan ~30 fps).

**Viimeiset sekunnit eivät mene hukkaan.** **Tallenna replay** (`Ctrl+Shift+R`) kirjoittaa viimeiset
sekunnit muistista levylle — koskematta kameraan ja keskeyttämättä tallennusta.

**Seuranta, jonka voit todentaa — ja kohta, jota kamera pitää itse.** Aloitus/lopetus toimii kuin
painaisi sauvaohjaimen painiketta, ja sovelluksen esikatselu piirtää seurantalaatikon punaisella.
Deep Trackingin aikana seurattu henkilö asetetaan yhteen Insta360-sovelluksen **yhdeksästä kiinteästä
sijainnista** — tai mihin tahansa kohtaan, jonka valitset **kuvan osina** (`±0.45`) — ja **kamera
pitää niitä siinä omalla säätösilmukallaan**. **Edestakaisliike** paneroi sujuvasti kahden tallennetun
asennon välillä; käsin tehty siirto tai seurannan kytkeminen päälle keskeyttää sen, sama painike
jatkaa.

**Akku, kortti ja lämpötila yhdellä silmäyksellä.** Tilarivi näyttää, mitä kamera todella
ilmoitti — varaus, verkkovirta, vapaa tila, jäljellä oleva tallennusaika, anturin lämpötila — tai "ei
vielä ilmoitusta kameralta" keksityn 0 %:n sijaan, ja muuttuu oranssiksi, kun akku on alle 15 %,
kortti lähes täynnä tai anturi kuuma.

**Leikkeet kortilta sitä irrottamatta.** Leikeselain (**Tallenteet…**) luettelee kameran
muistikortilla olevat videot — päivämäärä, kesto, koko — ja lataa ne kameran oman
Wi-Fi-tiedostopalvelun kautta. Kortilla ei muuteta mitään: ei poistoa, ei ylikirjoitusta.

**Terävämpi kuva siellä, missä itse päätät sen.** Lanczos-skaalaus, GPU-purku, terävöinti ja
kohinanpoisto kytketään päälle profiilina kameraa kohti (Palvelut ja yhteys → Kuvanlaatu). Kamera
lähettää 720p Wi-Fi:n yli; sen skaalaaminen kerran, kunnolla, ennen kuin sovellus näkee sen, näyttää
paremmalta ja vie vähemmän CPU:ta.

**Kolme ulkoasua — yksi kutakin tehtävää varten.** *Avustaja* nostaa eteen kolme asiaa, joita
todella teet (tallenna, tallenna viimeiset sekunnit, kohdista pää) ja kätkee kaiken muun *Lisää*-kohdan
alle; *Cockpit* on täysi taulu, jossa on välilehdet kameralle, kuvalle, diagnostiikalle ja lokille;
*Studio* pitää hallinnan vasemmalla ja suuren esikatselun oikealla. **Väriteema** (Sama kuin Windows,
Vaalea, Tumma) muistetaan, tummat otsikkopalkit mukaan lukien.

**Se toimii ilman valvontaa.** Palvelu liittyy kameran tallennettuun Wi-Fi-verkkoon käynnistyessään
ja toistaa liittymisen kerran minuutissa, kunnes kuva saapuu; jos kuvat jämähtävät minuuteiksi, se
rakentaa istunnon uudelleen, ja lepotilassa oleva pää herätetään automaattisesti.

**Kaksi kameraa, kaksi sovitinta, kaksi lähdettä.** Jokainen Luna Ultra saa oman Wi-Fi-sovittimensa
ja oman palvelunsa — kaksi virtuaalikameraa ja kaksi NDI-lähdettä, jotka kaapataan toisistaan
riippumatta. Kaksi kuvakulmaa ilman kuvamikseriä ja ilman toista tietokonetta.

**Ilmainen ja avoin.** Apache-2.0, ei Insta360 SDK:ta, ei tiliä, ei telemetriaa. Windows 10 2004+ tai
Windows 11, 64-bittinen, **ei .NET-asennusta** — paketti sisältää oman runtime-ympäristönsä.
Sovelluksen sisäinen **Ohje** toimii ilman internetiä (olet kuitenkin kameran Wi-Fi-verkossa), ja
**Vie lokit (ZIP)** kerää kaiken tukipyyntöön tarvittavan yhteen tiedostoon.

## Miksi sen tukeminen kannattaa

Luna Ultra on hieno kamera, joka muuten keskustelee vain Insta360:n puhelinsovelluksen kanssa — tämä
projekti antaa sen tietokoneelle. Kaikki täällä on mitattu oikealla laitteistolla arvaamisen sijaan:
kuvavirta purettiin osiin, komennot koeteltiin kameralla, ja tämän README:n luvut ovat sitä, mitä
sieltä saatiin takaisin (ks. [Tila](#status)). Se on yhden henkilön projekti, sen takana ei ole
valmistajaa, ja se pysyy tarkoituksella itsenäisenä.

Jos se säästää sinulta kaappauskortin, toisen henkilön kameran päässä tai pilalle menneen oton, voit
antaa jotain takaisin:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — tämän repositorion kotisivun linkki.
- **Anna sille tähti ja kerro muille.** Tällaiselle työkalulle tähti on se mainos.
- **Ilmoita, mikä hajoaa ja miten kokoonpanosi toimii.** Loki-ZIP ja kuvaus voittavat arvauksen —
  raportit muilta laitteistoilta ovat ainoa tapa, jolla luvut täällä pysyvät rehellisinä.

Kaikki tekninen — asennus, protokolla, arkkitehtuuri, mittaukset — on alla.


## Lataa ja asenna

Windows 10 2004+ tai Windows 11, 64-bittinen. **Ei .NET-asennusta tarvita** — paketti
sisältää oman runtime-ympäristönsä.

1. Lataa `LunaBridge-<version>-win-x64.zip`
   [uusimmasta julkaisusta](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Pura se pysyvään kansioon ja suorita **`Install.cmd`** (yksi UAC-kysely).
3. Liity kameran Wi-Fi-tukiasemaan (`Luna Ultra … OSC`) ja käynnistä **LunaBridge Client** — tai
   paina **Yhdistä Wi-Fi** asiakasohjelmassa. Jos kamera on jo tallennettu Wi-Fi-profiili, palvelu
   liittyy siihen itsestään heti käynnistyessään ja kirjoittaa tuloksen lokiin.

> **Tärkeää: yksi Wi-Fi-yhteys per kamera.** LunaBridge sitoutuu **yhteen** Wi-Fi-sovittimeen
> (`--if-index`) ja pitää yhteytensä kameran tukiasemaan pysyvästi yllä. Käytä siihen **toista**
> sovitinta (USB-Wi-Fi-tikkua) ja jätä se yksinomaan kameralle. Se, joka liittää kameran tietokoneen
> ainoan Wi-Fi-sovittimen kautta, menettää sen sovittimen internetin: Windows ei voi olla
> samanaikaisesti kotisi/toimistosi verkossa ja kameran verkossa samalla sovittimella. Ks.
> [Kaksi kameraa, kaksi sovitinta](#two-cameras-two-adapters).

Valitse kamera sovelluksessasi:

| Kuluttajasovellus | Laite |
| --- | --- |
| Teams, Kamera-sovellus, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, vanhemmat Win32-sovellukset | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` kamera 2:lle (NDI; vaatii ilmaisen NDI-runtime-ympäristön, ks. [NDI-lähtö](#ndi-output)) |

Asiakasohjelmassa: **Vie lokit (ZIP)** kerää käyttöliittymän lokin, asetukset, molempien
kameroiden tilan, sovittimen/verkon tiedot ja palvelun lokit yhteen tiedostoon tukipyyntöjä
varten. **Tarkista päivitykset käynnistyksen yhteydessä** (sekä *Tarkista nyt*) hakee uudet
julkaisut GitHubista, ja **Poista asennus** poistaa palvelun ja virtuaalikameran taas. Asetus
**Liikuta päätä reaaliajassa, kun liukusäädintä pidetään painettuna** saa gimbaalin seuraamaan
liukusäädintä suoraan — ilman sitä pää liikkuu vain, kun päästät irti.

**Hyvä tietää:** palvelu liittyy kameran tallennettuun Wi-Fi-profiiliin itsestään käynnistyessään ja
toistaa liittymisen kerran minuutissa, kunnes kuva saapuu — joten kamera voidaan kytkeä päälle kauan
tietokoneen jälkeen. **Yhdistä Wi-Fi** asiakasohjelmassa tekee saman pyynnöstä, ja **Ohje** avaa
kuusivaiheisen oppaan sovelluksen sisällä; se toimii kameran Wi-Fi-verkossa, jossa ei ole internetiä.

Binaaritiedostot ovat allekirjoittamattomia, joten SmartScreen varoittaa kerran — odotettua.
Vaiheittaiset ohjeet, vianmääritys ja asennuksen poisto: [asennusopas (englanniksi)](../../packaging/install/README-INSTALL.en.md) · [saksa](../../packaging/install/README-INSTALL.md).
Täydellinen käyttöohje (asennuksesta asennuksen poistoon, jokainen ikkuna ja viesti):
[**Käyttöohje (PDF)**](../User-Manual.pdf) · [**Käsikirja (PDF, saksa)**](../Bedienungsanleitung.pdf) —
molemmat toimitetaan julkaisuarkistossa ja asiakasohjelman vieressä kansiossa `help\\`.

Julkaisuarkiston voi rakentaa itse uudelleen:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Kaksi kameraa, kaksi sovitinta

Jokainen Luna Ultra saa **oman Wi-Fi-sovittimensa** ja **oman palvelunsa**. Molemmat kamerat vastaavat
osoitteessa `192.168.42.1` — ainoa asia, joka erottaa ne, on sovitin (`ifIndex`), johon palvelu on
sidottu.

1. Liity ensimmäiseen kameraan ensimmäisellä sovittimella, suorita `Install.cmd` (kamera 1 →
   virtuaalikamera `LunaBridge Virtual Camera`).
2. Liity toiseen kameraan toisella sovittimella ja suorita sitten
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **korotetuilla oikeuksilla**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. Valitse LunaBridge-asiakasohjelmassa kamera ylhäältä: **Wi-Fi-sovitin**-rivi näyttää, missä
   verkossa *kyseinen* kamera on (`WLAN 4 (ifIndex 46)`), jotta kahta kameraa ei voi sekoittaa.

Jos kaksi kameraa jakaa yhden sovittimen, liittäminen epäonnistuu tai videoyhteys katkeaa — jokainen
kamera tarvitsee oman yhteytensä.

## NDI-lähtö

Jokainen palvelu ilmoittaa myös kuvansa verkossa **NDI-lähteenä** — ei lisäohjelmistoa, ei toista
kuvavirtaa kamerasta:

    MACHINENAME (LunaBridge)      kamera 1
    MACHINENAME (LunaBridge 2)    kamera 2

Konenimen etuliite tulee NDI-runtime-ympäristöstä, ei LunaBridgestä. Vaatii ilmaisen
NDI-runtime-ympäristön (NDI 5 tai 6, osoitteesta ndi.video) koneella, jolla palvelu toimii; ilman
sitä palvelu toimii ennallaan ja asiakasohjelman **NDI:**-rivi ilmoittaa `runtime not found` —
**Lataa NDI-runtime** -painike rivin vieressä avaa virallisen sivun. Kun vastaanottajaa ei ole
liitetty, palvelu ei kopioi yhtään kuvaa eikä lähetä mitään — rengasta luetaan vasta, kun
vastaanottaja yhdistää. `--no-ndi` poistaa lähdön käytöstä, `--ndi-name` nimeää sen uudelleen
(asennusohjelma: `-NoNdi`, `-NdiName`). Lisätiedot: ohjekirjan luku 17. NDI-vastaanottajien on
haettava tavallisesta LAN/WLAN-verkosta — ei kameran omasta eristetystä
tukiasema-aliverkosta `192.168.42.0/24`.

## Kuvanlaatu (skaalaus, GPU-purku, terävöinti)

Suunnittelu, mittaukset ja se, mitä jätettiin pois: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera lähettää 720p Wi-Fi:n yli; palvelu purkaa HEVC:n ja kirjoittaa NV12-kuvat jaettuun renkaaseen,
jota virtuaalikamera ja NDI lukevat. **Miten** se tapahtuu, on palvelun asetus, ei kiinteä
koodipolku:

| Palvelun kytkin | Arvot | Oletus |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= vanha toimintatapa) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | julkaistu geometria (rengas, virtuaalikamera, NDI) | `1280` / `720` |

**Käytännön huomautus kytkimestä `--hwdec cuda`:** laitteistopurussa puretut kuvat kopioidaan
takaisin VRAM:ista järjestelmän RAM-muistiin (`hwdownload`) ennen kuin ne saapuvat jaettuun
renkaaseen `LunaBridgeFrames` ja NDI:hin. Heikolla iGPU:lla kaksi kameraa `--hwdec`-asetuksella
tarkoittavat, että tämä takaisinluku tapahtuu kahdesti saman PCIe-väylän yli — 720p30:lle pelkkä
CPU-purku (`off`) voi antaa pienemmän väyläkuorman ja tasaisemmat kuvanopeudet kuin `--hwdec`.

Kaikki tapahtuu ffmpeg-aliprosessin sisällä (`-vf`-ketju ja hwaccel-asetukset). Ei uutta
natiivista riippuvuutta, ei GPU-muistia renkaassa: ffmpeg kirjoittaa edelleen täsmälleen yhden
NV12-kuvan tavoitekoossa kohteeseen `pipe:1`.

**Oletusarvot toistavat vanhan toimintatavan tavu tavulta.** Yksikkötesti vertaa
`VideoPipelineOptions.Default`-luokan täyttä argumenttiluetteloa aiemmin kiinteästi koodattuun,
joten "mitään ei valittu" ei voi hiljaa muuttaa kuvaa.

### Mitä se tuo (mitattu kehityskoneella, HEVC 720p → 1080p, CPU-aika kuvaa kohti)

| Polku | CPU/kuva |
|---|---|
| läpivienti 720p (ei skaalausta) | ~1.2 ms |
| CPU `scale` bilinear *(vanha polku)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ lataus/lataus takaisin) | 0.9 ms |
| NVDEC-purku + `scale_cuda` | 0.53 ms |
| ohjelmistopurku + CPU lanczos | 8.5 ms |

Kaksi rehellistä huomautusta. Skaalaus ei keksi yksityiskohtia — lähde pysyy 720p:nä, ja hyöty on
*yksi* hyvä skaalausvaihe Lanczosilla toisen, halvan vaiheen sijaan Teamsissa tai OBS:ssa, sekä
CAS-terävöinti Wi-Fi-pakkauksen jälkeensä jättämää pehmeyttä vastaan. Ja 1440p/2160p-lähtö tekee
kuvasta suuremman, ei paremman.

### Sen vaihtaminen

* **Asiakasohjelmassa:** *Palvelut ja yhteys → Palvelun kuvanlaatu*, valitse profiili, **Käytä**.
  Painike kutsuu `Set-LunaBridgeQuality.ps1`-komentosarjaa, joka kirjoittaa uudelleen vain palvelun
  rekisteröinnin laatuvalitsimet (`sc.exe config`) ja käynnistää palvelun uudelleen. Virtuaalikameran
  rekisteröintiin ei kosketa koskaan — sen luominen uudelleen jättäisi kaksoiskappaleita Teamsiin ja
  Zoomiin. Tilakortti näyttää kohdassa **Kuvanlaatu:** mitä palvelu ilmoittaa; palvelu, joka on
  liian vanha tuntemaan kenttää, ei ilmoita mitään, ja sovellus kertoo sen sen sijaan, että arvaisi.
* **Päätteessä:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` poistaa kaikki valitsimet, `-DryRun` vain tulostaa, `-NoRestart` kirjoittaa
  käynnistämättä uudelleen.
* **Asennuksen tai päivityksen yhteydessä:** `Install-LunaBridge.ps1` hyväksyy samat valitsimet
  (`-Upscale`, `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`,
  `-Height`); päivitys ilman niitä säilyttää sen, mitä palvelulla jo oli.

Windows pyytää oikeuksia (UAC) profiilin vaihtoon, koska palvelun rekisteröinti sijaitsee
`HKLM\SYSTEM\CurrentControlSet\Services`-avaimessa. Profiili on myös siellä, joten se säilyy
päivitysten yli ja katoaa palvelun mukana asennuksen poistossa.

### Miksi virtuaalikamera seuraa mukana

`--width/--height` oli ennen ansa: rengas ja DirectShow-suodatin oli kiinteästi koodattu arvoon
1280x720, joten suurempi rengas tarkoitti, että jokainen kuva luettiin siirtyneenä siivuna
(diagonaaliset tikkaat, haamukuvat, kroma luma-tasossa = harmaasävy). Sekä DirectShow-suodatin että
Media Foundation -lähde ottavat nyt geometrian **renkaan otsikosta** ja ilmoittavat täsmälleen sen,
mitä palvelu tuottaa, palaten arvoon 1280x720, kun rengasta ei ole käynnissä.

## Miksi tämä on mahdollista

Kamera puhuu omaa Bluetooth- ja Wi-Fi-protokollaansa. Se, mitä tämä projekti rakentaa, on
**Windows-puoli**: taustapalvelu, joka omistaa kameralinkin, ja virtuaalikameran laite, joka
kuluttaa sitä.

## Arkkitehtuuri

```
[Luna Ultra] --BLE (BE80/81/82)--> [Ohjauspalvelu]   herätys / liittäminen / Wi-Fi-tunnistetietojen salauksen purku
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Ohjauspalvelu]  TCP 6666: UCD2-kättely + live
                                          |
                                UCD2-demuksaus -> HEVC Annex-B access units
                                          |
                                purku (ffmpeg-aliprosessi: CPU tai NVDEC) -> NV12-kuvat,
                                valinnainen Lanczos-skaalaus + CAS-terävöinti (ks. "Kuvanlaatu")
                                          |
                                jaetun muistin rengaspuskuri  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow filter DLL]  lukee kuvat, esittää kaappauslaitteen
```

* **Ohjauspalvelu** — tuottaja. Omistaa radiolinkin, tekee UCD2-kättelyn, demuksaa
  tyypin 1 media-kuvat, purkaa ne ja kirjoittaa kuvat jaettuun rengaspuskuriin.
* **Virtuaalikameran suodatin** — ohut DirectShow-lähdesuodatin, joka rekisteröidään
  `regsvr32`-työkalulla. Se toimii kuluttavan sovelluksen prosessissa ja lukee kuvat
  rengaspuskurista. Tämä on sama malli, jota OBS Virtual Camera käyttää, ja siksi
  kamera näkyy jokaisessa DirectShow-kuluttajassa.
* **Videoputki** — purkuvaihe on ffmpeg-aliprosessi, jonka määrittää
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Sen valitsimet ovat palvelun asetuksia
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); oletusarvot ovat
  aiempi kiinteästi koodattu putki, jonka yksikkötesti vahvistaa. Asiakasohjelma vaihtaa ne kohdassa
  *Palvelut ja yhteys → Palvelun kuvanlaatu* `Set-LunaBridgeQuality.ps1`-komentosarjan kautta.

**Verkko:** **erillinen toinen Wi-Fi-sovitin** liittyy kameran tukiasemaan ja
kuljettaa `192.168.42.0/24`-reittiä, jotta pääsovitin säilyttää internetin/LAN:n.

## Tila

| Vaihe | Laajuus | Tila |
| --- | --- | --- |
| 0 | UCD2-koodekki, tarkistussumma, valekamerapalvelin, protokollatestit | ✅ valmis |
| 1 | BLE-käynnistys (herätys, P-256/AES-GCM-kättely, Wi-Fi-tunnistetiedot) | ✅ vahvistettu (oikea kamera) |
| 2 | Wi-Fi-liittyminen toisella sovittimella + TCP-istunto | ✅ vahvistettu (oikea kamera) |
| 3 | Live-käynnistys, HEVC-demuksaus, vahvistus oikealla kameralla | ✅ vahvistettu (oikea kamera) |
| 4 | Purku kuviksi, jaetun muistin rengas | ✅ vahvistettu (oikea kamera, 720p30) |
| 5 | DirectShow-virtuaalikamerasuodatin | ✅ vahvistettu (oikea kamera, ffmpeg-kaappaus) |
| 6 | Palvelun paketointi, määritys, ohjauskanava | ✅ asennettu Windows-palvelu, live 720p30 |
| 7 | Käyttöliittymän uudistus, automaattinen live yhdistettäessä, gimbaalin liukusäätimet, asennusohjelma | ✅ valmis (0.1.0-paketti julkaistu) |
| 8 | Toinen kamera (yksi palvelu per sovitin), lokin vienti (ZIP), automaattinen päivitys, asennuksen poisto käyttöliittymästä, live-liukusäädin | ✅ valmis (1.1.0-paketti) |
| 9 | Wi-Fi-automaattiliittyminen palvelun käynnistyessä, Wi-Fi-yhdistä-painike, sovelluksen sisäinen ohje, ohjekirjat PDF:nä arkistossa | ✅ valmis (1.1.5) |
| 10 | Wi-Fi-liittymisen toistaminen kerran minuutissa, kunnes kuva saapuu (kamera voidaan kytkeä päälle myöhemmin) | ✅ valmis (1.1.6) |
| 11 | Kuvan vioittuminen virtuaalikamerasta: palvelu skaalaa renkaan kokoon, suodatin tarkistaa renkaan otsikon ja palauttaa mustan siirtyneen kuvan sijaan | ✅ valmis (1.1.7) |
| 12 | Jämähtäminen korjautuu itsestään: ei kuvia minuutteihin, palvelu rakentaa istunnon uudelleen itsestään | ✅ valmis (1.1.8) |
| 13 | Asennusohjelma: `-WlanSsid`, jossa on välilyöntejä, ei enää riko kameraa 1, ja `--if-index` säilyy palvelun rekisteröinnissä | ✅ valmis (1.1.9) |
| 14 | Kuvasuhteen säilyttävä skaalaus renkaaseen (mustat palkit venytetyn kuvan sijaan) | ✅ valmis (1.1.10) |
| 15 | BLE-liittäminen menee loppuun sen sijaan, että keskeytyisi virheeseen `virhe` | ✅ valmis (1.1.11) |
| 16 | Sovitinsidonta säilyy uudelleenkäynnistyksen yli (liitännän GUID sovittimen numeron sijaan) | ✅ valmis (1.1.12) |
| 17 | Zoom-palkki ja objektiivin valinta (laajakulma 1–15×, tele 4,5–22,5×), tele-ikkuna | ✅ valmis (1.1.13) |
| 18 | Kameran hallinta tietokoneelta: tallennus, Deep Tracking, live-esikatselu sovelluksessa ja tallenteen tiedostonimi | ✅ valmis (1.1.14) |
| 19 | Virtuaalikamera säilyy palvelun uudelleenkäynnistyksen yli (vanhentunut rengas korvataan laitteen kuolemisen sijaan) | ✅ valmis (1.1.15) |
| 20 | NDI-lähtö: jokainen palvelu ilmoittaa kuvansa omana NDI-lähteenään (OBS/DistroAV, vMix) | ✅ valmis (1.1.15) |
| 21 | Kuvanlaatu palvelussa: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometria renkaan otsikosta, profiilit asiakasohjelmassa | ✅ valmis (1.2.3) |
| 22 | Studio-hallinta: kuusi PTZ-esiasetusta (asiakasohjelma, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, tallennus ja NDI-tally-kuvat | ✅ valmis (1.2.4) |
| 23 | Laitteistotelemetria: akku, verkkovirtakäyttö, kortin tila, jäljellä oleva tallennusaika ja lämpötila tilarivillä ja rajapinnassa `/api/status` | ✅ valmis (1.2.4) |
| 24 | Sovitinsidonta, toinen kierros: linkki ratkaisee liitännän GUID:n uudelleen ennen **jokaista** yhteysyritystä (mitattu 2026-12-05: sama dongle siirtyi ifIndexistä 19 arvoon 20, linkki kuollut kunnes palvelu käynnistettiin uudelleen); `--if-index` ilman Wi-Fi-sovitinta hylätään sen sijaan, että se kuolisi virheeseen "An invalid argument" | ✅ valmis (1.2.4) |
| 25 | Profiilin sidonta asennusvelhossa: **Sido profiili vain tähän sovittimeen** kirjoittaa kameran Wi-Fi-profiilin yksinomaan valittuun sovittimeen (`interface=`, `user=all`, `autoSwitch=false`) ja poistaa sen kaikista muista langattomista sovittimista (mitattu 2026-12-05: internet-sovittimessa ei ole sen jälkeen Luna-profiilia, molemmat kuvavirrat jälleen 30 fps) | ✅ valmis (1.2.4) |
| 26 | Wi-Fi Direct -virtualisovittimia ei enää tarjota sovitinluettelossa (ne ilmoittautuvat langattomiksi, mutta eivät voi koskaan kantaa profiilia), ja profiilin sidonta siivoaa **valitun** sovittimen suhteen tallennetun GUID:n sijaan — muuten aiemmin sidottu sovitin piti kameraprofiilin | ✅ valmis (1.2.4) |
| 27 | Geometriakytkimet toimivat omalla **Käytä geometria** -painikkeellaan (ennen ne eivät kirjoittaneet mitään ennen kuin laatulohkon Käytä-painiketta painettiin, mikä tulkittiin "ei toimintoa" -tilaksi), eikä nimetty esiasetuspaikka enää sulje asiakasohjelmaa (`{}` muotokuvauksessa heitti virheen piirtämisen aikana) | ✅ valmis (1.2.5) |
| 28 | Leikeselain: **Tallenteet…**-painike luettelee kameran muistikortilla olevat videot (`GET_FILE_LIST` cmd 13 **käynnissä olevan** palveluistunnon kautta, `.mp4` + `.lrv` yhdistettynä yhdeksi tallenteeksi), hakee koon range-otsikon kautta (`HEAD` vastaa `405`), lataa ne peräkkäin kameran tiedostopalvelun yli ja jättää keskeytyneen tiedoston `.part`-tiedostoksi sen sijaan, että puolikasta MP4:tä väitettäisiin valmiiksi (mitattu 2026-12-06: 53,4 MB tavulleen tarkka, `cmd 38` pysyi vaiti → päivämäärä tiedostonimestä) | ✅ valmis (1.2.6) |
| 29 | Edestakaisliike ja seurannan poikkeama: sujuva liike kahden esiasetuspaikan välillä (100 ms:n askelin todella kuluneesta ajasta, pakotettu tauko hylätään, ajo pysähtyy mihin tahansa käsin tehtyyn siirtoon ja kun seuranta kytketään päälle) sekä sommittelupoikkeama **kuvan osina** (±0.45) Deep Trackingin aikana (`/api/patrol/*`, `Patrol`/`TrackingOffset` rajapinnassa `/api/status`) | 🟡 ajo mitattu kameraa vasten (2026-12-06: pää liikkuu tasaisesti 0 ↔ 47° ~9 s:ssa = 6°/s, 3 s pysähdys kummassakin päässä, yksi kierros 22 s, `/api/patrol/start` ja `/stop` molemmat `200`) — seurannan poikkeama **uudistettiin versiossa 1.2.8**: kohtaa ei enää seurata asiakasohjelman kulmasilmukalla (se nyki), vaan se asetetaan kameraan itsessään (`cmd 244 SET_PRESET_COMPOSITION`, piste henkilön **keskikohtaa** varten sekä sovelluksen merkitsin `0.0591 × 0.1051`), joka sitten pitää sitä omalla silmukallaan; yhdeksän kiinteää sijaintia kuten sovelluksessa, vapaat liukusäätimet kuvan osina; mitattu laitteella 2026-12-07 (kohde `0.267/0.447` → kohteen keskipiste `0.295/0.454`, ylärivi kiinnittyi kuvan reunaan pitkälle henkilölle) (1.2.8) |
| 30 | Pikatoisto tietokoneella: viimeiset sekunnit ovat palvelun muistissa ja ne kirjoitetaan leikkeeksi painiketta painettaessa (`--replay-seconds`, **Tallenna replay** -painike tai `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` rajapinnassa `/api/status`); remux MP4:ään/hvc1:een ilman uudelleenkoodausta | ✅ laukaistu kameraa vasten (2026-12-06, `--replay-seconds 15`): leike sisältää 14,95 s / 448 kuvaa ja purkautuu ilman virheitä (hvc1, 1280×720, 29.97 fps); se nosti esiin puskurilogiikan vian, joka on nyt korjattu — `Take()` aloitti uusimmasta avainkuvasta ikkunan vanhimman sijaan, joten leike sisälsi vain 0,0 s / 1,3 s (1.2.8) |

| 31 | Käyttöliittymä: kolme ulkoasua (**Avustaja** — kolme suurta painiketta edessä, loput *Lisää*-kohdan alla —, **Cockpit** — täysi taulu, jossa kamera/kuva/diagnostiikka/loki-välilehdet —, **Studio** — hallinta vasemmalla, suuri esikatselu oikealla), **väriteema** (järjestelmä/vaalea/tumma, tummat otsikkopalkit, otetaan käyttöön ennen ensimmäistä ikkunaa) ja **Palauta oletusarvot** jokaisessa asetusikkunassa (vain kyseisen ikkunan kentät, kameralinkki säilytetään, kirjoitetaan vain *Tallenna*-painalluksella) | ✅ valmis (1.2.8) |
| 32 | Liittäminen ja WLAN-sidonta: liittämisen jälkeen kameran Windows-WLAN-profiili sidotaan **täsmälleen yhteen** sovittimeen ja poistetaan kaikista muista; vieras kameraprofiili kohdesovittimessa ilmoitetaan sen sijaan, että sitä käytettäisiin hiljaa (molemmat kamerat ovat `192.168.42.1`, vain sovitin erottaa ne); onnistuminen päätetään lukemalla profiilivarasto uudelleen, koska netsh ilmoittaa "onnistui", vaikka mitään ei tallennettu. Kaksi käyttöliittymävikaa korjattiin samalla: kameran vaihtaminen sitoo esikatselun uudelleen (ennen edellinen kamera maalasi edelleen jaettuun kuvaan, kun uudella ei ollut vielä tilaa — kamera 2:n kuva kamera 1:n profiilissa sen palvelun ollessa alhaalla), ja **Lokien vienti** on nyt myös alatunnisteessa *Tarkista päivitykset* ja *Poista asennus* -kohtien vieressä (tavoitettavissa kaikissa kolmessa ulkoasussa) | ✅ valmis (1.2.9) |

Vaiheet 0–5 on vahvistettu oikealla Luna Ultralla: BLE-käynnistys ja Wi-Fi-liittyminen
oikealla laitteistolla, sitten live HEVC-demuksaus, purku (720p30) jaettuun
renkaaseen ja ffmpeg-kaappaus DirectShow-virtuaalikamerasta.

**Useat kamerat toimivat:** kukin omalla palvelullaan omassa sovittimessaan — ks.
[Kaksi kameraa, kaksi sovitinta](#two-cameras-two-adapters); suunnittelu tiedostossa
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Kun kuva saapuu vinoutuneena tai värittömänä

Diagonaaliset tikkaat, useaan kertaan siirtyneet haamut, harmaasävy värisävyllä: tämä ei ole OBS:n
muoto-ongelma, eikä kameran ominaisuusvalintaikkuna voi korjata sitä. Syy on **geometrian
epäsopivuus renkaan ja sen lukijan välillä**: lukija, joka olettaa toisen koon (tai rivin
siirtymän) kuin rengas todella kirjoittaa, lukee jokaisen kuvan vääränä siivuna.

Skaalauskorjauksesta lähtien:

- ffmpeg skaalaa kuvavirran **kuvasuhteen säilyttäen** renkaan kokoon
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), joten kuva pysyy
  oikeana, vaikka kamera toimittaisi jotain muuta. Kuvavirta, joka ei ole 16:9, saa **mustat palkit**
  täytteeksi; versioon 1.1.8 asti se sen sijaan venytettiin (vääristynyt kuva, raportoitu 1.12.2026).
  Terävyys seuraa kuvavirran kokoa; palvelu kirjaa lokiin `Hinweis`-merkinnän molemmilla ko'oilla ja
  palkkien suunnan ensimmäisellä kerralla, kun ne eroavat.
- Suodatin lukee renkaan otsikon ja ilmoittaa versiosta 1.2.1 lähtien **täsmälleen sen koon, jonka
  rengas kirjoittaa** (palaten arvoon 1280×720, kun rengasta ei ole käynnissä). Jos otsikko ei silti
  vastaa sitä, mitä suodatin tarjoaa, se palauttaa **mustan** ja kirjaa syyn lokiin sen sijaan, että
  näyttäisi siirtyneen kuvan. Siten `--width/--height`-kautta muutettu koko tulee voimaan ilman
  kameran uudelleenasennusta.

Tarkistus testaajan koneella:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Kaksi `lunabridge-service.exe`-prosessia (yksi istunnossa 0 palveluna, yksi käsin käynnistetty
istunnossa 1) kirjoittavat samaan renkaaseen ja tuottavat repeytyneitä kuvia, joissa on siirtyneitä
kaistoja — se ei ole geometriaongelma vaan kaksinkertainen toiminta.

## Koonti ja testaus

```bash
dotnet build
dotnet test          # 574 testiä, sis. oikean HEVC-edestakaisinmatkan, vahvistettu ffprobella
```

## Istunnon hygienia (miksi gimbaali pysyy hereillä)

Pää parkkeeraa - osoittaa alas, tasainen/harmaa kuva - aina kun mikään ei pidä sitä: se on
kameran valmiustila, eikä nykyisellä laiteohjelmistolla pelkkä live-käynnistys enää avaa sitä.
Niinpä palvelu

* lähettää **cmd 118 `{1:5}`** ennen jokaista live-käynnistystä (uudelleen jokaisen
  uudelleenyhdistämisen jälkeen), eikä koskaan lähetä **118 `{1:1}`**, joka on sovelluksen
  "taita albumin takia" -signaali;
* havaitsee parkkeeratun tilan itse puretuista kuvista: `ParkedFrameDetector` tarkkailee
  luma-jakaumaa ja herättää ~50 tasaisen kuvan jälkeen pään uudelleen ja käynnistää liven uudelleen
  (rajoitettu yhteen yritykseen 15 sekunnissa; `--no-rewake` kytkee sen pois);
* lähettää **cmd 2** (lopeta live) puhtaan sammutuksen yhteydessä, samoin kuin sovellus jättää
  istunnon.

Kamera parkkeeraa silti oman **Auto Power Off** -ajastimensa mukaisesti, kun istunto ei ole
käynnissä - aseta se laitteessa arvoon *Ei koskaan*, jos pään on pysyttävä ulkona.

## Valekameran käynnistäminen (ilman laitteistoa)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# syötä oikea elementaarivirta ja jaa se access uniteiksi:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Virtuaalikameran käynnistäminen (ilman laitteistoa)

```bash
# 1. valekamera: toista HEVC-fixture UCD2-access uniteina
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. tuottaja: kameralinkki -> HEVC-demuksaus -> purku -> NV12 jaetun muistin rengas
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. kokoa + rekisteröi suodatin (käyttäjäkohtainen, ei vaadi järjestelmänvalvojaa)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. kuluta sitä
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

Suodatin lukee rengasta (`LunaBridgeFrames`) ja toistaa uusimman kuvan
25 fps:n nopeudella; kun tuottajaa ei ole käynnissä, se tuottaa mustaa sen sijaan, että pysäyttäisi
graafin. Sopimus osapuolten välillä: `[0..4096) header + slots × (stride × height × 3/2)`
tavua, taika-arvo `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` ja
`RingHeader`-rakenne suodattimessa on pidettävä synkronissa.

**Kuluttajamatriisi (mikä todella näkee laitteen):** ffmpeg/DirectShow ✅ vahvistettu.
Vain Media Foundationia käyttävät kuluttajat (Chrome, Windows 11 Kamera) eivät näe
vain DirectShow-suodatinta — sitä varten MF-virtuaalikamerapolku on.

## Hakemistorakenne

```
src/LunaBridge.Core/      UCD2-koodekki, tarkistussumma, protobuf, Annex-B, protokollatyypit
src/LunaBridge.Mock/      väärennetty Luna Ultra -palvelin (UCD2 + median suoratoisto)
src/LunaBridge.Mock.Cli/  suoritettava valekamera
src/LunaBridge.Probe/     käyttöönotto-CLI: koettele oikeaa kameraa (TCP 6666, live-kaappaus)
src/LunaBridge.Service/   Windows-palvelu: kameralinkki, purku, kuvarengas, ohjausputki
src/LunaBridge.Client/    WPF-hallintasovellus (tila, live, gimbaali)
native/                   DirectShow-virtuaalikamerasuodatin (C++) + Media Foundation -lähde
packaging/install/        asennusohjelma, päivittäjä, Set-LunaBridgeQuality.ps1 (palvelun kuvanlaatu)
tests/LunaBridge.Core.Tests/
scripts/                  asennus-/poistoapurit (palvelut, automaattikäynnistys)
```

## Kiitokset

Protokollatietämys ja julkiset viitteet:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP-koodekki, P-256 + AES-GCM-kättely (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protokollakäsikirja, live-kuvan ja median dokumentaatio (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — mitatut komentotunnukset ja kaappaukset.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — yhteisön protobuf-skeema.

## Tuki

LunaBridge on ilmainen ja pysyy ilmaisena. Jos se säästi sinulta puhelimen ketjussa, voit
ostaa minulle kahvin — se pitää protokollatyön käynnissä:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Lisenssi

Apache-2.0 — ks. [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
