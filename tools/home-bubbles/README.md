# The bubbles' idle acts

The owner's word of 2026-12-23: tiny idle animations for every bubble on Home ("a glint over the heart and the wings flap once, and
that is all; and so from time to time"). What moves is cut from the owner's own pictures; nothing is redrawn.

    python3 -I tools/home-bubbles/bubble_sheet.py            # writes Decor/bubble-idle.png and the kit's BubbleIdleSheet.cs
    python3 -I tools/home-bubbles/bubble_sheet.py --look out # also each picture's grid, its rest and its parts, to look at

A few seconds; needs Python 3 with numpy, OpenCV and Pillow. It prints how far the parts laid over the rest are from the picture.

- `PICTURES` holds every picture's parts: the outline in tenths of the picture (the grid of `--look`), what the place behind it is
  filled with, the point it turns about. `glint` parts are only masks for a band of light.
- The moves themselves (when, how far, how long) are the kit's `BubbleIdle.Acts`; the turns are `BubbleIdle.Since`.
- **A new bubble**: add its parts here (or none), run the tool, add its act to `BubbleIdle.Acts`; until then it nods. After a picture
  was changed run the tool again and update the sheet's hash in `Art/Decor/SOURCE.md`.
- To look at them: `dotnet run --project playtest/preview -- --bubbles-motion board` (or `home`), or frames 840–845.
