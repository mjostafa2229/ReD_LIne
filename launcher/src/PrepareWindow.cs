using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace UniLauncher;

public sealed record Progress(bool Ready, long Made, long Of, bool Saving);

/// Shown before the game starts, while the runner compiles the pipelines on its own.
public sealed class PrepareWindow : Window
{
    static readonly IBrush Ink = new SolidColorBrush(Color.FromRgb(17, 17, 19));
    static readonly IBrush Paper = new SolidColorBrush(Color.FromRgb(242, 240, 235));
    static readonly IBrush Red = new SolidColorBrush(Color.FromRgb(230, 36, 41));
    static readonly IBrush Grey = new SolidColorBrush(Color.FromRgb(140, 140, 146));
    const int Blocks = 32;

    readonly TextBlock percent = new() { FontSize = 72, FontWeight = FontWeight.Bold, Foreground = Paper };
    readonly TextBlock what = new() { FontSize = 15, Foreground = Paper, Text = "Reading the pipeline list..." };
    readonly TextBlock count = new() { FontSize = 14, Foreground = Grey };
    readonly Polygon[] bar = new Polygon[Blocks];
    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(400) };
    bool done;
    public bool Cancelled { get; private set; }

    public PrepareWindow(Process? game)
    {
        Title = "ReD_LIne";
        Width = 620;
        Height = 330;
        CanResize = false;
        Background = Ink;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var blocks = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
        for (var i = 0; i < Blocks; i++)
        {
            bar[i] = Slant(9, 26, 6, Grey);
            bar[i].Opacity = 0.25;
            blocks.Children.Add(bar[i]);
        }
        var cancel = new Button { Content = "Cancel", HorizontalAlignment = HorizontalAlignment.Right };
        cancel.Click += (_, _) =>
        {
            Cancelled = true;
            try
            {
                // Under Proton the game is not a child of what we started: end its Wine session first.
                if (!OperatingSystem.IsWindows()) Linux.Stop();
                game?.Kill(true);
            }
            catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            Done();
        };

        var name = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        name.Children.Add(Slant(10, 22, 8, Red));
        name.Children.Add(new TextBlock { Text = "ReD_LIne", FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Paper, VerticalAlignment = VerticalAlignment.Center });

        var body = new StackPanel { Margin = new Thickness(36, 28), Spacing = 8 };
        body.Children.Add(name);
        body.Children.Add(percent);
        body.Children.Add(blocks);
        body.Children.Add(what);
        body.Children.Add(count);
        body.Children.Add(cancel);
        Content = body;

        Closing += (_, e) => { if (!done) { e.Cancel = true; } };
        timer.Tick += (_, _) =>
        {
            var p = Read(ReadFile());
            if (p != null) Update(p);
        };
        if (game != null) timer.Start();
    }

    static Polygon Slant(double w, double h, double lean, IBrush fill) => new()
    {
        Points = new[] { new Point(lean, 0), new Point(lean + w, 0), new Point(w, h), new Point(0, h) },
        Fill = fill,
        Width = w + lean,
        Height = h,
    };

    static string ReadFile()
    {
        try
        {
            using var f = new FileStream(Paths.Progress, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var r = new StreamReader(f);
            return r.ReadToEnd();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return ""; }
    }

    /// "ready", or "made of step" (step 2: saving); null for anything else (nothing yet, or half written).
    public static Progress? Read(string text)
    {
        if (!text.EndsWith('\n')) return null;
        var parts = text.Trim().Split(' ');
        if (parts is ["ready"]) return new Progress(true, 0, 0, false);
        return parts.Length == 3 && long.TryParse(parts[0], out var made) && long.TryParse(parts[1], out var of)
            ? new Progress(false, made, of, parts[2] == "2")
            : null;
    }

    public void Update(Progress p)
    {
        if (p.Ready) { Done(); return; }
        if (p.Of <= 0) return;
        var share = Math.Clamp((double)p.Made / p.Of, 0, 1);
        percent.Text = $"{(int)(share * 100)}%";
        for (var i = 0; i < Blocks; i++)
        {
            var lit = i < share * Blocks;
            bar[i].Fill = lit ? Red : Grey;
            bar[i].Opacity = lit ? 1 : 0.25;
        }
        what.Text = p.Saving ? "Saving pipelines to disk. The game starts after this." : "Preparing pipelines. The game starts after this.";
        count.Text = $"{p.Made:N0} of {p.Of:N0}";
    }

    public void Done()
    {
        if (done) return;
        done = true;
        timer.Stop();
        Close();
    }
}
