# The challenge pages' scenes and pictures

Lucky Catch (Twig fishing) and Movie Night (Sprig and Drop), the owner's of 2026-12-29: two videos, two mockups, two logos and eight pictures, kept in `source/` as they came
(`sources.json` has the videos' hashes). Nothing here runs in the game.

    python3 tools/challenges/frames.py       # the videos cut into clips: playtest/herovideo/luckycatch-*.webp, movienight-*.webp, and ChallengeReelData.cs (two minutes)
    python3 tools/challenges/pictures.py     # the pictures in Decor and their records in SOURCE.md and THIRD_PARTY_NOTICES.md (16 seconds, after frames.py)

- **A clip** is a rest that goes on for ever or what happens between two rests. Lucky Catch's rest is joined end to start over nine frames (the flow between them; the thin fishing line is
  laid in by hand, `with_line`, for the flow tears it). Movie Night's rests play there and back, so they need no joint. Where only the heroes move, a clip keeps just those rows and one still
  picture behind them (`-plate-`), a third of the size.
- **The caught fish** is cut out of the last frame of the catch (`luckycatch-catch.png`) and painted out of the frames after it: from there on it is the game's.
- **Made here beside his pictures**: the sky and boughs over the pond for tall phones, the ground under both scenes, the film strip, the countdown's 2 and 1, the wooden chest's parts
  (the purple one's in wood; if the owner sends his three chests open, they go in here).
- **The sounds** are the videos' own: `playtest/audio/luckycatch-catch.m4a` from frame 58 (2.417 s) to the end, `movienight-popcorn.m4a`, `-drinks`, `-reel`, `-tickets` over their clips, cut with
  `ffmpeg -ss <from> -t <length> -i source/<video> -vn -c:a aac -b:a 96k`.
