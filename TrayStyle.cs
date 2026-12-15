using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

static class TrayStyle
{
    static readonly Color Back = Color.FromArgb(18, 28, 31);
    static readonly Color Hover = Color.FromArgb(29, 52, 56);
    static readonly Color Line = Color.FromArgb(40, 62, 66);
    static readonly Color Accent = Color.FromArgb(38, 198, 186);
    static readonly Color Text = Color.FromArgb(228, 240, 240);
    static readonly Color Muted = Color.FromArgb(128, 160, 162);
    static readonly Font Regular = Pick(FontStyle.Regular);
    static readonly Font Bold = Pick(FontStyle.Bold);
    static readonly Renderer Shared = new();

    static Font Pick(FontStyle style)
    {
        var font = new Font("Segoe UI Variable Text", 9.5f, style, GraphicsUnit.Point);
        if (font.Name == "Segoe UI Variable Text") return font;
        font.Dispose();
        return new Font("Segoe UI", 9.5f, style, GraphicsUnit.Point);
    }

    public static void Apply(ToolStripDropDown menu)
    {
        Style(menu);
        menu.ShowItemToolTips = false;
    }

    static void Style(ToolStrip strip)
    {
        strip.Renderer = Shared;
        strip.BackColor = Back;
        strip.ForeColor = Text;
        strip.Font = Regular;
        strip.Padding = new Padding(4);
        if (strip is ToolStripDropDownMenu dd) { dd.ShowImageMargin = false; dd.ShowCheckMargin = true; }
        if (strip.IsHandleCreated) Frame(strip.Handle);
        strip.HandleCreated += (_, _) => Frame(strip.Handle);
        foreach (ToolStripItem item in strip.Items) Item(item);
        strip.ItemAdded += (_, e) => Item(e.Item);
    }

    static void Item(ToolStripItem? item)
    {
        if (item == null) return;
        item.ForeColor = Text;
        item.Padding = new Padding(item.Padding.Left, 3, item.Padding.Right, 3);
        if (item is ToolStripMenuItem mi && mi.DropDown.Renderer != Shared) Style(mi.DropDown);
    }

    static void Frame(IntPtr hwnd)
    {
        try {
            int dark = 1, round = 3, border = Line.R | Line.G << 8 | Line.B << 16;
            DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));
            DwmSetWindowAttribute(hwnd, 33, ref round, sizeof(int));
            DwmSetWindowAttribute(hwnd, 34, ref border, sizeof(int));
        } catch (DllNotFoundException) { } catch (EntryPointNotFoundException) { }
    }

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    static GraphicsPath Rounded(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Max(1, radius * 2);
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    sealed class Renderer : ToolStripProfessionalRenderer
    {
        public Renderer() { RoundedEdges = false; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) =>
            e.Graphics.Clear(Back);

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using var pen = new Pen(Line);
            e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected || !e.Item.Enabled) return;
            var s = e.ToolStrip!;
            int inset = s.LogicalToDeviceUnits(4);
            var r = new Rectangle(inset, 1, e.Item.Width - inset * 2, e.Item.Height - 2);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var fill = new SolidBrush(Hover);
            using var path = Rounded(r, s.LogicalToDeviceUnits(4));
            g.FillPath(fill, path);
            int w = s.LogicalToDeviceUnits(3), h = r.Height / 2;
            using var bar = new SolidBrush(Accent);
            using var pill = Rounded(new Rectangle(r.X, r.Y + (r.Height - h) / 2, w, h), w / 2);
            g.FillPath(bar, pill);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = !e.Item.Enabled ? Muted : e.Item.Selected ? Color.White : Text;
            if (!e.Item.Enabled) e.TextFont = Bold;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int inset = e.ToolStrip!.LogicalToDeviceUnits(12), y = e.Item.Height / 2;
            using var pen = new Pen(Line);
            e.Graphics.DrawLine(pen, inset, y, e.Item.Width - inset, y);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = e.ImageRectangle;
            int size = Math.Min(r.Width, r.Height);
            var box = new RectangleF(r.X + (r.Width - size) / 2f, r.Y + (r.Height - size) / 2f, size, size);
            using var pen = new Pen(Accent, Math.Max(1.5f, size / 8f)) {
                StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
            };
            g.DrawLines(pen, new[] {
                new PointF(box.X + size * .2f, box.Y + size * .52f),
                new PointF(box.X + size * .42f, box.Y + size * .74f),
                new PointF(box.X + size * .8f, box.Y + size * .3f)
            });
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item?.Selected == true ? Accent : Muted;
            base.OnRenderArrow(e);
        }
    }
}
