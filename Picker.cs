using static Ui;

sealed record PickItem(string Text, string? Value, bool Header = false, bool Selected = false);

/// <summary>
/// Drop-down list under a row of the window, with a search box for long lists (Sonar has hundreds of
/// game presets). It closes when it loses focus, on Esc, or once something is picked.
/// </summary>
sealed class Picker : Form
{
    readonly PickItem[] all;
    PickItem[] shown;
    readonly Action<PickItem> pick;
    readonly TextBox? search;
    readonly Ui.Fonts fonts;
    readonly float k;
    readonly int rowH, top;
    int scroll, hover = -1;
    bool done;

    int S(float v) => (int)Math.Round(v * k);

    public Picker(Form owner, Rectangle anchor, PickItem[] items, Ui.Fonts fonts, float k, Action<PickItem> pick, string? searchHint)
    {
        all = shown = items;
        this.pick = pick; this.fonts = fonts; this.k = k;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        BackColor = Card;
        DoubleBuffered = true;
        KeyPreview = true;
        Owner = owner;
        rowH = S(34);
        if (searchHint != null) {
            search = new TextBox { BorderStyle = BorderStyle.None, BackColor = Hover, ForeColor = Ink, Font = fonts.Regular, PlaceholderText = searchHint };
            search.TextChanged += (_, _) => Filter();
            Controls.Add(search);
            top = S(46);
        }
        var wa = Screen.FromRectangle(anchor).WorkingArea;
        int h = Math.Min(top + items.Length * rowH + S(8), S(400));
        int y = anchor.Bottom + S(4);
        if (y + h > wa.Bottom) y = Math.Max(wa.Top, anchor.Top - h - S(4));
        Bounds = new Rectangle(Math.Clamp(anchor.X, wa.Left, wa.Right - anchor.Width), y, anchor.Width, h);
        search?.SetBounds(S(22), S(14), anchor.Width - S(44), S(20));
        int selected = Array.FindIndex(items, i => i.Selected);
        if (selected >= 0) scroll = Clamp(selected * rowH - (h - top) / 2);
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); DarkFrame(Handle); }
    protected override void OnShown(EventArgs e) { base.OnShown(e); search?.Focus(); }
    protected override void OnDeactivate(EventArgs e) { base.OnDeactivate(e); if (!done) { done = true; Close(); } }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape) { Close(); return true; }
        if (keyData == Keys.Enter && shown.FirstOrDefault(i => !i.Header) is { } first) { Choose(first); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    void Filter()
    {
        string q = search!.Text.Trim();
        shown = q.Length == 0 ? all : all.Where(i => !i.Header && i.Text.Contains(q, StringComparison.CurrentCultureIgnoreCase)).ToArray();
        scroll = 0; hover = -1;
        Invalidate();
    }

    int Clamp(int value) => Math.Clamp(value, 0, Math.Max(0, shown.Length * rowH + S(8) - (ClientSize.Height - top)));

    int At(Point p) => p.Y < top ? -1 : (p.Y - top - S(4) + scroll) / rowH is var i && i < shown.Length ? i : -1;

    protected override void OnMouseWheel(MouseEventArgs e) { scroll = Clamp(scroll - e.Delta * rowH * 3 / 120); Invalidate(); }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = At(e.Location);
        if (i >= 0 && shown[i].Header) i = -1;
        if (i != hover) { hover = i; Invalidate(); }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        int i = At(e.Location);
        if (e.Button == MouseButtons.Left && i >= 0) Choose(shown[i]);
    }

    void Choose(PickItem item)
    {
        if (item.Header || done) return;
        done = true;
        Close();
        pick(item);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int w = ClientSize.Width;
        if (search != null) {
            Fill(g, new RectangleF(S(10), S(8), w - S(20), S(32)), S(6), Hover);
            g.SetClip(new Rectangle(0, top, w, ClientSize.Height - top));
        }
        int first = Math.Max(0, (scroll - S(4)) / rowH);
        for (int i = first; i < shown.Length; i++)
        {
            int y = top + S(4) + i * rowH - scroll;
            if (y > ClientSize.Height) break;
            var item = shown[i];
            var r = new Rectangle(S(6), y, w - S(12), rowH);
            var bg = i == hover ? Hover : Card;
            if (i == hover) Fill(g, r, S(5), Hover);
            if (item.Header)
                WriteOn(g, item.Text, fonts.Small, Faint, Card, new Rectangle(r.X + S(10), r.Y + S(6), r.Width - S(20), r.Height - S(6)));
            else {
                WriteOn(g, item.Text, fonts.Regular, item.Selected ? Ink : Muted, bg, new Rectangle(r.X + S(12), r.Y, r.Width - S(44), r.Height));
                if (item.Selected) Check(g, r.Right - S(16), r.Y + r.Height / 2f, k);
            }
        }
        int content = shown.Length * rowH + S(8), view = ClientSize.Height - top;
        if (content > view) {
            float bar = Math.Max(S(24), view * (float)view / content);
            float by = top + (view - bar) * scroll / (content - view);
            Fill(g, new RectangleF(w - S(5), by + S(2), S(3), bar - S(4)), S(1.5f), Line);
        }
    }
}
