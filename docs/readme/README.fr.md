# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [**Français**](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Choisissez parmi six styles intégrés ou importez un fichier .cube. Réglez l’intensité (0–100 %) pour la caméra virtuelle et la sortie NDI.

**Votre Insta360 Luna Ultra comme une caméra Windows ordinaire — en Wi-Fi, sans carte de capture, sans HDMI, sans
téléphone dans la boucle.** Image *et* commande en même temps sur le PC, dans le logiciel que vous utilisez
déjà : tête motorisée, zoom avec choix de l'objectif, exposition, balance des blancs, enregistrement, Deep Tracking,
aperçu en direct.

> Projet indépendant. Sans affiliation, approbation ni soutien d'Insta360
> (Arashi Vision Inc.). « Insta360 » et « Luna » sont des marques d'Arashi Vision Inc.,
> utilisées ici à titre d'identification uniquement. Aucun SDK Insta360 n'est utilisé.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge sous Windows" width="640">
</p>

## Ce qu'il vous apporte

**Votre caméra dans chaque application que vous utilisez déjà.** L'image en direct est diffusée comme caméra virtuelle
(Media Foundation et DirectShow) et comme source NDI — Teams, Zoom, OBS, l'application Caméra de Windows,
Chrome/Edge, vMix. Sans carte de capture, sans HDMI, sans téléphone.

**Contrôle total depuis le bureau.** Tête (panoramique/inclinaison), une barre de zoom avec choix de l'objectif (grand-angle 1–15×, téléobjectif
4.5–22.5×), une fenêtre téléobjectif, l'exposition et la balance des blancs, le démarrage/l'arrêt de l'enregistrement et le Deep Tracking — depuis
le client, pas depuis l'application téléphone de la caméra.

**Des positions fixes en une pression.** Six préréglages par caméra (panoramique, inclinaison, palier de zoom et objectif en un) sur
`Ctrl+1` … `Ctrl+6`, plus un point de terminaison HTTP local que Stream Deck ou Bitfocus Companion peut piloter.

**L'enregistrement se fait sur la caméra, pas sur le PC.** Démarrage et arrêt depuis le client ; le fichier atterrit sur
la carte de la caméra avec les réglages qui y sont définis, et l'image en direct continue de tourner
(mesuré : ~30 fps inchangés).

**Les dernières secondes ne sont pas perdues.** **Enregistrer le replay** (`Ctrl+Shift+R`) écrit les dernières secondes depuis
la mémoire vers le disque — sans toucher à la caméra et sans interrompre l'enregistrement.

**Un suivi vérifiable — et une position que la caméra tient elle-même.** Démarrer/arrêter se comporte comme une pression
sur le bouton joystick, et l'aperçu intégré à l'application dessine le rectangle de suivi en rouge. Pendant le Deep Tracking, la
personne suivie est placée sur l'une des **neuf positions fixes** de l'application Insta360 — ou sur n'importe quel endroit
que vous définissez **en fractions d'image** (`±0.45`) — et la **caméra les y maintient avec sa propre boucle
de régulation**. Le **pendulage** effectue un panoramique fluide entre deux positions enregistrées ; un mouvement manuel ou le passage du suivi en
marche le met en pause, le même bouton le reprend.

**Batterie, carte et température d'un coup d'œil.** La ligne d'état montre ce que la caméra a réellement
signalé — charge, secteur, espace libre, temps d'enregistrement restant, température du capteur — ou « aucune remontée
de la caméra pour l'instant » au lieu d'un 0 % inventé, et passe à l'orange sous 15 % de batterie, sur une carte
presque pleine ou un capteur chaud.

**Les clips de la carte sans la retirer.** Le navigateur de clips (**Enregistrements…**) liste les vidéos sur la
carte mémoire de la caméra — date, durée, taille — et les télécharge via le service de fichiers Wi-Fi de la caméra.
Rien sur la carte n'est touché : aucune suppression, aucun écrasement.

**Une image plus nette là où vous le décidez.** La mise à l'échelle Lanczos, le décodage GPU, la netteté et la réduction du bruit
s'activent comme profil par caméra (Services et connexion → Qualité d'image). La caméra envoie du 720p en
Wi-Fi ; la mettre à l'échelle une fois, correctement, avant que l'application ne la voie donne un meilleur rendu et coûte moins de CPU.

