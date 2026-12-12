using System.Diagnostics;
using System.Text;

namespace UniLauncher;

/// Starting the Windows runner under Proton with umu-run.
public static class Linux
{
    static string UserHome => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    /// In the home folder: a prefix cannot live on a Windows-formatted drive.
    public static string Prefix => Path.Combine(UserHome, ".local", "share", "red-line", "prefix");

    public static string? Umu() => (Environment.GetEnvironmentVariable("PATH") ?? "").Split(':')
        .Select(d => Path.Combine(d, "umu-run")).FirstOrDefault(File.Exists);

    /// Installed Proton folders, GE-Proton first, newest first.
    public static List<string> Protons()
    {
        var roots = new[]
        {
            ".local/share/Steam/compatibilitytools.d", ".local/share/Steam/steamapps/common",
            ".var/app/com.valvesoftware.Steam/data/Steam/compatibilitytools.d",
        };
        return roots.Select(r => Path.Combine(UserHome, r)).Where(Directory.Exists)
            .SelectMany(Directory.GetDirectories)
            .Where(d => File.Exists(Path.Combine(d, "proton")))
            .OrderByDescending(d => Path.GetFileName(d).StartsWith("GE-Proton"))
            .ThenByDescending(d => Path.GetFileName(d), StringComparer.Ordinal)
            .ToList();
    }

    public static string Wine(string path) => "Z:" + Path.GetFullPath(path).Replace('/', '\\');

    public static string Batch(Config c, bool preparing = false)
    {
        var args = string.Join(' ', Game.Arguments(c, Wine(c.GameExe), preparing).Select(a => a.Contains(' ') || a.Contains('\\') ? $"\"{a}\"" : a));
        return "@echo off\r\n" + $"\"{Wine(Paths.RunnerExe)}\" {args} > \"{Wine(preparing ? Paths.PrepareLog : Paths.Log)}\" 2>&1\r\n";
    }

    /// A d3dcompiler_47.dll put beside the launcher replaces the prefix's (Wine's own and
    /// old copies cannot compile some of the runner's shaders).
    static void PlaceCompiler()
    {
        var own = Path.Combine(Paths.Home, "d3dcompiler_47.dll");
        var system32 = Path.Combine(Prefix, "drive_c", "windows", "system32");
        if (File.Exists(own) && Directory.Exists(system32)) File.Copy(own, Path.Combine(system32, "d3dcompiler_47.dll"), true);
    }

    static ProcessStartInfo Umu(Config c, params string[] args)
    {
        var info = new ProcessStartInfo(Umu()!) { UseShellExecute = false, WorkingDirectory = Paths.Runner };
        foreach (var a in args) info.ArgumentList.Add(a);
        info.Environment["WINEPREFIX"] = Prefix;
        info.Environment["PROTONPATH"] = c.Proton;
        info.Environment["GAMEID"] = "umu-default";
        return info;
    }

    static string lastProton = "";

    /// Ends everything running in the launcher's prefix.
    public static void Stop()
    {
        var server = Path.Combine(lastProton, "files", "bin", "wineserver");
        if (!File.Exists(server)) return;
        var info = new ProcessStartInfo(server) { UseShellExecute = false };
        info.ArgumentList.Add("-k");
        info.Environment["WINEPREFIX"] = Prefix;
        using var p = Process.Start(info);
        p?.WaitForExit(10000);
    }

    public static Process Start(Config c, bool preparing = false)
    {
        lastProton = c.Proton;
        // The first start makes the Proton prefix; the compiler goes into it before the game does.
        if (!Directory.Exists(Path.Combine(Prefix, "drive_c")))
        {
            Directory.CreateDirectory(Prefix);
            using var make = Process.Start(Umu(c, "wineboot", "-u"))!;
            make.WaitForExit();
        }
        PlaceCompiler();
        var batch = Path.Combine(Paths.Bin, "launch.cmd");
        File.WriteAllText(batch, Batch(c, preparing), new UTF8Encoding(false));
        var info = Umu(c, "cmd", "/c", Wine(batch));
        foreach (var (k, v) in Game.Variables(c, Wine, preparing)) info.Environment[k] = v;
        info.Environment["WINEDLLOVERRIDES"] = "d3dcompiler_47=n";
        info.Environment["VKD3D_CONFIG"] = "pipeline_library_app_cache";
        info.Environment["PROTON_ENABLE_NVAPI"] = "1";
        info.Environment["PROTON_FORCE_NVAPI"] = "1";
        var p = new Process { StartInfo = info, EnableRaisingEvents = true };
        p.Start();
        return p;
    }
}
