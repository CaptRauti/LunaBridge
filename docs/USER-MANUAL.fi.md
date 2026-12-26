# LunaBridge — Käyttöohje

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [**Suomi**](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Valitse jokin kuudesta valmiista kuvatyylistä tai tuo .cube-tiedosto. Säädä tyylin voimakkuutta (0–100 %) virtuaalikameran ja NDI:n lähtökuvassa.

Valitse kuvatyyli, poista vertailu käytöstä ja napsauta ”Apply to virtual camera and NDI”. Voit muokata tyyliä napsauttamalla ”Disable output and edit”. Tyyli pysyy käytössä lähtökuvassa, kunnes palvelu käynnistetään uudelleen. Kuvan tarkkailun apuvälineet näkyvät vain esikatselussa.

Tämä käyttöohje kattaa **koko polun asennuksesta käynnissä olevaan kuvaan**: kameran liittämisen,
sen Wi-Fi-verkkoon liittymisen, kuvan viemisen OBS:ään/Teamsiin, pään liikuttamisen, toisen kameran,
automaattisen päivityksen, vianmäärityksen ja asennuksen poiston. Se koskee LunaBridge-versiota **1.1.5**
ja uudempia.

* Tulostettava kopio: `User-Manual.pdf` (toimitetaan ZIP-tiedostossa tämän tiedoston vieressä)
* Lyhyt asennusohje: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arkkitehtuuri ja vaiheen tila: [`README.md`](../README.md)

---

## 1. Mikä LunaBridge on

**Insta360 Luna Ultra** lähettää suoran kuvansa HEVC-virtana **oman Wi-Fi-verkkonsa** kautta
(`192.168.42.1`, TCP `6666`). LunaBridge vastaanottaa tämän virran **toisella Wi-Fi-sovittimella**,
purkaa sen GPU:lla ja julkaisee sen **virtuaalikamerana**.

| Kameran polku | Sovelluksille näkyvä nimi | tarkoitettu |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, vanhemmat Win32-sovellukset |

Molemmat polut näyttävät saman kuvan. Valitse se laite, jota sovellus tarjoaa.

Kaksi ohjelmaa on mukana:

* **Windows-palvelu** (`lunabridge-service.exe`) — omistaa kameralinkin pysyvästi. Toimii ilman
  sisäänkirjautunutta käyttäjää ja käynnistyy automaattisesti käynnistyksen yhteydessä.
* **Ohjauskäyttöliittymä** (`LunaBridge.Client`) — tila, liittäminen, pään liukusäätimet, lokit,
  päivitykset. Voit sulkea ikkunan milloin tahansa — **kuva säilyy**, koska palvelu jatkaa toimintaansa.

---

## 2. Vaatimukset

| | |
|---|---|
| Käyttöjärjestelmä | Windows 10 **2004 tai uudempi** (koontiversio 19041) tai Windows 11, 64-bittinen |
| Levy | ~1 GB vapaata asemalla `C:` (ohjelma, ffmpeg, runtime) |
| Oikeudet | **Järjestelmänvalvojan oikeudet vain asennusta varten** (palvelu + virtuaalikamera) |
| Wi-Fi | **kaksi** Wi-Fi-sovitinta — katso alla oleva huomautus |
| .NET | **ei tarvita** — sovellukset toimittavat oman runtime-ympäristönsä |

> **Tärkeää: yksi Wi-Fi-sovitin per kamera.** LunaBridge sitoutuu **yhteen** sovittimeen (`--if-guid`,
> varalla `--if-index`) ja pitää yhteytensä kameran tukiasemaan pysyvästi. Käytä **toista** sovitinta
> (USB-Wi-Fi-tikku) ja jätä se yksinomaan kameralle. Jos liität kameran tietokoneen ainoan
> Wi-Fi-sovittimen kautta, tämä sovitin menettää internetyhteytensä — Windows ei voi olla samanaikaisesti
> koti-/toimistoverkossa ja kameran verkossa.
>
> **Sidonta seuraa sovittimen liitännän GUID-tunnusta, ei sen numeroa.** Windows antaa numeron
> (`--if-index`) uudelleen joka käynnistyksellä — uudelleenkäynnistyksen, ajurin uudelleenasennuksen
> tai USB-tikun irrottamisen ja kytkemisen jälkeen samalla sovittimella voi yhtäkkiä olla eri numero,
> eikä palvelu enää löydä sitä ("kein Adapter mit ifIndex …", kuva pysyy mustana). GUID-tunnus ei
> muutu. Asennusohjelma kirjoittaa siksi molemmat palveluun; vanhempi asennus, joka tuntee vain
> `--if-index`-valitsimen, päivitetään itsestään seuraavalla käynnistyskerralla.

---

## 3. Asennus

1. Lataa `LunaBridge-<version>-win-x64.zip`
   [julkaisusivulta](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Pura **pysyvään** kansioon, esim. `C:\Tools\LunaBridge-1.1.5`
   (ei `Temp`-kansioon — asennuksen poiston tiedot osoittavat sinne).
3. Kaksoisnapsauta **`Install.cmd`** ja vahvista **UAC**-kysely.

Asennusohjelma vahvistaa paketin (SHA256), kopioi tiedostot kansioon `C:\ProgramData\LunaBridge`
(alikansiot `app`, `client`, `bin`; asetukset ja lokit sijaitsevat myös siellä), rekisteröi
Windows-palvelun ja virtuaalikameran sekä luo Käynnistä-valikon ja työpöydän pikakuvakkeet. Myös
**Sovellukset ja toiminnot** -merkintä ilmestyy. Toista sijaintia ei ole: ohjelma toimii kokonaan
kansiosta `C:\ProgramData\LunaBridge`, ja pikakuvakkeet osoittavat myös sinne.

> **SmartScreen.** Binääritiedostot ovat allekirjoittamattomia (ei koodin allekirjoitusvarmennetta).
> Windows ilmoittaa ensimmäisellä käynnistyskerralla "tuntematon julkaisija" → **Lisätietoja →
> Suorita silti**. Tämä on odotettua.

Asennusohjelma on kaksikielinen (saksa/englanti, Windowsin näyttökielen mukaan) ja toistettavissa:
**uudelleenasennus ZIP-tiedostosta on päivityspolku** (ks. §12).

---

## 4. Ensimmäinen käynnistys

Järjestys: **sovitin → liittäminen → yhdistäminen → kuva**. Kuva ilmestyy heti, kun linkki on muodostettu.

### 4.1 Valitse Wi-Fi-kortti kameralle

1. Kytke kamera päälle (akulla, ei vain latauksessa).
2. Käynnistä **LunaBridge Client** (Käynnistä-valikko) → **Asetukset…**
3. Valitse **"Wi-Fi-sovitin kameralinkille"** -lohkossa **toinen** sovitin.
   "Näytä vain langattomat sovittimet" piilottaa LANin/Bluetoothin, "Lataa uudelleen" lukee luettelon
   uudelleen.
4. **Tallenna**. Pääikkunan **Wi-Fi-sovitin**-rivi näyttää nyt valitun sovittimen mukaan lukien sen
   `ifIndex` — se on sidonta "tämä kamera on tällä sovittimella".

Saman ikkunan alareunassa **Kieli** vaihtaa käyttöliittymän (saksa/englanti); muutos tulee voimaan,
kun ikkuna avataan uudelleen.

Ilman valittua Wi-Fi-korttia mitään ei yhdistetä: tilarivi pysyy kohdassa
"(ei Wi-Fi-sovitinta valittu — avaa asetukset)".

### 4.2 Liitä kamera (Bluetooth LE)

**Asetuksissa** lohko **"Kamera ja liittäminen (Bluetooth LE)"**:

| Kenttä/painike | Merkitys |
|---|---|
| **BLE name** | valinnainen. Kamera ilmoittaa vain sarjanumeronsa lopun, esim. `9SVKRS`. Jätä tyhjäksi = valitaan voimakkain laite, joka tarjoaa palvelun `BE80`, ja se varmistetaan laitetietojensa perusteella. |
| **Kameran SSID** | kameran Wi-Fi-verkon nimi, esim. `Luna Ultra 9SVKRS.OSC`. Asetetaan liittämisen aikana. |
| **Aloita liittäminen** | etsii kameran BLE:n kautta ja lukee siitä **SSID:n ja Wi-Fi-salasanan**, tallentaen molemmat. |
| **Peruuta** | keskeyttää käynnissä olevan liittämisyrityksen. |
| **Simulaatio (ei kameraa)** | testiajo ilman radiota — vain vianmääritykseen. |

**Kamera pyytää hyväksyntää omalla näytöllään — vahvista se siellä.** Liittämisloki näyttää sen jälkeen
esim. `Paired: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password read, 12 characters)`. Salasana tallennetaan
asetuksiin, eikä sitä **kirjata** lokiin.

### 4.3 Yhdistäminen

1. Paina pääikkunassa **Yhdistä** (tapahtuu automaattisesti käynnistyksen yhteydessä).
2. Jos kameran Wi-Fi ei ole vielä yhdistetty, **palvelu liittyy siihen itse käynnistyksen yhteydessä** (ks. §7) —
   tai painat **Yhdistä Wi-Fi**.
3. **Ohjauskanava: yhdistetty (putki '…')** ja **Kuva: käynnissä … fps** vahvistavat toiminnan.
4. Valitse virtuaalikamera OBS:ssä/Teamsissa/Chromessa (§1) — kuva on siellä.

---

## 5. Pääikkuna

Ikkuna voidaan järjestää kolmella tavalla ylätunnisteen **Ulkoasu**-valinnalla — **Avustaja**, **Cockpit**
ja **Studio** (kaikki kolme tarjoavat samat toiminnot; §25 käy ne läpi). Sen vieressä **värimaailman**
kytkin kierrättää valintoja **Sovita Windowsiin** / **Vaalea** / **Tumma** ja maalaa Windowsin
otsikkopalkit uudelleen ikkunan mukana.

Loput tästä luvusta kuvaa **Cockpit**-asettelun. Sen sisältö on neljän välilehden takana —
**Kamera**-välilehdellä ovat kameran ohjaimet (tila, kuva, tallennus, seuranta ja pää),
**Kuva**-välilehdellä kuvan asetukset (§18), **Diagnostiikka**-välilehdellä kuvan ja virran tila ja
**Loki**-välilehdellä loki. Palvelun ja yhteyden kentät ovat omassa kutistuvassa ryhmässään
**välilehtien alapuolella** (**Avustaja**-asettelussa kaikki paitsi kolme suurta painiketta ovat kohdan
*Lisää* alla).

### Avustaja-asettelu

**Avustaja** tuo kolme yleisintä toimintoa etualalle:

| Painike | Alaotsikko |
|---|---|
| **Aloita tallennus** (tai **Lopeta tallennus**, kun se on käynnissä) | *kameran kortille* / *käynnissä — lopeta tästä* |
| **Tallenna viimeiset sekunnit** | *pikatoisto suorasta kuvasta* |
| **Kohdista pää** | *keskitä, herätä tai palauta esiasetus* |

Niiden yläpuolella tilarivi seuraa kameraa — `Tarkistetaan kameraa …`, `Kamera <name> on valmis — kuva pyörii <n> fps.`, `Kamera <name> on yhdistetty — kuva on vielä tulossa.` tai
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Kaikki muu — pää, esiasetukset,
kuvapolku, yhteys, diagnostiikka ja loki — on taitettu laajentimen **Lisää — pää, esiasetukset,
kuvapolku, yhteys, diagnostiikka** alle. **Cockpit** on asettelu, jonka loput tästä luvusta kuvaa;
**Studio** sijoittaa ohjaimet vasemmalle ja suuren esikatselun oikealle.

### Tila

| Rivi | Merkitys |
|---|---|
| **Palvelu** | palvelun tila: `Windows-palvelu käynnissä` / `Windows-palvelu pysäytetty` / `Windows-palvelu käynnistyy …` / `Windows-palvelu pysähtyy …` / `ei Windows-palvelua (kehitysversio)` |
| **Ohjauskanava** | tämän ikkunan linkki palveluun: `yhdistetty (putki '…')` tai `ei yhdistetty — käynnistä palvelu ja napsauta sitten Yhdistä` |
| **Kuva** | aktiivisen kamerapolun rengaskoko, kuvataajuus ja kirjoitetut kuvat (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Pään kulma** | viimeksi luettu pään asento (`roll 0,0° · pitch 0,0° · yaw 0,0°`); ennen ensimmäistä "Lue kulmat" -komentoa siinä lukee `(not in status — query with "Read angles")` |
| **Wi-Fi-sovitin** | sidottu sovitin + `ifIndex` — tämä erottaa kaksi kameraa toisistaan; ilman valintaa `(ei Wi-Fi-sovitinta valittu — avaa asetukset)` |
| **Kamera** | liitetty kamera (nimi/sarjanumero) tai `(ei liitetty)` |
| **NDI** | NDI-lähdön tila: `aktiivinen (1 receiver)` / `aktiivinen (waiting for receivers)` / `off` / `runtime not found` / `tuntematon`. Kun runtime-ympäristö puuttuu, rivin vieressä oleva **Lataa NDI-runtime** -painike avaa virallisen sivun (ndi.video). Lisätiedot: §17. |
| **Hardware** | mitä **kamera itse** ilmoittaa: `akku 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Vain ilmoitetut arvot näytetään — jos kamera ei ole vielä lähettänyt mitään, siinä lukee `ei vielä ilmoitusta kameralta` nollan sijaan. Rivi muuttuu **oranssiksi**, kun akku on alle 15 %, kortti lähes täynnä tai anturin lämpötila korkea (tallennus on punainen, varoitus oranssi — älä sekoita niitä). Samat arvot näkyvät `GET /api/status` -rajapinnassa, kun paikallinen ohjausrajapinta on käytössä. Lisätiedot: §20. |
| **Kuvanlaatu** | mitä palvelu **todella** laskee: `off`, tai esim. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Valitsimet ovat palvelun rekisteröinnissä, ja vain palvelu tuntee ne — sovellus vain peilaa ne tähän. Palvelu, joka on liian vanha tuntemaan kentän, ilmoittaa `tuntematon (vanhempi palvelu)` arvatun rivin sijaan. Lisätiedot: §18. |

### Kuva

* **Palauta näyttö** — antaa kameran näytön takaisin; suora kuva keskeytyy.
* **Hae kuva takaisin** — palauttaa suoran kuvan, kun näyttö on annettu takaisin.
* Huomautus ikkunassa: kameran näyttö ja suora kuva ovat toisensa poissulkevia nykyisessä
  LunaBridge-versiossa. Se, onko **molemmat yhtä aikaa** mahdollista, on tämän projektivaiheen **avoin
  tarkistuskohta** (kameran Android-sovellus osaa molemmat; LunaBridgen osalta sitä ei ole vielä
  mitattu). Lisätiedot: §9.

### Tallennus ja seuranta

| Elementti | Vaikutus |
|---|---|
| **Aloita tallennus** / **Lopeta tallennus** | tallennus **kamerassa** siellä asetetuilla arvoilla — suora kuva jatkuu. **Tallennus:**-rivi näyttää `valmis`, `tallennus käynnissä <name>, <n> s` (lamppu punainen) ja pysäytyksen jälkeen `Tallennus tallennettu: <path>` — tämä polku on **kamerassa**, ei tietokoneella. |
| **Aloita Deep Tracking** / **Lopeta Deep Tracking** | kuin yksi painallus kameran sauvaohjaimessa: kamera etsii kohteen itse ja seuraa sitä. **Deep Tracking:**-rivi näyttää `off` tai `aktiivinen <values>`. |

### Suora esikatselu sovelluksessa

* **Näytä esikatselu** näyttää kameran kuvan **ikkunan sisällä** (samat kuvat kuin OBS:ssä, mutta
  lähettämättä mitään ulos). Esikatselu lukee samaa kuvamuistia kuin virtuaalikamera, minkä vuoksi
  virta, esikatselu ja tallennus toimivat samanaikaisesti; seurattu suorakulmio piirretään sen päälle
  punaisena. Ilman kuvaa siinä lukee `ei vielä kuvamuistia palvelusta`.

Tallennus, Deep Tracking ja esikatselu yksityiskohtaisesti: §10.

### Palvelut ja yhteys (palvelu, yhteys, kuvanlaatu, geometria)

Nämä painikkeet ja kentät ovat **Cockpit**- ja **Studio**-asetteluissa kutistuvassa ryhmässä
**Palvelut ja yhteys — palvelu, yhteys, kuvanlaatu, geometria** välilehtien alapuolella;
**Avustaja**-asettelussa ne ovat kohdan *Lisää* alla. Niiden vieressä oleva **Diagnostiikka**-välilehti
näyttää kuvan ja virran tilan.

| Painike/kenttä | Vaikutus |
|---|---|
| **Kameran IP** | oletus `192.168.42.1` — muuta vain, jos kamera vastaa toisesta osoitteesta. |
| **Yhdistä** | yhdistää tämän ikkunan käynnissä olevaan palveluun (automaattisesti käynnistyksen yhteydessä). |
| **Yhdistä Wi-Fi** | palauttaa tämän kameran sovittimen kameran Wi-Fi-verkkoon avaamatta Windowsin Wi-Fi-asetuksia (käyttää tallennettua Windows-profiilia). Palvelu yrittää tätä jo käynnistyksen yhteydessä — painike on myöhemmin katkenneelle linkille. |
| **Käynnistä palvelu** / **Pysäytä palvelu** | käynnistää/pysäyttää Windows-palvelun (käynnistäminen voi vaatia järjestelmänvalvojan oikeudet). Jos se on jo käynnissä, mitään ei tapahdu. |
| **Käynnistä kuva uudelleen** | ensiapu, kun kuva jämähtää. |
| **Pysäytä kuva** | lopettaa suoralähetyksen siististi — kamera saa näyttönsä takaisin. |
| **Palvelun kuvanlaatu** | valmiiden profiilien avattava luettelo (720p kuten ennen, 1080p Lanczos, CAS-terävöinnillä/ilman, GPU:lla/ilman, 1440p) sekä **Käytä**-painike. Luettelo on asetettu palvelun **todelliseen** tilaan: vain kun putki *ja* kuvakoko vastaavat profiilia täsmälleen, se on esivalittuna; muuten mitään ei ole valittu ja alla oleva rivi kertoo, mitä palvelu ilmoittaa — väärin esivalittu profiili olisi väite asetuksesta, joka ei ole käytössä. **Käytä** pyytää järjestelmänvalvojan oikeudet (UAC), käynnistää palvelun uudelleen (kuva katkeaa muutamaksi sekunniksi) ja on käytettävissä vain **asennetussa** versiossa. Lisätiedot: §18. |

**Yksi instanssi per kamera.** Palvelu toimii yleensä automaattisesti taustalla.

### Kameran pää

Vedä liukusäädintä ja päästä irti — pää siirtyy kyseiseen asentoon. Liukusäätimet pitävät
**tavoite**arvot, yläpuolella oleva kulmarivi näyttää **todellisen** asennon.

| Elementti | Merkitys |
|---|---|
| **Pan** | −180° … +180°. 0° on eteenpäin, ±180° taaksepäin. Noin välillä −58° ja −120° on **estetty sektori** (loppuraja); sen ulkopuoliset arvot (−180° asti, takavasemmalle) ovat tavoitettavissa napsauttamalla suoraan. |
| **Tilt** | −60° … +90°. Alle −60°:ssa pää törmää loppurajaansa, joten liukusäädin päättyy siihen. |
| **Objektiivi** | **Laajakulma** tai **Teleobjektiivi** — kumpi on asennettu. Teleobjektiivi siirtää **koko** zoom-ikkunan: 4.5× … 22.5× 1× … 15×:n sijaan. Liukusäätimen alue ja kiintopisteet seuraavat tätä. Lukema pysyy objektiivin omassa asteikossa; palvelu muuntaa sen kameralle (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), muuten kamera ei hyväksy arvoa. |
| **Zoom** | 1× … 15× laajakulmalla, 4.5× … 22.5× teleobjektiivilla. Kameralla on kiinteät hyppypisteet (laajakulma 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); välissä alue on **portaaton**. Sama komento kuin sovelluksen zoom-palkki (cmd 9). Objektiivi ajaa pehmeästi hyppäämisen sijaan — alla oleva rivi näyttää **kamerasta takaisin luetun** arvon, luettuna kunnes se asettuu. Kamera **jättää huomiotta** ikkunan ulkopuoliset arvot, ei rajaa niitä — siksi liukusäädin päättyy siihen. |
| **Zoom 1×** (**Zoom 4.5×** teleobjektiivilla) | takaisin zoom-ikkunan alkuun — arvo, johon kamera itse palaa tilamuutoksessa. |
| **Lue kulmat** | lukee nykyisen asennon takaisin kamerasta. |
| **Keskipiste (0°/0°/0°)** | siirtyy keskiasentoon. |
| **Herätä pää** | herättää nukkuvan pään. Nukkuva pää **jättää asentokomennot huomiotta** ja ilmoittaa hölynpölyä — herätä ensin, sitten lue. |
| **Liikuta päätä livenä, kun liukusäädintä pidetään** | pää seuraa vetämisen aikana (enint. ~20 komentoa/s); ilman valintaa se liikkuu vasta, kun päästät irti. |

Rollilla (kierrolla) **ei ole toimintoa** tällä laitteella.

### Loki

Jokainen toiminto ja jokainen palvelun vastaus, mukaan lukien Wi-Fi-automaatio. **Tyhjennä** tyhjentää
paneelin, **Automaattinen vieritys** pitää uusimman rivin näkyvissä.

### Versio, päivitys, lokit, asennuksen poisto, ohje

| Elementti | Vaikutus |
|---|---|
| **Versio** | asennettu koontiversio (`VERSION`-tiedostosta EXE-tiedoston vierestä). |
| **Tarkista päivitykset käynnistyksen yhteydessä** / **Tarkista nyt** | etsii uusimman koontiversion GitHubista ja asentaa sen pyynnöstä (§12). |
| **Ohje** | avaa sovelluksen sisäisen pikaoppaan: kuusi askelta kuvaan, Wi-Fi-ohje, vianmääritys — sekä painikkeet tälle käyttöohjeelle PDF:nä ja sen sisältävälle kansiolle. Toimii ilman internetiä, eli myös kameran WLANissa. |
| **Vie lokit (ZIP)…** | kokoaa käyttöliittymän lokin, asetukset, kameran tilan, sovittimen/verkon tiedot ja palvelun lokit **yhteen ZIP-tiedostoon** — se on tukipyynnön liite. |
| **Poista asennus…** | poistaa palvelun ja virtuaalikameran; asetukset kansiossa `C:\ProgramData\LunaBridge` säilytetään. |

---

## 6. Toinen kamera (oma sovitin, oma palvelu)

Jokainen Luna Ultra saa **oman Wi-Fi-sovittimensa** ja **oman palvelunsa**; molemmat kamerat ovat
`192.168.42.1`, vain sovitin (`ifIndex`) erottaa ne toisistaan.

1. Liitä toinen kamera **toiseen** sovittimeen (asetukset, §4.1/§4.2).
2. Suorita **`Zweite-Kamera.cmd`** ZIP-tiedostosta **järjestelmänvalvojana**.
   Se kysyy vain **sovittimen indeksin** (oletus `46` = `WLAN 4`) ja **toisen kameran SSID:n**
   (Enter = johdetaan tallennetuista Windows-profiileista). Tämä luo palvelun **`LunaBridge 2`**
   ja virtuaalikameran `LunaBridge 2 Virtual Camera`.
3. Vaihda asiakasohjelmassa kameroiden välillä yläreunassa (**Hallitse kameraa:**) — **Wi-Fi-sovitin**-rivi
   näyttää, mikä kamera on milläkin sovittimella.

> Kaksi kameraa **yhdellä** sovittimella ei toimi: Windows voi olla vain yhdessä verkossa sovitinta
> kohden. Linkki katkeaa silloin tai liittäminen ei johda mihinkään.

Repositoriosta (kehitys) tämä on
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) valitsimilla `-IfIndex` ja `-WlanSsid`.

---

## 7. Wi-Fi-automaatio ja katkenneet linkit

Palvelu omistaa kameralinkin — myös tietokoneen uudelleenkäynnistysten yli.

**Palvelun käynnistyessä:**

1. Kameran Wi-Fi on **jo yhdistetty** → ei mitään tehtävää, loki kertoo sen
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. Sitä **ei ole yhdistetty** ja SSID tunnetaan (`--wlan-ssid`, jonka asennusohjelma asettaa
   liittämisestä) → liitytään **tallennettuun Windows-profiiliin** ja palvelu odottaa linkkiä
   (oletus enintään 20 s, `--wlan-timeout-ms`).
3. **SSID:tä ei ole asetettu** → palvelu johtaa sen tallennetuista Windows-profiileista. Jos **kaksi**
   kameraverkkoa on tallennettu, se **ei arvaa** — loki luettelee molemmat ja nimeää valitsimen:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Toiminnan aikana — automaatio toistuu:**

Liittyminen käynnistyksen yhteydessä on vain ensimmäinen yritys. **Niin kauan kuin kuvaa ei tule**,
palvelu yrittää uudelleen **kerran minuutissa** (`--wlan-retry-sec`, oletus `60`; `--no-wlan-retry`
kytkee sen pois) — voit siis kytkeä kameran päälle myöhemmin painamatta mitään. Kun kuva on käynnissä,
palvelu ei kysy eikä kirjoita mitään.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Vain **ensimmäinen** epäonnistuminen ajossa sisältää täyden vihjeen; toistot nimeävät vain syyn
(tämä käyttöohje ei toista itseään joka minuutti). Kun se onnistuu, yhdistetty rivi ilmestyy lokiin —
kuva voi nyt tulla.

**Jos linkki katkeaa myöhemmin**, pääikkunan **Yhdistä Wi-Fi** -painike yhdistää sen uudelleen —
ilman Windowsin Wi-Fi-asetuksia. Verkkoon on täytynyt **liittyä kerran manuaalisesti**: Windows
tallentaa profiilin ensimmäisellä liittämisellä, ja vain sellaisiin profiileihin palvelu voi liittyä.

**Lokin viestit** (tärkeimmät — täsmälleen kuten ikkunassa näkyvät):

| Viesti | Merkitys / mitä tehdä |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | liittyminen käynnissä. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | kaikki kunnossa, ei toimenpiteitä. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | liittyminen onnistui. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kameraan ei ole koskaan liitytty manuaalisesti tällä sovittimella (tai SSID on kirjoitettu väärin). Lueteltujen verkkojen on kuuluttava kameralle — muuten väärä Wi-Fi-kortti on valittu. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | sovitin puuttuu/on poistettu käytöstä tai se on kytketty toiseen tietokoneeseen. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera on pois päältä, kantaman ulkopuolella tai sen tukiasema ei ole vielä käynnissä. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | liitä (§4.2) tai syötä SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows hylkäsi liittymisen (esim. rikkoutunut profiili) — liity verkkoon kerran manuaalisesti ja yritä sitten uudelleen. |

**Palvelu** ilmoittaa saman automaation omassa lokissaan (`C:\ProgramData\LunaBridge\logs`,
etuliitteenä `[wlan ]`). Kaksi näistä riveistä on olennaisia käyttöönotossa, koska ne tapahtuvat
käynnistyksen yhteydessä eivätkä **esiinny ikkunassa**:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Lisää palvelurivejä: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automaatio **ei korvaa Windowsin asetuksia**: se käyttää olemassa olevia profiileja mutta ei luo
niitä. Ensimmäisen liittämisen jälkeen et enää tarvitse Windowsin Wi-Fi-luetteloa.
Kytke se pois `--no-wlan`-valitsimella.

---

## 8. Ajaminen ilman käyttöliittymää (palvelu käsin)

Palvelu on tavallinen Windows-sovellus ja se voidaan käynnistää suoraan:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Tärkeimmät valitsimet:

| Valitsin | Merkitys |
|---|---|
| `--ip` | kameran osoite, oletus `192.168.42.1` |
| `--if-index` | **Wi-Fi-sovitin tälle kameralle** — ilman sitä kahta kameraa ei voida erottaa toisistaan. Vain varamenettely: numero voi muuttua uudelleenkäynnistyksen jälkeen |
| `--if-guid` | **pysyvä sovitinsidonta** — saman sovittimen liitännän GUID (`Get-NetAdapter \| fl InterfaceGuid`). Ohittaa `--if-index`-valitsimen; jos sovitin puuttuu, indeksiä käytetään |
| `--wlan-ssid` / `--wlan-profile` | liity kameran verkkoon (profiili) käynnistyksen yhteydessä |
| `--wlan-timeout-ms` (oletus 20000) / `--no-wlan` | liittymisen odotusaika / kytke automaatio pois |
| `--wlan-retry-sec` (oletus 60) / `--no-wlan-retry` | toista liittyminen toiminnan aikana / ei toistoa |
| `--ffmpeg` | polku tiedostoon `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuaalikamera |
| `--no-vcam` | vain suoratoisto/purku, ei virtuaalikameraa (diagnostiikka) |
| `--log <file>` | lokitiedosto |
| `--no-rewake` | poista pään uudelleenherätyksen automaatio käytöstä (§11) |
| `--no-stall` / `--no-stall-wake` | jämähtämisen vahdin poisto / ilman herätysporrasta (§9) |
| `--stall-rebuild <n>` | n epäonnistuneen yrityksen jälkeen TCP-istunto rakennetaan uudelleen (oletus 6 ≈ 30 s, `0` = pois) |
| `--seconds <n>` | lopeta n sekunnin jälkeen (0 = jatka) — testejä varten |

Ilman `--service`-valitsinta sama EXE toimii konsoliprosessina ja pysyy käyttöliittymän ohjattavissa.

---

## 9. Näyttö ja suora kuva

* **Palauta näyttö** vapauttaa kameran näytön, **Hae kuva takaisin** ottaa sen takaisin.
* Käynnistettäessä suoraa kuvaa palvelu lähettää komennon **118 `{1:5}`** (avaa pää) eikä **koskaan**
  118 `{1:1}` (sovelluksen ”taita valokuva-albumia varten”).
* **Jos pää pysäköityy silti** (lepotila, tasainen/harmaa kuva) palvelu havaitsee sen itse puretuista
  kuvista (`ParkedFrameDetector`) ja herättää pään uudelleen — enintään yksi yritys 15 sekunnin välein.
  Poista käytöstä valitsimella `--no-rewake`.
* **Jos kuva jämähtää, kun ohjauskanava vastaa edelleen** (`frames=`-laskuri tiedostossa
  `service.log` lakkaa kasvamasta, `connected=True`, ja kamera kuittaa jokaisen komennon), live-polku
  on juuttunut **kameran sisään** — ei renkaaseen, ei virtuaalikameraan, ei Wi-Fiin. Palvelu
  porrastaa itsestään, yksi askel 5 sekunnin välein: `cmd 1`, kolmannesta yrityksestä myös herätysketju
  (226/248/118), ja valitsimesta `--stall-rebuild` (oletus: kuudes yritys eli noin 30 s jälkeen)
  **TCP-istunto katkaistaan ja rakennetaan uudelleen**. Vain uusi istunto rakentaa kameran live-polun
  uudelleen (mitattu 2026-12-01: kuuden minuutin jämähtäminen päättyi heti, kun tuore istunto oli ylhäällä). Jokainen askel
  kirjataan `[stall]`-riviksi (§14); poista käytöstä valitsimilla `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Lisäksi kamera pysäköi itsensä omalla **Auto Power Off**-ajastimellaan, kun istunto ei ole käynnissä —
  aseta se laitteessa arvoon *Ei koskaan*, jos pään on pysyttävä ulkona.
* **Avoin tarkistuskohta:** ovatko kameran näyttö ja suora kuva mahdollisia **samanaikaisesti**.
  On todettu, että kameran Android-sovellus pystyy molempiin yhtä aikaa; LunaBridgelle tätä ei ole
  mitattu. Asiakasohjelman huomautus muotoilee sen **laiteominaisuudeksi** (”Kameran oma näyttö
  ja suora video sulkevat toisensa pois laitteessa — kamera on rakennettu niin, ja
  virallinen sovellus käyttäytyy samoin.”) — vain **LunaBridge**-havainto on toistaiseksi
  tuettu; laitetta itseään koskeva väite on avoin, kunnes se on mitattu.

---

## 10. Tallennus, Deep Tracking ja suora esikatselu

Nämä kolme säädintä ohjaavat **kameraa**, eivät tietokonetta. Ne kulkevat palvelun kautta (§5, ”ohjaus-
kanava”) — kameran omaa sovellusta **ei** tarvita. Kahdella kameralla ne koskevat aina sitä, joka
on valittu ylimpänä: valitse kamera, paina **Yhdistä** ja käytä sitten painikkeita.

### Tallennus

| Elementti | Vaikutus |
|---|---|
| **Aloita tallennus** | aloittaa tallennuksen **kamerassa**; suora kuva jatkuu |
| **Lopeta tallennus** | lopettaa sen ja ilmoittaa tiedostonimen; tiedosto jää kameraan |
| **Tallennus:** | tilarivi merkkivalolla: `valmis` (valo harmaa), `tallennus käynnissä <name>, <n> s` (valo **punainen**), pysäytyksen jälkeen `Tallennus tallennettu: <path>` (valo harmaa) |

* **Tallennus tapahtuu kamerassa siellä tehdyillä asetuksilla** (resoluutio, kuvataajuus,
  muoto). LunaBridge lähettää vain ”aloita”/”lopeta” — sovelluksessa **ei ole** tallennusasetuksia.
  Jos haluat 4K:n tai toisen kuvataajuuden, aseta se kamerassa.
* **Suora kuva ja tallennus eivät sulje toisiaan pois** (mitattu 2026-12-04: muuttumaton ~30 fps
  tallennuksen aikana, istunto pysyy yllä). OBS:ään menevä kuva jatkuu.
* **Tiedosto on kameran muistikortilla, ei tietokoneella.** Näytetty polku on
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — sitä ei tarkoituksella ole Windowsin tiedosto-
  järjestelmässä. Saadaksesi sen: yhdistä kamera USB:llä tai käytä kameran omaa sovellusta.
* **Tiedostonimi saapuu erillisenä viestinä**, noin kolme sekuntia **pysäytyskomennon jälkeen** —
  ei sen vastauksena. Hetkellisesti tyhjä rivi ei ole virhe.
* Kun tallennus ei ole käynnissä, lopetus ilmoittaa `Tallennus ei ole käynnissä (…)`; komento ei tällöin
  tee mitään.

### Deep Tracking

| Elementti | Vaikutus |
|---|---|
| **Aloita Deep Tracking** | kuin **yksi painallus kameran sauvaohjaimessa**: kamera etsii kohteen itse ja seuraa sitä |
| **Lopeta Deep Tracking** | lopettaa seuraamisen |
| **Deep Tracking:** | `off` tai `aktiivinen <values>` kameran ilmoittamina arvoina (`x=0.43 y=0.32 w=0.11 h=0.25`, kaikki 0…1, suhteessa kuvaan) |

* **Tunnistus, ei manuaalinen valinta.** Kamera löytää kohteen kohde-/kasvojentunnistuksella.
  Laatikon piirtäminen käsin (kohteen valitseminen) on eri asia, eikä sitä käytetä tässä.
* **Pysäytyksen jälkeen kamera tunnistaa edelleen** ja ilmoittaa laatikon — mutta se **ei enää seuraa
  kohdetta**. Tilarivi palaa tilaan `off`. ”Laatikko tulee” tulkitseminen ”seuranta on käynnissä”
  -tilaksi antaa pysäytetystä seurannasta väärän kuvan.
* Heti yhdistämisen jälkeen aloitus voi tulla **liian aikaisin**; kamera hylkää sen syyn kanssa
  (`Seuranta ei käynnisty (…)`). Paina vain uudelleen.
* Seurattu laatikko piirretään **punaisena kehyksenä** suoraan esikatseluun (alla) — vain seurannan
  ollessa käynnissä.

### Suora esikatselu sovelluksessa

* **Näytä esikatselu** näyttää kameran kuvan **ikkunan sisällä** (noin 230 px korkea) — voit tarkistaa
  rajauksen, tarkennuksen ja seurannan vaihtamatta OBS:ään.
* Esikatselu lukee **samaa kuvamuistia, jota virtuaalikamera täyttää**; se ei tee **toista kuva-
  pyyntöä** kameralle (kamera hylkäisi toisen pyynnön). Siksi suora kuva, esikatselu
  ja tallennus toimivat samaan aikaan.
* Jos siinä lukee `ei vielä kuvamuistia palvelusta`, kuvaa ei ole vielä muodostettu — esikatselu ja
  suora kuva saapuvat yhdessä. Kuva vain näytetään, sitä **ei** tallenneta eikä lähetetä minnekään; se,
  mitä OBS/Teams vastaanottaa, on sama kuvasarja.
* Palvelun lokirivit pysyvät **saksankielisinä** myös suomenkielisessä sovelluksessa (`service.log`), esim.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Elämä pään kanssa

* Nukkuva pää: paina ensin **Herätä pää**, sitten **Lue kulmat** — **takaisin luettu arvo** on
  todiste, ei komennon kuittaus.
* Pidemmän joutokäynnin jälkeen kamera pysäköi itsensä; palvelu herättää sen seuraavalla kuvalla (§9).
* Asennot ilmoitetaan asteina; saavutettavissa ovat panorointi −180…+180° (estetty sektori −58…−120°),
  kallistus −60…+90°, kierto ilman toimintoa.

---

## 12. Päivitys

* **Automaattinen:** ”Tarkista päivitykset käynnistyksen yhteydessä” (oletus) tarkistaa GitHubin julkaisusivun. Jos
  uudempi versio on olemassa, se ladataan, sen **SHA256-tarkistussumma** todennetaan, arkisto puretaan ja
  asennusohjelma käynnistetään UAC:n kautta. LunaBridge pysäytetään sitä ennen ja käynnistetään uudelleen jälkeen. Asetukset
  kansiossa `C:\ProgramData\LunaBridge` säilytetään.
* **Manuaalinen:** lataa uusi ZIP, pura se, suorita `Install.cmd` — asennusohjelma tunnistaa olemassa
  olevan asennuksen ja säilyttää sovitinsidonnan (`--if-guid`, sekä `--if-index` varavaihtoehtona) ja Wi-Fi-
  kohteen (`--wlan-ssid`). Jos olemassa oleva asennus tuntee vain `--if-index`-valitsimen,
  asennusohjelma johtaa GUID:n siitä, kun sovitin vastaa edelleen sillä numerolla.
  Tavuittain identtisiin tiedostoihin ei kosketa, minkä vuoksi päivitys käynnissä olevan asennuksen yli toimii.
* **Tarkistussumma ei täsmää** → **mitään** ei asenneta (suoja rikkinäisiä latauksia vastaan). Lataa
  ZIP julkaisusivulta uudelleen.

---

## 13. Asennuksen poisto

* **Poista asennus…** asiakasohjelmassa (poistaa palvelun ja virtuaalikameran) **tai**
* **`Uninstall.cmd`** puretusta ZIP-arkistosta **järjestelmänvalvojana** **tai**
* **Sovellukset ja toiminnot** → *LunaBridge*.

Asetukset, lokit ja tallennettu kameraliitos sijaitsevat kansiossa `C:\ProgramData\LunaBridge` ja ne säilytetään
tarkoituksella — täydelliseen poistoon poista tuo kansio käsin.

---

## 14. Lokit, diagnostiikka, tuki

**`Diagnose.cmd`** (ZIP-arkistossa) kokoaa tietokoneen tilanneraportin (Windows-versio, palvelut,
sovittimet, virtuaalikamera) ja kirjoittaa sen komentosarjan viereen. **Vie lokit (ZIP)…** asiakasohjelmassa
kokoaa lisäksi käyttöliittymän lokin, asetukset, kameran tilan ja palvelun lokit.

Tukipyyntöä varten liitä mukaan **yksi** vienti-ZIP ja ilmoita:

1. mikä vaihe epäonnistuu (asennus / liittäminen / Wi-Fi / kuva / virtuaalikamera),
2. mikä kameran versio (sarjanumero) ja mikä sovitin (`Wi-Fi adapter`-rivi),
3. lokiviesti **sanatarkasti** — Wi-Fi-ongelmissa rivi kohdasta §7 (palvelu kirjaa lokiin saksaksi).

---

## 15. Vianmääritys

| Oire | Todennäköinen syy | Korjaus |
|---|---|---|
| `Control channel: not connected` | palvelu ei ole käynnissä | **Käynnistä palvelu** (järjestelmänvalvoja), sitten **Yhdistä**. |
| Ei kuvaa OBS:ssä/Teamsissa | väärä laite valittu, tai palvelu pysäytetty | tarkista laiteluettelo (§1), **Käynnistä kuva uudelleen**. |
| Kuva pysyy mustana, pää taitettuna | kamera lepotilassa | **Herätä pää**, aseta `Auto Power Off` arvoon *Ei koskaan*. |
| Liittäminen ei löydä mitään | kamera pois päältä / BLE varattu / väärä nimi | kytke kamera päälle, tyhjennä BLE-nimi, **Aloita liittäminen** uudelleen. |
| Liittäminen onnistuu mutta kuvaa ei tule | kameran verkkoa ei ole yhdistetty | paina **Yhdistä Wi-Fi**, tarkista lokirivit kohdasta §7. |
| Wi-Fi katkeaa lepotilan jälkeen | sovittimen virransäästö | Laitehallinta → **Virranhallinta**: poista valinta ”Salli tietokoneen sammuttaa tämä laite”. |
| Internet katoaa kameran ollessa käynnissä | kamera ainoalla Wi-Fi-sovittimella | käytä **toista sovitinta** (§2). |
| Toinen kamera ei anna kuvaa | sama sovitin, sama rengas | oma sovitin + oma palvelu (§6). |
| Virtuaalikamera puuttuu päivityksen jälkeen | suodatinta ei ole rekisteröity | suorita `Install.cmd` uudelleen (järjestelmänvalvoja). |
| Kuva vinossa, moninkertaisesti kahdentunut, harmaa (OBS/Teams/Zoom) | kameran kuvavirralla ja renkaalla oli eri koot — suodatin on rakennettu kiinteälle 1280×720:lle | **Asenna päivitys** (§12): versiosta 1.1.7 alkaen palvelu skaalaa kuvavirran renkaan kokoon (venytetty versioon 1.1.8 asti — katso seuraava rivi). Jos rengas ei vieläkään täsmää, suodatin näyttää **mustaa** siirretyn kuvan sijaan ja `service.log` nimeää molemmat koot (”WARNUNG: Ring liefert …”) — vie lokit (§14). |
| Kuva jämähtää, ohjauskanava vastaa, `frames=` tiedostossa `service.log` lakkaa kasvamasta | kamera ei toimita videota tässä istunnossa — sen live-polku on juuttunut (ei Wi-Fi-, rengas- tai suodatinongelma) | Versiosta **1.1.8** alkaen palvelu odottaa noin 30 s ja rakentaa TCP-istunnon uudelleen itse (§9); sitä ennen **Käynnistä kuva uudelleen** tai käynnistä palvelu uudelleen. Jäljitys: `[stall]`-rivit lokissa (§14). |
| Kuva venytetty sivusuunnassa tai puristettu pystysuunnassa (väärä kuvasuhde OBS:ssä/Teamsissa/Zoomissa) | kamera ei suoratoista 16:9:tä (esim. 4:3 tai pystykuva), kun taas rengas ja suodatin ovat kiinteästi 1280×720:ssä. Versioon **1.1.8** asti ffmpeg **venytti** kuvavirran rajusti 1280×720:een | **Asenna 1.1.10** (§12): palvelu skaalaa kuvasuhteen säilyttäen ja täyttää loput **mustilla palkeilla** — kuva on silloin oikein, mustaa sivuilla (tai ylhäällä/alhaalla). Jäljitys: `[stat ] Hinweis: Kamera streamt WxH …` tiedostossa `service.log` (§14). |
| Mikään ei ole selvää | — | **Vie lokit (ZIP)…** ja §14. |

---

## 16. Paketin tiedostot

| Tiedosto | Tarkoitus |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | asenna / poista asennus (järjestelmänvalvoja) |
| `Install-LunaBridge.ps1` | asennusohjelma, jota `Install.cmd` kutsuu |
| `Zweite-Kamera.cmd` | luo toisen palvelun toista kameraa varten |
| `install-lunabridge2.ps1` | sen taustalla oleva komentosarja (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | tietokoneen tilanneraportti |
| `Set-LunaBridgeQuality.ps1` | muuttaa palvelun kuvanlaatua (valitsimet + uudelleenkäynnistys); myös se, mitä **Käytä**-painike sovelluksessa kutsuu (§18) |
| `VERSION` | paketin versio (asiakasohjelma näyttää sen myös) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | tämä ohjekirja PDF:nä |
| `README-INSTALL.md` / `.en.md` | lyhyt asennusopas |
| `THIRD-PARTY.md` / `.en.md` | mukana toimitettujen kolmannen osapuolen komponenttien lisenssit |
| `payload\` | ohjelmat, ffmpeg, virtuaalikamera; `payload\client\help\` sisältää PDF:t, jotka Ohje-painike avaa |
| `payload\checksums.sha256` | kaikkien paketin tiedostojen tarkistussummat (asennusohjelma tarkistaa niitä vasten) |

## 17. NDI-lähtö (OBS, vMix, DistroAV)

Jokainen palvelu ilmoittaa lisäksi kuvansa verkossa **NDI-lähteenä** — ilman erillistä
ohjelmistoa, ilman toista kuvavirtaa kameralta. Lähde on nimeltään

    MACHINENAME (LunaBridge)        kamera 1
    MACHINENAME (LunaBridge 2)      kamera 2

Suluissa olevan nimen edessä on Windows-koneen nimi; se tulee NDI-runtimesta, ei
LunaBridgestä. Juuri tuo merkkijono valitaan OBS:ssä (DistroAV/NDI) tai vMixissä.

**Kustannus:** ei mitään, niin kauan kuin kukaan ei katsele. Ilman kytkettyä vastaanottajaa palvelu ei kopioi ainuttakaan kuvaa
lainkaan eikä lähetä mitään; vasta kun vastaanottaja yhdistää, rengas luetaan. Seuraa **NDI:**-riviä
pääikkunassa:

| Näyttö | Merkitys |
|---|---|
| `aktiivinen (1 receiver)` | vastaanottaja on kytketty, kuvat virtaavat |
| `aktiivinen (waiting for receivers)` | lähde on ilmoitettu, kukaan ei katsele |
| `off` | NDI-lähtö pois päältä (`--no-ndi`) |
| `runtime not found` | NDI-runtime puuttuu tältä tietokoneelta (ilmainen osoitteesta ndi.video) |
| `tuntematon` | palvelu on tätä ominaisuutta vanhempi |

**Vaatimus:** ilmainen NDI-runtime (NDI 5 tai 6, ”NDI Runtime” osoitteesta ndi.video) koneella, joka
suorittaa palvelun. Ilman sitä LunaBridge toimii ennallaan — vain NDI-rivi ilmoittaa
`runtime not found`. Niin kauan kuin näin on, pääikkuna näyttää **Lataa NDI-runtime** -painikkeen
NDI-rivin vieressä; se avaa virallisen lataussivun (ndi.video). NDI Tools sisältää runtime-ympäristön
ja on ilmainen. NDI-vastaanottajien on haettava tavallisesta LAN/WLAN-verkosta — ei kameran omasta eristetystä
AP-aliverkosta `192.168.42.0/24`.

**Poista käytöstä tai nimeä uudelleen** — kuten virtuaalikameran nimi, asennusaikainen asetus:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # ei NDI-lähdettä
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # eri lähdenimi
```

Ilman argumentteja NDI on **päällä** ja sillä on virtuaalikameran nimi (`--vcam-name`), eli
`LunaBridge` tai `LunaBridge 2`. Asetus on palvelun rekisteröinnissä; sen muuttaminen myöhemmin
tarkoittaa asennuskomentosarjan suorittamista uudelleen järjestelmänvalvojana.

**Kaksi kameraa, kaksi lähdettä:** kamera 1 ja kamera 2 toimivat erillisinä palveluina erillisillä renkailla
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — minkä vuoksi OBS:ssä näkyy kaksi riippumatonta NDI-laitetta,
jotka kummankin voi kaapata erikseen.

## 18. Kuvanlaatu (skaalaus, GPU, terävöinti)

Kamera lähettää **720p Wi-Fi:n yli**. Palvelu purkaa HEVC:n ja laittaa NV12-kuvat jaettuun
renkaaseen, josta virtuaalikamera, esikatselu ja NDI lukevat. *Miten* se sen tekee, on palvelun
asetus: oletus on täsmälleen se toiminta, joka sinulla oli, ja pyynnöstä se skaalaa Lanczosilla,
purkaa GPU:lla ja terävöittää kontrastiin mukautuen.

| Kytkin | Arvot | Oletus |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= vanha toiminta) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | ilmoitettu koko (rengas, virtuaalikamera, NDI) | `1280` / `720` |

**Yläpuolinen tai puomikiinnitys ja peilaus (`--flip`, `--mirror`).** `--flip on` kiertää kuvaa 180° — kameroille,
jotka roikkuvat ylösalaisin ristikosta tai puomista. Se on todellinen kierto, ei akselien peilaus:
palvelu laskee `hflip,vflip`. `--mirror on` peilaa vaakasuunnassa (`hflip`), teleprompter- ja
peilauskiinnityksiä varten. Molemmat sijaitsevat **ennen** jaettua rengasta, joten ne lasketaan kerran ja ovat sitten oikein
virtuaalikameralla, NDI:llä ja esikatselulla samanaikaisesti — ei kolmeen kertaan.

Sovelluksessa kaksi kytkintä ovat kohdassa **Palvelut ja yhteys → Kuvan geometria** (”Käännä 180° (yläpuolinen tai puomikiinnitys)” ja
”Peilaa vaakasuunnassa”), ja **Käytä geometria** -painike on aivan niiden alla. Kuten skaalaus ja
terävöinti, ne kuuluvat palvelun rekisteröintiin, mutta niillä on oma painikkeensa: **Käytä
geometria** kirjoittaa **vain** `--flip`/`--mirror` ja käynnistää palvelun uudelleen (UAC) — koko, skaalaus ja
terävöinti pysyvät ennallaan, koska komentosarja siirtää valitsimet, joita ei anneta, olemassa olevasta
rekisteröinnistä. Yllä olevan laatuosion **Käytä**-painike kirjoittaa geometrian yhdessä
valitun profiilin kanssa. Molemmat painikkeet käynnistävät palvelun uudelleen ja vaativat järjestelmänvalvojan oikeudet. Niin kauan
kuin käynnissä olevan palvelun geometriaa ei tunneta, kytkimet ovat lukittuina — parempi jättää ne rauhaan
kuin vahingossa peruuttaa olemassa oleva kierto.

**Panorointi/kallistus seuraavat kiertoa.** Kierretyllä kuvalla sovellus kääntää liukusäätimen ja esiasetuksen
suunnan automaattisesti, niin että ”vasen” menee todella vasemmalle. Peilatulla kuvalla vaakasuuntainen akseli
on käännetty; 180°:lla molemmat akselit. Tämä kattaa liukusäätimet, nuolinäppäimet ja esiasetukset — tallennettu
esiasetus ajaa aina samaan paikkaan kuvassa riippumatta siitä, mikä geometria on käytössä.

**Käytännön huomautus valitsimesta `--hwdec cuda`:** laitteistopurussa puretut kuvat kopioidaan takaisin
VRAM:ista järjestelmän RAM-muistiin (`hwdownload`) ennen kuin ne saapuvat jaettuun renkaaseen `LunaBridgeFrames` ja NDI:lle. Heikolla
iGPU:lla kaksi kameraa `--hwdec`-valitsimella tarkoittaa, että tämä takaisinluku ajetaan kahdesti saman PCIe-väylän yli —
720p30:lle pelkkä CPU-purku (`off`) voi antaa pienemmän väyläkuorman ja tasaisemman kuvataajuuden kuin `--hwdec`.

**Sen muuttaminen sovelluksessa:** *Palvelut ja yhteys → Palvelun kuvanlaatu* → valitse profiili → **Käytä**.
Luettelo asetetaan **todellisen** tilan mukaan (katso §5): jos putki *ja* koko eivät vastaa mitään profiilia, mitään ei
ole esivalittu ja alla oleva rivi kertoo, mitä palvelu todella ilmoittaa. **Käytä** vaatii järjestelmänvalvojan
oikeudet (UAC) ja käynnistää palvelun uudelleen — kuva katkeaa muutamaksi sekunniksi. **Sen jälkeen esikatselu,
virtuaalikamera ja NDI ottavat uuden kuvakoon käyttöön itsestään** — sovellus ei tarvitse
uudelleenkäynnistystä; esikatselu rakentuu uudelleen uuteen kokoon. Kameramerkintä
Teamsissa/OBS:ssä pysyy; virtuaalikameraa **ei** luoda uudelleen, koska uudelleenluominen jättäisi
kaksoiskappaleita.

**Sen muuttaminen päätteessä** (sama komentosarja, jota painike kutsuu):

```powershell
# 1080p, Lanczos, GPU-purku
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS-terävöinti
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# katso, älä muuta mitään
.\Set-LunaBridgeQuality.ps1 -DryRun

# takaisin oletukseen (720p, ei suodattimia)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# ilman uudelleenkäynnistystä (uudet valitsimet tulevat voimaan seuraavalla palvelun käynnistyksellä)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Komentosarja tarvitsee **järjestelmänvalvojan oikeudet** (se kirjoittaa palvelun rekisteröintiin). Se muuttaa vain
laatuvalitsimia; kameran nimi, Wi-Fi-sovitin, NDI-nimi ja kaikki muu rekisteröinnissä pysyvät
ennallaan. Se kirjaa lokiin tiedostoon `C:\ProgramData\LunaBridge\quality.log`.

**Asennuksen tai päivityksen yhteydessä** `Install-LunaBridge.ps1` hyväksyy samat asetukset (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Päivitys
**ilman** näitä valitsimia säilyttää sen, mitä palvelulla jo oli — asetus kestää päivitykset,
ja asennuksen poisto poistaa sen palvelun mukana.

**Kaksi rehellistä huomautusta.** Skaalaus ei keksi yksityiskohtia: lähde pysyy 720p:nä, ja voitto on *yksi* hyvä
skaalausvaihe Lanczosilla toisen, halvan sijaan Teamsissa tai OBS:ssä, sekä CAS-terävöinti
sitä pehmeyttä vastaan, jonka Wi-Fi-pakkaus jättää jälkeensä. 1440p/2160p tekevät kuvasta suuremman, eivät
paremman. Ja valitsimien **täytyy** vastata renkaan kuvakokoa — minkä vuoksi virtuaalikamera lukee
koon renkaan otsikosta ja ilmoittaa täsmälleen sen, mitä palvelu tuottaa; käsin ilman palvelun uudelleenkäynnistystä
muutettu koko ei anna kuvaa.

**Kaksi kameraa:** asetus kuuluu *yhdelle* palvelulle kerrallaan. Kamera 2:lle valitse
`LunaBridge2`-palvelu (`-ServiceName LunaBridge2`) tai vaihda kameraa sovelluksen kameraluettelossa — luettelo näyttää
silloin kyseisen kameran arvot.

---

## 19. Esiasetukset, Stream Deck/Companion ja tally

### Esiasetukset (kiinteät kamera-asennot)

Kuusi paikkaa kameraa kohti. Jokainen paikka on painike akselien yläpuolella olevassa palkissa: **vasen napsautus hakee**,
**oikea napsautus** avaa valikon (hae, tallenna/kirjoita päälle, nimeä uudelleen, tyhjennä). **Tallenna asento** -painike
tallentaa nykyisen asennon valittuun paikkaan.

Esiasetus muistaa **panoroinnin, kallistuksen, zoom-askeleen ja objektiivin** (laajakulma tai tele). Objektiivi ajetaan ensin,
koska teleobjektiivi siirtää koko zoom-ikkunaa — ”6×” laajakulmaobjektiivilta on eri
kuvakoko sen jälkeen. Zoom-askel otetaan käyttöön vain, kun se sopii ilmoitetun objektiivin alueeseen;
muuten zoom pysyy ennallaan ja siirto on silti oikein.

**Tallennettava on mittaus.** Tallennettaessa sovellus lukee kulman takaisin kameralta
sen sijaan, että ottaisi liukusäätimen asennon: liukusäädin on viimeisin *komento*, eikä nukkuva pää koskaan
suorittanut sitä. Gimbaalin käsin tehdyn liikkeen jälkeen mikään esiasetus ei enää vastaa todellista kulmaa —
paikan korostus häviää silloin itsestään sen sijaan, että se jäisi hehkumaan.

Esiasetukset kuuluvat **kameralle**, eivät luettelolle: ne tallennetaan palvelun putkinimen alle.
Kahdella kameralla on siksi erilliset sarjat, eikä kameran nimeäminen uudelleen käyttöliittymässä kadota niitä. Ne
sijaitsevat tiedostossa `settings.json` muiden asetusten vieressä.

| Pikanäppäin | Vaikutus |
|---|---|
| `Ctrl+1` … `Ctrl+6` | hakee esiasetuksen 1–6 (myös numeronäppäimistö) |
| `Ctrl+R` | aloita/lopeta tallennus |

Pikanäppäimet toimivat, kun pääikkunassa on kohdistus — riippumatta siitä, mikä kenttä on valittuna.

### Paikallinen ohjausrajapinta (Stream Deck, Companion)

Pieni HTTP-palvelu osoitteessa **`127.0.0.1`**, oletuksena **pois**. Kytke se päälle **Asetuksissa**
(”Paikallinen ohjausrajapinta”, oletusportti **17823**). Se kuuntelee vain loopbackia, joten sitä ei voi
tavoittaa ulkopuolelta; portin avaava ohjelma tekee niin vain nimenomaisesta pyynnöstä.

| Kutsu | Vaikutus |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | hakee esiasetuksen |
| `POST /api/recording/start` | aloittaa tallennuksen |
| `POST /api/recording/stop` | lopettaa tallennuksen |
| `POST /api/recording/toggle` | vaihtaa tallennuksen tilaa |
| `POST /api/tracking/toggle` | vaihtaa Deep Trackingin tilaa |
| `POST /api/patrol/start` | aloittaa edestakaisliikkeen (päätepisteet ja nopeus asetuksista) |
| `POST /api/patrol/stop` | lopettaa edestakaisliikkeen (ei taukoa — kaukosäätimessä ei ole jatka-painiketta) |
| `POST /api/patrol/toggle` | vaihtaa edestakaisliikkeen tilaa |
| `POST /api/replay/save` | tallentaa pikatoisto-puskurin |
| `GET /api/status` | tila JSONina |

Vastaukset ovat JSONia — myös virheet, jotta `curl | jq` ei tukehdu HTML-sivuun. Tuntematon polku antaa
`404`, väärä verbi `405` ( `GET /api/recording/start` ei vaihda mitään), esiasetus välillä 1–6
`400`. Tila tulee samasta kyselystä, jonka ikkuna näyttää; komennot päivittävät sen välittömästi, joten
kysely heti `POST`-kutsun jälkeen ei ilmoita aiempaa tilaa. Kentät, joita palvelu ei tunne,
**jätetään pois** JSONista sen sijaan, että ne ilmoitettaisiin arvona `0` — ”tuntematon” ja ”0 %” ovat eri
väitteitä.

```powershell
# katso
curl.exe -s http://127.0.0.1:17823/api/status | jq

# hae esiasetus 3, vaihda tallennuksen tilaa
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# edestakaisliike päälle ja taas pois
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

**Bitfocus Companionissa** riittää *Generic HTTP* -painike, jossa on `POST` osoitteeseen
`http://127.0.0.1:17823/api/preset/3`; tilakenttä lukee `GET /api/status` ja näyttää
esim. `Recording` tai `Tally`. **Huom:** `/api/replay/save` kirjoittaa puskuroidut sekunnit leikkeenä
levylle — **palvelun** täytyy toimia valitsimella `--replay-seconds <seconds>` sitä varten. Ilman puskuria kutsu vastaa
rehellisesti `409` syyn kanssa (`der Dienst läuft ohne Instant-Replay-Puffer`) sen sijaan, että
se ilmoittaisi onnistumisesta; kirjoitettu polku on kohdassa `Detail`. Katso luku 24.

### Tallennuksen ja tallyn ilmaisu

Esikatselukuvassa sovellus näyttää, mitä kamera ja NDI-vastaanottaja ilmoittavat:

| Ilmaisu | Merkitys |
|---|---|
| punainen kehys + `REC` | kamera tallentaa |
| vihreä kehys + `OHJELMA` | NDI-vastaanottajalla on kuva lähetyksessä (OBS DistroAV, vMix, TriCaster) |
| oranssi kehys + `ESIKATSELU` | NDI-vastaanottaja näyttää sitä esikatselussa |

Tally tulee palvelun NDI-lähettimen kohdasta `NDIlib_send_get_tally` ja näkyy myös kohdassa
`GET /api/status` (kenttä `Tally`). Jos NDI-runtime puuttuu tai palvelu ei kerro tallysta mitään,
sovellus ei näytä **mitään** kehystä: vihreä kehys olisi tässä väite, eivätkä "kukaan ei kaappaa"
ja "en tiedä" ole sama asia.

---

## 20. Kameran laitteistotelemetria (akku, SD-kortti, lämpötila)

Tilarivin rivi **Laitteisto:** näyttää, mitä kamera ilmoittaa itsestään — ei sitä, mitä
LunaBridge olettaa:

| Näyttämä | Lähde kameran sisällä |
|---|---|
| `akku 99 %` | ilmoitus 8195/8196 (`BatteryInfo.level`); ilman asteikkokenttää arvo on jo prosenttiosuus |
| `verkkovirrassa` | `power_type = ADAPTER_` samassa viestissä — se tarkoittaa verkkovirtakäyttöä |
| `akku 31 °C` | `BatteryInfo.temperature`, jos kamera lähettää sen |
| `SD vapaa 100 GB / 128 GB` | vastaus komentoon `cmd 166` (`GetStorageResp`) tai ilmoitus 8198 |
| `ei SD-korttia`, `SD-kortti täynnä`, `SD-korttia ei ole alustettu`, … | `card_state` samasta vastauksesta |
| `tallennus 1:30` | ilmoitus 8225 (`StorageEncRemainInfo.record_time`, kenttä 1) |
| `kamera 38 °C` | ilmoitus 8214 (`TempState.value`), `HIGH`/`HIGH_SHUTDOWN`-tilassa `kuuma!` |

**Mitä tarkoituksella ei näytetä.** Jos kamera ei ole vielä ilmoittanut, rivillä lukee
`ei vielä ilmoitusta kameralta` — ei 0. Erolla on väliä: ilmoitettu 0 %:n akku tarkoittaa "kohta
lopussa", puuttuva ilmoitus tarkoittaa "en tiedä". Näyttämä, joka sekoittaa nämä kaksi, keskeyttäisi
tallennuksen, joka on vielä käynnissä. Samasta syystä `GET /api/status` **jättää pois** tuntemattomat
kentät kokonaan sen sijaan, että lähettäisi ne 0:na tai null-korvikkeena.

**Väri.** Rivi muuttuu **oranssiksi**, kun akku laskee alle 15 %:n, kortista on vapaana alle 5 %,
kortin tila ei salli tallennusta tai lämpötila ilmoittaa `HIGH`. Oranssi on varoitus; itse tallennus
on **punainen** (katso §19). Ohjauskomentosarja voi lukea samat arvot osoitteesta
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Miksi kortin tasoa kysellään.** Akku saapuu itsestään (8195); kortin taso ei —
ilmoitus 8198 laukeaa vain muutoksesta (kortti sisään/ulos, alustus), kun taas tiedosto kasvaa koko
ajan tallennuksen aikana. Siksi palvelu kysyy `cmd 166` 30 sekunnin välein yhteyden ollessa pystyssä,
jolloin arvo on enintään puoli minuuttia vanha.

**Varmennuksen tila.** Kenttien numerot ja enum-arvot tulevat APK-dumpista; dekooderi on
kiinnitetty todellisen akkuviestin tavutarkkaan kaappaukseen ja katettu yksikkötesteillä
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). **Näytettyjen** arvojen vertaaminen käynnissä
olevaan kameraan (akku, kortti, lämpötila) on vielä tekemättä — siihen asti: rivi näyttää vain sen,
mitä ilmoitettiin, mutta sitä, lähettääkö kamera todella jokaisen arvon, ei ole mitattu.

## 21. Kameran Wi-Fi:n sitominen täsmälleen yhteen sovittimeen

Asetuksissa kohdassa **Wi-Fi-sovitin** on painike **Sido profiili vain tähän sovittimeen**. Se
kirjoittaa kameran Windows-Wi-Fi-profiilin valittuun sovittimeen ja **poistaa sen kaikista muista
langattomista sovittimista** — vaihe, jonka muuten kirjoittaisit käsin Windowsin Wi-Fi-luetteloon:
metsästä SSID, syötä salasana ja toivo, ettei sisäänrakennettu kortti löydä kameraa ensin.

**Miksi siivous on oikeastaan se pointti.** Profiili, joka on tallennettu ilman `interface=`,
tarjotaan **jokaisella** langattomalla sovittimella. Windows suosii silloin kameran tukiasemaa
(192.168.42.x) kotiverkon sijaan heti, kun se on kantaman sisällä — internet-yhteys katkeaa kesken
tallennuksen ilman näkyvää syytä. Koneessa, jossa on kolme langatonta sovitinta (sisäänrakennettu,
kaksi USB:tä), kameraprofiili päätyy siksi kaikkiin kolmeen, vaikka se kuuluu yhteen. Se on normaali
tapaus vaihdon jälkeen.

**Mistä SSID ja salasana tulevat.** **Liittämisestä** (§4). Ilman sitä painike ei kirjoita profiilia
ja kertoo sen. LAN-sovitin ei voi kantaa Wi-Fi-profiilia; jos sellainen on luettelossa, painike
kieltäytyy sen sijaan, että tuottaisi netsh-virheen, joka näyttää todelliselta ongelmalta.

**Lokin lukeminen.** Jokainen rivi kantaa tyypin ja lopputuloksen:

| Tyyppi | tarkoittaa |
|---|---|
| `Preflight` | tarkistettu tai siivottu **ennen** kirjoitusta (sisältää vanhan profiilin korvaamisen) |
| `OtherAdapter` | profiili poistettu toisesta sovittimesta (tai: ei ollut siellä) |
| `Import` | profiili kirjoitettu valittuun sovittimeen — kaikille käyttäjille, jotta palvelu voi liittyä |
| `Verify` | profiililistat **luettu takaisin** — vain tämä rivi ratkaisee |

Syy viimeiseen riviin: `netsh wlan add profile` ilmoittaa "onnistui" myös silloin, kun siitä ei
tullut mitään käyttökelpoista, ja sen paluukoodi on epäluotettava. `Import/Ok` ei siis ole todiste.
Valmis tarkoittaa `Verify/Ok` kohdesovittimessa **ja** `Verify/Ok` jokaisessa muussa.

**Profiilin korvaaminen — ja mitä pääikkunan painike tekee toisin.** Asetusten painike
korvaa olemassa olevan profiilin; käynnissä oleva kamera-Wi-Fi katkeaa hetkeksi. Perustelu: kameralta
saatu salasana on ratkaiseva, aiemmasta liittämisestä peräisin oleva profiili kantaa vanhaa avainta ja
epäonnistuu ilmoituksella "ei voi yhdistää", vaikka kaikki näyttää olevan kunnossa. Pääikkunan
**Yhdistä Wi-Fi** -painike toimii toisin: se luo **puuttuvan** profiilin (sama järjestys, sitten
liittyminen uudelleen), mutta jättää **olemassa olevan** rauhaan — näin napsautus ei revi alas
käynnissä olevaa yhteyttä. Se asentaa jotain vain silloin, kun sovitin on se, joka on **sidottu
asetuksissa**: vain silloin SSID, sovitin ja sovittimen GUID todistettavasti kuuluvat yhteen. Toisen
kameran sovittimen tuntee vain palvelu — sinne ei kirjoiteta mitään, sen sijaan että ensimmäisen
kameran profiili pantaisiin väärään sovittimeen.

**Valintaluettelo näyttää vain kortit, jotka voivat kantaa profiilin.** Windowsin jokaisen
Wi-Fi-kortin viereen asettamat virtuaaliset `LAN-Verbindung*`-sovittimet (Wi-Fi Direct)
ilmoittautuvat langattomiksi, mutta niitä ei ole luettelossa: profiilia sellaisessa sovittimessa ei
koskaan käytetä. Jäljelle luetteloon jää se, millä on väliä — sisäänrakennettu kortti ja USB-tikut.

**Mitä painike ei tee.** Se ei asenna ajuria, ei nimeä sovitinta uudelleen eikä koske BLE-liittämiseen.
**Palvelu** ottaa valitun sovittimen käyttöön vasta, kun **tallennat** asetukset (se sitoo
`--if-guid`-valinnalla, katso §8).

**Varmennuksen tila.** Järjestys on testattu simuloitua `netsh`-komentoa vastaan
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): järjestys, muiden sovittimien siivous,
korvaaminen ja varmennusvaiheet. Mitattu todellisessa kokoonpanossa (2026-12-05, kolme langatonta
sovitinta): sitomisen jälkeen kamera 1 (`WLAN 3`) kantaa täsmälleen profiilia `Luna Ultra XXXXXX.OSC`,
kamera 2 (`WLAN 4`) täsmälleen profiilia `Luna Ultra 9SVKRS.OSC`, eikä internet-kortissa (`WLAN 2`)
ole **yhtään** Luna-profiilia; molemmat palvelut ilmoittavat sen jälkeen `connected=True` 30 fps:llä.
Mittaamatta jää tapaus "vaihda kortti ja sido heti" — siinä **järjestys** on todistettu, mutta
Windowsin käyttäytyminen tuotaessa **juuri liitettyyn** USB-sovittimeen ei.

