# LunaBridge — Instrukcja obsługi

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [**Polski**](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Wybierz jeden z sześciu wbudowanych stylów lub zaimportuj plik .cube. Ustaw intensywność (0–100 %) i zastosuj styl do obrazu z kamery wirtualnej i sygnału NDI.

Wybierz styl, wyłącz porównanie i kliknij „Apply to virtual camera and NDI”. Aby edytować styl, kliknij „Disable output and edit”. Styl pozostaje aktywny na wyjściach do ponownego uruchomienia usługi. Narzędzia do monitorowania obrazu są widoczne tylko w podglądzie.

Niniejsza instrukcja obejmuje **całą drogę od instalacji do działającego obrazu**: parowanie kamery,
przyłączanie jej sieci Wi-Fi, wprowadzanie obrazu do OBS/Teams, ruch głowicy, drugą kamerę,
automatyczną aktualizację, rozwiązywanie problemów i odinstalowanie. Dotyczy LunaBridge **1.1.5** i nowszych.

* Wersja do druku: `User-Manual.pdf` (znajduje się w archiwum ZIP obok tego pliku)
* Skrócony przewodnik instalacji: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architektura i stan fazy: [`README.md`](../README.md)

---

## 1. Czym jest LunaBridge

**Insta360 Luna Ultra** wysyła swój obraz na żywo jako strumień HEVC przez **własną sieć Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge odbiera ten strumień na **drugiej karcie Wi-Fi**,
dekoduje go na GPU i publikuje jako **kamerę wirtualną**.

| Ścieżka kamery | Nazwa widoczna dla aplikacji | przeznaczona dla |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, starsze aplikacje Win32 |

Obie ścieżki pokazują ten sam obraz. Wybierz to urządzenie, które oferuje dana aplikacja.

W grę wchodzą dwa programy:

* **Usługa Windows** (`lunabridge-service.exe`) — trwale utrzymuje połączenie z kamerą. Działa bez
  zalogowanego użytkownika i uruchamia się automatycznie przy starcie systemu.
* **Interfejs sterujący** (`LunaBridge.Client`) — status, parowanie, suwaki głowicy, dzienniki, aktualizacje. Okno możesz
  zamknąć w dowolnym momencie — **obraz pozostaje**, ponieważ usługa działa dalej.

---

## 2. Wymagania

| | |
|---|---|
| System | Windows 10 **2004 lub nowszy** (kompilacja 19041) lub Windows 11, 64-bit |
| Dysk | ~1 GB wolnego na `C:` (program, ffmpeg, środowisko uruchomieniowe) |
| Uprawnienia | **Administrator tylko do instalacji** (usługa + kamera wirtualna) |
| Wi-Fi | **dwie** karty Wi-Fi — patrz uwaga poniżej |
| .NET | **nie jest wymagany** — aplikacje dostarczają własne środowisko uruchomieniowe |

> **Ważne: jedna karta Wi-Fi na kamerę.** LunaBridge przywiązuje się do **jednej** karty (`--if-guid`,
> z `--if-index` jako wartością zapasową) i trwale utrzymuje połączenie z punktem dostępowym kamery. Użyj
> **drugiej** karty (karta Wi-Fi USB) i pozostaw ją wyłącznie kamerze. Jeśli sparujesz kamerę przez
> jedyną kartę Wi-Fi komputera, ta karta traci internet — Windows nie może być jednocześnie w sieci
> domowej/biurowej i w sieci kamery.
>
> **Powiązanie podąża za identyfikatorem GUID interfejsu karty, a nie za jej numerem.** Windows nadaje numer
> (`--if-index`) na nowo przy każdym starcie — po ponownym uruchomieniu, ponownej instalacji sterownika lub ponownym podłączeniu
> karty USB ta sama karta może nagle mieć inny numer, a usługa jej nie znajduje
> ("kein Adapter mit ifIndex …", obraz pozostaje czarny). GUID się nie zmienia. Instalator
> zapisuje więc oba do usługi; starsza instalacja, która zna tylko `--if-index`,
> sama się aktualizuje przy następnym uruchomieniu.

---

## 3. Instalacja

1. Pobierz `LunaBridge-<version>-win-x64.zip` ze
   [strony wydań](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Rozpakuj do **stałego** folderu, np. `C:\Tools\LunaBridge-1.1.5`
   (nie do `Temp` — informacje o odinstalowaniu wskazują na niego).
3. Kliknij dwukrotnie **`Install.cmd`** i potwierdź monit **UAC**.

Instalator weryfikuje pakiet (SHA256), kopiuje pliki do `C:\ProgramData\LunaBridge`
(podfoldery `app`, `client`, `bin`; tam też znajdują się ustawienia i dzienniki), rejestruje usługę Windows
i kamerę wirtualną oraz tworzy skróty w menu Start i na pulpicie. Pojawia się także wpis w
**Aplikacje i funkcje**. Nie ma drugiej lokalizacji: program działa w całości z
`C:\ProgramData\LunaBridge`, a skróty również na to wskazują.

> **SmartScreen.** Pliki binarne są niepodpisane (brak certyfikatu podpisywania kodu). Windows przy pierwszym starcie zgłasza
> "nieznanego wydawcę" → **Więcej informacji → Uruchom mimo to**. Jest to oczekiwane.

Instalator jest dwujęzyczny (niemiecki/angielski, zgodnie z językiem wyświetlania Windows) i można go powtarzać:
**ponowna instalacja z archiwum ZIP to ścieżka aktualizacji** (patrz §12).

---

## 4. Pierwsze uruchomienie

Kolejność: **karta → parowanie → połączenie → obraz**. Obraz pojawia się, gdy tylko połączenie zostanie nawiązane.

### 4.1 Wybór karty Wi-Fi dla kamery

1. Włącz kamerę (na akumulatorze, nie tylko na ładowaniu).
2. Uruchom **LunaBridge Client** (menu Start) → **Ustawienia…**
3. W bloku **"Karta Wi-Fi dla połączenia z kamerą"** wybierz **drugą** kartę.
   "Pokaż tylko karty bezprzewodowe" ukrywa LAN/Bluetooth, "Wczytaj ponownie" odczytuje listę na nowo.
4. **Zapisz**. Wiersz **Karta Wi-Fi** w oknie głównym pokazuje teraz wybraną kartę wraz z jej
   `ifIndex` — to jest przypisanie "ta kamera znajduje się na tej karcie".

Na dole tego samego okna **Język** przełącza interfejs (niemiecki/angielski); zmiana
zadziała po ponownym otwarciu okna.

Bez wybranej karty Wi-Fi nic nie jest połączone: wiersz stanu pozostaje na
"(nie wybrano karty Wi-Fi — otwórz ustawienia)".

### 4.2 Parowanie kamery (Bluetooth LE)

W **Ustawieniach**, blok **"Kamera i parowanie (Bluetooth LE)"**:

| Pole/przycisk | Znaczenie |
|---|---|
| **Nazwa BLE** | opcjonalna. Kamera ogłasza tylko końcówkę swojego numeru seryjnego, np. `9SVKRS`. Puste = brane jest najsilniejsze urządzenie oferujące usługę `BE80` i weryfikowane na podstawie informacji o urządzeniu. |
| **SSID kamery** | nazwa sieci Wi-Fi kamery, np. `Luna Ultra 9SVKRS.OSC`. Ustawiana podczas parowania. |
| **Rozpocznij parowanie** | znajduje kamerę przez BLE i odczytuje z niej **SSID i hasło Wi-Fi**, zapisując oba. |
| **Anuluj** | anuluje trwającą próbę parowania. |
| **Symulacja (bez kamery)** | przebieg testowy bez radia — wyłącznie do rozwiązywania problemów. |

**Kamera prosi o zgodę na własnym wyświetlaczu — potwierdź tam.** Dziennik parowania pokazuje wtedy np.
`Paired: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password read, 12 characters)`. Hasło jest przechowywane
w ustawieniach i **nie** jest zapisywane w dzienniku.

### 4.3 Połączenie

1. W oknie głównym naciśnij **Połącz** (dzieje się automatycznie przy starcie).
2. Jeśli sieć Wi-Fi kamery nie jest jeszcze połączona, **usługa przyłącza ją samodzielnie przy starcie** (patrz §7) —
   lub naciskasz **Połącz Wi-Fi**.
3. **Kanał sterowania: połączony (pipe '…')** i **Obraz: działa … fps** potwierdzają działanie.
4. Wybierz kamerę wirtualną w OBS/Teams/Chrome (§1) — obraz jest dostępny.

---

## 5. Okno główne

Okno można rozmieścić na trzy sposoby pod **Interfejs** w nagłówku — **Asystent**, **Cockpit**
i **Studio** (wszystkie trzy oferują te same funkcje; §25 je omawia). Obok przełącznik **schematu
kolorów** przełącza kolejno **Jak w Windows** / **Jasny** / **Ciemny** i przerysowuje paski tytułu Windows
wraz z oknem.

Pozostała część tego rozdziału opisuje rozmieszczenie **Cockpit**. Jego zawartość kryje się za czterema kartami —
karta **Kamera** zawiera elementy sterujące kamerą (status, obraz, nagrywanie, śledzenie i głowica), karta
**Obraz** ustawienia obrazu (§18), karta **Diagnostyka** stan obrazu i
strumienia, a karta **Dziennik** dziennik. Pola usługi i połączenia znajdują się we własnej zwijanej grupie
**pod kartami** (w rozmieszczeniu **Asystent** wszystko oprócz trzech dużych
przycisków jest pod *Więcej*).

### Rozmieszczenie Asystent

**Asystent** wysuwa na pierwszy plan trzy najczęstsze czynności:

| Przycisk | Podtytuł |
|---|---|
| **Rozpocznij nagrywanie** (lub **Zatrzymaj nagrywanie**, gdy trwa) | *na kartę kamery* / *trwa — zakończ tutaj* |
| **Zapisz ostatnie sekundy** | *natychmiastowa powtórka z obrazu na żywo* |
| **Ustaw głowicę** | *wyśrodkuj, obudź lub przywołaj preset* |

Nad nimi wiersz stanu śledzi kamerę — `Sprawdzanie kamery …`, `Kamera <name> jest gotowa — obraz działa w <n> fps.`, `Kamera <name> jest połączona — obraz jeszcze nie napłynął.` lub
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Wszystko inne — głowica, presety,
ścieżka obrazu, połączenie, diagnostyka i dziennik — jest zwinięte pod rozwijaczem **Więcej — głowica,
presety, ścieżka obrazu, połączenie, diagnostyka**. **Cockpit** to rozmieszczenie opisane w dalszej części
tego rozdziału; **Studio** umieszcza elementy sterujące po lewej, a duży podgląd po prawej.

### Status

| Wiersz | Znaczenie |
|---|---|
| **Usługa** | stan usługi: `Usługa Windows działa` / `Usługa Windows zatrzymana` / `usługa Windows uruchamia się …` / `usługa Windows zatrzymuje się …` / `brak usługi Windows (kompilacja deweloperska)` |
| **Kanał sterowania** | połączenie tego okna z usługą: `połączony (pipe '…')` lub `niepołączony — uruchom usługę, następnie kliknij „Połącz”` |
| **Obraz** | rozmiar pierścienia, częstotliwość klatek i zapisane klatki aktywnej ścieżki kamery (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Kąt głowicy** | ostatnio odczytane położenie głowicy (`roll 0,0° · pitch 0,0° · yaw 0,0°`); przed pierwszym "Odczytaj kąty" widnieje `(not in status — query with "Read angles")` |
| **Karta Wi-Fi** | przywiązana karta + `ifIndex` — to odróżnia dwie kamery; bez wyboru `(nie wybrano karty Wi-Fi — otwórz ustawienia)` |
| **Kamera** | sparowana kamera (nazwa/numer seryjny) lub `(nie sparowano)` |
| **NDI** | stan wyjścia NDI: `aktywny (1 receiver)` / `aktywny (waiting for receivers)` / `off` / `runtime not found` / `nieznany`. Gdy brakuje środowiska uruchomieniowego, przycisk **Pobierz środowisko NDI** obok wiersza otwiera oficjalną stronę (ndi.video). Szczegóły: §17. |
| **Sprzęt** | to, co zgłasza **sama kamera**: `akumulator 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Pokazywane są tylko zgłoszone wartości — jeśli kamera jeszcze nic nie przesłała, widnieje tam `brak jeszcze raportu z kamery` zamiast 0. Wiersz zmienia kolor na **pomarańczowy** przy poziomie akumulatora poniżej 15 %, niemal pełnej karcie lub wysokiej temperaturze czujnika (nagrywanie jest czerwone, ostrzeżenie pomarańczowe — nie mieszaj ich). Te same wartości pojawiają się w `GET /api/status`, gdy lokalny punkt kontrolny jest włączony. Szczegóły: §20. |
| **Jakość obrazu** | to, co usługa **faktycznie** oblicza: `off`, lub np. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Przełączniki znajdują się w rejestracji usługi i zna je tylko usługa — aplikacja jedynie je tutaj odzwierciedla. Zbyt stara usługa, która nie zna tego pola, zgłasza `nieznana (starsza usługa)` zamiast zgadywanego wiersza. Szczegóły: §18. |

### Obraz

* **Zwróć wyświetlacz** — oddaje wyświetlacz kamerze; obraz na żywo zostaje wstrzymany.
* **Pobierz obraz z powrotem** — przywraca obraz na żywo po zwróceniu wyświetlacza.
* Uwaga w oknie: własny wyświetlacz kamery i obraz na żywo wzajemnie się wykluczają w obecnej
  kompilacji LunaBridge. Czy **oba jednocześnie** są możliwe, jest **otwartym punktem kontrolnym** tej fazy
  projektu (aplikacja Android kamery potrafi oba; dla LunaBridge nie zostało to jeszcze zmierzone). Szczegóły: §9.

### Nagrywanie i śledzenie

| Element | Działanie |
|---|---|
| **Rozpocznij nagrywanie** / **Zatrzymaj nagrywanie** | nagrywanie **w kamerze** z ustawionymi tam wartościami — obraz na żywo działa dalej. Wiersz **Nagrywanie:** pokazuje `gotowy`, `nagrywanie trwa: <name>, <n> s` (lampka czerwona), a po zatrzymaniu `Nagranie zapisane: <path>` — ta ścieżka jest **w kamerze**, a nie na komputerze. |
| **Rozpocznij deep tracking** / **Zatrzymaj deep tracking** | jak jedno naciśnięcie joysticka kamery: kamera sama szuka obiektu i podąża za nim. Wiersz **Deep tracking:** pokazuje `off` lub `aktywny <values>`. |

### Podgląd na żywo w aplikacji

* **Pokaż podgląd** wyświetla obraz kamery **wewnątrz okna** (te same klatki co w OBS, ale
  bez wysyłania czegokolwiek na zewnątrz). Podgląd czyta ten sam bufor obrazu co kamera wirtualna,
  dlatego strumień, podgląd i nagrywanie działają jednocześnie; śledzony prostokąt jest rysowany na wierzchu
  na czerwono. Bez obrazu widnieje `jeszcze brak bufora obrazu z usługi`.

Nagrywanie, deep tracking i podgląd szczegółowo: §10.

### Usługi i połączenie (usługa, połączenie, jakość obrazu, geometria)

Te przyciski i pola znajdują się w rozmieszczeniach **Cockpit** i **Studio** w zwijanej grupie
**Usługi i połączenie — usługa, połączenie, jakość obrazu, geometria** pod kartami; w rozmieszczeniu
**Asystent** są pod *Więcej*. Karta **Diagnostyka** obok nich pokazuje stan
obrazu i strumienia.

| Przycisk/pole | Działanie |
|---|---|
| **IP kamery** | domyślnie `192.168.42.1` — zmieniaj tylko wtedy, gdy kamera odpowiada pod innym adresem. |
| **Połącz** | łączy to okno z działającą usługą (automatycznie przy starcie). |
| **Połącz Wi-Fi** | przywraca kartę tej kamery do sieci Wi-Fi kamery bez otwierania ustawień sieci WLAN w Windows (wykorzystuje zapisany profil Windows). Usługa próbuje tego już przy starcie — przycisk służy do połączenia, które zerwało się później. |
| **Uruchom usługę** / **Zatrzymaj usługę** | uruchamia/zatrzymuje usługę Windows (uruchomienie może wymagać uprawnień administratora). Jeśli już działa, nic się nie dzieje. |
| **Uruchom obraz ponownie** | pierwsza pomoc, gdy obraz się zatrzyma. |
| **Zatrzymaj obraz** | kończy transmisję na żywo w sposób czysty — kamera odzyskuje swój wyświetlacz. |
| **Jakość obrazu usługi** | lista rozwijana gotowych profili (720p jak dotąd, 1080p Lanczos, z wyostrzaniem CAS/bez, z GPU/bez, 1440p) plus przycisk **Zastosuj**. Lista jest ustawiona na **faktyczny** stan usługi: tylko gdy potok *i* rozmiar obrazu dokładnie odpowiadają profilowi, jest on wstępnie wybrany; w przeciwnym razie nic nie jest wybrane, a wiersz poniżej mówi, co zgłasza usługa — błędnie wstępnie wybrany profil byłby twierdzeniem o ustawieniu, które nie działa. **Zastosuj** wymaga uprawnień administratora (UAC), ponownie uruchamia usługę (obraz przerywa się na kilka sekund) i jest dostępne tylko dla wersji **zainstalowanej**. Szczegóły: §18. |

**Jedna instancja na kamerę.** Usługa normalnie działa automatycznie w tle.

### Głowica kamery

Przeciągnij suwak i puść — głowica przejedzie do tej pozycji. Suwaki utrzymują wartości **zadane**,
a wiersz kątów powyżej pokazuje **rzeczywiste** położenie.

| Element | Znaczenie |
|---|---|
| **Obrót** | −180° … +180°. 0° to kierunek do przodu, ±180° do tyłu. Między około −58° a −120° znajduje się **sektor zablokowany** (ogranicznik); wartości za nim (aż do −180°, lewa tylna strona) są osiągalne przez bezpośrednie kliknięcie. |
| **Pochylenie** | −60° … +90°. Poniżej −60° głowica napotyka ogranicznik, dlatego suwak kończy się w tym miejscu. |
| **Obiektyw** | **Szerokokątny** lub **Teleobiektyw** — który jest zamontowany. Teleobiektyw przesuwa **całe** okno zoomu: od 4,5× do 22,5× zamiast od 1× do 15×. Zakres i punkty skokowe suwaka dostosowują się do tego. Odczyt pozostaje w skali własnej obiektywu; usługa przelicza go dla kamery (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), w przeciwnym razie kamera nie przyjmuje wartości. |
| **Zoom** | od 1× do 15× przy obiektywie szerokokątnym, od 4,5× do 22,5× z teleobiektywem. Kamera ma stałe punkty skokowe (szeroki 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); pomiędzy zakres jest **płynny**. To samo polecenie co pasek zoomu w aplikacji (cmd 9). Obiektyw najezdża płynnie, a nie skacze — wiersz poniżej pokazuje wartość **odczytaną zwrotnie z kamery**, odczytywaną aż się ustabilizuje. Wartości poza oknem są przez kamerę **ignorowane**, a nie ograniczane — dlatego suwak kończy się w tym miejscu. |
| **Zoom 1×** (**Zoom 4,5×** z teleobiektywem) | powrót do początku okna zoomu — wartość, do której kamera sama powraca przy zmianie trybu. |
| **Odczytaj kąty** | odczytuje bieżące położenie zwrotnie z kamery. |
| **Środek (0°/0°/0°)** | przechodzi do pozycji środkowej. |
| **Wybudź głowicę** | wybudza uśpioną głowicę. Uśpiona głowica **ignoruje polecenia pozycji** i zgłasza wymyślone wartości — najpierw wybudź, potem odczytaj. |
| **Ruszaj głowicą na żywo, gdy suwak jest przytrzymany** | głowica podąża w trakcie przeciągania (maks. ~20 poleceń/s); bez zaznaczenia porusza się tylko po puszczeniu. |

Przechylenie (rotacja) **nie ma funkcji** na tym urządzeniu.

### Dziennik

Każda czynność i każda odpowiedź usługi, w tym automatyka Wi-Fi. **Wyczyść** czyści widok,
**Automatyczne przewijanie** utrzymuje najnowszy wiersz w polu widzenia.

### Wersja, aktualizacja, dzienniki, odinstalowanie, pomoc

| Element | Działanie |
|---|---|
| **Wersja** | zainstalowana kompilacja (z pliku `VERSION` obok EXE). |
| **Sprawdzaj aktualizacje przy starcie** / **Sprawdź teraz** | szuka najnowszej kompilacji na GitHub i instaluje ją na życzenie (§12). |
| **Pomoc** | otwiera skrócony przewodnik wewnątrz aplikacji: sześć kroków do obrazu, pomoc dotycząca Wi-Fi, rozwiązywanie problemów — plus przyciski do tej instrukcji jako pliku PDF i do folderu, w którym się znajduje. Działa bez internetu, czyli także w sieci WLAN kamery. |
| **Eksportuj dzienniki (ZIP)…** | zbiera dziennik GUI, ustawienia, status kamery, dane karty/sieci oraz dzienniki usługi w **jeden plik ZIP** — to załącznik do zgłoszenia wsparcia. |
| **Odinstaluj…** | usuwa usługę i kamerę wirtualną; ustawienia w `C:\ProgramData\LunaBridge` zostają zachowane. |

---

## 6. Druga kamera (własna karta, własna usługa)

Każda Luna Ultra otrzymuje **własną kartę Wi-Fi** i **własną usługę**; obie kamery to
`192.168.42.1`, tylko karta (`ifIndex`) je odróżnia.

1. Sparuj drugą kamerę z **drugą** kartą (ustawienia, §4.1/§4.2).
2. Uruchom **`Zweite-Kamera.cmd`** z archiwum ZIP **jako administrator**.
   Pyta tylko o **indeks karty** (domyślnie `46` = `WLAN 4`) oraz o **SSID drugiej
   kamery** (Enter = wyprowadź z zapisanych profili Windows). Tworzy to usługę
   **`LunaBridge 2`** z kamerą wirtualną `LunaBridge 2 Virtual Camera`.
3. W kliencie przełączaj się między kamerami u góry (**Steruj kamerą:**) — wiersz **Karta Wi-Fi**
   pokazuje, która kamera znajduje się na której karcie.

> Dwie kamery na **jednej** karcie nie działają: Windows może być tylko w jednej sieci na kartę.
> Połączenie wtedy się zrywa lub parowanie donikąd nie prowadzi.

Z repozytorium (wersja deweloperska) jest to
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) z `-IfIndex` i `-WlanSsid`.

---

## 7. Automatyka Wi-Fi i zerwane połączenia

Usługa utrzymuje połączenie z kamerą — także po ponownym uruchomieniu komputera.

**Przy starcie usługi:**

1. Sieć Wi-Fi kamery jest **już połączona** → nic do zrobienia, dziennik to potwierdza
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. Nie jest **połączona**, a SSID jest znane (`--wlan-ssid`, ustawiane przez instalator na podstawie
   parowania) → następuje przyłączenie **zapisanego profilu Windows**, a usługa czeka na połączenie
   (domyślnie do 20 s, `--wlan-timeout-ms`).
3. **Nie** ustawiono SSID → usługa wyprowadza je z zapisanych profili Windows. Jeśli zapisane są **dwie**
   sieci kamery, **nie zgaduje** — dziennik wymienia obie i wskazuje przełącznik:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**W trakcie działania — automatyka się powtarza:**

Przyłączenie przy starcie to tylko pierwsza próba. **Dopóki nie napłynie obraz**, usługa próbuje
ponownie **raz na minutę** (`--wlan-retry-sec`, domyślnie `60`; `--no-wlan-retry` wyłącza to) — dzięki temu
możesz włączyć kamerę później, nie naciskając niczego. Gdy obraz działa, usługa
o nic nie pyta i nic nie zapisuje.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Tylko **pierwsza** awaria danego przebiegu zawiera pełną wskazówkę; powtórzenia podają jedynie
przyczynę (ta instrukcja nie powtarza się co minutę). Gdy zacznie działać, w dzienniku pojawia się
wiersz o połączeniu — obraz może teraz napłynąć.

**Jeśli połączenie zerwie się później**, przycisk **Połącz Wi-Fi** w oknie głównym łączy je ponownie —
bez ustawień sieci WLAN w Windows. Sieć musiała zostać **raz przyłączona ręcznie**: Windows
zapisuje profil przy pierwszym połączeniu i tylko takie profile może przyłączać usługa.

**Komunikaty w dzienniku** (te ważne — dokładnie tak, jak pokazano w oknie):

| Komunikat | Znaczenie / co zrobić |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | przyłączenie w toku. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | wszystko w porządku, nic nie trzeba robić. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | przyłączenie powiodło się. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kamera nigdy nie została ręcznie przyłączona na tej karcie (lub SSID jest błędnie zapisane). Wymienione sieci muszą należeć do kamery — w przeciwnym razie wybrano niewłaściwą kartę Wi-Fi. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | brak karty / karta wyłączona albo podłączona do innego komputera. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera wyłączona, poza zasięgiem albo jej punkt dostępowy nie jest jeszcze uruchomiony. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | sparuj (§4.2) lub wprowadź SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows odrzucił przyłączenie (np. uszkodzony profil) — przyłącz sieć raz ręcznie, a następnie spróbuj ponownie. |

**Usługa** zgłasza tę samą automatykę we własnym dzienniku (`C:\ProgramData\LunaBridge\logs`,
z przedrostkiem `[wlan ]`). Dwa z tych wierszy mają znaczenie dla konfiguracji, ponieważ występują przy starcie
i **nie** pojawiają się w oknie:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Dalsze wiersze usługi: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatyka **nie zastępuje ustawień Windows**: korzysta z istniejących profili, ale
żadnych nie tworzy. Po pierwszym parowaniu lista sieci Wi-Fi w Windows nie jest już potrzebna.
Wyłącz ją za pomocą `--no-wlan`.

---

## 8. Działanie bez GUI (usługa ręcznie)

Usługa jest zwykłą aplikacją Windows i można ją uruchomić bezpośrednio:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Główne przełączniki:

| Przełącznik | Znaczenie |
|---|---|
| `--ip` | adres kamery, domyślnie `192.168.42.1` |
| `--if-index` | **karta Wi-Fi dla tej kamery** — bez niej nie można odróżnić dwóch kamer. Tylko wartość zapasowa: numer może się zmienić po ponownym uruchomieniu |
| `--if-guid` | **stabilne powiązanie z kartą** — identyfikator GUID interfejsu tej samej karty (`Get-NetAdapter \| fl InterfaceGuid`). Ma pierwszeństwo przed `--if-index`; jeśli karty brakuje, obowiązuje indeks |
| `--wlan-ssid` / `--wlan-profile` | przyłącz sieć kamery (profil) przy starcie |
| `--wlan-timeout-ms` (domyślnie 20000) / `--no-wlan` | czas oczekiwania na przyłączenie / wyłączenie automatyki |
| `--wlan-retry-sec` (domyślnie 60) / `--no-wlan-retry` | powtarzanie przyłączenia w trakcie działania / brak powtarzania |
| `--ffmpeg` | ścieżka do `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | kamera wirtualna |
| `--no-vcam` | tylko strumień/dekodowanie, bez kamery wirtualnej (diagnostyka) |
| `--log <file>` | plik dziennika |
| `--no-rewake` | wyłączenie automatyki ponownego wybudzania głowicy (§11) |
| `--no-stall` / `--no-stall-wake` | wyłączenie watchdoga zablokowania / bez drabiny wybudzania (§9) |
| `--stall-rebuild <n>` | po n nieudanych próbach odbuduj sesję TCP (domyślnie 6 ≈ 30 s, `0` = wyłączone) |
| `--seconds <n>` | zakończ po n sekundach (0 = działaj dalej) — do testów |

Bez `--service` ten sam EXE działa jako proces konsolowy i pozostaje sterowalny z GUI.

---

## 9. Wyświetlacz i obraz na żywo

* **Zwróć wyświetlacz** oddaje kamerze jej wyświetlacz, **Pobierz obraz z powrotem** odbiera go z powrotem.
* Przy starcie obrazu na żywo usługa wysyła polecenie **118 `{1:5}`** (rozwinięcie głowicy) i **nigdy**
  118 `{1:1}` („złożenie do albumu” aplikacji).
* **Jeśli głowica mimo to się zaparkuje** (stan czuwania, płaski/szary obraz), usługa wykrywa to sama
  na podstawie zdekodowanych klatek (`ParkedFrameDetector`) i ponownie wybudza głowicę — najwyżej jedna
  próba co 15 s. Wyłączenie: `--no-rewake`.
* **Jeśli obraz się zablokuje, a kanał sterowania nadal odpowiada** (licznik `frames=` w
  `service.log` przestaje rosnąć, `connected=True`, a kamera potwierdza każde polecenie), ścieżka obrazu
  na żywo zablokowała się **wewnątrz kamery** — nie w ringu, nie w kamerze wirtualnej, nie w Wi-Fi. Usługa
  eskaluje samodzielnie, jeden krok co 5 s: `cmd 1`, od trzeciej próby także drabinka wybudzania
  (226/248/118), a od `--stall-rebuild` (domyślnie: szósta próba, czyli po około 30 s)
  **sesja TCP jest zrywana i budowana od nowa**. Tylko nowa sesja odbudowuje ścieżkę obrazu na żywo
  kamery (pomiar 2026-12-01: sześciominutowe zablokowanie zakończyło się, gdy tylko wstała nowa sesja). Każdy krok jest
  rejestrowany jako wiersz `[stall]` (§14); wyłączenie: `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Kamera dodatkowo zaparkuje samodzielnie na podstawie własnego timera **Auto Power Off**, gdy nie działa
  żadna sesja — ustaw go na urządzeniu na *Nigdy*, jeśli głowica ma pozostać wysunięta.
* **Otwarty punkt kontrolny:** czy wyświetlacz kamery i obraz na żywo są możliwe **jednocześnie**.
  Ustalono, że aplikacja Android kamery potrafi jedno i drugie naraz; dla LunaBridge nie zostało to
  zmierzone. Notatka klienta ujmuje to jako **właściwość urządzenia** („Własny wyświetlacz kamery
  i obraz na żywo wzajemnie się wykluczają na urządzeniu — taka jest konstrukcja kamery, a
  oficjalna aplikacja zachowuje się tak samo.”) — na razie potwierdzone jest tylko ustalenie dotyczące
  **LunaBridge**; stwierdzenie o samym urządzeniu pozostaje otwarte, dopóki nie zostanie zmierzone.

---

## 10. Nagrywanie, głębokie śledzenie i podgląd na żywo

Te trzy elementy sterowania obsługują **kamerę**, a nie komputer. Przechodzą przez usługę (§5, „kanał
sterowania”) — własna aplikacja kamery **nie** jest potrzebna. W przypadku dwóch kamer odnoszą się zawsze do tej
wybranej u góry: wybierz kamerę, naciśnij **Połącz**, a następnie użyj przycisków.

### Nagrywanie

| Element | Efekt |
|---|---|
| **Rozpocznij nagrywanie** | rozpoczyna nagrywanie **w kamerze**; obraz na żywo działa dalej |
| **Zatrzymaj nagrywanie** | kończy je i podaje nazwę pliku; plik pozostaje w kamerze |
| **Nagrywanie:** | wiersz stanu z lampką: `gotowy` (lampka szara), `nagrywanie trwa: <name>, <n> s` (lampka **czerwona**), po zatrzymaniu `Nagranie zapisane: <path>` (lampka szara) |

* **Nagranie przebiega w kamerze, z ustawieniami w niej wprowadzonymi** (rozdzielczość, liczba klatek na sekundę,
  format). LunaBridge wysyła tylko „start”/„stop” — w aplikacji **nie ma** żadnych ustawień nagrywania.
  Jeśli chcesz 4K lub inną liczbę klatek na sekundę, ustaw to w kamerze.
* **Obraz na żywo i nagrywanie nie wykluczają się wzajemnie** (pomiar 2026-12-04: niezmienione ~30 fps
  podczas nagrywania, sesja utrzymuje się). Obraz trafiający do OBS działa dalej.
* **Plik znajduje się na karcie pamięci kamery, a nie na komputerze.** Pokazywana ścieżka to
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — celowo nie istnieje ona w systemie plików
  Windows. Aby go pobrać: podłącz kamerę przez USB lub użyj własnej aplikacji kamery.
* **Nazwa pliku przychodzi jako osobna wiadomość**, około trzech sekund **po** poleceniu zatrzymania —
  nie jako jego odpowiedź. Krótko pusty wiersz nie jest błędem.
* Gdy nie trwa żadne nagrywanie, zatrzymanie zgłasza `Nagrywanie nie trwa (…)`; polecenie nie robi wtedy
  nic.

### Głębokie śledzenie

| Element | Efekt |
|---|---|
| **Rozpocznij deep tracking** | jak **jedno naciśnięcie joysticka kamery**: kamera sama szuka obiektu i podąża za nim |
| **Zatrzymaj deep tracking** | zatrzymuje podążanie |
| **Deep tracking:** | `off` lub `aktywny <values>` z wartościami zgłoszonymi przez kamerę (`x=0.43 y=0.32 w=0.11 h=0.25`, wszystkie 0…1, względem obrazu) |

* **Detekcja, nie ręczny wybór.** Kamera znajduje obiekt przez detekcję obiektów/twarzy.
  Ręczne rysowanie prostokąta (wybór celu) to coś innego i nie jest tu używane.
* **Po zatrzymaniu kamera nadal wykrywa** i zgłasza prostokąt — ale **nie podąża już za
  obiektem**. Wiersz stanu wraca do `off`. Odczytanie „przychodzi prostokąt” jako „śledzenie działa”
  błędnie ocenia zatrzymane śledzenie.
* Zaraz po połączeniu start może przyjść **za wcześnie**; kamera odrzuca go z podaniem przyczyny
  (`Śledzenie nie działa (…)`). Po prostu naciśnij ponownie.
* Śledzony prostokąt jest rysowany jako **czerwona ramka** w podglądzie na żywo (poniżej) — tylko gdy śledzenie
  działa.

### Podgląd na żywo w aplikacji

* **Pokaż podgląd** wyświetla obraz z kamery **wewnątrz okna** (około 230 px wysokości) — aby sprawdzić
  kadrowanie, ostrość i śledzenie bez przełączania się do OBS.
* Podgląd czyta **ten sam bufor obrazu, który zapełnia kamera wirtualna**; **nie wysyła drugiego żądania
  obrazu** do kamery (kamera odrzuciłaby drugie żądanie). Dlatego strumień, podgląd
  i nagrywanie działają jednocześnie.
* Jeśli pojawia się `jeszcze brak bufora obrazu z usługi`, nie zbudowano jeszcze żadnego obrazu — podgląd i
  strumień przychodzą razem. Obraz jest tylko wyświetlany, **nie** jest zapisywany ani nigdzie wysyłany; to, co
  otrzymują OBS/Teams, to ta sama sekwencja klatek.
* Wiersze dziennika usługi pozostają **niemieckie** nawet w polskiej aplikacji (`service.log`), np.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Życie z głowicą

* Śpiąca głowica: najpierw naciśnij **Wybudź głowicę**, potem **Odczytaj kąty** — **wartością odczytaną
  zwrotnie** jest dowód, a nie odpowiedź na polecenie.
* Po dłuższym okresie bezczynności kamera parkuje samodzielnie; usługa wybudza ją przy następnym obrazie (§9).
* Pozycje podawane są w stopniach; osiągalny jest obrót −180…+180° (sektor zablokowany −58…−120°),
  pochylenie −60…+90°, przechylenie bez funkcji.

---

## 12. Aktualizacja

* **Automatycznie:** „Sprawdzaj aktualizacje przy starcie” (domyślnie) sprawdza stronę wydań GitHub. Jeśli
  istnieje nowsza kompilacja, jest pobierana, jej **suma kontrolna SHA256** weryfikowana, archiwum rozpakowywane,
  a instalator uruchamiany z UAC. LunaBridge jest wcześniej zatrzymywany i ponownie uruchamiany. Ustawienia w
  `C:\ProgramData\LunaBridge` są zachowywane.
* **Ręcznie:** pobierz nowy plik ZIP, rozpakuj, uruchom `Install.cmd` — instalator rozpoznaje istniejącą
  instalację i zachowuje powiązanie karty (`--if-guid`, a także `--if-index` jako rozwiązanie zapasowe) oraz cel
  Wi-Fi (`--wlan-ssid`). Jeśli istniejąca instalacja zna tylko `--if-index`, instalator
  wyprowadza z niego GUID, dopóki karta nadal odpowiada pod tym numerem.
  Pliki identyczne bajtowo nie są zmieniane — dlatego aktualizacja nad działającą instalacją działa.
* **Niezgodna suma kontrolna** → **nic** nie jest instalowane (ochrona przed uszkodzonymi pobraniami). Pobierz
  plik ZIP ponownie ze strony wydań.

---

## 13. Odinstalowanie

* **Odinstaluj…** w kliencie (usuwa usługę i kamerę wirtualną) **albo**
* **`Uninstall.cmd`** z rozpakowanego pliku ZIP **jako administrator** **albo**
* **Aplikacje i funkcje** → *LunaBridge*.

Ustawienia, dzienniki i zapisane parowanie kamery znajdują się w `C:\ProgramData\LunaBridge` i są celowo
zachowywane — aby całkowicie je usunąć, usuń ten folder ręcznie.

---

## 14. Dzienniki, diagnostyka, pomoc

**`Diagnose.cmd`** (w pliku ZIP) zbiera raport stanu komputera (kompilacja Windows, usługi,
karty, kamera wirtualna) i zapisuje go obok skryptu. **Eksportuj dzienniki (ZIP)…** w kliencie
dodatkowo zbiera dziennik GUI, ustawienia, status kamery i dzienniki usługi.

Na potrzeby zgłoszenia do pomocy technicznej dołącz **jeden** wyeksportowany plik ZIP i podaj:

1. który krok zawodzi (instalacja / parowanie / Wi-Fi / obraz / kamera wirtualna),
2. którą kompilację kamery (numer seryjny) i którą kartę (wiersz `Wi-Fi adapter`),
3. komunikat dziennika **dosłownie** — w przypadku problemów z Wi-Fi wiersz z §7 (usługa loguje po niemiecku).

---

## 15. Rozwiązywanie problemów

| Objaw | Prawdopodobna przyczyna | Środek zaradczy |
|---|---|---|
| `Control channel: not connected` | usługa nie działa | **Uruchom usługę** (administrator), a następnie **Połącz**. |
| Brak obrazu w OBS/Teams | wybrano niewłaściwe urządzenie albo usługa zatrzymana | sprawdź listę urządzeń (§1), **Uruchom obraz ponownie**. |
| Obraz pozostaje czarny, głowica złożona | kamera w stanie czuwania | **Wybudź głowicę**, ustaw `Auto Power Off` na *Nigdy*. |
| Parowanie nic nie znajduje | kamera wyłączona / BLE zajęte / błędna nazwa | włącz kamerę, wyczyść nazwę BLE, ponownie **Rozpocznij parowanie**. |
| Parowanie udane, ale brak obrazu | sieć kamery niepołączona | naciśnij **Połącz Wi-Fi**, sprawdź wiersze dziennika w §7. |
| Wi-Fi zrywa się po stanie czuwania | oszczędzanie energii karty | Menedżer urządzeń → **Zarządzanie energią**: usuń zaznaczenie „Zezwalaj komputerowi na wyłączanie tego urządzenia”. |
| Brak internetu, gdy kamera działa | kamera na jedynej karcie Wi-Fi | użyj **drugiej karty** (§2). |
| Druga kamera nie dostarcza obrazu | ta sama karta, ten sam ring | własna karta + własna usługa (§6). |
| Brak kamery wirtualnej po aktualizacji | filtr niezarejestrowany | uruchom ponownie `Install.cmd` (administrator). |
| Obraz skośny, wielokrotnie zdublowany, szary (OBS/Teams/Zoom) | strumień kamery i ring miały różne rozmiary — filtr jest zbudowany dla stałych 1280×720 | **Zainstaluj aktualizację** (§12): od 1.1.7 usługa skaluje strumień do rozmiaru ring (rozciągany do 1.1.8 — patrz następny wiersz). Jeśli ring nadal się nie zgadza, filtr pokazuje **czarny** obraz zamiast przesuniętego, a `service.log` podaje oba rozmiary („WARNUNG: Ring liefert …”) — wyeksportuj dzienniki (§14). |
| Obraz się zablokuje, kanał sterowania odpowiada, `frames=` w `service.log` przestaje rosnąć | kamera nie dostarcza obrazu na tej sesji — jej ścieżka obrazu na żywo się zablokowała (nie problem Wi-Fi, ringu ani filtra) | Od **1.1.8** usługa czeka około 30 s i sama odbudowuje sesję TCP (§9); wcześniej **Uruchom obraz ponownie** albo zrestartuj usługę. Ślad: wiersze `[stall]` w dzienniku (§14). |
| Obraz rozciągnięty w poziomie lub ściśnięty w pionie (błędne proporcje w OBS/Teams/Zoom) | kamera nie streamuje w 16:9 (np. 4:3 lub pion), podczas gdy ring i filtr są stałe na 1280×720. Do **1.1.8** ffmpeg **rozciągał** strumień na siłę do 1280×720 | **Zainstaluj 1.1.10** (§12): usługa skaluje z zachowaniem proporcji i wypełnia resztę **czarnymi pasami** — obraz jest wtedy poprawny, z czernią po bokach (lub u góry/dołu). Ślad: `[stat ] Hinweis: Kamera streamt WxH …` w `service.log` (§14). |
| Nic nie jest jasne | — | **Eksportuj dzienniki (ZIP)…** i §14. |

---

## 16. Pliki w pakiecie

| Plik | Przeznaczenie |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | instalacja / odinstalowanie (administrator) |
| `Install-LunaBridge.ps1` | instalator wywoływany przez `Install.cmd` |
| `Zweite-Kamera.cmd` | tworzy drugą usługę dla drugiej kamery |
| `install-lunabridge2.ps1` | skrypt, który za tym stoi (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | raport stanu komputera |
| `Set-LunaBridgeQuality.ps1` | zmienia jakość obrazu usługi (flagi + restart); to samo wywołuje przycisk **Zastosuj** w aplikacji (§18) |
| `VERSION` | wersja pakietu (klient też ją pokazuje) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | to podręcznik jako PDF |
| `README-INSTALL.md` / `.en.md` | krótki przewodnik instalacji |
| `THIRD-PARTY.md` / `.en.md` | licencje dołączonych komponentów innych firm |
| `payload\` | programy, ffmpeg, kamera wirtualna; `payload\client\help\` zawiera pliki PDF otwierane przyciskiem Pomoc |
| `payload\checksums.sha256` | sumy kontrolne wszystkich plików pakietu (instalator weryfikuje je względem nich) |

## 17. Wyjście NDI (OBS, vMix, DistroAV)

Każda usługa dodatkowo ogłasza swój obraz w sieci jako **źródło NDI** — bez dodatkowego
oprogramowania, bez drugiego strumienia z kamery. Źródło nosi nazwę

    MACHINENAME (LunaBridge)        kamera 1
    MACHINENAME (LunaBridge 2)      kamera 2

Nazwa przed nawiasem to nazwa komputera z Windows; pochodzi ze środowiska NDI, a nie z
LunaBridge. Dokładnie ten ciąg wybierasz w OBS (DistroAV/NDI) lub vMix.

**Koszt:** żaden, dopóki nikt nie patrzy. Gdy nie jest podłączony żaden odbiornik, usługa nie kopiuje żadnej
klatki i nic nie wysyła; ring jest czytany dopiero wtedy, gdy podłączy się odbiornik. Obserwuj wiersz **NDI:**
w oknie głównym:

| Wskazanie | Znaczenie |
|---|---|
| `aktywny (1 receiver)` | odbiornik jest podłączony, klatki płyną |
| `aktywny (waiting for receivers)` | źródło jest ogłaszane, nikt nie patrzy |
| `off` | wyjście NDI wyłączone (`--no-ndi`) |
| `runtime not found` | brak środowiska NDI na tym komputerze (bezpłatne ze strony ndi.video) |
| `nieznany` | usługa jest starsza niż ta funkcja |

**Wymaganie:** bezpłatne środowisko NDI (NDI 5 lub 6, „NDI Runtime” ze strony ndi.video) na komputerze, na którym
działa usługa. Bez niego LunaBridge działa dalej bez zmian — tylko wiersz NDI zgłasza
`runtime not found`. Dopóki tak jest, w oknie głównym obok wiersza NDI widnieje przycisk **Pobierz środowisko NDI**;
otwiera on oficjalną stronę pobierania (ndi.video). NDI Tools zawierają środowisko i są bezpłatne. Odbiorniki
NDI muszą szukać w zwykłej sieci LAN/WLAN — nie w izolowanej podsieci punktu dostępowego kamery `192.168.42.0/24`.

**Wyłączenie lub zmiana nazwy** — podobnie jak nazwa kamery wirtualnej, ustawienie z czasu instalacji:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # bez źródła NDI
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # inna nazwa źródła
```

Bez argumentów NDI jest **włączone** i przejmuje nazwę kamery wirtualnej (`--vcam-name`), czyli
`LunaBridge` lub `LunaBridge 2`. Ustawienie znajduje się w rejestracji usługi; zmiana go później
oznacza ponowne uruchomienie skryptu instalacyjnego jako administrator.

**Dwie kamery, dwa źródła:** kamera 1 i kamera 2 działają jako osobne usługi z osobnymi ringami
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — dlatego w OBS pojawiają się dwa niezależne urządzenia NDI,
z których każde można przechwycić osobno.

## 18. Jakość obrazu (skalowanie, GPU, wyostrzanie)

Kamera wysyła **720p przez Wi-Fi**. Usługa dekoduje HEVC i umieszcza klatki NV12 we wspólnym
ring, z którego czytają kamera wirtualna, podgląd i NDI. *Jak* to robi, to ustawienie
usługi: domyślnie jest to dokładnie dotychczasowe zachowanie, a na życzenie skaluje z Lanczos,
dekoduje na GPU i wyostrza adaptacyjnie do kontrastu.

| Przełącznik | Wartości | Domyślnie |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= stare zachowanie) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | ogłaszany rozmiar (ring, kamera wirtualna, NDI) | `1280` / `720` |

**Montaż odwrotny i odbicie (`--flip`, `--mirror`).** `--flip on` obraca obraz o 180° — dla
kamer wiszących do góry nogami na kratownicy lub wysięgniku. To prawdziwy obrót, a nie odbicie osi:
usługa oblicza `hflip,vflip`. `--mirror on` odbija poziomo (`hflip`), do telepromptera i
układów z odbiciem. Oba działają **przed** wspólnym ringiem, więc są obliczane raz i są potem poprawne
jednocześnie dla kamery wirtualnej, NDI i podglądu — a nie trzy razy.

W aplikacji oba przełączniki znajdują się w **Usługi i połączenie → Geometria obrazu** („Obróć o 180° (montaż sufitowy lub na wysięgniku)” i
„Odbij poziomo”), a przycisk **Zastosuj geometrię** jest bezpośrednio pod nimi. Podobnie jak skalowanie i
wyostrzanie należą one do rejestracji usługi, ale mają własny przycisk: **Zastosuj
geometrię** zapisuje **wyłącznie** `--flip`/`--mirror` i uruchamia usługę ponownie (UAC) — rozmiar, skalowanie i
wyostrzanie pozostają bez zmian, ponieważ skrypt przenosi przełączniki, których nie podano, z
istniejącej rejestracji. Przycisk **Zastosuj** w bloku jakości powyżej zapisuje geometrię razem
z wybranym profilem. Oba przyciski uruchamiają usługę ponownie i wymagają uprawnień administratora. Dopóki
geometria działającej usługi jest nieznana, przełączniki pozostają zablokowane — lepiej ich nie ruszać,
niż przypadkowo anulować istniejący obrót.

**Obrót i pochylenie podążają za obrotem obrazu.** Przy obróconym obrazie aplikacja odwraca kierunek suwaka i
presetów automatycznie, dzięki czemu „w lewo” naprawdę idzie w lewo. Przy odbitym obrazie odwrócona jest oś
pozioma; przy 180° obie osie. Dotyczy to suwaków, klawiszy strzałek i presetów — zapisany
preset zawsze prowadzi do tego samego miejsca w obrazie, niezależnie od działającej geometrii.

**Praktyczna uwaga o `--hwdec cuda`:** przy dekodowaniu sprzętowym zdekodowane klatki są kopiowane z powrotem z
VRAM do pamięci RAM systemu (`hwdownload`), zanim dotrą do wspólnego ring `LunaBridgeFrames` i NDI. Na
słabym iGPU dwie kamery działające z `--hwdec` oznaczają, że ten odczyt zwrotny przebiega dwukrotnie po tej samej magistrali PCIe — dla
720p30 czyste dekodowanie na CPU (`off`) może dać mniejsze obciążenie magistrali i stabilniejszą liczbę klatek niż `--hwdec`.

**Zmiana w aplikacji:** *Usługi i połączenie → Jakość obrazu usługi* → wybierz profil → **Zastosuj**.
Lista jest ustawiona na **rzeczywisty** stan (patrz §5): jeśli potok *i* rozmiar nie pasują do
żadnego profilu, nic nie jest wstępnie zaznaczone, a wiersz poniżej mówi, co usługa naprawdę
zgłasza. **Zastosuj** wymaga uprawnień administratora (UAC) i uruchamia usługę ponownie — obraz zanika
na kilka sekund. **Następnie podgląd, kamera wirtualna i NDI same przejmują nowy rozmiar obrazu**
— aplikacja nie wymaga ponownego uruchomienia; podgląd przebudowuje się sam do nowego rozmiaru. Wpis kamery w
Teams/OBS pozostaje; kamera wirtualna **nie** jest tworzona ponownie, ponieważ jej ponowne utworzenie
pozostawiłoby zduplikowane wpisy.

**Zmiana w terminalu** (ten sam skrypt, który wywołuje przycisk):

```powershell
# 1080p, Lanczos, dekodowanie GPU
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, Lanczos na CPU + wyostrzanie CAS
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# podejrzyj, nic nie zmieniaj
.\Set-LunaBridgeQuality.ps1 -DryRun

# powrót do domyślnych (720p, bez filtrów)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# bez ponownego uruchomienia (nowe flagi zadziałają przy następnym starcie usługi)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skrypt wymaga **uprawnień administratora** (zapisuje do rejestracji usługi). Zmienia tylko
flagi jakości; nazwa kamery, karta Wi-Fi, nazwa NDI i wszystko inne w rejestracji pozostają
bez zmian. Zapisuje dziennik w `C:\ProgramData\LunaBridge\quality.log`.

**W czasie instalacji lub aktualizacji** `Install-LunaBridge.ps1` przyjmuje te same ustawienia (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Aktualizacja
**bez** tych przełączników zachowuje to, co usługa już miała — ustawienie przetrwa aktualizacje,
a odinstalowanie usuwa je razem z usługą.

**Dwie szczere uwagi.** Skalowanie w górę nie wymyśla żadnego detalu: źródło pozostaje 720p, a zysk to *jeden* dobry
krok skalowania za pomocą Lanczos zamiast drugiego, taniego wewnątrz Teams lub OBS, plus wyostrzanie CAS
przeciwko miękkości, którą pozostawia kompresja Wi-Fi. 1440p/2160p czynią obraz większym, a nie
lepszym. A flagi **muszą** pasować do rozmiaru obrazu ring — dlatego kamera wirtualna odczytuje
rozmiar z nagłówka ring i ogłasza dokładnie to, co produkuje usługa; rozmiar zmieniony
ręcznie bez restartu usługi daje brak obrazu.

**Dwie kamery:** ustawienie należy do *jednej* usługi każda. Dla kamery 2 wybierz usługę `LunaBridge2`
(`-ServiceName LunaBridge2`) albo przełącz kamerę na liście kamer w aplikacji — lista pokazuje wtedy
wartości tej kamery.

---

## 19. Presety, Stream Deck/Companion i tally

### Presety (stałe pozycje kamery)

Sześć slotów na kamerę. Każdy slot to przycisk w pasku nad osiami: **kliknięcie lewym przyciskiem przywołuje**,
**kliknięcie prawym** otwiera menu (przywołaj, zapisz/nadpisz, zmień nazwę, wyczyść). Przycisk **Bieżąca pozycja na slot**
zapisuje bieżącą pozycję do wybranego slotu.

Preset zapamiętuje **obrót, pochylenie, krok zoomu i obiektyw** (szerokokątny lub tele). Obiektyw jest ustawiany
jako pierwszy, ponieważ teleobiektyw przesuwa całe okno zoomu — „6×” z obiektywu szerokokątnego to potem inny
rozmiar obrazu. Krok zoomu jest stosowany tylko wtedy, gdy mieści się w zakresie ogłoszonego obiektywu;
w przeciwnym razie zoom pozostaje bez zmian, a ruch i tak jest poprawny.

**Przechowywany jest pomiar.** Przy zapisie aplikacja odczytuje kąt z kamery
zamiast przyjmować położenie suwaka: suwak to ostatnie *polecenie*, którego śpiąca głowica nigdy
nie wykonała. Po ręcznym ruchu na gimbalu żaden preset nie odpowiada już rzeczywistemu kątowi —
podświetlenie slotu znika wtedy samo, zamiast świecić dalej.

Presety należą **do kamery**, a nie do listy: są przechowywane pod nazwą potoku usługi.
Dwie kamery mają więc osobne zestawy, a zmiana nazwy kamery w interfejsie ich nie gubi. Znajdują się
w `settings.json` obok pozostałych ustawień.

| Klawisz | Efekt |
|---|---|
| `Ctrl+1` … `Ctrl+6` | przywołaj preset 1–6 (także klawiatura numeryczna) |
| `Ctrl+R` | rozpocznij/zatrzymaj nagrywanie |

Skróty działają, dopóki okno główne ma fokus — niezależnie od tego, które pole jest zaznaczone.

### Lokalny punkt kontrolny (Stream Deck, Companion)

Niewielka usługa HTTP na **`127.0.0.1`**, domyślnie **wyłączona**. Włącz ją w **Ustawieniach**
(„Lokalny punkt kontrolny”, domyślny port **17823**). Nasłuchuje wyłącznie na 127.0.0.1, więc nie jest
dostępna z zewnątrz; program, który otwiera port, robi to tylko na wyraźne żądanie.

| Wywołanie | Efekt |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | przywołaj preset |
| `POST /api/recording/start` | rozpocznij nagrywanie |
| `POST /api/recording/stop` | zatrzymaj nagrywanie |
| `POST /api/recording/toggle` | przełącz nagrywanie |
| `POST /api/tracking/toggle` | przełącz deep tracking |
| `POST /api/patrol/start` | rozpocznij ruch (punkty końcowe i prędkość z ustawień) |
| `POST /api/patrol/stop` | zakończ ruch (nie pauza — pilot nie ma przycisku wznowienia) |
| `POST /api/patrol/toggle` | przełącz ruch |
| `POST /api/replay/save` | zapisz bufor natychmiastowej powtórki |
| `GET /api/status` | stan jako JSON |

Odpowiedzi są w formacie JSON — także błędy, dzięki czemu `curl | jq` nie zadławi się stroną HTML. Nieznana ścieżka daje
`404`, niewłaściwy czasownik `405` (`GET /api/recording/start` niczego nie przełącza), preset spoza zakresu 1–6
`400`. Stan pochodzi z tego samego odpytywania, które pokazuje okno; polecenia aktualizują go natychmiast, więc
zapytanie zaraz po `POST` nie zgłasza stanu sprzed niego. Pola, których usługa nie zna,
są **pomijane** w JSON, zamiast zgłaszać `0` — „nieznane” i „0 %” to różne
stwierdzenia.

```powershell
# podejrzyj
curl.exe -s http://127.0.0.1:17823/api/status | jq

# przywołaj preset 3, przełącz nagrywanie
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# ruch wahadłowy włącz i ponownie wyłącz
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

W **Bitfocus Companion** wystarczy przycisk *Generic HTTP* z `POST` do
`http://127.0.0.1:17823/api/preset/3`; pole stanu odczytuje `GET /api/status` i pokazuje
np. `Recording` lub `Tally`. **Uwaga:** `/api/replay/save` zapisuje buforowane sekundy jako klip na
dysku — **usługa** musi w tym celu działać z `--replay-seconds <seconds>`. Bez bufora wywołanie
szczerze odpowiada `409` z podaniem przyczyny (`der Dienst läuft ohne Instant-Replay-Puffer`) zamiast
zgłaszać sukces; zapisana ścieżka znajduje się w `Detail`. Patrz rozdział 24.

### Wskazanie nagrywania i tally

Na obrazie podglądu aplikacja pokazuje to, co zgłasza kamera i odbiornik NDI:

| Wskazanie | Znaczenie |
|---|---|
| czerwona ramka + `REC` | kamera nagrywa |
| zielona ramka + `PROGRAM` | odbiornik NDI ma obraz na antenie (OBS DistroAV, vMix, TriCaster) |
| pomarańczowa ramka + `PODGLĄD` | odbiornik NDI pokazuje go w podglądzie |

Tally pochodzi z `NDIlib_send_get_tally` w nadajniku NDI usługi i pojawia się również w
`GET /api/status` (pole `Tally`). Jeśli środowisko uruchomieniowe NDI jest nieobecne albo usługa nie zgłasza
nic na temat tally, aplikacja **nie** pokazuje żadnej ramki: zielona ramka byłaby tu twierdzeniem, a „nikt nie
przechwytuje” i „nie wiem” to nie to samo.

---

## 20. Telemetria sprzętowa kamery (akumulator, karta SD, temperatura)

Wiersz **Sprzęt:** na pasku stanu pokazuje to, co kamera zgłasza o sobie samej — a nie to, co
zakłada LunaBridge:

| Odczyt | Źródło wewnątrz kamery |
|---|---|
| `akumulator 99 %` | powiadomienie 8195/8196 (`BatteryInfo.level`); bez pola skali wartość jest już wartością procentową |
| `z sieci` | `power_type = ADAPTER_` w tej samej wiadomości — to zasilanie sieciowe |
| `akumulator 31 °C` | `BatteryInfo.temperature`, jeśli kamera je przesyła |
| `SD wolne 100 GB z 128 GB` | odpowiedź na `cmd 166` (`GetStorageResp`) albo powiadomienie 8198 |
| `brak karty SD`, `karta SD pełna`, `karta SD niesformatowana`, … | `card_state` z tej samej odpowiedzi |
| `można nagrać 1:30` | powiadomienie 8225 (`StorageEncRemainInfo.record_time`, pole 1) |
| `kamera 38 °C` | powiadomienie 8214 (`TempState.value`), z `gorąca!` przy `HIGH`/`HIGH_SHUTDOWN` |

**Co celowo nie jest pokazywane.** Jeśli kamera jeszcze nic nie zgłosiła, wiersz brzmi
`brak jeszcze raportu z kamery` — a nie 0. Różnica ma znaczenie: zgłoszone 0 % akumulatora oznacza „zaraz
padnie”, brak raportu oznacza „nie wiem”. Wyświetlacz, który zlewa oba te przypadki, przerwałby
nagranie, które wciąż trwa. Z tego samego powodu `GET /api/status` **pomija** nieznane pola
całkowicie, zamiast wysyłać je jako 0 lub zaślepkę null.

**Kolor.** Wiersz zmienia kolor na **pomarańczowy**, gdy akumulator spadnie poniżej 15 %, mniej niż 5 % karty jest
wolne, stan karty nie pozwala na nagrywanie albo temperatura zgłasza `HIGH`. Pomarańczowy to
ostrzeżenie; samo nagrywanie jest **czerwone** (patrz §19). Skrypt sterujący może odczytać te same wartości z
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Dlaczego poziom karty jest odpytywany.** Akumulator przychodzi sam z siebie (8195); poziom karty już nie —
powiadomienie 8198 wyzwala się wyłącznie przy zmianie (karta włożona/wyjęta, formatowanie), a plik wciąż rośnie
podczas nagrania. Usługa pyta więc o `cmd 166` co 30 sekund, dopóki łącze działa, dzięki czemu
wartość ma najwyżej pół minuty.

**Stan weryfikacji.** Numery pól i wartości wyliczeniowe pochodzą ze zrzutu APK; dekoder jest
przypięty do bajtowo dokładnego przechwycenia prawdziwej wiadomości o akumulatorze i objęty testami jednostkowymi
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Porównanie **wyświetlanych** wartości z działającą
kamerą (akumulator, karta, temperatura) wciąż jest otwarte — do tego czasu: wiersz pokazuje tylko
to, co zostało zgłoszone, ale czy kamera rzeczywiście przesyła każdą wartość, nie zostało zmierzone.

## 21. Powiązanie Wi-Fi kamery z dokładnie jedną kartą

W **Karcie Wi-Fi** w ustawieniach znajduje się przycisk **Powiąż profil tylko z tą kartą**. Zapisuje
profil Wi-Fi kamery Windows na wybranej karcie i **usuwa go ze wszystkich innych
kart bezprzewodowych** — to krok, który w przeciwnym razie wpisałbyś ręcznie na liście Wi-Fi Windows: szukanie
SSID, wpisanie hasła i nadzieja, że wbudowana karta nie znajdzie kamery pierwsza.

**Dlaczego to porządkowanie jest właściwym sensem.** Profil zapisany bez `interface=` jest oferowany na
**każdej** karcie bezprzewodowej. Windows przedkłada wtedy punkt dostępowy kamery (192.168.42.x) nad sieć domową,
gdy tylko znajdzie się w zasięgu — połączenie internetowe urywa się w środku nagrania bez widocznej
przyczyny. Na komputerze z trzema kartami bezprzewodowymi (wbudowana, dwie USB) profil kamery trafia więc
na wszystkie trzy, choć należy tylko na jedną. To normalny przypadek po zamianie.

**Skąd pochodzą SSID i hasło.** Z **parowania** (§4). Bez niego przycisk nie zapisuje żadnego
profilu i mówi o tym. Karta LAN nie może przenosić profilu Wi-Fi; jeśli taka jest na liście, przycisk
odmawia, zamiast wywołać błąd netsh, który wygląda jak prawdziwy problem.

**Czytanie dziennika.** Każdy wiersz niesie rodzaj i wynik:

| Rodzaj | znaczenie |
|---|---|
| `Preflight` | sprawdzone lub uporządkowane **przed** zapisem (obejmuje zastąpienie starego profilu) |
| `OtherAdapter` | profil usunięty z innej karty (albo: nie był tam obecny) |
| `Import` | profil zapisany na wybranej karcie — dla wszystkich użytkowników, aby usługa mogła się połączyć |
| `Verify` | listy profili **odczytane zwrotnie** — tylko ten wiersz rozstrzyga |

Powód ostatniego wiersza: `netsh wlan add profile` zgłasza „powodzenie”, nawet gdy nic użytecznego
z tego nie wyszło, a jego kod wyjścia jest niewiarygodny. `Import/Ok` nie jest więc dowodem. Gotowe oznacza
`Verify/Ok` na karcie docelowej **oraz** `Verify/Ok` na każdej innej.

**Zastępowanie profilu — i co przycisk w oknie głównym robi inaczej.** Przycisk w ustawieniach
zastępuje istniejący profil; działające Wi-Fi kamery urywa się na chwilę. Uzasadnienie: hasło
z kamery jest miarodajne, profil z wcześniejszego parowania niesie stary klucz i zawodzi
komunikatem „nie można połączyć”, podczas gdy wszystko wygląda na skonfigurowane. Przycisk **Połącz Wi-Fi** w oknie głównym
działa inaczej: tworzy **brakujący** profil (ta sama sekwencja, potem ponowne połączenie), ale zostawia
**istniejący** w spokoju — dzięki temu kliknięcie nie zrywa działającego łącza. Ustawia cokolwiek tylko wtedy, gdy
karta jest tą **powiązaną w ustawieniach**: tylko wówczas SSID, karta i GUID karty
dowodnie do siebie należą. W przypadku drugiej kamery tylko usługa zna jej kartę — nic nie jest
tam zapisywane, zamiast umieszczać profil pierwszej kamery na niewłaściwej karcie.

**Lista wyboru pokazuje tylko karty, które mogą przenosić profil.** Wirtualne karty `LAN-Verbindung*`,
które Windows umieszcza obok każdej karty Wi-Fi (Wi-Fi Direct), zgłaszają się jako bezprzewodowe, ale nie ma ich na
liście: profil na takiej karcie nigdy nie jest używany. To, co pozostaje na liście, ma znaczenie —
karta wbudowana i klucze USB.

**Czego przycisk nie robi.** Nie instaluje żadnego sterownika, nie zmienia nazwy żadnej karty i nie dotyka
parowania BLE. **Usługa** przejmuje wybraną kartę dopiero wtedy, gdy **zapiszesz** ustawienia (wiąże przez
`--if-guid`, patrz §8).

**Stan weryfikacji.** Sekwencja jest testowana wobec symulowanego `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): kolejność, czyszczenie pozostałych kart,
zastąpienie oraz kroki weryfikacji. Zmierzone na rzeczywistej konfiguracji (2026-12-05, trzy karty
bezprzewodowe): po powiązaniu kamera 1 (`WLAN 3`) przenosi dokładnie `Luna Ultra XXXXXX.OSC`, kamera 2
(`WLAN 4`) dokładnie `Luna Ultra 9SVKRS.OSC`, a karta internetowa (`WLAN 2`) **nie** przenosi żadnego profilu
Luna; obie usługi zgłaszają potem `connected=True` przy 30 fps. Niezmierzony pozostaje
przypadek „zamień kartę i powiąż od razu” — tam dowiedziona jest **kolejność**, natomiast zachowanie Windows
przy imporcie na **świeżo podłączoną** kartę USB nie jest.

## 22. Wyciąganie nagrań z karty pamięci kamery

Przycisk **Nagrania…** w nagłówku okna głównego (obok **Ustawień**) otwiera przeglądarkę
klipów: filmy, które leżą na karcie **wewnątrz kamery** — obejrzyj je i ściągnij na
komputer bez wyjmowania karty.

| Kolumna | Źródło |
|---|---|
| `Plik` | `GET_FILE_LIST` (cmd 13) — **jeden** wiersz na nagranie, choć na karcie leżą dwa pliki (patrz poniżej) |
| `Nagrano` | `GET_FILEINFO_LIST` (cmd 38); jeśli kamera milczy, wzięte z **nazwy pliku** kamery — oznaczone `(z nazwy pliku)` |
| `Długość` | tylko cmd 38 — w przeciwnym razie `–`, nigdy nie zgadywana |
| `Rozmiar` | odpowiedź nagłówkowa usługi plików kamery, uzupełniana po pokazaniu listy |

**Lista przechodzi przez usługę; pobieranie idzie prosto do kamery.** Kamera dopuszcza
dokładnie **jednego** klienta sterującego: gdyby przeglądarka połączyła się drugi raz, kamera porzuciłaby
działającą sesję na żywo (zmierzone 2026-12-06 — obraz padł). Lista jest więc pobierana przez
**usługę** we własnej sesji (cmd 13/38 przez kanał sterowania); tylko same pliki idą
bezpośrednio do kamery, przez jej usługę plików HTTP (`192.168.42.1`). Ta usługa obsługuje też zakresy
bajtów (Range).

**Dwa pliki, jedno nagranie.** Obok każdego nagrania kamera zapisuje `VID_*.mp4` i jego
kopię w niskiej rozdzielczości `LRV_*.lrv` (materiał podglądowy aplikacji telefonicznej) — ten sam znacznik czasu na obu.
Przeglądarka scala je w **jeden** wiersz; rzeczywisty plik `VID_*.mp4` jest tym, co jest pokazywane i pobierane.

**Dlaczego rozmiar wymaga obejścia.** `HEAD` jest odpowiadany kodem `405 Not Allowed` (nginx 1.24.0) —
zapytanie o rozmiar wyłącznie przez nagłówek tam nie istnieje. Wysyłane jest więc żądanie o **jeden**
bajt (`Range: bytes=0-0`); kamera odpowiada `206 Partial Content` z
`Content-Range: bytes 0-0/<total size>`. Treść nigdy nie jest czytana — przez sieć przechodzą tylko nagłówki. Rozmiary
są pobierane **po** pojawieniu się listy (po sześć naraz), więc kamera, która nie zgłasza długości, nie wstrzymuje
listy; bez odpowiedzi rozmiar pozostaje `nieznany`.

**Pobieranie.** Wybierz folder docelowy (domyślnie: folder Wideo użytkownika), a następnie **Pobierz wszystko…** albo
**Pobierz wybrane…**. Gdy nic nie wybrano, **Pobierz wybrane…** pobiera wszystko. Pliki są
zapisywane **jeden po drugim** — kamera powinna nadal transmitować obraz podczas zapisu:

- Plik jest najpierw zapisywany do `<target>.part` i zmieniany na docelową nazwę dopiero po ostatnim bajcie. Przerwanie (kamera
  zniknęła) pozostawia więc oczywiście **niedokończony** plik `.part`, a nigdy połowiczny MP4, który wygląda na kompletny.
  **Anuluj** robi dokładnie to — plik `.part` pozostaje jako dowód.
- Nazwa, która jest już zajęta, otrzymuje dopisek ` (1)`: pobieranie nigdy nie nadpisuje istniejącego
  nagrania.
- Każdy plik jest raportowany osobno, nigdy jako partia: plik, który zawiedzie w środku listy, nie uchodzi za
  sukces. Na końcu wiersz brzmi `x of y saved to <folder>` plus liczba niepowodzeń.

**Nic na karcie nie jest zmieniane.** Nie ma tu usuwania, zmiany nazwy ani nadpisywania — tylko odczyt i
pobieranie.

**Stan weryfikacji.** Zmierzone wobec rzeczywistej kamery (2026-12-06, kamera 1, prawdziwa karta mieszcząca
39 nagrań): `cmd 13` zwraca 78 wpisów (`VID_*.mp4` + `LRV_*.lrv` na nagranie), `cmd 38` milczy
— stąd data pochodzi z nazw plików, a **długość** pozostaje otwarta. Pobieranie tą samą
ścieżką zostało przeprowadzone na żywo: **53.4 MB**, bajtowo dokładnie taki rozmiar, jaki kamera ogłosiła w `Content-Range`.
Objęte testami jednostkowymi (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: grupowanie, budowanie nazw, kolizja nazw, przepływ `.part`) oraz
przełącznikami `--filelist`, `--filesize`, `--download` programu `LunaBridge.Probe`.

**Co celowo wciąż brakuje.** **Miniatury** z potoku rozszerzeń **nie są**
zaimplementowane — lista pokazuje nazwę, datę, długość i rozmiar, bez klatki nieruchomej. A dopóki kamera
nie odpowiada na cmd 38, kolumna `Długość` pozostaje pusta; to właściwość kamery, a nie
przeoczenie.

---

## 23. Ruch wahadłowy i przesunięcie śledzenia

Dwa elementy obrazu, które należą do siebie: kamera ma się **poruszać sama** (obrót tam i z
powrotem między dwiema pozycjami) — a gdy podąża za osobą, ta osoba ma być **nie w samym
środku**, lecz prawidłowo skadrowana w kadrze. Oba znajdują się w zakładce **Kamera** okna głównego (w układzie
*Asystent* pod *Więcej*).

### Ruch wahadłowy („płynny ruch wahadłowy”)

Dwie zapisane pozycje, tam i z powrotem między nimi — powoli i równomiernie, bez skoków. Punktami końcowymi są
**sloty presetów**: wybierz *od* i *do* (1–6), plus `speed` w stopniach na sekundę i `dwell per end`
w sekundach. **Rozpocznij ruch** zaczyna, **Zatrzymaj ruch** kończy.

| Pole | Zakres | Domyślnie |
|---|---|---|
| Prędkość | 0.5 … 60 °/s (poniżej stoi w miejscu, powyżej to skok) | 6 |
| Postój na końcach | 0 … 3600 s | 3 |

**Dlaczego nie szarpie.** Ruch napędza **wirtualny drążek** kamery (`cmd 226 MOVE` z
ładunkiem `VirtualRC`, zwalniany pustym `VirtualRC`) zamiast łańcuchu kątów docelowych. Łańcuch
celów rozpoczyna świeże ramp-in/ramp-out dla każdego pojedynczego kroku i wygląda jak silnik krokowy; pchnięcie
drążka to polecenie **prędkości**, a głowica jedzie płynnie, dopóki nie zostanie zwolniona. Tempo wymiany zostało
zmierzone na urządzeniu (2026-12-07): drążek 10 → **0.68 °/s**, drążek 30 → **2.05 °/s**, drążek 60 →
**4.13 °/s**, czyli liniowo przy **0.0688 °/s na jednostkę drążka**. Jeśli kamera odrzuci polecenie jazdy,
dziennik to zgłasza (`Ruch: kamera odrzuciła polecenie jazdy (<reason>) — ruch działa, ale nie płynnie.`) zamiast udawać, że ruch jest płynny.

**Wstrzymanie zamiast walki.** Każdy ręczny ruch głowicy — **wyśrodkowanie**, przywołanie presetu, pociągnięcie suwaka
osi — **wstrzymuje** ruch, zamiast dwóch miejsc regulujących przeciwko sobie. To samo
dzieje się, gdy tylko włączy się **głębokie śledzenie**: głowica jest wtedy potrzebna. W obu przypadkach wiersz
stanu mówi, *dlaczego* został wstrzymany („ingerencja w głowicę”, „śledzenie działa”). Jedno kliknięcie **Zatrzymaj ruch** wznawia
w tym samym miejscu, drugie kończy go na dobre.

**Co nie działa.** Podczas ruchu punkty końcowe, prędkość i postój są **zablokowane** (zmiana
ich w trakcie zgięłaby działającą pętlę regulacji w połowie). *Od* i *do* nie mogą być tym samym
miejscem, a pusty slot jest zgłaszany, zamiast cicho do niego jechać. Ruch należy do
**kamery** — jego ustawienie leży w `settings.json` pod nazwą kanału usługi, a przełączenie kanału
je przejmuje (i wstrzymuje działający ruch).

### Przesunięcie śledzenia (kadrowanie podczas głębokiego śledzenia)

Głębokie śledzenie samo centruje śledzoną osobę. Jednak dla zasady trójpodziału osoba powinna
stać **obok** środka. Pole wyboru **Utrzymuj osobę na tym miejscu** to włącza, suwaki
`X` (prawo/lewo) i `Y` (góra/dół) ustawiają miejsce, a **Stałe pozycje** oferuje te same dziewięć
miejsc co aplikacja Insta360.

**Miejsce ustawia się raz; kamera utrzymuje je sama.** Zmiana wysyła `cmd 244 SET_PRESET_COMPOSITION`
**jednokrotnie** — polecenie niesie **punkt**, na którym ma siedzieć środek osoby (ułamek kadru, patrz
poniżej) wraz z **geometrią znacznika** aplikacji (`0.0591 × 0.1051`); od tego momentu własna
pętla regulacji kamery realizuje podążanie. W komputerze nie ma już zamkniętej pętli: wcześniejsza kompilacja wysyłała
małe kroki kątowe co 250 ms, a te takty odczytywały się dla kamery jako świeży start jej własnego
regulatora i powodowały drganie obrazu. Kamera nigdy nie raportuje kadrowania zwrotnie (nie ma
komunikatu `8318`), więc interfejs sam obserwuje prostokąt śledzenia `0x85`, aby sprawdzić, czy miejsce
faktycznie zostało osiągnięte.

**Przesunięcie jest w ułamkach kadru, a nie w stopniach.** `X = 0.15` oznacza „w prawo o 0.15
szerokości kadru” — i to pozostaje tym samym kadrowaniem, niezależnie od tego, czy jesteś na obiektywie szerokokątnym, czy przy 22×
tele; w stopniach ta sama wartość byłaby zupełnie innym obrazem przy zbliżeniu. Suwaki
działają w zakresie ±0.45 (przy 0.45 osoba siedzi niemal na krawędzi), a domyślnie 0. **Stałe pozycje** ustawiają
suwaki na jedno z dziewięciu miejsc; jest ono potem wysyłane przez dokładnie te same obliczenia co swobodna
regulacja.

| Stała pozycja | x | y |
|---|---|---|
| Lewo | 0.267 | 0.447 |
| Środek | 0.470 | 0.447 |
| Prawo | 0.674 | 0.447 |
| Lewy górny | 0.267 | 0.224 |
| Góra | 0.470 | 0.224 |
| Prawy górny | 0.674 | 0.224 |
| Lewy dolny | 0.267 | 0.671 |
| Dół | 0.470 | 0.671 |
| Prawy dolny | 0.674 | 0.671 |

(x w prawo, y w dół; to dziewięć punktów siatki aplikacji jako ułamki kadru.)

**Wiersz stanu** pod blokiem mówi, gdzie stoi miejsce:

| Wiersz | Znaczenie |
|---|---|
| `Przesunięcie wył.` | pole wyboru jest puste. |
| `Brak przesunięcia — kamera centruje samodzielnie.` | włączone, ale X i Y wynoszą 0. |
| `Oczekiwanie na głębokie śledzenie (prostokąt musi być widoczny).` | włączone, ale jeszcze brak prostokąta śledzenia. |
| `Ustawianie miejsca …` | polecenie jest w drodze. |
| `Utrzymywanie <spot> — kamera przekadrowała (<n>× ustawione).` | prostokąt śledzenia przeniósł się na miejsce. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | wysłane, ale prostokąt (jeszcze) się nie ruszył. |
| `Kamera nie potwierdziła miejsca — ponowna próba wkrótce (nie w rytmie pętli, aby obraz pozostał stabilny).` | nieudane ustawienie jest ponawiane z rosnącymi pauzami (0.6 s, potem do 4 s), a nie w takt pętli. |

**Zmierzone na urządzeniu (2026-12-07).** Przy celu na `x 0.267 / y 0.447` prostokąt osoby przesunął się
z `0.400 / 0.191` do `0.149 / 0.111` i ustabilizował ze środkiem na `0.295 / 0.454` — czyli na żądanym
miejscu, z dokładnością do setnej kadru. Górny rząd (`y 0.223`) jest przycinany na krawędzi kadru, gdy
prostokąt osoby jest wysoki: znacznik nie może go dosięgnąć, a kamera przypina go do góry — to
własne zachowanie kamery, a nie usterka klienta, i to samo pokazuje aplikacja. Ponieważ
kamera nigdy nie raportuje kadrowania zwrotnie (brak `8318`), „przyjęte” to nie „utrzymane”, dlatego
interfejs sam obserwuje prostokąt śledzenia i zapisuje „przekadrowała” albo „jeszcze nie przekadrowała w widoczny sposób”.
A lewa krawędź nie jest miejscem: polecenie chce punktu **środka** — wysłanie rozmiaru
osoby zamiast znacznika sprawia, że polecenie wygląda, jakby nic nie robiło.

### Przez lokalny punkt kontrolny

`POST /api/patrol/start`, `/api/patrol/stop` i `/api/patrol/toggle` przełączają ruch (§19). W
`GET /api/status` ich stan pojawia się jako pola **`Patrol`** („Pendelt Slot 1 ↔ Slot 3 …”, nieobecne,
gdy ruch jest wyłączony) oraz **`TrackingOffset`** („X +0.15 / Y 0”, nieobecne bez działającego przesunięcia) —
dzięki temu reżyserka odróżnia „wyłączone” od „usługa nie zna tego pola”.

### Stan weryfikacji

Oba są objęte **testami jednostkowymi** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): prostoliniowość i taktowanie ruchu, zawracanie i postój, wymuszona
pauza oraz obliczanie miejsca przesunięcia i przejścia stanów.

**Zmierzone na urządzeniu (2026-12-07).** Tempo wymiany drążka ruchu jest liniowe przy **0.0688 °/s na
jednostkę drążka** (drążek 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), a przesunięcie zmierzono wobec rzeczywistej
osoby: przy celu na `x 0.267 / y 0.447` prostokąt ustabilizował ze środkiem na `0.295 / 0.454`.
Otwarte pozostaje to, że są to pojedyncze pomiary — czy to samo zachodzi dla każdego kadrowania i
każdej osoby, jest następnym krokiem pomiarowym, a nie gotowym wynikiem.

---

## 24. Natychmiastowa powtórka na komputerze

Ostatnie sekundy z kamery siedzą w pamięci usługi i można je zapisać na dysk jako klip
jednym naciśnięciem przycisku — bez dotykania kamery i bez przerywania nagrania.

### Włączanie

Bufor jest **domyślnie wyłączony** (kosztuje pamięć; kto go nie potrzebuje, nie powinien za niego płacić).
Usługa włącza go dwoma przełącznikami:

| Przełącznik | Znaczenie |
|---|---|
| `--replay-seconds <n>` | długość okna w sekundach; `0` (domyślnie) oznacza **wyłączone** |
| `--replay-dir <folder>` | folder docelowy; domyślnie `Clips` obok pliku exe usługi |

Buforowane są **zakodowane** dane obrazu (HEVC), a nie zdekodowane klatki: 30 sekund to kilka
megabajtów zamiast kilku gigabajtów. Zapis tylko przepakowuje, **nie koduje ponownie** — klip
jest bit w bit tym, co dostarczyła kamera.

### Zapisywanie

Trzy sposoby na zrobienie tego samego:

* Przycisk **Zapisz powtórkę** w bloku *Nagrywanie* aplikacji (widoczny, gdy tylko usługa działa
  z buforem; bez bufora blok nie jest pokazywany wcale).
* Skrót **`Ctrl+Shift+R`** (sam `Ctrl+R` wciąż przełącza nagrywanie).
* `POST /api/replay/save` przez lokalny punkt kontrolny (§19) — np. ze Stream Deck lub Companion.

Klip zawsze zaczyna się od **klatki kluczowej**, więc jest dekodowalny od pierwszej klatki. Nazwa pliku
niesie moment zapisu (`Replay_2026-12-06_11-04-33.mp4`) — a to właśnie ludzie mają na myśli mówiąc „przed
chwilą”. Bufor **nie** jest czyszczony przy zapisie: dwie powtórki jedna po drugiej to normalny ruch, druga
nie może wyjść pusta.

Pod przyciskiem aplikacja pokazuje, ile jest aktualnie zbuforowane (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), ścieżkę ostatnio zapisanego klipu — albo powód niepowodzenia ostatniej próby (np.
„bufor jest pusty”, tuż po starcie).

### Stan weryfikacji

Bufor i remux są objęte **testami jednostkowymi** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
okno i limit bajtów, cięcie na klatce kluczowej, krótsze żądanie oraz klip bez klatki kluczowej (jest
wtedy oznaczany jako taki). Jeden test napędza remux **prawdziwym ffmpeg** na pliku testowym i sonduje
plik zwrotnie (ffprobe zgłasza HEVC 1280×720, pełny przebieg dekodowania się kończy).

**Powtórka nie została jeszcze wywołana wobec rzeczywistej kamery** — to następny krok pomiarowy.

---

## 25. Interfejs, schemat kolorów i przywracanie

### Trzy układy

Klienta można przearanżować w **Interfejsie** w nagłówku — **Asystent**, **Cockpit** i
**Studio**. Wszystkie trzy wywołują **te same funkcje**; różni się tylko układ, a wybór jest
zapamiętywany.

| Układ | Co pokazuje |
|---|---|
| **Asystent** | trzy najczęstsze czynności z przodu — **Rozpocznij nagrywanie** (podtytuł *na kartę kamery*, albo **Zakończ nagrywanie**, *trwa — zakończ tutaj*), **Zapisz ostatnie sekundy** (*natychmiastowa powtórka z obrazu na żywo*) oraz **Ustaw głowicę** (*wyśrodkuj, obudź lub przywołaj preset*). Wiersz stanu śledzi kamerę (`Sprawdzanie kamery …`, `Kamera <name> jest gotowa — obraz działa w <n> fps.`, `Kamera <name> jest połączona — obraz jeszcze nie napłynął.`, `Camera <name> is not connected — \"Connect Wi-Fi\" is under \"More\".`). Wszystko inne leży pod rozwijaczem **Więcej — głowica, presety, ścieżka obrazu, połączenie, diagnostyka**. |
| **Cockpit** | pełna tablica — treść za zakładkami **Kamera**, **Obraz**, **Diagnostyka** i **Dziennik**. To układ opisany w §5. |
| **Studio** | sterowanie po lewej, duży podgląd na żywo po prawej. |

### Schemat kolorów

Przełącznik **schematu kolorów** znajduje się w nagłówku (podpowiedź `Przełącz schemat kolorów (obecnie: …)`) i
przełącza cyklicznie **Jak w Windows**, **Jasny** i **Ciemny**. W ciemnym schemacie **paski tytułu** Windows są
malowane razem z oknem — w przeciwnym razie nad ciemnym oknem leżałby jasny pasek. Motyw jest
stosowany, zanim zostanie narysowane pierwsze okno, więc nic nie błyska na biało przy starcie.

### Przywracanie domyślnych w oknie

Każde okno ustawień ma przycisk **Przywróć domyślne**. Przywraca **pola tego okna** do ich
wartości domyślnych — nic więcej. Najpierw pyta: *„Przywrócić wszystkie pola w tym oknie do wartości domyślnych? Parowanie
z kamerą zostaje zachowane.”* Powiązanie z kamerą jest **zachowywane** (klucz Wi-Fi, sparowana kamera,
wybrana karta), a **nic nie jest zapisywane, dopóki nie naciśniesz Zapisz** — dziennik czyta wtedy *„Pola przywrócone
do wartości domyślnych — jeszcze nie zapisano.”* Przywracanie, którego nie chciałeś, można jeszcze odrzucić,
zamykając okno bez zapisywania.

Dla okna głównego patrz §5; dla ruchu wahadłowego i kadrowania podczas śledzenia patrz §23.

---

LunaBridge to niezależny projekt, niepowiązany z Insta360 (Arashi Vision Inc.).
„Insta360” i „Luna” to znaki towarowe Arashi Vision Inc., użyte tu wyłącznie w celach identyfikacyjnych.
Licencja: Apache-2.0.
