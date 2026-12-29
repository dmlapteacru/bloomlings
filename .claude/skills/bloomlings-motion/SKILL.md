---
name: "bloomlings-motion"
description: "Make or change an animation in the Bloomlings playtest: a passage between stages, a chest or egg opening, rewards flying, a landing, a pop, an idle act, a page's entry, a finale; and film it for the owner. Holds the shared curves (Motion.cs), the film harness (Film.cs), the accepted times, the owner's rules on what a motion must never do, and the checks that it never freezes a phone. Use whenever something on a screen should move, when the owner says a motion is too fast, jerky, lifeless or wrong, or asks for a video."
argument-hint: "What moves, on which page, from which moment, reference"
user-invocable: true
disable-model-invocation: false
---

# An animation for the game

## 1. The one scheme

Every show in the game is built the same way; keep to it.

1. **Pictures**: skill `bloomlings-art`, one sheet, its cells in a generated `<Feature>Sheet.cs`.
2. **The kit** (`client/Assets/Bloomlings/UI/Design/<Feature>Look.cs`, engine-free): what is where at a moment, as pure functions of *the seconds since
   the moment it began*. No state, no "current value moved a little each frame". So a page closed and opened again, a slow phone, a film and a test
   all see the same thing, and a tap never waits.
3. **The session** (`playtest/design`) keeps only the moments (`WonAt`, `OpenedAt`) and what is saved. What a show pays is saved *before* it plays.
4. **The painter** (`<Feature>Screen.cs`) draws the cells at the poses with `Kit.Cell(p, cell, x, y, unit, turn, alpha)`. Nothing is computed twice, nothing is
   allocated in a frame. A picture's name: `Kit.SheetPicture(cell)`; else `PainterBase.DecorPrefix + "name"` for a PNG, `+ "map.jpg"` with its ending for a JPEG.
5. **A film** at true speed, looked at frame by frame (§5), then **tests** (§6).

Curves come from `Motion.cs`: `Span` (even share of a time), `Glide`/`Smooth` (large things), `Out` (arrives), `In` (leaves), `Back` (pops up),
`Bump`, `Ring` (a knock ringing out), `Rock` (soft, from rest to rest), `Knock` (rocks, grows and ends in a break), `Hop` (thrown between two points), `Thrown`
(falls), `Vary` (each thing its own number without a list). All are safe before their start and after their end. What rocks and then breaks: `Knock(s, 6.5f, 2.5f, length)`
and, from its end, `Ring` with the opposite sign; it passes its middle at full speed, so nothing halts (`Rock` would come to rest first). Do not write private
copies; 53 older files have them (30 clamps, 33 `Smooth`s, some of which run away outside 0–1, and `Ease` means four different things): change those only when you
work on the file anyway.

Ready shows to use as they are, before inventing one:

| Need | Take |
|---|---|
| A lock springing off, a dividing line taken in and grown again, rows going up through a light that stands still | `BloomPassOpening`, `PassDivider` |
| A show's sounds, each at its moment | `MomentSounds` |
| A stage's reward seen at the bar | `StageReward` + `StageRewardView` |
| A reward claimed on a page: large on the dark, "Tap to claim", into its place | `RewardShow` + `RewardShowView.Draw` (kit `RewardShowLook`); a gift chest opens in it |
| A page's (i) | `HowToPlay`: three or four steps from the game's own pictures; never point at the page's parts |
| A last chest opening | `ChestOpening*` + `ChestOpeningView` |
| A stop's thing opening: it rocks, breaks, its top flies off, light, the reward out and away | `EggTrailLook.Opening / Top / Light / Burst / Reward`, drawn as `EggTrailScreen.Egg` does; a box with a lid, from the model to the film: `tools/artkit/examples/present/` |
| A bar filling, a checkpoint reached | `ProgressMotion`, `ProgressBars`, `CheckpointTrack` |
| Doors, curtains | `MiniGameDoors` |
| A passage's pace | `PassagePace` (one line a passage) |
| A card's press, tooltip, padlock sway | `RewardCards.Touched / Lock / Tip`, `RewardTips` |
| A bubble's small idle act | `BubbleIdle` (the act is data) |
| Tokens flying from a win to Home's bubbles | `HomeRewardFlight` |
| Confetti | `WinLooks.ConfettiBurst` |
| A map with stops along a trail | skill `bloomlings-trail-event` |

## 2. What the owner accepts (his words, all of them corrections)

- Nothing round contracts or puckers; nothing halts even for a split second between two motions; nothing can be read as a crude joke.
- Slow enough to understand: a motion of the whole screen about 1 s, a small stage's passage 3–4 s in all. "Whoosh, whoosh, it ripples" is too fast.
- The reward is seen first: it hangs for one to two seconds with its count, then flies; only then the page goes on.
- No endless pulsing. What waits rocks or shines once every several seconds. A padlock sways softly, 1.2 s.
- An idle act is about a second long, begins and ends at rest, its own for each thing; few things shine; neighbours never one after the other.
- Direction must be read at a glance: a walker's prints have their toes ahead, left and right in turn. (True hare tracks have the long hind feet in
  front and were read as going backwards, 2026-12-25.)