## 22. Tallenteiden hakeminen kameran muistikortilta

Pääikkunan otsikon **Tallenteet…**-painike (**Asetukset**-painikkeen vieressä) avaa
leikeselaimen: videot, jotka ovat kortilla **kameran sisällä** — katsele niitä ja vedä ne
tietokoneelle korttia poistamatta.

| Sarake | Lähde |
|---|---|
| `Tiedosto` | `GET_FILE_LIST` (cmd 13) — **yksi** rivi tallennetta kohti, vaikka kortilla on kaksi tiedostoa (katso alla) |
| `Tallennettu` | `GET_FILEINFO_LIST` (cmd 38); jos kamera pysyy vaiti, otetaan kameran **tiedostonimestä** — merkitty `(from the file name)` |
| `Kesto` | vain cmd 38 — muuten `–`, ei koskaan arvattu |
| `Koko` | kameran tiedostopalvelun otsikkovastaus, täydennetään sen jälkeen, kun luettelo on näytetty |

**Luettelo tulee palvelun kautta; lataus menee suoraan kameralle.** Kamera sallii
täsmälleen **yhden** ohjausasiakkaan: jos selain yhdistäisi toisen kerran, kamera pudottaisi
käynnissä olevan live-istunnon (mitattu 2026-12-06 — kuva kuoli). Siksi luettelon hakee
**palvelu** omassa istunnossaan (cmd 13/38 ohjauskanavan kautta); vain itse tiedostot menevät
suoraan kameralle, sen HTTP-tiedostopalvelun kautta (`192.168.42.1`). Tämä palvelu tukee myös
tavuvälejä (Range).

