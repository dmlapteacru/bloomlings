<!--
Sync Impact Report (2.0.0 -> 3.0.0, 2026-12-20)
- Changed: VI. Fair Monetization, No Power Creep: the rule "There are no lives or energy gates: a failed or abandoned
  attempt costs nothing" is replaced by the lives rule: at most 5 lives, each coming back by itself 25 minutes after the
  one before; a life spent only when the player leaves a round level himself in its middle (after its first tap, before
  it is won or lost); a lost, won or restarted round costs none; a round already started is never stopped for want of a
  life; with no life left a new level waits for the next one, and waiting alone is always enough (no level requires
  money or ads). MAJOR: a principle's guarantee is redefined in a backward-incompatible way.
- Why: the product owner's word of 2026-12-20 in the session: «Вводим понятие жизней у нас в игре ... по дефолту 5
  жизней, они восстанавливаются в течение 25 минут ... Ты теряешь именно при выходе из раунда. Именно сам, когда
  игрок сам это делает» (at a loss no life is lost); the amendment approved the same day: «Да, правь конституцию».
- Migration: no level, picture or save migrates; a save without lives starts with all 5 (the playtest's lives.txt,
  the engine-free Meta/Lives/Lives.cs). Unity does not have lives yet.
- Not affected: no pay-to-win, optional boosters and rewarded ads, the ad placements, exact matching, determinism,
  validated content and every other principle (VI is not NON-NEGOTIABLE, so no spec change is required).
