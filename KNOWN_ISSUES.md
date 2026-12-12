# Known problems (v0.1.1)

- **Near-black shading on cards without DXR 1.1** (GTX 16 series and older): characters and shaded buildings look almost black in sunlight. There is no indirect light on these cards. A brightening pass was tried and made the picture look washed out, so it is off.
- **Haze in some interiors** (a gas station, the prison common room). Cause not found yet.
- **Red dot rows on cars, floors and walls** on cards without DXR 1.1: switch on "Drop the ray-tracing passes" (Performance page, on by default). It was checked on foot only; cars are not confirmed. It may cost a little FPS.
- **Speed:** on a Ryzen 3 4100 with a GTX 1660 Super the farm runs at 23 to 25 FPS and a town at about 20 FPS at 1080p output with FSR. The 24 FPS cap gives the most even frames.
- **Loading stalls** of 2 to 9 seconds when the world loads, and a few freezes. One damaged game file (`ttdb_terrain_image_based_0_1.ttpf` in the author's copy) caused repeated read failures: copy your game files again if the log shows "failed again when read again".
- **Memory:** with 16 GB of RAM, the prologue can run short; close other programs.
- **Linux:** starts the Windows engine under Proton with `umu-run`. Not yet run against the game by the author.
- **Launcher:** the new interface has been checked in rendered images and not much on real hardware. The mouse is the only way to control it.
- **Not tested:** driving with the keyboard, dark interiors, reflections, busy streets.

Found something else? Open an issue and attach `cache/logs/play.log`.
