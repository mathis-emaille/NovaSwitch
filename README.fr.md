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
  Une petite application de la zone de notification Windows pour les casques sans fil SteelSeries. Éteins le casque ou sors de sa portée, et NovaSwitch passe Sonar sur tes enceintes. Rallume-le, et tout revient : sortie, micro, égaliseur et volumes.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Télécharger</a> ·
  <a href="#fonctionnalités">Fonctionnalités</a> ·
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

## Fonctionnalités

- **Deux profils.** Le profil A s'applique quand le casque est connecté, le profil B quand il ne l'est pas.
- **Contrôle complet de Sonar.** Sortie d'écoute, micro, profil d'égaliseur de chaque canal, et volume et sourdine de chaque canal, dans le mix d'écoute et le mix du stream.
- **Seulement ce que tu choisis.** Chaque réglage est facultatif : laissé sur *Ne pas modifier*, NovaSwitch n'y touche jamais.
- **Copier depuis Sonar.** Règle Sonar comme tu l'aimes, puis enregistre-le dans un profil en un clic.
- **Quatre modes.** **Auto** suit le casque ; **Profil A** ou **Profil B** en garde un ; **Pause** ne change rien.
- **Léger.** Presque aucun CPU au repos. La fenêtre n'utilise de la mémoire que quand elle est ouverte.

## Prérequis

- Windows 10 ou 11
- SteelSeries GG avec Sonar en mode Streamer
- Un Arctis Nova Pro Wireless, ou un autre casque sans fil SteelSeries (voir [Compatibilité](#compatibilité))

## Installation

Télécharge `NovaSwitch-Setup.exe` depuis la [dernière version](https://github.com/mathis-emaille/NovaSwitch/releases/latest) et lance-le. NovaSwitch se place dans la zone de notification et démarre avec Windows. Tes réglages d'une version précédente sont conservés.

## Utilisation

### La fenêtre

<img src="docs/assets/window.fr.png" alt="La fenêtre NovaSwitch" width="400" align="right">

Double-clique sur l'icône, ou choisis **Ouvrir NovaSwitch** dans le panneau.

- **En haut** : l'état du casque, et le mode.
- **Profil A · Casque connecté** et **Profil B · Casque déconnecté** : ce que NovaSwitch applique dans chaque cas.
- **Routage** : sortie d'écoute et micro. *Détecté* suit ton casque.
- **Égaliseur** : un profil Sonar par canal. Tes profils et tes favoris passent en premier, avec une recherche.
- **Mix d'écoute** et **Mix du stream** : active une ligne pour garder son volume et sa sourdine dans le profil.
- **Copier depuis Sonar** remplit le profil avec l'état actuel de Sonar.

Modifier le profil actif l'applique tout de suite. L'égaliseur et les volumes sont appliqués au changement de profil : tu peux toujours les ajuster à la main dans Sonar.

<br clear="right">

### Le panneau

<img src="docs/assets/menu.fr.png" alt="Le panneau NovaSwitch" width="300" align="right">

Clique sur l'icône pour l'essentiel : l'état actuel, le mode, le casque si tu en as plusieurs, et **Démarrer avec Windows**.

NovaSwitch suit la langue de Windows, ou celle choisie dans **Langue** dans la fenêtre.

<br clear="right">

## Fonctionnement

![Fonctionnement de NovaSwitch, en quatre étapes](docs/assets/how-it-works.fr.svg)

NovaSwitch lit la liaison sans fil du casque dans SteelSeries GG et applique le profil correspondant via l'API locale de Sonar, en n'envoyant que ce qui diffère. Détails (en anglais) dans [docs/how-it-works.md](docs/how-it-works.md).

## Compatibilité

| Casque | État |
| --- | --- |
| Arctis Nova Pro Wireless | Testé |
| Arctis Nova Pro Wireless pour Xbox, Nova Pro Omni, Nova Elite | Expérimental |
| Casques avec dongle USB (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Expérimental |
| Arctis Pro Wireless (2017) | Peu probable |

Tu as essayé un autre casque ? Ouvre une issue avec le résultat de `NovaSwitch.exe --check check.txt`.

## Confidentialité

NovaSwitch envoie des statistiques d'utilisation anonymes (identifiant aléatoire, version, langue). Désactive **Statistiques d'utilisation** dans la fenêtre pour les couper. [Ce qui est envoyé](docs/how-it-works.md#usage-statistics).

## Compiler

`.\install.ps1` avec le SDK .NET 10. Voir [docs/development.md](docs/development.md).

## Avertissement

NovaSwitch n'est pas affilié à SteelSeries. Il utilise des API locales non documentées de SteelSeries GG.
