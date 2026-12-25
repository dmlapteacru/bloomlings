# Event memories in the profile: Memory Lane

Status: **built in the full playtest** after the owner's choice of 2026-12-24 ("yes": the white photo card, cream plaques, the name
Memory Lane). Unity is not ported. The look and the times are `specs/005-reference-look/contracts/look.md` §6.30; the drafts he chose
from (a wooden frame and an album page for the photo, coloured plaques, "Sweet Memories" and "My Moments") are in the commit
f54bb0ae6. Preview: frames 860–876, `--memory-motion`.

## What the owner asked for

- The final pictures of the reconstruction events (Rooftop Romance, Earth Day) are kept in the player's profile.
- After an event's Collect everything disappears, the player is on Home and the focus goes to the profile icon.
- In the profile Achievements becomes a plaque that opens its own page; the memories' plaque stands under it, with a better name than
  "memory events".
- The memories' page lists the events; View opens the final picture in a photo card with a cross at its top right.
- New achievements show on the Achievements plaque, with the "!", and leave it once they were looked at on their page.
- The guide after the event: the profile icon, then the memories' plaque (the player must tap it), then View.
- The event's video may come into the card later, not now.

## The path

1. Collect: the rewards go, the finished scene stands sharp over the screen while Home is made ready under it (about a second).
2. A soft flash makes it a white photo over Home; it hangs there for a second and flies into the avatar, which keeps the "!".
3. The guide: the avatar ("Your picture is saved here!"), Memory Lane's plaque ("Tap to open your memories!"), View ("Tap to see your
   picture!"). Only the lit place takes a tap; on the profile's pages the system back waits (on Home it leaves the app, as always).
4. The small photo grows into the photo card with the red cross at its top right. The guide is over.

## Rules

1. The guide runs once in a player's life, after the first finished event, and is offered at most twice. It waits for a quiet Home (no
   loading, no win hand-out, no open card) and, left half way, starts from the avatar again. The prototype's start over in an event lets
   it run again after the next Collect. A player who taps the avatar before the first step goes on with the second; one who opened a
   photo alone gets no guide.
2. Later events: only the photo's flight, the "!" on the avatar and the plaque, and the NEW ribbon. Home is not dimmed again.
3. A memory belongs to an event's launch: next year's launch gives a photo of its own. Start over and Watch Again add none.
4. The Achievements plaque shows up to three new achievements, the latest first; with more, a red "+N" on the third counts the rest.
   With fewer the closest goals fill the row, never the next step of one that stands there new. A new one is an achievement that reached
   a step (first, second, third) the player has not seen.
5. Opening the Achievements page clears its plaque: the "!" and the new ones go. In their place stand the three unfinished achievements
   closest to their next step, pale and smaller, under "Next goals"; only ones that today's levels can move. Once every
   level is won the last three earned stand there instead.
6. On the page the new ones come first with their ribbon and green "Done!" for that visit. An earned medal is in full colour with the
   check, one not earned is pale with the padlock; "9/27" counts the checks. A tap still wears a medal.
7. Opening the memories' page clears its plaque's "!"; a photo's own NEW goes when that photo is opened. The "!" on Home's avatar
   shows while either plaque has one.
8. On the first start with this feature every step the player had already reached counts as seen; what the past wins on the round levels
   add (below) is new. Players who finished an event earlier find its photo at once, marked NEW, with no forced guide.
9. A new event brings its final picture (9:16, the heroes inside one square), the square part, its name, its sticker and one colour; the
   pages need no new code.

## How it is built

- **Achievements on round levels.** Until now a round win recorded nothing, so only four of the 27 could be earned on L1–L250: First
  Sprout and the milestones of 25, 100 and 250. Now a win of the main run records seven more (`RoundAchievements`): Tough Bloom (Hard),
  Lotus Mind (Super Hard), Natural Talent (no boosters, from L11), Breathing Room (three places at most and no booster, from L11), Better
  Together (links), Key Keeper (latches opened), Picture Explorer (different pictures). Past wins are filled in from the levels' data, all
  but Natural Talent and Breathing Room, which nobody recorded. What is new is `AchievementNews`.
- **Memories** are `EventMemories` in the save's statistic groups (merged by the larger value). A finisher from before is found by the
  event's own state (finished, or its run above 1) or by the grand chest's ledger entry, whichever is left.
- **Pictures**: `tools/event-memories/prepare_memories.py` cuts each event's three from its finale video at its own size (Rooftop
  Romance's at 988 px; the finale's still in the game is 720). A new event adds its line there and in `MemoryCatalog`; the pages need
  nothing else.
- **On a slow phone** nothing holds the page: Home's pictures are made under the finished scene (2.8 s at most), the big photo is asked
  for when Memory Lane opens and waited for 0.8 s at most.

## Open, for the owner

- **Achievements nobody can earn on today's levels** stay on the page until the owner reviews them (his word of 2026-12-24: "leave them
  so I do not forget"; the list with each one's reason is `product/OPEN_QUESTIONS.md`, № 21), pale with the padlock and never a next goal: Daily Bloom (the challenge is off),
  Deep Roots (no layers), Spring Keeper (no fountains), the four hero pictures, Forest Friend, Sweet Life, Sea Stories, Space Garden, and
  the level lines from 500 up. Chain Reaction needs a new rule: 219 of 250 saved solutions would earn it by the old one.
- **Last steps that wait for more levels** (the most L1–L250 allow): Natural Talent 240 of 250, Tough Bloom 29 of 50, Lotus Mind 21 of
  25, Key Keeper 85 of 100.
- The event's video in the photo card, later; the picture's lower right corner is kept free for its button.
