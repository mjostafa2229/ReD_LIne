using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace UniLauncher;

/// The window holds the Deck and the launcher's actions; what the menu shows is described below as rows of functions.
public sealed class MainWindow : Window
{
    readonly Config config = Config.Load();
    readonly Deck deck = new();
    string status = "";
    bool busy;
    List<(string Name, string Url)>? saves;
    bool savesLoading;

    const string SupportUrl = "https://buymeacoffee.com/mostafa3603";
    static readonly string[] Frames = { "15", "20", "24", "30", "40", "60", "unlimited" };
    static readonly string[] Budgets = { "default", "1500", "2000", "2500", "3000", "3500" };

    public MainWindow()
    {
        Title = "ReD_LIne";
        Icon = new WindowIcon(Avalonia.Platform.AssetLoader.Open(new Uri("avares://ReD_LIne/Assets/icon.ico")));
        Width = 1120;
        Height = 760;
        MinWidth = 900;
        MinHeight = 620;
        if (!OperatingSystem.IsWindows() && !Directory.Exists(config.Proton)) config.Proton = Linux.Protons().FirstOrDefault() ?? "";

        deck.Status = () => status;
        deck.CanPlay = () => !busy;
        deck.Play = Play;
        deck.Support = () => OpenUrl(SupportUrl);
        deck.Sections.Add(new Section { Name = "Game", Blurb = "The game file, the frame rate and how much memory it may use.", Rows = PlayRows });
        foreach (var (name, blurb, groups) in Pages)
            deck.Sections.Add(new Section { Name = name, Blurb = blurb, Rows = () => CatalogRows(groups) });
        deck.Sections.Add(new Section { Name = "Performance", Blurb = "Switches for weaker graphics cards, and for memory.", Rows = PerformanceRows });
        deck.Sections.Add(new Section { Name = "Mods", Blurb = "Turn mods on and off, or bring them in.", Rows = ModRows });
        deck.Sections.Add(new Section { Name = "Saves", Blurb = "Install a ready-made save, or get your own back.", Rows = SaveRows });
        deck.Sections.Add(new Section { Name = "System", Blurb = "Folders, imports, logs and licenses.", Rows = SystemRows });
        Content = deck;

        Closing += (_, _) => Save();
        TakeGameChanges();
        status = "Ready.";
        deck.Open(0);
    }

    // Which of the catalog's groups go on which page; any group not named here goes on World.
    static readonly (string, string, string[])[] Pages =
    {
        ("Display", "Resolution, upscaling and the picture itself.", new[] { "Display" }),
        ("Textures", "How sharp surfaces look, and how far the detail reaches.", new[] { "Textures", "Texture distance" }),
        ("Shadows", "Sun, lamp and soft shadows.", new[] { "Shadows" }),
        ("Lighting", "Light, reflections and ray tracing.", new[] { "Lighting and reflections", "Ray tracing" }),
        ("World", "Draw distance, crowds, water and effects.", Array.Empty<string>()),
    };

    void Say(string text) { status = text; deck.Refresh(); }

    // ----- sections -----

    List<Row> PlayRows()
    {
        var rows = PlayRowsCore();
        if (!Runtimes.Present)
            rows.InsertRange(0, new[]
            {
                Row.Line("One step first"),
                Row.Button("Get the D3D12 runtime", "The game needs Microsoft's D3D12 runtime beside the engine. This downloads it from Microsoft (35 MB) and checks it.", "Get", () => _ = GetRuntime()),
            });
        return rows;
    }

