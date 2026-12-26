# LunaBridge — Manuale utente

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [**Italiano**](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Scegli uno dei sei look integrati o importa un file .cube. Regola l’intensità dell’effetto (0–100 %) per la fotocamera virtuale e NDI.

Scegli un look, disattiva il confronto e fai clic su «Apply to virtual camera and NDI». Per modificare il look, fai clic su «Disable output and edit». Se non lo disattivi prima, il look resta attivo in uscita fino al riavvio del servizio. Gli strumenti di monitoraggio sono visibili solo nell’anteprima.

Questo manuale copre **l'intero percorso dall'installazione a un'immagine funzionante**: l'abbinamento della fotocamera,
la connessione al suo Wi-Fi, l'invio dell'immagine a OBS/Teams, il movimento della testa, una seconda fotocamera,
l'aggiornamento automatico, la risoluzione dei problemi e la disinstallazione. Si riferisce a LunaBridge **1.1.5** e versioni successive.

* Copia stampabile: `User-Manual.pdf` (fornita nel ZIP accanto a questo file)
* Guida di installazione breve: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architettura e stato della fase: [`README.md`](../README.md)

---

## 1. Che cos'è LunaBridge

La **Insta360 Luna Ultra** invia la sua immagine dal vivo come flusso HEVC tramite il suo **Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge riceve questo flusso su un **secondo adattatore Wi-Fi**,
lo decodifica sulla GPU e lo pubblica come **fotocamera virtuale**.

| Percorso fotocamera | Nome mostrato alle applicazioni | destinato a |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, app Win32 più vecchie |

Entrambi i percorsi mostrano la stessa immagine. Scegli il dispositivo che l'applicazione offre.

Sono coinvolti due programmi:

* **Servizio Windows** (`lunabridge-service.exe`) — possiede in modo permanente il collegamento con la fotocamera. Funziona senza un
  utente connesso e si avvia automaticamente all'accensione.
* **Interfaccia di controllo** (`LunaBridge.Client`) — stato, abbinamento, cursori della testa, log, aggiornamenti. Puoi chiudere
  la finestra in qualsiasi momento — **l'immagine resta**, perché il servizio continua a funzionare.

---

## 2. Requisiti

| | |
|---|---|
| Sistema operativo | Windows 10 **2004 o successivo** (build 19041) o Windows 11, 64 bit |
| Disco | ~1 GB liberi su `C:` (programma, ffmpeg, runtime) |
| Diritti | **Amministratore solo per l'installazione** (servizio + fotocamera virtuale) |
| Wi-Fi | **due** adattatori Wi-Fi — vedi la nota seguente |
| .NET | **non richiesto** — le applicazioni includono il proprio runtime |

> **Importante: un adattatore Wi-Fi per fotocamera.** LunaBridge si associa a **un** adattatore (`--if-guid`,
> con `--if-index` come fallback) e mantiene in modo permanente la sua connessione all'AP della fotocamera. Usa un
> **secondo** adattatore (chiavetta Wi-Fi USB) e lascialo riservato esclusivamente alla fotocamera. Se abbini la fotocamera tramite
> l'unico adattatore Wi-Fi del PC, quell'adattatore perde la connessione a Internet — Windows non può trovarsi
> contemporaneamente nella rete domestica/d'ufficio e nella rete della fotocamera.
>
> **L'associazione segue il GUID dell'interfaccia dell'adattatore, non il suo numero.** Windows assegna il numero
> (`--if-index`) ex novo a ogni avvio — dopo un riavvio, una reinstallazione del driver o il ricollegamento della chiavetta
> USB lo stesso adattatore può improvvisamente portarne un altro, e il servizio non lo trova più
> ("kein Adapter mit ifIndex …", l'immagine resta nera). Il GUID non cambia. Il programma di installazione
> li scrive quindi entrambi nel servizio; un'installazione precedente che conosce solo `--if-index` viene
> aggiornata da sola alla successiva esecuzione.

---

## 3. Installazione

1. Scarica `LunaBridge-<version>-win-x64.zip` dalla
   [pagina delle release](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Estrai in una cartella **permanente**, ad es. `C:\Tools\LunaBridge-1.1.5`
   (non in `Temp` — le informazioni di disinstallazione puntano lì).
3. Fai doppio clic su **`Install.cmd`** e conferma la richiesta **UAC**.

Il programma di installazione verifica il pacchetto (SHA256), copia i file in `C:\ProgramData\LunaBridge`
(sottocartelle `app`, `client`, `bin`; anche impostazioni e log si trovano lì), registra il servizio Windows
e la fotocamera virtuale e crea i collegamenti nel menu Start e sul desktop. Una voce in **App e funzionalità**
compare anch'essa. Non esiste una seconda posizione: il programma funziona interamente da
`C:\ProgramData\LunaBridge`, e anche i collegamenti puntano lì.

> **SmartScreen.** I file binari non sono firmati (nessun certificato di firma del codice). Windows segnala un
> "editore sconosciuto" al primo avvio → **Ulteriori informazioni → Esegui comunque**. È previsto.

Il programma di installazione è bilingue (tedesco/inglese, in base alla lingua di visualizzazione di Windows) e ripetibile:
**una nuova installazione dal ZIP è il percorso di aggiornamento** (vedi §12).

---

## 4. Primo avvio

Ordine: **adattatore → abbinamento → connessione → immagine**. L'immagine compare non appena il collegamento è attivo.

### 4.1 Scegliere la scheda Wi-Fi per la fotocamera

1. Accendi la fotocamera (batteria, non solo ricarica).
2. Avvia il **LunaBridge Client** (menu Start) → **Impostazioni…**
3. Nel blocco **«Adattatore Wi-Fi per il collegamento alla videocamera»** scegli il **secondo** adattatore.
   «Mostra solo adattatori wireless» nasconde LAN/Bluetooth, «Ricarica» rilegge l'elenco.
4. **Salva**. La riga **Scheda Wi-Fi** della finestra principale mostra ora l'adattatore scelto incluso il suo
   `ifIndex` — è la mappatura «questa fotocamera si trova su questo adattatore».

In fondo alla stessa finestra, **Lingua** cambia l'interfaccia (tedesco/inglese); la modifica
ha effetto dopo la riapertura della finestra.

Senza una scheda Wi-Fi scelta non viene connesso nulla: la riga di stato resta su
«(nessun adattatore Wi-Fi selezionato — apri le impostazioni)».

### 4.2 Abbinare la fotocamera (Bluetooth LE)

Nelle **Impostazioni**, blocco **«Videocamera e abbinamento (Bluetooth LE)»**:

| Campo/pulsante | Significato |
|---|---|
| **Nome BLE** | facoltativo. La videocamera comunica solo la parte finale del suo numero di serie, ad es. `9SVKRS`. Lasciare vuoto = viene preso il dispositivo più forte che offre il servizio `BE80` e verificato tramite le sue informazioni sul dispositivo. |
| **SSID videocamera** | nome del Wi-Fi della videocamera, ad es. `Luna Ultra 9SVKRS.OSC`. Impostato durante l'abbinamento. |
| **Avvia abbinamento** | trova la videocamera via BLE e ne legge **SSID e password Wi-Fi**, memorizzando entrambi. |
| **Annulla** | annulla un tentativo di abbinamento in corso. |
| **Simulazione (senza videocamera)** | esecuzione di prova senza radio — solo per la risoluzione dei problemi. |

**La videocamera richiede l'approvazione sul proprio display — confermare lì.** Il registro di abbinamento mostra poi ad es.
`Abbinato: … · S/N … · Wi-Fi «Luna Ultra …OSC» (password letta, 12 caratteri)`. La password viene memorizzata
nelle impostazioni e **non** viene scritta nel registro.

### 4.3 Connessione

1. Nella finestra principale premi **Connetti** (avviene automaticamente all'avvio).
2. Se il Wi-Fi della videocamera non è ancora connesso, **il servizio vi si connette da solo all'avvio** (vedi §7) —
   oppure premi **Connetti Wi-Fi**.
3. **Canale di controllo: connesso (pipe '…')** e **Video: in esecuzione … fps** confermano il funzionamento.
4. Seleziona la fotocamera virtuale in OBS/Teams/Chrome (§1) — l'immagine è lì.

---

## 5. La finestra principale

La finestra può essere disposta in tre modi sotto **Superficie** nell'intestazione — **Assistente**, **Cockpit**
e **Studio** (tutte e tre offrono le stesse funzioni; il §25 le illustra). Accanto, il selettore dello **schema
colori** cicla **Come Windows** / **Chiaro** / **Scuro** e ridipinge le barre del titolo di Windows
insieme alla finestra.

Il resto di questo capitolo descrive la disposizione **Cockpit**. Il suo contenuto si trova dietro quattro schede —
la scheda **Fotocamera** contiene i controlli della fotocamera (stato, video, registrazione, tracking e testa), la
scheda **Immagine** le impostazioni immagine (§18), la scheda **Diagnostica** lo stato dell'immagine e del
flusso, e la scheda **Log** il registro. I campi del servizio e della connessione si trovano in un gruppo comprimibile
a sé stante **sotto le schede** (nella disposizione **Assistente** tutto tranne i tre grandi
pulsanti è sotto *Altro*).

### La disposizione Assistente

**Assistente** mette in primo piano le tre azioni più comuni:

| Pulsante | Sottotitolo |
|---|---|
| **Avvia registrazione** (o **Interrompi registrazione**, mentre è in corso) | *sulla scheda della fotocamera* / *in corso — interrompi qui* |
| **Salva gli ultimi secondi** | *instant replay dall'immagine dal vivo* |
| **Allinea la testa** | *centra, risveglia o richiama un preset* |

Al di sopra, una riga di stato segue la fotocamera — `Verifica della fotocamera …`, `La fotocamera <name> è pronta — l'immagine è attiva a <n> fps.`, `La fotocamera <name> è connessa — l'immagine è ancora in attesa.` o
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Tutto il resto — testa, preset,
percorso immagine, connessione, diagnostica e il registro — è ripiegato sotto il pannello espandibile **Altro — testa,
preset, percorso immagine, connessione, diagnostica**. **Cockpit** è la disposizione che il resto di questo
capitolo descrive; **Studio** colloca i controlli a sinistra e una grande anteprima a destra.

### Stato

| Riga | Significato |
|---|---|
| **Servizio** | stato del servizio: `Servizio Windows in esecuzione` / `Servizio Windows arrestato` / `avvio del servizio Windows …` / `arresto del servizio Windows …` / `nessun servizio Windows (build di sviluppo)` |
| **Canale di controllo** | il collegamento di questa finestra al servizio: `connesso (pipe '…')` o `non connesso — avvia il servizio, poi fai clic su Connetti` |
| **Video** | dimensione del ring, frame rate e frame scritti del percorso fotocamera attivo (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Angolo testa** | ultima posizione della testa letta (`roll 0,0° · pitch 0,0° · yaw 0,0°`); prima della prima «Leggi angoli» indica `(not in status — query with "Read angles")` |
| **Scheda Wi-Fi** | l'adattatore associato + `ifIndex` — è ciò che distingue due fotocamere; senza una selezione `(nessun adattatore Wi-Fi selezionato — apri le impostazioni)` |
| **Fotocamera** | fotocamera abbinata (nome/numero di serie) o `(non abbinato)` |
| **NDI** | stato dell'uscita NDI: `attivo (1 receiver)` / `attivo (waiting for receivers)` / `off` / `runtime not found` / `sconosciuto`. Finché il runtime è assente, un pulsante **Scarica runtime NDI** accanto alla riga apre la pagina ufficiale (ndi.video). Dettagli: §17. |
| **Hardware** | ciò che la **fotocamera stessa** segnala: `batteria 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Vengono mostrati solo i valori segnalati — se la fotocamera non ha ancora inviato nulla, vi si legge `ancora nessun dato dalla videocamera` invece di uno 0. La riga diventa **arancione** in caso di batteria sotto il 15 %, scheda quasi piena o temperatura del sensore elevata (una registrazione è rossa, un avviso è arancione — non confonderli). Gli stessi valori compaiono in `GET /api/status` quando l'endpoint di controllo locale è attivo. Dettagli: §20. |
| **Qualità immagine** | ciò che il servizio **effettivamente** calcola: `off`, o ad es. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. I flag risiedono nella registrazione del servizio e solo il servizio li conosce — l'app qui non fa che rispecchiarli. Un servizio troppo vecchio per conoscere il campo segnala `sconosciuto (servizio precedente)` invece di una riga ipotizzata. Dettagli: §18. |

### Video

* **Restituisci display** — restituisce il display alla fotocamera; il video in diretta si mette in pausa.
* **Recupera il video** — ripristina il video in diretta dopo che il display è stato restituito.
* Nota nella finestra: il display della fotocamera e l'immagine dal vivo si escludono a vicenda nella
  versione attuale di LunaBridge. Se **entrambi contemporaneamente** siano possibili è un **punto di verifica aperto** di questa
  fase del progetto (l'app Android della fotocamera sa fare entrambe le cose; per LunaBridge non è ancora stato misurato). Dettagli: §9.

### Registrazione e tracking

| Elemento | Effetto |
|---|---|
| **Avvia registrazione** / **Interrompi registrazione** | registrazione **sulla fotocamera** con le impostazioni definite lì — il video in diretta continua. La riga **Registrazione:** mostra `inattivo`, `registrazione <name>, <n> s` (spia rossa) e dopo l'arresto `Registrazione salvata: <path>` — quel percorso è **sulla fotocamera**, non sul PC. |
| **Avvia Deep Tracking** / **Interrompi Deep Tracking** | come una pressione sul joystick della fotocamera: la fotocamera cerca da sola il soggetto e lo segue. La riga **Deep Tracking:** mostra `off` o `attivo <values>`. |

### Anteprima live nell'app

* **Mostra anteprima** visualizza l'immagine della fotocamera **all'interno della finestra** (gli stessi frame di OBS, ma
  senza inviare nulla all'esterno). L'anteprima legge la stessa memoria immagine della fotocamera virtuale,
  per questo flusso, anteprima e registrazione funzionano contemporaneamente; il rettangolo monitorato viene disegnato sopra
  in rosso. Senza un'immagine indica `nessuna memoria video ancora dal servizio`.

Registrazione, Deep Tracking e anteprima in dettaglio: §10.

### Servizi e connessione (servizio, connessione, qualità immagine, geometria)

Questi pulsanti e campi si trovano nelle disposizioni **Cockpit** e **Studio** nel gruppo comprimibile
**Servizi e connessione — servizio, connessione, qualità immagine, geometria** sotto le schede; nella
disposizione **Assistente** sono sotto *Altro*. La scheda **Diagnostica** accanto mostra lo stato
dell'immagine e del flusso.

| Pulsante/campo | Effetto |
|---|---|
| **IP fotocamera** | predefinito `192.168.42.1` — modificare solo se la fotocamera risponde su un altro indirizzo. |
| **Connetti** | connette questa finestra al servizio in esecuzione (automatico all'avvio). |
| **Connetti Wi-Fi** | rimette l'adattatore di questa fotocamera sul Wi-Fi della fotocamera senza aprire le impostazioni Wi-Fi di Windows (usa il profilo Windows salvato). Il servizio lo prova già all'avvio — il pulsante serve per un collegamento caduto in seguito. |
| **Avvia servizio** / **Arresta servizio** | avvia/arresta il servizio Windows (l'avvio può richiedere privilegi di amministratore). Se è già in esecuzione, non accade nulla. |
| **Riavvia video** | primo soccorso quando l'immagine si blocca. |
| **Arresta video** | termina in modo pulito la trasmissione in diretta — la fotocamera riottiene il suo display. |
| **Qualità immagine del servizio** | un elenco a discesa di profili pronti all'uso (720p come prima, 1080p Lanczos, con/senza nitidezza CAS, con/senza GPU, 1440p) più il pulsante **Applica**. L'elenco è impostato sullo stato **effettivo** del servizio: un profilo viene preselezionato solo se pipeline *e* dimensione immagine corrispondono esattamente; altrimenti nulla è selezionato e la riga sottostante indica ciò che il servizio segnala — un profilo preselezionato erroneamente sarebbe un'affermazione su un'impostazione che non è in esecuzione. **Applica** richiede i privilegi di amministratore (UAC), riavvia il servizio (l'immagine cade per qualche secondo) ed è disponibile solo per la versione **installata**. Dettagli: §18. |

**Un'istanza per fotocamera.** Di norma il servizio è in esecuzione automaticamente in background.

### Testa della fotocamera

Trascina un cursore e rilascia — la testa si sposta in quella posizione. I cursori mantengono i valori
**richiesti**, la riga degli angoli sopra mostra la posizione **effettiva**.

| Elemento | Significato |
|---|---|
| **Panoramica** | −180° … +180°. 0° è in avanti, ±180° all'indietro. Tra circa −58° e −120° c'è un **settore bloccato** (fermo di fine corsa); i valori oltre (fino a −180°, posteriore sinistro) sono raggiungibili facendo clic direttamente. |
| **Inclinazione** | −60° … +90°. Sotto −60° la testa va contro il fermo di fine corsa, per questo il cursore termina lì. |
| **Obiettivo** | **Grandangolo** o **Teleobiettivo** — quale è montato. Il teleobiettivo sposta l'**intera** finestra dello zoom: da 4.5× a 22.5× invece di 1× a 15×. L'intervallo del cursore e i punti di ancoraggio seguono questa scelta. La lettura resta nella scala dell'obiettivo; il servizio la converte per la fotocamera (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), altrimenti la fotocamera non accetta il valore. |
| **Zoom** | 1× … 15× con il grandangolo, 4.5× … 22.5× con il teleobiettivo. La fotocamera ha punti di scatto fissi (grandangolo 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); nel mezzo l'intervallo è **continuo**. Lo stesso comando della barra dello zoom dell'app (cmd 9). L'obiettivo sale gradualmente invece di saltare — la riga sottostante mostra il valore **riletto dalla fotocamera**, letto finché si stabilizza. I valori al di fuori della finestra vengono **ignorati** dalla fotocamera, non limitati — per questo il cursore termina lì. |
| **Zoom 1×** (**Zoom 4.5×** con il teleobiettivo) | ritorno all'inizio della finestra dello zoom — il valore su cui la fotocamera stessa torna in caso di cambio di modalità. |
| **Leggi angoli** | rilegge la posizione attuale dalla fotocamera. |
| **Centro (0°/0°/0°)** | sposta la testa in posizione centrale. |
| **Sveglia testa** | risveglia una testa in sospensione. Una testa in sospensione **ignora i comandi di posizione** e segnala valori senza senso — prima risveglia, poi leggi. |
| **Muovi la testa in tempo reale mentre il dispositivo di scorrimento è premuto** | la testa segue mentre trascini (max. ~20 comandi/s); senza la spunta si muove solo al rilascio. |

Il rollio (rotazione) **non ha alcuna funzione** su questo dispositivo.

### Registro

Ogni azione e ogni risposta del servizio, inclusa l'automazione Wi-Fi. **Cancella** svuota il pannello,
**Scorrimento automatico** mantiene visibile la riga più recente.

### Versione, aggiornamento, log, disinstallazione, guida

| Elemento | Effetto |
|---|---|
| **Versione** | build installata (dal file `VERSION` accanto all'EXE). |
| **Controlla aggiornamenti all'avvio** / **Controlla ora** | cerca la versione più recente su GitHub e la installa su richiesta (§12). |
| **Guida** | apre la guida rapida all'interno dell'app: sei passaggi verso l'immagine, assistenza Wi-Fi, risoluzione dei problemi — più pulsanti per questo manuale in formato PDF e per la cartella in cui si trova. Funziona senza Internet, quindi anche nella WLAN della fotocamera. |
| **Esporta log (ZIP)…** | raccoglie il log dell'interfaccia, le impostazioni, lo stato della fotocamera, i dati dell'adattatore/della rete e i log del servizio in **un unico file ZIP** — è l'allegato per una richiesta di assistenza. |
| **Disinstalla…** | rimuove il servizio e la fotocamera virtuale; le impostazioni in `C:\ProgramData\LunaBridge` vengono conservate. |

---

## 6. Una seconda fotocamera (adattatore proprio, servizio proprio)

Ogni Luna Ultra riceve **un proprio adattatore Wi-Fi** e **un proprio servizio**; entrambe le fotocamere sono su
`192.168.42.1`, solo l'adattatore (`ifIndex`) le distingue.

1. Abbina la seconda fotocamera al **secondo** adattatore (impostazioni, §4.1/§4.2).
2. Esegui **`Zweite-Kamera.cmd`** dal ZIP **come amministratore**.
   Chiede solo l'**indice dell'adattatore** (predefinito `46` = `WLAN 4`) e l'**SSID della seconda
   fotocamera** (Invio = ricavare dai profili Windows salvati). Questo crea il servizio
   **`LunaBridge 2`** con la fotocamera virtuale `LunaBridge 2 Virtual Camera`.
3. Nel client passa da una fotocamera all'altra in alto (**Gestisci videocamera:**) — la riga **Scheda Wi-Fi**
   indica quale fotocamera si trova su quale adattatore.

> Due fotocamere su **un solo** adattatore non funzionano: Windows può trovarsi solo in una rete per adattatore.
> Il collegamento cade allora o l'abbinamento non porta a nulla.

Dal repository (sviluppo) questo corrisponde a
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) con `-IfIndex` e `-WlanSsid`.

---

## 7. Automazione Wi-Fi e collegamenti caduti

Il servizio possiede il collegamento con la fotocamera — anche attraverso i riavvii del PC.

**All'avvio del servizio:**

1. Il Wi-Fi della fotocamera è **già connesso** → nulla da fare, il registro lo dice
   (« … ist auf 'WLAN 3' bereits verbunden. »).
2. **Non è connesso** e l'SSID è noto (`--wlan-ssid`, impostato dal programma di installazione in base all'
   abbinamento) → viene effettuato il collegamento al **profilo Windows salvato** e il servizio attende il collegamento
   (predefinito fino a 20 s, `--wlan-timeout-ms`).
3. **Nessun** SSID è impostato → il servizio lo ricava dai profili Windows salvati. Se **due** reti
   della fotocamera sono salvate, **non tira a indovinare** — il registro elenca entrambe e indica l'interruttore:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Durante l'esecuzione — l'automazione si ripete:**

La connessione all'avvio è solo il primo tentativo. **Finché non arriva alcuna immagine**, il servizio riprova
di nuovo **una volta al minuto** (`--wlan-retry-sec`, predefinito `60`; `--no-wlan-retry` la disattiva) — così
puoi accendere la fotocamera più tardi senza premere nulla. Mentre l'immagine è in esecuzione, il servizio
non chiede nulla e non scrive nulla.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Solo il **primo** fallimento di una serie porta l'indicazione completa; le ripetizioni indicano solo il motivo
(questo manuale non si ripete ogni minuto). Una volta che funziona, la riga di connessione appare nel
registro — ora l'immagine può arrivare.

**Se il collegamento cade in seguito**, il pulsante **Connetti Wi-Fi** nella finestra principale lo ristabilisce —
senza le impostazioni Wi-Fi di Windows. La rete deve essere stata **connessa una volta manualmente**: Windows
salva il profilo al primo abbinamento, e solo tali profili possono essere connessi dal servizio.

**Messaggi nel registro** (quelli importanti — esattamente come mostrati nella finestra):

| Messaggio | Significato / cosa fare |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | connessione in corso. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | tutto ok, nessuna azione necessaria. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | connessione riuscita. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | la fotocamera non è mai stata connessa manualmente su questo adattatore (o l'SSID è scritto male). Le reti elencate devono appartenere alla fotocamera — altrimenti è selezionata la scheda Wi-Fi sbagliata. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adattatore mancante/disattivato o collegato a un altro PC. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | fotocamera spenta, fuori portata o il suo AP non è ancora attivo. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | abbina (§4.2) o inserisci l'SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows ha rifiutato la connessione (ad es. profilo danneggiato) — connetti la rete una volta manualmente, poi riprova. |

Il **servizio** segnala la stessa automazione nel proprio registro (`C:\ProgramData\LunaBridge\logs`,
prefissato con `[wlan ]`). Due di quelle righe sono importanti per la configurazione, perché avvengono all'avvio e
**non** compaiono nella finestra:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Altre righe del servizio: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

L'automazione **non sostituisce le impostazioni di Windows**: usa i profili esistenti ma non
ne crea alcuno. Dopo il primo abbinamento non hai più bisogno dell'elenco Wi-Fi di Windows.
Disattivala con `--no-wlan`.

---

## 8. Esecuzione senza l'interfaccia grafica (servizio manuale)

Il servizio è una normale applicazione Windows e può essere avviato direttamente:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Gli switch principali:

| Switch | Significato |
|---|---|
| `--ip` | indirizzo della fotocamera, predefinito `192.168.42.1` |
| `--if-index` | **adattatore Wi-Fi per questa fotocamera** — senza di esso, due fotocamere non possono essere distinte. Solo come fallback: il numero può cambiare dopo un riavvio |
| `--if-guid` | **associazione stabile dell'adattatore** — GUID di interfaccia dello stesso adattatore (`Get-NetAdapter \| fl InterfaceGuid`). Prevale su `--if-index`; se l'adattatore è assente, si applica l'indice |
| `--wlan-ssid` / `--wlan-profile` | connette la rete (profilo) della fotocamera all'avvio |
| `--wlan-timeout-ms` (predefinito 20000) / `--no-wlan` | tempo di attesa della connessione / disattiva l'automazione |
| `--wlan-retry-sec` (predefinito 60) / `--no-wlan-retry` | ripete la connessione durante l'esecuzione / nessuna ripetizione |
| `--ffmpeg` | percorso di `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | fotocamera virtuale |
| `--no-vcam` | solo flusso/decodifica, nessuna fotocamera virtuale (diagnostica) |
| `--log <file>` | file di log |
| `--no-rewake` | disattiva l'automazione di ri-risveglio della testa (§11) |
| `--no-stall` / `--no-stall-wake` | watchdog di blocco disattivato / senza la sequenza di risveglio (§9) |
| `--stall-rebuild <n>` | dopo n tentativi falliti, ricostruisce la sessione TCP (predefinito 6 ≈ 30 s, `0` = disattivato) |
| `--seconds <n>` | esce dopo n secondi (0 = continua) — per i test |

Senza `--service` lo stesso EXE viene eseguito come processo console e resta controllabile dall'interfaccia grafica.

---

## 9. Display e immagine dal vivo

* **Restituisci display** rilascia il display della fotocamera, **Recupera il video** lo riprende.
* All'avvio del live il servizio invia il comando **118 `{1:5}`** (apri la testa) e **mai**
  118 `{1:1}` (il «ripiega per l'album» dell'app).
* **Se la testa si ripiega comunque** (standby, immagine piatta/grigia) il servizio lo rileva da sé
  dai fotogrammi decodificati (`ParkedFrameDetector`) e risveglia di nuovo la testa — al massimo un tentativo ogni 15 s.
  Disattivare con `--no-rewake`.
* **Se l'immagine si blocca mentre il canale di controllo continua a rispondere** (il contatore `frames=` in
  `service.log` smette di crescere, `connected=True`, e la fotocamera conferma ogni comando), il percorso del live
  è bloccato **all'interno della fotocamera** — non è il ring, non la fotocamera virtuale, non il Wi-Fi. Il servizio
  scala da solo, un passo ogni 5 s: `cmd 1`, dal terzo tentativo anche la scala di risveglio
  (226/248/118), e da `--stall-rebuild` (predefinito: il sesto tentativo, cioè dopo circa 30 s) la
  **sessione TCP viene abbandonata e ricostruita**. Solo una nuova sessione ricostruisce il percorso del live
  della fotocamera (misurato il 2026-12-01: un blocco di sei minuti è terminato non appena è stata attivata una sessione nuova). Ogni passo viene
  registrato come riga `[stall]` (§14); disattivare con `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* La fotocamera si ripiega inoltre da sola tramite il suo timer **Auto Power Off** quando non è in corso alcuna sessione —
  impostalo su *Mai* sul dispositivo se la testa deve restare aperta.
* **Punto aperto da verificare:** se display della fotocamera e immagine dal vivo siano possibili **contemporaneamente**.
  È accertato che l'app Android della fotocamera sappia fare entrambe le cose insieme; per LunaBridge ciò non è
  stato misurato. La nota del cliente lo formula come una **proprietà del dispositivo** («Il display proprio della fotocamera
  e il video dal vivo si escludono a vicenda sul dispositivo — la fotocamera è progettata così, e
  l'app ufficiale si comporta allo stesso modo.») — finora è suffragato solo
  il riscontro relativo a **LunaBridge**; l'affermazione sul dispositivo stesso resta aperta finché non viene misurata.

---

## 10. Registrazione, Deep Tracking e anteprima dal vivo

Questi tre comandi pilotano la **fotocamera**, non il PC. Passano attraverso il servizio (§5, «canale di
controllo») — l'app propria della fotocamera **non** è necessaria. Con due fotocamere si applicano sempre a quella
selezionata in alto: seleziona la fotocamera, premi **Connetti**, poi usa i pulsanti.

### Registrazione

| Elemento | Effetto |
|---|---|
| **Avvia registrazione** | avvia la registrazione **sulla fotocamera**; l'immagine dal vivo continua a scorrere |
| **Interrompi registrazione** | la termina e segnala il nome del file; il file resta sulla fotocamera |
| **Registrazione:** | riga di stato con una spia: `inattivo` (spia grigia), `registrazione <name>, <n> s` (spia **rossa**), dopo l'interruzione `Registrazione salvata: <path>` (spia grigia) |

* **La registrazione avviene sulla fotocamera, con le impostazioni definite lì** (risoluzione, frequenza di fotogrammi,
  formato). LunaBridge invia solo «avvia»/«interrompi» — **non** esistono impostazioni di registrazione nell'app.
  Se vuoi il 4K o una frequenza di fotogrammi diversa, impostala sulla fotocamera.
* **Immagine dal vivo e registrazione non si escludono a vicenda** (misurato il 2026-12-04: ~30 fps
  invariati durante la registrazione, la sessione resta attiva). L'immagine inviata a OBS continua a scorrere.
* **Il file si trova sulla scheda di memoria della fotocamera, non sul PC.** Il percorso mostrato è
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — è volutamente inesistente nel file
  system di Windows. Per recuperarlo: collega la fotocamera tramite USB o usa l'app propria della fotocamera.
* **Il nome del file arriva come messaggio separato**, circa tre secondi **dopo** il comando di interruzione —
  non come sua risposta. Una riga brevemente vuota non è un errore.
* Se non è in corso alcuna registrazione, l'interruzione segnala `La registrazione non è in corso (…)`; il comando allora non
  fa nulla.

### Deep Tracking

| Elemento | Effetto |
|---|---|
| **Avvia Deep Tracking** | come **una pressione sul joystick della fotocamera**: la fotocamera cerca da sola il soggetto e lo segue |
| **Interrompi Deep Tracking** | ferma l'inseguimento |
| **Deep Tracking:** | `off` oppure `attivo <values>` con i valori riportati dalla fotocamera (`x=0.43 y=0.32 w=0.11 h=0.25`, tutti 0…1, relativi all'immagine) |

* **Rilevamento, non selezione manuale.** La fotocamera trova il soggetto tramite rilevamento di oggetti/volti.
  Disegnare a mano un rettangolo (scegliere un bersaglio) è un'altra cosa e qui non viene usato.
* **Dopo l'interruzione la fotocamera continua a rilevare** e segnala un rettangolo — ma **non segue più il
  soggetto**. La riga di stato torna a `off`. Interpretare «arriva un rettangolo» come «il tracking è in corso»
  è una lettura sbagliata di un tracking fermo.
* Subito dopo la connessione, l'avvio può arrivare **troppo presto**; la fotocamera lo rifiuta con un motivo
  (`Il tracking non si attiva (…)`). Basta premere di nuovo.
* Il rettangolo tracciato viene disegnato come **cornice rossa** nell'anteprima dal vivo (sotto) — solo mentre il tracking
  è in corso.

### Anteprima dal vivo nell'app

* **Mostra anteprima** visualizza l'immagine della fotocamera **all'interno della finestra** (circa 230 px di altezza) — per controllare
  inquadratura, messa a fuoco e tracking senza passare a OBS.
* L'anteprima legge **la stessa memoria video che riempie la fotocamera virtuale**; non effettua **una seconda richiesta
  video** alla fotocamera (la fotocamera scarterebbe una seconda richiesta). Per questo flusso, anteprima
  e registrazione avvengono contemporaneamente.
* Se indica `nessuna memoria video ancora dal servizio`, non è ancora stata costruita alcuna immagine — anteprima e
  flusso arrivano insieme. L'immagine viene solo visualizzata, **non** salvata e non inviata da nessuna parte; ciò che
  OBS/Teams ricevono è la stessa sequenza di fotogrammi.
* Le righe di log del servizio restano **in tedesco** anche nell'app in inglese (`service.log`), ad es.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Convivenza con la testa

* Testa in sospensione: premi prima **Sveglia testa**, poi **Leggi angoli** — il **valore riletto** è la
  prova, non la risposta al comando.
* Dopo un periodo di inattività più lungo la fotocamera si ripiega da sé; il servizio la risveglia all'immagine successiva (§9).
* Le posizioni sono indicate in gradi; raggiungibili sono pan −180…+180° (settore bloccato −58…−120°),
  tilt −60…+90°, roll senza funzione.

---

## 12. Aggiornamento

* **Automatico:** «Controlla aggiornamenti all'avvio» (predefinito) consulta la pagina di release su GitHub. Se esiste
  una build più recente, viene scaricata, il suo **checksum SHA256** verificato, l'archivio estratto e il
  programma di installazione avviato con UAC. LunaBridge viene arrestato prima e riavviato dopo. Le impostazioni in
  `C:\ProgramData\LunaBridge` vengono mantenute.
* **Manuale:** scarica il nuovo ZIP, estrailo, esegui `Install.cmd` — il programma di installazione riconosce l'installazione
  esistente e mantiene l'associazione all'adattatore (`--if-guid`, più `--if-index` come ripiego) e la destinazione Wi-Fi
  (`--wlan-ssid`). Se l'installazione esistente conosce solo `--if-index`, il programma di installazione
  ne ricava il GUID finché l'adattatore risponde ancora con quel numero.
  I file identici byte per byte non vengono toccati, ed è per questo che l'aggiornamento sopra un'installazione in esecuzione funziona.
* **Checksum non corrispondente** → **non** viene installato **nulla** (protezione contro download corrotti). Scarica di nuovo il
  ZIP dalla pagina di release.

---

## 13. Disinstallazione

* **Disinstalla…** nel client (rimuove servizio e fotocamera virtuale) **oppure**
* **`Uninstall.cmd`** dallo ZIP estratto **come amministratore** **oppure**
* **App e funzionalità** → *LunaBridge*.

Impostazioni, log e l'abbinamento memorizzato della fotocamera risiedono in `C:\ProgramData\LunaBridge` e vengono mantenuti
intenzionalmente — per una rimozione completa elimina manualmente quella cartella.

---

## 14. Log, diagnostica, assistenza

**`Diagnose.cmd`** (nello ZIP) raccoglie un rapporto di stato del PC (build di Windows, servizi,
adattatori, fotocamera virtuale) e lo scrive accanto allo script. **Esporta log (ZIP)…** nel client
raccoglie inoltre il log dell'interfaccia, le impostazioni, lo stato della fotocamera e i log del servizio.

Per una richiesta di assistenza allega **un** ZIP di esportazione e indica:

1. quale passo fallisce (installazione / abbinamento / Wi-Fi / immagine / fotocamera virtuale),
2. quale build della fotocamera (numero di serie) e quale adattatore (la riga `Wi-Fi adapter`),
3. il messaggio di log **alla lettera** — per problemi Wi-Fi la riga del §7 (il servizio registra in tedesco).

---

## 15. Risoluzione dei problemi

| Sintomo | Causa probabile | Rimedio |
|---|---|---|
| `Control channel: not connected` | servizio non in esecuzione | **Avvia servizio** (amministratore), poi **Connetti**. |
| Nessuna immagine in OBS/Teams | dispositivo sbagliato selezionato, o servizio arrestato | controlla l'elenco dei dispositivi (§1), **Riavvia video**. |
| L'immagine resta nera, testa ripiegata | fotocamera in standby | **Sveglia testa**, imposta `Auto Power Off` su *Mai*. |
| L'abbinamento non trova nulla | fotocamera spenta / BLE occupato / nome sbagliato | accendi la fotocamera, cancella il nome BLE, **Avvia abbinamento** di nuovo. |
| L'abbinamento riesce ma nessuna immagine | rete della fotocamera non connessa | premi **Connetti Wi-Fi**, controlla le righe di log nel §7. |
| Il Wi-Fi cade dopo lo standby | risparmio energetico dell'adattatore | Gestione dispositivi → **Gestione risparmio energia**: deseleziona «Consenti al computer di spegnere questo dispositivo». |
| Internet assente mentre la fotocamera funziona | fotocamera sull'unico adattatore Wi-Fi | usa un **secondo adattatore** (§2). |
| La seconda fotocamera non fornisce alcuna immagine | stesso adattatore, stesso ring | adattatore proprio + servizio proprio (§6). |
| Fotocamera virtuale assente dopo un aggiornamento | filtro non registrato | esegui di nuovo `Install.cmd` (amministratore). |
| Immagine obliqua, sdoppiata più volte, grigia (OBS/Teams/Zoom) | il flusso della fotocamera e il ring avevano dimensioni diverse — il filtro è progettato per un 1280×720 fisso | **Installa l'aggiornamento** (§12): dalla 1.1.7 il servizio ridimensiona il flusso alla dimensione del ring (stirato fino alla 1.1.8 — vedi la riga successiva). Se il ring non corrisponde ancora, il filtro mostra **nero** invece di un'immagine spostata e `service.log` indica entrambe le dimensioni («WARNUNG: Ring liefert …») — esporta i log (§14). |
| L'immagine si blocca, il canale di controllo risponde, `frames=` in `service.log` smette di crescere | la fotocamera non fornisce alcun video su questa sessione — il suo percorso del live è bloccato (non è un problema di Wi-Fi, ring o filtro) | Dalla **1.1.8** il servizio attende circa 30 s e ricostruisce da sé la sessione TCP (§9); prima di allora **Riavvia video** o riavvia il servizio. Traccia: righe `[stall]` nel log (§14). |
| Immagine stirata in orizzontale o compressa in verticale (proporzioni errate in OBS/Teams/Zoom) | la fotocamera non trasmette in 16:9 (ad es. 4:3 o verticale), mentre ring e filtro sono fissati a 1280×720. Fino alla **1.1.8** ffmpeg **stirava** con forza il flusso a 1280×720 | **Installa la 1.1.10** (§12): il servizio ridimensiona preservando le proporzioni e riempie il resto con **bande nere** — l'immagine è allora corretta, con nero ai lati (o in alto/in basso). Traccia: `[stat ] Hinweis: Kamera streamt WxH …` in `service.log` (§14). |
| Nulla è chiaro | — | **Esporta log (ZIP)…** e §14. |

---

## 16. File nel pacchetto

| File | Scopo |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | installazione / disinstallazione (amministratore) |
| `Install-LunaBridge.ps1` | il programma di installazione che `Install.cmd` richiama |
| `Zweite-Kamera.cmd` | crea il secondo servizio per la seconda fotocamera |
| `install-lunabridge2.ps1` | lo script che vi sta dietro (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | rapporto di stato del PC |
| `Set-LunaBridgeQuality.ps1` | modifica la qualità immagine di un servizio (flag + riavvio); è anche ciò che richiama il pulsante **Applica** nell'app (§18) |
| `VERSION` | versione del pacchetto (anche il client la mostra) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | questo manuale in PDF |
| `README-INSTALL.md` / `.en.md` | breve guida all'installazione |
| `THIRD-PARTY.md` / `.en.md` | licenze dei componenti di terze parti inclusi |
| `payload\` | programmi, ffmpeg, fotocamera virtuale; `payload\client\help\` contiene i PDF che apre il pulsante Guida |
| `payload\checksums.sha256` | checksum di tutti i file del pacchetto (il programma di installazione li verifica) |

## 17. Uscita NDI (OBS, vMix, DistroAV)

Ogni servizio annuncia inoltre la propria immagine sulla rete come **sorgente NDI** — nessun software
aggiuntivo, nessun secondo flusso dalla fotocamera. La sorgente si chiama

    MACHINENAME (LunaBridge)        fotocamera 1
    MACHINENAME (LunaBridge 2)      fotocamera 2

Il nome prima delle parentesi è il nome della macchina Windows; proviene dal runtime NDI, non da
LunaBridge. È esattamente quella stringa che selezioni in OBS (DistroAV/NDI) o vMix.

**Costo:** nessuno, finché nessuno guarda. Senza alcun ricevitore collegato il servizio non copia alcun
fotogramma e non invia nulla; solo quando un ricevitore si collega il ring viene letto. Osserva la riga **NDI:** nella
finestra principale:

| Display | Significato |
|---|---|
| `attivo (1 receiver)` | un ricevitore è collegato, i fotogrammi scorrono |
| `attivo (waiting for receivers)` | la sorgente è annunciata, nessuno sta guardando |
| `off` | uscita NDI disattivata (`--no-ndi`) |
| `runtime not found` | il runtime NDI manca su questo PC (gratuito da ndi.video) |
| `sconosciuto` | il servizio è precedente a questa funzione |

**Requisito:** il runtime NDI gratuito (NDI 5 o 6, «NDI Runtime» da ndi.video) sulla macchina che
esegue il servizio. Senza di esso LunaBridge continua a funzionare invariato — solo la riga NDI segnala
`runtime not found`. Finché è così, la finestra principale mostra un pulsante **Scarica runtime NDI**
accanto alla riga NDI; apre la pagina ufficiale di download (ndi.video). NDI Tools include il runtime
ed è gratuito. I ricevitori NDI devono cercare sulla normale LAN/WLAN — non all'interno della sottorete
AP isolata propria della fotocamera `192.168.42.0/24`.

**Disattivare o rinominare** — come il nome della fotocamera virtuale, un'impostazione definita all'installazione:

```powershell
.install-lunabridge.ps1 -NoNdi                    # nessuna sorgente NDI
.install-lunabridge.ps1 -NdiName "Luna Studio"    # nome della sorgente diverso
```

Senza argomenti NDI è **attivo** e porta il nome della fotocamera virtuale (`--vcam-name`), cioè
`LunaBridge` o `LunaBridge 2`. L'impostazione risiede nella registrazione del servizio; cambiarla in seguito
significa eseguire di nuovo lo script di installazione come amministratore.

**Due fotocamere, due sorgenti:** fotocamera 1 e fotocamera 2 vengono eseguite come servizi separati con ring separati
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — ed è per questo che in OBS compaiono due dispositivi NDI indipendenti,
ognuno dei quali può essere catturato singolarmente.

## 18. Qualità immagine (ridimensionamento, GPU, nitidezza)

La fotocamera invia **720p via Wi-Fi**. Il servizio decodifica HEVC e inserisce fotogrammi NV12 nel ring
condiviso da cui leggono la fotocamera virtuale, l'anteprima e NDI. *Come* lo faccia è un'impostazione
del servizio: il valore predefinito è esattamente il comportamento consueto, e su richiesta ridimensiona con Lanczos,
decodifica sulla GPU e applica una nitidezza adattiva al contrasto.

| Interruttore | Valori | Predefinito |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamento precedente) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | dimensione annunciata (ring, fotocamera virtuale, NDI) | `1280` / `720` |

**Montaggio a soffitto e specchiatura (`--flip`, `--mirror`).** `--flip on` ruota l'immagine di 180° — per
fotocamere appese a testa in giù a una trave o a un braccio. È una rotazione reale, non una specchiatura d'asse: il
servizio calcola `hflip,vflip`. `--mirror on` specchia orizzontalmente (`hflip`), per teleprompter e
configurazioni a specchio. Entrambe agiscono **prima** del ring condiviso, quindi vengono calcolate una sola volta e sono poi corrette
allo stesso tempo per fotocamera virtuale, NDI e anteprima — non tre volte.

Nell'app i due interruttori si trovano sotto **Servizi e connessione → Geometria immagine** («Ruota di 180° (montaggio a soffitto o su braccio)» e
«Specchia orizzontalmente»), con il pulsante **Applica geometria** subito sotto. Come il ridimensionamento e
la nitidezza appartengono alla registrazione del servizio, ma hanno un proprio pulsante: **Applica
geometria** scrive **solo** `--flip`/`--mirror` e riavvia il servizio (UAC) — dimensione, ridimensionamento e
nitidezza restano come sono, perché lo script riporta dalla registrazione esistente gli interruttori non specificati. Il
pulsante **Applica** nel blocco della qualità qui sopra scrive la geometria insieme al
profilo selezionato. Entrambi i pulsanti riavviano il servizio e richiedono i privilegi di amministratore. Finché
la geometria del servizio in esecuzione è sconosciuta, gli interruttori restano bloccati — meglio lasciarli stare
che annullare accidentalmente una rotazione esistente.

**Pan e tilt seguono la rotazione.** Con un'immagine ruotata l'app inverte automaticamente la direzione dei cursori e dei preset,
così «sinistra» va davvero a sinistra. Con un'immagine specchiata l'asse orizzontale è
invertito; con 180° entrambi gli assi. Questo vale per i cursori, i tasti freccia e i preset — un preset memorizzato
pilota sempre verso lo stesso punto dell'immagine, qualunque geometria sia in esecuzione.

**Nota pratica su `--hwdec cuda`:** con la decodifica hardware i fotogrammi decodificati vengono ricopiati dalla
VRAM nella RAM di sistema (`hwdownload`) prima di raggiungere il ring condiviso `LunaBridgeFrames` e NDI. Su una
iGPU debole, due fotocamere in esecuzione con `--hwdec` fanno sì che questa ricopia passi due volte sullo stesso bus PCIe — per il
720p30, una decodifica puramente CPU (`off`) può dare un carico di bus inferiore e una cadenza di fotogrammi più stabile di `--hwdec`.

**Modificarla nell'app:** *Servizi e connessione → Qualità immagine del servizio* → scegli un profilo → **Applica**.
La lista è impostata sullo stato **reale** (vedi §5): se pipeline *e* dimensione non corrispondono ad alcun profilo, nulla è
preselezionato e la riga sottostante indica ciò che il servizio segnala realmente. **Applica** richiede i privilegi di amministratore
(UAC) e riavvia il servizio — l'immagine cade per qualche secondo. **Successivamente anteprima,
fotocamera virtuale e NDI adottano da sé la nuova dimensione dell'immagine** — l'app non ha bisogno di un
riavvio; l'anteprima si ricostruisce da sé alla nuova dimensione. La voce della fotocamera in
Teams/OBS resta; la fotocamera virtuale **non** viene ricreata, perché ricrearla lascerebbe
voci duplicate.

**Modificarla in un terminale** (lo stesso script che richiama il pulsante):

```powershell
# 1080p, Lanczos, decodifica GPU
.Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, Lanczos CPU + nitidezza CAS
.Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# guardare, non modificare nulla
.Set-LunaBridgeQuality.ps1 -DryRun

# torna al predefinito (720p, senza filtri)
.Set-LunaBridgeQuality.ps1 -ResetQuality

# senza riavvio (i nuovi flag si applicano al prossimo avvio del servizio)
.Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Lo script necessita dei **privilegi di amministratore** (scrive nella registrazione del servizio). Modifica solo
i flag di qualità; nome della fotocamera, adattatore Wi-Fi, nome NDI e tutto il resto nella registrazione restano
come erano. Registra in `C:\ProgramData\LunaBridge\quality.log`.

**Al momento dell'installazione o dell'aggiornamento** `Install-LunaBridge.ps1` accetta le stesse impostazioni (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Un
aggiornamento **senza** quegli interruttori mantiene ciò che il servizio aveva già — l'impostazione sopravvive agli aggiornamenti,
e la disinstallazione la rimuove insieme al servizio.

**Due note oneste.** Il ridimensionamento non inventa alcun dettaglio: la sorgente resta 720p, e il guadagno è *un* buon
passo di ridimensionamento con Lanczos invece di un secondo, scadente, all'interno di Teams o OBS, più la nitidezza CAS
contro la morbidezza che la compressione Wi-Fi lascia dietro. 1440p/2160p rendono l'immagine più grande, non
migliore. E i flag **devono** corrispondere alla dimensione dell'immagine del ring — ed è per questo che la fotocamera virtuale legge
la dimensione dall'intestazione del ring e annuncia esattamente ciò che produce il servizio; una dimensione modificata a
mano senza riavvio del servizio non dà alcuna immagine.

**Due fotocamere:** l'impostazione appartiene a *un* servizio ciascuna. Per la fotocamera 2 scegli il servizio `LunaBridge2`
(`-ServiceName LunaBridge2`), oppure cambia fotocamera nell'elenco delle fotocamere dell'app — la lista mostra allora
i valori di quella fotocamera.

---

## 19. Preset, Stream Deck/Companion e tally

### Preset (posizioni fisse della fotocamera)

Sei slot per fotocamera. Ogni slot è un pulsante nella barra sopra gli assi: **un clic sinistro richiama**,
**un clic destro** apre il menu (richiama, salva/sovrascrivi, rinomina, cancella). Il pulsante **Salva posizione**
salva la posizione attuale su uno slot scelto.

Un preset memorizza **pan, tilt, passo di zoom e obiettivo** (grandangolo o teleobiettivo). L'obiettivo è pilotato per primo,
perché il teleobiettivo sposta l'intera finestra dello zoom — un «6×» dal grandangolo è una dimensione
d'immagine diversa dopo. Il passo di zoom viene applicato solo quando rientra nell'intervallo dell'obiettivo annunciato;
altrimenti lo zoom resta com'è e il movimento resta comunque corretto.

**Ciò che viene memorizzato è una misurazione.** Al salvataggio, l'app rilegge l'angolo dalla fotocamera
invece di prendere la posizione del cursore: il cursore è l'ultimo *comando*, e una testa in sospensione non lo ha mai
eseguito. Dopo un movimento manuale sul gimbal nessun preset corrisponde più all'angolo reale — la
evidenziazione dello slot scompare allora da sé invece di restare accesa.

I preset appartengono **alla fotocamera**, non all'elenco: sono memorizzati sotto il nome del pipe del servizio.
Due fotocamere hanno quindi insiemi separati, e rinominare una fotocamera nell'interfaccia non li perde. Risiedono
in `settings.json` accanto alle altre impostazioni.

| Tasto | Effetto |
|---|---|
| `Ctrl+1` … `Ctrl+6` | richiama il preset 1–6 (anche dal tastierino numerico) |
| `Ctrl+R` | avvia/interrompi la registrazione |

Le scorciatoie funzionano finché la finestra principale ha il focus — qualunque campo sia selezionato.

### Endpoint di controllo locale (Stream Deck, Companion)

Un piccolo servizio HTTP su **`127.0.0.1`**, **disattivato** per impostazione predefinita. Attivalo nelle **Impostazioni**
(«Endpoint di controllo locale», porta predefinita **17823**). Ascolta solo sul loopback, quindi non è
raggiungibile dall'esterno; un programma che apre una porta lo fa solo su richiesta esplicita.

| Chiamata | Effetto |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | richiama un preset |
| `POST /api/recording/start` | avvia la registrazione |
| `POST /api/recording/stop` | interrompi la registrazione |
| `POST /api/recording/toggle` | attiva/disattiva la registrazione |
| `POST /api/tracking/toggle` | attiva/disattiva il Deep Tracking |
| `POST /api/patrol/start` | avvia il pattugliamento (estremi e velocità dalle impostazioni) |
| `POST /api/patrol/stop` | termina il pattugliamento (non in pausa — un telecomando non ha un pulsante di ripresa) |
| `POST /api/patrol/toggle` | attiva/disattiva il pattugliamento |
| `POST /api/replay/save` | salva il buffer di instant replay |
| `GET /api/status` | stato come JSON |

Le risposte sono in JSON — anche gli errori, così `curl | jq` non inciampa su una pagina HTML. Un percorso sconosciuto restituisce
`404`, un verbo sbagliato `405` (un `GET /api/recording/start` non attiva nulla), un preset fuori da 1–6
`400`. Lo stato proviene dallo stesso polling che mostra la finestra; i comandi lo aggiornano immediatamente, così una
query subito dopo un `POST` non riporta lo stato precedente. I campi che il servizio non conosce vengono **omessi** dal JSON invece di
riportare `0` — «sconosciuto» e «0 %» sono due
affermazioni diverse.

```powershell
# guarda
curl.exe -s http://127.0.0.1:17823/api/status | jq

# richiama il preset 3, attiva/disattiva la registrazione
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# pattugliamento on e di nuovo off
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

In **Bitfocus Companion** basta un pulsante *Generic HTTP* con `POST` verso
`http://127.0.0.1:17823/api/preset/3`; un campo di stato legge `GET /api/status` e mostra
ad es. `Recording` o `Tally`. **Nota:** `/api/replay/save` scrive i secondi memorizzati nel buffer in una clip su
disco — per questo il **servizio** deve essere in esecuzione con `--replay-seconds <seconds>`. Senza buffer la chiamata
risponde onestamente `409` con un motivo (`der Dienst läuft ohne Instant-Replay-Puffer`) invece di
riportare un successo; il percorso scritto è in `Detail`. Vedi il capitolo 24.

### Indicazione di registrazione e tally

Sull'immagine di anteprima l'app mostra ciò che segnalano la fotocamera e il ricevitore NDI:

| Indicazione | Significato |
|---|---|
| cornice rossa + `REC` | la fotocamera sta registrando |
| cornice verde + `PROGRAMMA` | un ricevitore NDI ha l'immagine in onda (OBS DistroAV, vMix, TriCaster) |
| cornice arancione + `ANTEPRIMA` | un ricevitore NDI la mostra in anteprima |

Il tally proviene da `NDIlib_send_get_tally` nel sender NDI del servizio e compare anche in
`GET /api/status` (campo `Tally`). Se il runtime NDI manca o il servizio non dice nulla sul
tally, l'app non mostra **nessuna** cornice: una cornice verde qui sarebbe un'asserzione, e «nessuno sta
acquisendo» e «non lo so» non sono la stessa cosa.

---

## 20. Telemetria hardware della fotocamera (batteria, scheda SD, temperatura)

La riga **Hardware:** nella barra di stato mostra ciò che la fotocamera segnala di sé — non ciò che
LunaBridge presume:

| Voce | Origine all'interno della fotocamera |
|---|---|
| `batteria 99 %` | notifica 8195/8196 (`BatteryInfo.level`); senza un campo di scala il valore è già una percentuale |
| `con alimentazione` | `power_type = ADAPTER_` nello stesso messaggio — significa funzionamento a rete elettrica |
| `batteria 31 °C` | `BatteryInfo.temperature`, se la fotocamera lo invia |
| `SD liberi 100 GB di 128 GB` | risposta a `cmd 166` (`GetStorageResp`) o notifica 8198 |
| `nessuna scheda SD`, `scheda SD piena`, `scheda SD non formattata`, … | `card_state` dalla stessa risposta |
| `registrabili 1:30` | notifica 8225 (`StorageEncRemainInfo.record_time`, campo 1) |
| `videocamera 38 °C` | notifica 8214 (`TempState.value`), con `surriscaldata!` su `HIGH`/`HIGH_SHUTDOWN` |

**Ciò che è volutamente non mostrato.** Se la fotocamera non ha ancora segnalato, la riga riporta
`ancora nessun dato dalla videocamera` — non 0. La differenza conta: un 0 % di batteria segnalato significa «in procinto
di spegnersi», una segnalazione mancante significa «non lo so». Una visualizzazione che confonde le due cose interromperebbe una
registrazione che è ancora in corso. Per lo stesso motivo `GET /api/status` **omette** del tutto i campi
sconosciuti invece di inviarli come 0 o come un valore sostitutivo nullo.

**Colore.** La riga diventa **arancione** quando la batteria scende sotto il 15 %, meno del 5 % della scheda è
libero, lo stato della scheda non consente la registrazione, oppure la temperatura segnala `HIGH`. L'arancione è un
avviso; una registrazione in sé è **rossa** (vedi §19). Uno script di controllo può leggere gli stessi valori da
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Perché il livello della scheda viene interrogato a intervalli.** La batteria arriva da sola (8195); il livello della scheda no —
la notifica 8198 scatta solo a una variazione (inserimento/rimozione della scheda, formattazione), mentre il file continua a crescere
durante una registrazione. Il servizio chiede quindi `cmd 166` ogni 30 secondi finché il collegamento è attivo, così
il valore ha al massimo mezzo minuto.

**Stato della verifica.** I numeri di campo e i valori di enum provengono dal dump APK; il decoder è
fissato a una cattura byte-esatta di un messaggio reale della batteria ed è coperto da unit test
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Il confronto dei valori **mostrati** con una
fotocamera in funzione (batteria, scheda, temperatura) è ancora in sospeso — fino ad allora: la riga mostra solo
ciò che è stato segnalato, ma se la fotocamera invii davvero ogni valore non è misurato.

## 21. Associazione del Wi-Fi della fotocamera a un solo adattatore

Sotto **Adattatore Wi-Fi** nelle impostazioni c'è un pulsante **Associa il profilo solo a questo adattatore**. Esso
scrive il profilo Wi-Fi Windows della fotocamera sull'adattatore selezionato e **lo rimuove da ogni altro
adattatore wireless** — il passaggio che altrimenti digiteresti a mano nell'elenco Wi-Fi di Windows: cercare
l'SSID, inserire la password e sperare che la scheda integrata non trovi la fotocamera per prima.

**Perché la pulizia è il vero punto.** Un profilo salvato senza `interface=` viene offerto su
**ogni** adattatore wireless. Windows preferisce quindi l'AP della fotocamera (192.168.42.x) alla rete domestica non
appena è a portata — la connessione a Internet cade nel mezzo di una registrazione senza una
causa visibile. Su una macchina con tre adattatori wireless (integrato, due USB) il profilo della fotocamera finisce quindi
su tutti e tre, anche se appartiene a uno solo. Questo è il caso normale dopo uno scambio.

**Da dove provengono SSID e password.** Dall'**abbinamento** (§4). Senza di esso il pulsante non scrive alcun
profilo e lo dice. Un adattatore LAN non può contenere un profilo Wi-Fi; se ce n'è uno nell'elenco il pulsante
rifiuta, invece di produrre un errore netsh che sembra un problema reale.

**Lettura del registro.** Ogni riga porta un tipo e un esito:

| Tipo | significa |
|---|---|
| `Preflight` | verificato o pulito **prima** della scrittura (include la sostituzione di un vecchio profilo) |
| `OtherAdapter` | profilo rimosso da un altro adattatore (oppure: lì non era presente) |
| `Import` | profilo scritto sull'adattatore scelto — per tutti gli utenti, così il servizio può connettersi |
| `Verify` | elenchi dei profili **riletti** — solo questa riga decide |

Il motivo dell'ultima riga: `netsh wlan add profile` segnala «successful» anche quando non ne è risultato nulla
di utilizzabile, e il suo codice di uscita non è affidabile. Un `Import/Ok` non è quindi una prova. Fatto significa
`Verify/Ok` sull'adattatore di destinazione **e** `Verify/Ok` su ogni altro.

**Sostituzione di un profilo — e cosa fa diversamente il pulsante della finestra principale.** Il pulsante delle impostazioni
sostituisce un profilo esistente; il Wi-Fi della fotocamera in funzione cade brevemente. Il motivo: la password
dalla fotocamera è autorevole, un profilo di un abbinamento precedente porta la vecchia chiave e fallisce
con «impossibile connettersi» mentre tutto sembra configurato. Il pulsante **Connetti Wi-Fi** nella finestra principale
funziona diversamente: crea un profilo **mancante** (stessa sequenza, poi si connette di nuovo) ma lascia stare un
profilo **esistente** — così un collegamento attivo non viene abbattuto da un clic. Imposta qualcosa solo quando
l'adattatore è quello **associato nelle impostazioni**: solo allora SSID, adattatore e GUID dell'adattatore dimostrabilmente
appartengono insieme. Per una seconda fotocamera solo il servizio conosce il suo adattatore — lì non viene scritto nulla,
piuttosto che mettere il profilo della prima fotocamera sull'adattatore sbagliato.

**L'elenco di scelta mostra solo schede che possono contenere un profilo.** Gli adattatori virtuali `Connessione LAN*`
che Windows affianca a ogni scheda Wi-Fi (Wi-Fi Direct) si presentano come wireless ma non compaiono nell'
elenco: un profilo su un simile adattatore non viene mai usato. Ciò che resta nell'elenco è ciò che conta — la
scheda integrata e i dongle USB.

**Cosa non fa il pulsante.** Non installa alcun driver, non rinomina alcun adattatore e non tocca l'
abbinamento BLE. Il **servizio** rileva l'adattatore scelto solo quando **salvi** le impostazioni (si associa tramite
`--if-guid`, vedi §8).

**Stato della verifica.** La sequenza è testata contro un `netsh` simulato
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): ordine, pulizia degli altri adattatori,
sostituzione e i passaggi di verifica. Misurato su una configurazione reale (2026-12-05, tre adattatori wireless):
dopo l'associazione, la fotocamera 1 (`WLAN 3`) porta esattamente `Luna Ultra XXXXXX.OSC`, la fotocamera 2
(`WLAN 4`) esattamente `Luna Ultra 9SVKRS.OSC`, e la scheda Internet (`WLAN 2`) non porta **alcun** profilo
Luna; entrambi i servizi segnalano `connected=True` a 30 fps in seguito. Ciò che resta non misurato è il
caso «scambia la scheda e associa subito» — lì l'**ordine** è dimostrato, il comportamento di Windows
nell'importazione su un adattatore USB **appena inserito** non lo è.

## 22. Recuperare le registrazioni dalla scheda di memoria della fotocamera

Il pulsante **Registrazioni…** nell'intestazione della finestra principale (accanto a **Impostazioni**) apre il
browser delle clip: i video che si trovano sulla scheda **dentro la fotocamera** — guardarli e trasferirli sul
PC senza rimuovere la scheda.

| Colonna | Origine |
|---|---|
| `File` | `GET_FILE_LIST` (cmd 13) — **una** riga per registrazione, anche se sulla scheda ci sono due file (vedi sotto) |
| `Registrato` | `GET_FILEINFO_LIST` (cmd 38); se la fotocamera resta silenziosa, preso dal **nome del file** della fotocamera — contrassegnato `(dal nome del file)` |
| `Durata` | solo cmd 38 — altrimenti `–`, mai indovinata |
| `Dimensione` | risposta di intestazione del servizio file della fotocamera, compilata dopo la visualizzazione dell'elenco |

**L'elenco arriva tramite il servizio; il download va direttamente alla fotocamera.** La fotocamera consente
esattamente **un** client di controllo: se il browser si connettesse una seconda volta, la fotocamera interromperebbe la
sessione live in corso (misurato il 2026-12-06 — l'immagine si è spenta). L'elenco viene quindi recuperato dal
**servizio** nella propria sessione (cmd 13/38 sul canale di controllo); solo i file stessi vanno
direttamente alla fotocamera, tramite il suo servizio file HTTP (`192.168.42.1`). Quel servizio supporta anche intervalli
di byte (Range).

**Due file, una registrazione.** Accanto a ogni registrazione la fotocamera memorizza `VID_*.mp4` e la sua
copia a bassa risoluzione `LRV_*.lrv` (il materiale di anteprima dell'app del telefono) — stessa marca temporale su entrambi. Il
browser li unisce in **una** riga; il file reale `VID_*.mp4` è quello mostrato e scaricato.

**Perché la dimensione richiede una deviazione.** A `HEAD` si risponde con `405 Not Allowed` (nginx 1.24.0) — una
richiesta di dimensione con soli header non esiste lì. Così viene inviata una richiesta per **un** byte
(`Range: bytes=0-0`); la fotocamera risponde `206 Partial Content` con
`Content-Range: bytes 0-0/<total size>`. Il corpo non viene mai letto — solo gli header attraversano il cavo. Le dimensioni
vengono recuperate **dopo** che l'elenco è pronto (sei alla volta), così una fotocamera che non segnala alcuna lunghezza non tiene
bloccato l'elenco; senza risposta la dimensione resta `sconosciuto`.

**Download.** Scegli una cartella di destinazione (predefinita: la cartella Video dell'utente), poi **Scarica tutto…** o
**Scarica selezione…**. Senza nulla selezionato, **Scarica selezione…** scarica tutto. I file vengono
salvati **uno dopo l'altro** — la fotocamera dovrebbe continuare lo streaming durante la scrittura:

- Il file viene scritto prima in `<target>.part` e rinominato solo dopo l'ultimo byte. Un'interruzione (fotocamera
  assente) lascia quindi un `.part` ovviamente **incompleto** e mai un MP4 a metà che sembra completo.
  **Annulla** fa esattamente questo — il `.part` resta come prova.
- A un nome già occupato viene aggiunto ` (1)`: un download non sovrascrive mai una
  registrazione esistente.
- Ogni file viene segnalato singolarmente, mai come lotto: un file che fallisce a metà elenco non passa come
  successo. Alla fine la riga riporta `x di y salvati in <folder>` più il numero di errori.

**Sulla scheda non viene modificato nulla.** Qui non c'è eliminazione, né rinomina, né sovrascrittura — solo lettura e
download.

**Stato della verifica.** Misurato sulla fotocamera reale (2026-12-06, fotocamera 1, scheda reale con
39 registrazioni): `cmd 13` restituisce 78 voci (`VID_*.mp4` + `LRV_*.lrv` per registrazione), `cmd 38` resta
silenzioso — perciò la data proviene dai nomi dei file e la **durata** resta aperta. Un download sullo stesso
percorso è stato eseguito dal vivo: **53.4 MB**, byte-esatto la dimensione annunciata dalla fotocamera in `Content-Range`.
Coperto da unit test (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: raggruppamento, costruzione dei nomi, collisione dei nomi, flusso `.part`) e il
`LunaBridge.Probe` attiva `--filelist`, `--filesize`, `--download`.

**Ciò che manca ancora volutamente.** Le **miniature** della pipeline di estensione **non** sono
implementate — l'elenco mostra nome, data, durata e dimensione, nessun fotogramma fermo. E finché la fotocamera
non risponde a cmd 38, la colonna `Durata` resta vuota; è una proprietà della fotocamera, non una
omissione.

---

## 23. Pattugliamento e scostamento del tracking

Due elementi per l'immagine che vanno insieme: la fotocamera deve **muoversi da sola** (panoramica avanti e
indietro tra due posizioni) — e mentre segue una persona, quella persona deve trovarsi **non proprio al
centro** ma inquadrata bene nel fotogramma. Entrambi si trovano nella scheda **Fotocamera** della finestra principale (sotto
*Altro* nella disposizione Assistente).

### Pattugliamento («pattugliamento fluido»)

Due posizioni salvate, avanti e indietro tra esse — lento e uniforme, non a scatti. Gli estremi sono
**slot di preset**: scegli *da* e *a* (1–6), più `velocità` in gradi al secondo e `sosta alle estremità`
in secondi. **Avvia pattugliamento** inizia, **Ferma pattugliamento** lo termina.

| Campo | Intervallo | Predefinito |
|---|---|---|
| Velocità | 0.5 … 60 °/s (sotto resta ferma, sopra è un salto) | 6 |
| Sosta alle estremità | 0 … 3600 s | 3 |

**Perché non a scatti.** Il pattugliamento aziona il **joystick virtuale** della fotocamera (`cmd 226 MOVE` con un
payload `VirtualRC`, rilasciato con un `VirtualRC` vuoto) invece di concatenare angoli target. Una catena di
target avvia un nuovo ramp-in/ramp-out per ogni singolo passo e sembra un motore passo-passo; una spinta
sul joystick è un comando di **velocità**, e la testa si muove in modo fluido finché non viene rilasciata. La velocità di scambio è stata
misurata sul dispositivo (2026-12-07): joystick 10 → **0.68 °/s**, joystick 30 → **2.05 °/s**, joystick 60 →
**4.13 °/s**, cioè lineare a **0.0688 °/s per unità di joystick**. Se la fotocamera rifiuta il comando di movimento,
il registro lo dice (`Pattugliamento: la fotocamera ha rifiutato il comando di movimento (<reason>) — il pattugliamento procede, ma non
in modo fluido.`) invece di far finta che il pattugliamento sia fluido.

**Trattenere invece di combattere.** Qualsiasi movimento manuale della testa — **Centro**, richiamare un preset, un tiro su un
cursore di asse — **trattiene** il pattugliamento invece di far regolare due punti l'uno contro l'altro. Lo stesso
accade non appena si attiva il **Deep Tracking**: allora la testa è necessaria. In entrambi i casi la riga di stato
dice *perché* è stato trattenuto («intervento manuale sulla testa», «tracking in corso»). Un clic su **Ferma pattugliamento** riprende
dallo stesso punto, un secondo lo conclude per sempre.

**Cosa non funziona.** Mentre il pattugliamento è in corso, estremi, velocità e sosta sono **bloccati** (modificarli
a metà corsa piegherebbe a metà il circuito di controllo in funzione). *Da* e *a* non devono coincidere,
e uno slot vuoto viene segnalato invece di esservi portato silenziosamente. Il pattugliamento appartiene alla
**fotocamera** — la sua impostazione risiede in `settings.json` sotto il nome del canale del servizio, e un cambio di canale
lo rileva (e trattiene un pattugliamento in corso).

### Scostamento del tracking (inquadratura durante il Deep Tracking)

Il Deep Tracking centra da solo la persona tracciata. Per la regola dei terzi, però, la persona dovrebbe
stare **accanto** al centro. La casella di controllo **Mantieni la persona in questo punto** lo attiva, i
cursori `X` (destra/sinistra) e `Y` (su/giù) impostano il punto, e **Posizioni fisse** offre gli stessi nove
punti dell'app Insta360.

**Il punto viene impostato una volta; la fotocamera lo mantiene da sola.** Una modifica invia `cmd 244 SET_PRESET_COMPOSITION`
**una volta** — il comando porta il **punto** su cui deve trovarsi il centro della persona (una frazione di fotogramma, vedi
sotto) insieme alla geometria del **marker** dell'app (`0.0591 × 0.1051`); da quel momento è il circuito di
controllo della fotocamera stessa a seguire. Nel PC non c'è più alcun ciclo chiuso: una build precedente inviava
piccoli passi angolari a un tick di 250 ms, e quei tick venivano letti dalla fotocamera come un nuovo avvio del suo
controllore e facevano tremare l'immagine. La fotocamera non segnala mai l'inquadratura (non c'è alcun
messaggio `8318`), quindi l'interfaccia osserva essa stessa il rettangolo di tracking `0x85` per vedere se il punto
è effettivamente atterrato.

**Lo scostamento è in frazioni del fotogramma, non in gradi.** `X = 0.15` significa «a destra di 0.15 della
larghezza del fotogramma» — e resta la stessa inquadratura sia sul grandangolo sia a teleobiettivo 22×; in gradi lo stesso valore sarebbe
un'immagine del tutto diversa con lo zoom in. I cursori vanno da ±0.45 (a 0.45 la persona è quasi al
bordo) e per impostazione predefinita valgono 0. **Posizioni fisse** imposta i
cursori su uno dei nove punti; viene poi inviato attraverso esattamente lo stesso calcolo della
regolazione fine libera.

| Posizione fissa | x | y |
|---|---|---|
| Sinistra | 0.267 | 0.447 |
| Centro | 0.470 | 0.447 |
| Destra | 0.674 | 0.447 |
| In alto a sinistra | 0.267 | 0.224 |
| In alto | 0.470 | 0.224 |
| In alto a destra | 0.674 | 0.224 |
| In basso a sinistra | 0.267 | 0.671 |
| In basso | 0.470 | 0.671 |
| In basso a destra | 0.674 | 0.671 |

(x verso destra, y verso il basso; questi sono i nove punti della griglia dell'app come frazioni di fotogramma.)

**La riga di stato** sotto il blocco dice dove sta il punto:

| Riga | Significato |
|---|---|
| `Scostamento disattivato.` | la casella di controllo è deselezionata. |
| `Nessuno scostamento — la fotocamera centra da sola.` | attivata, ma X e Y sono 0. |
| `In attesa del Deep Tracking (il rettangolo deve essere attivo).` | attivata, ma ancora nessun rettangolo di tracking. |
| `Impostazione del punto …` | il comando è in arrivo. |
| `Mantiene <spot> — la fotocamera ha inquadrato di nuovo (<n>× impostato).` | il rettangolo di tracking si è spostato sul punto. |
| `Impostato: <spot> (<n>×) — la fotocamera non ha ancora inquadrato in modo evidente.` | inviato, ma il rettangolo non si è (ancora) spostato. |
| `La fotocamera non ha confermato il punto — nuovo tentativo a breve (non al ritmo del ciclo, così l'immagine resta stabile).` | un'operazione fallita viene ritentata con pause crescenti (0.6 s, poi fino a 4 s), non al tick del ciclo. |

**Misurato sul dispositivo (2026-12-07).** Con il target a `x 0.267 / y 0.447` il rettangolo del soggetto si è spostato
da `0.400 / 0.191` a `0.149 / 0.111` e si è assestato con il suo centro a `0.295 / 0.454` — il punto
richiesto, entro un centesimo del fotogramma. La riga superiore (`y 0.223`) viene forzata al bordo del fotogramma quando il
rettangolo della persona è alto: il marker non può raggiungerla e la fotocamera la fissa in alto — è il
comportamento della fotocamera stessa, non un difetto del client, ed è ciò che mostra anche l'app. Poiché la
fotocamera non segnala mai l'inquadratura (nessun `8318`), «accettato» non è «mantenuto», per cui
l'interfaccia osserva essa stessa il rettangolo di tracking e scrive «ha inquadrato di nuovo» oppure «non ha ancora inquadrato in modo evidente».
E il bordo sinistro non è il punto: il comando vuole il punto **centrale** — inviare la
dimensione della persona invece del marker fa sembrare che il comando non faccia nulla.

### Tramite l'endpoint di controllo locale

`POST /api/patrol/start`, `/api/patrol/stop` e `/api/patrol/toggle` commutano il pattugliamento (§19). In
`GET /api/status` il loro stato appare come i campi **`Patrol`** («Pattugliamento slot 1 ↔ slot 3 …», assente
quando il pattugliamento è disattivato) e **`TrackingOffset`** («X +0.15 / Y 0», assente senza uno scostamento in corso) —
così una regia può distinguere «disattivato» da «il servizio non conosce quel campo».

### Stato della verifica

Entrambi sono coperti da **unit test** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): linearità e temporizzazione del pattugliamento, rotazione e sosta, la pausa
forzata, e il calcolo del punto dello scostamento e le transizioni di stato.

**Misurato sul dispositivo (2026-12-07).** Lo scambio del joystick del pattugliamento è lineare a **0.0688 °/s per
unità di joystick** (joystick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), e lo scostamento è stato misurato su una persona
reale: con il target a `x 0.267 / y 0.447` il rettangolo si è assestato con il suo centro a `0.295 / 0.454`.
Ciò che resta aperto è che si tratta di misure singole — se lo stesso valga per ogni inquadratura e
per ogni persona è il prossimo passo di misurazione, non un risultato concluso.

---

## 24. Instant replay sul PC

Gli ultimi secondi della fotocamera risiedono nella memoria del servizio e possono essere scritti su disco come clip al
tocco di un pulsante — senza toccare la fotocamera e senza interrompere la registrazione.

### Attivazione

Il buffer è **disattivato per impostazione predefinita** (costa memoria; chi non ne ha bisogno non dovrebbe pagarla).
Il servizio lo abilita con due opzioni:

| Opzione | Significato |
|---|---|
| `--replay-seconds <n>` | durata della finestra in secondi; `0` (predefinito) significa **disattivato** |
| `--replay-dir <folder>` | cartella di destinazione; il valore predefinito è `Clips` accanto all'exe del servizio |

Ciò che viene memorizzato nel buffer sono i dati immagine **codificati** (HEVC), non i fotogrammi decodificati: 30 secondi sono pochi
megabyte invece di diversi gigabyte. Il salvataggio esegue solo un re-impacchettamento, **non ricodifica** — la clip
è bit per bit ciò che la fotocamera ha fornito.

### Salvataggio

Tre modi per fare la stessa cosa:

* Il pulsante **Salva replay** nel blocco *Registrazione* dell'app (visibile non appena il servizio è in esecuzione
  con un buffer; senza buffer il blocco non viene affatto mostrato).
* La scorciatoia **`Ctrl+Maiusc+R`** (`Ctrl+R` da sola commuta ancora la registrazione).
* `POST /api/replay/save` tramite l'endpoint di controllo locale (§19) — ad es. da Stream Deck o Companion.

La clip inizia sempre da un **keyframe**, quindi è decodificabile fin dal suo primo fotogramma. Il nome del file
porta il momento del salvataggio (`Replay_2026-12-06_11-04-33.mp4`) — che è ciò che si intende con «proprio
adesso». Il buffer **non** viene svuotato al salvataggio: due replay di seguito sono una mossa normale, il secondo
non deve risultare vuoto.

Sotto il pulsante l'app mostra quanto è attualmente memorizzato nel buffer (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), il percorso dell'ultima clip scritta — o il motivo per cui l'ultimo tentativo è fallito (ad es.
«il buffer è vuoto», subito dopo un avvio).

### Stato della verifica

Il buffer e il remux sono coperti da **unit test** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
finestra e limite in byte, il taglio al keyframe, una richiesta più breve e una clip senza keyframe (viene
allora contrassegnata come tale). Un test esegue il remux **con ffmpeg reale** sul file di test e verifica
il file a ritroso (ffprobe segnala HEVC 1280×720, una decodifica completa termina).

**Nessun replay è ancora stato attivato su una fotocamera reale** — è il prossimo passo di misurazione.

---

## 25. Interfaccia, schema colori e ripristino

### Le tre disposizioni

Il client può essere ridisposto sotto **Superficie** nell'intestazione — **Assistente**, **Cockpit** e
**Studio**. Tutte e tre richiamano le **stesse funzioni**; differisce solo la disposizione, e la scelta viene
ricordata.

| Disposizione | Cosa mostra |
|---|---|
| **Assistente** | le tre azioni comuni in primo piano — **Avvia registrazione** (sottotitolo *sulla scheda della fotocamera*, oppure **Interrompi registrazione**, *in corso — interrompi qui*), **Salva gli ultimi secondi** (*instant replay dall'immagine dal vivo*) e **Allinea la testa** (*centra, risveglia o richiama un preset*). Una riga di stato segue la fotocamera (`Verifica della fotocamera …`, `La fotocamera <name> è pronta — l'immagine è attiva a <n> fps.`, `La fotocamera <name> è connessa — l'immagine è ancora in attesa.`, `La fotocamera <name> non è connessa — «Connetti Wi-Fi» si trova sotto «Altro».`). Tutto il resto si trova sotto il pannello espandibile **Altro — testa, preset, percorso immagine, connessione, diagnostica**. |
| **Cockpit** | il quadro completo — il contenuto dietro le schede **Fotocamera**, **Immagine**, **Diagnostica** e **Log**. Questa è la disposizione descritta al §5. |
| **Studio** | controllo a sinistra, una grande anteprima live a destra. |

### Lo schema colori

L'interruttore dello **schema colori** si trova nell'intestazione (tooltip `Cambia schema colori (attuale: …)`) e
cicla tra **Come Windows**, **Chiaro** e **Scuro**. Nello schema scuro anche le **barre del titolo** di Windows vengono
dipinte insieme alla finestra — altrimenti una striscia chiara si troverebbe sopra una finestra scura. Il tema viene
applicato prima che venga disegnata la prima finestra, quindi nulla lampeggia di bianco all'avvio.

### Ripristino per finestra

Ogni finestra delle impostazioni ha un pulsante **Reimposta**. Riporta **i campi di quella finestra** ai loro
valori predefiniti — nient'altro. Chiede prima: *«Ripristinare i valori predefiniti di tutti i campi di questa finestra? L'abbinamento
con la fotocamera viene mantenuto.»* L'accoppiamento con la fotocamera viene **mantenuto** (la chiave Wi-Fi, la fotocamera abbinata, l'
adattatore scelto), e **nulla viene scritto finché non si preme Salva** — il registro legge allora *«Campi riportati
ai valori predefiniti — non ancora salvati.»* Un ripristino indesiderato può ancora essere annullato
chiudendo la finestra senza salvare.

Per la finestra principale vedi §5; per il pattugliamento e l'inquadratura del tracking vedi §23.

---

LunaBridge è un progetto indipendente, non affiliato a Insta360 (Arashi Vision Inc.).
«Insta360» e «Luna» sono marchi di Arashi Vision Inc., usati qui solo a scopo di identificazione.
Licenza: Apache-2.0.
