# Installation (Windows)

Needs Windows 10 or 11 (64-bit), a graphics card with Direct3D 12, and your own copy of the game.

1. Download `ReD_LIne-v0.1.0-windows-x64.zip` and `SHA256SUMS.txt` from the [latest release](https://github.com/mjostafa2229/ReD_LIne/releases/latest). Compare the checksum: `Get-FileHash -Algorithm SHA256 .\ReD_LIne-v0.1.0-windows-x64.zip`.
2. Extract the zip to a folder you can write to (not inside the game folder, not in `Program Files`).
3. Add the Microsoft D3D12 runtime, which is not included: download the NuGet package `Microsoft.Direct3D.D3D12` 1.620.x from nuget.org (a `.nupkg` is a zip file), and copy `D3D12Core.dll` and `d3d12SDKLayers.dll` from `build/native/bin/x64/` into the same folder as `ReD_LIne-engine.exe`.
4. Optional: AMD FidelityFX DLLs (for FSR) and NVIDIA DLSS DLLs, from their makers, beside the engine.
5. Open `ReD_LIne.exe`. On the **Game** page press **Browse** and choose `game_scarlett_master.exe`.
6. Pick a graphics preset, then press **PLAY**. The first start prepares shaders and takes a long time. Do not close it.

Saves and settings live in the `saves` folder beside the launcher; caches (shaders, pipelines) in `cache`.