- Status: decided by the product owner on 2026-12-20 (the words above, in the session).
- Templates and docs: CLAUDE.md (version, the invariants' summary, the lives paragraph); no spec template change.

Previous: 1.5.1 -> 2.0.0 (2026-12-19): the symbols mode for colour-blind players removed from II; materials are told
apart by hue alone.
-->
# Bloomlings Constitution

## Core Principles

### I. Colony Flow Structure, Bloomlings Identity

Bloomlings keeps the gameplay structure of *Colony Flow!* (ABI Games):

- numbered source pods in a stacked tray;
- 5 Waiting Slots;
- automatic workers that clear only the reachable matching work;
- partial completion;
- the jam as the fail state;
- no timer;
- a linear Level N;
- a minimal Home → Play → Level → Next flow.

Bloomlings differs through its own identity:

- the four Bloomling families with exact target variants;
- picture-first levels whose finished picture is revealed;
- the garden theme;
- the Bloomlings-specific mechanics.

Rules:

- A change to the core loop's structure MUST go through a spec, and the product owner MUST decide on it explicitly.
- The product MUST NOT reuse Colony Flow's name, characters, art, audio, level pictures or interface graphics.

Rationale: The reference structure is proven and simple. The product's value comes from keeping that simplicity while
owning a distinct identity.

### II. Exact Matching on an Unambiguous Board (NON-NEGOTIABLE)

- A Spirit Pod clears only tiles of its **exact target variant**. A family (Sprig, Bloom, Drop, Twig) is never a
  wildcard.
- Work accounting is kept per variant, never per family.
- Every gameplay cell MUST be exactly one thing at any moment and MUST never look partially occupied.
- On board cubes a variant MUST be identifiable by hue. Every pair of the palette MUST pass the readability test under
  normal vision (smallest CIEDE2000 at least 10). Two variants of the same family MUST be as easy to tell apart as two
  unrelated colors. Neither icons nor symbols are required on cubes, pods or places.
- No pair of variants may share a level before it passes the readability tests.

Rationale: Colony Flow-like depth comes from many exact colors. Readability is what keeps that depth fair.

### III. Deterministic Simulation (NON-NEGOTIABLE)

- The same level definition plus the same sequence of accepted commands MUST produce the same outcome and state hash
  on every device, platform, animation speed and frame rate.
- Under the live timeline a command carries the model time at which it was accepted, as an integer (microseconds), and
  "the same sequence of accepted commands" includes those times. Model time advances only by the rules' own steps and
  by the times the client passes in. Device time MUST NOT enter the rules.
- The rules live in **one** pure C# implementation with no engine dependencies. The client, solver, generator,
  pipeline and tests all share it.
- Rules code MUST NOT use:
  - wall-clock time or floating-point logic;
  - unspecified randomness;
  - collection order that depends on hash iteration;
  - time-based budgets.

  Its only randomness is a specified, seeded PRNG, and its budgets count nodes.
- Presentation replays the core's event log and MUST never influence rules.

Rationale: Determinism is what makes solver validation, replays, support, fair leaderboards and "same level for every
player" possible.

### IV. Validated, Fair Content (NON-NEGOTIABLE)

Every shipped level MUST have all of the following:

- solver validation, with a stored winning trace;
- a solution that needs no boosters;
- exact per-variant accounting;
- no inaccessible mandatory content;
- no mechanic or variant before its unlock level;
- no failure that can only be avoided with hidden knowledge;
- a readable palette;
- a stable, versioned definition.

In addition:

- Every non-tutorial level MUST be losable through bad choices.
- Every level MUST be built picture-first from an approved base picture and certified solution-first by the
  solver. Generated levels MUST NOT use random color painting. Hand-curated levels (onboarding, mechanic
  showcases) are allowed and pass the same validation.
- Publishing MUST fail if any level violates these rules.
- A shipped level MUST NOT change unless the fix is deliberate and versioned.

Rationale: With 5000+ generated levels, trust depends on validation that is automatic and cannot be bypassed.

### V. Difficulty from Decisions, Not Grind

Difficulty MUST come from:

- source ordering;
- dependencies;
- the number of variants;
- combinations of known mechanics.

The following are forbidden:

- tile hit points;
- timers;
- move limits;
- random spawning;
- manual path drawing;
- repetitive tapping.

A failure must read as "I committed that pod too early", never as "the game hid information".

- Difficulty moves in waves with relief levels; it MUST NOT climb monotonically.
- Major new mechanics become rare after about Level 500.
- Each unlock introduces at most one major mechanic.

Rationale: Planning-based difficulty keeps the game relaxing and fair across thousands of levels.

### VI. Fair Monetization, No Power Creep

- Boosters are optional tools for recovering from mistakes. No level may require spending money or watching ads.
- Nothing may change the exact-matching rule or give Bloomlings extra power. This applies to boosters, cosmetics,
  rewards and progression. Cosmetics MUST NOT reduce readability.
- Lives (the product owner, 2026-12-20): the player has at most 5 lives, and each comes back by itself 25 minutes
  after the one before. A life is spent only when the player leaves a round level himself in its middle, after its
  first tap and before it is won or lost. A lost, won or restarted round costs none, and a round already started is
  never stopped for want of a life. With no life left, a new level waits for the next life to come back; waiting alone
  MUST always be enough, so no level requires spending money or watching ads to be started or finished.
- Interstitial ads never appear during a level, right after a fail, or in onboarding.
- Rewarded ads are always optional and started by the player.
- Personal data is used for ads or analytics only after the consent that the platforms and the law require.

Rationale: A long-run, relaxing puzzle keeps players through trust, not pressure.

### VII. Simplicity, Readability and Offline-First

- The product MUST stay strictly flat 2D, calm, minimal and board-dominant. Flat 2D means that what the player plays
  and navigates is drawn from flat 2D pictures at runtime: no 3D scene, camera, model or runtime perspective
  projection, and no free camera, rotation or zoom-dependent perspective. Depth drawn in the plane (outlines, lips,
  gloss, shadows) is flat 2D.
- The board's cubes, the pods and the pieces in the Waiting Slots MAY be drawn as volumetric pictures seen from one
  fixed tilted viewpoint, as in Colony Flow: foreshortened top faces, front faces where the cell in front is empty,
  and side faces whose width follows the column's position (left of centre shows the left side, right of centre the
  right side). The board stays a flat grid of cells for the rules, and hit areas follow the drawn top faces.
  Navigation screens keep their flat layouts.
- Pre-rendered 3D illustrations, shown as flat pictures, MAY appear on meta screens: Home, the win and milestone
  screens, the Wardrobe and the profile. Inside a level they MUST NOT appear, with one exception: a hero's pre-rendered
  flat frames MAY stand in a level as a figure of a mechanic, such as the hero of the held pod's colour holding the
  latch's padlock in that pod's place (the product owner, 2026-11-02). They are flat pictures in the plane like the rest of the level,
  never a 3D scene, model or camera, and they never cover the board.
