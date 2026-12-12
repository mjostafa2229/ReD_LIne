namespace UniLauncher;

/// Mods are the runner's own: it loads every .dll and .asi of the mods folder.
/// A mod switched off is moved to mods-off.
public static class ModFiles
{
    static bool IsMod(string path) => path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".asi", StringComparison.OrdinalIgnoreCase);

    public static List<(string Path, bool On)> All()
    {
        IEnumerable<(string, bool)> In(string dir, bool on) => Directory.Exists(dir) ? Directory.GetFiles(dir).Where(IsMod).Select(f => (f, on)) : Enumerable.Empty<(string, bool)>();
        return In(Paths.Mods, true).Concat(In(Paths.ModsOff, false)).OrderBy(m => Path.GetFileName(m.Item1), StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static void Set(string name, bool on)
    {
        var from = Path.Combine(on ? Paths.ModsOff : Paths.Mods, name);
        var to = Path.Combine(on ? Paths.Mods : Paths.ModsOff, name);
        if (!File.Exists(from)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(to)!);
        File.Move(from, to, true);
    }

    /// Copies saves, settings and prepared shaders of an older install. Files already here are kept.
    public static int ImportOldInstall(string chosen) =>
        CopyNew(Path.Combine(chosen, "data"), Paths.Data) + CopyNew(Path.Combine(chosen, "saves"), Paths.Data) + CopyNew(Path.Combine(chosen, "cache"), Paths.Cache);

    /// Older installs on this PC that have prepared pipelines, to offer while ours has none.
    public static List<string> FindOldInstalls(IEnumerable<string>? places = null)
    {
        if (File.Exists(Path.Combine(Paths.Cache, "pipelines", "created-pipelines.bin"))) return new();
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        places ??= OperatingSystem.IsWindows()
            ? new[] { @"C:\Larp-lighting-fix", Path.Combine(local, "CNF-Larp-Community"), Path.Combine(local, "CNF-Larp"), Path.Combine(local, "larp") }
            : Array.Empty<string>();
        return places.Where(p => File.Exists(Path.Combine(p, "cache", "pipelines", "created-pipelines.bin"))
            && Path.GetFullPath(p) != Path.GetFullPath(Paths.Runner)).ToList();
    }

    static int CopyNew(string source, string target)
    {
        if (!Directory.Exists(source) || Path.GetFullPath(source) == Path.GetFullPath(target)) return 0;
        var copied = 0;
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var to = Path.Combine(target, Path.GetRelativePath(source, file));
            if (File.Exists(to)) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(file, to);
            copied++;
        }
        return copied;
    }

    /// Copies the mods folder of a CNF install (or the chosen folder itself, if it is one) with
    /// every file in it, as mods keep their settings beside themselves. Nothing is overwritten.
    public static int Import(string chosen)
    {
        var source = new[] { Path.Combine(chosen, "mods"), Path.Combine(chosen, "bin", "mods") }.FirstOrDefault(Directory.Exists)
            ?? (Path.GetFileName(chosen.TrimEnd(Path.DirectorySeparatorChar)).Equals("mods", StringComparison.OrdinalIgnoreCase) ? chosen : null);
        return source == null ? 0 : CopyNew(source, Paths.Mods);
    }
}
