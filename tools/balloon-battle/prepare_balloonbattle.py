"""Balloon Battle's pictures (the owner's BalloonBattle_Assets.zip and mockup of 2026-12-21: "by the principle of the snail race,
only the players fly up on balloons").

His five balloons (400 x 496, the basket on their foot; cut to one box that holds all five, so their baskets stand alike), three chests (gold-rimmed red, blue and purple for places 1 to 3), two
clouds and the title plank are cut to their pictures' alpha box (a few transparent pixels kept round them) and made no larger
than LARGEST px; his two opaque backgrounds (865 x 1819: the meadow under the sky, and the sky alone, the same blue at their top)
are JPEGs as the other backgrounds. Home's bubble is his lime balloon. The zip's pictures and the mockup stay in source/.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/balloonbattle-*.{png,jpg}, bubble-balloonbattle.png and
tools/balloon-battle/assets.json (each picture's source, size and SHA-256).

Usage: python3 -I tools/balloon-battle/prepare_balloonbattle.py
"""
import hashlib, json, os
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
CUT = {
    'Balloons/Lime.png': ('balloonbattle-balloon-lime.png', 512),
    'Balloons/Gold.png': ('balloonbattle-balloon-gold.png', 512),
    'Balloons/Coral.png': ('balloonbattle-balloon-coral.png', 512),
    'Balloons/Violet.png': ('balloonbattle-balloon-violet.png', 512),
    'Balloons/Blue.png': ('balloonbattle-balloon-blue.png', 512),
    'Chests/1_Red.png': ('balloonbattle-chest-1.png', 384),
    'Chests/2_Blue.png': ('balloonbattle-chest-2.png', 384),
    'Chests/3_Purple.png': ('balloonbattle-chest-3.png', 384),
    'Clouds/Tall.png': ('balloonbattle-cloud-tall.png', 640),
    'Clouds/Wide.png': ('balloonbattle-cloud-wide.png', 640),
    'Balloon_Battle.png': ('balloonbattle-logo.png', 1024),
    'Balloons/Lime.png#bubble': ('bubble-balloonbattle.png', 512),
}
OPAQUE = {
    'Backgrounds/Sky.png': 'balloonbattle-sky.jpg',
}
# His meadow (Ground.png) is the same picture as his sky with the meadow at the bottom, but its blue lightens faster toward the
# horizon, so sliding it down over the sky would show its top as a hard line. Only its lower part is kept (from MEADOW_TOP of
# its height), its alpha rising from 0 to 1 over MEADOW_FADE of its height: drawn over the sky at its place it reads as his
# Ground, and sliding down in the climb it melts into the sky.
MEADOW = ('Backgrounds/Ground.png', 'balloonbattle-meadow.png')
MEADOW_TOP, MEADOW_FADE = 0.58, 0.16
# Transparent pixels kept round a cut picture, and the alpha under which a pixel counts as empty.
PAD = 4
FAINT = 6


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def record(records, out, source, how):
    with Image.open(os.path.join(DECOR, out)) as im:
        size = im.size
    records.append({'file': out, 'source': source, 'how': how, 'width': size[0], 'height': size[1],
                    'sourceSha256': sha(os.path.join(SRC, source)), 'sha256': sha(os.path.join(DECOR, out))})


def alpha_box(im):
    return im.getchannel('A').point(lambda a: 255 if a >= FAINT else 0).getbbox()


def main():
    records = []
    # The balloons share one layout (the envelope over the basket): cut all of them to the box that holds every one, so their
    # baskets stand alike.
    boxes = [alpha_box(Image.open(os.path.join(SRC, s)).convert('RGBA')) for s in CUT if s.startswith('Balloons/') and '#' not in s]
    shared = (min(b[0] for b in boxes), min(b[1] for b in boxes), max(b[2] for b in boxes), max(b[3] for b in boxes))
    for key, (out, largest) in CUT.items():
        source = key.split('#')[0]
        im = Image.open(os.path.join(SRC, source)).convert('RGBA')
        box = shared if source.startswith('Balloons/') else alpha_box(im)
        box = (max(0, box[0] - PAD), max(0, box[1] - PAD), min(im.width, box[2] + PAD), min(im.height, box[3] + PAD))
        im = im.crop(box)
        k = min(1.0, largest / max(im.size))
        if k < 1.0:
            im = im.resize((round(im.size[0] * k), round(im.size[1] * k)), Image.LANCZOS)
        im.save(os.path.join(DECOR, out), optimize=True)
        record(records, out, source, 'cut to its alpha box, %d px at most' % largest)

    for source, out in OPAQUE.items():
        Image.open(os.path.join(SRC, source)).convert('RGB').save(os.path.join(DECOR, out), quality=90, optimize=True)
        record(records, out, source, 'JPEG 90 at its size')

    source, out = MEADOW
    ground = Image.open(os.path.join(SRC, source)).convert('RGBA')
    w, h = ground.size
    top = int(round(h * MEADOW_TOP))
    part = ground.crop((0, top, w, h))
    fade = max(1, int(round(h * MEADOW_FADE)))
    alpha = Image.new('L', part.size, 255)
    px = alpha.load()
    for y in range(min(fade, part.size[1])):
        k = y / fade
        a = int(round(255 * k * k * (3 - 2 * k)))
        for x in range(w):
            px[x, y] = a
    part.putalpha(alpha)
    part.save(os.path.join(DECOR, out), optimize=True)
    record(records, out, source, 'its lower %d%% (from row %d of %d), alpha rising over %d rows' % (round((1 - MEADOW_TOP) * 100), top, h, fade))

    with open(os.path.join(HERE, 'assets.json'), 'w') as f:
        json.dump(records, f, indent=2)
        f.write('\n')
    for r_ in records:
        print(r_['file'], r_['width'], r_['height'])


if __name__ == '__main__':
    main()
