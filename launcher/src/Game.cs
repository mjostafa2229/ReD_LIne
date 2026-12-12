using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace UniLauncher;

public static class Game
{
    /// Ray-traced bounce light and reflection shaders. Left out, they stop the indoor glow on cards
    /// that cannot trace rays.
    const string GlowShaders = "f76abe011ea678b3,d5f6125b52723fc9,0f9382de73901605,ca91c1392fd098a4,9ac4b1d124bf5473,f22a76fcb967ee59,3adb6fc86da11a5b,306e8053bb5c7b83,a74a0746279f960d,b58eb3ca6ee46427,5f13c9550dc4ab39,f607780aa8e502d0,08e50a381bf0a55d,0fa0a1fcb90a8d21,381ef16494cc782d,41d9434155880e8a,6d7fe7745ab9c6d8,8e5d070d8d4793ea,47c46db387f30d7e,645f920002a6a43f,be1e7049f0bd75d0,c44697c4f620d86e,3d121c93c7f9a057,36f04a4ed0ad1d9b,be59cd593738e557";

    /// Writes the chosen values into the runner's settings.ini, keeping every other line.
    public static void WriteSettings(Config c)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Paths.SettingsIni)!);
        var lines = File.Exists(Paths.SettingsIni) ? File.ReadAllLines(Paths.SettingsIni).ToList() : new List<string> { "[picture]" };
        var wanted = Catalog.All.Select(s =>
        {
            var v = c.Values.GetValueOrDefault(s.Key, "default");
            return (s.Key, Value: v == "default" || s.Choices.Contains(v) ? v : "default");
        }).Append((Key: "frame_rate", Value: c.FrameRate))
            // With no cap the title paces by its sync interval alone: one refresh a frame.
            .Append((Key: "sync_interval", Value: c.FrameRate == "unlimited" ? "1" : "default"));
        // The runner leaves a distance that is set by itself alone, so the draw distance scale would
        // not reach it: with a scale chosen, these are left to the scale.
        var scale = c.Values.GetValueOrDefault("draw_scale", "default");
        if (scale is not ("default" or "100%"))
            wanted = wanted.Select(w => w.Key is "lod_scale" or "grass_lod" or "small_cull_threshold" ? (w.Key, Value: "default") : w);
        foreach (var (key, value) in wanted)
        {
            c.Written[key] = value;
            var pattern = new Regex(@"^\s*" + Regex.Escape(key) + @"\s*=");
            var found = false;
            for (var i = 0; i < lines.Count; i++)
                if (pattern.IsMatch(lines[i])) { lines[i] = $"{key} = {value}"; found = true; }
            if (!found && value != "default") lines.Add($"{key} = {value}");
        }
        File.WriteAllLines(Paths.SettingsIni, lines, new UTF8Encoding(false));
    }

    /// Takes over what was changed in the game's F10 menu. True if anything was.
    public static bool ReadSettings(Config c)
    {
        if (!File.Exists(Paths.SettingsIni)) return false;
        var now = new Dictionary<string, string>();
        foreach (var line in File.ReadAllLines(Paths.SettingsIni))
        {
            var m = Regex.Match(line, @"^\s*([A-Za-z0-9_]+)\s*=\s*(.*?)\s*$");
            if (m.Success) now[m.Groups[1].Value] = m.Groups[2].Value;
        }
        var changed = false;
        foreach (var (key, written) in c.Written.ToList())
        {
            var value = now.GetValueOrDefault(key, "default");
            if (value == written) continue;
            if (key == "frame_rate")
            {
                if (value is not ("unlimited" or "15" or "20" or "30" or "40" or "60")) continue;
                c.FrameRate = value;
            }
            else
            {
                var s = Catalog.All.FirstOrDefault(x => x.Key == key);
                if (s == null || (value != "default" && !s.Choices.Contains(value))) continue;
                c.Values[key] = value;
                if (s.Preset != null) c.Preset = Catalog.Custom;
            }
            c.Written[key] = value;
            changed = true;
        }
        return changed;
    }

    /// The runner's variables for this launch; `win` turns a host path into the one the runner sees.
    public static Dictionary<string, string> Variables(Config c, Func<string, string> win, bool preparing = false)
    {
        var env = new Dictionary<string, string>
        {
            ["LARP_CACHE_DIR"] = win(Paths.Cache),
            ["LARP_DATA_DIR"] = win(Paths.Data),
            ["LARP_MODS_DIR"] = win(Paths.Mods),
            ["LARP_CONTROLS_INI"] = win(Path.Combine(Paths.Data, "controls.ini")),
            ["LARP_DLSS_PATH"] = win(Paths.Bin),
            ["LARP_FSR_PATH"] = win(Paths.Bin),
            ["LARP_PROMPTS"] = "auto",
        };
        // F10 in the game: the settings menu. The frame cap goes by settings.ini, so that it can be changed there.
        env["LARP_MENU"] = "1";
        if (preparing) env["LARP_PREPARE_FILE"] = win(Paths.Progress);
        // Prepared beforehand: nothing of the loading is drawn over the game.
        else if (c.Prepare && HasPipelineList) env["LARP_NO_PIPELINE_BAR"] = "1";
        if (c.GlowFix) env["LARP_LEAVE_OUT"] = GlowShaders;
        if (c.SpeedSwitches) { env["LARP_TEXTURE_AT_CACHE"] = "1"; env["LARP_COPY_MEMO"] = "1"; env["LARP_OPT_RECORD_PRIORITY"] = "1"; }
        if (!c.Mods) env["LARP_NO_MODS"] = "1";
        if (c.NoMirrors) env["LARP_SKIP_MIRRORS"] = "1";
        // Copies of the game's memory past this go to the PC's RAM, leaving the card's room to the picture.
        if (c.SaveCardMemory) env["LARP_CARD_COPIES_MB"] = CardCopiesMb;
        if (c.NoRayFallback) env["LARP_RT_FALLBACK"] = "0";
        // CPU-LOG.bat: the runner also logs where the frame's time goes.
        if (File.Exists(Path.Combine(Paths.Home, "measure.flag"))) env["LARP_CARD_TIMES"] = "1";
        return env;
    }

    /// Whether an earlier run left a list of pipelines to prepare.
    public static bool HasPipelineList => File.Exists(Path.Combine(Paths.Cache, "pipelines", "created-pipelines.bin"));

    public static List<string> Arguments(Config c, string gameExe, bool preparing = false)
    {
        if (preparing) return new List<string> { "prepare", gameExe };
        var args = new List<string> { "run", gameExe, "--execute" };
        if (c.Console == "Series S") args.AddRange(new[] { "--console", "series-s" });
        var budget = StreamBudget(c);
        if (budget != "default") args.AddRange(new[] { "--stream-budget", budget });
        args.AddRange(new[] { "--", "-skipToIIS" });
        return args;
    }

    /// The card memory saver's cap on copies of the game's memory kept on the card, in MB.
    public const string CardCopiesMb = "384";
    /// The card memory saver's most streaming memory, in MB.
    const int SaverStreamBudget = 3000;

    /// The streaming memory asked for: the saver lowers it to its most.
    public static string StreamBudget(Config c) =>
        c.SaveCardMemory && (c.StreamBudget == "default" || !int.TryParse(c.StreamBudget, out var mb) || mb > SaverStreamBudget)
            ? SaverStreamBudget.ToString()
            : c.StreamBudget;

    public static string? Problem(Config c)
    {
        if (!File.Exists(c.GameExe)) return "Choose the game file (game_scarlett_master.exe) first.";
        if (!File.Exists(Paths.RunnerExe)) return $"The runner is missing: {Paths.RunnerExe}";
        if (!Runtimes.Present) return "The Microsoft D3D12 runtime is missing. Open the System page and press Get next to \"Get the D3D12 runtime\".";
        if (c.CacheDir != "" && !Directory.Exists(c.CacheDir)) return $"The cache folder is not there (drive unplugged?): {c.CacheDir}";
        if (!OperatingSystem.IsWindows())
        {
            if (Linux.Umu() == null) return "umu-run is not installed. Install umu-launcher, then try again.";
            if (!Directory.Exists(c.Proton)) return "No Proton found. Install Proton (GE-Proton recommended) in Steam.";
        }
        return null;
    }

    /// Starts the game; the returned process ends when the game does.
    /// Starts the game, or with `preparing` the runner's compile-only step, which does not open the game.
    public static Process Start(Config c, bool preparing = false)
    {
        ReadSettings(c);
        WriteSettings(c);
        c.Save();
        Directory.CreateDirectory(Paths.Logs);
        Directory.CreateDirectory(Paths.Cache);
        Directory.CreateDirectory(Paths.Mods);
        File.Delete(Paths.Progress);
        return OperatingSystem.IsWindows() ? StartWindows(c, preparing) : Linux.Start(c, preparing);
    }

    /// Waits for the compile step to end. Once it has said "ready" it gets a few seconds to leave,
    /// then is ended, so a step that does not close cannot keep the game from starting.
    public static async Task WaitForPrepare(Process step, TimeSpan? grace = null)
    {
        var exit = step.WaitForExitAsync();
        while (!exit.IsCompleted)
        {
            await Task.WhenAny(exit, Task.Delay(500));
            if (exit.IsCompleted || !Ready()) continue;
            if (await Task.WhenAny(exit, Task.Delay(grace ?? TimeSpan.FromSeconds(20))) == exit) break;
            if (!OperatingSystem.IsWindows()) Linux.Stop();
            try { step.Kill(true); }
            catch (Exception e) when (e is InvalidOperationException or System.ComponentModel.Win32Exception) { }
            await exit;
        }
    }

    static bool Ready()
    {
        try { return File.ReadAllText(Paths.Progress).StartsWith("ready"); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }

    static Process StartWindows(Config c, bool preparing)
    {
        var info = new ProcessStartInfo(Paths.RunnerExe)
        {
            WorkingDirectory = Paths.Runner,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var a in Arguments(c, c.GameExe, preparing)) info.ArgumentList.Add(a);
        foreach (var key in info.Environment.Keys.Where(k => k.StartsWith("LARP_", StringComparison.OrdinalIgnoreCase)).ToList()) info.Environment.Remove(key);
        foreach (var (k, v) in Variables(c, p => p, preparing)) info.Environment[k] = v;

        var log = TextWriter.Synchronized(new StreamWriter(new FileStream(preparing ? Paths.PrepareLog : Paths.Log, FileMode.Create, FileAccess.Write, FileShare.ReadWrite)) { AutoFlush = true });
        var p = new Process { StartInfo = info, EnableRaisingEvents = true };
        var open = 2;
        void Line(object _, DataReceivedEventArgs e)
        {
            if (e.Data != null) log.WriteLine(e.Data);
            else if (Interlocked.Decrement(ref open) == 0) log.Dispose();
        }
        p.OutputDataReceived += Line;
        p.ErrorDataReceived += Line;
        p.Start();
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        return p;
    }
}
