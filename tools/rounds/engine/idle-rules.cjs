/* Search adapter: player waits for ALL work to settle between choices.
 * Sound winning witnesses for v6, NOT a complete solver of timed strategies.
 * A failed search here does not prove a live position irrecoverable.
 * Bloom's seed (17 §8, 2026-12-28): the one choice that comes while others still work, and the time stands still for it. A
 * state that rests on such a choice keeps its timeline here (never in the state itself), so the plant command goes on from
 * the couriers where they are, and its signature tells what is on the way too. rest(timeline) runs a timeline to its next
 * rest and gives its state in that form (level-stats/solve.mjs fatal). */
const R=require('./rules.cjs'),{Timeline}=require('./timeline.cjs');
const lives=new WeakMap();
function rest(t){t.advance(1e9);if(t.choosing&&t.steps.length)lives.set(t.state,t);return t.state;}
function step(state,action){const live=lives.get(state),t=live?new Timeline(state,live.snapshot()):new Timeline(state),result=t.commit(action);if(!result.accepted)return {...result,state};return {...result,state:rest(t)};}
function signature(state){const t=lives.get(state);return R.signature(state)+(t?'|'+t.steps.map(e=>{const j=t.jobs.get(e.id);return e.type+(e.at-t.now)+'.'+(j?j.pod+'.'+j.cell:e.pod);}).join(','):'');}
module.exports={...R,step,rest,signature};