**Kaksi tiedostoa, yksi tallenne.** Jokaisen tallenteen viereen kamera tallentaa
`VID_*.mp4` ja sen matalan resoluution kopion `LRV_*.lrv` (puhelinsovelluksen
esikatselumateriaali) — molemmissa sama aikaleima. Selain yhdistää ne **yhdeksi** riviksi;
todellinen tiedosto `VID_*.mp4` on se, mikä näytetään ja ladataan.

**Miksi koko tarvitsee koukun.** `HEAD`-pyyntöön vastataan `405 Not Allowed`
(nginx 1.24.0) — pelkkä otsikoihin perustuva kokokysely ei ole siellä mahdollinen. Siksi lähetetään
pyyntö **yhdestä** tavusta (`Range: bytes=0-0`); kamera vastaa `206 Partial Content`
ja `Content-Range: bytes 0-0/<kokonaiskoko>`. Runkoa ei koskaan lueta — vain otsikot kulkevat
langan yli. Koot haetaan **sen jälkeen**, kun luettelo on esillä (kuusi kerrallaan), joten
kamera, joka ei ilmoita pituutta, ei pidättele luetteloa; ilman vastausta koko jää arvoon `tuntematon`.

**Lataaminen.** Valitse kohdekansio (oletus: käyttäjän Videos-kansio) ja sitten **Lataa kaikki…**
tai **Lataa valitut…**. Kun mitään ei ole valittu, **Lataa valitut…** lataa kaiken. Tiedostot
tallennetaan **yksi toisensa jälkeen** — kameran pitäisi jatkaa suoratoistoa kirjoittamisen aikana:

