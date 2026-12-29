// node --test tools/rounds/test/ — the builder places Bloom's seed (17 §7, §8 «Bloom Семечко», §9, the owner, 2026-12-28;
// README «Seed», «Seed in the builder»): the calendar and the doses, the parent, its capsule and the two columns picked from
// a dealt queue, the links, the hidden pods and the latches off them, the saved solution's check, the choice of the columns,
// and the export in round-level.v1 (the schema, the engine's level read back, the conformance lines).
import test from 'node:test';
import assert from 'node:assert/strict';
process.argv.splice(2,0,'noop');const LV=await import('../levels.mjs');process.argv.splice(2,1);
const L=await import('../lib.mjs');const M=await import('../measure.mjs');const T=await import('../tune.mjs');const X=await import('../export.mjs');const C=await import('../conformance.mjs');const {validate}=await import('../schema.mjs');
const {seedToy,seedJam,seedCases}=await import('../perf/toys.mjs');const {engine}=await import('../engine.mjs');const {R}=await engine();
const rnd=s=>{s=s>>>0||1;return()=>{s^=s<<13;s^=s>>>17;s^=s<<5;return(s>>>0)/4294967296;};},CL=['Normal','Hard','Super Hard'];
// a round 30 × 28 picture of six colours in rings, the deepest in the middle
const RINGS='GRBYPA',TOY={id:'SEEDTOY',title:'seed toy',rows:Array.from({length:28},(_,y)=>Array.from({length:30},(_,x)=>{const d=Math.hypot((x-14.5)/15,(y-13.5)/14);return d>1?'.':RINGS[Math.min(5,Math.floor((1-d)*6.5))];}).join(''))};
const board=L.boardOf(TOY),m=L.measure(TOY),base=LV.splitPods(m.volumes,m.N,null).pods;
const make=(cls,seed,{recipe='seed',intro=false,opts={}}={})=>LV.candidate(TOY,board,base,4,recipe,cls,seed,intro,null,{noInfo:true,noLinks:true,...opts});

test('the calendar and the doses: seed supported, introductions 451/453, its number by class and role',()=>{
 assert.ok(L.SUPPORTED.has('seed'));assert.equal(L.slotOf(451).intro,'seed');assert.equal(L.slotOf(453).intro,'seed');assert.equal(L.slotOf(452).allowed.includes('seed'),false);assert.equal(L.slotOf(454).allowed.includes('seed'),true);
 assert.deepEqual(CL.map(c=>LV.doses('seed',c,24,false).seed),[[1,1],[1,1],[1,2]]);assert.deepEqual(CL.map(c=>LV.doses('links+seed',c,24,false).seed),[[1,1],[1,1],[1,1]],'additional: one');
 assert.deepEqual(LV.doses('seed+links+hidden','Super Hard',24,false).seed,[1,1],'three types: the lower half');assert.deepEqual(LV.doses('seed','Normal',24,true).seed,[1,1],'an introduction: one');});

test('pickSeeds: a parent of the upper half, a capsule of the quota out of its column, two columns that still hold pods',()=>{let made=0;
 for(const cls of CL)for(const intro of cls==='Normal'?[true,false]:[false])for(const seed of [1,2,3,4,5,6]){const c=make(cls,seed,{intro});if(c.error){assert.match(c.error,/семечко/);continue;}made++;
  const lv=c.level,n=lv.seeds.length;assert.ok(n===1||(cls==='Super Hard'&&n===2));assert.deepEqual(R.validate(lv),[],'the engine plays it');assert.deepEqual(LV.seedErrors(lv),[]);assert.equal(LV.dosesOk(lv,cls),null);
  const hs=lv.tray.map(t=>t.length);assert.ok(Math.max(...hs)-Math.min(...hs)<=2,hs.join('/'));assert.equal(lv.tray.flat().length,lv.pods.length-n);
  for(const s of lv.seeds){const q=lv.pods[s.child],row=lv.tray.map(t=>t.indexOf(s.parent)).find(i=>i>=0);
   assert.ok(!lv.tray.flat().includes(s.child));assert.notEqual(q.color,lv.pods[s.parent].color);assert.ok(q.count<=30&&(q.count>=10||!intro&&LV.workOf(lv,q.color)<20));assert.ok(row<=Math.ceil(Math.max(...hs)/2)+1);assert.ok(s.columns[0]<s.columns[1]);}
  assert.deepEqual(make(cls,seed,{intro}),c,'the same for the same seed');}
 assert.ok(made>=18,`${made} of 24`);
 assert.deepEqual(make('Normal',3,{recipe:'none'}).level.seeds,undefined);
 // a queue with no capsule of the quota
 const pods=Object.entries(m.volumes).flatMap(([color,v])=>[0,1].map(i=>({color,count:v/2}))).filter(p=>p.count>30);pods.push({color:'A',count:32});assert.match(LV.pickSeeds(board,[0,1,2].map(k=>pods.map((_,i)=>i).filter(i=>i%3===k)),pods,1,'Normal',rnd(1),{intro:true}).error,/семечко/);});

