# Draft post (edit before using; not posted anywhere)

**ReD_LIne v0.1.0: an Xbox Series build runner for weak PCs (4-core CPU, GTX cards without ray tracing)**

I made a launcher and engine build for the LARP-style compatibility layer, tuned for a Ryzen 3 4100 and a GTX 1660 Super, where the CPU is the limit and there is no ray tracing. Most forks target RTX cards, so this is for the rest.

What it has:
- A new mouse-driven launcher, with presets from Extreme Low to Ultra and a 24 FPS cap for even frames.
- "Drop the ray-tracing passes", which removes the red dot rows on cars and walls on GTX cards.
- A graphics-card-memory saver for 720p on 6 GB cards.
- Windows and Linux (Linux under Proton, not yet tested against the game).

Honest numbers on my PC: 23 to 25 FPS on the open-world farm and about 20 FPS in town at 1080p output with FSR. Shaded areas are still near-black without DXR 1.1, and some interiors are hazy. It is an early release.

You need your own game files; none are included. GPL-3.0, full source in the repository. Parts follow LARP and VODKA.

Download, screenshots and known problems: https://github.com/mjostafa2229/ReD_LIne
Please test it on a weak PC and send a `play.log` if something breaks.
