# How NovaSwitch works

NovaSwitch reads the wireless link state that SteelSeries GG reports for your headset, and applies
one of two **profiles** to Sonar: **A** when the headset is connected, **B** when it is not.

## Profiles

A profile is a list of Sonar settings. Each one is optional: a setting left on **Leave unchanged**
is never touched.

| Setting | Sonar API |
| --- | --- |
| Listening output (what you hear) | `PUT /streamRedirections/monitoring/deviceId/{id}` |
| Microphone | `PUT /streamRedirections/mic/deviceId/{id}` |
| Equalizer preset of each channel (Game, Chat, Media, Aux, Microphone) | `PUT /configs/{id}/select` |
| Volume and mute of the master and each channel, listening mix and stream mix | `PUT /volumeSettings/streamer/{mix}/{channel}/volume/{0-1}` and `.../isMuted/{bool}` |

The output and microphone can be a fixed device or "detected": the headset endpoint GG reports, or
for the output the first `Speakers (...)` or `Haut-parleurs (...)` device. **Copy from Sonar** fills
the profile with the current Sonar state.

On a fresh install, A routes to the headset and B to the speakers. Settings from 1.1 and earlier
(the two outputs, automatic switching) are converted to profiles on first launch.

## Mode

- **Auto** follows the headset.
- **Profile A** or **Profile B** holds one profile, whatever the headset does.
- **Pause** changes nothing.

The mode is in the tray panel and at the top of the window.

## The loop

1. **Find GG.** NovaSwitch reads `%PROGRAMDATA%\SteelSeries\GG\coreProps.json` to get the local
   addresses of the GG engine and of Sonar. It only accepts `127.0.0.1` endpoints.
2. **Find the headset.** The GG engine's `/v1/wirelessDeviceConnectionStatus` lists every wireless
   transmitter it manages, base station or USB dongle, with `isConnected` (the radio link to the
   headset) and its Windows audio endpoints. NovaSwitch keeps the headset saved in the settings;
   otherwise it prefers an Arctis Nova Pro base station, then a connected headset, then the first
   one, and saves that choice. When GG reports several, the panel shows a **Headset** choice.
3. **Read the radio link.** In Auto mode, every 500 ms; otherwise every 2 seconds, only to show it.
4. **Confirm the change.** When the state changes, it waits 150 ms and reads the link again, so a
   short dropout does not change anything.
5. **Apply the profile.** It reads the current Sonar state and sends only what differs. Outputs are
   read back to confirm the switch. All devices are resolved first, so a missing one changes
   nothing.
6. **Keep it in sync.** Every 30 seconds it puts the output and microphone of the active profile
   back if something else changed them. Equalizer presets and volumes are applied on a switch or
   when you edit the active profile, not every 30 seconds, so you can still adjust them by hand in
   Sonar. If GG or Sonar is not reachable, it retries every 6 seconds.

Editing the active profile applies it at once. The window opens from the panel, or by
double-clicking the tray icon.

## Footprint

NovaSwitch is meant to be forgotten. The window and the panel are drawn by hand without child
controls; the window exists only while it is open and its memory is given back to Windows when it
closes. The Sonar preset list (hundreds of game presets) is read only while the window is open, and
only names are kept. The runtime runs without a background GC thread or PGO instrumentation, and the
installer does not compress the executable, which would otherwise be unpacked in memory at launch.

## Compatibility

GG models every wireless headset as a transmitter (`..._tx`: base station or dongle) paired with
the headset (`..._rx`), and reports both kinds of transmitter through the same endpoint. That is
why dongle headsets may work too. Only the Arctis Nova Pro Wireless has been tested.

To check a headset, run the diagnostics below: the first line of `check.txt` is the raw device
list from GG, and the second one says which headset NovaSwitch detected.

## Updates

NovaSwitch checks GitHub Releases shortly after launch and every 12 hours. **Install** in the
panel downloads `NovaSwitch-Setup.exe`, checks its SHA-256 digest against the one GitHub publishes
for the asset, and opens it.

## Usage statistics

When **Usage statistics** is on (the default), NovaSwitch sends the app name, a persistent random
installation ID, the app version and the Windows UI language to the Apps Stats service, shortly
after launch and every 12 hours. Nothing else is sent.

## Settings

Settings are stored in `%LOCALAPPDATA%\NovaSwitch\settings.json`: the mode, the two profiles,
the followed headset, the language, usage statistics and the installation ID.
Start with Windows is the `NovaSwitch` value under
`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, set on first launch.

## Diagnostics

GG and Sonar APIs are internal and can change with GG updates. To check that they still work:

```powershell
NovaSwitch.exe --check "$PWD\check.txt"      # or, from source: dotnet run -- --check "$PWD\check.txt"
```

`check.txt` holds the raw wireless device list, the detected headset, the link state, the current
monitoring output and microphone, and the output and microphone lists. To test a real transition,
mute the source, turn the headset off and on, and watch the personal output in Sonar at each step.

To see the window with your own GG and Sonar state, without changing anything:

```powershell
NovaSwitch.exe --window-preview "$PWD\window.png" en live   # profile A shows the current Sonar state
```
