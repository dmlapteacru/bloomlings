"""Butterfly Catch's pictures (the owner's Butterfly_Catch.zip of 2026-12-19, "Butterfly Catch · Bloomlings V2": 47 PNG, his
README and shapes.json, and his preview.html demo; with his flight brief "Полёт A+" of the same day), copied into the game for the
mini-game's page (ButterflyCatchLook in the kit).

His README asks to keep every picture's transparent margins in its original rectangle (the wings' hinges, the bee's wing pivot,
the nets' shapes and the throw point at each PNG's centre all depend on them), so the pictures are copied byte for byte, never
cut or resized; only the night meadow (his opaque night.png, kept in source/) becomes an opaque JPEG like the other mini-games'
backgrounds. The zip's other pictures are not kept twice: the game's copies are his files, their hashes in assets.json.

Kept in tools/butterfly-catch/source/: his README.md, shapes.json, night.png, the A+ brief and preview-code.html (his demo with
its embedded pictures stripped), and in source/nets/ his ten net pictures (each shape's net and its net on the handle): since his
word of 2026-12-19 ("why is the first net at a slant? remove it; many nets of different shapes, our own interpretation") the game
draws its own nets (ButterflyNetArt in the kit), so his are kept as his source, not shipped; only his handle goes into the game.
His two chests (the bar's purple one and the crowned last one) are kept beside them, in source/: since 2026-12-23 the bar shows the
chests the game opens (ChestOpening in the kit), and the crowned one may come back once he sends it open.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/butterfly-*.png, butterfly-background.jpg and bubble-butterfly.png (his
ui/home.png, "the main icon without the bubble"), tools/butterfly-catch/source/nets/butterfly-net-*.png, the chests in tools/butterfly-catch/source/, and
tools/butterfly-catch/assets.json (each picture's source, size and hashes; a kept one's "kept" path instead of "game").

Usage: python3 -I tools/butterfly-catch/prepare_butterfly.py <the zip's BC folder>
"""
import hashlib, json, os, sys
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
NETS_KEPT = os.path.join(SRC, 'nets')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
COLORS = ['orange', 'blue', 'pink', 'violet', 'green', 'gold']
NETS = ['circle', 'oval', 'triangle', 'square', 'diamond']
UI = ['header', 'back', 'info', 'chest', 'final', 'fill', 'track', 'pill', 'stock', 'tray']
CHESTS_KEPT = ['butterfly-chest.png', 'butterfly-final.png']


def copies():
    """Each copied picture: its path in the zip's BC folder and its name (in the game, or kept in source/ for his chests and source/nets/ for his nets)."""
    out = [('insects/body.png', 'butterfly-body.png')]
    for c in COLORS:
        out += [(f'insects/{c}.png', f'butterfly-{c}.png'),
                (f'insects/{c}_left.png', f'butterfly-{c}-left.png'),
                (f'insects/{c}_right.png', f'butterfly-{c}-right.png')]
    out += [('insects/bee_calm.png', 'butterfly-bee-calm.png'), ('insects/bee_angry.png', 'butterfly-bee-angry.png'),
            ('insects/bee_calm_body.png', 'butterfly-bee-calm-body.png'),
            ('insects/bee_angry_body.png', 'butterfly-bee-angry-body.png'), ('insects/bee_wing.png', 'butterfly-bee-wing.png')]
    for n in NETS:
        out += [(f'nets/{n}.png', f'butterfly-net-{n}.png'), (f'nets/{n}_tool.png', f'butterfly-net-{n}-tool.png')]
    out += [('nets/handle.png', 'butterfly-net-handle.png')]
    out += [(f'ui/{u}.png', f'butterfly-{u}.png') for u in UI]
    out += [('ui/home.png', 'bubble-butterfly.png')]
    return out


def kept_in(name):
    """The folder under source/ a picture is kept in as his source, not shipped (his nets but their handle, his chests), or None."""
    if name.startswith('butterfly-net-') and name != 'butterfly-net-handle.png':
        return 'nets/'
    return '' if name in CHESTS_KEPT else None


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def main():
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    bc = sys.argv[1]
    record = []
    os.makedirs(NETS_KEPT, exist_ok=True)
    for rel, name in copies():
        src = os.path.join(bc, rel)
        kept = kept_in(name)
        dst = os.path.join(DECOR if kept is None else os.path.join(SRC, kept), name)
        with open(src, 'rb') as f:
            data = f.read()
        with open(dst, 'wb') as f:
            f.write(data)
        w, h = Image.open(dst).size
        where = {'game': 'Decor/' + name} if kept is None else {'kept': 'source/' + kept + name}
        record.append({'source': 'BC/' + rel, **where, 'size': [w, h], 'sha256': sha(dst)})
    night = os.path.join(SRC, 'night.png')
    if not os.path.exists(night):
        night = os.path.join(bc, 'night.png')
    out = os.path.join(DECOR, 'butterfly-background.jpg')
    Image.open(night).convert('RGB').save(out, quality=90, optimize=True, progressive=True)
    w, h = Image.open(out).size
    record.append({'source': 'BC/night.png', 'sourceSha256': sha(night), 'game': 'Decor/butterfly-background.jpg', 'size': [w, h], 'sha256': sha(out)})
    with open(os.path.join(HERE, 'assets.json'), 'w', encoding='utf-8') as f:
        json.dump({'zip': 'Butterfly_Catch.zip', 'pictures': record}, f, indent=1)
        f.write('\n')
    for r in record:
        print(f"{r.get('game', r.get('kept')):44s} {r['size'][0]:>4} x {r['size'][1]:<4} {r['sha256'][:16]}")


if __name__ == '__main__':
    main()
