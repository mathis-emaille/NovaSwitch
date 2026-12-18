using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using static Ui;

enum FlyKind { Section, Choice, Option, Toggle, Footer }

sealed record FlyItem(FlyKind Kind, string Text, string? Value = null, bool On = false,
                      Action? Click = null, bool Accent = false);

/// <summary>
/// Tray panel in the Windows 11 flyout style. It stays where it opened, resizes smoothly from its
/// anchored edge, and closes on a click outside, Esc, or a second tray click.
/// </summary>
sealed class Flyout : Form
{
    const int PanelWidth = 320;
    const double OpenMs = 140, ResizeMs = 160;
    readonly Bitmap logo;
    readonly List<(Rectangle Rect, FlyItem Item)> hits = new();
    readonly System.Windows.Forms.Timer anim = new() { Interval = 8 };
    IReadOnlyList<FlyItem> items = Array.Empty<FlyItem>();
    string status = "";
    Color dot = Idle;
    int hover = -1;
    long hiddenAt;
    Ui.Fonts? fonts;

    // Placement, fixed while the panel is open.
    int anchorX, anchorEdge;
    bool fromTop;
    // Running animation: window height from h0 to h1 and opacity from o0 to 1.
    long animStart;
    double animMs;
    int h0, h1;
    double o0;

