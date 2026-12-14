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

The owner's booster icons, sent in the chat on 2026-12-14: a first set with "use these booster icons everywhere" (an
acorn on a turning arrow, arrows round a leaf, a flower and an acorn, a planter tray with a plus, a lotus in a burst), then,
the same day, the set in the game with "use these". `tools/navigation/boosters_2026_12_14.py` cuts them (inputs in the
order `extra_slot,bloom_burst,return,shuffle`): alpha scaled by 255/250 (the bodies sit at 253), alpha of 24 or less
cleared with its colour, specks under 400 px apart from the picture removed, cut to the alpha box, squared with a 2%
margin, 512 × 512. The same four make the Store's sheet `Shop/booster-atlas-v3.png` (1024 × 1024,
`1755a98e197cf294d42044d1ba81b943df4866213dadaa08556eb78105596ab5`), which the booster bar, the bundles and every
other booster icon draw.

| File | What | Owner's original (SHA-256) | Derivative | Derivative SHA-256 |
|---|---|---|---|---|
| `booster-extra_slot.png` | Extra Slot: two cream slots behind a green tile with a cream plus | 1254 × 1254 PNG `2dd166a13f858cce6fe479f4089e5382e9c149b3512ee35c45bb18814c9dfee0` | 512 × 512 | `5e9b5c3df9ea3486d9b765d1f81b543d819e2d8839504dcf73853a56c1e5be1f` |
| `booster-shuffle.png` | Shuffle: two yellow arrows round a pink flower tile and a green leaf tile | 1254 × 1254 PNG `d36bd1ec7e0a1dd2a1f3c515234bf8bdc99834fb32571a1961274b7f140e42b7` | 512 × 512 | `67448b1baae9d641fd3b357f89b014e80591c0672289b3b11618eb3220fcf2c3` |
| `booster-return.png` | Return: a yellow arrow turning back over a green leaf tile | 1254 × 1254 PNG `f7cf99f2761d5c6f66c537b632e09b105a0b256629be28d664e7dce1d9dec413` | 512 × 512 | `2ab9e3c71d37b07654dd47dcc6aab94c7ad245cabd3f799fa6cf1f18da7a202a` |
| `booster-bloom_burst.png` | Bloom Burst: a pink flower in a yellow burst | 1254 × 1254 PNG `2f730cc57d96bac457ef54cd27394a08503295ce71138eb3f2213c3f356c8ac8` | 512 × 512 | `541c8631bedd30d1a67755b67841f3842fddd518605f449b4d8c3d862bdb33ed` |
