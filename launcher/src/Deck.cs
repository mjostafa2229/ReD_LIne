using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace UniLauncher;

public enum Kind { Line, Toggle, Pick, Button }

/// One line of the menu. The menu holds no widgets: a row is a few functions, and the Deck draws and steers them.
public sealed class Row
{
    public Kind Kind;
    public string Label = "";
    public string Hint = "";
    public Func<bool>? Enabled;
    // Toggle
    public Func<bool> On = () => false;
    public Action<bool> SetOn = _ => { };
    // Pick
    public Func<string[]> Options = () => Array.Empty<string>();
    public Func<string> Get = () => "";
    public Action<string> Set = _ => { };
    // Button
    public string ButtonText = "";
    public Action Run = () => { };
    public Func<string>? Value;

    public bool Live => Kind != Kind.Line && (Enabled?.Invoke() ?? true);

    public static Row Pick(string label, string hint, Func<string[]> options, Func<string> get, Action<string> set) =>
        new() { Kind = Kind.Pick, Label = label, Hint = hint, Options = options, Get = get, Set = set };

    public static Row Toggle(string label, string hint, Func<bool> get, Action<bool> set) =>
        new() { Kind = Kind.Toggle, Label = label, Hint = hint, On = get, SetOn = set };

    public static Row Button(string label, string hint, string button, Action run, Func<string>? value = null) =>
        new() { Kind = Kind.Button, Label = label, Hint = hint, ButtonText = button, Run = run, Value = value };

    public static Row Line(string text) => new() { Kind = Kind.Line, Label = text };
}

public sealed class Section
{
    public string Name = "";
    public string Blurb = "";
    public Func<List<Row>> Rows = () => new();
}

/// The launcher's whole face, drawn by hand and steered by the mouse alone. Flat and hard-edged: one red line runs under the
/// top bar, rows are label, dotted leader, value. Every frame it draws the page and notes where each clickable thing is.
public sealed class Deck : Control
{
    static IBrush B(byte r, byte g, byte b, byte a = 255) => new SolidColorBrush(Color.FromArgb(a, r, g, b));
    static readonly IBrush Ink = B(13, 12, 11), Raised = B(24, 22, 20), Paper = B(234, 229, 219), Dim = B(133, 128, 120), Faint = B(72, 69, 64),
        Red = B(225, 37, 27), RedSoft = B(225, 37, 27, 70);
    static readonly Pen Rule = new(B(46, 43, 39), 1), RedPen = new(B(225, 37, 27), 2), Dots = new(B(72, 69, 64), 1, new DashStyle(new double[] { 1, 4 }, 0));
    static readonly Typeface Face = new("Bahnschrift, Segoe UI Variable Text, Inter, sans-serif");
    static readonly Typeface Heavy = new("Bahnschrift, Segoe UI Variable Display, Inter, sans-serif", FontStyle.Normal, FontWeight.Bold);
    static readonly Typeface Mono = new("Cascadia Mono, Consolas, DejaVu Sans Mono, monospace");

    const double Bar = 64, Foot = 76, Gap = 32, RowH = 36, Readout = 300;

    public List<Section> Sections { get; } = new();
    public Func<string> Status = () => "";
    public Func<bool> CanPlay = () => true;
    public Action Play = () => { };
    /// The support link in the footer.
    public Action? Support;
    int section;
    double scroll, content;
    List<Row> rows = new();
    readonly List<(Rect Box, Action Click, Row? Row)> hits = new();
    Point mouse = new(-1, -1);
    Row? hover;
    (Rect Anchor, string[] Items, string Current, Action<string> Choose, double Scroll)? popup;

    public Deck() { ClipToBounds = true; }

    public void Refresh()
    {
        rows = Sections.Count == 0 ? new() : Sections[section].Rows();
        InvalidateVisual();
    }

    public void Open(int index)
    {
        section = Math.Clamp(index, 0, Sections.Count - 1);
        scroll = 0;
        popup = null;
        Refresh();
    }

