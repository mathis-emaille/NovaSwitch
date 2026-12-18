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
  Eine kleine Windows-Tray-App für kabellose SteelSeries-Headsets. Schalte das Headset aus oder geh außer Reichweite, und NovaSwitch schaltet Sonar auf deine Lautsprecher. Schalte es wieder ein, und alles kommt zurück: Ausgabe, Mikrofon, Equalizer und Lautstärken.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Download</a> ·
  <a href="#funktionen">Funktionen</a> ·
  <a href="#verwendung">Verwendung</a> ·
  <a href="#kompatibilität">Kompatibilität</a> ·
  <a href="#kompilieren">Kompilieren</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=version" alt="Neueste Version"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total?label=downloads" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/Plattform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 und 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Projekt%20unterst%C3%BCtzen-00457C?logo=paypal&logoColor=white" alt="Über PayPal unterstützen"></a>
</p>

---

## Funktionen

- **Zwei Profile.** Profil A gilt, wenn das Headset verbunden ist, Profil B, wenn nicht.
- **Volle Kontrolle über Sonar.** Wiedergabe-Ausgabe, Mikrofon, das Equalizer-Profil jedes Kanals sowie Lautstärke und Stummschaltung jedes Kanals, im Wiedergabe-Mix und im Stream-Mix.
- **Nur, was du wählst.** Jede Einstellung ist optional: Bleibt sie auf *Nicht ändern*, rührt NovaSwitch sie nie an.
- **Aus Sonar übernehmen.** Stell Sonar nach deinem Geschmack ein und speichere es mit einem Klick in einem Profil.
- **Vier Modi.** **Auto** folgt dem Headset; **Profil A** oder **Profil B** hält eines fest; **Pause** ändert nichts.
- **Leicht.** Im Leerlauf fast keine CPU-Last. Das Fenster belegt nur Speicher, solange es offen ist.

## Voraussetzungen

- Windows 10 oder 11
- SteelSeries GG mit Sonar im Streamer-Modus
- Ein Arctis Nova Pro Wireless oder ein anderes kabelloses SteelSeries-Headset (siehe [Kompatibilität](#kompatibilität))

## Installation

Lade `NovaSwitch-Setup.exe` aus dem [neuesten Release](https://github.com/mathis-emaille/NovaSwitch/releases/latest) herunter und starte es. NovaSwitch sitzt im Infobereich und startet mit Windows. Deine Einstellungen einer früheren Version bleiben erhalten.

## Verwendung

### Das Fenster

<img src="docs/assets/window.de.png" alt="Das NovaSwitch-Fenster" width="400" align="right">

Doppelklicke auf das Tray-Symbol oder wähle **NovaSwitch öffnen** im Panel.

- **Oben**: der Zustand des Headsets und der Modus.
- **Profil A · Headset verbunden** und **Profil B · Headset getrennt**: was NovaSwitch jeweils anwendet.
- **Routing**: Wiedergabe-Ausgabe und Mikrofon. *Erkannt* folgt deinem Headset.
- **Equalizer**: ein Sonar-Profil pro Kanal. Deine eigenen Profile und Favoriten stehen oben, mit Suche.
- **Wiedergabe-Mix** und **Stream-Mix**: Schalte eine Zeile ein, um ihre Lautstärke und Stummschaltung im Profil zu speichern.
- **Aus Sonar übernehmen** füllt das Profil mit dem aktuellen Zustand von Sonar.

Änderungen am aktiven Profil gelten sofort. Equalizer und Lautstärken werden beim Profilwechsel angewendet, du kannst sie also weiterhin in Sonar von Hand anpassen.

<br clear="right">

### Das Panel

<img src="docs/assets/menu.de.png" alt="Das NovaSwitch-Panel" width="300" align="right">

Klicke auf das Tray-Symbol für das Wichtigste: den aktuellen Zustand, den Modus, das Headset, wenn du mehrere hast, und **Mit Windows starten**.

NovaSwitch folgt der Windows-Sprache oder der unter **Sprache** im Fenster gewählten.

<br clear="right">

## So funktioniert es

![So funktioniert NovaSwitch, in vier Schritten](docs/assets/how-it-works.de.svg)

NovaSwitch liest die Funkverbindung des Headsets aus SteelSeries GG und wendet das passende Profil über die lokale API von Sonar an, wobei nur Abweichungen gesendet werden. Details (auf Englisch) in [docs/how-it-works.md](docs/how-it-works.md).

## Kompatibilität

| Headset | Status |
| --- | --- |
| Arctis Nova Pro Wireless | Getestet |
| Arctis Nova Pro Wireless für Xbox, Nova Pro Omni, Nova Elite | Experimentell |
| Headsets mit USB-Dongle (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimentell |
| Arctis Pro Wireless (2017) | Unwahrscheinlich |

Ein anderes Headset ausprobiert? Eröffne ein Issue mit der Ausgabe von `NovaSwitch.exe --check check.txt`.

## Datenschutz

NovaSwitch sendet anonyme Nutzungsstatistiken (zufällige ID, Version, Sprache). Schalte **Nutzungsstatistiken** im Fenster aus, um sie abzustellen. [Was gesendet wird](docs/how-it-works.md#usage-statistics).

## Kompilieren

`.\install.ps1` mit dem .NET 10 SDK. Siehe [docs/development.md](docs/development.md).

## Hinweis

NovaSwitch steht in keiner Verbindung zu SteelSeries. Es nutzt undokumentierte lokale APIs von SteelSeries GG.
