// node --test tools/rounds/test/ — the builder places Bloom's closed bud (17 §7, §8, §9, the owner, 2026-12-24; README «Bud»,
// «Bud in the builder»): the doses by class and role, the bud's rectangle and its counter of all the work, the combined
// closed area with shutters, the counter fitted again after accents, the candidate carrying it, the saved solution's check
// and the export in round-level.v1 (the schema, the engine's level read back, the conformance line).
import test from 'node:test';
import assert from 'node:assert/strict';
process.argv.splice(2,0,'noop');const LV=await import('../levels.mjs');process.argv.splice(2,1);
const L=await import('../lib.mjs');const M=await import('../measure.mjs');const X=await import('../export.mjs');const C=await import('../conformance.mjs');const {validate}=await import('../schema.mjs');
const {engine}=await import('../engine.mjs');const {R,T}=await engine();
const rnd=s=>{s=s>>>0||1;return()=>{s^=s<<13;s^=s>>>17;s^=s<<5;return(s>>>0)/4294967296;};};
// a filled 24 × 22 picture of four materials (quadrants) with a cream block of 20 cells at its left: a bud over the block
// holds the whole cream material (the owner's example of 17 §8: «кремовый материал почти целиком под бутоном»)
const TOY={id:'BUDTOY',title:'bud toy',rows:Array.from({length:22},(_,y)=>Array.from({length:24},(_,x)=>x>=4&&x<=7&&y>=7&&y<=11?'C':x<12?(y<11?'G':'B'):(y<11?'R':'Y')).join(''))};
const pods=b=>{const v={};for(const c of b.rowsBottomFirst.join(''))if(L.CODES.includes(c))v[c]=(v[c]||0)+1;const ps=[];for(const [c,n] of Object.entries(v)){const a=Math.ceil(n/2);ps.push({color:c,count:a},{color:c,count:n-a});}return ps;};
const levelOf=(b,ps=pods(b))=>({id:1,w:b.w,h:b.h,rowsBottomFirst:b.rowsBottomFirst,entries:b.entries,capacity:5,pods:ps,tray:[ps.map((_,i)=>i).filter(i=>i%2===0),ps.map((_,i)=>i).filter(i=>i%2===1)],...LV.objectsOf(b)});
const N=b=>[...b.rowsBottomFirst.join('')].filter(c=>L.CODES.includes(c)).length;
const isRect=(cells,w)=>{const xs=cells.map(c=>c%w),ys=cells.map(c=>Math.floor(c/w));return (Math.max(...xs)-Math.min(...xs)+1)*(Math.max(...ys)-Math.min(...ys)+1)===cells.length;};

test('the calendar and the doses: bud supported, introductions 251/253, numbers by class and role, counters of all the work',()=>{
 assert.ok(L.SUPPORTED.has('bud'));assert.equal(L.slotOf(251).intro,'bud');assert.equal(L.slotOf(253).intro,'bud');assert.equal(L.slotOf(252).allowed.includes('bud'),false);assert.equal(L.slotOf(254).allowed.includes('bud'),true);
 assert.deepEqual(LV.doses('bud','Normal',24,false).bud,[1,1]);assert.deepEqual(LV.doses('bud','Hard',24,false).bud,[1,2]);assert.deepEqual(LV.doses('bud','Super Hard',24,false).bud,[2,3]);
 assert.deepEqual(LV.doses('links+bud','Super Hard',24,false).bud,[1,1],'additional: one');assert.deepEqual(LV.doses('bud','Normal',24,true).bud,[1,1],'introduction');
 assert.deepEqual(LV.doses('bud','Super Hard',12,false).bud,[1,1],'a small queue: one');
 assert.deepEqual(LV.doseShares('links+bud','Hard').find(x=>x.m==='bud'),{m:'bud',role:'add',count:[1,1]});assert.deepEqual(LV.doseShares('bud','Super Hard'),[{m:'bud',role:'lead',count:[2,3]}]);
 // counters: multiples of 5 in the class range of ALL the work W, at least 10; the special recipes of 17 §7 10–20 %
 assert.deepEqual(LV.budCounts('Normal',100),[20,25,30,35]);assert.deepEqual(LV.budCounts('Hard',100),[30,35,40,45,50]);assert.deepEqual(LV.budCounts('Super Hard',100),[40,45,50,55,60]);
 assert.deepEqual(LV.budCounts('Normal',40),[10]);assert.deepEqual(LV.budCounts('Normal',100,{special:true}),[10,15,20]);
 assert.equal(LV.budSpecial(['canal','links','shutters','bud']),true);assert.equal(LV.budSpecial(['links','bud']),false);});

