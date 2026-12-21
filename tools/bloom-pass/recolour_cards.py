"""Recolours Bloom Rewards' gold reward card into the Bloom Pass's two cards.

The owner's word of 2026-12-21 ("can the Free cards be red? and the gold ones more golden"): the free row's card is the
same card with its rays in crimson, the premium row's in a deeper, more saturated gold than Bloom Rewards' pale one.
Each pixel's brightness over the card (its rim's dark edge to its rays' light middle) is mapped onto a ramp of the
new colour, the alpha kept, so the rim, the bevel and the rays stay as the owner drew them.

    python3 -I tools/bloom-pass/recolour_cards.py

reads  client/Assets/Bloomlings/Art/Decor/Resources/Decor/bloomrewards-reward-active.png
writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/bloompass-card-free.png and bloompass-card-premium.png
"""

import os
import sys

from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
DECOR = os.path.join(ROOT, "client", "Assets", "Bloomlings", "Art", "Decor", "Resources", "Decor")
SOURCE = os.path.join(DECOR, "bloomrewards-reward-active.png")

# Ramps from the card's darkest opaque pixel (0) to its lightest (1).
# The face lies between about 0.65 (its edge) and 0.96 (its middle), so most stops are there to keep the rays.
RAMPS = {
    "bloompass-card-free.png": [(0.0, "#5A0518"), (0.45, "#8E0D2B"), (0.65, "#A8123A"), (0.8, "#C41D44"), (0.9, "#DA3157"), (1.0, "#F06282")],
    "bloompass-card-premium.png": [(0.0, "#946600"), (0.45, "#D9A200"), (0.65, "#F2BC00"), (0.8, "#FFD015"), (0.9, "#FFDF3A"), (1.0, "#FFEF85")],
}


def hex_rgb(text):
    return tuple(int(text[i:i + 2], 16) for i in (1, 3, 5))


def ramp(stops, t):
    for (a, ca), (b, cb) in zip(stops, stops[1:]):
        if t <= b:
            u = 0.0 if b == a else (t - a) / (b - a)
            x, y = hex_rgb(ca), hex_rgb(cb)
            return tuple(int(round(x[i] + ((y[i] - x[i]) * u))) for i in range(3))
    return hex_rgb(stops[-1][1])


def main():
    card = Image.open(SOURCE).convert("RGBA")
    px = card.load()
    width, height = card.size
    lum = {}
    low, high = 1.0, 0.0
    for y in range(height):
        for x in range(width):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            v = ((0.299 * r) + (0.587 * g) + (0.114 * b)) / 255.0
            lum[(x, y)] = v
            if a >= 200:
                low, high = min(low, v), max(high, v)

    for name, stops in RAMPS.items():
        out = Image.new("RGBA", card.size, (0, 0, 0, 0))
        po = out.load()
        for (x, y), v in lum.items():
            t = max(0.0, min(1.0, (v - low) / (high - low)))
            r, g, b = ramp(stops, t)
            po[x, y] = (r, g, b, px[x, y][3])
        out.save(os.path.join(DECOR, name), optimize=True)
        print("wrote", name, out.size)


if __name__ == "__main__":
    sys.exit(main())
