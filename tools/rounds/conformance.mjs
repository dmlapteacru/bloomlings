// The reference side of the conformance gate (spec 006 FR-030–FR-033, contracts/conformance-fixture.md): the round
// engine of tools/rounds/engine/ played on the game's round-level.v1 definitions, with the canonical event log, the
// extended state signature and the §5 random policy written out exactly as the C# port (Bloomlings.Core.Rounds) must
// reproduce them. The engine files are only read here, never changed: their SHA-256 are the fingerprints.
//
// Times: the engine counts model milliseconds as doubles; everything written here is integer microseconds,
// us(ms) = Math.round(ms × 1000). A command at atUs is fed to the engine as atUs / 1000.
//
// Readings of the contract taken here (spec 006 contracts/conformance-fixture.md), so both sides agree:
// - window k = command k's commit events, then everything the timeline emits until command k+1 is committed (the
//   last window runs until nothing is pending); `signature` of a window is taken right after its command is committed
//   (after the commit's own dispatch, before time moves on); the end state is `finalSignature`;
// - commit, reveal and bridge lines carry the timeline's time at the commit; a cellReveal line (hidden cells, 17 §8)
//   follows the clear or bridge that revealed it, at that change's time, cells in increasing order;
// - a latchOpen line (latch + acorn key, 17 §8) carries the time of the change that opened it: a commit's (after the
//   commit lines, before the depth reveals it exposes), a clear's (after that clear's cellReveal lines, then the depth
//   reveals of the pods it exposes, at the clear's time) or a bridge's; several in increasing latch order;
// - water channel and shutters (17 §8, 2026-11-05): a channelOpen line carries the commit's time (it is the command's
//   own line, followed by the cellReveal and latchOpen lines the new entry causes); a channelReady line the time
//   of the clear or bridge that reached the spring (after that change's cellReveal and latchOpen lines); a shutterOpen line
//   the time of the clear that reached its count, right after the clear line and before its cellReveal lines; several
//   shutters in increasing order. A channel command is {type:'channel', exit, atUs};
// - repair (17 §8, 2026-12-13): a repair line the time of the clear that reached its count, right after that clear's
//   shutterOpen lines and before its cellReveal lines;
// - closed bud (17 §8, 2026-12-24): a budOpen line the time of the clear that reached its count, right after that clear's
//   shutterOpen lines and before its repair and cellReveal lines; several buds in increasing order;
// - well (17 §8, 2026-12-27): a delivery is a clear line whose cell is the well's nearest cell, then a wellFill line with the
//   number left and, with its last delivery, a wellOpen line, both at the clear's time and before every other line of it;
// - seed (17 §8, 2026-12-28): a seedRipe line the time of the clear that did the last of its parent's work, after every other
//   line of that change; a plant line the commit's time (it is the command's own line, followed by the reveal and latchOpen
//   lines it causes). A planting command is {type:'plant', seed, column, atUs}; while a seed is ripe the clock stands still, no
//   other command is accepted, and `nothing pending` below is the engine's `pending` (false until the planting);
// - depart `route=` is the route's cell count (entry … target, both included), the pilot's routeLength;
// - a step line's time is the step's own time; complete carries the release time;
// - `steps` in the signature are `atUs:type:idOrPod`, check steps included, in the timeline's step order;
// - the engine's clock does not move while nothing is pending: a command given while the timeline is idle is committed
//   at the time of the last processed step (that is also what the pilot recorded as modelTimeMs).
import fs from 'node:fs';import path from 'node:path';import crypto from 'node:crypto';
import {fileURLToPath} from 'node:url';
import {engine} from './engine.mjs';

const HERE=path.dirname(fileURLToPath(import.meta.url));
export const ENGINE_FILES={rules:'engine/rules.cjs',timeline:'engine/timeline.cjs',palette:'engine/palette.cjs',clock:'engine/clock.cjs'};
export const sha256=x=>crypto.createHash('sha256').update(x).digest('hex');
// the reference fingerprints (research R12): SHA-256 of each engine file's bytes
// engine fingerprints the owner recorded as playing the listed levels identically (content/rounds/engine-equivalence.json)
export function sameEngine(played,current,from,to){const rec=(()=>{try{return JSON.parse(fs.readFileSync(path.join(HERE,'../../content/rounds/engine-equivalence.json'),'utf8')).entries||[];}catch{return [];}})();
 return Object.keys(current).filter(k=>played[k]!==current[k]&&!rec.some(e=>e.part===k&&e.from===played[k]&&e.to===current[k]&&e.levels[0]<=from&&to<=e.levels[1]));}
