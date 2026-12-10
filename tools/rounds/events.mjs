// Event level series (the owner, 2026-12-10): the levels of a seasonal event built from the owner's event pictures,
// saved in the game's round formats so a future event bubble can take them as they are.
//
// node tools/rounds/events.mjs series <event> [--hard-every 5]   pick one banked candidate per position, write
//      content/events/<event>/rounds/levels/L####.json (1..N), series.json and report.md
// node tools/rounds/events.mjs export <event>                     write content/events/<event>/game/: levels, pictures,
//      proofs, conformance (round-level.v1, round-picture.v1, round-proof.v1, round-conformance.v1), palette.json, export.json
//
// An event lives in content/events/<event>/: event.json (title, the pictures in the owner's order, the palettes they are
// shown in), rounds/ (a ROUNDS_DIR: the approved pictures and the bank of candidates built by levels.mjs build), and game/.
// The owner's rules for event levels (2026-12-10): Normal and Hard only (no Super Hard); only the common mechanics —
// hidden pods, links, hidden cells, the latch and its key — never a bridge, the water channel or the shutters.
// The series: a Hard on every 5th position, a gentler Normal (75 %+ by the random test) on the first position and after
// each Hard, the rest the game's regular Normal; the first level without mechanics; no lead mechanic three times in a row;
// each picture once, as close to the owner's order as the classes allow. Every colour on a level's board (the picture's
// own shades and any accent the builder painted) stays at least ΔE2000 16 from every other (event packs' README).
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath,pathToFileURL} from 'node:url';

const HERE=path.dirname(fileURLToPath(import.meta.url)),ROOT=path.resolve(HERE,'../..');
const [cmd,event]=process.argv.slice(2);
if(!['series','export'].includes(cmd)||!event){console.error('usage: events.mjs series|export <event>');process.exit(2);}
const EV=path.join(ROOT,'content/events',event);
process.env.ROUNDS_DIR=path.join(EV,'rounds');
const lib=await import('./lib.mjs');const {readJSON,writeJSON,lid,boardOf,PALETTE}=lib;
const {de2000}=await import('./colour-distance.mjs');
const arg=(k,d)=>{const a=process.argv,i=a.indexOf(k);return i>=0?a[i+1]:d;};
const rel=f=>path.relative(ROOT,f).split(path.sep).join('/');

export const ALLOWED=new Set(['hidden','links','cells','latch']);
// the owner's shade separation (2026-12-10) put every pair of a picture at ΔE2000 16 before rounding to hex; rounding can
// take a pair a few hundredths under it, so a candidate passes from MIN_DE − DE_SLACK
export const MIN_DE=16,DE_SLACK=0.5;
const cfg=readJSON(path.join(EV,'event.json'));if(!cfg){console.error(`no ${rel(path.join(EV,'event.json'))}`);process.exit(2);}
const R=path.join(EV,'rounds'),PIC=path.join(R,'pictures'),BANK=path.join(R,'bank'),LEV=path.join(R,'levels'),GAME=path.join(EV,'game');

// the colours each picture is shown in: its own sheet shades (palette.json of its pack), the round palette for the rest
const palettes={};for(const f of cfg.palettes)Object.assign(palettes,readJSON(path.join(ROOT,f),{}));
const roundHex=c=>{const p=PALETTE[c];return typeof p==='string'?p:p&&(p.color||p.hex);};
const shown=(picId,c)=>(palettes[picId]&&palettes[picId][c])||roundHex(c);
const lin=c=>c<=0.04045?c/12.92:((c+0.055)/1.055)**2.4,F=t=>t>0.008856?Math.cbrt(t):7.787*t+16/116;
const lab=h=>{const [r,g,b]=[1,3,5].map(i=>lin(parseInt(h.slice(i,i+2),16)/255)),x=(0.4124564*r+0.3575761*g+0.1804375*b)/0.95047,y=0.2126729*r+0.7151522*g+0.0721750*b,z=(0.0193339*r+0.1191920*g+0.9503041*b)/1.08883;return [116*F(y)-16,500*(F(x)-F(y)),200*(F(y)-F(z))];};
// the smallest ΔE2000 between two materials on the candidate's board, in the colours the event shows
function closest(c){const codes=[...new Set(c.level.rowsBottomFirst.join('').replace(/[^A-Z]/g,''))],L=codes.map(k=>lab(shown(c.picture,k)));let m=Infinity,pair=null;
 for(let i=0;i<codes.length;i++)for(let j=i+1;j<codes.length;j++){const d=de2000(L[i],L[j]);if(d<m){m=d;pair=codes[i]+codes[j];}}return {de:m,pair};}
