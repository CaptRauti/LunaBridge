# LunaBridge sur le Stream Deck

[Deutsch](README.de.md) | [English](README.md) | [Español](README.es.md) | [**Français**](README.fr.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md)

Sept touches pour le client LunaBridge : enregistrement, suivi profond, patrouille, sauvegarde du
replay, les six préréglages PTZ, une touche d'état et une qui ramène la fenêtre du client au premier
plan. Tout passe par le point de commande local du client, `http://127.0.0.1:17823` — pas de cloud,
pas de compte, pas de second programme.

> Projet indépendant. Ni affilié à Elgato ou Insta360 (Arashi Vision Inc.), ni approuvé, ni soutenu
> par eux. Les noms sont des marques de leurs titulaires et ne servent ici qu'à l'identification.

## Ce qu'il faut

- Windows 10 ou 11, 64 bits.
- **Logiciel Stream Deck 6.5 ou plus récent** d'Elgato, avec un deck connecté.
- LunaBridge installé **et en cours d'exécution** sur le même PC — c'est avec le client que ce plugin
  parle. La caméra n'a pas d'importance ici, le client si.

## Installation

1. Téléchargez `com.lunabridge.control.streamDeckPlugin` depuis la
   [page des versions](https://github.com/CaptRauti/LunaBridge/releases).
2. **Double-cliquez sur le fichier.** Stream Deck propose d'installer le plugin — confirmez.
3. La catégorie **LunaBridge** apparaît dans la liste des actions, à droite. Faites glisser les
   touches voulues sur le deck.

Voilà toute l'installation : pas d'installateur séparé, pas de droits d'administrateur, le fichier
s'installe lui-même. **Il n'est pas signé**, SmartScreen de Windows avertira donc une fois —
*Informations complémentaires* → *Exécuter quand même* est la réponse attendue.

Si vous copiez le dossier à la main, **quittez complètement Stream Deck et relancez-le** :
l'application ne lit le dossier des plugins qu'au démarrage.

## Les sept touches

Les libellés dans l'application sont en allemand ; ce tableau dit ce que fait chacun.

| Touche dans l'app | Un appui fait | État |
| --- | --- | --- |
| **Aufnahme** (enregistrement) | démarrer / arrêter l'enregistrement sur la caméra | rouge tant que la caméra enregistre |
| **Tracking** | suivi profond activé / désactivé | bleu tant que le suivi tourne |
| **Pendelfahrt** (patrouille) | patrouille entre les deux positions enregistrées, activée / désactivée | jaune tant qu'elle tourne |
| **Replay speichern** | écrire les dernières secondes de la mémoire du service dans un clip | clignote 2 s |
| **Preset** | aller au préréglage N | — (N se règle dans les réglages) |
| **Status** | affichage seul ; un appui rafraîchit aussitôt | titre `86% REC TRK` ; visuel d'avertissement sous 15 % de batterie ou tant que la caméra n'est pas connectée |
| **LunaBridge öffnen** | ramener la fenêtre du client au premier plan ; démarre le client s'il ne tourne pas | — (chemin dans les réglages) |

L'état et les titres viennent du client en cours d'exécution : le plugin interroge le point de
commande juste après chaque appui, puis une fois par seconde tant qu'une touche est visible. Si le
client est injoignable, la touche d'état devient grise et les titres gardent leur dernière valeur.

Un appui sur une touche dans l'application ouvre son **inspecteur de propriétés** à droite : on y
trouve **Endpoint** (par défaut `http://127.0.0.1:17823`) et **Client path** (un réglage pour toutes
les touches), plus le numéro de préréglage pour la touche de préréglage.

## Réglages

- **Endpoint** — à changer seulement si le client écoute ailleurs. Sans barre oblique finale.
- **Client path** — la touche *LunaBridge öffnen* n'en a besoin que si le client est installé à un
  endroit inhabituel.

Sans chemin de client réglé, le plugin cherche
`%ProgramData%\LunaBridge\client\LunaBridge.Client.exe` (là où l'installateur de LunaBridge le place),
puis `%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. S'il ne trouve rien, la touche affiche
**`Pfad fehlt`** au lieu de ne rien faire en silence.

## Quand quelque chose ne marche pas

| Ce que vous voyez | Cause et remède |
| --- | --- |
| la touche d'état affiche **offline** | le client ne tourne pas, ou le point de commande est faux. Lancez LunaBridge, appuyez de nouveau. |
| la catégorie **LunaBridge** est absente | Stream Deck n'a pas lu le dossier des plugins. Quittez complètement Stream Deck et relancez-le. |
| une touche affiche `Pfad fehlt` | aucun chemin de client réglé et aucun trouvé. Réglez-le dans l'inspecteur de propriétés. |
| les touches réagissent mais la caméra ne fait rien | le client tourne mais n'est pas connecté à la caméra. Regardez le client LunaBridge, pas le deck. |
| une touche de préréglage ne fait rien | aucun numéro de préréglage réglé, ou ce préréglage est vide sur la caméra. |

## Désinstallation

Retirez le plugin dans la liste des plugins de Stream Deck, ou — Stream Deck fermé — supprimez le
dossier `%APPDATA%\Elgato\StreamDeck\Plugins\com.lunabridge.control.sdPlugin`.

## Bon à savoir

- Les libellés des touches sont actuellement **en allemand** dans toutes les langues, car le plugin
  livre des libellés allemands ; le tableau ci-dessus les traduit. Des libellés localisés sont une
  suite, pas une promesse.
- Construire, tester et publier le plugin : [DEVELOPMENT.md](DEVELOPMENT.md) (en allemand).

## Licence

Apache-2.0, comme LunaBridge lui-même — voir [LICENSE](../../LICENSE).