/* The fast twin of tools/rounds/engine/idle-rules.cjs (tools/rounds/perf/README.md): the search adapter on the fast rules
 * and timeline, the same code. The player waits for ALL work to settle between choices; an open planting of Bloom's seed
 * keeps its timeline (2026-12-28, see the reference). */
const R=require('./fast-rules.cjs'),{Timeline}=require('./fast-timeline.cjs');
const lives=new WeakMap();
function rest(t){t.advance(1e9);if(t.choosing&&t.steps.length)lives.set(t.state,t);return t.state;}
function step(state,action){const live=lives.get(state),t=live?new Timeline(state,live.snapshot()):new Timeline(state),result=t.commit(action);if(!result.accepted)return {...result,state};return {...result,state:rest(t)};}
function signature(state){const t=lives.get(state);return R.signature(state)+(t?'|'+t.steps.map(e=>{const j=t.jobs.get(e.id);return e.type+(e.at-t.now)+'.'+(j?j.pod+'.'+j.cell:e.pod);}).join(','):'');}
module.exports={...R,step,rest,signature};
