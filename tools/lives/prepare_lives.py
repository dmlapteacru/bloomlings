"""The lives' pictures (the owner's two hearts of 2026-12-20, "we bring in lives"): his whole red heart (a life, the header's
pill) and his broken one (a life lost, out of lives). Each comes with a clear background but faint coloured specks round it:
everything farther than a few pixels from the picture's solid part is made clear, then it is cut to its box and made no larger
than 512 px. His originals stay in source/.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/life-heart.png, life-heart-broken.png and tools/lives/assets.json
(each picture's source, size and SHA-256).

Usage: python3 -I tools/lives/prepare_lives.py
"""
import hashlib, json, os
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')
PICTURES = {'heart.png': 'life-heart.png', 'heart-broken.png': 'life-heart-broken.png'}


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def main():
    records = []
    for source, out in PICTURES.items():
        im = Image.open(os.path.join(SRC, source)).convert('RGBA')
        r, g, b, a = im.split()
        near = a.point(lambda v: 255 if v >= 128 else 0).filter(ImageFilter.MaxFilter(13))
        a = Image.composite(a, Image.new('L', a.size, 0), near).point(lambda v: 0 if v < 8 else v)
        im = Image.merge('RGBA', (r, g, b, a))
        im = im.crop(a.getbbox())
        k = min(1.0, 512 / max(im.size))
        if k < 1.0:
            im = im.resize((round(im.size[0] * k), round(im.size[1] * k)), Image.LANCZOS)
        path = os.path.join(DECOR, out)
        im.save(path, optimize=True)
        records.append({'file': out, 'source': source, 'how': 'specks 6 px off its solid part cleared, cut to its box, 512 px at most',
                        'width': im.size[0], 'height': im.size[1], 'sourceSha256': sha(os.path.join(SRC, source)), 'sha256': sha(path)})
    with open(os.path.join(HERE, 'assets.json'), 'w') as f:
        json.dump(records, f, indent=2)
        f.write('\n')
    for r_ in records:
        print(r_['file'], r_['width'], r_['height'])


if __name__ == '__main__':
    main()