- Tiedosto kirjoitetaan ensin muotoon `<target>.part` ja nimetään uudelleen vasta viimeisen tavun
  jälkeen. Keskeytys (kamera poissa) jättää siksi selvästi **keskeneräisen** `.part`-tiedoston eikä
  koskaan puolikasta MP4:tä, joka näyttää valmiilta. **Peruuta** tekee juuri tuon — `.part` jää
  todisteeksi.
- Jo varattu nimi saa peräänsä ` (1)`: lataus ei koskaan kirjoita olemassa olevan tallenteen päälle.
- Jokaisesta tiedostosta ilmoitetaan erikseen, ei koskaan eränä: luettelon keskellä epäonnistuva
  tiedosto ei mene läpi onnistuneena. Lopussa rivillä lukee `x of y saved to <folder>` sekä
  epäonnistumisten määrä.

**Kortilla ei muuteta mitään.** Täällä ei ole poistoa, ei uudelleennimeämistä eikä ylikirjoitusta —
vain lukemista ja lataamista.

**Varmennuksen tila.** Mitattu todellista kameraa vastaan (2026-12-06, kamera 1, oikea kortti, jolla
39 tallennetta): `cmd 13` palauttaa 78 merkintää (`VID_*.mp4` + `LRV_*.lrv` tallennetta kohti),
`cmd 38` pysyy vaiti — siksi päivämäärä tulee tiedostonimistä ja **kesto** jää avoimeksi. Lataus
samaa polkua pitkin tehtiin livenä: **53.4 MB**, tavutarkasti se koko, jonka kamera ilmoitti kohdassa
`Content-Range`. Katettu yksikkötesteillä (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: ryhmittely, nimen muodostus, nimien törmäys, `.part`-kulku) ja
`LunaBridge.Probe`-kytkimillä `--filelist`, `--filesize`, `--download`.

