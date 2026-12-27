// Event level series (the owner, 2026-12-10): the levels of a seasonal event built from the owner's event pictures,
// saved in the game's round formats so a future event bubble can take them as they are.
//
// node tools/rounds/events.mjs series <event> [--hard-every 5]   pick one banked candidate per position, write
//      content/events/<event>/rounds/levels/L####.json (1..N), series.json and report.md
// node tools/rounds/events.mjs export <event> [--jobs 4]          write content/events/<event>/game/: levels, pictures,
//      proofs, conformance (round-level.v1, round-picture.v1, round-proof.v1, round-conformance.v1), palette.json, export.json
//
// An event lives in content/events/<event>/: event.json (title, the pictures in the owner's order, the palettes they are
// shown in), rounds/ (a ROUNDS_DIR: the approved pictures and the bank of candidates built by levels.mjs build), and game/.
// The owner's rules for event levels (2026-12-10): Normal and Hard only (no Super Hard); only the common mechanics —
// hidden pods, links, hidden cells, the latch and its key — never a bridge, the water channel or the shutters.
// The series: a Hard on every 5th position, a gentler Normal (75 %+ by the random test) on the first position and after
// each Hard, the rest the game's regular Normal; the first level without mechanics; no lead mechanic three times in a row;
// each picture once, as close to the owner's order as the classes allow. Every colour on a level's board (the picture's
// own shades and any accent the builder painted) stays at least ΔE2000 20 from every other.
// The sizes climb in waves without jumps (sizeWaves, the owner, 2026-12-22).
import fs from 'node:fs';import path from 'node:path';import {spawn} from 'node:child_process';import {fileURLToPath,pathToFileURL} from 'node:url';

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
// 20 since the owner's word of 2026-12-22 ("the tones must not be too close"): the redrawn pictures' own colours are 22 apart, an
// accent the builder painted must keep 20
// 24 since the owner's word of 2026-12-26 over the large scenes ("twelve shades are hard to play ... more distinct from each other ... they swim
// before the eyes"): the pictures' own colours are 27 apart where that is possible (content/rounds/readable-2026-12-26), at most nine shades with
// the outline, and no accents: the builder's dots are crumbs again and a tenth shade
export const MIN_DE=24,DE_SLACK=0.5,MAX_SHADES=9;
// a Hard on a scene this large takes too long to lose again and again (the large scenes are Normal levels)
const HARD_MAX=1900;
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
  const okBut=c=>!['Normal','Hard'].includes(c.random.cls)?'класс '+c.random.cls:c.random.cls!==c.cls?'измеренный класс не тот':types(c).some(t=>!ALLOWED.has(t))?'механика не для ивента':c.random.cls==='Hard'&&c.N>HARD_MAX?'Hard на большой сцене':closest(c).de<MIN_DE-DE_SLACK?`цвета ${closest(c).pair} ближе ΔE2000 ${MIN_DE}`:(c.level.recolor||[]).length?'акценты (крошки)':new Set(c.level.rowsBottomFirst.join('').replace(/[^A-Z]/g,'')).size>MAX_SHADES?`оттенков больше ${MAX_SHADES}`:null;
  const all=b?b.candidates:[],firm=all.filter(c=>!okBut(c)&&!c.random.borderline);
  // since 2026-12-26 a Hard near a border may also stand at a Hard position (its cost: 4 against 30 for a Normal there): with at most nine
  // shades a picture gives a clear Hard more seldom
  const near=all.filter(c=>!okBut(c)&&c.random.borderline);
  // event.json "noHard": pictures that stay Normal in this event (its page may hold only so many Hards in one place)
  if((cfg.noHard||[]).includes(id)){bank[id]=(firm.some(c=>c.random.cls!=='Hard')?firm:near).filter(c=>c.random.cls==='Normal'&&(!c.random.borderline||c.random.share>=0.5));continue;}
  bank[id]=firm.length?[...firm,...near.filter(c=>c.random.cls==='Hard')]:near.filter(c=>c.random.cls!=='Normal'||c.random.share>=0.5);
  for(const c of all){const why=okBut(c)||(c.random.borderline&&!bank[id].includes(c)?'на границе класса':null);if(why)refused[why]=(refused[why]||0)+1;}}
 const left=order.filter(id=>bank[id].length),N=left.length,hardIds=new Set(left.filter(id=>bank[id].some(c=>c.random.cls==='Hard')));
 const cellsOf=id=>{const r=readJSON(path.join(PIC,id+'.json')).rows;return r.join('').replace(/[^A-Za-z]/g,'').length;},size=new Map(left.map(id=>[id,cellsOf(id)]));
 // the event's two album scenes (content/events/<event>/scenes/, the owner, 2026-12-10: "rearrange the levels"): their 8
 // objects open on the levels of their pictures, so those pictures are due evenly, the first scene's by the middle of the
 // series and the second's by its end (object j of 8 at about (j+1)·N/8)
 const sceneCat=readJSON(path.join(EV,'scenes',`album-${event}.json`),{scenes:[]}),scenePics=sceneCat.scenes.flatMap(sc=>sc.objects.map(o=>o.picture).sort((x,y)=>order.indexOf(x)-order.indexOf(y))).filter(id=>left.includes(id));
 const dueAt=new Map(scenePics.map((id,j)=>[id,Math.max(2,Math.round((j+1)*N/scenePics.length))]));
 // the sizes in order (the owner, 2026-12-22: "500, then 700, 1100, back to 900, then 1500, back to 1200, then 2000 ... not a tiny
 // one and then a huge one"; before, the large ones were spread evenly among the small): the series climbs in waves (sizeWaves)
 const want=sizeWaves([...size.values()]);
 const classAt=n=>n%every===0?'Hard':'Normal',hardN=Math.floor(N/every);let hardsMissed=Math.max(0,hardN-hardIds.size);
 const at=left.slice().sort((x,y)=>size.get(x)-size.get(y)),rk=want.map((w,i)=>[w,i]).sort((x,y)=>x[0]-y[0]),pics=Array(N),cand=Array(N);rk.forEach(([,i],k)=>pics[i]=at[k]);
 const rnd=(()=>{let q=20261222;return()=>{q=(q+0x6D2B79F5)|0;let t=Math.imul(q^(q>>>15),1|q);t=(t+Math.imul(t^(t>>>7),61|t))^t;return((t^(t>>>14))>>>0)/4294967296;};})();
 // what a candidate costs at a position: its class (a missing Hard may be a Normal), its zone, the first level without a mechanic
 const own=(n,c)=>{const cls=classAt(n),m=c.random.cls,s=c.random.share,z=size.get(c.picture);let k=0;if(m!==cls)k+=cls==='Hard'?30:80;const gentle=n===1||(n>1&&classAt(n-1)==='Hard');
  if(m==='Normal')k+=gentle?(s<0.75?(0.75-s)*14:s>0.95?(s-0.95)*20:0):(s<0.5?(0.5-s)*40:s>0.8?(s-0.8)*20:0);if(!c.inZone)k+=.6;if(n===1&&types(c).length)k+=20;if(m==='Hard'&&!types(c).length)k+=6;if(m==='Hard'&&c.random.borderline)k+=4;if(m==='Hard'&&s<.26)k+=10*(1-n/N); // the heaviest Hards not early
  
  k+=9*Math.abs(Math.log(z/want[n-1]));const d=dueAt.get(c.picture);if(d)k+=.55*Math.max(0,Math.abs(n-d)-2);return k;};
 // a step to the next level: up to 1.45 times either way is free, past it it costs more and more
 const step=(a,b)=>{const r=Math.abs(Math.log(size.get(b.picture)/size.get(a.picture)))-Math.log(1.45);return r>0?14*r+60*r*r:0;};
 const near=n=>{let k=0;const c=cand[n-1];if(n>1){k+=step(cand[n-2],c);if(cand[n-2].recipe===c.recipe)k+=2.5;}if(n<N){k+=step(c,cand[n]);if(cand[n].recipe===c.recipe)k+=2.5;}
  for(let i=Math.max(3,n);i<=Math.min(N,n+2);i++)if(lead(cand[i-1])===lead(cand[i-2])&&lead(cand[i-2])===lead(cand[i-3]))k+=9;
  for(let i=Math.max(1,n-2);i<n;i++)if(!types(c).length&&!types(cand[i-1]).length)k+=2;for(let i=n+1;i<=Math.min(N,n+2);i++)if(!types(c).length&&!types(cand[i-1]).length)k+=2;return k;};
 const pickFor=(n,id)=>{const l=bank[id];let b=l[0],bs=1e9;for(const c of l){const k=own(n,c)+rnd()*.5;if(k<bs){bs=k;b=c;}}return b;};
 for(let i=0;i<N;i++)cand[i]=pickFor(i+1,pics[i]);
 const total=()=>{let k=0;for(let n=1;n<=N;n++)k+=own(n,cand[n-1])+(n>1?step(cand[n-2],cand[n-1]):0);return k;};
 const local=(...ns)=>ns.reduce((k,n)=>k+own(n,cand[n-1])+near(n),0),IT=1500000;let bestAll=null,bestK=1e9,cur=null;
 for(let it=0;it<IT;it++){const T=4*Math.pow(.02,it/IT),i=1+Math.floor(rnd()*N);
  if(rnd()<.3){const l=bank[pics[i-1]];if(l.length<2)continue;const o=cand[i-1],k0=local(i);cand[i-1]=l[Math.floor(rnd()*l.length)];const k1=local(i);if(k1>k0&&rnd()>=Math.exp((k0-k1)/T))cand[i-1]=o;}
  else{const j=1+Math.floor(rnd()*N);if(i===j)continue;const k0=local(i,j),ci=cand[i-1],cj=cand[j-1];cand[i-1]=pickFor(i,cj.picture);cand[j-1]=pickFor(j,ci.picture);const k1=local(i,j);if(k1>k0&&rnd()>=Math.exp((k0-k1)/T)){cand[i-1]=ci;cand[j-1]=cj;}else{pics[i-1]=cand[i-1].picture;pics[j-1]=cand[j-1].picture;}}
  if(it%200===0||it===IT-1){let k=total();for(let n=1;n<=N;n++)k+=near(n)/2;if(k<bestK){bestK=k;bestAll=cand.slice();}}}
 const used=new Set(),out=bestAll.map((c,i)=>{used.add(c.picture);return {n:i+1,cls:c.random.cls,picture:c.picture,candidate:c.id,recipe:c.recipe,lead:lead(c),share:c.random.share,runs:c.random.runs,breatherLike:c.random.share>=0.75,closest:closest(c),N:c.N,colours:c.colours,P:c.P,c};});
 hardsMissed=out.filter(x=>x.n%every===0&&x.cls!=='Hard').length;const steps=out.slice(1).map((x,i)=>Math.max(x.N/out[i].N,out[i].N/x.N));
 console.log(`размеры: ${out.map(x=>x.N).join(' ')}; самый большой шаг ×${Math.max(...steps).toFixed(2)}`);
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
  `Размеры растут волнами (владелец, 2026-12-22): от ${Math.min(...out.map(x=>x.N))} до ${Math.max(...out.map(x=>x.N))} клеток, самый большой шаг между соседними уровнями ×${Math.max(...steps).toFixed(2)}. «~» — результат у границы класса (интервал Уилсона пересекает 50 %): взят, только когда у картинки нет другого кандидата.`,'',
  '| № | Класс | Картинка | Клеток | Цветов | Подов | Механики | Случайный тест | Ближайшие оттенки |','|---:|---|---|---:|---:|---:|---|---:|---|'];
 for(const x of out)lines.push(`| ${x.n} | ${x.cls} | ${x.picture} ${readJSON(path.join(PIC,x.picture+'.json')).title} | ${x.N} | ${x.colours} | ${x.P} | ${types(x.c).map(t=>ru[t]).join(' + ')||'—'} | ${Math.round(x.share*100)} % (${x.runs})${x.c.random.borderline?' ~':''} | ${x.closest.pair} ${x.closest.de.toFixed(1)} |`);
 fs.writeFileSync(path.join(EV,'report.md'),lines.join('\n')+'\n');
 for(const x of sceneAt)console.log('сцена',x.scene,x.levels.join(' '));
 console.log(`${event}: ${out.length} уровней, Hard ${out.filter(x=>x.cls==='Hard').length}`+(hardsMissed?`, Hard-позиций без Hard ${hardsMissed}`:'')+(missing.length?`, без кандидата: ${missing.join(' ')}`:''));
 for(const x of out)console.log(lid(x.n),x.cls.padEnd(6),x.picture,x.recipe.padEnd(14),Math.round(x.share*100)+' %');}

