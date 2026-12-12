<p align="center"><img src="icon.png" width="140" alt="ReD_LIne icon"></p>

<h1 align="center">ReD_LIne</h1>

<p align="center"><b>A launcher built to get more frames out of modest PCs.</b></p>

<p align="center"><a href="https://buymeacoffee.com/mostafa3603"><b>&#9749; Buy me a coffee</b></a></p>

<p align="center"><a href="https://mjostafa2229.github.io/ReD_LIne/"><b>▶ Try the launcher</b></a> &nbsp;·&nbsp; <a href="https://mjostafa2229.github.io/ReD_LIne/#menu"><b>▶ Try the in-game F10 menu</b></a></p>

> **First release: v0.1.1.** It is an early release for modest PCs. The Windows build is the one the author plays on; the Linux build starts the Windows engine under Proton and has not been run against the game by the author yet. See [Download](#download).

> **You need to get your own game files.** None are included, and none will be.

---

> Guides: [wiki pages](wiki/Home.md). Known problems: [KNOWN_ISSUES.md](KNOWN_ISSUES.md). Found a bug? [Open an issue](https://github.com/mjostafa2229/ReD_LIne/issues/new/choose) and attach `cache/logs/play.log`.

## Contents

- [What is ReD_LIne?](#what-is-red_line)
- [Why another launcher?](#why-another-launcher)
- [Features](#features)
- [Performance options](#performance-options)
- [Target hardware](#target-hardware)
- [Download](#download)
- [How it works](#how-it-works)
- [Folder layout](#folder-layout)
- [In-game keys](#in-game-keys)
- [FAQ](#faq)
- [Troubleshooting](#troubleshooting)
- [Build from source](#build-from-source)
- [Roadmap](#roadmap)
- [Credits](#credits)
- [Disclaimer](#disclaimer)

---

## What is ReD_LIne?

ReD_LIne is a desktop launcher with its own build of the [LARP](https://github.com/larpcity/larp) compatibility layer. LARP translates an Xbox Series build of a game so that it can run on a Windows PC with Direct3D 12. ReD_LIne puts the settings, mods, saves and shader preparation in one window, so you don't have to edit text files or batch scripts.

<p align="center"><img src="screenshot.png" width="700" alt="ReD_LIne launcher"></p>

## Why another launcher?

Most builds are tuned for powerful graphics cards. ReD_LIne started on a 4-core processor and a GTX card without ray tracing, where the processor is what holds the frame rate back. So the focus is on **cutting work for the CPU** and on **making older GTX cards look right**.

It is not claimed to be the fastest build for every PC. Proper before-and-after numbers will be published once testing is done.

## Features

| Area | What you get |
|---|---|
| **Graphics** | Presets from Extreme Low to Ultra, plus individual settings for textures, shadows, lighting, water, world detail and more |
| **Upscaling** | FSR or DLSS, with selectable render size and sharpening |
| **Frame generation** | 2x to 4x, depending on your card |
| **Frame cap** | 15, 20, 24, 30, 40 or 60 FPS, or no cap |
| **Shaders** | Prepares them before the game appears, with a progress window |
| **Setup** | One button downloads and checks the Microsoft D3D12 runtime |
| **Mods** | Mods folder with an on/off switch per mod, and import from an older install |
| **Saves** | Install ready-made saves; your own are backed up and can be restored |
| **Console profile** | Run as Series S (lighter) or Series X |
| **Streaming memory** | Set a budget that fits your graphics card |
| **Platforms** | Windows is the focus; Linux support through Proton is experimental |

## Performance options

These are the settings that matter most on a weak PC.

- **Draw distance:** from 20% to 150%. Lower values draw fewer objects, which saves processor time. Expect more pop-in.
- **Crowd density:** from 0% to 150%. Fewer people means less AI, animation and drawing.
- **Traffic density:** from 0% to 150%. Fewer cars on the road and parked.
- **Turn off mirror reflections** *(experimental)*: skips drawing the scene a second time for mirrors. Mirrors will look frozen or black.
- **Frame cap of 15 or 20 with frame generation:** for processors that can't hold 30. It looks smoother, but controls still respond at the lower rate.
- **Extra speed switches** *(experimental)*: additional caches and higher priority for the threads that record graphics work.
- **Streaming fix:** stops the texture streaming system from burning a processor core when video memory is full.
- **Ray tracing fallback:** lets cards without the needed ray tracing support run, with an option to reduce indoor glow.

Crowd and traffic sliders only work on the specific game build they were written for.

## Target hardware

Development machine:

| Part | Model |
|---|---|
| Processor | AMD Ryzen 3 4100 (4 cores, 8 threads) |
| Graphics | NVIDIA GeForce GTX 1660 Super, 6 GB |
| Memory | 16 GB |

The goal is a steady 30 FPS on screen at 1080p. That goal has **not** been confirmed yet.

Rough expectations:

- A 64-bit Windows 10 or 11 PC
- A Direct3D 12 graphics card with at least 6 GB of video memory
- At least 16 GB of memory and a large page file
- An SSD with plenty of free space for the game and shader cache

## Download

Get the files from the [latest release](https://github.com/mjostafa2229/ReD_LIne/releases/latest): `ReD_LIne-v0.1.1-windows-x64.zip` or `ReD_LIne-v0.1.1-linux-x64.zip`, and `SHA256SUMS.txt` to check them.

The zip holds the launcher and the engine only. The Microsoft D3D12 runtime (Agility SDK 1.620.2) is not included: press **Get** next to "Get the D3D12 runtime" in the launcher (Game or System page). It downloads Microsoft's own package and checks it before use. The upscaler DLLs (AMD FidelityFX, NVIDIA DLSS) are optional and also not included. `README.txt` in the zip has the manual steps.

## How it works

1. Open `ReD_LIne.exe`.
2. Press **Browse** and choose your own game's executable.
3. Pick a graphics preset.
4. Press **PLAY**. The first start takes a long time while shaders are prepared.

## Folder layout

| Item | Purpose |
|---|---|
| `ReD_LIne.exe` | The launcher |
| `ReD_LIne-engine.exe` and `.dll` files | The engine; leave them where they are |
| `saves/` | Your saves and game settings |
| `mods/` | Your mods |
| `cache/` | Prepared shaders and logs |
| `launcher.json` | Launcher options |

## In-game keys

| Key | Action |
|---|---|
| **F9** | Show the frame rate and statistics |
| **F10** | Open the settings menu |

## FAQ

**Is there a download?**
Not yet.

**Does it include the game?**
No. You need to get your own game files.

**Why is the first start so slow?**
Shaders are being prepared. Later starts are much faster.

**Will it run on my card?**
It has only been developed against one GTX 1660 Super. Other cards are untested.

**Does lowering the resolution help?**
Only if your graphics card is the limit. If your processor is, lower crowd, traffic and draw distance instead.

**Does frame generation make the game more responsive?**
No. It adds in-between frames, so motion looks smoother, but input still follows the real frame rate.

## Troubleshooting

| Problem | Try this |
|---|---|
| The game crashes | Untick the experimental options first |
| Stutter after an update | Let shader preparation finish before playing |
| Crashes after a few minutes | Make the Windows page file larger and close other programs |
| Blurry or missing textures | Raise the streaming memory budget, if your card has room |
| Low frame rate in the city | Lower crowd, traffic and draw distance |

Logs are in `cache/logs/`.

## Build from source

The source is in this repository: `engine/` (the LARP-based engine, Rust) and `launcher/` (the launcher, C# with Avalonia, .NET 8). Both are licensed GPL-3.0-or-later; see `LICENSE`. The engine builds for Windows (`x86_64-pc-windows-msvc`, for example with `cargo xwin build --target x86_64-pc-windows-msvc -p larp --profile zen2`); the replacement shaders need DXC. The launcher builds with `dotnet publish launcher/src/UniLauncher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true` (use `linux-x64` for Linux). `tools/make-linux-package.sh` assembles the Linux folder.

## Roadmap

- [x] Launcher with graphics presets
- [x] Shader preparation window
- [x] Mod manager
- [x] Save manager
- [x] Crowd, traffic and draw distance sliders
- [x] Mirror reflection switch
- [ ] Gameplay benchmarks
- [x] First public release (v0.1.1)
- [x] Source code (`engine/` and `launcher/`)
- [ ] Linux: run against the game and fix what breaks
- [ ] More of VODKA's CPU speed-ups, once measured on a 4-core PC

## Credits

- [LARP](https://github.com/larpcity/larp) and its contributors: the compatibility layer ReD_LIne's engine is built on (GPL-3.0-or-later).
- The authors of the upstream pull requests included in the engine: crowd and traffic sliders, recording thread priority, smaller memory blocks for 6 GB cards, and the streaming fix.
- [AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher): the save system idea and the ready-made saves.
- [VODKA](https://github.com/skuza-oss/vodka) by skuza (GPL-3.0-or-later): the sleep-then-spin frame wait and the frame-thread priority in the engine follow its code.
- AMD FidelityFX and NVIDIA DLSS for upscaling and frame generation.

## Disclaimer

- **You need to get your own game files.** ReD_LIne does not include or provide any game files.
- The author is not responsible for anything you do with this app.
- By using it, you accept full responsibility for how you use it.
- This project is not affiliated with or endorsed by any game publisher, console maker or hardware vendor.
- The software comes with no warranty of any kind.
