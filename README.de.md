<p align="center">
  <img src="docs/assets/header.de.svg" alt="NovaSwitch: Sonar-Audio folgt deinem Arctis Nova Pro Headset und wechselt zu den Lautsprechern, wenn es ausgeht" width="100%">
</p>

<h1 align="center">NovaSwitch</h1>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.es.md">Español</a> ·
  <b>Deutsch</b> ·
  <a href="README.pt-BR.md">Português</a> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <b>Dein Sound folgt deinem Headset.</b><br>
  Eine kleine Windows-App im Infobereich für das SteelSeries Arctis Nova Pro Wireless. Wenn das
  Headset ausgeht oder die Funkreichweite verlässt, legt sie die Sonar-Monitoring-Ausgabe auf deine
  Lautsprecher. Kommt das Headset zurück, holt sie den Sound zurück ins Headset.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Download</a> ·
  <a href="#verwendung">Verwendung</a> ·
  <a href="#kompatibilität">Kompatibilität</a> ·
  <a href="#bauen">Bauen</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=version" alt="Neueste Version"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total?label=downloads" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/Plattform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 und 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Projekt%20unterst%C3%BCtzen-00457C?logo=paypal&logoColor=white" alt="Über PayPal unterstützen"></a>
</p>

---

## Voraussetzungen

- Windows 10 oder 11
- SteelSeries GG mit Sonar im Streamer-Modus
- Ein Arctis Nova Pro Wireless oder ein anderes kabelloses SteelSeries-Headset (siehe [Kompatibilität](#kompatibilität))

## Installation

Lade `NovaSwitch-Setup.exe` aus der [neuesten Version](https://github.com/mathis-emaille/NovaSwitch/releases/latest) herunter und starte es. NovaSwitch sitzt im Infobereich und startet mit Windows.

## Verwendung

Klicke auf das Symbol, um das Panel zu öffnen. Wähle die Ausgabe für eingeschaltetes und für ausgeschaltetes Headset; den Rest erledigt NovaSwitch.

<p align="center"><img src="docs/assets/menu.de.png" alt="Das NovaSwitch-Panel" width="368"></p>

Das Panel folgt der Windows-Sprache oder der unter **Sprache** gewählten.

## So funktioniert es

![So funktioniert NovaSwitch, in vier Schritten](docs/assets/how-it-works.de.svg)

NovaSwitch liest die Funkverbindung des Headsets aus SteelSeries GG und ändert nur die Monitoring-Ausgabe von Sonar. Details (auf Englisch) in [docs/how-it-works.md](docs/how-it-works.md).

## Kompatibilität

| Headset | Status |
| --- | --- |
| Arctis Nova Pro Wireless | Getestet |
| Arctis Nova Pro Wireless für Xbox, Nova Pro Omni, Nova Elite | Experimentell |
| Headsets mit USB-Dongle (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimentell |
| Arctis Pro Wireless (2017) | Unwahrscheinlich |

Ein anderes Headset ausprobiert? Eröffne ein Issue mit der Ausgabe von `NovaSwitch.exe --check check.txt`.

## Datenschutz

NovaSwitch sendet anonyme Nutzungsstatistiken (zufällige ID, Version, Sprache). Schalte **Nutzungsstatistiken** im Panel aus, um sie abzuschalten. [Was gesendet wird](docs/how-it-works.md#usage-statistics).

## Bauen

`.\install.ps1` mit dem .NET 10 SDK. Siehe [docs/development.md](docs/development.md).

## Hinweis

NovaSwitch steht in keiner Verbindung zu SteelSeries. Es nutzt nicht dokumentierte lokale APIs von SteelSeries GG.