test('the links, the hidden pods and the latches keep off the seed: neither its pods nor, for the hidden ones, its columns',async()=>{
 const c=[1,2,3,4,5,6].map(s=>make('Normal',s)).find(x=>x.level),lv=c.level,sp=LV.seedPods(lv);assert.equal(sp.size,2);
 for(const seed of [1,2,3]){const h=T.addInfo(lv,'seed+hidden','Normal',{r:rnd(seed)});assert.ok(h.level,h.error);const [s]=lv.seeds,off=new Set([...sp,...s.columns.flatMap(k=>lv.tray[k])]);
  const hid=h.level.pods.flatMap((p,i)=>p.mystery?[i]:[]);assert.ok(hid.length&&hid.every(i=>!off.has(i)));assert.deepEqual(R.validate(h.level),[]);}
 const k=await T.chooseLinks(lv,4,'Normal',rnd(5));assert.ok(k.level,k.error);assert.ok(k.level.pods.every((p,i)=>!p.group||!sp.has(i)));assert.deepEqual(R.validate(k.level),[]);
 // a latch never closes a parent in
 const hole={...TOY,rows:TOY.rows.map((r,y)=>y===13||y===14?r.slice(0,9)+'..'+r.slice(11):r)},hb=L.boardOf(hole),hm=L.measure(hole),hp=LV.splitPods(hm.volumes,hm.N,null).pods;let seen=0;
 for(let s=1;s<=8;s++){const x=LV.candidate(hole,hb,hp,4,'seed+latch','Normal',s,false,null,{noInfo:true,noLinks:true});if(!x.level)continue;seen++;assert.deepEqual(R.validate(x.level),[]);
  for(const l of x.level.latches)assert.ok(!x.level.tray[l.column].slice(l.depth).includes(x.level.seeds[0].parent));}
 assert.ok(seen>0);});

test('four types at once (17 §7), the seed\'s composition: one seed, one pair, one hidden pod off the two columns, one small bud',async()=>{const four='seed+links+hidden+bud',BIG={...TOY,rows:Array.from({length:38},(_,y)=>Array.from({length:40},(_,x)=>{const d=Math.hypot((x-19.5)/20,(y-18.5)/19);return d>1?'.':RINGS[Math.min(5,Math.floor((1-d)*6.5))];}).join(''))},b0=L.boardOf(BIG),bm=L.measure(BIG),ps=LV.splitPods(bm.volumes,bm.N,null).pods,b=LV.withObjects(b0,{buds:LV.budsOf(LV.placeBuds(b0,{cls:'Super Hard',role:'add',special:true,r:rnd(4)}))});
 for(const c of CL)assert.deepEqual(LV.doses(four,c,28,false),{seed:[1,1],links:[2,2],hidden:[1,1],bud:[1,1]});assert.match(LV.doses(four,'Super Hard',49,false).error,/24–48/);let made=0;
 for(const seed of [1,2,3,4,5,6]){if(made===2)break;const c=LV.candidate(BIG,b,ps,4,four,'Super Hard',seed,false,null,{noInfo:true,noLinks:true});if(c.error)continue;const k=await T.chooseLinks(c.level,2,'Super Hard',rnd(seed)),h=k.level?T.addInfo(k.level,four,'Super Hard',{r:rnd(seed)}):k;if(h.error)continue;made++;const lv=h.level,[s]=lv.seeds;
  assert.deepEqual(R.validate(lv),[]);assert.deepEqual(LV.quartetErrors(lv),[]);assert.equal(LV.dosesOk(lv,'Super Hard'),null);assert.ok(lv.pods[s.child].count<=25);
  const put=(i,q)=>({...lv,pods:lv.pods.map((p,j)=>j===i?{...p,...q}:p)});assert.match(LV.quartetErrors(put(s.parent,{group:'Z'})).join(),/семечко в связке/);assert.match(LV.quartetErrors(put(lv.tray[s.columns[0]].find(i=>i!==s.parent&&!lv.pods[i].group),{mystery:'depth'})).join(),/в колонке посадки/);}
 assert.ok(made>=2,`${made} of 6`);});

