// node --test tools/rounds/test/ — Bloom's seed (17 §8 «Bloom Семечко», the owner, 2026-12-28: «Берём росток и грядки, начинай
// правила в движке»; README «Seed»; spec 006 FR-074): the engine's rules on small hand-made levels (perf/toys.mjs seedCases:
// a parent pod carries one capsule known from the start, which ripens when the parent's work is actually done and goes
// before the top of one of two columns), the timeline (the time stands still while the choice is open), a restored
// checkpoint, the patient model's search through a choice that comes while others work, the random game (17 §5: either
// column, no waiting), validation, and the fast twin's parity on the same games and on placed levels given a seed by a
// fixed rule (only here: perf.test.mjs does not repeat it).
import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath} from 'node:url';

const HERE=path.dirname(fileURLToPath(import.meta.url)),ROOT=path.resolve(HERE,'../../..');
const {engine}=await import('../engine.mjs');const {R,T,idle:I}=await engine();
const {plant,seedToy,seedPair,seedLatch,seedLink,seedJam,seedAll,seedWell,seedCases}=await import('../perf/toys.mjs');
const {REF,FAST,replay,randomGame,calmGame}=await import('../perf/identity.mjs');
const G=await import('../perf/games.mjs');
const {solver}=await import('../../level-stats/solve.mjs');
const {STRATEGIES}=await import('../../level-stats/strategies.mjs');
const {run:trace}=await import('../../level-stats/trace.mjs');
const placed=n=>JSON.parse(fs.readFileSync(path.join(ROOT,'content/rounds/levels',`L${String(n).padStart(4,'0')}.json`),'utf8'));
const tap=pod=>({type:'tap',pod});
const live=(lv,...actions)=>{const t=new T.Timeline(R.create(lv,lv.capacity||5));for(const a of actions)assert.equal(t.commit(a).accepted,true);return t;};
// play the timeline to its next rest or choice in small steps, collecting every event but assign
function run(t,until=()=>false){const ev=[];while(t.pending){t.advance(50);for(const e of t.lastEvents)if(e.type!=='assign')ev.push(e);if(until(ev))break;}return ev;}
const only=(ev,...types)=>ev.filter(e=>types.includes(e.type));

test('seed: known from the start, in no column, its work counted; a level without seeds keeps its shape',()=>{
 const lv=seedToy();assert.deepEqual(R.validate(lv),[]);const s=R.create(lv);
 assert.deepEqual(Array.from(s.seed),[0]);assert.deepEqual(s.front,[[],[],[]]);assert.deepEqual(R.view(s).seeds,[0]);assert.equal(R.view(s).colours[4],'G');
 assert.deepEqual(R.topPods(s),[0,1,2]);assert.equal(R.check(s,tap(4)),'not-exposed');assert.equal(R.check(s,plant(0,0)),'seed-not-ripe');
 assert.deepEqual(R.queued(s).sort(),[0,1,2,3,4]);assert.equal(R.assertAccounting(s),true);
 const p=placed(5).definition,q=R.create(p,p.capacity||5);assert.equal(q.seed,null);assert.equal(R.view(q).seeds,undefined);assert.equal(R.view(q).front,undefined);
 const c=R.clone(s);R.plant(c,0,1,null);assert.deepEqual(Array.from(s.seed),[0]);assert.deepEqual(s.front,[[],[],[]]);assert.notEqual(R.signature(c),R.signature(s));});

test('timeline: ripe at the clear that ends the parent\'s work, not when all are sent nor when they are home; its place is free by then',()=>{
 const lv=seedToy(),t=live(lv,tap(0));let sent=null;
 const ev=run(t,()=>{if(sent===null&&t.state.remaining[0]===0){sent=t.now;assert.equal(t.choosing,false,'all sent: still growing');}return false;});
 const clears=only(ev,'clear'),ripe=only(ev,'seedRipe');assert.equal(clears.length,7);assert.deepEqual(ripe,[{type:'seedRipe',at:clears[6].at,seed:0}]);
 assert.ok(sent<ripe[0].at);assert.ok(only(ev,'complete')[0].at<ripe[0].at);assert.ok(!Array.from(t.state.slots).includes(0));assert.equal(t.free,5);
 assert.ok(t.jobs.size>0,'the last ones are still on their way home');assert.equal(t.now,ripe[0].at);});

