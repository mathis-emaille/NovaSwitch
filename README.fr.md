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
  <a href="#compatibilité">Compatibilité</a> ·
  <a href="#compiler">Compiler</a>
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

- Windows 10 ou 11
- SteelSeries GG avec Sonar en mode Streamer
- Un Arctis Nova Pro Wireless, ou un autre casque sans fil SteelSeries (voir [Compatibilité](#compatibilité))

## Installation

Télécharge `NovaSwitch-Setup.exe` depuis la [dernière version](https://github.com/mathis-emaille/NovaSwitch/releases/latest) et lance-le. NovaSwitch se place dans la zone de notification et démarre avec Windows.

## Utilisation

Clique sur l'icône pour ouvrir le panneau. Choisis la sortie quand le casque est allumé et celle quand il est éteint : NovaSwitch s'occupe du reste.

<p align="center"><img src="docs/assets/menu.fr.png" alt="Le panneau NovaSwitch" width="368"></p>

Le panneau suit la langue de Windows, ou celle choisie dans **Langue**.

## Fonctionnement

![Fonctionnement de NovaSwitch, en quatre étapes](docs/assets/how-it-works.fr.svg)

NovaSwitch lit la liaison sans fil du casque dans SteelSeries GG et ne change que la sortie monitoring de Sonar. Détails (en anglais) dans [docs/how-it-works.md](docs/how-it-works.md).

## Compatibilité

| Casque | État |
| --- | --- |
| Arctis Nova Pro Wireless | Testé |
| Arctis Nova Pro Wireless pour Xbox, Nova Pro Omni, Nova Elite | Expérimental |
| Casques avec dongle USB (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Expérimental |
| Arctis Pro Wireless (2017) | Peu probable |

Tu as essayé un autre casque ? Ouvre une issue avec le résultat de `NovaSwitch.exe --check check.txt`.

## Confidentialité

NovaSwitch envoie des statistiques d'utilisation anonymes (identifiant aléatoire, version, langue). Désactive **Statistiques d'utilisation** dans le panneau pour les couper. [Ce qui est envoyé](docs/how-it-works.md#usage-statistics).

## Compiler

`.\install.ps1` avec le SDK .NET 10. Voir [docs/development.md](docs/development.md).

## Avertissement

NovaSwitch n'est pas affilié à SteelSeries. Il utilise des API locales non documentées de SteelSeries GG.
