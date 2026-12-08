# LunaBridge sul Stream Deck

[Deutsch](README.de.md) | [English](README.md) | [Español](README.es.md) | [Français](README.fr.md) | [**Italiano**](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md)

Sette tasti per il client di LunaBridge: registrazione, inseguimento profondo, pattugliamento, salvare
il replay, i sei preset PTZ, un tasto di stato e uno che porta in primo piano la finestra del client.
Tutto passa per il punto di comando locale del client, `http://127.0.0.1:17823` — senza nuvola, senza
conto, senza secondo programma.

> Progetto indipendente. Né affiliato a Elgato o Insta360 (Arashi Vision Inc.), né da loro approvato
> o sostenuto. I nomi sono marchi dei rispettivi titolari e qui servono soltanto a identificarli.

## Cosa serve

- Windows 10 o 11, 64 bit.
- **Software Stream Deck 6.5 o più recente** di Elgato, con un deck collegato.
- LunaBridge installato **e in funzione** sullo stesso PC — è con il client che parla questo plugin.
  La telecamera qui non conta, il client sì.

## Installazione

1. Scaricare `com.lunabridge.control.streamDeckPlugin` dalla
   [pagina delle versioni](https://github.com/CaptRauti/LunaBridge/releases).
2. **Fare doppio clic sul file.** Stream Deck propone di installare il plugin — confermare.
3. La categoria **LunaBridge** compare nell'elenco delle azioni, a destra. Trascinare i tasti
   desiderati sul deck.

Questa è tutta l'installazione: non c'è un programma di setup separato e non servono diritti di
amministratore, il file si installa da solo. **Non è firmato**, quindi SmartScreen di Windows
avviserà una volta — *Ulteriori informazioni* → *Esegui comunque* è la risposta attesa.

Se si copia la cartella a mano, **chiudere Stream Deck del tutto e riavviarlo**: l'applicazione legge
la cartella dei plugin solo all'avvio.

## I sette tasti

Le etichette nell'applicazione sono in tedesco; questa tabella dice cosa fa ciascuno.

| Tasto nell'app | Una pressione fa | Stato |
| --- | --- | --- |
| **Aufnahme** (registrazione) | avviare / fermare la registrazione sulla telecamera | rosso finché la telecamera registra |
| **Tracking** | inseguimento profondo acceso / spento | blu finché l'inseguimento gira |
| **Pendelfahrt** (pattugliamento) | pattugliamento fra le due posizioni salvate, acceso / spento | giallo finché gira |
| **Replay speichern** | scrivere gli ultimi secondi dalla memoria del servizio in una clip | lampeggia 2 s |
| **Preset** | andare al preset N | — (N si imposta nelle impostazioni) |
| **Status** | sola visualizzazione; una pressione aggiorna subito | titolo `86% REC TRK`; faccia di avviso sotto il 15 % di batteria o finché la telecamera non è collegata |
| **LunaBridge öffnen** | portare in primo piano la finestra del client; avvia il client se non gira | — (percorso nelle impostazioni) |

Stato e titoli vengono dal client in funzione: il plugin interroga il punto di comando subito dopo
ogni pressione e poi una volta al secondo finché un tasto è visibile. Se il client non è raggiungibile,
il tasto di stato diventa grigio e i titoli mantengono il loro ultimo valore.

Una pressione su un tasto nell'applicazione apre a destra il suo **ispettore delle proprietà**: lì
stanno **Endpoint** (predefinito `http://127.0.0.1:17823`) e **Client path** (un'impostazione per tutti
i tasti), più il numero di preset per il tasto preset.

## Impostazioni

- **Endpoint** — cambiarlo solo se il client ascolta altrove. Senza barra finale.
- **Client path** — il tasto *LunaBridge öffnen* lo necesita solo se il client è installato in un
  posto insolito.

Senza percorso del client impostato, il plugin cerca
`%ProgramData%\LunaBridge\client\LunaBridge.Client.exe` (dove lo mette l'installatore di LunaBridge),
poi `%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. Se non trova nulla, il tasto mostra
**`Pfad fehlt`** invece di non fare nulla in silenzio.

## Quando qualcosa non va

| Cosa si vede | Causa e rimedio |
| --- | --- |
| il tasto di stato dice **offline** | il client non gira, o il punto di comando è sbagliato. Avviare LunaBridge, premere di nuovo. |
| manca la categoria **LunaBridge** | Stream Deck non ha letto la cartella dei plugin. Chiudere Stream Deck del tutto e riavviarlo. |
| un tasto mostra `Pfad fehlt` | nessun percorso del client impostato e nessuno trovato. Impostarlo nell'ispettore delle proprietà. |
| i tasti reagiscono ma la telecamera non fa nulla | il client gira ma non è collegato alla telecamera. Guardare il client di LunaBridge, non il deck. |
| un tasto preset non fa nulla | nessun numero di preset impostato, o quel preset è vuoto sulla telecamera. |

## Disinstallazione

Togliere il plugin nell'elenco dei plugin di Stream Deck stesso, oppure — con Stream Deck chiuso —
cancellare la cartella `%APPDATA%\Elgato\StreamDeck\Plugins\com.lunabridge.control.sdPlugin`.

## Buono a sapersi

- Le etichette dei tasti sono attualmente **in tedesco** in tutte le lingue, perché il plugin porta
  etichette tedesche; la tabella sopra le traduce. Etichette tradotte sono un passo successivo, non
  una promessa.
- Costruire, provare e pubblicare il plugin: [DEVELOPMENT.md](DEVELOPMENT.md) (in tedesco).

## Licenza

Apache-2.0, come LunaBridge stesso — vedi [LICENSE](../../LICENSE).