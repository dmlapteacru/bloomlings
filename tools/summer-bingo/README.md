# Summer Bingo's cards and pictures (Summer Fest, 2026-12-26)

The owner's word of 2026-12-26, after four drafts of the summer's event (a bingo, a living lagoon, a sand castle of one's own, a prize fair): "we make the bingo". The page is the
playtest's `BingoScreen`, its look and times the kit's `BingoLook` (`specs/005-reference-look/contracts/look.md` §6.33), its rules `Meta/MiniGames/BingoGame.cs`.

| File | What |
|---|---|
| `cards.py` | deals the series' 64 level pictures onto the four cards (Beach, Treats, Meadow, Festival) and writes `Meta/MiniGames/SummerBingoData.cs`: no row or column has two Hard levels, each takes about as long as the others, a short one stands first. A card's layout never changes once its event has begun: a line is paid under its place |
| `props.py` | the shell, the starfish and the ball among the coins of the chests, and the profile frame Summer Shore (`tools/artkit/beach.py`) |
| `sheet.py` | packs them into `Decor/`, softens the owner's two summer scenes for the backgrounds, writes the records |

    B=<venv>/bin/python R=tools/artkit/shelf.py             # Blender as a Python module: the skill bloomlings-art
    python3 tools/summer-bingo/cards.py                      # after a change of the series (content/events/summer-fest)
    TOY_THREADS=2 $B $R tools/summer-bingo/props.py <props>   # the frame about five minutes on two cores, the others seconds
    python3 tools/summer-bingo/sheet.py <props>

The pictures in the cells are no files: the game draws them from the levels' own data, in their colours and as pencil drawings (`UiRaster.CubePicture`). A card is told by its pictures'
codes, so a series built again with the same pictures needs nothing here; a new picture needs `cards.py`, or the page stays away (`BingoSession.Fits`).
