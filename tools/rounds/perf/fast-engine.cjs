/* The fast twin of the round engine for the measures (tools/rounds/perf/README.md; the owner, 2026-11-02). It plays
 * exactly what the reference in tools/rounds/engine/ plays (verify.mjs proves it on every placed level and on bank
 * candidates), only faster. It is tied to the reference files it was verified against: when any of them changes, the
 * fingerprints below no longer match and fastEngine() answers null, so measure.mjs plays on the reference again until the
 * change is ported here and verified (node tools/rounds/perf/verify.mjs; then update VERIFIED with the new SHA-256). */
'use strict';
const fs=require('fs'),path=require('path'),crypto=require('crypto');
const REF=path.join(__dirname,'..','engine');
// SHA-256 of the reference files this twin was verified against (verify.mjs, 2026-11-05: the water channel and the
// shutters; L1–L100, the fixture's cell, latch, channel and shutter cases, 0 differences; 2026-12-10: boards up to 64×64
// for the event large scenes, a limit of validate only; L1–L40 and the fixture's cases, 0 differences; 2026-12-13: Twig's
// repair of the fifth place; L1–L60 and the fixture's cases, 0 differences, and the repair cases of test/repair.test.mjs;
// 2026-12-24: Bloom's closed bud; L1–L60 (40 random games each), the fixture's cases and the bud toys of toys.mjs and
// test/bud.test.mjs, 0 differences; 2026-12-27: Drop's well; L1–L60 (40 random games each), the fixture's cases, the well
// toys of toys.mjs and test/well.test.mjs, 0 differences; 2026-12-28: Bloom's seed; L1–L60 (40 random games each), L201–L206
// and L351–L358 (20 each), the fixture's cases, the bud, well and seed toys of toys.mjs and test/seed.test.mjs, 0 differences)
const VERIFIED={
 'rules.cjs':'427f413a8d7d4627fd402741a343cd3961bc0f5db0621f4304090576a18af15f',
 'timeline.cjs':'953a103ba6633bea22073d47083723f8dcda84508dcb486f818f64afb77aa0ff',
 'idle-rules.cjs':'1722e2197eddb9fb698de3293554be722da314cd7d7c19d2d4cd74549d4f7afb'};
const sha=f=>crypto.createHash('sha256').update(fs.readFileSync(path.join(REF,f))).digest('hex');
// the reference files whose fingerprints differ from VERIFIED (empty: the twin may be used)
function stale(){return Object.keys(VERIFIED).filter(f=>sha(f)!==VERIFIED[f]);}
let cached;
function fastEngine(){if(cached===undefined)cached=stale().length?null:{R:require('./fast-rules.cjs'),T:require('./fast-timeline.cjs'),idle:require('./fast-idle.cjs'),fast:true};return cached;}
module.exports={VERIFIED,stale,fastEngine};
