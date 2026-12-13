// node --test tools/rounds/test/ — Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», the owner,
// 2026-12-13; README «Repair»): the engine's rules on a small hand-made level (four places at the start, the count of
// the material's work done anywhere, the fifth place added at the right with every pod kept where it stands, with all
// four places full, a full four with no work is a jam), the timeline's time of the repair, a restored checkpoint,
// validation and the fast twin's parity.
import test from 'node:test';
import assert from 'node:assert/strict';

const L=await import('../lib.mjs');
const {engine}=await import('../engine.mjs');const {R,T}=await engine();

// A (14 cells, two rows by the entry) under a walled C ring (12) round D (3): C opens only once A is cleared, D once C is.
// Pods: 0 A 14, 1 D 2, 2 D 1, 3 C 6, 4 C 6; columns [0] [1 2] [3] [4]. The repair counts A.
export function repairToy(count=10,material='A'){
 const b=L.boardOf({id:'T',title:'t',rows:['#######','#CCCCC#','#CDDDC#','#CCCCC#','AAAAAAA','AAAAAAA']});
 return {b,level:{id:1,w:b.w,h:b.h,rowsBottomFirst:b.rowsBottomFirst,entries:b.entries,pods:[{color:'A',count:14},{color:'D',count:2},{color:'D',count:1},{color:'C',count:6},{color:'C',count:6}],tray:[[0],[1,2],[3],[4]],
  repair:{material,count}}};}
function run(t){const ev=[];while(t.pending){t.advance(50);for(const e of t.lastEvents)if(e.type!=='assign')ev.push(e);}return ev;}
const tap=pod=>({type:'tap',pod});

test('repair: four places at the start, the count shown, a fifth tap refused while four are full',()=>{
 const {level}=repairToy();assert.deepEqual(R.validate(level),[]);
 const s=R.create(level);assert.equal(s.slots.length,4);assert.equal(R.view(s).repair,10);assert.ok(R.broken(s));
 let t=s;for(const p of [1,2,3])t=R.step(t,tap(p)).state;
 assert.deepEqual(Array.from(t.slots),[1,2,3,-1]);assert.equal(t.status,'Playing');
 // all stuck and the four full: a jam (no work can ever reach the count)
 const j=R.step(t,tap(4)).state;assert.deepEqual(Array.from(j.slots),[1,2,3,4]);assert.equal(j.status,'Jammed');
 assert.equal(R.check(j,tap(0)),'finished');});

test('repair: the work of the material reaches the count with all four places full; the fifth place is added at the right, nothing moves',()=>{
 const {level}=repairToy();let s=R.create(level);for(const p of [1,2,3])s=R.step(s,tap(p)).state;
 assert.deepEqual(Array.from(s.slots),[1,2,3,-1]);const r=R.step(s,tap(0),true);assert.ok(r.accepted);
 const k=r.events.findIndex(e=>e.type==='repair');assert.ok(k>0,'a repair event');assert.equal(r.events.filter(e=>e.type==='repair').length,1);
 assert.deepEqual(r.events[k],{type:'repair',slot:4});
 // the clears before it are exactly the count: the round of clears that reached it ends right before
 assert.ok(r.events.slice(0,k).filter(e=>e.type==='clear'&&level.pods[e.pod].color==='A').length>=10);
 assert.equal(r.events[k-1].type,'clear');assert.ok(!r.events.slice(0,k).some(e=>e.type==='complete'));
 const st=r.state;assert.equal(st.slots.length,5);assert.equal(R.view(st).repair,0);assert.ok(!R.broken(st));
 // the idle rules settle everything: A, then the C pod and the D pods finish and leave; the last C pod wins
 assert.deepEqual(Array.from(st.slots),[-1,-1,-1,-1,-1]);
 const n=R.step(st,tap(4)).state;assert.equal(n.status,'Won');});

test('repair: a pod takes the first free place, so the fifth fills only when the four are taken',()=>{
 const {level}=repairToy(5);let s=R.create(level);s=R.step(s,tap(0)).state;
 // A cleared everything: repaired, A gone; places 0..4 all free
 assert.equal(s.slots.length,5);assert.deepEqual(Array.from(s.slots),[-1,-1,-1,-1,-1]);
 // the D pods wait (C still closes them in): the next pod goes to place 2, not to the fifth
 for(const p of [1,2])s=R.step(s,tap(p)).state;assert.deepEqual(Array.from(s.slots),[1,2,-1,-1,-1]);assert.equal(s.slots.indexOf(-1),2);});

test('repair: the signature tells four from five places; clone keeps them',()=>{
 const {level}=repairToy();const a=R.create(level),b=R.clone(a);assert.equal(b.slots.length,4);
 const c=R.step(a,tap(0)).state;assert.notEqual(R.signature(a).split('|')[3],R.signature(c).split('|')[3]);});

