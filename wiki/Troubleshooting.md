# Troubleshooting

**The game does not start.** Check that `D3D12Core.dll` and `d3d12SDKLayers.dll` (1.620) are beside `ReD_LIne-engine.exe`, and that you chose `game_scarlett_master.exe`. Read the end of `play.log`.

**The first start takes forever.** It prepares shaders. Leave it running; the next starts are fast. Keep the `cache` folder.

**1 or 2 FPS.** Probably the graphics card ran out of memory and Windows moved data to RAM. Check the "card's own in use" line, turn on "Save graphics card memory" or lower the streaming memory and the output resolution. Changing the upscaler mode while playing leaves old memory in use until you restart.

**Red dot rows on cars, floors and walls.** Cards without DXR 1.1: turn on "Drop the ray-tracing passes".

**Everything in shade is almost black.** A limit of cards without DXR 1.1 (no indirect light). No setting fixes it yet.

**Daylight looks blown out.** Set exposure to -0.75 (F10 menu).

**Freezes when the world loads or when driving fast.** Look in `play.log` for "failed again when read again". If one game file is named, copy your game files again (and check the drive with `chkdsk`).

**The game stops while loading and the PC is low on memory.** Close other programs. With 16 GB, the prologue is the heaviest part.

**Mouse look does not work with a tool that sends fake input.** The game takes real mouse input; synthetic relative mouse moves may not reach it.

Still stuck? [Open an issue](https://github.com/mjostafa2229/ReD_LIne/issues/new/choose) with `play.log`.
