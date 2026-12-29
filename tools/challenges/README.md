# The challenge pages' scenes and pictures

Lucky Catch (Twig fishing) and Movie Night (Sprig and Drop), the owner's of 2026-12-29: two videos, two mockups, two logos and eight pictures, kept in `source/` as they came
(`sources.json` has the videos' hashes). Nothing here runs in the game.

    python3 tools/challenges/frames.py       # the videos cut into clips: playtest/herovideo/luckycatch-*.webp, movienight-*.webp, and ChallengeReelData.cs (half a minute)
    python3 tools/challenges/sounds.py       # the videos' sounds laid on those clips: playtest/audio/luckycatch-catch.m4a, movienight-*.m4a (seconds)
    python3 tools/challenges/pictures.py     # the pictures in Decor and their records in SOURCE.md and THIRD_PARTY_NOTICES.md (16 seconds, after frames.py)

- **A clip** is a rest that goes on for ever or what happens between two rests. Lucky Catch's rest is joined end to start over nine frames (the flow between them; the thin fishing line is
  laid in by hand, `with_line`, for the flow tears it). Movie Night's rests play there and back, so they need no joint. Where only the heroes move, a clip keeps just those rows and one still
  picture behind them (`-plate-`), a third of the size.
- **The pace**: what happens between two rests goes faster than in the videos (the owner's word of 2026-12-29: "about twice", the reel most of all). `take` leaves frames out evenly, more of
  them where nothing happens; played 24 a second. A rest must end before anything new shows at the frame's edge (a cup's edge comes in at frame 104, the hand that brought it is gone at 142).
- **The caught fish** leaps off the hook and vanishes as in the video; `ChallengeReelData.GoneX / GoneY` is where, for the game's light to set out from.
- **Made here beside his pictures**: the header and the panel of each page (`plates.py`: the plate's colour, band, gold and dark lines and the faint things on it in one table a page; `pictures.py` runs it), the
  ground under both scenes, the film strip, the countdown's 2 and 1, the wooden chest's parts
  (the purple one's in wood; if the owner sends his three chests open, they go in here).
- **The sounds** are the videos' own at their own pace, in pieces laid where the faster frames have what they belong to (`sounds.py`).
- **A new video**: for a scene between a header and a panel, as here, 3:4 (the window is about 1080 × 1000 on a phone, the rest of the height goes behind both), in the best quality the maker has: 1080 px wide
  or more, these are 836. What matters stays in the middle 70 % of the height, and in the upper fifth not in the middle, where the time left hangs. A video for the whole screen (a finale): 9:16. An avatar: 1:1.