**Mitä tarkoituksella yhä puuttuu.** Laajennusputken **pikkukuvat** **eivät** ole
toteutettu — luettelo näyttää nimen, päivämäärän, keston ja koon, ei still-kuvaa. Ja niin kauan kuin
kamera ei vastaa komentoon cmd 38, `Kesto`-sarake pysyy tyhjänä; se on kameran ominaisuus, ei puute.

---

## 23. Edestakaisliike ja seurannan poikkeama

Kaksi kuvaan liittyvää palaa, jotka kuuluvat yhteen: kameran pitäisi **liikkua itsestään** (panoroida
edestakaisin kahden asennon välillä) — ja kun se seuraa henkilöä, tämän henkilön pitäisi istua
**ei aivan keskellä** vaan hyvin sommiteltuna kuvassa. Molemmat sijaitsevat pääikkunan
**Kamera**-välilehdellä (Avustaja-asettelussa kohdassa *Lisää*).

### Edestakaisliike ("sujuva edestakaisliike")

Kaksi tallennettua asentoa, edestakaisin niiden välillä — hitaasti ja tasaisesti, ei hyppyinä.
Päätepisteet ovat **esiasetuspaikkoja**: valitse *mistä* ja *mihin* (1–6) sekä `speed` asteina
sekunnissa ja `dwell per end` sekunteina. **Aloita ajo** aloittaa, **Pysäytä ajo** lopettaa sen.

