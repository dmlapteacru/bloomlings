# team-sprig-surfer

Source `tools/home-team/source/takes/sprig-surfer.mp4` (`aa1106a3d9029cff…`): 544 × 720, 24 fps (uniform timestamps), 289 frames, 12.04 s, h264 yuv420p.

Effective motion: 14.2 fps; near-duplicates 41, in paired runs 4 of 7; interpolated 38.

Home Pose: frame 1.

| Action | Frames | Duration | Motion fps | Near-dup | Interpolated | Pose at start | Pose at end | Corrections | Artifacts |
|---|---|---|---|---|---|---|---|---|---|
| Idle | 34–87 (54) | 2.25 s | 18.0 | 3 | 0 | 0.33 % → 0.33 % | 0.11 % → 0.11 % | — | — |
| Special | 122–194 (73) | 3.04 s | 13.2 | 23 | 23 | 0.04 % → 0.04 % | 0.25 % → 0.25 % | — | — |
| Joy | 218–251 (34) | 1.42 s | 14.1 | 14 | 14 | 0.03 % → 0.03 % | 0.26 % → 0.26 % | — | 220 (in-between, 3.2 %), 224 (in-between, 4.0 %), 226 (in-between, 9.8 %), 238 (in-between, 4.5 %) |

Review:

- 4 frame(s) with parts no flow carries (an eye opening, a head turning), taken from the nearer frame there (see Artifacts): review

OpenCV 5.1.0, NumPy 2.5.3.
