# LunaBridge na Stream Decku

[Deutsch](README.de.md) | [English](README.md) | [Español](README.es.md) | [Français](README.fr.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [**Polski**](README.pl.md)

Siedem klawiszy dla klienta LunaBridge: nagrywanie, śledzenie głębokie, ruch wahadłowy, zapis replay,
sześć presetów PTZ, klawisz stanu i jeden, który wysuwa okno klienta na wierzch. Wszystko idzie przez
lokalny punkt sterowania klienta na `http://127.0.0.1:17823` — bez chmury, bez konta, bez drugiego
programu.

> Projekt niezależny. Nie powiązany z Elgato ani Insta360 (Arashi Vision Inc.), przez nie nie
> zatwierdzony i nie wspierany. Nazwy są znakami towarowymi ich właścicieli i służą tu wyłącznie do
> oznaczenia.

## Co jest potrzebne

- Windows 10 lub 11, 64 bit.
- **Oprogramowanie Stream Deck 6.5 lub nowsze** firmy Elgato, z podłączonym deckiem.
- LunaBridge zainstalowany **i uruchomiony** na tym samym komputerze — z klientem rozmawia ten
  plugin. Kamera nie ma tu znaczenia, klient ma.

## Instalacja

1. Pobrać `com.lunabridge.control.streamDeckPlugin` ze
   [strony wydań](https://github.com/CaptRauti/LunaBridge/releases).
2. **Kliknąć dwukrotnie plik.** Stream Deck proponuje instalację pluginu — potwierdzić.
3. Po prawej w liście akcji pojawia się kategoria **LunaBridge**. Przeciągnąć wybrane klawisze na
   deck.

To cała instalacja: nie ma osobnego programu instalacyjnego i nie potrzeba uprawnień administratora,
plik instaluje się sam. **Nie jest podpisany**, więc SmartScreen Windows ostrzeże raz —
*Więcej informacji* → *Uruchom mimo to* to oczekiwana odpowiedź.

Kto kopiuje katalog ręcznie, musi **całkowicie zamknąć Stream Deck i uruchomić go ponownie**:
aplikacja czyta katalog pluginów tylko przy starcie.

## Siedem klawiszy

Etykiety w aplikacji są po niemiecku; ta tabela mówi, co robi każdy z nich.

| Klawisz w aplikacji | Jedno naciśnięcie robi | Stan |
| --- | --- | --- |
| **Aufnahme** (nagrywanie) | rozpocząć / zatrzymać nagrywanie na kamerze | czerwony, dopóki kamera nagrywa |
| **Tracking** | śledzenie głębokie włączone / wyłączone | niebieski, dopóki śledzenie trwa |
| **Pendelfahrt** (ruch wahadłowy) | wahanie między dwiema zapisanymi pozycjami włączone / wyłączone | żółty, dopóki trwa |
| **Replay speichern** | zapisać ostatnie sekundy z pamięci usługi do klipu | miga 2 s |
| **Preset** | przejść do presetu N | — (N ustawia się w ustawieniach) |
| **Status** | tylko wyświetlanie; naciśnięcie odświeża od razu | tytuł `86% REC TRK`; obraz ostrzeżenia poniżej 15 % baterii albo dopóki kamera nie jest połączona |
| **LunaBridge öffnen** | wysunąć okno klienta na wierzch; uruchamia klienta, gdy nie działa | — (ścieżka w ustawieniach) |

Stan i tytuły pochodzą z działającego klienta: plugin odczytuje punkt sterowania zaraz po każdym
naciśnięciu, a potem raz na sekundę, dopóki klawisz jest widoczny. Gdy klient jest nieosiągalny,
klawisz stanu staje się szary, a tytuły zachowują ostatnią wartość.

Naciśnięcie klawisza w aplikacji otwiera po prawej jego **okno właściwości**: są tam **Endpoint**
(domyślnie `http://127.0.0.1:17823`) i **Client path** (jedno ustawienie dla wszystkich klawiszy) oraz
numer presetu dla klawisza presetu.

## Ustawienia

- **Endpoint** — zmieniać tylko wtedy, gdy klient nasłuchuje gdzie indziej. Bez ukośnika na końcu.
- **Client path** — klawisz *LunaBridge öffnen* potrzebuje go tylko wtedy, gdy klient jest
  zainstalowany w nietypowym miejscu.

Bez wpisanej ścieżki klienta plugin szuka
`%ProgramData%\LunaBridge\client\LunaBridge.Client.exe` (tam kładzie go instalator LunaBridge),
potem `%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. Gdy nic nie znajdzie, klawisz pokazuje
**`Pfad fehlt`** zamiast w milczeniu nic nie robić.

## Kiedy coś nie działa

| Co widzisz | Przyczyna i rada |
| --- | --- |
| klawisz stanu pokazuje **offline** | klient nie działa albo punkt sterowania jest błędny. Uruchomić LunaBridge, nacisnąć ponownie. |
| brak kategorii **LunaBridge** | Stream Deck nie odczytał katalogu pluginów. Całkowicie zamknąć Stream Deck i uruchomić ponownie. |
| klawisz pokazuje `Pfad fehlt` | brak wpisanej ścieżki klienta i żadnej nie znaleziono. Wpisać w oknie właściwości. |
| klawisze reagują, kamera nic nie robi | klient działa, ale nie jest połączony z kamerą. Patrzeć na klienta LunaBridge, nie na deck. |
| klawisz presetu nic nie robi | nie ustawiono numeru presetu albo ten preset jest pusty na kamerze. |

## Odinstalowanie

Usunąć plugin na liście pluginów samego Stream Decka albo — przy zamkniętym Stream Decku — skasować
katalog `%APPDATA%\Elgato\StreamDeck\Plugins\com.lunabridge.control.sdPlugin`.

## Warto wiedzieć

- Etykiety klawiszy są obecnie **po niemiecku** w każdym języku, bo plugin przynosi niemieckie
  etykiety; tabela powyżej je tłumaczy. Przetłumaczone etykiety to następny krok, nie obietnica.
- Budowanie, testowanie i wydawanie pluginu: [DEVELOPMENT.md](DEVELOPMENT.md) (po niemiecku).

## Licencja

Apache-2.0, jak sam LunaBridge — patrz [LICENSE](../../LICENSE).