test('timeline: the repair at the time of the clear that reached the count, right after it; checkpoints keep 4 or 5 places',()=>{
 const {level}=repairToy();const t=new T.Timeline(R.create(level));
 for(const p of [1,2,3])t.commit(tap(p));const before=t.snapshot();assert.equal(before.state.slots.length,4);
 t.commit(tap(0));const ev=[];let snapAt=null,doneBefore=0;
 const aDone=()=>14-Array.from(t.state.board).filter(c=>c===R.CHANNELS.indexOf('A')).length;
 while(t.pending){t.advance(50);for(const e of t.lastEvents)if(e.type!=='assign')ev.push(e);if(!snapAt&&t.state.slots.length===5)snapAt=t.snapshot();if(!snapAt)doneBefore=aDone();}
 const k=ev.findIndex(e=>e.type==='repair');assert.ok(k>0);assert.equal(ev[k].slot,4);
 let j=k-1;while(ev[j].type==='shutterOpen')j--;assert.equal(ev[j].type,'clear');assert.equal(ev[k].at,ev[j].at);
 assert.ok(doneBefore<10,'not repaired before the count');
 assert.equal(t.state.slots.length,5);
 // restore before and after the repair
 const a=new T.Timeline(R.create(level),before);assert.equal(a.state.slots.length,4);
 const b=new T.Timeline(R.create(level),snapAt);assert.equal(b.state.slots.length,5);run(b);
 // a checkpoint that claims five places before the count is refused, and four after it
 const bad=JSON.parse(JSON.stringify(before));bad.state.slots.push(-1);assert.throws(()=>new T.Timeline(R.create(level),bad),/Invalid checkpoint/);
 const bad2=JSON.parse(JSON.stringify(snapAt));bad2.state.slots.pop();assert.throws(()=>new T.Timeline(R.create(level),bad2),/Invalid checkpoint/);
 // the timeline plays the level to the end
 t.commit(tap(4));run(t);assert.equal(t.state.status,'Won');});

test('validate: the repair needs a material on the board, a count from 1 to its cells, no fixed capacity, and a reachable count',()=>{
 const {level}=repairToy();
 assert.ok(R.validate({...level,repair:{material:'G',count:3}}).includes('repair'));
 assert.ok(R.validate({...level,repair:{material:'A',count:0}}).includes('repair'));
 assert.ok(R.validate({...level,repair:{material:'A',count:15}}).includes('repair'));
 assert.ok(R.validate({...level,capacity:5}).includes('repair'));
 assert.deepEqual(R.validate({...level,repair:{material:'D',count:3}}),[]);
 // D walled in for good: its count cannot be reached
 const b=L.boardOf({id:'T',title:'t',rows:['AAAAA','A###A','A#D#A','A###A','AAAAA']});
 const walled={id:1,w:b.w,h:b.h,rowsBottomFirst:b.rowsBottomFirst,entries:b.entries,pods:[{color:'A',count:16},{color:'D',count:1}],tray:[[0],[1]],repair:{material:'D',count:1}};
 assert.ok(R.validate(walled).includes('repair count unreachable'));});

test('the fast twin plays the repair level exactly as the reference; the solver plays it with four places first',async()=>{
 const {REF,FAST,replay,randomGame,calmGame}=await import('../perf/identity.mjs');const {solver}=await import('../../level-stats/solve.mjs');
 for(const [name,lv] of [['repair',repairToy().level],['repair 5',repairToy(5).level],['repair D',repairToy(3,'D').level]]){assert.deepEqual(R.validate(lv),[],name);
  for(let g=0;g<12;g++){const s=7919+g*104729+1;assert.deepEqual(randomGame(FAST,lv,s,null),randomGame(REF,lv,s,null),`${name} random game ${g}`);}
  for(let g=0;g<4;g++){const s=3*7919+g*104729+5;assert.deepEqual(calmGame(FAST,lv,s,null),calmGame(REF,lv,s,null),`${name} calm game ${g}`);}
  for(const patient of [true,false])assert.deepEqual(replay(FAST,lv,[tap(1),tap(2),tap(3),tap(0),tap(4)],patient),replay(REF,lv,[tap(1),tap(2),tap(3),tap(0),tap(4)],patient),`${name} route`);
  const r=solver(REF,100000).route(lv,5);assert.equal(r.win,true,name);assert.deepEqual(solver(FAST,100000).route(lv,5),r,`${name}: the twin searches the same`);
  assert.deepEqual(FAST.R.validate(lv),REF.R.validate(lv));}
 // the repair on D (inside C) never comes before D is reached: tapping the four stuck pods first is a jam
 let s=R.create(repairToy(3,'D').level);for(const p of [1,2,3,4])s=R.step(s,tap(p)).state;assert.equal(s.status,'Jammed');});

test('the builder: the repair counts by class (17 §8: multiples of 5, at least 5, the material at least 40 units) and their dose errors',async()=>{
 const LV=await import('../levels.mjs');
 assert.deepEqual(LV.repairCounts('Normal',100),[10,15,20]);assert.deepEqual(LV.repairCounts('Hard',60),[15,20]);
 assert.deepEqual(LV.repairCounts('Super Hard',40),[15]);assert.deepEqual(LV.repairCounts('Normal',39),[]);assert.deepEqual(LV.repairCounts('Normal',40),[5]);
 const rows=['A'.repeat(10),'A'.repeat(10),'A'.repeat(10),'A'.repeat(10),'A'.repeat(10),'B'.repeat(10)],lv=c=>({rowsBottomFirst:rows,repair:{material:'A',count:c}});
 assert.deepEqual(LV.repairCountErrors(lv(10),'Normal'),[]);assert.deepEqual(LV.repairCountErrors(lv(5),'Normal','add'),[]);
 assert.equal(LV.repairCountErrors(lv(10),'Normal','add').length,1);assert.equal(LV.repairCountErrors(lv(12),'Normal').length,1);
 assert.equal(LV.repairCountErrors(lv(25),'Hard').length,1);assert.deepEqual(LV.repairCountErrors(lv(15),'Hard'),[]);
 assert.equal(LV.repairCountErrors({rowsBottomFirst:rows,repair:{material:'B',count:5}},'Normal').length,1);});
