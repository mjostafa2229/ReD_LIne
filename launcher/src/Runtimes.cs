using System.IO.Compression;
using System.Security.Cryptography;

namespace UniLauncher;

/// The Microsoft D3D12 runtime (Agility SDK) the engine needs beside it. It is not shipped with ReD_LIne: the launcher
/// fetches Microsoft's own NuGet package and checks it against a hash fixed here before it takes the two DLLs out.
public static class Runtimes
{
    public const string Version = "1.620.2";
    const string Url = "https://api.nuget.org/v3-flatcontainer/microsoft.direct3d.d3d12/1.620.2/microsoft.direct3d.d3d12.1.620.2.nupkg";
    const string Sha256 = "70489669c2bbeaf318b62d72b0ac3e753d521387bfc848c9763791c4e920bfcc";
    static readonly string[] Files = { "D3D12Core.dll", "d3d12SDKLayers.dll" };

    public static bool Present => Files.All(f => File.Exists(Path.Combine(Paths.Bin, f)));

    /// Downloads, checks and unpacks the two DLLs beside the engine. Returns null when done, else what went wrong.
    public static async Task<string?> Get(Action<string> say)
    {
        var temp = Path.Combine(Path.GetTempPath(), $"redline-d3d12-{Guid.NewGuid():N}.nupkg");
        try
        {
            say("Downloading the Microsoft D3D12 runtime (35 MB)...");
            using (var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) })
            using (var response = await http.GetAsync(Url, HttpCompletionOption.ResponseHeadersRead))
            {
                response.EnsureSuccessStatusCode();
                await using var file = File.Create(temp);
                await response.Content.CopyToAsync(file);
            }
            say("Checking the download...");
            string hash;
            await using (var read = File.OpenRead(temp)) hash = Convert.ToHexString(await SHA256.HashDataAsync(read)).ToLowerInvariant();
            if (hash != Sha256) return "The download does not match the expected file (checksum). Nothing was installed.";
            using var zip = ZipFile.OpenRead(temp);
            foreach (var name in Files)
            {
                var entry = zip.GetEntry("build/native/bin/x64/" + name);
                if (entry == null) return $"{name} is not in the package.";
                var target = Path.Combine(Paths.Bin, name);
                entry.ExtractToFile(target + ".part", true);
                File.Move(target + ".part", target, true);
            }
            return null;
        }
        catch (Exception e) when (e is HttpRequestException or IOException or UnauthorizedAccessException or InvalidDataException or TaskCanceledException)
        {
            return "Could not get the runtime: " + e.Message;
        }
        finally { try { File.Delete(temp); } catch (IOException) { } }
    }
}
