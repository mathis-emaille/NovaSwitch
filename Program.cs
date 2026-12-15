using Microsoft.Win32;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--check")
        {
            try { Check(args[1]).GetAwaiter().GetResult(); }
            catch (Exception e) { File.WriteAllText(args[1], e.ToString()); }
            return;
        }
        if (args.Length is 2 or 3 && args[0] == "--preview")
        {
            ApplicationConfiguration.Initialize();
            if (args.Length == 3) L10n.Use(new System.Globalization.CultureInfo(args[2]));
            using var preview = Flyout.Preview(Icon.ExtractAssociatedIcon(Application.ExecutablePath)!);
            preview.Save(args[1]);
            return;
        }
        using var mutex = new Mutex(true, @"Local\NovaSwitch", out bool first);
        if (!first) return;
        ApplicationConfiguration.Initialize();
        try { using var tray = new Tray(); Application.Run(tray); }
        catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
    }

    static async Task Check(string path)
    {
        var api = new Sonar();
        await api.Discover();
        var outputs = await api.Outputs();
        var current = await api.Monitor();
        var connected = await api.Connected();
        File.WriteAllText(path, $"Connected={connected}, monitor={current}\n" +
            string.Join("\n", outputs.Select(d => $"{d.Name}: {d.Id}")));
    }
}

sealed class Tray : ApplicationContext
{
    const int PollMs = 500;
    const int ConfirmMs = 150;
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    readonly Sonar api = new();
    readonly OnlineServices online = new();
    readonly System.Windows.Forms.Timer onlineTimer = new() { Interval = 20000 };
    Update? availableUpdate;
    bool checkingUpdates;
    readonly NotifyIcon icon = new();
    readonly Icon appIcon;
    readonly Flyout flyout;
    readonly System.Windows.Forms.Timer timer = new() { Interval = PollMs };
    Config config = Config.Load();
    Output[] outputs = Array.Empty<Output>();
    string? headsetId, speakerId;
    string? expanded; // "on" or "off": which output list is open in the panel
    bool ready, busy;
    bool? applied;
    long nextRefresh;

    public Tray()
    {
        if (config.InstallId == Guid.Empty) config = config with { InstallId = Guid.NewGuid() };
        if (!config.StartupDefaulted) {
            SetStartup(true);
            config = config with { StartupDefaulted = true };
        }
        config.Save();
        onlineTimer.Tick += async (_, _) => {
            onlineTimer.Interval = (int)TimeSpan.FromHours(12).TotalMilliseconds;
            if (config.Telemetry) {
                try { await online.Ping(config.InstallId); }
                catch (HttpRequestException) { }
                catch (OperationCanceledException) { }
            }
            await CheckUpdates(false);
        };
        onlineTimer.Start();
        using (var stream = typeof(Tray).Assembly.GetManifestResourceStream("Nova.ico"))
            appIcon = stream != null ? new Icon(stream) : Icon.ExtractAssociatedIcon(Application.ExecutablePath)!;
        flyout = new Flyout(appIcon);
        flyout.SetStatus(L10n.Current.Connecting, Flyout.Idle);
        flyout.VisibleChanged += (_, _) => { if (!flyout.Visible) expanded = null; Refresh(); };
        icon.Icon = new Icon(appIcon, SystemInformation.SmallIconSize);
        icon.MouseUp += (_, e) => { if (e.Button is MouseButtons.Left or MouseButtons.Right) { Refresh(); flyout.Toggle(); } };
        icon.Text = "NovaSwitch";
        icon.Visible = true;
        timer.Tick += (_, _) => Tick();
        timer.Start();
        Refresh();
        Tick();
    }

