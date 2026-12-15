# How NovaSwitch works

NovaSwitch reads the wireless link state that SteelSeries GG reports for your headset, and moves
the Sonar **monitoring** output (what you hear) between two outputs you choose.

## The loop

1. **Find GG.** NovaSwitch reads `%PROGRAMDATA%\SteelSeries\GG\coreProps.json` to get the local
   addresses of the GG engine and of Sonar. It only accepts `127.0.0.1` endpoints.
2. **Find the headset.** The GG engine's `/v1/wirelessDeviceConnectionStatus` lists every wireless
   transmitter it manages, base station or USB dongle, with `isConnected` (the radio link to the
   headset) and its Windows audio endpoints. NovaSwitch keeps the headset saved in the settings;
   otherwise it prefers an Arctis Nova Pro base station, then a connected headset, then the first
   one, and saves that choice. When GG reports several, the panel shows a **Headset** choice.
3. **Read the radio link.** Every 500 ms it reads `isConnected`. This is the link between the
   headset and its transmitter, not a USB or Windows audio device state.
4. **Confirm the change.** When the state changes, it waits 150 ms and reads the link again, so a
   short dropout does not move your audio.
5. **Switch Sonar monitoring.** It reads the current `monitoring` stream redirection from Sonar
   and, if needed, sends a `PUT` to `/streamRedirections/monitoring/deviceId/{id}` with the output
   chosen for that state, then reads the value back to confirm the switch.
6. **Keep it in sync.** Every 30 seconds it reloads the output list and reapplies the rule if
   something else changed the output. If GG or Sonar is not reachable, it retries every 6 seconds.

Only the monitoring output changes. The streaming mix and every other Sonar setting stay
untouched. Losing range has the same effect as turning the headset off. Turn off **Automatic
switching** to keep a manual choice.

By default the connected output is the headset endpoint GG reports, and the disconnected output
is the first `Speakers (...)` or `Haut-parleurs (...)` device. Both can be changed in the panel.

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

Settings are stored in `%LOCALAPPDATA%\NovaSwitch\settings.json`: the two outputs, the followed
headset, the panel language, automatic switching, usage statistics and the installation ID.
Start with Windows is the `NovaSwitch` value under
`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, set on first launch.

## Diagnostics

GG and Sonar APIs are internal and can change with GG updates. To check that they still work:

```powershell
NovaSwitch.exe --check "$PWD\check.txt"      # or, from source: dotnet run -- --check "$PWD\check.txt"
```

`check.txt` holds the raw wireless device list, the detected headset, the link state, the current
monitoring output and the output list. To test a real transition, mute the source, turn the
headset off and on, and watch the personal output in Sonar at each step.