test('placeBuds: a full rectangle of colour cells off the start front, nothing closed off, its counter of all the work by class and role',()=>{
 const b=L.boardOf(TOY),g=b.rowsBottomFirst.join(''),n=N(b);
 for(const [cls,role,intro] of [['Normal','lead',true],['Normal','lead',false],['Hard','lead',false],['Super Hard','lead',false],['Hard','add',false],['Super Hard','add',false]]){
  const bd=LV.placeBuds(b,{n:1,cls,role,intro,r:rnd(7)});assert.ok(bd,`${cls} ${role} ${intro}`);const [x]=bd,[,,w,h]=x.rect;
  assert.equal(x.cells.length,w*h);assert.ok(isRect(x.cells,b.w));assert.ok(w>=3&&h>=3&&Math.max(w,h)<=2*Math.min(w,h));assert.ok(x.cells.every(i=>L.CODES.includes(g[i])&&!b.entries.includes(i)));
  const ok=LV.budCounts(intro?'Normal':cls,n);assert.ok(ok.includes(x.count),`${x.count} of ${n}`);if(intro||role==='add')assert.equal(x.count,ok[0],'the class\'s lower bound');
  assert.ok(x.count<=LV.BUD.outMax*(n-x.cells.length),'enough work outside');
  // the area of the dose: the lead's range, an additional one 2–5 %, an introduction Normal's minimum (rounded to a whole shape)
  const [lo,hi]=LV.BUD.area[intro?'lead':role][['Normal','Hard','Super Hard'].indexOf(intro?'Normal':cls)];assert.ok(x.cells.length>=Math.floor(lo*n)&&x.cells.length<=Math.ceil(hi*n),`area ${x.cells.length} of ${n}`);
  assert.ok(x.held&&x.held.share>0,'what it holds is recorded');
  const lv=levelOf(LV.withObjects(b,{buds:LV.budsOf(bd)}));assert.deepEqual(R.validate(lv),[]);
  // (the toy's queue has 10 pods, a small queue: one bud in any class, 17 §7; an introduction and an additional one the lowest)
  // (recipe 'bud' alone makes it the lead: an additional one's area, 2–5 % N, is checked in its own role)
  if(role==='lead')assert.equal(LV.dosesOk({...lv,recipe:'bud'},intro?'Normal':cls),null);
  assert.deepEqual(LV.budAreaErrors(lv,intro?'Normal':cls,role,{intro}),[]);
  if(role==='add')assert.deepEqual(LV.budCountErrors(lv,cls,'add'),[]);}
 // a bud prefers a rectangle holding much of one material: here the cream block
 const held=LV.placeBuds(b,{n:1,cls:'Normal',role:'lead',r:rnd(3)})[0].held;assert.ok(held.share>=.5,JSON.stringify(held));
 // two buds keep apart, each with its own counter; the avoid cells are never covered
 const two=LV.placeBuds(b,{n:2,cls:'Super Hard',role:'lead',r:rnd(9)});assert.ok(two);const [p,q]=two.map(x=>x.rect);
 assert.ok(p[0]+p[2]+2<=q[0]||q[0]+q[2]+2<=p[0]||p[1]+p[3]+2<=q[1]||q[1]+q[3]+2<=p[1]);
 assert.deepEqual(R.validate(levelOf(LV.withObjects(b,{buds:LV.budsOf(two)}))),[]);
 const first=LV.placeBuds(b,{n:1,cls:'Normal',r:rnd(7)})[0],moved=LV.placeBuds(b,{n:1,cls:'Normal',r:rnd(7),avoid:first.cells});assert.ok(!moved||!moved[0].cells.some(i=>first.cells.includes(i)));
 assert.deepEqual(LV.placeBuds(b,{n:1,cls:'Normal',r:rnd(7)}),LV.placeBuds(b,{n:1,cls:'Normal',r:rnd(7)}),'deterministic by r');
 // the hero's face (levels.mjs build --face): the picture's cells in it, both corners in, y from the top; the job's bud stays off them
 assert.deepEqual(LV.faceCells('3,4,4,5'),[[3,4],[4,4],[3,5],[4,5]]);assert.deepEqual(LV.faceCells(null),[]);assert.equal(LV.faceCells('0,0,1,0;5,5,5,5').length,3);assert.throws(()=>LV.faceCells('4,4,3,5'),/--face/);
 const at=LV.faceCells(`${first.rect[0]-2},${b.h-first.rect[1]-first.rect[3]-2},${first.rect[0]+first.rect[2]-3},${b.h-first.rect[1]-3}`).map(([x,y])=>(b.h-1-(y+2))*b.w+x+2);assert.deepEqual(at.sort((u,v)=>u-v),first.cells,'the picture cells of a rect are its board cells');
 // a counter out of its class's range, or above the lowest in the additional role, is a dose error
 const lv=levelOf(LV.withObjects(b,{buds:[{...LV.budsOf([first])[0],count:first.count+1}]}));assert.match(LV.dosesOk({...lv,recipe:'bud'},'Normal'),/счётчик/);
 const lv2=levelOf(LV.withObjects(b,{buds:[{...LV.budsOf([first])[0],count:LV.budCounts('Normal',n)[1]}]}));assert.equal(LV.dosesOk({...lv2,recipe:'bud'},'Normal'),null);assert.match(LV.budCountErrors(lv2,'Normal','add')[0],/наименьший/);
 // the recipe and the buds agree
 assert.match(LV.dosesOk({...levelOf(b),recipe:'bud'},'Normal'),/бутон/);assert.match(LV.dosesOk({...lv2,recipe:'none'},'Normal'),/бутон/);
 // a picture without depth has no bud
 assert.equal(LV.placeBuds(L.boardOf({id:'S',title:'s',rows:['GGGG','GGGG','GGGG']}),{n:1,r:rnd(1)}),null);});

