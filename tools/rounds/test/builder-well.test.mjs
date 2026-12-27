// node --test tools/rounds/test/ — the builder places Drop's well (17 §3, §7, §8, §9, the owner, 2026-12-27; README «Well»,
// «Well in the builder»): the doses by class and role, the area taken out of the picture (flat, enclosed, never over the
// picture's small features), its deliveries as work in the pods and in every counter (W = N + D), the candidate carrying
// it, the saved solution's check and the export in round-level.v1 (the schema, the engine's level read back, the
// conformance lines).
import test from 'node:test';
import assert from 'node:assert/strict';
process.argv.splice(2,0,'noop');const LV=await import('../levels.mjs');process.argv.splice(2,1);
const L=await import('../lib.mjs');const M=await import('../measure.mjs');const X=await import('../export.mjs');const C=await import('../conformance.mjs');const V=await import('../wave.mjs');const {validate}=await import('../schema.mjs');
const {engine}=await import('../engine.mjs');const {R}=await engine();
const rnd=s=>{s=s>>>0||1;return()=>{s^=s<<13;s^=s>>>17;s^=s<<5;return(s>>>0)/4294967296;};};
// a filled 32 × 28 picture of four materials (quadrants) with two small «eyes» in the upper left one
const eye=(x,y)=>(x>=5&&x<=6||x>=10&&x<=11)&&y>=5&&y<=6;
const TOY={id:'WELLTOY',title:'well toy',rows:Array.from({length:28},(_,y)=>Array.from({length:32},(_,x)=>eye(x,y)?'C':x<16?(y<14?'G':'B'):(y<14?'R':'Y')).join(''))};
const N0=L.measure(TOY).N,CL=['Normal','Hard','Super Hard'];
const on=(at,ov)=>{const b=L.boardOf(TOY,ov);return LV.withObjects(b,{wells:LV.wellsOf(b,at)});};
const place=o=>LV.placeWells(TOY,null,{r:rnd(7),...o});
const levelOf=b=>{const v={};for(const c of b.rowsBottomFirst.join(''))if(L.CODES.includes(c))v[c]=(v[c]||0)+1;for(const o of b.wells||[])v[o.material]+=o.count;const ps=[];for(const [c,n] of Object.entries(v))for(let i=0;i<4;i++)ps.push({color:c,count:Math.floor(n/4)+(i<n%4?1:0)});const pods=ps.filter(p=>p.count);
 return {id:1,w:b.w,h:b.h,rowsBottomFirst:b.rowsBottomFirst,entries:b.entries,capacity:5,pods,tray:[0,1,2].map(c=>pods.map((_,i)=>i).filter(i=>i%3===c)),...LV.objectsOf(b)};};
const o1=place({n:1,cls:'Normal'});

test('the calendar and the doses: well supported, introductions 351/353, numbers and deliveries by class and role',()=>{
 assert.ok(L.SUPPORTED.has('well'));assert.equal(L.slotOf(351).intro,'well');assert.equal(L.slotOf(353).intro,'well');assert.equal(L.slotOf(352).allowed.includes('well'),false);assert.equal(L.slotOf(354).allowed.includes('well'),true);
 assert.deepEqual(CL.map(c=>LV.doses('well',c,24,false).well),[[1,1],[1,2],[1,2]]);assert.deepEqual(CL.map(c=>LV.doses('links+well',c,24,false).well),[[1,1],[1,1],[1,1]],'additional: one');
 assert.deepEqual(LV.doses('well','Super Hard',12,false).well,[1,1],'a small queue: one');assert.deepEqual(LV.doses('well','Normal',24,true).well,[1,1],'an introduction: one');
 // D as a share of N: 5–10 / 10–20 / 15–25 %, whole fives inside the range; an additional one and an introduction the lowest
 assert.deepEqual(LV.wellTotals('Normal',400),[20,25,30,35,40]);assert.deepEqual(LV.wellTotals('Hard',400),[40,45,50,55,60,65,70,75,80]);assert.deepEqual([LV.wellTotals('Super Hard',400)[0],LV.wellTotals('Super Hard',400).at(-1)],[60,100]);
 assert.deepEqual(LV.wellTotals('Hard',400,{role:'add'}),[20]);assert.deepEqual(LV.wellTotals('Normal',417,{intro:true}),[25],'the first five at 5 % N or more');
 assert.deepEqual(LV.wellTotals('Normal',60),[5],'never under five');assert.equal(LV.wellTotals('Hard',400,{half:true}).at(-1),60,'three types: the lower half');
 assert.equal(LV.wellHalf(['well','links','hidden']),true);assert.equal(LV.wellHalf(['links','well','hidden']),false);assert.equal(LV.wellHalf(['well','links']),false);});

