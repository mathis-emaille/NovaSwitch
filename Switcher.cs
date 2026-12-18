/// <summary>What the switcher is doing, as shown by the tray icon and the window.</summary>
enum State { Connecting, Paused, ProfileA, ProfileB, Error }

/// <summary>
/// The engine: follows the headset's radio link through GG and applies the matching profile to
/// Sonar. It has no user interface; the tray and the window read its state and listen to
/// <see cref="Changed"/>.
/// </summary>
sealed class Switcher : IDisposable
{
    const int PollMs = 500;      // following the headset: react within a second
    const int HoldPollMs = 2000; // a profile is held or paused: the link state is only shown
    const int RetryMs = 6000;    // GG or Sonar not reachable
    const int ConfirmMs = 150;   // a link change must last this long
    const int ResyncMs = 30000;
    const double VolumeTolerance = 0.004;

    readonly System.Windows.Forms.Timer timer = new() { Interval = PollMs };
    readonly bool readOnly;
    Demo? demo;
    bool ready, busy;
    long nextResync;
    string? detail; // devices routed to, or the error message

    public Sonar Sonar { get; } = new();
    public Config Config { get; private set; }
    public AudioDevice[] Outputs { get; private set; } = Array.Empty<AudioDevice>();
    public AudioDevice[] Mics { get; private set; } = Array.Empty<AudioDevice>();
    /// <summary>Radio link of the followed headset; null until GG answers.</summary>
    public bool? Connected { get; private set; }
    /// <summary>Profile last applied in full; null when none is, or when it must be applied again.</summary>
    public Slot? Applied { get; private set; }
    public State State { get; private set; } = State.Connecting;

    /// <summary>Raised on the UI thread when anything shown changes.</summary>
    public event Action? Changed;
    /// <summary>Raised when the settings cannot be saved.</summary>
    public event Action<Exception>? Failed;

    /// <param name="readOnly">Never write to Sonar or to the settings file (for --window-preview).</param>
    public Switcher(Config config, bool readOnly = false)
    {
        Config = config;
        this.readOnly = readOnly;
        timer.Tick += (_, _) => Tick();
    }

    public void Start() { timer.Start(); Tick(); }

    /// <summary>Name of the followed headset.</summary>
    public string Headset => demo?.Headset ?? Sonar.Pretty(Sonar.Active);

    /// <summary>Sonar presets, for the window.</summary>
    public Task<Preset[]> Presets() => demo != null ? Task.FromResult(demo.Presets) : Sonar.Presets();

    /// <summary>Current Sonar volumes, for the window.</summary>
    public Task<Dictionary<string, string>> Levels() => demo != null ? Task.FromResult(demo.Levels) : Sonar.Levels();

    /// <summary>The state in words, in the current language.</summary>
    public string Status
    {
        get {
            var l = L10n.Current;
            return State switch {
                State.Connecting => l.Connecting,
                State.Paused => l.Paused,
                State.Error => detail ?? l.WaitingForGG,
                // Named from the state, not from Applied: Applied is cleared on every edit (to apply
                // again) while the state still shows the last profile until the next pass.
                _ => l.Name(State == State.ProfileA ? Slot.A : Slot.B) + (string.IsNullOrEmpty(detail) ? "" : " → " + detail)
            };
        }
    }

