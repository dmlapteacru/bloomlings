# Sprig's 3D model as Home's fifth hero

The owner's word of 2026-12-22: "put it on Home; I want to compare the 3D model beside the one we have now, and their
animations; simply put it in the game as the fifth, and make sure I can add it through the Wardrobe the same way, tap it and
call its animations with the buttons as with the video hero".

- `source/`: the owner's export from Blender 5.2.2 as sent: `SprigDefault.fbx` (the body, its textures inside),
  `SprigDefault_Satchel.fbx` (the satchel), `SprigDefault@Anims.fbx` (the clips Idle 105, LookInBag 64, Joy 60 and Wave 77
  frames at 24 a second) and `SprigDefault.manifest.json`. Source only: the game carries no model.
  Since the owner's second export of that day ("replace it with this, I improved it a little") the hands are smooth
  mittens with a thumb, one mesh with the body: the separate `Fist.L` / `Fist.R` that swapped in by scale are gone. The mittens are
  meant ("as intended, keep the mittens", the same day). The clips keep their
  lengths. A new export replaces the four files; then render and pack again.
- `render.py` (with `fbxskin.py`): renders every clip offline to transparent PNG, from the front through one fixed camera, in a
  light matched to the video Sprig's (`team-sprig-bag`), the hero about as tall in pixels as in his video.
- `pack.py`: crops the frames, writes them as the video takes' lossy WebP (`playtest/herovideo/team-sprig-3d-NNN.webp`) and
  the table `client/Assets/Bloomlings/UI/Design/HomeTeamModelData.cs`.

Live 3D models of the heroes (Home, the Wardrobe, the win screen; the board stays flat): the owner's word of 2026-12-22, "not
now; when we move fully to Unity, then we do it". It needs an amendment of constitution VII then, and a lighter model (about
38 000 vertices now, five heroes on Home). Until then the frames stay.

The runtime stays flat 2D (constitution VII): the game plays the frames through the same `TeamHeroPlayer` as the video takes.
In the game: `HomeTeamCatalog`'s fifth hero "Sprig 3D" with one skin, 01 Idle by itself, 02 Special (LookInBag), 03 Joy, and
Wave as a third button on its card (`TeamSkin.WaveKey`). A team saved before it gets it as the fifth, on.

    python3.13 -m venv venv && venv/bin/pip install bpy==5.2.6
    for k in 0 1; do venv/bin/python -I tools/home-team/model3d/render.py <folder> $k 2 & done; wait
    python3 -I tools/home-team/model3d/pack.py <folder>

`fbxskin.py` reads the bones itself: Blender's importer drops the default scales of a file with clips only (in
the first export the open hand and the fist swapped by scale), which tore the arms.

To take the comparison out again: the fifth hero in `HomeTeamCatalog`, `HomeTeamModelData.cs`, the frames, the five-hero rows of
`HomeTeamLineup`, the three `*sprig3d` / `team.act.wave` texts and preview frames 555–557.
