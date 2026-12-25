"""Recolours Bloom Rewards' gold reward card into the reward cards of the Bloom Pass, and Bloom Rewards' green well into the
neutral sand well of the mini-games' stages popup; and the game's cream pill into the crimson one of the pass' "Free".

The owner's word of 2026-12-21 ("can the Free cards be red? and the gold ones more golden"): the free row's card is the
same card with its rays in crimson, the premium row's in a deeper, more saturated gold than Bloom Rewards' pale one.
His word of 2026-12-22 ("in the mini-games the cards simply cream, the background more neutral, not tied to an event or the
pass"): the popups' cards are his own cream and light green ones (tools/bloom-rewards), so the leaf green and dew blue cards
and the berry red and dew blue wells of the day before are gone, and his green well with its faint leaves comes in sand.
His word of 2026-12-25 ("paint the Free plaque red, so it does not draw attention to itself"): the cream pill in the free
cards' crimson, its rim a little lighter than its face.
Each pixel's brightness over the picture (a card's rim's dark edge to its rays' light middle) is mapped onto a ramp of the
new colour, the alpha kept, so the rim, the bevel, the rays and the leaves stay as the owner drew them.

    python3 -I tools/bloom-pass/recolour_cards.py

reads  tools/bloom-rewards/source/Reward_Active.png and Track_Green.png, and Decor/ui9-pill-cream.png
writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/bloompass-card-free.png, bloompass-card-premium.png
       and bloomrewards-well-sand.jpg, and bloompass-pill-free.png
"""

import os
import sys

from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
DECOR = os.path.join(ROOT, "client", "Assets", "Bloomlings", "Art", "Decor", "Resources", "Decor")
ORIGINALS = os.path.join(ROOT, "tools", "bloom-rewards", "source")
SOURCE = os.path.join(ORIGINALS, "Reward_Active.png")
WELL = os.path.join(ORIGINALS, "Track_Green.png")

# Ramps from the card's darkest opaque pixel (0) to its lightest (1).
# The face lies between about 0.65 (its edge) and 0.96 (its middle), so most stops are there to keep the rays.
RAMPS = {
    "bloompass-card-free.png": [(0.0, "#5A0518"), (0.45, "#8E0D2B"), (0.65, "#A8123A"), (0.8, "#C41D44"), (0.9, "#DA3157"), (1.0, "#F06282")],
    "bloompass-card-premium.png": [(0.0, "#946600"), (0.45, "#D9A200"), (0.65, "#F2BC00"), (0.8, "#FFD015"), (0.9, "#FFDF3A"), (1.0, "#FFEF85")],
}

# The cream pill's dark line (0.5), its tan rim (about 0.7) and its cream face (0.93 to 1), by brightness as it is.
PILL = [(0.0, "#4A0415"), (0.5, "#7A0926"), (0.62, "#96102F"), (0.7, "#C42D51"), (0.8, "#B8234A"), (0.93, "#A8163C"), (1.0, "#B61F47")]

# The wells, from the green well's darkest pixel to its lightest.
WELLS = {
    "bloomrewards-well-sand.jpg": [(0.0, "#CBAC7E"), (0.5, "#D6BA8E"), (1.0, "#E6D0AA")],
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

    wells()
    pill()


def pill():
    cream = Image.open(os.path.join(DECOR, "ui9-pill-cream.png")).convert("RGBA")
    out = Image.new("RGBA", cream.size)
    out.putdata([ramp(PILL, ((0.299 * r) + (0.587 * g) + (0.114 * b)) / 255.0) + (a,) for r, g, b, a in cream.getdata()])
    out.save(os.path.join(DECOR, "bloompass-pill-free.png"), optimize=True)
    print("wrote bloompass-pill-free.png", out.size)


def wells():
    well = Image.open(WELL).convert("RGB")
    grey = [((0.299 * r) + (0.587 * g) + (0.114 * b)) for r, g, b in well.getdata()]
    ordered = sorted(grey)
    # A few stray pixels at either end do not set the range.
    low, high = ordered[len(ordered) // 1000], ordered[-1 - (len(ordered) // 1000)]
    for name, stops in WELLS.items():
        table = {}
        pixels = []
        for v in grey:
            key = int(round(v * 4))
            if key not in table:
                table[key] = ramp(stops, max(0.0, min(1.0, ((key / 4.0) - low) / (high - low))))
            pixels.append(table[key])
        out = Image.new("RGB", well.size)
        out.putdata(pixels)
        out.save(os.path.join(DECOR, name), quality=90, optimize=True)
        print("wrote", name, out.size)


if __name__ == "__main__":
    sys.exit(main())
