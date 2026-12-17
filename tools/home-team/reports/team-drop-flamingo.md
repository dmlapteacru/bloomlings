# team-drop-flamingo

Source `tools/home-team/source/takes/drop-flamingo.mp4` (`e82615ee03657dd2…`): 544 × 720, 24 fps (uniform timestamps), 289 frames, 12.04 s, h264 yuv420p.

Effective motion: 14.0 fps; near-duplicates 65, in paired runs 9 of 11; interpolated 63.

Home Pose: frame 1.

| Action | Frames | Duration | Motion fps | Near-dup | Interpolated | Pose at start | Pose at end | Corrections | Artifacts |
|---|---|---|---|---|---|---|---|---|---|
| Idle | 16–69 (54) | 2.25 s | 15.0 | 9 | 7 | 0.03 % → 0.03 % | 0.1 % → 0.1 % | — | — |
| Special | 92–169 (78) | 3.25 s | 13.9 | 26 | 26 | 0.02 % → 0.02 % | 0.3 % → 0.3 % | — | — |
| Joy | 196–262 (67) | 2.79 s | 13.4 | 27 | 27 | 0.02 % → 0.02 % | 0.42 % → 0.42 % | — | 216 (in-between, 6.9 %), 234 (in-between, 7.8 %), 236 (in-between, 3.5 %) |

Review:

- 3 frame(s) with parts no flow carries (an eye opening, a head turning), taken from the nearer frame there (see Artifacts): review

OpenCV 5.1.0, NumPy 2.5.3.
