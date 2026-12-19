"""Treasure Trail's pictures and data (the owner's pack "Treasure Trail · Pirate Adventure V5 Light" of 2026-12-19: 36 PNG,
his README, the brief TreasureTrail_Agent.md written for a Unity agent, Config/expedition.json and Config/layout.json,
art-manifest.json, Scenes.png and the motion demos Preview.html and Rotation.html; with the earlier motion demo
TreasureTrail_Motion.html he attached beside it), copied into the game for the mini-game's page (TreasureTrailLook in the kit).

His README: "the buttons and icons built into the preview are only for the demonstration; take the shared Bloomlings
resources" (the game's info, close, green pill, coin, boosters, check, popups, tooltip and sparkles), so only his own art is
copied: the three seas, the shore and the ship, the islands, the chests, the map's parchment, marker, cross and minis, Twig's
four poses, the platform, the bridge, the die and its faces, the fog, the unknown sign, the scroll, the logo and the Home art.

1. Every PNG is copied byte for byte as he made it, but those longer than 1536 px (the decor's size in the game since
   2026-12-15): the logo, the fog, the parchment and the shore are resized with Lanczos (premultiplied) to 1536 px on their
   longer side.
2. The three seas (opaque) are saved as JPEG 90 at their own size, as the other mini-games' backgrounds.
3. The configs become C# data in the kit, never edited by hand: Config/expedition.json is written into
   client/Assets/Bloomlings/Meta/MiniGames/TreasureTrailConfig.cs (the rules' data) and Config/layout.json into
   client/Assets/Bloomlings/UI/Design/TreasureTrailLayout.cs (the page's).
4. Kept in tools/treasure-trail/source/: his README, the brief, the configs, art-manifest.json, Scenes.png, the demos' code with
   their embedded pictures stripped (preview-code.html, rotation-code.html, motion-code.html), and the originals of the
   pictures that were resized or re-encoded (source/Art/...); the others are not kept twice (the game's copies are his files).

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/treasure-*.png, treasure-sea-*.jpg and bubble-treasure.png, the two
C# files and tools/treasure-trail/assets.json (each picture's source, size and hashes).

Usage: python3 -I tools/treasure-trail/prepare_treasure.py <the pack's folder> [<TreasureTrail_Motion.html>]
"""
import hashlib, json, os, re, shutil, sys
import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
CONFIG_CS = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Meta', 'MiniGames', 'TreasureTrailConfig.cs')
LAYOUT_CS = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'UI', 'Design', 'TreasureTrailLayout.cs')
MAX_EDGE = 1536

