using System.Drawing.Drawing2D;
using static Ui;

/// <summary>
/// The main window: the headset state, the mode, and the two profiles in full. Drawn by hand like
/// the tray panel, it is created when opened and disposed when closed, so it costs nothing while the
/// app sits in the tray.
/// </summary>
sealed class Window : Form
{
    /// <summary>One drawn element. Body elements scroll under the fixed header. A drag handler gets
    /// the pointer's x while the button is down, then <see cref="Released"/>.</summary>
    sealed record Element(Rectangle Bounds, bool Body, Action<Graphics, bool> Paint, Action? Click = null, Action<int>? Drag = null);

    const int Released = int.MinValue;
    const int WidthAt96Dpi = 580;

    readonly Switcher switcher;
    readonly List<Element> elements = new();
    Ui.Fonts? fonts;
    float? scale;           // fixed scale for --window-preview
    Slot tab;               // profile being edited
    bool streamOpen;        // the stream mix section is folded by default
    int scroll, bodyTop, contentHeight;
    int hover = -1;
    Action<int>? dragging;
    string? dragKey;        // volume being dragged, drawn from dragValue until released
    double dragValue;
    Preset[]? presets;      // loaded when the window opens
    Dictionary<string, string>? levels;
    bool loading;

    float Factor => scale ?? DeviceDpi / 96f;
    int S(float v) => (int)Math.Round(v * Factor);
    static L10n L => L10n.Current;
    IReadOnlyDictionary<string, string> Edited => switcher.Config[tab];

    public Window(Switcher switcher, Icon icon)
    {
        this.switcher = switcher;
        tab = switcher.Applied ?? (switcher.Connected == false ? Slot.B : Slot.A);
        Text = "NovaSwitch";
        Icon = icon;
        BackColor = Back;
        DoubleBuffered = true;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        var area = Screen.FromPoint(Cursor.Position).WorkingArea;
        ClientSize = new Size(S(WidthAt96Dpi), Math.Min(S(800), area.Height - S(80)));
        MinimumSize = SizeFromClientSize(new Size(S(500), S(420)));
        switcher.Changed += OnChanged;
        _ = LoadSonar();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        DarkFrame(Handle);
        fonts ??= new Ui.Fonts(Factor);
        Rebuild();
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        fonts?.Dispose();
        fonts = new Ui.Fonts(Factor);
        Rebuild();
    }

    protected override void OnResize(EventArgs e) { base.OnResize(e); Rebuild(); }

    /// <summary>Presets and current volumes, read once per opening to name and preset the rows.
    /// Retried on the next change while GG is not reachable yet.</summary>
    async Task LoadSonar()
    {
        if (loading) return;
        loading = true;
        try {
            presets = await switcher.Presets();
            levels = await switcher.Levels();
        }
        catch (Exception) { } // GG not ready: shown as loading, retried on the next change
        finally { loading = false; }
        if (!IsDisposed) Rebuild();
    }

    void OnChanged()
    {
        if (IsDisposed) return;
        if (presets == null || levels == null) _ = LoadSonar();
        if (dragging != null) { Invalidate(); return; }
        Rebuild();
    }

    void Edit(params (string Key, string? Value)[] changes) =>
        switcher.Save(switcher.Config.With(tab, Edited.With(changes)));

    async void CopyFromSonar()
    {
        try {
            var profile = await switcher.Capture();
            levels = await switcher.Levels();
            switcher.Save(switcher.Config.With(tab, profile));
        }
        catch (Exception e) { MessageBox.Show(this, e.Message, "NovaSwitch"); }
    }

    void SetLanguage(string code)
    {
        L10n.Use(code);
        switcher.Save(switcher.Config with { Language = code });
    }

    // ---- Layout ---------------------------------------------------------------------------------

    int Side => S(24);
    int Inner => ClientSize.Width - Side * 2;

