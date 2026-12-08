# LunaBridge — Installazione su un PC Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [**Italiano**](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge trasforma la **Insta360 Luna Ultra** in una normale fotocamera Windows. Il PC
riceve il flusso live dalla fotocamera via Wi-Fi, lo decodifica sulla GPU e lo
pubblica in **due** punti:

| Percorso della fotocamera | Nome nelle applicazioni | previsto per |
|---|---|---|
| **Media Foundation** (videocamera virtuale moderna) | `LunaBridge (Windows Virtual Camera)` | Teams, app Fotocamera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, applicazioni Win32 più datate |

Entrambi mostrano la stessa immagine. Scegli quello che offre la tua applicazione.

---

## 1. Requisiti

* Windows 10 **2004 o successivo** (build 19041) o Windows 11 — le build precedenti non hanno
  una videocamera virtuale Media Foundation
* PC a 64 bit, ~1 GB libero su C:
* Diritti di amministratore **solo per l'installazione** (servizio Windows + registrazione COM)
* Fotocamera accesa, PC connesso al **proprio Wi-Fi** della fotocamera (`Luna Ultra … OSC`)
* Nessun .NET necessario — le applicazioni portano con sé il proprio runtime

> **Windows avvisa all'avvio:** i file non sono firmati (nessun certificato di firma
> del codice). SmartScreen segnala un «produttore sconosciuto» — «Ulteriori informazioni» →
> «Esegui comunque». È previsto.

## 2. Installazione

1. Decomprimi lo ZIP in una cartella **permanente**, ad es. `C:\Temp\LunaBridge-<Version>`
   (l'installazione direttamente dallo ZIP funziona, ma poi le informazioni di
   disinstallazione puntano nella cartella temporanea).
2. Fai doppio clic su **`Install.cmd`** → conferma la richiesta UAC.
3. Attendi che termini (`=== installation succeeded ===`). Il log viene scritto
   in `C:\ProgramData\LunaBridge\install.log`.

Cosa fa il programma di installazione:

