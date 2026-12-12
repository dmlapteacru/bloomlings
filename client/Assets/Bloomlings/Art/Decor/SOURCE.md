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
| `close-round.png` | every popup's close: a red domed button in a cream and gold rim with a cream cross | 1254² WebP `7637c1409263d5d6f8b933edc76ee044b2cb773f8a06909ebbc5b1457352acd5` | 384 × 383 | `9b73e4c47a904cf2fc023467e7c544b5abcf02c8fd98c7ccd9f19a10f223d5f8` |
| `info-round.png` | a blue round "i" button in the same rim; kept for a later info place, drawn nowhere yet | 1254² WebP `684b4765414669770006eab1ecef157a727ccf0d869e25116f92bf09043da93b` | 384 × 388 | `0ab5c2818941a2a1438fd8460dd7eb093e9e62fe3d9939b5c1e3dcfaf452fa0f` |
| `offer-sign.png` | the offer's title sign: a curved wooden plank with pink ribbons, leaves and white flowers | 2000 × 667 WebP `e9beeb616826789a791a7643d81b98d82c171b2561b3dcaa71022aa65a10e3a3` | 1200 × 394 | `a30cc538018ed27479ee9847f3761d61219f978004a858f899102337d18b5def` |
| `offer-frame.png` | the offer card's frame: orange with a thin gold inner line, flowers at the bottom corners, open inside | 1122 × 1402 PNG `57150712a26710e93029f677e09098c9ed01feb23c99c05e116849daeca62c38` | 900 × 1117 | `1cb572cce183351ac4f09275a5570b11623326a149e1083d9590cc69cff1936b` |
| `offer-rays.png` | the offer's scene: the sun's rays with sparkles over bushes with flowers and a cream floor (opaque) | 1536 × 1024 WebP `0fea77da021b900e8b1b5f649c217ba2ffa92373f6c4f6f4506b54a2efbb897d` | 1024 × 683 | `92d6a5b743d57c5c5c29c27e0a17a6395f6680b28e02d38dd87dd23f15d17f1c` |
| `offer-seal.png` | the discount seal: a red scalloped badge in a yellow rim, no text | 1254² WebP `7c56bb9489fd8bbdafb3d44e8338859680cdc385adf6b9e20a9768b83c1902d0` | 384 × 384 | `2fe476aee3b4e61b6af0633e4204c334dbbe403b75d6924d51763850d29b3275` |