    /// <summary>Lays every element out again. Cheap: a few dozen rectangles and closures.</summary>
    void Rebuild()
    {
        if (fonts == null) return;
        elements.Clear();
        var l = L;
        int width = ClientSize.Width;

        elements.Add(new(new Rectangle(0, 0, width, S(170)), false, PaintHero));
        int modeX = S(176);
        Segments(new Rectangle(modeX, S(118), width - modeX - Side, S(34)), Enum.GetValues<Mode>().Select(mode =>
            new Segment(l.Name(mode), mode == switcher.Config.Mode, () => switcher.Save(switcher.Config with { Mode = mode }))));

        int y = S(188);
        Segments(new Rectangle(Side, y, Inner, S(40)), new[] {
            new Segment($"{l.ProfileA} · {l.WhenConnected}", tab == Slot.A, () => ShowTab(Slot.A), switcher.Applied == Slot.A ? Green : null),
            new Segment($"{l.ProfileB} · {l.WhenDisconnected}", tab == Slot.B, () => ShowTab(Slot.B), switcher.Applied == Slot.B ? Amber : null) });
        y += S(52);
        AddTabBar(y);
        bodyTop = y + S(42);

        int top = bodyTop + S(4) - scroll;
        top = Section(top, l.Routing, new[] {
            SelectRow(l.ListeningOutput, DeviceName(Profile.Output), row => PickDevice(row, Profile.Output)),
            SelectRow(l.Microphone, DeviceName(Profile.Mic), row => PickDevice(row, Profile.Mic)) });
        top = Section(top, l.Equalizer, Profile.Channels.Select(channel =>
            SelectRow(l.Channel(channel), PresetName(channel), row => PickPreset(row, channel))).ToArray());
        top = Section(top, l.MonitoringMix, Profile.Levels.Select(level => LevelRow(Profile.Monitoring, level)).ToArray());
        top = Section(top, l.StreamMix, Profile.Levels.Select(level => LevelRow(Profile.Streaming, level)).ToArray(),
            fold: () => { streamOpen = !streamOpen; Rebuild(); }, open: streamOpen);
        string language = L10n.Choices.FirstOrDefault(c => c.Code == switcher.Config.Language).Name ?? l.Automatic;
        top = Section(top, l.Options, new[] {
            SelectRow(l.Language, (language, true), PickLanguage),
            ToggleRow(l.StartWithWindows, Startup.Enabled, ToggleStartup),
            ToggleRow(l.UsageStats, switcher.Config.Telemetry, () => switcher.Save(switcher.Config with { Telemetry = !switcher.Config.Telemetry })),
            ActionRow(l.Refresh, switcher.Reconnect) });
        string version = "NovaSwitch " + typeof(Window).Assembly.GetName().Version!.ToString(3);
        var versionBox = new Rectangle(Side, top, Inner, S(28));
        elements.Add(new(versionBox, true, (g, _) => WriteOn(g, version, fonts.Small, Faint, Back, versionBox, TextFormatFlags.HorizontalCenter)));
        top += S(40);

        contentHeight = top + scroll - bodyTop;
        int max = Math.Max(0, contentHeight - (ClientSize.Height - bodyTop));
        if (scroll > max) { scroll = max; Rebuild(); return; }
        if (hover >= elements.Count) hover = -1;
        Invalidate();
    }

    void ShowTab(Slot slot) { tab = slot; Rebuild(); }

    void ToggleStartup()
    {
        try { Startup.Enabled = !Startup.Enabled; }
        catch (Exception e) { MessageBox.Show(this, e.Message, "NovaSwitch"); }
        Rebuild();
    }

    /// <summary>"Active" next to the tabs when the edited profile is applied, and "Copy from Sonar".</summary>
    void AddTabBar(int y)
    {
        bool active = tab == switcher.Applied;
        var hintBox = new Rectangle(Side + S(4), y, Inner / 2, S(30));
        elements.Add(new(hintBox, false, (g, _) => {
            if (active) WriteOn(g, "● " + L.ActiveProfile, fonts!.Small, tab == Slot.A ? Green : Amber, Back, hintBox);
        }));
        string copy = L.CopyFromSonar;
        int copyWidth = TextRenderer.MeasureText(copy, fonts!.Small).Width + S(32);
        var copyBox = new Rectangle(ClientSize.Width - Side - copyWidth, y, copyWidth, S(30));
        elements.Add(new(copyBox, false, (g, hot) => {
            Fill(g, copyBox, S(15), hot ? Hover : Card);
            WriteOn(g, copy, fonts.Small, Ink, hot ? Hover : Card, copyBox, TextFormatFlags.HorizontalCenter);
        }, CopyFromSonar));
    }

    /// <summary>One part of a segmented control. The selected one is filled; a dot marks the applied profile.</summary>
    sealed record Segment(string Text, bool On, Action Click, Color? Dot = null);

