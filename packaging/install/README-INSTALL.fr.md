# LunaBridge — Installation sur un PC Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [**Français**](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge transforme l'**Insta360 Luna Ultra** en une caméra Windows ordinaire. Le PC
récupère le flux en direct de la caméra par Wi-Fi, le décode sur le GPU et
le publie à **deux** endroits :

| Chemin de la caméra | Nom dans les applications | prévu pour |
|---|---|---|
| **Media Foundation** (caméra virtuelle moderne) | `LunaBridge (Windows Virtual Camera)` | Teams, application Caméra, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, applications Win32 plus anciennes |

Les deux affichent la même image. Choisissez celle que votre application propose.

---

## 1. Configuration requise

* Windows 10 **2004 ou plus récent** (build 19041) ou Windows 11 — les builds plus anciens n'ont pas
  de caméra virtuelle Media Foundation
* PC 64 bits, ~1 Go libre sur C:
* Droits d'administrateur **pour l'installation uniquement** (service Windows + enregistrement COM)
* Caméra allumée, PC connecté au **propre Wi-Fi** de la caméra (`Luna Ultra … OSC`)
* Aucun .NET nécessaire — les applications embarquent leur runtime

> **Windows avertit au démarrage :** les fichiers ne sont pas signés (aucun
> certificat de signature de code). SmartScreen signale un « éditeur inconnu » — « Informations
> complémentaires » → « Exécuter quand même ». C'est attendu.

## 2. Installation

1. Décompressez le ZIP dans un dossier **permanent**, par ex. `C:\Temp\LunaBridge-<Version>`
   (installer directement depuis le ZIP fonctionne, mais alors les informations de
   désinstallation pointent vers le dossier temporaire).
2. Double-cliquez sur **`Install.cmd`** → confirmez l'invite UAC.
3. Attendez la fin (`=== installation succeeded ===`). Le journal est écrit
   dans `C:\ProgramData\LunaBridge\install.log`.

Ce que fait l'installateur :

| Étape | Cible |
|---|---|
| Copier | `C:\ProgramData\LunaBridge` (service `app\`, interface `client\`, `bin\ffmpeg.exe`, filtre, DLL MF) |
| Enregistrer | caméra Media Foundation + filtre DirectShow, pour tout l'ordinateur dans `HKLM\SOFTWARE\Classes\CLSID` |
| Service | service Windows `LunaBridge`, démarrage automatique, redémarrage après plantage, journal `service.log` |
| Raccourcis | menu Démarrer + bureau → `LunaBridge-Client` |
| Entrée | « Applications et fonctionnalités », désinstallable depuis les paramètres Windows |

IP de la caméra différente de `192.168.42.1` ? Alors dans une invite de commandes :

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Tous les messages suivent la langue d'affichage de Windows. Forcez-la avec
`-Language de` ou `-Language en`. Idem pour la vérification :

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Qualité d'image (facultatif)

Par défaut, le service fournit du **720p sans filtre** — exactement l'image que vous aviez avant. Si
vous en voulez plus, vous pouvez le passer dès l'installation (seuls les indicateurs de qualité du service sont définis) :

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Commutateurs : `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. Une **mise à jour sans ces commutateurs conserve le réglage existant.** Le modifier
plus tard est possible à tout moment dans le client via **Services et connexion → Qualité d'image du service** (le même
script `Set-LunaBridgeQuality.ps1`, une invite UAC, le service redémarre). Détails : manuel §18.

### Seconde caméra (facultatif)

Chaque caméra a besoin de **son propre adaptateur Wi-Fi** — Windows ne peut pas être en même temps dans votre réseau
domestique/de bureau et dans le réseau de la caméra sur le même adaptateur. Celui qui appaire la caméra via
l'unique adaptateur Wi-Fi du PC perd l'accès Internet de cet adaptateur.

1. Connectez le second adaptateur Wi-Fi au réseau de la seconde caméra (`Luna Ultra … OSC`).
2. Exécutez **`Zweite-Kamera.cmd`** depuis ce dossier (une invite UAC). Il demande l'index de l'adaptateur
   — Entrée prend 46. Le client affiche l'index dans la ligne **Adaptateur Wi-Fi**, ou exécutez
   `netsh interface ipv4 show interfaces`.
3. La caméra 2 apparaît comme **`LunaBridge 2 Virtual Camera`** (DirectShow) resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Choisissez la caméra en haut du client —
   la ligne **Adaptateur Wi-Fi** montre alors le réseau de *cette* caméra (`WLAN 4 (ifIndex 46)`).