PICTURES = [
    ('Art/Chests/SmallClosed.png', 'treasure-chest-small-closed.png'),
    ('Art/Chests/SmallOpen.png', 'treasure-chest-small-open.png'),
    ('Art/Chests/MediumClosed.png', 'treasure-chest-medium-closed.png'),
    ('Art/Chests/MediumOpen.png', 'treasure-chest-medium-open.png'),
    ('Art/Chests/GrandClosed.png', 'treasure-chest-grand-closed.png'),
    ('Art/Chests/GrandOpen.png', 'treasure-chest-grand-open.png'),
    ('Art/Core/Bridge.png', 'treasure-bridge.png'),
    ('Art/Core/Die.png', 'treasure-die.png'),
    ('Art/Core/Face1.png', 'treasure-face-1.png'),
    ('Art/Core/Face2.png', 'treasure-face-2.png'),
    ('Art/Core/Face3.png', 'treasure-face-3.png'),
    ('Art/Core/Face4.png', 'treasure-face-4.png'),
    ('Art/Core/Fog.png', 'treasure-fog.png'),
    ('Art/Core/HomeArt.png', 'bubble-treasure.png'),
    ('Art/Core/Logo.png', 'treasure-logo.png'),
    ('Art/Core/Platform.png', 'treasure-platform.png'),
    ('Art/Core/Scroll.png', 'treasure-scroll.png'),
    ('Art/Core/TwigIdle.png', 'treasure-twig-idle.png'),
    ('Art/Core/TwigWave.png', 'treasure-twig-wave.png'),
    ('Art/Core/TwigJump.png', 'treasure-twig-jump.png'),
    ('Art/Core/TwigJoy.png', 'treasure-twig-joy.png'),
    ('Art/Core/Unknown.png', 'treasure-unknown.png'),
    ('Art/Islands/BayIsland.png', 'treasure-island-bay.png'),
    ('Art/Islands/CoveIsland.png', 'treasure-island-cove.png'),
    ('Art/Islands/MoonIsland.png', 'treasure-island-moon.png'),
    ('Art/Map/BayMini.png', 'treasure-map-bay.png'),
    ('Art/Map/CoveMini.png', 'treasure-map-cove.png'),
    ('Art/Map/MoonMini.png', 'treasure-map-moon.png'),
    ('Art/Map/Cross.png', 'treasure-map-cross.png'),
    ('Art/Map/Marker.png', 'treasure-map-marker.png'),
    ('Art/Map/Parchment.png', 'treasure-map-parchment.png'),
    ('Art/Sea/Ship.png', 'treasure-ship.png'),
    ('Art/Sea/Shore.png', 'treasure-shore.png'),
]
SEAS = [('Art/Sea/Bay.png', 'treasure-sea-bay.jpg'), ('Art/Sea/Cove.png', 'treasure-sea-cove.jpg'), ('Art/Sea/Moon.png', 'treasure-sea-moon.jpg')]
KEPT = ['README.md', 'TreasureTrail_Agent.md', 'Config/expedition.json', 'Config/layout.json', 'art-manifest.json', 'Scenes.png']
REWARDS = ['coin', 'die', 'return', 'shuffle', 'extraSlot', 'bloomBurst']


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def resize(rgba, width, height):
    """Lanczos on premultiplied colour, back to straight alpha."""
    pre = rgba.astype(np.float64)
    pre[..., :3] *= pre[..., 3:4] / 255.0
    img = Image.fromarray(np.uint8(np.round(pre)), 'RGBA')
    small = np.asarray(img.resize((width, height), Image.LANCZOS), dtype=np.float64)
    al = small[..., 3:4] / 255.0
    small[..., :3] = np.where(al > 1e-4, small[..., :3] / np.maximum(al, 1e-4), 0.0)
    small = np.clip(np.round(small), 0, 255).astype(np.uint8)
    small[small[..., 3] < 2] = 0
    return small


def strip(text):
    """A demo's code without its embedded pictures (data URIs and the base64 strings of its picture table)."""
    text = re.sub(r'data:[a-z/+]+;base64,[A-Za-z0-9+/=]+', 'data:,', text)
    return re.sub(r'[A-Za-z0-9+/=]{300,}', '', text)


def keep_original(pack, rel):
    dst = os.path.join(SRC, rel)
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.copyfile(os.path.join(pack, rel), dst)


def prize(reward):
    """A reward object of the config as the C# prize: TreasurePrize.Of(coins, dice, return, shuffle, extraSlot, bloomBurst)."""
    for key in reward:
        if key not in REWARDS:
            sys.exit('unknown reward ' + key)
    return 'TreasurePrize.Of({})'.format(', '.join(str(int(reward.get(k, 0))) for k in REWARDS))


def floats(values):
    return ', '.join(('{:g}f'.format(float(v))) for v in values)