    // ----- the mouse -----

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        mouse = e.GetPosition(this);
        Cursor = popup != null || hits.Any(h => h.Box.Contains(mouse)) ? new Cursor(StandardCursorType.Hand) : Cursor.Default;
        InvalidateVisual();
    }

    protected override void OnPointerExited(PointerEventArgs e) { mouse = new(-1, -1); InvalidateVisual(); }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        var p = e.GetPosition(this);
        if (popup is { } pop)
        {
            popup = null;
            var rect = PopupBox(pop);
            if (rect.Contains(p))
            {
                var i = (int)((p.Y - rect.Y - 4 + pop.Scroll) / 30);
                if (i >= 0 && i < pop.Items.Length) pop.Choose(pop.Items[i]);
            }
            Refresh();
            return;
        }
        for (var i = hits.Count - 1; i >= 0; i--)
            if (hits[i].Box.Contains(p)) { hits[i].Click(); Refresh(); return; }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        if (popup is { } pop)
        {
            var max = Math.Max(0, pop.Items.Length * 30 + 8 - PopupBox(pop).Height);
            popup = pop with { Scroll = Math.Clamp(pop.Scroll - e.Delta.Y * 60, 0, max) };
        }
        else scroll = Math.Clamp(scroll - e.Delta.Y * 70, 0, Math.Max(0, content - (Bounds.Height - Bar - Foot - 40)));
        InvalidateVisual();
    }

    // ----- drawing -----

    static FormattedText Make(string s, double size, IBrush brush, Typeface? face = null, double max = 0)
    {
        var ft = new FormattedText(s, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, face ?? Face, size, brush);
        if (max > 0) { ft.MaxTextWidth = max; ft.MaxTextHeight = size * 1.5; ft.Trimming = TextTrimming.CharacterEllipsis; }
        return ft;
    }

    static double Write(DrawingContext c, string s, double x, double y, double size, IBrush brush, Typeface? face = null, double max = 0, bool right = false)
    {
        var ft = Make(s, size, brush, face, max);
        c.DrawText(ft, new Point(right ? x - ft.Width : x, y));
        return ft.Width;
    }

    bool Hot(Rect r) => popup == null && r.Contains(mouse);

    public override void Render(DrawingContext c)
    {
        hits.Clear();
        hover = null;
        var w = Bounds.Width; var h = Bounds.Height;
        c.FillRectangle(Ink, new Rect(0, 0, w, h));
        DrawList(c, w, h);
        DrawReadout(c, w, h);
        DrawBar(c, w);
        DrawFoot(c, w, h);
        if (popup is { } pop) DrawPopup(c, pop);
    }

    void DrawBar(DrawingContext c, double w)
    {
        c.FillRectangle(Ink, new Rect(0, 0, w, Bar));
        var x = Write(c, "ReD", Gap, 18, 26, Paper, Heavy);
        Write(c, "_LIne", Gap + x, 18, 26, Red, Heavy);
        var at = 250.0;
        for (var i = 0; i < Sections.Count; i++)
        {
            var name = Sections[i].Name.ToUpperInvariant();
            var tw = Make(name, 13.5, Paper, Heavy).Width;
            var box = new Rect(at - 12, 0, tw + 24, Bar);
            var on = i == section;
            Write(c, name, at, 22, 13.5, on ? Paper : Hot(box) ? Paper : Dim, Heavy);
            if (on) c.FillRectangle(Red, new Rect(at - 12, Bar - 7, tw + 24, 7));
            var index = i;
            hits.Add((box, () => Open(index), null));
            at += tw + 30;
        }
        c.FillRectangle(Red, new Rect(0, Bar - 2, w, 2));
    }

    void DrawFoot(DrawingContext c, double w, double h)
    {
        c.FillRectangle(Ink, new Rect(0, h - Foot, w, Foot));
        c.FillRectangle(Rule.Brush!, new Rect(0, h - Foot, w, 1));
        var play = new Rect(w - 260, h - Foot + 1, 260, Foot - 1);
        var can = CanPlay();
        var hot = can && Hot(play);
        c.FillRectangle(can ? (hot ? Paper : Red) : Raised, play);
        var label = can ? "PLAY" : "RUNNING";
        var ft = Make(label, 28, can ? Ink : Faint, Heavy);
        c.DrawText(ft, new Point(play.X + 32, play.Y + 18));
        if (can) Write(c, "\u25B8", play.Right - 36, play.Y + 22, 22, Ink, Heavy, right: true);
        if (can) hits.Add((play, Play, null));
        var link = "BUY ME A COFFEE \u25B8";
        var lw = Make(link, 12.5, Dim, Heavy).Width;
        var linkBox = new Rect(play.X - lw - Gap - 12, h - Foot + 1, lw + 24, Foot - 1);
        if (Support != null)
        {
            Write(c, link, play.X - Gap, h - Foot + 30, 12.5, Hot(linkBox) ? Red : Dim, Heavy, right: true);
            hits.Add((linkBox, Support, null));
        }
        var s = Make(Status(), 13, Dim, Face, Math.Max(120, w - 260 - Gap * 2 - lw - 40));
        s.MaxTextHeight = 44;
        c.DrawText(s, new Point(Gap, h - Foot + 28));
    }

    double ListRight(double w) => Math.Min(w - Gap - Readout - 40, Gap + 760);

    void DrawList(DrawingContext c, double w, double h)
    {
        var left = Gap;
        var right = ListRight(w);
        var top = Bar + 28;
        using (c.PushClip(new Rect(0, Bar + 2, w, h - Bar - Foot - 2)))
        {
            var y = top - scroll;
            foreach (var row in rows)
            {
                if (row.Kind == Kind.Line)
                {
                    y += 14;
                    if (y > Bar - 20 && y < h)
                    {
                        var tw = Write(c, row.Label.ToUpperInvariant(), left, y, 11.5, Red, Heavy, right - left);
                        c.DrawLine(new Pen(RedSoft, 1), new Point(left + tw + 14, y + 8), new Point(right, y + 8));
                    }
                    y += 26;
                    continue;
                }
                if (y + RowH > Bar && y < h) DrawRow(c, row, new Rect(left, y, right - left, RowH));
                y += RowH;
            }
            content = y + scroll - top + 24;
        }
        var view = h - Bar - Foot - 40;
        if (content > view)
        {
            var thumb = Math.Max(36, view * view / content);
            var at = Bar + 20 + (view - thumb) * (scroll / Math.Max(1, content - view));
            c.FillRectangle(Faint, new Rect(w - 8, at, 3, thumb));
        }
    }

    void DrawRow(DrawingContext c, Row row, Rect box)
    {
        var live = row.Live;
        var over = Hot(new Rect(0, box.Y, box.Right + 10, box.Height)) && mouse.Y > Bar && mouse.Y < Bounds.Height - Foot;
        if (over) { hover = row; c.FillRectangle(Raised, new Rect(box.X - 14, box.Y, box.Width + 14, box.Height)); c.FillRectangle(Red, new Rect(box.X - 14, box.Y, 3, box.Height)); }
        var ty = box.Y + 8;
        var mid = box.Y + box.Height / 2;
        double valueLeft;
        switch (row.Kind)
        {
            case Kind.Toggle:
            {
                var on = row.On();
                var text = on ? "[ ON ]" : "[ OFF ]";
                var tw = Make(text, 14, Paper, Mono).Width;
                valueLeft = box.Right - tw;
                var cell = new Rect(valueLeft - 10, box.Y, tw + 10, box.Height);
                Write(c, text, valueLeft, ty + 1, 14, !live ? Faint : on ? Red : Dim, Mono);
                if (live) hits.Add((new Rect(box.X - 14, box.Y, box.Width + 14, box.Height), () => row.SetOn(!row.On()), row));
                break;
            }
            case Kind.Button:
            {
                var text = row.ButtonText.ToUpperInvariant() + " \u25B8";
                var tw = Make(text, 13.5, Paper, Heavy).Width;
                var cell = new Rect(box.Right - tw - 12, box.Y, tw + 12, box.Height);
                var hotc = live && Hot(cell);
                Write(c, text, box.Right - tw, ty + 1, 13.5, !live ? Faint : hotc ? Red : Paper, Heavy);
                valueLeft = box.Right - tw - 14;
                if (row.Value != null)
                {
                    var v = Make(row.Value(), 13, Dim, Mono, Math.Max(80, box.Width / 3));
                    c.DrawText(v, new Point(valueLeft - v.Width, ty + 1));
                    valueLeft -= v.Width + 14;
                }
                if (live) hits.Add((cell, row.Run, row));
                break;
            }
            default:
                valueLeft = DrawPick(c, row, live, box, ty);
                break;
        }
        var lw = Write(c, row.Label, box.X, ty, 14.5, live ? Paper : Faint, Face, Math.Max(120, valueLeft - box.X - 60));
        var dx0 = box.X + lw + 12; var dx1 = valueLeft - 12;
        if (dx1 - dx0 > 16) c.DrawLine(Dots, new Point(dx0, mid + 7), new Point(dx1, mid + 7));
    }

    double DrawPick(DrawingContext c, Row row, bool live, Rect box, double ty)
    {
        var items = row.Options();
        var now = row.Get();
        var inline = items.Length is > 0 and <= 5 && items.All(s => s.Length <= 11);
        if (inline)
        {
            var widths = items.Select(s => Make(s, 13.5, Paper, Mono).Width).ToArray();
            var total = widths.Sum() + 22.0 * (items.Length - 1);
            var x = box.Right - total;
            for (var i = 0; i < items.Length; i++)
            {
                var on = items[i] == now;
                var cell = new Rect(x - 11, box.Y, widths[i] + 22, box.Height);
                var hotc = live && Hot(cell);
                Write(c, items[i], x, ty + 1, 13.5, !live ? Faint : on ? Paper : hotc ? Paper : Dim, Mono);
                if (on) c.FillRectangle(live ? Red : Faint, new Rect(x, ty + 24, widths[i], 2));
                var item = items[i];
                if (live) hits.Add((cell, () => row.Set(item), row));
                x += widths[i] + 22;
            }
            return box.Right - total;
        }
        var text = now + "  \u25BE";
        var tw = Make(text, 13.5, Paper, Mono).Width;
        var chip = new Rect(box.Right - tw - 12, box.Y, tw + 12, box.Height);
        var hot = live && Hot(chip);
        Write(c, text, box.Right - tw, ty + 1, 13.5, !live ? Faint : hot ? Red : Paper, Mono);
        if (live) hits.Add((chip, () => popup = (new Rect(chip.X, chip.Y + 4, chip.Width, chip.Height - 8), items, now, row.Set, Math.Max(0, Array.IndexOf(items, now) - 3) * 30.0), row));
        return box.Right - tw;
    }

    void DrawReadout(DrawingContext c, double w, double h)
    {
        var x = w - Gap - Readout;
        if (x < ListRight(w) + 30) return;
        c.FillRectangle(Rule.Brush!, new Rect(x - 24, Bar + 28, 1, h - Bar - Foot - 56));
        var top = Bar + 28.0;
        if (hover != null)
        {
            var t = Make(hover.Label, 22, Paper, Heavy, Readout);
            t.MaxTextHeight = 64;
            c.DrawText(t, new Point(x, top));
            var hint = Make(hover.Hint, 14, Dim, Face, Readout);
            hint.MaxTextHeight = 160;
            c.DrawText(hint, new Point(x, top + 40 + (t.Height > 30 ? 28 : 0)));
            if (hover.Kind == Kind.Pick)
            {
                var all = Make(string.Join("   ", hover.Options()), 12.5, Faint, Mono, Readout);
                all.MaxTextHeight = 90;
                c.DrawText(all, new Point(x, top + 200));
                Write(c, "OPTIONS", x, top + 180, 11, Red, Heavy);
            }
        }
        else if (Sections.Count > 0)
        {
            Write(c, Sections[section].Name, x, top, 22, Paper, Heavy);
            var blurb = Make(Sections[section].Blurb, 14, Dim, Face, Readout);
            blurb.MaxTextHeight = 120;
            c.DrawText(blurb, new Point(x, top + 40));
            var tip = Make("Point at a line to read about it. Click a value to change it.", 12.5, Faint, Face, Readout);
            tip.MaxTextHeight = 60;
            c.DrawText(tip, new Point(x, top + 130));
        }
    }

    Rect PopupBox((Rect Anchor, string[] Items, string Current, Action<string> Choose, double Scroll) pop)
    {
        var width = Math.Max(pop.Anchor.Width + 40, 200);
        var height = Math.Min(pop.Items.Length * 30 + 8, 360);
        var below = pop.Anchor.Bottom + 4;
        var y = below + height > Bounds.Height - Foot ? Math.Max(Bar + 8, pop.Anchor.Y - 4 - height) : below;
        return new Rect(pop.Anchor.Right - width, y, width, height);
    }

    void DrawPopup(DrawingContext c, (Rect Anchor, string[] Items, string Current, Action<string> Choose, double Scroll) pop)
    {
        var box = PopupBox(pop);
        c.DrawRectangle(Ink, new Pen(Paper, 1), box);
        using (c.PushClip(box.Deflate(1)))
        {
            for (var i = 0; i < pop.Items.Length; i++)
            {
                var item = new Rect(box.X + 1, box.Y + 4 + i * 30 - pop.Scroll, box.Width - 2, 30);
                if (item.Bottom < box.Y || item.Y > box.Bottom) continue;
                var on = pop.Items[i] == pop.Current;
                var hot = item.Contains(mouse);
                if (hot) c.FillRectangle(Raised, item);
                if (on) c.FillRectangle(Red, new Rect(item.X, item.Y, 3, item.Height));
                Write(c, pop.Items[i], item.X + 16, item.Y + 6, 13.5, on || hot ? Paper : Dim, Mono);
            }
        }
    }
}
