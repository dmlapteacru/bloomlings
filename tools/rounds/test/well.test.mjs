// node --test tools/rounds/test/ — Drop's well (17 §8 «Drop Колодец», the owner, 2026-12-27: «чтобы персонажи … прыгали в
// него. Как будто исчезает там, то есть наполняется»; README «Well»; spec 006 FR-073): the engine's rules on small hand-made
// levels (perf/toys.mjs wellCases: the area is closed until its last delivery, one delivery is one unit of a pod's quota,
// a delivery needs an open path to the well's edge, the nearer target first and a cell before a well at a tie, never more
// walkers than its number, a jam while it is out of reach), the timeline (the walker is gone at its delivery, the opening's
// place before the other counters of the same clear), a restored checkpoint, validation, and the fast twin's parity on the
// same games and on placed levels given a well by a fixed rule.
import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath} from 'node:url';

const HERE=path.dirname(fileURLToPath(import.meta.url)),ROOT=path.resolve(HERE,'../../..');
const {engine}=await import('../engine.mjs');const {R,T}=await engine();
const {wellBoard,wellToy,wellOnly,wellPair,wellJam,wellAll,wellLatch,wellCases}=await import('../perf/toys.mjs');
const {REF,FAST,replay,randomGame,calmGame}=await import('../perf/identity.mjs');
const {solver}=await import('../../level-stats/solve.mjs');
const placed=n=>JSON.parse(fs.readFileSync(path.join(ROOT,'content/rounds/levels',`L${String(n).padStart(4,'0')}.json`),'utf8'));
const tap=pod=>({type:'tap',pod});
// play the timeline in small steps, collecting every event but assign
function run(t,until=()=>false){const ev=[];while(t.pending){t.advance(50);for(const e of t.lastEvents)if(e.type!=='assign')ev.push(e);if(until(ev))break;}return ev;}
const only=(ev,...types)=>ev.filter(e=>types.includes(e.type));

test('well: closed at the start (a wall, no work of its own cells), its number shown, its deliveries counted as work',()=>{
 const lv=wellToy(),{well}=wellBoard();assert.deepEqual(R.validate(lv),[]);
 const s=R.create(lv);assert.deepEqual(Array.from(s.well),[5]);assert.equal(R.wellLeft(s,0),5);assert.deepEqual(R.view(s).wells,[5]);
 for(const c of well){assert.equal(s.board[c],R.WALL);assert.equal(R.reach(s).distance[c],-1);}
 assert.equal(R.workLeft(s),true);assert.equal(s.remaining[0],10,'five cells and five deliveries');
 assert.ok(!R.reach(s).targets.some(t=>R.wellAt(s,t)>=0),'closed in: no target yet');
 // a level without wells keeps its shape: no number, no change of the signature
 const p=placed(5).definition,q=R.create(p,p.capacity||5);assert.equal(q.well,null);assert.equal(R.view(q).wells,undefined);
 const c=R.clone(s);c.well[0]=1;assert.equal(s.well[0],5);
 // the number is no function of the board, so the signature holds it
 assert.notEqual(R.signature(c),R.signature(s));});

test('well: a delivery spends one unit of the pod and lowers the number; the last one opens the area as passage',()=>{
 const lv=wellToy(),{well}=wellBoard();const r=R.step(R.create(lv),tap(0),true);
 assert.equal(only(r.events,'clear').length,10);const d=r.events.filter(e=>e.type==='clear'&&e.well===0);assert.equal(d.length,5);
 assert.deepEqual(only(r.events,'wellFill'),[4,3,2,1,0].map(left=>({type:'wellFill',well:0,left})));
 // each clear at the well's edge, its number right after it
 for(const e of d){assert.ok(well.includes(e.cell));assert.equal(e.route[e.route.length-1],e.cell);assert.equal(r.events[r.events.indexOf(e)+1].type,'wellFill');}
 const o=r.events.findIndex(e=>e.type==='wellOpen');assert.deepEqual(r.events[o],{type:'wellOpen',well:0});assert.deepEqual(r.events[o-1],{type:'wellFill',well:0,left:0});
 const s=r.state;assert.deepEqual(Array.from(s.well),[0]);assert.equal(s.remaining[0],0);for(const c of well){assert.equal(s.board[c],R.OPEN);assert.ok(R.reach(s).distance[c]>0,'a passage');}
 // the G row is reached through it now
 assert.ok(R.reach(s).targets.filter(t=>s.board[t]===R.CHANNELS.indexOf('G')).length===7);
 let w=s;for(const p of [1,2,3])w=R.step(w,tap(p)).state;assert.equal(w.status,'Won');});