test('buds beside shutters: never over them, apart from them, the combined closed area at most 15 / 20 / 25 % N, the shutters\' counters kept',()=>{
 const b0=L.boardOf(TOY),n=N(b0),g=b0.rowsBottomFirst.join('');
 for(const [cls,ci] of [['Normal',0],['Hard',1],['Super Hard',2]]){
  const sh=LV.placeShutters(b0,{n:1,cls,role:'lead',r:rnd(11)});assert.ok(sh,cls);const b=LV.withObjects(b0,{shutters:LV.shuttersOf(sh)});
  const bd=LV.placeBuds(b,{n:1,cls,role:'add',r:rnd(13)});assert.ok(bd,cls);const under=new Set(sh[0].cells);
  assert.ok(!bd[0].cells.some(i=>under.has(i)),'never under a shutter');const [p,q]=[sh[0].rect,bd[0].rect];
  assert.ok(p[0]+p[2]+2<=q[0]||q[0]+q[2]+2<=p[0]||p[1]+p[3]+2<=q[1]||q[1]+q[3]+2<=p[1],'apart');
  assert.ok((sh[0].cells.length+bd[0].cells.length)/n<=LV.CLOSED_MAX[ci]+1e-9,'combined area');
  const W=[...g].filter(c=>c===sh[0].material).length,out=W-[...sh[0].cells,...bd[0].cells].filter(i=>g[i]===sh[0].material).length;assert.ok(sh[0].count<=LV.SHUTTER.outMax*out,'the shutter keeps enough of its material outside');
  const lv=levelOf(LV.withObjects(b,{buds:LV.budsOf(bd)}));assert.deepEqual(R.validate(lv),[]);assert.equal(LV.closedAreaError(lv,cls),null);}
 // a combination over the cap is a dose error (two big rectangles by hand)
 const rect=(x0,y0,w,h)=>{const c=[];for(let y=y0;y<y0+h;y++)for(let x=x0;x<x0+w;x++)c.push(y*b0.w+x);return c;};
 const big={...levelOf(b0),shutters:[{cells:rect(2,4,8,6),material:'G',count:10}],buds:[{cells:rect(14,4,8,6),count:10}]};
 assert.match(LV.closedAreaError(big,'Normal'),/вместе/);assert.equal(LV.closedAreaError(big,'Super Hard'),null,`${(96/n).toFixed(3)} of N`);
 assert.equal(LV.closedAreaError({...big,shutters:undefined},'Normal'),null,'buds alone: their own dose');
 // the cap leaves no room: no bud
 const huge={...b0,shutters:[{cells:rect(2,2,8,8),material:'G',count:10},{cells:rect(14,2,8,8),material:'R',count:10},{cells:rect(2,13,8,7),material:'B',count:10}]};assert.equal(LV.placeBuds(huge,{n:1,cls:'Normal',r:rnd(1)}),null);});