**Trois dispositions — une pour chaque tâche.** *Assistant* met au premier plan les trois choses que vous faites réellement
(enregistrer, sauvegarder les dernières secondes, orienter la tête) et replie tout le reste sous *Plus* ; *Cockpit* est
le tableau complet avec des onglets pour la caméra, l'image, le diagnostic et le journal ; *Studio* garde la commande à gauche
et un grand aperçu à droite. Le **jeu de couleurs** (Comme Windows, Clair, Sombre) est mémorisé, barres de titre sombres comprises.

**Il fonctionne sans surveillance.** Le service rejoint le Wi-Fi enregistré de la caméra au démarrage et répète la connexion une fois
par minute tant qu'aucune image n'arrive ; si les images se figent pendant des minutes, il reconstruit la session, et une tête
en veille est réveillée automatiquement.

**Deux caméras, deux adaptateurs, deux sources.** Chaque Luna Ultra reçoit sa propre carte Wi-Fi et son propre
service — deux caméras virtuelles et deux sources NDI, capturées indépendamment. Deux angles sans mélangeur et sans second PC.

**Gratuit et ouvert.** Apache-2.0, aucun SDK Insta360, aucun compte, aucune télémétrie. Windows 10 2004+ ou
Windows 11, 64 bits, **aucune installation de .NET** — le paquet embarque son propre runtime. L'**Aide** intégrée à l'application
fonctionne sans internet (vous êtes sur le Wi-Fi de la caméra, après tout), et **Exporter les journaux (ZIP)** rassemble
dans un seul fichier tout ce dont une demande d'assistance a besoin.

## Pourquoi il vaut la peine d'être soutenu