export function fingerprints(){return Object.fromEntries(Object.entries(ENGINE_FILES).map(([k,f])=>[k,sha256(fs.readFileSync(path.join(HERE,f)))]));}

// model ms (double) → integer µs; a value that is not within 1 ns of a whole µs means a time was not fed as whole µs
export function us(ms){const v=ms*1000,r=Math.round(v);if(!Number.isFinite(v)||Math.abs(v-r)>1e-3)throw Error(`time ${ms} ms is not a whole µs`);return r;}

// the engine's level object from a round-level.v1 definition (pods carry `code` on the wire, `color` in the engine)
// (a repair level, 17 §8, 2026-12-13: round-level.v1's capacity is the full row; the engine's level has the repair instead)
export function engineLevel(def){return {id:def.number,w:def.board.w,h:def.board.h,rowsBottomFirst:def.board.rowsBottomFirst,entries:def.board.entries,...(def.repair?{repair:{material:def.repair.code,count:def.repair.count}}:{capacity:def.capacity}),
 pods:def.pods.map(p=>({color:p.code,count:p.count,...(p.mystery?{mystery:p.mystery}:{}),...(p.group?{group:p.group}:{})})),tray:def.tray,...(def.board.hero?{hero:def.board.hero}:{}),...(def.board.hiddenCells?{hiddenCells:def.board.hiddenCells}:{}),...(def.latches?{latches:def.latches.map(l=>({column:l.column,depth:l.depth,key:l.key}))}:{}),
 // water channel and shutters (17 §8, 2026-11-05): board.channel, board.shutters of round-level.v1
 ...(def.board.channel?{channel:{spring:def.board.channel.spring,exits:def.board.channel.exits.map(e=>({cell:e.cell,route:e.route.slice(),rideUs:e.rideUs}))}}:{}),
 ...(def.board.shutters?{shutters:def.board.shutters.map(s=>({cells:s.cells.slice(),material:s.code,count:s.count}))}:{}),
 // Bloom's seeds (17 §8, 2026-12-28): seeds of round-level.v1
 ...(def.seeds?{seeds:def.seeds.map(s=>({parent:s.parent,child:s.child,columns:s.columns.slice()}))}:{}),
 // Bloom's closed buds (17 §8, 2026-12-24): board.buds of round-level.v1
 ...(def.board.buds?{buds:def.board.buds.map(b=>({cells:b.cells.slice(),count:b.count}))}:{}),
 // Drop's wells (17 §8, 2026-12-27): board.wells of round-level.v1
 ...(def.board.wells?{wells:def.board.wells.map(o=>({cells:o.cells.slice(),material:o.code,count:o.count}))}:{})};}
// a command of a fixture or a route ({type:'tap',pod} | {type:'bridge',choice} | {type:'channel',exit} |
// {type:'plant',seed,column}) as the engine's action
export const actionOf=a=>a.type==='bridge'?{type:'bridge',choice:a.choice}:a.type==='channel'?{type:'channel',exit:a.exit}:a.type==='plant'?{type:'plant',seed:a.seed,column:a.column}:{type:'tap',pod:a.pod};

