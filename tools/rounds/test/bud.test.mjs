// node --test tools/rounds/test/ — Bloom's closed bud (17 §8 «Bloom Закрытый бутон», the owner, 2026-12-24; README «Bud»;
// spec 006 FR-072): the engine's rules on small hand-made levels (perf/toys.mjs: the cells under a closed bud are no
// targets, the count of the work of any material done anywhere, buds counting in parallel, the opening's place after the
// shutters and before the repair in the same change, a jam while closed), the timeline's time of the opening, a restored
// checkpoint, validation, a board change outside the clears (as the game's booster burst) and the fast twin's parity on
// the same games and on placed levels given a bud by a fixed rule.
import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath} from 'node:url';

const HERE=path.dirname(fileURLToPath(import.meta.url)),ROOT=path.resolve(HERE,'../../..');
const {engine}=await import('../engine.mjs');const {R,T}=await engine();
const {budBoard,budToy,budPair,budJam,budAll,budCases}=await import('../perf/toys.mjs');
const {REF,FAST,replay,randomGame,calmGame}=await import('../perf/identity.mjs');
const placed=n=>JSON.parse(fs.readFileSync(path.join(ROOT,'content/rounds/levels',`L${String(n).padStart(4,'0')}.json`),'utf8'));
const tap=pod=>({type:'tap',pod});
const colours=s=>Array.from(s.board).filter(c=>c>=0).length;
// play the timeline in small steps, collecting every event but assign
function run(t,until=()=>false){const ev=[];while(t.pending){t.advance(50);for(const e of t.lastEvents)if(e.type!=='assign')ev.push(e);if(until(ev))break;}return ev;}
const marks=ev=>ev.filter(e=>['budOpen','shutterOpen','repair'].includes(e.type)).map(e=>e.type==='budOpen'?`bud${e.bud}`:e.type==='shutterOpen'?`shutter${e.shutter}`:'repair');

test('bud: closed at the start, its cells are no targets (they would be without it), the count shown',()=>{
 const lv=budToy(),{g}=budBoard();assert.deepEqual(R.validate(lv),[]);
 const s=R.create(lv);assert.deepEqual(Array.from(s.bud),[1]);assert.equal(s.budLeft,1);assert.equal(R.budLeft(s,0),10);assert.deepEqual(R.view(s).buds,[10]);
 const targets=new Set(R.reach(s).targets);for(const c of g){assert.ok(!targets.has(c),`cell ${c} under the bud is no target`);assert.ok(R.budAt(s,c));}
 const {buds,...plain}=lv,p=R.create(plain);assert.ok(g.some(c=>R.reach(p).targets.includes(c)),'without the bud its bottom row is a target');
 assert.equal(p.bud,null);assert.equal(R.view(p).buds,undefined);assert.ok(!R.budAt(p,g[0]));
 // the signature leaves the bud out (a function of the board): the same as the level without it
 assert.equal(R.signature(s),R.signature(p));
 // a pod of the material under the bud keeps its place: its work waits
 const r=R.step(s,tap(0),true);assert.ok(!r.events.some(e=>e.type==='clear'));assert.deepEqual(Array.from(r.state.slots),[0,-1,-1,-1,-1]);assert.equal(r.state.status,'Playing');
 // clone copies the bud
 const c=R.clone(s);c.bud[0]=0;assert.equal(s.bud[0],1);});

test('bud: the counter falls with the work of any material done anywhere; it opens when the work reaches its count, clearing nothing',()=>{
 const lv=budToy(),start=colours(R.create(lv));let s=R.create(lv);
 s=R.step(s,tap(0)).state;s=R.step(s,tap(1)).state;
 // R's seven units counted
 assert.equal(R.budLeft(s,0),3);assert.deepEqual(Array.from(s.bud),[1]);assert.equal(start-colours(s),7);
 const r=R.step(s,tap(2),true),k=r.events.findIndex(e=>e.type==='budOpen');assert.ok(k>0);
 assert.deepEqual(r.events[k],{type:'budOpen',bud:0});assert.equal(r.events.filter(e=>e.type==='budOpen').length,1);
 // the round of clears that reached it ends right before; its completes come after
 assert.equal(r.events[k-1].type,'clear');assert.ok(!r.events.slice(0,k).some(e=>e.type==='complete'));
 assert.ok(r.events.slice(0,k).filter(e=>e.type==='clear').length>=3,'B units after R');
 // the opening cleared nothing: the G cells are all there and the G pod cleared them afterwards
 const st=r.state;assert.equal(st.bud[0],0);assert.equal(st.budLeft,0);assert.equal(R.budLeft(st,0),0);assert.deepEqual(R.view(st).buds,[0]);
 assert.ok(r.events.slice(k+1).filter(e=>e.type==='clear'&&e.pod===0).length===10);
 assert.equal(R.step(st,tap(3)).state.status,'Won');});

