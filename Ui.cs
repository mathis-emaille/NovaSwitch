using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

/// <summary>Palette and drawing helpers shared by the tray panel and the window. Everything is drawn by
/// hand: no child controls, so a window costs one handle and a few fonts.</summary>
static class Ui
{
    public static readonly Color Back = Color.FromArgb(28, 28, 32);
    public static readonly Color Card = Color.FromArgb(35, 35, 41);
    public static readonly Color Hover = Color.FromArgb(44, 44, 52);
    public static readonly Color Line = Color.FromArgb(48, 48, 56);
    public static readonly Color Ink = Color.FromArgb(240, 240, 244);
    public static readonly Color Muted = Color.FromArgb(150, 150, 162);
    public static readonly Color Faint = Color.FromArgb(104, 104, 116);
    public static readonly Color Accent = Color.FromArgb(118, 124, 250);   // between the logo's blue and violet
    public static readonly Color Green = Color.FromArgb(74, 222, 128);
    public static readonly Color Amber = Color.FromArgb(245, 158, 11);
    public static readonly Color Red = Color.FromArgb(248, 113, 113);
    public static readonly Color Idle = Faint;

    public static Color ColorOf(State state) => state switch {
        State.ProfileA => Green, State.ProfileB => Amber, State.Error => Red, _ => Idle
    };

    public static GraphicsPath Round(RectangleF r, float radius)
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

    public static void Fill(Graphics g, RectangleF r, float radius, Color c)
    {
        using var b = new SolidBrush(c);
        using var p = Round(r, radius);
        g.FillPath(b, p);
    }

    public static void Stroke(Graphics g, RectangleF r, float radius, Color c, float width)
    {
        using var pen = new Pen(c, width);
        using var p = Round(r, radius);
        g.DrawPath(pen, p);
    }

    public static void WriteOn(Graphics g, string s, Font f, Color c, Color bg, Rectangle r, TextFormatFlags extra = 0) =>
        TextRenderer.DrawText(g, s, f, r, c, bg, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | extra);

