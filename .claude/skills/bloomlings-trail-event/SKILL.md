---
name: "bloomlings-trail-event"
description: "Make a seasonal event with a map page like Heart Week and Egg Trail: a trail with stops over a series of event levels, a bar, rewards at each stop, a grand prize at the end, saved and paid once. Covers the plan, the map drawn from toys, the stops' own show, the texts, slots and records, the bubble on Home, the frames, checks and the film. Use when the owner asks for a new event of this kind (Halloween, Christmas, summer), a new map for one, or a change of Heart Week or Egg Trail."
argument-hint: "Which holiday, its dates, its stops and grand prize, the owner's pictures if any"
user-invocable: true
disable-model-invocation: false
---

# An event with a map

The page, its rules, its saving and its prizes are written once; an event is data, pictures and a few drawing functions. Egg Trail is the example to read:
everything of its own is in the files below, and it took no change of the shared ones.

| Shared, not to copy | What it does |
|---|---|
| `Meta/MiniGames/TrailGame.cs`, `TrailRewards.cs`, `EventFile.cs` | wins, stops, the grand stop's three states; each stop paid once under its key; the file and its `.bak`; a won level's own coins by its class: `EventRewards.CreditLevel`, called by the level through `IEventPage.Pay` |
| kit `TrailLook.cs`, `TrailText.cs` | the page's layout, the glide, the texts every event needs |
| playtest `TrailScreen.cs`, `TrailSession.cs` | the page: map, bar, header, Level button, taps, tooltip, explainer; the moments (`WonAt`, `GrandAt`, `GrandOpenAt`, `CollectedAt`) |
| playtest `TrailEvent.cs` | the hooks an event fills, each with its note; the table `TrailEvents.Pages` |

| An event's own | Egg Trail's |
|---|---|
| the levels' series, published | `content/events/easter/` (skills for levels build it; `content/events/events.json` names it, with its `"page"`); its large scenes are drawn by `content/rounds/readable-2026-12-26/STYLE.md`: at most nine shades, few big things, at most five of 2000 cells and more an event |
| the plan: launch id, what the stops hold, window, whether the grand stop waits for a tap | `TrailPlans.EggTrail` |
| the map and the pictures | `tools/egg-trail/` → `Decor/eggtrail-*`, `EggTrailSheet.cs`, `EggTrailData.cs` |
| where things are at a moment | kit `EggTrailLook.cs` |
| the drawing | playtest `EggTrailScreen.cs` (`EggTrailEvent : TrailEvent`) |

**An event need not be a trail.** Summer Bingo (the owner's word of 2026-12-26: "a radically different mechanic") is a page of its own over the same shared parts: `EventGrand` (the grand prize that waits),
`EventPayer` (each prize paid once), `EventFile`, playtest `EventPage.cs` (`IEventPage`: how a level goes back to its event's page), `ChestOpeningView`, `RewardTips`, preview `SlowPhone`. Its own:
`BingoGame`, `BingoPlan`, `BingoRewards` (pure rules), kit `BingoLook`, playtest `BingoSession`, `BingoScreen`, `tools/summer-bingo/`. Offer the owner several mechanics as short films before building one.

## In this order

1. **Ask nothing that can be shown.** The owner's pictures first; else a draft: the map with its stops and one opening, as a film from the preview (§7 of
   `bloomlings-motion`). Dates: `product/plans/album-season-scenes-2027.md`. What the stops hold is a table in `TrailPlans`; a grand prize that everyone already
   owns for free is no prize: look in `AvatarCatalog` / `CosmeticCatalog` and tell the owner.
2. **The map** (skill `bloomlings-art`): 1080 × 9600, four tiles, the start at the foot. `layout.py` holds the way, ten stops, what stands where; `map.py` paints the
   ground and lays the toys far to near with shadows (its brushes are `tools/artkit/ground.py`); `--draft` keeps the ground while things are moved, `--names` lists the renders it needs. Keep 230 px round each stop free for its opening, things
   off the trail, 180 px at each side clear of what must be read (the balloons rise there), the grand stop at least 560 px under the map's top (the header hides that).
   Stops lie left and right in turn, 900–1000 px apart. The first one at least 650 px up and its first steps over 275: lower is the Level button, and a new player
   would see nothing happen for the first wins.
3. **The sheets**: `sheets.py` writes the moving pictures, the kit's cells and the data (stops, steps, hubs) from the *same* `layout.py`, so nothing is typed twice,
   and the records (`artkit/records.py`).
4. **The look**, pure functions of the seconds since a moment (skill `bloomlings-motion`): what comes along the trail for a win (prints, 0.85 s), the stop reached
   (rocks and cracks 0.85 s, opens, the rewards rise, hang, leave: 2.15 s), the camera nearer and back, the glide on. The grand stop: forward over a dark page
   1.0 s, waits for a tap, opens, everything out, Collect at 2.7 s.
5. **The event class**: data, times, `Pictures` / `StopPictures` / `GrandPictures` (all asked for ahead: a picture first asked for when due freezes the phone),
   `DrawTrail`, `DrawBehind`, `DrawStop`, `DrawAbove`, `DrawFinale`, the icons, the logo, the number's shape. Light goes *behind* a thing, not over it.
6. **One line** in `TrailEvents.Pages`, the `"page"` in `events.json`, texts `<prefix>.*` (the names in `TrailText`; the check `TrailTextTests` gets a line), slots
   `<ui.prefix>.*`, `PhoneTextureProfile`, `AndroidPainter`'s mipmap list, `-- --inventory`.
7. **Frames** (`EggTrailFrames.cs` is the list to follow: start, a win on the way, cracking, rewards, on the way, tooltip, top, grand waiting / breaking / open / not
   saved / collected, the grand stop's tooltip, the "How to play?") at 19.5x9, 16x9 and 21x9; the film. Every preview run checks each
   event by itself: `TrailLoadingCheck` (a slow phone; alone with `--trail-loading`) and `TrailEventsCheck` (its texts, its own launch, file and slots). Its (i) is `HowToPlay.Trail`:
   give it the piece of the map that shows the way best (`Way`) and the `howto.*` texts; `HowToCheck` holds it to every screen.

## What went wrong before

- Drafts were looked at a whole page at a time, and every egg ahead stood there cracked: `default` of a pose must be the thing at rest. Look at each state enlarged.
- What a waiting grand stop shows is the chest written down with the last win (`ChestOf`), not the plan's: an update may have changed the plan.
- Collect is done only when the player's save holds the prize; until then no other avatar may be picked and no file may say "completed". A random test with kills and
  full disks found three ways to lose it.
- Prints with the hind feet in front read as going down. Single paws, toes ahead, left and right in turn; a test checks the direction.
- Things cut out of other pictures had holes. Everything is modelled whole.
- A tile drawn with `Sprite` is *fitted* into its box and leaves a hairline of sky between two tiles: `SpritePart` with the whole source.
- Lines of many short pieces with transparency show a dot at every joint: opaque.
- The tap place of the grand stop met the test button's at the map's top: `Focus` cannot go higher than the map; make the place lower.
- `EventRewards` writes the grant and the prize in one save; never add coins anywhere else. A write that fails leaves the button for another tap.
- A new profile, a restart in the middle of a show, a clock put back: the frames of Heart Week (478) and `TrailRewardsTests` cover them for every event.
