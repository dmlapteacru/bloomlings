# Summer Fest: four ideas for its page (drafts, 2026-12-26)

Nothing here is in the game. The owner asked for several ways an event can progress that are not a trail ("a radically different mechanic"); the four, filmed in
`mock.html`: 1 bingo (four cards of 16 level pictures, the player picks which to play, a full row or column pays), 2 a living lagoon (a win calls one of three
unknown guests, five of a kind pay), 3 a sand castle of the player's own (a win gives one of three pieces, height marks pay), 4 a prize stand (tickets for wins,
the player picks what they buy). Once one is chosen, its parts move into the feature's own tools and the rest of this folder goes.

    TOY_THREADS=2 <blender python> tools/artkit/shelf.py tools/summer-fest/drafts/props_draft.py <work>/props pail-1 castle-1 parasol surf
    TOY_THREADS=2 <blender python> tools/artkit/shelf.py tools/summer-fest/drafts/props_sea.py <work>/props            # five minutes
    python3 tools/summer-fest/drafts/cards.py <work>
    node tools/summer-fest/drafts/run.cjs <work> film 0                      # 0 to 3; or: stills 0:4.7,1:2