    List<Row> PlayRowsCore() => new()
    {
        Row.Button("Game file", "The game's main program (game_scarlett_master.exe).", "Browse", () => _ = BrowseGame(), () => config.GameExe.Length == 0 ? "not chosen" : Path.GetFileName(config.GameExe)),
        Row.Pick("Graphics preset", "Sets many options at once. Changing one afterwards makes it Custom.", () => Catalog.PresetNames,
            () => Catalog.PresetNames[config.Preset], v => { config.ApplyPreset(Array.IndexOf(Catalog.PresetNames, v)); }),
        Row.Pick("Frame rate cap", "The frame rate the game aims for. 24 gives the most even frames on a weak CPU.", () => Frames, () => config.FrameRate, v => config.FrameRate = v),
        Row.Pick("Run as", "Which Xbox the game thinks it is. Series S asks for less.", () => new[] { "Series S", "Series X" }, () => config.Console, v => config.Console = v),
        Row.Pick("Streaming memory (MB)", "Memory the game may use to stream the world. Lower it if the card runs out.", () => Budgets, () => config.StreamBudget, v => config.StreamBudget = v),
    };

    List<Row> CatalogRows(string[] groups)
    {
        var rows = new List<Row>();
        var named = Pages.SelectMany(p => p.Item3).ToHashSet();
        var mine = groups.Length > 0 ? groups : Catalog.All.Select(s => s.Group).Where(g => !named.Contains(g)).Distinct().ToArray();
        foreach (var group in mine)
        {
            if (mine.Length > 1) rows.Add(Row.Line(group));
            foreach (var s in Catalog.All.Where(x => x.Group == group))
            {
                var setting = s;
                rows.Add(Row.Pick(setting.Label, "Choose \"default\" to keep the game's own value.", () => new[] { "default" }.Concat(setting.Choices).ToArray(),
                    () => config.Values.GetValueOrDefault(setting.Key, "default"),
                    v =>
                    {
                        config.Values[setting.Key] = v;
                        if (setting.Preset != null) config.Preset = Catalog.Custom;
                    }));
            }
        }
        return rows;
    }

    List<Row> PerformanceRows() => new()
    {
        Row.Line("Cards without ray tracing (GTX 16 series and older)"),
        Row.Toggle("Drop the ray-tracing passes", "Removes the red dot rows on cars, floors and walls. Leave on for GTX cards; turn off on RTX and new AMD cards.", () => config.NoRayFallback, v => config.NoRayFallback = v),
        Row.Toggle("Fix indoor glow", "Stops the glow inside buildings on GTX cards without ray tracing. Leave off on RTX and new AMD cards.", () => config.GlowFix, v => config.GlowFix = v),
        Row.Line("Memory"),
        Row.Toggle("Save graphics card memory", "For 720p on 6 GB cards: keeps card memory free. Streaming memory is held at 3000.", () => config.SaveCardMemory, v => config.SaveCardMemory = v),
        Row.Toggle("Prepare pipelines before the game appears", "Builds the shaders first, with a progress window, so the game itself does not stutter.", () => config.Prepare, v => config.Prepare = v),
        Row.Line("Experimental"),
        Row.Toggle("Extra speed switches", "Experimental. Turn this off if the game crashes.", () => config.SpeedSwitches, v => config.SpeedSwitches = v),
        Row.Toggle("Turn off mirror reflections", "Experimental. Mirrors may look frozen or black.", () => config.NoMirrors, v => config.NoMirrors = v),
    };

