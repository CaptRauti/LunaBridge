# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [**Polski**](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Wybierz jeden z sześciu wbudowanych stylów lub zaimportuj plik .cube. Ustaw intensywność (0–100 %) i zastosuj styl do obrazu z kamery wirtualnej i sygnału NDI.

**Twoja Insta360 Luna Ultra jako zwykła kamera Windows — przez Wi-Fi, bez karty przechwytującej, bez HDMI, bez
telefonu w łańcuchu.** Obraz *i* sterowanie jednocześnie na PC, w oprogramowaniu, którego już
używasz: gimbal, zoom z wyborem obiektywu, ekspozycja, balans bieli, nagrywanie, deep tracking, podgląd na żywo.

> Niezależny projekt. Niepowiązany z Insta360
> (Arashi Vision Inc.), niepopierany ani niewspierany przez nią. „Insta360" i „Luna" to znaki towarowe Arashi Vision Inc.,
> użyte tu wyłącznie w celach identyfikacyjnych. Nie używa się żadnego SDK Insta360.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge w Windows" width="640">
</p>

## Co ci to daje

**Twoja kamera w każdej aplikacji, której już używasz.** Obraz na żywo wychodzi jako kamera wirtualna
(Media Foundation i DirectShow) oraz jako źródło NDI — Teams, Zoom, OBS, aplikacja Kamera Windows,
Chrome/Edge, vMix. Bez karty przechwytującej, bez HDMI, bez telefonu.

**Pełne sterowanie z biurka.** Gimbal (obrót/pochylenie), pasek zoomu z wyborem obiektywu (szerokokątny 1–15×, tele
4.5–22.5×), okno teleobiektywu, ekspozycja i balans bieli, start/stop nagrywania oraz deep tracking — z
klienta, a nie z aplikacji kamery na telefonie.

**Stałe pozycje pod jednym przyciskiem.** Sześć presetów na kamerę (obrót, pochylenie, krok zoomu i obiektyw w jednym) na
`Ctrl+1` … `Ctrl+6`, plus lokalny punkt końcowy HTTP, którym może sterować Stream Deck lub Bitfocus Companion.

**Nagrywanie odbywa się w kamerze, nie na PC.** Start i stop z klienta; plik trafia na
własną kartę kamery z ustawieniami skonfigurowanymi w niej, a obraz na żywo działa dalej
(zmierzone: bez zmian ~30 fps).

**Ostatnie sekundy nie przepadają.** **Zapisz powtórkę** (`Ctrl+Shift+R`) zapisuje ostatnie sekundy z
pamięci na dysk — bez dotykania kamery i bez przerywania nagrywania.

**Śledzenie, które można zweryfikować — i punkt, który kamera utrzymuje sama.** Start/stop działa jak naciśnięcie
przycisku joysticka, a podgląd w aplikacji rysuje prostokąt śledzenia na czerwono. Podczas deep trackingu
śledzona osoba jest umieszczana na jednej z **dziewięciu stałych pozycji** aplikacji Insta360 — lub na dowolnym miejscu,
które wybierzesz **w ułamkach kadru** (`±0.45`) — a **kamera utrzymuje je tam własną pętlą
regulacji**. **Ruch wahadłowy** płynnie przejeżdża między dwiema zapisanymi pozycjami; ręczny ruch lub włączenie śledzenia
go wstrzymuje, ten sam przycisk wznawia.

**Akumulator, karta i temperatura na pierwszy rzut oka.** Wiersz stanu pokazuje to, co kamera rzeczywiście
zgłosiła — naładowanie, zasilanie sieciowe, wolne miejsce, pozostały czas nagrywania, temperaturę czujnika — lub „brak
raportu z kamery" zamiast wymyślonego 0 %, i zmienia kolor na pomarańczowy poniżej 15 % akumulatora, przy prawie pełnej
karcie lub rozgrzanym czujniku.

**Klipy z karty bez jej wyjmowania.** Przeglądarka nagrań (**Nagrania…**) wyświetla wideo z
karty pamięci kamery — datę, długość, rozmiar — i pobiera je przez własną usługę plików kamery
przez Wi-Fi. Nic na karcie nie jest ruszane: żadnego usuwania, żadnego nadpisywania.

**Ostrzejszy obraz tam, gdzie sam zdecydujesz.** Skalowanie w górę Lanczos, dekodowanie GPU, wyostrzanie i odszumianie
włączane jako profil na kamerę (Usługi i połączenie → Jakość obrazu). Kamera wysyła 720p przez
Wi-Fi; przeskalowanie tego raz, prawidłowo, zanim zobaczy to aplikacja, wygląda lepiej i kosztuje mniej CPU.