test('refitBuds: the counter kept on an accent\'s board, fitted again for another class, none when too little work stays outside',()=>{
 const b=L.boardOf(TOY),bd=LV.placeBuds(b,{n:1,cls:'Normal',r:rnd(7)}),n=N(b),g=b.rowsBottomFirst.join('');
 // an accent recolours cells outside the bud: every colour cell stays, so the counter stays
 const rc=[];for(let i=0;i<g.length&&rc.length<6;i++)if(g[i]==='G'&&!bd[0].cells.includes(i)){const x=i%b.w-2,y=b.h-1-Math.floor(i/b.w)-2;rc.push([x,y,'W']);}
 const fit=LV.refitBuds(L.boardOf(TOY,null,rc),LV.budsOf(bd),'Normal');assert.deepEqual(fit,LV.budsOf(bd));
 // another class: the nearest counter of its range
 const hard=LV.refitBuds(b,LV.budsOf(bd),'Hard');assert.ok(LV.budCounts('Hard',n).includes(hard[0].count));assert.deepEqual(hard[0].cells,bd[0].cells);
 // a counter below the class's range comes up to its nearest value
 assert.equal(LV.refitBuds(b,[{cells:bd[0].cells,count:10}],'Super Hard')[0].count,LV.budCounts('Super Hard',n)[0]);
 // a bud over nearly all the work: no counter of the class is at most outMax of the work outside
 const all=[];for(let i=0;i<g.length;i++)if(L.CODES.includes(g[i]))all.push(i);assert.equal(LV.refitBuds(b,[{cells:all.slice(0,Math.floor(n*.6)),count:10}],'Super Hard'),null);});

