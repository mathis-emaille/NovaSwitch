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
  A small Windows tray app for SteelSeries wireless headsets. Turn the headset off or walk out of range, and NovaSwitch moves Sonar to your speakers. Turn it back on, and everything comes back: output, microphone, equalizer and volumes.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Download</a> ·
  <a href="#features">Features</a> ·
  <a href="#use">Use</a> ·
  <a href="#compatibility">Compatibility</a> ·
  <a href="#build">Build</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=release" alt="Latest release"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 and 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Support%20the%20project-00457C?logo=paypal&logoColor=white" alt="Support on PayPal"></a>
</p>

---

## Features

- **Two profiles.** Profile A is applied when the headset is connected, profile B when it is not.
- **Full Sonar control.** Listening output, microphone, the equalizer preset of each channel, and the volume and mute of each channel, in the listening mix and the stream mix.
- **Only what you choose.** Every setting is optional: left on *Leave unchanged*, NovaSwitch never touches it.
- **Copy from Sonar.** Set Sonar the way you like, then save it into a profile in one click.
- **Four modes.** **Auto** follows the headset; **Profile A** or **Profile B** holds one; **Pause** changes nothing.
- **Light.** Almost no CPU at rest. The window only takes memory while it is open.

## Requirements

- Windows 10 or 11
- SteelSeries GG with Sonar in Streamer mode
- An Arctis Nova Pro Wireless, or another SteelSeries wireless headset (see [Compatibility](#compatibility))

## Install

Download `NovaSwitch-Setup.exe` from the [latest release](https://github.com/mathis-emaille/NovaSwitch/releases/latest) and run it. NovaSwitch lives in the notification area and starts with Windows. Your settings from an earlier version are kept.

## Use

### The window

<img src="docs/assets/window.png" alt="The NovaSwitch window" width="400" align="right">

Double-click the tray icon, or pick **Open NovaSwitch** in the panel.

- **At the top**: the headset state, and the mode.
- **Profile A · Headset connected** and **Profile B · Headset disconnected**: what NovaSwitch applies in each case.
- **Routing**: listening output and microphone. *Detected* follows your headset.
- **Equalizer**: a Sonar preset per channel. Your own and favorite presets come first, with a search box.
- **Listening mix** and **Stream mix**: turn a row on to keep its volume and mute in the profile.
- **Copy from Sonar** fills the profile with the current Sonar state.

Editing the active profile applies it at once. The equalizer and volumes are applied when the profile changes, so you can still adjust them by hand in Sonar.

<br clear="right">

### The tray panel

<img src="docs/assets/menu.png" alt="The NovaSwitch tray panel" width="300" align="right">

Click the tray icon for the essentials: the current state, the mode, the headset if you have several, and **Start with Windows**.

NovaSwitch follows the Windows language, or the one you pick under **Language** in the window.

<br clear="right">

## How it works

![How NovaSwitch works, in four steps](docs/assets/how-it-works.svg)

NovaSwitch reads the headset's wireless link from SteelSeries GG and applies the matching profile through Sonar's local API, sending only what differs. Details in [docs/how-it-works.md](docs/how-it-works.md).

## Compatibility

| Headset | Status |
| --- | --- |
| Arctis Nova Pro Wireless | Tested |
| Arctis Nova Pro Wireless for Xbox, Nova Pro Omni, Nova Elite | Experimental |
| Headsets with a USB dongle (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimental |
| Arctis Pro Wireless (2017) | Unlikely |

Tried another headset? Open an issue with the output of `NovaSwitch.exe --check check.txt`.

## Privacy

NovaSwitch sends anonymous usage statistics (random ID, version, language). Turn off **Usage statistics** in the window to opt out. [What is sent](docs/how-it-works.md#usage-statistics).

## Build

`.\install.ps1` with the .NET 10 SDK. See [docs/development.md](docs/development.md).

## Disclaimer

NovaSwitch is not affiliated with SteelSeries. It uses undocumented local APIs of SteelSeries GG.