    static bool StartupOn()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        return key?.GetValue("NovaSwitch") != null;
    }

    static void SetStartup(bool on)
    {
        try {
            using var run = Registry.CurrentUser.CreateSubKey(RunKey);
            if (on) run.SetValue("NovaSwitch", $"\"{Application.ExecutablePath}\"");
            else run.DeleteValue("NovaSwitch", false);
        } catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
    }

    string Name(string? id) => outputs.FirstOrDefault(o => o.Id == id)?.Name ?? L10n.Current.ChooseOutput;

    void Refresh()
    {
        var l = L10n.Current;
        var list = new List<FlyItem> { new(FlyKind.Section, l.AudioOutput) };
        foreach (var (key, label, selected) in new[] { ("on", l.WhenConnected, headsetId), ("off", l.WhenDisconnected, speakerId) })
        {
            list.Add(new(FlyKind.Choice, label, Name(selected), expanded == key, () => {
                expanded = expanded == key ? null : key;
                Refresh();
            }));
            if (expanded != key) continue;
            foreach (var output in outputs)
                list.Add(new(FlyKind.Option, output.Name, On: output.Id == selected, Click: () => {
                    expanded = null;
                    Save(key == "on" ? config with { On = output.Id } : config with { Off = output.Id });
                }));
        }
        list.Add(new(FlyKind.Section, l.Options));
        list.Add(new(FlyKind.Toggle, l.AutoSwitch, On: config.Enabled,
            Click: () => Save(config with { Enabled = !config.Enabled })));
        list.Add(new(FlyKind.Toggle, l.StartWithWindows, On: StartupOn(),
            Click: () => { SetStartup(!StartupOn()); Refresh(); }));
        list.Add(new(FlyKind.Toggle, l.UsageStats, On: config.Telemetry,
            Click: () => Save(config with { Telemetry = !config.Telemetry })));
        list.Add(availableUpdate is { } update
            ? new(FlyKind.Footer, string.Format(l.Install, update.Tag), Accent: true, Click: async () => await InstallUpdate(update))
            : new(FlyKind.Footer, l.Updates, Click: async () => await CheckUpdates(true)));
        list.Add(new(FlyKind.Footer, l.Refresh, Click: () => { ready = false; applied = null; Tick(); }));
        list.Add(new(FlyKind.Footer, l.Quit, Click: ExitThread));
        flyout.SetItems(list);
    }

    void Save(Config updated)
    {
        try {
            updated.Save();
            config = updated;
            applied = null;
            nextRefresh = 0;
            Refresh();
            Tick();
        } catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
    }

    string shown = "";

    void ShowState(string text, Color color)
    {
        if (shown == text) return;
        shown = text;
        flyout.SetStatus(text, color);
        icon.Text = "NovaSwitch · " + text[..Math.Min(text.Length, 110)];
    }

    async void Tick()
    {
        if (busy || (!config.Enabled && Environment.TickCount64 < nextRefresh)) return;
        busy = true;
        try {
            timer.Interval = PollMs;
            if (!ready) {
                await api.Discover();
                ready = true;
                nextRefresh = 0;
            }
            var snapshot = config;
            bool connected = await api.Connected();
            if (snapshot != config) return;
            if (Environment.TickCount64 < nextRefresh && (applied == connected || !config.Enabled)) return;
            // Only debounce transitions. Recheck the radio just before routing.
            if (config.Enabled && applied != connected) {
                await Task.Delay(ConfirmMs);
                if (snapshot != config) return;
            }
            outputs = await api.Outputs();
            headsetId = config.On.Length == 0 ? await api.HeadsetOutput() : config.On;
            speakerId = config.Off.Length == 0
                ? outputs.FirstOrDefault(d => d.Name.StartsWith("Speakers (", StringComparison.OrdinalIgnoreCase) ||
                    d.Name.StartsWith("Haut-parleurs (", StringComparison.OrdinalIgnoreCase))?.Id
                : config.Off;
            if (expanded == null) Refresh();
            nextRefresh = Environment.TickCount64 + 30000;
            if (!config.Enabled) { ShowState(L10n.Current.Paused, Flyout.Idle); return; }
            if (snapshot != config) return;
            string? target = connected ? headsetId : speakerId;
            var output = outputs.FirstOrDefault(d => d.Id == target);
            if (output == null || target == null) throw new InvalidDataException(L10n.Current.OutputUnavailable);
            var current = await api.Monitor();
            if (await api.Connected() != connected || snapshot != config) return;
            if (current != target) await api.Select(target);
            if (config != snapshot) return;
            applied = connected;
            ShowState((connected ? L10n.Current.Connected : L10n.Current.Disconnected) + " → " + output.Name, connected ? Flyout.Green : Flyout.Amber);
        }
        catch (Exception e) {
            timer.Interval = 6000;
            ready = false;
            applied = null;
            ShowState(e is InvalidDataException ? e.Message : L10n.Current.WaitingForGG, Flyout.Red);
        }
        finally { busy = false; }
    }

    async Task CheckUpdates(bool manual)
    {
        if (checkingUpdates) return;
        checkingUpdates = true;
        try {
            availableUpdate = await online.Check();
            Refresh();
            if (manual && availableUpdate is null)
                MessageBox.Show(L10n.Current.NoUpdate, "NovaSwitch");
            if (availableUpdate is not null)
                icon.ShowBalloonTip(5000, "NovaSwitch", string.Format(L10n.Current.UpdateAvailable, availableUpdate.Tag), ToolTipIcon.Info);
        }
        catch (Exception e) {
            if (manual) MessageBox.Show(e.Message, "NovaSwitch");
        }
        finally { checkingUpdates = false; }
    }

    async Task InstallUpdate(Update update)
    {
        if (checkingUpdates) return;
        checkingUpdates = true;
        try { await online.Install(update); }
        catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
        finally { checkingUpdates = false; }
    }

    protected override void ExitThreadCore()
    {
        onlineTimer.Dispose();
        timer.Dispose();
        icon.Dispose();
        flyout.Dispose();
        appIcon.Dispose();
        base.ExitThreadCore();
    }
}
