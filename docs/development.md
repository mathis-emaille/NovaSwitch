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
| `Program.cs` | Entry point, tray icon, polling and switching logic |
| `Flyout.cs` | Tray panel, drawn by hand in the Windows 11 flyout style |
| `Sonar.cs` | Calls to the local GG and Sonar APIs, headset detection |
| `Config.cs` | Settings model and storage |
| `L10n.cs` | Interface strings in the six README languages |
| `OnlineServices.cs` | Update check and usage statistics |
| `installer/` | NSIS installer, in the same six languages |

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
| `docs/assets/menu*.png` | The app itself: `NovaSwitch.exe --preview docs\assets\menu.fr.png fr` |

Run `build-logo.py` before `build-headers.py`, since the header embeds the logo. `--preview`
renders the panel at 2x with sample content, framed like the real window; use `menu.png en` for
English.