test('placeWells: a nearly square place of one flat colour, enclosed, off the small features and the start, its cells taken out of the picture',()=>{
 for(const cls of CL)for(const seed of [1,2,3]){const w=place({n:1,cls,r:rnd(seed)});assert.ok(w,cls);const [a]=w.at,rows=TOY.rows;
  assert.ok(a.w>=LV.WELL.side[0]&&a.w<=LV.WELL.side[1]&&a.h>=LV.WELL.side[0]&&a.h<=a.w&&a.w-a.h<=1,`${a.w} × ${a.h}`);
  const cells=[];for(let y=a.y;y<a.y+a.h;y++)for(let x=a.x;x<a.x+a.w;x++)cells.push([x,y]);
  const cols=cells.map(([x,y])=>rows[y][x]),top=Math.max(...Object.values(Object.groupBy(cols,c=>c)).map(g=>g.length));assert.ok(top>=LV.WELL.flat*cells.length);
  assert.ok(cells.every(([x,y])=>!eye(x,y)),'the eyes stay');
  // the level's overlay takes exactly these cells out, and they are the engine's empty cells
  assert.deepEqual(new Set(w.overlay.keys.map(String)),new Set(cells.map(String)));
  const b=on(w.at,w.overlay),g=b.rowsBottomFirst.join('');assert.equal(b.wells[0].cells.length,a.w*a.h);assert.ok(b.wells[0].cells.every(i=>g[i]==='.'));
  assert.notEqual(a.material,cols[0],'its water reads against the colour it stands in');assert.ok(g.includes(a.material));
  assert.ok(LV.wellTotals(cls,N0-cells.length).includes(a.count));
  const lv={...levelOf(b),recipe:'well'};assert.deepEqual(R.validate(lv),[]);assert.deepEqual(LV.wellErrors(lv,cls),[]);
  const s=R.create(lv,5);assert.ok(!R.reach(s).targets.some(t=>R.wellAt(s,t)>=0),'not reached at the start');}
 // two wells: apart, two materials, the deliveries in even fives
 const two=place({n:2,cls:'Super Hard',r:rnd(4)});assert.ok(two);const [p,q]=two.at;assert.notEqual(p.material,q.material);assert.ok(Math.abs(p.count-q.count)<=5&&p.count%5===0&&q.count%5===0);
 assert.ok(p.x+p.w+2<=q.x||q.x+q.w+2<=p.x||p.y+p.h+2<=q.y||q.y+q.h+2<=p.y);assert.deepEqual(R.validate(levelOf(on(two.at,two.overlay))),[]);
 // off the cells something else took; the same for the same r; none on a picture without a flat enclosed place
 const again=place({n:1,cls:'Normal',avoid:[[o1.at[0].x+2,o1.at[0].y+2]]}),s=new Set(LV.wellSpots(again.at).map(String));assert.ok(!s.has(String([o1.at[0].x+2,o1.at[0].y+2])));
 assert.deepEqual(place({n:1,cls:'Normal'}),o1);
 assert.equal(LV.placeWells({id:'S',title:'s',rows:Array(20).fill('GRBYGRBYGRBYGRBYGRBY')},null,{r:rnd(1)}),null,'stripes: no flat place');
 assert.equal(LV.placeWells({id:'S',title:'s',rows:['GGGG','GGGG','GGGG']},null,{r:rnd(1)}),null);});