| Kenttä | Alue | Oletus |
|---|---|---|
| Nopeus | 0.5 … 60 °/s (sen alle se seisoo paikallaan, sen yli se on hyppy) | 6 |
| Pysähdys päissä | 0 … 3600 s | 3 |

**Miksi se ei nyi.** Edestakaisliike ohjaa kameran **virtuaalitikkua** (`cmd 226 MOVE` `VirtualRC`-hyötykuormalla,
vapautetaan tyhjällä `VirtualRC`:llä) sen sijaan, että ketjuttaisi kohdekulmia. Kohdeketju aloittaa
jokaiselle yksittäiselle askeleelle tuoreen ramp-in/ramp-out-vaiheen ja näyttää askelmoottorilta;
tikun työntö on **nopeus**komento, ja pää kulkee sujuvasti, kunnes se vapautetaan. Vaihtosuhde
mitattiin laitteella (2026-12-07): tikku 10 → **0.68 °/s**, tikku 30 → **2.05 °/s**, tikku 60 →
**4.13 °/s**, eli lineaarinen **0.0688 °/s tikkua kohti**. Jos kamera hylkää ajokomennon,
loki kertoo sen (`Ajo: kamera hylkäsi ajokomennon (<reason>) — ajo jatkuu, mutta ei sujuvasti.`) sen sijaan, että esittäisi edestakaisliikkeen olevan sujuvaa.