test('candidate: the board\'s buds go into the level; the recipe must match them; hidden cells keep off the buds; the export carries them',async()=>{
 const b0=L.boardOf(TOY),bd=LV.placeBuds(b0,{n:1,cls:'Normal',r:rnd(5)}),b=LV.withObjects(b0,{buds:LV.budsOf(bd)});
 const m=L.measure(TOY),base=LV.splitPods(m.volumes,m.N,null).pods;
 const c=LV.candidate(TOY,b,base,3,'bud','Normal',3,true,null,{});assert.ok(c.level,c.error);assert.deepEqual(c.level.buds,b.buds);assert.deepEqual(R.validate(c.level),[]);
 assert.match(LV.candidate(TOY,b,base,3,'links','Normal',3,false).error,/бутон/);assert.match(LV.candidate(TOY,b0,base,3,'bud','Normal',3,false).error,/бутон/);
 for(const seed of [4,5,6]){const hc=LV.candidate(TOY,b,base,3,'bud+cells','Hard',seed,false);if(hc.level&&hc.level.hiddenCells)assert.ok(!hc.level.hiddenCells.some(i=>bd[0].cells.includes(i)));}
 // the saved solution opens the bud before 80 % W; an empty route never does
 const sol=await M.solve(c.level);assert.equal(sol.win,true);const bk=await M.budCheck(c.level,sol.route);
 assert.equal(bk.buds.length,1);assert.ok(bk.buds[0].atW>0&&bk.buds[0].atW<.8,`${bk.buds[0].atW}`);assert.ok(bk.ok);
 assert.ok(Math.abs(bk.buds[0].atW-bd[0].count/m.N)<.05,'it opens when that much work is done');assert.ok(bk.notes.some(x=>/под ним/.test(x)),'what it holds is noted');
 assert.match((await M.budCheck(c.level,[])).problems[0],/не раскрылся/);assert.equal(await M.budCheck({...c.level,buds:undefined},sol.route),null);
 // the export: round-level.v1 with board.buds, the mechanic and the introduction; the schema; the engine's level read back
 const L1={level:251,cls:'Normal',intro:'bud',picture:'P9999',recipe:'bud',definition:c.level};
 const lv=X.levelV1(L1,C.fingerprints());lv.picture.version=1;assert.deepEqual(lv.board.buds,LV.budsOf(bd));assert.deepEqual(lv.mechanics,['bud']);assert.deepEqual(lv.introduction,{mechanic:'bud',second:false});
 assert.deepEqual(validate('round-level',lv),[]);
 const bad=f=>{const x=structuredClone(lv);f(x);return validate('round-level',x);};
 assert.ok(bad(x=>x.board.buds[0].count=0).length);assert.ok(bad(x=>x.board.buds[0].code='C').length);assert.ok(bad(x=>x.board.buds=[]).length);assert.ok(bad(x=>x.mechanics.push('flower')).length);
 const el=C.engineLevel(lv);assert.deepEqual(el.buds,c.level.buds);assert.deepEqual(R.validate(el),[]);
 // the conformance line of an opening, after the clear that reached its count
 const tr=await C.solutionTrace(lv,sol.route),lines=tr.windows.flatMap(w=>w.lines),k=lines.findIndex(l=>/ budOpen bud=0$/.test(l));
 assert.ok(k>0,'a budOpen line');assert.match(lines[k-1],/ clear id=/);assert.equal(lines[k].split(' ')[0],lines[k-1].split(' ')[0],'at the clear\'s time');
 assert.equal(C.lineOf({type:'budOpen',bud:1,at:2.5},0),'2500 budOpen bud=1');});

