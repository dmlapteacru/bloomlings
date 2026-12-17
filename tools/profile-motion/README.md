# Profile motion: the owner's animated avatars and frames

The owner's delivery of 2026-12-18: four animated avatars (Kling videos) and two profile frames with their animation
notes, "animated avatars; add them to the game and to the profile to choose; animate the frames separately, with our own
means".

## What is here

- `source/avatars/*.mp4`: the four avatar videos as sent (640 × 640, 24 frames a second, 73 frames, a whole scene each).
- `source/frames/royal-hearts.webp`, `egg-trail.webp`: the two frame pictures (1254 × 1254 RGBA).
- `source/notes/Royal_Hearts_Animation.md`, `Egg_Trail_Animation.md`: the owner's notes on how each frame moves
  (canvas in the picture's pixels, top-left origin, degrees clockwise, smoothstep keys).
- `motion.json`: the record (each source's path and hash, the loop's seam, the size and quality).
- `prepare.py`: writes the game's files; `report.json` its last run (the seam before and after, sizes).

Source data only: nothing here goes into an APK.

## Run

```sh
python3 -I tools/profile-motion/prepare.py
```

Needs ffmpeg, numpy, opencv-python-headless and Pillow. It writes:

- `playtest/herovideo/avatar-<id>-NNN.webp`: each avatar's loop, 72 frames of 384 px, lossy WebP 85. The video's last 8
  frames are pulled into its first along the optical flow (`tools/home-team/preprocess.py`'s in-between in its whole-scene
  mode, `green=None`: no key, no alignment) with smoothstep easing, and the closing frame, now the first again, is dropped,
  so the 3 s loop has no jump (the seam's mean difference went from 3–5 to about 0.1–0.2).
- `client/Assets/Bloomlings/Art/Avatars/Resources/Avatars/<id>.jpg`: the loop's first frame, the still avatar (Unity and
  any look that plays no frames show it, and the playtest under the frames while they load).
- `client/Assets/Bloomlings/Art/Decor/Resources/Decor/frame-royal-hearts.png`, `frame-egg-trail.png`: the frames, their
  faintest alpha (3 or less of 255) cleared.

Records: `client/Assets/Bloomlings/Art/Decor/SOURCE.md`, `client/THIRD_PARTY_NOTICES.md`,
`specs/005-reference-look/pictures.md` (I15–I18).

## In the game

- The avatars are `AvatarCatalog`'s four `*_motion` items (`MotionFrames` 72, `AvatarItem.MotionFrame(seconds)` at 24
  frames a second on the interface clock), free in the prototype, listed after the four defaults. Each plays its 3 s loop,
  rests 2 s on its still and plays again (the owner's word of 2026-12-17, "play them every couple of seconds"), the four
  in their own turns 1.25 s apart (`MotionPhase`), so a page of them never moves all at once. The playtest draws the
  still, then the frame due (`Kit.AvatarArt`), asking for the next four without holding the phone's frame; a page that
  shows an animated avatar or a moving frame keeps drawing at the calm rate (`Kit.MotionDrawn`, `DesignApp.NeedsFrames`,
  `Calm`), so nothing waits for a tap.
- The frames are the cosmetic catalog's free `frame.royal_hearts` ("Royal Hearts") and `frame.egg_trail` ("Bunny Trail"),
  listed after the five drawn frames. The kit's `ProfileFrameMotion` holds the notes as data (the portrait's square and
  clip on the canvas, each loop's keys) and makes the moving parts' pictures; the playtest's `Kit.OwnerFrameMotion` draws
  them:
  - Royal Hearts, 6 s: a soft shine band sweeping across the gold (48 steps, cached), the crown's heart glowing in a
    3 s pulse, three sparkles twinkling at 1.46 s, 3.42 s and 5.32 s.
  - Bunny Trail, 8 s: the ears' twitch (the frame's top cut along the ears and shifted, up to 17 px), ten paw prints
    hopping along the top and down the right side, each fading in and out with its shadow.
- Preview frames 571–576 (the avatars, a sparkle, the shine on Home, the paws, the Frame tab, an avatar resting), `--profile-motion` (the video's
  frames in `playtest/preview/out/profile-motion/`, half size, 30 a second: 6 s of Royal Hearts, then 8 s of Bunny Trail),
  `--frame-sheet` (`out/frame-sheet.png`: both frames at the notes' check times). Tests: `ProfileFrameMotionTests`, `ProfileServiceTests`.
- Unity is not ported: it shows the still avatars, and the two frames as its plain tinted frame.