    void Segments(Rectangle box, IEnumerable<Segment> segments)
    {
        var list = segments.ToList();
        elements.Add(new(box, false, (g, _) => Fill(g, box, S(9), Card)));
        int width = (box.Width - S(8)) / list.Count;
        for (int i = 0; i < list.Count; i++) {
            var r = new Rectangle(box.X + S(4) + i * width, box.Y + S(4), width, box.Height - S(8));
            var segment = list[i];
            elements.Add(new(r, false, (g, hot) => PaintSegment(g, r, segment, hot), segment.On ? null : segment.Click));
        }
    }

    void PaintSegment(Graphics g, Rectangle r, Segment segment, bool hot)
    {
        var back = segment.On ? Accent : hot ? Hover : Card;
        if (segment.On || hot) Fill(g, r, S(6), back);
        var font = segment.On ? fonts!.Semibold : fonts!.Regular;
        int textWidth = Math.Min(TextRenderer.MeasureText(segment.Text, font).Width, r.Width - S(20));
        int dot = segment.Dot == null ? 0 : S(14);
        int x = r.X + (r.Width - textWidth - dot) / 2;
        if (segment.Dot is Color c)
            Fill(g, new RectangleF(x, r.Y + r.Height / 2f - S(3.5f), S(7), S(7)), S(3.5f), segment.On ? Color.White : c);
        WriteOn(g, segment.Text, font, segment.On ? Color.White : Muted, back, new Rectangle(x + dot, r.Y, r.Right - x - dot - S(6), r.Height));
    }

    /// <summary>A row of a section: its height, and what to add once its bounds are known.</summary>
    record struct Row(int Height, Action<Rectangle> Add);

    /// <summary>A titled card of rows. With fold, the title folds and unfolds it.</summary>
    int Section(int y, string title, Row[] rows, Action? fold = null, bool open = true)
    {
        var titleBox = new Rectangle(Side, y, Inner, S(36));
        elements.Add(new(titleBox, true, (g, hot) => {
            WriteOn(g, title, fonts!.Small, hot ? Muted : Faint, Back,
                new Rectangle(titleBox.X + S(4), titleBox.Y + S(10), titleBox.Width - S(40), titleBox.Height - S(10)));
            if (fold != null) Chevron(g, titleBox.Right - S(16), titleBox.Y + S(23), open, Factor);
        }, fold));
        y += S(36);
        if (!open) return y + S(4);

        var card = new Rectangle(Side, y, Inner, rows.Sum(r => r.Height));
        var separators = new List<int>();
        for (int i = 1, at = y + rows[0].Height; i < rows.Length; at += rows[i++].Height) separators.Add(at);
        elements.Add(new(card, true, (g, _) => {
            Fill(g, card, S(10), Card);
            using var pen = new Pen(Line);
            foreach (var line in separators) g.DrawLine(pen, card.X + S(16), line, card.Right - S(16), line);
        }));
        foreach (var row in rows) {
            row.Add(new Rectangle(Side, y, Inner, row.Height));
            y += row.Height;
        }
        return y + S(10);
    }

    /// <summary>A clickable row: hover background, then its content.</summary>
    Row ClickRow(Action<Graphics, Rectangle, Color> paint, Action<Rectangle> click) => new(S(48), r =>
        elements.Add(new(r, true, (g, hot) => {
            if (hot) Fill(g, Rectangle.Inflate(r, -S(4), -S(3)), S(7), Hover);
            paint(g, r, hot ? Hover : Card);
        }, () => click(r))));

    Row SelectRow(string label, (string Text, bool Set) value, Action<Rectangle> open) => ClickRow((g, r, back) => {
        WriteOn(g, label, fonts!.Regular, Ink, back, new Rectangle(r.X + S(16), r.Y, S(160), r.Height));
        WriteOn(g, value.Text, fonts.Regular, value.Set ? Muted : Faint, back,
            new Rectangle(r.X + S(180), r.Y, r.Width - S(220), r.Height), TextFormatFlags.Right);
        Chevron(g, r.Right - S(20), r.Y + r.Height / 2f, false, Factor);
    }, open);