**Pidätä taistelemisen sijaan.** Mikä tahansa pään käsin tehty siirto — **keskitys**, esiasetuksen
haku, veto akseliliukusäätimestä — **pidättää** edestakaisliikkeen sen sijaan, että kaksi paikkaa
säätäisi toisiaan vastaan. Sama tapahtuu heti, kun **syvä seuranta** kytkeytyy päälle: päätä
tarvitaan silloin. Molemmissa tapauksissa tilarivi kertoo, *miksi* se pidätettiin ("käsin tehty
siirto", "seuranta käynnissä"). Yksi napsautus **Pysäytä ajo** -painikkeeseen jatkaa samasta kohdasta,
toinen lopettaa sen lopullisesti.

**Mikä ei toimi.** Kun edestakaisliike on käynnissä, päätepisteet, nopeus ja pysähdys ovat
**lukittuja** (niiden muuttaminen kesken ajon taivuttaisi käynnissä olevaa säätösilmukkaa
puolivälistä). *Mistä* ja *mihin* eivät saa olla sama kohta, ja tyhjästä paikasta ilmoitetaan sen
sijaan, että siihen ajettaisiin hiljaa. Edestakaisliike kuuluu **kameralle** — sen asetus on
tiedostossa `settings.json` palvelun kanavanimen alla, ja kanavan vaihto ottaa sen käyttöön
(ja pidättää käynnissä olevan edestakaisliikkeen).

### Seurannan poikkeama (sommittelu syvän seurannan aikana)

Syvä seuranta keskittää seuratun henkilön itse. Kolmannessäännön vuoksi henkilön pitäisi kuitenkin
seisoa **keskikohdan vieressä**. **Pidä henkilö tässä kohdassa** -valintaruutu kytkee tämän päälle,
`X`- (oikea/vasen) ja `Y`- (ylös/alas) liukusäätimet asettavat kohdan, ja **Kiinteät sijainnit**
tarjoaa samat yhdeksän kohtaa kuin Insta360-sovellus.

**Kohta asetetaan kerran; kamera pitää sen itse.** Muutos lähettää `cmd 244 SET_PRESET_COMPOSITION`
**kerran** — komento kantaa **pistettä**, jossa henkilön keskipisteen pitäisi istua (kuvan osuus, katso
alla), yhdessä sovelluksen **merkin** geometrian kanssa (`0.0591 × 0.1051`); siitä lähtien kameran oma
säätösilmukka hoitaa seuraamisen. Tietokoneessa ei ole enää suljettua silmukkaa: aiempi koontiversio
lähetti pieniä kulma-askeleita 250 ms:n tahdissa, ja ne tahdit luettiin kamerassa sen oman säätimen
tuoreeksi aloitukseksi ja saivat kuvan nykimään. Kamera ei koskaan ilmoita sommittelua takaisin (ei
ole `8318`-viestiä), joten käyttöliittymä tarkkailee itse `0x85`-seurantalaatikkoa nähdäkseen,
laskeutuiko kohta todella.

**Poikkeama on kuvan osuuksina, ei asteina.** `X = 0.15` tarkoittaa "oikealle 0.15 kuvan
leveydestä" — ja se pysyy samana sommitteluna riippumatta siitä, oletko laajakulmalla vai 22×
teleobjektiivilla; asteina sama arvo olisi täysin erilainen kuva zoomattuna. Liukusäätimet
käyvät välillä ±0.45 (arvolla 0.45 henkilö istuu melkein reunassa) ja oletusarvo on 0.
**Kiinteät sijainnit** asettaa liukusäätimet johonkin yhdeksästä kohdasta; se lähetetään sitten
täsmälleen saman laskennan kautta kuin vapaa hienosäätö.

| Kiinteä sijainti | x | y |
|---|---|---|
| Vasen | 0.267 | 0.447 |
| Keskikohta | 0.470 | 0.447 |
| Oikea | 0.674 | 0.447 |
| Ylävasen | 0.267 | 0.224 |
| Ylhäällä | 0.470 | 0.224 |
| Yläoikea | 0.674 | 0.224 |
| Alavasen | 0.267 | 0.671 |
| Alhaalla | 0.470 | 0.671 |
| Alaoikea | 0.674 | 0.671 |

(x oikealle, y alaspäin; nämä ovat sovelluksen yhdeksän ruudukkopistettä kuvan osuuksina.)

**Tilarivi** lohkon alla kertoo, missä kohta on:

| Rivi | Merkitys |
|---|---|
| `Siirto pois.` | valintaruutu ei ole valittu. |
| `Ei siirtoa — kamera keskittää itsestään.` | päällä, mutta X ja Y ovat 0. |
| `Odotetaan syvää seurantaa (laatikon on oltava näkyvissä).` | päällä, mutta seurantalaatikkoa ei vielä ole. |
| `Kohtaa asetetaan …` | komento on matkalla. |
| `Pidetään <spot> — kamera on rajannut uudelleen (asetettu <n>×).` | seurantalaatikko siirtyi kohdalle. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | lähetetty, mutta laatikko ei ole (vielä) liikkunut. |
| `Kamera ei vahvistanut kohtaa — yritetään pian uudelleen (ei silmukan tahtiin, jotta kuva pysyy vakaana).` | epäonnistunut asetus yritetään uudelleen kasvavin tauoin (0,6 s, sitten jopa 4 s), ei silmukan tahdissa. |

**Mitattu laitteella (2026-12-07).** Kun tavoite oli `x 0.267 / y 0.447`, kohdelaatikko siirtyi
arvosta `0.400 / 0.191` arvoon `0.149 / 0.111` ja asettui keskikohta arvossa `0.295 / 0.454` — pyydetty
kohta, sadasosan tarkkuudella kuvasta. Ylärivi (`y 0.223`) leikkaantuu vasten kuvan reunaa, kun
henkilölaatikko on korkea: merkki ei yllä siihen ja kamera kiinnittää sen yläreunaan — se on kameran
omaa käyttäytymistä, ei vika asiakasohjelmassa, ja sen sovellus näyttää samoin. Koska kamera ei koskaan
ilmoita sommittelua takaisin (ei `8318`), "hyväksytty" ei ole "pysyy", minkä vuoksi käyttöliittymä
tarkkailee itse seurantalaatikkoa ja kirjoittaa "on rajannut uudelleen" tai "ei ole vielä näkyvästi
rajannut uudelleen". Eikä vasen reuna ole kohta: komento haluaa **keskipisteen** — henkilön koon
lähettäminen merkin sijaan saa komennon näyttämään siltä, ettei se tee mitään.

### Paikallisen ohjausrajapinnan kautta

`POST /api/patrol/start`, `/api/patrol/stop` ja `/api/patrol/toggle` vaihtavat edestakaisliikkeen
tilaa (§19). Kohdassa `GET /api/status` niiden tila näkyy kenttinä **`Patrol`** ("Edestakaisliike
paikka 1 ↔ paikka 3 …", puuttuu, kun edestakaisliike on pois) ja **`TrackingOffset`** ("X +0.15 / Y 0",
puuttuu ilman käynnissä olevaa poikkeamaa) — näin valvomo voi erottaa "pois" ja "palvelu ei tunne
tätä kenttää".

### Varmennuksen tila

Molemmat on katettu **yksikkötesteillä** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): edestakaisliikkeen suoruus ja ajoitus, kääntyminen ja pysähtyminen,
pakotettu tauko sekä poikkeaman kohdan laskenta ja tilasiirtymät.