test('well: no win while a delivery is left; the cells alone do not win',()=>{
 let s=R.create(wellOnly());for(const p of [2,3,4])s=R.step(s,tap(p)).state;s=R.step(s,tap(0)).state;s=R.step(s,tap(5)).state;
 assert.ok(!Array.from(s.board).some(c=>c>=0));assert.deepEqual(Array.from(s.well),[6]);assert.equal(s.status,'Playing');
 s=R.step(s,tap(1)).state;assert.equal(s.status,'Won');});

test('well: a full row of pods whose well is out of reach is a jam; with room for the row that closes it the level wins',()=>{
 const lv=wellJam();assert.deepEqual(R.validate(lv),[]);let s=R.create(lv);
 for(const p of [0,1,2])s=R.step(s,tap(p)).state;assert.equal(s.status,'Playing');s=R.step(s,tap(3)).state;assert.equal(s.status,'Jammed');
 const t=new T.Timeline(R.create(lv));for(const p of [0,1,2,3])t.commit(tap(p));assert.equal(t.pending,false);assert.equal(t.state.status,'Jammed');
 let w=R.create(lv);for(const a of wellCases().find(c=>c.name==='well jam').route)w=R.step(w,a).state;assert.equal(w.status,'Won');});

test('well: the shortest route first, a cell before a well at the same distance, no priority to the well',()=>{
 // the B wall opened: its next cell (2 cells in) and the well side by side at one distance
 const lv=wellToy(),{at}=wellBoard(),s=R.create(lv);s.board[at(0,2)]=R.OPEN;s._reach=null;
 const r=R.reach(s),t=r.targets.find(x=>R.wellAt(s,x)===0);assert.equal(t,s.board.length,'the well: the id after the last cell');
 assert.equal(r.targetDistance[t],r.distance[at(0,2)]+1);
 // the targets stay sorted by distance, then by id: every cell of the well's distance stands before it
 const td=r.targets.map(x=>r.targetDistance[x]);assert.deepEqual(td,[...td].sort((a,b)=>a-b));
 for(let i=r.targets.indexOf(t)+1;i<r.targets.length;i++)assert.ok(r.targetDistance[r.targets[i]]>r.targetDistance[t]);
 // the route ends on the nearest cell of the area
 assert.equal(R.routeTo(s,t).at(-1),at(1,2));
 // the A pod: the A cells at the ring are nearer than the well behind them, so they go first
 const e=R.step(R.create(lv),tap(0),true).events.filter(x=>x.type==='clear');assert.ok(e.slice(0,5).every(x=>x.well===undefined)&&e.slice(5).every(x=>x.well===0));});