    Row ToggleRow(string label, bool on, Action toggle) => ClickRow((g, r, back) => {
        WriteOn(g, label, fonts!.Regular, Ink, back, new Rectangle(r.X + S(16), r.Y, r.Width - S(90), r.Height));
        Switch(g, new RectangleF(r.Right - S(56), r.Y + r.Height / 2f - S(10), S(40), S(20)), on, Factor);
    }, _ => toggle());

    Row ActionRow(string label, Action action) => ClickRow((g, r, back) =>
        WriteOn(g, label, fonts!.Regular, Accent, back, new Rectangle(r.X + S(16), r.Y, r.Width - S(32), r.Height)), _ => action());

    /// <summary>One volume: include switch, name, slider, percentage and mute button.</summary>
    Row LevelRow(string mix, string level) => new(S(46), r => {
        string volumeKey = Profile.Volume(mix, level), muteKey = Profile.Mute(mix, level);
        var profile = Edited;
        bool on = profile.ContainsKey(volumeKey) || profile.ContainsKey(muteKey);
        double stored = Profile.ParseVolume(profile.GetValueOrDefault(volumeKey))
            ?? Profile.ParseVolume(levels?.GetValueOrDefault(volumeKey)) ?? 1;
        bool muted = (profile.GetValueOrDefault(muteKey) ?? levels?.GetValueOrDefault(muteKey)) == Profile.Flag(true);
        double Volume() => dragKey == volumeKey ? dragValue : stored;
        // Including a row stores both its volume and its mute state.
        void Include(params (string, string?)[] changes) =>
            Edit([(volumeKey, Profile.Format(Volume())), (muteKey, Profile.Flag(muted)), .. changes]);

        var toggle = new Rectangle(r.X + S(16), r.Y + (r.Height - S(18)) / 2, S(34), S(18));
        elements.Add(new(Rectangle.Inflate(toggle, S(6), S(8)), true, (g, _) => Switch(g, toggle, on, Factor),
            () => { if (on) Edit((volumeKey, null), (muteKey, null)); else Include(); }));
        var nameBox = new Rectangle(toggle.Right + S(12), r.Y, S(110), r.Height);
        string name = L.Channel(level);
        elements.Add(new(nameBox, true, (g, _) => WriteOn(g, name, fonts!.Regular, on ? Ink : Faint, Card, nameBox)));

        var track = new Rectangle(nameBox.Right + S(8), r.Y, r.Right - nameBox.Right - S(112), r.Height);
        elements.Add(new(track, true, (g, hot) => PaintSlider(g, track, Volume(), on, muted, hot || dragKey == volumeKey), Drag: x => {
            if (x == Released) {
                double released = dragValue;
                dragKey = null;
                Include((volumeKey, Profile.Format(released)));
                return;
            }
            dragKey = volumeKey;
            dragValue = Math.Round(Math.Clamp((x - track.X - S(8)) / (double)(track.Width - S(16)), 0, 1), 2);
            Invalidate();
        }));

        var percentBox = new Rectangle(track.Right, r.Y, S(52), r.Height);
        elements.Add(new(percentBox, true, (g, _) =>
            WriteOn(g, $"{Math.Round(Volume() * 100)} %", fonts!.Small, on ? Muted : Faint, Card, percentBox, TextFormatFlags.Right)));
        var muteBox = new Rectangle(r.Right - S(48), r.Y + (r.Height - S(32)) / 2, S(32), S(32));
        elements.Add(new(muteBox, true, (g, hot) => {
            if (hot) Fill(g, muteBox, S(6), Hover);
            Speaker(g, muteBox.X + muteBox.Width / 2f, muteBox.Y + muteBox.Height / 2f, S(16), !on ? Faint : muted ? Red : Muted, muted);
        }, () => Include((muteKey, Profile.Flag(!muted)))));
    });

    void PaintSlider(Graphics g, Rectangle track, double volume, bool on, bool muted, bool active)
    {
        float y = track.Y + track.Height / 2f, x = track.X + S(8), width = track.Width - S(16);
        float at = x + (float)(width * volume);
        Fill(g, new RectangleF(x, y - S(2), width, S(4)), S(2), Line);
        Fill(g, new RectangleF(x, y - S(2), at - x, S(4)), S(2), !on ? Faint : muted ? Muted : Accent);
        float knob = active ? S(16) : S(14);
        Fill(g, new RectangleF(at - knob / 2, y - knob / 2, knob, knob), knob / 2, on ? Color.White : Muted);
    }

