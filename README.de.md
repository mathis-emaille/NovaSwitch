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
  <a href="#so-funktioniert-es">So funktioniert es</a> ·
  <a href="#aus-dem-quellcode-bauen">Bauen</a>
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

- Windows 10 oder 11 (x64)
- SteelSeries GG mit Sonar im Streamer-Modus
- Arctis Nova Pro Wireless oder ein anderes kabelloses SteelSeries-Headset (siehe [Kompatibilität](#kompatibilität))

## Kompatibilität

NovaSwitch liest den Verbindungsstatus, den SteelSeries GG für einen Funksender meldet. GG behandelt eine Basisstation und einen USB-Dongle gleich (ein Sender, gekoppelt mit einem Headset), der Ansatz ist also nicht auf Basisstationen beschränkt. NovaSwitch erkennt das kabellose Headset, das GG meldet, und merkt es sich. Meldet GG mehrere, wähle eines unter **Headset** im Panel. Nur das Arctis Nova Pro Wireless ist getestet; die anderen Modelle sind experimentell.

| Headset | Sender | Status |
| --- | --- | --- |
| Arctis Nova Pro Wireless (PC, PlayStation) | Basisstation | Unterstützt und getestet |
| Arctis Nova Pro Wireless für Xbox (schwarz, weiß) | Basisstation | Experimentell: gleiche Basisstation, automatisch erkannt |
| Arctis Nova Pro Omni | Sender | Experimentell, nicht getestet |
| Arctis Nova Elite | Game Hub | Experimentell, nicht getestet |
| Arctis Nova 7, Nova 5, Nova 4, Nova 3 Wireless, Arctis 7+, Arctis 9 | USB-Dongle | Experimentell, nicht getestet. GG meldet diese Dongles wie Basisstationen |
| Arctis Pro Wireless (2017) | Basisstation | Unwahrscheinlich: GG behandelt es nicht als Paar aus Sender und Headset |

Wenn du eines dieser Headsets hast, sag uns, ob es funktioniert: Führe die [Diagnose](#diagnose) aus und eröffne ein Issue mit dem Ergebnis.

## Installation

Lade `NovaSwitch-Setup.exe` aus der [neuesten Version](https://github.com/mathis-emaille/NovaSwitch/releases/latest) herunter und starte es. NovaSwitch erscheint mit seinem Symbol im Infobereich und startet standardmäßig mit Windows.

## Verwendung

Klicke auf das Symbol, um das NovaSwitch-Panel zu öffnen. Klicke woanders hin oder drücke `Esc`, um es zu schließen. Das Panel folgt der Anzeigesprache von Windows (Englisch, Französisch, Spanisch, Deutsch, Portugiesisch oder Chinesisch, sonst Englisch). Du kannst die Sprache auch unter **Sprache** im Panel wählen.

<p align="center"><img src="docs/assets/menu.de.png" alt="Das NovaSwitch-Panel" width="340"></p>

| Eintrag | Bedeutung |
| --- | --- |
| Headset verbunden | Ausgabe, solange das Headset verbunden ist |
| Headset getrennt | Ausgabe, solange das Headset getrennt ist |
| Automatisch umschalten | Automatisches Umschalten ein- oder ausschalten |
| Sprache | Sprache des Panels. Automatisch folgt Windows |
| Mit Windows starten | NovaSwitch bei der Anmeldung starten. Standardmäßig an |
| Nutzungsstatistiken | Einfache Nutzungsstatistiken senden |
| Updates | Nach Versionen auf GitHub Releases suchen |
| Aktualisieren | Neu mit GG verbinden und die Ausgabeliste neu laden |
| Beenden | Beenden. Das aktuelle Routing bleibt, wie es ist |

Oben im Panel steht der aktuelle Zustand, zum Beispiel `Verbunden → Headset`.

## So funktioniert es

![So funktioniert NovaSwitch, in vier Schritten](docs/assets/how-it-works.de.svg)

1. **GG finden.** NovaSwitch liest `%PROGRAMDATA%\SteelSeries\GG\coreProps.json`, um die lokalen Adressen der GG-Engine und von Sonar zu erhalten. Es akzeptiert nur `127.0.0.1`-Adressen.
2. **Funkverbindung lesen.** Alle 500 ms fragt es die GG-Engine nach `/v1/wirelessDeviceConnectionStatus` und liest `isConnected` für die Nova-Pro-Basisstation. Das ist die Funkverbindung zwischen Headset und Basis, nicht ein USB-Zustand oder ein Windows-Audiogerät.
3. **Wechsel bestätigen.** Ändert sich der Zustand, wartet es 150 ms und liest die Verbindung erneut, damit ein kurzer Aussetzer dein Audio nicht verschiebt.
4. **Sonar-Monitoring umschalten.** Es liest die aktuelle Umleitung des `monitoring`-Streams in Sonar und sendet bei Bedarf ein `PUT` an `/streamRedirections/monitoring/deviceId/{id}` mit der Ausgabe für diesen Zustand. Danach liest es den Wert zur Bestätigung zurück.
5. **Synchron bleiben.** Alle 30 Sekunden lädt es die Ausgabeliste neu und wendet die Regel erneut an, falls etwas anderes die Ausgabe geändert hat. Sind GG oder Sonar nicht erreichbar, versucht es es alle 6 Sekunden erneut.

Nur die Monitoring-Ausgabe ändert sich. Der Streaming-Mix und alle anderen Sonar-Einstellungen bleiben unberührt. Außer Reichweite zu gehen wirkt wie das Ausschalten des Headsets, der Sound kann also auf den Lautsprechern laufen, wenn du weggehst. Schalte **Automatisch umschalten** aus, um eine manuelle Wahl zu behalten.

## Updates

Sobald das Repository öffentlich ist, prüft NovaSwitch GitHub Releases und meldet, wenn eine neue Version verfügbar ist. Wähle **<Version> installieren** unten im Panel, um den Installer herunterzuladen, seinen SHA-256-Hash zu prüfen und ihn zu öffnen.

## Nutzungsstatistiken

Der optionale Nutzungs-Ping sendet den App-Namen, eine dauerhafte zufällige Installations-ID, die App-Version und die Sprache der Oberfläche an den Dienst Apps Stats. Er läuft kurz nach dem Start und danach alle 12 Stunden. Nutzungsstatistiken sind standardmäßig aktiviert. Schalte **Nutzungsstatistiken** im Panel aus, um sie abzuschalten.

## Einstellungen und Deinstallation

Die Einstellungen liegen in `%LOCALAPPDATA%\NovaSwitch\settings.json`.

Deinstalliere NovaSwitch über die installierten Apps von Windows. Um auch die Einstellungen zu entfernen, lösche `%LOCALAPPDATA%\NovaSwitch`.

## Aus dem Quellcode bauen

Mit dem .NET 10 SDK unter Windows in PowerShell ausführen:

```powershell
.\install.ps1
```

Das veröffentlicht die App nach `%LOCALAPPDATA%\Programs\NovaSwitch`, legt eine Verknüpfung im Startmenü an und startet sie. NovaSwitch erkennt die Headset-Ausgabe und sucht nach einer Lautsprecher-Ausgabe. Beide Ausgaben kannst du im Panel wählen.

Mit installiertem NSIS erzeugt `.\installer\build.ps1` den eigenständigen x64-Installer. GitHub Actions baut ihn bei Pushes und Pull Requests. Ein Tag, das der Version in der Projektdatei entspricht, veröffentlicht ihn in Releases.

| Datei | Aufgabe |
| --- | --- |
| `Program.cs` | Infobereich-Symbol, Abfrage und Umschaltlogik |
| `Flyout.cs` | Panel im Infobereich |
| `Sonar.cs` | Aufrufe der lokalen GG- und Sonar-APIs |
| `Config.cs` | Einstellungsmodell und Speicherung |
| `L10n.cs` | Oberflächentexte in den sechs README-Sprachen |

### Diagnose

Die APIs von GG und Sonar sind intern und können sich mit GG-Updates ändern. So prüfst du, ob sie noch funktionieren:

```powershell
dotnet run -- --check "$PWD\check.txt"
```

Das liest den Verbindungszustand und die Monitoring-Ausgabe und schreibt sie in `check.txt`. Für einen echten Übergang schalte die Quelle stumm, schalte das Headset aus und wieder an und beobachte bei jedem Schritt die persönliche Ausgabe in Sonar.

### README-Grafiken

`docs/assets/header.svg` und `docs/assets/how-it-works.svg` sind animierte SVGs, erzeugt von `docs/assets/build-headers.py`, mit je einem `header.<sprache>.svg` und `how-it-works.<sprache>.svg` pro übersetzter README. Bearbeite das Skript und führe es erneut aus, nie die SVGs von Hand.

Das Logo stammt aus `docs/assets/build-logo.py` (benötigt Pillow). Es schreibt `docs/assets/logo.svg`, `docs/assets/logo.png` und `Nova.ico`, das Symbol der App, des Infobereichs und des Installers. Führe es zuerst aus, da der Header das Logo einbettet:

```powershell
pip install Pillow
python docs/assets/build-logo.py
python docs/assets/build-headers.py
```

`docs/assets/menu.png` rendert die App selbst mit Beispielinhalt: `NovaSwitch.exe --preview docs\assets\menu.png en`, und `menu.<sprache>.png` für jede Sprache, zum Beispiel `NovaSwitch.exe --preview docs\assets\menu.de.png de`.

## Hinweis

NovaSwitch steht in keiner Verbindung zu SteelSeries. Es nutzt nicht dokumentierte lokale APIs von SteelSeries GG.