test('W = N + D: the pods carry the deliveries, and the counters of shutters, buds and the repair count them',()=>{
 const [a]=o1.at,b=on(o1.at,o1.overlay),m=L.measure(L.overlaid(TOY,o1.overlay)),k=LV.withWork(m,b.wells);
 assert.equal(k.N,N0-a.w*a.h);assert.equal(k.D,a.count);assert.equal(k.W,k.N+a.count);assert.equal(k.volumes[a.material],m.volumes[a.material]+a.count);assert.equal(LV.withWork(m,null),m,'no wells: the same measure');
 const sp=LV.splitPods(k.volumes,k.W,null);assert.ok(sp.pods,sp.error);assert.equal(sp.pods.reduce((n,p)=>n+p.count,0),k.W);assert.deepEqual(LV.checkPods(sp.pods,k.volumes),[]);
 const lv=levelOf(b);assert.equal(LV.cellsOf(lv),k.N);assert.equal(LV.workOf(lv),k.W);assert.equal(LV.workOf(lv,a.material),k.volumes[a.material]);
 // a repair and a shutter over the well's material: their ranges are shares of its cells and deliveries together
 const W=k.volumes[a.material],rc=LV.repairCounts('Normal',W);assert.deepEqual(LV.repairCountErrors({...lv,repair:{material:a.material,count:rc[0]}},'Normal'),[]);
 const sh=LV.placeShutters(b,{n:1,cls:'Normal',role:'lead',r:rnd(3)});assert.ok(sh);assert.deepEqual(LV.shutterCountErrors({...lv,shutters:LV.shuttersOf(sh)},'Normal'),[]);assert.ok(!sh[0].cells.some(i=>b.wells[0].cells.includes(i)));
 const bs=LV.withObjects(b,{shutters:LV.shuttersOf(sh)}),bd=LV.placeBuds(bs,{n:1,cls:'Normal',role:'add',r:rnd(3)});assert.ok(bd);assert.ok(LV.budCounts('Normal',k.W).includes(bd[0].count));assert.ok(!bd[0].cells.some(i=>b.wells[0].cells.includes(i)));
 assert.deepEqual(R.validate({...lv,shutters:LV.shuttersOf(sh),buds:LV.budsOf(bd)}),[]);
 // no key hole in the well's area
 assert.ok(!LV.keyHoles(b).flat(3).some(i=>b.wells[0].cells.includes(i)));});

test('the doses are checked: the recipe and the wells agree, whole fives, the total in the range of the role',()=>{
 const b=on(o1.at,o1.overlay),lv=levelOf(b),w=lv.wells[0],to=c=>({...lv,wells:[{...w,count:c}]}),ok=LV.wellTotals('Normal',LV.cellsOf(lv));
 assert.deepEqual(LV.wellErrors(to(ok[0]),'Normal'),[]);assert.match(LV.wellErrors(to(ok[0]+1),'Normal')[0],/кратно 5/);assert.match(LV.wellErrors(to(ok.at(-1)+5),'Normal')[0],/доставок/);
 assert.match(LV.wellErrors(to(ok[1]),'Normal','add')[0],/дополнительной/);assert.match(LV.wellErrors(to(ok[1]),'Normal','lead',{intro:true})[0],/знакомства/);assert.match(LV.wellErrors({...lv,wells:[{...w,material:'Z',count:ok[0]}]},'Normal')[0],/палитре/);
 assert.match(LV.dosesOk({...lv,recipe:'none'},'Normal'),/колодцы/);assert.match(LV.dosesOk({...lv,wells:undefined,recipe:'well'},'Normal'),/колодцы/);});