    List<Row> ModRows()
    {
        var rows = new List<Row>
        {
            Row.Toggle("Load mods", "Switches every mod off or on without moving files.", () => config.Mods, v => config.Mods = v),
            Row.Button("Open the mods folder", "Opens the folder where mods go.", "Open", () => Open(Paths.Mods)),
            Row.Button("Import from a CNF folder", "Copies mods from a CNF folder (or its mods folder).", "Import", () => _ = ImportMods()),
            Row.Line("Installed"),
        };
        var any = false;
        foreach (var (path, on) in ModFiles.All())
        {
            any = true;
            var name = Path.GetFileName(path);
            rows.Add(Row.Toggle(name, "A mod file.", () => ModFiles.All().Any(m => Path.GetFileName(m.Item1) == name && m.Item2), v =>
            {
                try { ModFiles.Set(name, v); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { status = e.Message; }
            }));
        }
        if (!any) rows.Add(Row.Line("No mods yet"));
        return rows;
    }

    List<Row> SaveRows()
    {
        if (saves == null && !savesLoading) _ = LoadSaves();
        var rows = new List<Row>
        {
            Row.Line("Ready-made saves. Your own are kept the first time. Close the game first."),
            Row.Button("Restore my saves", "Brings your own saves back.", "Restore", () => _ = Change(() => Task.Run(SaveFiles.Restore), "Your saves are back.")).With(() => SaveFiles.HasBackup && !busy),
            Row.Button("Open the saves folder", "Opens the folder holding the saves.", "Open", () => Open(SaveFiles.Folder)),
            Row.Button("Reload the list", "Fetches the list of ready-made saves again.", "Reload", () => { saves = null; deck.Refresh(); }),
            Row.Line(saves == null ? "Loading the list..." : "Available"),
        };
        foreach (var save in saves ?? new())
        {
            var s = save;
            rows.Add(Row.Button(s.Name, "A ready-made save.", "Install", () => { status = $"Installing {s.Name}..."; _ = Change(() => SaveFiles.Install(s.Url), $"Installed {s.Name}."); }));
        }
        return rows;
    }

    List<Row> SystemRows()
    {
        var rows = new List<Row>
        {
            Row.Button("Cache folder", "Where pipelines and shaders are kept.", "Change", () => _ = ChooseCache(), () => Paths.Cache),
            Row.Button("Use the default cache folder", "Puts the cache back next to the launcher.", "Reset", () => SetCache("")),
            Row.Button("Get the D3D12 runtime", "Microsoft's D3D12 runtime (Agility SDK " + Runtimes.Version + ") beside the engine. Downloaded from Microsoft and checked.", Runtimes.Present ? "Again" : "Get", () => _ = GetRuntime(), () => Runtimes.Present ? "installed" : "missing"),
            Row.Button("Import saves and shaders from an old install", "Copies saves and prepared shaders from an old runner folder. This can take minutes.", "Import", () => _ = ImportOld()),
            Row.Button("Open the logs folder", "Opens the folder with play.log.", "Open", () => Open(Paths.Logs)),
            Row.Button("Support ReD_LIne", "Buy the author a coffee. Opens a web page.", "Open", () => OpenUrl(SupportUrl)),
            Row.Button("Licenses", "Shows the licenses of the parts ReD_LIne uses.", "Show", ShowLicenses),
        };
        foreach (var found in ModFiles.FindOldInstalls().Take(1))
            rows.Add(Row.Button($"Import the pipelines found in {found}", "Found an older install with prepared pipelines.", "Import", () => _ = Import(found)));
        if (!OperatingSystem.IsWindows())
        {
            var protons = Linux.Protons();
            rows.Insert(0, Row.Pick("Proton version", "The compatibility layer used to start the game.", () => protons.Select(Path.GetFileName).Select(n => n ?? "").ToArray(),
                () => Path.GetFileName(config.Proton) ?? "", v => config.Proton = protons.FirstOrDefault(p => Path.GetFileName(p) == v) ?? config.Proton));
        }
        return rows;
    }

    // ----- actions -----

    async Task GetRuntime()
    {
        if (busy) return;
        busy = true;
        Say("Starting...");
        var problem = await Runtimes.Get(Say);
        busy = false;
        Say(problem ?? "The D3D12 runtime is installed.");
    }

    async Task LoadSaves()
    {
        savesLoading = true;
        try { saves = await SaveFiles.List(); }
        catch (Exception e) { saves = new(); status = "Could not load the saves list: " + e.Message; }
        savesLoading = false;
        deck.Refresh();
    }

    async Task Change(Func<Task> work, string done)
    {
        if (busy) { Say("Close the game first."); return; }
        busy = true; deck.Refresh();
        try { await work(); status = done; }
        catch (Exception e) { status = e.Message; }
        busy = false;
        deck.Refresh();
    }

    void SetCache(string dir)
    {
        config.CacheDir = Paths.CustomCache = dir;
        Save();
        deck.Refresh();
    }

    async Task ChooseCache()
    {
        var dirs = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Choose where pipelines and shaders are stored" });
        if (dirs.Count > 0 && dirs[0].TryGetLocalPath() is { } dir) SetCache(dir);
    }

    void ShowLicenses()
    {
        using var text = new StreamReader(typeof(MainWindow).Assembly.GetManifestResourceStream("licenses.txt")!);
        new Window { Title = "Licenses", Width = 760, Height = 560, Content = new TextBox { Text = text.ReadToEnd(), IsReadOnly = true, AcceptsReturn = true } }.Show(this);
    }

    async Task ImportMods()
    {
        var dirs = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Choose the CNF folder (or its mods folder)" });
        var dir = dirs.Count > 0 ? dirs[0].TryGetLocalPath() : null;
        if (dir == null) return;
        try
        {
            var n = ModFiles.Import(dir);
            status = n == 0 ? "No mods found there." : $"Imported {n} mod file(s).";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { status = e.Message; }
        deck.Refresh();
    }

    async Task ImportOld()
    {
        var dirs = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Choose the old runner folder (it holds data and cache)" });
        var dir = dirs.Count > 0 ? dirs[0].TryGetLocalPath() : null;
        if (dir != null) await Import(dir);
    }

    async Task Import(string dir)
    {
        busy = true;
        Say("Copying saves and shaders. This can take several minutes...");
        try
        {
            var n = await Task.Run(() => ModFiles.ImportOldInstall(dir));
            status = n == 0 ? "Nothing new found there." : $"Imported {n} files.";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { status = e.Message; }
        busy = false;
        deck.Refresh();
    }

    async Task BrowseGame()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Choose game_scarlett_master.exe",
            FileTypeFilter = new[] { new FilePickerFileType("Game") { Patterns = new[] { "*.exe" } } },
        });
        var path = files.Count > 0 ? files[0].TryGetLocalPath() : null;
        if (path == null) return;
        config.GameExe = path;
        Save();
        deck.Refresh();
    }

