// The round engine of product/17_LEVEL_GENERATION_RULES.md: tools/rounds/engine/ (rules.cjs, timeline.cjs,
// idle-rules.cjs, palette.cjs, clock.cjs). It grew from the pilot's rules and timeline (v8 base, the movement profile of
// §12) and is now our own code, changed only for 17:
// - slot positions of §1: a single pod takes the first free place, a release leaves a hole, only an accepted group
//   compacts to the left;
// - a group is available when no other pod stands before any of its members (§8: members may stand over each other);
// - boards up to 64×64 with the frame (calendar pictures up to 1400 cells, §2; the event large scenes up to 60×60, the
//   owner, 2026-12-10);
// - 4 or 5 places (§1); a repair level starts with 4 and gets the fifth when the work of its material reaches the count
//   (§8 «Twig Ремонт пятого места», 2026-12-13; rules.cjs repairPlace, README «Repair»).
// Mechanics it plays: hidden pods (reveal on reaching the top), linked groups, Sprig's bridge, hidden cells (a «?» cell
// reveals when it gets an open neighbour reachable from an entry, 17 §8; rules.cjs revealCells), the latch with its acorn
// key (a column element that opens when it is on top and an open path reaches its key, 17 §8; rules.cjs openLatches;
// tools/rounds/README.md «Latch and key»), the Drop water channel (a chosen exit becomes an extra entry, 17 §8; rules.cjs
// channelChoices, README «Channel»), the Twig wooden shutters (a lid that opens when the work of its material reaches
// its count, 17 §8; rules.cjs openShutters, README «Shutters»), Bloom's closed bud (petals that open when the work of
// any material reaches its count, 17 §8, 2026-12-24; rules.cjs openBuds, README «Bud») and
// Drop's well (an area that takes deliveries of one material and then opens, 17 §8, 2026-12-27; rules.cjs deliver, README
// «Well») and Bloom's seed (a capsule its parent carries, planted before one of two columns once the parent's work is done,
// 17 §8, 2026-12-28; rules.cjs ripen, plant, README «Seed»). Others are listed in
// lib.mjs SUPPORTED and refused by the level builder until the engine plays them. The playable pilot
// (tools/gameplay-pilot-v10) embeds these same files.
import {createRequire} from 'node:module';
const req=createRequire(import.meta.url);
let cached=null;
// the rules alone, synchronously (the same module object engine() gives as R)
export const rulesSync=()=>req('./engine/rules.cjs');
export async function engine(){
 if(!cached)cached={R:req('./engine/rules.cjs'),T:req('./engine/timeline.cjs'),idle:req('./engine/idle-rules.cjs')};
 return cached;}