    /// <summary>Saves new settings and applies the active profile again, so an edit shows at once.</summary>
    public void Save(Config updated)
    {
        try { if (!readOnly) updated.Save(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Failed?.Invoke(e); return; }
        Config = updated;
        if (readOnly) { Changed?.Invoke(); return; }
        Applied = null;
        nextResync = 0;
        Changed?.Invoke();
        Tick();
    }

    /// <summary>Finds GG again: after a GG restart, or on request.</summary>
    public void Reconnect()
    {
        if (readOnly) return;
        ready = false;
        Applied = null;
        nextResync = 0;
        Tick();
    }

    /// <summary>The profile the mode asks for now, or null when paused.</summary>
    Slot? Target(bool connected) => Config.Mode switch {
        Mode.A => Slot.A,
        Mode.B => Slot.B,
        Mode.Pause => null,
        _ => connected ? Slot.A : Slot.B
    };

    void Show(State state, string? text = null)
    {
        if (State == state && detail == text) return;
        State = state;
        detail = text;
        Changed?.Invoke();
    }

    async void Tick()
    {
        if (busy) return;
        busy = true;
        try {
            timer.Interval = Config.Mode == Mode.Auto ? PollMs : HoldPollMs;
            if (!ready) {
                await Sonar.Discover();
                ready = true;
                nextResync = 0;
            }
            Sonar.Device = Config.Device;
            var snapshot = Config;
            bool connected = await Sonar.Connected();
            // Remember the detected headset, so the choice stays stable; follow a new one if it is gone.
            if (Sonar.Active != Config.Device && !Sonar.Found.Contains(Config.Device)) {
                Config = Config with { Device = Sonar.Active };
                if (!readOnly) try { Config.Save(); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Failed?.Invoke(e); }
                snapshot = Config;
            }
            if (Connected != connected) { Connected = connected; Changed?.Invoke(); }

            var target = Target(connected);
            if (target == Applied && Environment.TickCount64 < nextResync) return;
            // Debounce transitions, then check the radio again before switching.
            if (Config.Mode == Mode.Auto && target != Applied) {
                await Task.Delay(ConfirmMs);
                if (await Sonar.Connected() != connected || snapshot != Config) return;
            }
            Outputs = await Sonar.Outputs();
            Mics = await Sonar.Mics();
            nextResync = Environment.TickCount64 + ResyncMs;
            if (target is not Slot slot) { Applied = null; Show(State.Paused); return; }

            // In full on a change. The periodic pass only puts the devices back, so a volume or a
            // preset changed by hand in Sonar stays until the next switch.
            var routed = await Apply(Config[slot], full: slot != Applied, snapshot, connected);
            if (routed == null || snapshot != Config) return;
            Applied = slot;
            Show(slot == Slot.A ? State.ProfileA : State.ProfileB, routed);
        }
        catch (Exception e) {
            timer.Interval = RetryMs;
            ready = false;
            Applied = null;
            Show(State.Error, e is InvalidDataException ? e.Message : null);
        }
        finally { busy = false; }
    }

    /// <summary>The device id a profile value stands for, or null when it cannot be resolved now.</summary>
    public async Task<string?> Resolve(string key, string value) => (key, value) switch {
        (Profile.Output, Profile.Headset) => await Sonar.HeadsetOutput(),
        (Profile.Output, Profile.Speakers) => Sonar.DefaultSpeakers(Outputs),
        (Profile.Mic, Profile.Headset) => await Sonar.HeadsetMic(),
        _ => value
    };

    async Task<AudioDevice?> Device(IReadOnlyDictionary<string, string> profile, string key, AudioDevice[] devices, string missing)
    {
        if (!profile.TryGetValue(key, out var value)) return null;
        var id = await Resolve(key, value);
        return devices.FirstOrDefault(d => d.Id == id) ?? throw new InvalidDataException(missing);
    }

    /// <summary>
    /// Applies a profile, sending only what differs from the current Sonar state. Devices are
    /// resolved first, so a missing one changes nothing. Returns the devices routed to, or null when
    /// the settings or the link changed meanwhile.
    /// </summary>
    async Task<string?> Apply(IReadOnlyDictionary<string, string> profile, bool full, Config snapshot, bool connected)
    {
        var output = await Device(profile, Profile.Output, Outputs, L10n.Current.OutputUnavailable);
        var mic = await Device(profile, Profile.Mic, Mics, L10n.Current.MicUnavailable);
        var currentOutput = output == null ? null : await Sonar.Current();
        var currentMic = mic == null ? null : await Sonar.Current(Sonar.Mic);
        if (snapshot != Config || (Config.Mode == Mode.Auto && await Sonar.Connected() != connected)) return null;
        if (output != null && currentOutput != output.Id) await Sonar.Select(output.Id);
        if (mic != null && currentMic != mic.Id) await Sonar.Select(mic.Id, Sonar.Mic);
        if (full) {
            await ApplyPresets(profile);
            await ApplyLevels(profile);
        }
        return string.Join(" · ", new[] { output?.Name, mic?.Name }.OfType<string>());
    }

    async Task ApplyPresets(IReadOnlyDictionary<string, string> profile)
    {
        var wanted = Profile.Channels.Where(c => profile.ContainsKey(Profile.Eq(c))).ToList();
        if (wanted.Count == 0) return;
        var selected = await Sonar.SelectedPresets();
        foreach (var channel in wanted) {
            var id = profile[Profile.Eq(channel)];
            if (selected.GetValueOrDefault(channel) != id) await Sonar.SelectPreset(id);
        }
    }

    async Task ApplyLevels(IReadOnlyDictionary<string, string> profile)
    {
        if (!profile.Keys.Any(Profile.IsLevel)) return;
        var now = await Sonar.Levels();
        foreach (var mix in Profile.Mixes)
            foreach (var level in Profile.Levels) {
                string volumeKey = Profile.Volume(mix, level), muteKey = Profile.Mute(mix, level);
                if (Profile.ParseVolume(profile.GetValueOrDefault(volumeKey)) is double volume &&
                    Math.Abs((Profile.ParseVolume(now.GetValueOrDefault(volumeKey)) ?? -1) - volume) > VolumeTolerance)
                    await Sonar.SetVolume(mix, level, volume);
                if (profile.TryGetValue(muteKey, out var mute) && now.GetValueOrDefault(muteKey) != mute)
                    await Sonar.SetMute(mix, level, mute == Profile.Flag(true));
            }
    }

    /// <summary>The current Sonar state as a profile ("Copy from Sonar"). The headset's own output and
    /// microphone are kept as "detected", so the profile follows the headset.</summary>
    public async Task<IReadOnlyDictionary<string, string>> Capture()
    {
        var profile = await Sonar.Snapshot();
        foreach (var key in new[] { Profile.Output, Profile.Mic })
            if (profile[key] == await Resolve(key, Profile.Headset)) profile[key] = Profile.Headset;
        return profile;
    }

    /// <summary>Reads what the window shows, without changing anything (--window-preview). With
    /// capture, profile A shows the current Sonar state.</summary>
    public async Task LoadReadOnly(bool capture)
    {
        await Sonar.Discover();
        Sonar.Device = Config.Device;
        Connected = await Sonar.Connected();
        Outputs = await Sonar.Outputs();
        Mics = await Sonar.Mics();
        if (capture) Config = Config with { A = await Capture() };
        Applied = Target(Connected == true);
        var current = await Sonar.Current();
        Show(Applied == Slot.A ? State.ProfileA : State.ProfileB, Outputs.FirstOrDefault(o => o.Id == current)?.Name);
    }

    /// <summary>Shows sample data instead of GG and Sonar (--window-preview for the README).</summary>
    public void LoadDemo(Demo sample)
    {
        demo = sample;
        Config = sample.Config;
        Outputs = sample.Outputs;
        Mics = sample.Mics;
        Connected = true;
        Applied = Slot.A;
        Show(State.ProfileA, sample.Outputs[0].Name);
    }

    public void Dispose() => timer.Dispose();
}
