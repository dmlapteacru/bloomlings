"""Recolours Bloom Rewards' gold reward card into the reward cards of the Bloom Pass and of the reward popups, and Bloom
Rewards' green well into the popups' other two wells.

The owner's word of 2026-12-21 ("can the Free cards be red? and the gold ones more golden"): the free row's card is the
same card with its rays in crimson, the premium row's in a deeper, more saturated gold than Bloom Rewards' pale one.
His next word of that day ("bring the popups a progress bar with rewards opens to this format: the cream popup and the
cards as in the pass, in texture and structure"): the same card in leaf green and dew blue, and his green well with its
faint leaves in berry red and dew blue, so each popup's cards stand tone on tone on its well as the pass' crimson ones do.
Each pixel's brightness over the picture (a card's rim's dark edge to its rays' light middle) is mapped onto a ramp of the
new colour, the alpha kept, so the rim, the bevel, the rays and the leaves stay as the owner drew them.

    python3 -I tools/bloom-pass/recolour_cards.py

reads  tools/bloom-rewards/source/Reward_Active.png and Track_Green.png
writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/bloompass-card-free.png, bloompass-card-premium.png,
       bloomrewards-card-leaf.png, bloomrewards-card-dew.png, bloomrewards-well-berry.jpg and bloomrewards-well-dew.jpg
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
    "bloomrewards-card-leaf.png": [(0.0, "#07401F"), (0.45, "#12692F"), (0.65, "#1C8040"), (0.8, "#2B9A4E"), (0.9, "#43B263"), (1.0, "#7DD28B")],
    "bloomrewards-card-dew.png": [(0.0, "#062F66"), (0.45, "#0D5296"), (0.65, "#1766B2"), (0.8, "#257FCE"), (0.9, "#3F9AE2"), (1.0, "#80C4F5")],
}

# The wells, from the green well's darkest pixel to its lightest.
WELLS = {
    "bloomrewards-well-berry.jpg": [(0.0, "#5C0420"), (0.5, "#7B0A2C"), (1.0, "#A3254A")],
    "bloomrewards-well-dew.jpg": [(0.0, "#062F5E"), (0.5, "#0D437A"), (1.0, "#2A6CA8")],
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
