# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [**Italiano**](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Scegli uno dei sei look integrati o importa un file .cube. Regola l’intensità dell’effetto (0–100 %) per la fotocamera virtuale e NDI.

**La tua Insta360 Luna Ultra come una normale fotocamera di Windows — via Wi-Fi, nessuna scheda di
acquisizione, nessun HDMI, nessun telefono nel mezzo.** Immagine *e* controllo sul PC allo stesso tempo, nel
software che usi già: gimbal, zoom con scelta dell'obiettivo, esposizione, bilanciamento del bianco, registrazione, deep tracking, anteprima live.

> Progetto indipendente. Non affiliato, approvato o supportato da Insta360
> (Arashi Vision Inc.). «Insta360» e «Luna» sono marchi di Arashi Vision Inc.,
> usati qui solo per identificazione. Nessun SDK Insta360 viene utilizzato.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge su Windows" width="640">
</p>

## Cosa offre

**La tua fotocamera in ogni app che già usi.** L'immagine live esce come fotocamera virtuale
(Media Foundation e DirectShow) e come sorgente NDI — Teams, Zoom, OBS, l'app Fotocamera di Windows,
Chrome/Edge, vMix. Nessuna scheda di acquisizione, nessun HDMI, nessun telefono.

**Controllo completo dalla scrivania.** Gimbal (pan/tilt), una barra dello zoom con scelta dell'obiettivo (grandangolo 1–15×, tele
4.5–22.5×), una finestra del teleobiettivo, esposizione e bilanciamento del bianco, avvio/arresto della registrazione e deep tracking — dal
client, non dall'app per telefono della fotocamera.

**Posizioni fisse con una sola pressione.** Sei preset per fotocamera (pan, tilt, passo dello zoom e obiettivo in uno) su
`Ctrl+1` … `Ctrl+6`, più un endpoint HTTP locale che Stream Deck o Bitfocus Companion possono pilotare.

**La registrazione avviene sulla fotocamera, non sul PC.** Avvio e arresto dal client; il file finisce sulla
scheda della fotocamera stessa con le impostazioni configurate lì, e l'immagine live continua a scorrere
(misurato: ~30 fps invariati).

**Gli ultimi secondi non sono persi.** **Salva replay** (`Ctrl+Maiusc+R`) scrive su disco gli ultimi secondi dalla
memoria — senza toccare la fotocamera e senza interrompere la registrazione.

**Tracking verificabile — e un punto che la fotocamera mantiene da sé.** Avvio/arresto si comporta come premere
il pulsante del joystick, e l'anteprima nell'app disegna in rosso il rettangolo di tracking. Durante il deep tracking la
persona seguita viene posta su una delle **nove posizioni fisse** dell'app Insta360 — o su un punto qualsiasi
che imposti **in frazioni di fotogramma** (`±0.45`) — e la **fotocamera li tiene lì con il proprio ciclo di controllo**.
**Patrol** esegue una panoramica fluida tra due posizioni salvate; un movimento manuale o l'attivazione del tracking
lo mette in pausa, lo stesso pulsante lo riprende.

**Batteria, scheda e temperatura a colpo d'occhio.** La riga di stato mostra ciò che la fotocamera ha davvero
segnalato — carica, funzionamento a rete elettrica, spazio libero, tempo di registrazione rimanente, temperatura del sensore — oppure «nessuna segnalazione
dalla fotocamera» invece di un inventato 0 %, e diventa arancione sotto il 15 % di batteria, con la scheda quasi piena
o un sensore caldo.

**Clip dalla scheda senza estrarla.** Il browser delle clip (**Registrazioni…**) elenca i video sulla
scheda di memoria della fotocamera — data, durata, dimensione — e li scarica tramite il servizio file Wi-Fi della fotocamera
stessa. Nulla sulla scheda viene toccato: nessuna eliminazione, nessuna sovrascrittura.

**Un'immagine più nitida dove decidi tu.** Upscaling Lanczos, decodifica GPU, nitidezza e denoise
si attivano come profilo per fotocamera (Servizi e connessione → Qualità immagine). La fotocamera invia 720p via
Wi-Fi; scalarlo una volta, bene, prima che l'app lo veda rende meglio e costa meno CPU.