// ---- canonical event log (contract table) ----
// commit, reveal and bridge come from Timeline.commit's result; depart, arrive, clear, return and complete from the
// timeline's lastEvents (assign is left out: it always precedes its depart; check steps emit nothing)
export function lineOf(e,nowUs){
 switch(e.type){
  case 'commit':return `${nowUs} commit pod=${e.pod} slot=${e.slot}`;
  // a depth reveal after a latch opened by a clear carries that clear's time (`at`)
  case 'reveal':return `${e.at!=null?us(e.at):nowUs} reveal pod=${e.pod} mode=${e.mode}`;
  case 'bridge':return `${nowUs} bridge cell=${e.cell}`;
  // a hidden cell revealed by a clear (its time) or by a bridge (the commit's time), 17 §8 «Скрытые клетки»
  case 'cellReveal':return `${e.at!=null?us(e.at):nowUs} cellReveal cell=${e.cell}`;
  // a latch opened (latch + acorn key, 17 §8): the commit's, clear's or bridge's time
  case 'latchOpen':return `${e.at!=null?us(e.at):nowUs} latchOpen latch=${e.latch}`;
  // water channel (17 §8, 2026-11-05): the exit chosen (the commit's time); the channel ready (a clear's or the commit's time)
  case 'channelOpen':return `${nowUs} channelOpen exit=${e.exit}`;
  case 'channelReady':return `${e.at!=null?us(e.at):nowUs} channelReady`;
  // wooden shutters (17 §8, 2026-11-05): a shutter opened at the time of the clear that reached its count
  case 'shutterOpen':return `${e.at!=null?us(e.at):nowUs} shutterOpen shutter=${e.shutter}`;
  // Bloom's closed bud (17 §8, 2026-12-24): a bud opened at the time of the clear that reached its count
  case 'budOpen':return `${e.at!=null?us(e.at):nowUs} budOpen bud=${e.bud}`;
  // Drop's well (17 §8, 2026-12-27): a delivery and the number left; the well full, at the time of its last delivery
  case 'wellFill':return `${e.at!=null?us(e.at):nowUs} wellFill well=${e.well} left=${e.left}`;
  case 'wellOpen':return `${e.at!=null?us(e.at):nowUs} wellOpen well=${e.well}`;
  // Bloom's seed (17 §8, 2026-12-28): ripe at the time of the clear that did its parent's last work; planted (the commit's time)
  case 'seedRipe':return `${e.at!=null?us(e.at):nowUs} seedRipe seed=${e.seed}`;
  case 'plant':return `${nowUs} plant seed=${e.seed} pod=${e.pod} column=${e.column}`;
  // Twig's repair of the fifth place (17 §8, 2026-12-13): the fifth place added at the time of the clear that reached its count
  case 'repair':return `${e.at!=null?us(e.at):nowUs} repair slot=${e.slot}`;
  case 'depart':{const [id,pod,cell,,start,arrive,clear,done,routeLength]=e.plan;return `${us(start)} depart id=${id} pod=${pod} cell=${cell} arrive=${us(arrive)} clear=${us(clear)} done=${us(done)} route=${routeLength}`;}
  case 'arrive':return `${us(e.at)} arrive id=${e.id}`;
  case 'clear':return `${us(e.at)} clear id=${e.id} cell=${e.jobCell}`;
  case 'return':return `${us(e.at)} return id=${e.id}`;
  case 'complete':return `${us(e.at)} complete pod=${e.pod}`;
  default:return null;}}
export const hashLines=lines=>'sha256:'+sha256(lines.map(l=>l+'\n').join(''));
export const hashText=s=>'sha256:'+sha256(s);

// the extended signature: rules.cjs signature(state) + |now|steps
export function signatureOf(E,t){const steps=t.steps.map(e=>`${us(e.at)}:${e.type}:${e.id??e.pod}`).join(',');return `${E.R.signature(t.state)}|${us(t.now)}|${steps}`;}

// xorshift32 of research R5 (= tools/level-stats/strategies.mjs rng): seed 0 → 1, r = s / 2^32
export function rng(seed){let s=seed>>>0||1;return()=>{s^=s<<13;s^=s>>>17;s^=s<<5;return (s>>>0)/4294967296;};}
export const gameSeed=(seedBase,n)=>seedBase*7919+n*104729+1;
const isStateStep=e=>e.type!=='return'&&e.type!=='arrive';

