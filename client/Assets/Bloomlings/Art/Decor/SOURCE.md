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
