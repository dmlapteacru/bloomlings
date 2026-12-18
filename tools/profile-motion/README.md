# Profile motion: the owner's animated avatars and frames

The owner's deliveries of 2026-12-18: first four animated avatars (Kling videos) and two profile frames with their
animation notes, "animated avatars; add them to the game and to the profile to choose; animate the frames separately, with
our own means"; then two more frames with their notes (Earth Day's and March 8's) and two more avatar loops.

Then, the same day, his standard free frames and avatars ("replace all the free ones with these, remove the old ones from
the game"): four still frames (orange, pink, blue, green) instead of the five the game drew, and four avatars under the
free avatars' ids.

## What is here

- `source/avatars/*.mp4`: the six avatar videos as sent (640 × 640, 24 frames a second, 73 frames, a whole scene each).
- `source/frames/royal-hearts.webp`, `egg-trail.webp`, `earth-day.png`, `march-8.png`: the four frame pictures as sent
  (1254 × 1254 RGBA).
- `source/notes/Royal_Hearts_Animation.md`, `Egg_Trail_Animation.md`, `Earth_Day_Frame.md`, `March_8_Frame.md`: the
  owner's notes on how each frame moves (canvas in the picture's pixels, top-left origin, degrees clockwise, smoothstep keys).
- `source/standard/frame-<colour>.png`, `avatar-<family>.png`: the standard frames and avatars as sent (512 × 512; the
  frames RGBA, the avatars opaque).
- `motion.json`: the record (each source's path and hash, the loop's seam, the size and quality; `stills` the standard
  avatars).
- `prepare.py`: writes the game's files; `report.json` its last run (the seam before and after, sizes).

Source data only: nothing here goes into an APK.

## Run

```sh
python3 -I tools/profile-motion/prepare.py                       # everything
python3 -I tools/profile-motion/prepare.py --only earth-day,sprig_bouquet_motion   # just these (frame names, avatar ids)
```

Needs ffmpeg, numpy, opencv-python-headless and Pillow. It writes:

- `playtest/herovideo/avatar-<id>-NNN.webp`: each avatar's loop, 72 frames of 384 px, lossy WebP 85. The video's last 8
  frames are pulled into its first along the optical flow (`tools/home-team/preprocess.py`'s in-between in its whole-scene
  mode, `green=None`: no key, no alignment) with smoothstep easing, and the closing frame, now the first again, is dropped,
  so the 3 s loop has no jump (the seam's mean difference went from 1.4–5 to about 0–0.2).
- `client/Assets/Bloomlings/Art/Avatars/Resources/Avatars/<id>.jpg`: the loop's first frame, the still avatar (Unity and
  any look that plays no frames show it, and the playtest under the frames while they load).
- `client/Assets/Bloomlings/Art/Decor/Resources/Decor/frame-<name>.png`: the frames, their faintest alpha (3 or less of
  255) cleared.
- `client/Assets/Bloomlings/Art/Avatars/Resources/Avatars/<family>_default.jpg`: the standard avatars at 384 px (JPEG 90),
  the save ids kept.

Records: `client/Assets/Bloomlings/Art/Decor/SOURCE.md`, `client/THIRD_PARTY_NOTICES.md`,
`specs/005-reference-look/pictures.md` (I1–I4, I15–I20). `tools/heroanim/pack-current-heroes.py` and `pack-twig-identity.py`
no longer publish the four `*_default.jpg`, and their records (`current-identity.json`, `twig-identity.json`) no longer pin
them.

## In the game

- The avatars are `AvatarCatalog`'s six `*_motion` items (`MotionFrames` 72, `AvatarItem.MotionFrame(seconds)` at 24
  frames a second on the interface clock), free in the prototype, listed after the four defaults. Each plays its 3 s loop,
  rests 2 s on its still and plays again (the owner's word of 2026-12-17, "play them every couple of seconds"), each in its
  own turn (`MotionPhase`: 0, 1.25, 2.5 and 3.75 s for the first four, 0.625 and 3.125 s for the second pair), so a page of
  them never moves all at once. The playtest draws the still, then the frame due (`Kit.AvatarArt`), asking for the next four
  without holding the phone's frame; a page that shows an animated avatar or a moving frame keeps drawing at the calm rate
  (`Kit.MotionDrawn`, `DesignApp.NeedsFrames`, `Calm`), so nothing waits for a tap.
- The standard frames are the cosmetic catalog's first free frames, `frame.orange`, `frame.pink`, `frame.blue` and
  `frame.green` ("Orange Frame" ...), still pictures (`ProfileFrameMotion.Standard`, `OwnerFrame.Still`: the portrait's
  square and clip 6 picture pixels under the ring's inner edge), the orange one worn while none is chosen or earned
  (`WardrobeService.Shown`; on a page also for a leaderboard row with none, `ProfileFrameMotion.Default`).
- The animated frames are the cosmetic catalog's free `frame.royal_hearts` ("Royal Hearts"), `frame.egg_trail` ("Bunny
  Trail"), `frame.earth_day` ("Morning Dew") and `frame.march_8` ("Spring Breeze"), listed after the standard ones. The kit's
  `ProfileFrameMotion` holds the notes as data (the portrait's square and clip on the canvas, each loop's keys) and makes the
  moving parts' pictures; the playtest's `Kit.OwnerFrameMotion` draws them:
  - Royal Hearts, 6 s: a soft shine band sweeping across the gold (48 steps, cached), the crown's heart glowing in a
    3 s pulse, three sparkles twinkling at 1.46 s, 3.42 s and 5.32 s.
  - Bunny Trail, 8 s: the ears' twitch (the frame's top cut along the ears and shifted, up to 17 px), ten paw prints
    hopping along the top and down the right side, each fading in and out with its shadow.
  - Morning Dew, 8 s: one dew drop (an ellipse 42 × 50 in the notes' radial gradient, light to `#53CBF4` to `#1693CA`)
    swelling on the top left leaf from 0.6 s, running to its tip and falling to the vine, gone at 3 s; then still.
  - Spring Breeze, 8 s: one petal (the notes' two cubic curves, light to `#FF75A6` to `#DF3976`) leaving the bow at 0.45 s,
    spinning along the top edge and drifting down the right to the tulips, gone at 5.3 s; then still.
  The two particles are one keyed particle (`FrameParticle`, `ProfileFrameMotion.ParticleAt`): between two rows its centre
  and turn move linearly and its scale and opacity by smoothstep, hidden outside its keys (the last key never joins the
  first, so nothing flashes across the loop's end); one picture each (`ParticlePicture`), turned, scaled and faded.
- Preview frames 571–579 (the avatars, a sparkle, the shine on Home, the paws, the Frame tab, an avatar resting, the dew, the
  petal, the Frame tab's end), `--profile-motion` (the video's frames in `playtest/preview/out/profile-motion/`, half size,
  30 a second: 6 s of Royal Hearts, 8 s of Bunny Trail, 8 s of Morning Dew, 8 s of Spring Breeze), `--frame-sheet`
  (`out/frame-sheet.png`: the four frames at the notes' check times). Tests: `ProfileFrameMotionTests`, `ProfileServiceTests`.
- Unity is not ported: it shows the still avatars, and the owner's frames as its plain tinted frame.
