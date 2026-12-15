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
    readonly ToolStripMenuItem statistics = new("Statistiques d’utilisation");
    readonly ToolStripMenuItem updates = new("Rechercher une mise à jour");
    readonly System.Windows.Forms.Timer onlineTimer = new() { Interval = 20000 };
    Update? availableUpdate;
    bool checkingUpdates;
    readonly NotifyIcon icon = new();
    readonly ContextMenuStrip menu = new();
    readonly System.Windows.Forms.Timer timer = new() { Interval = PollMs };
    readonly ToolStripMenuItem status = new("Connexion à GG…") { Enabled = false };
    readonly ToolStripMenuItem on = new("Casque connecté");
    readonly ToolStripMenuItem off = new("Casque déconnecté");
    readonly ToolStripMenuItem enabled = new("Bascule automatique");
    readonly ToolStripMenuItem startup = new("Démarrer avec Windows");
    Config config = Config.Load();
    bool ready, busy;
    bool? applied;
    long nextRefresh;

    public Tray()
    {
        if (config.InstallId == Guid.Empty) config = config with { InstallId = Guid.NewGuid() };
        config.Save();
        statistics.Checked = config.Telemetry;
        statistics.ToolTipText = "Envoie un identifiant aléatoire, la version et la langue.";
        statistics.Click += (_, _) => Save(config with { Telemetry = !config.Telemetry });
        updates.Click += async (_, _) => {
            if (availableUpdate is { } update) await InstallUpdate(update);
            else await CheckUpdates(true);
        };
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
        enabled.Checked = config.Enabled;
        enabled.Click += (_, _) => Save(config with { Enabled = !config.Enabled });
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        startup.Checked = key?.GetValue("NovaSwitch") != null;
        startup.Click += (_, _) => {
            try {
                using var run = Registry.CurrentUser.CreateSubKey(RunKey);
                if (startup.Checked) run.DeleteValue("NovaSwitch", false);
                else run.SetValue("NovaSwitch", $"\"{Application.ExecutablePath}\"");
                startup.Checked = !startup.Checked;
            } catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
        };
        TrayStyle.Apply(menu);
        menu.Items.AddRange(new ToolStripItem[] { status, new ToolStripSeparator(), on, off,
            new ToolStripSeparator(), enabled, startup });
        menu.Items.Add(statistics);
        menu.Items.Add(updates);
        menu.Items.Add("Actualiser", null, (_, _) => { ready = false; applied = null; Tick(); });
        menu.Items.Add("Quitter", null, (_, _) => ExitThread());
        icon.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        icon.ContextMenuStrip = menu;
        icon.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) menu.Show(Cursor.Position); };
        icon.Text = "NovaSwitch";
        icon.Visible = true;
        timer.Tick += (_, _) => Tick();
        timer.Start();
        Tick();
    }

    void Save(Config updated)
    {
        try {
            updated.Save();
            config = updated;
            enabled.Checked = config.Enabled;
            statistics.Checked = config.Telemetry;
            applied = null;
            nextRefresh = 0;
            Tick();
        } catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
    }

    void Fill(ToolStripMenuItem item, Output[] outputs, bool connected, string? selected)
    {
        while (item.DropDownItems.Count > 0) item.DropDownItems[0].Dispose();
        foreach (var output in outputs)
        {
            var choice = new ToolStripMenuItem(output.Name.Replace("&", "&&")) {
                Checked = output.Id == selected
            };
            choice.Click += (_, _) => Save(connected ? config with { On = output.Id } : config with { Off = output.Id });
            item.DropDownItems.Add(choice);
        }
    }

    void ShowState(string text)
    {
        if (status.Text == text) return;
        status.Text = text;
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
            var outputs = await api.Outputs();
            var headsetId = config.On.Length == 0 ? await api.HeadsetOutput() : config.On;
            var speakerId = config.Off.Length == 0
                ? outputs.FirstOrDefault(d => d.Name.StartsWith("Speakers (", StringComparison.OrdinalIgnoreCase) ||
                    d.Name.StartsWith("Haut-parleurs (", StringComparison.OrdinalIgnoreCase))?.Id
                : config.Off;
            if (!menu.Visible) {
                Fill(on, outputs, true, headsetId);
                Fill(off, outputs, false, speakerId);
            }
            nextRefresh = Environment.TickCount64 + 30000;
            if (!config.Enabled) { ShowState("En pause"); return; }
            if (snapshot != config) return;
            string? target = connected ? headsetId : speakerId;
            var output = outputs.FirstOrDefault(d => d.Id == target);
            if (output == null || target == null) throw new InvalidDataException("Sortie indisponible");
            var current = await api.Monitor();
            if (await api.Connected() != connected || snapshot != config) return;
            if (current != target) await api.Select(target);
            if (config != snapshot) return;
            applied = connected;
            ShowState((connected ? "Connecté" : "Déconnecté") + " → " + output.Name);
        }
        catch (Exception e) {
            timer.Interval = 6000;
            ready = false;
            applied = null;
            ShowState(e is InvalidDataException ? e.Message : "En attente de GG ou Sonar");
        }
        finally { busy = false; }
    }

    async Task CheckUpdates(bool manual)
    {
        if (checkingUpdates) return;
        checkingUpdates = true;
        try {
            availableUpdate = await online.Check();
            updates.Text = availableUpdate is { } update
                ? $"Installer la mise à jour {update.Tag}" : "Rechercher une mise à jour";
            if (manual && availableUpdate is null)
                MessageBox.Show("Aucune mise à jour disponible.", "NovaSwitch");
            if (availableUpdate is not null)
                icon.ShowBalloonTip(5000, "NovaSwitch", updates.Text, ToolTipIcon.Info);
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
        updates.Enabled = false;
        try { await online.Install(update); }
        catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
        finally { updates.Enabled = true; checkingUpdates = false; }
    }

    protected override void ExitThreadCore()
    {
        onlineTimer.Dispose();
        timer.Dispose();
        icon.Dispose();
        menu.Dispose();
        base.ExitThreadCore();
    }
}
