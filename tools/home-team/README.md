# Home's team ("My Glade")

The owner's mockup of the skins' switching on Home and the four skin takes of 2026-12-17, and how they become the game's
pictures. The rule they follow is `product/design/Bloomlings-home-heroes-and-animations-v3.md` (Home Pose, 01 Idle,
02 Special, 03 Joy; Home's schemes; who comes out on the win, §9).

- `source/mockup/Bloomlings_Customize.html`: the owner's mockup (a self-contained page). Its pictures are embedded as WebP;
  the four skins of the takes' front pictures and the T-shirt with a brush were taken out as PNG into the Decor folder
  (`team-<take>.png`, `bubble-looks.png`; records in `client/Assets/Bloomlings/Art/Decor/SOURCE.md`). Its positions,
  colours and flows are the kit's `HomeTeamLineup` and `HomeTeamLook` and the `ui.team.*` tokens.
- `source/takes/*.mp4`: the owner's takes, one a skin: the everyday ones (Sprig's satchel, Bloom's bow, Twig's scarf, Drop's
  sports headband), the Valentine's (Sprig's serenade, Bloom's bouquet, Twig the postman, Drop as Cupid) and the Easter's
  (Sprig the carrot, Bloom the bunny, Twig the egg painter, Drop in an egg). The Easter skins have no front picture yet: their
  badges and cards show their Home Pose. Bloom's bow, Bloom the bunny and Twig the painter are the owner's smoother redos of
  the same day (each action back to the pose); `sprig-serenade-special.mp4` is a smoother redo of Sprig the serenade's Special
  alone, which `takes.json` takes as that clip's own `source` (its frames numbered from 1000).