test('timeline: never more walkers on their way than the number; two pods of one material share it; the walker is gone at its delivery',()=>{
 const lv=wellOnly(),t=new T.Timeline(R.create(lv));t.commit(tap(0));t.commit(tap(1));assert.equal(t.lastEvents.filter(e=>e.type==='depart').length,0,'closed in: both wait');
 t.commit(tap(2));let most=0;const ev=[],jobs=new Map();
 while(t.pending){t.advance(50);ev.push(...t.lastEvents.filter(e=>e.type!=='assign'));for(const j of t.jobs.values())jobs.set(j.id,j);
  const out=[...t.jobs.values()].filter(j=>j.well===0).length;most=Math.max(most,out);assert.equal(out,t.wellOut[0]);assert.ok(out<=t.state.well[0]);}
 assert.ok(most>1,'several at once');const d=[...jobs.values()].filter(j=>j.well===0);assert.equal(d.length,10);
 assert.deepEqual([d.filter(j=>j.pod===0).length,d.filter(j=>j.pod===1).length],[4,6],'each pod its own quota');
 for(const j of d){assert.equal(j.done,j.clear);const k=ev.findIndex(e=>e.type==='clear'&&e.id===j.id);assert.equal(ev[k+1].type,'wellFill');assert.equal(ev[k+1].at,j.clear);
  assert.equal(ev.find(e=>e.type==='return'&&e.id===j.id).at,j.clear,'home at once: nobody walks back');}
 assert.deepEqual(only(ev,'wellFill').map(e=>e.left),[9,8,7,6,5,4,3,2,1,0]);
 const o=ev.findIndex(e=>e.type==='wellOpen');assert.deepEqual(ev[o],{type:'wellOpen',at:ev[o-1].at,well:0});
 for(const p of [3,4,5])t.commit(tap(p));run(t);assert.equal(t.state.status,'Won');});

test('timeline: two wells of one material: the nearer takes its deliveries first, both counted apart',()=>{
 const t=new T.Timeline(R.create(wellPair(5,10)));t.commit(tap(0));const ev=run(t),f=only(ev,'wellFill');
 assert.equal(f.length,15);assert.deepEqual([0,1].map(k=>f.filter(e=>e.well===k).length),[5,10]);assert.deepEqual(only(ev,'wellOpen').map(e=>e.well).sort(),[0,1]);
 assert.equal(t.processedCells,20,'the work done: five cells and fifteen deliveries');});

test('well: one delivery may end several counters: the well opens first, then the shutters, the buds and the repair (17 §8)',()=>{
 const lv=wellAll();assert.deepEqual(R.validate(lv),[]);const marks=['wellFill','wellOpen','shutterOpen','budOpen','repair'];
 const r=R.step(R.create(lv),tap(0),true),k=r.events.findIndex(e=>e.type==='wellOpen');
 assert.deepEqual(r.events.slice(k,k+4),[{type:'wellOpen',well:0},{type:'shutterOpen',shutter:0},{type:'budOpen',bud:0},{type:'repair',slot:4}]);
 const t=new T.Timeline(R.create(lv));t.commit(tap(0));const ev=run(t),q=ev.findIndex(e=>e.type==='wellOpen');
 assert.deepEqual(ev.slice(q-2,q+4).map(e=>e.type),['clear','wellFill','wellOpen','shutterOpen','budOpen','repair']);for(const e of ev.slice(q-2,q+4))assert.equal(e.at,ev[q].at);
 assert.equal(t.state.slots.length,5);assert.equal(only(ev,...marks).filter(e=>e.type==='wellFill').length,5);
 // the counters fell with the deliveries before that (no double counting)
 const u=new T.Timeline(R.create(lv));u.commit(tap(0));while(u.pending){u.advance(50);const v=R.view(u.state),left=7-u.processedCells;assert.deepEqual([v.shutters[0],v.buds[0],v.repair],[left,left,left]);}});

test('well: the opened area lets a path through: the latch behind it opens at that very moment',()=>{
 const lv=wellLatch();assert.deepEqual(R.validate(lv),[]);assert.deepEqual(R.view(R.create(lv)).latched,[1]);
 const ev=R.step(R.create(lv),tap(0),true).events,k=ev.findIndex(e=>e.type==='wellOpen');assert.ok(k>0);assert.equal(ev[k-1].type,'wellFill');
 assert.equal(ev[k+1].type,'latchOpen','right after the opening, before the completes');assert.equal(ev.filter(e=>e.type==='latchOpen').length,1);
 const t=new T.Timeline(R.create(lv));assert.equal(t.check(tap(2)),'not-exposed');t.commit(tap(0));const el=run(t),q=el.findIndex(e=>e.type==='wellOpen');
 assert.equal(el[q+1].type,'latchOpen');assert.equal(el[q+1].at,el[q].at);assert.equal(t.check(tap(2)),null,'the pod behind the latch can be tapped');});