    // ---- Names and pickers ----------------------------------------------------------------------

    (string Text, bool Set) DeviceName(string key)
    {
        if (!Edited.TryGetValue(key, out var value)) return (L.Unchanged, false);
        bool mic = key == Profile.Mic;
        string name = value switch {
            Profile.Headset => mic ? L.HeadsetMicAuto : L.HeadsetOutputAuto,
            Profile.Speakers => L.SpeakersAuto,
            _ => (mic ? switcher.Mics : switcher.Outputs).FirstOrDefault(d => d.Id == value)?.Name
                ?? (mic ? L.MicUnavailable : L.OutputUnavailable)
        };
        return (name, true);
    }

    (string Text, bool Set) PresetName(string channel)
    {
        if (!Edited.TryGetValue(Profile.Eq(channel), out var id)) return (L.Unchanged, false);
        if (presets == null) return (L.Loading, true);
        return (presets.FirstOrDefault(p => p.Id == id) is { } preset ? Label(preset) : L.PresetUnavailable, true);
    }

    static string Label(Preset preset) => preset.Favorite ? "★ " + preset.Name : preset.Name;

    /// <summary>Opens a list under the value part of a row.</summary>
    void Open(Rectangle row, IEnumerable<PickItem> items, Action<PickItem> pick, bool search = false)
    {
        var anchor = RectangleToScreen(new Rectangle(row.X + S(170), row.Y, row.Width - S(170), row.Height));
        new Picker(this, anchor, items.ToArray(), fonts!, Factor, pick, search ? L.Search : null).Show(this);
    }

    void PickDevice(Rectangle row, string key)
    {
        string? current = Edited.GetValueOrDefault(key);
        bool mic = key == Profile.Mic;
        var items = new List<PickItem> { new(L.Unchanged, null, Selected: current == null) };
        items.Add(new(mic ? L.HeadsetMicAuto : L.HeadsetOutputAuto, Profile.Headset, Selected: current == Profile.Headset));
        if (!mic) items.Add(new(L.SpeakersAuto, Profile.Speakers, Selected: current == Profile.Speakers));
        items.AddRange((mic ? switcher.Mics : switcher.Outputs).Select(d => new PickItem(d.Name, d.Id, Selected: d.Id == current)));
        Open(row, items, item => Edit((key, item.Value)));
    }

    /// <summary>The user's own and favorite presets first, then the built-in ones.</summary>
    void PickPreset(Rectangle row, string channel)
    {
        string key = Profile.Eq(channel);
        string? current = Edited.GetValueOrDefault(key);
        var items = new List<PickItem> { new(L.Unchanged, null, Selected: current == null) };
        var groups = (presets ?? Array.Empty<Preset>()).Where(p => p.Channel == channel).ToLookup(p => p.Custom || p.Favorite);
        foreach (var (mine, title) in new[] { (true, L.MyPresets), (false, L.Presets) }) {
            if (!groups[mine].Any()) continue;
            items.Add(new(title, null, Header: true));
            items.AddRange(groups[mine].Select(p => new PickItem(Label(p), p.Id, Selected: p.Id == current)));
        }
        Open(row, items, item => Edit((key, item.Value)), search: items.Count > 12);
    }

    void PickLanguage(Rectangle row) =>
        Open(row, L10n.Choices.Prepend((Code: "", Name: L.Automatic)).Select(c =>
            new PickItem(c.Name, c.Code, Selected: c.Code == switcher.Config.Language)), item => SetLanguage(item.Value ?? ""));

    // ---- Painting and input ---------------------------------------------------------------------

