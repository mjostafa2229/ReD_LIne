# The launcher, page by page

The launcher is controlled with the mouse. Click a tab at the top, click a value to change it, use the wheel to scroll. Point at a line to read about it on the right. **PLAY** is always at the bottom right.

- **Game:** the one-time D3D12 runtime download (shown only while it is missing), the game file, the graphics preset (Extreme Low to Ultra; changing any option afterwards makes it Custom), the frame rate cap, which Xbox the game thinks it is (Series S asks for less), and the streaming memory.
- **Display, Textures, Shadows, Lighting, World:** the graphics options. "default" keeps the game's own value.
- **Performance:**
  - *Drop the ray-tracing passes* removes the red dot rows on cars, floors and walls on cards without DXR 1.1. Leave it on for GTX cards; turn it off on RTX and new AMD cards.
  - *Fix indoor glow* stops the glow inside buildings on GTX cards without ray tracing.
  - *Save graphics card memory* is for 720p on 6 GB cards.
  - *Prepare pipelines before the game appears* builds the shaders first, with a progress window.
  - *Extra speed switches* and *Turn off mirror reflections* are experimental.
- **Mods:** a switch for all mods, one per mod, and import from a CNF folder.
- **Saves:** ready-made saves. Your own are kept the first time, and *Restore my saves* brings them back. Close the game first.
- **System:** the cache folder, importing from an old install, the logs folder, support link and licenses. On Linux, the Proton version.

In the game: **F9** shows FPS, **F10** opens the settings menu (draw distance, crowd and traffic sliders apply live).