- `pill_colours.py`: the editor's blue and red buttons, Done's green pill (`Decor/ui9-pill-green.png`) with its face turned
  blue and red (the owner's word of 2026-12-17: "the same buttons as save, only other colours"):
  `python3 -I tools/home-team/pill_colours.py <Decor>/ui9-pill-green.png <Decor>/ui9-pill-blue.png <Decor>/ui9-pill-red.png`.
- `takes.json`: where each take is cut (frame numbers of the source video, from 1), its key colour and scale.
- `model3d/`: the owner's 3D model of Sprig (2026-12-22), Home's fifth hero for his comparison; its own README.

Import (needs ffmpeg and the heroanim tool's `pngjs`: `npm install` in `tools/heroanim`):

    node tools/heroanim/import-hero-video.mjs --config tools/home-team/takes.json [--review]

It writes `playtest/herovideo/team-*.webp` (lossy WebP in full colour at quality 85, the alpha lossless: `"format": "webp"`,
`"quality": 85` on each look; the owner chose it on 2026-12-17 over 8-bit palette PNGs, about a quarter of the size with the
same smoothness, 107 MB down to about 24 MB) and the frame table
`client/Assets/Bloomlings/UI/Design/HomeTeamTakeData.cs`; `--review` writes every sixth keyed frame to
`content/work/herovideo/review/`. A new skin is a new take and a new entry in `takes.json` and in `HomeTeamCatalog`.

## The finale's large cut

The level's dark finale (the owner's choice of 2026-12-23) shows a hero about twice as tall as Home does, so each take's Home
Pose and Joy are cut a second time, 760 px tall (never over the take's own size: Sprig's satchel 574, the takes of 2026-12-18
about 500) with their edge smoothed (`takes.json` `win`; the key's stair steps showed there):

    node tools/heroanim/import-hero-video.mjs --config tools/home-team/takes.json --win --jobs 4

It writes `playtest/herovideo/win-*.webp` and `client/Assets/Bloomlings/UI/Design/HomeTeamWinData.cs` (`HomeTeamWinTakes`),
after the Home cut (it reads the heights from its table) and `preprocess.py` for the looks that need it. The 3D model has none.

## Preprocessing (the owner's "Animation Preprocessing Pipeline" of 2026-12-18)

A look with `"preprocess": {}` in `takes.json` goes through `preprocess.py` before the import (Python 3 with ffmpeg, NumPy
and OpenCV: `pip install -r tools/home-team/requirements.txt`):

    python3 tools/home-team/preprocess.py [--only team-x,team-y] [--report-only] [--no-preview]

1. Input analysis: the stream's fps, size, frame count and timestamps; every frame decoded; each frame's mean absolute
   difference to the one before; static holds (still runs), active runs and near-duplicate frames (a frame almost equal to the
   one before while both its neighbours move: A, A', B, B'). A run is paired when about a third of its frames are such and
   they come every other frame: a take encoded at 24 fps with about 12 motion samples a second. Holds are never touched.
2. Motion interpolation: in a paired run each near-duplicate is replaced by the pose half way between its neighbours, from
   bidirectional DIS optical flow (medium preset, finest scale 0, the flows smoothed by a Gaussian), both neighbours warped to
   the middle with `cv2.remap` (bicubic) and blended where each is seen (forward-backward check). A large move (a jump) is first
   aligned by an affine transform: Lucas-Kanade tracked features fitted with RANSAC (full and partial affine) and the
   silhouettes' extents, the one that lays the silhouettes best on each other. As the takes are keyed, the in-between figure's
   outline is the blend of both sides' signed distances (no ghost edge), and where the two sides still differ strongly (an eye
   opening, a head turning: no flow carries that) the nearer side is taken whole. Duration, frame count, timing, size,
   position and the key colour stay.
3. Segmentation: the canonical Home Pose (the look's pose frame), each frame's distance to it (the silhouette's mismatch and
   the colour inside it), the actions as the runs away from it, in the take's order 01 Idle, 02 Special, 03 Joy (two runs a
   few frames apart are one action, a faint stir like a blink is none, two actions that never pass the pose are split at the
   longest hold between them).
4. Home Pose consistency: an action that does not start or end on the pose is pulled to it over its first or last 5, 10 or 15
   frames (by how far it is) along the same flow, with smoothstep easing, its first and last frames the pose; one too far
   from it is flagged for review.
5. Output, before the chroma key: `content/work/home-team/<id>/processed.mkv` (FFV1, lossless) with `manifest.json` (the
   source's and the processed take's hashes, the pose, the clips), which the importer reads for such a look;
   `content/work/home-team/<id>/compare.mp4`, the side-by-side preview (left as delivered, right processed, each frame's
   action and what was done to it); and the report `reports/<id>.md` / `.json`: the source's fps, the effective motion fps,
   the frame count, the near-duplicates, the in-betweens, the pose distance at each action's ends before and after, each
   action's frames and duration, and the frames to review (where parts were taken from one side).

All of it runs offline; the game only plays the frames. The seven takes of 2026-12-18 go through it: Sprig's planet (24 fps)
and surfer (paired, 38 in-betweens), Bloom's mimosa, tulips and sun hat (24 fps), Twig's beach (24 fps) and Drop's flamingo
(paired, 63 in-betweens); every action of them comes back to the pose by itself.

How the cuts were found: each frame's silhouette compared with the first (the Home Pose); a run of frames with the pose's
silhouette is a still pause. Twig's and Drop's takes go back to the pose between their actions. Sprig's steps aside between
his Idle and the end, so his Special and Joy are spliced from frames of the same stance (difference under 0.6 of 255).
The jumps of
Sprig, Bloom and Twig leave the take's top for a few frames; the cut is feathered (`key.feather`). Of the second eight,
Twig the postman settles into a front-on stance after the first second, which is his Home Pose (frame 164); Sprig the carrot
and Sprig the serenade hold a stance of their own between Special and Joy (Sprig the carrot's ends and the serenade's Joy fade,
0.35 s); Drop in the egg's take zooms in and out. The redos of Bloom's bow, Bloom the bunny, Twig the painter and the
serenade's Special go back to the pose after every action, so they need no fades.

The key (`key.ratio`) goes by the key colour's share of each pixel, so the background's own shadows go clear with it, and
`key.bleed` paints the half-clear edge and the opaque rim with the figure's own colours from a little further in: no dark
outline round a moving hero (the owner's word of 2026-12-17).
