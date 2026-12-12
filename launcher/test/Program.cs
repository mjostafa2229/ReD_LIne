using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using UniLauncher;

var tmp = Directory.CreateTempSubdirectory("unil").FullName;
Paths.Home = tmp;
var fails = 0;
void Check(bool ok, string what) { Console.WriteLine((ok ? "ok   " : "FAIL ") + what); if (!ok) fails++; }

var c = Config.Load();
foreach (var level in Enumerable.Range(0, 5))
    Check(Catalog.Preset(level).All(kv => kv.Value == "default" || Catalog.All.Single(s => s.Key == kv.Key).Choices.Contains(kv.Value)), $"preset {Catalog.PresetNames[level]} values are valid");

// settings.ini: existing lines kept, managed keys replaced, no duplicates, idempotent
Directory.CreateDirectory(Path.GetDirectoryName(Paths.SettingsIni)!);
File.Copy(args[0], Paths.SettingsIni, true);
c.ApplyPreset(0);
c.Values["draw_scale"] = "default";
var before = File.ReadAllLines(Paths.SettingsIni);
Game.WriteSettings(c);
var after = File.ReadAllLines(Paths.SettingsIni);
Game.WriteSettings(c);
Check(after.SequenceEqual(File.ReadAllLines(Paths.SettingsIni)), "writing twice changes nothing");
Check(after.Count(l => l.StartsWith("lod_scale =")) == 1 && after.Contains("lod_scale = 0.5"), "Extreme Low writes lod_scale 0.5 once");
Check(after.Contains("texture_detail = 2 levels down") && after.Contains("resolution = 1920x1080"), "texture and resolution written");
Check(before.Where(l => l.StartsWith(";") || l.StartsWith("[")).All(after.Contains), "comments and sections kept");

Check(after.Contains("tex_lod_scale_global = 0.25") && after.Contains("tex_lod_scale_slod4 = 8"), "Extreme Low sets texture distance");
c.GlowFix = true; c.StreamBudget = "2000"; c.NoMirrors = true;
var env = Game.Variables(c, p => p);
Check(env["LARP_SKIP_MIRRORS"] == "1", "mirrors switched off");
Check(env["LARP_LEAVE_OUT"].Split(',').Length == 25, "glow fix leaves out 25 shaders");
Check(env["LARP_MENU"] == "1" && !env.ContainsKey("LARP_FRAME_RATE"), "F10 menu on, frame cap not locked");
Check(!Game.ReadSettings(c), "nothing changed in game, nothing taken over");
File.WriteAllLines(Paths.SettingsIni, File.ReadAllLines(Paths.SettingsIni).Select(l => l.StartsWith("lod_scale =") ? "lod_scale = 2" : l.StartsWith("frame_rate =") ? "frame_rate = 60" : l));
Check(Game.ReadSettings(c) && c.Values["lod_scale"] == "2" && c.FrameRate == "60" && c.Preset == Catalog.Custom, "F10 changes are taken over");
Game.WriteSettings(c);
Check(File.ReadAllLines(Paths.SettingsIni).Contains("lod_scale = 2"), "and are kept on the next start");
var scaled = Config.Load();
scaled.ApplyPreset(0);
scaled.Values["draw_scale"] = "40%";
Game.WriteSettings(scaled);
Check(File.ReadAllLines(Paths.SettingsIni).Contains("small_cull_threshold = default") && File.ReadAllLines(Paths.SettingsIni).Contains("lod_scale = default"), "a draw distance scale takes over the distances");
Check(string.Join(" ", Game.Arguments(c, "G")) == "run G --execute --console series-s --stream-budget 2000 -- -skipToIIS", "runner arguments");
var progress = PrepareWindow.Read("1200 83000 2\n");
Check(progress is { Ready: false, Made: 1200, Of: 83000, Saving: true }, "progress line read");
Check(PrepareWindow.Read("ready\n") is { Ready: true } && PrepareWindow.Read("12") == null && PrepareWindow.Read("") == null, "ready and half-written lines");
Check(Game.Variables(c, p => p, true).ContainsKey("LARP_PREPARE_FILE") && !env.ContainsKey("LARP_PREPARE_FILE"), "only the prepare step reports progress");
Check(string.Join(" ", Game.Arguments(c, "G", true)) == "prepare G", "prepare arguments");
c.GameExe = "/x/project americas/game_scarlett_master.exe";
Check(Linux.Batch(c).Contains("\"Z:\\x\\project americas\\game_scarlett_master.exe\""), "Linux batch quotes the game path");
// a compile step that says "ready" and never leaves is ended
Directory.CreateDirectory(Paths.Logs);
File.WriteAllText(Paths.Progress, "ready\n");
var stuck = System.Diagnostics.Process.Start("sleep", "60");
var clock = System.Diagnostics.Stopwatch.StartNew();
await Game.WaitForPrepare(stuck, TimeSpan.FromSeconds(1));
Check(stuck.HasExited && clock.Elapsed < TimeSpan.FromSeconds(10), "a step that does not close is ended");
c.Save();
Check(Config.Load().StreamBudget == "2000", "config saved and loaded");