def write_config(e):
    lines = [
        '// <auto-generated>',
        '// Written by tools/treasure-trail/prepare_treasure.py from the owner\'s Config/expedition.json (tools/treasure-trail/source/);',
        '// run it again after the config changes instead of editing this file.',
        '// </auto-generated>',
        'namespace Bloomlings.Client.Meta.MiniGames',
        '{',
        '    /// <summary>The owner\'s expedition (his Config/expedition.json, schema ' + str(e['schemaVersion']) + '): the test balance of the first launch.</summary>',
        '    public static partial class TreasureTrailConfig',
        '    {',
        '        public const string RunId = "' + e['runId'] + '";',
        '',
        '        public const string Theme = "' + e['theme'] + '";',
        '',
        '        /// <summary>The run\'s window and how many cells ahead show their prize (the rest the unknown sign).</summary>',
        '        public const int DurationHours = ' + str(e['durationHours']) + ', RevealAhead = ' + str(e['revealAhead']) + ';',
        '',
        '        /// <summary>The die\'s faces, the dice a win gives, whether unused dice carry over to the next run, whether a roll\'s steps carry across a region\'s chest.</summary>',
        '        public static readonly int[] Faces = { ' + ', '.join(str(f) for f in e['dice']['faces']) + ' };',
        '',
        '        public const int DicePerWin = ' + str(e['dice']['perWin']) + ';',
        '',
        '        public const bool CarryOver = ' + ('true' if e['dice']['carryOver'] else 'false') + ', CarryStepsAcrossRegions = ' + ('true' if e['carryStepsAcrossRegions'] else 'false') + ';',
        '',
        '        /// <summary>The regions in their first order: each its id, title, steps and the chest at its end.</summary>',
        '        public static readonly TreasureRegion[] Regions =',
        '        {',
    ]
    for r in e['regions']:
        lines.append('            new TreasureRegion("{}", "{}", {}, TreasureChestTier.{}, new[] {{ {} }}),'.format(
            r['id'], r['title'], r['steps'], r['chest'], ', '.join('"' + d + '"' for d in r['decor'])))
    lines += ['        };', '', '        /// <summary>The forks: after a step, two cells to the left (coins) and two to the right (boosters), then they merge.</summary>',
              '        public static readonly TreasureFork[] Forks =', '        {']
    for f in e['forks']:
        lines.append('            new TreasureFork({}, new[] {{ {} }}, new[] {{ {} }}),'.format(
            f['after'], ', '.join(prize(x) for x in f['left']), ', '.join(prize(x) for x in f['right'])))
    lines += ['        };', '', '        /// <summary>Each chest tier\'s contents.</summary>']
    for tier in ['Small', 'Medium', 'Grand']:
        lines.append('        public static readonly TreasurePrize {}Chest = {};'.format(tier, prize(e['chests'][tier])))
        lines.append('')
    lines += ['        /// <summary>The budget\'s limits: no path may give more of a reward.</summary>',
              '        public static readonly TreasurePrize Limits = ' + prize(e['limits']) + ';', '',
              '        /// <summary>The cells with a prize (a cell left out gives nothing).</summary>',
              '        public static readonly TreasureCell[] Cells =', '        {']
    for c in e['cells']:
        lines.append('            new TreasureCell({}, {}),'.format(c['step'], prize(c['reward'])))
    lines += ['        };', '    }', '}', '']
    with open(CONFIG_CS, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(lines))


def write_layout(l):
    light = l['light']
    bg = light['background']
    lines = [
        '// <auto-generated>',
        '// Written by tools/treasure-trail/prepare_treasure.py from the owner\'s Config/layout.json (tools/treasure-trail/source/); run',
        '// it again after the layout changes instead of editing this file.',
        '// </auto-generated>',
        'namespace Bloomlings.Client.UI.Design',
        '{',
        '    /// <summary>The owner\'s layout (his Config/layout.json) in its units: a 512 × 1024 frame from the top left corner.</summary>',
        '    public static partial class TreasureTrailLayout',
        '    {',
        '        public const float Width = {:g}f, Height = {:g}f;'.format(l['size'][0], l['size'][1]),
        '',
        '        /// <summary>The example frame\'s cells (x, y, width; Rotation.html\'s composition, not the motion\'s) and Twig\'s cell in it.</summary>',
        '        public static readonly float[] TrailXYW = { ' + floats(v for t in l['trailXYW'] for v in t) + ' };',
        '',
        '        public const int PlayerIndex = ' + str(l['playerIndex']) + ';',
        '',
        '        /// <summary>The map\'s islands\' places (x, y), first region at the bottom.</summary>',
        '        public static readonly float[] Slots = { ' + floats(v for s in l['slots'] for v in s) + ' };',
        '',
        '        /// <summary>The map\'s route: a cubic curve a segment (start, two controls, end; eight numbers each), the start to the first island, then island to island.</summary>',
        '        public static readonly float[] Curves = { ' + floats(v for c in l['curves'] for p in c for v in p) + ' };',
        '',
        '        /// <summary>The map\'s parchment (centre x, y, width, height).</summary>',
        '        public static readonly float[] Map = { ' + floats(l['mapXYWH']) + ' };',
        '',
        '        /// <summary>The Light board: each region\'s sea (centre x, y, width, height), the shore over them all.</summary>',
    ]
    for rid in bg:
        lines.append('        public static readonly float[] Sea{} = {{ {} }};'.format(rid, floats(bg[rid])))
        lines.append('')
    ship = light['ship']
    lines += [
        '        public static readonly float[] Shore = { ' + floats(light['shore']) + ' };',
        '',
        '        /// <summary>The ship (x, y, width) in the regions that have it, its bob (± units), roll (± degrees) and period (seconds).</summary>',
        '        public static readonly string[] ShipRegions = { ' + ', '.join('"' + r + '"' for r in ship['regions']) + ' };',
        '',
        '        public static readonly float[] Ship = { ' + floats(ship['xyw']) + ' };',
        '',
        '        public const float ShipPeriod = {:g}f, ShipBob = {:g}f, ShipRoll = {:g}f;'.format(ship['periodSeconds'], ship['bobPx'], ship['rollDegrees']),
        '',
        '        /// <summary>A region change\'s cross-fade and a hop (seconds at 1×).</summary>',
        '        public const float CrossfadeSeconds = {:g}f, HopSeconds = {:g}f;'.format(light['crossfadeSeconds'], light['hopSeconds']),
        '',
        '        /// <summary>The path\'s sideways offsets a region\'s cells (their sign alternating between regions).</summary>',
        '        public static readonly float[] OffsetX = { ' + floats(light['offsetX']) + ' };',
        '',
        '        /// <summary>The board\'s camera ("' + light['camera'] + '") and parallax (' + ('on' if light['parallax'] else 'off') + ').</summary>',
        '        public const bool FixedCamera = ' + ('true' if light['camera'] == 'fixed' else 'false') + ', Parallax = ' + ('true' if light['parallax'] else 'false') + ';',
        '    }',
        '}',
        '',
    ]
    with open(LAYOUT_CS, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(lines))