test('the area dose holds on a big board: one Hard bud or two take 5–12 % N, a big one with sides up to 12; the area is checked',()=>{
 // a 40 × 36 picture (N = 1440): Hard's 5 % is 72 cells, over 8 × 8
 const big={id:'BIG',title:'big',rows:Array.from({length:36},(_,y)=>Array.from({length:40},(_,x)=>x<20?(y<18?'G':'B'):(y<18?'R':'Y')).join(''))};
 const b=L.boardOf(big),n=N(b);assert.equal(n,1440);
 const one=LV.placeBuds(b,{n:1,cls:'Hard',role:'lead',r:rnd(5)});assert.ok(one&&one[0].cells.length>=.05*n&&one[0].cells.length<=.12*n);assert.ok(Math.max(one[0].rect[2],one[0].rect[3])<=12);
 const two=LV.placeBuds(b,{n:2,cls:'Hard',role:'lead',r:rnd(5)});assert.ok(two);const A=two.reduce((k,x)=>k+x.cells.length,0);assert.ok(A>=.05*n&&A<=.12*n,`${A} of ${n}`);
 // the check: a lone 8 × 8 Hard bud is under the dose, the two above are in it; an additional one 2–5 %, an introduction Normal's minimum
 const rect=(x0,y0,w,h)=>{const c=[];for(let y=y0;y<y0+h;y++)for(let x=x0;x<x0+w;x++)c.push(y*b.w+x);return c;};
 const lv={...levelOf(b),buds:[{cells:rect(6,6,8,8),count:LV.budCounts('Hard',n)[0]}]};
 assert.match(LV.budAreaErrors(lv,'Hard','lead')[0],/площадь 64/);assert.match(LV.dosesOk({...lv,recipe:'bud'},'Hard'),/площадь/);
 assert.deepEqual(LV.budAreaErrors({...levelOf(b),buds:LV.budsOf(two)},'Hard','lead'),[]);
 assert.deepEqual(LV.budAreaErrors({...lv,buds:[{cells:rect(6,6,6,8),count:10}]},'Hard','add'),[],'48 = 3.3 % N, an additional one');
 {const t=L.boardOf(TOY),r6=[];for(let y=4;y<10;y++)for(let x=16;x<22;x++)r6.push(y*t.w+x);assert.match(LV.budAreaErrors({...levelOf(t),buds:[{cells:r6,count:10}]},'Hard','add')[0],/дополнительной/,'36 = 6.8 % of the toy\'s N');}
 assert.deepEqual(LV.budAreaErrors({...lv,buds:[{cells:rect(6,6,6,8),count:10}]},'Normal','lead',{intro:true}),[],'48 = 3.3 % N, an introduction at the minimum (43.2) rounded to a shape');
 assert.match(LV.budAreaErrors({...lv,buds:[{cells:rect(6,6,8,8),count:10}]},'Normal','lead',{intro:true})[0],/знакомства/);
 // a small board (N = 144): 2–5 % N is 2.9–7.2 cells, under the smallest shape, so the 3 × 3 one stands in; 3 × 4 does not
 const t=L.boardOf({id:'SM',title:'sm',rows:Array.from({length:12},(_,y)=>Array.from({length:12},(_,x)=>x<6?'G':'B').join(''))}),tn=N(t),rt=(x0,y0,w,h)=>{const c=[];for(let y=y0;y<y0+h;y++)for(let x=x0;x<x0+w;x++)c.push(y*t.w+x);return c;};
 assert.equal(tn,144);assert.deepEqual(LV.budAreaErrors({...levelOf(t),buds:[{cells:rt(5,5,3,3),count:10}]},'Normal','add'),[]);assert.equal(LV.budAreaErrors({...levelOf(t),buds:[{cells:rt(5,5,3,4),count:10}]},'Normal','add').length,1);});

test('three pod types: the leading bud takes the lower half of its area and counter (17 §7), the others their minimum',()=>{
 const b=L.boardOf(TOY),n=N(b),g=b.rowsBottomFirst.join('');
 assert.equal(LV.budHalf(['bud','links','hidden']),true);assert.equal(LV.budHalf(['bud','links']),false);assert.equal(LV.budHalf(['links','bud','hidden']),false);assert.equal(LV.budHalf(['bridge','bud','links']),false,'a bridge does not count');
 assert.deepEqual(LV.budCounts('Hard',100,{half:true}),[30,35,40]);assert.deepEqual(LV.budCounts('Super Hard',100,{half:true}),[40,45,50]);
 assert.ok(Math.abs(LV.budDose('Hard',{half:true}).area[1]-.085)<1e-12);assert.deepEqual(LV.budDose('Hard',{role:'add',half:true}).area,[.02,.05],'an additional one unchanged');
 // the reviewers' level: Hard bud+links+hidden with its counter at the top of 30–50 % W
 const v={};for(const c of g)if(L.CODES.includes(c))v[c]=(v[c]||0)+1;const ps=[];for(const [c,k] of Object.entries(v))for(let j=0;j<5;j++)ps.push({color:c,count:Math.floor(k/5)+(j<k%5?1:0)});
 ps[0].group=1;ps[1].group=1;ps[6].group=2;ps[7].group=2;ps[10].mystery='depth';ps[11].mystery='depth';
 const rect=(x0,y0,w,h)=>{const c=[];for(let y=y0;y<y0+h;y++)for(let x=x0;x<x0+w;x++)c.push(y*b.w+x);return c;};
 const lv={id:1,w:b.w,h:b.h,rowsBottomFirst:b.rowsBottomFirst,entries:b.entries,capacity:5,pods:ps,tray:[[...ps.keys()]],recipe:'bud+links+hidden',buds:[{cells:rect(5,5,6,6),count:LV.budCounts('Hard',n).at(-1)}]};
 assert.match(LV.dosesOk(lv,'Hard'),/счётчик/);assert.equal(LV.dosesOk({...lv,buds:[{...lv.buds[0],count:LV.budCounts('Hard',n,{half:true}).at(-1)}]},'Hard'),null);
 assert.equal(LV.dosesOk({...lv,recipe:'bud+links',pods:ps.map(p=>({...p,mystery:undefined}))},'Hard'),null,'two types: the full range');
 // and the builder keeps to it
 for(const s of [1,2,3,4,5]){const bd=LV.placeBuds(b,{n:1,cls:'Hard',role:'lead',half:true,r:rnd(s)});assert.ok(bd);
  assert.ok(LV.budCounts('Hard',n,{half:true}).includes(bd[0].count),`${bd[0].count}`);assert.ok(bd[0].cells.length<=Math.max(.085*n,9),`${bd[0].cells.length}`);}});