Également dans le client : **Aide** (guide rapide dans l'application plus les PDF du paquet — fonctionne
sans Internet, donc aussi dans le Wi-Fi de la caméra), **Exporter les journaux (ZIP)** pour les cas de support (journal,
paramètres, état des deux caméras, données d'adaptateur/de réseau, journaux du service), **Rechercher les mises à jour au
démarrage** avec *Vérifier maintenant*, et **Désinstaller** pour le service et la caméra virtuelle.

## 3. Connecter la caméra

1. Allumez la caméra (son Wi-Fi OSC ne démarre qu'à ce moment-là). Connectez le PC au Wi-Fi
   `Luna Ultra … OSC` **une fois manuellement** — c'est là que Windows crée le profil, et seul un
   profil existant pourra être utilisé par le service plus tard.
2. Démarrez **`LunaBridge-Client`** (raccourci du bureau). **Le service rejoint de lui-même le Wi-Fi enregistré de la caméra au
   démarrage** et écrit le résultat dans le journal, p. ex.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` S'il
   échoue, le journal contient un avertissement avec une indication en langage clair, p. ex.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` ou
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (les messages du service sont en allemand).
3. Si la liaison **tombe plus tard**, appuyez sur **`Connecter le Wi-Fi`** dans le client — sans les paramètres Wi-Fi de
   Windows. Cela suppose toujours un réseau qui a été **appairé manuellement une fois**. Vous n'avez toutefois pas besoin
   d'appuyer sur quoi que ce soit : **tant qu'aucune image n'arrive, le service répète la connexion chaque
   minute** (désactivable avec `--wlan-retry-sec 0`). Vous pouvez donc allumer la caméra plus tard — le
   service la récupère de lui-même et journalise
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Les lignes du haut montrent l'état : **Service**, **Canal de commande**, **Vidéo** (fps, images),
   **Angle de la tête**, **Adaptateur Wi-Fi** (`WLAN 4 (ifIndex 46)`) et **Caméra**. À côté, les
   boutons **Connecter**, **Démarrer/Arrêter le service**, **Redémarrer/Arrêter la vidéo**, les curseurs de la tête et
   **Aide** (guide rapide dans l'application, plus les PDF de ce paquet).

## 4. Sélectionner la caméra dans une application

* **Teams / application Caméra / navigateur :** caméra `LunaBridge (Windows Virtual Camera)`
* **OBS :** source « Périphérique de capture vidéo » → `LunaBridge Virtual Camera`

Valeurs par défaut (ajustables dans la boîte de dialogue des propriétés DirectShow) : luminosité 116,
contraste 128, saturation 128. Les valeurs résident dans
`C:\ProgramData\LunaBridge\procamp.txt` et survivent aux redémarrages.

Dans **OBS**, il existe aussi « Configurer la vidéo » avec format/fréquence — inutile pour
LunaBridge : la négociation donne toujours du NV12 à la taille de la caméra (c'est pourquoi les listes de format et de fréquence
affichent 0 entrée). L'image arrive telle que configurée.

## 5. Vérification et diagnostic

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Affiche l'état du service, les enregistrements, les fichiers et les dernières lignes du journal du service.
Pour la vérification complète de la charge utile, SHA256 inclus :

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Emplacements utiles en cas de problème :

* `C:\ProgramData\LunaBridge\install.log` — ce que l'installateur a fait
* `C:\ProgramData\LunaBridge\service.log` — état, tentatives de connexion, erreurs
* Observateur d'événements → Journaux Windows → Système → source `Service Control Manager`

**La caméra n'apparaît pas ?** Redémarrez le service
(`Restart-Service LunaBridge` dans une invite de commandes d'administrateur) et redémarrez
l'application. Teams/Chrome gardent parfois la caméra virtuelle verrouillée après la fermeture.

## 6. Désinstallation

`Uninstall.cmd` (confirmez en tant qu'administrateur) ou Paramètres Windows → Applications → « LunaBridge ».
Supprime le service, les deux enregistrements et les raccourcis.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Les journaux, `procamp.txt` et les paramètres restent par défaut — pratique si vous voulez simplement
réinstaller.

## 7. Limites connues de cette version

* Aucune signature de code → avertissement SmartScreen pour l'installateur, et les applications
  listent la caméra sous un fabricant inconnu.
* **Diffuser et afficher l'aperçu de l'écran de la caméra en même temps** reste un objectif
  de projet ouvert (l'application Android de la caméra sait faire les deux) ; en mode Wi-Fi, LunaBridge ne fait que
  diffuser.
* Windows 64 bits uniquement ; la caméra virtuelle nécessite Windows 10 2004 ou version ultérieure.
* La **qualité d'image** est lue au **démarrage du service** : la modifier coûte un redémarrage du service
  (quelques secondes sans image). Les chiffres de mise à l'échelle/GPU sont des mesures ffmpeg des
  pipelines candidats, non mesurés à travers le ring ; `vulkan` est implémenté mais non mesuré sur une
  machine NVIDIA.
* Un PC par session de caméra : tant que LunaBridge tourne, l'application du téléphone ne doit pas
  diffuser en même temps.
