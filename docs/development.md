# Development

## Build and run

With the .NET 10 SDK on Windows, from PowerShell:

```powershell
.\install.ps1
```

This publishes the app to `%LOCALAPPDATA%\Programs\NovaSwitch`, creates a Start menu shortcut and
starts it.

With NSIS installed, `.\installer\build.ps1` builds the self-contained x64 installer. GitHub
Actions builds it on pushes and pull requests. A tag matching the version in `NovaSwitch.csproj`
publishes it to Releases.

## Code

| File | Role |
| --- | --- |
| `Program.cs` | Entry point and command-line tools (`--check`, `--preview`, `--window-preview`) |
| `Switcher.cs` | The engine: follows the headset and applies profiles. No user interface |
| `Profile.cs` | Modes, profile slots and the keys of a profile's settings |
| `Config.cs` | Settings model, storage and migration from older versions |
| `Sonar.cs` | Calls to the local GG and Sonar APIs, headset detection |
| `Tray.cs` | Tray icon, quick panel, window lifetime, updates and usage statistics |
| `Flyout.cs` | Quick panel, drawn by hand in the Windows 11 flyout style |
| `Window.cs` | Main window: headset state, mode, and the two profiles in full |
| `Picker.cs` | Drop-down list with search, used by the window |
| `Ui.cs` | Palette, fonts and drawing helpers shared by the panel and the window |
| `Startup.cs` | Start with Windows (the Run registry key) |
| `Preview.cs` | Sample data and renderings for the README pictures |
| `L10n.cs` | Interface strings in the six README languages |
| `OnlineServices.cs` | Update check and usage statistics |
| `installer/` | NSIS installer, in the same six languages |

The engine and the interface only meet through `Switcher`: it exposes its state and raises
`Changed`, and the tray and the window redraw from it. Every window is drawn by hand, without child
controls, so it stays light; see [Footprint](how-it-works.md#footprint).

See [how-it-works.md](how-it-works.md) for the runtime behaviour.

## Translations

The app, the installer and the READMEs share six languages: English, French, Spanish, German,
Portuguese (Brazil) and Simplified Chinese. To change a string, edit `L10n.cs` (one record per
language). The README visuals have their own strings in `docs/assets/build-headers.py`.

## README visuals

All visuals are generated; edit the scripts, never the outputs.

| Output | Made by |
| --- | --- |
| `Nova.ico`, `docs/assets/logo.svg`, `logo.png` | `python docs/assets/build-logo.py` (needs Pillow) |
| `docs/assets/header*.svg`, `how-it-works*.svg` | `python docs/assets/build-headers.py`, one per language |
| `docs/assets/menu*.png`, `window*.png` | `.\docs\assets\build-screenshots.ps1`, from the app itself |

Run `build-logo.py` before `build-headers.py`, since the header embeds the logo.
`build-screenshots.ps1` renders the panel (`--preview`) and the window (`--window-preview`) at 2x
with sample data only, framed like the real windows. `--window-preview window.png fr live` renders
the window from your own GG and Sonar state instead, read only, to check a change.
