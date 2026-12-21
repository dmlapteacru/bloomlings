"""Rooftop Romance's sketch (the owner's picture of 2026-12-21, "the sketch for the rooftop": the finished terrace drawn in
pencil, 862 x 1825 like the scene): saved as an opaque JPEG 90 into the Decor folder (rooftop-sketch.jpg), shown in the
sketch's card over the darkened page from the magnifier and on the first entry. Prints the sizes and hashes for the source
record.

Usage: python3 -I tools/rooftop-romance/prepare_sketch.py
"""
import hashlib
import os

from PIL import Image

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
SRC = os.path.join(ROOT, 'tools', 'rooftop-romance', 'source', 'owner-sketch.png')
OUT = os.path.join(ROOT, 'client', 'Assets', 'Bloomlings', 'Art', 'Decor', 'Resources', 'Decor', 'rooftop-sketch.jpg')


def sha(path):
    with open(path, 'rb') as f:
        return hashlib.sha256(f.read()).hexdigest()


def main():
    rgb = Image.open(SRC).convert('RGB')
    rgb.save(OUT, quality=90, optimize=True, progressive=False)
    print('rooftop-sketch.jpg', rgb.width, 'x', rgb.height)
    print('  source', sha(SRC))
    print('  output', sha(OUT))


if __name__ == '__main__':
    main()