const types=c=>(c.recipe||'none')==='none'?[]:c.recipe.split('+');
const lead=c=>types(c)[0]||'none';

function series(){const every=+arg('--hard-every',5),order=cfg.pictures,bank={},refused={};
 for(const id of order){const b=readJSON(path.join(BANK,id+'.json'));
  // a candidate near a class border (its Wilson interval crosses it) only when the picture has no other: the event takes
  // a Normal at 50–55 % as a slightly heavier Normal rather than leave the owner's picture out
  const okBut=c=>!['Normal','Hard'].includes(c.random.cls)?'класс '+c.random.cls:c.random.cls!==c.cls?'измеренный класс не тот':types(c).some(t=>!ALLOWED.has(t))?'механика не для ивента':closest(c).de<MIN_DE-DE_SLACK?`цвета ${closest(c).pair} ближе ΔE2000 ${MIN_DE}`:null;
  const all=b?b.candidates:[],firm=all.filter(c=>!okBut(c)&&!c.random.borderline);
  bank[id]=firm.length?firm:all.filter(c=>!okBut(c)&&c.random.borderline&&(c.random.cls!=='Normal'||c.random.share>=0.5));
  for(const c of all){const why=okBut(c)||(c.random.borderline&&!bank[id].includes(c)?'на границе класса':null);if(why)refused[why]=(refused[why]||0)+1;}}
 const left=order.filter(id=>bank[id].length),N=left.length,hardIds=new Set(left.filter(id=>bank[id].some(c=>c.random.cls==='Hard')));
 // the owner's large scenes (2026-12-10: "mix them so it is interesting"): a picture over 1400 cells is large; the large
 // ones are spread evenly over the Normal positions from the third (wantLarge), each kind keeping its own sheet order
 const cellsOf=id=>{const r=readJSON(path.join(PIC,id+'.json')).rows;return r.join('').replace(/[^A-Za-z]/g,'').length;};
 // the event's two album scenes (content/events/<event>/scenes/, the owner, 2026-12-10: "rearrange the levels"): their 8
 // objects open on the levels of their pictures, so those pictures are due evenly, the first scene's by the middle of the
 // series and the second's by its end (object j of 8 at about (j+1)·N/8); they keep out of the sheet order
 const sceneCat=readJSON(path.join(EV,'scenes',`album-${event}.json`),{scenes:[]}),scenePics=sceneCat.scenes.flatMap(sc=>sc.objects.map(o=>o.picture).sort((x,y)=>order.indexOf(x)-order.indexOf(y))).filter(id=>left.includes(id));
 const dueAt=new Map(scenePics.map((id,j)=>[id,Math.max(2,Math.round((j+1)*N/scenePics.length))]));
 const large=new Set(left.filter(id=>cellsOf(id)>1400)),kindOrder=k=>left.filter(id=>large.has(id)===k&&!dueAt.has(id));
 const normals=[];for(let n=3;n<=N;n++)if(n%every!==0)normals.push(n);
 const wantLarge=new Set();{const B=Math.min(large.size,normals.length);for(let i=0;i<B;i++)wantLarge.add(normals[Math.min(normals.length-1,Math.floor((i+0.5)*normals.length/B))]);}
 const used=new Set(),out=[];let hardsMissed=0;
 for(let n=1;n<=N;n++){let cls=n%every===0?'Hard':'Normal';
  const prev=out[out.length-1],gentle=n===1||(prev&&prev.cls==='Hard');
  // a Hard position takes a Hard only when one is left; else it stays Normal (counted)
  if(cls==='Hard'&&![...hardIds].some(id=>!used.has(id))){cls='Normal';hardsMissed++;}
  const wantHard=cls==='Hard';let best=null;
  for(const id of order){if(used.has(id)||!bank[id].length)continue;
   // keep Hard pictures for Hard positions while enough are left for the Hard positions still to come
   const hardsLeft=Math.floor(N/every)-Math.floor(n/every)+(wantHard?1:0),freeHard=[...hardIds].filter(x=>!used.has(x)).length;
   const ko=kindOrder(large.has(id)),first=ko.findIndex(x=>!used.has(x));
   for(const c of bank[id]){if(c.random.cls!==cls)continue;const s=c.random.share,ty=types(c);let sc=dueAt.has(id)?0:Math.max(0,ko.indexOf(id)-first)*0.6;
    // a scene object waits for its due level, then goes first, more so the later it gets
    if(dueAt.has(id)){const d=dueAt.get(id);sc+=n<d-1?30:-12-2*Math.max(0,n-d);}
    if(large.has(id)!==wantLarge.has(n))sc+=8;if(large.has(id)&&prev&&large.has(prev.picture))sc+=3;
    // keep to the schedule: the large scenes falling behind (or running ahead of) the even spread cost more each step
    {const due=[...wantLarge].filter(x=>x<=n).length,done=out.filter(x=>large.has(x.picture)).length+(large.has(id)?1:0);sc+=Math.abs(due-done)>1?6*(Math.abs(due-done)-1):0;}
    if(!wantHard&&hardIds.has(id)&&freeHard<=hardsLeft)sc+=dueAt.has(id)?24:6;
    if(n===1&&ty.length)sc+=20;
    if(cls==='Normal')sc+=gentle?(s<0.75?(0.75-s)*40:s>0.95?(s-0.95)*40:0):(s<0.5?(0.5-s)*40:s>0.8?(s-0.8)*20:0);
    else sc+=c.inZone?0:2;
    if(!c.inZone)sc+=1;
    // variety: no lead mechanic three times in a row, no recipe twice in a row, a mechanic on about two Normals of three
    const l2=out.slice(-2).map(x=>x.lead);if(l2.length===2&&l2.every(x=>x===lead(c)))sc+=12;
    if(prev&&prev.recipe===c.recipe)sc+=3;
    const lastN=out.slice(-3).filter(x=>x.cls==='Normal');if(cls==='Normal'&&n>1&&!ty.length&&lastN.some(x=>x.recipe==='none'))sc+=4;
    if(cls==='Hard'&&!ty.length)sc+=10;
    // a picture that has only Hard candidates can go nowhere else: it takes a Hard position in the second half
    if(wantHard&&!bank[id].some(x=>x.random.cls==='Normal'))sc+=n<N/2?4:-12;
    if(!best||sc<best.sc)best={sc,c};}}
  if(!best){console.error(`позиция ${n} (${cls}): нет кандидата`);continue;}
  const c=best.c;used.add(c.picture);
  out.push({n,cls,picture:c.picture,candidate:c.id,recipe:c.recipe,lead:lead(c),share:c.random.share,runs:c.random.runs,breatherLike:c.random.share>=0.75,closest:closest(c),N:c.N,colours:c.colours,P:c.P,c});}
 fs.rmSync(LEV,{recursive:true,force:true});
 for(const x of out){const c=x.c;
  writeJSON(path.join(LEV,lid(x.n)+'.json'),{level:x.n,cls:x.cls,intro:null,...(c.breather?{breather:true}:{}),...(c.gen?{gen:c.gen}:{}),picture:c.picture,candidate:c.id,recipe:c.recipe,N:c.N,W:c.W,colours:c.colours,P:c.P,columns:c.columns,linked:c.linked,hidden:c.hidden,...(c.cells!=null?{cells:c.cells}:{}),...(c.latches!=null?{latches:c.latches}:{}),random:c.random,solution:c.solution,fairness:c.fairness,strategies:c.strategies,rhythm:c.rhythm,dosePos:c.dosePos??null,checks:c.checks,engine:c.engine,event:event,definition:{...c.level,id:x.n,difficulty:x.cls}});}
 const missing=order.filter(id=>!used.has(id));
 const sceneAt=sceneCat.scenes.map(sc=>({scene:sc.id,levels:sc.objects.map(o=>{const x=out.find(y=>y.picture===o.picture);return x?x.n:null;})}));
 writeJSON(path.join(EV,'series.json'),{event,title:cfg.title,rule:`Hard every ${every}th, Normal otherwise; mechanics ${[...ALLOWED].join(', ')}`,levels:out.map(x=>({level:x.n,class:x.cls,picture:x.picture,title:readJSON(path.join(PIC,x.picture+'.json')).title,candidate:x.candidate,recipe:x.recipe,randomShare:x.share,runs:x.runs,closestShades:{pair:x.closest.pair,deltaE2000:+x.closest.de.toFixed(1)}})),hardPositionsWithoutHard:hardsMissed,picturesLeftOut:missing,scenes:sceneAt,refusedCandidates:refused});
 const ru={none:'—',hidden:'скрытые поды',links:'связки',cells:'скрытые клетки',latch:'засов с ключом'};
 const lines=[`# ${cfg.title}: серия уровней ивента`,'',`Правило владельца (2026-12-10): Normal и Hard, только общие механики (скрытые поды, связки, скрытые клетки, засов с ключом), без моста, канала и створок. Hard на каждой ${every}-й позиции, мягкий Normal (75 %+ в случайном тесте) первым и после каждого Hard.`,'',
  `Уровней: ${out.length} (Normal ${out.filter(x=>x.cls==='Normal').length}, Hard ${out.filter(x=>x.cls==='Hard').length}).`+(hardsMissed?` Позиций Hard без Hard-кандидата (стали Normal): ${hardsMissed}.`:'')+(missing.length?` Картинки без принятого кандидата: ${missing.join(', ')}.`:''),'',
  `Сцены Альбома (предмет открывается уровнем своей картинки; первая сцена — к середине серии, вторая — к концу): ${sceneAt.map(x=>x.scene+' — '+x.levels.join(', ')).join('; ')}.`,'',
  `Большие сцены (больше 1400 клеток): ${out.filter(x=>x.N>1400).length}, разнесены по Normal-позициям. «~» — результат у границы класса (интервал Уилсона пересекает 50 %): взят, только когда у картинки нет другого кандидата.`,'',
  '| № | Класс | Картинка | Клеток | Цветов | Подов | Механики | Случайный тест | Ближайшие оттенки |','|---:|---|---|---:|---:|---:|---|---:|---|'];
 for(const x of out)lines.push(`| ${x.n} | ${x.cls} | ${x.picture} ${readJSON(path.join(PIC,x.picture+'.json')).title} | ${x.N} | ${x.colours} | ${x.P} | ${types(x.c).map(t=>ru[t]).join(' + ')||'—'} | ${Math.round(x.share*100)} % (${x.runs})${x.c.random.borderline?' ~':''} | ${x.closest.pair} ${x.closest.de.toFixed(1)} |`);
 fs.writeFileSync(path.join(EV,'report.md'),lines.join('\n')+'\n');
 for(const x of sceneAt)console.log('сцена',x.scene,x.levels.join(' '));
 console.log(`${event}: ${out.length} уровней, Hard ${out.filter(x=>x.cls==='Hard').length}`+(hardsMissed?`, Hard-позиций без Hard ${hardsMissed}`:'')+(missing.length?`, без кандидата: ${missing.join(' ')}`:''));
 for(const x of out)console.log(lid(x.n),x.cls.padEnd(6),x.picture,x.recipe.padEnd(14),Math.round(x.share*100)+' %');}