**Tre layout — uno per ogni compito.** *Assistente* mette in primo piano le tre cose che fai davvero
(registrare, salvare gli ultimi secondi, puntare la testa) e ripiega tutto il resto sotto *Altro*; *Cockpit* è
il pannello completo con schede per fotocamera, immagine, diagnostica e registro; *Studio* tiene i controlli a sinistra
e una grande anteprima a destra. Il **mondo dei colori** (Come Windows, Chiaro, Scuro) viene ricordato, barre
del titolo scure incluse.

**Funziona senza intervento.** Il servizio si connette al Wi-Fi salvato della fotocamera all'avvio e ripete la connessione una
volta al minuto finché non arriva alcuna immagine; se i fotogrammi si bloccano per minuti, ricostruisce la sessione, e una testa
parcheggiata viene svegliata automaticamente.

**Due fotocamere, due adattatori, due sorgenti.** Ogni Luna Ultra riceve la propria scheda Wi-Fi e il proprio
servizio — due fotocamere virtuali e due sorgenti NDI, acquisite in modo indipendente. Due angolazioni senza uno
switcher e senza un secondo PC.

**Libero e aperto.** Apache-2.0, nessun SDK Insta360, nessun account, nessuna telemetria. Windows 10 2004+ o
Windows 11, 64-bit, **nessuna installazione di .NET** — il pacchetto porta con sé il proprio runtime. La **Guida** nell'app
funziona senza internet (dopotutto sei sul Wi-Fi della fotocamera), e **Esporta log (ZIP)** raccoglie
in un unico file tutto ciò che serve a una richiesta di assistenza.

## Perché vale la pena sostenerlo

