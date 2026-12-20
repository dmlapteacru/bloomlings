"""The owner's water for the Earth Day pond (his PondFlow.shader of 2026-12-20, "Bloomlings · Вода для Earth Day Pond v5", kept in
tools/water-flow/source/), ported to numpy as a value module for flow.py.

wet() of the shader brightens a water pixel toward WHITE by value v > 0 (lerp(c, WHITE, v)) and darkens it by v < 0 (c * (1 + v)).
value() below returns that v (already multiplied by the aqua weight, as wet() does before it uses it), and gate() is the shader's
fragment test (alpha over 0.01, inside the region, the pixel's green and blue both over its red by 0.015): a pixel failing it keeps
its colour. Every constant is the shader's; smoothstep, lerp, sin, cos and exp are HLSL's (radians), computed in float64. The
coordinates are the native pond.png's pixels (1678 x 839, y down), a pixel's centre at (x + 0.5, y + 0.5); the colour is the PNG's
sRGB bytes / 255 (the shader works in gamma space: in a linear project it converts to gamma first). t runs 0 .. 2 pi over the
6 s loop, every time term an integer multiple of t, so t and t + 2 pi give the same water.

STREAM and RIPPLES are the material's defaults (the shader's _Flow 1 and _Ripples 0.85, PondFlow.cs's stream and ripples).
"""
import numpy as np

NATIVE = (1678, 839)
PERIOD_SECONDS = 6.0
WHITE = (0.86, 1.0, 1.0)
# The shader's region (both its fragment test and wet()'s early return), in pond pixels, bounds included.
REGION = (191.0, 288.0, 1510.0, 738.0)
MIN_ALPHA = 0.01
STREAM = 1.0
RIPPLES = 0.85


def smoothstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


def sqr(a):
    return a * a


def gate(px, py, rgb, alpha):
    """The fragment's test: which pixels the shader changes at all."""
    x0, y0, x1, y1 = REGION
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    return ((alpha > MIN_ALPHA) & (py >= y0) & (py <= y1) & (px >= x0) & (px <= x1)
            & (np.minimum(g, b) > r + 0.015))


def value(px, py, rgb, t, stream=STREAM, wave=RIPPLES):
    """wet()'s value for the gated pixels (arrays of one shape), already times aqua."""
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    aqua = smoothstep(0.015, 0.125, np.minimum(g - r, b - r))
    x, y = px, py
    value = np.zeros_like(x)

    # The stream over the lip.
    m = (x > 374.0) & (x < 610.0) & (y < 482.0)
    if m.any():
        xs, ys = x[m], y[m]
        v = (ys - 320.0 + (xs - 457.0) * .154) / 151.0
        u = (xs - 454.0 - 54.0 * (1.0 - np.exp(-3.35 * np.maximum(v, 0.0)))) / 74.0
        edge = (1.0 - smoothstep(.80, 1.02, np.abs(u))) * smoothstep(-.07, .13, v) * (1.0 - smoothstep(.88, 1.055, v))
        travel = 1.48 * v - .48 * v * v
        a = travel * 11.7 - t * 12.0
        f = u * 19.0 + np.sin(2.0 * a + u * 5.0) * .44 + np.sin(a + u * 8.5) * .78
        stripe = .5 + .5 * np.cos(f)
        glint = .5 + .5 * np.sin(a + 2.1 * np.sin(8.0 * u) + .44 * np.sin(f))
        fine = .5 + .5 * np.cos(2.05 * f + 3.0 * u + np.sin(1.6 * travel * 11.7 - t * 19.0))
        shimmer = .5 + .5 * np.sin(18.8 * travel - t * 17.0 + 2.3 * np.sin(u * 14.6))
        value[m] += stream * edge * (.47 * sqr(stripe) * sqr(glint) + .24 * sqr(fine) * sqr(shimmer) + .092 * glint - .095)

    m = y > 365.0
    if m.any():
        xs, ys, aq = x[m], y[m], aqua[m]
        add = np.zeros_like(xs)
        dx = xs - 508.0
        dy = ys - 461.0 + .128 * dx
        impact = 1.0 - smoothstep(.12, 1.15, sqr(dx / 115.0) + sqr(dy / 24.0))
        bubbles = (np.sin(xs * .237 + t * 9.0 + np.sin(ys * .47 - t * 17.0))
                   * np.cos(ys * .41 + t * 12.0 + np.sin(xs * .12 + t * 6.0)))
        add += np.where(impact > 0.0, stream * impact * (.16 + .22 * bubbles), 0.0)
        rr = np.sqrt(sqr(dx) + sqr((ys - 458.0 + .078 * dx) * 4.8))
        ripple = np.cos(.075 * rr - 6.0 * t + .37 * np.sin(.05 * dx + t * 2.0))
        band = smoothstep(80.0, 122.0, rr) * (1.0 - smoothstep(122.0, 414.0, rr)) * smoothstep(442.0, 477.0, ys)
        lobe = .70 + .30 * np.sin(.029 * xs + t * 3.0)
        waves = wave * band * lobe * (.23 * smoothstep(.79, 1.0, ripple) - .048 * smoothstep(.26, 1.0, -ripple))
        s = np.sin(ys * .129 + np.sin(xs * .026 + t * 2.0) * 1.36 - t * 3.0)
        q = np.sin(ys * .062 - xs * .018 + t * 2.0 + np.sin(.023 * xs - 3.0 * t))
        pool = smoothstep(394.0, 515.0, ys) * (1.0 - smoothstep(664.0, 730.0, ys))
        waves = waves + wave * pool * (.087 * smoothstep(1.58, 2.0, s + q) + .012 * q)
        add += np.where(aq > 0.0, waves, 0.0)
        value[m] += add

    # Shade only water.
    return value * aqua


def shaded(rgb, v, white=WHITE):
    """The shader's colour for value v (wet()'s last two lines), clamped as the frame buffer stores it."""
    w = np.asarray(white, dtype=np.float64)
    vp = np.maximum(0.0, v)[..., None]
    bright = rgb + (w - rgb) * vp
    return np.clip(bright * (1.0 + np.minimum(0.0, v))[..., None], 0.0, 1.0)