**Trzy układy — po jednym na każde zadanie.** *Asystent* stawia na pierwszym planie trzy rzeczy, które naprawdę robisz
(nagrywaj, zapisz ostatnie sekundy, wyceluj głowicę) i chowa wszystko inne pod *Więcej*; *Cockpit* to
pełna tablica z kartami kamera, obraz, diagnostyka i dziennik; *Studio* trzyma sterowanie po lewej,
a duży podgląd po prawej. **Schemat kolorów** (Jak w Windows, Jasny, Ciemny) jest zapamiętywany,
razem z ciemnymi paskami tytułu.

**Działa bez nadzoru.** Usługa przyłącza się do zapisanej sieci Wi-Fi kamery przy starcie i powtarza przyłączenie raz
na minutę, dopóki nie napłynie obraz; jeśli klatki zatrzymają się na minuty, odbudowuje sesję, a zaparkowana
głowica jest automatycznie budzona.

**Dwie kamery, dwie karty, dwa źródła.** Każda Luna Ultra dostaje własną kartę Wi-Fi i własną
usługę — dwie kamery wirtualne i dwa źródła NDI, przechwytywane niezależnie. Dwa ujęcia bez
przełącznika i bez drugiego PC.

**Darmowe i otwarte.** Apache-2.0, bez SDK Insta360, bez konta, bez telemetrii. Windows 10 2004+ lub
Windows 11, 64-bitowy, **bez instalacji .NET** — pakiet niesie własne środowisko uruchomieniowe. Wbudowana **Pomoc**
działa bez internetu (w końcu jesteś w sieci Wi-Fi kamery), a **Eksportuj dzienniki (ZIP)** zbiera
wszystko, czego potrzebuje zgłoszenie do wsparcia, do jednego pliku.

## Dlaczego warto to wspierać