La Luna Ultra est une excellente caméra qui, sinon, ne parle qu'à l'application téléphone d'Insta360 — ce projet
la donne au PC. Tout ici a été mesuré sur du matériel réel plutôt que deviné : le flux a été
décomposé, les commandes ont été sondées sur la caméra, et les chiffres de ce README sont ceux qui en sont
revenus (voir [État](#status)). C'est un projet d'une seule personne, aucun fabricant ne le soutient, et il reste
indépendant à dessein.

S'il vous épargne une carte de capture, une seconde personne à la tête ou une prise gâchée, vous pouvez rendre
quelque chose :

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — le lien de la page d'accueil de ce dépôt.
- **Mettez-lui une étoile et parlez-en.** Pour un outil comme celui-ci, une étoile fait office de publicité.
- **Signalez ce qui casse, et comment tourne votre configuration.** Un ZIP de journaux et une description valent mieux qu'une supposition — les retours
  d'autres matériels sont le seul moyen de garder ces chiffres honnêtes.

Tout ce qui est technique — installation, protocole, architecture, mesures — se trouve ci-dessous.


## Téléchargement et installation

Windows 10 2004+ ou Windows 11, 64 bits. **Aucune installation de .NET nécessaire** — le paquet
embarque son propre runtime.

1. Téléchargez `LunaBridge-<version>-win-x64.zip` depuis la
   [dernière version](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Décompressez-le dans un dossier permanent et exécutez **`Install.cmd`** (une invite UAC).
3. Rejoignez le point d'accès Wi-Fi de la caméra (`Luna Ultra … OSC`) et démarrez **LunaBridge Client** — ou appuyez sur
   **Connecter le Wi-Fi** dans le client. Si la caméra est déjà un profil Wi-Fi enregistré, le service
   le rejoint de lui-même dès son démarrage et écrit le résultat dans le journal.

> **Important : une connexion Wi-Fi par caméra.** LunaBridge se lie à **une** carte Wi-Fi
> (`--if-index`) et maintient en permanence sa liaison avec le point d'accès de la caméra. Utilisez une
> **seconde** carte (une clé Wi-Fi USB) pour cela et laissez-la à la caméra seule. Celui
> qui apparie la caméra via l'unique carte Wi-Fi du PC perd l'internet de cette carte : Windows
> ne peut pas être simultanément dans votre réseau domestique/de bureau et dans le réseau de la caméra sur la même carte. Voir [Deux caméras, deux adaptateurs](#two-cameras-two-adapters).

Choisissez la caméra dans votre application :

| Consommateur | Appareil |
| --- | --- |
| Teams, application Caméra, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, applications Win32 plus anciennes | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` pour la caméra 2 (NDI ; nécessite le runtime NDI gratuit, voir [Sortie NDI](#ndi-output)) |

Dans le client : **Exporter les journaux (ZIP)** rassemble le journal de l'interface, les paramètres, l'état des deux
caméras, les données d'adaptateur et de réseau ainsi que les journaux du service dans un seul fichier pour les demandes d'assistance.
**Rechercher les mises à jour au démarrage** (plus *Vérifier maintenant*) récupère les nouvelles versions depuis GitHub, et
**Désinstaller** supprime à nouveau le service et la caméra virtuelle. L'option
**Déplacer la tête en direct pendant que le curseur est maintenu** fait suivre directement la tête au curseur —
sans elle, la tête ne bouge que lorsque vous relâchez.

**Bon à savoir :** le service rejoint de lui-même le profil Wi-Fi enregistré de la caméra au démarrage et répète
la connexion une fois par minute tant qu'aucune image n'arrive — la caméra peut donc être allumée bien après le PC.
**Connecter le Wi-Fi** dans le client fait de même à la demande, et **Aide** ouvre un guide en six étapes dans
l'application ; il fonctionne sur le Wi-Fi de la caméra, où il n'y a pas d'internet.

Les binaires ne sont pas signés, SmartScreen avertira donc une fois — c'est attendu.
Instructions pas à pas, diagnostic et désinstallation : [guide d'installation (anglais)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Manuel d'utilisation complet (de l'installation à la désinstallation, chaque fenêtre et chaque message) :
[**Manuel d'utilisation (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
tous deux livrés dans l'archive de version et à côté du client dans `help\`.

Reconstruire vous-même l'archive de version :

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Deux caméras, deux adaptateurs

Chaque Luna Ultra reçoit **sa propre carte Wi-Fi** et **son propre service**. Les deux caméras répondent sur
`192.168.42.1` — la seule chose qui les distingue est la carte (`ifIndex`) à laquelle le service est
lié.

1. Rejoignez la première caméra avec la première carte, exécutez `Install.cmd` (caméra 1 → caméra virtuelle
   `LunaBridge Virtual Camera`).
2. Rejoignez la seconde caméra avec la seconde carte, puis exécutez
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **en tant qu'administrateur**
   (caméra 2 → `LunaBridge 2 Virtual Camera`).
3. Dans le client LunaBridge, choisissez la caméra en haut : la ligne **Adaptateur Wi-Fi** indique sur quel
   réseau *cette* caméra se trouve (`WLAN 4 (ifIndex 46)`) afin que deux caméras ne puissent pas être confondues.

Si deux caméras partagent une carte, l'appairage échoue ou la liaison vidéo tombe — chaque caméra a besoin de sa
propre connexion.

## Sortie NDI

Chaque service annonce aussi son image sur le réseau comme **source NDI** — aucun logiciel supplémentaire, aucun
second flux depuis la caméra :

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Le préfixe du nom de la machine provient du runtime NDI, pas de LunaBridge. Nécessite le runtime NDI
gratuit (NDI 5 ou 6, depuis ndi.video) sur la machine qui exécute le service ; sans lui, le service tourne
sans changement et la ligne **NDI :** du client indique `runtime not found` — un bouton **Télécharger le runtime NDI**
à côté de cette ligne ouvre la page officielle. Sans récepteur connecté, le
service ne copie aucune image et n'envoie rien — le ring n'est lu qu'une fois qu'un récepteur se connecte.
`--no-ndi` désactive la sortie, `--ndi-name` la renomme (programme d'installation : `-NoNdi`, `-NdiName`). Détails :
manuel, section 17. Les récepteurs NDI doivent chercher sur le LAN/WLAN normal — pas dans le sous-réseau AP isolé de la caméra `192.168.42.0/24`.

## Qualité d'image (mise à l'échelle, décodage GPU, netteté)

Conception, mesures et ce qui a été écarté : [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

La caméra envoie du 720p en Wi-Fi ; le service décode le HEVC et écrit des images NV12 dans le ring
partagé que lisent la caméra virtuelle et le NDI. **La manière** dont cela se produit est un réglage du service, pas un
chemin de code figé :

| Commutateur du service | Valeurs | Valeur par défaut |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= ancien comportement) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | géométrie publiée (ring, caméra virtuelle, NDI) | `1280` / `720` |

**Remarque pratique sur `--hwdec cuda` :** avec le décodage matériel, les images décodées sont recopiées de la VRAM vers la
RAM système (`hwdownload`) avant d'atteindre le ring partagé `LunaBridgeFrames` et le NDI. Sur un
iGPU faible, deux caméras en `--hwdec` font tourner cette recopie deux fois sur le même bus PCIe — pour du
720p30, le décodage purement CPU (`off`) peut donner une charge de bus plus faible et des débits d'images plus stables que `--hwdec`.

Tout se passe à l'intérieur du processus enfant ffmpeg (la chaîne `-vf` et les options hwaccel). Aucune nouvelle
dépendance native, aucune mémoire GPU dans le ring : ffmpeg écrit toujours exactement une image NV12 de la
taille cible vers `pipe:1`.

**Les valeurs par défaut reproduisent l'ancien comportement octet par octet.** Un test unitaire compare la liste complète
d'arguments de `VideoPipelineOptions.Default` avec celle auparavant codée en dur, de sorte que « rien
de sélectionné » ne puisse modifier discrètement l'image.

### Ce que cela apporte (mesuré sur la machine de développement, HEVC 720p → 1080p, temps CPU par image)

| Chemin | CPU/image |
|---|---|
| passthrough 720p (sans mise à l'échelle) | ~1.2 ms |
| CPU `scale` bilinear *(l'ancien chemin)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| Décodage NVDEC + `scale_cuda` | 0.53 ms |
| décodage logiciel + CPU lanczos | 8.5 ms |

Deux remarques honnêtes. La mise à l'échelle n'invente aucun détail — la source reste du 720p, et le gain est *une* bonne
étape de mise à l'échelle avec Lanczos au lieu d'une seconde, médiocre, à l'intérieur de Teams ou OBS, plus la netteté CAS
contre le flou que laisse la compression Wi-Fi. Et une sortie 1440p/2160p rend l'image plus grande, pas meilleure.

### Le changer

* **Dans le client :** *Services et connexion → Qualité d'image du service*, choisissez un profil, **Appliquer**. Le bouton
  appelle `Set-LunaBridgeQuality.ps1`, qui ne réécrit que les indicateurs de qualité dans l'enregistrement du service
  (`sc.exe config`) et redémarre le service. L'enregistrement de la caméra virtuelle n'est
  jamais touché — le recréer laisserait des entrées en double dans Teams et Zoom. La carte d'état
  affiche sous **Qualité d'image :** ce que le service signale ; un service trop ancien pour connaître le champ
  ne signale rien et l'application le dit au lieu de deviner.
* **Dans un terminal :**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` supprime tous les indicateurs, `-DryRun` se contente d'afficher, `-NoRestart` écrit sans redémarrer.
* **Lors de l'installation ou de la mise à jour :** `Install-LunaBridge.ps1` accepte les mêmes commutateurs (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`) ; une
  mise à jour sans eux conserve ce que le service avait déjà.

Windows demande des droits (UAC) pour le changement de profil, car l'enregistrement du service réside dans
`HKLM\SYSTEM\CurrentControlSet\Services`. Le profil s'y trouve aussi, il survit donc aux mises à jour et
disparaît avec le service lors de la désinstallation.

### Pourquoi la caméra virtuelle suit

`--width/--height` était autrefois un piège : le ring et le filtre DirectShow étaient codés en dur à 1280x720, si bien qu'un
ring plus grand faisait lire chaque image comme une tranche décalée (escaliers diagonaux, images fantômes, chroma
dans le plan de luma = niveaux de gris). Le filtre DirectShow comme la source Media Foundation prennent désormais
la géométrie depuis l'**en-tête du ring** et annoncent exactement ce que produit le service, avec repli
sur 1280x720 tant qu'aucun ring ne tourne.

## Pourquoi c'est possible

La caméra parle son propre protocole Bluetooth et Wi-Fi. Ce que construit ce projet, c'est le
**côté Windows** : un service en arrière-plan qui possède la liaison avec la caméra et un périphérique de caméra virtuelle
qui la consomme.

## Architecture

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

* **Service contrôleur** — le producteur. Possède la liaison radio, effectue la poignée
  de main UCD2, démultiplexe les images média de type 1, décode, écrit les images dans un
  tampon circulaire partagé.
* **Filtre de caméra virtuelle** — un mince filtre source DirectShow enregistré avec
  `regsvr32`. Il s'exécute dans le processus de l'application consommatrice et lit les images depuis
  le tampon circulaire. C'est le même modèle qu'utilise OBS Virtual Camera, et c'est pourquoi
  la caméra apparaît dans chaque consommateur DirectShow.
* **Pipeline vidéo** — l'étape de décodage est un processus enfant ffmpeg, configuré par
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Ses indicateurs sont des réglages du service
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`) ; les valeurs par défaut correspondent au
  pipeline auparavant codé en dur, vérifié par un test unitaire. Le client les change dans
  *Services et connexion → Qualité d'image du service* via `Set-LunaBridgeQuality.ps1`.

**Réseau :** une **seconde carte Wi-Fi dédiée** rejoint le point d'accès de la caméra et
porte une route `192.168.42.0/24`, de sorte que la carte principale conserve internet/LAN.

## État

| Phase | Périmètre | État |
| --- | --- | --- |
| 0 | Codec UCD2, somme de contrôle, serveur de caméra simulée, tests de protocole | ✅ fait |
| 1 | Amorçage BLE (réveil, poignée de main P-256/AES-GCM, identifiants Wi-Fi) | ✅ vérifié (caméra réelle) |
| 2 | Connexion Wi-Fi sur la 2e carte + session TCP | ✅ vérifié (caméra réelle) |
| 3 | Démarrage du direct, démultiplexage HEVC, vérification face à la caméra réelle | ✅ vérifié (caméra réelle) |
| 4 | Décodage en images, ring en mémoire partagée | ✅ vérifié (caméra réelle, 720p30) |
| 5 | Filtre de caméra virtuelle DirectShow | ✅ vérifié (caméra réelle, capture ffmpeg) |
| 6 | Empaquetage du service, configuration, canal de commande | ✅ service Windows installé, direct 720p30 |
| 7 | Refonte de l'interface, direct automatique à la connexion, curseurs de la tête, programme d'installation | ✅ fait (paquet 0.1.0 publié) |
| 8 | Seconde caméra (un service par carte), export des journaux (ZIP), mise à jour automatique, désinstallation depuis l'interface, curseur en direct | ✅ fait (paquet 1.1.0) |
| 9 | Connexion Wi-Fi automatique au démarrage du service, bouton de reconnexion Wi-Fi, aide intégrée, manuels en PDF dans l'archive | ✅ fait (1.1.5) |
| 10 | Répéter la connexion Wi-Fi chaque minute tant qu'aucune image n'arrive (la caméra peut être allumée plus tard) | ✅ fait (1.1.6) |
| 11 | Image corrompue depuis la caméra virtuelle : le service met à l'échelle à la taille du ring, le filtre vérifie l'en-tête du ring et renvoie du noir au lieu d'une image décalée | ✅ fait (1.1.7) |
| 12 | Le blocage se répare de lui-même : aucune image pendant des minutes, le service reconstruit la session seul | ✅ fait (1.1.8) |
| 13 | Programme d'installation : `-WlanSsid` avec des espaces ne casse plus la caméra 1, et `--if-index` survit à l'enregistrement du service | ✅ fait (1.1.9) |
| 14 | Mise à l'échelle préservant le rapport d'image dans le ring (bandes noires au lieu d'une image étirée) | ✅ fait (1.1.10) |
| 15 | L'appairage BLE s'achève au lieu d'avorter avec `erreur` | ✅ fait (1.1.11) |
| 16 | La liaison de la carte survit à un redémarrage (GUID d'interface au lieu du numéro de carte) | ✅ fait (1.1.12) |
| 17 | Barre de zoom et choix de l'objectif (grand-angle 1–15×, téléobjectif 4.5–22.5×), fenêtre téléobjectif | ✅ fait (1.1.13) |
| 18 | Commande de la caméra depuis le PC : enregistrement, Deep Tracking, aperçu en direct dans l'application, et le nom de fichier d'un enregistrement | ✅ fait (1.1.14) |
| 19 | La caméra virtuelle survit à un redémarrage du service (le ring obsolète est remplacé au lieu que le périphérique meure) | ✅ fait (1.1.15) |
| 20 | Sortie NDI : chaque service annonce son image comme sa propre source NDI (OBS/DistroAV, vMix) | ✅ fait (1.1.15) |
| 21 | Qualité d'image sur le service : `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, géométrie depuis l'en-tête du ring, profils dans le client | ✅ fait (1.2.3) |
| 22 | Commande Studio : six préréglages PTZ (client, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, images tally de l'enregistrement et du NDI | ✅ fait (1.2.4) |
| 23 | Télémétrie matérielle : batterie, fonctionnement sur secteur, espace de la carte, temps d'enregistrement restant et température dans la ligne d'état et dans `/api/status` | ✅ fait (1.2.4) |
| 24 | Liaison de la carte, second tour : la liaison résout à nouveau le GUID d'interface avant **chaque** tentative de connexion (mesuré le 2026-12-05 : le même dongle est passé de l'ifIndex 19 à 20, liaison morte jusqu'au redémarrage du service) ; un `--if-index` sans carte Wi-Fi est rejeté au lieu de mourir avec « An invalid argument » | ✅ fait (1.2.4) |
| 25 | Liaison du profil dans l'assistant de configuration : **Lier le profil uniquement à cette carte** écrit le profil Wi-Fi de la caméra exclusivement sur la carte sélectionnée (`interface=`, `user=all`, `autoSwitch=false`) et le supprime de toutes les autres cartes sans fil (mesuré le 2026-12-05 : la carte internet n'a plus de profil Luna ensuite, les deux flux de retour à 30 fps) | ✅ fait (1.2.4) |
| 26 | Les cartes virtuelles Wi-Fi Direct ne sont plus proposées dans la liste des cartes (elles se déclarent sans fil mais ne peuvent jamais porter de profil), et la liaison de profil nettoie par rapport à la carte **sélectionnée** au lieu du GUID enregistré — sinon la carte préalablement liée conservait le profil de la caméra | ✅ fait (1.2.4) |
| 27 | Les commutateurs de géométrie agissent sur leur propre bouton **Appliquer la géométrie** (auparavant ils n'écrivaient rien tant que le bouton Appliquer du bloc qualité n'était pas enfoncé, ce qui donnait l'impression de « ne pas fonctionner »), et un emplacement de préréglage nommé ne ferme plus le client (un `{}` dans un motif de format levait une exception pendant le dessin) | ✅ fait (1.2.5) |
| 28 | Navigateur de clips : le bouton **Enregistrements…** liste les vidéos sur la carte mémoire de la caméra (`GET_FILE_LIST` cmd 13 via la session du service **en cours d'exécution**, `.mp4` + `.lrv` fusionnés en un seul enregistrement), récupère la taille via un en-tête de plage (`HEAD` répond `405`), télécharge l'un après l'autre via le service de fichiers de la caméra et laisse un fichier interrompu en `.part` au lieu de faire passer un demi-MP4 pour complet (mesuré le 2026-12-06 : 53.4 MB exacts à l'octet, `cmd 38` est resté silencieux → date d'après le nom du fichier) | ✅ fait (1.2.6) |
| 29 | Pendulage et décalage de suivi : mouvement fluide entre deux emplacements de préréglage (pas de 100 ms depuis le temps réellement écoulé, une pause forcée est ignorée, le pendulage s'arrête à tout mouvement manuel et lorsque le suivi s'active) plus un décalage de composition en **fractions d'image** (±0.45) pendant le Deep Tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` dans `/api/status`) | 🟡 pendulage mesuré face à la caméra (2026-12-06 : la tête se déplace régulièrement de 0 ↔ 47° en ~9 s = 6°/s, 3 s d'arrêt aux deux extrémités, un cycle de 22 s, `/api/patrol/start` et `/stop` tous deux `200`) — le décalage de suivi a été **retravaillé en 1.2.8** : l'endroit n'est plus suivi par une boucle d'angle côté client (qui tremblait) mais défini sur la caméra elle-même (`cmd 244 SET_PRESET_COMPOSITION`, un point pour le **centre** de la personne plus le marqueur de l'application `0.0591 × 0.1051`), qui le maintient ensuite avec sa propre boucle ; neuf positions fixes comme l'application, curseurs libres en fractions d'image ; mesuré sur l'appareil le 2026-12-07 (cible `0.267/0.447` → centre du sujet `0.295/0.454`, rangée supérieure rognée au bord du cadre pour une personne de grande taille) (1.2.8) |
| 30 | Replay instantané sur le PC : les dernières secondes résident dans la mémoire du service et sont écrites dans un clip au pressage d'un bouton (`--replay-seconds`, bouton **Enregistrer le replay** ou `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` dans `/api/status`) ; remux vers MP4/hvc1 sans réencodage | ✅ déclenché face à la caméra (2026-12-06, `--replay-seconds 15`) : le clip contient 14.95 s / 448 images et se décode sans erreur (hvc1, 1280×720, 29.97 fps) ; ce faisant, un défaut dans la logique du tampon a été mis au jour, désormais corrigé — `Take()` commençait à l'image-clé la plus récente au lieu de la plus ancienne dans la fenêtre, si bien que le clip ne contenait que 0.0 s / 1.3 s (1.2.8) |

| 31 | Interface : trois dispositions (**Assistant** — trois grands boutons au premier plan, le reste sous *Plus* —, **Cockpit** — le tableau complet avec des onglets caméra/image/diagnostic/journal —, **Studio** — commande à gauche, grand aperçu à droite), un **jeu de couleurs** (système/clair/sombre, barres de titre sombres, appliqué avant la première fenêtre) et **Réinitialiser** dans chaque fenêtre de paramètres (uniquement les champs de cette fenêtre, la liaison avec la caméra conservée, écrit uniquement sur *Enregistrer*) | ✅ fait (1.2.8) |
| 32 | Appairage et liaison WLAN : après l'appairage, le profil WLAN Windows de la caméra est lié à **exactement une** carte et supprimé de toutes les autres ; un profil d'une autre caméra sur la carte cible est signalé au lieu d'être utilisé en silence (les deux caméras sont `192.168.42.1`, seule la carte les distingue) ; le succès est décidé en relisant le magasin de profils, car netsh signale « réussi » même quand rien n'a été enregistré. Deux défauts d'interface corrigés au passage : changer de caméra relie à nouveau l'aperçu (auparavant, la caméra précédente continuait de peindre dans l'image partagée alors que la nouvelle n'avait pas encore d'état — l'image de la caméra 2 dans le profil de la caméra 1 alors que son service était arrêté), et **Exporter les journaux** se trouve désormais aussi dans le pied de page à côté de *Rechercher les mises à jour* et *Désinstaller* (accessible dans les trois dispositions) | ✅ fait (1.2.9) |

Les phases 0–5 sont vérifiées face à une vraie Luna Ultra : amorçage BLE et connexion Wi-Fi sur
le matériel réel, puis démultiplexage HEVC en direct, décodage (720p30) dans le
ring partagé et une capture ffmpeg depuis la caméra virtuelle DirectShow.

**Plusieurs caméras fonctionnent :** chacune avec son propre service sur sa propre carte — voir
[Deux caméras, deux adaptateurs](#two-cameras-two-adapters) ; conception dans
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Quand l'image arrive de travers ou sans couleur

Escaliers diagonaux, images fantômes décalées plusieurs fois, niveaux de gris avec une dominante de couleur : ce n'est pas un problème
de format OBS, et la boîte de dialogue des propriétés de la caméra ne peut pas le corriger. La cause est une **incohérence
de géométrie entre le ring et celui qui le lit** : un lecteur qui suppose une autre taille (ou un autre pas de ligne) que celle que le ring
écrit réellement lit chaque image comme une mauvaise tranche.

Depuis le correctif de mise à l'échelle :

- ffmpeg met le flux à l'échelle **en préservant le rapport d'image** vers la taille du ring
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), de sorte que l'image reste
  correcte même quand la caméra livre autre chose. Un flux qui n'est pas en 16:9 reçoit des **bandes noires**
  ; jusqu'à 1.1.8 il était étiré à la place (image déformée, signalé le 1er déc. 2026). La netteté
  suit la taille du flux ; le service journalise un `Hinweis` avec les deux tailles et la direction des bandes la première
  fois qu'elles diffèrent.
- Le filtre lit l'en-tête du ring et, depuis 1.2.1, annonce **exactement la taille que le ring écrit**
  (avec repli sur 1280×720 tant qu'aucun ring ne tourne). Si l'en-tête ne correspond toujours pas à ce que le filtre
  propose, il renvoie du **noir** et journalise la raison au lieu d'afficher une image décalée. Une taille modifiée
  via `--width/--height` prend donc effet sans réinstaller la caméra.

Vérification sur la machine de test :

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Deux processus `lunabridge-service.exe` (l'un en session 0 comme service, l'autre démarré à la main en
session 1) écrivent dans le même ring et produisent des images déchirées avec des bandes décalées — ce n'est pas un
problème de géométrie mais un double fonctionnement.

## Compilation et tests

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Hygiène de session (pourquoi la tête reste éveillée)

La tête se gare - pointe vers le bas, image plate/grise - dès que rien ne la maintient : c'est
l'état de veille de la caméra, et sur le firmware actuel un simple start-live ne la déplie plus.
Le service

* envoie **cmd 118 `{1:5}`** avant chaque start-live (de nouveau après chaque reconnexion), et
  n'envoie jamais **118 `{1:1}`**, qui est le signal « replier pour l'album » de l'application ;
* détecte lui-même l'état garé à partir des images décodées : `ParkedFrameDetector` surveille
  l'étalement de la luma et, après ~50 images plates, réveille à nouveau la tête et redémarre le direct
  (limité à une tentative toutes les 15 s ; `--no-rewake` le désactive) ;
* envoie **cmd 2** (arrêter le direct) lors d'un arrêt propre, comme l'application quitte une session.

La caméra se gare encore d'elle-même selon son minuteur **Auto Power Off** une fois qu'aucune session ne tourne -
réglez-le sur *Never* sur l'appareil si la tête doit rester sortie.

## Lancer la caméra simulée (sans matériel)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Lancer la caméra virtuelle (sans matériel)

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

Le filtre lit le ring (`LunaBridgeFrames`) et répète l'image la plus récente à
25 fps ; sans producteur en cours d'exécution, il livre du noir plutôt que de bloquer le graphe.
Contrat entre les deux côtés : `[0..4096) header + slots × (stride × height × 3/2)`
octets, magie `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` et la
structure `RingHeader` du filtre doivent rester synchronisés.

**Matrice des consommateurs (ce qui voit réellement le périphérique) :** ffmpeg/DirectShow ✅ vérifié.
Les consommateurs uniquement Media Foundation (Chrome, Caméra de Windows 11) ne voient pas un
filtre DirectShow uniquement — c'est à cela que sert le chemin de caméra virtuelle MF.

## Arborescence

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

## Crédits

Connaissances du protocole et références publiques :

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — codec BLE/TCP, poignée de main P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — manuel du protocole, documentation du live-view et des médias (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — identifiants de commandes mesurés et captures.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — schéma protobuf communautaire.

## Soutien

LunaBridge est gratuit et le restera. S'il vous a épargné un téléphone dans la boucle, vous pouvez
m'offrir un café — c'est ce qui fait avancer le travail sur le protocole :

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licence

Apache-2.0 — voir [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
