"""Worked example, from renders to a sheet: the present's parts on one sheet with the kit's file of their cells, as every feature's `sheets.py` does it.
What it shows: the near wall cut out of the open box (`near_wall`), snow whose foot fades (`melt`), the parts' shared foot, a shadow for each state of what stands there (`cast`),
the first and last pose of the flight in full size beside its moments, light, the whole stop on one picture for a map (`together`), the numbers the motion needs (`extra`).

    python3 tools/artkit/examples/present/sheets.py <props> <out>      winterpresent.png and WinterPresentSheet.cs into <out>: an example, so not into Decor and the kit

It takes 17 MB on the phone, over the 12 of the game's heaviest: one for the game would have the box and the moments smaller, or two sheets.

Units: the box's own (it is 1.6 wide, 1.1 high); every part's anchor is the ground's middle under the box, the lid's its own middle."""
import math, os, sys
import numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, '..', '..')]
from sheet import Props, Sheet, kit, melt, near_wall, together
from ground import cast, glow, rays
import props_present as model
BLUE = (70, 108, 190)      # the shadow on this snow


def main(props, out):
    p = Props(props); pic, foot = p.pic, p.foot; u, box, snow = 1 / model.PPU, foot('box'), foot('drift'); s = Sheet('winterpresent', 2048)
    # the box: whole, open, and its near wall, between which what comes out is drawn; the snow behind it and before it
    s.add('whole', pic('box'), box, u).add('low', pic('box', 'low'), box, u).add('front', near_wall(pic('box', 'low'), pic('box', 'front')), box, u)
    back, front, lap = melt(pic('drift', 'back'), 34), melt(pic('drift', 'front'), 30), melt(pic('drift', 'lap'), 7); s.add('drift-back', back, snow, u).add('drift-front', front, snow, u).add('lap', lap, snow, u).add('heap', melt(pic('heap'), 26), foot('heap'), u).add('sprig', pic('sprig'), foot('sprig'), u)
    # the lid: its moments are smaller pictures (each is seen for a twentieth of a second), where it stands still it is in full size
    for j in range(model.MOMENTS): s.add(f'lid-{j}', pic('fly', str(j)), foot('fly'), 1 / model.FLY_PPU)
    for q in ('shut', 'rest'): s.add('lid-' + q, pic('lid', q), foot('lid'), u)
    s.add('star', pic('star'), foot('star'), 1 / model.PROPS['star']['ppu']).add('flake', pic('flake'), foot('flake'), 1 / 130).add('flake-blue', pic('flake-blue'), foot('flake-blue'), 1 / 130)
    # the shadows, soft, so small; the lying lid's falls from its lowest point under its middle
    last = pic('lid', 'rest'); fx, fy = foot('lid'); under = float(np.where(np.asarray(last.getchannel('A')).max(1) > 128)[0][-1])
    for key, im, at in (('cast-whole', pic('box'), box), ('cast-low', pic('box', 'low'), box), ('cast-lid', last, (fx, under))): s.add(key, *cast(im, at, .46, BLUE), u, k=.4)
    s.add('glow', glow(256, (255, 226, 132), 1.6), None, 1 / 256).add('rays', rays(512, 9, (255, 240, 176), .8, up=True), None, 1 / 512).add('puff', glow(64, (255, 255, 255), .8), None, 1 / 64).add('shade', glow(128, (62, 98, 180), 1.1, 48), None, 1 / 128)
    s.add('standing', *together([(back, snow), (pic('box'), box), (front, snow), (pic('sprig'), foot('sprig')), (lap, snow)]), u, k=.5); s.write(out)
    kit('WinterPresentSheet', __file__, 'Where the winter present\'s pictures lie on their sheet (scale: the box\'s units).', [s], [
        ('Whole', 'whole', 'The present shut; its anchor the ground under its middle, as of all its parts.'), ('Low', 'low', 'The box without its lid, its inside showing.'), ('Front', 'front', 'Its near walls alone: what rises out of it is drawn between the two.'),
        ('Lid', [f'lid-{j}' for j in range(model.MOMENTS)], 'The lid with its bow, the moments of its tumble; its anchor the lid\'s middle.'), ('LidShut', 'lid-shut', 'As it lies on the box.'), ('LidRest', 'lid-rest', 'As it lies in the snow.'), ('DriftBack', 'drift-back'), ('DriftFront', 'drift-front'), ('Lap', 'lap', 'The snow over the sprig\'s root.'), ('Heap', 'heap', 'Where the lid comes down, before it.'), ('Sprig', 'sprig'), ('Star', 'star'), ('Flakes', ['flake', 'flake-blue']),
        ('CastWhole', 'cast-whole', 'The shadow of the shut present, of the open box, and of the lid where it lies (its anchor on the ground).'), ('CastLow', 'cast-low'), ('CastLid', 'cast-lid'), ('Glow', 'glow', 'A light one unit wide.'), ('Rays', 'rays'), ('Puff', 'puff'), ('Shade', 'shade'), ('Standing', 'standing', 'The whole stop on one picture, for a map or a bar.')],
        extra=f'''        /// <summary>The lid's middle over the ground while it lies on the box (screen units), its lowest point under its middle where it lies in the snow, and how much of its tumble is a turn of the flat picture (degrees, clockwise).</summary>
        public const float LidUp = {model.CAP * math.cos(math.radians(model.PITCH)):.4f}f, LidRests = {(under - fy) * u:.4f}f, LidTurn = {model.FLY.in_view:.3f}f;
''', folder=out)


if __name__ == '__main__': main(*sys.argv[1:3])