| Passaggio | Destinazione |
|---|---|
| Copia | `C:\ProgramData\LunaBridge` (`app\` servizio, `client\` interfaccia, `bin\ffmpeg.exe`, filtro, DLL MF) |
| Registra | Videocamera Media Foundation + filtro DirectShow, a livello di sistema in `HKLM\SOFTWARE\Classes\CLSID` |
| Servizio | Servizio Windows `LunaBridge`, avvio automatico, riavvio in caso di crash, log `service.log` |
| Collegamenti | Menu Start + desktop → `LunaBridge-Client` |
| Voce | «App e funzionalità», disinstallabile dalle impostazioni di Windows |

IP della fotocamera diverso da `192.168.42.1`? Allora in un prompt dei comandi:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Tutti i messaggi seguono la lingua di visualizzazione di Windows. Forzala con
`-Language de` o `-Language en`. Lo stesso per la verifica:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Qualità immagine (facoltativa)

Per impostazione predefinita il servizio fornisce **720p senza filtri** — esattamente l'immagine che avevi prima. Se
vuoi di più, puoi indicarlo al momento dell'installazione (imposta solo i flag di qualità del servizio):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Parametri: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. Un **aggiornamento senza questi parametri mantiene l'impostazione esistente.** La
modifica successiva funziona in qualsiasi momento nel client tramite **Servizi e connessione → Qualità immagine del servizio** (lo stesso
script `Set-LunaBridgeQuality.ps1`, una richiesta UAC, il servizio si riavvia). Dettagli: manuale §18.

### Seconda fotocamera (facoltativa)

Ogni fotocamera ha bisogno della **propria scheda Wi-Fi** — Windows non può trovarsi nella rete domestica/ufficio
e nella rete della fotocamera contemporaneamente sulla stessa scheda. Chi collega la fotocamera tramite
l'unica scheda Wi-Fi del PC perde l'accesso a Internet di quella scheda.

1. Collega la seconda scheda Wi-Fi alla rete della seconda fotocamera (`Luna Ultra … OSC`).
2. Esegui **`Zweite-Kamera.cmd`** da questa cartella (una richiesta UAC). Chiede l'indice della scheda
   — Invio accetta 46. Il client mostra l'indice nella riga **Scheda Wi-Fi**, oppure esegui
   `netsh interface ipv4 show interfaces`.
3. La fotocamera 2 compare come **`LunaBridge 2 Virtual Camera`** (DirectShow) risp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Scegli la fotocamera in alto nel client —
   la riga **Scheda Wi-Fi** mostra allora la rete di *quella* fotocamera (`WLAN 4 (ifIndex 46)`).

Inoltre nel client: **Guida** (guida rapida nell'app più i PDF dal pacchetto — funziona
senza Internet, cioè anche nel Wi-Fi della fotocamera), **Esporta log (ZIP)** per i casi di
assistenza (log, impostazioni, stato di entrambe le fotocamere, dati di scheda/rete, log del servizio), **Controlla aggiornamenti all'avvio** con *Controlla ora*, e
**Disinstalla** per il servizio e la videocamera virtuale.

## 3. Collegamento della fotocamera

1. Accendi la fotocamera (il suo Wi-Fi OSC si avvia solo allora). Collega il PC al Wi-Fi
   `Luna Ultra … OSC` **manualmente una volta** — è allora che Windows crea il profilo, e solo un
   profilo esistente potrà essere usato dal servizio in seguito.
2. Avvia **`LunaBridge-Client`** (collegamento sul desktop). **Il servizio si collega da solo al Wi-Fi della
   fotocamera salvato all'avvio** e scrive l'esito nel log, ad es.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Se
   fallisce, il log contiene un avviso con un suggerimento in linguaggio semplice, ad es.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` oppure
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (i messaggi del servizio sono in tedesco).
3. Se il collegamento **cade in seguito**, premi **`Connetti Wi-Fi`** nel client — senza le impostazioni Wi-Fi
   di Windows. Questo richiede comunque una rete che sia stata **abbinata manualmente una volta**. Non
   devi però premere nulla: **finché non arriva alcuna immagine, il servizio ripete il collegamento ogni
   minuto** (disattivalo con `--wlan-retry-sec 0`). Così puoi accendere la fotocamera più tardi — il
   servizio la recupera da solo e registra
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Le righe in alto mostrano lo stato: **Servizio**, **Canale di controllo**, **Video** (fps, fotogrammi),
   **Angolo testa**, **Scheda Wi-Fi** (`WLAN 4 (ifIndex 46)`) e **Fotocamera**. Accanto a esse i
   pulsanti **Connetti**, **Avvia/Arresta servizio**, **Riavvia/Arresta video**, i cursori della testa della fotocamera e
   **Guida** (guida rapida nell'app, più i PDF di questo pacchetto).

## 4. Selezione della fotocamera in un'applicazione

* **Teams / app Fotocamera / browser:** fotocamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** sorgente «Video Capture Device» → `LunaBridge Virtual Camera`

Valori predefiniti (regolabili nella finestra delle proprietà DirectShow): luminosità 116,
contrasto 128, saturazione 128. I valori risiedono in
`C:\ProgramData\LunaBridge\procamp.txt` e sopravvivono ai riavvii.

In **OBS** esiste anche «Configure Video» con formato/velocità — inutile per
LunaBridge: la negoziazione restituisce sempre NV12 alle dimensioni della fotocamera (quindi gli elenchi a discesa formato e velocità
mostrano 0 voci). L'immagine arriva come configurata.

## 5. Verifica e diagnostica

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Mostra lo stato del servizio, le registrazioni, i file e le ultime righe del log del servizio.
Per la verifica completa del contenuto incluso SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Luoghi utili quando qualcosa non va:

* `C:\ProgramData\LunaBridge\install.log` — cosa ha fatto il programma di installazione
* `C:\ProgramData\LunaBridge\service.log` — stato, tentativi di connessione, errori
* Visualizzatore eventi → Registri di Windows → Sistema → origine `Service Control Manager`

**La fotocamera non compare?** Riavvia il servizio
(`Restart-Service LunaBridge` in un prompt dei comandi come amministratore) e riavvia l'
applicazione. Teams/Chrome a volte mantengono la videocamera virtuale bloccata dopo l'uscita.

## 6. Disinstallazione

`Uninstall.cmd` (conferma come amministratore) o Impostazioni di Windows → App → «LunaBridge».
Rimuove il servizio, entrambe le registrazioni e i collegamenti.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

I log, `procamp.txt` e le impostazioni restano per impostazione predefinita — utile se vuoi solo
reinstallare.

## 7. Limiti noti di questa versione

* Nessuna firma del codice → avviso di SmartScreen per il programma di installazione, e le applicazioni
  elencano la fotocamera sotto un produttore sconosciuto.
* **Flusso video e anteprima del display della fotocamera contemporaneamente** è ancora un obiettivo di progetto
  aperto (l'app Android della fotocamera sa fare entrambe le cose); in modalità Wi-Fi LunaBridge esegue solo lo
  streaming.
* Solo Windows a 64 bit; la videocamera virtuale richiede Windows 10 2004+.
* La **qualità immagine** viene letta all'**avvio del servizio**: modificarla costa un riavvio del servizio
  (qualche secondo senza immagine). I valori di upscaling/GPU sono misurazioni ffmpeg delle pipeline
  candidate, non misurate attraverso il ring; `vulkan` è implementato ma non misurato su una macchina
  NVIDIA.
* Un PC per sessione della fotocamera: mentre LunaBridge è in esecuzione, l'app dello smartphone non
  dovrebbe eseguire lo streaming contemporaneamente.