test('bud: every bud counts in parallel from the start; the openings of one change in increasing bud order',()=>{
 // bud 1 (7) opens with R's seven units while bud 0 (10) shows 3
 let s=R.create(budPair(10,7));assert.deepEqual(R.view(s).buds,[10,7]);
 let r=R.step(R.step(s,tap(0)).state,tap(1),true);assert.deepEqual(marks(r.events),['bud1']);assert.deepEqual(R.view(r.state).buds,[3,0]);
 assert.deepEqual(Array.from(r.state.bud),[1,0]);assert.equal(r.state.budLeft,1);
 r=R.step(r.state,tap(2),true);assert.deepEqual(marks(r.events),['bud0']);
 // equal counts: both in the same change, bud 0 first, one right after the other
 r=R.step(R.step(R.step(R.create(budPair(10,10)),tap(1)).state,tap(0)).state,tap(2),true);
 const k=r.events.findIndex(e=>e.type==='budOpen');assert.deepEqual(r.events.slice(k,k+2),[{type:'budOpen',bud:0},{type:'budOpen',bud:1}]);
 // bud 0 (7) opens with R's seven units, then the waiting G pod's work counts for bud 1 (10) in the same settle
 r=R.step(R.step(R.create(budPair(7,10)),tap(0)).state,tap(1),true);assert.deepEqual(marks(r.events),['bud0','bud1']);
 const b0=r.events.findIndex(e=>e.type==='budOpen'&&e.bud===0),b1=r.events.findIndex(e=>e.type==='budOpen'&&e.bud===1);
 assert.ok(r.events.slice(b0,b1).filter(e=>e.type==='clear'&&e.pod===0).length>=3,'at least three G units between the two');
 assert.equal(r.events[b1-1].type,'clear','after the round of clears that reached it');
 // on the timeline both at the time of the 10th clear, bud 0 first
 const t=new T.Timeline(R.create(budPair(10,10)));t.commit(tap(1));t.commit(tap(0));t.commit(tap(2));
 const ev=run(t),b=ev.filter(e=>e.type==='budOpen');assert.deepEqual(b.map(e=>e.bud),[0,1]);assert.equal(b[0].at,b[1].at);
 const clears=ev.filter(e=>e.type==='clear');assert.equal(clears[9].at,b[0].at);assert.ok(ev.indexOf(clears[9])<ev.indexOf(b[0])&&ev.indexOf(b[0])<ev.indexOf(clears[10]));
 assert.equal(t.state.status,'Playing');t.commit(tap(3));run(t);assert.equal(t.state.status,'Won');});

