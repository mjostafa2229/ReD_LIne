# Getting more FPS on a weak PC

What worked on a Ryzen 3 4100 (4 cores) with a GTX 1660 Super (6 GB, no ray tracing), 1080p output with FSR. Your PC will differ; change one thing at a time.

**Know what limits you.** On a weak CPU the frame rate falls as the number of draws per frame rises (about 2,900 draws gave 23 to 25 FPS, about 4,500 gave 19). Lowering the render resolution does not help when the CPU is the limit. See [Reading play.log](Reading-play.log).

**Things that help the CPU**
- Lower **Crowd density** and **Traffic density** (World page, or F10 in the game). 10 to 25% makes a big difference in towns.
- Lower **Draw distance scale**.
- Use a frame cap that your PC can hold. **24** gave the most even frames; a cap above what you reach does nothing.
- Leave **Prepare pipelines** on, and keep your cache folder when updating.

**Things that are cheap on a 6 GB card**
- Textures at high and streaming at medium cost almost no FPS while there is free card memory (watch the "card's own in use" line).
- If the card runs out of memory the game drops to 1 or 2 FPS. Turn on **Save graphics card memory** or lower streaming memory.

**Exposure and lighting**
- Exposure -0.75 stopped the daylight blowout on the author's PC (the in-game option takes steps of a quarter).
- Cards without DXR 1.1 have no indirect light, so shaded areas stay dark. Raising lighting options did not fix that and cost FPS.

**RAM:** with 16 GB the prologue can run short. Close browsers and other programs before loading.