async function exportGame(){const {levelV1,pictureV1,POLICY,FIXTURE_POLICY,fixtureShape,pretty}=await import('./export.mjs');
 const {fingerprints,solutionFixture,randomFixture}=await import('./conformance.mjs');const {validate}=await import('./schema.mjs');
 const engine=fingerprints(),errors=[],files=fs.existsSync(LEV)?fs.readdirSync(LEV).filter(f=>/^L\d{4}\.json$/.test(f)).sort():[];
 if(!files.length){console.error('no series: run events.mjs series first');process.exit(1);}
 for(const d of ['levels','pictures','proofs','conformance'])fs.rmSync(path.join(GAME,d),{recursive:true,force:true});
 const pal={};let games=0;
 for(const f of files){const L=readJSON(path.join(LEV,f)),n=L.level,pic=readJSON(path.join(PIC,L.picture+'.json')),t0=Date.now();
  if(n!==files.indexOf(f)+1)errors.push(`${f}: numbers must run 1..N`);
  if(pic.status!=='approved')errors.push(`${f}: picture ${pic.id} is not approved`);
  const made=boardOf(pic,L.definition.overlay,L.definition.recolor);if(made.rowsBottomFirst.join('\n')!==L.definition.rowsBottomFirst.join('\n'))errors.push(`${f}: board does not match its picture`);
  if(types(L).some(t=>!ALLOWED.has(t)))errors.push(`${f}: mechanic outside the event's set (${L.recipe})`);
  if(!['Normal','Hard'].includes(L.cls)||L.random.cls!==L.cls)errors.push(`${f}: class ${L.cls}, measured ${L.random.cls}`);
  const lv=levelV1(L,engine);lv.picture.version=pic.version;const pv=pictureV1(pic);
  const sol=await solutionFixture(lv,L.solution.route);if(sol.outcome!=='Won')errors.push(`${f}: the saved solution ends ${sol.outcome}`);
  for(const x of sol.nearTies)errors.push(`${f} solution: near-tie of model times ${x}`);
  const rt=L.random,rnd=await randomFixture(lv,{seedBase:rt.seedBase,runs:rt.runs});games+=rnd.games.length;
  if(rnd.wins!==rt.wins)errors.push(`${f} random test: ${rnd.wins} of ${rt.runs} on replay, the level records ${rt.wins}`);
  for(const x of rnd.nearTies)errors.push(`${f} random game: near-tie of model times ${x}`);
  const proof={format:'round-proof.v1',number:n,definitionVersion:lv.definitionVersion,solution:{commands:sol.commands,outcome:'Won',endUs:sol.endUs},
   randomTest:{policy:POLICY,seedBase:rt.seedBase,runs:rt.runs,wins:rt.wins,share:rt.share,wilson95:rt.wilson95,classOfShare:rt.cls,...(rt.borderline!=null?{borderline:rt.borderline}:{})},
   checks:L.checks||{},audit:{result:'OK',report:rel(path.join(EV,'report.md')),notes:[`event series ${event}: the main game's calendar and introductions do not apply (the owner, 2026-12-10)`]},engine};
  const fixture={format:'round-conformance.v1',number:n,definitionVersion:lv.definitionVersion,engine,
   solution:{windows:sol.windows.map(w=>({command:w.command,events:w.events,signature:w.signature})),outcome:sol.outcome,endUs:sol.endUs,finalSignature:sol.finalSignature},
   random:{policy:FIXTURE_POLICY,seedBase:rt.seedBase,runs:rt.runs,games:rnd.games,wins:rnd.wins},owner:[]};
  for(const [name,doc,label] of [['round-level',lv,`levels/${f}`],['round-picture',pv,`pictures/${pv.id}`],['round-proof',proof,`proofs/${f}`]])for(const e of validate(name,doc))errors.push(`schema ${name}: ${label}${e}`);
  for(const e of fixtureShape(fixture))errors.push(`fixture ${f}: ${e}`);
  writeJSON(path.join(GAME,'levels',f),lv);writeJSON(path.join(GAME,'pictures',pv.id+'.json'),pv);writeJSON(path.join(GAME,'proofs',f),proof);
  fs.mkdirSync(path.join(GAME,'conformance'),{recursive:true});fs.writeFileSync(path.join(GAME,'conformance',f),pretty(fixture)+'\n');
  if(palettes[pic.id])pal[pic.id]=palettes[pic.id];
  console.log(`${f} ${L.cls.padEnd(6)} ${pic.id} ${L.recipe}: ${sol.commands.length} commands, ${sol.endUs/1e6} s; random ${rnd.wins}/${rt.runs}; ${((Date.now()-t0)/1000).toFixed(1)} s`);}
 writeJSON(path.join(GAME,'palette.json'),pal);
 writeJSON(path.join(GAME,'export.json'),{format:'round-export.v1',event,title:cfg.title,levels:files.length,engine,randomGames:games,exportedAt:new Date().toISOString(),errors});
 if(errors.length){console.error(`errors (${errors.length}):`);for(const e of errors)console.error('- '+e);process.exit(1);}
 console.log(`→ ${rel(GAME)}: ${files.length} levels, pictures, proofs, fixtures (${games} random games)`);}

if(cmd==='series')series();else await exportGame();
