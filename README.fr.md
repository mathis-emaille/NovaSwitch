<p align="center">
  <img src="docs/assets/header.fr.svg" alt="NovaSwitch : le son de Sonar suit ton casque Arctis Nova Pro et passe sur tes enceintes quand il s'éteint" width="100%">
</p>

<h1 align="center">NovaSwitch</h1>

<p align="center">
  <a href="README.md">English</a> ·
  <b>Français</b> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.pt-BR.md">Português</a> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <b>Ton son suit ton casque.</b><br>
  Une petite application de la zone de notification Windows pour le SteelSeries Arctis Nova Pro
  Wireless. Quand le casque s'éteint ou sort de la portée radio, elle bascule la sortie monitoring de
  Sonar sur tes enceintes. Quand le casque revient, elle remet le son dans le casque.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Télécharger</a> ·
  <a href="#utilisation">Utilisation</a> ·
  <a href="#fonctionnement">Fonctionnement</a> ·
  <a href="#compiler-depuis-les-sources">Compiler</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=version" alt="Dernière version"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total?label=t%C3%A9l%C3%A9chargements" alt="Téléchargements"></a>
  <img src="https://img.shields.io/badge/plateforme-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 et 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Soutenir%20le%20projet-00457C?logo=paypal&logoColor=white" alt="Soutenir sur PayPal"></a>
</p>

---

## Prérequis

