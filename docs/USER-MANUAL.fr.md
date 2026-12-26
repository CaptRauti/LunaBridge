# LunaBridge — Manuel d'utilisation

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [**Français**](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Choisissez parmi six styles intégrés ou importez un fichier .cube. Réglez l’intensité (0–100 %) pour la caméra virtuelle et la sortie NDI.

Choisissez un style, désactivez la comparaison et cliquez sur « Apply to virtual camera and NDI ». Pour modifier le style, cliquez sur « Disable output and edit ». Le style reste actif en sortie jusqu’au redémarrage du service. Les outils de contrôle de l’image ne s’affichent que dans l’aperçu.

Ce manuel couvre **tout le chemin de l'installation jusqu'à une image qui tourne** : appairer la caméra,
rejoindre son Wi-Fi, injecter l'image dans OBS/Teams, déplacer la tête, une seconde caméra,
la mise à jour automatique, le dépannage et la désinstallation. Il s'applique à LunaBridge **1.1.5** et versions ultérieures.

* Version imprimable : `User-Manual.pdf` (fournie dans le ZIP à côté de ce fichier)
* Guide d'installation abrégé : [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architecture et état des phases : [`README.md`](../README.md)

---

## 1. Ce qu'est LunaBridge

L'**Insta360 Luna Ultra** envoie son image en direct sous forme de flux HEVC via son **propre Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge reçoit ce flux sur un **second adaptateur Wi-Fi**,
le décode sur le GPU et le publie comme **caméra virtuelle**.

| Chemin caméra | Nom affiché aux applications | destiné à |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, applications Win32 plus anciennes |

Les deux chemins affichent la même image. Choisissez l'appareil que l'application propose.

Deux programmes sont impliqués :

* **Service Windows** (`lunabridge-service.exe`) — possède en permanence la liaison avec la caméra. Fonctionne sans
  utilisateur connecté et démarre automatiquement au démarrage du système.
* **Interface de contrôle** (`LunaBridge.Client`) — état, appairage, curseurs de la tête, journaux, mises à jour. Vous pouvez fermer
  la fenêtre à tout moment — **l'image reste**, car le service continue de tourner.

---

## 2. Configuration requise

| | |
|---|---|
| Système | Windows 10 **2004 ou plus récent** (build 19041) ou Windows 11, 64 bits |
| Disque | ~1 Go libre sur `C:` (programme, ffmpeg, runtime) |
| Droits | **Administrateur pour l'installation uniquement** (service + caméra virtuelle) |
| Wi-Fi | **deux** adaptateurs Wi-Fi — voir la note ci-dessous |
| .NET | **non requis** — les applications embarquent leur runtime |

> **Important : un adaptateur Wi-Fi par caméra.** LunaBridge se lie à **un** adaptateur (`--if-guid`,
> avec `--if-index` comme solution de repli) et maintient en permanence sa connexion au point d'accès de la caméra. Utilisez un
> **second** adaptateur (clé Wi-Fi USB) et réservez-le à la caméra seule. Si vous appairez la caméra via
> l'unique adaptateur Wi-Fi du PC, cet adaptateur perd son accès Internet — Windows ne peut pas être à la fois dans le
> réseau domestique/bureau et dans le réseau de la caméra.
>
> **La liaison suit le GUID d'interface de l'adaptateur, pas son numéro.** Windows attribue le numéro
> (`--if-index`) à nouveau à chaque démarrage — après un redémarrage, une réinstallation de pilote ou le rebranchement de la clé
> USB, le même adaptateur peut soudain en porter un autre, et le service ne le trouve plus
> (« kein Adapter mit ifIndex … », l'image reste noire). Le GUID, lui, ne change pas. L'installateur
> écrit donc les deux dans le service ; une installation plus ancienne qui ne connaît que `--if-index` est
> mise à niveau d'elle-même à l'exécution suivante.

---

## 3. Installation

1. Téléchargez `LunaBridge-<version>-win-x64.zip` depuis la
   [page des versions](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Décompressez dans un dossier **permanent**, par ex. `C:\Tools\LunaBridge-1.1.5`
   (pas dans `Temp` — les informations de désinstallation pointent là).
3. Double-cliquez sur **`Install.cmd`** et confirmez l'invite **UAC**.

L'installateur vérifie le paquet (SHA256), copie les fichiers dans `C:\ProgramData\LunaBridge`
(sous-dossiers `app`, `client`, `bin` ; les paramètres et les journaux y résident aussi), enregistre le service Windows
et la caméra virtuelle, et crée des raccourcis dans le menu Démarrer et sur le bureau. Une entrée **Applications et fonctionnalités**
apparaît également. Il n'y a pas de second emplacement : le programme s'exécute entièrement depuis
`C:\ProgramData\LunaBridge`, et les raccourcis pointent là aussi.

> **SmartScreen.** Les binaires ne sont pas signés (aucun certificat de signature de code). Windows signale un
> « éditeur inconnu » au premier démarrage → **Informations complémentaires → Exécuter quand même**. C'est normal.

L'installateur est bilingue (allemand/anglais, selon la langue d'affichage de Windows) et réexécutable :
**réinstaller depuis le ZIP est la procédure de mise à jour** (voir §12).

---

## 4. Premier lancement

Ordre : **adaptateur → appairage → connexion → image**. L'image apparaît dès que la liaison est établie.

### 4.1 Choisir la carte Wi-Fi pour la caméra

1. Allumez la caméra (sur batterie, pas en charge seule).
2. Lancez le **LunaBridge Client** (menu Démarrer) → **Paramètres…**
3. Dans le bloc **« Carte Wi-Fi pour la liaison avec la caméra »**, choisissez le **second** adaptateur.
   « Afficher uniquement les cartes sans fil » masque les cartes LAN/Bluetooth, « Recharger » relit la liste.
4. **Enregistrer**. La ligne **Adaptateur Wi-Fi** de la fenêtre principale affiche désormais l'adaptateur choisi, y compris son
   `ifIndex` — c'est l'association « cette caméra est sur cet adaptateur ».

En bas de cette même fenêtre, **Langue** change la langue de l'interface (allemand/anglais) ; la modification
prend effet après la réouverture de la fenêtre.

Sans carte Wi-Fi choisie, rien n'est connecté : la ligne d'état reste sur
« (aucune carte Wi-Fi sélectionnée — ouvrir les paramètres) ».

### 4.2 Appairer la caméra (Bluetooth LE)

Dans les **Paramètres**, bloc **« Caméra et appairage (Bluetooth LE) »** :

| Champ/bouton | Signification |
|---|---|
| **Nom BLE** | facultatif. La caméra ne diffuse que la fin de son numéro de série, par ex. `9SVKRS`. Laisser vide = l'appareil au signal le plus fort proposant le service `BE80` est retenu et vérifié via ses informations d'appareil. |
| **SSID de la caméra** | nom du Wi-Fi de la caméra, par ex. `Luna Ultra 9SVKRS.OSC`. Défini lors de l'appairage. |
| **Démarrer l'appairage** | trouve la caméra via BLE et en lit le **SSID et le mot de passe Wi-Fi**, en stockant les deux. |
| **Annuler** | annule une tentative d'appairage en cours. |
| **Simulation (sans caméra)** | essai sans radio — dépannage uniquement. |

**La caméra demande l'autorisation sur son propre écran — confirmez-y.** Le journal d'appairage affiche alors par ex.
`Appairé : … · N/S … · Wi-Fi « Luna Ultra …OSC » (mot de passe lu, 12 caractères)`. Le mot de passe est stocké
dans les paramètres et n'est **pas** écrit dans le journal.

### 4.3 Connexion

1. Dans la fenêtre principale, appuyez sur **Connecter** (se produit automatiquement au démarrage).
2. Si le Wi-Fi de la caméra n'est pas encore connecté, **le service le rejoint lui-même au démarrage** (voir §7) —
   ou vous appuyez sur **Connecter le Wi-Fi**.
3. **Canal de commande : connecté (pipe '…')** et **Vidéo : en cours d'exécution … fps** confirment le bon fonctionnement.
4. Sélectionnez la caméra virtuelle dans OBS/Teams/Chrome (§1) — l'image est là.

---

## 5. La fenêtre principale

La fenêtre peut être disposée de trois manières sous **Surface** dans l'en-tête — **Assistant**, **Cockpit**
et **Studio** (les trois offrent les mêmes fonctions ; le §25 les passe en revue). À côté, le commutateur de **jeu de**
couleurs alterne **Comme Windows** / **Clair** / **Sombre** et repeint les barres de titre de Windows
avec la fenêtre.

Le reste de ce chapitre décrit la disposition **Cockpit**. Son contenu se répartit sur quatre onglets —
l'onglet **Caméra** regroupe les commandes de la caméra (état, vidéo, enregistrement, suivi et tête), l'
onglet **Image** les réglages d'image (§18), l'onglet **Diagnostic** l'état de l'image et du
flux, et l'onglet **Journal** le journal. Les champs service et connexion se trouvent dans un groupe repliable
à part **sous les onglets** (dans la disposition **Assistant**, tout sauf les trois grands
boutons est sous *Plus*).

### La disposition Assistant

**Assistant** met en avant les trois actions les plus courantes :

| Bouton | Sous-titre |
|---|---|
| **Démarrer l'enregistrement** (ou **Arrêter l'enregistrement**, pendant qu'il tourne) | *sur la carte de la caméra* / *en cours — arrêter ici* |
| **Sauvegarder les dernières secondes** | *relecture instantanée de l'image en direct* |
| **Aligner la tête** | *centrer, réveiller ou rappeler un préréglage* |

Au-dessus d'elles, une ligne d'état suit la caméra — `Vérification de la caméra …`, `La caméra <name> est prête — l'image tourne en <n> fps.`, `La caméra <name> est connectée — l'image est encore en attente.` ou
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Tout le reste — tête, préréglages,
chemin d'image, connexion, diagnostic et journal — est replié sous le volet dépliable **Plus — tête,
préréglages, chemin d'image, connexion, diagnostic**. **Cockpit** est la disposition que décrit le reste de ce
chapitre ; **Studio** place les commandes à gauche et un grand aperçu à droite.

### État

| Ligne | Signification |
|---|---|
| **Service** | état du service : `Service Windows en cours d'exécution` / `Service Windows arrêté` / `démarrage du service Windows …` / `arrêt du service Windows …` / `aucun service Windows (build de développement)` |
| **Canal de commande** | la liaison de cette fenêtre au service : `connecté (pipe '…')` ou `non connecté — démarrez le service, puis cliquez sur Connecter` |
| **Vidéo** | taille du ring, cadence d'images et images écrites du chemin caméra actif (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Angle de la tête** | dernière position lue de la tête (`roll 0,0° · pitch 0,0° · yaw 0,0°`) ; avant le premier « Lire les angles », il indique `(not in status — query with "Read angles")` |
| **Adaptateur Wi-Fi** | l'adaptateur lié + `ifIndex` — c'est ce qui distingue deux caméras ; sans sélection `(aucune carte Wi-Fi sélectionnée — ouvrir les paramètres)` |
| **Caméra** | caméra appairée (nom/numéro de série) ou `(non appairé)` |
| **NDI** | état de la sortie NDI : `actif (1 receiver)` / `actif (waiting for receivers)` / `off` / `runtime not found` / `inconnu`. Tant que le runtime est absent, un bouton **Télécharger le runtime NDI** à côté de la ligne ouvre la page officielle (ndi.video). Détails : §17. |
| **Matériel** | ce que la **caméra elle-même** signale : `batterie 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Seules les valeurs signalées sont affichées — si la caméra n'a encore rien envoyé, il est indiqué `aucun rapport de la caméra pour l'instant` au lieu d'un 0. La ligne passe à l'**orange** en cas de batterie sous 15 %, de carte presque pleine ou de température du capteur élevée (un enregistrement est rouge, un avertissement est orange — ne pas les confondre). Les mêmes valeurs figurent dans `GET /api/status` tant que le point de terminaison de contrôle local est actif. Détails : §20. |
| **Qualité d'image** | ce que le service calcule **réellement** : `off`, ou par ex. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Les indicateurs résident dans l'enregistrement du service et seul le service les connaît — l'application ne fait que les refléter ici. Un service trop ancien pour connaître le champ signale `inconnu (service plus ancien)` au lieu d'une ligne devinée. Détails : §18. |

### Vidéo

* **Rendre l'écran** — rend l'écran à la caméra ; la vidéo en direct se met en pause.
* **Récupérer la vidéo** — rétablit la vidéo en direct après avoir rendu l'écran.
* Remarque dans la fenêtre : l'écran de la caméra et l'image en direct s'excluent mutuellement dans la version
  actuelle de LunaBridge. La possibilité d'avoir **les deux à la fois** est un **point de vérification ouvert** de cette phase
  du projet (l'application Android de la caméra sait faire les deux ; pour LunaBridge, cela n'a pas encore été mesuré). Détails : §9.

### Enregistrement et suivi

| Élément | Effet |
|---|---|
| **Démarrer l'enregistrement** / **Arrêter l'enregistrement** | enregistrement **sur la caméra** avec les réglages qui y sont définis — l'image en direct continue. La ligne **Enregistrement :** affiche `inactif`, `enregistrement <name>, <n> s` (voyant rouge) et, après l'arrêt, `Enregistrement sauvegardé : <path>` — ce chemin est **sur la caméra**, pas sur le PC. |
| **Démarrer le Deep Tracking** / **Arrêter le Deep Tracking** | comme une pression sur le joystick de la caméra : la caméra cherche le sujet d'elle-même et le suit. La ligne **Deep Tracking :** affiche `off` ou `actif <values>`. |

### Aperçu en direct dans l'application

* **Afficher l'aperçu** affiche l'image de la caméra **dans la fenêtre** (les mêmes images que dans OBS, mais
  sans rien envoyer à l'extérieur). L'aperçu lit la même mémoire d'image que la caméra virtuelle,
  c'est pourquoi le flux, l'aperçu et l'enregistrement tournent en même temps ; le rectangle suivi est dessiné par-dessus
  en rouge. Sans image, il indique `pas encore de mémoire d'image du service`.

Enregistrement, Deep Tracking et aperçu en détail : §10.

### Services et connexion (service, connexion, qualité d'image, géométrie)

Ces boutons et champs se trouvent dans les dispositions **Cockpit** et **Studio**, dans le groupe repliable
**Services et connexion — service, connexion, qualité d'image, géométrie** sous les onglets ; dans
la disposition **Assistant**, ils sont sous *Plus*. L'onglet **Diagnostic** à côté affiche l'état de l'
image et du flux.

| Bouton/champ | Effet |
|---|---|
| **IP de la caméra** | par défaut `192.168.42.1` — à modifier uniquement si la caméra répond sur une autre adresse. |
| **Connecter** | connecte cette fenêtre au service en cours d'exécution (automatique au démarrage). |
| **Connecter le Wi-Fi** | remet l'adaptateur de cette caméra sur le Wi-Fi de la caméra sans ouvrir les paramètres Wi-Fi de Windows (utilise le profil Windows enregistré). Le service essaie déjà cela au démarrage — le bouton sert pour une liaison tombée plus tard. |
| **Démarrer le service** / **Arrêter le service** | démarre/arrête le service Windows (le démarrage peut nécessiter des droits d'administrateur). S'il est déjà en cours d'exécution, rien ne se passe. |
| **Redémarrer la vidéo** | premier secours lorsque l'image se fige. |
| **Arrêter la vidéo** | termine proprement la transmission en direct — la caméra récupère son écran. |
| **Qualité d'image du service** | une liste déroulante de profils prêts à l'emploi (720p comme avant, 1080p Lanczos, avec/sans netteté CAS, avec/sans GPU, 1440p) plus le bouton **Appliquer**. La liste est calée sur l'état **réel** du service : un profil n'est présélectionné que si le pipeline *et* la taille d'image correspondent exactement ; sinon rien n'est sélectionné et la ligne en dessous indique ce que le service signale — un profil présélectionné à tort serait une affirmation sur un réglage qui ne tourne pas. **Appliquer** demande les droits d'administrateur (UAC), redémarre le service (l'image tombe quelques secondes) et n'est disponible que pour la version **installée**. Détails : §18. |

**Une instance par caméra.** Le service tourne normalement automatiquement en arrière-plan.

### Tête de caméra

Faites glisser un curseur et relâchez — la tête se déplace à cette position. Les curseurs conservent les valeurs
**demandées**, la ligne d'angle au-dessus affiche la position **réelle**.

| Élément | Signification |
|---|---|
| **Panoramique** | −180° … +180°. 0° regarde vers l'avant, ±180° vers l'arrière. Entre environ −58° et −120° se trouve un **secteur bloqué** (butée) ; les valeurs au-delà (jusqu'à −180°, arrière gauche) sont accessibles en cliquant directement. |
| **Inclinaison** | −60° … +90°. En dessous de −60°, la tête bute contre sa butée, c'est pourquoi le curseur s'arrête là. |
| **Objectif** | **Grand-angle** ou **Téléobjectif** — lequel est monté. Le téléobjectif décale **toute** la plage de zoom : de 4.5× à 22.5× au lieu de 1× à 15×. La plage et les points d'ancrage du curseur suivent ce choix. L'affichage reste dans l'échelle propre de l'objectif ; le service la convertit pour la caméra (télé 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), sinon la caméra n'accepte pas la valeur. |
| **Zoom** | 1× … 15× sur le grand-angle, 4.5× … 22.5× avec le téléobjectif. La caméra possède des paliers fixes (grand-angle 1× / 2× / 3× / 6× / 12× / 15×, télé 4.5× / 9× / 13.5× / 18× / 22.5×) ; entre les deux, la plage est **continue**. La même commande que la barre de zoom de l'application (cmd 9). L'objectif monte en douceur au lieu de sauter — la ligne en dessous affiche la valeur **relue depuis la caméra**, lue jusqu'à ce qu'elle se stabilise. Les valeurs hors de la plage sont **ignorées** par la caméra, et non limitées — c'est pourquoi le curseur s'arrête là. |
| **Zoom 1×** (**Zoom 4.5×** avec le téléobjectif) | retour au début de la plage de zoom — la valeur sur laquelle la caméra revient d'elle-même lors d'un changement de mode. |
| **Lire les angles** | relit la position actuelle depuis la caméra. |
| **Centre (0°/0°/0°)** | place la tête en position centrale. |
| **Réveiller la tête** | réveille une tête en veille. Une tête en veille **ignore les commandes de position** et signale des valeurs absurdes — réveiller d'abord, puis lire. |
| **Déplacer la tête en direct pendant que le curseur est maintenu** | la tête suit pendant que vous faites glisser (max. ~20 commandes/s) ; sans la case cochée, elle ne bouge qu'au relâchement. |

La rotation (roll) n'a **aucune fonction** sur cet appareil.

### Journal

Chaque action et chaque réponse du service, y compris l'automatisation Wi-Fi. **Effacer** vide le volet,
**Défilement automatique** garde la ligne la plus récente visible.

### Version, mise à jour, journaux, désinstallation, aide

| Élément | Effet |
|---|---|
| **Version** | version installée (issue du fichier `VERSION` à côté de l'EXE). |
| **Rechercher les mises à jour au démarrage** / **Vérifier maintenant** | cherche la dernière version sur GitHub et l'installe sur demande (§12). |
| **Aide** | ouvre le guide rapide intégré à l'application : six étapes vers l'image, aide Wi-Fi, dépannage — plus des boutons pour ce manuel au format PDF et pour le dossier où il se trouve. Fonctionne sans Internet, donc aussi dans le WLAN de la caméra. |
| **Exporter les journaux (ZIP)…** | rassemble le journal de l'interface, les paramètres, l'état de la caméra, les données d'adaptateur et de réseau ainsi que les journaux du service dans **un seul fichier ZIP** — c'est la pièce jointe pour une demande d'assistance. |
| **Désinstaller…** | supprime le service et la caméra virtuelle ; les paramètres dans `C:\ProgramData\LunaBridge` sont conservés. |

---

## 6. Une seconde caméra (adaptateur propre, service propre)

Chaque Luna Ultra reçoit **son propre adaptateur Wi-Fi** et **son propre service** ; les deux caméras sont en
`192.168.42.1`, seul l'adaptateur (`ifIndex`) les distingue.

1. Appairez la seconde caméra avec le **second** adaptateur (paramètres, §4.1/§4.2).
2. Exécutez **`Zweite-Kamera.cmd`** depuis le ZIP **en tant qu'administrateur**.
   Il ne demande que l'**index d'adaptateur** (par défaut `46` = `WLAN 4`) et le **SSID de la seconde
   caméra** (Entrée = déduire des profils Windows enregistrés). Cela crée le service
   **`LunaBridge 2`** avec la caméra virtuelle `LunaBridge 2 Virtual Camera`.
3. Dans le client, basculez entre les caméras en haut (**Gérer la caméra :**) — la ligne **Adaptateur Wi-Fi**
   indique quelle caméra est sur quel adaptateur.

> Deux caméras sur **un seul** adaptateur ne fonctionnent pas : Windows ne peut être que dans un réseau par adaptateur.
> La liaison tombe alors ou l'appairage n'aboutit nulle part.

Depuis le dépôt (développement), cela correspond à
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) avec `-IfIndex` et `-WlanSsid`.

---

## 7. Automatisation Wi-Fi et liaisons interrompues

Le service possède la liaison avec la caméra — y compris à travers les redémarrages du PC.

**Au démarrage du service :**

1. Le Wi-Fi de la caméra est **déjà connecté** → rien à faire, le journal le dit
   (« … ist auf 'WLAN 3' bereits verbunden. »).
2. Il n'est **pas connecté** et le SSID est connu (`--wlan-ssid`, défini par l'installateur à partir de
   l'appairage) → le **profil Windows enregistré** est rejoint et le service attend la liaison
   (par défaut jusqu'à 20 s, `--wlan-timeout-ms`).
3. **Aucun** SSID n'est défini → le service le déduit des profils Windows enregistrés. Si **deux** réseaux de
   caméra sont enregistrés, il ne **devine pas** — le journal liste les deux et indique le commutateur :

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**En cours d'exécution — l'automatisation se répète :**

La connexion au démarrage n'est que la première tentative. **Tant qu'aucune image n'arrive**, le service réessaie
**une fois par minute** (`--wlan-retry-sec`, par défaut `60` ; `--no-wlan-retry` la désactive) — ainsi vous
pouvez allumer la caméra plus tard sans rien appuyer. Tant que l'image tourne, le service
ne demande rien et n'écrit rien.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Seul le **premier** échec d'une passe porte l'indication complète ; les répétitions ne nomment que la raison
(ce manuel ne se répète pas chaque minute). Une fois que cela fonctionne, la ligne de connexion apparaît dans le
journal — l'image peut désormais arriver.

**Si la liaison tombe plus tard**, le bouton **Connecter le Wi-Fi** de la fenêtre principale la rétablit —
sans passer par les paramètres Wi-Fi de Windows. Le réseau doit avoir été **rejoint manuellement une fois** : Windows
enregistre le profil lors du premier appairage, et seuls de tels profils peuvent être rejoints par le service.

**Messages dans le journal** (les importants — exactement tels qu'affichés dans la fenêtre) :

| Message | Signification / que faire |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | connexion en cours. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | tout va bien, aucune action nécessaire. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | connexion réussie. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | la caméra n'a jamais été rejointe manuellement sur cet adaptateur (ou le SSID est mal orthographié). Les réseaux listés doivent appartenir à la caméra — sinon la mauvaise carte Wi-Fi est sélectionnée. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adaptateur absent/désactivé ou branché sur un autre PC. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | caméra éteinte, hors de portée, ou son point d'accès n'est pas encore actif. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | appairez (§4.2) ou saisissez le SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows a refusé la connexion (par ex. profil corrompu) — rejoignez le réseau manuellement une fois, puis réessayez. |

Le **service** rapporte la même automatisation dans son propre journal (`C:\ProgramData\LunaBridge\logs`,
préfixé par `[wlan ]`). Deux de ces lignes comptent pour la configuration, car elles se produisent au démarrage et
n'apparaissent **pas** dans la fenêtre :

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Autres lignes du service : `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

L'automatisation ne **remplace pas les paramètres Windows** : elle utilise les profils existants mais n'en
crée aucun. Après le premier appairage, vous n'avez plus besoin de la liste Wi-Fi de Windows.
Désactivez-la avec `--no-wlan`.

---

## 8. Exécuter sans l'interface graphique (service à la main)

Le service est une application Windows ordinaire et peut être démarré directement :

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Les principaux commutateurs :

| Commutateur | Signification |
|---|---|
| `--ip` | adresse de la caméra, par défaut `192.168.42.1` |
| `--if-index` | **adaptateur Wi-Fi pour cette caméra** — sans lui, deux caméras ne peuvent pas être distinguées. Solution de repli uniquement : le numéro peut changer après un redémarrage |
| `--if-guid` | **liaison d'adaptateur stable** — GUID d'interface du même adaptateur (`Get-NetAdapter \| fl InterfaceGuid`). Prévaut sur `--if-index` ; si l'adaptateur est absent, l'index s'applique |
| `--wlan-ssid` / `--wlan-profile` | rejoindre le réseau (profil) de la caméra au démarrage |
| `--wlan-timeout-ms` (par défaut 20000) / `--no-wlan` | temps d'attente de connexion / désactiver l'automatisation |
| `--wlan-retry-sec` (par défaut 60) / `--no-wlan-retry` | répéter la connexion en cours d'exécution / pas de répétition |
| `--ffmpeg` | chemin vers `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | caméra virtuelle |
| `--no-vcam` | flux/décodage uniquement, pas de caméra virtuelle (diagnostic) |
| `--log <file>` | fichier journal |
| `--no-rewake` | désactiver l'automatisation de re-réveil de la tête (§11) |
| `--no-stall` / `--no-stall-wake` | chien de garde de blocage désactivé / sans la séquence de réveil (§9) |
| `--stall-rebuild <n>` | après n tentatives échouées, reconstruire la session TCP (par défaut 6 ≈ 30 s, `0` = désactivé) |
| `--seconds <n>` | quitter après n secondes (0 = continuer) — pour les tests |

Sans `--service`, le même EXE s'exécute comme processus console et reste contrôlable par l'interface graphique.

---

## 9. Affichage et image en direct

* **Rendre l'écran** libère l'écran de la caméra, **Récupérer la vidéo** le reprend.
* Au démarrage du direct, le service envoie la commande **118 `{1:5}`** (déplier la tête) et **jamais**
  118 `{1:1}` (le « replier pour l'album » de l'application).
* **Si la tête se met malgré tout en position de repos** (veille, image plate/grise), le service le
  détecte lui-même à partir des images décodées (`ParkedFrameDetector`) et réveille la tête — au plus
  une tentative toutes les 15 s. Désactiver avec `--no-rewake`.
* **Si l'image se fige alors que le canal de commande continue de répondre** (le compteur `frames=` de
  `service.log` cesse de croître, `connected=True`, et la caméra acquitte chaque commande), le chemin
  du direct est bloqué **à l'intérieur de la caméra** — ni le ring, ni la caméra virtuelle, ni le Wi-Fi. Le service
  escalade de lui-même, une étape toutes les 5 s : `cmd 1`, à partir de la troisième tentative aussi
  l'échelle de réveil (226/248/118), et à partir de `--stall-rebuild` (par défaut : la sixième tentative, soit après environ 30 s), la
  **session TCP est abandonnée et reconstruite**. Seule une nouvelle session reconstruit le chemin du direct
  de la caméra (mesuré le 2026-12-01 : un blocage de six minutes a pris fin dès qu'une session neuve a été
  établie). Chaque étape est journalisée comme ligne `[stall]` (§14) ; désactiver avec `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* La caméra se met en outre en position de repos toute seule via son minuteur **Auto Power Off**
  lorsqu'aucune session n'est en cours — réglez-le sur *Jamais* sur l'appareil si la tête doit rester dépliée.
* **Point à vérifier :** si l'écran de la caméra et l'image en direct sont possibles **en même temps**.
  Il est établi que l'application Android de la caméra sait faire les deux à la fois ; pour LunaBridge, cela n'a pas
  été mesuré. La note du client le formule comme une **propriété de l'appareil** (« L'écran de la caméra et la vidéo
  en direct s'excluent mutuellement sur l'appareil — c'est ainsi que la caméra est conçue, et l'application
  officielle se comporte de la même manière. ») — seul le constat relatif à **LunaBridge** est étayé
  jusqu'ici ; l'affirmation sur l'appareil lui-même reste ouverte tant qu'elle n'est pas mesurée.

---

## 10. Enregistrement, Deep Tracking et aperçu en direct

Ces trois commandes pilotent la **caméra**, pas le PC. Elles passent par le service (§5, « canal de
commande ») — l'application propre à la caméra n'est **pas** nécessaire. Avec deux caméras, elles s'appliquent toujours à celle
sélectionnée en haut : sélectionnez la caméra, appuyez sur **Connecter**, puis utilisez les boutons.

### Enregistrement

| Élément | Effet |
|---|---|
| **Démarrer l'enregistrement** | lance l'enregistrement **sur la caméra** ; l'image en direct continue de tourner |
| **Arrêter l'enregistrement** | le termine et signale le nom du fichier ; le fichier reste sur la caméra |
| **Enregistrement :** | ligne d'état avec un voyant : `inactif` (voyant gris), `enregistrement <name>, <n> s` (voyant **rouge**), après l'arrêt `Enregistrement sauvegardé : <path>` (voyant gris) |

* **L'enregistrement s'exécute sur la caméra, avec les réglages qui y sont définis** (résolution, fréquence d'images,
  format). LunaBridge ne fait qu'envoyer « démarrer »/« arrêter » — il n'y a **aucun** réglage d'enregistrement dans l'application.
  Si vous voulez du 4K ou une autre fréquence d'images, réglez-le sur la caméra.
* **L'image en direct et l'enregistrement ne s'excluent pas** (mesuré le 2026-12-04 : environ 30 fps
  inchangés pendant l'enregistrement, la session reste active). L'image envoyée à OBS continue de tourner.
* **Le fichier se trouve sur la carte mémoire de la caméra, pas sur le PC.** Le chemin affiché est
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — il n'existe volontairement pas dans le système de fichiers Windows.
  Pour le récupérer : connectez la caméra par USB ou utilisez l'application propre à la caméra.
* **Le nom du fichier arrive dans un message séparé**, environ trois secondes **après** la commande d'arrêt —
  non pas comme sa réponse. Une ligne brièvement vide n'est pas une erreur.
* Si aucun enregistrement n'est en cours, l'arrêt signale `L'enregistrement ne tourne pas (…)` ; la commande ne fait alors
  rien.

### Deep Tracking

| Élément | Effet |
|---|---|
| **Démarrer le Deep Tracking** | comme **une pression sur le joystick de la caméra** : la caméra cherche le sujet d'elle-même et le suit |
| **Arrêter le Deep Tracking** | arrête le suivi |
| **Deep Tracking :** | `off` ou `actif <values>` avec les valeurs signalées par la caméra (`x=0.43 y=0.32 w=0.11 h=0.25`, toutes de 0…1, relatives à l'image) |

* **Détection, pas sélection manuelle.** La caméra trouve le sujet par détection d'objets/de visages.
  Dessiner un rectangle à la main (choisir une cible) est autre chose et n'est pas utilisé ici.
* **Après l'arrêt, la caméra continue de détecter** et signale un rectangle — mais elle **ne suit plus le
  sujet**. La ligne d'état revient à `off`. Interpréter « un rectangle arrive » comme « le suivi tourne »
  comprend mal un suivi arrêté.
* Juste après la connexion, le démarrage peut arriver **trop tôt** ; la caméra le refuse avec une raison
  (`Le suivi ne s'engage pas (…)`). Appuyez simplement à nouveau.
* Le rectangle suivi est dessiné comme un **cadre rouge** dans l'aperçu en direct (ci-dessous) — uniquement pendant que le suivi
  tourne.

### Aperçu en direct dans l'application

* **Afficher l'aperçu** affiche l'image de la caméra **dans la fenêtre** (environ 230 px de haut) — pour vérifier
  le cadrage, la mise au point et le suivi sans passer à OBS.
* L'aperçu lit **la même mémoire d'image que remplit la caméra virtuelle** ; il n'adresse **aucune seconde requête
  vidéo** à la caméra (la caméra rejetterait une seconde requête). C'est pourquoi le flux, l'aperçu
  et l'enregistrement tournent en même temps.
* S'il est indiqué `pas encore de mémoire d'image du service`, aucune image n'a encore été construite — l'aperçu et le
  flux arrivent ensemble. L'image est seulement affichée, **pas** enregistrée et n'est envoyée nulle part ; ce que
  OBS/Teams reçoivent est la même séquence d'images.
* Les lignes du journal du service restent en **allemand** même dans l'application anglaise (`service.log`), par ex.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Vivre avec la tête

* Tête en veille : appuyez d'abord sur **Réveiller la tête**, puis sur **Lire les angles** — la **valeur relue** est la
  preuve, pas la réponse à la commande.
* Après une période d'inactivité prolongée, la caméra se met en position de repos d'elle-même ; le service la réveille à l'image suivante (§9).
* Les positions sont indiquées en degrés ; accessibles : panoramique −180…+180° (secteur bloqué −58…−120°),
  inclinaison −60…+90°, rotation sans fonction.

---

## 12. Mise à jour

* **Automatique :** « Rechercher les mises à jour au démarrage » (par défaut) consulte la page de publication GitHub. Si une
  version plus récente existe, elle est téléchargée, sa **somme de contrôle SHA256** vérifiée, l'archive décompressée et le
  programme d'installation lancé avec UAC. LunaBridge est arrêtée au préalable et redémarrée ensuite. Les paramètres dans
  `C:\ProgramData\LunaBridge` sont conservés.
* **Manuel :** téléchargez le nouveau ZIP, décompressez-le, exécutez `Install.cmd` — le programme d'installation reconnaît l'installation
  existante et conserve la liaison à l'adaptateur (`--if-guid`, plus `--if-index` comme repli) et la cible Wi-Fi
  (`--wlan-ssid`). Si l'installation existante ne connaît que `--if-index`, le programme d'installation
  en déduit le GUID tant que l'adaptateur répond encore sous ce numéro.
  Les fichiers identiques octet pour octet ne sont pas touchés, c'est pourquoi la mise à jour par-dessus une installation en cours fonctionne.
* **Somme de contrôle non concordante** → **rien** n'est installé (protection contre les téléchargements corrompus). Retéléchargez le
  ZIP depuis la page de publication.

---

## 13. Désinstallation

* **Désinstaller…** dans le client (supprime le service et la caméra virtuelle) **ou**
* **`Uninstall.cmd`** du ZIP décompressé **en tant qu'administrateur** **ou**
* **Applications et fonctionnalités** → *LunaBridge*.

Les paramètres, les journaux et l'appairage de la caméra enregistré se trouvent dans `C:\ProgramData\LunaBridge` et sont conservés
à dessein — pour une suppression complète, supprimez ce dossier manuellement.

---

## 14. Journaux, diagnostic, assistance

**`Diagnose.cmd`** (dans le ZIP) rassemble un rapport d'état du PC (version de Windows, services,
adaptateurs, caméra virtuelle) et l'écrit à côté du script. **Exporter les journaux (ZIP)…** dans le client
rassemble en plus le journal de l'interface, les paramètres, l'état de la caméra et les journaux du service.

Pour une demande d'assistance, veuillez joindre **un** ZIP d'export et préciser :

1. quelle étape échoue (installation / appairage / Wi-Fi / image / caméra virtuelle),
2. quelle version de caméra (numéro de série) et quel adaptateur (la ligne `Wi-Fi adapter`),
3. le message de journal **au mot près** — pour les problèmes Wi-Fi, la ligne du §7 (le service journalise en allemand).

---

## 15. Dépannage

| Symptôme | Cause probable | Remède |
|---|---|---|
| `Control channel: not connected` | service non démarré | **Démarrer le service** (administrateur), puis **Connecter**. |
| Aucune image dans OBS/Teams | mauvais appareil sélectionné, ou service arrêté | vérifiez la liste des appareils (§1), **Redémarrer la vidéo**. |
| L'image reste noire, tête repliée | caméra en veille | **Réveiller la tête**, réglez `Auto Power Off` sur *Jamais*. |
| L'appairage ne trouve rien | caméra éteinte / BLE occupé / mauvais nom | allumez la caméra, effacez le nom BLE, **Démarrer l'appairage** à nouveau. |
| L'appairage réussit mais aucune image | réseau de la caméra non connecté | appuyez sur **Connecter le Wi-Fi**, vérifiez les lignes de journal du §7. |
| Le Wi-Fi se coupe après la veille | économie d'énergie de l'adaptateur | Gestionnaire de périphériques → **Gestion de l'alimentation** : décochez « Autoriser l'ordinateur à éteindre ce périphérique ». |
| Internet disparu pendant que la caméra fonctionne | caméra sur le seul adaptateur Wi-Fi | utilisez un **second adaptateur** (§2). |
| La seconde caméra ne fournit aucune image | même adaptateur, même ring | adaptateur propre + service propre (§6). |
| Caméra virtuelle absente après une mise à jour | filtre non enregistré | exécutez à nouveau `Install.cmd` (administrateur). |
| Image oblique, dédoublée plusieurs fois, grise (OBS/Teams/Zoom) | le flux de la caméra et le ring avaient des tailles différentes — le filtre est conçu pour un 1280×720 fixe | **Installez la mise à jour** (§12) : à partir de 1.1.7, le service met le flux à l'échelle de la taille du ring (étiré jusqu'à 1.1.8 — voir la ligne suivante). Si le ring ne correspond toujours pas, le filtre affiche du **noir** au lieu d'une image décalée et `service.log` nomme les deux tailles (« WARNUNG: Ring liefert … ») — exportez les journaux (§14). |
| L'image se fige, le canal de commande répond, `frames=` dans `service.log` cesse de croître | la caméra ne fournit aucune vidéo sur cette session — son chemin du direct est bloqué (pas un problème de Wi-Fi, de ring ou de filtre) | À partir de **1.1.8**, le service attend environ 30 s et reconstruit lui-même la session TCP (§9) ; avant cela, **Redémarrer la vidéo** ou redémarrer le service. Trace : lignes `[stall]` dans le journal (§14). |
| Image étirée horizontalement ou comprimée verticalement (rapport d'aspect erroné dans OBS/Teams/Zoom) | la caméra ne diffuse pas en 16:9 (par ex. 4:3 ou portrait), tandis que le ring et le filtre sont fixés à 1280×720. Jusqu'à **1.1.8**, ffmpeg **étirait** fortement le flux à 1280×720 | **Installez 1.1.10** (§12) : le service met à l'échelle en préservant le rapport d'aspect et complète le reste par des **bandes noires** — l'image est alors correcte, avec du noir sur les côtés (ou en haut/en bas). Trace : `[stat ] Hinweis: Kamera streamt WxH …` dans `service.log` (§14). |
| Rien n'est clair | — | **Exporter les journaux (ZIP)…** et §14. |

---

## 16. Fichiers du paquet

| Fichier | Rôle |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | installation / désinstallation (administrateur) |
| `Install-LunaBridge.ps1` | le programme d'installation que `Install.cmd` appelle |
| `Zweite-Kamera.cmd` | créer le second service pour la seconde caméra |
| `install-lunabridge2.ps1` | le script qui se trouve derrière (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | rapport d'état du PC |
| `Set-LunaBridgeQuality.ps1` | modifier la qualité d'image d'un service (options + redémarrage) ; c'est aussi ce qu'appelle le bouton **Appliquer** de l'application (§18) |
| `VERSION` | version du paquet (le client l'affiche aussi) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | ce manuel au format PDF |
| `README-INSTALL.md` / `.en.md` | court guide d'installation |
| `THIRD-PARTY.md` / `.en.md` | licences des composants tiers inclus |
| `payload\` | programmes, ffmpeg, caméra virtuelle ; `payload\client\help\` contient les PDF que le bouton Aide ouvre |
| `payload\checksums.sha256` | sommes de contrôle de tous les fichiers du paquet (le programme d'installation les vérifie) |

## 17. Sortie NDI (OBS, vMix, DistroAV)

Chaque service annonce en outre son image sur le réseau comme une **source NDI** — aucun logiciel
supplémentaire, aucun second flux depuis la caméra. La source s'appelle

    MACHINENAME (LunaBridge)        caméra 1
    MACHINENAME (LunaBridge 2)      caméra 2

Le nom avant les parenthèses est le nom de la machine Windows ; il vient du runtime NDI, non de
LunaBridge. C'est exactement cette chaîne que vous sélectionnez dans OBS (DistroAV/NDI) ou vMix.

**Coût :** nul, tant que personne ne regarde. Aucun récepteur connecté : le service ne copie aucune image et
n'envoie rien ; ce n'est qu'à la connexion d'un récepteur que le ring est lu. Observez la ligne **NDI :**
de la fenêtre principale :

| Affichage | Signification |
|---|---|
| `actif (1 receiver)` | un récepteur est connecté, les images circulent |
| `actif (waiting for receivers)` | la source est annoncée, personne ne regarde |
| `off` | sortie NDI désactivée (`--no-ndi`) |
| `runtime not found` | le runtime NDI est absent sur ce PC (gratuit sur ndi.video) |
| `inconnu` | le service est plus ancien que cette fonction |

**Prérequis :** le runtime NDI gratuit (NDI 5 ou 6, « NDI Runtime » de ndi.video) sur la machine qui
exécute le service. Sans lui, LunaBridge continue de fonctionner sans changement — seule la ligne NDI indique
`runtime not found`. Tant que c'est le cas, la fenêtre principale affiche un bouton **Télécharger le runtime NDI**
à côté de la ligne NDI ; il ouvre la page de téléchargement officielle (ndi.video). NDI Tools incluent le runtime
et sont gratuits. Les récepteurs NDI doivent chercher sur le LAN/WLAN normal — pas à l'intérieur du sous-réseau AP isolé propre à la caméra `192.168.42.0/24`.

**Désactiver ou renommer** — comme le nom de la caméra virtuelle, un réglage défini à l'installation :

```powershell
.\install-lunabridge.ps1 -NoNdi                    # aucune source NDI
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # autre nom de source
```

Sans argument, NDI est **activé** et reprend le nom de la caméra virtuelle (`--vcam-name`), c'est-à-dire
`LunaBridge` ou `LunaBridge 2`. Le réglage réside dans l'enregistrement du service ; le modifier plus tard
suppose de réexécuter le script d'installation en tant qu'administrateur.

**Deux caméras, deux sources :** la caméra 1 et la caméra 2 s'exécutent comme des services distincts avec des rings distincts
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — c'est pourquoi deux appareils NDI indépendants apparaissent dans OBS,
chacun pouvant être capturé séparément.

## 18. Qualité d'image (mise à l'échelle, GPU, netteté)

La caméra envoie du **720p via Wi-Fi**. Le service décode le HEVC et place des images NV12 dans le ring partagé
que lisent la caméra virtuelle, l'aperçu et NDI. *Comment* il le fait est un réglage du service :
la valeur par défaut est exactement le comportement habituel, et sur demande il met à l'échelle avec Lanczos,
décode sur le GPU et accentue la netteté de façon adaptative au contraste.

| Option | Valeurs | Défaut |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= ancien comportement) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | taille annoncée (ring, caméra virtuelle, NDI) | `1280` / `720` |

**Montage suspendu et miroir (`--flip`, `--mirror`).** `--flip on` fait pivoter l'image de 180° — pour
les caméras montées à l'envers sous une potence ou un bras. C'est une véritable rotation, pas un miroir d'axe : le
service calcule `hflip,vflip`. `--mirror on` applique un miroir horizontal (`hflip`), pour les téléprompteurs et les
configurations en miroir. Les deux agissent **avant** le ring partagé, si bien qu'ils sont calculés une seule fois et sont alors corrects
à la fois pour la caméra virtuelle, NDI et l'aperçu — pas trois fois.

Dans l'application, les deux commutateurs se trouvent sous **Services et connexion → Géométrie de l'image** (« Rotation 180° (montage suspendu ou sur potence) » et
« Miroir horizontal »), avec le bouton **Appliquer la géométrie** juste en dessous. Comme la mise à l'échelle et
la netteté, ils relèvent de l'enregistrement du service, mais ils ont leur propre bouton : **Appliquer la
géométrie** écrit **uniquement** `--flip`/`--mirror` et redémarre le service (UAC) — la taille, la mise à l'échelle et la
netteté restent inchangées, car le script reprend de l'enregistrement existant les options qui ne sont pas fournies. Le bouton **Appliquer** du bloc de qualité ci-dessus écrit la géométrie en même temps que le profil sélectionné. Les deux boutons redémarrent le service et nécessitent des droits d'administrateur. Tant que
la géométrie du service en cours d'exécution est inconnue, les commutateurs restent verrouillés — mieux vaut les laisser tranquilles
que d'annuler accidentellement une rotation existante.

**Panoramique et inclinaison suivent la rotation.** Avec une image pivotée, l'application inverse automatiquement la direction des curseurs et des préréglages, de sorte que « gauche » va réellement à gauche. Avec une image en miroir, l'axe horizontal est
inversé ; avec 180°, les deux axes. Cela couvre les curseurs, les touches fléchées et les préréglages — un préréglage enregistré
pilote toujours vers le même endroit de l'image, quelle que soit la géométrie active.

**Remarque pratique sur `--hwdec cuda` :** avec le décodage matériel, les images décodées sont recopiées de
la VRAM vers la RAM système (`hwdownload`) avant d'atteindre le ring partagé `LunaBridgeFrames` et NDI. Sur un
iGPU faible, deux caméras en `--hwdec` signifient que cette recopie passe deux fois sur le même bus PCIe — pour du
720p30, un décodage purement CPU (`off`) peut donner une charge de bus plus faible et une cadence d'images plus stable que `--hwdec`.

**La modifier dans l'application :** *Services et connexion → Qualité d'image du service* → choisissez un profil → **Appliquer**.
La liste est réglée sur l'état **réel** (voir §5) : si le pipeline *et* la taille ne correspondent à aucun profil, rien n'est
présélectionné et la ligne en dessous indique ce que le service signale réellement. **Appliquer** nécessite des droits d'administrateur
(UAC) et redémarre le service — l'image se coupe quelques secondes. **Ensuite, l'aperçu,
la caméra virtuelle et NDI adoptent d'eux-mêmes la nouvelle taille d'image** — l'application n'a pas besoin d'être
redémarrée ; l'aperçu se reconstruit de lui-même à la nouvelle taille. L'entrée de caméra dans
Teams/OBS est conservée ; la caméra virtuelle n'est **pas** recréée, car la recréer laisserait des
entrées en double.

**La modifier dans un terminal** (le même script que celui appelé par le bouton) :

```powershell
# 1080p, Lanczos, décodage GPU
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, Lanczos CPU + netteté CAS
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# regarder, ne rien modifier
.\Set-LunaBridgeQuality.ps1 -DryRun

# retour au défaut (720p, sans filtre)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# sans redémarrage (les nouvelles options s'appliquent au prochain démarrage du service)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Le script nécessite des **droits d'administrateur** (il écrit dans l'enregistrement du service). Il ne modifie que
les options de qualité ; le nom de la caméra, l'adaptateur Wi-Fi, le nom NDI et tout le reste dans l'enregistrement restent
tels quels. Il journalise dans `C:\ProgramData\LunaBridge\quality.log`.

**À l'installation ou à la mise à jour**, `Install-LunaBridge.ps1` accepte les mêmes réglages (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Une
mise à jour **sans** ces options conserve ce que le service avait déjà — le réglage survit aux mises à jour,
et la désinstallation le supprime avec le service.

**Deux remarques honnêtes.** La mise à l'échelle n'invente aucun détail : la source reste en 720p, et le gain tient à *une* bonne
étape de mise à l'échelle avec Lanczos au lieu d'une seconde, médiocre, à l'intérieur de Teams ou OBS, plus l'accentuation CAS
contre le flou laissé par la compression Wi-Fi. Le 1440p/2160p agrandit l'image, ne l'améliore pas. Et les options **doivent** correspondre à la taille d'image du ring — c'est pourquoi la caméra virtuelle lit
la taille dans l'en-tête du ring et annonce exactement ce que le service produit ; une taille modifiée à la main sans redémarrage du service ne donne aucune image.

**Deux caméras :** le réglage appartient à *un* service chacune. Pour la caméra 2, choisissez le service `LunaBridge2`
(`-ServiceName LunaBridge2`), ou changez de caméra dans la liste des caméras de l'application — la liste affiche
alors les valeurs de cette caméra.

---

## 19. Préréglages, Stream Deck/Companion et tally

### Préréglages (positions de caméra fixes)

Six emplacements par caméra. Chaque emplacement est un bouton dans la barre au-dessus des axes : **un clic gauche rappelle**,
**un clic droit** ouvre le menu (rappeler, enregistrer/écraser, renommer, effacer). Le bouton **Enregistrer la position**
enregistre la position actuelle sur un emplacement choisi.

Un préréglage mémorise **le panoramique, l'inclinaison, le palier de zoom et l'objectif** (grand-angle ou téléobjectif). L'objectif est piloté en premier,
car le téléobjectif décale toute la plage de zoom — un « 6× » pris avec le grand-angle correspond ensuite à une autre taille d'image. Le palier de zoom n'est appliqué que s'il entre dans la plage de l'objectif annoncé ;
sinon, le zoom reste tel quel et le déplacement reste correct.

**Ce qui est enregistré est une mesure.** Lors de l'enregistrement, l'application relit l'angle auprès de la caméra
au lieu de prendre la position du curseur : le curseur est la dernière *commande*, et une tête en veille ne l'a jamais
exécutée. Après un mouvement manuel sur le cardan, plus aucun préréglage ne correspond à l'angle réel — la
mise en surbrillance de l'emplacement disparaît alors d'elle-même au lieu de rester allumée.

Les préréglages appartiennent **à la caméra**, pas à la liste : ils sont stockés sous le nom de pipe du service.
Deux caméras ont donc des ensembles séparés, et renommer une caméra dans l'interface ne les fait pas perdre. Ils
résident dans `settings.json`, à côté des autres paramètres.

| Touche | Effet |
|---|---|
| `Ctrl+1` … `Ctrl+6` | rappeler le préréglage 1–6 (pavé numérique aussi) |
| `Ctrl+R` | démarrer/arrêter l'enregistrement |

Les raccourcis fonctionnent tant que la fenêtre principale a le focus — quel que soit le champ sélectionné.

### Point de terminaison de contrôle local (Stream Deck, Companion)

Un petit service HTTP sur **`127.0.0.1`**, **désactivé** par défaut. Activez-le dans les **Paramètres**
(« Point de terminaison de contrôle local », port par défaut **17823**). Il n'écoute que sur la boucle locale, il n'est donc pas
joignable de l'extérieur ; un programme qui ouvre un port ne le fait que sur demande explicite.

| Appel | Effet |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | rappeler un préréglage |
| `POST /api/recording/start` | démarrer l'enregistrement |
| `POST /api/recording/stop` | arrêter l'enregistrement |
| `POST /api/recording/toggle` | basculer l'enregistrement |
| `POST /api/tracking/toggle` | basculer le Deep Tracking |
| `POST /api/patrol/start` | démarrer le pendulage (extrémités et vitesse issus des paramètres) |
| `POST /api/patrol/stop` | arrêter le pendulage (pas une pause — une télécommande n'a pas de bouton de reprise) |
| `POST /api/patrol/toggle` | basculer le pendulage |
| `POST /api/replay/save` | enregistrer le tampon de relecture instantanée |
| `GET /api/status` | état au format JSON |

Les réponses sont en JSON — les erreurs aussi, si bien que `curl | jq` ne bute pas sur une page HTML. Un chemin inconnu renvoie
`404`, un mauvais verbe `405` (un `GET /api/recording/start` ne bascule rien), un préréglage hors de 1–6
`400`. L'état provient du même sondage que celui affiché par la fenêtre ; les commandes le mettent à jour immédiatement, si bien qu'une
requête juste après un `POST` ne signale pas l'état d'avant. Les champs que le service ne connaît pas sont **omis** du JSON plutôt que signalés par `0` — « inconnu » et « 0 % » sont deux affirmations différentes.

```powershell
# regarder
curl.exe -s http://127.0.0.1:17823/api/status | jq

# rappeler le préréglage 3, basculer l'enregistrement
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# activer puis désactiver le pendulage
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

Dans **Bitfocus Companion**, un bouton *Generic HTTP* avec `POST` vers
`http://127.0.0.1:17823/api/preset/3` suffit ; un champ d'état lit `GET /api/status` et affiche
par ex. `Recording` ou `Tally`. **Remarque :** `/api/replay/save` écrit les secondes mises en mémoire tampon dans un clip sur
le disque — pour cela, le **service** doit s'exécuter avec `--replay-seconds <seconds>`. Sans tampon, l'appel
répond honnêtement `409` avec une raison (`der Dienst läuft ohne Instant-Replay-Puffer`) au lieu de
signaler un succès ; le chemin écrit figure dans `Detail`. Voir chapitre 24.

### Enregistrement et indication tally

Sur l'image d'aperçu, l'application indique ce que la caméra et le récepteur NDI signalent :

| Indication | Signification |
|---|---|
| cadre rouge + `REC` | la caméra est en train d'enregistrer |
| cadre vert + `PROGRAMME` | un récepteur NDI a l'image en programme (OBS DistroAV, vMix, TriCaster) |
| cadre orange + `APERÇU` | un récepteur NDI l'affiche en aperçu |

Le tally provient de `NDIlib_send_get_tally` dans l'émetteur NDI du service et apparaît aussi dans
`GET /api/status` (champ `Tally`). Si le runtime NDI est absent ou si le service ne dit rien sur le
tally, l'application n'affiche **aucun** cadre : un cadre vert serait ici une affirmation, et « personne
ne capture » et « je ne sais pas » ne sont pas la même chose.

---

## 20. Télémétrie matérielle de la caméra (batterie, carte SD, température)

La ligne **Matériel :** de la barre d'état indique ce que la caméra signale d'elle-même — et non ce
que LunaBridge suppose :

| Relevé | Source dans la caméra |
|---|---|
| `batterie 99 %` | notification 8195/8196 (`BatteryInfo.level`) ; sans champ d'échelle, la valeur est déjà un pourcentage |
| `sur secteur` | `power_type = ADAPTER_` dans le même message — c'est le fonctionnement sur secteur |
| `batterie 31 °C` | `BatteryInfo.temperature`, si la caméra l'envoie |
| `SD libre 100 GB sur 128 GB` | réponse à `cmd 166` (`GetStorageResp`) ou notification 8198 |
| `aucune carte SD`, `carte SD pleine`, `carte SD non formatée`, … | `card_state` de la même réponse |
| `enregistrable 1:30` | notification 8225 (`StorageEncRemainInfo.record_time`, champ 1) |
| `caméra 38 °C` | notification 8214 (`TempState.value`), avec `chaude !` sur `HIGH`/`HIGH_SHUTDOWN` |

**Ce qui est volontairement omis.** Si la caméra n'a encore rien signalé, la ligne affiche
`aucun rapport de la caméra pour l'instant` — et non 0. La différence compte : une batterie à 0 % signalée
signifie « bientôt à plat », une absence de rapport « je ne sais pas ». Un affichage qui confond les
deux interromprait un enregistrement pourtant en cours. Pour la même raison, `GET /api/status` **omet**
entièrement les champs inconnus au lieu de les envoyer à 0 ou avec une valeur de remplacement nulle.

**Couleur.** La ligne passe à l'**orange** lorsque la batterie descend sous 15 %, que moins de 5 % de la
carte sont libres, que l'état de la carte ne permet pas l'enregistrement ou que la température signale
`HIGH`. L'orange est un avertissement ; un enregistrement lui-même est **rouge** (voir §19). Un script de
commande peut lire les mêmes valeurs depuis `/api/status` (`BatteryPercent`, `BatteryCharging`,
`SdFreeBytes`, `SdTotalBytes`, `SdRemainingSeconds`, `Temperature`).

**Pourquoi le niveau de la carte est interrogé.** La batterie arrive d'elle-même (8195) ; le niveau de la
carte, non — la notification 8198 ne se déclenche que sur un changement (carte insérée/retirée,
formatage), alors que le fichier ne cesse de grossir pendant un enregistrement. Le service interroge donc
`cmd 166` toutes les 30 secondes tant que la liaison est établie, si bien que la valeur a au plus une demi-minute.

**État de vérification.** Les numéros de champ et les valeurs d'énumération proviennent du dump de l'APK ;
le décodeur est calé sur une capture octet par octet d'un vrai message de batterie et couvert par des
tests unitaires (`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). La comparaison des valeurs
**affichées** avec une caméra en fonctionnement (batterie, carte, température) reste à faire — d'ici là :
la ligne n'affiche que ce qui a été signalé, mais on ne mesure pas si la caméra envoie réellement chaque valeur.

## 21. Lier le Wi-Fi de la caméra à un seul adaptateur

Sous **Adaptateur Wi-Fi** dans les paramètres se trouve un bouton **Lier le profil uniquement à cette
carte**. Il écrit le profil Wi-Fi Windows de la caméra sur la carte sélectionnée et **le supprime de toutes
les autres cartes sans fil** — l'étape que vous feriez sinon à la main dans la liste Wi-Fi de Windows :
chercher le SSID, saisir le mot de passe et espérer que la carte intégrée ne trouve pas la caméra en premier.

**Pourquoi le nettoyage est le véritable enjeu.** Un profil enregistré sans `interface=` est proposé sur
**chaque** carte sans fil. Windows préfère alors le point d'accès de la caméra (192.168.42.x) au réseau
domestique dès qu'il est à portée — la connexion Internet se coupe au milieu d'un enregistrement sans
cause visible. Sur une machine dotée de trois cartes sans fil (une intégrée, deux USB), le profil de la
caméra se retrouve donc sur les trois, alors qu'il ne devrait être que sur une seule. C'est le cas normal après un échange.

**D'où viennent le SSID et le mot de passe.** De l'**appairage** (§4). Sans lui, le bouton n'écrit aucun
profil et le signale. Une carte LAN ne peut pas porter un profil Wi-Fi ; si une telle carte figure dans la
liste, le bouton refuse, au lieu de produire une erreur netsh qui ressemble à un vrai problème.

**Lire le journal.** Chaque ligne porte un type et un résultat :

| Type | Signification |
|---|---|
| `Preflight` | contrôlé ou nettoyé **avant** l'écriture (inclut le remplacement d'un ancien profil) |
| `OtherAdapter` | profil supprimé d'une autre carte (ou : n'y était pas présent) |
| `Import` | profil écrit sur la carte choisie — pour tous les utilisateurs, afin que le service puisse s'y connecter |
| `Verify` | listes de profils **relues** — seule cette ligne est décisive |

La raison de la dernière ligne : `netsh wlan add profile` rapporte « réussi » même quand rien
d'exploitable n'en est sorti, et son code de sortie n'est pas fiable. Un `Import/Ok` n'est donc pas une
preuve. Terminé signifie `Verify/Ok` sur la carte cible **et** `Verify/Ok` sur toutes les autres.

**Remplacer un profil — et ce que fait différemment le bouton de la fenêtre principale.** Le bouton
des paramètres remplace un profil existant ; le Wi-Fi de la caméra en cours d'utilisation se coupe
brièvement. La raison : le mot de passe venant de la caméra fait autorité, un profil issu d'un appairage
antérieur porte l'ancienne clé et échoue avec « impossible de se connecter » alors que tout semble en
place. Le bouton **Connecter le Wi-Fi** de la fenêtre principale fonctionne autrement : il crée un profil
**manquant** (même séquence, puis reconnexion) mais laisse intact un profil **existant** — ainsi une liaison
en cours n'est pas rompue par un clic. Il ne configure quoi que ce soit que lorsque la carte est celle
**liée dans les paramètres** : c'est seulement alors que le SSID, la carte et le GUID de la carte sont
manifestement cohérents. Pour une seconde caméra, seul le service connaît sa carte — rien n'est écrit
dans ce cas, plutôt que de placer le profil de la première caméra sur la mauvaise carte.

**La liste de choix n'affiche que les cartes capables de porter un profil.** Les cartes virtuelles
`LAN-Verbindung*` que Windows place à côté de chaque carte Wi-Fi (Wi-Fi Direct) se signalent comme sans fil
mais ne figurent pas dans la liste : un profil sur une telle carte n'est jamais utilisé. Ce qui reste dans
la liste est ce qui compte — la carte intégrée et les dongles USB.

**Ce que le bouton ne fait pas.** Il n'installe aucun pilote, ne renomme aucune carte et ne touche pas à
l'appairage BLE. Le **service** ne prend en compte la carte choisie que lorsque vous **enregistrez** les
paramètres (il se lie via `--if-guid`, voir §8).

**État de vérification.** La séquence est testée sur un `netsh` simulé
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`) : ordre, nettoyage des autres cartes,
remplacement et étapes de vérification. Mesuré sur une installation réelle (2026-12-05, trois cartes
sans fil) : après la liaison, la caméra 1 (`WLAN 3`) porte exactement `Luna Ultra XXXXXX.OSC`, la caméra 2
(`WLAN 4`) exactement `Luna Ultra 9SVKRS.OSC`, et la carte Internet (`WLAN 2`) ne porte **aucun** profil
Luna ; les deux services signalent ensuite `connected=True` à 30 fps. Ce qui reste non mesuré, c'est le
cas « échanger la carte et lier tout de suite » — là, l'**ordre** est prouvé, mais pas le comportement de
Windows lors de l'importation sur une carte USB **fraîchement branchée**.

## 22. Récupérer les enregistrements de la carte mémoire de la caméra

Le bouton **Enregistrements…** dans l'en-tête de la fenêtre principale (à côté de **Paramètres**) ouvre le
navigateur de clips : les vidéos qui se trouvent sur la carte **dans la caméra** — les consulter et les
rapatrier sur le PC sans retirer la carte.

| Colonne | Source |
|---|---|
| `Fichier` | `GET_FILE_LIST` (cmd 13) — **une** ligne par enregistrement, même si deux fichiers se trouvent sur la carte (voir ci-dessous) |
| `Enregistré` | `GET_FILEINFO_LIST` (cmd 38) ; si la caméra reste muette, tiré du **nom de fichier** de la caméra — marqué `(from the file name)` |
| `Durée` | cmd 38 uniquement — sinon `–`, jamais deviné |
| `Taille` | réponse d'en-tête du service de fichiers de la caméra, renseignée après l'affichage de la liste |

**La liste passe par le service ; le téléchargement va directement à la caméra.** La caméra n'autorise
qu'**un seul** client de commande : si le navigateur s'y connectait une seconde fois, la caméra
abandonnerait la session en direct en cours (mesuré le 2026-12-06 — l'image s'est éteinte). La liste est
donc récupérée par le **service** dans sa propre session (cmd 13/38 via le canal de commande) ; seuls les
fichiers eux-mêmes vont directement à la caméra, via son service de fichiers HTTP (`192.168.42.1`). Ce
service prend également en charge les plages d'octets (Range).

**Deux fichiers, un enregistrement.** À côté de chaque enregistrement, la caméra stocke `VID_*.mp4` et sa
copie basse résolution `LRV_*.lrv` (le matériel d'aperçu de l'application mobile) — même horodatage sur
les deux. Le navigateur les fusionne en **une seule** ligne ; c'est le vrai fichier `VID_*.mp4` qui est affiché et téléchargé.

**Pourquoi la taille exige un détour.** `HEAD` reçoit pour réponse `405 Not Allowed` (nginx 1.24.0) — il
n'existe là aucune interrogation de taille par en-tête seul. Une requête portant sur **un** octet est donc
envoyée (`Range: bytes=0-0`) ; la caméra répond `206 Partial Content` avec
`Content-Range: bytes 0-0/<total size>`. Le corps n'est jamais lu — seuls les en-têtes passent sur le
réseau. Les tailles sont récupérées **après** l'affichage de la liste (six à la fois), si bien qu'une caméra
qui ne signale aucune longueur ne bloque pas la liste ; sans réponse, la taille reste `inconnu`.

**Téléchargement.** Choisissez un dossier cible (par défaut : le dossier Vidéos de l'utilisateur), puis
**Tout télécharger…** ou **Télécharger la sélection…**. Sans sélection, **Télécharger la sélection…**
télécharge tout. Les fichiers sont enregistrés **l'un après l'autre** — la caméra doit continuer à diffuser pendant l'écriture :

- Le fichier est d'abord écrit dans `<target>.part` et renommé seulement après le dernier octet. Une
  interruption (caméra disparue) laisse donc un `.part` manifestement **inachevé** et jamais un demi-MP4
  qui paraît complet. **Annuler** fait exactement cela — le `.part` subsiste comme preuve.
- Un nom déjà pris se voit suffixé de ` (1)` : un téléchargement n'écrase jamais un enregistrement
  existant.
- Chaque fichier est signalé individuellement, jamais en bloc : un fichier qui échoue en cours de liste
  ne passe pas pour un succès. À la fin, la ligne indique `x of y saved to <folder>` plus le nombre d'échecs.

**Rien n'est modifié sur la carte.** Il n'y a ici ni suppression, ni renommage, ni écrasement — uniquement
lecture et téléchargement.

**État de vérification.** Mesuré sur la caméra réelle (2026-12-06, caméra 1, carte réelle contenant 39
enregistrements) : `cmd 13` renvoie 78 entrées (`VID_*.mp4` + `LRV_*.lrv` par enregistrement), `cmd 38`
reste muet — d'où la date tirée des noms de fichiers et la **longueur** qui reste ouverte. Un
téléchargement via le même chemin a été effectué en direct : **53.4 MB**, exactement la taille annoncée
par la caméra dans `Content-Range`. Couvert par des tests unitaires
(`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`, `LunaClipDownloadTests.cs` : regroupement,
construction des noms, collision de noms, flux `.part`) et les commutateurs `LunaBridge.Probe` `--filelist`, `--filesize`, `--download`.

**Ce qui manque encore volontairement.** Les **vignettes** issues du pipeline d'extension ne sont **pas**
implémentées — la liste affiche le nom, la date, la longueur et la taille, aucune image fixe. Et tant que
la caméra ne répond pas à cmd 38, la colonne `Durée` reste vide ; c'est une propriété de la caméra, pas
un oubli.

---

## 23. Pendulage et décalage de suivi

Deux éléments liés à l'image qui vont de pair : la caméra doit **bouger d'elle-même** (aller et venir
entre deux positions) — et, pendant qu'elle suit une personne, celle-ci doit se trouver **pas pile au
centre** mais correctement cadrée dans l'image. Les deux se trouvent dans l'onglet **Caméra** de la
fenêtre principale (sous *Plus* dans la disposition Assistant).

### Pendulage (« pendulage fluide »)

Deux positions enregistrées, un va-et-vient entre elles — lent et régulier, sans à-coups. Les extrémités
sont des **emplacements de préréglage** : choisissez *De* et *à* (1–6), plus la `speed` en degrés par
seconde et le `dwell per end` en secondes. **Démarrer le pendulage** le lance, **Arrêter le pendulage** le termine.

| Champ | Plage | Valeur par défaut |
|---|---|---|
| Vitesse | 0.5 … 60 °/s (en dessous, elle reste immobile ; au-dessus, c'est un saut) | 6 |
| Arrêt aux extrémités | 0 … 3600 s | 3 |

**Pourquoi il ne saccade pas.** Le pendulage pilote le **joystick virtuel** de la caméra (`cmd 226 MOVE`
avec une charge utile `VirtualRC`, relâché par un `VirtualRC` vide) au lieu d'enchaîner des angles cibles.
Un enchaînement de cibles déclenche une nouvelle montée/descente en rampe à chaque pas et ressemble à un
moteur pas-à-pas ; une poussée de joystick est une commande de **vitesse**, et la tête se déplace en
douceur jusqu'au relâchement. Le taux d'échange a été mesuré sur l'appareil (2026-12-07) : joystick 10 →
**0.68 °/s**, joystick 30 → **2.05 °/s**, joystick 60 → **4.13 °/s**, soit linéaire à **0.0688 °/s par unité
de joystick**. Si la caméra refuse la commande de déplacement, le journal le dit (`Pendulage : la caméra a refusé la commande de déplacement (<reason>) — le pendulage fonctionne, mais sans fluidité.`) au lieu de prétendre que le pendulage est fluide.

**Mettre en pause plutôt que lutter.** Tout déplacement manuel de la tête — **centrer**, rappeler un
préréglage, tirer sur un curseur d'axe — **met en pause** le pendulage au lieu que deux mécanismes se
régulent l'un contre l'autre. Il en va de même dès que le **Deep Tracking** s'active : la tête est alors
nécessaire. Dans les deux cas, la ligne d'état indique *pourquoi* il a été mis en pause (« action manuelle
sur la tête », « le suivi est actif »). Un clic sur **Arrêter le pendulage** le reprend au même endroit, un second clic l'arrête définitivement.

**Ce qui ne fonctionne pas.** Pendant que le pendulage tourne, les extrémités, la vitesse et l'arrêt sont
**verrouillés** (les modifier en cours de route plierait à moitié la boucle de régulation en cours). *De* et
*à* ne doivent pas être le même point, et un emplacement vide est signalé au lieu d'y être conduit en
silence. Le pendulage appartient à la **caméra** — son réglage réside dans `settings.json` sous le nom de
canal du service, et un changement de canal le reprend (et met en pause un pendulage en cours).

### Décalage de suivi (cadrage pendant le Deep Tracking)

Le Deep Tracking centre de lui-même la personne suivie. Pour la règle des tiers, toutefois, la personne
doit se trouver **à côté** du centre. La case **Maintenir la personne à cet endroit** l'active, les
curseurs `X` (droite/gauche) et `Y` (haut/bas) définissent l'endroit, et **Positions fixes** propose les
mêmes neuf endroits que l'application Insta360.

**L'endroit est défini une seule fois ; la caméra le maintient elle-même.** Une modification envoie
`cmd 244 SET_PRESET_COMPOSITION` **une fois** — la commande porte le **point** sur lequel le centre de la
personne doit se trouver (une fraction d'image, voir ci-dessous) ainsi que la géométrie du **marqueur** de
l'application (`0.0591 × 0.1051`) ; à partir de là, la propre boucle de régulation de la caméra assure le
suivi. Il n'y a plus de boucle fermée dans le PC : une version antérieure envoyait de petits pas d'angle sur
un tick de 250 ms, et ces ticks étaient interprétés par la caméra comme un redémarrage de son propre
contrôleur et faisaient vaciller l'image. La caméra ne renvoie jamais le cadrage (il n'existe pas de
message `8318`), c'est pourquoi l'interface surveille elle-même le rectangle de suivi `0x85` pour voir si l'endroit a réellement abouti.

**Le décalage se mesure en fractions de l'image, pas en degrés.** `X = 0.15` signifie « vers la droite de
0.15 de la largeur d'image » — et cela donne le même cadrage que vous soyez sur le grand-angle ou à 22×
en téléobjectif ; en degrés, la même valeur serait une image totalement différente une fois zoomée. Les
curseurs vont de ±0.45 (à 0.45, la personne se trouve presque au bord) et valent 0 par défaut. **Positions
fixes** règle les curseurs sur l'un des neuf endroits ; l'envoi se fait ensuite selon exactement le même
calcul que le réglage fin libre.

| Position fixe | x | y |
|---|---|---|
| Gauche | 0.267 | 0.447 |
| Centre | 0.470 | 0.447 |
| Droite | 0.674 | 0.447 |
| En haut à gauche | 0.267 | 0.224 |
| Haut | 0.470 | 0.224 |
| En haut à droite | 0.674 | 0.224 |
| En bas à gauche | 0.267 | 0.671 |
| Bas | 0.470 | 0.671 |
| En bas à droite | 0.674 | 0.671 |

(x vers la droite, y vers le bas ; ce sont les neuf points de la grille de l'application, exprimés en fractions d'image.)

**La ligne d'état** sous le bloc indique où en est l'endroit :

| Ligne | Signification |
|---|---|
| `Décalage désactivé.` | la case n'est pas cochée. |
| `Aucun décalage — la caméra se centre d'elle-même.` | activée, mais X et Y valent 0. |
| `En attente du Deep Tracking (le rectangle doit être affiché).` | activée, mais pas encore de rectangle de suivi. |
| `Définition de l'endroit …` | la commande est en route. |
| `Maintient <spot> — la caméra a recadré (<n>× défini).` | le rectangle de suivi s'est déplacé sur l'endroit. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | envoyé, mais le rectangle ne s'est pas (encore) déplacé. |
| `La caméra n'a pas confirmé l'endroit — nouvelle tentative sous peu (pas au rythme de la boucle, pour que l'image reste stable).` | un envoi échoué est retenté avec des pauses croissantes (0.6 s, puis jusqu'à 4 s), pas au rythme du tick de la boucle. |

**Mesuré sur l'appareil (2026-12-07).** Avec la cible à `x 0.267 / y 0.447`, le rectangle du sujet s'est
déplacé de `0.400 / 0.191` à `0.149 / 0.111` et s'est stabilisé avec son centre à `0.295 / 0.454` — l'endroit
demandé, à un centième d'image près. La rangée du haut (`y 0.223`) est bloquée au bord de l'image lorsque
le rectangle de la personne est grand : le marqueur ne peut pas l'atteindre et la caméra le fixe en haut —
c'est le comportement propre de la caméra, pas un défaut du client, et c'est aussi ce qu'affiche
l'application. Comme la caméra ne renvoie jamais le cadrage (pas de `8318`), « accepté » n'est pas
« maintenu », c'est pourquoi l'interface surveille elle-même le rectangle de suivi et écrit « a recadré » ou
« n'a pas encore visiblement recadré ». Et le bord gauche n'est pas l'endroit : la commande veut le point
**central** — envoyer la taille de la personne au lieu du marqueur fait croire que la commande ne fait rien.

### Via le point de terminaison de contrôle local

`POST /api/patrol/start`, `/api/patrol/stop` et `/api/patrol/toggle` commandent le pendulage (§19). Dans
`GET /api/status`, leur état apparaît sous les champs **`Patrol`** (« Pendulage emplacement 1 ↔ emplacement 3 … »,
absent quand le pendulage est désactivé) et **`TrackingOffset`** (« X +0.15 / Y 0 », absent sans décalage
actif) — ainsi une régie peut distinguer « désactivé » de « le service ne connaît pas ce champ ».

### État de vérification

Les deux sont couverts par des **tests unitaires** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`) : régularité et cadence du pendulage, détournement et arrêt, la pause forcée,
ainsi que le calcul de l'endroit et les transitions d'état du décalage.

**Mesuré sur l'appareil (2026-12-07).** L'échange de joystick du pendulage est linéaire à **0.0688 °/s par
unité de joystick** (joystick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), et le décalage a été mesuré sur une
personne réelle : avec la cible à `x 0.267 / y 0.447`, le rectangle s'est stabilisé avec son centre à
`0.295 / 0.454`. Ce qui reste ouvert, c'est qu'il s'agit de mesures isolées — savoir si cela tient pour
chaque cadrage et chaque personne constitue la prochaine étape de mesure, pas un résultat définitif.

---

## 24. Replay instantané sur le PC

Les dernières secondes de la caméra résident dans la mémoire du service et peuvent être écrites sur le
disque sous forme de clip d'une simple pression sur un bouton — sans toucher à la caméra ni interrompre l'enregistrement.

### L'activer

Le tampon est **désactivé par défaut** (il coûte de la mémoire ; qui n'en a pas besoin ne doit pas en payer
le prix). Le service l'active avec deux commutateurs :

| Commutateur | Signification |
|---|---|
| `--replay-seconds <n>` | durée de la fenêtre en secondes ; `0` (par défaut) signifie **désactivé** |
| `--replay-dir <folder>` | dossier cible ; par défaut `Clips` à côté de l'exécutable du service |

Ce qui est mis en tampon, ce sont les données d'image **codées** (HEVC), pas les images décodées : 30
secondes représentent quelques mégaoctets au lieu de plusieurs gigaoctets. L'enregistrement ne fait que
remballer, il ne **réencode pas** — le clip est bit pour bit ce que la caméra a fourni.

### Enregistrer

Trois façons de faire la même chose :

* Le bouton **Enregistrer le replay** dans le bloc *Enregistrement* de l'application (visible dès que le
  service tourne avec un tampon ; sans tampon, le bloc n'est pas affiché du tout).
* Le raccourci **`Ctrl+Shift+R`** (`Ctrl+R` seul bascule toujours l'enregistrement).
* `POST /api/replay/save` via le point de terminaison de contrôle local (§19) — par ex. depuis Stream Deck ou Companion.

Le clip commence toujours à une **image clé**, il est donc décodable dès sa première image. Le nom de
fichier porte l'instant de l'enregistrement (`Replay_2026-12-06_11-04-33.mp4`) — c'est ce que les gens
entendent par « à l'instant ». Le tampon n'est **pas** vidé lors de l'enregistrement : deux replays coup
sur coup sont une manœuvre normale, le second ne doit pas revenir vide.

Sous le bouton, l'application indique la quantité actuellement mise en tampon (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), le chemin du dernier clip écrit — ou la raison de l'échec de la dernière tentative (par
ex. « le tampon est vide », juste après un démarrage).

### État de vérification

Le tampon et le remuxage sont couverts par des **tests unitaires**
(`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`) : fenêtre et plafond en octets, la coupure à
l'image clé, une demande plus courte et un clip sans image clé (il est alors signalé comme tel). Un test
pilote le remuxage **avec un vrai ffmpeg** sur le fichier de test et analyse le fichier en retour (ffprobe signale HEVC 1280×720, un décodage complet s'exécute jusqu'au bout).

**Aucun replay n'a encore été déclenché contre une vraie caméra** — c'est la prochaine étape de mesure.

---

## 25. Interface, jeu de couleurs et réinitialisation

### Les trois dispositions

Le client peut être réorganisé sous **Surface** dans l'en-tête — **Assistant**, **Cockpit** et
**Studio**. Les trois appellent les **mêmes fonctions** ; seule la disposition diffère, et le choix est
mémorisé.

| Disposition | Ce qu'elle affiche |
|---|---|
| **Assistant** | les trois actions courantes mises en avant — **Démarrer l'enregistrement** (sous-titre *sur la carte de la caméra*, ou **Arrêter l'enregistrement**, *en cours — arrêter ici*), **Sauvegarder les dernières secondes** (*relecture instantanée de l'image en direct*) et **Aligner la tête** (*centrer, réveiller ou rappeler un préréglage*). Une ligne d'état suit la caméra (`Vérification de la caméra …`, `La caméra <name> est prête — l'image tourne en <n> fps.`, `La caméra <name> est connectée — l'image est encore en attente.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Tout le reste se trouve sous le volet **Plus — tête, préréglages, chemin d'image, connexion, diagnostic**. |
| **Cockpit** | le tableau complet — le contenu derrière les onglets **Caméra**, **Image**, **Diagnostic** et **Journal**. C'est la disposition que décrit le §5. |
| **Studio** | la commande à gauche, un grand aperçu en direct à droite. |

### Le jeu de couleurs

Le commutateur de **jeu de couleurs** se trouve dans l'en-tête (infobulle `Changer de jeu de couleurs (actuel : …)`) et
fait défiler **Comme Windows**, **Clair** et **Sombre**. Dans le monde sombre, les **barres de titre** de
Windows sont peintes en même temps que la fenêtre — sinon une bande claire se trouverait au-dessus d'une
fenêtre sombre. Le thème est appliqué avant le dessin de la première fenêtre, si bien rien ne clignote en blanc au démarrage.

### Réinitialisation par fenêtre

Chaque fenêtre de paramètres possède un bouton **Réinitialiser**. Il rétablit **les champs de cette
fenêtre** à leurs valeurs par défaut — rien d'autre. Il demande d'abord : *« Rétablir la valeur par défaut de
tous les champs de cette fenêtre ? L'appairage avec la caméra est conservé. »* Le couplage avec la caméra est
**conservé** (la clé Wi-Fi, la caméra appairée, la carte choisie), et **rien n'est écrit tant que vous
n'appuyez pas sur Enregistrer** — le journal indique alors *« Champs rétablis à leurs valeurs par défaut —
pas encore enregistrés. »* Une réinitialisation non voulue peut encore être annulée en fermant la fenêtre sans enregistrer.

Pour la fenêtre principale, voir §5 ; pour le pendulage et le cadrage du suivi, voir §23.

---

LunaBridge est un projet indépendant, sans affiliation avec Insta360 (Arashi Vision Inc.).
« Insta360 » et « Luna » sont des marques d'Arashi Vision Inc., utilisées ici à seule fin d'identification.
Licence : Apache-2.0.