test('bud: in one change the shutters open first, then the buds, then the repair, then the reveals (17 §8)',()=>{
 const lv=budAll();assert.deepEqual(R.validate(lv),[]);
 let s=R.create(lv);assert.equal(s.slots.length,4);assert.deepEqual(R.view(s).buds,[7]);assert.deepEqual(R.view(s).shutters,[7]);assert.equal(R.view(s).repair,7);
 const r=R.step(s,tap(1),true),k=r.events.findIndex(e=>e.type==='shutterOpen');assert.ok(k>0);
 assert.deepEqual(r.events.slice(k,k+3),[{type:'shutterOpen',shutter:0},{type:'budOpen',bud:0},{type:'repair',slot:4}]);
 assert.equal(r.events[k-1].type,'clear');assert.equal(r.state.slots.length,5);
 // the timeline: all three at the time of the 7th R clear, right after it, in that order
 const t=new T.Timeline(R.create(lv));t.commit(tap(0));t.commit(tap(1));const ev=run(t),q=ev.findIndex(e=>e.type==='shutterOpen');
 assert.deepEqual(ev.slice(q,q+3).map(e=>e.type),['shutterOpen','budOpen','repair']);assert.equal(ev[q-1].type,'clear');
 for(const e of ev.slice(q,q+3))assert.equal(e.at,ev[q-1].at);
 assert.equal(ev.slice(0,q).filter(e=>e.type==='clear').length,7);
 // the G pod tapped before waited and departs at that very moment
 const firstG=ev.find(e=>e.type==='depart'&&e.plan[1]===0);assert.equal(firstG.at,ev[q].at);
 t.commit(tap(2));t.commit(tap(3));run(t);assert.equal(t.state.status,'Won');});

test('bud: a full row of pods whose work is under the closed bud is a jam',()=>{
 const lv=budJam();assert.deepEqual(R.validate(lv),[]);let s=R.create(lv);
 for(const p of [0,1,2])s=R.step(s,tap(p)).state;assert.equal(s.status,'Playing');
 s=R.step(s,tap(3)).state;assert.deepEqual(Array.from(s.slots),[0,1,2,3]);assert.equal(s.status,'Jammed');assert.deepEqual(R.view(s).buds,[10]);
 const t=new T.Timeline(R.create(lv));for(const p of [0,1,2,3])t.commit(tap(p));assert.equal(t.pending,false);assert.equal(t.state.status,'Jammed');
 // with room left for the other work the same level wins
 let w=R.create(lv);for(const a of budCases().find(c=>c.name==='bud jam').route)w=R.step(w,a).state;assert.equal(w.status,'Won');});

test('timeline: budOpen at the time of the clear that reached the count; the count shown falls by one a clear',()=>{
 const lv=budToy(),t=new T.Timeline(R.create(lv)),start=colours(t.state);t.commit(tap(0));
 assert.equal(t.lastEvents.filter(e=>e.type==='depart').length,0,'its work waits');
 t.commit(tap(1));t.commit(tap(2));const shown=[];let opened=null;
 while(t.pending){t.advance(50);for(const e of t.lastEvents){if(e.type==='clear'&&!opened)shown.push(R.view(t.state).buds[0]);if(e.type==='budOpen')opened=e;}
  if(!opened)assert.equal(R.budLeft(t.state,0),Math.max(0,10-(start-colours(t.state))));}
 assert.ok(opened);assert.equal(opened.bud,0);assert.equal(shown[0],9);
 const u=new T.Timeline(R.create(lv));u.commit(tap(0));u.commit(tap(1));u.commit(tap(2));
 const ev=run(u),k=ev.findIndex(e=>e.type==='budOpen'),clears=ev.slice(0,k).filter(e=>e.type==='clear');
 assert.equal(clears.length,10);assert.equal(ev[k-1].type,'clear');assert.equal(ev[k].at,ev[k-1].at);assert.deepEqual(Object.keys(ev[k]),['type','at','bud']);
 const firstG=ev.find(e=>e.type==='depart'&&e.plan[1]===0);assert.equal(firstG.at,ev[k].at,'the waiting pod leaves at that moment');
 u.commit(tap(3));run(u);assert.equal(u.state.status,'Won');});

test('timeline: a restored checkpoint recomputes the buds from the board',()=>{
 for(const lv of [budPair(10,7),budAll()]){const t=new T.Timeline(R.create(lv));t.commit(tap(0));t.commit(tap(1));t.commit(tap(2));let seen=0;
  for(let g=0;g<400&&t.pending;g++){t.advance(100);const snap=JSON.parse(JSON.stringify(t.snapshot()));assert.equal(snap.state.bud,undefined,'no bud in a checkpoint');
   const u=new T.Timeline(R.create(lv),snap);assert.deepEqual(Array.from(u.state.bud),Array.from(t.state.bud));assert.equal(u.state.budLeft,t.state.budLeft);
   assert.deepEqual(R.view(u.state),R.view(t.state));assert.deepEqual(R.reach(u.state).targets,R.reach(t.state).targets);assert.equal(R.signature(u.state),R.signature(t.state));
   if(t.state.budLeft<lv.buds.length)seen++;}
  assert.ok(seen>0,'restored after an opening too');run(t);t.commit(tap(3));run(t);assert.equal(t.state.status,'Won');}});

