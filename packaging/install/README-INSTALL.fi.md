# LunaBridge — Asentaminen Windows-tietokoneeseen

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [**Suomi**](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge tekee **Insta360 Luna Ultra** -kamerasta tavallisen Windows-kameran. Tietokone
hakee suorakuvan kameralta Wi-Fi:n kautta, purkaa sen GPU:lla ja
julkaisee sen **kahteen** paikkaan:

| Kameran polku | Nimi sovelluksissa | tarkoitettu |
|---|---|---|
| **Media Foundation** (nykyaikainen virtuaalikamera) | `LunaBridge (Windows Virtual Camera)` | Teams, Kamera-sovellus, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, vanhemmat Win32-sovellukset |

Molemmat näyttävät saman kuvan. Valitse se, jonka sovelluksesi tarjoaa.

---

## 1. Vaatimukset

* Windows 10 **2004 tai uudempi** (kokoonpano 19041) tai Windows 11 — vanhemmissa
  kokoonpanoissa ei ole virtuaalista Media Foundation -kameraa
* 64-bittinen tietokone, ~1 Gt vapaata asemalla C:\
* Järjestelmänvalvojan oikeudet **vain asennusta varten** (Windows-palvelu + COM-rekisteröinti)
* Kamera päällä, tietokone yhdistetty kameran **omaan Wi-Fi-verkkoon** (`Luna Ultra … OSC`)
* .NETiä ei tarvita — sovellukset sisältävät oman runtime-ympäristönsä

> **Windows varoittaa käynnistyksessä:** tiedostoja ei ole allekirjoitettu (ei
> koodiallekirjoitussertifikaattia). SmartScreen ilmoittaa ”tuntematon julkaisija” — ”Lisätietoja” →
> ”Suorita joka tapauksessa”. Tämä on odotettua.

## 2. Asennus

1. Pura ZIP **pysyvään** kansioon, esim. `C:\Temp\LunaBridge-<Version>`
   (asentaminen suoraan ZIPistä toimii, mutta silloin asennuksen poiston tiedot
   osoittavat temp-kansioon).
2. Kaksoisnapsauta **`Install.cmd`** → vahvista UAC-kysely.
3. Odota, kunnes se on valmis (`=== installation succeeded ===`). Loki kirjoitetaan
   tiedostoon `C:\ProgramData\LunaBridge\install.log`.

Mitä asennusohjelma tekee:

| Vaihe | Kohde |
|---|---|
| Kopioi | `C:\ProgramData\LunaBridge` (`app\` palvelu, `client\` käyttöliittymä, `bin\ffmpeg.exe`, suodatin, MF-DLL) |
| Rekisteröi | Media Foundation -kamera + DirectShow-suodatin, konekohtaisesti avaimessa `HKLM\SOFTWARE\Classes\CLSID` |
| Palvelu | Windows-palvelu `LunaBridge`, automaattinen käynnistys, uudelleenkäynnistys kaatumisen jälkeen, loki `service.log` |
| Pikakuvakkeet | Käynnistä-valikko + työpöytä → `LunaBridge-Client` |
| Merkintä | ”Sovellukset ja toiminnot”, poistettavissa Windowsin asetuksista |

Kameran IP muu kuin `192.168.42.1`? Silloin komentokehotteessa:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Kaikki viestit noudattavat Windowsin näyttökieltä. Pakota se valitsimella
`-Language de` tai `-Language en`. Sama tarkistukselle:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Kuvanlaatu (valinnainen)

Oletuksena palvelu toimittaa **720p ilman suodattimia** — täsmälleen sama kuva kuin ennen. Jos
haluat enemmän, voit antaa sen asennuksen yhteydessä (tämä asettaa vain palvelun kuvanlaatuliput):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Valitsimet: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Päivitys ilman näitä valitsimia säilyttää olemassa olevan asetuksen.** Sen
muuttaminen myöhemmin onnistuu milloin tahansa asiakasohjelmassa kohdasta **Palvelut ja yhteys → Palvelun kuvanlaatu** (sama
`Set-LunaBridgeQuality.ps1`-komentosarja, yksi UAC-kysely, palvelu käynnistyy uudelleen). Lisätiedot: ohjekirja §18.

### Toinen kamera (valinnainen)

Jokainen kamera tarvitsee **oman Wi-Fi-sovittimensa** — Windows ei voi olla samanaikaisesti koti-/toimistoverkossa
ja kameran verkossa saman sovittimen kautta. Se, joka liittää kameran tietokoneen
ainoan Wi-Fi-sovittimen kautta, menettää kyseisen sovittimen internet-yhteyden.

1. Liitä toinen Wi-Fi-sovitin toisen kameran verkkoon (`Luna Ultra … OSC`).
2. Suorita **`Zweite-Kamera.cmd`** tästä kansiosta (yksi UAC-kysely). Se kysyy sovittimen indeksin
   — Enter ottaa 46. Asiakasohjelma näyttää indeksin rivillä **Wi-Fi-sovitin**, tai suorita
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 näkyy nimellä **`LunaBridge 2 Virtual Camera`** (DirectShow) tai `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Valitse kamera asiakasohjelman yläosasta —
   rivillä **Wi-Fi-sovitin** näkyy silloin *kyseisen* kameran verkko (`WLAN 4 (ifIndex 46)`).

Lisäksi asiakasohjelmassa: **Ohje** (pikaopas sovelluksen sisällä sekä paketin PDF:t — toimii
ilman internetiä eli myös kameran Wi-Fi-verkossa), **Vie lokit (ZIP)** tukitapauksia varten (loki,
asetukset, molempien kameroiden tila, sovittimen/verkon tiedot, palvelun lokit), **Tarkista päivitykset
käynnistyksen yhteydessä** ja *Tarkista nyt*, sekä **Poista asennus** palvelulle ja virtuaalikameralle.

## 3. Kameran yhdistäminen

1. Kytke kamera päälle (sen OSC-Wi-Fi käynnistyy vasta silloin). Yhdistä tietokone Wi-Fi-verkkoon
   `Luna Ultra … OSC` **kerran manuaalisesti** — silloin Windows luo profiilin, ja vain olemassa
   olevaa profiilia palvelu voi myöhemmin käyttää.
2. Käynnistä **`LunaBridge-Client`** (työpöydän pikakuvake). **Palvelu liittyy tallennettuun kameran Wi-Fi-verkkoon
   itsestään käynnistyksessä** ja kirjoittaa tuloksen lokiin, esim.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Jos se
   epäonnistuu, lokissa on varoitus ja selkokielinen vihje, esim.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` tai
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (palvelun viestit ovat saksaksi).
3. Jos yhteys **katkeaa myöhemmin**, paina asiakasohjelmassa **`Yhdistä Wi-Fi`** — ilman Windowsin Wi-Fi-
   asetuksia. Tämä edellyttää edelleen verkkoa, joka on **liitetty kerran manuaalisesti**. Mitään ei kuitenkaan
   tarvitse painaa: **niin kauan kuin kuvaa ei saavu, palvelu toistaa liittymisen joka
   minuutti** (kytke se pois valitsimella `--wlan-retry-sec 0`). Voit siis kytkeä kameran päälle myöhemmin — palvelu
   hakee sen itsestään ja kirjaa lokiin
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Yläosan rivit näyttävät tilan: **Palvelu**, **Ohjauskanava**, **Kuva** (fps, ruudut),
   **Pään kulma**, **Wi-Fi-sovitin** (`WLAN 4 (ifIndex 46)`) ja **Kamera**. Niiden vieressä
   painikkeet **Yhdistä**, **Käynnistä/Pysäytä palvelu**, **Käynnistä kuva uudelleen / Pysäytä kuva**, kameran pään liukusäätimet ja
   **Ohje** (pikaopas sovelluksen sisällä sekä tämän paketin PDF:t).

## 4. Kameran valitseminen sovelluksessa

* **Teams / Kamera-sovellus / selain:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** lähde ”Video Capture Device” → `LunaBridge Virtual Camera`

Oletusarvot (säädettävissä DirectShow-ominaisuusvalintaikkunassa): kirkkaus 116,
kontrasti 128, värikylläisyys 128. Arvot sijaitsevat tiedostossa
`C:\ProgramData\LunaBridge\procamp.txt` ja säilyvät uudelleenkäynnistysten yli.

**OBS:ssä** on myös ”Configure Video”, jossa on muoto/nopeus — tarpeeton
LunaBridgelle: neuvottelu tuottaa aina NV12:n kameran koossa (joten muoto- ja nopeusvalikot
näyttävät 0 merkintää). Kuva saapuu asetettuna.

## 5. Tarkistus ja diagnostiikka

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Näyttää palvelun tilan, rekisteröinnit, tiedostot ja palvelun lokin viimeiset rivit.
Koko sisällön tarkistukseen SHA256 mukaan lukien:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Hyödyllisiä paikkoja, kun jokin on vialla:

* `C:\ProgramData\LunaBridge\install.log` — mitä asennusohjelma teki
* `C:\ProgramData\LunaBridge\service.log` — tila, yhteysyritykset, virheet
* Tapahtumienvalvonta → Windows-lokit → Järjestelmä → lähde `Service Control Manager`

**Eikö kamera näy?** Käynnistä palvelu uudelleen
(`Restart-Service LunaBridge` järjestelmänvalvojan komentokehotteessa) ja käynnistä
sovellus uudelleen. Teams/Chrome pitävät joskus virtuaalikameran lukittuna lopettamisen jälkeen.

## 6. Asennuksen poisto

`Uninstall.cmd` (vahvista järjestelmänvalvojan oikeudet) tai Windowsin asetukset → Sovellukset → ”LunaBridge”.
Poistaa palvelun, molemmat rekisteröinnit ja pikakuvakkeet.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Lokit, `procamp.txt` ja asetukset säilyvät oletuksena — kätevää, jos haluat vain
asentaa uudelleen.

## 7. Tämän version tunnetut rajoitukset

* Ei koodiallekirjoitusta → SmartScreen-varoitus asennusohjelmalle, ja sovellukset listaavat
  kameran tuntemattoman valmistajan alle.
* **Suoratoisto ja kameran näytön esikatselu samanaikaisesti** on yhä avoin projektitavoite
  (kameran Android-sovellus pystyy molempiin); Wi-Fi-tilassa LunaBridge vain
  suoratoistaa.
* Vain 64-bittinen Windows; virtuaalikamera vaatii Windows 10 2004+.
* **Kuvanlaatu** luetaan, kun **palvelu käynnistyy**: sen muuttaminen vaatii palvelun uudelleenkäynnistyksen
  (muutama sekunti ilman kuvaa). Skaalaus-/GPU-luvut ovat ffmpeg-mittauksia
  ehdokasputkista, ei renkaan läpi mitattuja; `vulkan` on toteutettu mutta mittaamaton
  NVIDIA-koneella.
* Yksi tietokone kameran istuntoa kohden: kun LunaBridge on käynnissä, puhelinsovelluksen ei pitäisi
  suoratoistaa samanaikaisesti.