    public Flyout(Icon icon)
    {
        using var big = new Icon(icon, 128, 128);
        logo = big.ToBitmap();
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Back;
        DoubleBuffered = true;
        anim.Tick += (_, _) => Step();
    }

    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x80; return p; } // WS_EX_TOOLWINDOW: no Alt+Tab entry
    }

    float? scale; // set by Preview to render at a fixed scale
    float Factor => scale ?? DeviceDpi / 96f;
    int S(float v) => (int)Math.Round(v * Factor);

    void Fonts()
    {
        fonts?.Dispose();
        fonts = new Ui.Fonts(Factor);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Fonts();
        DarkFrame(Handle);
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e) { base.OnDpiChanged(e); Fonts(); ResizeTo(Measure(), false); }

    public void SetStatus(string text, Color color)
    {
        status = text; dot = color;
        if (Visible) Invalidate();
    }

    public void SetItems(IReadOnlyList<FlyItem> list)
    {
        items = list;
        if (Visible) ResizeTo(Measure(), true);
    }

    public void Toggle()
    {
        if (Visible) { Dismiss(); return; }
        if (Environment.TickCount64 - hiddenAt < 250) return; // this click is the one that closed it
        CreateControl();
        int height = Measure();
        Pin(height);
        hover = -1;
        Opacity = 0;
        Apply(height);
        Show();
        Activate();
        SetForegroundWindow(Handle);
        Start(height, height, 0, OpenMs);
    }

    void Pin(int height)
    {
        var screen = Screen.FromPoint(Cursor.Position);
        var wa = screen.WorkingArea;
        int margin = S(12), width = S(PanelWidth);
        anchorX = Math.Clamp(Cursor.Position.X - width / 2, wa.Left + margin, wa.Right - width - margin);
        fromTop = wa.Top > screen.Bounds.Top; // taskbar at the top of the screen
        anchorEdge = fromTop ? wa.Top + margin : wa.Bottom - margin;
    }

    /// <summary>Sets the window height, keeping the anchored edge (next to the taskbar) still.</summary>
    void Apply(int height)
    {
        var bounds = new Rectangle(anchorX, fromTop ? anchorEdge : anchorEdge - height, S(PanelWidth), height);
        if (Bounds != bounds) Bounds = bounds;
    }

    void ResizeTo(int height, bool smooth)
    {
        if (!smooth || Height == height) { anim.Stop(); Opacity = 1; Apply(height); Invalidate(); return; }
        Start(Height, height, Opacity, ResizeMs);
    }

    void Start(int from, int to, double opacity, double ms)
    {
        h0 = from; h1 = to; o0 = opacity; animMs = ms;
        animStart = Environment.TickCount64;
        anim.Start();
        Step();
    }

    void Step()
    {
        double t = Math.Min(1, (Environment.TickCount64 - animStart) / animMs);
        double e = 1 - Math.Pow(1 - t, 3); // ease-out cubic
        Opacity = o0 + (1 - o0) * e;
        Apply((int)Math.Round(h0 + (h1 - h0) * e));
        Invalidate();
        if (t >= 1) anim.Stop();
    }

    void Dismiss()
    {
        anim.Stop();
        Hide();
        hiddenAt = Environment.TickCount64;
        hover = -1;
    }

    protected override void OnDeactivate(EventArgs e) { base.OnDeactivate(e); if (Visible) Dismiss(); }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape) { Dismiss(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    int HeaderHeight => S(64);

    /// <summary>Lays items out top-down in a panel that is always drawn at its full height.</summary>
    int Measure()
    {
        hits.Clear();
        int w = S(PanelWidth), pad = S(6), y = HeaderHeight + S(6);
        var footer = items.Where(i => i.Kind == FlyKind.Footer).ToList();
        foreach (var item in items.Where(i => i.Kind != FlyKind.Footer))
        {
            int h = item.Kind switch {
                FlyKind.Section => S(30), FlyKind.Choice => S(50), FlyKind.Option => S(34), _ => S(40)
            };
            hits.Add((new Rectangle(pad, y, w - pad * 2, h), item));
            y += h;
        }
        y += S(10);
        int fy = y + S(6), fh = S(32), fw = (w - pad * 2) / Math.Max(1, footer.Count);
        for (int i = 0; i < footer.Count; i++)
            hits.Add((new Rectangle(pad + i * fw, fy, fw, fh), footer[i]));
        return fy + fh + S(8);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = hits.FindIndex(h => h.Rect.Contains(e.Location) && h.Item.Click != null);
        if (i != hover) { hover = i; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || anim.Enabled && Opacity < 1) return;
        var hit = hits.FirstOrDefault(h => h.Rect.Contains(e.Location));
        hit.Item?.Click?.Invoke();
    }

    static void Write(Graphics g, string s, Font f, Color c, Rectangle r, TextFormatFlags extra = 0) =>
        WriteOn(g, s, f, c, Back, r, extra);

    protected override void OnPaint(PaintEventArgs e)
    {
        if (fonts == null) Fonts();
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        int w = ClientSize.Width, side = S(18);

        // Header: logo, name and live state.
        int ls = S(28);
        g.DrawImage(logo, new Rectangle(side, (HeaderHeight - ls) / 2, ls, ls));
        int tx = side + ls + S(12);
        Write(g, "NovaSwitch", fonts!.Semibold, Ink, new Rectangle(tx, S(13), w - tx - side, S(20)));
        Fill(g, new RectangleF(tx + S(1), S(39), S(6), S(6)), S(3), dot);
        Write(g, status, fonts!.Small, Muted, new Rectangle(tx + S(12), S(32), w - tx - S(12) - side, S(20)));
        using (var pen = new Pen(Line)) g.DrawLine(pen, 0, HeaderHeight, w, HeaderHeight);

        int footerTop = int.MaxValue;
        for (int i = 0; i < hits.Count; i++)
        {
            var (r, item) = hits[i];
            bool hot = i == hover;
            var bg = hot ? Hover : Back;
            if (hot) Fill(g, new RectangleF(r.X, r.Y + S(2), r.Width, r.Height - S(4)), S(5), Hover);
            int x = r.X + S(12), right = r.Right - S(12);
            switch (item.Kind)
            {
                case FlyKind.Section:
                    Write(g, item.Text, fonts!.Small, Faint, new Rectangle(x, r.Y + S(8), r.Width, r.Height - S(8)));
                    break;
                case FlyKind.Choice:
                    // Label on the first line, chosen output below: both stay readable in every language.
                    WriteOn(g, item.Text, fonts!.Regular, Ink, bg, new Rectangle(x, r.Y + S(5), right - x - S(20), S(22)));
                    WriteOn(g, item.Value ?? "—", fonts!.Small, Muted, bg, new Rectangle(x, r.Y + S(25), right - x - S(20), S(18)));
                    Chevron(g, right - S(4), r.Y + r.Height / 2f, item.On, Factor);
                    break;
                case FlyKind.Option:
                    WriteOn(g, item.Text, fonts!.Regular, item.On ? Ink : Muted, bg, new Rectangle(x + S(14), r.Y, right - x - S(40), r.Height));
                    if (item.On) Check(g, right - S(6), r.Y + r.Height / 2f, Factor);
                    break;
                case FlyKind.Toggle:
                    WriteOn(g, item.Text, fonts!.Regular, Ink, bg, new Rectangle(x, r.Y, right - x - S(50), r.Height));
                    Switch(g, new RectangleF(right - S(40), r.Y + r.Height / 2f - S(10), S(40), S(20)), item.On, Factor);
                    break;
                case FlyKind.Footer:
                    footerTop = Math.Min(footerTop, r.Y);
                    WriteOn(g, item.Text, fonts!.Small, item.Accent ? Accent : hot ? Ink : Muted, bg, r, TextFormatFlags.HorizontalCenter);
                    break;
            }
        }
        if (footerTop != int.MaxValue)
            using (var pen = new Pen(Line)) g.DrawLine(pen, 0, footerTop - S(6), w, footerTop - S(6));
    }

    /// <summary>The panel with sample content and no personal data, for the README (--preview).</summary>
    public static Bitmap Preview(Icon icon)
    {
        using var f = new Flyout(icon) { scale = 2 };
        f.CreateControl();
        f.Fonts();
        var l = L10n.Current;
        f.SetStatus(l.ProfileA + " → Headphones (Arctis Nova Pro Wireless)", Green);
        f.items = new FlyItem[] {
            new(FlyKind.Choice, l.Mode, l.Auto, true, () => { }),
            new(FlyKind.Option, l.Auto, On: true, Click: () => { }),
            new(FlyKind.Option, l.ProfileA, Click: () => { }),
            new(FlyKind.Option, l.ProfileB, Click: () => { }),
            new(FlyKind.Option, l.Pause, Click: () => { }),
            new(FlyKind.Toggle, l.StartWithWindows, On: true, Click: () => { }),
            new(FlyKind.Footer, l.Open, Accent: true, Click: () => { }),
            new(FlyKind.Footer, l.Updates, Click: () => { }),
            new(FlyKind.Footer, l.Quit, Click: () => { }),
        };
        int height = f.Measure();
        f.ClientSize = new Size(f.S(PanelWidth), height);
        int w = f.ClientSize.Width;
        using var panel = new Bitmap(w, height);
        using (var pg = Graphics.FromImage(panel)) {
            pg.Clear(Back);
            f.OnPaint(new PaintEventArgs(pg, new Rectangle(0, 0, w, height)));
        }
        return Framed(panel, f.Factor);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { anim.Dispose(); logo.Dispose(); fonts?.Dispose(); }
        base.Dispose(disposing);
    }

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr hwnd);
}
