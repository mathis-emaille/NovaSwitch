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
  一款适用于 SteelSeries 无线耳机的 Windows 托盘小工具。关闭耳机或超出无线范围时，NovaSwitch 会把 Sonar 切换到扬声器；重新打开耳机后，一切都会恢复：输出、麦克风、均衡器和音量。
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">下载</a> ·
  <a href="#功能">功能</a> ·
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

## 功能

- **两个配置。** 耳机连接时应用配置 A，断开时应用配置 B。
- **全面控制 Sonar。** 监听输出、麦克风、每个通道的均衡器配置，以及监听混音和直播混音中每个通道的音量和静音。
- **只改你选的。** 每项设置都是可选的：保持“不更改”时，NovaSwitch 绝不会动它。
- **从 Sonar 复制。** 把 Sonar 调成你喜欢的样子，一键保存到配置中。
- **四种模式。** **自动**跟随耳机；**配置 A** 或 **配置 B** 固定使用其中一个；**暂停**不做任何更改。
- **轻量。** 空闲时几乎不占用 CPU。窗口只在打开时占用内存。

## 系统要求

- Windows 10 或 11
- SteelSeries GG，Sonar 处于 Streamer 模式
- Arctis Nova Pro Wireless 或其他 SteelSeries 无线耳机（见[兼容性](#兼容性)）

## 安装

从[最新版本](https://github.com/mathis-emaille/NovaSwitch/releases/latest)下载 `NovaSwitch-Setup.exe` 并运行。NovaSwitch 会常驻在通知区域并随 Windows 启动。旧版本的设置会保留。

## 使用

### 窗口

<img src="docs/assets/window.zh-CN.png" alt="NovaSwitch 窗口" width="400" align="right">

双击托盘图标，或在面板中选择 **打开 NovaSwitch**。

- **顶部**：耳机状态和模式。
- **配置 A · 耳机已连接** 和 **配置 B · 耳机已断开**：NovaSwitch 在两种情况下分别应用的设置。
- **路由**：监听输出和麦克风。“自动检测”会跟随你的耳机。
- **均衡器**：每个通道一个 Sonar 配置。你自己的配置和收藏排在最前面，并支持搜索。
- **监听混音** 和 **直播混音**：打开某一行，即可把它的音量和静音保存到配置中。
- **从 Sonar 复制** 用 Sonar 的当前状态填充配置。

修改正在使用的配置会立即生效。均衡器和音量在切换配置时应用，所以你仍然可以在 Sonar 中手动调整。

<br clear="right">

### 托盘面板

<img src="docs/assets/menu.zh-CN.png" alt="NovaSwitch 托盘面板" width="300" align="right">

单击托盘图标查看常用功能：当前状态、模式、耳机（如果有多个）以及 **随 Windows 启动**。

NovaSwitch 跟随 Windows 显示语言，也可以在窗口的 **语言** 中选择其他语言。

<br clear="right">

## 工作原理

![NovaSwitch 的工作原理，共四步](docs/assets/how-it-works.zh-CN.svg)

NovaSwitch 从 SteelSeries GG 读取耳机的无线连接状态，并通过 Sonar 的本地 API 应用对应的配置，只发送有变化的部分。详情（英文）见 [docs/how-it-works.md](docs/how-it-works.md)。

## 兼容性

| 耳机 | 状态 |
| --- | --- |
| Arctis Nova Pro Wireless | 已测试 |
| Arctis Nova Pro Wireless for Xbox、Nova Pro Omni、Nova Elite | 实验性 |
| 使用 USB 接收器的耳机（Nova 7、5、4、3 Wireless，Arctis 7+、9） | 实验性 |
| Arctis Pro Wireless（2017） | 不太可能 |

试过其他耳机？请附上 `NovaSwitch.exe --check check.txt` 的输出提交 issue。

## 隐私

NovaSwitch 会发送匿名使用统计（随机 ID、版本、语言）。在窗口中关闭 **使用统计** 即可停止发送。[发送的内容](docs/how-it-works.md#usage-statistics)。

## 构建

使用 .NET 10 SDK 运行 `.\install.ps1`。见 [docs/development.md](docs/development.md)。

## 免责声明

NovaSwitch 与 SteelSeries 无关联。它使用 SteelSeries GG 未公开的本地 API。
