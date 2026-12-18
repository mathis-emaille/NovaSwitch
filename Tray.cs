/// <summary>
/// The app shell: tray icon, quick panel, main window, update checks and usage statistics. The
/// switching itself is done by <see cref="Switcher"/>.
/// </summary>
sealed class Tray : ApplicationContext
{
    static readonly TimeSpan OnlineDelay = TimeSpan.FromSeconds(20), OnlineEvery = TimeSpan.FromHours(12);

    readonly Switcher switcher;
    readonly OnlineServices online = new();
    readonly System.Windows.Forms.Timer onlineTimer = new() { Interval = (int)OnlineDelay.TotalMilliseconds };
    readonly NotifyIcon icon = new();
    readonly Icon appIcon = Program.AppIcon();
    readonly Flyout flyout;
    Window? window;
    Update? availableUpdate;
    bool checkingUpdates, trimmed;
    string? expanded; // list open in the panel: "mode" or "device"

    Config Config => switcher.Config;

    public Tray()
    {
        var config = Config.Load();
        L10n.Use(config.Language);
        if (config.InstallId == Guid.Empty) config = config with { InstallId = Guid.NewGuid() };
        if (!config.StartupDefaulted) {
            SetStartup(true);
            config = config with { StartupDefaulted = true };
        }
        config.Save();
        switcher = new Switcher(config);
        switcher.Changed += OnChanged;
        switcher.Failed += e => MessageBox.Show(e.Message, "NovaSwitch");

        flyout = new Flyout(appIcon);
        flyout.VisibleChanged += (_, _) => {
            if (flyout.Visible) return;
            expanded = null;
            Refresh();
            if (window == null) Ui.Trim();
        };
        icon.Icon = new Icon(appIcon, SystemInformation.SmallIconSize);
        icon.MouseUp += (_, e) => { if (e.Button is MouseButtons.Left or MouseButtons.Right) { Refresh(); flyout.Toggle(); } };
        icon.MouseDoubleClick += (_, e) => { if (e.Button == MouseButtons.Left) OpenWindow(); };
        icon.Visible = true;

        onlineTimer.Tick += async (_, _) => {
            onlineTimer.Interval = (int)OnlineEvery.TotalMilliseconds;
            await Ping();
            await CheckUpdates(manual: false);
        };
        onlineTimer.Start();

        OnChanged();
        switcher.Start();
    }

    void OnChanged()
    {
        string status = switcher.Status;
        flyout.SetStatus(status, Ui.ColorOf(switcher.State));
        icon.Text = "NovaSwitch · " + status[..Math.Min(status.Length, 110)];
        if (expanded == null) Refresh();
        // Give back the startup garbage once the first profile is applied.
        if (!trimmed && switcher.State is State.ProfileA or State.ProfileB) { trimmed = true; Ui.Trim(); }
    }

    static void SetStartup(bool on)
    {
        try { Startup.Enabled = on; }
        catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
    }

    void OpenWindow()
    {
        if (flyout.Visible) flyout.Toggle();
        if (window == null) {
            window = new Window(switcher, appIcon);
            window.FormClosed += (_, _) => { window.Dispose(); window = null; Ui.Trim(); };
        }
        window.Show();
        if (window.WindowState == FormWindowState.Minimized) window.WindowState = FormWindowState.Normal;
        window.Activate();
    }

    /// <summary>The quick panel: the state, the mode and the headset. Everything else is in the window.</summary>
    void Refresh()
    {
        var l = L10n.Current;
        var list = new List<FlyItem>();
        AddChoice(list, "mode", l.Mode, l.Name(Config.Mode), Enum.GetValues<Mode>().Select(mode =>
            new FlyItem(FlyKind.Option, l.Name(mode), On: mode == Config.Mode, Click: () => Pick(Config with { Mode = mode }))));
        if (switcher.Sonar.Found.Count > 1)
            AddChoice(list, "device", l.Headset, Sonar.Pretty(switcher.Sonar.Active), switcher.Sonar.Found.Select(device =>
                new FlyItem(FlyKind.Option, Sonar.Pretty(device), On: device == switcher.Sonar.Active,
                    Click: () => Pick(Config with { Device = device }))));
        list.Add(new(FlyKind.Toggle, l.StartWithWindows, On: Startup.Enabled,
            Click: () => { SetStartup(!Startup.Enabled); Refresh(); }));
        list.Add(new(FlyKind.Footer, l.Open, Accent: availableUpdate is null, Click: OpenWindow));
        list.Add(availableUpdate is { } update
            ? new(FlyKind.Footer, string.Format(l.Install, update.Tag), Accent: true, Click: async () => await InstallUpdate(update))
            : new(FlyKind.Footer, l.Updates, Click: async () => await CheckUpdates(manual: true)));
        list.Add(new(FlyKind.Footer, l.Quit, Click: ExitThread));
        flyout.SetItems(list);
    }

    /// <summary>A choice row that expands into its options.</summary>
    void AddChoice(List<FlyItem> list, string key, string label, string value, IEnumerable<FlyItem> options)
    {
        list.Add(new(FlyKind.Choice, label, value, expanded == key, () => {
            expanded = expanded == key ? null : key;
            Refresh();
        }));
        if (expanded == key) list.AddRange(options);
    }

    void Pick(Config updated)
    {
        expanded = null;
        switcher.Save(updated);
    }

    async Task Ping()
    {
        if (!Config.Telemetry) return;
        try { await online.Ping(Config.InstallId); }
        catch (HttpRequestException) { }
        catch (OperationCanceledException) { }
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
        switcher.Dispose();
        window?.Dispose();
        icon.Dispose();
        flyout.Dispose();
        appIcon.Dispose();
        base.ExitThreadCore();
    }
}