// A timeline that records the canonical log and watches for near-ties: two pending steps whose times differ by less
// than 1 ns but are not equal would be one moment in integer µs and two moments in the engine's doubles. None may occur.
async function recorder(def){const E=await engine(),{R,T}=E;
 class Recorded extends T.Timeline{
  sort(){super.sort();if(!this.nearTies)this.nearTies=[];for(let i=1;i<this.steps.length;i++){const d=this.steps[i].at-this.steps[i-1].at;if(d!==0&&Math.abs(d)<1e-6)this.nearTies.push([this.steps[i-1],this.steps[i]].map(e=>`${e.at}:${e.type}:${e.id??e.pod}`).join(' ~ '));}}}
 const level=engineLevel(def),t=new Recorded(R.create(level,level.capacity||5));t.nearTies=[];
 let lines=[];const cellOf=new Map();
 // a clear's cell is its courier's target, known from the depart (the courier may be gone when the log is read)
 const take=()=>{for(const e of t.lastEvents){if(e.type==='depart')cellOf.set(e.id,e.plan[2]);
   if(e.type==='clear'&&!cellOf.has(e.id))throw Error(`clear without courier ${e.id}`);
   const l=lineOf(e.type==='clear'?{...e,jobCell:cellOf.get(e.id)}:e,null);if(l)lines.push(l);}};
 return {E,R,T,t,level,
  lines:()=>lines,cut:()=>{const l=lines;lines=[];return l;},
  commit(action){const r=t.commit(action);if(!r.accepted)return r;const now=us(t.now);for(const e of r.events)lines.push(lineOf(e,now));take();return r;},
  // advance by at most `ms` of model time (the engine's own advance: nothing moves while nothing is pending)
  advance(ms){t.advance(Math.max(0,ms));take();},
  advanceTo(ms){if(t.pending&&ms>t.now)this.advance(ms-t.now);},
  settle(){while(t.pending){t.advance(1e9);take();}},
  signature:()=>signatureOf(E,t)};}

// ---- the saved solution: the patient replay, each command when all earlier work has settled ----
// route: [{type:'tap',pod}|{type:'bridge',choice}|{type:'channel',exit}] → commands with atUs, the windows, outcome, endUs, final signature
export async function solutionFixture(def,route){const X=await recorder(def),{t}=X,windows=[],commands=[];
 for(const a of route){X.settle();if(windows.length)windows.at(-1).lines.push(...X.cut());
  const atUs=us(t.now),action=actionOf(a);
  const r=X.commit(action);if(!r.accepted)throw Error(`L${def.number}: solution command ${commands.length+1} ${JSON.stringify(action)} refused (${r.reason})`);
  const command={...action,atUs};commands.push(command);
  windows.push({command,lines:X.cut(),signature:hashText(X.signature())});}
 X.settle();windows.at(-1).lines.push(...X.cut());
 for(const w of windows)w.events=hashLines(w.lines);
 return {commands,windows,outcome:t.state.status,endUs:us(t.now),finalSignature:hashText(X.signature()),nearTies:t.nearTies};}

// ---- one game of the §5 extended random policy (measure.mjs randomGame, research R5), step for step ----
// loop: settle the moment (process every step due at now); Won → stop; moves = R.legal (for each column in order its
// top pod if tappable, given as its group's first member, each group once; then every buildable bridge by choice
// index; with `bridge` set, only that bridge's choice; then every channel exit while ready, with `exit` set only that
// exit; a ripe seed's two columns alone while it waits); canWait = the timeline is pending (it is not while a seed waits for
// its planting) and some step is not arrive/return; no move: wait if anything is pending, else stop;
// k = floor(r × (moves + canWait)); k = moves.length means wait: repeat { e = first pending step; advance to e.at
// (that whole moment); stop if e is not arrive/return }, then settle the moment.
export async function randomGameFixture(def,seed,bridge=null,exit=null){const X=await recorder(def),{R,t}=X,r=rng(seed);let guard=0;
 const settleNow=()=>{while(t.pending&&t.steps[0].at<=t.now+1e-7)X.advance(0);};
 const waitEvent=()=>{while(t.pending){const e=t.steps[0];X.advance(Math.max(0,e.at-t.now));if(isStateStep(e))break;}settleNow();};
 while(guard++<200000){settleNow();if(t.state.status==='Won')break;
  const moves=R.legal(t.state).filter(a=>!t.check(a)&&(bridge===null||a.type!=='bridge'||a.choice===bridge)&&(exit===null||a.type!=='channel'||a.exit===exit)),canWait=t.pending&&t.steps.some(isStateStep);
  if(!moves.length){if(t.pending){waitEvent();continue;}break;}
  const k=Math.floor(r()*(moves.length+(canWait?1:0)));
  if(k===moves.length){waitEvent();continue;}
  X.commit(moves[k]);X.cut();}
 X.cut();return {seed,outcome:t.state.status,endUs:us(t.now),finalSignature:hashText(X.signature()),nearTies:t.nearTies};}