test('timeline: the time stands still while the choice is open: no step, no other action, no waiting; then it goes on from there',()=>{
 const t=live(seedToy(),tap(2),tap(0));run(t);const at=t.now,steps=JSON.stringify(t.steps),jobs=t.jobs.size;assert.equal(t.choosing,true);assert.ok(t.steps.length>0);
 assert.equal(t.pending,false);assert.equal(t.advance(5000),false);assert.equal(t.advance(1e9,2),false);assert.equal(t.now,at);assert.equal(JSON.stringify(t.steps),steps);assert.equal(t.jobs.size,jobs);
 assert.equal(t.status,'Playing');assert.deepEqual(R.legal(t.state),[plant(0,0),plant(0,1)]);
 assert.equal(t.check(tap(1)),'plant-first');assert.equal(t.check(plant(0,2)),'seed-column');assert.equal(t.check(plant(1,0)),'seed-not-ripe');
 const r=t.commit(plant(0,1));assert.deepEqual(r,{accepted:true,events:[{type:'plant',seed:0,pod:4,column:1}]});assert.equal(t.now,at);
 assert.equal(t.pending,true);assert.equal(t.check(plant(0,1)),'seed-not-ripe');run(t);assert.ok(t.now>at);assert.equal(t.jobs.size,0);
 // what others had under way is not lost: the same work as without a choice
 assert.equal(t.processedCells,11);});

test('seed: planted before the column\'s top, the rest keeps its order; an ordinary pod then, by its own tap and place',()=>{
 let s=R.step(R.create(seedToy()),tap(0)).state;assert.equal(s.status,'Playing');assert.equal(R.ripeSeed(s),0);
 s=R.step(s,plant(0,0)).state;assert.deepEqual(R.topPods(s),[4,1,2]);assert.equal(R.check(s,tap(3)),'not-exposed');assert.equal(s.slots.filter(p=>p>=0).length,0,'no place before its tap');
 const r=R.step(s,tap(4),true);assert.deepEqual(only(r.events,'commit'),[{type:'commit',pod:4,slot:0}]);assert.deepEqual(R.topPods(r.state),[3,1,2]);
 // an emptied column takes it too
 let e=R.create(seedToy());for(const a of [tap(1),tap(0),plant(0,1)])e=R.step(e,a).state;assert.deepEqual(R.topPods(e),[3,4,2]);});

test('seed: several ripe at one moment: one choice after another in seed order, the later one before the earlier',()=>{
 const t=live(seedPair(),tap(0),tap(1)),ev=run(t),ripe=only(ev,'seedRipe');assert.deepEqual(ripe.map(e=>e.seed),[0,1]);assert.equal(ripe[0].at,ripe[1].at,'the same moment');
 const at=t.now;assert.deepEqual(R.legal(t.state),[plant(0,0),plant(0,1)]);assert.equal(t.check(plant(1,0)),'seed-not-ripe');
 assert.ok(t.commit(plant(0,0)).accepted);assert.equal(t.pending,false);assert.deepEqual(R.topPods(t.state),[4,3]);assert.deepEqual(R.legal(t.state),[plant(1,0),plant(1,1)]);
 assert.ok(t.commit(plant(1,0)).accepted);assert.deepEqual(R.topPods(t.state),[5,3]);assert.deepEqual(t.state.front,[[5,4],[]]);assert.equal(t.now,at);assert.equal(t.pending,true);});

test('seed: before a closed latch the capsule may be launched, the latch keeps the rest closed and opens only once on top',()=>{
 const lv=seedLatch();assert.deepEqual(R.validate(lv),[]);const t=live(lv,tap(0));assert.deepEqual(R.blockedColumns(t.state),[1]);run(t);
 t.commit(plant(0,1));assert.deepEqual(R.topPods(t.state),[4,1]);assert.deepEqual(R.blockedColumns(t.state),[],'its top is a pod now');
 t.commit(tap(1));assert.equal(only(run(t),'latchOpen').length,0,'the key is reached, the latch is under the capsule');assert.ok(R.reach(t.state).distance[lv.latches[0].key]>0);
 const r=t.commit(tap(4));assert.deepEqual(only(r.events,'latchOpen'),[{type:'latchOpen',at:t.now,latch:0}]);assert.deepEqual(R.topPods(t.state),[2]);
 // a latch already open stays open under it, also in a restored checkpoint
 const u=live(lv,tap(1));assert.equal(only(run(u),'latchOpen').length,1);u.commit(tap(0));run(u);u.commit(plant(0,1));assert.deepEqual(Array.from(u.state.latched),[0]);
 const v=new T.Timeline(R.create(lv,5),u.snapshot());assert.deepEqual(Array.from(v.state.latched),[0]);assert.equal(R.signature(v.state),R.signature(u.state));assert.equal(only(v.commit(tap(4)).events,'latchOpen').length,0);});