Luna Ultra to świetna kamera, która poza tym rozmawia tylko z aplikacją Insta360 na telefonie — ten projekt
oddaje ją PC. Wszystko tutaj zostało zmierzone na prawdziwym sprzęcie, a nie zgadnięte: strumień został
rozłożony na części, polecenia zostały przetestowane na kamerze, a liczby w tym README to to, co
wróciło (patrz [Status](#status)). To projekt jednej osoby, nie stoi za nim żaden producent, i celowo
pozostaje niezależny.

Jeśli oszczędza ci kartę przechwytującą, drugą osobę przy głowicy albo zepsute ujęcie, możesz coś
oddać:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — link na stronie głównej tego repozytorium.
- **Daj gwiazdkę i powiedz innym.** Dla narzędzia takiego jak to gwiazdka jest reklamą.
- **Zgłaszaj, co się psuje, i jak działa twój zestaw.** ZIP z dziennikami i opis są lepsze niż domysł — zgłoszenia
  z innego sprzętu to jedyny sposób, by liczby tutaj pozostały uczciwe.

Wszystko techniczne — instalacja, protokół, architektura, pomiary — znajduje się poniżej.


## Pobieranie i instalacja

Windows 10 2004+ lub Windows 11, 64-bitowy. **Bez potrzeby instalacji .NET** — pakiet
niesie własne środowisko uruchomieniowe.

1. Pobierz `LunaBridge-<version>-win-x64.zip` z
   [najnowszego wydania](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Rozpakuj go do stałego folderu i uruchom **`Install.cmd`** (jeden monit UAC).
3. Przyłącz się do punktu dostępowego Wi-Fi kamery (`Luna Ultra … OSC`) i uruchom **LunaBridge Client** — albo naciśnij
   **Połącz Wi-Fi** w kliencie. Jeśli kamera jest już zapisanym profilem Wi-Fi, usługa
   przyłącza się do niej sama, gdy tylko się uruchomi, i zapisuje wynik w dzienniku.

> **Ważne: jedno połączenie Wi-Fi na kamerę.** LunaBridge wiąże się z **jedną** kartą Wi-Fi
> (`--if-index`) i utrzymuje swoje łącze z punktem dostępowym kamery na stałe. Użyj do tego
> **drugiej** karty (pendrive'a Wi-Fi USB) i pozostaw ją tylko kamerze. Kto sparuje
> kamerę przez jedyną kartę Wi-Fi PC, traci internet tej karty: Windows
> nie może być jednocześnie w twojej sieci domowej/biurowej i w sieci kamery na tej samej karcie.
> Patrz [Dwie kamery, dwie karty](#two-cameras-two-adapters).

Wybierz kamerę w swojej aplikacji:

| Odbiorca | Urządzenie |
| --- | --- |
| Teams, aplikacja Kamera, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, starsze aplikacje Win32 | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` dla kamery 2 (NDI; wymaga darmowego środowiska uruchomieniowego NDI, patrz [Wyjście NDI](#ndi-output)) |

W kliencie: **Eksportuj dzienniki (ZIP)** zbiera dziennik GUI, ustawienia, status obu
kamer, dane karty/sieci i dzienniki usługi do jednego pliku dla zgłoszeń do wsparcia.
**Sprawdzaj aktualizacje przy starcie** (plus *Sprawdź teraz*) pobiera nowe wydania z GitHub, a
**Odinstaluj** usuwa usługę i kamerę wirtualną. Opcja
**Ruszaj głowicą na żywo, gdy suwak jest przytrzymany** sprawia, że gimbal podąża za suwakiem bezpośrednio —
bez niej głowica porusza się dopiero, gdy puścisz suwak.

**Warto wiedzieć:** usługa przyłącza się do zapisanego profilu Wi-Fi kamery sama przy starcie i powtarza
przyłączenie raz na minutę, dopóki nie napłynie obraz — dzięki temu kamerę można włączyć długo po PC.
**Połącz Wi-Fi** w kliencie robi to samo na żądanie, a **Pomoc** otwiera sześcioetapowy przewodnik w
aplikacji; działa w sieci Wi-Fi kamery, gdzie nie ma internetu.

Pliki binarne są niepodpisane, więc SmartScreen ostrzeże raz — to normalne.
Instrukcje krok po kroku, diagnostyka i odinstalowanie: [przewodnik instalacji (angielski)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Pełna instrukcja obsługi (od instalacji do odinstalowania, każde okno i komunikat):
[**User Manual (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
oba są dołączone do archiwum wydania i obok klienta w `help\`.

Samodzielne przebudowanie archiwum wydania:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Dwie kamery, dwie karty

Każda Luna Ultra dostaje **własną kartę Wi-Fi** i **własną usługę**. Obie kamery odpowiadają na
`192.168.42.1` — jedyne, co je odróżnia, to karta (`ifIndex`), do której
usługa jest przypisana.

1. Przyłącz pierwszą kamerę z pierwszą kartą, uruchom `Install.cmd` (kamera 1 → kamera wirtualna
   `LunaBridge Virtual Camera`).
2. Przyłącz drugą kamerę z drugą kartą, następnie uruchom
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **z podniesionymi uprawnieniami**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. W kliencie LunaBridge wybierz kamerę u góry: wiersz **Karta Wi-Fi** pokazuje, w której
   sieci *ta* kamera siedzi (`WLAN 4 (ifIndex 46)`), aby dwóch kamer nie można było pomylić.

Jeśli dwie kamery dzielą jedną kartę, parowanie się nie udaje albo łącze wideo się zrywa — każda kamera potrzebuje
własnego połączenia.

## Wyjście NDI

Każda usługa ogłasza także swój obraz jako **źródło NDI** w sieci — bez dodatkowego oprogramowania, bez
drugiego strumienia z kamery:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Prefiks nazwy komputera pochodzi ze środowiska uruchomieniowego NDI, nie z LunaBridge. Wymaga darmowego środowiska
uruchomieniowego NDI (NDI 5 lub 6, ze strony ndi.video) na komputerze, na którym działa usługa; bez niego usługa działa
bez zmian, a wiersz **NDI:** w kliencie pokazuje `runtime not found` — przycisk **Pobierz środowisko NDI**
obok tego wiersza otwiera oficjalną stronę. Gdy nie jest podłączony żaden odbiornik,
usługa nie kopiuje żadnej klatki i nic nie wysyła — pierścień jest odczytywany dopiero, gdy połączy się odbiornik.
`--no-ndi` wyłącza wyjście, `--ndi-name` zmienia jego nazwę (instalator: `-NoNdi`, `-NdiName`). Szczegóły:
sekcja 17 instrukcji. Odbiorniki NDI muszą szukać w zwykłej sieci LAN/WLAN — nie wewnątrz własnej
izolowanej podsieci AP kamery `192.168.42.0/24`.

## Jakość obrazu (skalowanie w górę, dekodowanie GPU, wyostrzanie)

Konstrukcja, pomiary i to, co pominięto: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera wysyła 720p przez Wi-Fi; usługa dekoduje HEVC i zapisuje klatki NV12 do współdzielonego
pierścienia, który odczytuje kamera wirtualna i NDI. **Jak** to się dzieje, jest ustawieniem usługi, a nie
stałą ścieżką kodu:

| Przełącznik usługi | Wartości | Domyślnie |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= stare zachowanie) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | publikowana geometria (pierścień, kamera wirtualna, NDI) | `1280` / `720` |

**Uwaga praktyczna do `--hwdec cuda`:** przy dekodowaniu sprzętowym zdekodowane klatki są kopiowane z powrotem z
VRAM do pamięci RAM systemu (`hwdownload`), zanim dotrą do współdzielonego pierścienia `LunaBridgeFrames` i NDI. Na
słabym iGPU dwie kamery działające z `--hwdec` oznaczają, że ten odczyt odbywa się dwukrotnie przez tę samą magistralę PCIe — dla
720p30 czyste dekodowanie CPU (`off`) może dać mniejsze obciążenie magistrali i stabilniejsze liczby klatek niż `--hwdec`.

Wszystko dzieje się wewnątrz procesu potomnego ffmpeg (łańcuch `-vf` i opcje hwaccel). Żadnej nowej
natywnej zależności, żadnej pamięci GPU w pierścieniu: ffmpeg nadal zapisuje dokładnie jedną klatkę NV12 o
docelowym rozmiarze do `pipe:1`.

**Ustawienia domyślne odtwarzają stare zachowanie co do bajtu.** Test jednostkowy porównuje pełną
listę argumentów `VideoPipelineOptions.Default` z poprzednią zakodowaną na sztywno, więc „nic nie
wybrano" nie może po cichu zmienić obrazu.

### Co to daje (zmierzone na maszynie deweloperskiej, HEVC 720p → 1080p, czas CPU na klatkę)

| Ścieżka | CPU/klatkę |
|---|---|
| przekazanie 720p (bez skalowania) | ~1.2 ms |
| CPU `scale` bilinear *(stara ścieżka)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| Dekodowanie NVDEC + `scale_cuda` | 0.53 ms |
| dekodowanie programowe + CPU lanczos | 8.5 ms |

Dwie szczere uwagi. Skalowanie w górę nie wymyśla detali — źródło pozostaje 720p, a zysk to *jeden* dobry
krok skalowania z Lanczos zamiast drugiego, taniego wewnątrz Teams lub OBS, plus wyostrzanie CAS
przeciw miękkości, którą pozostawia kompresja Wi-Fi. A wyjście 1440p/2160p czyni obraz
większym, nie lepszym.

### Przełączanie

* **W kliencie:** *Usługi i połączenie → Jakość obrazu usługi*, wybierz profil, **Zastosuj**. Przycisk
  wywołuje `Set-LunaBridgeQuality.ps1`, który przepisuje tylko flagi jakości w rejestracji
  usługi (`sc.exe config`) i restartuje usługę. Rejestracja kamery wirtualnej nigdy
  nie jest ruszana — odtworzenie jej pozostawiłoby zduplikowane wpisy w Teams i Zoom. Karta stanu
  pokazuje pod **Jakość obrazu:** to, co zgłasza usługa; usługa zbyt stara, by znać to pole,
  nie zgłasza nic, a aplikacja mówi o tym, zamiast zgadywać.
* **W terminalu:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` usuwa wszystkie flagi, `-DryRun` tylko wypisuje, `-NoRestart` zapisuje bez restartowania.
* **Przy instalacji lub aktualizacji:** `Install-LunaBridge.ps1` przyjmuje te same przełączniki (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); aktualizacja
  bez nich zachowuje to, co usługa już miała.

Windows prosi o uprawnienia (UAC) do zmiany profilu, ponieważ rejestracja usługi znajduje się w
`HKLM\SYSTEM\CurrentControlSet\Services`. Profil też tam siedzi, więc przetrwa aktualizacje i
zniknie razem z usługą przy odinstalowaniu.

### Dlaczego kamera wirtualna podąża za tym

`--width/--height` bywał pułapką: pierścień i filtr DirectShow były zakodowane na sztywno na 1280x720, więc
większy pierścień oznaczał, że każda klatka była czytana jako przesunięty wycinek (ukośne schodki, obrazy-duchy, chroma
w płaszczyźnie luminancji = skala szarości). Zarówno filtr DirectShow, jak i źródło Media Foundation pobierają teraz
geometrię z **nagłówka pierścienia** i ogłaszają dokładnie to, co produkuje usługa, z fallbackiem
do 1280x720, gdy żaden pierścień nie działa.

## Dlaczego to jest możliwe

Kamera mówi własnym protokołem Bluetooth i Wi-Fi. To, co buduje ten projekt, to
**strona Windows**: usługa działająca w tle, która posiada łącze z kamerą, oraz urządzenie
kamery wirtualnej, które je konsumuje.

## Architektura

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

* **Usługa kontrolera** — producent. Posiada łącze radiowe, wykonuje uzgadnianie
  UCD2, demultipleksuje klatki mediów typu 1, dekoduje, zapisuje klatki do współdzielonego
  pierścienia w pamięci.
* **Filtr kamery wirtualnej** — cienki filtr źródłowy DirectShow rejestrowany przez
  `regsvr32`. Działa wewnątrz procesu aplikacji konsumującej i odczytuje klatki z
  pierścienia. To ten sam model, którego używa OBS Virtual Camera, i dlatego
  kamera pojawia się u każdego odbiorcy DirectShow.
* **Potok wideo** — krok dekodowania to proces potomny ffmpeg, konfigurowany przez
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Jego flagi są ustawieniami usługi
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); wartości domyślne to
  poprzedni zakodowany na sztywno potok, zweryfikowany testem jednostkowym. Klient przełącza je w
  *Usługi i połączenie → Jakość obrazu usługi* przez `Set-LunaBridgeQuality.ps1`.

**Sieć:** **dedykowana druga karta Wi-Fi** przyłącza się do punktu dostępowego kamery i
niesie trasę `192.168.42.0/24`, dzięki czemu główna karta zachowuje internet/LAN.

## Status

| Faza | Zakres | Stan |
| --- | --- | --- |
| 0 | Kodek UCD2, suma kontrolna, serwer mock kamery, testy protokołu | ✅ gotowe |
| 1 | Bootstrap BLE (wake, uzgadnianie P-256/AES-GCM, dane Wi-Fi) | ✅ zweryfikowane (prawdziwa kamera) |
| 2 | Przyłączenie Wi-Fi na 2. karcie + sesja TCP | ✅ zweryfikowane (prawdziwa kamera) |
| 3 | Uruchomienie na żywo, demuks HEVC, weryfikacja wobec prawdziwej kamery | ✅ zweryfikowane (prawdziwa kamera) |
| 4 | Dekodowanie do klatek, współdzielony pierścień w pamięci | ✅ zweryfikowane (prawdziwa kamera, 720p30) |
| 5 | Filtr kamery wirtualnej DirectShow | ✅ zweryfikowane (prawdziwa kamera, przechwytywanie ffmpeg) |
| 6 | Pakowanie usługi, konfiguracja, kanał sterowania | ✅ zainstalowana usługa Windows, 720p30 na żywo |
| 7 | Przebudowa GUI, auto-live po połączeniu, suwaki gimbala, instalator | ✅ gotowe (wydano pakiet 0.1.0) |
| 8 | Druga kamera (jedna usługa na kartę), eksport dzienników (ZIP), autoaktualizacja, odinstalowanie z GUI, suwak na żywo | ✅ gotowe (pakiet 1.1.0) |
| 9 | Automatyczne przyłączenie Wi-Fi przy starcie usługi, przycisk ponownego połączenia Wi-Fi, pomoc w aplikacji, instrukcje jako PDF w archiwum | ✅ gotowe (1.1.5) |
| 10 | Powtarzanie przyłączenia Wi-Fi co minutę, dopóki nie napłynie obraz (kamerę można włączyć później) | ✅ gotowe (1.1.6) |
| 11 | Zepsuty obraz z kamery wirtualnej: usługa skaluje do rozmiaru pierścienia, filtr sprawdza nagłówek pierścienia i zwraca czerń zamiast przesuniętego obrazu | ✅ gotowe (1.1.7) |
| 12 | Zacięcie leczy się samo: brak klatek przez minuty, usługa sama odbudowuje sesję | ✅ gotowe (1.1.8) |
| 13 | Instalator: `-WlanSsid` ze spacjami nie łamie już kamery 1, a `--if-index` przetrwa rejestrację usługi | ✅ gotowe (1.1.9) |
| 14 | Skalowanie z zachowaniem proporcji do pierścienia (czarne pasy zamiast rozciągniętego obrazu) | ✅ gotowe (1.1.10) |
| 15 | Parowanie BLE kończy się, zamiast przerywać z `błąd` | ✅ gotowe (1.1.11) |
| 16 | Przypisanie karty przetrwa restart (GUID interfejsu zamiast numeru karty) | ✅ gotowe (1.1.12) |
| 17 | Pasek zoomu i wybór obiektywu (szerokokątny 1–15×, tele 4.5–22.5×), okno teleobiektywu | ✅ gotowe (1.1.13) |
| 18 | Sterowanie kamerą z PC: nagrywanie, deep tracking, podgląd na żywo w aplikacji oraz nazwa pliku nagrania | ✅ gotowe (1.1.14) |
| 19 | Kamera wirtualna przetrwa restart usługi (nieaktualny pierścień jest zastępowany, zamiast uśmiercać urządzenie) | ✅ gotowe (1.1.15) |
| 20 | Wyjście NDI: każda usługa ogłasza swój obraz jako własne źródło NDI (OBS/DistroAV, vMix) | ✅ gotowe (1.1.15) |
| 21 | Jakość obrazu w usłudze: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometria z nagłówka pierścienia, profile w kliencie | ✅ gotowe (1.2.3) |
| 22 | Sterowanie studyjne: sześć presetów PTZ (klient, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, klatki tally nagrywania i NDI | ✅ gotowe (1.2.4) |
| 23 | Telemetria sprzętu: akumulator, zasilanie sieciowe, miejsce na karcie, pozostały czas nagrywania i temperatura w wierszu stanu oraz w `/api/status` | ✅ gotowe (1.2.4) |
| 24 | Przypisanie karty, druga runda: łącze ponownie rozwiązuje GUID interfejsu przed **każdą** próbą połączenia (zmierzone 2026-12-05: ten sam dongle przeniósł się z ifIndex 19 na 20, łącze martwe do restartu usługi); `--if-index` bez karty Wi-Fi jest odrzucany, zamiast ginąć z „An invalid argument" | ✅ gotowe (1.2.4) |
| 25 | Przypisanie profilu w kreatorze konfiguracji: **Powiąż profil tylko z tą kartą** zapisuje profil Wi-Fi kamery wyłącznie na wybranej karcie (`interface=`, `user=all`, `autoSwitch=false`) i usuwa go z każdej innej karty bezprzewodowej (zmierzone 2026-12-05: karta internetowa nie ma potem żadnego profilu Luna, oba strumienie znów przy 30 fps) | ✅ gotowe (1.2.4) |
| 26 | Wirtualne karty Wi-Fi Direct nie są już oferowane na liście kart (zgłaszają się jako bezprzewodowe, ale nigdy nie mogą nieść profilu), a przypisanie profilu porządkuje względem **wybranej** karty, a nie zapisanego GUID — inaczej poprzednio przypisana karta zachowywała profil kamery | ✅ gotowe (1.2.4) |
| 27 | Przełączniki geometrii działają na własnym przycisku **Zastosuj geometrię** (wcześniej nie zapisywały nic, dopóki nie naciśnięto Zastosuj w bloku jakości, co wyglądało jak „brak funkcji"), a nazwany slot presetu nie zamyka już klienta (`{}` we wzorcu formatu rzucało wyjątek podczas rysowania) | ✅ gotowe (1.2.5) |
| 28 | Przeglądarka klipów: przycisk **Nagrania…** wyświetla wideo z karty pamięci kamery (`GET_FILE_LIST` cmd 13 przez **działającą** sesję usługi, `.mp4` + `.lrv` scalone w jedno nagranie), pobiera rozmiar przez nagłówek zakresu (`HEAD` odpowiada `405`), pobiera je jedno po drugim przez usługę plików kamery i pozostawia przerwany plik jako `.part`, zamiast podawać pół MP4 jako kompletne (zmierzone 2026-12-06: 53.4 MB co do bajtu, `cmd 38` milczał → data z nazwy pliku) | ✅ gotowe (1.2.6) |
| 29 | Ruch wahadłowy i przesunięcie śledzenia: płynny ruch między dwoma slotami presetów (kroki co 100 ms z czasu, który faktycznie upłynął, wymuszona pauza jest odrzucana, ruch wahadłowy zatrzymuje się przy każdym ruchu ręcznym i gdy włącza się śledzenie) plus przesunięcie kadrowania w **ułamkach kadru** (±0.45) podczas deep trackingu (`/api/patrol/*`, `Patrol`/`TrackingOffset` w `/api/status`) | 🟡 ruch wahadłowy zmierzony wobec kamery (2026-12-06: głowica porusza się równomiernie 0 ↔ 47° w ~9 s = 6°/s, 3 s postoju na obu końcach, jeden cykl 22 s, `/api/patrol/start` i `/stop` oba `200`) — przesunięcie śledzenia zostało **przebudowane w 1.2.8**: miejsce nie jest już śledzone przez pętlę kątową po stronie klienta (to drgało), lecz ustawiane na samej kamerze (`cmd 244 SET_PRESET_COMPOSITION`, punkt dla **środka** osoby plus znacznik aplikacji `0.0591 × 0.1051`), który następnie utrzymuje je własną pętlą; dziewięć stałych pozycji jak w aplikacji, swobodne suwaki w ułamkach kadru; zmierzone na urządzeniu 2026-12-07 (cel `0.267/0.447` → środek obiektu `0.295/0.454`, górny rząd przycięty na krawędzi kadru dla wysokiej osoby) (1.2.8) |
| 30 | Natychmiastowa powtórka na PC: ostatnie sekundy siedzą w pamięci usługi i są zapisywane do klipu po naciśnięciu przycisku (`--replay-seconds`, przycisk **Zapisz powtórkę** lub `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` w `/api/status`); remux do MP4/hvc1 bez ponownego kodowania | ✅ wywołane wobec kamery (2026-12-06, `--replay-seconds 15`): klip zawiera 14.95 s / 448 klatek i dekoduje się bez błędów (hvc1, 1280×720, 29.97 fps); to odkryło błąd w logice bufora, który jest już naprawiony — `Take()` zaczynał od najnowszej klatki kluczowej zamiast najstarszej w oknie, więc klip zawierał tylko 0.0 s / 1.3 s (1.2.8) |

| 31 | Interfejs: trzy układy (**Asystent** — trzy duże przyciski z przodu, reszta pod *Więcej* —, **Cockpit** — pełna tablica z kartami kamera/obraz/diagnostyka/dziennik —, **Studio** — sterowanie po lewej, duży podgląd po prawej), **schemat kolorów** (systemowy/jasny/ciemny, ciemne paski tytułu, stosowany przed pierwszym oknem) i **Przywróć domyślne** w każdym oknie ustawień (tylko pola tego okna, łącze z kamerą zachowane, zapisywane dopiero po *Zapisz*) | ✅ gotowe (1.2.8) |
| 32 | Sprzężenie i przypisanie WLAN: po sparowaniu profil WLAN kamery w Windows jest przypisany do **dokładnie jednej** karty i usuwany z każdej innej; profil obcej kamery na docelowej karcie jest zgłaszany, a nie po cichu używany (obie kamery to `192.168.42.1`, odróżnia je tylko karta); o sukcesie decyduje ponowny odczyt magazynu profili, ponieważ netsh zgłasza „successful" nawet gdy nic nie zapisano. Naprawiono przy tym dwa błędy interfejsu: przełączenie kamery ponownie wiąże podgląd (wcześniej poprzednia kamera wciąż malowała do współdzielonego obrazu, gdy nowa nie miała jeszcze statusu — obraz kamery 2 w profilu kamery 1, gdy jej usługa była wyłączona), a **Eksport dzienników** znajduje się teraz także w stopce obok *Sprawdź aktualizacje* i *Odinstaluj* (osiągalny we wszystkich trzech układach) | ✅ gotowe (1.2.9) |

Fazy 0–5 są zweryfikowane wobec prawdziwej Luna Ultra: bootstrap BLE i przyłączenie Wi-Fi na
prawdziwym sprzęcie, następnie demuks HEVC na żywo, dekodowanie (720p30) do
współdzielonego pierścienia i przechwytywanie ffmpeg z kamery wirtualnej DirectShow.

**Wiele kamer działa:** każda z własną usługą na własnej karcie — patrz
[Dwie kamery, dwie karty](#two-cameras-two-adapters); konstrukcja w
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Gdy obraz przychodzi przekrzywiony lub bezbarwny

Ukośne schodki, kilkakrotnie przesunięte duchy, skala szarości z zabarwieniem: to nie jest problem
formatu OBS i okno właściwości kamery tego nie naprawi. Przyczyną jest **niezgodność geometrii
między pierścieniem a tym, kto go czyta**: czytnik zakładający inny rozmiar (lub krok wiersza) niż ten, który pierścień
faktycznie zapisuje, czyta każdą klatkę jako zły wycinek.

Od czasu poprawki skalowania:

- ffmpeg skaluje strumień **z zachowaniem proporcji** do rozmiaru pierścienia
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), więc obraz pozostaje
  poprawny nawet gdy kamera dostarcza coś innego. Strumień, który nie jest 16:9, dostaje **czarne pasy**
  dopełniające; do 1.1.8 był zamiast tego rozciągany (zniekształcony obraz, zgłoszone 1 gru 2026). Ostrość
  podąża za rozmiarem strumienia; usługa zapisuje `Hinweis` z oboma rozmiarami i kierunkiem pasów za pierwszym
  razem, gdy się różnią.
- Filtr czyta nagłówek pierścienia i od 1.2.1 ogłasza **dokładnie ten rozmiar, który zapisuje pierścień**
  (z fallbackiem do 1280×720, gdy żaden pierścień nie działa). Jeśli nagłówek nadal nie zgadza się z tym, co oferuje filtr,
  zwraca **czerń** i zapisuje powód w dzienniku, zamiast pokazywać przesunięty obraz. Rozmiar zmieniony
  przez `--width/--height` działa więc bez reinstalacji kamery.

Sprawdzenie na maszynie testera:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Dwa procesy `lunabridge-service.exe` (jeden w sesji 0 jako usługa, jeden uruchomiony ręcznie w
sesji 1) zapisują do tego samego pierścienia i produkują rozdarte klatki z przesuniętymi pasmami — to nie jest
problem geometrii, lecz podwójne działanie.

## Budowanie i testy

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Higiena sesji (dlaczego gimbal pozostaje wybudzony)

Głowica parkuje - celuje w dół, obraz płaski/szary - ilekroć nic jej nie utrzymuje: to jest
stan czuwania kamery, a na obecnym firmware samo uruchomienie na żywo już jej nie
rozkłada. Dlatego usługa

* wysyła **cmd 118 `{1:5}`** przed każdym uruchomieniem na żywo (ponownie po każdym ponownym połączeniu) i
  nigdy nie wysyła **118 `{1:1}`**, które jest sygnałem aplikacji „złóż do albumu";
* sama wykrywa stan zaparkowania ze zdekodowanych klatek: `ParkedFrameDetector` obserwuje
  rozrzut luminancji i po ~50 płaskich klatkach ponownie budzi głowicę i restartuje obraz na żywo
  (ograniczone do jednej próby na 15 s; `--no-rewake` to wyłącza);
* przy czystym zamknięciu wysyła **cmd 2** (zatrzymaj obraz na żywo), tak jak aplikacja opuszcza sesję.

Kamera i tak parkuje sama według własnego timera **Auto Power Off**, gdy nie działa żadna sesja -
ustaw go na *Never* w urządzeniu, jeśli głowica ma pozostać wysunięta.

## Uruchomienie kamery mock (bez sprzętu)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Uruchomienie kamery wirtualnej (bez sprzętu)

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

Filtr czyta pierścień (`LunaBridgeFrames`) i powtarza najnowszą klatkę przy
25 fps; gdy nie działa żaden producent, dostarcza czerń, zamiast blokować graf.
Kontrakt między obiema stronami: `[0..4096) header + slots × (stride × height × 3/2)`
bajtów, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` i
struktura `RingHeader` w filtrze muszą pozostać zsynchronizowane.

**Macierz odbiorców (co faktycznie widzi urządzenie):** ffmpeg/DirectShow ✅ zweryfikowane.
Odbiorcy tylko Media Foundation (Chrome, Windows 11 Kamera) nie widzą filtra obsługującego tylko
DirectShow — do tego służy ścieżka kamery wirtualnej MF.

## Układ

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

## Podziękowania

Wiedza o protokole i publiczne źródła:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — kodek BLE/TCP, uzgadnianie P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — podręcznik protokołu, dokumentacja live-view i mediów (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — zmierzone identyfikatory poleceń i przechwyty.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — schema protobuf społeczności.

## Wsparcie

LunaBridge jest darmowy i pozostanie darmowy. Jeśli oszczędził ci telefonu w łańcuchu, możesz
postawić mi kawę — to utrzymuje prace nad protokołem:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licencja

Apache-2.0 — patrz [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
