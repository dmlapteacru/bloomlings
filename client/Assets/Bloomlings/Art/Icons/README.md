# Icons (the owner's booster icons, variant icons and lotus)

The owner's icon pictures of `specs/005-reference-look/pictures.md`, in `Resources/Icons/` with their exact names
(transparent PNG, the icon only with a small margin: the game draws the box, the tile, the badge and the price):

- Booster icons (section D): `booster-extra_slot.png`, `booster-shuffle.png`, `booster-return.png` and
  `booster-bloom_burst.png` (512 × 512; `OwnerPictures.BoosterIcon`).
- Variant icons (section G): the detailed `variant-{leaf,moss,flower,bud,drop,dew,log,acorn}.png` (512 × 512, G9–G16;
  `OwnerPictures.VariantIcon`) for the sticker tiles of pods, slots, the jam row and flights, and the simplified
  `field-{…}.png` (256 × 256, G17–G24; `OwnerPictures.FieldIcon`) for the board tiles and the finished picture.
- The Petals lotus: `currency-lotus.png` (256 × 256; `OwnerPictures.CurrencyLotus`).
- The Coins coin: `currency-coin.png` (248 × 256), the owner's coin of 2026-12-14 (replacing that of 2026-12-13); the six coin packs for the shop are `Decor/shop-coins-1…6.png` (record in `../Decor/SOURCE.md`).

How the builds use them:

- Unity loads them from `Resources/Icons/` (`OwnerArt.Icon`, used by `UiKit.BoosterIcon`, `UiKit.PetalIcon` and the
  candy tiles' `CandyTileView`; `OwnerIconImporter` imports them with mipmaps). A stuck tile's grey copy and the
  finished picture's baked icons are read back once from the texture (`OwnerArt.TileIcon`, `OwnerArt.IconPixels`).
- The playtest embeds the folder (`playtest/android` and `playtest/preview`) and draws a picture in the icon's box
  (`Kit.BoosterIcon`, `Kit.Petal`, `Kit.CandyTile`); a disabled booster's picture fades instead of turning grey, a stuck
  tile's icon is a grey copy the painter makes (`icon/variant-{id}#grey`).
- A candy tile with its icon is the drawn face without its symbol (`UiRaster.TileFace`) and the picture over the face's
  middle (`OwnerPictures.TileIconBox`; spec 005 contracts/look.md §3.11).

While a picture is missing, both builds draw the code-drawn icon, symbol or lotus instead. Each picture needs a row in
`client/THIRD_PARTY_NOTICES.md` (its path, and its source record with the tool, author and licence as the licence file);
the originality test fails without it.

## The bottom menu's icons of 2026-12-14

The owner's new menu icons, sent with the Home mockup, replaced `nav-shop.png`, `nav-leaderboard.png`, `nav-home.png`,
`nav-wardrobe.png` and `nav-album.png` (cut to their alpha box, squared with a 5% margin, 512 × 512, by
`tools/navigation/mock_home_2026_12_14.py`); `nav-collection.png` stays for the switched-off Collection.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `nav-shop.png` | the Store: a striped stall | 1254 × 1254 `4de250d7b78b613d252e6b421d9dfc953ecca3d4311a4d9921c459c71672ad31` | 512 × 512 | `ef68927d156cbf4dd9025b1fd9c3bd215f642d309764b45145bbf5cdc4462b53` |
| `nav-leaderboard.png` | the Leaderboard: a gold trophy with a star | 1254 × 1254 `1a31271e0c62f2576818a65a89dcf3ee4f7a4ff4cb219ca6384056a10cc196dc` | 512 × 512 | `d9f33230ff4feb407a3d40c13d33335bda4c5b2954c24bc16e252f9153f32f51` |
| `nav-home.png` | Home: a cottage with two leaves | 1254 × 1254 `78e3934086a1fddb8045c0c27a37d9446303c8973618e8df97209ae64e9cf09c` | 512 × 512 | `6d4758caff2832153939e347e89783916cca568043f0e85183781d0c9a2e1f70` |
| `nav-wardrobe.png` | the Wardrobe: a pink shirt on a hanger | 1024 × 1024 `08965a40a2728ae2589dc81b5c95535a85c4621689d7b15b7da1508cc094d4ea` | 512 × 512 | `edae06cc0dba37e79a00af93de0d84351de0d8010c8f3ed818a01c13eba2c35d` |
| `nav-album.png` | the Album: a purple book with a daisy | 1024 × 1024 `4af044e71d0a8d109b3c205c2edd6546ca4d331e4234e194d0a24c07d30fecaa` | 512 × 512 | `89b1d9c68bbea37f3a7968117b16020592e215fc5d9ec07599643d5175ec28c2` |

## The booster icons of 2026-12-14

The owner's four booster icons, sent in the chat on 2026-12-14 with "use these booster icons everywhere", replaced the
earlier `booster-*.png`. `tools/navigation/boosters_2026_12_14.py` cuts them: alpha scaled by 255/250 (the bodies sit at
253), alpha of 24 or less cleared with its colour, specks under 400 px apart from the picture removed, cut to the alpha
box, squared with a 2% margin, 512 × 512. The same four make the Store's sheet `Shop/booster-atlas-v3.png` (1024 × 1024,
`eb1c3a8ada529fa99078907af5cefd76909e2d4d48cfc541407a189d109b8367`), which the booster bar, the bundles and every
other booster icon draw.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `booster-extra_slot.png` | Extra Slot: a cream planter tray with a green plus, leaves and a daisy | 1254 × 1254 PNG `35a8a99761967e43275b8a5f8ce98de34cc84b6d4409acf631d89258f59bd3bd` | 512 × 512 | `1f89fbb5434f035ea52642b6d85ef354d3d3f647fe0285c7f685850b9cb9a2fc` |
| `booster-shuffle.png` | Shuffle: two yellow arrows round a leaf, a pink flower and an acorn | 1254 × 1254 PNG `c86ae5095ec5b0c84013d10ba71d4e8c31e0f5c862744926b8db8b3c95891ada` | 512 × 512 | `5deeb2e138757dd0df8d878954d4a799ee16f212bbfaab1978dbde488374cf8c` |
| `booster-return.png` | Return: a yellow arrow turning back with a smiling acorn | 1254 × 1254 PNG `090bb3b1adcb27e2d3f4504f8ed0f548c6b1913308b5027b6d082e870cbf4f7a` | 512 × 512 | `4854eff8f58d3d6203bdc4cf90d70d9933ce5d53b6fceff636ab8ed853860eef` |
| `booster-bloom_burst.png` | Bloom Burst: a pink lotus in a glowing burst with sparkles and petals | 1254 × 1254 PNG `8355893eedd9364b2a902cfb002efa341e0aa39e4a38860367712e74478f37f1` | 512 × 512 | `aebc39c06a46ff8a21c6164f60281a153fb63ec4f97340666e3744bee0241433` |
