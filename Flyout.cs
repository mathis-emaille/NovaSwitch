using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

enum FlyKind { Section, Choice, Option, Toggle, Footer }

sealed record FlyItem(FlyKind Kind, string Text, string? Value = null, bool On = false,
                      Action? Click = null, bool Accent = false);

/// <summary>
/// Tray panel in the Windows 11 flyout style. It stays where it opened, resizes smoothly from its
/// anchored edge, and closes on a click outside, Esc, or a second tray click.
/// </summary>
sealed class Flyout : Form
{
    public static readonly Color Back = Color.FromArgb(28, 28, 32);
    static readonly Color Hover = Color.FromArgb(40, 40, 46);
    static readonly Color Line = Color.FromArgb(48, 48, 56);
    static readonly Color Ink = Color.FromArgb(240, 240, 244);
    static readonly Color Muted = Color.FromArgb(150, 150, 162);
    static readonly Color Faint = Color.FromArgb(104, 104, 116);
    public static readonly Color Accent = Color.FromArgb(118, 124, 250);   // between the logo's blue and violet
    public static readonly Color Green = Color.FromArgb(74, 222, 128);
    public static readonly Color Amber = Color.FromArgb(245, 158, 11);
    public static readonly Color Red = Color.FromArgb(248, 113, 113);
    public static readonly Color Idle = Faint;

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
    Font? regular, semibold, small;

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
        regular?.Dispose(); semibold?.Dispose(); small?.Dispose();
        string family;
        using (var probe = new Font("Segoe UI Variable Text", 10))
            family = probe.Name == "Segoe UI Variable Text" ? probe.Name : "Segoe UI";
        string strong = family == "Segoe UI" ? "Segoe UI Semibold" : "Segoe UI Variable Text Semibold";
        // Pixel sizes scaled by hand, so the panel and its --preview render follow the same scale.
        float body = 13f * Factor, note = 11.3f * Factor;
        regular = new Font(family, body, FontStyle.Regular, GraphicsUnit.Pixel);
        semibold = new Font(strong, body, FontStyle.Regular, GraphicsUnit.Pixel);
        if (semibold.Name != strong) { semibold.Dispose(); semibold = new Font(family, body, FontStyle.Bold, GraphicsUnit.Pixel); }
        small = new Font(family, note, FontStyle.Regular, GraphicsUnit.Pixel);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Fonts();
        try {
            int dark = 1, round = 2, border = Line.R | Line.G << 8 | Line.B << 16;
            DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int));
            DwmSetWindowAttribute(Handle, 33, ref round, sizeof(int));
            DwmSetWindowAttribute(Handle, 34, ref border, sizeof(int));
        } catch (DllNotFoundException) { } catch (EntryPointNotFoundException) { }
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

    static GraphicsPath Round(RectangleF r, float radius)
    {
        var p = new GraphicsPath();
        float d = Math.Max(1, radius * 2);
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    static void Fill(Graphics g, RectangleF r, float radius, Color c)
    {
        using var b = new SolidBrush(c);
        using var p = Round(r, radius);
        g.FillPath(b, p);
    }

    static void Write(Graphics g, string s, Font f, Color c, Rectangle r, TextFormatFlags extra = 0) =>
        TextRenderer.DrawText(g, s, f, r, c, Back, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | extra);

    static void WriteOn(Graphics g, string s, Font f, Color c, Color bg, Rectangle r, TextFormatFlags extra = 0) =>
        TextRenderer.DrawText(g, s, f, r, c, bg, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | extra);

    protected override void OnPaint(PaintEventArgs e)
    {
        if (regular == null) Fonts();
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        int w = ClientSize.Width, side = S(18);

        // Header: logo, name and live state.
        int ls = S(28);
        g.DrawImage(logo, new Rectangle(side, (HeaderHeight - ls) / 2, ls, ls));
        int tx = side + ls + S(12);
        Write(g, "NovaSwitch", semibold!, Ink, new Rectangle(tx, S(13), w - tx - side, S(20)));
        Fill(g, new RectangleF(tx + S(1), S(39), S(6), S(6)), S(3), dot);
        Write(g, status, small!, Muted, new Rectangle(tx + S(12), S(32), w - tx - S(12) - side, S(20)));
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
                    Write(g, item.Text, small!, Faint, new Rectangle(x, r.Y + S(8), r.Width, r.Height - S(8)));
                    break;
                case FlyKind.Choice:
                    // Label on the first line, chosen output below: both stay readable in every language.
                    WriteOn(g, item.Text, regular!, Ink, bg, new Rectangle(x, r.Y + S(5), right - x - S(20), S(22)));
                    WriteOn(g, item.Value ?? "—", small!, Muted, bg, new Rectangle(x, r.Y + S(25), right - x - S(20), S(18)));
                    Chevron(g, right - S(4), r.Y + r.Height / 2f, item.On);
                    break;
                case FlyKind.Option:
                    WriteOn(g, item.Text, regular!, item.On ? Ink : Muted, bg, new Rectangle(x + S(14), r.Y, right - x - S(40), r.Height));
                    if (item.On) Check(g, right - S(6), r.Y + r.Height / 2f);
                    break;
                case FlyKind.Toggle:
                    WriteOn(g, item.Text, regular!, Ink, bg, new Rectangle(x, r.Y, right - x - S(50), r.Height));
                    Switch(g, new RectangleF(right - S(40), r.Y + r.Height / 2f - S(10), S(40), S(20)), item.On, bg);
                    break;
                case FlyKind.Footer:
                    footerTop = Math.Min(footerTop, r.Y);
                    WriteOn(g, item.Text, small!, item.Accent ? Accent : hot ? Ink : Muted, bg, r, TextFormatFlags.HorizontalCenter);
                    break;
            }
        }
        if (footerTop != int.MaxValue)
            using (var pen = new Pen(Line)) g.DrawLine(pen, 0, footerTop - S(6), w, footerTop - S(6));
    }

    void Chevron(Graphics g, float x, float y, bool open)
    {
        float s = S(3.5f);
        using var pen = new Pen(Faint, S(1.4f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        float d = open ? -1 : 1;
        g.DrawLines(pen, new[] { new PointF(x - s, y - d * s / 2), new PointF(x, y + d * s / 2), new PointF(x + s, y - d * s / 2) });
    }

    void Check(Graphics g, float x, float y)
    {
        float s = S(5);
        using var pen = new Pen(Accent, S(1.6f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(pen, new[] { new PointF(x - s, y), new PointF(x - s * .35f, y + s * .65f), new PointF(x + s * .9f, y - s * .7f) });
    }

    void Switch(Graphics g, RectangleF r, bool on, Color bg)
    {
        using var path = Round(r, r.Height / 2);
        if (on) {
            using var b = new SolidBrush(Accent);
            g.FillPath(b, path);
        } else {
            using var pen = new Pen(Muted, S(1.2f));
            g.DrawPath(pen, path);
        }
        float k = on ? S(12) : S(10);
        float kx = on ? r.Right - S(4) - k : r.X + S(5);
        Fill(g, new RectangleF(kx, r.Y + (r.Height - k) / 2, k, k), k / 2, on ? Color.White : Muted);
    }

    /// <summary>Renders the panel with sample content, for docs and visual checks (--preview).</summary>
    public static Bitmap Preview(Icon icon)
    {
        using var f = new Flyout(icon) { scale = 2 };
        f.CreateControl();
        f.Fonts();
        var l = L10n.Current;
        f.SetStatus(l.Connected + " → Arctis Nova Pro Wireless", Green);
        f.items = new FlyItem[] {
            new(FlyKind.Section, l.AudioOutput),
            new(FlyKind.Choice, l.WhenConnected, "Arctis Nova Pro Wireless", Click: () => { }),
            new(FlyKind.Choice, l.WhenDisconnected, "Speakers (Realtek Audio)", true, () => { }),
            new(FlyKind.Option, "Speakers (Realtek Audio)", On: true, Click: () => { }),
            new(FlyKind.Option, "Arctis Nova Pro Wireless", Click: () => { }),
            new(FlyKind.Section, l.Options),
            new(FlyKind.Choice, l.Language, l.Automatic, Click: () => { }),
            new(FlyKind.Toggle, l.AutoSwitch, On: true, Click: () => { }),
            new(FlyKind.Toggle, l.StartWithWindows, On: true, Click: () => { }),
            new(FlyKind.Toggle, l.UsageStats, Click: () => { }),
            new(FlyKind.Footer, string.Format(l.Install, "v1.1.0"), Accent: true, Click: () => { }),
            new(FlyKind.Footer, l.Refresh, Click: () => { }),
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
        // Frame it like the real window: transparent margin, soft shadow, rounded corners, border.
        int m = f.S(24), radius = f.S(8);
        var bmp = new Bitmap(w + m * 2, height + m * 2);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);
        for (int i = 12; i >= 1; i--) {
            float spread = f.S(i * 1.5f);
            var r = new RectangleF(m - spread, m - spread + f.S(6), w + spread * 2, height + spread * 2);
            Fill(g, r, radius + spread, Color.FromArgb(4, 0, 0, 0));
        }
        var box = new RectangleF(m, m, w, height);
        using (var clip = Round(box, radius)) {
            g.SetClip(clip);
            g.DrawImage(panel, m, m);
            g.ResetClip();
            using var pen = new Pen(Line, f.S(1));
            g.DrawPath(pen, clip);
        }
        return bmp;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { anim.Dispose(); logo.Dispose(); regular?.Dispose(); semibold?.Dispose(); small?.Dispose(); }
        base.Dispose(disposing);
    }

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr hwnd);
}