La Luna Ultra è una bella fotocamera che altrimenti parla solo con l'app per telefono di Insta360 — questo progetto
la mette a disposizione del PC. Qui tutto è stato misurato su hardware reale invece di essere ipotizzato: lo stream è stato
smontato, i comandi sono stati sondati sulla fotocamera, e i numeri in questo README sono ciò che è tornato
indietro (vedi [Stato](#status)). È un progetto di una sola persona, non c'è alcun produttore dietro, e resta
indipendente di proposito.

Se ti risparmia una scheda di acquisizione, una seconda persona alla testa o una ripresa rovinata, puoi dare
qualcosa in cambio:

- **[Offrimi un caffè](https://buymeacoffee.com/captrauti)** — il link in home page di questo repo.
- **Metti una stella e parlane agli altri.** Per uno strumento come questo, una stella è la pubblicità.
- **Segnala cosa si rompe e come gira la tua configurazione.** Uno ZIP di log e una descrizione valgono più di un'ipotesi — le segnalazioni
  da altro hardware sono l'unico modo per cui i numeri qui restano onesti.

Tutto il resto, di carattere tecnico — installazione, protocollo, architettura, misurazioni — è qui sotto.


## Download e installazione

Windows 10 2004+ o Windows 11, 64-bit. **Nessuna installazione di .NET necessaria** — il pacchetto
porta con sé il proprio runtime.

1. Scarica `LunaBridge-<version>-win-x64.zip` dalla
   [ultima release](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Estrailo in una cartella permanente ed esegui **`Install.cmd`** (una richiesta UAC).
3. Connettiti all'AP Wi-Fi della fotocamera (`Luna Ultra … OSC`) e avvia **LunaBridge Client** — oppure premi
   **Connetti Wi-Fi** nel client. Se la fotocamera è già un profilo Wi-Fi salvato, il servizio
   si connette da solo non appena parte e scrive il risultato nel log.

> **Importante: una sola connessione Wi-Fi per fotocamera.** LunaBridge si lega a **una** scheda Wi-Fi
> (`--if-index`) e mantiene il suo collegamento all'access point della fotocamera attivo in modo permanente. Usa una
> **seconda** scheda (una chiavetta Wi-Fi USB) per questo e lasciala alla sola fotocamera. Chi
> accoppia la fotocamera sull'unica scheda Wi-Fi del PC perde l'internet di quella scheda: Windows
> non può stare nella tua rete domestica/d'ufficio e nella rete della fotocamera sulla stessa scheda nello stesso
> tempo. Vedi [Due fotocamere, due adattatori](#two-cameras-two-adapters).

Scegli la fotocamera nella tua app:

| Consumatore | Dispositivo |
| --- | --- |
| Teams, app Fotocamera, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, app Win32 meno recenti | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` per la fotocamera 2 (NDI; richiede il runtime NDI gratuito, vedi [Uscita NDI](#ndi-output)) |

Nel client: **Esporta log (ZIP)** raccoglie il log della GUI, le impostazioni, lo stato di entrambe le
fotocamere, i dati di adattatore/rete e i log del servizio in un unico file per le richieste di assistenza.
**Controlla aggiornamenti all'avvio** (più *Controlla ora*) scarica le nuove release da GitHub, e
**Disinstalla** rimuove di nuovo il servizio e la fotocamera virtuale. L'opzione
**Muovi la testa in tempo reale mentre il dispositivo di scorrimento è premuto** fa seguire il gimbal direttamente al dispositivo di scorrimento —
senza di essa la testa si muove solo quando lo rilasci.

**Da sapere:** il servizio si connette da solo al profilo Wi-Fi salvato della fotocamera all'avvio e ripete
la connessione una volta al minuto finché non arriva alcuna immagine — così la fotocamera può essere accesa molto dopo il PC.
**Connetti Wi-Fi** nel client fa la stessa cosa su richiesta, e **Guida** apre una guida in sei passi dentro
l'app; funziona sul Wi-Fi della fotocamera, dove non c'è internet.

I binari non sono firmati, quindi SmartScreen avviserà una volta — previsto.
Istruzioni passo passo, diagnostica e disinstallazione: [guida all'installazione (inglese)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Manuale operativo completo (dall'installazione alla disinstallazione, ogni finestra e messaggio):
[**Manuale utente (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
entrambi sono forniti nell'archivio della release e accanto al client in `help\`.

Ricostruire da sé l'archivio della release:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Due fotocamere, due adattatori

Ogni Luna Ultra riceve **la propria scheda Wi-Fi** e **il proprio servizio**. Entrambe le fotocamere rispondono su
`192.168.42.1` — l'unica cosa che le distingue è la scheda (`ifIndex`) a cui il servizio è
legato.

1. Connetti la prima fotocamera con la prima scheda, esegui `Install.cmd` (fotocamera 1 → fotocamera virtuale
   `LunaBridge Virtual Camera`).
2. Connetti la seconda fotocamera con la seconda scheda, quindi esegui
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **con privilegi elevati**
   (fotocamera 2 → `LunaBridge 2 Virtual Camera`).
3. Nel client LunaBridge scegli in alto la fotocamera: la riga **Scheda Wi-Fi** mostra su quale
   rete si trova *quella* fotocamera (`WLAN 4 (ifIndex 46)`) così due fotocamere non possono essere confuse.

Se due fotocamere condividono una scheda, l'accoppiamento fallisce o il collegamento video cade — ogni fotocamera ha bisogno della
propria connessione.

## Uscita NDI

Ogni servizio annuncia inoltre la propria immagine come **sorgente NDI** sulla rete — senza software aggiuntivo, senza
un secondo stream dalla fotocamera:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Il prefisso con il nome macchina proviene dal runtime NDI, non da LunaBridge. Richiede il runtime NDI
gratuito (NDI 5 o 6, da ndi.video) sulla macchina che esegue il servizio; senza di esso il servizio gira
invariato e la riga **NDI:** del client mostra `runtime not found` — un pulsante **Scarica runtime NDI**
accanto a quella riga apre la pagina ufficiale. Senza alcun ricevitore collegato il
servizio non copia alcun fotogramma e non invia nulla — il ring viene letto solo quando un ricevitore si collega.
`--no-ndi` disattiva l'uscita, `--ndi-name` la rinomina (programma di installazione: `-NoNdi`, `-NdiName`). Dettagli:
manuale, sezione 17. I ricevitori NDI devono cercare sulla normale LAN/WLAN — non all'interno della sottorete AP isolata della fotocamera
`192.168.42.0/24`.

## Qualità immagine (upscaling, decodifica GPU, nitidezza)

Progettazione, misurazioni e ciò che è stato tralasciato: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

La fotocamera invia 720p via Wi-Fi; il servizio decodifica HEVC e scrive fotogrammi NV12 nel ring
condiviso che la fotocamera virtuale e NDI leggono. **Come** ciò avvenga è un'impostazione del servizio, non un
percorso di codice fisso:

| Opzione del servizio | Valori | Predefinito |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamento precedente) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | geometria pubblicata (ring, fotocamera virtuale, NDI) | `1280` / `720` |

**Nota pratica su `--hwdec cuda`:** con la decodifica hardware i fotogrammi decodificati vengono ricopiati
dalla VRAM nella RAM di sistema (`hwdownload`) prima di raggiungere il ring condiviso `LunaBridgeFrames` e NDI. Su una
iGPU debole, due fotocamere con `--hwdec` significano che questa rilettura avviene due volte sullo stesso bus PCIe — per
720p30, la pura decodifica CPU (`off`) può dare un carico di bus inferiore e frame rate più stabili rispetto a `--hwdec`.

Tutto avviene all'interno del processo figlio ffmpeg (la catena `-vf` e le opzioni hwaccel). Nessuna nuova
dipendenza nativa, nessuna memoria GPU nel ring: ffmpeg scrive comunque esattamente un fotogramma NV12 della
dimensione di destinazione su `pipe:1`.

**I valori predefiniti riproducono il vecchio comportamento byte per byte.** Un test unitario confronta l'elenco
completo degli argomenti di `VideoPipelineOptions.Default` con quello precedentemente cablato, così «nulla
selezionato» non può cambiare silenziosamente l'immagine.

### Cosa rende (misurato sulla macchina di sviluppo, HEVC 720p → 1080p, tempo CPU per fotogramma)

| Percorso | CPU/fotogramma |
|---|---|
| passthrough 720p (nessun ridimensionamento) | ~1.2 ms |
| CPU `scale` bilineare *(il vecchio percorso)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| NVDEC decode + `scale_cuda` | 0.53 ms |
| decodifica software + CPU lanczos | 8.5 ms |

Due note oneste. L'upscaling non inventa alcun dettaglio — la sorgente resta 720p, e il guadagno è *un* buon
passo di ridimensionamento con Lanczos invece di un secondo, economico, dentro Teams o OBS, più la nitidezza CAS
contro la morbidezza che la compressione Wi-Fi lascia dietro di sé. E un'uscita 1440p/2160p rende l'immagine
più grande, non migliore.

### Come attivarla

* **Nel client:** *Servizi e connessione → Qualità immagine del servizio*, scegli un profilo, **Applica**. Il pulsante
  chiama `Set-LunaBridgeQuality.ps1`, che riscrive solo i flag di qualità nella registrazione del servizio
  (`sc.exe config`) e riavvia il servizio. La registrazione della fotocamera virtuale non viene
  mai toccata — ricrearla lascerebbe voci duplicate in Teams e Zoom. La scheda di stato
  mostra sotto **Qualità immagine:** ciò che il servizio segnala; un servizio troppo vecchio per conoscere il campo
  non segnala nulla e l'app lo dice invece di indovinare.
* **In un terminale:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` rimuove tutti i flag, `-DryRun` stampa soltanto, `-NoRestart` scrive senza riavviare.
* **Al momento dell'installazione o dell'aggiornamento:** `Install-LunaBridge.ps1` accetta gli stessi switch (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); un
  aggiornamento senza di essi mantiene ciò che il servizio aveva già.

Windows richiede i diritti (UAC) per il cambio di profilo, perché la registrazione del servizio risiede in
`HKLM\SYSTEM\CurrentControlSet\Services`. Anche il profilo sta lì, così sopravvive agli aggiornamenti e
sparisce con il servizio alla disinstallazione.

### Perché la fotocamera virtuale segue

`--width/--height` era una trappola: ring e filtro DirectShow erano cablati a 1280x720, quindi un
ring più grande significava che ogni fotogramma veniva letto come una fetta spostata (scale diagonali, immagini fantasma, crominanza
nel piano di luma = scala di grigi). Sia il filtro DirectShow sia la sorgente Media Foundation ora prendono
la geometria dall'**intestazione del ring** e annunciano esattamente ciò che il servizio produce, ricadendo
su 1280x720 mentre nessun ring è in esecuzione.

## Perché è possibile

La fotocamera parla con un proprio protocollo Bluetooth e Wi-Fi. Ciò che questo progetto costruisce è il
**lato Windows**: un servizio in background che possiede il collegamento con la fotocamera e un dispositivo
fotocamera virtuale che lo consuma.

## Architettura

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

* **Servizio controller** — il produttore. Possiede il collegamento radio, esegue l'handshake
  UCD2, demultiplexa i fotogrammi media di tipo 1, decodifica, scrive i fotogrammi in un
  ring buffer condiviso.
* **Filtro fotocamera virtuale** — un sottile filtro sorgente DirectShow registrato con
  `regsvr32`. Viene eseguito nel processo dell'app che lo consuma e legge i fotogrammi dal
  ring buffer. È lo stesso modello usato da OBS Virtual Camera, ed è il motivo per cui
  la fotocamera compare in ogni consumatore DirectShow.
* **Pipeline video** — il passo di decodifica è un processo figlio ffmpeg, configurato da
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). I suoi flag sono impostazioni del servizio
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); i valori predefiniti sono la
  pipeline precedentemente cablata, verificata da un test unitario. Il client li cambia in
  *Servizi e connessione → Qualità immagine del servizio* tramite `Set-LunaBridgeQuality.ps1`.

**Rete:** una **seconda scheda Wi-Fi dedicata** si connette all'AP della fotocamera e
porta una rotta `192.168.42.0/24`, così la scheda principale mantiene internet/LAN.

## Stato

| Fase | Ambito | Stato |
| --- | --- | --- |
| 0 | Codec UCD2, checksum, server fotocamera mock, test del protocollo | ✅ fatto |
| 1 | Bootstrap BLE (wake, handshake P-256/AES-GCM, credenziali Wi-Fi) | ✅ verificato (fotocamera reale) |
| 2 | Connessione Wi-Fi sulla 2ª scheda + sessione TCP | ✅ verificato (fotocamera reale) |
| 3 | Avvio live, demux HEVC, verifica contro la fotocamera reale | ✅ verificato (fotocamera reale) |
| 4 | Decodifica in fotogrammi, ring in memoria condivisa | ✅ verificato (fotocamera reale, 720p30) |
| 5 | Filtro fotocamera virtuale DirectShow | ✅ verificato (fotocamera reale, acquisizione ffmpeg) |
| 6 | Pacchettizzazione del servizio, configurazione, canale di controllo | ✅ servizio Windows installato, live 720p30 |
| 7 | Revisione della GUI, auto-live alla connessione, cursori del gimbal, programma di installazione | ✅ fatto (pacchetto 0.1.0 rilasciato) |
| 8 | Seconda fotocamera (un servizio per scheda), esportazione log (ZIP), aggiornamento automatico, disinstallazione dalla GUI, cursore live | ✅ fatto (pacchetto 1.1.0) |
| 9 | Connessione Wi-Fi automatica all'avvio del servizio, pulsante di riconnessione Wi-Fi, guida nell'app, manuali in PDF nell'archivio | ✅ fatto (1.1.5) |
| 10 | Ripetere la connessione Wi-Fi ogni minuto finché non arriva alcuna immagine (la fotocamera può essere accesa più tardi) | ✅ fatto (1.1.6) |
| 11 | Corruzione dell'immagine dalla fotocamera virtuale: il servizio scala alla dimensione del ring, il filtro controlla l'intestazione del ring e restituisce nero invece di un'immagine spostata | ✅ fatto (1.1.7) |
| 12 | Lo stallo si risana da sé: nessun fotogramma per minuti, il servizio ricostruisce la sessione da solo | ✅ fatto (1.1.8) |
| 13 | Installer: `-WlanSsid` con spazi non rompe più la fotocamera 1, e `--if-index` sopravvive alla registrazione del servizio | ✅ fatto (1.1.9) |
| 14 | Ridimensionamento che preserva le proporzioni nel ring (barre nere invece di un'immagine stirata) | ✅ fatto (1.1.10) |
| 15 | L'accoppiamento BLE si completa invece di interrompersi con `errore` | ✅ fatto (1.1.11) |
| 16 | Il binding della scheda sopravvive a un riavvio (GUID dell'interfaccia invece del numero della scheda) | ✅ fatto (1.1.12) |
| 17 | Barra dello zoom e scelta dell'obiettivo (grandangolo 1–15×, tele 4.5–22.5×), finestra del teleobiettivo | ✅ fatto (1.1.13) |
| 18 | Controllo della fotocamera dal PC: registrazione, deep tracking, anteprima live nell'app e il nome file di una registrazione | ✅ fatto (1.1.14) |
| 19 | La fotocamera virtuale sopravvive a un riavvio del servizio (il ring obsoleto viene sostituito invece che il dispositivo diventi inattivo) | ✅ fatto (1.1.15) |
| 20 | Uscita NDI: ogni servizio annuncia la propria immagine come propria sorgente NDI (OBS/DistroAV, vMix) | ✅ fatto (1.1.15) |
| 21 | Qualità immagine sul servizio: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometria dall'intestazione del ring, profili nel client | ✅ fatto (1.2.3) |
| 22 | Controllo Studio: sei preset PTZ (client, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, fotogrammi tally di registrazione e NDI | ✅ fatto (1.2.4) |
| 23 | Telemetria hardware: batteria, funzionamento a rete elettrica, spazio della scheda, tempo di registrazione rimanente e temperatura nella riga di stato e in `/api/status` | ✅ fatto (1.2.4) |
| 24 | Binding della scheda, secondo giro: il collegamento risolve di nuovo il GUID dell'interfaccia prima di **ogni** tentativo di connessione (misurato 2026-12-05: lo stesso dongle è passato da ifIndex 19 a 20, collegamento morto finché il servizio non è stato riavviato); un `--if-index` senza scheda Wi-Fi viene rifiutato invece di morire con "An invalid argument" | ✅ fatto (1.2.4) |
| 25 | Binding del profilo nella procedura guidata di configurazione: **Associa il profilo solo a questo adattatore** scrive il profilo Wi-Fi della fotocamera esclusivamente sulla scheda selezionata (`interface=`, `user=all`, `autoSwitch=false`) e lo cancella da ogni altra scheda wireless (misurato 2026-12-05: la scheda internet non ha più alcun profilo Luna in seguito, entrambi gli stream di nuovo a 30 fps) | ✅ fatto (1.2.4) |
| 26 | Gli adattatori virtuali Wi-Fi Direct non vengono più offerti nell'elenco delle schede (si dichiarano wireless ma non possono mai portare un profilo), e il binding del profilo pulisce rispetto alla scheda **selezionata** invece che al GUID memorizzato — altrimenti la scheda precedentemente associata manteneva il profilo della fotocamera | ✅ fatto (1.2.4) |
| 27 | Gli switch di geometria agiscono sul proprio pulsante **Applica geometria** (prima non scrivevano nulla finché non si premeva Applica del blocco qualità, cosa che sembrava «nessuna funzione»), e uno slot preset denominato non chiude più il client (un `{}` in un modello di formato generava un'eccezione durante il disegno) | ✅ fatto (1.2.5) |
| 28 | Browser delle clip: il pulsante **Registrazioni…** elenca i video sulla scheda di memoria della fotocamera (`GET_FILE_LIST` cmd 13 attraverso la sessione del servizio **in esecuzione**, `.mp4` + `.lrv` uniti in un'unica registrazione), recupera la dimensione tramite un header range (`HEAD` risponde `405`), scarica uno dopo l'altro tramite il servizio file della fotocamera e lascia un file interrotto come `.part` invece di far passare un MP4 a metà per completo (misurato 2026-12-06: 53.4 MB identici byte per byte, `cmd 38` è rimasto silenzioso → data dal nome file) | ✅ fatto (1.2.6) |
| 29 | Patrol e offset di tracking: movimento fluido tra due slot preset (passi da 100 ms dal tempo realmente trascorso, una pausa forzata viene scartata, la patrol si ferma su qualsiasi movimento manuale e quando il tracking si attiva) più un offset di composizione **in frazioni di fotogramma** (±0.45) durante il deep tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` in `/api/status`) | 🟡 patrol misurata contro la fotocamera (2026-12-06: la testa si muove costantemente da 0 ↔ 47° in ~9 s = 6°/s, 3 s di pausa a entrambe le estremità, un ciclo 22 s, `/api/patrol/start` e `/stop` entrambi `200`) — l'offset di tracking è stato **rifatto in 1.2.8**: il punto non è più seguito da un ciclo angolare lato client (che tremolava) ma impostato sulla fotocamera stessa (`cmd 244 SET_PRESET_COMPOSITION`, un punto per il **centro** della persona più il marcatore dell'app `0.0591 × 0.1051`), che poi lo mantiene con il proprio ciclo; nove posizioni fisse come nell'app, cursori liberi in frazioni di fotogramma; misurato sul dispositivo 2026-12-07 (obiettivo `0.267/0.447` → centro del soggetto `0.295/0.454`, riga superiore bloccata al bordo del fotogramma per una persona alta) (1.2.8) |
| 30 | Instant replay sul PC: gli ultimi secondi risiedono nella memoria del servizio e vengono scritti in una clip alla pressione di un pulsante (`--replay-seconds`, pulsante **Salva replay** o `Ctrl+Maiusc+R`, `POST /api/replay/save`, `Replay` in `/api/status`); remux in MP4/hvc1 senza ricodifica | ✅ attivato contro la fotocamera (2026-12-06, `--replay-seconds 15`): la clip contiene 14.95 s / 448 fotogrammi e si decodifica senza errori (hvc1, 1280×720, 29.97 fps); così facendo è emerso un difetto nella logica del buffer ora corretto — `Take()` partiva dal keyframe più recente invece che dal più vecchio all'interno della finestra, così la clip conteneva solo 0.0 s / 1.3 s (1.2.8) |

| 31 | Interfaccia: tre layout (**Assistente** — tre grandi pulsanti in primo piano, il resto sotto *Altro* —, **Cockpit** — il pannello completo con schede fotocamera/immagine/diagnostica/registro —, **Studio** — controlli a sinistra, grande anteprima a destra), un **mondo dei colori** (sistema/chiaro/scuro, barre del titolo scure, applicato prima della prima finestra) e **Ripristina i valori predefiniti** in ogni finestra di impostazioni (solo i campi di quella finestra, il collegamento con la fotocamera mantenuto, scritto solo al *Salva*) | ✅ fatto (1.2.8) |
| 32 | Accoppiamento e binding WLAN: dopo l'abbinamento, il profilo WLAN Windows della fotocamera viene associato a **esattamente una** scheda e rimosso da ogni altra; un profilo di un'altra fotocamera sulla scheda di destinazione viene segnalato invece di essere usato silenziosamente (entrambe le fotocamere sono `192.168.42.1`, solo la scheda le distingue); il successo è deciso rileggendo l'archivio dei profili, perché netsh segnala «successful» anche quando nulla è stato salvato. Due difetti di interfaccia corretti insieme: cambiare fotocamera ri-associa l'anteprima (prima la fotocamera precedente continuava a dipingere nell'immagine condivisa mentre la nuova non aveva ancora stato — l'immagine della fotocamera 2 nel profilo della fotocamera 1 mentre il suo servizio era inattivo), e **Esporta log** ora si trova anche a piè di pagina accanto a *Controlla aggiornamenti* e *Disinstalla* (raggiungibile in tutti e tre i layout) | ✅ fatto (1.2.9) |

Le fasi 0–5 sono verificate contro una Luna Ultra reale: bootstrap BLE e connessione Wi-Fi su
hardware reale, poi demux HEVC live, decodifica (720p30) nel
ring condiviso e un'acquisizione ffmpeg dalla fotocamera virtuale DirectShow.

**Più fotocamere funzionano:** ognuna con il proprio servizio sulla propria scheda — vedi
[Due fotocamere, due adattatori](#two-cameras-two-adapters); progettazione in
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Quando l'immagine arriva inclinata o senza colore

Scale diagonali, fantasmi spostati più volte, scala di grigi con una dominante di colore: non è un problema di
formato di OBS, e la finestra delle proprietà della fotocamera non può risolverlo. La causa è una **discrepanza di geometria
tra il ring e chi lo legge**: un lettore che assume una dimensione (o un passo di riga) diversa da quella che il ring
scrive davvero legge ogni fotogramma come una fetta sbagliata.

Dalla correzione del ridimensionamento:

- ffmpeg ridimensiona lo stream **preservando le proporzioni** alla dimensione del ring
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), così l'immagine resta
  corretta anche quando la fotocamera fornisce qualcos'altro. Uno stream che non è 16:9 riceve **barre nere**
  aggiunte in riempimento; fino alla 1.1.8 veniva invece stirato (immagine distorta, segnalato il 1 dic 2026). La nitidezza
  segue la dimensione dello stream; la prima volta che differiscono, il servizio registra un `Hinweis` con entrambe
  le dimensioni e la direzione delle barre.
- Il filtro legge l'intestazione del ring e, dalla 1.2.1, annuncia **esattamente la dimensione che il ring scrive**
  (ricadendo su 1280×720 mentre nessun ring è in esecuzione). Se l'intestazione non corrisponde ancora a ciò che il filtro
  offre, restituisce **nero** e registra il motivo invece di mostrare un'immagine spostata. Una dimensione modificata
  tramite `--width/--height` ha quindi effetto senza reinstallare la fotocamera.

Verifica sulla macchina del tester:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Due processi `lunabridge-service.exe` (uno in sessione 0 come servizio, uno avviato a mano in
sessione 1) scrivono nello stesso ring e producono fotogrammi strappati con bande spostate — non è un
problema di geometria ma doppio funzionamento.

## Compilazione e test

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Igiene della sessione (perché il gimbal resta sveglio)

La testa si parcheggia - punta in basso, immagine piatta/grigia - ogni volta che nulla la tiene attiva: è
lo stato di standby della fotocamera, e sul firmware attuale un semplice start-live non la
dispiega più. Quindi il servizio

* invia **cmd 118 `{1:5}`** prima di ogni start-live (di nuovo dopo ogni riconnessione), e
  non invia mai **118 `{1:1}`**, che è il segnale dell'app «ripiega per l'album»;
* rileva da sé lo stato parcheggiato dai fotogrammi decodificati: `ParkedFrameDetector` osserva
  la dispersione della luma e, dopo ~50 fotogrammi piatti, risveglia di nuovo la testa e riavvia il live
  (limitato a un tentativo ogni 15 s; `--no-rewake` lo disattiva);
* invia **cmd 2** (stop live) a un arresto pulito, come l'app lascia una sessione.

La fotocamera si parcheggia comunque da sé sul proprio timer **Auto Power Off** una volta che nessuna sessione è in corso -
imposta quel timer su *Mai* sul dispositivo se la testa deve restare fuori.

## Eseguire la fotocamera mock (senza hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Eseguire la fotocamera virtuale (senza hardware)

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

Il filtro legge il ring (`LunaBridgeFrames`) e ripete il fotogramma più recente a
25 fps; senza alcun produttore in esecuzione fornisce nero invece di bloccare il grafo.
Contratto tra le due parti: `[0..4096) header + slots × (stride × height × 3/2)`
byte, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` e la
struct `RingHeader` nel filtro devono restare sincronizzati.

**Matrice dei consumatori (cosa vede realmente il dispositivo):** ffmpeg/DirectShow ✅ verificato.
I consumatori solo Media Foundation (Chrome, Fotocamera di Windows 11) non vedono un
filtro solo DirectShow — è a questo che serve il percorso della fotocamera virtuale MF.

## Struttura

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

## Crediti

Conoscenza del protocollo e riferimenti pubblici:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — codec BLE/TCP, handshake P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — manuale del protocollo, documentazione di live-view e media (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — command ID e catture misurati.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — schema protobuf della community.

## Supporto

LunaBridge è gratuito e resterà gratuito. Se ti ha risparmiato un telefono nel mezzo, puoi
offrirmi un caffè — è ciò che fa andare avanti il lavoro sul protocollo:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licenza

Apache-2.0 — vedi [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
