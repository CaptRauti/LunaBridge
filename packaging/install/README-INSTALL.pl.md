# LunaBridge — Instalacja na komputerze z Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [**Polski**](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge zamienia **Insta360 Luna Ultra** w zwykłą kamerę Windows. Komputer
pobiera obraz na żywo z kamery przez Wi-Fi, dekoduje go na GPU i
udostępnia w **dwóch** miejscach:

| Ścieżka kamery | Nazwa w aplikacjach | Przeznaczenie |
|---|---|---|
| **Media Foundation** (nowoczesna kamera wirtualna) | `LunaBridge (Windows Virtual Camera)` | Teams, Aparat, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, starsze aplikacje Win32 |

Obie pokazują ten sam obraz. Wybierz tę, którą oferuje Twoja aplikacja.

---

## 1. Wymagania

* Windows 10 **w wersji 2004 lub nowszej** (kompilacja 19041) albo Windows 11 — starsze
  kompilacje nie mają wirtualnej kamery Media Foundation
* komputer 64-bitowy, ~1 GB wolnego miejsca na C:
* uprawnienia administratora **tylko do instalacji** (usługa Windows + rejestracja COM)
* kamera włączona, komputer połączony z **własną siecią Wi-Fi** kamery (`Luna Ultra … OSC`)
* .NET nie jest potrzebny — aplikacje mają własne środowisko uruchomieniowe

> **Windows ostrzega przy starcie:** pliki nie są podpisane (brak certyfikatu
> podpisywania kodu). SmartScreen zgłasza „nieznanego wydawcę” — „Więcej informacji” →
> „Uruchom mimo to”. To jest oczekiwane.

## 2. Instalacja

1. Rozpakuj archiwum ZIP do **stałego** folderu, np. `C:\Temp\LunaBridge-<Version>`
   (instalacja bezpośrednio z archiwum ZIP działa, ale wtedy informacja o odinstalowaniu
   wskazuje na folder tymczasowy).
2. Kliknij dwukrotnie **`Install.cmd`** → potwierdź monit UAC.
3. Poczekaj, aż zakończy się (`=== installation succeeded ===`). Dziennik jest zapisywany
   do `C:\ProgramData\LunaBridge\install.log`.

Co robi instalator:

