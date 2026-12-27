# 13 — Unlock & Milestone Roadmap

**Launch revision 2026-10-15:** the first release contains 2500 sequential levels. Long-run guidance and milestones beyond 2500 describe future content updates, not required launch content.
**Status:** LOCKED (2026-09-29)
**Owner amendment · 2026-10-26:** the **mechanic** unlock levels below are replaced by [`17_LEVEL_GENERATION_RULES.md`](17_LEVEL_GENERATION_RULES.md) §9 for new rounds; booster, store, meta and reward unlocks stay as written.
**Owner amendment · 2026-11-01 (content unlocks):** the Wardrobe moves L40 → **L44** and the Daily Challenge L50 → **L48**;
new planned features: Album scenes L27, Photo studio L60 (proposed), Master challenges L81, the Daily streak with the
Daily Challenge at L48 and a per-player access level for each calendar event. See the amendment block at the end and
[`plans/content-unlocks-plan-2026-11-01.md`](plans/content-unlocks-plan-2026-11-01.md).
**2026-11-02:** the Album scenes (L27) are implemented in both builds (spec 007-scene-album) in the Collection's menu
place; the Collection is switched off and kept as ballast.

This document defines **what the player unlocks as the global level number increases**.

It is separate from puzzle difficulty.

The goals are:
- frequent novelty in the first session;
- useful retention hooks early;
- complete core feature set by roughly Level 100;
- slower, sustainable milestones after that;
- support 5000+ levels without feature overload.

---

# A. Levels 1–10 — onboarding + rapid unlocks

## Level 1 — Core Play
Unlock:
- Source Pods;
- 5 Waiting Slots;
- 2 target variants;
- basic Win / Next flow.

Purpose:
player understands tap → work → clear.

## Level 2 — Third Target Variant
Unlock:
- third active target variant.

Purpose:
establish color/type ordering.

## Level 3 — Extra Slot Booster
Unlock:
- Extra Slot booster;
- one free charge.

Purpose:
first recovery tool and first economy hook.

## Level 4 — Shuffle Booster
Unlock:
- Shuffle;
- one free charge.

Purpose:
teach Source Tray manipulation.

## Level 5 — Hard Levels
Unlock:
- `HARD` difficulty label/profile;
- slightly higher reward.

Purpose:
create difficulty rhythm.

## Level 6 — Return Booster
Unlock:
- Return;
- one free charge.

Purpose:
direct recovery from premature pod commitment.

## Level 7 — Daily Reward
Unlock:
- simple daily reward claim.

Purpose:
first lightweight retention feature.

## Level 8 — Hidden/Mystery Preview
Preferred option:
- introduce first Hidden/Mystery-style Source mechanic **only if fairness design is already ready**.

Fallback:
- delay Mystery and use first Key preview instead.

This milestone must not force a weak mechanic merely to match reference cadence.

## Level 9 — Bloom Burst Booster
Unlock:
- Bloom Burst;
- one free charge.

Purpose:
fourth core booster.

## Level 10 — Leaderboard + Super Hard
Unlock:
- Leaderboard;
- `SUPER HARD` level profile;
- profile name/avatar frame baseline if needed.

Leaderboard primary metric:
- highest completed level.

Purpose:
long-term competition becomes visible very early.

---

# B. Levels 11–25 — complete basic game language

## Level 12 — Full Store
Unlock:
- booster purchase;
- Petal packs;
- Remove Ads surface.

## Level 14 — Key
First simple Key tutorial.

## Level 16 — Locked Source Pod
Key now unlocks Source content.

## Level 18 — Connected Pair
First two-pod commitment mechanic.

## Level 20 — Fourth family / broader target mix
If not already fully present:
- all four Bloomling families now participate regularly.

Can also be used for first additional target variant if four families were introduced earlier.

## Level 25 — Milestone Reward
Reward:
- booster bundle;
- Petals;
- visible 25-level badge/checkpoint.

No new navigation.

## Level 27 — Album Scenes (owner 2026-11-01; implemented 2026-11-02, spec 007-scene-album)
Unlock:
- the first album scene: one whole illustration with 3–5 elements, each revealed by winning its matching campaign
  picture; earlier matching wins count at once;
