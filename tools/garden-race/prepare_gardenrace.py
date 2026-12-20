"""Garden Race's pictures (the owner's GardenRace_Unity_Assets.zip of 2026-12-20: "Garden Race · Bloomlings", his README_RU.md,
Docs/Sprites.json, the demo GardenRace.html, the preview and the concept, and 31 PNG in Assets/).

His sprites go into the game as they came (Decor/gardenrace-*.png): the six racers (a hero riding a snail, 448 x 448, all
standing on the same line 6 px over their bottom), the three chests with their numbers, the snail, the fire, the pointer, the
dust, the name plaques (Player, You), the three medals, the goal plaque, the streak's three slots, the footer, the timer pill
and the tooltip. His logo is made no larger than 1024 px and his Home icon (the bubble's picture) 640 px. His three opaque
scene parts (Backdrop, Lanes, Grass, laid one under the other) are JPEGs as the other backgrounds; his whole Garden.png, the
demo, the preview and the concept stay in source/.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/gardenrace-*.{png,jpg}, bubble-gardenrace.png and
tools/garden-race/assets.json (each picture's source, size and SHA-256).

Usage: python3 -I tools/garden-race/prepare_gardenrace.py
"""
import hashlib, json, os, shutil
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source', 'Assets')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
AS_SENT = {
    'Racers/Sprig.png': 'gardenrace-racer-sprig.png',
    'Racers/Bloom.png': 'gardenrace-racer-bloom.png',
    'Racers/Drop.png': 'gardenrace-racer-drop.png',
    'Racers/Twig.png': 'gardenrace-racer-twig.png',
    'Racers/Berry.png': 'gardenrace-racer-berry.png',
    'Racers/Blueberry.png': 'gardenrace-racer-blueberry.png',
    'Rewards/Gold.png': 'gardenrace-chest-gold.png',
    'Rewards/Silver.png': 'gardenrace-chest-silver.png',
    'Rewards/Bronze.png': 'gardenrace-chest-bronze.png',
    'UI/Snail.png': 'gardenrace-snail.png',
    'UI/Fire.png': 'gardenrace-fire.png',
    'UI/Pointer.png': 'gardenrace-pointer.png',
    'FX/Dust.png': 'gardenrace-dust.png',
    'UI/Player.png': 'gardenrace-player.png',
    'UI/You.png': 'gardenrace-you.png',
    'UI/Place1.png': 'gardenrace-place1.png',
    'UI/Place2.png': 'gardenrace-place2.png',
    'UI/Place3.png': 'gardenrace-place3.png',
    'UI/Goal.png': 'gardenrace-goal.png',
    'UI/StreakDone.png': 'gardenrace-streak-done.png',
    'UI/StreakCurrent.png': 'gardenrace-streak-current.png',
    'UI/StreakNext.png': 'gardenrace-streak-next.png',
    'UI/Footer.png': 'gardenrace-footer.png',
    'UI/Timer.png': 'gardenrace-timer.png',
    'UI/Tooltip.png': 'gardenrace-tooltip.png',
}
OPAQUE = {
    'Scene/Backdrop.png': 'gardenrace-backdrop.jpg',
    'Scene/Lanes.png': 'gardenrace-lanes.jpg',
    'Scene/Grass.png': 'gardenrace-grass.jpg',
}
FITTED = {
    'Scene/GardenRace.png': ('gardenrace-logo.png', 1024),
    'UI/HomeIcon.png': ('bubble-gardenrace.png', 640),
}


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def record(records, out, source, how):
    with Image.open(os.path.join(DECOR, out)) as im:
        size = im.size
    records.append({'file': out, 'source': source, 'how': how, 'width': size[0], 'height': size[1],
                    'sourceSha256': sha(os.path.join(SRC, source)), 'sha256': sha(os.path.join(DECOR, out))})


def main():
    records = []
    for source, out in AS_SENT.items():
        shutil.copyfile(os.path.join(SRC, source), os.path.join(DECOR, out))
        record(records, out, source, 'as sent')

    for source, out in OPAQUE.items():
        Image.open(os.path.join(SRC, source)).convert('RGB').save(os.path.join(DECOR, out), quality=88, optimize=True)
        record(records, out, source, 'JPEG 88 at its size')

    for source, (out, largest) in FITTED.items():
        im = Image.open(os.path.join(SRC, source)).convert('RGBA')
        k = min(1.0, largest / max(im.size))
        if k < 1.0:
            im = im.resize((round(im.size[0] * k), round(im.size[1] * k)), Image.LANCZOS)
        im.save(os.path.join(DECOR, out), optimize=True)
        record(records, out, source, '%d px at most' % largest)

    with open(os.path.join(HERE, 'assets.json'), 'w') as f:
        json.dump(records, f, indent=2)
        f.write('\n')
    for r_ in records:
        print(r_['file'], r_['width'], r_['height'])


if __name__ == '__main__':
    main()