test('the checks: the recipe and the seeds agree, the quota, ripe early enough, both columns still with pods, each column alone',async()=>{
 const lv=[1,2,3,4,5,6].map(s=>make('Normal',s)).find(x=>x.level).level;
 assert.match(LV.dosesOk({...lv,recipe:'none'},'Normal'),/семечки/);assert.match(LV.dosesOk({...lv,seeds:undefined},'Normal'),/семечки/);
 const q=lv.seeds[0].child,to=n=>({...lv,pods:lv.pods.map((p,i)=>i===q?{...p,count:n}:p)});assert.match(LV.seedErrors(to(31))[0],/квота/);assert.match(LV.seedErrors(to(9))[0],/квота/);assert.match(LV.seedErrors(to(26),{special:true})[0],/10–25/);
 // (a clear-cut case: two of three places held by pods closed in by B, so in the patient game the capsule before the B pod is a
 // jam; live, a B pod launched before the parent's last walker arrives may still get by)
 const jam={...seedJam(),capacity:3,tray:[[2,3,0,1],[4]]},k=(await M.seedColumns(jam,40))[0];assert.deepEqual(k.each.map(x=>x.win),[false,true]);const [u,v]=k.each.map(x=>x.share);assert.ok(u<.2);assert.equal(k.gap,Math.round(Math.abs(u-v)*100)/100);assert.equal(k.better,v>u?1:0);
 assert.equal(await M.seedColumns({...lv,seeds:undefined}),null);assert.equal(await M.seedCheck({...lv,seeds:undefined},[]),null);
 // the saved solution comes to the planting as soon as it can, and its check reads the moment, the column and the pods there
 const toy=seedToy(),sol=await M.solve(toy);assert.equal(sol.win,true);assert.deepEqual(sol.route[0].pod,0,'the parent first');const sc=await M.seedCheck(toy,sol.route),[x]=sc.seeds;
 assert.ok(sc.ok,sc.problems.join());assert.equal(x.ripeAtW,.25);assert.equal(x.command,1);assert.deepEqual(x.behind,[1,1]);assert.ok(x.columns.includes(x.column));assert.ok(x.after>=0);
 assert.match((await M.seedCheck(toy,[])).problems[0],/не посажено/);
 const late=[2,1,0].map(pod=>({type:'tap',pod}));late.push({type:'plant',seed:0,column:0},{type:'tap',pod:4},{type:'tap',pod:3});assert.match((await M.seedCheck(toy,late)).problems.join(),/колонок пуста/);
 // the generator's columns: the pair with the widest gap whose mean stays in the zone, the level's own when none does
 const three={...toy,seeds:[{...toy.seeds[0],columns:[0,1]}]};assert.deepEqual((await M.spreadSeeds(three,[2,3])).seeds,three.seeds);const sp=await M.spreadSeeds(three,[0,1]);assert.equal(sp.seeds[0].parent,0);assert.deepEqual(R.validate(sp),[]);
 // plantings are no launches and no forced decisions
 const f=await M.forcedShare(toy,5);assert.ok(f>=0&&f<=1);assert.equal(M.rhythm(sol.trace,28).launchesAfter80,sol.trace.taps.filter(y=>y.action.type==='tap'&&y.t>=0&&sol.trace.samples.filter(s=>s[0]<=y.t).at(-1)[5]>=.8*28).length);});

test('export: round-level.v1 carries the seed and reads back; the conformance lines and the recorded games replay',async()=>{
 const toy=seedToy(),L1={level:451,cls:'Normal',intro:'seed',picture:'P9999',recipe:'seed',definition:toy},lv=X.levelV1(L1,C.fingerprints());lv.picture.version=1;
 assert.deepEqual(lv.seeds,toy.seeds);assert.deepEqual(lv.mechanics,['seed']);assert.deepEqual(lv.introduction,{mechanic:'seed',second:false});assert.deepEqual(validate('round-level',lv),[]);
 const bad=f=>{const y=structuredClone(lv);f(y);return validate('round-level',y);};assert.ok(bad(y=>y.seeds=[]).length);assert.ok(bad(y=>delete y.seeds[0].child).length);assert.ok(bad(y=>y.seeds[0].columns=[1]).length);
 const el=C.engineLevel(lv);assert.deepEqual(el.seeds,toy.seeds);assert.deepEqual(R.validate(el),[]);
 const {route}=seedCases()[0],tr=await C.solutionTrace(lv,route),lines=tr.windows.flatMap(w=>w.lines),i=lines.findIndex(l=>/ seedRipe seed=0$/.test(l));
 assert.match(lines[i-1],/ clear id=/);assert.equal(lines[i].split(' ')[0],lines[i-1].split(' ')[0]);assert.equal(lines[i+1],`${lines[i].split(' ')[0]} plant seed=0 pod=4 column=0`,'the clock stands still for the choice');
 const fx=await C.solutionFixture(lv,route);assert.equal(fx.outcome,'Won');assert.deepEqual(fx.commands[1],{type:'plant',seed:0,column:0,atUs:+lines[i].split(' ')[0]});
 // the class test's games are the fixture's games
 const games=await C.randomFixture(lv,{seedBase:1,runs:40}),rt=await M.randomTest(toy,{first:40,max:40});assert.equal(games.wins,rt.wins);});