test('bud: a change of the board outside the clears (as the game\'s booster burst) counts; openBuds opens at the given time',()=>{
 // the JS engine has no boosters (the game's Bloom Burst is C#): the counter is a function of the board, so cells taken
 // off it any other way count as work done
 const lv=budToy(),s=R.create(lv),code=R.CHANNELS.indexOf('R');let taken=0;
 for(let i=0;i<s.board.length&&taken<10;i++)if(s.board[i]===code||s.board[i]===R.CHANNELS.indexOf('B')){s.board[i]=R.OPEN;taken++;}
 assert.equal(R.budLeft(s,0),0,'shown as reached while still closed');assert.equal(s.bud[0],1);s._reach=null;
 assert.ok(!budBoard().g.some(c=>R.reach(s).targets.includes(c)));
 const ev=[];assert.equal(R.openBuds(s,ev,1234),1);assert.deepEqual(ev,[{type:'budOpen',at:1234,bud:0}]);
 assert.ok(budBoard().g.some(c=>R.reach(s).targets.includes(c)),'its cells are targets at once');
 assert.equal(R.openBuds(s,ev,1300),0,'only once');
 // below the count nothing opens
 const s2=R.create(lv);s2.board[s2.board.indexOf(code)]=R.OPEN;assert.equal(R.budLeft(s2,0),9);assert.equal(R.openBuds(s2,ev),0);assert.equal(s2.bud[0],1);});

test('validate: a bud is a full rectangle of colour cells under no shutter or other bud with a count ≥ 1, and its count reachable',()=>{
 const lv=budToy(),{g,left,right,rect,at}=budBoard(),v=bs=>R.validate({...lv,buds:bs});
 assert.deepEqual(v([{cells:g,count:18}]),[],'all the work outside');
 assert.deepEqual(v([{cells:g,count:19}]),['bud count unreachable'],'never its own cells');
 assert.deepEqual(v([{cells:g.slice(1),count:5}]),['bud'],'a full rectangle');
 assert.deepEqual(v([{cells:[...g].reverse(),count:5}]),['bud'],'sorted');
 assert.deepEqual(v([{cells:[g[0],g[0]],count:5}]),['bud'],'unique');
 assert.deepEqual(v([{cells:g,count:0}]),['bud']);assert.deepEqual(v([{cells:g,count:2.5}]),['bud']);assert.deepEqual(v([{cells:g}]),['bud']);
 assert.deepEqual(v([]),['bud']);assert.deepEqual(v([null]),['bud']);assert.deepEqual(v([{cells:[],count:1}]),['bud']);
 assert.deepEqual(v([{cells:[lv.entries[0]],count:1}]),['bud'],'an entry is no colour cell');
 assert.deepEqual(v([{cells:[at(0,-1)],count:1}]),['bud'],'an empty cell');
 assert.deepEqual(v([{cells:g,count:5},{cells:rect(1,3,2,3),count:5}]),['bud'],'never over another bud');
 assert.deepEqual(R.validate({...lv,shutters:[{cells:rect(1,3,2,3),material:'R',count:1}]}),['bud'],'never under a shutter');
 assert.deepEqual(R.validate({...lv,hiddenCells:[g[0]]}),['bud'],'never a hidden cell');
 // with a shutter: the cells under a closed shutter are no work outside, the shutter's count may need the bud's cells
 // (a chain) but not in a cycle
 assert.deepEqual(R.validate({...lv,buds:[{cells:g,count:16}],shutters:[{cells:right,material:'G',count:1}]}),[],'the bud opens without the shutter, then the shutter');
 assert.deepEqual(R.validate({...lv,buds:[{cells:g,count:17}],shutters:[{cells:right,material:'G',count:1}]}),['shutter count unreachable','bud count unreachable'],'a cycle');
 // two buds: one may wait for the other's cells to open first (a chain), never for itself
 assert.deepEqual(v([{cells:g,count:16},{cells:left,count:18}]),[],'a chain');
 assert.deepEqual(v([{cells:g,count:17},{cells:left,count:17}]),['bud count unreachable'],'a cycle of two buds');
 // the twin's validation and the fixed point's answer
 assert.deepEqual(FAST.R.validate({...lv,buds:[{cells:g,count:19}]}),REF.R.validate({...lv,buds:[{cells:g,count:19}]}));
 assert.deepEqual(R.objectsBlocked({...lv,buds:[{cells:g,count:19}]}).buds,[0]);assert.deepEqual(R.objectsBlocked(lv).buds,[]);
 assert.deepEqual(R.objectsBlocked({...lv,buds:undefined}).buds,[]);});