- a one-time chest for a finished scene.

Not a level selector and no new currency. Implemented on 2026-11-02 (`specs/007-scene-album/`): the Scene Album took the
Collection's place in the bottom menu (unlock `system.album` at L27, a locked place with the padlock before it); the
first scenes are the owner's Forest Glade (L1, L4, L7, L17) and Air Mail Garden (L54, L71, L76, L96), each object bound to
its picture code; the chest stands at the end of the progress bar under the medallions (the owner's change of 2026-11-02:
a tap shows its contents, Claim when the scene is complete) and holds 200 Petals, one Return and one Extra Slot charge
(`economy.album.chest.*`, after the owner's example until the owner fixes the contents). The Collection is
switched off, not deleted: ballast to reuse or delete later (`OPEN_QUESTIONS.md`).

---

# C. Levels 26–50 — Bloomlings identity expands

## Level 28 — Layered Tile
Unlock:
- depth-2 target layers.

This is a major Bloomlings-specific mechanic.

## Level 32 — 5-Variant Levels
5 active target variants can now appear routinely.

## Level 35 — Garden Gate / Heavy Blocker
Unlock:
- themed large route blocker.

## Level 44 — Wardrobe / Skins
Unlock:
- Bloomling cosmetic skins;
- simple wardrobe/store cosmetic surface;
- the catalogue's first wave (55 of the 89 current items can be chosen; later waves stay at L60/L80/L100).

This is our chosen system milestone (L40 until the owner's amendment of 2026-11-01).

It is intentionally not asserted as a copy of an unverified Colony Flow feature level. The Store's clearing styles
(Animations tab) keep their own L40.

## Level 45 — Additional Target Variant
Introduce another same-family variant into normal generator pool.

## Level 48 — Daily Challenge + Daily streak
Unlock (L50 until the owner's amendment of 2026-11-01):
- one optional daily puzzle;
- separate reward;
- does not affect main Level N;
- planned, not implemented: the Daily streak, a small bonus for consecutive daily wins (proposed every 7 wins, then a
  new cycle; length not final); a missed day only ends the current streak; and a calendar of 365 prepared daily
  puzzles (date → stable puzzle id).

## Level 50 — Milestone Reward
Milestone reward:
- cosmetic or booster bundle.

---

# D. Levels 51–100 — core feature set matures

## Level 60 — Fountain
Unlock:
- first environmental Bloomlings-specific mechanic.

Also at L60: the Wardrobe catalogue's second wave (69 of 89) and, proposed (planned, not implemented, not explicitly
confirmed by the owner), the **Photo studio**: a postcard of a hero in owned gear on a background from finished album
scenes and an owned frame, saved or shared by the player's own action; no second lock.

## Level 70 — 6-Variant Hard Levels
Hard/Super Hard profiles may use 6 active variants.

## Level 75 — Cosmetic/Profile Milestone
Reward:
- skin, frame or visible leaderboard badge.

## Level 80 — Locked Waiting Slot
Unlock:
- selected levels can temporarily reduce usable Buffer capacity.

Also at L80: the Wardrobe catalogue's third wave (84 of 89).

## Level 81 — Master Challenges (planned, not implemented; owner 2026-11-01)
Unlock:
- a permanent archive of 5 author-checked hard puzzles (first release), free retries, one reward and a master mark
  for the first win of each; no album, streak or purchase needed; Level N never changes.

## Level 90 — Mystery Tile or equivalent
Only ship if fairness tests pass.

Otherwise substitute another validated special-object variation.

## Level 100 — Major Milestone
Unlock/reward package:
- major cosmetic;
- large booster/currency bundle;
- new background/theme rotation;
- profile/leaderboard Level 100 badge.

By Level 100 the core product should feel fully opened.

---

# E. Levels 101–250 — combinations over constant new systems

## Level 125 — Depth-3 Layers
Layer stacks up to depth 3 enter advanced profiles.

## Level 150 — Chest / Sealed Garden Object
Optional validated blocker mechanic.

## Level 175 — Advanced Connected/Locked Combinations
Not a new UI feature; expands generator profile.

## Level 200 — Major Content Milestone
Reward:
- large bundle;
- prestige badge;
- additional target variant joins global pool.

## Level 225 — Advanced Hard Profile
More aggressive Buffer/source dependency profile.

## Level 250 — Environmental Object #2
Example:
- Statue;
- Bridge;
- Magical Seal.

Also grant prestige reward.

---

# F. Levels 251–500 — late mechanical progression

## Level 300
6 target variants become normal in advanced profiles.

Milestone reward.

## Level 350
Optional Mystery combinations / advanced environmental combinations.

## Level 400
Potential Connected Triple unlock on selected Hard/Super Hard levels.

Only if playtesting proves it adds value rather than frustration.

## Level 450
No mandatory new mechanic.
Use major reward/cosmetic.

## Level 500 — Core-System Completion Milestone
Reward:
- unique skin;
- profile/leaderboard frame;
- large booster bundle.

Rule:
after Level 500, major new mechanics become rare.

---

# G. Levels 501–1000 — mature loop

Primary progression becomes:
- board variety;
- Hard/Super Hard cadence;
- new target variants;
- milestone rewards;
- cosmetics;
- leaderboard.

Suggested milestones:

### Level 600
New cosmetic set / optional target variant.

### Level 750
Prestige badge + bundle.

### Level 1000
Major prestige milestone:
- exclusive Bloomling skin;
- leaderboard frame;
- large reward;
- theme refresh.

Do not require a new core mechanic.

---

# H. Levels 1001–2000

Suggested major milestones:

- 1250
- 1500
- 1750
- 2000

Each can grant:
- unique cosmetic;
- badge/frame;
- currency/booster bundle;
- occasional new target variant/theme.

**Level 2000** should be visually meaningful because players can realistically reach it.

---

# I. Levels 2001–5000+

Suggested prestige cadence:

- every 250 levels: medium prestige reward;
- every 500 levels: major prestige reward;
- every 1000 levels: exceptional cosmetic/frame.

Examples:
- 2500
- 3000
- 3500
- 4000
- 4500
- 5000

No need to add a new gameplay system at each milestone.

---

# J. Reward cadence between named milestones

After Level 100, a provisional generic cadence can layer over the exact roadmap:

## Every ~5 levels
- chance/guarantee of small booster/currency reward;
- occasional Hard level.

## Every ~10–15 levels
- Super Hard profile.

## Every 25 levels
- milestone chest/bundle.

## Every 50 levels
- stronger reward / cosmetic progress.

## Every 100 levels
- visible milestone celebration.

The exact Hard/Super Hard cadence should be irregular enough not to feel mechanical.

---

# K. Unlock rules

1. A new system unlock must be demonstrated immediately or within 1–2 levels.
2. Unlocking a booster grants one free charge.
3. A new mechanic gets showcase → practice → combination.
4. New target variants need less tutorial than new mechanics.
5. Do not unlock two major mechanics simultaneously.
6. By ~Level 100 most systems are visible.
7. By ~Level 500 the core mechanical vocabulary is nearly complete.
8. Level 500–5000 is sustained by combinations, generation, rewards, cosmetics and leaderboard progression.

---

# L. Open decisions to lock later

- Exact Level 8 unlock: Mystery Pod vs a safer mechanic.
- Exact Bloom Burst semantics.
- Whether Daily Challenge ships at launch.
- Exact Hard/Super Hard cadence.
- Exact leaderboard scope: global only vs weekly/global.
- Exact cosmetic unlock at Level 44 (Level 40 before 2026-11-01).
- Daily streak length (7 proposed) and its bonus; album, challenge and event reward budgets.
- Photo studio at L60: proposed, not yet explicitly confirmed by the owner.
- Which target variants enter at Levels 45/200/etc.

## Owner amendment · 2026-10-26 — level generation rules

Mechanic introductions (two meetings each, on Normal, alone): hidden pods 6/8, links 11/13, Sprig bridge 16/18,
Twig latch + acorn key 51/53, Drop canal 101/103, Twig shutters 151/153, Twig repair of the fifth slot 201/203, Bloom
bud 251/253, Bloom seed 301/303, Drop well 351/353, Drop hidden cells 401/403, stacks 451/453 ([`17_LEVEL_GENERATION_RULES.md`](17_LEVEL_GENERATION_RULES.md) §9).

The roadmap entries for Key (L14), Locked Source Pod (L16), Connected Pair (L18), Layered Tile (L28), Garden Gate
(L35), Fountain (L60), Locked Waiting Slot (L80), Mystery Tile (L90), Depth-3 Layers (L125), Chest (L150) and the
like no longer set mechanic levels for new rounds. Layered tiles, Fountain, Chest, Statue and Stones are not in the
approved set of 12 types (`04_MECHANIC_CATALOG.md`). Hard from L5 and Super Hard from L10 become the calendar of 17
§5: L5 and L10 are Hard, L15 is the first Super Hard.

## Owner amendment · 2026-11-01 — content unlocks

The owner's content-unlocks plan (revision 4,
[`plans/content-unlocks-plan-2026-11-01.md`](plans/content-unlocks-plan-2026-11-01.md)) added to the roadmap at the
owner's request. Thresholds are the **reached current level** (L44: L43 is completed and L44 can be started). The
round mechanics' calendar of 17 §9 is unchanged.

| Level | Feature | Status |
|---|---|---|
| L7 | Daily Reward | Kept; implemented |
| L10 | Leaderboard | Kept; implemented |
| L12 | Store | Kept; implemented |
| L25, L50, L75, L100 … | Milestone rewards | Coins only since 2026-12-27 (`content/roadmap/milestones.json`, the last amendment) |
| L27 | **Album scenes** (in the Collection's menu place; the Collection switched off) | Owner-confirmed; implemented 2026-11-02 (spec 007, `system.album`) |
| L40 | Store clearing styles (Animations tab) | Unchanged; a different feature from the Wardrobe |
| **L44** | **Wardrobe** (was L40) and its first catalogue wave (55 of 89) | Owner-confirmed; implemented in `content/roadmap/unlock-roadmap.json` and the cosmetic catalogue |
| **L48** | **Daily Challenge** (was L50) | Owner-confirmed; implemented in the runtime roadmap (the challenge itself stays switched off with round levels, spec 006 FR-063) |
| L48 | **Daily streak**: a bonus for consecutive daily wins (proposed every 7, length not final) | Planned; not implemented |
| L60 | Wardrobe wave 2 (69 of 89) | Kept; implemented |
| L60 | **Photo studio** | Proposed in the plan, not explicitly confirmed; not implemented |
| L80 | Wardrobe wave 3 (84 of 89) | Kept; implemented |
| L81 | **Master challenges** (5 strong puzzles first) | New; owner-confirmed; not implemented |
| L100 | Wardrobe wave 4 (all 89), next scenes and challenges | Kept / content plan |
| L150+ (guide only) | Hero errands | Deferred; no fixed level |
| Per player, per event | **Calendar event access**: at the first entry while an event is active, `eventUnlockLevel = max(30, L₀ + 7)`, stored once per player and event release, never recomputed | New; owner-confirmed; not implemented |

Rejected or deferred: secret search (rejected), hero errands (deferred, L150+ only a guide), outfit collections (last,
optional, no level), an Endless Stash with paid barriers (no), a Pass (not now), expeditions as a second shell (no).
The fixed event access at L15 of an earlier revision is cancelled.

Existing saves keep unlock flags they already earned: a player who reached L40–L43 before this change keeps the
Wardrobe (earned flags are never removed); one at L48–L49 gets the Daily Challenge flag at the next launch
(`ProgressionService.Initialize` raises every unlock up to the current level).

## Owner amendment · 2026-12-27 — rewards for levels are coins only

The owner: «убери эти награды. они скрытые. найди все награды за уровни кроме монет и убери, а то забудем потом». Every reward this
document names for reaching a level (the bundles, skins, frames, badges and leaderboard markers of Levels 25, 50, 75, 100, 200, 250 … 5000, §F–§J)
is replaced by coins: every 25th level 50, every 50th 100, every 100th 300, every 250th 500, the largest only
(`content/roadmap/milestones.json`). The booster every tenth level gave from Level 20 is gone too. Unlocks stay as they are, with a
booster's one free charge at its unlock (§K 2). What was removed and its one picture: `archive/level-rewards-2026-12-27/`.