var cnf = Path.Combine(tmp, "cnf"); Directory.CreateDirectory(Path.Combine(cnf, "mods", "x"));
File.WriteAllText(Path.Combine(cnf, "mods", "a.asi"), "1"); File.WriteAllText(Path.Combine(cnf, "mods", "x", "a.ini"), "2");
Check(ModFiles.Import(cnf) == 2 && ModFiles.Import(cnf) == 0, "mods imported once");
var old = Path.Combine(tmp, "old"); Directory.CreateDirectory(Path.Combine(old, "data", "7952987A"));
File.WriteAllText(Path.Combine(old, "data", "7952987A", "save"), "s"); Directory.CreateDirectory(Path.Combine(old, "cache")); File.WriteAllText(Path.Combine(old, "cache", "p"), "p");
Check(ModFiles.ImportOldInstall(old) == 2 && ModFiles.ImportOldInstall(old) == 0, "saves and shaders imported once");
var other = Path.Combine(tmp, "elsewhere"); Directory.CreateDirectory(other);
c.CacheDir = other; c.Save(); Config.Load();
Check(Game.Variables(c, p => p)["LARP_CACHE_DIR"] == other, "chosen cache folder is used");
Check(ModFiles.ImportOldInstall(old) == 1 && File.Exists(Path.Combine(other, "p")), "import puts shaders in the chosen cache");
c.CacheDir = ""; c.Save(); Config.Load();
Check(Paths.Cache == Path.Combine(Paths.Runner, "cache"), "default cache folder");
ModFiles.Set("a.asi", false);
Check(ModFiles.All().Single().On == false, "mod switched off");

// saves: installing keeps the player's own once, restoring brings them back
Directory.CreateDirectory(SaveFiles.Folder);
File.WriteAllText(Path.Combine(SaveFiles.Folder, "mine"), "1");
var saveZip = Path.Combine(tmp, "s.zip");
using (var z = System.IO.Compression.ZipFile.Open(saveZip, System.IO.Compression.ZipArchiveMode.Create))
    using (var s = new StreamWriter(z.CreateEntry("saves/theirs").Open())) s.Write("2");
SaveFiles.InstallZip(saveZip);
SaveFiles.InstallZip(saveZip);
Check(File.Exists(Path.Combine(SaveFiles.Folder, "theirs")) && File.Exists(Path.Combine(SaveFiles.Backup, "mine")), "save installed, own saves kept");
SaveFiles.Restore();
Check(File.Exists(Path.Combine(SaveFiles.Folder, "mine")) && !SaveFiles.HasBackup, "own saves restored");
var empty = Path.Combine(tmp, "e.zip");
using (System.IO.Compression.ZipFile.Open(empty, System.IO.Compression.ZipArchiveMode.Create)) { }
var refused = false;
try { SaveFiles.InstallZip(empty); } catch (InvalidDataException) { refused = true; }
Check(refused && File.Exists(Path.Combine(SaveFiles.Folder, "mine")), "a zip without saves changes nothing");

var runtimeFolder = Path.Combine(tmp, "rt"); Directory.CreateDirectory(runtimeFolder);
var savedHome = Paths.Home; Paths.Home = runtimeFolder;
Check(!Runtimes.Present, "runtime missing in an empty folder");
var runtimeProblem = Runtimes.Get(_ => { }).GetAwaiter().GetResult();
Check(runtimeProblem == null && Runtimes.Present && new FileInfo(Path.Combine(runtimeFolder, "D3D12Core.dll")).Length == 4874024, "runtime downloaded, checked and unpacked");
Paths.Home = savedHome;

AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
var w = new MainWindow();
w.Show();
var deck = (Deck)w.Content!;
for (var i = 0; i < deck.Sections.Count; i++)
{
    deck.Open(i);
    Dispatcher.UIThread.RunJobs();
    AvaloniaHeadlessPlatform.ForceRenderTimerTick();
    w.CaptureRenderedFrame()!.Save(Path.Combine(args[1], $"tab{i}.png"));
}
var pw = new PrepareWindow(null);
pw.Update(PrepareWindow.Read("31874 83191 0\n")!);
pw.Show();
Dispatcher.UIThread.RunJobs();
AvaloniaHeadlessPlatform.ForceRenderTimerTick();
pw.CaptureRenderedFrame()!.Save(Path.Combine(args[1], "prepare.png"));
Console.WriteLine(fails == 0 ? "ALL PASSED" : $"{fails} FAILED");
return fails;
