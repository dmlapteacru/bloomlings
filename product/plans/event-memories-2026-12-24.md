# Event memories in the profile: the plan and its draft

Status: **a draft for the owner's choice** (his word of 2026-12-24). Nothing of it is in the game. The screens and the film are drawn
with the game's own kit by the preview: `--memory-lab <dir>`, `--memory-film <dir>` (frames 860–875; `MemoryLab*.cs`).

## What the owner asked for

- The final pictures of the reconstruction events (Rooftop Romance, Earth Day) are kept in the player's profile.
- After an event's Collect everything disappears, the player is on Home and the focus goes to the profile icon.
- In the profile Achievements becomes a plaque that opens its own page; the memories' plaque stands under it, with a better name than
  "memory events".
- The memories' page lists the events; View opens the final picture in a photo card with a cross at its top right.
- New achievements show on the Achievements plaque, with the "!", and leave it once they were looked at on their page.
- The guide after the event: the profile icon, then the memories' plaque (the player must tap it), then View.
- The event's video may come into the card later, not now.

## The path (the film, seconds)

| When | What |
| --- | --- |
| 0–1.5 | Collect; the rewards go, the final picture stands sharp |
| 2.2–4.0 | A soft flash, it becomes a white photo over Home and hangs there |
| 4.0–5.0 | It flies into the avatar, which keeps the "!" |
| 5.5 | Guide 1: Home dimmed, the ring and the glove on the avatar, "Your picture is saved here!" |
| 8.3 | Guide 2: the memories' plaque, "Tap to open your memories!" |
| 11.0 | Guide 3: the first card lit whole, the ring on View, "Tap to see your picture!" |
| 12.7 | The small photo grows into the photo card without a jump; the guide is over |

## Rules

1. The guide runs once in a player's life, after the first finished event, and is offered at most twice. It waits for a quiet Home (no
   loading, no win hand-out, no open card) and, left half way, starts from the avatar again.
2. Later events: only the photo's flight, the "!" on the avatar and the plaque, and the NEW ribbon. Home is not dimmed again.
3. A memory belongs to an event's launch: next year's launch gives a photo of its own. Start over and Watch Again add none.
4. The Achievements plaque shows up to three new achievements, the latest first; with more, the ribbon tells the number. A new one is an
   achievement that reached a step (first, second, third) the player has not seen.
5. Opening the Achievements page clears its plaque: the "!" and the new ones go. In their place stand the three unfinished achievements
   closest to their next step, pale and smaller, under "Next goals"; only ones that today's levels can move.
6. On the page the new ones come first with their ribbon and green "Done!" for that visit. An earned medal is in full colour with the
   check, one not earned is pale with the padlock; "9/27" counts the checks. A tap still wears a medal.
7. Opening the memories' page clears its plaque's "!"; a photo's own NEW goes when that photo is opened. The "!" on Home's avatar
   shows while either plaque has one.
8. On the first start with this feature every step reached so far counts as seen, and players who finished an event earlier find
   its photo at once, marked NEW, with no forced guide.
9. A new event brings its final picture (9:16, the heroes inside one square), the square part, its name, its sticker and one colour; the
   pages need no new code.

## For the choice

- The photo card: 1 white photo (recommended), 2 wooden frame, 3 album page.
- The plaques: A cream (recommended), B coloured.
- The name: Memory Lane (recommended), Sweet Memories, My Moments.

## What the build has to do (checked in the code on 2026-12-24)

- **Achievements stand still today.** A round win calls `Meta.CompleteLevel(Level, Difficulty, boosters)` with no
  `AchievementAttempt` (`RoundLevelScreen.cs`), so on L1–L250 only four of the 27 can be earned: First Sprout and the milestones of 25,
  100 and 250. Seven more can be fed from what the round engine knows: Tough Bloom (Hard), Lotus Mind (Super Hard), Natural Talent (no
  boosters), Breathing Room (places used), Better Together (links), Key Keeper (latches), Picture Explorer (pictures). Chain Reaction
  needs a new rule: 219 of 250 saved solutions would earn it by the old one. Past wins can be filled in from the level data, all but
  the boosters and the places used.
- **Not to be earned on today's levels**, so never a next goal: Daily Bloom (the challenge is off), Deep Roots (no layers), Spring Keeper
  (no fountains), the four hero pictures, Sweet Life, Space Garden, and the level lines from 500 up. The owner decides what becomes of them.
- **A memory's source**: the event's file alone is not enough (Start over clears it), nor the grant ledger alone (a server economy writes
  none). A memory exists when the event is finished, or its run is above 1, or the ledger holds its grand reward by `ProductId`; once
  found, it is written to a record of its own with its day.
- The Rooftop still in the game is 720 px wide; the photo card shows it at about 880 px, so a new still is cut from the owner's 988 px
  video (`tools/rooftop-romance/source/finale.mp4`).
- Home is drawn ahead under the flight, so the phone never waits for its pictures there.
- The profile page belongs to the UI session: `ProfileScreen`, `ProfilePageLook`, `HomeScreen`, `GuidePainter` and `Spotlight` are
  touched only after it was told.