    /// <summary>The headset in a ring coloured by its state, its name, and what is applied.</summary>
    void PaintHero(Graphics g, bool _)
    {
        var l = L;
        bool? connected = switcher.Connected;
        var color = switcher.State == State.Error ? Red : connected switch { true => Green, false => Amber, null => Idle };
        float cx = S(88), cy = S(84), radius = S(58);
        for (int i = 3; i >= 1; i--) { // soft halo
            float r = radius + S(i * 5);
            Fill(g, new RectangleF(cx - r, cy - r, r * 2, r * 2), r, Color.FromArgb(10, color));
        }
        Fill(g, new RectangleF(cx - radius, cy - radius, radius * 2, radius * 2), radius, Color.FromArgb(34, color));
        using (var pen = new Pen(Color.FromArgb(210, color), S(2.5f)))
            g.DrawEllipse(pen, cx - radius, cy - radius, radius * 2, radius * 2);
        Headset(g, cx, cy + S(2), S(64), connected == false ? Color.FromArgb(170, color) : color);

        int x = S(176), width = ClientSize.Width - x - Side;
        string title = connected switch { true => l.WhenConnected, false => l.WhenDisconnected, null => l.Connecting };
        WriteOn(g, title, fonts!.Title, Ink, Back, new Rectangle(x - S(2), S(22), width, S(36)));
        WriteOn(g, switcher.Headset, fonts.Small, Muted, Back, new Rectangle(x, S(58), width, S(20)));
        Fill(g, new RectangleF(x + S(1), S(91), S(8), S(8)), S(4), ColorOf(switcher.State));
        WriteOn(g, switcher.Status, fonts.Regular, Ink, Back, new Rectangle(x + S(16), S(83), width - S(16), S(24)));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (fonts == null) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int width = ClientSize.Width, height = ClientSize.Height;
        for (int i = 0; i < elements.Count; i++)
            if (!elements[i].Body) elements[i].Paint(g, i == hover);
        using (var pen = new Pen(Line)) g.DrawLine(pen, 0, bodyTop - 1, width, bodyTop - 1);

        g.SetClip(new Rectangle(0, bodyTop, width, height - bodyTop));
        for (int i = 0; i < elements.Count; i++) {
            var b = elements[i].Bounds;
            if (elements[i].Body && b.Bottom > bodyTop && b.Top < height) elements[i].Paint(g, i == hover);
        }
        int view = height - bodyTop;
        if (contentHeight > view && scale == null) { // no scroll bar on --window-preview pictures
            float bar = Math.Max(S(32), view * (float)view / contentHeight);
            float top = bodyTop + (view - bar) * scroll / (contentHeight - view);
            Fill(g, new RectangleF(width - S(7), top + S(3), S(4), bar - S(6)), S(2), Line);
        }
    }

    /// <summary>The interactive element under a point; body elements only below the fixed header.</summary>
    int At(Point p)
    {
        for (int i = elements.Count - 1; i >= 0; i--) {
            var e = elements[i];
            if ((e.Click != null || e.Drag != null) && e.Bounds.Contains(p) && (!e.Body || p.Y >= bodyTop)) return i;
        }
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (dragging != null) { dragging(e.X); return; }
        int i = At(e.Location);
        if (i == hover) return;
        hover = i;
        Cursor = i >= 0 ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (dragging != null || hover == -1) return;
        hover = -1;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        int i = At(e.Location);
        if (i < 0 || elements[i].Drag is not { } drag) return;
        dragging = drag;
        Capture = true;
        drag(e.X);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (dragging is { } drag) {
            dragging = null;
            Capture = false;
            drag(Released);
            return;
        }
        if (e.Button != MouseButtons.Left) return;
        int i = At(e.Location);
        if (i >= 0) elements[i].Click?.Invoke();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        int max = Math.Max(0, contentHeight - (ClientSize.Height - bodyTop));
        int next = Math.Clamp(scroll - e.Delta * S(48) / SystemInformation.MouseWheelScrollDelta, 0, max);
        if (next == scroll) return;
        scroll = next;
        Rebuild();
        hover = At(e.Location);
    }

    /// <summary>The window at a fixed scale (--window-preview): as tall as its content, or as tall
    /// as the given height at 96 DPI.</summary>
    public Bitmap Render(float factor, int? height = null)
    {
        scale = factor;
        fonts?.Dispose();
        fonts = new Ui.Fonts(factor);
        ClientSize = new Size(S(WidthAt96Dpi), S(height ?? 800));
        Rebuild();
        if (height == null) ClientSize = new Size(S(WidthAt96Dpi), bodyTop + contentHeight);
        Rebuild();
        var bitmap = new Bitmap(ClientSize.Width, ClientSize.Height);
        using (var g = Graphics.FromImage(bitmap)) {
            g.Clear(Back);
            OnPaint(new PaintEventArgs(g, ClientRectangle));
        }
        return bitmap;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { switcher.Changed -= OnChanged; fonts?.Dispose(); }
        base.Dispose(disposing);
    }
}
