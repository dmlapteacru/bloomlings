"""Heart Week's map pictures (the owner's pictures of 2026-12-15: "Heart_Week_Layers.zip" and four pictures in the chat:
the heart balloons, the hot-air balloon, the winged chest for Home's bubble and the "Heart Week" logo), prepared for the
playtest's Heart Week page (product/plans/liveops-plan-2027-02-07.md §4.4, the owner's word of 2026-12-15).

The originals stay as delivered in tools/heartweek/source/ (the map's four 1080 x 2400 tiles, the two chests, the five
clouds, the zip's README, prompt and Checkpoints.json, and the four chat pictures as WebP). The game takes:

- heartweek-map-1..4.jpg: the map's tiles, top to bottom (Sky_01..04), as JPEG (quality 90), at their own size: the page
  draws them across the screen's width, one under the other with no gap, the bottom of the fourth at the start;
- heartweek-chest.png, heartweek-grand-chest.png, heartweek-cloud-1..5.png: as delivered (RGBA, under the APK's 1536 px);
- heartweek-hearts.png, heartweek-balloon.png: the heart balloons and the hot-air balloon cropped to their pixels and made
  at most 640 px high;
- heartweek-logo.png: the logo cropped to its pixels and made 1200 px wide;
- bubble-heartweek.png: the winged chest cropped to its pixels and made 512 px high, as Home's other bubble pictures.

Usage: python3 -I tools/heartweek/prepare.py [--import <unzipped folder> <chat pictures folder>]
  --import copies the owner's files into tools/heartweek/source/ first (the chat pictures in the order 44 hearts, 45
  balloon, 46 winged chest, 47 logo).
Writes the pictures into client/Assets/Bloomlings/Art/Decor/Resources/Decor/ and the record tools/heartweek/assets.json
(sources' and outputs' SHA-256 and sizes, and the checkpoints as delivered)."""
import hashlib, io, json, os, shutil, sys
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SOURCE = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')

ZIP_FILES = {
    'Tiles/Sky_01.png': 'Sky_01.png', 'Tiles/Sky_02.png': 'Sky_02.png',
    'Tiles/Sky_03.png': 'Sky_03.png', 'Tiles/Sky_04.png': 'Sky_04.png',
    'Rewards/Heart_Week_Chest.png': 'Heart_Week_Chest.png',
    'Rewards/Heart_Week_Grand_Chest.png': 'Heart_Week_Grand_Chest.png',
    'Clouds/Heart_Week_Cloud_01.png': 'Heart_Week_Cloud_01.png', 'Clouds/Heart_Week_Cloud_02.png': 'Heart_Week_Cloud_02.png',
    'Clouds/Heart_Week_Cloud_03.png': 'Heart_Week_Cloud_03.png', 'Clouds/Heart_Week_Cloud_04.png': 'Heart_Week_Cloud_04.png',
    'Clouds/Heart_Week_Cloud_05.png': 'Heart_Week_Cloud_05.png',
    'Checkpoints.json': 'Checkpoints.json', 'README.txt': 'README.txt', 'Art/Clouds.txt': 'Clouds.txt',
}
CHAT_FILES = {'44.webp': 'heart-balloons.webp', '45.webp': 'hot-air-balloon.webp',
              '46.webp': 'winged-chest.webp', '47.webp': 'heart-week-logo.webp'}


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def crop(im):
    im = im.convert('RGBA')
    box = im.getchannel('A').point(lambda a: 255 if a > 8 else 0).getbbox()
    return im.crop(box) if box else im


def fit(im, width=None, height=None):
    w, h = im.size
    s = min((width / w) if width else 1e9, (height / h) if height else 1e9, 1.0)
    return im if s >= 1.0 else im.resize((max(1, round(w * s)), max(1, round(h * s))), Image.LANCZOS)


def save_png(im, name):
    path = os.path.join(DECOR, name)
    im.save(path, optimize=True)
    return path


def main(argv):
    if len(argv) >= 3 and argv[0] == '--import':
        os.makedirs(SOURCE, exist_ok=True)
        for rel, name in ZIP_FILES.items():
            shutil.copyfile(os.path.join(argv[1], rel), os.path.join(SOURCE, name))
        for rel, name in CHAT_FILES.items():
            shutil.copyfile(os.path.join(argv[2], rel), os.path.join(SOURCE, name))

    outputs = []

    def record(name, src, path):
        with Image.open(path) as im:
            size = im.size
        outputs.append({'file': name, 'from': src, 'size': list(size), 'sha256': sha(path)})

    for i in range(1, 5):
        src = 'Sky_0%d.png' % i
        name = 'heartweek-map-%d.jpg' % i
        im = Image.open(os.path.join(SOURCE, src)).convert('RGB')
        path = os.path.join(DECOR, name)
        im.save(path, quality=90, subsampling=0, optimize=True)
        record(name, src, path)

    for src, name in [('Heart_Week_Chest.png', 'heartweek-chest.png'), ('Heart_Week_Grand_Chest.png', 'heartweek-grand-chest.png')] + \
            [('Heart_Week_Cloud_0%d.png' % i, 'heartweek-cloud-%d.png' % i) for i in range(1, 6)]:
        record(name, src, save_png(Image.open(os.path.join(SOURCE, src)).convert('RGBA'), name))

    chat = [('heart-balloons.webp', 'heartweek-hearts.png', None, 640),
            ('hot-air-balloon.webp', 'heartweek-balloon.png', None, 640),
            ('heart-week-logo.webp', 'heartweek-logo.png', 1200, None),
            ('winged-chest.webp', 'bubble-heartweek.png', None, 512)]
    for src, name, w, h in chat:
        im = fit(crop(Image.open(os.path.join(SOURCE, src))), w, h)
        record(name, src, save_png(im, name))

    sources = []
    for name in sorted(os.listdir(SOURCE)):
        path = os.path.join(SOURCE, name)
        entry = {'file': name, 'sha256': sha(path)}
        if name.endswith(('.png', '.webp')):
            with Image.open(path) as im:
                entry['size'] = list(im.size)
        sources.append(entry)

    with open(os.path.join(SOURCE, 'Checkpoints.json'), encoding='utf-8') as f:
        checkpoints = json.load(f)
    data = {'note': 'tools/heartweek/prepare.py: the owner\'s Heart Week pictures of 2026-12-15 and what the game takes',
            'sources': sources, 'outputs': outputs, 'checkpoints': checkpoints}
    with open(os.path.join(HERE, 'assets.json'), 'w', encoding='utf-8') as f:
        json.dump(data, f, indent=1, ensure_ascii=False)
        f.write('\n')
    for o in outputs:
        print('%-28s %-26s %5d x %-5d %s' % (o['file'], o['from'], o['size'][0], o['size'][1], o['sha256']))


if __name__ == '__main__':
    main(sys.argv[1:])