// bridge: a bridge level's class test lets the bot build only that bridge (17 §5 as amended on 2026-10-30; measure.mjs
// randomTest's keep): every other bridge action is left out of the moves before the choice
// exit: a deciding-exit channel Super Hard's class test lets the bot choose only that exit (17 §5, the owner, 2026-11-05)
export async function randomFixture(def,{seedBase,runs,bridge=null,exit=null}){const games=[],nearTies=[];let wins=0;
 for(let n=0;n<runs;n++){const g=await randomGameFixture(def,gameSeed(seedBase,n),bridge,exit);if(g.outcome==='Won')wins++;nearTies.push(...g.nearTies);delete g.nearTies;games.push(g);}
 return {games,wins,nearTies};}

// ---- an owner attempt: commands at atUs = round(modelTimeMs × 1000), fed back as atUs / 1000 ----
// `drift` lists commands the timeline committed at another µs than atUs (it would mean the engine's clock stood still
// or ran past the recorded moment); the pilot recorded modelTimeMs as the timeline's time at the commit, so none may occur
export async function ownerFixture(def,commands){const X=await recorder(def),{t}=X,out=[],drift=[];
 for(const c of commands){const atUs=Math.round(c.modelTimeMs*1000),action=actionOf(c);
  X.advanceTo(atUs/1000);if(us(t.now)!==atUs)drift.push(`${JSON.stringify(action)} at ${atUs} µs committed at ${us(t.now)} µs`);
  const r=X.commit(action);X.cut();
  out.push({...action,atUs,...(r.accepted?{}:{refused:r.reason})});}
 X.settle();X.cut();
 return {commands:out,outcome:t.state.status.toLowerCase(),endUs:us(t.now),finalSignature:hashText(X.signature()),nearTies:t.nearTies,drift};}

// ---- for debugging a port: the reference's own logs and signature strings ----
// node tools/rounds/conformance.mjs solution <export>/levels/L####.json [--window k]   (route from ../proofs/L####.json)
// node tools/rounds/conformance.mjs random <export>/levels/L####.json <seed>   (a bridge level: the proof's randomTest.bridge; a deciding channel: its randomTest.exit)
export async function solutionTrace(def,route){const X=await recorder(def),{t}=X,out=[];
 for(const a of route){X.settle();if(out.length)out.at(-1).lines.push(...X.cut());const r=X.commit(actionOf(a));
  if(!r.accepted)throw Error(`refused ${JSON.stringify(a)}: ${r.reason}`);out.push({command:a,lines:X.cut(),signature:X.signature()});}
 X.settle();out.at(-1).lines.push(...X.cut());return {windows:out,final:X.signature()};}
if(process.argv[1]&&import.meta.url===(await import('node:url')).pathToFileURL(path.resolve(process.argv[1])).href){
 const [mode,file,x]=process.argv.slice(2),def=JSON.parse(fs.readFileSync(file,'utf8')),k=process.argv.includes('--window')?+process.argv[process.argv.indexOf('--window')+1]:null;
 if(mode==='solution'){const proof=JSON.parse(fs.readFileSync(path.join(path.dirname(file),'..','proofs',path.basename(file)),'utf8'));
  const tr=await solutionTrace(def,proof.solution.commands);
  tr.windows.forEach((w,i)=>{if(k!=null&&k!==i+1)return;console.log(`# window ${i+1}: ${JSON.stringify(w.command)}  events ${hashLines(w.lines)}`);for(const l of w.lines)console.log(l);console.log(`# signature ${hashText(w.signature)}\n${w.signature}`);});
  if(k==null)console.log(`# final ${hashText(tr.final)}\n${tr.final}`);}
 else if(mode==='random'){const proofFile=path.join(path.dirname(file),'..','proofs',path.basename(file)),proof=fs.existsSync(proofFile)?JSON.parse(fs.readFileSync(proofFile,'utf8')):null;
  const g=await randomGameFixture(def,+x,proof?.randomTest?.bridge??null,proof?.randomTest?.exit??null);delete g.nearTies;console.log(JSON.stringify(g));}
 else console.log('node tools/rounds/conformance.mjs solution <levels/L####.json> [--window k] | random <levels/L####.json> <seed>');}
