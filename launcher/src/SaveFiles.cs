using System.IO.Compression;
using System.Text.Json;

namespace UniLauncher;

/// The save system of Americas Launcher: ready-made save zips from its GitHub repository are put in place of the
/// saves folder. The first install keeps the player's own saves as saves.old, which Restore brings back.
public static class SaveFiles
{
    const string ListUrl = "https://api.github.com/repos/isaac-btw/AmericasLauncher/contents/saves";

    public static string Folder => Path.Combine(Paths.Data, "7952987A", "saves");
    public static string Backup => Folder + ".old";
    public static bool HasBackup => Directory.Exists(Backup);

    static HttpClient Client()
    {
        var c = new HttpClient();
        c.DefaultRequestHeaders.UserAgent.ParseAdd("ReD_LIne");
        return c;
    }

    public static async Task<List<(string Name, string Url)>> List()
    {
        using var http = Client();
        using var doc = JsonDocument.Parse(await http.GetStringAsync(ListUrl));
        var list = new List<(string Name, string Url)>();
        foreach (var e in doc.RootElement.EnumerateArray())
        {
            var file = e.GetProperty("name").GetString() ?? "";
            if (e.GetProperty("type").GetString() != "file" || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (e.GetProperty("download_url").GetString() is { } url) list.Add((Path.GetFileNameWithoutExtension(file), url));
        }
        return list.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static async Task Install(string url)
    {
        var zip = Path.GetTempFileName();
        try
        {
            using (var http = Client())
                await File.WriteAllBytesAsync(zip, await http.GetByteArrayAsync(url));
            await Task.Run(() => InstallZip(zip));
        }
        finally { File.Delete(zip); }
    }

    /// Puts the "saves" folder of the zip in place of ours. It is unpacked beside it first, so a broken zip changes nothing.
    public static void InstallZip(string zipPath)
    {
        var staging = Folder + ".new";
        if (Directory.Exists(staging)) Directory.Delete(staging, true);
        Directory.CreateDirectory(staging);
        try
        {
            var root = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;
            var files = 0;
            using (var zip = ZipFile.OpenRead(zipPath))
                foreach (var entry in zip.Entries)
                {
                    // Some zips were made on Windows and use backslashes.
                    var name = entry.FullName.Replace('\\', '/');
                    if (!name.StartsWith("saves/", StringComparison.OrdinalIgnoreCase) || name.EndsWith('/')) continue;
                    var target = Path.GetFullPath(Path.Combine(staging, name["saves/".Length..]));
                    if (!target.StartsWith(root, StringComparison.Ordinal)) throw new InvalidDataException("Unsafe path in the save: " + entry.FullName);
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    entry.ExtractToFile(target, true);
                    files++;
                }
            if (files == 0) throw new InvalidDataException("The zip has no saves folder.");
            // The player's own saves are kept once; later installs do not overwrite that backup.
            if (Directory.Exists(Folder))
            {
                if (HasBackup) Directory.Delete(Folder, true);
                else Directory.Move(Folder, Backup);
            }
            Directory.Move(staging, Folder);
        }
        finally { if (Directory.Exists(staging)) Directory.Delete(staging, true); }
    }

    /// Brings back the saves from before the first install.
    public static void Restore()
    {
        if (!HasBackup) return;
        if (Directory.Exists(Folder)) Directory.Delete(Folder, true);
        Directory.Move(Backup, Folder);
    }
}
