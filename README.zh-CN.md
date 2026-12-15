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
  <a href="#工作原理">工作原理</a> ·
  <a href="#从源码构建">构建</a>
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

- Windows 10 或 11（x64）
- SteelSeries GG，且 Sonar 运行在 Streamer 模式
- Arctis Nova Pro Wireless 或其他 SteelSeries 无线耳机（见[兼容性](#兼容性)）

## 兼容性

NovaSwitch 读取 SteelSeries GG 为无线发射器报告的连接状态。GG 对基站和 USB 接收器的处理方式相同（一个发射器与一副耳机配对），因此这一方法并不局限于基站。NovaSwitch 会自动检测 GG 报告的无线耳机并记住它。如果 GG 报告了多副耳机，请在面板的 **耳机** 中选择。目前只测试过 Arctis Nova Pro Wireless，其他型号均为实验性支持。

| 耳机 | 发射器 | 状态 |
| --- | --- | --- |
| Arctis Nova Pro Wireless（PC、PlayStation） | 基站 | 已支持并测试 |
| Arctis Nova Pro Wireless for Xbox（黑色、白色） | 基站 | 实验性：基站相同，可自动检测 |
| Arctis Nova Pro Omni | 发射器 | 实验性，未测试 |
| Arctis Nova Elite | Game Hub | 实验性，未测试 |
| Arctis Nova 7、Nova 5、Nova 4、Nova 3 Wireless、Arctis 7+、Arctis 9 | USB 接收器 | 实验性，未测试。GG 报告这些接收器的方式与基站相同 |
| Arctis Pro Wireless（2017） | 基站 | 可能性低：GG 不把它当作发射器与耳机的组合来处理 |

如果你有上述耳机，欢迎告诉我们是否可用：运行[诊断](#诊断)，并附上结果提交 issue。

## 安装

从[最新版本](https://github.com/mathis-emaille/NovaSwitch/releases/latest)下载 `NovaSwitch-Setup.exe` 并运行。NovaSwitch 会带着自己的图标出现在通知区域，并默认随 Windows 启动。

## 使用

点击托盘图标打开 NovaSwitch 面板。点击其他任意位置或按 `Esc` 关闭。面板默认跟随 Windows 显示语言（英语、法语、西班牙语、德语、葡萄牙语或中文，其他语言显示为英语）。也可以在面板的 **语言** 中选择语言。

<p align="center"><img src="docs/assets/menu.zh-CN.png" alt="NovaSwitch 托盘面板" width="340"></p>

| 项目 | 含义 |
| --- | --- |
| 耳机已连接 | 耳机连接时使用的输出 |
| 耳机已断开 | 耳机断开时使用的输出 |
| 自动切换 | 开启或关闭自动切换 |
| 语言 | 面板语言，“自动”跟随 Windows |
| 随 Windows 启动 | 登录时启动 NovaSwitch，默认开启 |
| 使用统计 | 发送基本使用统计 |
| 检查更新 | 在 GitHub Releases 检查新版本 |
| 刷新 | 重新连接 GG 并重新加载输出列表 |
| 退出 | 退出，当前路由保持不变 |

面板顶部显示当前状态，例如 `已连接 → Headset`。

## 工作原理

![NovaSwitch 工作原理，共四步](docs/assets/how-it-works.zh-CN.svg)

1. **查找 GG。** NovaSwitch 读取 `%PROGRAMDATA%\SteelSeries\GG\coreProps.json`，获取 GG 引擎和 Sonar 的本地地址。它只接受 `127.0.0.1` 地址。
2. **读取无线连接。** 每 500 ms 向 GG 引擎请求 `/v1/wirelessDeviceConnectionStatus`，并读取 Nova Pro 基站的 `isConnected`。这是耳机与基站之间的无线连接，而不是 USB 状态或 Windows 音频设备状态。
3. **确认变化。** 状态改变时，等待 150 ms 后再次读取，避免短暂掉线导致音频被切走。
4. **切换 Sonar 监听。** 读取 Sonar 中 `monitoring` 流当前的重定向，如有需要，向 `/streamRedirections/monitoring/deviceId/{id}` 发送 `PUT`，指定该状态对应的输出，然后回读确认切换成功。
5. **保持同步。** 每 30 秒重新加载输出列表；如果输出被其他程序更改，则重新应用规则。如果 GG 或 Sonar 无法访问，每 6 秒重试一次。

只有监听输出会改变，直播混音和 Sonar 的其他设置都保持不变。超出范围与关闭耳机效果相同，所以你走开时声音可能会切到扬声器。关闭 **自动切换** 可保留手动选择。

## 更新

仓库公开后，NovaSwitch 会检查 GitHub Releases，并在有新版本时提醒你。点击面板底部的 **安装** 即可下载安装程序、校验其 SHA-256 并打开。

## 使用统计

可选的使用统计会向 Apps Stats 服务发送应用名称、一个持久的随机安装 ID、应用版本和界面语言。它在启动后不久发送一次，之后每 12 小时发送一次。使用统计默认开启。在面板中关闭 **使用统计** 即可停止发送。

## 设置与卸载

设置保存在 `%LOCALAPPDATA%\NovaSwitch\settings.json`。

在 Windows 的“已安装的应用”中卸载 NovaSwitch。如需一并删除设置，请删除 `%LOCALAPPDATA%\NovaSwitch`。

## 从源码构建

在 Windows 上安装 .NET 10 SDK 后，在 PowerShell 中运行：

```powershell
.\install.ps1
```

这会把应用发布到 `%LOCALAPPDATA%\Programs\NovaSwitch`，在开始菜单创建快捷方式并启动它。NovaSwitch 会检测耳机输出并查找扬声器输出，两个输出都可以在面板中选择。

安装 NSIS 后，运行 `.\installer\build.ps1` 生成独立的 x64 安装程序。GitHub Actions 会在每次 push 和 pull request 时构建它。与项目文件版本一致的 tag 会将其发布到 Releases。

| 文件 | 作用 |
| --- | --- |
| `Program.cs` | 托盘图标、轮询和切换逻辑 |
| `Flyout.cs` | 托盘面板 |
| `Sonar.cs` | 调用 GG 和 Sonar 的本地 API |
| `Config.cs` | 设置模型与存储 |
| `L10n.cs` | 六种 README 语言的界面文字 |

### 诊断

GG 和 Sonar 的 API 是内部接口，可能随 GG 更新而变化。检查它们是否仍然可用：

```powershell
dotnet run -- --check "$PWD\check.txt"
```

该命令会读取连接状态和监听输出，并写入 `check.txt`。要测试真实切换，请先静音音源，关闭再打开耳机，并在每一步查看 Sonar 中的个人输出。

### README 图像

`docs/assets/header.svg` 和 `docs/assets/how-it-works.svg` 是由 `docs/assets/build-headers.py` 生成的动画 SVG，每个翻译版 README 各有一份 `header.<语言>.svg` 和 `how-it-works.<语言>.svg`。请修改脚本后重新运行，不要手动编辑 SVG。

Logo 由 `docs/assets/build-logo.py` 生成（需要 Pillow），输出 `docs/assets/logo.svg`、`docs/assets/logo.png` 和 `Nova.ico`，后者是应用、托盘和安装程序的图标。请先运行它，因为页眉中嵌入了 logo：

```powershell
pip install Pillow
python docs/assets/build-logo.py
python docs/assets/build-headers.py
```

`docs/assets/menu.png` 由应用本身用示例内容渲染：`NovaSwitch.exe --preview docs\assets\menu.png en`；每种语言对应 `menu.<语言>.png`，例如 `NovaSwitch.exe --preview docs\assets\menu.zh-CN.png zh-CN`。

## 声明

NovaSwitch 与 SteelSeries 无关。它使用 SteelSeries GG 未公开的本地 API。