**Mitattu laitteella (2026-12-07).** Edestakaisliikkeen tikun vaihtosuhde on lineaarinen
**0.0688 °/s tikkua kohti** (tikku 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), ja poikkeama mitattiin
todellista henkilöä vastaan: kun tavoite oli `x 0.267 / y 0.447`, laatikko asettui keskikohta arvossa
`0.295 / 0.454`. Avoimeksi jää, että nämä ovat yksittäisiä mittauksia — pitääkö sama paikkansa
jokaisessa rajauksessa ja jokaisen henkilön kohdalla, on seuraava mittausvaihe, ei valmis tulos.

---

## 24. Pikatoisto tietokoneella

Kameran viimeiset sekunnit ovat palvelun muistissa ja ne voi kirjoittaa levylle leikkeenä napin
painalluksella — koskematta kameraan ja keskeyttämättä tallennusta.

### Käyttöönotto

Puskuri on **oletusarvoisesti pois** (se vie muistia; se, joka ei tarvitse sitä, ei saa joutua
maksamaan siitä). Palvelu ottaa sen käyttöön kahdella kytkimellä:

| Kytkin | Merkitys |
|---|---|
| `--replay-seconds <n>` | ikkunan pituus sekunteina; `0` (oletus) tarkoittaa **pois** |
| `--replay-dir <folder>` | kohdekansio; oletus on `Clips` palvelun exe-tiedoston vieressä |

Puskuroidaan **koodattua** kuvadataa (HEVC), ei purettuja kehyksiä: 30 sekuntia on muutama
megatavu useiden gigatavujen sijaan. Tallennus vain paketoi uudelleen, se **ei koodaa uudelleen** —
leike on bitti bitiltä sitä, mitä kamera toimitti.

### Tallentaminen

Kolme tapaa tehdä sama asia:

* Sovelluksen *Tallennus*-lohkossa oleva **Tallenna replay** -painike (näkyvissä heti, kun palvelu
  toimii puskurin kanssa; ilman puskuria lohkoa ei näytetä lainkaan).
* Pikanäppäin **`Ctrl+Shift+R`** (`Ctrl+R` yksin vaihtaa edelleen tallennuksen tilaa).
* `POST /api/replay/save` paikallisen ohjausrajapinnan kautta (§19) — esim. Stream Deckistä tai Companionista.

Leike alkaa aina **avainkehyksestä**, joten se on purettavissa ensimmäisestä kehyksestään. Tiedostonimi
kantaa tallennushetken (`Replay_2026-12-06_11-04-33.mp4`) — juuri sitä ihmiset tarkoittavat
sanoessaan "äsken". Puskuria **ei** tyhjennetä tallennettaessa: kaksi pikatoistoa peräkkäin on normaali
temppu, eikä toinen saa jäädä tyhjäksi.

Painikkeen alla sovellus näyttää, kuinka paljon on parhaillaan puskuroituna (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), viimeksi kirjoitetun leikkeen polun — tai syyn, miksi viimeisin yritys epäonnistui (esim.
"puskuri on tyhjä", heti käynnistyksen jälkeen).

### Varmennuksen tila

Puskuri ja uudelleenpaketointi on katettu **yksikkötesteillä** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
ikkuna ja tavukatto, leikkaus avainkehyksen kohdalta, lyhyempi pyyntö ja leike ilman avainkehystä (se
merkitään sellaiseksi). Yksi testi ajaa uudelleenpaketoinnin **oikealla ffmpeg:llä** testitiedoston yli ja
tarkistaa tiedoston takaisin (ffprobe ilmoittaa HEVC 1280×720, täysi purkuajo menee läpi).

**Yhtään pikatoistoa ei ole vielä laukaistu todellista kameraa vastaan** — se on seuraava mittausvaihe.

---

## 25. Käyttöliittymä, värimaailma ja palautus

### Kolme asettelua

Asiakasohjelman voi järjestää uudelleen otsikon **Ulkoasu**-kohdasta — **Avustaja**, **Cockpit** ja
**Studio**. Kaikki kolme kutsuvat **samoja toimintoja**; vain asettelu eroaa, ja valinta muistetaan.

| Asettelu | Mitä se näyttää |
|---|---|
| **Avustaja** | kolme yleisintä toimintoa etualalla — **Aloita tallennus** (alaotsikko *kameran kortille*, tai **Lopeta tallennus**, *käynnissä — lopeta tästä*), **Tallenna viimeiset sekunnit** (*pikatoisto live-kuvasta*) ja **Kohdista pää** (*keskitä, herätä tai hae esiasetus*). Tilarivi seuraa kameraa (`Tarkistetaan kameraa …`, `Kamera <name> on valmis — kuva pyörii <n> fps.`, `Kamera <name> on yhdistetty — kuva on vielä tulossa.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Kaikki muu on laajentimen **Lisää — pää, esiasetukset, kuvapolku, yhteys, diagnostiikka** alla. |
| **Cockpit** | koko taulu — sisältö välilehtien **Kamera**, **Kuva**, **Diagnostiikka** ja **Loki** takana. Tämä on §5:n kuvaama asettelu. |
| **Studio** | ohjaus vasemmalla, suuri live-esikatselu oikealla. |

### Värimaailma

**Värimaailma**-kytkin on otsikossa (työkaluvihje `Vaihda väriteema (nykyinen: …)`) ja
kierrättää **Sama kuin Windows**, **Vaalea** ja **Tumma**. Tummassa maailmassa Windowsin
**otsikkopalkit** maalataan ikkunan mukana — muuten kirkas raita istuisi tumman ikkunan yllä. Teema
otetaan käyttöön ennen ensimmäisen ikkunan piirtämistä, joten mikään ei välähdä valkoisena
käynnistyksessä.

### Ikkunakohtainen palautus

Jokaisessa asetusikkunassa on **Palauta**-painike. Se palauttaa **kyseisen ikkunan kentät**
oletusarvoihinsa — ei mitään muuta. Se kysyy ensin: *"Palautetaanko kaikki tämän ikkunan kentät
oletusarvoihin? Liittäminen kameraan säilyy."* Kamerakytkentä **säilyy** (Wi-Fi-avain, liitetty
kamera, valittu sovitin), ja **mitään ei kirjoiteta ennen kuin painat Tallenna** — lokissa lukee
silloin *"Kentät palautettu oletusarvoihin — ei vielä tallennettu."* Vahingossa tehty palautus
voidaan vielä heittää pois sulkemalla ikkuna tallentamatta.

Pääikkunasta katso §5; edestakaisliikkeestä ja seurannan sommittelusta katso §23.

---

LunaBridge on itsenäinen projekti, joka ei ole sidoksissa Insta360:een (Arashi Vision Inc.).
"Insta360" ja "Luna" ovat Arashi Vision Inc:n tavaramerkkejä, joita käytetään tässä vain
tunnistamiseen. Lisenssi: Apache-2.0.
