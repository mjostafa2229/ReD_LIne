# Installation (Linux)

The Linux build is a native launcher that starts the Windows engine under Proton with `umu-run`. It has **not been run against the game by the author yet**, so expect to help find the problems.

You need: `umu-launcher` (`umu-run` on the PATH), a Proton build such as GE-Proton in `~/.local/share/Steam/compatibilitytools.d` (or the Steam Flatpak folder), a Vulkan driver that vkd3d-proton accepts, and the game files on a drive Linux can read.

1. Download `ReD_LIne-v0.1.1-linux-x64.zip` from the latest release and extract it.
2. Open the launcher and press **Get** next to "Get the D3D12 runtime" (Game or System page), or add `D3D12Core.dll` and `d3d12SDKLayers.dll` (Agility SDK 1.620.2) beside `ReD_LIne-engine.exe` by hand.
3. `chmod +x ReD_LIne` and run `./ReD_LIne`.
4. **Game** page: choose `game_scarlett_master.exe`. **System** page: choose the Proton version.
5. Press **PLAY**. The first start makes a Wine prefix in `~/.local/share/red-line/prefix` and then prepares shaders.

Cards without DXR 1.1 (GTX 16 series) use the same ray-tracing fallback as on Windows; keep "Drop the ray-tracing passes" on. If something fails, attach `cache/logs/play.log` to an issue.