    void TakeGameChanges()
    {
        if (!Game.ReadSettings(config)) return;
        Save();
    }

    void Save()
    {
        try { config.Save(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { status = "Could not save: " + e.Message; }
    }

    async void Play()
    {
        var problem = Game.Problem(config);
        if (problem != null) { Say(problem); return; }
        Save();
        busy = true;
        Say("Starting... The first start takes a long time while shaders are prepared. F9 shows FPS, F10 opens settings.");
        try
        {
            var c = config;
            if (c.Prepare && Game.HasPipelineList)
            {
                using var compile = await Task.Run(() => Game.Start(c, preparing: true));
                var window = new PrepareWindow(compile);
                window.Show(this);
                try { await Game.WaitForPrepare(compile); }
                finally { window.Done(); }
                if (window.Cancelled)
                {
                    busy = false;
                    Say("Cancelled.");
                    return;
                }
            }
            using var p = await Task.Run(() => Game.Start(c));
            await p.WaitForExitAsync();
            TakeGameChanges();
            status = p.ExitCode == 0 ? "Game closed." : $"The game closed with an error ({p.ExitCode}). See the logs folder.";
        }
        catch (Exception e) { status = "Could not start: " + e.Message; }
        busy = false;
        deck.Refresh();
    }

    void OpenUrl(string url)
    {
        try
        {
            var info = new ProcessStartInfo(OperatingSystem.IsWindows() ? url : "xdg-open") { UseShellExecute = OperatingSystem.IsWindows() };
            if (!OperatingSystem.IsWindows()) info.ArgumentList.Add(url);
            Process.Start(info);
        }
        catch (Exception e) { Say(e.Message); }
    }

    void Open(string folder)
    {
        try
        {
            Directory.CreateDirectory(folder);
            var info = new ProcessStartInfo(OperatingSystem.IsWindows() ? "explorer.exe" : "xdg-open") { UseShellExecute = false };
            info.ArgumentList.Add(folder);
            Process.Start(info);
        }
        catch (Exception e) { Say(e.Message); }
    }
}

static class RowExtensions
{
    /// A row that is only live while the condition holds.
    public static Row With(this Row row, Func<bool> enabled) { row.Enabled = enabled; return row; }
}