    public static void Chevron(Graphics g, float x, float y, bool open, float k)
    {
        float s = 3.5f * k;
        using var pen = new Pen(Faint, 1.4f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        float d = open ? -1 : 1;
        g.DrawLines(pen, new[] { new PointF(x - s, y - d * s / 2), new PointF(x, y + d * s / 2), new PointF(x + s, y - d * s / 2) });
    }

    public static void Check(Graphics g, float x, float y, float k)
    {
        float s = 5 * k;
        using var pen = new Pen(Accent, 1.6f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(pen, new[] { new PointF(x - s, y), new PointF(x - s * .35f, y + s * .65f), new PointF(x + s * .9f, y - s * .7f) });
    }

    public static void Switch(Graphics g, RectangleF r, bool on, float k)
    {
        using var path = Round(r, r.Height / 2);
        if (on) {
            using var b = new SolidBrush(Accent);
            g.FillPath(b, path);
        } else {
            using var pen = new Pen(Muted, 1.2f * k);
            g.DrawPath(pen, path);
        }
        float knob = r.Height * (on ? 0.6f : 0.5f);
        float kx = on ? r.Right - r.Height / 5 - knob : r.X + r.Height / 4;
        Fill(g, new RectangleF(kx, r.Y + (r.Height - knob) / 2, knob, knob), knob / 2, on ? Color.White : Muted);
    }

    /// <summary>Headset glyph: headband and two ear cups, centred on (cx, cy), size s across.</summary>
    public static void Headset(Graphics g, float cx, float cy, float s, Color c)
    {
        using var pen = new Pen(c, s * 0.09f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        float r = s * 0.38f;
        g.DrawArc(pen, cx - r, cy - r * 0.95f, r * 2, r * 2, 180, 180);
        g.DrawLine(pen, cx - r, cy + r * 0.05f, cx - r, cy + r * 0.3f);
        g.DrawLine(pen, cx + r, cy + r * 0.05f, cx + r, cy + r * 0.3f);
        float cw = s * 0.2f, ch = s * 0.34f;
        Fill(g, new RectangleF(cx - r - cw * 0.55f, cy + r * 0.05f, cw, ch), cw * 0.4f, c);
        Fill(g, new RectangleF(cx + r - cw * 0.45f, cy + r * 0.05f, cw, ch), cw * 0.4f, c);
    }

    /// <summary>Speaker glyph, crossed out when muted.</summary>
    public static void Speaker(Graphics g, float cx, float cy, float s, Color c, bool muted)
    {
        using var brush = new SolidBrush(c);
        float h = s * 0.5f;
        g.FillPolygon(brush, new[] {
            new PointF(cx - s * 0.45f, cy - h * 0.35f), new PointF(cx - s * 0.2f, cy - h * 0.35f),
            new PointF(cx + s * 0.05f, cy - h), new PointF(cx + s * 0.05f, cy + h),
            new PointF(cx - s * 0.2f, cy + h * 0.35f), new PointF(cx - s * 0.45f, cy + h * 0.35f) });
        using var pen = new Pen(c, s * 0.1f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        if (muted) {
            g.DrawLine(pen, cx + s * 0.2f, cy - s * 0.2f, cx + s * 0.5f, cy + s * 0.2f);
            g.DrawLine(pen, cx + s * 0.5f, cy - s * 0.2f, cx + s * 0.2f, cy + s * 0.2f);
        } else {
            g.DrawArc(pen, cx - s * 0.1f, cy - s * 0.25f, s * 0.5f, s * 0.5f, -50, 100);
        }
    }

    /// <summary>The fonts of one scale. Pixel sizes scaled by hand, so --preview renders at any scale.</summary>
    public sealed class Fonts : IDisposable
    {
        public readonly Font Regular, Semibold, Small, Title;

        public Fonts(float factor)
        {
            string family;
            using (var probe = new Font("Segoe UI Variable Text", 10))
                family = probe.Name == "Segoe UI Variable Text" ? probe.Name : "Segoe UI";
            string strong = family == "Segoe UI" ? "Segoe UI Semibold" : "Segoe UI Variable Text Semibold";
            Regular = new Font(family, 13f * factor, FontStyle.Regular, GraphicsUnit.Pixel);
            Semibold = Make(strong, family, 13f * factor);
            Small = new Font(family, 11.3f * factor, FontStyle.Regular, GraphicsUnit.Pixel);
            Title = Make(strong, family, 21f * factor);
        }

        static Font Make(string strong, string family, float px)
        {
            var f = new Font(strong, px, FontStyle.Regular, GraphicsUnit.Pixel);
            if (f.Name == strong) return f;
            f.Dispose();
            return new Font(family, px, FontStyle.Bold, GraphicsUnit.Pixel);
        }

        public void Dispose() { Regular.Dispose(); Semibold.Dispose(); Small.Dispose(); Title.Dispose(); }
    }

    /// <summary>A rendering framed like a Windows 11 window: transparent margin, soft shadow, rounded
    /// corners and a thin border. Used for the README pictures.</summary>
    public static Bitmap Framed(Bitmap content, float k)
    {
        int w = content.Width, h = content.Height, margin = (int)(24 * k);
        float radius = 8 * k;
        var framed = new Bitmap(w + margin * 2, h + margin * 2);
        using var g = Graphics.FromImage(framed);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);
        for (int i = 12; i >= 1; i--) {
            float spread = i * 1.5f * k;
            Fill(g, new RectangleF(margin - spread, margin - spread + 6 * k, w + spread * 2, h + spread * 2),
                radius + spread, Color.FromArgb(4, 0, 0, 0));
        }
        using var clip = Round(new RectangleF(margin, margin, w, h), radius);
        g.SetClip(clip);
        g.DrawImage(content, margin, margin);
        g.ResetClip();
        using var pen = new Pen(Line, k);
        g.DrawPath(pen, clip);
        return framed;
    }

    /// <summary>Dark title bar, rounded corners and a thin border (Windows 11; ignored elsewhere).</summary>
    public static void DarkFrame(IntPtr handle)
    {
        try {
            int dark = 1, round = 2, border = Line.R | Line.G << 8 | Line.B << 16, caption = Back.R | Back.G << 8 | Back.B << 16;
            DwmSetWindowAttribute(handle, 20, ref dark, sizeof(int));
            DwmSetWindowAttribute(handle, 33, ref round, sizeof(int));
            DwmSetWindowAttribute(handle, 34, ref border, sizeof(int));
            DwmSetWindowAttribute(handle, 35, ref caption, sizeof(int));
        } catch (DllNotFoundException) { } catch (EntryPointNotFoundException) { }
    }

    /// <summary>Gives memory back to Windows once a window is gone: a tray app should stay small while idle.</summary>
    public static void Trim()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        try { SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1); }
        catch (Exception) { }
    }

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    [DllImport("kernel32.dll")]
    static extern bool SetProcessWorkingSetSize(IntPtr process, nint min, nint max);
}