test('the special recipes of 17 §7: the bud on 2–4 % N (2–3 % beside shutters, both at most 6 % N), its counter 10–20 % W',()=>{
 const b=L.boardOf(TOY),n=N(b);
 for(const s of [1,2,3]){const bd=LV.placeBuds(b,{n:1,cls:'Hard',role:'add',special:true,r:rnd(s)});assert.ok(bd);const a=bd[0].cells.length;assert.ok(a>=.02*n&&a<=Math.max(.04*n,9),`${a} of ${n}`);
  assert.deepEqual(LV.budAreaErrors({...levelOf(LV.withObjects(b,{buds:LV.budsOf(bd)}))},'Hard','add',{special:true}),[]);}
 const rect=(x0,y0,w,h)=>{const c=[];for(let y=y0;y<y0+h;y++)for(let x=x0;x<x0+w;x++)c.push(y*b.w+x);return c;};
 const two={...levelOf(b),shutters:[{cells:rect(15,15,4,4),material:'R',count:10}],buds:[{cells:rect(15,4,4,5),count:10}]};
 assert.equal(LV.closedAreaError(two,'Hard'),null);assert.match(LV.closedAreaError(two,'Hard',{special:true}),/вместе/,`${36/n} of N`);});

test('refitBuds at a dose place; refitShutters keeps each shutter\'s counter to its material outside the buds too',()=>{
 const b=L.boardOf(TOY),n=N(b),g=b.rowsBottomFirst.join(''),bd=LV.budsOf(LV.placeBuds(b,{n:1,cls:'Hard',r:rnd(7)})),counts=LV.budCounts('Hard',n);
 for(const pos of LV.DOSE_CYCLE){const at=LV.refitBuds(b,bd,'Hard',{pos})[0];assert.equal(at.count,counts[Math.round(pos*(counts.length-1))],`${pos}`);assert.deepEqual(at.cells,bd[0].cells);}
 // the shutter over R (132 units) counts 75 = .85 × the 116 outside it at most; a bud over 45 more R cells leaves 71 outside both
 const rect=(x0,y0,w,h)=>{const c=[];for(let y=y0;y<y0+h;y++)for(let x=x0;x<x0+w;x++)c.push(y*b.w+x);return c;};
 const sh=[{cells:rect(15,15,4,4),material:'R',count:75}],bud=rect(20,14,5,9),W=[...g].filter(c=>c==='R').length;assert.equal(W,132);assert.ok([...sh[0].cells,...bud].every(i=>g[i]==='R'));
 assert.equal(LV.refitShutters(b,sh,'Super Hard')[0].count,75,'the shutters alone');
 const fit=LV.refitShutters(b,sh,'Super Hard',{also:bud});assert.ok(fit[0].count<=LV.SHUTTER.outMax*(W-16-45),`${fit[0].count}`);assert.equal(fit[0].count,60);});