// the size wanted at each position (the owner's order of 2026-12-22): waves of eight levels between a low and a high line that both rise,
// two steps up and a smaller one back, the wave's top left in two steps; the pictures' own sizes are dealt to that shape by rank
export function sizeWaves(sizes){const N=sizes.length,s=sizes.slice().sort((a,b)=>a-b),W=[.05,.3,.15,.5,.35,.75,1,.5],mix=(a,b,t)=>Math.exp(Math.log(a)*(1-t)+Math.log(b)*t);
 const shape=Array.from({length:N},(_,i)=>{const t=N>1?i/(N-1):0,low=mix(s[0],s[Math.floor(N*.55)],t),high=mix(s[Math.floor(N*.3)],s[N-1],Math.min(1,t*1.15));return mix(low,high,W[i%W.length]);});
 const out=Array(N);shape.map((v,i)=>[v,i]).sort((a,b)=>a[0]-b[0]).forEach(([,i],k)=>out[i]=s[k]);return out;}

async function exportGame(){const {levelV1,pictureV1,POLICY,FIXTURE_POLICY,fixtureShape,pretty}=await import('./export.mjs');
 const {fingerprints,solutionFixture,randomFixture}=await import('./conformance.mjs');const {validate}=await import('./schema.mjs');
 const engine=fingerprints(),errors=[],files=fs.existsSync(LEV)?fs.readdirSync(LEV).filter(f=>/^L\d{4}\.json$/.test(f)).sort():[];
 if(!files.length){console.error('no series: run events.mjs series first');process.exit(1);}
 // --jobs n: the levels are replayed by n processes (--part i/n, its own errors and numbers in game/.part-i.json), the first one put together here
 const jobs=+arg('--jobs',1),part=arg('--part',null),[pi,pn]=(part||'0/1').split('/').map(Number),partFile=i=>path.join(GAME,`.part-${i}.json`);
 if(!part)for(const d of ['levels','pictures','proofs','conformance'])fs.rmSync(path.join(GAME,d),{recursive:true,force:true});
 const pal={};let games=0;
 if(jobs>1&&!part){const codes=await Promise.all(Array.from({length:jobs},(_,i)=>new Promise(d=>spawn(process.execPath,[fileURLToPath(import.meta.url),'export',event,'--part',`${i}/${jobs}`],{stdio:'inherit'}).on('close',d))));
  for(let i=0;i<jobs;i++){const p=readJSON(partFile(i));if(!p||codes[i]!==0&&!p.errors.length){errors.push(`part ${i}/${jobs} did not finish`);continue;}errors.push(...p.errors);games+=p.games;Object.assign(pal,p.pal);fs.rmSync(partFile(i));}}
 else for(const f of files.filter((_,i)=>i%pn===pi)){const L=readJSON(path.join(LEV,f)),n=L.level,pic=readJSON(path.join(PIC,L.picture+'.json')),t0=Date.now();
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
 if(part){writeJSON(partFile(pi),{games,errors,pal});process.exit(errors.length?1:0);}
 writeJSON(path.join(GAME,'palette.json'),Object.fromEntries(Object.entries(pal).sort(([a],[b])=>a<b?-1:1)));
 writeJSON(path.join(GAME,'export.json'),{format:'round-export.v1',event,title:cfg.title,levels:files.length,engine,randomGames:games,exportedAt:new Date().toISOString(),errors});
 if(errors.length){console.error(`errors (${errors.length}):`);for(const e of errors)console.error('- '+e);process.exit(1);}
 console.log(`→ ${rel(GAME)}: ${files.length} levels, pictures, proofs, fixtures (${games} random games)`);}

if(cmd==='series')series();else await exportGame();
