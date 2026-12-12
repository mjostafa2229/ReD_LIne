using System.Text.Json;

namespace UniLauncher;

public sealed class Config
{
    public string GameExe { get; set; } = "";
    public int Preset { get; set; } = 2;
    public Dictionary<string, string> Values { get; set; } = new();
    public string Console { get; set; } = "Series S";
    public string FrameRate { get; set; } = "30";
    /// What was last put into settings.ini: a value there that differs was changed in the game (F10).
    public Dictionary<string, string> Written { get; set; } = new();
    public string StreamBudget { get; set; } = "default";
    public bool GlowFix { get; set; }
    public bool SpeedSwitches { get; set; }
    public bool NoMirrors { get; set; }
    /// Keeps graphics card memory free for a higher internal resolution (720p on a 6 GB card).
    public bool SaveCardMemory { get; set; }
    public bool NoRayFallback { get; set; } = true;
    public bool Mods { get; set; } = true;
    /// Make the pipelines before the game is seen, with ReD_LIne's own progress window.
    public bool Prepare { get; set; } = true;
    public string Proton { get; set; } = "";
    /// Where pipelines, shaders and other prepared files go; empty: runner/cache.
    public string CacheDir { get; set; } = "";

    static string FilePath => Path.Combine(Paths.Home, "launcher.json");

    public static Config Load()
    {
        try
        {
            if (File.Exists(FilePath) && JsonSerializer.Deserialize<Config>(File.ReadAllText(FilePath)) is { } saved)
            {
                Paths.CustomCache = saved.CacheDir;
                return saved;
            }
        }
        catch (Exception e) when (e is IOException or JsonException) { }
        return Fresh();
    }

    static Config Fresh()
    {
        Paths.CustomCache = "";
        var c = new Config();
        c.Values = Catalog.Preset(c.Preset);
        c.Values["resolution"] = "1920x1080";
        c.Values["upscaler"] = "fsr";
        c.Values["upscaler_sharpening"] = "0.3";
        c.Values["frame_generation"] = "off";
        return c;
    }

    public void Save() => File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));

    public void ApplyPreset(int level)
    {
        Preset = level;
        if (level == Catalog.Custom) return;
        foreach (var (key, value) in Catalog.Preset(level)) Values[key] = value;
    }
}

public static class Paths
{
    /// The launcher's own folder (overridable for tests).
    public static string Home { get; set; } = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;
    /// The runner and its DLLs are in the launcher's own folder.
    public static string Runner => Home;
    public static string Bin => Home;
    public static string RunnerExe => Path.Combine(Bin, "ReD_LIne-engine.exe");
    /// Saves and the game's settings.ini.
    public static string Data => Path.Combine(Home, "saves");
    public static string CustomCache { get; set; } = "";
    public static string Cache => string.IsNullOrWhiteSpace(CustomCache) ? Path.Combine(Home, "cache") : CustomCache;
    public static string Mods => Path.Combine(Home, "mods");
    public static string ModsOff => Path.Combine(Mods, "off");
    public static string Logs => Path.Combine(Home, "cache", "logs");
    public static string Log => Path.Combine(Logs, "play.log");
    public static string Progress => Path.Combine(Logs, "prepare.txt");
    public static string PrepareLog => Path.Combine(Logs, "prepare.log");
    public static string SettingsIni => Path.Combine(Data, "7952987A", "settings.ini");
}