- The weekly mini-games, played off the level from Home (Twig's Slingshot+), MAY simulate their pieces as rigid bodies in
  three dimensions and draw them as simple shaded volumes: flat polygons worked out each frame from one fixed tilted
  viewpoint with no perspective, with no free camera, rotation or zoom, and no 3D engine, model file or scene. Their
  volumes' faces MAY carry the product owner's flat pictures, mapped onto each face or facet from the same viewpoint by a
  2D affine map and lit in the same light as the volumes. That light MAY come from small flat light pictures the game makes
  once per material and colour and looks up by the direction each surface faces, and the surfaces MAY carry flat
  repeating detail pictures the game makes (pits, grain, pores, moss, strands), with no dark outline round a volume (the
  product owner, 2026-12-15); a broken piece MAY be cut from the drawn picture of its item; the
  mini-game's page MAY show the product owner's flat background, table and pre-rendered hero frames (Twig with his
  slingshot). The player shoots by tapping a thing, never by pulling the band, and Twig's frames animate the shot. The
  levels, Home and the navigation screens keep the rules above (the product owner, 2026-12-14).
- Gameplay uses one-tap input: the player taps pods and never taps target cells.
- States are shown visually, with minimal text.
- The product MUST NOT add a level map, a level chooser, garden areas, a room builder or navigation overhead.
- The main gameplay, progression, owned boosters and settings MUST work offline. Online services are limited to
  meta functions.

Rationale: Colony Flow's convenience is its simplicity, and every added screen or system dilutes it.

## Technical and Content Constraints

**Platforms.** Android and iOS phones in portrait. Tablets are supported by scaling.

**Technology direction** (doc 15; binding once the docs are locked):

- a Unity 6.x LTS client for presentation and services only;
- the rules, solver, generator and pipeline as pure C# libraries (netstandard2.1) shared with .NET tooling.

**Content:**

- Levels are **data**: versioned definitions that reference base pictures. They are not engine scenes.
- The launch catalog of 5000+ levels ships with the app.
- Later content is delivered as hash-verified, versioned packs.
- The definition of a level number stays identical for every player.

**Backend:**

- The backend is limited to identity, cloud save, the leaderboard, remote configuration and validation of purchases
  and submissions.
- The core puzzle MUST NOT require an always-online connection.

**Vendors.** Every third-party service (backend, ads, IAP, analytics, crash reporting) MUST sit behind a replaceable
interface.

**Remote configuration** may tune economy, ads and feature flags. It MUST NOT change core rules or shipped level
definitions.

**Protection.** Purchases, permanent entitlements and leaderboard submissions MUST be protected in proportion to their
abuse risk.

## Development Workflow and Quality Gates

**Spec-driven flow.** Feature work follows Spec Kit: specify → (clarify) → plan → tasks → implement. The binding
requirements are the feature specs in `specs/`, which consolidate the product docs in `product/`. Where the product
docs, a spec and the reference game conflict, the conflict MUST be flagged to the product owner and resolved in the
spec.

**Development gate.** Full implementation MUST NOT start until all of these are locked:

- the product docs;
- the unlock roadmap;
- the generator and solver rules;
- the launch content strategy;
- the technical architecture.

Scaffolding, prototypes explicitly labelled as such, and design artifacts are allowed before that.

**Every change to rules code MUST include:**

- rule tests;
- updates to the golden replay corpus;
- passing determinism checks.

**Every change to content** (pictures, profiles, levels) MUST pass pipeline validation in CI before merge.

**The full catalog** is re-validated nightly and before every release.

**Plan compliance.** Every plan MUST include a Constitution Check against these principles. Each deviation MUST be
justified in the plan's Complexity Tracking, or the deviation MUST be removed.

## Governance

This constitution overrides other engineering practices and guidance in this repository. Where they conflict:

- a feature spec defines *what* is built;
- this constitution defines the non-negotiable *how*;
- `CLAUDE.md` is the runtime guidance file for agents and MUST stay consistent with this document.

**Amendments** are made by pull request that modifies this file. The pull request includes:

- a Sync Impact Report;
- the version bump;
- the product owner's approval.

A change to a NON-NEGOTIABLE principle also requires an updated spec that explains why the change is needed and how
existing content migrates.

**Versioning** follows semantic versioning:

- MAJOR: a principle is removed or redefined in a backward-incompatible way;
- MINOR: a principle or section is added or materially expanded;
- PATCH: clarifications and wording.

**Compliance** is checked:

- in every plan's Constitution Check;
- in pull-request review;
- by the CI gates above.

Non-compliant changes MUST NOT be merged.

**Version**: 3.0.0 | **Ratified**: 2026-09-29 | **Last Amended**: 2026-12-20
