<p align="center">
  <img src="docs/assets/header.svg" alt="NovaSwitch: Sonar audio follows your Arctis Nova Pro headset, and moves to your speakers when it turns off" width="100%">
</p>

<h1 align="center">NovaSwitch</h1>

<p align="center">
  <b>English</b> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.pt-BR.md">Português</a> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <b>Your sound follows your headset.</b><br>
  A small Windows tray app for the SteelSeries Arctis Nova Pro Wireless. When the headset turns off
  or leaves radio range, it moves the Sonar monitoring output to your speakers. When the headset
  comes back, it moves the sound back to the headset.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Download</a> ·
  <a href="#use">Use</a> ·
  <a href="#how-it-works">How it works</a> ·
  <a href="#build-from-source">Build</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=release" alt="Latest release"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 and 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Support%20the%20project-00457C?logo=paypal&logoColor=white" alt="Support on PayPal"></a>
</p>

---

## Requirements

- Windows 10 or 11 (x64)
- SteelSeries GG with Sonar running in Streamer mode
- Arctis Nova Pro Wireless, or another SteelSeries wireless headset (see [Compatibility](#compatibility))

## Compatibility

NovaSwitch reads the link state that SteelSeries GG reports for a wireless transmitter. GG treats a base station and a USB dongle the same way (a transmitter paired with a headset), so the approach is not limited to base stations. NovaSwitch detects the wireless headset that GG reports and remembers it. If GG reports several, choose one with **Headset** in the panel. Only the Arctis Nova Pro Wireless has been tested; the other models are experimental.

| Headset | Transmitter | Status |
| --- | --- | --- |
| Arctis Nova Pro Wireless (PC, PlayStation) | Base station | Supported and tested |
| Arctis Nova Pro Wireless for Xbox (black, white) | Base station | Experimental: same base station, detected automatically |
| Arctis Nova Pro Omni | Transmitter | Experimental, not tested |
| Arctis Nova Elite | Game Hub | Experimental, not tested |
| Arctis Nova 7, Nova 5, Nova 4, Nova 3 Wireless, Arctis 7+, Arctis 9 | USB dongle | Experimental, not tested. GG reports these dongles like base stations |
| Arctis Pro Wireless (2017) | Base station | Unlikely: GG does not handle it as a transmitter and headset pair |

If you own one of these headsets, tell us whether it works: run the [diagnostics](#diagnostics) and open an issue with the result.

## Install

Download `NovaSwitch-Setup.exe` from the [latest release](https://github.com/mathis-emaille/NovaSwitch/releases/latest) and run it. NovaSwitch starts in the notification area with the NovaSwitch icon, and starts with Windows by default.

## Use

Click the tray icon to open the NovaSwitch panel. Click anywhere else or press `Esc` to close it. The panel follows the Windows display language (English, French, Spanish, German, Portuguese or Chinese, and English otherwise). You can also pick a language under **Language** in the panel.

<p align="center"><img src="docs/assets/menu.png" alt="The NovaSwitch tray panel" width="340"></p>

| Item | Meaning |
| --- | --- |
| Headset connected | Output to use while the headset is connected |
| Headset disconnected | Output to use while the headset is disconnected |
| Automatic switching | Turn automatic switching on or off |
| Language | Panel language. Automatic follows Windows |
| Start with Windows | Start NovaSwitch when you sign in. On by default |
| Usage statistics | Send basic usage statistics |
| Updates | Check GitHub Releases |
| Refresh | Reconnect to GG and reload the output list |
| Quit | Exit. The current routing stays as it is |

The top of the panel shows the current state, for example `Connected → Headset`.

## How it works

![How NovaSwitch works, in four steps](docs/assets/how-it-works.svg)

1. **Find GG.** NovaSwitch reads `%PROGRAMDATA%\SteelSeries\GG\coreProps.json` to get the local addresses of the GG engine and of Sonar. It only accepts `127.0.0.1` endpoints.
2. **Read the radio link.** Every 500 ms it asks the GG engine for `/v1/wirelessDeviceConnectionStatus` and reads `isConnected` for the Nova Pro base station. This is the radio link between the headset and its base, not a USB or Windows audio device state.
3. **Confirm the change.** When the state changes, it waits 150 ms and reads the link again, so a short dropout does not move your audio.
4. **Switch Sonar monitoring.** It reads the current `monitoring` stream redirection from Sonar and, if needed, sends a `PUT` to `/streamRedirections/monitoring/deviceId/{id}` with the output chosen for that state. It then reads the value back to confirm the switch.
5. **Keep it in sync.** Every 30 seconds it reloads the output list and reapplies the rule if something else changed the output. If GG or Sonar is not reachable, it retries every 6 seconds.

Only the monitoring output changes. The streaming mix and every other Sonar setting stay untouched. Losing range has the same effect as turning the headset off, so sound can play on the speakers when you walk away. Turn off **Automatic switching** to keep a manual choice.

## Updates

Once the repository is public, NovaSwitch checks GitHub Releases for a newer version and tells you when one is available. Select **Install** at the bottom of the panel to download the installer, verify its SHA-256 digest and open it.

## Usage statistics

The optional usage ping sends the app name, a persistent random installation ID, the app version and the UI language to the Apps Stats service. It runs shortly after launch and every 12 hours. Usage statistics are enabled by default. Turn off **Usage statistics** in the panel to opt out.

## Settings and uninstall

Settings are stored in `%LOCALAPPDATA%\NovaSwitch\settings.json`.

Uninstall NovaSwitch from Windows Installed Apps. To remove the saved settings as well, delete `%LOCALAPPDATA%\NovaSwitch`.

## Build from source

With the .NET 10 SDK on Windows, run from PowerShell:

```powershell
.\install.ps1
```

This publishes the app to `%LOCALAPPDATA%\Programs\NovaSwitch`, creates a Start menu shortcut and starts it. NovaSwitch detects the headset playback endpoint and looks for a speakers endpoint. You can pick both outputs from the panel.

With NSIS installed, run `.\installer\build.ps1` for the self-contained x64 installer. GitHub Actions builds it on pushes and pull requests. A tag matching the version in the project file publishes it to Releases.

| File | Role |
| --- | --- |
| `Program.cs` | Tray icon, polling and switching logic |
| `Flyout.cs` | Tray panel |
| `Sonar.cs` | Calls to the local GG and Sonar APIs |
| `Config.cs` | Settings model and storage |
| `L10n.cs` | Interface strings in the six README languages |

### Diagnostics

GG and Sonar APIs are internal and can change with GG updates. To check that they still work:

```powershell
dotnet run -- --check "$PWD\check.txt"
```

This reads the link state and the monitoring output and writes them to `check.txt`. To test a real transition, mute the source, turn the headset off and on, and watch the personal output in Sonar at each step.

### README visuals

`docs/assets/header.svg` and `docs/assets/how-it-works.svg` are animated SVGs generated by `docs/assets/build-headers.py`, with one `header.<lang>.svg` and `how-it-works.<lang>.svg` per translated README. Edit the script and rerun it, never the SVGs by hand.

The logo comes from `docs/assets/build-logo.py` (needs Pillow). It writes `docs/assets/logo.svg`, `docs/assets/logo.png` and `Nova.ico`, which is the app, tray and installer icon. Run it first, since the header embeds the logo:

```powershell
pip install Pillow
python docs/assets/build-logo.py
python docs/assets/build-headers.py
```

`docs/assets/menu.png` is rendered by the app itself, with sample content: `NovaSwitch.exe --preview docs\assets\menu.png en`, and `menu.<lang>.png` for each language, for example `NovaSwitch.exe --preview docs\assets\menu.fr.png fr`.

## Disclaimer

NovaSwitch is not affiliated with SteelSeries. It uses undocumented local APIs of SteelSeries GG.