def main():
    if len(sys.argv) not in (2, 3):
        sys.exit(__doc__)
    pack = sys.argv[1]
    os.makedirs(DECOR, exist_ok=True)
    os.makedirs(SRC, exist_ok=True)
    record = []
    for rel, name in PICTURES:
        src = os.path.join(pack, rel)
        dst = os.path.join(DECOR, name)
        im = Image.open(src)
        w, h = im.size
        if max(w, h) > MAX_EDGE:
            k = MAX_EDGE / max(w, h)
            nw, nh = int(round(w * k)), int(round(h * k))
            small = resize(np.asarray(im.convert('RGBA')), nw, nh)
            Image.fromarray(small, 'RGBA').save(dst, optimize=True)
            keep_original(pack, rel)
            record.append({'source': rel, 'sourceSize': [w, h], 'sourceSha256': sha(src), 'kept': 'source/' + rel,
                           'game': 'Decor/' + name, 'size': [nw, nh], 'sha256': sha(dst)})
        else:
            shutil.copyfile(src, dst)
            record.append({'source': rel, 'game': 'Decor/' + name, 'size': [w, h], 'sha256': sha(dst)})
    for rel, name in SEAS:
        src = os.path.join(pack, rel)
        dst = os.path.join(DECOR, name)
        Image.open(src).convert('RGB').save(dst, quality=90, optimize=True, progressive=True)
        keep_original(pack, rel)
        w, h = Image.open(dst).size
        record.append({'source': rel, 'sourceSha256': sha(src), 'kept': 'source/' + rel, 'game': 'Decor/' + name, 'size': [w, h], 'sha256': sha(dst)})
    for rel in KEPT:
        keep_original(pack, rel)
    for html, out in (('Preview.html', 'preview-code.html'), ('Rotation.html', 'rotation-code.html')):
        with open(os.path.join(pack, html), encoding='utf-8') as f:
            text = strip(f.read())
        with open(os.path.join(SRC, out), 'w', encoding='utf-8', newline='\n') as f:
            f.write(text)
    if len(sys.argv) == 3:
        with open(sys.argv[2], encoding='utf-8') as f:
            text = strip(f.read())
        with open(os.path.join(SRC, 'motion-code.html'), 'w', encoding='utf-8', newline='\n') as f:
            f.write(text)
    with open(os.path.join(pack, 'Config', 'expedition.json'), encoding='utf-8') as f:
        write_config(json.load(f))
    with open(os.path.join(pack, 'Config', 'layout.json'), encoding='utf-8') as f:
        write_layout(json.load(f))
    with open(os.path.join(HERE, 'assets.json'), 'w', encoding='utf-8') as f:
        json.dump({'pack': 'Treasure Trail · Pirate Adventure V5 Light', 'pictures': record}, f, indent=1, ensure_ascii=False)
        f.write('\n')
    for r in record:
        print('{:44s} {:>4} x {:<4} {}'.format(r['game'], r['size'][0], r['size'][1], r['sha256'][:16]))


if __name__ == '__main__':
    main()
