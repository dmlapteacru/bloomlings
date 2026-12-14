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
// repair of the fifth place; L1–L60 and the fixture's cases, 0 differences, and the repair cases of test/repair.test.mjs)
const VERIFIED={
 'rules.cjs':'324262943e44f728f86f7260c2022b87472bf7c8283199edcb8eb5c55b381326',
 'timeline.cjs':'601833ba95b78c68668efeb4b263daeb73a7de5b0752df8b2cf185f198d1c5ec',
 'idle-rules.cjs':'f72b5310ac4be2e475a2e225f2557ca1d242442a302719852d8fbeb12883eeca'};
const sha=f=>crypto.createHash('sha256').update(fs.readFileSync(path.join(REF,f))).digest('hex');
// the reference files whose fingerprints differ from VERIFIED (empty: the twin may be used)
function stale(){return Object.keys(VERIFIED).filter(f=>sha(f)!==VERIFIED[f]);}
let cached;
function fastEngine(){if(cached===undefined)cached=stale().length?null:{R:require('./fast-rules.cjs'),T:require('./fast-timeline.cjs'),idle:require('./fast-idle.cjs'),fast:true};return cached;}
module.exports={VERIFIED,stale,fastEngine};