// a placed level given one bud by a fixed rule: the 3×3 block of colour cells (no entry, no hidden cell, no shutter) nearest
// the picture's middle, counting a fifth of the colour cells outside it (a multiple of 5, at least 5)
function withBud(def){const {w,h}=def,grid=def.rowsBottomFirst.join(''),bad=new Set([...(def.entries||[]),...(def.hiddenCells||[]),...(def.shutters||[]).flatMap(s=>s.cells)]);
 const colour=i=>grid[i]!=='.'&&grid[i]!=='#'&&!bad.has(i);let best=null;
 for(let y=0;y+2<h;y++)for(let x=0;x+2<w;x++){const cs=[];for(let dy=0;dy<3;dy++)for(let dx=0;dx<3;dx++)cs.push((y+dy)*w+x+dx);if(!cs.every(colour))continue;
  const d=Math.abs(x+1-w/2)+Math.abs(y+1-h/2);if(!best||d<best.d)best={d,cs};}
 if(!best)return null;const outside=[...grid].filter(c=>c!=='.'&&c!=='#').length-9;
 return {...def,buds:[{cells:best.cs.sort((a,b)=>a-b),count:Math.max(5,5*Math.floor(outside/25))}]};}

test('the fast twin plays the bud levels exactly as the reference: the toys and placed levels given a bud',async()=>{
 const {solver}=await import('../../level-stats/solve.mjs');
 for(const c of budCases()){const lv=c.definition;assert.deepEqual(R.validate(lv),[],c.name);assert.deepEqual(FAST.R.validate(lv),[],c.name);
  for(let g=0;g<12;g++){const s=7919+g*104729+1;assert.deepEqual(randomGame(FAST,lv,s,null),randomGame(REF,lv,s,null),`${c.name} random game ${g}`);}
  for(let g=0;g<4;g++){const s=3*7919+g*104729+5;assert.deepEqual(calmGame(FAST,lv,s,null),calmGame(REF,lv,s,null),`${c.name} calm game ${g}`);}
  for(const patient of [true,false]){const x=replay(REF,lv,c.route,patient);assert.equal(x.status,'Won',c.name);assert.deepEqual(replay(FAST,lv,c.route,patient),x,`${c.name} route`);}
  const r=solver(REF,100000).route(lv,lv.capacity||5);assert.equal(r.win,true,c.name);assert.deepEqual(solver(FAST,100000).route(lv,lv.capacity||5),r,`${c.name}: the twin searches the same`);}
 for(const n of [5,13,28]){const L=placed(n),lv=withBud(L.definition);assert.ok(lv,`L${n} has a 3×3 block`);assert.deepEqual(R.validate(lv),[],`L${n}`);
  for(const patient of [true,false])assert.deepEqual(replay(FAST,lv,L.solution.route,patient),replay(REF,lv,L.solution.route,patient),`L${n}+bud solution`);
  for(let g=0;g<3;g++){const s=7919+g*104729+1;assert.deepEqual(randomGame(FAST,lv,s,null),randomGame(REF,lv,s,null),`L${n}+bud random game ${g}`);}
  for(let g=0;g<2;g++){const s=3*7919+g*104729+5;assert.deepEqual(calmGame(FAST,lv,s,null),calmGame(REF,lv,s,null),`L${n}+bud calm game ${g}`);}}});