test('timeline: a restored checkpoint keeps the numbers and the walkers on their way',()=>{
 for(const lv of [wellToy(),wellOnly(),wellPair(5,10),wellAll()]){const t=new T.Timeline(R.create(lv));for(let p=0;p<Math.min(3,lv.pods.length);p++)if(!t.check(tap(p)))t.commit(tap(p));let mid=0;
  for(let g=0;g<600&&t.pending;g++){t.advance(100);const snap=JSON.parse(JSON.stringify(t.snapshot()));assert.deepEqual(snap.state.well,Array.from(t.state.well));
   const u=new T.Timeline(R.create(lv),snap);assert.deepEqual(Array.from(u.state.well),Array.from(t.state.well));assert.deepEqual(Array.from(u.wellOut),Array.from(t.wellOut));
   assert.deepEqual(R.view(u.state),R.view(t.state));assert.deepEqual(R.reach(u.state).targets,R.reach(t.state).targets);assert.equal(R.signature(u.state),R.signature(t.state));
   if(t.wellOut.some(n=>n>0)){mid++;const e1=run(u),v=new T.Timeline(R.create(lv),snap),e2=run(v);assert.deepEqual(e1,e2);}}
  assert.ok(mid>0,'restored with walkers on their way');
  // a number out of its range is no checkpoint
  const bad=JSON.parse(JSON.stringify(t.snapshot()));bad.state.well[0]=99;assert.throws(()=>new T.Timeline(R.create(lv),bad),/Invalid checkpoint/);}});

test('validate: a well is a full rectangle of empty cells apart from every other object, one material and a count; it must be reachable',()=>{
 const lv=wellToy(),{well,rect,at}=wellBoard(),v=(ws,more={})=>R.validate({...lv,...more,wells:ws}),W=(cells,material='A',count=5)=>({cells,material,count});
 assert.deepEqual(v([W(well)]),[]);
 assert.deepEqual(v([W(well.slice(1))]),['well'],'a full rectangle');assert.deepEqual(v([W([...well].reverse())]),['well'],'sorted');
 assert.deepEqual(v([W(rect(1,2,5,4))]),['well'],'empty cells only');
 assert.deepEqual(v([W([lv.entries[0]])]),['well'],'never an entry');
 assert.deepEqual(v([W(well,'A',4)]),['exact accounting'],'quotas = cells + deliveries');
 for(const c of [0,2.5,undefined])assert.ok(v([{cells:well,material:'A',count:c}]).includes('well'));
 for(const m of ['','AB','?',null])assert.ok(v([W(well,m)]).includes('well'));
 for(const ws of [[],[null],[{cells:[],material:'A',count:5}],'x'])assert.ok(v(ws).includes('well'));
 assert.ok(v([W(rect(1,2,2,3),'A',3),W(rect(2,2,3,3),'A',2)]).includes('well'),'never over another well');
 // never on a latch's key
 const L=wellLatch();assert.deepEqual(R.validate(L),[]);assert.ok(R.validate({...L,wells:[{...L.wells[0],cells:wellBoard().rect(2,3,3,3)}]}).includes('well'));
 assert.equal(at(3,3),L.latches[0].key);
 // out of reach for good: every pod of the row that closes it stands behind a latch whose key lies behind the well
 const X={...L,tray:[[0],[1,2,3]],latches:[{column:1,depth:0,key:L.latches[0].key}]};
 assert.deepEqual(R.objectsBlocked(L).wells,[]);assert.deepEqual(R.objectsBlocked({...lv,wells:undefined}).wells,[]);
 const walled=JSON.parse(JSON.stringify(lv));walled.rowsBottomFirst=walled.rowsBottomFirst.map((r,y)=>[...r].map((c,x)=>{const near=well.some(i=>Math.abs(i%lv.w-x)+Math.abs(Math.floor(i/lv.w)-y)===1);return near&&!well.includes(y*lv.w+x)?'#':c;}).join(''));
 assert.deepEqual(R.objectsBlocked(walled).wells,[0]);assert.ok(R.validate(walled).includes('well unreachable'));
 assert.deepEqual(FAST.R.validate(walled),REF.R.validate(walled));assert.deepEqual(FAST.R.objectsBlocked(X),REF.R.objectsBlocked(X));});

