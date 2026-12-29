# Garden objects v2 — 2026-10-14

OpenAI ImageGen artwork generated for Bloomlings for the user's approved Home option A.
Reference: `product/previews/home-promo-concepts-v1/home-options-a-b.png`, **left option**.
No external stock images. SHA-256 and original generated-image filenames are in `garden-promos-v2.json`.
Originals remain in `/workspace/generated_images/`; production derivatives use transparent RGBA PNG.

Prompts: a short ivory sandstone pedestal with blank honey-wood caption, two small white flowers and restrained leaves;
a friendly front-facing green leafy Sprig with one hand raised; a closed lavender scrapbook with gold corners and one
pink lotus; its open ivory-page pose; exactly one warm golden four-point sparkle; and a honey-wood 3×3 leaf puzzle board
with an empty tile, rising-sun emblem and blank caption. All isolated on transparent backgrounds in the game's soft 3D style.

Production: ImageMagick Lanczos downsampling with alpha, metadata stripped, PNG32. Platforms 724×543, props and challenge
512×512, glint 128×128. Both platforms share identical content. Existing crossed AD sign and flower stamp are reused.
The Android build also runs the existing verified lossless asset packer; no new animation-frame sheets are added.
Labels remain live Lilita One text; none are baked into the sprites. Native and Android/Skia share `HomePromo` geometry.

## Revision 3 — more expressive scenes, 2026-10-14

User requested the sign-shoving gag back and a clear physical stamping action. New OpenAI ImageGen edits use the
previous purple album as reference: a real honey-wood stamp handle with lavender collar, gold foot and purple rubber pad;
and an open landscape album with blank ivory pages, no printed mark. Source names/SHA in the JSON manifest (updated to
the current files). PNG32 production derivatives 512×512. Existing original Sprig pushing pose is copied byte-for-byte
from repository HEAD as `promo-noads-sprig-push.png`; its owner provenance remains
`tools/artgen/models/owner-pictures.md`. `promo-daily-imprint.png` is a byte-for-byte copy of the existing owned
`Icons/currency-lotus.png`; runtime scale flattens it onto the page. No generated animation frames.

## Permanent hero adoption — 2026-10-17

`promo-noads-sprig.png` and `promo-noads-sprig-push.png` now depict the accepted compact
Sprig V2, with the same body / leaf hairstyle / pale belly as the game. Their authored wave
and push poses come from `tools/heroanim/references/current-identity/props-atlas.png`, made
with OpenAI ImageGen against the actual production model render. The old spiky-leaf Sprig
pictures are replaced, not retained. Atlas extraction, alpha-safe resampling and hashes are
recorded by `tools/heroanim/pack-current-heroes.py` and `current-identity.json`. Existing
No Ads scene timing, sign movement and interactive action remain shared in `HomePromo`.

## Offer picture — 2026-12-12

`offer-bloom-chest.png` is the owner's picture for the offer popups (Drop in an open purple-and-gold chest of coins with
the lotus and leaves, transparent background), sent in the chat on 2026-12-12 with the "Bloom Pack" and "Bloom Deals"
mockups. Production derivative: the owner's 1600 px WebP (SHA-256
`1349570ec28eb4e10748763a475150a1479ff695b2370428560813d1922a3f32`) cropped to its drawn content (44, 17)–(1569, 935)
and resized to 900 × 542 PNG32 (SHA-256 `618ff17f0394729a162a9379f068505a5b1f28cea43e3863724b23eaf6275479`). No other
change. Drawn by the offer page (`ui.offer.picture`) and, until the owner gives a bubble picture, by the offer bubble.

## Offer and close pictures — 2026-12-12

Six pictures the owner sent in the chat on 2026-12-12 with "use this" (the owner's own art for the offer popups and the
popups' buttons). Each production derivative is the owner's file cropped to its drawn content (its alpha box) and resized
with Lanczos to the width given, saved as PNG32; no other change.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `close-round.png` (replaced on 2026-12-14, below) | every popup's close: a red domed button in a cream and gold rim with a cream cross | 1254² WebP `7637c1409263d5d6f8b933edc76ee044b2cb773f8a06909ebbc5b1457352acd5` | 384 × 383 | `9b73e4c47a904cf2fc023467e7c544b5abcf02c8fd98c7ccd9f19a10f223d5f8` |
| `info-round.png` | a blue round "i" button in the same rim; Slingshot+'s header info button since 2026-12-14 | 1254² WebP `684b4765414669770006eab1ecef157a727ccf0d869e25116f92bf09043da93b` | 384 × 388 | `0ab5c2818941a2a1438fd8460dd7eb093e9e62fe3d9939b5c1e3dcfaf452fa0f` |
| `offer-sign.png` | the offer's title sign: a curved wooden plank with pink ribbons, leaves and white flowers | 2000 × 667 WebP `e9beeb616826789a791a7643d81b98d82c171b2561b3dcaa71022aa65a10e3a3` | 1200 × 394 | `a30cc538018ed27479ee9847f3761d61219f978004a858f899102337d18b5def` |
| `confirm-sign.png` | the purchase confirmation's title sign: a curved wooden plank with pink ribbons, leaves and white flowers (the owner, 2026-12-18, with the confirmation's mockup) | 2172 × 724 PNG `a3ac908ea796dfe3376c06288f5e550710dc0b6eb7f771caf0a58012aae684a9` | 1200 × 400 | `559f5dd36b64c40e62b04aada91d1f9bf246f13167bd23d163f8b79db9a99d97` |
| `offer-frame.png` | the offer card's frame: orange with a thin gold inner line, flowers at the bottom corners, open inside | 1122 × 1402 PNG `57150712a26710e93029f677e09098c9ed01feb23c99c05e116849daeca62c38` | 1093 × 1356 (cropped only, not resized; the owner, 2026-12-13: the 900 px copy looked soft) | `7e5fe1db0bde3f5cd6b904977125b73afd3c1705ec56bd1d23d9d7c9e334bb18` |
| `offer-rays.png` | the offer's scene: the sun's rays with sparkles over bushes with flowers and a cream floor (opaque) | 1536 × 1024 WebP `0fea77da021b900e8b1b5f649c217ba2ffa92373f6c4f6f4506b54a2efbb897d` | 1024 × 683 | `92d6a5b743d57c5c5c29c27e0a17a6395f6680b28e02d38dd87dd23f15d17f1c` |
| `offer-seal.png` | the discount seal: a red scalloped badge in a yellow rim, no text | 1254² WebP `7c56bb9489fd8bbdafb3d44e8338859680cdc385adf6b9e20a9768b83c1902d0` | 384 × 384 | `2fe476aee3b4e61b6af0633e4204c334dbbe403b75d6924d51763850d29b3275` |

## Home bubble pictures — 2026-12-12

(The stand-in coin copied from Squeeze Pop that day was replaced by the owner's own coin on 2026-12-13, below.)

Three bubble pictures the owner sent in the chat on 2026-12-12 ("Картинки пузырей No Ads, Starter Pack, Daily"; for the
Starter Pack only the bubble picture). Each production derivative is the owner's 1536 × 1024 WebP cropped to its drawn
content (alpha above 24, a 6 px margin; faint alpha of 8 or less cleared) and resized with Lanczos to 512 px on its long
side, PNG32; no other change.

| File | What | Owner's original (SHA-256) | Crop | Derivative | Derivative SHA-256 |
|---|---|---|---|---|---|
| `bubble-daily.png` | the Daily Reward: a teal gift basket with a yellow bow, the pink lotus and a calendar with the sun | `403b2e69e9385a4a7aa32c2cf1deff235c5b90d831697bb93e7724e152ab6ed2` | (322, 19)–(1226, 999) | 472 × 512 | `5c994b4a17752eb3a37500b6d6bf4d373bf529ca931a9b1719d1ef0e14b3e505` |
| `bubble-noads.png` | No Ads: replaced on 2026-12-19 (below); this one was Sprig in a pink heart scarf pushing the red crossed "AD" sign | `e5c6cbd9006b9e5c85e203caec6bbd61f9364add9dcc526426b4347c39566ca9` | (25, 45)–(1478, 987) | 512 × 332 | `aac164e3ba356ed7b097b75b3bc4f5d4e56ef452d79d42a12cf732e2a3e0b00d` |
| `bubble-starter.png` | the Starter Pack: Twig in the acorn hat with a purple backpack holding the lotus and a gift; kept for the Starter offer, drawn nowhere yet | `958803ac4e9a5a9af515d754ed13064bec4463657a12d8e1e45e039e9586eaf3` | (134, 13)–(1357, 1007) | 512 × 416 | `a97632cd4296831015d3ace9385064cb60e9fe2762fd69c06aec532bc4d41e5a` |

## The No Ads bubble — 2026-12-19

The owner's picture sent in the chat on 2026-12-19 ("Замени no ads пузырь"), a 512 × 512 PNG kept as
`tools/navigation/source/bubble-noads-2026-12-19.png`, made by `tools/navigation/bubble_noads_2026_12_19.py` the way the
bubble pictures of 2026-12-12 were: alpha of 8 or less cleared, cut to the drawn content (alpha above 24) with a 6 px margin,
not resized (its long side already under 512), PNG32.

| File | What | Owner's original (SHA-256) | Crop | Derivative | Derivative SHA-256 |
|---|---|---|---|---|---|
| `bubble-noads.png` | No Ads: a purple TV with a green sprout on its top, two yellow knobs and the crossed-out "AD" on its dark screen | `c171ceb0b599341831b3e90b0aad57879c186d756b867cf8070377bcec1a781a` | (32, 3)–(480, 510) | 448 × 507 | `0850d300474c69fd5d4dd496a4e035a77804d0a31b8e2cf1568a51b5ee09f286` |

## The coin and the shop's coin packs — 2026-12-13

The owner's own pictures, sent in the chat on 2026-12-13 ("Главная монетка и 6 картинок для магазина. По нарастающей."):
the game's coin (a gold coin with three leaves) and six coin-pack pictures for the shop, smallest to biggest. They replace
the stand-in coin copied from Squeeze Pop on 2026-12-12. The six packs came with transparent backgrounds (their glow is
in the colour channels at alpha 0, cleared here); each is cropped to its alpha box (alpha above 20, a 6 px margin) and
resized with Lanczos to 512 px on its long side, PNG32. The coin came opaque on black: the coin's silhouette (brightness
above 60, holes filled) is kept opaque, its antialiased rim takes alpha from its brightness and is un-blended from the
black, then cropped the same way and resized to 256 px on its long side.

| File | What | Owner's original (SHA-256) | Crop | Derivative | Derivative SHA-256 |
|---|---|---|---|---|---|
| `../Icons/Resources/Icons/currency-coin.png` | the Coins currency icon | 1536 × 1024 PNG `9c8c92668c152c4938a7758b9212a17fa3972068e239b099e1475a2ed843851d` | (293, 38)–(1212, 973) | 252 × 256 | `682177b24af6b0644b51dc778f5d18f743cc3e8153f031b4c6fdde372882f2a8` |
| `shop-coins-1.png` | pack 1: three small stacks | 1536 × 1024 `33568a1b3f10afee6b1566eed834038463d063b436927fef2651349a7f9f4634` | (162, 47)–(1362, 981) | 512 × 399 | `c61fbb8df59bcdc56fbe65827de0e2acf2c43f792663147757bb185748d524d2` |
| `shop-coins-2.png` | pack 2: more stacks | 1536 × 1024 `1ebf06949e80c076b28b923e490496db682caf295e5f2e1acd0ec94ca60bf9cb` | (155, 69)–(1379, 954) | 512 × 370 | `95399f7131d1e7617041970145dc3c139323b6aa36ad1594fb3afdb617c62bf4` |
| `shop-coins-3.png` | pack 3: a heap | 1536 × 1024 `37e429fe17e77f12921b33c5f1aafd4f3e754b7a5c9edc64e43cb715373bd63e` | (84, 23)–(1473, 998) | 512 × 359 | `32e5fe207f8319fc5dfe6775ed7341391b7e18a3b31b4411b14c20fbac1f0d40` |
| `shop-coins-4.png` | pack 4: Sprig and Drop on a heap with a purple ribbon | 1536 × 1024 `026f6598523a2b9ad5297e4648636116b1398a8ffd375ee041cd45e272722be6` | (143, 24)–(1380, 1004) | 512 × 406 | `a80f0d6e9247cb1e26fbe4748e567057f0ac82c2ae51d92a8555bc2d9e10fcdf` |
| `shop-coins-5.png` | pack 5: Twig in a purple sack of coins | 1254² `e037a9f136f0673a4107416f6ee3fe1c2c77b7ed16af3dbbf673057506afb945` | (107, 5)–(1134, 1248) | 423 × 512 | `d00d2dfc82fb8270eef2afc0f9a36607df052f32f4689760ed3135d09850e1d8` |
| `shop-coins-6.png` | pack 6: Drop in a top hat and a red coat in an open chest of coins (the owner's second version of 2026-12-13, without the monocle and moustache of the first, which resembled a toy brand's mascot) | 1254² `8e80d3d9fb02895e508fa42b86f50b4bfea9558c3d903c3222a17636fa70d819` | (57, 25)–(1207, 1237) | 486 × 512 | `3d0575ae06a6725557417340c5b45faf67766286933aa3087a983a15e7457368` |

Drawn nowhere yet: they go in with the switch from Petals to Coins (liveops plan §9 п.1).

## The 9-slice buttons and signs (the owner's experiment of 2026-12-13)

The owner sent seven darker pictures with "make all of these 9-slice and replace the buttons and plaques in the game", then,
after a look ("the dark ones are too much"), eight lighter ones ("these"), which replaced them. Each was cut to its alpha box
after its pale halo was cleared and its near-opaque alpha (248+) made opaque; `SkinSlices` (kit) holds the slice borders
and content boxes, `Kit.Skin` draws them (the playtest only).

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `ui9-green.png` | the green button, middle aspect | 1128 × 473 `68e9272ec7c63dc54711714b13facaa3575baeeb221ca22545970985e4627035` | 1044 × 389 | `f8dad8547cd8eb798950a514198b85bec79bbac026c1792e000de04b02ab75a1` |
| `ui9-green-long.png` | the green button, long | 1172 × 240 `4be61a715f144eeb109a40f43c51fbcb31e7c293af8de78d2d0fa8edbace17a6` | 1087 × 156 | `87515db56e561b2c71aacee364149eb18945fe73e71775cb3ec719552a29af12` |
| `ui9-green-short.png` | the green button, short | 597 × 332 `f56cfa5acbfe13b286080478cd1bc9e47636d11bcf21a04e60cd6dd7ca54912f` | 513 × 247 | `76ea3cd83e2980428dbf072cf37595b4211373569db61d787a987bfb5ea5fab8` |
| `ui9-sign-flower.png` | the popups' title: a cloud-shaped sign with a white flower on top | 769 × 426 `648b327e74793c09e255f9aa1e740ccc0fde051cfb9c203e8805e86a9cadf33c` | 684 × 340 | `a9569cdcc0785a7eed22d9b01533f3471ed2fdb81f1b548a13552cd2b494654f` |
| `ui9-sign-flowers.png` | the pages' title: white flowers at both ends | 1145 × 339 `81ea6d1db81c6cef3a991858099cb41391e0240e358214a16d53663e18eba648` | 1061 × 255 | `53e11d24de4a7e31b8615df66dbf2051d4fee9a63bff3ce906d00bef1e1fc1c0` |
| `ui9-plank.png` | Home's bubble labels: a smooth rounded plank (the owner's third picture, which replaced the pointed plank with a flower; its baked light grey checkerboard keyed out) | 2000 × 667 WebP `f0058fb691f7dca91867500235ac139f47a2f9e1761d64044195bb9d8b601b5e` | 1680 × 477 | `981dfd118c7478103adf789064fa068502d38b4d9cf2e2e70726c083872e6641` |

The Level plaque and the win's sign went back to their own sign, warmed (`Navigation/level-sign-v2.png`): the owner, "return the level plaque as it was before the dark one, but bring it a little to the colour of the current ones".

## Slingshot+'s scene — 2026-12-14

Six pictures the owner made with an AI tool and sent on 2026-12-14 for Twig's Slingshot+ (plan
`product/plans/slingshot-skins-2026-12-14.md` §3): a spring-fair background, four tables with tablecloths and the
"Twig's Slingshot" logo. The originals are kept as source data (not APK assets) in `tools/slingshot-skins/source/scene/`;
`python3 -I tools/slingshot-skins/prepare_scene.py` writes the derivatives below and its record
`tools/slingshot-skins/scene.json` (the measured geometry and the slice lines; the kit's `SlingshotScenePictures` holds the
same numbers).

- The background is kept as delivered and stored as JPEG (quality 90, 4:2:0), as the other opaque backgrounds.
- Each table: its alpha cleaned (the table's own connected shape, alpha 96 and over, kept with a 3 px antialiased rim;
  the noise specks and the fringe round it cleared; alpha 248 and over made opaque), then fitted to the physics table's
  parallel view (16° from above): the top face un-tapered (each row stretched across so the back edge is as wide as the
  front edge, the side lines fitted on the silhouette; rows spaced as a parallel view spaces them) and squeezed into the
  projected top (2.2 · sin 16° = 0.61 cell), the rest squeezed down by one scale (0.77–0.85) so the front legs' feet stand
  on the floor line; 192 px a cell on one 1190 × 539 canvas (since the table of 5.4 cells of 2026-12-22) for all four, the physics top's ends 0.08 cell inside the
  painted top's ends. Premultiplied resampling, a 2× supersample brought down with Lanczos.
- The logo: its alpha cleaned the same way, cut to its alpha box (243, 9)–(1951, 714) and resized with Lanczos
  (premultiplied) to 768 px wide (it shows about 340 px wide on a 1080 px page).
- Twig with his slingshot (the owner's still picture of 2026-12-15, "for now only a picture, later I will make the
  animation from it"), by `tools/slingshot-skins/prepare_twig.py`: its flat blue backdrop keyed out (each pixel split
  into the backdrop's colour and the rest; the rest's length a soft alpha ramp, the colour un-mixed from the backdrop),
  the shadow under the feet kept as a soft dark shadow, scaled (premultiplied Lanczos) so Twig stands 2.2 cells tall at the
  Twig template's 359 px a cell and placed on its 1120 × 1200 canvas with his feet on row 1150; `twig-sling.json` beside
  it said one frame (a still) and the pouch point (638, 658.3) where the acorn leaves. Replaced on 2026-12-16 by the owner's
  video made from that still ("the animation of Twig with the slingshot, you can replace it in the game";
  `tools/slingshot-skins/source/scene/twig-slingshot.mp4`, 724 × 1284, 24 frames a second, 73 frames, its frame 0 the still
  at 1284 / 1672 of its size), by `tools/slingshot-skins/prepare_twig_frames.py`: the frames read with ffmpeg, then 7 frames
  from the video's last pose back to its first made by ffmpeg's motion-compensated interpolation (`minterpolate`, bilateral
  motion, 16 px blocks), so the shot ends on the rest pose without a jump; each frame keyed as the still was, the blue left
  over the mean of red and green taken out of the colour and, where strong, out of the alpha (the video's colour is blurred
  over two pixels, Twig has no blue), its alpha faded in over the video's first 14 px (Twig's hat and leaf go out of the
  video at its left edge while he leans back, frames 17–50), placed exactly as the still (scale 1.54192 of the video, at
  (−5, −514) on the canvas) and written at half size (560 × 600, premultiplied Lanczos) as `twig-sling.00.png` to
  `twig-sling.79.png`; `twig-sling.json`: 80 frames, 24 a second, the release at frame 46 (the bands snap to the fork), the
  pouch point (603.9, 696.0) where the pouch stands on frame 45, the feet on row 1150. On 2026-12-17, after the owner saw it on
  the phone ("the shots clearly must be faster"), the video's frames 1–6 (Twig hardly moving) are left out and the game plays
  the rest at 36 a second: 74 frames `twig-sling.00.png` to `twig-sling.73.png`, the release at frame 40, 1.1 s after the tap.
- Sprig's Garden (the owner's mockup and pictures of 2026-12-15, "here are all the assets"), by
  `tools/sprig-garden/prepare_garden.py` (originals in `tools/sprig-garden/source/`, the mockup for reference only): the
  frame, the tile, the logo and the bubble's bed with their alpha cleaned (the faint noise under alpha 40 and the reddish
  fringe cleared, only what touches the solid body kept, near-opaque made opaque), cut to their alpha boxes and resized
  with Lanczos (premultiplied); the frame's 9-slice measured (its corner block 107 px, its soil bed from 89, 95, 91 and 94
  px in on the left, top, right and bottom of the 1024 × 974 cut); the background saved as an opaque JPEG at its size; the
  cards' frame made from the offers' frame (`offer-frame.png`): the bottom 240 rows and columns on each side rebuilt from
  its own straight bars (their colour across the bar sampled at the middle of the side and the bottom bar), the corner
  swept round an arc of the top corners' outer radius (110.8 px, measured on the diagonal), blended from the side bar into
  the bottom bar by the angle, the last 30 px fading into the original, so the leaves and the flower are gone. The digging's sheet (`garden-dig.png`, the
  owner's word of 2026-12-22) by `tools/sprig-garden/dig_sheet.py` from the tile, the frame's soil and the trowel: ragged
  holes in the tile's own rim with the soil as their floor, the crust cut along the blade's slit into the clod and two
  corners, its dark earth, the cracks, six crumbs, the trowel's softened silhouette, three soft blobs and a star; the script
  also writes the cells' boxes, `SprigGardenDigSheet.cs`, and gives the same bytes every time. The gems' sheet
  (`garden-gems.png`, the owner's word of 2026-12-23: the third of four cuts shown) by `tools/sprig-garden/gem_sheet.py`: the
  game's own drawing, a rounded crystal with a bevel of eight lit faces, a table of four planes and the light gathered in its
  far corner, in the kit's seven gem colours read from `DesignTokens.cs`, its tones on one OKLCH ladder; the script also writes
  the cells' boxes and the colours, `SprigGardenGemSheet.cs`, and gives the same bytes every time.
  The passage's pictures (`garden-passage-earth.jpg`, `garden-passage-edges.png`, `garden-passage.png`, the owner's word of
  2026-12-23, "a custom passage made for this mini-game", his choice "passage 1", and of three coverings the slide) by
  `tools/sprig-garden/passage_sheets.py`: the earth's face, its broken edges (the slide's two tongues, the trench's four sides), the
  clods with tufts of lawn drawn here, the heap and the welt a height field lit from the upper left over a soil in the four tones
  of the owner's tile; the stones in it grey, angular and matt, painted the same way; the sign's board and post from the bars of his wooden frame, its plank and
  flowers from his skins' plank and flowered sign, the leaves from Droplet Drop's leaf, the buried crystals from the gems, the
  trowel his own, stood upright, with its shade, and the chest his wooden sprout chest of Earth Day; the roots, the sprouts and
  the green beetle drawn here; the script also writes the cells and their anchors, `SprigGardenPassageSheet.cs`, and gives the same
  bytes every time.
- The mini-games' last chests (the owner's words of 2026-12-23: "a proper opening animation of the chest at the end"; of the drafts
  shown he took "the chest from the bar"; then "the same chest everywhere", "a little simpler in the mini-games"), by
  `tools/mini-chests/gen_chest.py` from his own pictures in this repo. The chests: Sprig's Garden's (`chest-sprout.png`) from his
  closed and open sprout chests of the Earth Day pack (`tools/earth-day/source/Extras`, 2026-12-20), Slingshot+'s, Bloom's Nectar's,
  Droplet Drop's and Ladybug Match's (`chest-purple.png`, also the chests on the way in Butterfly Catch and Flower Pop) and those two games' last, red one (`chest-red.png`) from his purple
  and red chests of Treasure Trail (`treasure-chest-medium-*.png`, `treasure-chest-grand-*.png`, 2026-12-19). Each closed picture is
  laid on its open one, both enlarged (the small sprout ones with their edges kept sharp), then cut into the front, the shut lid (the
  gem's plate hanging from it where it is the lid's), the open lid, the box behind the coins (what the coins hid filled from their
  neighbours, the box's dark inside drawn), and a light round the clasp; the coins in them are the game's own, drawn aslant from
  `currency-coin.png`; the purple chest's two side studs on the front's band are painted over, as the shut lid covers half of them.
  The rest (`chest-opening.png`), shared by every such chest: Sprig's Garden's patch of turned earth from the digging sheet's soil
  with grass drawn here, the coin's eight half-turn cells and the coin lying from the game's coin with an edge of its own colours;
  the glow, the flash, a ray, a ring, two puffs, the dusk and the coin's plain disc drawn here. The script also writes the cells'
  boxes and the chests' lines, `ChestOpeningSheet.cs`, and gives the same bytes every time.
- Bloom's Nectar (the owner's mockup and pictures of 2026-12-16, "the next mini-game, Nectar"), by
  `tools/bloom-nectar/prepare_nectar.py` (originals in `tools/bloom-nectar/source/`, the twelve ingredients from the owner's
  `blooms_nectar_ingredients.zip` in `ingredients/`, the mockup for reference only): every picture's alpha cleaned (the faint
  noise under alpha 40 cleared, only what touches the solid body kept, near-opaque made opaque); the logo, the bubble's
  bottle, the jar, the frame and the plank cut to their alpha boxes and resized with Lanczos (premultiplied); the
  ingredients kept on the owner's square canvas and resized to 256 px; the frame's 9-slice measured (its cream panel from
  61, 225, 62 and 64 px in on the left, top, right and bottom of the 1024 × 1393 cut) and the plank's recess (28, 26, 28
  and 32 px in of the 1024 × 210 cut); the background saved as an opaque JPEG at its size.
  The passage's pictures (`nectar-passage-body.jpg`, `nectar-passage-sign.png`, `nectar-passage.png`, the owner's word of
  2026-12-23, "a custom passage for each mini-game", his choice for the nectar "1", the flood) by
  `tools/bloom-nectar/passage_sheets.py`: the nectar, the sheet of it the jar throws out, its surface, foam, crown, bubbles and turning
  light, and the sign (a round of cream in a ring of honey, a berry ribbon) painted there in the hues of the owner's jar; the twelve
  ingredients far down in it are his own pictures, blurred and sunk in its colour, and so is the jar it tips out of (his
  glass empty, and the nectar in it apart, which the game cuts at its level). The script also writes the cells and their anchors,
  `BloomNectarPassageSheet.cs`, and gives the same bytes every time.
- Droplet Drop (the owner's mockup and pictures of 2026-12-16, "the last mini-game"), by
  `tools/droplet-drop/prepare_droplet.py` (originals in `tools/droplet-drop/source/`: the owner's droplet_drop_assets_v2.zip
  with the bottom plank as `plank.png`, the bubble's icon, the plainer arch background kept to swap in, the mockup for
  reference only): every picture's alpha cleaned (the faint noise under alpha 40, the logo's coloured fringe among it,
  cleared, only what touches the solid body kept, near-opaque made opaque), cut to its alpha box and resized with Lanczos
  (premultiplied) to its width (never wider than it came); the background saved as an opaque JPEG at its size.
  The passage's pictures (`droplet-passage-mist.jpg`, `droplet-passage.png`, `droplet-passage-leaf.png`, the owner's words of
  2026-12-23, "a custom passage for each mini-game", his choice for the drops "2", the misted glass) by
  `tools/droplet-drop/passage_sheets.py`: the misted glass the page's own background with its branch, leaves, pots and plank laid
  out as on the page, softened, under a fine breath and the finest dew; the beads with that garden upside down in them; the letters and
  digits wiped by a finger in the game's own strokes, the running drop, the drip, the lanes, the rim, the wet lines, the lights and
  the shade drawn here; the leaf that wipes his own at its full size (`tools/droplet-drop/source/leaf.png`), stood upright, its veins
  sharpened, wet. No reward, number or text of the page is in them: the game draws those live. The script also writes the cells, the
  letters' strokes and the leaf's edge, `DropletPassageSheet.cs`, and gives the same bytes every time.
- Ladybug Match (the owner's pictures and preview of 2026-12-18, "making the mini-game"; the plan's addendum 02,
  game 05), by `tools/ladybug-match/prepare_ladybug.py` (originals in `tools/ladybug-match/source/` as the owner's
  Ladybug_Match_Assets.zip laid them out; the owner's Ladybug_Match_Preview.html, the same 25 pictures with a trial layout,
  is not kept): every picture's alpha cleaned (the faint noise under alpha 40 cleared, only what touches the solid body
  kept, near-opaque made opaque); the cards, the logo, the leaf, the check, the runner and the bubble cut to their alpha boxes
  and resized with Lanczos (premultiplied) to their width (never wider than they came); the sixteen pictures under the cards
  kept on the owner's 256 px square canvas; the theatre saved as an opaque JPEG at its size. The two curtains (the owner's
  LM_Curtain_Demo.html of 2026-12-18, "the passage between the levels will be through the curtains", its LM_Curtain_Left.png
  and LM_Curtain_Right.png kept in `source/UI/`; the demo itself, the same pictures with a trial passage, is not kept) saved as
  opaque JPEGs at their size.
