<p align="center">
  <img src="docs/assets/header.zh-CN.svg" alt="NovaSwitch：Sonar 音频跟随你的 Arctis Nova Pro 耳机，耳机关闭时切换到扬声器" width="100%">
</p>

<h1 align="center">NovaSwitch</h1>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.pt-BR.md">Português</a> ·
  <b>简体中文</b>
</p>

<p align="center">
  <b>声音跟着耳机走。</b><br>
  一款适用于 SteelSeries Arctis Nova Pro Wireless 的 Windows 托盘小工具。耳机关闭或超出无线范围时，
  它会把 Sonar 的监听（monitoring）输出切换到扬声器；耳机重新连接后，再把声音切回耳机。
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">下载</a> ·
  <a href="#使用">使用</a> ·
  <a href="#兼容性">兼容性</a> ·
  <a href="#构建">构建</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=%E7%89%88%E6%9C%AC" alt="最新版本"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total?label=%E4%B8%8B%E8%BD%BD" alt="下载量"></a>
  <img src="https://img.shields.io/badge/%E5%B9%B3%E5%8F%B0-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 和 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-%E6%94%AF%E6%8C%81%E6%9C%AC%E9%A1%B9%E7%9B%AE-00457C?logo=paypal&logoColor=white" alt="通过 PayPal 支持"></a>
</p>

---

## 系统要求

- Windows 10 或 11
- SteelSeries GG，且 Sonar 运行在 Streamer 模式
- Arctis Nova Pro Wireless 或其他 SteelSeries 无线耳机（见[兼容性](#兼容性)）

## 安装

从[最新版本](https://github.com/mathis-emaille/NovaSwitch/releases/latest)下载 `NovaSwitch-Setup.exe` 并运行。NovaSwitch 常驻通知区域，并随 Windows 启动。

## 使用

点击托盘图标打开面板。分别选择耳机开启和关闭时使用的输出，其余交给 NovaSwitch。

<p align="center"><img src="docs/assets/menu.zh-CN.png" alt="NovaSwitch 面板" width="368"></p>

面板跟随 Windows 语言，也可以在 **语言** 中选择。

## 工作原理

![NovaSwitch 工作原理，共四步](docs/assets/how-it-works.zh-CN.svg)

NovaSwitch 从 SteelSeries GG 读取耳机的无线连接状态，只切换 Sonar 的监听输出。详情（英文）见 [docs/how-it-works.md](docs/how-it-works.md)。

## 兼容性

| 耳机 | 状态 |
| --- | --- |
| Arctis Nova Pro Wireless | 已测试 |
| Arctis Nova Pro Wireless for Xbox、Nova Pro Omni、Nova Elite | 实验性 |
| 使用 USB 接收器的耳机（Nova 7、5、4、3 Wireless，Arctis 7+、9） | 实验性 |
| Arctis Pro Wireless（2017） | 可能性低 |

试过其他耳机？请附上 `NovaSwitch.exe --check check.txt` 的结果提交 issue。

## 隐私

NovaSwitch 会发送匿名使用统计（随机 ID、版本、语言）。在面板中关闭 **使用统计** 即可停止。[发送的内容](docs/how-it-works.md#usage-statistics)。

## 构建

使用 .NET 10 SDK 运行 `.\install.ps1`。详见 [docs/development.md](docs/development.md)。

## 声明

NovaSwitch 与 SteelSeries 无关。它使用 SteelSeries GG 未公开的本地 API。
