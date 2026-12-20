# Flow loops: a shader's light, baked into overlay frames

The owner's water for the Earth Day pond (his add-on of 2026-12-20, `source/`: `PondFlow.shader`, `PondFlow.cs.txt`, his
`README_RU.md`) is a GPU shader: per pixel of his pond picture it moves bright streaks down the waterfall, foams at its foot and
spreads rings and glints over the pond, in a 6 s loop. The playtest draws flat pictures only (no shaders on the phone), so the
effect is baked offline into a seamless loop of overlay frames that the game draws over the unchanged picture. The owner asked
for the principle to be kept for other animations; this folder is that.

## The principle

The shader computes a value `v` for each pixel of colour `c` (the picture's sRGB bytes / 255) and returns

    lerp(c, W, v)   if v > 0   (brightened toward the colour W)
    c * (1 + v)     if v < 0   (darkened)

Both are exactly an alpha overlay drawn over the picture, `c * (1 - a) + k * a`:

- `v > 0`: colour `k = W`, opacity `a = v` (`lerp(c, W, v) = c (1 - v) + W v`);
- `v < 0`: colour `k = black`, opacity `a = -v` (`c (1 + v) = c (1 - |v|) + 0 |v|`).

So every phase of the loop is one RGBA overlay (straight alpha; over a half-transparent pixel its opacity is `a` times the
pixel's alpha, exact on opaque pixels), independent of what is drawn under the picture. The game draws the picture, then the
current phase's overlay stretched over its crop of the picture, cross-fading between neighbouring frames for smooth motion.
The loop is seamless when every time term of the effect is an integer multiple of `t` (`t` from 0 to 2 pi): `flow.py` checks
that `t = 0` and `t = 2 pi` give the same values. An opacity over 1 (a lerp past `W`) would not be exact; the pond's `v` stays
within -0.15 .. 0.96.

## The files

- `flow.py`: the generic bake. It loads the picture and a value module, evaluates it at `FRAMES` phases
  `t = 2 pi k / FRAMES` on the gated pixels' centres `(x + 0.5, y + 0.5)`, turns `v` into the overlay, crops every frame to the
  union box of the pixels any frame shows (8-bit opacity over 0, whole picture pixels), scales it by `SCALE` (Lanczos on
  premultiplied float colour) and writes lossy WebP with alpha (`PREFIX-001.webp` on). With `--review DIR` it also writes the
  game's look as a video (the decoded frames stretched back over the picture, bilinear as a GPU samples them), the same beside
  the exact effect computed at native size, and side-by-side stills of chosen phases.
- `pond_v5.py`: the owner's `wet()` in numpy, every constant his, HLSL's `smoothstep`, `lerp`, `sin`, `cos` and `exp` in float64,
  the fragment's gate (alpha over 0.01, inside the region 191..1510 × 288..738 of the native 1678 × 839 pond, green and blue
  both over red by 0.015), gamma space (the PNG's bytes), the material's defaults (stream 1, ripples 0.85).
- `bake_earthday_pond.py`: the Earth Day pond's settings (96 frames over 6 s, scale 0.5625: a 1080 px phone draws the pond
  about 944 px wide; WebP colour 95, alpha lossless, about 3.3 MB) into `playtest/herovideo/earthday-water-NNN.webp`.
  `tools/earth-day/prepare_earthday.py` calls it and writes the crop and the frame count into the kit's `EarthDayScene.cs`.

## Baking another loop

1. Write a value module (any `.py`, loaded by path) with `value(px, py, rgb, t)` returning `v` for arrays of pixels (`px`, `py`
   the centres in the picture's own pixels, y down; `rgb` shape `(n, 3)` in 0..1; `t` in radians), and optionally
   `gate(px, py, rgb, alpha)` (which pixels it touches; default alpha over 0), `WHITE` (the colour it brightens toward; default
   white) and `shaded(rgb, v, white)` (the exact result for the review; default the formulas above, clamped). Keep every time
   term an integer multiple of `t`.
2. Run `python3 -I tools/water-flow/flow.py PICTURE MODULE OUT_PREFIX --frames 96 --scale 0.5625 --quality 95
   --alpha-quality 100 --seconds 6 --review DIR --stills 0,17,50`, look at the review, and settle the frames, scale and quality
   (the colour of such an overlay is only `W` or black, but it flips sharply where `v` changes sign, so it needs a high colour
   quality; the opacity carries the light, so keep it lossless).
3. Record the new frames (`client/THIRD_PARTY_NOTICES.md`, the picture's `SOURCE.md`) and give the game their crop, count and
   loop length.

A port is only as good as its match with the shader: check it against the owner's renders (his video or a Unity capture), as
`write_review` shows the exact effect beside the baked one.

## The Unity client

Unity can use the owner's shader directly instead (his `PondFlow.shader` and `PondFlow.cs` on the park, the pond sprite at its
native size outside any atlas, as his README says): then no frames are needed there. The baked frames are for the playtest, which
draws only flat pictures.
