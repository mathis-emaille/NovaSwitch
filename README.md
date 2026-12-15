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

## Requirements

- Windows 10 or 11
- SteelSeries GG with Sonar in Streamer mode
- An Arctis Nova Pro Wireless, or another SteelSeries wireless headset (see [Compatibility](#compatibility))

## Install

Download `NovaSwitch-Setup.exe` from the [latest release](https://github.com/mathis-emaille/NovaSwitch/releases/latest) and run it. NovaSwitch lives in the notification area and starts with Windows.

## Use

Click the tray icon to open the panel. Pick the output for when the headset is on and the one for when it is off; NovaSwitch does the rest.

<p align="center"><img src="docs/assets/menu.png" alt="The NovaSwitch panel" width="368"></p>

The panel follows the Windows language, or the one you pick under **Language**.

## How it works

![How NovaSwitch works, in four steps](docs/assets/how-it-works.svg)

NovaSwitch reads the headset's wireless link from SteelSeries GG and only moves the Sonar monitoring output. Details in [docs/how-it-works.md](docs/how-it-works.md).

## Compatibility

| Headset | Status |
| --- | --- |
| Arctis Nova Pro Wireless | Tested |
| Arctis Nova Pro Wireless for Xbox, Nova Pro Omni, Nova Elite | Experimental |
| Headsets with a USB dongle (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimental |
| Arctis Pro Wireless (2017) | Unlikely |

Tried another headset? Open an issue with the output of `NovaSwitch.exe --check check.txt`.

## Privacy

NovaSwitch sends anonymous usage statistics (random ID, version, language). Turn off **Usage statistics** in the panel to opt out. [What is sent](docs/how-it-works.md#usage-statistics).

## Build

`.\install.ps1` with the .NET 10 SDK. See [docs/development.md](docs/development.md).

## Disclaimer

NovaSwitch is not affiliated with SteelSeries. It uses undocumented local APIs of SteelSeries GG.
