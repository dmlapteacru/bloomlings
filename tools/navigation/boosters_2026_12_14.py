"""The owner's booster icons of 2026-12-14 ("use these booster icons everywhere").

Usage: python3 -I boosters_2026_12_14.py <inputs> <out> [order]
<inputs> holds one folder per picture as sent, each with in.png; [order] names the boosters of folders 1-4. The owner's
second set of that day ("use these", the one in the game) came as extra_slot,bloom_burst,return,shuffle (a cream slot
pair behind a green plus tile, a pink flower in a yellow burst, a yellow arrow over a green leaf tile, two arrows round a
pink flower tile and a green leaf tile); the first set (return,shuffle,extra_slot,bloom_burst, the default) is replaced. Each 1254 px picture's body sits at alpha 253, so alpha is scaled by 255/250 (capped), alpha of 24 or
less is cleared with its colour, and specks apart from the picture (8-connected pieces under 400 px) are removed. Each is
cut to its alpha box, padded to a square with a 2% margin and resized with Lanczos to 512 px, PNG32
(Icons/booster-{id}.png), and the four make the Store's 2-by-2 sheet (Shop/booster-atlas-v3.png, 1024 px: Extra Slot,
Shuffle / Return, Bloom Burst, each cell its whole 512 px icon).
"""
import sys, os
from collections import deque
import numpy as np
from PIL import Image

src_root, out_root = sys.argv[1], sys.argv[2]
order = (sys.argv[3] if len(sys.argv) > 3 else 'return,shuffle,extra_slot,bloom_burst').split(',')
os.makedirs(out_root, exist_ok=True)

def components(mask):
    h, w = mask.shape
    seen = np.zeros_like(mask, dtype=bool)
    keep = np.zeros_like(mask, dtype=bool)
    ys, xs = np.nonzero(mask)
    for y0, x0 in zip(ys.tolist(), xs.tolist()):
        if seen[y0, x0]:
            continue
        piece, q = [], deque([(y0, x0)])
        seen[y0, x0] = True
        while q:
            y, x = q.popleft(); piece.append((y, x))
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1):
                    ny, nx = y + dy, x + dx
                    if 0 <= ny < h and 0 <= nx < w and mask[ny, nx] and not seen[ny, nx]:
                        seen[ny, nx] = True; q.append((ny, nx))
        if len(piece) >= 400:
            for y, x in piece:
                keep[y, x] = True
    return keep

def load(i):
    a = np.array(Image.open(os.path.join(src_root, str(i), 'in.png')).convert('RGBA')).astype(np.float32)
    alpha = np.minimum(255.0, a[..., 3] * 255.0 / 250.0)
    alpha[alpha <= 24] = 0
    alpha[~components(alpha > 0)] = 0
    a[..., 3] = alpha
    a[alpha == 0, :3] = 0
    im = Image.fromarray(np.round(a).astype(np.uint8), 'RGBA')
    return im.crop(im.split()[3].getbbox())

def square(im, side=512, margin=0.02):
    s = max(im.width, im.height); s2 = round(s * (1 + 2 * margin))
    c = Image.new('RGBA', (s2, s2), (0, 0, 0, 0)); c.paste(im, ((s2 - im.width) // 2, (s2 - im.height) // 2), im)
    return c.resize((side, side), Image.LANCZOS)

icons = {}
for i, name in enumerate(order, 1):
    icons[name] = square(load(i))
    icons[name].save(os.path.join(out_root, 'booster-%s.png' % name), optimize=True)
    print('booster-%s.png' % name, icons[name].size)
atlas = Image.new('RGBA', (1024, 1024), (0, 0, 0, 0))
for name, (cx, cy) in (('extra_slot', (0, 0)), ('shuffle', (1, 0)), ('return', (0, 1)), ('bloom_burst', (1, 1))):
    atlas.paste(icons[name], (cx * 512, cy * 512))
atlas.save(os.path.join(out_root, 'booster-atlas-v3.png'), optimize=True)
print('booster-atlas-v3.png', atlas.size)