| Krok | Cel |
|---|---|
| Kopiowanie | `C:\ProgramData\LunaBridge` (`app\` usługa, `client\` interfejs, `bin\ffmpeg.exe`, filtr, biblioteka MF) |
| Rejestracja | kamera Media Foundation + filtr DirectShow, w całym systemie w `HKLM\SOFTWARE\Classes\CLSID` |
| Usługa | usługa Windows `LunaBridge`, autostart, ponowne uruchomienie po awarii, dziennik `service.log` |
| Skróty | menu Start + pulpit → `LunaBridge-Client` |
| Wpis | „Aplikacje i funkcje”, możliwość odinstalowania w ustawieniach Windows |

Inny adres IP kamery niż `192.168.42.1`? Wtedy w wierszu polecenia:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Wszystkie komunikaty są zgodne z językiem wyświetlania Windows. Wymuś go przez
`-Language de` lub `-Language en`. To samo dotyczy sprawdzenia:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Jakość obrazu (opcjonalnie)

Domyślnie usługa dostarcza **720p bez filtrów** — dokładnie ten obraz, który miałeś wcześniej. Jeśli
chcesz więcej, możesz to podać w czasie instalacji (ustawia to tylko flagi jakości usługi):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Przełączniki: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Aktualizacja bez tych przełączników zachowuje istniejące ustawienie.** Zmiana
później jest możliwa w każdej chwili w kliencie przez **Usługi i połączenie → Jakość obrazu usługi** (ten sam
skrypt `Set-LunaBridgeQuality.ps1`, jeden monit UAC, usługa uruchamia się ponownie). Szczegóły: instrukcja §18.

### Druga kamera (opcjonalnie)

Każda kamera potrzebuje **własnej karty Wi-Fi** — Windows nie może jednocześnie być w sieci domowej/biurowej
i w sieci kamery na tej samej karcie. Kto sparuje kamerę przez jedyną kartę Wi-Fi
komputera, traci internet na tej karcie.

1. Przyłącz drugą kartę Wi-Fi do sieci drugiej kamery (`Luna Ultra … OSC`).
2. Uruchom **`Zweite-Kamera.cmd`** z tego folderu (jeden monit UAC). Pyta o indeks
   karty — Enter przyjmuje 46. Klient pokazuje indeks w wierszu **Karta Wi-Fi** albo uruchom
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 pojawia się jako **`LunaBridge 2 Virtual Camera`** (DirectShow), wzgl. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Wybierz kamerę na górze klienta —
   wiersz **Karta Wi-Fi** pokazuje wtedy sieć *tej* kamery (`WLAN 4 (ifIndex 46)`).

Również w kliencie: **Pomoc** (skrócony przewodnik w aplikacji oraz pliki PDF z pakietu — działa
bez internetu, czyli także w sieci Wi-Fi kamery), **Eksportuj dzienniki (ZIP)** do zgłoszeń do pomocy technicznej (dziennik,
ustawienia, status obu kamer, dane karty i sieci, dzienniki usługi), **Sprawdzaj aktualizacje przy
starcie** z opcją *Sprawdź teraz* oraz **Odinstaluj** dla usługi i kamery wirtualnej.

## 3. Podłączanie kamery

1. Włącz kamerę (jej sieć Wi-Fi OSC uruchamia się dopiero wtedy). Połącz komputer z siecią Wi-Fi
   `Luna Ultra … OSC` **raz ręcznie** — wtedy Windows tworzy profil, a usługa później może
   korzystać tylko z istniejącego profilu.
2. Uruchom **`LunaBridge-Client`** (skrót na pulpicie). **Usługa sama przyłącza się przy
   starcie do zapisanej sieci Wi-Fi kamery** i zapisuje wynik w dzienniku, np.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Jeśli
   się nie powiedzie, dziennik zawiera ostrzeżenie z prostym wyjaśnieniem, np.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` lub
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (komunikaty usługi są po niemiecku).
3. Jeśli połączenie **później się zerwie**, naciśnij **`Połącz Wi-Fi`** w kliencie — bez
   ustawień sieci Wi-Fi w Windows. Nadal wymaga to sieci, która została **raz sparowana ręcznie**. Nie musisz
   jednak nic naciskać: **dopóki nie napływa obraz, usługa powtarza przyłączenie co
   minutę** (wyłącz to przez `--wlan-retry-sec 0`). Możesz więc włączyć kamerę później —
   usługa sama ją pobierze i zapisze w dzienniku
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Wiersze na górze pokazują stan: **Usługa**, **Kanał sterowania**, **Obraz** (fps, klatki),
   **Kąt głowicy**, **Karta Wi-Fi** (`WLAN 4 (ifIndex 46)`) i **Kamera**. Obok nich
   przyciski **Połącz**, **Uruchom/Zatrzymaj usługę**, **Uruchom ponownie/Zatrzymaj obraz**, suwaki głowicy kamery i
   **Pomoc** (skrócony przewodnik w aplikacji oraz pliki PDF z tego pakietu).

## 4. Wybieranie kamery w aplikacji

* **Teams / Aparat / przeglądarka:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** źródło „Video Capture Device” → `LunaBridge Virtual Camera`

Ustawienia domyślne (można zmienić w oknie właściwości DirectShow): jasność 116,
kontrast 128, nasycenie 128. Wartości znajdują się w
`C:\ProgramData\LunaBridge\procamp.txt` i przetrwają ponowne uruchomienia.

W **OBS** dostępna jest też opcja „Configure Video” z formatem/częstotliwością — niepotrzebna dla
LunaBridge: negocjacja zawsze daje NV12 w rozmiarze kamery (dlatego listy rozwijane formatu i
częstotliwości pokazują 0 pozycji). Obraz przychodzi zgodnie z konfiguracją.

## 5. Sprawdzanie i diagnostyka

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Pokazuje status usługi, rejestracje, pliki i ostatnie wiersze dziennika usługi.
Pełne sprawdzenie zawartości wraz z SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Przydatne miejsca, gdy coś jest nie w porządku:

* `C:\ProgramData\LunaBridge\install.log` — co zrobił instalator
* `C:\ProgramData\LunaBridge\service.log` — stan, próby połączenia, błędy
* Podgląd zdarzeń → Dzienniki systemu Windows → System → źródło `Service Control Manager`

**Kamera się nie pojawia?** Uruchom usługę ponownie
(`Restart-Service LunaBridge` w wierszu polecenia z uprawnieniami administratora) i uruchom ponownie
aplikację. Teams/Chrome czasami utrzymują zablokowaną kamerę wirtualną po zamknięciu.

## 6. Odinstalowywanie

`Uninstall.cmd` (potwierdź uprawnienia administratora) albo Ustawienia Windows → Aplikacje → „LunaBridge”.
Usuwa usługę, obie rejestracje i skróty.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Dzienniki, `procamp.txt` i ustawienia domyślnie pozostają — przydatne, jeśli chcesz tylko
przeprowadzić ponowną instalację.

## 7. Znane ograniczenia tej wersji

* Brak podpisywania kodu → ostrzeżenie SmartScreen dla instalatora, a aplikacje
  wyświetlają kamerę jako nieznanego producenta.
* **Jednoczesny strumień i podgląd wyświetlacza kamery** to wciąż otwarty cel
  projektu (aplikacja Android kamery potrafi jedno i drugie); w trybie Wi-Fi LunaBridge tylko
  strumieniuje obraz.
* Tylko 64-bitowy Windows; kamera wirtualna wymaga Windows 10 2004+.
* **Jakość obrazu** jest odczytywana przy **starcie usługi**: jej zmiana wymaga ponownego uruchomienia usługi
  (kilka sekund bez obrazu). Liczby dotyczące skalowania/GPU to pomiary ffmpeg
  kandydackich potoków, a nie pomiary przez ring; `vulkan` jest zaimplementowany, ale niezmierzony na
  komputerze NVIDIA.
* Jeden komputer na sesję kamery: gdy LunaBridge działa, aplikacja na telefonie nie powinna
  jednocześnie strumieniować.
