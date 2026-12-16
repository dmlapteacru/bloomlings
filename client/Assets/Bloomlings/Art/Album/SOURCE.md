# Scene Album pictures (spec 007-scene-album)

The project owner's pictures, delivered on 2026-11-02 in the conversation:

- `scene-album-layered-v1` (unpacked to `content/work/uploads-1102/scene-album/`, not kept in the repository): two scenes,
  `forest` and `airmail`, each a `background.png` and four transparent object PNGs on one 853 × 1844 canvas, with
  `scene.json` (layer order, object → level / picture, visibleRect). The pack's README: the backgrounds were regenerated
  without the collectible objects and the objects extracted / reconstructed by a generator from the owner's approved
  pictures, then recomposed and aligned (the owner's generated art).
- the bottom menu's open-album icon (1254 × 1254 PNG with alpha).
- the scene chest (delivered on 2026-11-02 with the owner's change "a progress bar with a chest at its end"): a purple
  chest with gold bands, open, pink petals and the green and yellow booster arrows inside, leaves at its foot; 1254 × 1254
  PNG with alpha, SHA-256 `2b42fbbf96f5e3fb684aff2fbc422d397f90df9ff82a8dfcb221a6c79bf9e69d` (not kept in the
  repository).

Processing (`tools/album/import_scene_pack.py`, deterministic): each background saved as JPEG (quality 90, no chroma
subsampling) at full size as `Resources/Album/<scene>-background.jpg`; each object layer cropped to its alpha bounds plus
2 px as `Resources/Album/<scene>-<object>.png`, its place on the canvas kept in
`Meta/Album/Resources/AlbumCatalog.json` (`rect`); the pack's JPEG previews are not shipped. The icon: alpha below 8
dropped as noise, trimmed, fitted into 512 × 512 with a 20 px margin and saved with an 8-bit palette as
`Art/Icons/Resources/Icons/nav-album.png` (as the other menu icons). The chest (`import_scene_pack.py --chest`): alpha
below 8 dropped as noise, the 40 specks apart from the chest cleared (connected pieces under 1 % of the picture), trimmed,
fitted into 512 × 512 with a 12 px margin and saved as full RGBA `Resources/Album/chest.png` (slot `ui.album.chest`; the
album dims it with its grey copy while a scene fills).

Licence: the owner's pictures, for Bloomlings (the owner's statement, 2026-11-02). Rights of any reference images used to
generate them are the owner's to confirm, as for the other owner pictures.

## The notebook, the turn arrows and the padlock — 2026-12-16

The project owner's pictures and mockup, delivered on 2026-12-16 in the conversation («Нужно поменять дизайн альбома. Даю тебе
все нужные ассеты и мок дизайна»): the originals are kept as source data (never APK assets) in
`tools/album/source/notebook-2026-12-16/`:

| Original | What | Size | SHA-256 |
|---|---|---|---|
| `notebook.png` | the notebook: a teal cover with three gold rings at the left and a red bookmark at the top right round cream pages | 977 × 1592 RGBA | `8b245ba995e2b093f3b02e10df36e769d5a3f7f5d7aaebdd9549750a749690e2` |
| `arrow-left-green.png` | the turn arrow to the left, green | 384 × 512 RGBA | `342cd5a00faabbde3285ae453008e6c22a7765b3e2161bef7b051472d24928b0` |
| `arrow-right-green.png` | the turn arrow to the right, green | 384 × 512 RGBA | `abd9f670cfb7a048cab2e958dba23f5fa1002774eabb02924492979f0f8f52d2` |
| `arrow-left-cream.png` | the turn arrow to the left, cream | 384 × 512 RGBA | `2e7c443d1573df1465abeb7440dcdd576ce7937da14febfb25eb61e2194e0a8f` |
| `arrow-right-cream.png` | the turn arrow to the right, cream | 384 × 512 RGBA | `51f5d465e419a58a40e7725e36322ff8789783db9df939354234474edf8ced7c` |
| `padlock.png` | the gold padlock of a scene not available yet | 512 × 512 RGBA | `b8042f7f53667d19309a6019bb497fa066d84ef9f38cdfaefe935bfa4d6aea90` |
| `mockup.png` | the mockup: the album's page and All Scenes side by side (reference only) | 1190 × 1322 RGB | `e7db0705a7be74db90494398da916816edead9a843eeb096703eb9432f0da230` |

Processing (`python3 -I tools/album/prepare_notebook.py`, numpy and Pillow, deterministic): the notebook's three rings are
taken off the frame (each ring's rows, from 10 above it to 45 below it, over the cover and the page's edge, take the same rows
160 lower where the cover is plain, feathered over 10 pixels), so its middle can stretch; the first ring with its shadow is cut
out as its own picture (its alpha where it differs from the cleaned frame); every picture's fully transparent pixels are
cleared to black (the originals carry coloured noise under alpha 0). The game draws the frame in three bands (the top 190
rows with the bookmark and the bottom 190 with the pages' edges whole, the middle stretched) and lays the ring three times on
the cover (`AlbumNotebook` in the kit).

| File | Slot | Size | SHA-256 |
|---|---|---|---|
| `Resources/Album/notebook-frame.png` | `ui.album.notebook` | 977 × 1592 | `d6e6674a55788da6c2559e668c030ef153c7d56bb91035fce0f171348a87ce9e` |
| `Resources/Album/notebook-ring.png` | `ui.album.notebook` | 136 × 128 | `4fc3fbcf9d4c2979593552a5db027f8aa397127a6967e82f06af0665bbf9d823` |
| `Resources/Album/arrow-left-green.png` | `ui.album.arrow` | 384 × 512 | `3e42a6c3b355a87ed1773560d41db718cb25c99839f65c80a6f70fdd685ce6ae` |
| `Resources/Album/arrow-right-green.png` | `ui.album.arrow` | 384 × 512 | `cbf365d828cfffcf8593421b28a0700890cd93b4e860427b528f5e22854d4020` |
| `Resources/Album/arrow-left-cream.png` | `ui.album.arrow` | 384 × 512 | `19c247bcb876cecead443e12ea805ae49160f0ac00dcf5606d87c56ede02a423` |
| `Resources/Album/arrow-right-cream.png` | `ui.album.arrow` | 384 × 512 | `dfd39ea6a0b8d6f67f66fbd9f5a84970e3a78fa65010367545eefd7b573f66a2` |
| `Resources/Album/padlock.png` | `ui.album.padlock` | 512 × 512 | `bf4aec5eb0037725c8dd27217e83e7121be82b5a3ee10a92e3acb07c6278cb99` |

All Scenes' button and the book back to the page are made from the owner's Settings button
(`client/Assets/Bloomlings/UI/Resources/Navigation/SOURCE.md`).

Licence: the owner's pictures, for Bloomlings (the owner's statement, 2026-12-16).