test('seed: before a linked pod it puts the group off without changing it',()=>{
 let s=R.create(seedLink());for(const a of [tap(1),tap(0)])s=R.step(s,a).state;assert.equal(R.ripeSeed(s),0);s=R.step(s,plant(0,0)).state;
 assert.equal(R.check(s,tap(2)),'not-exposed');assert.equal(R.check(s,tap(3)),'partner-not-exposed');s=R.step(s,tap(4)).state;assert.equal(R.check(s,tap(3)),null);s=R.step(s,tap(2)).state;assert.equal(s.status,'Won');});

test('seed: a full row is no jam while the choice is open; the column decides between a jam and a win',()=>{
 for(const [column,end] of [[0,'Jammed'],[1,'Won']]){const t=live(seedJam(),tap(2),tap(3),tap(4),tap(0));assert.equal(t.free,0);run(t);assert.equal(t.free,1);assert.equal(t.state.status,'Playing');
  t.commit(plant(0,column));run(t);if(column===0){assert.deepEqual(R.topPods(t.state),[5]);t.commit(tap(5));run(t);}else for(const p of [1,5]){t.commit(tap(p));run(t);}
  assert.equal(t.state.status,end);}
 // a search held to one column finds a win in either: with the other order of taps
 for(const k of [0,1]){const r=solver(REF,100000,G.keepColumn(0,k)).route(seedJam(),4);assert.equal(r.win,true);assert.equal(r.route.find(a=>a.type==='plant').column,k);}});

test('seed: last of all that the same clear brings: a shutter, a bud, the fifth place, then the seed; a delivery ripens it too',()=>{
 const step=R.step(R.create(seedAll()),tap(1),true).events.map(e=>e.type).filter(x=>!['clear','commit','complete'].includes(x));assert.deepEqual(step,['shutterOpen','budOpen','repair','seedRipe']);
 const ev=run(live(seedAll(),tap(1))),at=only(ev,'seedRipe')[0].at;assert.deepEqual(ev.filter(e=>e.at===at&&e.type!=='depart').map(e=>e.type),['clear','shutterOpen','budOpen','repair','seedRipe']);
 // couriers whose work that clear opened leave at that moment, before the time stops
 const w=run(live(seedWell(),tap(2),tap(0),tap(1))),i=w.findIndex(e=>e.type==='seedRipe');assert.deepEqual(w.slice(i-3,i+2).map(e=>e.type),['clear','wellFill','wellOpen','seedRipe','return']);assert.equal(only(w,'seedRipe').length,1);});

test('seed: no automatic tail and no win before its work is done',()=>{
 const lv={...seedToy(),tray:[[0],[1],[2],[3]]},t=live(lv,tap(1),tap(2),tap(3),tap(0));assert.equal(R.queueEmpty(t.state),false);assert.equal(t.tail,false);run(t);assert.equal(t.tail,false);
 t.commit(plant(0,1));assert.equal(t.tail,false,'planted, not launched');run(t);assert.equal(t.state.status,'Playing');t.commit(tap(4));assert.equal(t.tail,true);run(t);assert.equal(t.state.status,'Won');});