// a placed level given one well by a fixed rule: a 4×3 block of colour cells of the picture (no entry, hidden cell or
// shutter) of one material, nearest its middle, becomes the empty area, and the well asks for its twelve cells back as
// deliveries of that material, so the pods stay as they are
function withWell(def){const {w,h}=def,grid=[...def.rowsBottomFirst.join('')],bad=new Set([...(def.entries||[]),...(def.hiddenCells||[]),...(def.shutters||[]).flatMap(s=>s.cells),...(def.buds||[]).flatMap(b=>b.cells)]);
 let best=null;for(let y=0;y+2<h;y++)for(let x=0;x+3<w;x++){const cs=[];for(let dy=0;dy<3;dy++)for(let dx=0;dx<4;dx++)cs.push((y+dy)*w+x+dx);
  if(cs.some(i=>grid[i]==='.'||grid[i]==='#'||bad.has(i))||new Set(cs.map(i=>grid[i])).size!==1)continue;
  const d=Math.abs(x+1.5-w/2)+Math.abs(y+1-h/2);if(!best||d<best.d)best={d,cs};}
 if(!best)return null;const m=grid[best.cs[0]];for(const i of best.cs)grid[i]='.';
 return {...def,rowsBottomFirst:Array.from({length:h},(_,y)=>grid.slice(y*w,(y+1)*w).join('')),wells:[{cells:best.cs.sort((a,b)=>a-b),material:m,count:12}]};}

test('the fast twin plays the well levels exactly as the reference: the toys and placed levels given a well',()=>{
 for(const c of wellCases()){const lv=c.definition;assert.deepEqual(R.validate(lv),[],c.name);assert.deepEqual(FAST.R.validate(lv),[],c.name);
  for(let g=0;g<12;g++){const s=7919+g*104729+1;assert.deepEqual(randomGame(FAST,lv,s,null),randomGame(REF,lv,s,null),`${c.name} random game ${g}`);}
  for(let g=0;g<4;g++){const s=3*7919+g*104729+5;assert.deepEqual(calmGame(FAST,lv,s,null),calmGame(REF,lv,s,null),`${c.name} calm game ${g}`);}
  for(const patient of [true,false]){const x=replay(REF,lv,c.route,patient);assert.equal(x.status,'Won',c.name);assert.deepEqual(replay(FAST,lv,c.route,patient),x,`${c.name} route`);}
  const r=solver(REF,100000).route(lv,lv.capacity||5);assert.equal(r.win,true,c.name);assert.deepEqual(solver(FAST,100000).route(lv,lv.capacity||5),r,`${c.name}: the twin searches the same`);}
 let n=0;for(const k of [5,13,28,29,31]){const L=placed(k),lv=withWell(L.definition);if(!lv)continue;n++;assert.deepEqual(R.validate(lv),[],`L${k}`);
  for(let g=0;g<3;g++){const s=7919+g*104729+1;assert.deepEqual(randomGame(FAST,lv,s,null),randomGame(REF,lv,s,null),`L${k}+well random game ${g}`);}
  for(let g=0;g<2;g++){const s=3*7919+g*104729+5;assert.deepEqual(calmGame(FAST,lv,s,null),calmGame(REF,lv,s,null),`L${k}+well calm game ${g}`);}}
 assert.ok(n>=2,'at least two placed levels have a block for a well');});