- Things leave the way they came or fly on; they do not just vanish. A thing thrown goes in an arc and lands with a small ring.
- Several weights at once: the body, then what hangs on it a little later (`Ring`), then dust or petals.

**Layers of a thing that opens**, back to front: its shadow, the light behind it, what it stands in at the back, the open thing, the light inside, what is still inside,
its near wall (`near_wall`, skill `bloomlings-art` §3), what it stands in before it, the flying top; the reward, once out, last. Small things thrown over the far rim go
behind the whole thing. A thing changes its layer only at a moment when nothing overlaps it, else it jumps (snowflakes did).

## 3. Times that were accepted

Pop up 0.35–0.45 s (`Back`); a reward out of a chest 0.6 s, the next one 0.16 s later, hanging about 1.5 s; a crack 0.7 s; a lid's or shell's arc 0.9 s; a
glide of a map to the next stop 1.3–1.5 s; a fade of the page's furniture 0.45 s; a finale's figure coming forward 1.0 s; a card opening 0.22 s, closing 0.12 s;
a press to 0.94 in 0.1 s; prints or steps 0.8–0.9 s for a win.

## 4. The phone

- It keeps its last whole frame until every picture asked for is decoded: one missing picture freezes the page, its clock and its taps. Ask ahead:
  `IPictureWarmer.Warm` (idle work), or draw under `ITransientPictures.Transient` what may come late. `HasSprite` only says that a picture exists.
- The opening waits for its pictures, but never longer than about 0.8 s.
- Names of pictures are made once, not joined in a frame. One mesh, one action, refilled.
- Nothing that grows frame by frame is a picture of its own size (a filling bar held a slow phone for 99 of 133 draws, 2026-12-28): one picture at its full size, its
  parts moved or clipped, as `ProgressBars.ChannelAndFill`. What a scroll will bring into view is asked for before it starts.
- `FillRoundGradient` fades wholly with its first colour: one that comes out of nothing is drawn upside down from its strong end (`PushSquash(1, -1, ...)`).
- Outlined letters fade as one layer (`PainterBase.FadesWhole`) or are scaled away; never pass by pass (they turn brown).
- New sheets: `PhoneTextureProfile`, `AndroidPainter`'s mipmap list, how heavy (skill `bloomlings-art` §5). Cells on whole pixels.
- Prove it: a check with the phone's late pictures (`WinLoadingCheck.PhonePictures`, as `MemoryLoadingCheck`, `LoadingScreenCheck`) that no frame of the
  show is held. A film cannot show this: the preview has every picture at once.

## 5. The film

`playtest/preview/Film.cs`, and nothing else, for a new film: `Until` plays on, `Shoot` keeps frames, `Tap`, `Still`; it prints the ffmpeg command with the
right rate. (`Fixtures.Run` steps at least 1/30 s whatever it is asked: three videos of 2026-12-25 played twice as fast.)

- A page of the app: `new Film(content, dir, name, wins: 60)`. A draft, or a prop's own show, that is no page of it: `new Film(dir, (p, now) => Draw(p, now))`.
- Register it in `Program.cs` as `--<feature>-motion <dir>`. The pictures of Decor are embedded, so build after every new sheet too, or the film shows the old one:

      dotnet build -c Release playtest/preview -m:2                                                       # half a minute
      dotnet run -c Release --no-build --project playtest/preview -- --<feature>-motion <dir>             # seconds
      python3 tools/artkit/strip.py <dir> <strip.png> --at 1.65 --step 2 --count 8 --crop .1,.3,.9,.8     # one a turning point

- A long film is shared between processes, each writing its own frames into the same (emptied) folder: `BLOOMLINGS_FRAME_FROM=300 BLOOMLINGS_FRAME_UNTIL=600`
  before the command; the frames left out cost almost nothing. Three or four side by side on four cores.
- In a worktree the preview builds and runs with `client playtest core tools/slingshot-physics` and of `content` `curated catalog events game pictures profiles readability
  roadmap showcase` (without `curated` it stops at "must contain 2500 levels"); leave out `tools/heroanim` (900 MB).

Before sending, look at strips of consecutive frames of every turning point (each 2nd or 3rd frame, eight in a row): jumps, a
thing standing still, one thing through another, wrong order of layers are seen there, not in the video. Send the owner an mp4 (H.264, yuv420p, 720 px wide),
say its length and that it is at the game's speed.

## 6. The tests

For every pose function: finite and in range from −1 s to long after its end; no jump (step 1/120 s, limit a few times the mean step); at rest at both ends;
a share that covers or opens only grows. Cells inside their sheet and apart. Models: `SprigGardenPassageTests`, `ChestOpeningTests`, `DropletPassageTests`,
`EggTrailLookTests`. A draft in the preview has no such tests: it checks its poses at the start of its own film command and refuses to film when one fails
(`WinterPresentFilm.Checks` in the example).

## 7. When it is new and large

Show the owner drafts first: three clearly different ideas as short films, the preview's only (a file in `playtest/preview`, not in the game), and say which
you would take and why. Build the chosen one. Every change of a look goes into `specs/005-reference-look/contracts/look.md` (a section of its own), the
preview gets its frames, `playtest/README.md` the film's command.