test('timeline: a checkpoint anywhere gives the same game: growing, the choice open, planted',()=>{
 const lv=seedToy(),play=t=>{const out=[];const go=()=>out.push(...run(t).map(e=>JSON.stringify(e)));go();if(t.choosing){t.commit(plant(0,0));go();}for(const p of [4,3])if(!t.check(tap(p))){t.commit(tap(p));go();}out.push(R.signature(t.state)+t.now);return out;};
 const make=[()=>{const t=live(lv,tap(0),tap(2));t.advance(1500);return t;},()=>{const t=live(lv,tap(0),tap(2));run(t);return t;},()=>{const t=live(lv,tap(0),tap(2));run(t);t.commit(plant(0,0));return t;}];
 for(const f of make){const a=f(),b=new T.Timeline(R.create(lv,5),JSON.parse(JSON.stringify(f().snapshot())));assert.equal(b.choosing,a.choosing);assert.deepEqual(Array.from(b.out),Array.from(a.out));assert.deepEqual(play(b),play(a));}
 const t=make[2](),bad=x=>{const s=t.snapshot();Object.assign(s.state,x);assert.throws(()=>new T.Timeline(R.create(lv,5),s),/Invalid checkpoint/);};
 bad({seed:[3]});bad({seed:[1]});bad({seed:undefined});bad({front:[[4]]});bad({front:[[3],[],[]]});bad({front:[[4],[4],[]]});
 assert.equal(t.snapshot().state.seed.length,1);assert.equal(live(placed(5).definition).snapshot().state.seed,undefined);});

test('the patient search goes through a choice that comes while others work, and loses nothing of what is under way',()=>{
 // A and G work on when R's seed ripens: both columns from one state, each going on from the same couriers
 const lv={...seedToy(),tray:[[1,2],[0],[3]],pods:[{color:'R',count:2},{color:'B',count:7},{color:'A',count:4},{color:'G',count:10},{color:'R',count:5}]};assert.deepEqual(R.validate(lv),[]);
 const t=live(lv,tap(3),tap(0));const s=I.rest(t);assert.equal(R.ripeSeed(s),0);assert.ok([...t.jobs.values()].some(j=>j.clear>t.now),'work is under way');assert.notEqual(I.signature(s),R.signature(s));
 const cells=x=>x.board.reduce((n,c)=>n+(c>=0),0);for(const c of [0,1]){const x=I.step(s,plant(0,c)).state;assert.equal(cells(x),cells(R.create(lv))-12);assert.equal(I.signature(x),R.signature(x));}
 // every route of the search wins on the live timeline, played patiently and as fast as taken
 for(const c of seedCases()){const cap=c.definition.capacity||5,r=solver(REF,100000).route(c.definition,cap);assert.equal(r.win,true,c.name);assert.equal(r.route.filter(a=>a.type==='plant').length,c.definition.seeds.length);
  const x=trace(REF,c.definition,{commands:r.route.map(a=>({t:0,action:a})),patient:true});assert.equal(x.status,'won',c.name);assert.equal(x.refused.length,0);assert.equal(x.left,0);}
 // an attempt whose choice was open for a while (the clock of the recording runs on, the model's stands)
 const jam=[tap(2),tap(3),tap(4),tap(0),plant(0,0),tap(5)].map((a,i)=>({t:i<4?i*100:20000+i*1000,action:a})),f=solver(REF,100000).fatal(seedJam(),4,jam);assert.equal(f.status,'Jammed');assert.equal(f.fatalTap,5,'the planting decided it');});

test('the random game takes either column and never waits at a choice; the simple strategies plant at once (17 §5, §11)',()=>{
 const lv=seedToy(),seen=new Map();
 for(let g=0;g<60;g++){const E={...REF,T:{...T,Timeline:class extends T.Timeline{commit(a){if(this.choosing){assert.equal(a.type,'plant');seen.set(a.column,(seen.get(a.column)||0)+1);}return super.commit(a);}advance(ms,v){assert.equal(this.choosing,false,'no waiting');return super.advance(ms,v);}}}};assert.equal(G.randomGame(E,lv,7919+g*104729+1),true);}
 assert.ok(seen.get(0)>=18&&seen.get(1)>=18&&seen.get(0)+seen.get(1)===60,JSON.stringify([...seen]));
 for(let g=0;g<6;g++)for(const c of [0,1]){const E={...REF,T:{...T,Timeline:class extends T.Timeline{commit(a){if(a.type==='plant')assert.equal(a.column,c);return super.commit(a);}}}};G.playOne(E,lv,'plant',{seed:1,plant:0,column:c},g);}
 assert.deepEqual(G.heroChoices([plant(0,0),plant(0,1)]).length,2);
 for(const [k,st] of Object.entries(STRATEGIES))assert.equal(trace(REF,lv,{player:st.make(1,REF)}).status,'won',k);});