test('candidate, solution and export: the level carries the well, the saved solution fills it, round-level.v1 reads back',async()=>{
 const b=on(o1.at,o1.overlay),k=LV.withWork(L.measure(L.overlaid(TOY,o1.overlay)),b.wells),base=LV.splitPods(k.volumes,k.W,null).pods;
 const c=LV.candidate(TOY,b,base,4,'well','Normal',3,true,null,{});assert.ok(c.level,c.error);assert.deepEqual(c.level.wells,b.wells);assert.deepEqual(R.validate(c.level),[]);
 assert.match(LV.candidate(TOY,b,base,4,'links','Normal',3,false).error,/колодец/);assert.match(LV.candidate(TOY,L.boardOf(TOY),base,4,'well','Normal',3,false).error,/колодец/);
 const sol=await M.solve(c.level);assert.equal(sol.win,true);const wk=await M.wellCheck(c.level,sol.route);assert.ok(wk.ok,wk.problems.join());const [x]=wk.wells;
 assert.ok(x.reachedAtW>0&&x.atW>=x.reachedAtW&&x.atW<=1);assert.equal(x.opens,0,'the picture stays reachable round it');assert.equal(x.cells,b.wells[0].cells.length);
 assert.match((await M.wellCheck(c.level,[])).problems[0],/не заполнен/);assert.equal(await M.wellCheck({...c.level,wells:undefined},sol.route),null);
 const L1={level:351,cls:'Normal',intro:'well',picture:'P9999',recipe:'well',definition:{...c.level,overlay:o1.overlay}},lv=X.levelV1(L1,C.fingerprints());lv.picture.version=1;
 assert.deepEqual(lv.board.wells,b.wells.map(o=>({cells:o.cells,code:o.material,count:o.count})));assert.deepEqual(lv.mechanics,['well']);assert.deepEqual(lv.introduction,{mechanic:'well',second:false});assert.deepEqual(new Set(lv.board.overlay.keys.map(String)),new Set(LV.wellSpots(o1.at).map(String)));
 assert.deepEqual(validate('round-level',lv),[]);const bad=f=>{const y=structuredClone(lv);f(y);return validate('round-level',y);};
 assert.ok(bad(y=>y.board.wells[0].count=0).length);assert.ok(bad(y=>delete y.board.wells[0].code).length);assert.ok(bad(y=>y.board.wells=[]).length);
 const el=C.engineLevel(lv);assert.deepEqual(el.wells,c.level.wells);assert.deepEqual(R.validate(el),[]);
 // the conformance lines: the delivery's clear on the well's edge, the number left, at zero the opening, all at one time
 const tr=await C.solutionTrace(lv,sol.route),lines=tr.windows.flatMap(w=>w.lines),fills=lines.filter(l=>/ wellFill well=0 left=\d+$/.test(l));
 assert.equal(fills.length,b.wells[0].count);assert.deepEqual(fills.map(l=>+l.split('left=')[1]),Array.from({length:fills.length},(_,i)=>fills.length-1-i));
 const i=lines.findIndex(l=>/ wellOpen well=0$/.test(l));assert.match(lines[i-1],/ wellFill well=0 left=0$/);assert.match(lines[i-2],/ clear id=/);assert.equal(new Set([i,i-1,i-2].map(j=>lines[j].split(' ')[0])).size,1);
 assert.equal(C.lineOf({type:'wellFill',well:1,left:3,at:2.5},0),'2500 wellFill well=1 left=3');});

test('the wave plan gives a well position only a picture that can take one',()=>{
 const p={id:'P1',N:900,colours:6,P:24,hidden:4,fits:new Set([354]),holes:0,weak:false},q={level:354,cls:'Normal',intro:false,recipe:'well',well:true};
 assert.equal(V.eligible({...p,well:true},q),true);assert.equal(V.eligible({...p,well:false},q),false);assert.equal(V.eligible({...p,well:false},{...q,recipe:'links',well:false}),true);});
