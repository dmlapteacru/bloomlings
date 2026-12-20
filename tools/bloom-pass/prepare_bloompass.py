"""Bloom Pass' pictures (the owner's mockup "Bloom Pass · Sweet Hearts" and his four pictures of 2026-12-20, "we need a golden
pass; through a bubble, the bubble opens the pass's full page").

His logo (the wooden sign with roses, "Bloom Pass" and the "Sweet Hearts" ribbon) and his golden ticket with the winged heart
come with a clear background but a few faint coloured specks round them: everything farther than a few pixels from the
picture's solid part is made clear, then the picture is cut to its box and made no larger than 1024 px (the ticket, the Home
bubble's picture, 640 px). His header scene (Bloom as a cupid with a letter in the blossoming garden, 1860 x 845) and his red
background with hearts (1122 x 1402) are opaque JPEGs as the other backgrounds, the header at its size. His mockup and the
originals stay in source/.

Writes client/Assets/Bloomlings/Art/Decor/Resources/Decor/bloompass-*.{png,jpg}, bubble-bloompass.png and
tools/bloom-pass/assets.json (each picture's source, size and SHA-256).

Usage: python3 -I tools/bloom-pass/prepare_bloompass.py
"""
import hashlib, json, os
from PIL import Image, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(HERE, 'source')
DECOR = os.path.join(REPO, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor')


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def record(records, out, source, how):
    with Image.open(os.path.join(DECOR, out)) as im:
        size = im.size
    records.append({'file': out, 'source': source, 'how': how, 'width': size[0], 'height': size[1],
                    'sourceSha256': sha(os.path.join(SRC, source)), 'sha256': sha(os.path.join(DECOR, out))})


def cleaned(source, largest):
    """The picture with everything farther than 6 px from its solid part (alpha 128 and over) made clear, cut and fitted."""
    im = Image.open(os.path.join(SRC, source)).convert('RGBA')
    r, g, b, a = im.split()
    solid = a.point(lambda v: 255 if v >= 128 else 0)
    near = solid.filter(ImageFilter.MaxFilter(13))
    a = Image.composite(a, Image.new('L', a.size, 0), near)
    a = a.point(lambda v: 0 if v < 8 else v)
    im = Image.merge('RGBA', (r, g, b, a))
    im = im.crop(a.getbbox())
    k = min(1.0, largest / max(im.size))
    if k < 1.0:
        im = im.resize((round(im.size[0] * k), round(im.size[1] * k)), Image.LANCZOS)
    return im


def main():
    records = []
    cleaned('logo.png', 1024).save(os.path.join(DECOR, 'bloompass-logo.png'), optimize=True)
    record(records, 'bloompass-logo.png', 'logo.png', 'specks 6 px off its solid part cleared, cut to its box, 1024 px at most')

    cleaned('ticket.png', 640).save(os.path.join(DECOR, 'bubble-bloompass.png'), optimize=True)
    record(records, 'bubble-bloompass.png', 'ticket.png', 'specks 6 px off its solid part cleared, cut to its box, 640 px at most')

    Image.open(os.path.join(SRC, 'header.png')).convert('RGB').save(os.path.join(DECOR, 'bloompass-header.jpg'), quality=88, optimize=True)
    record(records, 'bloompass-header.jpg', 'header.png', 'JPEG 88 at its size')

    Image.open(os.path.join(SRC, 'hearts-background.png')).convert('RGB').save(os.path.join(DECOR, 'bloompass-well.jpg'), quality=88, optimize=True)
    record(records, 'bloompass-well.jpg', 'hearts-background.png', 'JPEG 88 at its size')

    with open(os.path.join(HERE, 'assets.json'), 'w') as f:
        json.dump(records, f, indent=2)
        f.write('\n')
    for r_ in records:
        print(r_['file'], r_['width'], r_['height'])


if __name__ == '__main__':
    main()
