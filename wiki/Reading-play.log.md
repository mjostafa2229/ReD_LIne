# Reading play.log

The log is `cache/logs/play.log` (the logs folder button on the System page opens it). It has colour codes; strip them if you open it in a plain editor.

- `session watch ... minute N: in the world X fps` — the FPS for each minute.
- `times between presents ... longest` — the longest gap between two frames; a long gap is a freeze.
- `card's own in use A MB of a budget of B MB` — graphics card memory. If A reaches B, expect very low FPS.
- `hitch: frame interval` — a frame that took too long (65 ms or more).
- `a failed read decoded when read again` or `failed again when read again` — a game file read failed. If it names the same file every time, that file is damaged: copy your game files again.
- Draws per frame appear with the frame lines: on a weak CPU the FPS follows this number.

When you report a problem, attach the log and say which ReD_LIne version, your CPU, graphics card, driver and RAM.
