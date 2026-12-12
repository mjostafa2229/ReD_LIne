//! ReD_LIne's performance panel (F9): a black tile with a red slash, the frame rate large, the
//! frame time and 1 % low beside it, and the last frames' times as bars.

use super::super::panels;
use super::canvas::{Align, Canvas};
use super::paint::Snapshot;

/// The reference's height: layouts are drawn for a screen of this many pixels and scaled to the
/// screen's own.
const REF_H: f32 = 941.0;

const INK: [u8; 3] = [17, 17, 19];
const WHITE: [u8; 3] = [242, 240, 235];
const GREY: [u8; 3] = [140, 140, 146];
const RED: [u8; 3] = [230, 36, 41];

/// Reference units to pixels for a screen `height` high.
pub(super) fn scale(height: u32) -> f32 {
    (height as f32 / REF_H).max(0.5)
}

const W: f32 = 236.0;
const H: f32 = 84.0;

/// The colour under the text at (`x`, `y`) in reference units, and how solid it is.
fn under(s: &Snapshot, x: f32, y: f32) -> ([u8; 3], f32) {
    // The corner cut off at the bottom right.
    if (W - x) + (H - y) < 18.0 {
        return (INK, 0.0);
    }
    // The red slash at the left edge.
    let slant = x - (H - y) * 0.25;
    if (-8.0..5.0).contains(&slant) || (8.0..11.0).contains(&slant) {
        return (RED, 1.0);
    }
    // Frame-time bars: a frame of 50 ms or more fills the height; over 34 ms is red.
    const LEFT: f32 = 30.0;
    const STEP: f32 = 5.0;
    if x >= LEFT && y >= 54.0 && y < 76.0 {
        let n = ((x - LEFT) / STEP) as usize;
        if let Some(&ms) = s.recent.get(n)
            && (x - LEFT) % STEP < 3.5
            && 76.0 - y <= (ms / 50.0 * 22.0).clamp(2.0, 22.0)
        {
            return (if ms > 34.0 { RED } else { WHITE }, 1.0);
        }
    }
    (INK, 0.92 * panels::opacity())
}

pub(super) fn paint(s: &Snapshot, height: u32) -> Canvas {
    let k = scale(height) * panels::scale();
    let (w, h) = ((W * k).ceil() as u32, (H * k).ceil() as u32);
    let mut c = Canvas::new(w, h);
    c.k = k;
    let figure = |v: f64, places: usize| if s.fps > 0.0 { format!("{v:.places$}") } else { "--".into() };
    // The frame rate; with frame generation, the rate the screen shows beside "FPS".
    let wide = c.text(28.0 * k, 4.0 * k, 36.0 * k, 700, WHITE, 1.0, Align::Left, &figure(s.fps, 0)) / k;
    c.text((32.0 + wide) * k, 11.0 * k, 13.0 * k, 700, RED, 1.0, Align::Left, "FPS");
    if s.generation.0 > 1 {
        let shown = format!("FG {:.0}", s.screen_fps);
        c.text((32.0 + wide) * k, 28.0 * k, 13.0 * k, 600, GREY, 1.0, Align::Left, &shown);
    }
    let ms = format!("{} ms", figure(s.frame_ms, 1));
    c.text(152.0 * k, 9.0 * k, 14.0 * k, 600, WHITE, 1.0, Align::Left, &ms);
    let low = if s.counted { format!("1% {:.0}", s.low1_fps) } else { "1% --".into() };
    c.text(152.0 * k, 28.0 * k, 13.0 * k, 600, GREY, 1.0, Align::Left, &low);
    // The background goes under what is drawn (premultiplied pixels).
    for (y, row) in c.px.chunks_exact_mut((w * 4) as usize).enumerate() {
        for (x, p) in row.chunks_exact_mut(4).enumerate() {
            let (colour, solid) = under(s, (x as f32 + 0.5) / k, (y as f32 + 0.5) / k);
            let a = f32::from(p[3]) / 255.0;
            let below = solid * (1.0 - a);
            for i in 0..3 {
                p[i] = (f32::from(p[i]) + below * f32::from(colour[i])).round().min(255.0) as u8;
            }
            p[3] = ((a + below) * 255.0).round() as u8;
        }
    }
    c
}