- Windows 10 ou 11 (x64)
- SteelSeries GG avec Sonar en mode Streamer
- Arctis Nova Pro Wireless, ou un autre casque sans fil SteelSeries (voir [Compatibilité](#compatibilité))

## Compatibilité

NovaSwitch lit l'état de liaison que SteelSeries GG indique pour un émetteur sans fil. GG traite une station de base et un dongle USB de la même façon (un émetteur appairé à un casque) : le principe ne se limite donc pas aux stations de base. NovaSwitch détecte le casque sans fil que GG signale et le retient. Si GG en signale plusieurs, choisis-le avec **Casque** dans le panneau. Seul l'Arctis Nova Pro Wireless a été testé : les autres modèles sont expérimentaux.

| Casque | Émetteur | État |
| --- | --- | --- |
| Arctis Nova Pro Wireless (PC, PlayStation) | Station de base | Pris en charge et testé |
| Arctis Nova Pro Wireless pour Xbox (noir, blanc) | Station de base | Expérimental : même station de base, détecté automatiquement |
| Arctis Nova Pro Omni | Émetteur | Expérimental, non testé |
| Arctis Nova Elite | Game Hub | Expérimental, non testé |
| Arctis Nova 7, Nova 5, Nova 4, Nova 3 Wireless, Arctis 7+, Arctis 9 | Dongle USB | Expérimental, non testé. GG présente ces dongles comme des stations de base |
| Arctis Pro Wireless (2017) | Station de base | Peu probable : GG ne le gère pas comme une paire émetteur et casque |

Si tu as l'un de ces casques, dis-nous s'il fonctionne : lance le [diagnostic](#diagnostic) et ouvre une issue avec le résultat.

## Installation

Télécharge `NovaSwitch-Setup.exe` depuis la [dernière version](https://github.com/mathis-emaille/NovaSwitch/releases/latest) et lance-le. NovaSwitch démarre dans la zone de notification avec son icône, et se lance avec Windows par défaut.

## Utilisation

Clique sur l'icône pour ouvrir le panneau NovaSwitch. Clique ailleurs ou appuie sur `Échap` pour le fermer. Le panneau suit la langue d'affichage de Windows (anglais, français, espagnol, allemand, portugais ou chinois, et anglais sinon). Tu peux aussi choisir une langue dans **Langue** dans le panneau.

<p align="center"><img src="docs/assets/menu.fr.png" alt="Le panneau NovaSwitch" width="340"></p>

| Élément | Rôle |
| --- | --- |
| Casque connecté | Sortie à utiliser quand le casque est connecté |
| Casque déconnecté | Sortie à utiliser quand le casque est déconnecté |
| Bascule automatique | Active ou coupe la bascule automatique |
| Langue | Langue du panneau. Automatique suit Windows |
| Démarrer avec Windows | Lance NovaSwitch à l'ouverture de session. Activé par défaut |
| Statistiques d’utilisation | Envoie des statistiques d'utilisation de base |
| Mises à jour | Vérifie les versions sur GitHub Releases |
| Actualiser | Se reconnecte à GG et recharge la liste des sorties |
| Quitter | Ferme l'application. Le routage actuel reste tel quel |

Le haut du panneau affiche l'état actuel, par exemple `Connecté → Headset`.

## Fonctionnement

![Fonctionnement de NovaSwitch, en quatre étapes](docs/assets/how-it-works.fr.svg)

1. **Trouver GG.** NovaSwitch lit `%PROGRAMDATA%\SteelSeries\GG\coreProps.json` pour obtenir les adresses locales du moteur GG et de Sonar. Il n'accepte que des adresses `127.0.0.1`.
2. **Lire la liaison radio.** Toutes les 500 ms, il demande `/v1/wirelessDeviceConnectionStatus` au moteur GG et lit `isConnected` pour la station de base Nova Pro. C'est la liaison radio entre le casque et sa base, pas l'état USB ou d'un périphérique audio Windows.
3. **Confirmer le changement.** Quand l'état change, il attend 150 ms et relit la liaison, pour qu'une courte coupure ne déplace pas ton son.
4. **Basculer le monitoring de Sonar.** Il lit la redirection actuelle du flux `monitoring` dans Sonar et, si besoin, envoie un `PUT` à `/streamRedirections/monitoring/deviceId/{id}` avec la sortie choisie pour cet état. Il relit ensuite la valeur pour confirmer la bascule.
5. **Rester synchronisé.** Toutes les 30 secondes, il recharge la liste des sorties et réapplique la règle si quelque chose d'autre a changé la sortie. Si GG ou Sonar ne répond pas, il réessaie toutes les 6 secondes.

Seule la sortie monitoring change. Le mix de streaming et tous les autres réglages de Sonar restent intacts. Sortir de la portée a le même effet qu'éteindre le casque : le son peut donc passer sur les enceintes quand tu t'éloignes. Désactive **Bascule automatique** pour garder un choix manuel.

## Mises à jour

Une fois le dépôt public, NovaSwitch vérifie GitHub Releases et te prévient quand une nouvelle version est disponible. Choisis **Installer** en bas du panneau pour télécharger l'installeur, vérifier son empreinte SHA-256 et l'ouvrir.

## Statistiques d'utilisation

Le ping d'utilisation, facultatif, envoie au service Apps Stats le nom de l'application, un identifiant d'installation aléatoire et persistant, la version de l'application et la langue de l'interface. Il part peu après le lancement puis toutes les 12 heures. Les statistiques sont activées par défaut. Désactive **Statistiques d’utilisation** dans le panneau pour les couper.

## Réglages et désinstallation

Les réglages sont enregistrés dans `%LOCALAPPDATA%\NovaSwitch\settings.json`.

Désinstalle NovaSwitch depuis les Applications installées de Windows. Pour supprimer aussi les réglages, supprime `%LOCALAPPDATA%\NovaSwitch`.

## Compiler depuis les sources

Avec le SDK .NET 10 sous Windows, lance depuis PowerShell :

```powershell
.\install.ps1
```

Cela publie l'application dans `%LOCALAPPDATA%\Programs\NovaSwitch`, crée un raccourci dans le menu Démarrer et la lance. NovaSwitch détecte la sortie du casque et cherche une sortie enceintes. Tu peux choisir les deux sorties depuis le panneau.

Avec NSIS installé, lance `.\installer\build.ps1` pour obtenir l'installeur x64 autonome. GitHub Actions le compile à chaque push et pull request. Un tag correspondant à la version du fichier projet le publie dans Releases.

| Fichier | Rôle |
| --- | --- |
| `Program.cs` | Icône de notification, interrogation et logique de bascule |
| `Flyout.cs` | Panneau de la zone de notification |
| `Sonar.cs` | Appels aux API locales de GG et Sonar |
| `Config.cs` | Modèle et stockage des réglages |
| `L10n.cs` | Textes de l'interface dans les six langues du README |

### Diagnostic

Les API de GG et Sonar sont internes et peuvent changer avec les mises à jour de GG. Pour vérifier qu'elles fonctionnent toujours :

```powershell
dotnet run -- --check "$PWD\check.txt"
```

Cela lit l'état de la liaison et la sortie monitoring, puis les écrit dans `check.txt`. Pour tester une vraie transition, coupe la source, éteins puis rallume le casque, et regarde la sortie personnelle dans Sonar à chaque étape.

### Visuels du README

`docs/assets/header.svg` et `docs/assets/how-it-works.svg` sont des SVG animés générés par `docs/assets/build-headers.py`, avec un `header.<langue>.svg` et un `how-it-works.<langue>.svg` par README traduit. Modifie le script et relance-le, jamais les SVG à la main.

Le logo vient de `docs/assets/build-logo.py` (nécessite Pillow). Il écrit `docs/assets/logo.svg`, `docs/assets/logo.png` et `Nova.ico`, l'icône de l'application, de la zone de notification et de l'installeur. Lance-le en premier, car l'en-tête intègre le logo :

```powershell
pip install Pillow
python docs/assets/build-logo.py
python docs/assets/build-headers.py
```

`docs/assets/menu.png` est rendu par l'application elle-même, avec du contenu d'exemple : `NovaSwitch.exe --preview docs\assets\menu.png en`, et `menu.<langue>.png` pour chaque langue, par exemple `NovaSwitch.exe --preview docs\assets\menu.fr.png fr`.

## Avertissement

NovaSwitch n'est pas affilié à SteelSeries. Il utilise des API locales non documentées de SteelSeries GG.
