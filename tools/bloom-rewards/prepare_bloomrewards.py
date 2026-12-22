"""Bloom Rewards' pictures (the owner's BloomRewards_Sprites.zip of 2026-12-19 with his mockup of the popup and his cream card,
"Home has a progress bar; implement its opening, like the mockup; the buttons and some things from our game; the title").

His sprites go into the game as they came (Decor/bloomrewards-*.png): the three track nodes (Chip_Active with its leaves,
Chip_Claimed, Chip_Locked; one 624 x 480 canvas each, so their circles line up). His light green and his cream
reward card (Reward_Claimed, Reward_Locked; 1120 x 368) are the popups' cards since his word of 2026-12-22 ("simply cream"; the
claimed ones "green, a little lighter"), the same pixels in a smaller file; his gold one with its rays (Reward_Active) stays in
source/, the Bloom Pass' cards made from it (tools/bloom-pass/recolour_cards.py). His opaque green well (Track_Green.png, 1122 x 1402) becomes an opaque
JPEG like the other backgrounds. His cream card (sent as a picture in the chat, 1024 x 1536 WebP) is cleaned of its near-clear
specks (alpha under 8 made clear) and cut to its box. His mockup and the originals stay in source/.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/bloomrewards-*.{png,jpg} and tools/bloom-rewards/assets.json (each
picture's source, size and SHA-256).

Usage: python3 -I tools/bloom-rewards/prepare_bloomrewards.py
"""
import hashlib, json, os, shutil
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
AS_SENT = {
    'Chip_Active.png': 'bloomrewards-chip-active.png',
    'Chip_Claimed.png': 'bloomrewards-chip-claimed.png',
    'Chip_Locked.png': 'bloomrewards-chip-locked.png',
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

    for source, out in {'Reward_Claimed.png': 'bloomrewards-card-claimed.png', 'Reward_Locked.png': 'bloomrewards-card-cream.png'}.items():
        Image.open(os.path.join(SRC, source)).convert('RGBA').save(os.path.join(DECOR, out), optimize=True)
        record(records, out, source, 'the same pixels, PNG optimized')

    well = Image.open(os.path.join(SRC, 'Track_Green.png')).convert('RGB')
    well.save(os.path.join(DECOR, 'bloomrewards-well.jpg'), quality=90, optimize=True)
    record(records, 'bloomrewards-well.jpg', 'Track_Green.png', 'JPEG 90 at its size')

    card = Image.open(os.path.join(SRC, 'card.webp')).convert('RGBA')
    r, g, b, a = card.split()
    a = a.point(lambda v: 0 if v < 8 else v)
    card = Image.merge('RGBA', (r, g, b, a))
    card = card.crop(a.getbbox())
    card.save(os.path.join(DECOR, 'bloomrewards-card.png'), optimize=True)
    record(records, 'bloomrewards-card.png', 'card.webp', 'specks under alpha 8 cleared, cut to its box')

    with open(os.path.join(HERE, 'assets.json'), 'w') as f:
        json.dump(records, f, indent=2)
        f.write('\n')
    for r_ in records:
        print(r_['file'], r_['width'], r_['height'])


if __name__ == '__main__':
    main()