test('validate: a parent of a column and a capsule of none, single and shown, two different columns, no pod twice',()=>{
 const lv=seedToy(),bad=(x,...want)=>{const e=R.validate({...lv,...x});for(const w of want)assert.ok(e.includes(w),`${JSON.stringify(x)}: ${e}`);assert.deepEqual(FAST.R.validate({...lv,...x}),e);},seed=x=>({seeds:[{...lv.seeds[0],...x}]});
 bad({seeds:[]},'seeds');bad({seeds:undefined},'tray partition');bad(seed({parent:4}),'seed');bad(seed({parent:9}),'seed');bad(seed({child:3}),'seed','tray partition');bad(seed({child:0}),'seed');
 bad(seed({columns:[1,1]}),'seed');bad(seed({columns:[1,0]}),'seed');bad(seed({columns:[0,3]}),'seed');bad(seed({columns:[0]}),'seed');bad({seeds:[lv.seeds[0],lv.seeds[0]]},'seed','tray partition');
 bad({pods:lv.pods.map((p,i)=>i===4?{...p,mystery:'depth'}:p)},'seed');bad({pods:lv.pods.map((p,i)=>i===0?{...p,mystery:'depth'}:p)},'seed');bad({pods:lv.pods.map((p,i)=>i===4?{...p,count:7}:p)},'exact accounting');
 bad({pods:lv.pods.map((p,i)=>i===0||i===1?{...p,group:'x'}:p)},'seed');
 // the capsule's material counts as within reach once its parent is: the key inside G, the other G pod behind the latch
 const la=seedLatch(),reach=(tray,columns)=>R.validate({...la,tray,seeds:[{...la.seeds[0],columns}]});assert.deepEqual(reach([[0],[1,3],[2]],[1,2]),[]);assert.deepEqual(reach([[2],[0,1,3]],[0,1]),['latch key unreachable']);});

// a placed level given a seed: its first single revealed pod on top of a column carries the last pod of another column
function withSeed(def){const ok=p=>!def.pods[p].group&&!def.pods[p].mystery;
 for(let a=0;a<def.tray.length;a++)for(let c=def.tray.length-1;c>=0;c--){const parent=def.tray[a][0],child=def.tray[c].at(-1);if(a===c||!ok(parent)||!ok(child))continue;
  const lv={...def,tray:def.tray.map((st,i)=>i===c?st.slice(0,-1):st),seeds:[{parent,child,columns:[Math.min(a,c),Math.max(a,c)]}]};if(!R.validate(lv).length)return lv;}
 return null;}

test('the fast twin plays the seed levels exactly as the reference: the toys and placed levels given a seed',()=>{
 for(const c of seedCases()){const lv=c.definition;assert.deepEqual(R.validate(lv),[],c.name);assert.deepEqual(FAST.R.validate(lv),[],c.name);
  for(let g=0;g<12;g++){const s=7919+g*104729+1;assert.deepEqual(randomGame(FAST,lv,s,null),randomGame(REF,lv,s,null),`${c.name} random game ${g}`);}
  for(let g=0;g<4;g++){const s=3*7919+g*104729+5;assert.deepEqual(calmGame(FAST,lv,s,null),calmGame(REF,lv,s,null),`${c.name} calm game ${g}`);}
  for(const patient of [true,false]){const x=replay(REF,lv,c.route,patient);assert.equal(x.status,'Won',c.name);assert.deepEqual(replay(FAST,lv,c.route,patient),x,`${c.name} route`);}
  const r=solver(REF,100000).route(lv,lv.capacity||5);assert.deepEqual(solver(FAST,100000).route(lv,lv.capacity||5),r,`${c.name}: the twin searches the same`);}
 let n=0;for(const k of [5,13,62,205,352]){const lv=withSeed(placed(k).definition);if(!lv)continue;n++;
  for(let g=0;g<3;g++){const s=7919+g*104729+1;assert.deepEqual(randomGame(FAST,lv,s,null),randomGame(REF,lv,s,null),`L${k}+seed random game ${g}`);}
  for(let g=0;g<2;g++){const s=3*7919+g*104729+5;assert.deepEqual(calmGame(FAST,lv,s,null),calmGame(REF,lv,s,null),`L${k}+seed calm game ${g}`);}}
 assert.ok(n>=4,`placed levels that take a seed: ${n}`);});
