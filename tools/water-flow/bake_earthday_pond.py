"""The Earth Day pond's water (the owner's PondFlow.shader of 2026-12-20 over his Art/pond.png), baked by flow.py into the overlay
loop the game draws over the pond (playtest/herovideo/earthday-water-NNN.webp).

The pond is read from the owner's pack as it came (tools/earth-day/source/Art/pond.png, 1678 x 839, the shader's own pixel space)
and its water evaluated by pond_v5.py, the shader's wet() in numpy, at FRAMES phases of the 6 s loop; each frame is the union crop
of what any phase touches, scaled by SCALE (a 1080 px phone draws the scene's 887 px about 1.22 times, so the pond's 775 px box
about 944 px wide for its 1678 native: 0.5625 of native, and a crop width that is a multiple of 16 comes out whole). The frames'
WebP quality: the alpha, which carries the light, lossless and the colour (only the shader's white or black, but switching
between them sharply where the water turns from bright to dark) at 95, all 96 frames together about 3.3 MB, the frames drawn over
the pond within 3 / 255 of the exact overlay scaled (at 85 they were 6 / 255 off, at 60 / 70 alpha 12 / 255).
prepare_earthday.py calls bake() and writes the record into the kit's EarthDayScene.cs.

Usage: python3 -I tools/water-flow/bake_earthday_pond.py [--review DIR]   (DIR: the review videos and stills, phases 0, 17, 50)
"""
import argparse, importlib.util, os

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.normpath(os.path.join(HERE, '..', '..'))
POND = os.path.join(REPO, 'tools', 'earth-day', 'source', 'Art', 'pond.png')
MODULE = os.path.join(HERE, 'pond_v5.py')
PREFIX = os.path.join(REPO, 'playtest', 'herovideo', 'earthday-water')
FRAMES = 96
SECONDS = 6.0
SCALE = 0.5625
QUALITY = 95
ALPHA_QUALITY = 100
STILLS = (0, 17, 50)


def load_flow():
    spec = importlib.util.spec_from_file_location('water_flow', os.path.join(HERE, 'flow.py'))
    flow = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(flow)
    return flow


def bake(review=None, log=print):
    return load_flow().bake(POND, MODULE, PREFIX, frames=FRAMES, scale=SCALE, quality=QUALITY, alpha_quality=ALPHA_QUALITY,
                            seconds=SECONDS, review=review, stills=STILLS if review else (), log=log)


def main():
    ap = argparse.ArgumentParser(description=__doc__.split('\n\n')[0])
    ap.add_argument('--review')
    bake(ap.parse_args().review)


if __name__ == '__main__':
    main()