- Lucky Mushrooms (the owner's pictures and preview of 2026-12-18, Lucky_Mushrooms_Assets.zip and Lucky_Mushrooms_Preview.html;
  the plan's addendum 02, game 09), by `tools/lucky-mushrooms/prepare_lucky.py` (originals in `tools/lucky-mushrooms/source/` as
  the owner's zip had them; the preview, the same 17 pictures with a trial glade and its passage, is not kept): every picture's
  alpha cleaned (the faint noise under alpha 40 cleared, only what touches the solid body kept, near-opaque made opaque), cut
  to its alpha box and resized with Lanczos (premultiplied) to its width (never wider than it came); the cave and the two rock
  walls saved as opaque JPEGs at their size.
- Rooftop Romance (the owner's Rooftop_Romance_Full.zip of 2026-12-18, "Bloomlings · Rooftop Romance v1", a terrace for 14
  February assembled in 20 steps; the plan's Bloom Makeover, catalogue game 23), by `tools/rooftop-romance/prepare_rooftop.py`
  (originals in `tools/rooftop-romance/source/`: his README, scene.json, png/ and Rooftop_Assembly.png, his assembled scene to
  check against; the zip's two HTML demos and its start and final renders, the same pictures, are not kept): each sprite
  resized as a whole with Lanczos (premultiplied), its 3 px transparent margin kept in proportion (the layers' boxes count it),
  to at most three times the biggest box it is drawn in; the day and the night saved as opaque JPEGs at their size; each
  contact shadow baked once a sprite and radius by his README's rule (the alpha at its first layer's size times 1.5, blurred by
  the radius, at half opacity in #431321); Home's bubble drawn from his layers at step 19, cut to its alpha box and fitted to
  512 px wide. The kit's `RooftopScene.cs` is written from scene.json by the same script. The owner's pointing glove, heart
  and two chests sent the same day after the first look (`owner-hand.png`, `owner-heart.png`, `owner-chest.png`,
  `owner-grand-chest.png` in the same folder) cut to their alpha box and resized with Lanczos (premultiplied).
  The owner's finale (`finale.mp4`, his AI-made video of the heroes' date on the done terrace, 10 s at 24 frames a second with
  its sound, and `Makeover_Finale.md`, the finale's sequence, in the same folder; since his word of 2026-12-19 the take of
  988 × 2092, `c9191e66fbdbb6b9f910be5c5039414a73e6af2bb91d9dce7e9aa35c6989cacf`, replacing the first one of 432 × 912,
  `e0af727d938bb7d365d158908f56c6f41494032c7680ca0e07f1e9bc0c0e7dde`, whose blur showed): ffmpeg decodes its 241 frames, each
  resized with Lanczos to 720 px wide (720 × 1525) and saved as lossy WebP 78 (`playtest/herovideo/rooftop-finale-001.webp` to
  `-241.webp`, about 20 MB, drawn as the heroes' takes); its last frame at that size is the still with the heroes
  (`rooftop-finale-still.jpg`, JPEG 90) and a copy blurred with a Gaussian of sigma 12 px (`rooftop-finale-blur.jpg`, JPEG 88);
  its sound is copied as it came, AAC in an M4A without its metadata (`playtest/audio/rooftop-finale.m4a`, the APK's asset).
- Memory Lane's photos (the owner's word of 2026-12-24: the reconstruction events' final pictures kept in the profile), by
  `tools/event-memories/prepare_memories.py` from the last frames of his two finale videos at their own size: the photo cut to
  1 : 1.774 (`memory-<event>.jpg`, JPEG 90; Rooftop Romance's from just over the moon), its part with the heroes for the small photo
  (`-small`, 440 px wide, JPEG 88) and a small blurred copy for the background (`-blur`, 360 px wide, Gaussian 7 px, JPEG 88).
- Earth Day (the owner's Bloomlings_EarthDay_Pond_v5.zip of 2026-12-20, "Bloomlings · День Земли · Пруд с лотосом", a park
  restored in 19 steps; the second makeover event), by `tools/earth-day/prepare_earthday.py` (originals in
  `tools/earth-day/source/`: his README_RU.md and Film_RU.md, scene.json, EarthDayPark.cs as text, Art/ and Extras/ as the zip had
  them, his renders Start, Final, Steps, Sprites and Before_After, EarthDay_Kling_9x16.png, and the shovel he pasted the same day,
  `owner-shovel.png`, his WebP saved as PNG with its pixels unchanged; the zip's Preview.html, the same pictures, is not kept):
  each sprite and soft shadow texture resized as a whole with Lanczos (premultiplied), its 3 px transparent margin kept in
  proportion (the layers' boxes count it), to at most three times the biggest box it is drawn in, never larger (so most keep
  their size), the wet pond at its native 1678 × 839 (the water's loop is computed in its pixels); the three parks and the sketch
  saved as opaque JPEG 90 at their size; the four chests closed and open, Home's bubble (the planet in leaves), the magnifier and
  the shovel with the faint noise under alpha 8 cleared, cut to their alpha box and resized with Lanczos (premultiplied) to 256 px
  wide (the grand chest 320, the bubble at most 512, the magnifier and the shovel 192). His sprout pot (`Extras/currency.png`;
  the owner chose shovels) and watering can icon (`Extras/can.png`, a prop of the film) are not used. The kit's
  `EarthDayScene.cs` is written from scene.json by the same script. The pond's water (his add-on of the same day,
  `PondFlow.shader` with `PondFlow.cs` and his README, kept in `tools/water-flow/source/`) is baked by
  `tools/water-flow/bake_earthday_pond.py`: his shader's `wet()` ported to numpy (`pond_v5.py`), evaluated on the native pond
  (`Art/pond.png`, `b7fd0959f3323eb5344f6725f979cb3e5b38abeaf83465bcad33a709389436b0`) at 96 phases of its 6 s loop, each a
  light overlay (white #DBFFFF where it brightens, black where it darkens, its opacity the shader's value: exactly the shader's
  result once drawn over the pond), cropped to the pond's 1280 × 420 px from (218, 302), scaled to 720 × 236 and saved as lossy
  WebP 95 with lossless alpha (`playtest/herovideo/earthday-water-001.webp` to `-096.webp`, about 3.3 MB). The owner's finale
  (`finale.mp4`, his Kling video of Sprig in the finished park, 12 s at 24 frames a second with its sound,
  `b0410e6dd3ea8014f18998635eae872ba06d66f64d51f650aee1972d2f9724b9`, and Film_RU.md, its script): ffmpeg decodes its 289 frames,
  since the owner's word of 2026-12-21 ("keep the original size") kept at its own 1080 × 1916 and saved as lossy WebP 78 (`playtest/herovideo/earthday-finale-001.webp`
  to `-289.webp`, about 36 MB); its last frame at that size is the still (`earthday-finale-still.jpg`, JPEG 90) and a copy blurred
  with a Gaussian of sigma 12 px (`earthday-finale-blur.jpg`, JPEG 88); its sound is copied as it came, AAC in an M4A without its
  metadata (`playtest/audio/earthday-finale.m4a`, `c33f5880ee6b4982c1324d924d00614551e9d1a21ba3ba8fad0ac2bfdae821a3`).
- Treasure Trail (the owner's pack "Treasure Trail · Pirate Adventure V5 Light" of 2026-12-19: 36 PNG, his README, the brief
  TreasureTrail_Agent.md, Config/expedition.json and layout.json, art-manifest.json, Scenes.png and his motion demos), by
  `tools/treasure-trail/prepare_treasure.py` (kept in `tools/treasure-trail/source/`: his README, the brief, the configs, the
  manifest, Scenes.png, the demos' code without their embedded pictures, and the originals of the pictures changed here): every
  PNG copied byte for byte as he made it, but the four longer than 1536 px (the logo, the fog, the parchment and the shore)
  resized with Lanczos (premultiplied) to 1536 px on their longer side, and the three opaque seas saved as JPEG 90 at their size;
  `tools/treasure-trail/assets.json` records each one's source and SHA-256. His demo's own buttons and icons are not taken (his
  README: "take the shared Bloomlings resources").
- Bloom Rewards, the popup of Home's progress bar (the owner's BloomRewards_Sprites.zip of 2026-12-19 with his mockup and his
  cream card sent as a picture in the chat), by `tools/bloom-rewards/prepare_bloomrewards.py` (kept in `tools/bloom-rewards/source/`:
  his seven sprites, the card and the mockup): his nodes copied byte for byte, his opaque well saved as a JPEG 90 at its
  size, his card's near-clear specks (alpha under 8) cleared and the card cut to its box; `tools/bloom-rewards/assets.json`
  records each one's source and SHA-256. Since his word of 2026-12-21 ("bring them to this format, the cream popup and the cards as
  in the pass") his three reward cards stay in `source/`: the popups' cards are the Bloom Pass' (his gold card recoloured), and his
  well also comes in berry red and dew blue for the mini-games' stages popup, all by `tools/bloom-pass/recolour_cards.py`.
- The Bloom Pass (the owner's mockup "Bloom Pass · Sweet Hearts" and his four pictures of 2026-12-20, "we need a golden pass;
  through a bubble, the bubble opens the pass's full page"), by `tools/bloom-pass/prepare_bloompass.py` (kept in `tools/bloom-pass/source/`:
  his logo, ticket, header scene, hearts background and the mockup): the logo and the ticket cleaned of the faint specks round them
  and cut to their boxes, the scene and the background saved as JPEG 88 at their sizes; `tools/bloom-pass/assets.json` records each
  one's source and SHA-256.
- Garden Race (the owner's GardenRace_Unity_Assets.zip of 2026-12-20: his README_RU.md, Docs/Sprites.json, the demo
  GardenRace.html, the preview and the concept, 31 PNG), by `tools/garden-race/prepare_gardenrace.py` (all of it kept in
  `tools/garden-race/source/`): his sprites copied byte for byte, his logo fitted to 1024 px and his Home icon to 640 px, his three
  opaque scene parts saved as JPEG 88 at their sizes; `tools/garden-race/assets.json` records each one's source and SHA-256.
- Balloon Battle (the owner's BalloonBattle_Assets.zip and mockup of 2026-12-21: five balloons, three chests, two clouds, the
  title plank and two backgrounds), by `tools/balloon-battle/prepare_balloonbattle.py` (all of it kept in
  `tools/balloon-battle/source/`): the balloons cut to one shared box, the chests, clouds and plank to their alpha boxes, the
  backgrounds saved as JPEG 90 at their sizes; `tools/balloon-battle/assets.json` records each one's source and SHA-256.
- Butterfly Catch (the owner's Butterfly_Catch.zip of 2026-12-19, his demo V2 with its README, shapes.json and pictures; the plan's
  addendum 02, game 16 B, the shaped nets; with his brief Butterfly_Catch_A_Plus.md, the flight A+), by
  `tools/butterfly-catch/prepare_butterfly.py` (kept in `tools/butterfly-catch/source/`: his README, shapes.json, the brief,
  night.png and the demo's code without its embedded pictures, `preview-code.html`; the zip's pictures are the ones below): every
  PNG copied byte for byte as he made them (the butterflies' wings already cut in two at the body's hinge, the bees' bodies and
  wing apart), the night saved as a JPEG 90 at its size; `tools/butterfly-catch/assets.json` records each one's source and
  SHA-256. His ten net pictures (`nets/<shape>.png` and `<shape>_tool.png` of the circle, oval, triangle, square and diamond)
  are kept as his source in `tools/butterfly-catch/source/nets/`, not shipped: since his word of 2026-12-19 ("why is the first
  net at a slant? remove it; many nets of different shapes, our own interpretation") the game draws its own twelve nets
  (`ButterflyNetArt` in the kit); only his handle (`butterfly-net-handle.png`) stays here, the tray's nets standing on it.
- Butterfly Catch's and Flower Pop's own chests (his `ui/chest.png` and crowned `ui/final.png`, `art/chest.png` and crowned
  `art/royal.png`) are not shipped since 2026-12-23: their bars show the chests the game opens (`ChestOpening` in the kit), and
  the crowned one may come back once he sends it open; the only copies are `tools/butterfly-catch/source/butterfly-chest.png`,
  `butterfly-final.png` and `tools/flower-pop/source/chest.png`, `royal.png`.
- Flower Pop (the owner's Flower_Pop.zip of 2026-12-19, "Bloomlings · Flower Pop · Японский пруд", with his Flower_Pop.md,
  configs, logic.js, compose.js, test.js and his Flower_Pop.html demo), by `tools/flower-pop/prepare_flowerpop.py` (kept in
  `tools/flower-pop/source/`: his README, configs, scripts, parts sheet, the stage boards and his parts and ready flowers the game
  does not ship): his PNG copied byte for byte, his pond saved as a JPEG 90 at its size, his home.png as Home's bubble; his back
  and info are kept, not shipped (his word of 2026-12-19: "use our navigation buttons from the game"); the eight flowers composed
  from his blade, slim blade, shine and core exactly as his compose.js does (`flowerpop-flower-<letter>.png`, 512 × 512, the
  number drawn by the game); `tools/flower-pop/assets.json` records each one's source and SHA-256.
- The sack of acorns (the owner's picture of 2026-12-15, "use this instead of the stack of acorns"), by
  `tools/slingshot-skins/prepare_sack.py`: its black backdrop glows in the object's own colours, so a segmentation model
  cut it out (rembg 2.0.x's isnet-general-use, a tool only; its mask kept as `tools/slingshot-skins/source/scene/acorn-sack.mask.png`),
  the mask's holes filled; the two glowing leaves beside it left out (they came out in tatters); cut to its alpha box
  (117, 113)–(973, 938) and resized with Lanczos (premultiplied) to 512 px wide.
- The passage between Slingshot+'s tables (`slingshot-passage-*.png`, the owner's word of 2026-12-23, "a custom passage for each
  mini-game", his choice of three "slingshot 3", the target), by `tools/slingshot-skins/passage_sheets.py`: the target, its middle board's two sides,
  the pieces it breaks into, the rope, the grass, the leaves, the splinters, the lights and the dust are painted there from nothing
  (height fields lit from the upper left in the hues of the game's wood, the grass in the lawn's), no source picture; no reward, number or
  table is in them. The script also writes the cells, `SlingshotPassageSheet.cs`, and gives the same bytes every time.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `slingshot-background.jpg` | a wide spring meadow under a clear sky, a snowy house, a windmill and blossoming trees small on the horizon (the owner's picture of 2026-12-22, sent in the chat: "try it as the slingshot's background"; the spring fairs of 2026-12-14 before it stay in the sources) | `background-spring-meadow.png` 802 × 1961 `5bc89eee10c8b590342649695a9bf26d7d79800792a6f2c59bbde02a3ac79bc1` | 802 × 2161 JPEG (200 rows of its own plain sky added over it) | `86d7922a520f07567710e166f547d7f2fd409af59fe5ca7c3c8702b82b1908ea` |
| `slingshot-table-yellow.png` | a wooden table, a yellow gingham cloth hanging under its top | `table-yellow-gingham.png` 1122 × 1402 `806b48dd7277c4f7ea1b1a05d7376a53f2ce9354794ec0aeaa4dd8fdf1dbe1b6` | 1190 × 539 | `469edb9be0bd72d283615558a5ac32aa0c95207edac9c9b257234e45f1986a30` |
| `slingshot-table-red.png` | a red gingham cloth over the whole table | `table-red-gingham.png` 1122 × 1402 `7830731ddf733e43ef9dfb808d312d5933aa131d5e1edbc0560128c410480789` | 1190 × 539 | `df4b83e5f06dcf870a722c1d34f48bc1e567c2f8e2bf46f8a42c7fcb661a8cbb` |
| `slingshot-table-pink.png` | a pink polka-dot cloth over the front of a plank top, a rail between the legs | `table-pink-dots.png` 1122 × 1402 `88608d61db8cf17890339edad080d5711efb0f0c32cacf34fb42242e798da150` | 1190 × 539 | `e5e94e93c48caef93a8e9b51bcf73e1464fd26cbfbf6c24a616e773613704443` |
| `slingshot-table-blue.png` | a blue and white striped cloth with a scalloped hem | `table-blue-stripes.png` 1122 × 1402 `51c2a992e950031226e0d81daa157ae5d40444b2f53703340108fb85aa17d425` | 1190 × 539 | `c57a12195a9b846ff6c04a72db8b28144cf30bee71eeb2c6bac4647bdd7acef2` |
| `slingshot-logo.png` | "Twig's Slingshot" on a wooden sign with a slingshot, an acorn, leaves and white flowers | `slingshot-logo.png` 2172 × 724 `8398077c2f57c31c33c54e4e4661223f72b17400049aeac290744bc4fc4bcb9f` | 768 × 317 | `80b4969b216f7946a6595c7d496fae1e11ec6b4b9b46d9c287edff924e0c00cd` |
| `garden-background.jpg` | Sprig's Garden: a garden with a shed, a sack, a watering can and a market stall over a big lawn under a blue sky | `background.png` 896 × 1755 `976956a03d6ede7cab23e92d3b5b08ce42a40405a1eac99ed80587f9fc535ca8` | 896 × 1755 JPEG | `dda4328fe45985e3962495659ccff907e5c45e2616b7420acee87c2d8b88a5e1` |
| `garden-logo.png` | "Sprig's Garden" on a wooden sign with leaves, daisies and a trowel | `logo.png` 1448 × 1086 `72f6b62bdcaa6602d4aef660007ab1ddc8d0b7f9231c4d13863e491c034d5673` | 768 × 336 | `ec87c81b8ff96d0ea534f5bb48aaafe1e7962bc9e2073ec5200f74a17460a5a8` |
| `garden-frame.png` | a wooden frame with nailed corner blocks round a soil bed (the board, a 9-slice) | `frame.png` 1310 × 1200 `571bd9ade2c1975a5061a94cce7f4cbe7d9ce8dfbc6775fc077f0a9a08c56ce8` | 1024 × 974 | `dfb5bae1c59619e95909bdc0d666f58a81e73373d3a029356c7cc190b311b64c` |
| `garden-tile.png` | a rounded soil tile with pebbles (a bed) | `tile.png` 1254 × 1254 `959898808e59b9083af1e33ffd0fd4e4497172f0494c08a8e7d6ac5469788c87` | 256 × 253 | `56cad524e696cb34e989446563f929b523378ac474c28f7de1d96e3f8226bd98` |
| `bubble-garden.png` | a wooden garden bed with a sprout and a trowel in its soil (Home's bubble) | `icon.png` 1312 × 1199 `0230185e7a7acfe75a7d0c49f705db909702e75cbbf2663b981a44c1f5e90136` | 512 × 406 | `ed0713f6943619e612c30ab70262334626b06442361d83a3bac986463ab00e26` |
| `garden-shovel.png` | a trowel with a blue blade and an orange handle (the shovel's icon, sent after the others) | `shovel.png` 1254 × 1254 (the owner's WebP, saved as PNG) `9f2880ec573dd420c1feaaae43f12be49d54acfda57b615f7d94437bd183992c` | 384 × 385 | `81d232437e9d5171dff49f4232c0525770d7cc1910e7f960f194f349318158be` |
| `garden-card.png` | the offers' orange frame without the leaves and the flower at its bottom corners (the garden's cards; the owner's word of 2026-12-15, "remove the little flower from the plate"): its bottom corners rebuilt from the frame's own bars | `offer-frame.png` 1093 × 1356 (the owner's picture of 2026-12-12, in this folder) `7e5fe1db0bde3f5cd6b904977125b73afd3c1705ec56bd1d23d9d7c9e334bb18` | 1093 × 1356 | `308c3c3ea45c8d93561efafa6f0df3087f36a91e592ae22e094322699c8969dd` |
| `garden-dig.png` | the digging's sheet (the owner's word of 2026-12-22, "a small animation of digging the bed with the trowel"): three pits with the tile's own rim, the cracks, the piece the blade lifts lying and in the air with its dark earth, the two corners left, the trowel's shadow, a shadow, a light, a puff, six crumbs and a glint, cut and shaded by `tools/sprig-garden/dig_sheet.py`, its cells in the kit's `SprigGardenDigSheet` | `garden-tile.png` 256 × 253 `56cad524e696cb34e989446563f929b523378ac474c28f7de1d96e3f8226bd98`, `garden-frame.png` 1024 × 974 `dfb5bae1c59619e95909bdc0d666f58a81e73373d3a029356c7cc190b311b64c` and `garden-shovel.png` 384 × 385 `81d232437e9d5171dff49f4232c0525770d7cc1910e7f960f194f349318158be` (in this folder) | 1320 × 626 | `07957e62886c5304107e8ce4908b763dbd84a6516986155fa6ab6f5a6f408ea6` |
| `garden-gems.png` | the gems of the seven shapes as clear crystals (the owner's word of 2026-12-23, "more elegant, like crystals", then "we add the 3rd"), one a tetromino in the order I, O, T, L, J, S, Z, its cells in the kit's `SprigGardenGemSheet` | drawn here by `tools/sprig-garden/gem_sheet.py`, no source picture | 1288 × 184 | `baeb2a5d1f7e6c487c72261dd76d30f2a77259d4acbb1a9662341d1e27e13c30` |
| `chest-sprout.png` | the sprout chest in its parts (the owner's words of 2026-12-23, "a proper opening animation of the chest at the end", "the chest from the bar"): the front with its clasp, the shut lid, the open lid, the box behind the coins, the coins and the light round the clasp, cut by `tools/mini-chests/gen_chest.py`, its cells in the kit's `ChestSproutSheet` | `tools/earth-day/source/Extras/sprout_closed.png` `d0f35c8fe0e18c6fa6539f9f4929c98c05167e20a367fa295de8f061acc4bd22`, `sprout_open.png` `a32301b79bdcfde35c037395260fa35c2208de15aa3f9f5a0a9e1fa78d60aed3`, `Icons/currency-coin.png` `691f93cbb3571bd711da7fcc8d5c21cce9e7b5a4bb3fe6184af84ce42d97d843` | 1510 × 989 | `b005e3fae4be9d3101518036cbfd10fc8550158b43376938ad23eae145f17f2e` |
| `chest-purple.png` | the purple chest in its parts (his word of that day, "the same chest everywhere"), the gem's plate hanging from its lid, cut by the same script, its cells in `ChestPurpleSheet` | `treasure-chest-medium-closed.png` `9d4d48759dbc98aff7521f274df62a092612b3bb90378967d0088ac98df12e8d`, `treasure-chest-medium-open.png` `0a6fe2e81a4d98c78c95f49f1b9140ce3fa6f5068a6e3fe30c31dcc6a2d9fed0`, `Icons/currency-coin.png` `691f93cbb3571bd711da7fcc8d5c21cce9e7b5a4bb3fe6184af84ce42d97d843` | 1510 × 762 | `3e8ac3c2c06cc000b0269b20bdb02df27e8b64d46ec443bf6b5eee8a9a90a99c` |
| `chest-red.png` | the red chest in its parts, for the games that end in a red chest, cut by the same script, its cells in `ChestRedSheet` | `treasure-chest-grand-closed.png` `bfdd6d14a07ff56450d89343b2e4bd7598aad490a3ac2c94f18114439b948e85`, `treasure-chest-grand-open.png` `07d22aa94ba77497a75d7cbcea70b27d3af90226ace7914b46fa5d4d55017e3e`, `Icons/currency-coin.png` `691f93cbb3571bd711da7fcc8d5c21cce9e7b5a4bb3fe6184af84ce42d97d843` | 1510 × 919 | `2813137ce6a6dad72bfad09d0734ede4cccad2284afd5ea29d31126f2fd94928` |
| `chest-opening.png` | what every mini-game's last chest opens with (the same words): the garden's patch of turned earth, the coin through half a turn and lying, its plain disc, the glow, the flash, a ray, a ring, two puffs and the dusk, made by the same script, its cells in the kit's `ChestOpeningSheet` | `garden-dig.png` `07957e62886c5304107e8ce4908b763dbd84a6516986155fa6ab6f5a6f408ea6`, `garden-tile.png` `56cad524e696cb34e989446563f929b523378ac474c28f7de1d96e3f8226bd98`, `Icons/currency-coin.png` `691f93cbb3571bd711da7fcc8d5c21cce9e7b5a4bb3fe6184af84ce42d97d843`; the grass and the lights drawn here | 1160 × 724 | `3c919366fea64f75eae7c80b8fa5006d11c537bb4e8d1d991275237d4fca90a4` |
| `garden-passage-earth.jpg` | the face of the earth that covers the page between two gardens (the owner's word of 2026-12-23, "passage 1"): stones, two roots and buried crystals in his tile's soil, by `tools/sprig-garden/passage_sheets.py` | `tile.png` 1254 × 1254 `959898808e59b9083af1e33ffd0fd4e4497172f0494c08a8e7d6ac5469788c87` and `garden-gems.png` 1288 × 184 `baeb2a5d1f7e6c487c72261dd76d30f2a77259d4acbb1a9662341d1e27e13c30` (in this folder) | 1080 × 2340 JPEG | `f1e29cb834ef09b81a1da6afbe9ce5de2476ecad507458385c518318d2a896d6` |
| `garden-passage-edges.png` | the earth's broken edges, at 3/4 of their size on the page: the two ragged tongues of the slide that covers the page and the four sides of the trench dug in it, by the same script | `tile.png` 1254 × 1254 `959898808e59b9083af1e33ffd0fd4e4497172f0494c08a8e7d6ac5469788c87` | 2030 × 1553 | `305775f9527315be252a7a00840a036b33b9e71f5927469a5128ce3d8659598e` |
| `garden-passage.png` | the passage's sheet, its cells in the kit's `SprigGardenPassageSheet`: five clods, the heap, the welt round the blade, the trowel upright and its shade, the sign's board, plank and post, its two flowers, two sprouts, the green beetle and its leg, the chest and a puff, by the same script | `tile.png` 1254 × 1254 `959898808e59b9083af1e33ffd0fd4e4497172f0494c08a8e7d6ac5469788c87`, `shovel.png` 1254 × 1254 `9f2880ec573dd420c1feaaae43f12be49d54acfda57b615f7d94437bd183992c`, `garden-frame.png` 1024 × 974 `dfb5bae1c59619e95909bdc0d666f58a81e73373d3a029356c7cc190b311b64c`, `ui9-plank.png` 1680 × 477 `981dfd118c7478103adf789064fa068502d38b4d9cf2e2e70726c083872e6641`, `ui9-sign-flowers.png` 1061 × 255 `53e11d24de4a7e31b8615df66dbf2051d4fee9a63bff3ce906d00bef1e1fc1c0`, `droplet-leaf.png` 256 × 180 `dfb65c965131493eaeb0a99e0a714b5d5dbe4fd3e93c309025d01cf6590a6bed` (in this folder) and `tools/earth-day/source/Extras/sprout_closed.png` 374 × 283 `d0f35c8fe0e18c6fa6539f9f4929c98c05167e20a367fa295de8f061acc4bd22` | 1240 × 1560 | `802f1d564263f617fd96514f7b7312b337ccb7dcae64cc6fbf84f16f4ef50364` |
| `nectar-background.jpg` | Bloom's Nectar: a market garden: a blossoming tree, an awning with bunting and a lantern, a windmill on the hills, honey, berries, a lemon and lavender over a stone floor | `background.png` 941 × 1672 `835c4adc70abb5dce08ac6566ccbc998c799af82b5bf94f6e34c0acd2fbb843f` | 941 × 1672 JPEG | `1d473069c2e1b38eb5a5dd5c883ecd5fd74649b84a11c41800bfdf4e96f6c7ba` |
| `nectar-logo.png` | Bloom's Nectar: "Bloom's Nectar" on a wooden sign with a hibiscus, leaves and a bottle of pink nectar | `logo.png` 839 × 327 `105040af82c638989c72e4f2defd771f6299351bb01fcbaedb1702c5b2f45ce2` | 768 × 298 | `3698ebd37d52583ab8e5aee57b06ff331d068843e6c9f991fe24dd065ca6c1fc` |
| `nectar-jar.png` | Bloom's Nectar: a round glass jar of pink sparkling nectar (over the board) | `jar.png` 1254 × 1254 `04ceddadb539786411b22a25afca3c1e9706371dc65cc70668e20695cc4bf59d` | 512 × 515 | `caf8aceb96ff6731430b3406faf62f24740d354ce6160fd78321131023f9f374` |
| `nectar-frame.png` | Bloom's Nectar: a wooden frame with leaves over its top bar and two knobs round a cream panel (the board, a 9-slice) | `frame.png` 1086 × 1448 `16868546515fb69d13606c5425eefc342d9117cb71c890c05c2262a3599b467d` | 1024 × 1393 | `f709997fd1ee29d0c1f169df9034ceada46867be879fe05faffcda6566849e5c` |
| `nectar-tray.png` | Bloom's Nectar: a rounded wooden plank with a lighter rim (the ingredients' tray, a 9-slice by its ends) | `tray.png` 2172 × 724 `0aa21edcdf66249bc947439d59ca3cc5990af896c03034ac9cc831caa2b99763` | 1024 × 210 | `3dffd4085db736b34ce22b60e37c8eac575434134773df121661854f34c61741` |
| `bubble-nectar.png` | Bloom's Nectar: a corked round bottle of pink sparkling nectar with a hibiscus and leaves (Home's bubble, the drops' icon) | `icon.png` 520 × 464 `3ab33964a47466a0223012e1cc25cd0485777661a54d2d348fa20478aa043c27` | 512 × 455 | `1909e75a81bba32433ced887c3834d84edaba64737dbe75db25a017778efb695` |
| `nectar-ingredient-hibiscus.png` | Bloom's Nectar: a pink hibiscus with leaves (an ingredient) | `ingredients/hibiscus.png` 512 × 512 `fe4c0e46c3946680c75bf71578e4e50af5d7040c54471ffb9442ed29fa70d1e5` | 256 × 256 | `7eada4fb88a5c0689b4c71aaad7511bb5f2c5fdd9796d536723c286888683972` |
| `nectar-ingredient-blueberries.png` | Bloom's Nectar: three blueberries with leaves (an ingredient) | `ingredients/blueberries.png` 512 × 512 `84fb15251062980142cc22032885bc3aa7a44dec8f8a81fd484147ce428a470c` | 256 × 256 | `b6aaf00c8f0ba09b17a81b3e1e16692168ec1648f338124552dfcdc37df209e8` |
| `nectar-ingredient-lemon.png` | Bloom's Nectar: a half lemon with leaves (an ingredient) | `ingredients/lemon.png` 512 × 512 `63032c3c582e75efa225d0e82163e03713f25267e8452c1c5e0f018c93abf813` | 256 × 256 | `377bd070c28f173b7e0d07ee1cde6b05ebc1dab456c607257e108697ab5518d8` |
| `nectar-ingredient-honeycomb.png` | Bloom's Nectar: a honeycomb dripping honey (an ingredient) | `ingredients/honeycomb.png` 512 × 512 `34cffa8fb4f670707fc02bc6ee0ecbec6be835ffd75aac8021a933c400504a81` | 256 × 256 | `7b99bf8b246b55c294fc46959ea23e2253ab626d6ffc27b31782373b3671f171` |
| `nectar-ingredient-mint.png` | Bloom's Nectar: a sprig of mint (an ingredient) | `ingredients/mint.png` 512 × 512 `8009660778ec32ddbf5aa01020c2b0568e37658d5fb11947ce53d8a6e8b02a6d` | 256 × 256 | `6a5c4dce4a3610053b2304af57c8e52838d618f1994f7231655cbbc8d4d34527` |
| `nectar-ingredient-raspberry.png` | Bloom's Nectar: a raspberry with leaves (an ingredient) | `ingredients/raspberry.png` 512 × 512 `4e36a28da22b0cea6bf0c96100573c80875d7180ad818364c96e5121e55f2870` | 256 × 256 | `e523f84d79d59df383f0e10e36384b86c8f9379080b6b6d8810e635d3e2b6982` |
| `nectar-ingredient-lavender.png` | Bloom's Nectar: a sprig of lavender (an ingredient) | `ingredients/lavender.png` 512 × 512 `f25d73b75eae9ac2649cd281175360eb52c0995928c8873286c7991e6eba0ed0` | 256 × 256 | `9da19f58a7d11ba9ff51d66c0046f47861df35f673ea97d1b1aa46e7a20822b8` |
| `nectar-ingredient-daisy.png` | Bloom's Nectar: a daisy with leaves (an ingredient) | `ingredients/daisy.png` 512 × 512 `eb2b9fa9cd066ab21197c49f14c907a719c07ddb4481cb3f6a0d146a1d8634ec` | 256 × 256 | `1ecc314b113e2084442a58b2156b1ee96956986550c5375d2e73aa09dd687926` |
| `nectar-ingredient-coconut.png` | Bloom's Nectar: a split coconut with a piece (an ingredient) | `ingredients/coconut.png` 512 × 512 `153f4a8687a5f66be472ebfcf0b455f2cd90a441b470a5784f56f2ad634f715a` | 256 × 256 | `cc5c577ce34663d9ceb74987d4240b122eb2e565c65507998d392c514f918456` |
| `nectar-ingredient-ginger.png` | Bloom's Nectar: a ginger root with a slice (an ingredient) | `ingredients/ginger.png` 512 × 512 `1ff7ff660b66061a45eabf4b29686a5e6aa1d54d0f7c226a308b266ee725cda2` | 256 × 256 | `a2d67497e7050a0d14d728e3832ed6284a3ade69b1ed09b4a500d21274ed636d` |
| `nectar-ingredient-pomegranate.png` | Bloom's Nectar: an open pomegranate (an ingredient) | `ingredients/pomegranate.png` 512 × 512 `0a8f04eec481cf20fff040030d942c17ef7920ac90a6eec5ebeffa8020c55c51` | 256 × 256 | `cfc231dc3fdf96c80231f4b80fc872dd058d789bf9a3cc872f1fb21297b29846` |
| `nectar-ingredient-vanilla.png` | Bloom's Nectar: a vanilla flower on its pods (an ingredient) | `ingredients/vanilla.png` 512 × 512 `6bc36d81611e542307eb1c74be0f1668f33c92ad96a57ae44fb35e62845b810b` | 256 × 256 | `045969390c47ff9c6a16e766b2dc73b0faf851e0ae60e27df8094ac61d6aec5b` |
| `nectar-passage-body.jpg` | the nectar under its surface in the passage between two recipes (the owner's word of 2026-12-23, "1"), at half its size, its first row the surface, by `tools/bloom-nectar/passage_sheets.py` | none: painted by the script | 600 × 880 JPEG | `b3cd06cc52939e8be9dd5fd7908281ee26c7388ea3398b8f611318ae309ccb2e` |
| `nectar-passage-sign.png` | the sign that floats in it: a round of cream with a faint honeycomb in a ring of honey that drips, and the berry ribbon in three pieces, by the same script | none: painted by the script | 1100 × 976 | `4c09461c24e10a575dc20c9810954611b83a045817ace09b19fdc55f60b3a15a` |
| `nectar-passage.png` | the passage's sheet, its cells in the kit's `BloomNectarPassageSheet`: the sheet of nectar the tipped jar throws out, laid flat, its front in ten moments (tongues that pinch off into drops) and its top in four (a thread that snaps, its edge torn), that jar empty, its nectar and that nectar's top, the crown where it lands, the surface's top, edge, foam and net of light, a ray, a plume of air, a bubble, three drops, the open arcs of light that turn as it runs out, and the twelve ingredients far down in it, by the same script | `nectar-jar.png` 512 × 515 `caf8aceb96ff6731430b3406faf62f24740d354ce6160fd78321131023f9f374`, `nectar-ingredient-hibiscus.png` 256 × 256 `7eada4fb88a5c0689b4c71aaad7511bb5f2c5fdd9796d536723c286888683972`, `nectar-ingredient-blueberries.png` 256 × 256 `b6aaf00c8f0ba09b17a81b3e1e16692168ec1648f338124552dfcdc37df209e8`, `nectar-ingredient-lemon.png` 256 × 256 `377bd070c28f173b7e0d07ee1cde6b05ebc1dab456c607257e108697ab5518d8`, `nectar-ingredient-honeycomb.png` 256 × 256 `7b99bf8b246b55c294fc46959ea23e2253ab626d6ffc27b31782373b3671f171`, `nectar-ingredient-mint.png` 256 × 256 `6a5c4dce4a3610053b2304af57c8e52838d618f1994f7231655cbbc8d4d34527`, `nectar-ingredient-raspberry.png` 256 × 256 `e523f84d79d59df383f0e10e36384b86c8f9379080b6b6d8810e635d3e2b6982`, `nectar-ingredient-lavender.png` 256 × 256 `9da19f58a7d11ba9ff51d66c0046f47861df35f673ea97d1b1aa46e7a20822b8`, `nectar-ingredient-daisy.png` 256 × 256 `1ecc314b113e2084442a58b2156b1ee96956986550c5375d2e73aa09dd687926`, `nectar-ingredient-coconut.png` 256 × 256 `cc5c577ce34663d9ceb74987d4240b122eb2e565c65507998d392c514f918456`, `nectar-ingredient-ginger.png` 256 × 256 `a2d67497e7050a0d14d728e3832ed6284a3ade69b1ed09b4a500d21274ed636d`, `nectar-ingredient-pomegranate.png` 256 × 256 `cfc231dc3fdf96c80231f4b80fc872dd058d789bf9a3cc872f1fb21297b29846`, `nectar-ingredient-vanilla.png` 256 × 256 `045969390c47ff9c6a16e766b2dc73b0faf851e0ae60e27df8094ac61d6aec5b` (in this folder) | 1024 × 2342 | `eeabb2c23a259cc3866cfa132b34b2e7b5343a53aa10e3fcb015a510adda3449` |
| `droplet-background.jpg` | Droplet Drop: a greenhouse with an arched window, a lantern, a pink flower branch, a fountain and potted plants over a stone floor (from the owner's droplet_drop_assets_v2.zip; the plainer arch over a terrace kept as `tools/droplet-drop/source/background-arch.png`) | `background.png` 1440 × 2559 `33d5fe10635feab563bc092cace160ea8499e000032d82efd2ba9363bbe084a2` | 1440 × 2559 JPEG | `2e749f2b5cf4e3ade19f1a5ec46274bf4b8e70f584cab9cd096edae1e02567eb` |
| `droplet-logo.png` | Droplet Drop: "Droplet Drop" on a wooden sign with leaves, dewdrops, daisies and a drop | `logo.png` 2001 × 724 `79f5908d99a245c48f92b5b60b636d7554eb3cdcc1d239d771a501d498c2aa9d` | 768 × 325 | `fee1a2b316ff156025348e712830a703530e3825ee4d2a289df68cc2c5dd16d4` |
| `droplet-branch.png` | Droplet Drop: a branch tied with rope and leaves at both ends (the drops hang from it) | `branch.png` 990 × 194 `ec70c9f45a9e7133dc3a93d66394c10f75bf524b30ba0fe258e906331b05dd68` | 977 × 184 | `0deafddf190b7c3287407d26547c8a12910850eeefd4aa1680dfb64aa9de2cde` |
| `droplet-drop.png` | Droplet Drop: a glossy blue drop (hanging, falling, the drops' icon) | `droplet.png` 744 × 998 `c84a81c879f777502cc92a6c484126820a2db9d5fd4c0173be4bfdf8f368c550` | 256 × 346 | `7b320498e9ef61ee834f58d446fdb5c5e77508ae475c3a91cfb1ff3e8d113807` |
| `droplet-leaf.png` | Droplet Drop: a glossy green leaf (a peg) | `leaf.png` 876 × 622 `d517f31b687e786be2b9d3ff33671545b322e8daefed67adb3f5935c447a7324` | 256 × 180 | `dfb65c965131493eaeb0a99e0a714b5d5dbe4fd3e93c309025d01cf6590a6bed` |
| `droplet-pot.png` | Droplet Drop: an empty orange clay pot (the pots of points) | `pot.png` 1018 × 1032 `d5c89706ce430d9a561b9f106a16fb91b02f72f676308e99b2d48be8b183d3ae` | 384 × 389 | `a3a0839a997003994a5595d066ef18614e014a772f06dea1ae63aaee327b9d55` |
| `droplet-plank.png` | Droplet Drop: a wooden plank with two knobs (the pots' shelf, the zip's bottom_plank.png) | `plank.png` 2127 × 204 `34a7ab71af668358c815f97b96f967913f3a90ba565486b46f4107715582492a` | 1024 × 90 | `ae8bf87132ffcd0ca14a6fc6f2422fe79a460ff0e17d3fc62dc2e8e12e1b250c` |
| `droplet-passage-mist.jpg` | Droplet Drop's passage between milestones (the owner's word of 2026-12-23): the misted glass that covers the page, the garden's own colours soft through a fine breath, by `tools/droplet-drop/passage_sheets.py` | `droplet-background.jpg` 1440 × 2559 `2e749f2b5cf4e3ade19f1a5ec46274bf4b8e70f584cab9cd096edae1e02567eb`, `droplet-branch.png` 977 × 184 `0deafddf190b7c3287407d26547c8a12910850eeefd4aa1680dfb64aa9de2cde`, `droplet-leaf.png` 256 × 180 `dfb65c965131493eaeb0a99e0a714b5d5dbe4fd3e93c309025d01cf6590a6bed`, `droplet-pot.png` 384 × 389 `a3a0839a997003994a5595d066ef18614e014a772f06dea1ae63aaee327b9d55`, `droplet-plank.png` 1024 × 90 `ae8bf87132ffcd0ca14a6fc6f2422fe79a460ff0e17d3fc62dc2e8e12e1b250c` (in this folder) | 1080 × 1920 JPEG | `e323f7d2120411195f01cbaf0d40b807400aad2e81531d1b9429bec96a1efc9e` |
| `droplet-passage.png` | the passage's sheet, its cells in the kit's `DropletPassageSheet`: the letters S t a g e and the ten digits wiped by a wet finger, beads with the garden in them, the water's rim, the leaf's wet lines and its shade, a soft light, a ring and a glint, by the same script | the same five pictures (the beads' garden); the rest drawn here | 1024 × 1444 | `d3786366726a92b90261fb30a7c2dc4dd23f821342c20fb48597ef2cfbea52d1` |
| `droplet-passage-leaf.png` | the big wet leaf that wipes the glass, stood on its stem, its veins sharpened, by the same script | `leaf.png` 876 × 622 `d517f31b687e786be2b9d3ff33671545b322e8daefed67adb3f5935c447a7324` | 594 × 949 | `026c070d3ae5c0d9825087163b45aa82f469eb217c68c3f1daa10e927713047a` |
| `bubble-droplet.png` | Droplet Drop: a blue drop over a clay pot of soil with a sprout on it (Home's bubble) | `icon.png` 1145 × 1374 `36424839eb7383f92c1bd60f5fcd903362ebb7f143d07c0c8896c36af9204fce` | 512 × 726 | `8e162b14d40c9b8e79d4d84d783515eb56154c274598b62f90e9cef747c0c3ff` |
| `ladybug-background.jpg` | Ladybug Match: a theatre stage, a purple backdrop between red curtains with gold tassels and hanging stars, a footlit stage floor (the page's backdrop) | `Theatre.png` 1080 × 2340 `7bb7014153d0e032bd484c5a2b9db85f3ac9dfae3b97cdfe3d76d83f249b5fcc` | 1080 × 2340 JPEG | `e5e6cf808b782ba7313056c1f521417bea1eba49b32f4af3701576957f888c15` |
| `ladybug-logo.png` | Ladybug Match: "Ladybug Match" in orange letters with a ladybug on the "M" | `UI/Logo.png` 1280 × 536 `19e62d0a985467d4ede40e4277b0e25c18a7cdf5fdc9d427193c647e68c5d06f` | 768 × 310 | `83e4c4e219a19c085042e6a384ebf2e34e38146144eb3bc699dedf11a56c6581` |
| `ladybug-card-back.png` | Ladybug Match: a card's back, a glossy green leaf on a rounded green tile | `Cards/Back.png` 512 × 512 `6ee37accf05a8335df30894cbd931c65097600c51341a220007e49801cd6257d` | 384 × 383 | `ed7bdd2a1bfdf550692d7f7de9ebd00b7795633381c0600abbf7eb8d5e242fad` |
| `ladybug-card-front.png` | Ladybug Match: a card's face, a cream rounded tile | `Cards/Front.png` 512 × 512 `ae48860a2feabd093d3fac714ddb5100f86347b1129bf1b5e54c175412e07b4b` | 384 × 385 | `684dee0f6f7bf2212c703356188da95162896c4db24f90959a5048336ca0159e` |
| `ladybug-card-gold.png` | Ladybug Match: the golden pair's face, a gold rounded tile | `Cards/Gold.png` 512 × 512 `e3674dde451b9f6aa1e7760fdd4bc6b6062a8371ba7b078dd0d3b6c1d3accf5d` | 384 × 385 | `00abe4c9975a06b47e4b8a6639aa9f6d1ef379e55cac6b4245974f54c20010a9` |
| `ladybug-leaf.png` | Ladybug Match: a glossy green leaf (the game's leaves) | `UI/Leaf.png` 512 × 512 `76f303fceddc3a4a1dfa1f86a4d67c054ba7d5e8043e2f5d6a38350f9ba81b3a` | 384 × 405 | `37ce3fb350268b886eeebc4c098fb7d6b7f4c82453b821d46f903a2769e611e6` |
| `ladybug-check.png` | Ladybug Match: a green round check (a found pair) | `UI/Check.png` 256 × 256 `fb55a0afe9e866065723a3a909dac104fbf613f9ba6a65c705dc7b79472d011d` | 192 × 194 | `87af66c924f6517f7a6cfcc12e5e5ff24c2f560cddb082a41a040050bfc59b95` |
| `ladybug-runner.png` | Ladybug Match: a running ladybug (on the closed curtains between stages) | `UI/Runner.png` 432 × 400 `387ed35aee4a436c34dc6a0b63b812ae340c129f0f0a1ce44ee4062acaa725c5` | 320 × 280 | `c888d8c6bda01b4f35235a267fd675a3dee71162b55b14f71b9ab4fe934bbebe` |
| `ladybug-curtain-left.jpg` | Ladybug Match: the left stage curtain, red velvet folds with a gold trim along its inner edge (closing over the page between stages) | `UI/LM_Curtain_Left.png` 542 × 2340 `ca6c5601f8ac1dfc3136a9ff758bb1a6d3367ff1cfb814d17f3027b149fa1577` | 542 × 2340 JPEG | `4aa4a860763cdfafd19c9566ac257fa06bc707a01f2f7e179ce54884565cae35` |
| `ladybug-curtain-right.jpg` | Ladybug Match: the right stage curtain, its twin with the gold trim on its left edge | `UI/LM_Curtain_Right.png` 542 × 2340 `120943da4cb62363470b4ac4fa8d73fd1a3e1d21a48af3771c18faacf41e44f2` | 542 × 2340 JPEG | `0b0edbce60e0bc84d7b2348e034c3107541a45ac42bbdb6dfbe41061afa86573` |
| `bubble-ladybug.png` | Ladybug Match: a flying ladybug in front of two leaf cards (Home's bubble) | `UI/Event.png` 512 × 512 `46f9620e879c2973cd92457fc284361c44d158a5e387194a3567ad59fca2ff39` | 491 × 426 | `9eb3ad69c2ebc4ee1f039cc66bbd269e34f84e92e8ad9c17bee5a2ce3b91773c` |
| `lucky-logo.png` | Lucky Mushrooms: "Lucky Mushrooms" on a wooden sign with three toadstools and crystals (the page's title) | `Lucky_Logo.png` 1160 × 400 `97d305a5fb7cc6bfa41a8a576ee8a409e39b8eb51a6d181be0bf276a48518d39` | 768 × 256 | `593ba81b7196d0dda9db6149695ffcec5bf8309ecbac24ee2f8f328c1fd428ee` |
| `lucky-base.png` | Lucky Mushrooms: a mossy teal stone under each mushroom | `Lucky_Base.png` 512 × 256 `72ae7773394bf151556296b4b080cc7f82e609c91dc5f8e91f8f3486c545ceb6` | 384 × 170 | `2daac35359aeb13d86fed5402be874f230e63752fb236f33a9635e7e3fbb6ca1` |
| `lucky-mushroom.png` | Lucky Mushrooms: a closed mushroom, a red cap with cream spots | `Lucky_Mushroom.png` 512 × 512 `4cbad5ca68267575ae7480519b1b0d1c2d31916e26e078e42bceed0694339e2b` | 384 × 380 | `af0d744250d8e5da2420184a0c1c9d0ea5973c8d3105243e0dd62c4ce9c9a3c6` |
| `lucky-coins.png` | Lucky Mushrooms: a stack of gold coins with a sprout (coins found under a mushroom) | `Lucky_Stack.png` 512 × 512 `be4ab355cb92e86c3a5a7399f6dd3c5adc31cd94e9b84c0b7c541e2eaaa760fe` | 384 × 317 | `474008541592b7a7bfc1fbde66a9b634a1f05f973b9f4066c1e8fb581e080a63` |
| `lucky-coin.png` | Lucky Mushrooms: a gold coin with a sprout (the saved coins) | `Lucky_Coin.png` 384 × 384 `12611ae0f503519f3f655bcc70493bf82a7b8efcc86e7de38c8c05eab3cd0e22` | 192 × 192 | `5e9d872377be12bef1f6fb5d26ffca7d8a3f10d26b18e471f64060ddea08af63` |
| `lucky-snail.png` | Lucky Mushrooms: a smiling snail with a purple shell (the snail that loses the basket) | `Lucky_Snail.png` 512 × 512 `476f2cb8ae763c1ed7484533cfb089d2300e24acd905805f5b14c1907abea732` | 384 × 324 | `a573b5b4f87c7c24c072140cd605762a8bcd30b51226de4c7dc138b3c2e87835` |
| `lucky-crystals.png` | Lucky Mushrooms: a cluster of turquoise crystals on purple stones (a multiplier) | `Lucky_Crystals.png` 512 × 512 `5ff8c4abfe49d027eeff9e83e9af3d4460963a6e31c6bed924a211c638705300` | 320 × 378 | `47171a07e09021ef0f79f7d26c3ad792429b415f85d958af0e31879b4c88ebdb` |
| `lucky-basket.png` | Lucky Mushrooms: a long wicker basket (the basket holding the loot) | `Lucky_Basket.png` 1312 × 336 `a5d7ec21e24855013e57f7d1f1e15b210f5338b2cf1210bab98d47a4a67a6f62` | 1024 × 248 | `0f8f0356438ce7eeba916b562378a8775a06baf21c1e5185f1fee8ee4f626312` |
| `lucky-ticket.png` | Lucky Mushrooms: a wicker basket with a handle and leaves (the entry: one a glade) | `Lucky_Ticket.png` 512 × 512 `e017f5ec014cb0854326320540f8d0381b2562810e269abc8b99b9ddca47e4b2` | 256 × 228 | `9f19e25afdbc7b859436c7d2132d04e2e3ef9b3ff261b5b14b42cde134f9cf05` |
| `lucky-plate.png` | Lucky Mushrooms: a cream plate with a gold rim (what the basket holds) | `Lucky_Plate.png` 896 × 250 `6df1c5703625dc295b0565102b1d6adb55ee29c7e069e0a1cce6ea2c36da4bae` | 640 × 169 | `8623124d902e0bff4f0c2fa359862a41a6c0fb4d1760cbf797f246868c85aca7` |
| `lucky-twig-idle.png` | Lucky Mushrooms: Twig's head, calm (peeking from behind the basket) | `Lucky_Twig_Idle.png` 512 × 640 `fcf71bc53b109fee28af02a7054fd8ec8a4fb4a1fbc8615740b2f93e44ea0f89` | 320 × 413 | `3bd666860da2be8ff038efb2d63184298fe651c12ae00eb907422fcd1e030285` |
| `lucky-twig-joy.png` | Lucky Mushrooms: Twig's head, laughing (the basket saved) | `Lucky_Twig_Joy.png` 512 × 640 `1bd400ae16280adad6953c3975d73fd8dde580e55c41222b4e7b8a94bf8196e2` | 320 × 412 | `4a9ecb3f53ffa94d192ed05e2b4ef2e5d0d3df5f862e74b455c6ed1963cbba98` |
| `lucky-twig-sad.png` | Lucky Mushrooms: Twig's head, sad (the basket lost) | `Lucky_Twig_Sad.png` 512 × 640 `31f2621f3201a84b1b350834e6c74ed261d7a9319724c80388ae6669b24a2409` | 320 × 412 | `3b8739585ebc2710a3504f1a1c2d870a03127e127a31b580df53ad8efe5f1220` |
| `bubble-lucky.png` | Lucky Mushrooms: a red mushroom with a snail and two coins on a mossy stone (Home's bubble) | `Lucky_Event.png` 512 × 512 `82ce0339b45875c8f87db5abc47984682d9be8c8a15ccc582d890ac8c519d1fe` | 445 × 488 | `555269791b1a7881a33f1c393edbdf048dc4fc67a731a348e47d89ade2390792` |
| `lucky-background.jpg` | Lucky Mushrooms: a cave, a teal glow between purple rock walls with crystals (the page's backdrop) | `Lucky_Cave.png` 1080 × 2340 `563a8645183a4a165c40ec39539d2e61030fb0b267517551402c991ab4192af7` | 1080 × 2340 JPEG | `6d32d3d8fe204382aa27692ddaf26d462ea95b9abad0235e68a72a7272bef444` |
| `lucky-wall-left.jpg` | Lucky Mushrooms: the left rock wall with crystals (closing over the page between glades) | `Lucky_Left.png` 542 × 2340 `17f93045779b911151537c8194e99bb267ec3b7a8de4efc8c3a8b877b87f0a41` | 542 × 2340 JPEG | `65ac0da7753db98300fce5a2b6e5e4db222b119b4280faf21092e12cc3993f91` |
| `lucky-wall-right.jpg` | Lucky Mushrooms: the right rock wall, its twin | `Lucky_Right.png` 542 × 2340 `8f948aa947ff9eb3278ffeadc3e0c4e46af4c64be854f45ea9ca0c50fdec98cb` | 542 × 2340 JPEG | `25b92c5d5d08bdbc354bf185757f7eefd1c8af1456c2347c07e1b22a7f7f13a6` |
| `rooftop-day.jpg` | Rooftop Romance: the terrace by day: a wooden deck behind a stone balustrade over a town at sunset, vines in the top corners (the scene's backdrop, 862 × 1825) | `png/day.png` 862 × 1825 `2012ec51a19d80cf2fe68b6b8ccb5d9e44d075247fa6ed6f96c53a59477a7201` | 862 × 1825 JPEG | `072d57f9f1ef793742dde72265f248b0b3d947adc9bab68a7cd72c7202fdefba` |
| `rooftop-night.jpg` | Rooftop Romance: the terrace by night: the same under a purple sky with a garland of lights, a moon and lit windows (fading in at step 17) | `png/night.png` 862 × 1825 `5d8c940e18d926775cc1b43245cef7c623ff8f576a52a7cd13b5a986f161e4b8` | 862 × 1825 JPEG | `3b937cea1bc3e2d1b1d4f4648b80b8ded16e67a5b7a09f092a478d601c092bf3` |
| `rooftop-lantern.png` | Rooftop Romance: a bronze lantern, lit | `png/lantern.png` 203 × 340 `2678e26a369fd81c7a02189db77b364969247fb35af9521e295e3efcfa078c37` | 120 × 201 | `b161d8f173d49afaa9a6a4770c92ba2ed315c534995754419a7c9c3a0be9f189` |
| `rooftop-rug.png` | Rooftop Romance: a round red rug with a gold line | `png/rug.png` 605 × 288 `a221ecca55ca28c44f0359f8b2b9b2cc92922e7355062de423e3d6c3ce53bd4a` | 605 × 288 | `38429277006fd13fe1ac079db5c70e961570d532afd2ef791170bc54c59e2f26` |
| `rooftop-piano.png` | Rooftop Romance: an upright red piano with roses on its top | `png/piano.png` 505 × 516 `7948be379b2be3c9483f0208067c725f247ab54ac7d376e06fdeb1ddb0dfbf1f` | 505 × 516 | `a0c2a286149c603caabd88a0900433c784a4726ac0a4de4b68e14a07e08f39da` |
| `rooftop-stool.png` | Rooftop Romance: a red piano stool on gold legs | `png/stool.png` 321 × 393 `f9534c25c5567e7f91481e0e726a69d41f719780aed29eb01cbdc2c434b819c5` | 219 × 268 | `ab2da74eb049a4b83d57bf36720e917ee9ce82f5feaa1016d33597d2380454c2` |
| `rooftop-arch.png` | Rooftop Romance: a white arch twined with red and pink roses, a red heart hanging under its top | `png/arch.png` 540 × 545 `157c1cd8561584e4cb8995ebf948e960772a2477f5ca40976a897b4043d81eb0` | 540 × 545 | `c2624f8be6eda7c43dffcc7d11ff32d11c8a112a59c63d774e7e08b11cd6c1ed` |
| `rooftop-topiary.png` | Rooftop Romance: a clipped two-tier bush in a terracotta pot | `png/topiary.png` 283 × 523 `778588ec019b1115d2ae23fca2a7ea2c4707930e3e1ce4e63e0ef7b6e0230296` | 235 × 435 | `56c978baf3614cf5300b6c0a5afeffc0f48060f49a0bac05e2fda4b095d94589` |
| `rooftop-chair.png` | Rooftop Romance: a gold chair with a heart in its back and a red cushion | `png/chair.png` 323 × 516 `1b79ba7a06a52d135e882bc9d8c51da699c4b942652bce4589dd4944cd1ca9a8` | 323 × 516 | `1da6f4bf7c08730c02df61d3ab336f220d4116ff77f68c8adec6b4d836fdc15c` |
| `rooftop-table.png` | Rooftop Romance: a round wooden table on a gold foot | `png/table.png` 518 × 406 `97632300ee2fd81b1d52776889d974525d2017bf6155f26e84fd50500e2e2a81` | 518 × 406 | `01446d47ebf6569cf4cb167ca57fdfef7108ef17df804383972ffdec2edd2dc7` |
| `rooftop-linen.png` | Rooftop Romance: the table under a cream tablecloth with a red runner | `png/linen.png` 559 × 418 `dcbffaab35caabb2a8fd2dcc7a17fe845c56421b5ec9f3cac7ef9c7fc353a4a2` | 559 × 418 | `7070b49a82f9ea606689b571ec290c0ef3257ada32b380f7fdf6e306bb09946f` |
| `rooftop-plate.png` | Rooftop Romance: a strawberry dessert on a plate, a gold fork beside it | `png/plate.png` 320 × 302 `cabd11db75083eb7c83ccb36fb5655131ca27caea17dedd3fe5217e001e7bdfb` | 252 × 238 | `ab9a1360eab85b1a4d451ce077e2a95a9cbe4bed15de90b15f300199c9d52e8a` |
| `rooftop-glass.png` | Rooftop Romance: a glass of pink wine | `png/glass.png` 168 × 337 `459bf6a8b7d267b02186e9a4201e9bc9c6008c389d58ce07a5fbb4ef8d79079a` | 111 × 223 | `1a4e6a524fffabed56fdaf9ecbef9e32dd7a19c66e1be80389341b4bcde050d3` |
| `rooftop-roses.png` | Rooftop Romance: red roses in a cream vase | `png/roses.png` 294 × 376 `30bf37dfd49c483cac6323cf52c10f4b461380218bd3b60236bc1b0ef0531de5` | 294 × 376 | `330655e01a9e554824502176575f9b45866699bd2815975fc62eebc538407f4d` |
| `rooftop-cart.png` | Rooftop Romance: a gold tea cart with a heart-shaped cake | `png/cart.png` 345 × 353 `9c2054787b38f8d449ab98746663fc419357a617a0228a6d24f3b923893f0da5` | 345 × 353 | `7f0691b7946437de43d9fd16d0eb83227871a0b1e744f8a3c9ddc4798cef672e` |
| `rooftop-balloons.png` | Rooftop Romance: three heart balloons over two wrapped gifts | `png/balloons.png` 250 × 404 `8fbb224aa945944891f35066a06fab8495e6fcafc8c2ba8636897800d9327cdf` | 250 × 404 | `b89fb3a28ce7b19dddb160e56328e59bacb5c073397a95daa8c5f82927aa33bf` |
| `rooftop-petal.png` | Rooftop Romance: a red rose petal | `png/petal.png` 191 × 120 `978b01729185b1f3a2bad0deca76c9edc8bd93e9aefa0ba33e78201d6a90e0f8` | 111 × 70 | `7ba0257e5538ab9c5095c8445c8ced4b7b83e7b3517482e9f42c88b326e0d43d` |
| `rooftop-candle.png` | Rooftop Romance: a lit candle in a gold holder | `png/candle.png` 203 × 283 `eaed35f8bb106fbc5125ef1ef5d9156fb92ec315d59b78a6925b5a9990ac8030` | 110 × 153 | `25a9b6754d2d25426a16e21b818a75699a783dbd04b0ebd2d4796c4c00acd78a` |
| `rooftop-gift.png` | Rooftop Romance: a red gift with a gold bow (the surprise) | `png/gift.png` 219 × 225 `52edf4e4f78d2b8386a7fde5072966ceb85fd67ee23fdf5c115b7ec5066dc982` | 156 × 160 | `48e30c3c58b4918fa0aec24f3a371acaebd69ea616298d8f10e929d3e4ef8f57` |
| `rooftop-shadow-arch-5.png` | Rooftop Romance: the contact shadow of the arch (radius 5): its alpha in #431321 at 50 %, blurred by its radius | `png/arch.png` 540 × 545 `157c1cd8561584e4cb8995ebf948e960772a2477f5ca40976a897b4043d81eb0` | 530 × 534 | `93c0f46272d60e8cf974c434a6165b394c1a8f0c1ee7fedda5b265a996bc62e6` |
| `rooftop-shadow-balloons-6.png` | Rooftop Romance: the contact shadow of the balloons (radius 6): its alpha in #431321 at 50 %, blurred by its radius | `png/balloons.png` 250 × 404 `8fbb224aa945944891f35066a06fab8495e6fcafc8c2ba8636897800d9327cdf` | 365 × 554 | `2f6ed98fac4b0ee761ae2b25932e915353ac38af8a0a22f7cdea61b7e724f86a` |
| `rooftop-shadow-candle-2.png` | Rooftop Romance: the contact shadow of the candle (radius 2): its alpha in #431321 at 50 %, blurred by its radius | `png/candle.png` 203 × 283 `eaed35f8bb106fbc5125ef1ef5d9156fb92ec315d59b78a6925b5a9990ac8030` | 74 × 96 | `57c5a620e2573ab40883e13736ae031eefd953b34384f1e8b04d9ec30d50f392` |
| `rooftop-shadow-cart-7.png` | Rooftop Romance: the contact shadow of the cart (radius 7): its alpha in #431321 at 50 %, blurred by its radius | `png/cart.png` 345 × 353 `9c2054787b38f8d449ab98746663fc419357a617a0228a6d24f3b923893f0da5` | 423 × 429 | `9618176cd7a1eb2e6abeb3fe24ec58cbf0c1313ab24127f2ca92c177264e1cd9` |
| `rooftop-shadow-chair-7.png` | Rooftop Romance: the contact shadow of the chair (radius 7): its alpha in #431321 at 50 %, blurred by its radius | `png/chair.png` 323 × 516 `1b79ba7a06a52d135e882bc9d8c51da699c4b942652bce4589dd4944cd1ca9a8` | 316 × 474 | `6d5657ce18695bc6d9a6c748b467fcaade446d9d3c6aa0676a40f9f6db7f8196` |
| `rooftop-shadow-gift-2.png` | Rooftop Romance: the contact shadow of the gift (radius 2): its alpha in #431321 at 50 %, blurred by its radius | `png/gift.png` 219 × 225 `52edf4e4f78d2b8386a7fde5072966ceb85fd67ee23fdf5c115b7ec5066dc982` | 98 × 100 | `8a1a3bf9a3ec8ce8d81e901fef80a930674b48089392fd3cfb037f589bad524e` |
| `rooftop-shadow-glass-2.png` | Rooftop Romance: the contact shadow of the glass (radius 2): its alpha in #431321 at 50 %, blurred by its radius | `png/glass.png` 168 × 337 `459bf6a8b7d267b02186e9a4201e9bc9c6008c389d58ce07a5fbb4ef8d79079a` | 76 × 131 | `247e15a47f8c20c06d938876790285fe68accda2a5eea8bc5e4f172b42c3dfd6` |
| `rooftop-shadow-lantern-2.png` | Rooftop Romance: the contact shadow of the lantern (radius 2): its alpha in #431321 at 50 %, blurred by its radius | `png/lantern.png` 203 × 340 `2678e26a369fd81c7a02189db77b364969247fb35af9521e295e3efcfa078c37` | 80 × 120 | `d79582431fd325e7435d546f59e58ff8664cb5634ed79d1ab662cd82b8739b45` |
| `rooftop-shadow-linen-6.png` | Rooftop Romance: the contact shadow of the linen (radius 6): its alpha in #431321 at 50 %, blurred by its radius | `png/linen.png` 559 × 418 `dcbffaab35caabb2a8fd2dcc7a17fe845c56421b5ec9f3cac7ef9c7fc353a4a2` | 616 × 474 | `54435e48c106f8180667a3cc4dd2f256d5e4f2b53873fdc543697a33074d51f2` |
| `rooftop-shadow-petal-2.png` | Rooftop Romance: the contact shadow of the petal (radius 2): its alpha in #431321 at 50 %, blurred by its radius | `png/petal.png` 191 × 120 `978b01729185b1f3a2bad0deca76c9edc8bd93e9aefa0ba33e78201d6a90e0f8` | 59 × 41 | `5a2c910c6a732a3531283bc02ef72d200e5423daa69d7c6099501712cbaadf89` |
| `rooftop-shadow-piano-6.png` | Rooftop Romance: the contact shadow of the piano (radius 6): its alpha in #431321 at 50 %, blurred by its radius | `png/piano.png` 505 × 516 `7948be379b2be3c9483f0208067c725f247ab54ac7d376e06fdeb1ddb0dfbf1f` | 371 × 378 | `0e5a47606bd3d284e10a67d613146a6a120ce8246e2b87551c012c7e86dcbb0c` |
| `rooftop-shadow-plate-2.png` | Rooftop Romance: the contact shadow of the plate (radius 2): its alpha in #431321 at 50 %, blurred by its radius | `png/plate.png` 320 × 302 `cabd11db75083eb7c83ccb36fb5655131ca27caea17dedd3fe5217e001e7bdfb` | 146 × 137 | `b1bfa3ff44dadc6ba069fceae414e011c3ca368b45b31ab63fe6cf73cf89c824` |
| `rooftop-shadow-roses-3.png` | Rooftop Romance: the contact shadow of the roses (radius 3): its alpha in #431321 at 50 %, blurred by its radius | `png/roses.png` 294 × 376 `30bf37dfd49c483cac6323cf52c10f4b461380218bd3b60236bc1b0ef0531de5` | 196 × 243 | `408bf603d2b6f2439811165b446ece35dfd949961bebb9e1ab9bda9bf5173bb8` |
| `rooftop-shadow-rug-4.png` | Rooftop Romance: the contact shadow of the rug (radius 4): its alpha in #431321 at 50 %, blurred by its radius | `png/rug.png` 605 × 288 `a221ecca55ca28c44f0359f8b2b9b2cc92922e7355062de423e3d6c3ce53bd4a` | 456 × 209 | `d7bb03cffec865f3917b31bef1e260b9b05ef24fecdd75ac46d4a5435ed5a2ab` |
| `rooftop-shadow-rug-5.png` | Rooftop Romance: the contact shadow of the rug (radius 5): its alpha in #431321 at 50 %, blurred by its radius | `png/rug.png` 605 × 288 `a221ecca55ca28c44f0359f8b2b9b2cc92922e7355062de423e3d6c3ce53bd4a` | 1047 × 429 | `e305a72c12bbc6ab476e38aacbb85168cb79639b777df1abab40760a2310fbad` |
| `rooftop-shadow-stool-4.png` | Rooftop Romance: the contact shadow of the stool (radius 4): its alpha in #431321 at 50 %, blurred by its radius | `png/stool.png` 321 × 393 `f9534c25c5567e7f91481e0e726a69d41f719780aed29eb01cbdc2c434b819c5` | 148 × 161 | `2f886a518ff95fa1d8c9e34d4672bceba0901e91c1020de7f71d142527da3bd0` |
| `rooftop-shadow-table-6.png` | Rooftop Romance: the contact shadow of the table (radius 6): its alpha in #431321 at 50 %, blurred by its radius | `png/table.png` 518 × 406 `97632300ee2fd81b1d52776889d974525d2017bf6155f26e84fd50500e2e2a81` | 575 × 462 | `56a3fbd6d8b0cd126b5c8c1f3b50ad93b1d62411bb42435c6951b22445091ff1` |
| `rooftop-shadow-topiary-5.png` | Rooftop Romance: the contact shadow of the topiary (radius 5): its alpha in #431321 at 50 %, blurred by its radius | `png/topiary.png` 283 × 523 `778588ec019b1115d2ae23fca2a7ea2c4707930e3e1ce4e63e0ef7b6e0230296` | 165 × 266 | `141c7c5970de6e06b1d3e20ffabb9d22e5279e32f548b1e522a1989dc510edf0` |
| `bubble-rooftop.png` | Rooftop Romance: the dinner for two, the chairs, the table under its linen, the bouquet, the glasses, the desserts, the candles and the gift, drawn from the owner's layers at step 19 (Home's bubble) | `png/chair.png`, `linen.png`, `roses.png`, `glass.png`, `candle.png`, `plate.png`, `gift.png` | 512 × 334 | `b62db7ce344d2215ad1f5af3795a9589b6eb42fcb092ce14b547f295321f1bfd` |
| `rooftop-hand.png` | Rooftop Romance: a white cartoon glove pointing its finger up and to the left (the hand in the circle where the next piece goes) | `owner-hand.png` 512 × 512 `270fff53d65603c35ba9e355b525cc42b429a8ae8797099fd18bbeb5cd4516d3` | 256 × 313 | `ce90108a48f8794b44cdabc943521e61b6ab0c34a905bfd368feaecb9442cef0` |
| `rooftop-sketch.jpg` | Rooftop Romance: the finished terrace drawn in pencil (the sketch's card from the magnifier and on the first entry; tools/rooftop-romance/prepare_sketch.py) | `owner-sketch.png` 862 × 1825 `580685a8704be3e4f0f5b47e4f7e64560d4cb1782f433b26ee74e1344ba8ce6f` | 862 × 1825 JPEG | `4f3552f3c8c9a008ba00abc9aae7cf4a1d326840051bdad5dac09b1e9e46a04e` |
| `rooftop-heart.png` | Rooftop Romance: a glossy red heart in a gold rim (the hearts' icon) | `owner-heart.png` 512 × 512 `02e465d1e0e9f25d0efff51a41f757812e6d5fe3f8026aa11a42861ac4533d5e` | 192 × 167 | `7edbaa4f8881f5dd733cf35e09a0ab3bb33b546ebd19f8f423e6a1eb1f97ab08` |
| `rooftop-chest.png` | Rooftop Romance: a blue chest with silver bands and a pink heart (a chapter's chest on the bar) | `owner-chest.png` 512 × 512 `25f7980537175097d5ed2bd81634970bcf7b05ed3182db02450c1aeed03b912b` | 256 × 208 | `0bcd380c05b3ca55bd343faa06d765fb69886aee24c68a670e0715e37e949432` |
| `rooftop-grand-chest.png` | Rooftop Romance: a red and gold chest with a crown and a red heart (the grand chest at the bar's end) | `owner-grand-chest.png` 512 × 512 `4eb17b8474a9f95304409c4b97670ff66437870a67d07545b7721318bb21302a` | 320 × 307 | `2e87bfb952897f7b885914d1361b970fdbcd308014a2e7a01a18cd25e71d72dd` |
| `rooftop-finale-still.jpg` | Rooftop Romance's finale: Sprig and Bloom at their dinner on the done terrace by night (the owner's video's last frame: the chest's background) | `finale.mp4` frame 241 `c9191e66fbdbb6b9f910be5c5039414a73e6af2bb91d9dce7e9aa35c6989cacf` | 720 × 1525 JPEG | `fc4fa02afa3452a4737294adc48add246283363e9f524d42aa547400b00ecc6a` |
| `rooftop-finale-blur.jpg` | Rooftop Romance's finale: the same still blurred (sigma 12 px), the chest's background under its 60 % dark | `finale.mp4` frame 241 | 720 × 1525 JPEG | `c8085fe6a47374475549f3e08a983374132f93d93b6314bc49b0a1b2ced38816` |
| `earthday-bench.png` | Earth Day: a green wooden park bench | `Art/bench.png` 563 × 425 `6183970d6f8d357773f3fbb392473fa1deb63bc0bda3a6518848461f0148040e` | 563 × 425 | `4f1245289ffdab35f0a5402010b1aa007915733f1f0811333fdc446a9ef24838` |
| `earthday-birdhouse.png` | Earth Day: a wooden birdhouse with a green roof on a post twined with a vine | `Art/birdhouse.png` 197 × 409 `2de590d0a45fd10964da762f6050c4167f0bcbbe272703877b743a1e007f18e2` | 197 × 409 | `54b494c94cb9f5809c6b067b22cc637772bb97f3e2eefd5364ca401462d0f7d2` |
| `earthday-board.png` | Earth Day: a pale wooden fence board with a pointed top | `Art/board.png` 205 × 579 `8320e92bd068c23fbfd29442f9d4a00be9be2320ab50d42594c74079aaf9bbe4` | 146 × 411 | `5d1612345bdb96b5170bd11b3d4f1a2fe57bf274c6514490309ed30e10dd5912` |
| `earthday-bottle.png` | Earth Day: a crumpled plastic bottle with a blue cap (litter to clear) | `Art/bottle.png` 363 × 287 `780c8adb063e32dbf410cee59cff07ff32c8e55069fe4f58417cf1f0815a2dbb` | 345 × 273 | `a99f1a7468b64bd93c79de56c67c91040e55948f7d43ad1a1e6e5231774dc1f3` |
| `earthday-bud.png` | Earth Day: a pink lotus bud | `Art/bud.png` 222 × 268 `0faefd5c7af84554c35734ccfd0bffebbf138c93be227246cf66b325754a684a` | 222 × 268 | `f2166633c5db858ecf3ef3e34c9f70b607b6726dcec48d5c187b1704c66dc665` |
| `earthday-bush.png` | Earth Day: a round green bush | `Art/bush.png` 362 × 296 `73184e28f2f5af1b959a78414dc4827093cdf103e844fbc2217bfc2d6aa497eb` | 362 × 296 | `7556b42803971cb61b5faf0480a27b2e44b49283d3dd86766c524239d152bce8` |
| `earthday-butterfly.png` | Earth Day: a blue butterfly | `Art/butterfly.png` 475 × 349 `9f1aadb89301c136218eabfb0ac4f0c7af03c4f4b735698b8b290dc3951fddc4` | 245 × 180 | `cdef41973d7acf522ab14e0d6e173bc9dd79c47168ddc91c07a6631efb684780` |
| `earthday-can.png` | Earth Day: a crumpled red drink can (litter to clear) | `Art/can.png` 347 × 253 `f2f0b9c49e7cbd2d5d1b47c65ad80089339f6ec05f246f09e0b212c4780d3475` | 280 × 204 | `f5269a8ea384878d08e071d9c28f805695f930c5ffe3865fe07f7f48fd5efc47` |
| `earthday-canopy.png` | Earth Day: a tree's green crown of leaves | `Art/canopy.png` 1376 × 417 `ed63494aafddd59096f20de5dd6d30b9d34bf75a09c8c7e8cbc728de43b81c5a` | 1376 × 417 | `1ace3b636643025ff54c4f85971b7b7009bd91811abec3c7f52bb4bc79297c2e` |
| `earthday-cup.png` | Earth Day: a striped paper cup on its side (litter to clear) | `Art/cup.png` 338 × 281 `357412038b29c6de4430487e1b38d152651589cf486e2d241b7828ad0666e824` | 315 × 262 | `2d11c3648d78d4ea69f90e7581a665a6d5ba3011471a869388e469546f71724d` |
| `earthday-daisy.png` | Earth Day: a white daisy | `Art/daisy.png` 397 × 562 `2aaba2707d225bfbac4c99b38dd5f477f917a30afb43e324dfd2489996114764` | 267 × 378 | `564052b1f2a91c3866abbc64bf0946f8bc4cb70c76ff2f2f0c8f231ba859d0ce` |
| `earthday-fence-old.png` | Earth Day: an old broken picket fence | `Art/fence_old.png` 368 × 243 `579b5704e32c8f9eb3ae1b1e997d039e02e03d2c453740070abe0b52db75225e` | 368 × 243 | `d5dc89a8a1218f13bc81b72f94f1a125e57b3b7129ecc10c29960e0bc3b68fb2` |
| `earthday-lamp.png` | Earth Day: a park lamp on a tall post | `Art/lamp.png` 157 × 586 `63863f9cfb5a21c2d647ac9ed2aa8714889d50eb99647dcb6a0ee00c87340dcb` | 157 × 586 | `30f5aa79942588d6e67b832eca5a858109841e72228085fa199f288bc946b079` |
| `earthday-leaf.png` | Earth Day: a dry orange leaf (litter to clear) | `Art/leaf.png` 209 × 149 `b97aa96f4349eb0a35c300a7a84baa0c55c04c4e13d42c896e620367df3de0fe` | 209 × 149 | `3bef32670e4d654055468ee47282035733e1fbe92da761aa3a203a688cbb14de` |
| `earthday-leaf-curl.png` | Earth Day: a curled dry brown leaf (litter to clear) | `Art/leaf_curl.png` 350 × 271 `e1265401070d05b437b217c414462d648b43016b02b1ce9cbdf7d721fd13dd82` | 273 × 211 | `e5a24a38c9f81e07571ae4a22d00250833c7a6657433c74ac4195d3fd79cb162` |
| `earthday-lights.png` | Earth Day: a string of warm round lights | `Art/lights.png` 2117 × 496 `bc7245e94d1035bc25ec7f5f714971e8b88ad0d62f164d140d47c9439daf534e` | 2117 × 496 | `b9ceb9d8ce585ef6a003c87dd3797d74c38879d5ec084a7f0be0d1e4b784fd93` |
| `earthday-lily.png` | Earth Day: a green lily pad | `Art/lily.png` 368 × 260 `e2cacddb2438042e4623bcbc4b528bdf453f569bc33a5f012289ee6ce47ff2f9` | 368 × 260 | `5cdd6ffdb810c8aadded2b12eccf5cd634e711cc29b372711a8fdc476296b98d` |
| `earthday-lotus.png` | Earth Day: a pink lotus flower in bloom | `Art/lotus.png` 388 × 282 `dca66ac6a676b9d0229d76a97088a44f366c6ac4e343d65c47c857768915172d` | 388 × 282 | `0ae73ca0f79a9444c9dae50f2b1e91b7b9683f2aa713e12139cdb051d2691e20` |
| `earthday-paper.png` | Earth Day: a crumpled paper ball (litter to clear) | `Art/paper.png` 303 × 284 `d14144ab6dae641a5b6ee97d6a74cb36d6a21362ff3dabbc613bcb29fbdebed4` | 225 × 211 | `114ee50cee1c6e99469a1d476c89241eaf2d417a0ec8277e7a6c7166c1b6a4af` |
| `earthday-planter.png` | Earth Day: a sprout in a blue watering can (the planter) | `Art/planter.png` 462 × 586 `04f461c0e11bc973ad57e6fd402f45b771fbc2f2ed12358888981ef822527ad3` | 462 × 586 | `a123f64814ad838cc6be4d5b9f3bed488f5cad931d100f05e7e7f64c1fcd0b3f` |
| `earthday-pond.png` | Earth Day: the rock pond full of water with a small waterfall (native size: the water loop is drawn over it) | `Art/pond.png` 1678 × 839 `b7fd0959f3323eb5344f6725f979cb3e5b38abeaf83465bcad33a709389436b0` | 1678 × 839 | `4e3d15a788138eccbe0f82778da80d93d5c0adf6c3be451af67724bf867efd09` |
| `earthday-pond-dry.png` | Earth Day: the same rock pond dry | `Art/pond_dry.png` 1682 × 845 `a291f04e1f4ed18ee9d242382642ea42c89372c50ed24321ea07810868b01808` | 1682 × 845 | `5878ec95ff4f32e4b42bcf71c30e58e3b40bf0a90ae9cde320906cf5396ce9fc` |
| `earthday-rail.png` | Earth Day: a wooden fence rail | `Art/rail.png` 600 × 94 `90d12f3132a1a23843bce9b3311708989d1c767bb9289e74716aa9f56493ff2a` | 600 × 94 | `b4c3f2ac789a21ea281bf98a0f1b017251ebfccef87ae2b110df10eab8f6334a` |
| `earthday-shadow-bench.png` | Earth Day: the bench's soft shadow | `Art/shadow_bench.png` 430 × 102 `d5938e9924a0653f343e3e854264c67ebd4aa158c7d2ad009588e619b7403dbe` | 430 × 102 | `a5f94c2c34f7f13454d5c9ea2198781acc4d46face1f67cad8a12850a8c8030b` |
| `earthday-shadow-debris.png` | Earth Day: a piece of litter's soft shadow | `Art/shadow_debris.png` 228 × 100 `0f0c18ff3b7f4cfef40ce50b684f8f9b7c68fa275d08c6a6b85ba28b6aa17bb0` | 228 × 100 | `0679800a799ca9417135b0ce0b2ef00431ae616c16fe72191ede0b64b6cbf034` |
| `earthday-shadow-fence.png` | Earth Day: the fence's soft shadow | `Art/shadow_fence.png` 445 × 64 `9d81178c64197b80eeb1c65f5962d6731af4c63480103fec61d17c3fa2a5199d` | 445 × 64 | `708fc88cbdb5d31ed492996045fd35e807d9ff916a77fdb567665f685255034b` |
| `earthday-shadow-garden.png` | Earth Day: a bush's soft shadow | `Art/shadow_garden.png` 300 × 88 `ee35738dbe209b24e1032d42046b40f3d71375ede6b39a0b6662421ea5585067` | 300 × 88 | `6fcff9a6a6211f2ec9d6488000005688ba26ef0d36ed0ca76534b8a5b7ef31a4` |
| `earthday-shadow-lamp.png` | Earth Day: the lamp's soft shadow | `Art/shadow_lamp.png` 160 × 50 `1c95e6008380d5c60002a9a8537c278a6806e8d67ed72c2376138741a0686979` | 160 × 50 | `feb8be5923d74fa5a8c8d12eb667fd7b3a34d0f478a00acbf1708ea4abc6ed01` |
| `earthday-shadow-planter.png` | Earth Day: the planter's soft shadow | `Art/shadow_planter.png` 255 × 84 `fed97bf8c93122cdc2d738050c9fde8a2e1fc4d3a24fecac1a4e1cc055e5a9e8` | 255 × 84 | `107dd205019c397164891e6d9b21816a5d4f26d7cad6aa8ff8cbd109d79fb179` |
| `earthday-shadow-pond.png` | Earth Day: the pond's soft shadow | `Art/shadow_pond.png` 850 × 360 `30831dd66db3585b9ba8f3cc1f49d3bfd5aaa244d14b40d239dba39b3c335f79` | 850 × 360 | `4310e7b9e0ac7962c792767a008d3cf2b45e0fad584e05d73d972675c0d24b41` |
| `earthday-shadow-sign.png` | Earth Day: the sign's and the birdhouse's soft shadow | `Art/shadow_sign.png` 119 × 40 `960d0e38a64f5b5493897d54552f57cc6d8a7eaa5fada79df29bf4ef92213070` | 119 × 40 | `173f0a806b417cf59638f978c55afa3a7bb068d495a1c4aa8110ff06550a2fee` |
| `earthday-shadow-water.png` | Earth Day: a soft shadow on the water under a lily pad or the lotus | `Art/shadow_water.png` 250 × 95 `19c1ec76997faf9dfe2956f234d29b901aa2f6f00ddcefddf365c20f54b849f4` | 250 × 95 | `8ff3f603a9ff80237c2e9e5b1213bcca33d4936b9e3a4d0daa6caab5577f0913` |
| `earthday-sign.png` | Earth Day: a wooden sign with a sprout | `Art/sign.png` 434 × 482 `49e231a2ec91094a43dec78fcf12445aef43922f5f5427c4e73d6c26f3864473` | 434 × 482 | `c73a4368fc1f0c622b2398906dc0ad2b906fe597cb0f2ac29639a849756b00dc` |
| `earthday-tulip.png` | Earth Day: a pink tulip | `Art/tulip.png` 415 × 563 `c88b3f88151168e5da7a05a5d83a08eb16608753e42ee459af0a5bda51830c0e` | 329 × 447 | `2dc47579bdf1cfce57af1ed070e31a33cf43d736d475889c5f153cea4bf9d5d9` |
| `earthday-morning.jpg` | Earth Day: the park in the morning, littered: a stone path, a bare tree, a bridge over a stream, faded lawns (the scene at the start, 887 × 2260 since 2026-12-21) | `Art/park_start.png` 887 × 2260 (the owner's v6 of 2026-12-21: 486 of sky added over it) `e9500a2e8b105177a74638a9783f69db3fb3b9fffbb5132c358ea0ed2279875e` | 887 × 2260 JPEG | `59d24d85ffaf19dd1f5e0256943ba8adae10e1f49ee6b81ef173d76bbcc2ee0b` |
| `earthday-day.jpg` | Earth Day: the same park by day, the lawns green (from step 3) | `Art/park_day.png` 887 × 2260 (the owner's v6 of 2026-12-21: 486 of sky added over it) `380764c7091a0cd370758351cb6cd4a956f6cf05b933652f353882e347374ba0` | 887 × 2260 JPEG | `2eb1ec630e62823f2c48c880283bfffeb3002714b0bc4847893fc8d00bc1d502` |
| `earthday-sunset.jpg` | Earth Day: the same park at sunset (from step 17) | `Art/park_sunset.png` 887 × 2260 (the owner's v6 of 2026-12-21: 486 of sky added over it) `72b205492014344189fc2df5d3a373f83f5ba3aae45155e3b291f1f180d9c9af` | 887 × 2260 JPEG | `09c1e28278630cbf4cdcf73e5f0106dbae93bf5b4835c734cd1f562e4a06522c` |
| `earthday-sketch.jpg` | Earth Day: the pencil and watercolour sketch of the finished park (the goal, shown under the magnifier) | `Extras/sketch.png` 887 × 1774 `d434334a0c666ace366bca0e5c2f341f76a27273ec188ab1d98636a91b09fcd2` | 887 × 1774 JPEG | `796c84a0c4a6b0a495acee42d0d051b87b1f4d235e4c7055f2008fd5a3489114` |
| `earthday-chest-sprout.png` | Earth Day: a wooden chest with green bands and a sprout, closed (the chest of step 5) | `Extras/sprout_closed.png` 374 × 283 `d0f35c8fe0e18c6fa6539f9f4929c98c05167e20a367fa295de8f061acc4bd22` | 256 × 193 | `8c3218e9d68b7e3351b8ca8e2b49643fb320642d406d8051ed961a7239fc8726` |
| `earthday-chest-sprout-open.png` | Earth Day: the same chest open, full of coins | `Extras/sprout_open.png` 369 × 365 `a32301b79bdcfde35c037395260fa35c2208de15aa3f9f5a0a9e1fa78d60aed3` | 256 × 253 | `2b372d857161d6b3b010024ca111ea2eebd80c35a7d9e94777e9d124478255a8` |
| `earthday-chest-tulip.png` | Earth Day: a teal chest with gold bands and a tulip, closed (the chest of step 10) | `Extras/tulip_closed.png` 385 × 294 `2c5828088a3557e96e2c2dbcf8df7a4d44c35a440e5bc05006402dcadce22c0b` | 256 × 195 | `33ba42f94a76cd538a66c72e738206d573ed634ac99293edeecf4f2b0986242a` |
| `earthday-chest-tulip-open.png` | Earth Day: the same chest open, full of coins | `Extras/tulip_open.png` 376 × 383 `f71cd56953abea056d9b5e45a8b08a817c050311d140357d11ab0f74739bcab8` | 256 × 261 | `3ed331b5b700867bb59cc0317f701a4b07055186cb55b89b00911dec18afcccb` |
| `earthday-chest-butterfly.png` | Earth Day: a blue chest with gold bands and a butterfly, closed (the chest of step 15) | `Extras/butterfly_closed.png` 388 × 298 `c02305264ff939cfb4dced5aa52402ad676f9b0de12a7de62147761463897ff0` | 256 × 196 | `779145597fedd84fc892bfa88f4add2113e02c0f74a8ed7a67512d97a3608829` |
| `earthday-chest-butterfly-open.png` | Earth Day: the same chest open, full of coins | `Extras/butterfly_open.png` 381 × 384 `07c92b92e796306b0bd28aa724c920250e1431928a7f0f186951804b083f4e3c` | 256 × 258 | `83df6a272cf5d40671bfffd0a04416a9d91dec42b0ee79722355d32d37f43021` |
| `earthday-chest-earth.png` | Earth Day: a green and gold chest with the Earth in leaves, closed (the grand chest of step 19) | `Extras/earth_closed.png` 407 × 331 `bdd9545a908490e73f17008dab1d0e4d20526bcd491dca6387b9598dac5aacec` | 320 × 259 | `330948f04fba2be32da6192943e052bd5072ef273b4a0f97dff3bdef820f5202` |
| `earthday-chest-earth-open.png` | Earth Day: the same chest open, full of coins | `Extras/earth_open.png` 389 × 413 `b09fd00c57b3c246027387805924afa62bba947f53b3b069e1de718a61c9bfee` | 320 × 340 | `40d35eec681b77765db5bbf6f26ccd1b764c39c08d79e5671b3f6d74504696d3` |
| `bubble-earthday.png` | Earth Day: a cartoon globe, blue oceans and lime green continents (Home's bubble; it bounces and turns once round every few seconds) | `owner-globe.png` 1254 × 1254 `34bba5267ecf2412abbba637d08e496fc0d16124cadb85526edbc09e5f41041c` (the owner's of 2026-12-21, in place of the pack's planet in leaves `Extras/bubble.png`) | 512 × 517 | `cc5e4a1638b58667f92f778a5fab1e73eaab8435c0f8eb6663b724004620e80c` |
| `earthday-zoom.png` | Earth Day: a magnifier with a wooden handle (the button that shows the sketch) | `Extras/zoom.png` 493 × 511 `58fdc6d7a41e32b3c501ad5e0ea624d840b7df507071e3d2c7d6c407284a42df` | 192 × 199 | `5d2a75f04f2c5fea2d5a15709ced9679008bad7f525339704fd7d33fb010d7ae` |
| `earthday-shovel.png` | Earth Day: a steel trowel on a green handle with a flower (the event's currency, shovels) | `owner-shovel.png` 1254 × 1254 `6e5731bfabf96a145109192391d8ab0e5c1006b2f374d993a192c8ae596290ad` | 192 × 192 | `bd17cf59dfc7e6ec88d47f1260dbff1d411218cbb6543299593fffeb4b13cd80` |
| `earthday-broom.png` | Earth Day: a straw broom with a green band and leaves (it sweeps the litter into the bin) | `owner-broom.png` 1254 × 1254 `609124a31725d8d8c18fd4c1d6d8796e2892e1050d41394adf679370af636797` | 384 × 405 | `771e347fe13d11af1fec91cbe6bfa5e186ce1191a7afb8df3fc9633f3a1934c9` |
| `earthday-bin.png` | Earth Day: a green recycling bin with yellow handles (the cleanup's litter falls into it) | `owner-bin.png` 1254 × 1254 `01f79591eb37333a1b5eedd66626f236a33d263377d07f0aec3f32a122c22cb2` | 384 × 437 | `4454243041ddd27a4a4c9454c4d56695d7cff165f464d38e23f6430f6565f1d3` |
| `back-red.png` | A red round button with a white curved arrow (the back at the footer's left of the makeover events' pages, Earth Day and Rooftop Romance) | `owner-back.png` 1254 × 1254 `508591d5096577db9ed2b242f4f9c4a61bd0ebe7f79a4bf0784c2d3ea48629ac` | 192 × 196 | `afa64791ea96e536e7300cd395367b158d73e95518710c3c756c9487473868f8` |
| `earthday-finale-still.jpg` | Earth Day's finale: Sprig holding the Earth in the finished park at sunset (the owner's video's last frame: the chest's background) | `finale.mp4` frame 289 `b0410e6dd3ea8014f18998635eae872ba06d66f64d51f650aee1972d2f9724b9` | 1080 × 1916 JPEG | `20aecb658da8e6a53d1cb7b0a02fba3de1fe2dafecc188c3984e08cc76df2f09` |
| `earthday-finale-blur.jpg` | Earth Day's finale: the same still blurred (sigma 12 px), the chest's background | `finale.mp4` frame 289 | 1080 × 1916 JPEG | `f20ead2b4377a58946f31ea8d49de4e779b459ce6bc5dc3e440579080b3dc073` |
| `memory-rooftop.jpg` | Memory Lane, Rooftop Romance: the photo card's picture (the finished scene with its heroes) | `tools/rooftop-romance/source/finale.mp4` frame 241 `c9191e66fbdbb6b9f910be5c5039414a73e6af2bb91d9dce7e9aa35c6989cacf` | 988 × 1753 JPEG | `892d524919e428bc5be44eae74a4cbe10bb2ce79e569b780e871eebea036c796` |
| `memory-rooftop-small.jpg` | Memory Lane, Rooftop Romance: the small photo on the profile's plaque and the list (its part with the heroes) | `tools/rooftop-romance/source/finale.mp4` frame 241 `c9191e66fbdbb6b9f910be5c5039414a73e6af2bb91d9dce7e9aa35c6989cacf` | 440 × 482 JPEG | `0b1919b037a27d5928b65324390b7f7b6520b9eac9da592d24ff139902fcc95a` |
| `memory-rooftop-blur.jpg` | Memory Lane, Rooftop Romance: the open photo's background, small and blurred | `tools/rooftop-romance/source/finale.mp4` frame 241 `c9191e66fbdbb6b9f910be5c5039414a73e6af2bb91d9dce7e9aa35c6989cacf` | 360 × 639 JPEG | `94206e93c1cbd043bda130065e671fd2ec91898617e60f600d014483105f8d4d` |
| `memory-earthday.jpg` | Memory Lane, Earth Day: the photo card's picture (the finished scene with its heroes) | `tools/earth-day/source/finale.mp4` frame 289 `b0410e6dd3ea8014f18998635eae872ba06d66f64d51f650aee1972d2f9724b9` | 1080 × 1916 JPEG | `20aecb658da8e6a53d1cb7b0a02fba3de1fe2dafecc188c3984e08cc76df2f09` |
| `memory-earthday-small.jpg` | Memory Lane, Earth Day: the small photo on the profile's plaque and the list (its part with the heroes) | `tools/earth-day/source/finale.mp4` frame 289 `b0410e6dd3ea8014f18998635eae872ba06d66f64d51f650aee1972d2f9724b9` | 440 × 482 JPEG | `f9ce6f8c80cd8d45029a63be1f58835c88b48c18716f46fa42b4d0d3476ad911` |
| `memory-earthday-blur.jpg` | Memory Lane, Earth Day: the open photo's background, small and blurred | `tools/earth-day/source/finale.mp4` frame 289 `b0410e6dd3ea8014f18998635eae872ba06d66f64d51f650aee1972d2f9724b9` | 360 × 639 JPEG | `15056d46547dab405b366f996b73a7a31b6f8ad918620e1370fa6ab46b6d7fd3` |
| `ladybug-item-acorn.png` | Ladybug Match: an acorn (a picture under the cards) | `Items/Acorn.png` 256 × 256 `3bcbcb3f89afe3ae7740ef0e850bd0c274d9920a94add2f3167153e3be5dbab6` | 256 × 256 | `ceebd092f7811b8e42708a69a5b2924071485d64631ed527b6e513fb05d37fda` |
| `ladybug-item-apple.png` | Ladybug Match: a red apple (a picture under the cards) | `Items/Apple.png` 256 × 256 `8c3c88a71fb016d875bb3a1a344e9fda9ddf6f499af1c582cea8f0ee9f3ba634` | 256 × 256 | `6bda8faa53f8e57a4bdb7ed6a4a7408825542f9238bd7aea969cc1ecb7eda7cb` |
| `ladybug-item-bee.png` | Ladybug Match: a smiling bee (a picture under the cards) | `Items/Bee.png` 256 × 256 `e7470ba133d93ddec829a84dcfb32b4c64e963a822d7bfd396e6e81e7bb237a0` | 256 × 256 | `410c7f0030ac4b8486db946f8dc1690a5f2fa25877fc9af6e9409b3698a3e70a` |
| `ladybug-item-blueberries.png` | Ladybug Match: three blueberries (a picture under the cards) | `Items/Blueberries.png` 256 × 256 `bdd75a1a1a814f581b066c430c10a67a7beca5c23ecdda07bacede4051e9d91b` | 256 × 256 | `4b491fec28800ed73f70a1b7f93c5f0e2dd440b9a249157f7f65b5089fb1d119` |
| `ladybug-item-butterfly.png` | Ladybug Match: a blue butterfly (a picture under the cards) | `Items/Butterfly.png` 256 × 256 `5e0beda45e8c00ac9d4345bed690316fd17be6c2fcf2615625ee06b30ab72e73` | 256 × 256 | `b3cb84dfa1362bfd37b8f38f3d7e1ac9026ce27a12ff73f1b9fd95946cebb98a` |
| `ladybug-item-caterpillar.png` | Ladybug Match: a smiling green caterpillar (a picture under the cards) | `Items/Caterpillar.png` 256 × 256 `63a0f60cc1d51f5b396c06ce9cf5566ae633b79564545c152df43a1c172681e2` | 256 × 256 | `b5a415402f8fc03d1eaeba7a5a324d6ba8055c157711d31a9593a97f686a44d5` |
| `ladybug-item-cherries.png` | Ladybug Match: two cherries (a picture under the cards) | `Items/Cherries.png` 256 × 256 `b239a074f684f97c9a26c873c1a8d6d7fcd4081452fd42cc6d91522079f5e1bb` | 256 × 256 | `c293783faff3e917154c524bc329ba93685b4b141c136e1f4933a88901438c03` |
| `ladybug-item-daisy.png` | Ladybug Match: a daisy (a picture under the cards) | `Items/Daisy.png` 256 × 256 `0ed92d8a5b194fc91c2d165d966fc3de144502d22d0e5c1aeb7f58290f09dbd3` | 256 × 256 | `9086c15bc27645cf22305fc98aa8975ad91cc5d74cd13be4050bd5ca0605bcc7` |
| `ladybug-item-ladybug.png` | Ladybug Match: a smiling ladybug (a picture under the cards) | `Items/Ladybug.png` 256 × 256 `a44d21a51cb8b0642dc37e7def394aecb00648d88bec42dc4807a11b59ea01b3` | 256 × 256 | `4c3890311048cf66ef842c8625ef9040fd967299f9c8e7b869ae5a129f3979c2` |
| `ladybug-item-lemon.png` | Ladybug Match: a lemon (a picture under the cards) | `Items/Lemon.png` 256 × 256 `bd881e7d5fed8ad615e362222d8c6bd5abcd09bb724ef1bd68fe7e07b58bd4af` | 256 × 256 | `c5743926cb0da9d8b522e3d988f76e9c2c207908f5f5ff446ad075759bea4f67` |
| `ladybug-item-mushroom.png` | Ladybug Match: a red spotted mushroom (a picture under the cards) | `Items/Mushroom.png` 256 × 256 `5a0c42f4a3c58663fa35ef724c76a57098301d2f9febb0038b0310ab275691ef` | 256 × 256 | `c493db8872cf18d578062bb0d9c88ef60a933bd71d0e04c1debccce091ad33ce` |
| `ladybug-item-snail.png` | Ladybug Match: a smiling snail with a purple shell (a picture under the cards) | `Items/Snail.png` 256 × 256 `a9840320384bad1b518c05f23872714075d96638cd917c01211e5699faeb5f15` | 256 × 256 | `b611badcb20235b99249f489dc87374a38895c9e16a6bd86c9880ccf5640198b` |
| `ladybug-item-star.png` | Ladybug Match: a gold star (the golden pair) (a picture under the cards) | `Items/Star.png` 256 × 256 `b06092ce8ed7341d944c4ab503b4a8f3832346d71ede31fa68073e17544ed0bb` | 256 × 256 | `bd7d496abc07130e157cde1fce954f64542052f7059005a948e8a5d2020473f9` |
| `ladybug-item-strawberry.png` | Ladybug Match: a strawberry (a picture under the cards) | `Items/Strawberry.png` 256 × 256 `ab596232061a2edb46ad02290b772cf12dfc033f6365231728721744eddc4693` | 256 × 256 | `ad85b36ed210128cc8780d26443174b1fdf1104da2fcde0855359c3607ddb3f3` |
| `ladybug-item-sunflower.png` | Ladybug Match: a sunflower (a picture under the cards) | `Items/Sunflower.png` 256 × 256 `005bcc2a80e9445d86d4310c852e64bd5fce7b8b06ac4948615c52942c4c425a` | 256 × 256 | `b30e5714919ec60cfded69523eec7fcc73a2fcdd43a77b357d4ee7751176dcc7` |
| `ladybug-item-tulip.png` | Ladybug Match: a pink tulip (a picture under the cards) | `Items/Tulip.png` 256 × 256 `b90dcb0c74dc86a6d3cdd657fa3ced112025110e538131f9aef7d2035d37867b` | 256 × 256 | `ae6bbafc71a94f8060ab5dad32c2691a06c2d58b8b7bdac19b4a178fbcda6865` |
| `butterfly-body.png` | Butterfly Catch: a butterfly's plum body with its antennae, without wings (drawn between the two wings) | `insects/body.png` 220 × 469 `eea7342d778d07d731c7eedea5cd4741956093afa18ae258bf6a296accdf06e0` | as sent | `eea7342d778d07d731c7eedea5cd4741956093afa18ae258bf6a296accdf06e0` |
| `butterfly-orange.png` | Butterfly Catch: an orange butterfly with open wings (the explainer and the catch's picture) | `insects/orange.png` 512 × 512 `607e0244613d63b5f084200da0808e761654f073bf1a0fd406d1baaa07084f53` | as sent | `607e0244613d63b5f084200da0808e761654f073bf1a0fd406d1baaa07084f53` |
| `butterfly-orange-left.png` | Butterfly Catch: an orange butterfly's left wing pair, hinged at the body (narrowed as it flaps) | `insects/orange_left.png` 256 × 384 `456a2665fbe4519d3529638ca9e34073b0eff61bbdbefffb51eaa2cf7bba430c` | as sent | `456a2665fbe4519d3529638ca9e34073b0eff61bbdbefffb51eaa2cf7bba430c` |
| `butterfly-orange-right.png` | Butterfly Catch: an orange butterfly's right wing pair, hinged at the body (narrowed as it flaps) | `insects/orange_right.png` 256 × 384 `bc1b23aa53a29a1c00916065c02d98d0f2c8e6c87bb576cdd4f4313cba951f41` | as sent | `bc1b23aa53a29a1c00916065c02d98d0f2c8e6c87bb576cdd4f4313cba951f41` |
| `butterfly-blue.png` | Butterfly Catch: a blue butterfly with open wings (the explainer and the catch's picture) | `insects/blue.png` 512 × 512 `fbcda0ea3a0d38ee1035ddf25f2171176f8fd4eabee439bb7ad937c86aef00eb` | as sent | `fbcda0ea3a0d38ee1035ddf25f2171176f8fd4eabee439bb7ad937c86aef00eb` |
| `butterfly-blue-left.png` | Butterfly Catch: a blue butterfly's left wing pair, hinged at the body (narrowed as it flaps) | `insects/blue_left.png` 256 × 384 `6dc650f4d29629091b1a6b8f3e595a46c09ab432c4e29200f2ea66c9f6ea8d77` | as sent | `6dc650f4d29629091b1a6b8f3e595a46c09ab432c4e29200f2ea66c9f6ea8d77` |
| `butterfly-blue-right.png` | Butterfly Catch: a blue butterfly's right wing pair, hinged at the body (narrowed as it flaps) | `insects/blue_right.png` 256 × 384 `ed5ebcef603f5cd4117f532cbc6d79abcd7d8c7444dca46ac967f25441b5740d` | as sent | `ed5ebcef603f5cd4117f532cbc6d79abcd7d8c7444dca46ac967f25441b5740d` |
| `butterfly-pink.png` | Butterfly Catch: a pink butterfly with open wings (the explainer and the catch's picture) | `insects/pink.png` 512 × 512 `2ba5be6e98539e2ba3de50ea98dee169f37b5776c2cd76d54121e91957416ef6` | as sent | `2ba5be6e98539e2ba3de50ea98dee169f37b5776c2cd76d54121e91957416ef6` |
| `butterfly-pink-left.png` | Butterfly Catch: a pink butterfly's left wing pair, hinged at the body (narrowed as it flaps) | `insects/pink_left.png` 256 × 384 `bd32fa2ba5bf028e3c2e35c5cca460857a5a032c524c05be060a1176c8d4fcf9` | as sent | `bd32fa2ba5bf028e3c2e35c5cca460857a5a032c524c05be060a1176c8d4fcf9` |
| `butterfly-pink-right.png` | Butterfly Catch: a pink butterfly's right wing pair, hinged at the body (narrowed as it flaps) | `insects/pink_right.png` 256 × 384 `53f7d3d8d718757f5ca06747ddba5689d3f18e5b6daf1f4dd2271f1f1dd28994` | as sent | `53f7d3d8d718757f5ca06747ddba5689d3f18e5b6daf1f4dd2271f1f1dd28994` |
| `butterfly-violet.png` | Butterfly Catch: a violet butterfly with open wings (the explainer and the catch's picture) | `insects/violet.png` 512 × 512 `93e108ca2d234447635a32e5b46f812d7c7d9aa44d0ad1b0479ea9526e125aac` | as sent | `93e108ca2d234447635a32e5b46f812d7c7d9aa44d0ad1b0479ea9526e125aac` |
| `butterfly-violet-left.png` | Butterfly Catch: a violet butterfly's left wing pair, hinged at the body (narrowed as it flaps) | `insects/violet_left.png` 256 × 384 `3af6af73e72affa94fa236f14a421f198b0d2a6b650bb81e907aa09f1f32b1d6` | as sent | `3af6af73e72affa94fa236f14a421f198b0d2a6b650bb81e907aa09f1f32b1d6` |
| `butterfly-violet-right.png` | Butterfly Catch: a violet butterfly's right wing pair, hinged at the body (narrowed as it flaps) | `insects/violet_right.png` 256 × 384 `7e653d43b931a824c8075dd6f44991bad7cdbf2ca9c15d1287ffe02990235167` | as sent | `7e653d43b931a824c8075dd6f44991bad7cdbf2ca9c15d1287ffe02990235167` |
| `butterfly-green.png` | Butterfly Catch: a green butterfly with open wings (the explainer and the catch's picture) | `insects/green.png` 512 × 512 `58deb2d357ec6a4609e4189ea0a0211634b33ba8713ae01783f1ee60eb03ac96` | as sent | `58deb2d357ec6a4609e4189ea0a0211634b33ba8713ae01783f1ee60eb03ac96` |
| `butterfly-green-left.png` | Butterfly Catch: a green butterfly's left wing pair, hinged at the body (narrowed as it flaps) | `insects/green_left.png` 256 × 384 `dc0de20c28363ed1077fec204d528a47bf7c3c559d8f294ed9eaab29f4589f18` | as sent | `dc0de20c28363ed1077fec204d528a47bf7c3c559d8f294ed9eaab29f4589f18` |
| `butterfly-green-right.png` | Butterfly Catch: a green butterfly's right wing pair, hinged at the body (narrowed as it flaps) | `insects/green_right.png` 256 × 384 `9259e9fc8c72fc866b69b405e40248b1cc1011dd847e8dc421839698817abc3b` | as sent | `9259e9fc8c72fc866b69b405e40248b1cc1011dd847e8dc421839698817abc3b` |
| `butterfly-gold.png` | Butterfly Catch: a golden yellow butterfly with open wings (the explainer and the catch's picture) | `insects/gold.png` 512 × 512 `ac6b292c0c419f18369e92d17d0942f8f3c5140f83f55f1c1ea2e463a82f4056` | as sent | `ac6b292c0c419f18369e92d17d0942f8f3c5140f83f55f1c1ea2e463a82f4056` |
| `butterfly-gold-left.png` | Butterfly Catch: a golden yellow butterfly's left wing pair, hinged at the body (narrowed as it flaps) | `insects/gold_left.png` 256 × 384 `d3ba26ebec3f31a46d5282c7e9054bf589653a5183536b7a8a8a2539c9935d62` | as sent | `d3ba26ebec3f31a46d5282c7e9054bf589653a5183536b7a8a8a2539c9935d62` |
| `butterfly-gold-right.png` | Butterfly Catch: a golden yellow butterfly's right wing pair, hinged at the body (narrowed as it flaps) | `insects/gold_right.png` 256 × 384 `dc9feeb44f250fdcc122901c1719e40e831b4fe2c70e9b306e4dd1c2e42e2bb9` | as sent | `dc9feeb44f250fdcc122901c1719e40e831b4fe2c70e9b306e4dd1c2e42e2bb9` |
| `butterfly-bee-calm.png` | Butterfly Catch: a smiling bee with its wings (the explainer's calm bee) | `insects/bee_calm.png` 512 × 512 `0b28636a080118ca33d62a825ceab92430deec10d5eaea120fbafe13fe6b51ee` | as sent | `0b28636a080118ca33d62a825ceab92430deec10d5eaea120fbafe13fe6b51ee` |
| `butterfly-bee-angry.png` | Butterfly Catch: a cross bee with its wings (the explainer's angry bee) | `insects/bee_angry.png` 512 × 512 `2cbec65f952540c6924a2fb653344614c93d58abc5c6fad03c31404b90209280` | as sent | `2cbec65f952540c6924a2fb653344614c93d58abc5c6fad03c31404b90209280` |
| `butterfly-bee-calm-body.png` | Butterfly Catch: the smiling bee without its wings (drawn under its swinging wings) | `insects/bee_calm_body.png` 451 × 410 `0ad689db7495fa4a6eec0e72469e4fafa761cb6a8c0966bdb90adbc815ce452e` | as sent | `0ad689db7495fa4a6eec0e72469e4fafa761cb6a8c0966bdb90adbc815ce452e` |
| `butterfly-bee-angry-body.png` | Butterfly Catch: the cross bee without its wings (once a net caught it) | `insects/bee_angry_body.png` 451 × 410 `650761334c52e19e65afee8fe4fc82f7340893c34445f79958acc8524eaaad61` | as sent | `650761334c52e19e65afee8fe4fc82f7340893c34445f79958acc8524eaaad61` |
| `butterfly-bee-wing.png` | Butterfly Catch: a bee's pale glassy wing (swung round its hinge) | `insects/bee_wing.png` 282 × 440 `7c49c5d47ec8b8f7d4f5ffe2d904dc2f0cfd137c9cdea12fc4d1e7024e29ad7e` | as sent | `7c49c5d47ec8b8f7d4f5ffe2d904dc2f0cfd137c9cdea12fc4d1e7024e29ad7e` |
| `butterfly-net-handle.png` | Butterfly Catch: a net's orange handle with a gold ferrule | `nets/handle.png` 108 × 307 `227311406a1732f87602169ad6e5b590850b1c209cd2a4ff553845a1048def0d` | as sent | `227311406a1732f87602169ad6e5b590850b1c209cd2a4ff553845a1048def0d` |
| `butterfly-header.png` | Butterfly Catch: a wooden plank with pink flowers and leaves on top (the title's sign) | `ui/header.png` 801 × 260 `eb5bb9fccb6d27e3e48f1f3f41ac876f25d920e4ed5d9691e2b4d40546c5cdfe` | as sent | `eb5bb9fccb6d27e3e48f1f3f41ac876f25d920e4ed5d9691e2b4d40546c5cdfe` |
| `butterfly-back.png` | Butterfly Catch: a round pink button with a white arrow (back) | `ui/back.png` 184 × 186 `60c119070af798ff7d00bdf80fb7c21dbca731cf98622297b37a39e059e68ca9` | as sent | `60c119070af798ff7d00bdf80fb7c21dbca731cf98622297b37a39e059e68ca9` |
| `butterfly-info.png` | Butterfly Catch: a round blue button with a white i (the explainer) | `ui/info.png` 187 × 186 `98a862df3133fd4d194124360bed8fdfe26dcb6c0ffd69e68e758373e2c78eb2` | as sent | `98a862df3133fd4d194124360bed8fdfe26dcb6c0ffd69e68e758373e2c78eb2` |
| `butterfly-fill.png` | Butterfly Catch: a mint green bar (the bar's fill) | `ui/fill.png` 720 × 70 `9bad58fde49acaa6219de1ff9c410d359b9f26a55f5dcc3142ea666388f5f24c` | as sent | `9bad58fde49acaa6219de1ff9c410d359b9f26a55f5dcc3142ea666388f5f24c` |
| `butterfly-track.png` | Butterfly Catch: a dark plum groove in a gold line (the bar's track) | `ui/track.png` 720 × 70 `2ef862455a46ba47b089600a7bce1c530473587982914f5dcdeb11a1ee7d851d` | as sent | `2ef862455a46ba47b089600a7bce1c530473587982914f5dcdeb11a1ee7d851d` |
| `butterfly-pill.png` | Butterfly Catch: a cream pill in a gold rim (the goal's plaque) | `ui/pill.png` 1193 × 197 `5d91991de4277aa6444efdde6ac58ec9df147c0959e4f47d722cafb46cb4b59c` | as sent | `5d91991de4277aa6444efdde6ac58ec9df147c0959e4f47d722cafb46cb4b59c` |
| `butterfly-stock.png` | Butterfly Catch: three nets fanned out, blue, green and violet (the nets left) | `ui/stock.png` 364 × 270 `0faff93ebb9a9574c0e577d50db57e09598b4acdfd800353a398887b11dd2a95` | as sent | `0faff93ebb9a9574c0e577d50db57e09598b4acdfd800353a398887b11dd2a95` |
| `butterfly-tray.png` | Butterfly Catch: a plum plinth with a gold edge and leaves at its ends (the tray under the nets) | `ui/tray.png` 1230 × 270 `acebe969d14dd1a1a5d0b0a1e2c065cf65db19eb2ac58c69e63365ea59d5b772` | as sent | `acebe969d14dd1a1a5d0b0a1e2c065cf65db19eb2ac58c69e63365ea59d5b772` |
| `bubble-butterfly.png` | Butterfly Catch: an orange and a blue butterfly over a blue net (Home's Butterfly bubble) | `ui/home.png` 512 × 512 `61bab7f4c3544a3d6caaf970963d9ae8432976108ccd32b213a8954cd0542af9` | as sent | `61bab7f4c3544a3d6caaf970963d9ae8432976108ccd32b213a8954cd0542af9` |
| `butterfly-background.jpg` | Butterfly Catch: a violet valley at night under a full moon, glowing bellflowers, ferns and fireflies at its sides (the page's field) | `night.png` 898 × 1751 `48b550d55a9cbcee60148a012c4ee4dd37c305400a86e8ab7d1bc4d02c25a120` | 898 × 1751 JPEG | `35edc2e63ef6aca245e74d89a66c928e1d53025a53d852c9b80b5d59c45cddb8` |
| `flowerpop-pad.png` | Flower Pop: a round lily pad with a notch, light green with fine veins (a cell of the pond) | `art/pad.png` 438 × 437 | as sent | `06f30b408ccfdf3216548761f906a356ae2c2f15b2fae0587a99173e91180291` |
| `flowerpop-ring.png` | Flower Pop: a thin gold ring (round the chosen flower) | `art/ring.png` 512 × 512 | as sent | `da0abbb7398ca3a85c81edad531cea003036ec7e7febfa5d3e92b05a8fa0e0bd` |
| `flowerpop-arrow.png` | Flower Pop: a small gold arrowhead (along the chosen flower's rays) | `art/arrow.png` 128 × 100 | as sent | `cb9683aa5102c7228fb7fa8aaba195bba359939ea5ee58ece688164bbd98f222` |
| `flowerpop-drop.png` | Flower Pop: a glossy blue water drop (from the can to the flower) | `art/drop.png` 178 × 240 | as sent | `a267fa395615fb8150397ee823120629bace4c91fcd12b3ae5c838247937169c` |
| `flowerpop-can.png` | Flower Pop: a mint green watering can with gold trims and a drop on its side (the cans) | `art/can.png` 436 × 264 | as sent | `4cbdc802b8d52d9dc0ead1dc8adea7c572022962f9a0382bbd455b53943a9297` |
| `flowerpop-petal.png` | Flower Pop: a pink sakura petal (the rays, the bursts and the wave) | `art/petal.png` 238 × 208 | as sent | `872cf0bc86da38772d8f3d177d1623586e65fe42096f3642d1e81be4d0c2a24a` |
| `flowerpop-pill.png` | Flower Pop: a cream pill in a gold rim (the plaques) | `art/pill.png` 1147 × 208 | as sent | `79623d59c5e8242490d1828f67dc7c06c5c9e24a29f3b25682c8a4203cd7f1aa` |
| `flowerpop-title.png` | Flower Pop: an orange wooden plank with pink flowers and leaves on top (the title's sign) | `art/title.png` 731 × 242 | as sent | `146a2f8996121a39088da03858b5a8f09994d9465d3d812b7281ead464f61052` |
| `flowerpop-track.png` | Flower Pop: a dark plum groove in a gold line (the bar's track) | `art/track.png` 640 × 66 | as sent | `55d4561f7150e0adb1c5826c54aeb687b553c81f02b1b5253f2d39095bfc6604` |
| `flowerpop-fill.png` | Flower Pop: a green bar (the bar's fill) | `art/fill.png` 640 × 66 | as sent | `77241c311ed25831e8cc530b7bfb274eda3c63fec252414cf6e2f025be57a14b` |
| `flowerpop-koi-a.png` | Flower Pop: an orange and white koi seen from above | `art/koi_a.png` 162 × 298 | as sent | `ca81c6d942deef7272675b0aff0ee827571592d1164a08e847135870453b6431` |
| `flowerpop-koi-b.png` | Flower Pop: a red, white and black koi seen from above | `art/koi_b.png` 162 × 295 | as sent | `ec59ab10ca349bd79099050a2fbc515b7818861e0c42e2a0b9bb33d2752cb742` |
| `bubble-flowerpop.png` | Flower Pop: pink, yellow and blue flowers on a lily pad by a mint watering can (Home's Flower Pop bubble) | `art/home.png` 512 × 512 | as sent | `242283fbc1ce602ec301d3e089e86ae5f73413f2a99d3386c22440b2cc474c7a` |
| `flowerpop-pond.jpg` | Flower Pop: a teal pond under sakura with a red bridge, stone lanterns, mossy rocks and pink blossom at its corners (the page's ground) | `art/pond.png` 933 × 1686 | 933 × 1686 JPEG | `23fe3c0b0360b7acc1340e4144085ffef50005ecb95e0cf2c5af82fc267a7061` |
| `flowerpop-flower-P.png` | Flower Pop: a pink, four rays (up, right, down, left) flower composed from his blade, shine and core (type P) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #ff4093 | 512 × 512 | `9e85502e1532f3f41b5b3169eb9a98975058fe4886a1ed1f842b847054c36211` |
| `flowerpop-flower-Y.png` | Flower Pop: a yellow, the four diagonals flower composed from his blade, shine and core (type Y) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #ffdb22 | 512 × 512 | `516bf9e61cc52d45aadc90fe40e7f4a9f8df5b4a71c7b40ffb4714989b813296` |
| `flowerpop-flower-B.png` | Flower Pop: a blue, left and right flower composed from his blade, shine and core (type B) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #1dcfff | 512 × 512 | `505ab63de271b5474d789b89bd4c762d442eb0826952f0f35672bdbb456a7eef` |
| `flowerpop-flower-V.png` | Flower Pop: a violet, up and down flower composed from his blade, shine and core (type V) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #b361ff | 512 × 512 | `66dea2811c3438554249eb97a5eaabd0b32a03b4bd6456b831ed44dee26b6a08` |
| `flowerpop-flower-G.png` | Flower Pop: a gold, all eight rays flower composed from his blade, shine and core (type G) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #ffad13 | 512 × 512 | `3798333cef137f7a0e33cbea3ffc6384daccbc81b0c12154a678c5be859a2e7d` |
| `flowerpop-flower-D.png` | Flower Pop: a mint, up-right and down-left flower composed from his blade, shine and core (type D) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #3ae5ad | 512 × 512 | `22bfcbfb9115717d8e005e53bddc06d520a288e6831f741ddfe4a40a6eeac755` |
| `flowerpop-flower-L.png` | Flower Pop: a orange, up and right flower composed from his blade, shine and core (type L) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #ff804c | 512 × 512 | `c3181c9576385bb8b23bbe9b57acc45530488144047e161eda6650abcb1f96d9` |
| `flowerpop-flower-T.png` | Flower Pop: a rose, left, up and right flower composed from his blade, shine and core (type T) | `art/blade.png`, `blade_slim.png`, `shine.png`, `core.png` by his compose.js, colour #ff5d68 | 512 × 512 | `001061cc5d23ea8cc5e95ff75903fd3b9768f68f7ee31d56ed5c2110e520a620` |
| `treasure-chest-small-closed.png` | Treasure Trail: a small wooden chest with brass bands, closed (the first region's chest) | `Chests/SmallClosed.png` 470 × 417 `6736a70ca93e8f1b901eb9727756bb8c234f1e7ec3974644e852fb9996f87deb` | as sent | `6736a70ca93e8f1b901eb9727756bb8c234f1e7ec3974644e852fb9996f87deb` |
| `treasure-chest-small-open.png` | Treasure Trail: the small chest open, full of gold coins | `Chests/SmallOpen.png` 468 × 417 `52418b75f0812dfffc4d918cfe2b3520122d25b6c06dcf8e27372c0e5c1ac6b1` | as sent | `52418b75f0812dfffc4d918cfe2b3520122d25b6c06dcf8e27372c0e5c1ac6b1` |
| `treasure-chest-medium-closed.png` | Treasure Trail: a purple chest with gold bands and a violet gem, closed (the second region's chest) | `Chests/MediumClosed.png` 470 × 420 `9d4d48759dbc98aff7521f274df62a092612b3bb90378967d0088ac98df12e8d` | as sent | `9d4d48759dbc98aff7521f274df62a092612b3bb90378967d0088ac98df12e8d` |
| `treasure-chest-medium-open.png` | Treasure Trail: the purple chest open, full of gold coins | `Chests/MediumOpen.png` 468 × 420 `0a6fe2e81a4d98c78c95f49f1b9140ce3fa6f5068a6e3fe30c31dcc6a2d9fed0` | as sent | `0a6fe2e81a4d98c78c95f49f1b9140ce3fa6f5068a6e3fe30c31dcc6a2d9fed0` |
| `treasure-chest-grand-closed.png` | Treasure Trail: a big red and gold chest with a ruby, closed (the grand chest) | `Chests/GrandClosed.png` 470 × 430 `bfdd6d14a07ff56450d89343b2e4bd7598aad490a3ac2c94f18114439b948e85` | as sent | `bfdd6d14a07ff56450d89343b2e4bd7598aad490a3ac2c94f18114439b948e85` |
| `treasure-chest-grand-open.png` | Treasure Trail: the grand chest open, heaped with gold coins | `Chests/GrandOpen.png` 468 × 430 `07d22aa94ba77497a75d7cbcea70b27d3af90226ace7914b46fa5d4d55017e3e` | as sent | `07d22aa94ba77497a75d7cbcea70b27d3af90226ace7914b46fa5d4d55017e3e` |
| `treasure-bridge.png` | Treasure Trail: a short rope-and-plank footbridge (between the path's platforms) | `Core/Bridge.png` 382 × 555 `9f8185d9743678980cb5a3a0279dd6af9540636d0a85824466b88c4ad284d1a2` | as sent | `9f8185d9743678980cb5a3a0279dd6af9540636d0a85824466b88c4ad284d1a2` |
| `treasure-die.png` | Treasure Trail: a lilac die with purple pips (the dice's icon) | `Core/Die.png` 471 × 484 `0f04280e133464014d99009df80b2aeb6312b77d25d729edf9916cd221e8c97c` | as sent | `0f04280e133464014d99009df80b2aeb6312b77d25d729edf9916cd221e8c97c` |
| `treasure-face-1.png` | Treasure Trail: the die showing one (a roll's result) | `Core/Face1.png` 591 × 572 `5da459df298de0697c9888070598c47ab3c7793a4ca9d7da79061bb5221af8d4` | as sent | `5da459df298de0697c9888070598c47ab3c7793a4ca9d7da79061bb5221af8d4` |
| `treasure-face-2.png` | Treasure Trail: the die showing two | `Core/Face2.png` 591 × 572 `e591a3f6be65e1933f2a95d68f1cfe9596fbd7b84bc9063172e74316ed62f9a0` | as sent | `e591a3f6be65e1933f2a95d68f1cfe9596fbd7b84bc9063172e74316ed62f9a0` |
| `treasure-face-3.png` | Treasure Trail: the die showing three | `Core/Face3.png` 591 × 572 `c48d6385f4501207ebcea23ac800c326548c6048d94e7fd12f3e13054a5712ca` | as sent | `c48d6385f4501207ebcea23ac800c326548c6048d94e7fd12f3e13054a5712ca` |
| `treasure-face-4.png` | Treasure Trail: the die showing four | `Core/Face4.png` 591 × 572 `23b1ae69dd8f40ed1c1e234e7c5a0ffb10a2aebf9998823b728c062fdd5eaf7e` | as sent | `23b1ae69dd8f40ed1c1e234e7c5a0ffb10a2aebf9998823b728c062fdd5eaf7e` |
| `treasure-fog.png` | Treasure Trail: a soft white band of sea mist (the horizon's fog) | `Core/Fog.png` 2172 × 465 `7ecca0c09dc71f557ff2101b0592158f6c120c1bc73587a4566a1de12e8fcab8` | 1536 × 329 | `314cb5e6f0123f9a7edb5605aa8bddf51e3fc6f475a01093c89605c087742a85` |
| `bubble-treasure.png` | Treasure Trail: Twig the pirate beside an open treasure chest (Home's Treasure bubble) | `Core/HomeArt.png` 539 × 657 `b72a6303609435557979145edde35b0365d3f360999eb215a66197947ed3a8c3` | as sent | `b72a6303609435557979145edde35b0365d3f360999eb215a66197947ed3a8c3` |
| `treasure-logo.png` | Treasure Trail: "Treasure Trail" on a wooden sign with leaves (the logo, whole) | `Core/Logo.png` 1881 × 588 `0a50db7816fbd0c26878ac69319ab453a10d8862c6a8cf9f96c1dd7549959790` | 1536 × 480 | `10d6cb2e468fc6046228628617a232f03469e507749dd72b8316e1dad2ea4e76` |
| `treasure-platform.png` | Treasure Trail: a round wooden platform with a sandy top (a cell of the path) | `Core/Platform.png` 574 × 428 `28c6c95fd78884ff42f7c01a1de0c6e03e5b434f636c988a8ec15943e934e894` | as sent | `28c6c95fd78884ff42f7c01a1de0c6e03e5b434f636c988a8ec15943e934e894` |
| `treasure-scroll.png` | Treasure Trail: a rolled-open treasure map with an X (the map's button) | `Core/Scroll.png` 559 × 489 `3ca55884697585750d03b1a37d8a42a74261c610e4e525d20938baf8814470b1` | as sent | `3ca55884697585750d03b1a37d8a42a74261c610e4e525d20938baf8814470b1` |
| `treasure-twig-idle.png` | Treasure Trail: Twig in a pirate hat and red scarf, standing (idle) | `Core/TwigIdle.png` 569 × 577 `a5a056bfecd38ff4b53c0ea79885fb74e236a63ec367d000adf6baea204ccbbb` | as sent | `a5a056bfecd38ff4b53c0ea79885fb74e236a63ec367d000adf6baea204ccbbb` |
| `treasure-twig-wave.png` | Treasure Trail: Twig the pirate waving | `Core/TwigWave.png` 543 × 577 `6883cf4c39a0969abaae0c8fb046ab60f0abea6d5ae060a9a9053de282b61f34` | as sent | `6883cf4c39a0969abaae0c8fb046ab60f0abea6d5ae060a9a9053de282b61f34` |
| `treasure-twig-jump.png` | Treasure Trail: Twig the pirate in mid-jump | `Core/TwigJump.png` 734 × 849 `99f9bd96b63318c32998c7a7d020ecfe462f7e3d7eacee4845a0ca113ba62019` | as sent | `99f9bd96b63318c32998c7a7d020ecfe462f7e3d7eacee4845a0ca113ba62019` |
| `treasure-twig-joy.png` | Treasure Trail: Twig the pirate cheering, arms up (joy) | `Core/TwigJoy.png` 695 × 849 `ba88cc2480bf5c13b64c305e76be9b51ea5b6e6957cb225baa8a77648a257a18` | as sent | `ba88cc2480bf5c13b64c305e76be9b51ea5b6e6957cb225baa8a77648a257a18` |
| `treasure-unknown.png` | Treasure Trail: a wooden question-mark sign (a prize not shown yet) | `Core/Unknown.png` 433 × 612 `f9dd7e3054255a5138cf0fe1d9a505e11bd6cdea8ad73bcc5ddf10fd41a5cdd0` | as sent | `f9dd7e3054255a5138cf0fe1d9a505e11bd6cdea8ad73bcc5ddf10fd41a5cdd0` |
| `treasure-island-bay.png` | Treasure Trail: a sandy island with palms and flowers (Tropical Bay's reward island) | `Islands/BayIsland.png` 1218 × 645 `f1eb26f010474d02d142ada86d8d2311b1a3ae1403e3df0a7556a0e772858ecc` | as sent | `f1eb26f010474d02d142ada86d8d2311b1a3ae1403e3df0a7556a0e772858ecc` |
| `treasure-island-cove.png` | Treasure Trail: a pirate island with lanterns and flags (Pirate Cove's reward island) | `Islands/CoveIsland.png` 1218 × 609 `f2c7e14b34fa2c5d499299e0ac94beb882fcdd547a6a4d6f19ba753bc34f970e` | as sent | `f2c7e14b34fa2c5d499299e0ac94beb882fcdd547a6a4d6f19ba753bc34f970e` |
| `treasure-island-moon.png` | Treasure Trail: a moonlit island with palms, lanterns and skull flags (Moonlight Sea's reward island) | `Islands/MoonIsland.png` 1254 × 723 `575733f3fe45417e6f75b56187006d0baee369de8076c9c54fe085a2dfaf72f5` | as sent | `575733f3fe45417e6f75b56187006d0baee369de8076c9c54fe085a2dfaf72f5` |
| `treasure-map-bay.png` | Treasure Trail: a small palm island with a chest (Tropical Bay on the map) | `Map/BayMini.png` 966 × 504 `f9ebf36fb42faadec83c144d81c7d970ec0d0367d061e7287eeb71ffd56b7538` | as sent | `f9ebf36fb42faadec83c144d81c7d970ec0d0367d061e7287eeb71ffd56b7538` |
| `treasure-map-cove.png` | Treasure Trail: a skull rock with a pirate ship (Pirate Cove on the map) | `Map/CoveMini.png` 966 × 511 `30f282426d156bde3b1024e6fa794611f19af7175afe2acc0a0499940679590a` | as sent | `30f282426d156bde3b1024e6fa794611f19af7175afe2acc0a0499940679590a` |
| `treasure-map-moon.png` | Treasure Trail: a purple night island under a crescent moon (Moonlight Sea on the map) | `Map/MoonMini.png` 966 × 521 `ce7897ecc3d68efd484526a53741d914ebcc6bb0d3202c2dcb5f188872a68d69` | as sent | `ce7897ecc3d68efd484526a53741d914ebcc6bb0d3202c2dcb5f188872a68d69` |
| `treasure-map-cross.png` | Treasure Trail: a red X (the final goal on the map) | `Map/Cross.png` 376 × 372 `fe05396911246eca8eb684df5bb0a5a60377e1a7cb4d0e9475918d82592d1b7e` | as sent | `fe05396911246eca8eb684df5bb0a5a60377e1a7cb4d0e9475918d82592d1b7e` |
| `treasure-map-marker.png` | Treasure Trail: a red map pin with Twig's face (where Twig is on the map) | `Map/Marker.png` 381 × 372 `e4752fa1be4dce41b99aa3b4bb2c952015516c47c7bf72065c762a938f577520` | as sent | `e4752fa1be4dce41b99aa3b4bb2c952015516c47c7bf72065c762a938f577520` |
| `treasure-map-parchment.png` | Treasure Trail: an old parchment scroll with a sea and a compass drawn on it (the map) | `Map/Parchment.png` 964 × 1632 `3ed0053807e0b3c2700bdfc421407eaa7a70dad04dfbfe089f1c6433b8674b92` | 907 × 1536 | `ea89c1be0fe340026bec7d5fa8f10330ed2a693b3604d107cc136263d053e8c6` |
| `treasure-ship.png` | Treasure Trail: a small pirate ship with a skull flag (sailing in the day's regions) | `Sea/Ship.png` 384 × 395 `cd19b4943b4dd31c474882fb5fee86a7cc815738eba2091d522e09cb55d02c22` | as sent | `cd19b4943b4dd31c474882fb5fee86a7cc815738eba2091d522e09cb55d02c22` |
| `treasure-shore.png` | Treasure Trail: the shore round the sea: palms, rocks, flowers, coral and starfish at both sides (one transparent layer) | `Sea/Shore.png` 887 × 1774 `008d7690a89c9d90a668cf7353327cd5abe2811e871be80cc17872905249ed01` | 768 × 1536 | `013c3b040b73b695fac6e9bd3c06417021986cdf496e18d900944de12201e195` |
| `treasure-sea-bay.jpg` | Treasure Trail: a bright turquoise lagoon under a blue sky with clouds and green islands (Tropical Bay's sea) | `Sea/Bay.png` 887 × 1774 `688f6619b871ec8d46a25d24b7bc58642f53dd497ad42aea53a9ca120f5b118d` | 887 × 1774 JPEG | `4f7ef1598ddec55ab40c4916b8d492539dade69c68ccce91de32b6ce4a3b66c3` |
| `treasure-sea-cove.jpg` | Treasure Trail: a turquoise sea with a skull rock and cliffs on the horizon (Pirate Cove's sea) | `Sea/Cove.png` 887 × 1774 `06fefdb6524a6afe9bfd536e7bcf1d9e6be61937f777c931cec6e8dccfbcda20` | 887 × 1774 JPEG | `e595f04eed28a60f1100bbbe932ba1740909746a8f184234c85c53d05c2f0504` |
| `treasure-sea-moon.jpg` | Treasure Trail: a deep blue sea at night under a full moon (Moonlight Sea's sea) | `Sea/Moon.png` 887 × 1774 `74bd36bf683a3d1f0e731d6a062dbc09d4c096ad6718c30a0d08af7b7ac41625` | 887 × 1774 JPEG | `073abe8e647f29146e69bf8ae6ecf3b3ff71fc93455120a0506ad68e32db4223` |
| `bloomrewards-chip-active.png` | Bloom Rewards: a glossy gold round node with green leaves at its sides (the next milestone's node) | `Chip_Active.png` `8d13a9a984538f7859c9456f4b4b2c2a335fece91fba00d7d83e9e4e58041df2` | as sent | `8d13a9a984538f7859c9456f4b4b2c2a335fece91fba00d7d83e9e4e58041df2` |
| `bloomrewards-chip-claimed.png` | Bloom Rewards: a glossy lime green round node (a granted milestone's node) | `Chip_Claimed.png` `dd9973581bea66a065ecf646b8b4f4cf14f7336c2eb8c705b6c6608292cb71cf` | as sent | `dd9973581bea66a065ecf646b8b4f4cf14f7336c2eb8c705b6c6608292cb71cf` |
| `bloomrewards-chip-locked.png` | Bloom Rewards: a pale cream round node (a milestone ahead) | `Chip_Locked.png` `0da5b81a38e53cb36c76e1e77f7a9e733ea3a3ff7078300b05bf1e51fcf4d176` | as sent | `0da5b81a38e53cb36c76e1e77f7a9e733ea3a3ff7078300b05bf1e51fcf4d176` |
| `bloomrewards-well.jpg` | Bloom Rewards: a deep green panel with faint leaves at its sides (the well behind the track and the cards) | `Track_Green.png` `bb38ce5a3f54e435da0ec09d49ab4422557d446c5f1084406a7e7d3a0052cb42` | 1122 × 1402 JPEG | `d70d65a212116b0060ec15a9e881a7f77709d966c5194bdee04015befd86e28e` |
| `bloomrewards-card.png` | Bloom Rewards: a cream rounded card with a raised rim (the popup's card; every popup's since the owner's word of 2026-12-22) | `card.webp` `06dbc8f1a5bd763be538b49635be05b75626c07e99cf9afeb52179b5e995c8ab` | near-clear specks cleared, cut to its box, 966 × 1452 | `d909d948ceccbf09c9e15a7e49a4954fe4ca1d622587d44cb1c6642a69323a91` |
| `bloomrewards-card-cream.png` | Reward popups: a cream reward card (a card not claimed yet; the owner's word of 2026-12-22) | `Reward_Locked.png` `6ff13f2429eae3f370846fc38a9aab3dc9bc9a231d870b413240763a2447382f` | the same pixels, PNG optimized, 1120 × 368 | `d12e180fc749e5c6f1924d0a682c62c0ef7cfafd1c6e1088017f786c69dd2d3f` |
| `bloomrewards-card-claimed.png` | Reward popups: a light green reward card (a claimed one; the owner's word of 2026-12-22) | `Reward_Claimed.png` `ff5bbada1010d763a8a1cb46b6649f7b482f495494f8200f79305eb5c0b5d89d` | the same pixels, PNG optimized, 1120 × 368 | `b973d998c46ef2d17690cc56b023d814e98dfb9d40e0380fc95cd91a0e4edfe4` |
| `bloomrewards-well-sand.jpg` | Reward popups: Bloom Rewards' well with faint leaves in neutral sand (the mini-games' stages; the owner's word of 2026-12-22) | `Track_Green.png` `bb38ce5a3f54e435da0ec09d49ab4422557d446c5f1084406a7e7d3a0052cb42` | its brightness mapped onto a sand ramp, JPEG 90 (tools/bloom-pass/recolour_cards.py), 1122 × 1402 | `163d4cc14b6b40bbf7c9fff8b2ad1c1e56f7f4bf89b2d8c322bc63ff10e5a6a5` |
| `bloompass-logo.png` | Bloom Pass: "Bloom Pass" on a wooden sign with two red roses and a cream heart, "Sweet Hearts" on a red ribbon (the pass' logo) | `logo.png` `9d23c8740198d5fdfc136f8cdbb392e778179e8b4ab40930c8782c78a0ceff67` | specks off its solid part cleared, cut to its box, 1024 × 516 | `e8606ea7664d2c180704ac86dcb79be3f42dc7a78d309d0cfc19654d0ede9699` |
| `bubble-bloompass.png` | Bloom Pass: a golden ticket with a red heart with white wings (Home's pass bubble) | `ticket.png` `545b4d85001e1d89e8764d6d19c6f3337298f0e113b05daec55ef888ccd94528` | specks off its solid part cleared, cut to its box, 640 × 415 | `f3bdb30c43c4985999b29942a536353a019bcb419a5cd034a465457bd433cf2f` |
| `bloompass-header.jpg` | Bloom Pass: Bloom as a cupid with white wings holding a letter with a heart, in a blossoming garden with a heart arch at sunset (the page's header scene) | `header.png` `47cdca93df2f04393b072760f476fcf613c1547ae3e0b8fa4139fd640a26c996` | 1860 × 845 JPEG | `ce42086a554b61a0abc535d8b281514acc6796dfd316c97004c565fa66b205ba` |
| `bloompass-card-free.png` | Bloom Pass: Bloom Rewards' gold card in crimson (the free row's card; the owner's word of 2026-12-21) | `Reward_Active.png` `a11a4d538a34337294e96921200448e5c4dc595df90677d65c3ef4228ce0f973` | its brightness mapped onto a crimson ramp, the alpha kept (tools/bloom-pass/recolour_cards.py), 1120 × 368 | `8bba476d0f932b3dc2ae708773162b942a982076f7d2346f1c248ac0c97c9fbb` |
| `bloompass-card-premium.png` | Bloom Pass: Bloom Rewards' gold card in a deeper, yellower gold (the premium row's card; the owner's words of 2026-12-21, "more golden", "less orange") | `Reward_Active.png` `a11a4d538a34337294e96921200448e5c4dc595df90677d65c3ef4228ce0f973` | its brightness mapped onto a gold ramp, the alpha kept (tools/bloom-pass/recolour_cards.py), 1120 × 368 | `79d6c79231448e96ca14ecacd35e38a06d0d02be5fc32a340a7055ed231ee63a` |
| `bloompass-pill-free.png` | Bloom Pass: "Free" over the free cards, the game's cream pill in their crimson (the owner's word of 2026-12-25, "so it does not draw attention to itself") | `ui9-pill-cream.png` `8897ea17819e734cbaca712b0a88a523ec95cbd2e9fa619edba2aa78d6a9bf39` | its brightness mapped onto a crimson ramp, the alpha kept (tools/bloom-pass/recolour_cards.py), 1024 × 280 | `26563a98a9816a7d712642d989bdca87efb2e19b2b97728c7514343e4d2e4761` |
| `bloompass-well.jpg` | Bloom Pass: a deep red panel with faint hearts (the well behind the rows) | `hearts-background.png` `b4813bb8d24cd9d29acf488ac7109d950b236943d50e1cd24ae2a909b0c6883f` | 1122 × 1402 JPEG | `7f3ee0913f3989df694d6f1d23af37a34c9a05331227ff5a39b2633e8d876cd4` |
| `gardenrace-racer-sprig.png` | Garden Race: Sprig riding a yellow snail with a red scarf (the player's racer) | `Racers/Sprig.png` `52a334e1dcbc6bf59594b34d4908bbc7a5e3dea3cbd31c1f5478b1f022a50aa5` | as sent | `52a334e1dcbc6bf59594b34d4908bbc7a5e3dea3cbd31c1f5478b1f022a50aa5` |
| `gardenrace-racer-bloom.png` | Garden Race: Bloom riding a pink snail (a racer) | `Racers/Bloom.png` `9cda8e156966278fbfc9c2a9f956127b7610fc4118bd79b3350dd1890d660093` | as sent | `9cda8e156966278fbfc9c2a9f956127b7610fc4118bd79b3350dd1890d660093` |
| `gardenrace-racer-drop.png` | Garden Race: Drop riding a blue snail (a racer) | `Racers/Drop.png` `762d29e58c66e9104fe37ff790221d40f0a3dc4503022325e354e990b4982b17` | as sent | `762d29e58c66e9104fe37ff790221d40f0a3dc4503022325e354e990b4982b17` |
| `gardenrace-racer-twig.png` | Garden Race: Twig riding a yellow snail (a racer) | `Racers/Twig.png` `80624904f022dfbe913e7fa20fbc6dcc4e988ff35b81ab0f364b5cfa7142381e` | as sent | `80624904f022dfbe913e7fa20fbc6dcc4e988ff35b81ab0f364b5cfa7142381e` |
| `gardenrace-racer-berry.png` | Garden Race: a strawberry hero riding a purple snail (a racer) | `Racers/Berry.png` `9b1ac9bb5dea0885b783c775e88474032adbe4038247eb894b98a5fbedb24445` | as sent | `9b1ac9bb5dea0885b783c775e88474032adbe4038247eb894b98a5fbedb24445` |
| `gardenrace-racer-blueberry.png` | Garden Race: a blueberry hero riding a snail (a spare racer) | `Racers/Blueberry.png` `e5ca00814c488a091b0b36d49ab9cbcd18143342f03f18ca4c8bb14f43458417` | as sent | `e5ca00814c488a091b0b36d49ab9cbcd18143342f03f18ca4c8bb14f43458417` |
| `gardenrace-chest-gold.png` | Garden Race: a gold chest with laurels and the number 1 (the first place's prize) | `Rewards/Gold.png` `ee27ac025dd539639c8e528665bf09cc498b7baf0599558fb4d6a44be7d7ff65` | as sent | `ee27ac025dd539639c8e528665bf09cc498b7baf0599558fb4d6a44be7d7ff65` |
| `gardenrace-chest-silver.png` | Garden Race: a silver chest with the number 2 (the second place's prize) | `Rewards/Silver.png` `9560dd58bcc5b77e481439372df556aa98a18eb6ca7c11a01775886ae943a6d1` | as sent | `9560dd58bcc5b77e481439372df556aa98a18eb6ca7c11a01775886ae943a6d1` |
| `gardenrace-chest-bronze.png` | Garden Race: a bronze chest with the number 3 (the third place's prize) | `Rewards/Bronze.png` `f3a7ed4fe20b58bbf3859034471d5396a11560eb2e238bae57f675c30cadd57f` | as sent | `f3a7ed4fe20b58bbf3859034471d5396a11560eb2e238bae57f675c30cadd57f` |
| `gardenrace-snail.png` | Garden Race: a small orange snail (the race's score icon) | `UI/Snail.png` `a875cc5f774b0d565cb33f707061a4f4950094907419bf13666a49ebcc550a53` | as sent | `a875cc5f774b0d565cb33f707061a4f4950094907419bf13666a49ebcc550a53` |
| `gardenrace-fire.png` | Garden Race: a flame (the win streak's title) | `UI/Fire.png` `0f4ebf2b2316ec2d7251f1d38408acf3c4e0ed953328494eef8b83ea816a5cf1` | as sent | `0f4ebf2b2316ec2d7251f1d38408acf3c4e0ed953328494eef8b83ea816a5cf1` |
| `gardenrace-pointer.png` | Garden Race: a small yellow arrow pointing down (over the player's racer) | `UI/Pointer.png` `f1dd057b94216d1189fe546eea9cb87409620a172c4ea26d6c438254867fdfd1` | as sent | `f1dd057b94216d1189fe546eea9cb87409620a172c4ea26d6c438254867fdfd1` |
| `gardenrace-dust.png` | Garden Race: a puff of dust (behind a racer) | `FX/Dust.png` `367ccaac497a136d50212f2d64ccd485abeb1ee330380f4c0b6c71cb21830cce` | as sent | `367ccaac497a136d50212f2d64ccd485abeb1ee330380f4c0b6c71cb21830cce` |
| `gardenrace-player.png` | Garden Race: a cream name plaque with leaves (a racer's row) | `UI/Player.png` `583274630cd552ae5f90c1ce354e21f7257cf2678017cd2de86e6b61aef160ea` | as sent | `583274630cd552ae5f90c1ce354e21f7257cf2678017cd2de86e6b61aef160ea` |
| `gardenrace-you.png` | Garden Race: a green name plaque with leaves (the player's row) | `UI/You.png` `bb2f3e33bf99ecca5652c3b3f7c24ca585705108440204fc5ff9fd5ef6d5adc2` | as sent | `bb2f3e33bf99ecca5652c3b3f7c24ca585705108440204fc5ff9fd5ef6d5adc2` |
| `gardenrace-place1.png` | Garden Race: a gold medal disc (place 1) | `UI/Place1.png` `88a296cacee8be4b1166d0f4ab09df138a2b8e96cd6d9250ec19170a14f148ff` | as sent | `88a296cacee8be4b1166d0f4ab09df138a2b8e96cd6d9250ec19170a14f148ff` |
| `gardenrace-place2.png` | Garden Race: a silver medal disc (place 2) | `UI/Place2.png` `dcdb6c63cba00a6ccf88fc6b77a7d1c84f51178c632cf0457d3d327242304957` | as sent | `dcdb6c63cba00a6ccf88fc6b77a7d1c84f51178c632cf0457d3d327242304957` |
| `gardenrace-place3.png` | Garden Race: a bronze medal disc (place 3) | `UI/Place3.png` `721964812ef080b56acc090291b3034750c97d77dd9f6b8a8eb943006fd0568a` | as sent | `721964812ef080b56acc090291b3034750c97d77dd9f6b8a8eb943006fd0568a` |
| `gardenrace-goal.png` | Garden Race: a cream plaque with leaves at its ends (the goal's line) | `UI/Goal.png` `9e67d760eae65e2be86c936fc4a68b804846be04504a6152394b44fdad8006bf` | as sent | `9e67d760eae65e2be86c936fc4a68b804846be04504a6152394b44fdad8006bf` |
| `gardenrace-streak-done.png` | Garden Race: a green arrow slot (a multiplier reached) | `UI/StreakDone.png` `2ac79334c48280b83e2a00b01b100e39a1afec608b8d9b793fa5aa33fa6901e7` | as sent | `2ac79334c48280b83e2a00b01b100e39a1afec608b8d9b793fa5aa33fa6901e7` |
| `gardenrace-streak-current.png` | Garden Race: an orange arrow slot (the current multiplier) | `UI/StreakCurrent.png` `12b141cadb4c78238020cd5eda28cf9696c78e2f311b9f8061533512f6a2e9f7` | as sent | `12b141cadb4c78238020cd5eda28cf9696c78e2f311b9f8061533512f6a2e9f7` |
| `gardenrace-streak-next.png` | Garden Race: a cream arrow slot (a multiplier ahead) | `UI/StreakNext.png` `0b4ca04aabfb7d5746f348194fe48b022b8e7c49922e3dbef13f6644f3c9e63e` | as sent | `0b4ca04aabfb7d5746f348194fe48b022b8e7c49922e3dbef13f6644f3c9e63e` |
| `gardenrace-footer.png` | Garden Race: a cream panel with a rounded top (the footer) | `UI/Footer.png` `851a02c2131dde184f0c097dd17aedc0e13330323746e88b51b1b2458a63fb0a` | as sent | `851a02c2131dde184f0c097dd17aedc0e13330323746e88b51b1b2458a63fb0a` |
| `gardenrace-timer.png` | Garden Race: a cream pill (the timer) | `UI/Timer.png` `e537c765b5f81c20cf64a4bf70ec3e38154b4a8968cb2d7e4d53ce3c4fb5d683` | as sent | `e537c765b5f81c20cf64a4bf70ec3e38154b4a8968cb2d7e4d53ce3c4fb5d683` |
| `gardenrace-tooltip.png` | Garden Race: a cream speech bubble pointing up (a chest's tooltip) | `UI/Tooltip.png` `6cd5f5a32c0344c46377cb6514b67f2641b4b738b3c0930c5f3d83f8f3fbd901` | as sent | `6cd5f5a32c0344c46377cb6514b67f2641b4b738b3c0930c5f3d83f8f3fbd901` |
| `gardenrace-backdrop.jpg` | Garden Race: a sunny meadow with flowers, a fence and bunting (the scene's top) | `Scene/Backdrop.png` `bb254625e97f8608df0f6a9ebd5305f0e70b63a8c79e695fc0609a325cb5a564` | JPEG 88 at its size | `6b87b2c6787b0ed1596a0fc82e0297bd205d596ba7cae3df8f9963b6781ae6b8` |
| `gardenrace-lanes.jpg` | Garden Race: five dirt lanes between grass strips (the race's lanes) | `Scene/Lanes.png` `6288bab5d19c093fe350e85ff054fe63ffa710fb8dd3403d3c10bfbc9f9dcf30` | JPEG 88 at its size | `eae1d4cfd34b8c04aa5fcd6b2ec43d70a502d00fceb02e986028b5e60d299cf0` |
| `gardenrace-grass.jpg` | Garden Race: grass with flowers (the scene's bottom) | `Scene/Grass.png` `555614d1479a121168d3a21ffad8af4bf526350931ebc96cef83936d576b5a0a` | JPEG 88 at its size | `96f7cdfc09c485975f9da8b201c2bf891835ea0297138046304128e6f7bb5a63` |
| `gardenrace-logo.png` | Garden Race: "Garden Race" on a wooden sign with a flower and a chequered flag (the logo) | `Scene/GardenRace.png` `fe996ba0c534b89328eff7bd86300a5bcefccab48ed75cca0ce9aa80cbc49933` | 1024 px at most | `56028d32b4e7669b38af439430012c582fd41fbc0e9de6665ae4bfd6f97a86cc` |
| `bubble-gardenrace.png` | Garden Race: Sprig on the snail with the chequered flag (Home's race bubble) | `UI/HomeIcon.png` `d31b9d2ed8c9fbfe2b3c70836f84704a93f88101f543e05f3e7bcd37672ad733` | 640 px at most | `bc0f3c87b4911d3e03a82828f54018a10cedec5be1d2db1c4db0c1eca4bcfe14` |
| `balloonbattle-balloon-lime.png` | Balloon Battle: a lime and cream striped hot-air balloon with a wicker basket (the player's) | `Balloons/Lime.png` `3d4202448648f8af10517f59f5a804d2891059cc8272369fbeeb3279f64466ad` | 383 × 484 | `2ad22375c535b2965ae1f9f117e93c0b7b5ef2a4c09751b00e134a2b26e0a115` |
| `balloonbattle-balloon-gold.png` | Balloon Battle: a golden and cream striped hot-air balloon with a wicker basket | `Balloons/Gold.png` `9577db69cb437fc812c5850179cff3b40298ac0ead45f37c9140776a0482d331` | 383 × 484 | `7d2ba7a888a9016a1bdeac45c19a56b47fb941a40a7278a744ebb876370be04c` |
| `balloonbattle-balloon-coral.png` | Balloon Battle: a coral and cream striped hot-air balloon with a wicker basket | `Balloons/Coral.png` `476dc06dcc3327de526ed6e0285c7aa6dd7be63ceb6944fd3836596acad0dd99` | 383 × 484 | `38f18409c0ecff36c74be85f6cc7d8d4407f656619c5ea909374e39626528ae7` |
| `balloonbattle-balloon-violet.png` | Balloon Battle: a violet and cream striped hot-air balloon with a wicker basket | `Balloons/Violet.png` `77ea86d9aa15b28fac0c8520bf44246f005dc8bcc7697eca8d4a90fb13a34e28` | 383 × 484 | `10cb4d51995c32b14c2f086bd1067e6078f96c65de0915b3df12c9f3bfa8c6e5` |
| `balloonbattle-balloon-blue.png` | Balloon Battle: a blue and cream striped hot-air balloon with a wicker basket | `Balloons/Blue.png` `d07925f4aa7716aa4d7284d7e3c365590405ffa8ed1332a031fad090455635da` | 383 × 484 | `f138f408762ffcf693edec54a47d5cb747e293cf9592962dad616ccc120899d6` |
| `balloonbattle-chest-1.png` | Balloon Battle: a red chest with gold bands (the 1st place's) | `Chests/1_Red.png` `51f2abf434856020d534e241dd85d3bbce89ee5b54c77f9db5a727f679a04d5a` | 353 × 279 | `054a5050b1db39946f3dee93bedf758b7ebff31c3576ab4c1b25b13f4dd4d4b5` |
| `balloonbattle-chest-2.png` | Balloon Battle: a blue chest with gold bands (the 2nd place's) | `Chests/2_Blue.png` `a173e1e7d651ad3082e3b0f54b11e8243e3a309d951352b7f5b5418cea003bae` | 353 × 279 | `2d73f2beba367de350ec1c1be0b8fd4541a5f3c635f7d2a2c591a814231d507f` |
| `balloonbattle-chest-3.png` | Balloon Battle: a purple chest with gold bands (the 3rd place's) | `Chests/3_Purple.png` `3dd730557353dc9e9febff69324aa6eb3fb4f13619ab389df2c913f20e0ace2e` | 353 × 279 | `6f8241a14a7aaf7d114e5e63db4fdccb462d08e3db01f85021902903205090f4` |
| `balloonbattle-cloud-tall.png` | Balloon Battle: a tall white cloud | `Clouds/Tall.png` `ab1c294d40bcdb0002fda2b80deb5e1d243978fb1fb44fe0d925b11be7d987d3` | 488 × 299 | `67f013cb158c054b82bdd22505c914eca1b901bdee440f70884419af095942bf` |
| `balloonbattle-cloud-wide.png` | Balloon Battle: a wide white cloud | `Clouds/Wide.png` `8b36d984e4b1f94e23fa433843a3713dbcef4df5457d4132ef13ec3771300bb1` | 529 × 197 | `cba0cb40c0df42ad12139caa5a44bf2c3dee77690f8570f4bbc8de4aef26f197` |
| `balloonbattle-logo.png` | Balloon Battle: the title "Balloon Battle" on a wooden plank with leaves | `Balloon_Battle.png` `e4fad72a0fb3debc8e95a13926b9df3cca05497da1d74c940260ae66486eed62` | 1024 × 260 | `b97f2d7337f01ee54c6c11db3cc127dc384cf14eb1c568f9633f531553ce7980` |
| `bubble-balloonbattle.png` | Balloon Battle: the lime striped balloon (Home's bubble) | `Balloons/Lime.png` `3d4202448648f8af10517f59f5a804d2891059cc8272369fbeeb3279f64466ad` | 383 × 484 | `2ad22375c535b2965ae1f9f117e93c0b7b5ef2a4c09751b00e134a2b26e0a115` |
| `balloonbattle-meadow.png` | Balloon Battle: the green meadow with trees, a cottage and flowers under the sky (the race's start), its top fading into the sky | `Backgrounds/Ground.png` `86ec633ab118900a701cf16d4922b4ed9e61b79b3a8e45666f03a308c1a95b07` | 865 × 764 PNG (its lower 42 %, alpha rising over its top 291 rows) | `0b3fb92c7bb7de24a91a3d372f98ab03c97830e61efff7f097429bfd4e847f7b` |
| `balloonbattle-sky.jpg` | Balloon Battle: the blue sky alone (the page once the balloons have flown up) | `Backgrounds/Sky.png` `71ca37c7fe3f96e63f312cff214ea4f217eecc41b35f08e61641433bd58dd17a` | 865 × 1819 JPEG | `ffef30922699e3ec94b8f370f36fd9fc5913cdf02231c087807cf04c3321f543` |
| `life-heart.png` | Lives: the red heart with the life count on it (Home's lives pill) | `heart.png` `dd4d06eb6bb03c0ff831d4c76505054f661fc465121b7204cbe1e8b9ac78400a` | specks off its solid part cleared, cut to its box, 512 px at most | `00d544ec1ed722b570c8a788d866ae537d96ad98192b2db1bc9f1c6a52ff009c` |
| `life-heart-broken.png` | Lives: the broken heart (a life lost, Out of lives) | `heart-broken.png` `92d76c0cb92c473bb06bc33839ef995145923d6e7116b525e8baee13d4ecc0dd` | specks off its solid part cleared, cut to its box, 512 px at most | `ecda62d42a18096b73acc1c7da4df28b8e4d97f392cb6c3c6ae785e22add8ed1` |
| `slingshot-acorn-sack.png` | a burlap sack full of acorns tied with an orange rope, an acorn drawn on its front (the owner's picture of 2026-12-15, without its two leaves) | `acorn-sack.png` 1536 × 1024 `d5e5d7de46007eaf3835bfd9ed37282597cb27c944dd8aebc99f4367f75ca9fc` | 512 × 493 | `ecde2ea23afcfa8d2097b71a20285334b2e50a32a0a2c4a68344f34a3ef9750e` |
| `slingshot-passage-target.png` | Slingshot+: the round wooden target's boards: seven red and cream planks with studs, lit from the upper left, their thickness under them (the passage between tables, the owner's word of 2026-12-23) | drawn here by `tools/slingshot-skins/passage_sheets.py`, no source picture | 960 × 986 | `432b679486e9e43aca23198e42625066d6127aea1ea00aec6df514174dd8f103` |
| `slingshot-passage-reward.png` | Slingshot+: its middle board in a turned rim, a cream bed for the next reward (the passage between tables, the owner's word of 2026-12-23) | drawn here by `tools/slingshot-skins/passage_sheets.py`, no source picture | 712 × 712 | `6c4559b1a298f107ad5c4c4088dc2434a0641b0c63d30cce852d29db8b02fbc0` |
| `slingshot-passage-eye.png` | Slingshot+: the same board's other side: the red, cream and yellow eye (the passage between tables, the owner's word of 2026-12-23) | drawn here by `tools/slingshot-skins/passage_sheets.py`, no source picture | 712 × 712 | `1bfc651da842730d406ca98bcec026670dd6a72050dff998f69561ccd6dd1990` |
| `slingshot-passage-pieces.png` | Slingshot+: the target broken: eight boards with splintered ends and the eye's two halves, broken along a jagged line off its middle (the passage between tables, the owner's word of 2026-12-23) | drawn here by `tools/slingshot-skins/passage_sheets.py`, no source picture | 900 × 1615 | `b8c7571ce610ce3ccd61eb707e5c12fdbc1526fc0c9724679c5453cf5c798f0d` |
| `slingshot-passage-bits.png` | Slingshot+: small things: a length of rope, four tufts of tall grass, one with a daisy, two torn blades and a daisy's head, five splinters (the passage between tables, the owner's word of 2026-12-23) | drawn here by `tools/slingshot-skins/passage_sheets.py`, no source picture | 966 × 295 | `49fbdbc71b07a2ef8d3f8025ed33671716d2e5f533f3d1067861f36000c1f76e` |
| `slingshot-passage-light.png` | Slingshot+: soft things: a glow, the split the eye breaks along, the target's shade, a reward's ground shade, two puffs of dust, the acorn's streak (the passage between tables, the owner's word of 2026-12-23) | drawn here by `tools/slingshot-skins/passage_sheets.py`, no source picture | 700 × 443 | `eb0aa8be20f47e108fc0d622ecdf2913b68c9d35d188adb620ff43080626f430` |
| `twig-sling.00.png` … `twig-sling.73.png` | Twig seen from behind with his slingshot: at rest, drawing the band back and holding it, the release, the follow-through and back to rest (the video's frames 1–6 left out; frames 67–73 interpolated back to frame 0) (the owner's video of 2026-12-16) | `twig-slingshot.mp4` 724 × 1284, 24 fps, 73 frames `06bc36bd169b9a996f7312b0145b38bfbfa9ddd042316a9c1d8429286ddeea4e` | 74 × 560 × 600 | frame 00 `9f2b5e78b472c6898aeb281bb7e41970d95eb49becd51a15adbb8359050e263c` (since 2026-12-22 the half-clear rim in the figure's own colours; since 2026-12-23 the hat's leaf, which the video cuts at its left edge in frames 11–44, ends in a tip there, and frames 40 and 41 have the clean slingshot of frame 42 in place of the video's torn sparks at the fork's tips) |

## Home after the owner's mockup (2026-12-14)

The owner sent a Home mockup with its elements ("bring today's Home to the mockup, use all these elements; remove the bubbles
without pictures or animations"), then the bottom menu's icons. Each picture was cut to its alpha box (alpha under 20
cleared), resized and saved by `tools/navigation/mock_home_2026_12_14.py`; `SkinSlices` (kit) holds the pills' slices and
the playtest's Home draws them (`HomeScreen.Mock`). The mockup itself (941 × 1672) stays in the chat: it shows another game's
layout elements (lives) and is only a reference.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `bubble-disc.png` | Home's bubble: the blue disc in its cream rim | 1254 × 1254 `2c94bb95507f3c033b0733ce9174a7a9a0c067dc350361a177da01ba4e541fee` | 512 × 512 | `fb73b3fa77cc387a0af376f7413fddf4c7a5df74263d878e75e118055609c400` |
| `ui9-play-flowers.png` | Home's Play ("Level N"): the green pill with leaves and daisies at its ends (the owner's sharper picture of 2026-12-14, "to improve the quality") | 1447 × 1087 `391e60217ad250fb36ea9edffd6024ac3872f4f8f53b16d2e7bb51c8c496dc3a` | (57, 342)–(1419, 776), not resized | 1362 × 434 | `9511758c1fe53ad233b7f2a79fb2c9c929fb18f30dbe0c52b284c21dfc995162` |
| `ui9-pill-green.png` | every green button but Play: the glossy green pill in its cream rim | 2172 × 724 `6f4fa627077b331086a9f77534d3205d6f2728f6255ca27713d5da00608d5822` | 1024 × 369 | `0f741781561d1be53e70f3d1264c5a4a48f6475338ae33bcdbe0ea9068316863` |
| `ui9-pill-purple.png` | the labels of Home's right-hand bubbles: the purple pill in its cream rim | 2172 × 724 `d82ab89e2a8e09fb09d3e845db0bcf9928b2f45e48970ca0e19238d94b003a73` | 1024 × 280 | `7cd2f65a7873dedecbad184be3010a2df88f389d6d28cf67697529e0b3f01021` |
| `ui9-pill-cream.png` | the left-hand labels and the timers: the purple pill with its face turned cream and its rim warmed to tan (`mock_home_2026_12_14.py`) | 2172 × 724 `d82ab89e2a8e09fb09d3e845db0bcf9928b2f45e48970ca0e19238d94b003a73` | 1024 × 280 | `8897ea17819e734cbaca712b0a88a523ec95cbd2e9fa619edba2aa78d6a9bf39` |
| `ui9-pill-wood.png` | Home's progress bar: the wooden pill in its cream rim (the owner's sharper picture of 2026-12-14, "to improve the quality") | 2048 × 768 `486e2624192c627372254c00bae9afc58f8dfeff7f08f2f5fefb31893aa4ea77` | (22, 194)–(2024, 533), not resized | 2002 × 339 | `05919dbe5ab4fac4a9b37311d42f1d6d9838a035c06101aee719f9b9e6c23762` |
| `home-heroes.png` | Home's four heroes together (Bloom, Drop, Sprig and Twig with an acorn) | 1448 × 1086 `67a852df3490a4f6ee5263f9fb95728933d10497292090b1780df180a565f879` | 1024 × 997 | `93397e5d7aa4f6c9c8d451e45c572cc183d394ac8501364f47ce66241a26c829` |

## The Slingshot bubble (2026-12-14)

The owner's picture sent in the chat on 2026-12-14 ("Замени slingshot картинку"): a wooden slingshot with an acorn in its red
band, two leaves and a daisy at its foot. The derivative is the owner's 1024 × 1024 PNG cropped to its drawn content and
resized with Lanczos to 512 px on its long side, PNG32; no other change. Home's Slingshot bubble draws it instead of the drawn
Twig.

| File | What | Owner's original (SHA-256) | Crop | Derivative | Derivative SHA-256 |
|---|---|---|---|---|---|
| `bubble-slingshot.png` | the Slingshot mini-game: a wooden slingshot with an acorn, leaves and a daisy | `3c94dfaa630397a33f86ad1a58c703c214a5e325e761bfac362c4cb79cd1f203` | (117, 68)–(906, 956) | 455 × 512 | `0e5832b031ce4d6f7c30a4cae20456a12c9d3839493fe4656a426dea82000575` |

## The coins of 2026-12-14

The owner's second set, sent in the chat on 2026-12-14 ("Замени монетки, монетки в магазине и пузырь bloom deals иконку"):
the coin, the six coin packs (replacing those of 2026-12-13 above) and the Bloom Deals bubble's own picture. All came with
transparent backgrounds whose glow sits in the colour channels at alpha 0; alpha of 20 or less is cleared (a rainbow
fringe round pack 4), each is cut to its alpha box with a 6 px margin and resized with Lanczos to 256 px (the coin) or
512 px on its long side, PNG32 (`tools/navigation/coins_2026_12_14.py`). The ninth picture, Drop on a heap of coins
(`2e9b31443b05d3bef146920de3e4dadecfb45b33f27f9b3d9ecf7bea949008fe`), is kept out until the owner gives it a place.

| File | What | Owner's original (SHA-256) | Crop | Derivative | Derivative SHA-256 |
|---|---|---|---|---|---|
| `../Icons/Resources/Icons/currency-coin.png` | the Coins currency icon | 1536 × 1024 `05803a9071439429f9b14b2f3be88fd99faf8e4c7125793c3b7127e3c0ca8915` | (324, 63)–(1189, 956) | 248 × 256 | `691f93cbb3571bd711da7fcc8d5c21cce9e7b5a4bb3fe6184af84ce42d97d843` |
| `shop-coins-1.png` | pack 1: three small stacks | 1254 × 1254 `eed2af6d5bd5bca6f6c905861c64faf79cbbc8db46e2bed13a46855d839e220f` | (98, 295)–(1153, 1012) | 512 × 348 | `9bd15cb79eed6634ef0f5e6ac6e899c992fd778baf78eb9e79dd384bc92e3385` |
| `shop-coins-2.png` | pack 2: stacks round a big coin | 1254 × 1254 `64e1e1d3d7550f35afbe1ba8cfe7051c5867f181882841c087b94ff81fcefaff` | (55, 196)–(1199, 1109) | 512 × 409 | `dc43f59373ce9db902ecdf5bc191cfd3edd7aae6fbaf7a171d2b13a2836c8787` |
| `shop-coins-3.png` | pack 3: a big heap | 1254 × 1254 `de6333b8246dd6d9b61cd5e4edf93a9c5476490179e1c1481343024cfa67743c` | (26, 65)–(1220, 1232) | 512 × 500 | `ca30310f0f94fc4ae9b5f62ec99d9b530494c89864b5b3086961a8a85722d1c3` |
| `shop-coins-4.png` | pack 4: Sprig and Drop on a heap with a purple ribbon (its rainbow fringe at low alpha cleared) | 1254 × 1254 `b006c1fc91ac674b7a6de7735e294a382a6eef54d963682483bb381ff472ca9d` | (21, 55)–(1233, 1233) | 512 × 498 | `a1b5f703cb9aa758e669cecdb52c98d0d698ebcaa37abad57bd4848654af2c01` |
| `shop-coins-5.png` | pack 5: Twig in a purple sack of coins | 1254 × 1254 `cd2b1f096e5d68242604ed1ebaa4f2c723c31bd6693cceedf5f4ab95ee17df45` | (101, 14)–(1153, 1250) | 436 × 512 | `ae49c6191a924316160909ea95eb348fbb547d11e9ba554f31d1de03d9fa9c6d` |
| `shop-coins-6.png` | pack 6: Drop in a top hat and a red coat in an open chest of coins | 1254 × 1254 `2f02ce3cf3c3be2e2eb3d1c33b3372d763c3dd0440808669cccbc8d1baba9c09` | (21, 8)–(1204, 1249) | 488 × 512 | `d24a177a016399ca86f07c1d8b8321464d4e540e58e048d88e91bd760ab98b8a` |
| `bubble-offer-bloom-chest.png` | Home's Bloom Deals bubble: Drop in an open chest of coins with a lotus | 1254 × 1254 `5216fe270d4e1d0d21169a28caa5808e3e9d5b3a1d65ecd012cbb064af080a95` | (61, 57)–(1187, 1223) | 494 × 512 | `574e76d792c508ee450c1cefda62d1dabdb5a3f7006bd74edaf203c314ca04db` |

## Heart Week — 2026-12-15

The owner's pictures of 2026-12-15 for the Heart Week map page ("I give you all the assets: the background, chests, clouds
to send flying, the hot-air balloon and the heart-shaped balloons"; the winged chest is Home's bubble icon): the archive
`Heart_Week_Layers.zip` (four 1080 × 2400 sky tiles, two chests, five clouds, its README, prompt notes and
`Checkpoints.json` with the chests' places) and four pictures sent in the chat (the heart balloons, the hot-air balloon,
the winged chest, the logo). The originals are kept as source data (not APK assets) in `tools/heartweek/source/`;
`python3 -I tools/heartweek/prepare.py` writes the derivatives below and its record `tools/heartweek/assets.json`. The map
tiles are re-encoded as JPEG (quality 90) at their own size; the chests and clouds are as delivered (RGBA PNG); the four
chat pictures are cut to their alpha box (alpha above 8) and resized with Lanczos (the balloons to at most 640 px high,
the logo to 1200 px wide, the bubble to 512 px high); no other change.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `heartweek-map-1.jpg` | the map's top tile: a lavender sky, the grand chest's island with a flowered arch and pillars, the pink path winding down past a castle and a blossoming tree | `Sky_01.png` 1080 × 2400 `cb665f0247a1d1ae08af02aa04737059fe121f010b69a0eaabe72a2b9fcef2bd` | 1080 × 2400 | `d4a887d35d7d5a5b31cd1daa31cbcae0c1269e6292dc10fdaa6c77620676f1d1` |
| `heartweek-map-2.jpg` | the map's second tile: the pink path over a wooden footbridge and through a flowered arch, islands with a windmill and waterfalls | `Sky_02.png` 1080 × 2400 `df0f508a9f39e27abbfce16dc77850cb223460621c8d55b23fc08005a7c12e5c` | 1080 × 2400 | `7b2c72fa340a2d7a17acc1c65e15b413428d674afb27d2b1b600e8e8049fb504` |
| `heartweek-map-3.jpg` | the map's third tile: the path past islands with a gazebo, a cottage and blossoming trees, a wooden footbridge at its foot | `Sky_03.png` 1080 × 2400 `4797a46ec244a0fd78713cd50aadefbd52fde08d5eb1e98f29af07d569b41a42` | 1080 × 2400 | `18f7f39d57e0c761c54b52b15031f6425bb7a8a9a423b4609901032523f7b8dd` |
| `heartweek-map-4.jpg` | the map's bottom tile (the start): the path through a rose arch, islands with a windmill, a cottage and waterfalls, pink clouds below | `Sky_04.png` 1080 × 2400 `e648acb8661f13bc649a5443d8b1b4c85b58fdc14ce506182d319d22ffb46783` | 1080 × 2400 | `126155095b23a165f43b5497ac2299777348138f153497e676a983f8def0dff8` |
| `heartweek-chest.png` | a pink quilted chest with a gold heart lock and gold corners (each chest on the map and the bar) | `Heart_Week_Chest.png` 563 × 456 `18c9c4565281595dc8229c295d76677e5bd5c02e79a6d359a784f12609e4da41` | 563 × 456 | `b2f437ca6dae0770c73eefe50e0d624fbc5f3fae6e6a22047bc43711f086744e` |
| `heartweek-grand-chest.png` | the grand chest: golden wings and a crown over a pink chest with a heart (the bar's end, the map's top) | `Heart_Week_Grand_Chest.png` 923 × 691 `bf0bf83b42273c75490d70c00551f990f76eeba85934d80f07684e6c89e8f47c` | 923 × 691 | `3731344af808be90e6592cb115f602535232fe0eab594c0824f1b8de924947cb` |
| `heartweek-cloud-1.png` | a soft pink-and-white cloud (drifting across the map) | `Heart_Week_Cloud_01.png` 552 × 257 `b0a864357cbc61e5a5878034d9569db04351a62b74db4cc293e4c584dc9a4817` | 552 × 257 | `8d1e10776d058077510f25e5948d4f992247aec08abdcf1f122a84bdc881b725` |
| `heartweek-cloud-2.png` | a long thin cloud | `Heart_Week_Cloud_02.png` 694 × 135 `40aee8ba4bd7d6fa3a9f72e92a0f218e446d5df19c56c18795c5bda68b51e71c` | 694 × 135 | `9e8b4be95e8b964dc3215a570134ddd293fadc93f4844b995a3cf8b5d28879d9` |
| `heartweek-cloud-3.png` | a round puffy cloud | `Heart_Week_Cloud_03.png` 446 × 341 `8605c7ed33d69021fe1c327abb13584051aa2da84ec4ce9ab7dbc171f16c443f` | 446 × 341 | `b1069518dd0bfab565ff682a3950ccee08383372be744c9314e62060deccd4d4` |
| `heartweek-cloud-4.png` | a wide cloud | `Heart_Week_Cloud_04.png` 693 × 305 `f36aa586e587d72dbd624bc02d6605dd5d48233d9add8e1a1a3faa296a5157e2` | 693 × 305 | `4ee46120645f81f6002ec08504d157f26955f2561043bbafa0d91264a801df1f` |
| `heartweek-cloud-5.png` | a wide flat cloud | `Heart_Week_Cloud_05.png` 702 × 266 `ea3aaffd181c177c5d971e108f9f92ee31d6b70dec1a1e2a3002c9fa5b615b0b` | 702 × 266 | `dce592b39bf1c66faab1ac20c8eb6fc97015d0788e400f01644ffe76fa21d36a` |
| `heartweek-hearts.png` | a bunch of pink heart balloons tied with a bow (bobbing on the map) | `heart-balloons.webp` 1254 × 1254 `b928be93e3a5b4caab8591fc93d9593de8c7678f8111c1e81137ca822f07729c` | 492 × 640 | `721f746ce8baad6cbba92f3ecc0f5a19cea79795de1775c78b52eb7de315f578` |
| `heartweek-balloon.png` | a pink hot-air balloon glowing from inside, with a small gold basket (rising across the map) | `hot-air-balloon.webp` 1254 × 1254 `373e2e4909f6c3653f298772fe304146ed24b8528c425a66a06e160131a3aa34` | 452 × 640 | `6e8348e7eb805e81fed05229618f73c3c916fc7324c11361466546ce11a37174` |
| `heartweek-logo.png` | "Heart Week" in cream and yellow letters outlined in red on a wooden plank, pink and red hearts, leaves and daisies behind (the page's logo) | `heart-week-logo.webp` 2000 × 667 `f9fdb478a98f2fc7db92fa8ff000a5a782965b1d8dccc99b5a56c3c743be9665` | 1200 × 348 | `158952bad69e2018b62b1d5c575c03efeecb8a06a5223236ef12ed5455011356` |
| `bubble-heartweek.png` | the winged chest: a pink chest with a heart lock, cream wings and a gold crown (Home's Heart Week bubble) | `winged-chest.webp` 1254 × 1254 `83f111548b7c4449c9e58128270a37396f35725b4c57a68e3adbdceb993f79de` | 583 × 512 | `15be279196987e1f45211ca153d066773228c4db4d00a35939b6db30b4085980` |

## Round buttons — 2026-12-14

Five pictures the owner sent in the chat on 2026-12-14 with "change the buttons" (the owner's own art). Each derivative is
cut by `tools/navigation/buttons_2026_12_14.py`: alpha of 20 or less cleared, cut to its alpha box, padded to a square with a
2% margin and resized with Lanczos to 512 px, PNG32; no other change.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `close-round.png` | every popup's close (`ui.close.round`): a red round button with a white cross | 1254² PNG `0c4488fe132706f4658a411724ae238a7eece44bf3ebf3803ae3c3265d98e653` | 512 × 512 | `80164b277a55324a055c42b909b62f983e81d40bb9b00cf1c52d2cbc26694927` |
| `check-round.png` | the check badge (`ui.check.round`) on claimed rewards: since the owner's word of 2026-12-21 ("put this check on the claimed rewards in the game; change it everywhere") a glossy green check on its own, no disc (it was his green round button with a white check of 2026-12-14) | 1254² PNG `a46e39f4d4db17446ec9d569d3ade9b62d39073583834dee74f5afed08105686` (kept as `tools/navigation/source/check-2026-12-21.png`) | specks of alpha 20 or less cleared, cut to its box, padded 4 %, 512 × 512 (`tools/navigation/check_2026_12_21.py`) | `a5e16d488ba9aa7e0b8eeaec81aa05065899938e2ec9367fae958e24ad9190e2` |

The other three of the five are in `client/Assets/Bloomlings/UI/Resources/Navigation/SOURCE.md` (the Coins' plus, Settings
and back).

## The Bloom League's round badges and the Leaderboard's background — 2026-12-16

Nine pictures the owner sent in the chat on 2026-12-16 with "here are the updates for the leaderboard; without the switch to
global or local" (the owner's own art): six round badges with the golden sprout (red with a crown and laurels, purple, bronze,
green, blue with a double rim, silver; 512² RGBA each), the blue page with rows of sprouts (841 × 1870) and two mockups of the
page (934 × 1684 and 538 × 971). The originals are kept as source data (not APK assets) in `tools/leaderboard/source/`:
`badge-red.png` `de1aec7a70e5ec086788d733beb81b2dd07ecdd0f850df3529525450133a4620`, `badge-blue.png`
`4ae2a88f3dd82d678493bd7af4681e0682f5692469e1ccc2b3b38395db7dfddc`, `badge-purple.png`
`0e58e4d77f1450451e68152d899bee8367bbca783f6c213ea26be942d0cf3cdd`, `badge-green.png`
`c296c6d6c4813611b407f855bf796780d842317c061d44d692d02f25c15b34fa`, `badge-bronze.png`
`03b08dc3ab5116bc892ae4c852379bd386ce95483c2ccee1e7db6b1b62d5048a`, `badge-silver.png`
`4f007c83602f67e107e04f6c07a96381e8bdf4d4c78c264d6616db8bbcdb8569`, `background.png`
`262dfbc6bef771952b5eab544bcc555f4602ac29ed0db5cb048b9b0c64ebeeae`, `mockup-2026-12-16.png`
`3b4c08d6007194a852ad3fe9505c51013e96577e7786ffe4270f1e076bc9558d`, `mockup-2026-12-16-phone.png`
`46212a14b03160a09ce5a5418b12b2ab192ee15a62f8a3799fdecb584e743ce2`.
`python3 -I tools/leaderboard/prepare_badges.py tools/leaderboard/source <this folder>` cuts the six badges by one box (the
union of their opaque parts with a 2 px gutter, so their rings stand on one circle and the crown rises over it) and resizes
them with Lanczos (premultiplied) to 266 × 288; the background is saved as JPEG (quality 90) at its size. Which badge holds
which places was our proposal (the crowned red the top 10, the plainest silver past the top 1000); the owner confirmed it
on 2026-12-16 ("yes").

| File | What | Owner's original | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `leaderboard-badge-red.png` | the Bloom League's badge of places 1–10: the golden sprout on a red gem in a gold rim, a crown with a ruby over it and laurels | `badge-red.png` | 266 × 288 | `b59997019f43389fbfdaad11c6e766abe2d7902e20e10ab08e3eeb4122ea1c67` |
| `leaderboard-badge-blue.png` | places 11–50: the golden sprout on a blue gem in a double gold rim with two leaf knobs | `badge-blue.png` | 266 × 288 | `3d65271d61540da7a1ea664bcc92f39874cf30082b29b3c17d1325b5c84c33d1` |
| `leaderboard-badge-purple.png` | places 51–100: the golden sprout on a purple gem in a gold rim | `badge-purple.png` | 266 × 288 | `0d8049017578d8ad6a56980797110bdfb016b066c01d0b8f11d6e59cbef14546` |
| `leaderboard-badge-green.png` | places 101–500: the golden sprout on a green gem in a pewter rim | `badge-green.png` | 266 × 288 | `25f3e4435b1f47c1f613d02be3f5f9ff84f69ee6fad6053463e965db53194e86` |
| `leaderboard-badge-bronze.png` | places 501–1000: the golden sprout on glossy amber in a copper rim | `badge-bronze.png` | 266 × 288 | `d240e8b431c2c5603ad3f3b296b9a43550e603b4b50423db227ef888393b9cc1` |
| `leaderboard-badge-silver.png` | past the top 1000: the golden sprout on a pearly face in a silver rim | `badge-silver.png` | 266 × 288 | `21dc5a70e4d291f2e3699f4f1c462f8fc5007bc6a768067828a1abbf0ab183cd` |
| `leaderboard-background.jpg` | the Leaderboard's background: a blue page, lighter at its top, with rows of lighter sprouts | `background.png` | 841 × 1870 | `da5059b92e68b3fbf52a4d7caa18957ac52e7e57bf6ce10da65a1c2de98f4629` |

The shields of the first try that day (`leaderboard-shield-*.png`, made from the owner's shield, sprout and laurels by
`tools/leaderboard/prepare_shields.py`) are no longer in the game: the round badges replaced them. Their originals stay in
`tools/leaderboard/source/` (`shield.png` `275bbf57d1856000aecdc68e3dd77c24ee358a044edadcbe044380584f6c83a6`,
`shield-sprout-laurels.png` `6e3554241914d36d223a0c886f1f201371ee4069620f83f9742534d32b57985b`, `sprout.png`,
`sprout-laurels.png`, `laurel-left.png`, `laurel-right.png`) and the script makes them again.

## Home's team, "My Glade" — 2026-12-17

The owner's mockup of the skins' switching on Home, sent in the chat on 2026-12-17 as a self-contained page
(`tools/home-team/source/mockup/Bloomlings_Customize.html`, `385b0ea3449647ccc1f0fb2b2e9440565b844e3460639e409e84437eaba75d18`;
source data, never an APK asset), with its pictures embedded as WebP: each hero's skins seen from the front (the Wardrobe
V3 pictures of product/design/Bloomlings-home-heroes-and-animations-v3.md) and a T-shirt with a brush. With "use these four
skins, no other skins for now" the game takes the four skins of the owner's takes (below), each skin's front picture converted
to PNG as it is; the T-shirt's transparent rows trimmed (256 × 256 to 256 × 237).

| File | What | Owner's original | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `team-sprig-bag.png` | Sprig in his satchel, from the front: the editor's badge and skin card | `0_1.webp` 430 × 640 `67a101a89bedfcbc630107296704da74c118c1831c30fd6b7d23a3d83c65525a` | 430 × 640 | `58825fa8fa9187f4cbed4cfdeb110d821bbdbac9f3ce79d0d687efedd0c03cb6` |
| `team-bloom-bow.png` | Bloom with her bow, from the front | `1_1.webp` 464 × 640 `e9f442cb5103813abf3cd4c35d69ca1227be9b687823cea69a063019164c57f9` | 464 × 640 | `407adb288ed020c47da95e54cb5dd79b7461721f0369194e86226d1e16979cca` |
| `team-twig-scarf.png` | Twig in his scarf, from the front | `2_1.webp` 396 × 640 `55e0e6fb23e967ae5f17ae3ea01a478a46c5c1798a7cf8b45fde12add5986c98` | 396 × 640 | `c5741ead49d4eca0669caa94b3f8ddefbd5be66d5004d22fa3bbff10685a47b6` |
| `team-drop-sport.png` | Drop in his sports headband, from the front | `3_1.webp` 387 × 640 `51cce2363113900e4593d3dbb5c5750c9791489bd8d3350272576ce4631cf971` | 387 × 640 | `f9c838bb8353523d5017952e9fc3f9bc8c4554c7e438551da7bbbe233af78950` |
| `team-sprig-serenade.png` | Sprig the serenader with a heart guitar and a rose, from the front | `0_2.webp` 434 × 640 `57fb857cb89fbb932e3a118ad80f15359ef4f7b30a30edfbc5461f5f141274ac` | 434 × 640 | `8d0789a596952ae4aa1b831793ec3a8d478474b57e9f24bedd9699f625889279` |
| `team-bloom-bouquet.png` | Bloom with a bouquet of roses, from the front | `1_2.webp` 456 × 640 `a56c2c1409225b1bf0979d4a41a59e6b3998327616512441c1ba4f39cd97ae6c` | 456 × 640 | `0f9ce9ee8e5002745af022e74bba392c9b3eae4f55080fbe3780838d7cc61cc5` |
| `team-twig-postman.png` | Twig the postman with a love letter, from the front | `2_2.webp` 391 × 640 `cb209883314a3df538b26ff17bf95cd318e2dd9994b286d825a3f3dc0db10af7` | 391 × 640 | `f7bce22fbd12232d74d97c4fdecdf3238762792573e0099c7dba4c7b15ad7921` |
| `team-drop-cupid.png` | Drop as Cupid on a cloud, from the front | `3_2.webp` 368 × 640 `3789c23455c9b79cc44a67ab8d36c47a71aba142b1b4b3f7e54f9fc57a2152dc` | 368 × 640 | `ca1d6344dcf99d14ca36c15e26faa4f70e49eaa74c26099c94e98bdfd863b2c0` |
| `bubble-looks.png` | a pink T-shirt with a flower and a brush: Home's Looks bubble | `brush.png` 256 × 256 `22116b59633d806ca389dc5b776926388518a77dbd77e8d61afadb64ec681412` | 256 × 237 | `2614e6af8c5288074b9ed8d4aabe3bd6606e34a4f50d152d0bab756184074cf0` |
| `ui9-pill-blue.png` | "My Glade"'s Cancel, Swap and a hero's actions: the green pill (`ui9-pill-green.png`, the owner's) with its face turned blue (`python3 -I tools/home-team/pill_colours.py`, the owner's word of 2026-12-17: "the same buttons as save, only other colours") | `ui9-pill-green.png` 1024 × 369 | 1024 × 369 | `53e0aba5165f20d4081095f4ff3dfc838625cd79881df674ad9263a6c7d30e4b` |
| `ui9-pill-red.png` | "My Glade"'s Remove: the same pill with its face turned coral red | `ui9-pill-green.png` 1024 × 369 | 1024 × 369 | `ab26a84f5ea0fd1195797ef49873e6dee5fa8b09144490d9bf6c5bb4d4f15bb9` |

The four skins' takes (the owner's AI-made videos of 2026-12-17, one a skin, 24 frames a second, 241 frames each, on a
chroma background: blue for Sprig, Bloom and Twig, green for Drop) are kept in `tools/home-team/source/takes/`:
`sprig-bag.mp4` 1280 × 720 `d48a234022292f69bb7ecd5149e785d23d4db22e0ac3b8a4b5d8129371a5334d`, `bloom-bow.mp4` 836 × 1116
`8441cc849c4e2d86363e34327ccde23d34022a36d28e9a30342af1abd2de58cf`, `twig-scarf.mp4` 836 × 1116
`ecf0499d8ad08b2a17048612bd9803852ed999fffb659523d9eed7669afd0fa5`, `drop-sport.mp4` 836 × 1116
`abaf728e7d58db31fb2dc6fc3cedf2aa8ca8640fa8c05b8602baac41b129e883`.
`node tools/heroanim/import-hero-video.mjs --config tools/home-team/takes.json` cuts them at the takes' own still frames
(the config lists them) into the Home Pose and the clips 01 Idle, 02 Special and 03 Joy, keys the background out (its colour
unmixed from the edges, its spill taken off, the jumps' cut at the take's top feathered), crops each frame to its figure and
writes it as a lossy WebP in full colour (quality 85, the alpha lossless; the owner's choice of 2026-12-17 over 8-bit palette
PNGs, about a quarter of the size) to `playtest/herovideo/team-<take>-NNN.webp` (NNN the source frame),
with the frame table `client/Assets/Bloomlings/UI/Design/HomeTeamTakeData.cs`.

Eight more takes the owner sent the same day ("add these too, with their animations"), a Valentine's and an Easter skin a
hero, 836 × 1116, 24 frames a second, 241 frames each, are kept beside them: `drop-egg.mp4` 836 × 1116 `ea4a7b14287526f7bf3cd5bd1be0476b9cbdfea7a5de924e2046c0dc2949708c`, `twig-painter.mp4` 836 × 1116 `3596d597a1b3fea1e083780eb78f0ad5dd61afb44b786167b9c069bfcb25d7bd`, `bloom-bunny.mp4` 836 × 1116 `0c1a41615a045f373d6641b752ac1686f5991f62f452a397db2fe41e82758a5e`, `sprig-carrot.mp4` 836 × 1116 `2fd61d1dcaac6ad3943dae64d43ce902d17e56120367703e97a3b00ae879918a`, `drop-cupid.mp4` 836 × 1116 `f27f5b96cd582d657961a930236b3efc2818603f09a2e586dbd790f50f3763b1`, `bloom-bouquet.mp4` 836 × 1116 `4b4def2cd00b033cdce53bfc0a8057bf830a9bf49d06550e45db58f808b443b4`, `twig-postman.mp4` 836 × 1116 `524b45af426210c682971413ec7e5647fff40937fa228139a0b508d5192f3b45`, `sprig-serenade.mp4` 836 × 1116 `18c2dabb5b334720c28007744a4ba5a092c4420e52fd3b7cb1ca6e95d6b7d478`. The Valentine skins' front pictures
are the mockup's (above); the Easter skins have none yet, so their badges and cards show their Home Pose. The key now goes by the
key colour's share of each pixel and paints the half-clear edge with the figure's own colours (the owner's word of 2026-12-17:
the dark outlines showed in motion); all twelve takes make about 1,950 frames.

The owner's smoother redos of the same day ("slightly corrected animations, fewer breaks between the frames"), 836 × 1116,
24 frames a second, each starting on the same pose in the same framing as the take it replaces, each action going back to
that pose: `bloom-bow.mp4` (240 frames) `fec33dc96b9f4b916dbe11789760181d43710ea3423c9dec6af5768b7b74dee4`,
`bloom-bunny.mp4` (265 frames) `3f648b33716cae37126e9a55f0c52cf2fa866869d7e0eec9cc13bbef0ccfb3e0` and `twig-painter.mp4`
(299 frames) `cb0a50f163474725e0170f2eb945135cfa8aaaef79fee8720a7175b10dda0397` replace the first ones of those names (the
hashes above are the first ones', in git's history), and `sprig-serenade-special.mp4` (135 frames)
`15cfe4f3defc9003d04d67e2f5c0ffdedeea07e3e34ab19c733d880f2abab77d` is Sprig the serenade's Special alone, cut from its own
take (its frames numbered from 1000).

Seven more takes the owner sent on 2026-12-18 with the "Animation Preprocessing Pipeline" (a skin each, 544 × 720, 24 frames
a second, 289 frames, 12 s, on blue, Drop's on green): `sprig-planet.mp4` `4301a779fba720fd1ec1c0219adfedf43534a5c4e3b1a0ccbe244b88eceb0068`, `sprig-surfer.mp4` `aa1106a3d9029cff794bb34622f3cd06e1974fac43cd7aa66fb15dbfd9acf8cd`, `bloom-mimosa.mp4` `ced2388ed473e819339a3aef3700917020b17f4b2c1fc8465949388d9b049357`, `bloom-tulips.mp4` `a8cc9545dfec1e34912463d94faf8a82cea9a11f39a94685cee7755a3729d9aa`, `bloom-sunhat.mp4` `6e35fccee3d3a43137ce7f7a0c194c143c75480add357340198c6e9b6b43e92a`, `twig-beach.mp4` `43b5306a794986b49a4acac94fc672116c4050a5cfe486007525ecb28b7514d0`, `drop-flamingo.mp4` `e82615ee03657dd2273c5dd930f895368a71a6076d2069177f1a6f51fe7fcf7c`. They go through `tools/home-team/preprocess.py` first
(the take's cadence measured, the near-duplicate frames of a take with about 12 motion samples a second replaced by optical-flow
in-betweens, the actions found and each brought to the pose; reports in `tools/home-team/reports/`), then the importer cuts the
processed take. None has a front picture yet: their badges and cards show their Home Pose.

The owner's 3D model of Sprig, sent on 2026-12-22 to compare with the video one ("put it in the game on Home as the fifth"),
replaced the same day by the owner's reworked export ("replace it with this, I improved it a little": the hands), kept as sent in `tools/home-team/model3d/source/`: `SprigDefault.fbx` `2796cc87f59b3507fda6b39cb9a53e20521bdf78a7e096aae18a32794203dc54`, `SprigDefault.manifest.json` `5252d9f3d8229f3fd12c6eacbb80a3f8d9a914b903550d30f9aeb25ca70bc761`, `SprigDefault@Anims.fbx` `2a5ba5c3bbca2958b60f2b6bf8e90468300ace82a259cec3be5515379a5f6f9d`, `SprigDefault_Satchel.fbx` `90392f2e508377a180a0c172ea389a9ddda97ec7974d3994d1b1b4239d2d4ede`. `tools/home-team/model3d/`
renders its four clips offline to `playtest/herovideo/team-sprig-3d-*.webp`; no model goes into the game.

## The profile's frames and avatars (the owner's pictures of 2026-12-18)

The owner's standard free frames and avatars of that day ("the standard free frames and avatars: replace all the free ones
with these, remove the old ones from the game"; originals in `tools/profile-motion/source/standard/`): four still frames,
glossy rounded squares in orange, pink, blue and green (512 × 512, listed first below, in place of the five drawn frames
the game made), and four opaque 512 × 512 avatars written at 384 px under the free avatars' ids (`sprig_default.jpg`,
`bloom_default.jpg`, `drop_default.jpg`, `twig_default.jpg`; source hashes in `tools/profile-motion/motion.json`, they
replaced the pictures `tools/heroanim/pack-current-heroes.py` published). Then four animated profile frames (two, then two more) the owner sent with their animation notes ("animated avatars; add them to the game and to the profile to
choose; animate the frames separately, with our own means"): the originals and notes stay in `tools/profile-motion/source/`
(source data, never APK assets), and `python3 -I tools/profile-motion/prepare.py` writes them as PNG with their faintest
alpha (≤ 3 of 255) cleared (record `tools/profile-motion/motion.json`). The game moves their parts itself, after the notes
(`ProfileFrameMotion`: Royal Hearts' shine, glow and sparkles in a 6 s loop, Bunny Trail's ears and paw prints in 8 s).

| File | What | Source | Size | SHA-256 |
|---|---|---|---|---|
| `frame-orange.png` | Orange Frame (a standard free frame): a glossy orange rounded square, its opening clear | `frame-orange.png` 512 × 512 `72e2dfdee3d337550c52135fb95e70a15053aa741c6a4394b87c86d9d6753875` (in `standard/`) | 512 × 512 | `fc6828b444f191bfc271f5a3b9b15f41d73d27d532731927781e5fb7b3a3f450` |
| `frame-pink.png` | Pink Frame (a standard free frame): a glossy pink rounded square, its opening clear | `frame-pink.png` 512 × 512 `53cdb2f1dee69da501b81c5a77aaa5ee718e91a9951bfde6eb71eb7a35307151` (in `standard/`) | 512 × 512 | `838c88da53aca3ba36b40103fac8d9ba3e1648b218017d305ea0ecbe0d72f489` |
| `frame-blue.png` | Blue Frame (a standard free frame): a glossy blue rounded square, its opening clear | `frame-blue.png` 512 × 512 `bc6aaa4eba0669bece9a9416a6ff30d96ce991b70229273451e6ff0ad029e2e1` (in `standard/`) | 512 × 512 | `29277248b7dfe6a8f7ae4d2a4ddab97d5e7d0c4c190e7006f64772a8c67310e2` |
| `frame-green.png` | Green Frame (a standard free frame): a glossy green rounded square, its opening clear | `frame-green.png` 512 × 512 `515cb284c306a802e38916da41545e0296eb9318acc9696aecd3551f679fbdf6` (in `standard/`) | 512 × 512 | `17837875292d50b2288f4bc40e8dda2669c0fb25be2356f038e7421cc853e04f` |
| `frame-royal-hearts.png` | Royal Hearts: a rounded square of gold and pink hearts, a crown on its top | `royal-hearts.webp` 1254 × 1254 `6f024ad8252775bb0f46ac19d536ecb07276adb661a95209ed4d1613f78dbb12` | 1254 × 1254 | `8d09daf241cbbd50b22985e4f9a79719fe18c0c961c127f680504b75f8eab168` |
| `frame-egg-trail.png` | Bunny Trail: a rounded square of painted eggs and spring flowers, bunny ears over its top | `egg-trail.webp` 1254 × 1254 `b15d408ec738e2bf9f791e1126f259be6198e0c953a73c3814d5346d8e100c3f` | 1254 × 1254 | `cc1c7641fbcba0a94a66e1d794c9f67f0cc179c569ba4083acc141164f9e94ae` |
| `frame-earth-day.png` | Morning Dew (the owner's Earth Day frame): a wooden frame with a vine, leaves, a daisy and a ladybird | `earth-day.png` 1254 × 1254 `9cb5f05c839b07afec281099b62bc88037b2fc082db02345415e25d55a8e3a10` | 1254 × 1254 | `6701143c8ddab2c3e5018bc958b6a1ba970359ae429376016686f60961e8c27e` |
| `frame-march-8.png` | Spring Breeze (the owner's March 8 frame): a lilac frame in a copper rim with a pink bow, tulips and a daisy | `march-8.png` 1254 × 1254 `f8602ddb1225773d36c9432aa466ed290fa211700671d75cbf3b963a2d9fa7f9` | 1254 × 1254 | `f9a92683a72a6468199a030110c0d059b5e80a944dec52f51ac2cb13a55a8055` |

The four animated avatars the owner sent with them (Kling videos, 640 × 640, 24 frames a second, 73 frames) are cut by the
same script: the loop closed by morphing its last 8 frames into its first (the last frame dropped, 72 left, 3 s), each frame
scaled to 384 px and written as a lossy WebP (quality 85) to `playtest/herovideo/avatar-<id>-NNN.webp`, its first frame as
the still `client/Assets/Bloomlings/Art/Avatars/Resources/Avatars/<id>.jpg`: `bloom_golden_egg_motion.mp4`
`434af20b41092b9fd99d44f5975fdaea1b716eee2eb7faa3d34d51a635460c7a`, `bloom_heart_princess_motion.mp4`
`2c53aab7a14b614fc8ec0eea084d30cd4108464ee09de1e9e17aff3b3db432f5`, `sprig_heart_king_motion.mp4`
`d27ab99c206dac58a99868d9c6aa4164e01e056339694387c2cacb3b978a1872` and `twig_egg_detective_motion.mp4`
`15db02ecb8c059ee53c6871869c282c502784140817c6cb3a7e57ae3e970f36a`.

The owner's second pair of that day (the frames sent as PNG with their notes `Earth_Day_Frame.md` and `March_8_Frame.md`, each
moving one particle the game draws: Morning Dew's dew drop and Spring Breeze's petal, 8 s loops) came with two more avatar
loops of the same kind, cut the same way (`prepare.py --only`): `drop_earth_sprout_motion.mp4`
`319d4d047de28a85eb4c1801daea8dcf2a6e0629b531c88d1b3c2cc621134401` (Drop in a straw hat holding a sprout) and
`sprig_bouquet_motion.mp4` `5ef107b99d814caea1121b81fbad903a634d03439714eee99f36fb7927d65ce4` (Sprig with a bouquet).

## Home's event bubbles: Easter and the summer (2026-12-21)

The owner's word of 2026-12-21 («Добавить Пасху и лето»). Both cut by `tools/event-bubbles/prepare.py` from the owner's event
scene packs of 2026-12-10 (the Scene Album's objects), standing in until the events have bubble pictures of their own.

| File | What | Source | Size | SHA-256 |
|---|---|---|---|---|
| `bubble-easter.png` | the hen with the painted egg: Home's Egg Trail (Easter) bubble | `content/events/easter/scenes/easter-egg_trail_parade-hen.png` | 424 × 466 | `cf69d2c73058733be68943c3279416f1f28dd22b5a7e406f12aebe9774c0fadd` |
| `bubble-summer-fest.png` | the festival tent without its side cloths and ropes: Home's Summer Fest bubble | `content/events/summer-fest/scenes/summer-fest-festival_meadow-tent.png` | 399 × 413 | `951f2f76851922b55c349f7cc9048d23787147b08261a961a79ed7fe5e5daae9` |

## The bubbles' idle acts (2026-12-23)

The parts that move in Home's bubbles (the owner's word of 2026-12-23, "work on the idle animations of all the bubbles"), cut by
`tools/home-bubbles/bubble_sheet.py` from the owner's bubble pictures of this folder at 256 px on the longer side, the places behind
them filled in from round about; the little lights (a sparkle, a candle's light, a pale bubble) are made by the tool. The pictures
themselves stay as they are.

| File | What | Source | Size | SHA-256 |
|---|---|---|---|---|
| `bubble-idle.png` | 20 of Home's bubble pictures without their moving parts, the parts and the glint's mask, three lights; its cells in the kit's `BubbleIdleSheet` | `bubble-*.png` of this folder and `promo-challenge-board.png` (the list is the tool's `PICTURES`) | 1493 × 1097 | `c827842bfabffad35c0c416972a465d25b64911175f0415d64e2f7f836d84674` |

<!-- artkit:egg-trail -->
## Egg Trail's map page (Easter, 2026-12-25)

The owner's word of 2026-12-25 ("assemble it on your map, but the eggs must look better, more game-like, with cartoon textures"): a page like Heart Week's for Easter, every
picture made for it in this repo. Each thing is a small model (`tools/egg-trail/props_*.py`) painted by `tools/artkit/gouache.py` (the owner's word of 2026-12-27); `map.py` lays them on a painted meadow, `sheets.py`
packs the moving ones. No outside picture, model or texture is used; the scripts are the masters.

| File | What | Source | Size | SHA-256 |
|---|---|---|---|---|
| `eggtrail-map-1.jpg` | Egg Trail: the map, tile 1 of 4 from its top (the stage of the golden egg, the hills and the sky) | none: made by the script | 1080 × 2400 JPEG | `a236f5eae4ccefe24a9fb4a05cd6a76459fa06f970eab782dd0c2a15fed3dce6` |
| `eggtrail-map-2.jpg` | Egg Trail: the map, tile 2 of 4 from its top (cottages, a brook with its bridge, blossoming trees) | none: made by the script | 1080 × 2400 JPEG | `1cc77428bea0110f02e5ae40b054a3099584abeca2f6f36a5b0fa101188ff0dc` |
| `eggtrail-map-3.jpg` | Egg Trail: the map, tile 3 of 4 from its top (the mill, the hen-house, the flowered arch) | none: made by the script | 1080 × 2400 JPEG | `11e75b35e41aa66bf8257049119f1eeb86a5e94250e6b7bbb5bf7d887cb72203` |
| `eggtrail-map-4.jpg` | Egg Trail: the map, tile 4 of 4 from its top (the trail's start, the basket and the sign) | none: made by the script | 1080 × 2400 JPEG | `5dbad839c0f5da0a84a4064692b32041efb316c8e0ff7a1dc2bcaef564a99a7b` |
| `eggtrail-egg-1.png` | Egg Trail: egg 1 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 524 | `5f0457cb8bc4e82a0923c572c7c8c267144175a2287556d3a75464e8660ad546` |
| `eggtrail-egg-2.png` | Egg Trail: egg 2 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 524 | `0258f560f5ea6def2f20cf2164e04835b15fb721affdfb4977ed241d1aaa149f` |
| `eggtrail-egg-3.png` | Egg Trail: egg 3 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 520 | `6fdc08fcdf1f6c720ae2b5b4adafca2b5f1e3a46afd77e9f30ec254f7d5eec76` |
| `eggtrail-egg-4.png` | Egg Trail: egg 4 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 520 | `bf057a9830ecd49447a0e2b6de3a5cfb24dee4fac240d64712a95ea9b4eca971` |
| `eggtrail-egg-5.png` | Egg Trail: egg 5 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 524 | `2a73c88aa3da3c389f103b3fe423983920442df795a5f454adc859f6e44a3d9a` |
| `eggtrail-egg-6.png` | Egg Trail: egg 6 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 524 | `da2ccafcc2a43285f673184885e01f35cfd374afd4806534bc9670e405bf0378` |
| `eggtrail-egg-7.png` | Egg Trail: egg 7 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 524 | `be843c451212ad6a9908888acf51e3cd70f30341ff058c834a2613b300805f6f` |
| `eggtrail-egg-8.png` | Egg Trail: egg 8 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 524 | `b7594f8da5c5a902f3a412e62fb90163a043f31d42e69c6c8e1025d8a25b10bb` |
| `eggtrail-egg-9.png` | Egg Trail: egg 9 of 9: whole, its shell open, its top beside the nest and in ten moments of its flight, three chips | none: made by the script | 720 × 540 | `0a9ae4b7f5b669e2bd3ce763ed8aa62fe8dbc3e7177847736a5b5582a2d7f231` |
| `eggtrail-gold.png` | Egg Trail: the golden egg with its crown, wings and nest, whole and open, its top's flight | none: made by the script | 1900 × 1444 | `a9573534b148dc686a44aeba11d066b0b889ad9ddb4e97a80f477d7c2acb3014` |
| `eggtrail-small.png` | Egg Trail: the nests, the bar's eggs, a hare's paw prints, blossoms, two butterflies, a light, its rays and a soft shade | none: made by the script | 1024 × 1056 | `b2a64d0f7a9ee3349965300250fa1086649803fc44dbb54606fe98c206d782a4` |
| `eggtrail-sails.png` | Egg Trail: the mill's sails, which turn on the map | none: made by the script | 640 × 384 | `87df94bb61e8bb6ef9d194c1cb5ef0894adeb988dc66b1c5ad6b785cb6a3657c` |
| `eggtrail-balloon.png` | Egg Trail: a painted egg as a hot-air balloon | none: made by the script | 263 × 421 | `827f19cd508ffc4cbd406ca2a1a004111d5ddf3156f063d146b1ecbcd999bccb` |
| `eggtrail-logo.png` | Egg Trail: the title in toy letters with an egg | none: made by the script | 1296 × 284 | `cc094f4cbb8bae370d964aa147cb330c40f0bc6c3f17e483d2612604c64348b4` |
<!-- /artkit:egg-trail -->

<!-- artkit:summer-bingo -->
## Summer Bingo's page (Summer Fest, 2026-12-26)

The owner's word of 2026-12-26 ("we make the bingo"), made by `tools/summer-bingo/`. The level pictures on its cards are drawn by the game from the levels' own data (`UiRaster.CubePicture`).

| File | What | Source | Size | SHA-256 |
|---|---|---|---|---|
| `summerbingo-things.png` | Summer Bingo: a shell, a starfish and a beach ball among the coins of its chests (modelled in `props.py`, `tools/artkit/beach.py`) | none: made by the script | 600 × 200 | `edcc76f142ae0eec2b971170b322b0aa53055872d69d63268b39f583e5d2a968` |
| `frame-summer-fest.png` | Profile frame Summer Shore, in Summer Bingo's grand prize: a white and blue rope between gold hoops, hibiscus, a ball, a starfish, a shell (modelled in `props.py`; a stand-in until the owner gives his own) | none: made by the script | 1254 × 1254 | `9a0bef7df37dd5f05b7c6b74975d014512a9684bbb979fab219dacb5e329a046` |
| `summerbingo-beach.jpg` | Summer Bingo: the shore behind the first two cards, softened | `content/events/summer-fest/scenes/summer-fest-sunny_beach_day-background.jpg` | 927 × 1648 JPEG | `7a95889c9d629b01b1a840828af3c2c2e8911cecb7e71d954ab89cfdd7313968` |
| `summerbingo-meadow.jpg` | Summer Bingo: the festival meadow behind the other two cards, softened | `content/events/summer-fest/scenes/summer-fest-festival_meadow-background.jpg` | 927 × 1648 JPEG | `1e2819445c2ca458b2b69def1a59e5a28e68ce9d653ce6cf5f6af00e5adc5317` |
<!-- /artkit:summer-bingo -->

<!-- artkit:bloom-pass-divider -->
## The Bloom Pass' divider in parts (2026-12-28)

The owner's word of 2026-12-28 on their recording of a pass ("how the progress bar fills, the padlock opens, the rewards scroll and the dividing line
appears"): the coin the line grows out of, and the padlock that springs open over it.

| File | What | Source | Size | SHA-256 |
|---|---|---|---|---|
| `bloompass-divider.png` | Bloom Pass: the divider's gold coin and the gold padlock in two parts, its body and its shackle | the owner's padlock of the Scene Album (`Album/padlock.png`); the coin is made by the script | 640 × 188 | `0608af14fcae56cd9980488c4be92f46caac06c161ffc803354098cd126dbd6d` |
<!-- /artkit:bloom-pass-divider -->

<!-- artkit:challenges -->
## The challenge pages, Lucky Catch and Movie Night (2026-12-29)

By `tools/challenges/frames.py` and `pictures.py` from the owner's pictures, logos and two videos in `tools/challenges/source/` (his mockups are kept beside them).

| File | What | Source | Size | SHA-256 |
|---|---|---|---|---|
| `luckycatch-logo.png` | Lucky Catch's logo | the owner's `tools/challenges/source/logo-lucky-catch.png` (2026-12-29), cut to its own and scaled | 1100 × 250 | `0d7ec7887ada8c742cf1a92b560948686d17b153b0eec16cfcda966f3280cc43` |
| `movienight-logo.png` | Movie Night's logo | the owner's `tools/challenges/source/logo-movie-night.png` (2026-12-29), cut to its own and scaled | 1100 × 252 | `4482ff5b16510044bb8099ccee2272975e4edea65a33a45fbabb3a7b56c79f29` |
| `challenge-fish.png` | the fish Lucky Catch counts | the owner's `tools/challenges/source/fish.png` (2026-12-29), cut to its own and scaled | 320 × 235 | `093476d480a40fbf6e10d121d41e4cd2b95c9fdbbddb405ece3783006321e4ea` |
| `challenge-chest-wood.png` | a challenge page's wood chest on its bar | the owner's `tools/challenges/source/chest-wood.png` (2026-12-29), cut to its own and scaled | 360 × 302 | `8928d22ad07c8c9e04b5e42dc85538daf837da4722685810718c3c4c216bc7cf` |
| `challenge-chest-purple.png` | a challenge page's purple chest on its bar | the owner's `tools/challenges/source/chest-purple.png` (2026-12-29), cut to its own and scaled | 360 × 296 | `08cc15cc3067848efff1d2c8608d5af7292d72fb735dc4e11804fe3e52b80712` |
| `challenge-chest-red.png` | a challenge page's red chest on its bar | the owner's `tools/challenges/source/chest-red.png` (2026-12-29), cut to its own and scaled | 360 × 286 | `e18d2d2d29d858aaeff823123792ff3dc9d4ac384f6d05df5ce28b6ce94958f4` |
| `movienight-popcorn.png` | the popcorn of Movie Night's film strip | the owner's `tools/challenges/source/popcorn.png` (2026-12-29), cut to its own and scaled | 273 × 320 | `8c281ecb289414ebb934b5945a14e7a8f720109c68b80079562686ac811fceb6` |
| `movienight-drinks.png` | the drinks of Movie Night's film strip | the owner's `tools/challenges/source/drinks.png` (2026-12-29), cut to its own and scaled | 304 × 320 | `c123a16044af128c18abf2ad70bfd64be8ff87348493a758be56f744672d4256` |
| `movienight-reel.png` | the film reel of Movie Night's film strip | the owner's `tools/challenges/source/reel.png` (2026-12-29), cut to its own and scaled | 320 × 267 | `ad22275edcafa494dac4ff4ec46667ac99bcd42b3e89bf0f9a209c916a394b27` |
| `movienight-tickets.png` | the tickets of Movie Night's film strip | the owner's `tools/challenges/source/tickets.png` (2026-12-29), cut to its own and scaled | 320 × 289 | `927a95b819505092ebbbc074e42d0d7e6ff1e66e5d542ad945a73d527a4a3b8f` |
| `bubble-luckycatch.png` | Lucky Catch's bubble on Home: the fish | the owner's `tools/challenges/source/fish.png` (2026-12-29), cut to its own and scaled | 480 × 353 | `903f36d4654c7ccb6e877309614323601e8ee28bf05e3f2f47397b7df3d413ce` |
| `bubble-movienight.png` | Movie Night's bubble on Home: the film reel | the owner's `tools/challenges/source/reel.png` (2026-12-29), cut to its own and scaled | 480 × 401 | `37f7f4a403086d77c8fe0244da369422de3f1f0baa2f89d251ccfecc08788a73` |
| `movienight-strip.png` | Movie Night's film strip: two rows of holes, four sunk frames for the four things, the arrow on to the chest | none: made by the script | 1000 × 204 | `ba0b39de8697a0017922ea1eaf0e8f5cdc1f73df534a3744f38cf84646e7e502` |
| `movienight-count-2.png` | the 2 on Movie Night's screen, laid over the video's 3 while it counts down | the owner's `tools/challenges/source/movie-night.mp4` (2026-12-29), the 3 painted out, the figure set in Liberation Sans Bold | 150 × 170 | `77bb4ef8209a40e59e8cf766e33941e223dd6f13079554fed53ad71ce9113872` |
| `movienight-count-1.png` | the 1 on Movie Night's screen, laid over the video's 3 while it counts down | the owner's `tools/challenges/source/movie-night.mp4` (2026-12-29), the 3 painted out, the figure set in Liberation Sans Bold | 150 × 170 | `f0b3a81348e80e8bd60147ccbfc3d4c74e1ffbd57dcdf1e011812d817ecee473` |
| `luckycatch-foot.jpg` | the pond under Lucky Catch's scene, seen before the last chest: its stones whole, its ripples nearer and deeper | the owner's `tools/challenges/source/lucky-catch.mp4` (2026-12-29): its last rows mirrored, its own ripples | 836 × 880 JPEG | `634df5e2d1edd70d9aeeb6e4fa0a772948e13fbfb9de34c4beae84499f9390c3` |
| `movienight-foot.jpg` | the lawn under Movie Night's scene as the film runs | the owner's `tools/challenges/source/movie-night.mp4` (2026-12-29): its own grass | 836 × 880 JPEG | `c4affc2c012ff30f4588b0b2023ace0d74cc7d427bc3bd714506c5178a96ef12` |
| `chest-wood.png` | the wooden chest in its parts for its opening, its cells those of `ChestPurpleSheet` | `chest-purple.png` of this folder, its purple turned to wood | 1510 × 762 | `4617e996daa65f57ee6f5bfe6103a768b5a8b741aca5555d8c23846fdee3e27a` |
| `luckycatch-header.png` | Lucky Catch's header: its colour with its own things faintly in it, a dark outline, a bevelled band and a gold line along its edge | drawn by `plates.py`, the faint things after the owner's pictures of 2026-12-29 | 1080 × 860 | `51527ba3c690b71d9128efe8212ce29125bfadc7c4174f5a8fff375daa128294` |
| `luckycatch-panel.png` | Lucky Catch's panel: its colour with its own things faintly in it, a dark outline, a bevelled band and a gold line along its edge | drawn by `plates.py`, the faint things after the owner's pictures of 2026-12-29 | 1080 × 1290 | `be8d55709fa3643e6d9fe6c800f2a4fa9bfab3f3eec30709641bafea2eca6628` |
| `movienight-header.png` | Movie Night's header: its colour with its own things faintly in it, a dark outline, a bevelled band and a gold line along its edge | drawn by `plates.py`, the faint things after the owner's pictures of 2026-12-29 | 1080 × 860 | `a4e743ac082e925862bc2be1e30032c59ba0221bcd2e03197cf5936593a118f3` |
| `movienight-panel.png` | Movie Night's panel: its colour with its own things faintly in it, a dark outline, a bevelled band and a gold line along its edge | drawn by `plates.py`, the faint things after the owner's pictures of 2026-12-29 | 1080 × 1290 | `628c0366f3031a08620ce4c4e244779498870e716f19b372440169c329fb02be` |
<!-- /artkit:challenges -->
