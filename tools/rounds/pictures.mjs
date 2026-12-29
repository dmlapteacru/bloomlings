// Round pictures (skill bloomlings-round-pictures; rules: product/17_LEVEL_GENERATION_RULES.md §2).
// Pictures are numbered in the order they are made (P0001, P0002, …): a new batch always continues after the highest
// number, rejected ones keep their number and are redrawn in place. The owner approves them on a numbered contact sheet.
//
// node tools/rounds/pictures.mjs next                          next free sequence number
// node tools/rounds/pictures.mjs render <batch.mjs> [--start N] write a batch module's pictures as drafts from N (default: next)
// node tools/rounds/pictures.mjs replace <id> <batch.mjs> [--index k | --all]   redraw one picture in place (version + 1, draft); --all: the whole module
//   onto the numbers from <id> on
// node tools/rounds/pictures.mjs check [ids…|--status draft]   rules check of each picture (§2), with its intended level
// node tools/rounds/pictures.mjs sheet [ids…|--status draft] --out <png> [--columns 5] [--no-grid]   numbered contact sheet, cells with their grid
// node tools/rounds/pictures.mjs approve <ids…> | reject <ids…> [--note "…"]   record the owner's decision
// node tools/rounds/pictures.mjs list [--status approved|draft|rejected]
// node tools/rounds/pictures.mjs publish   rebuild content/rounds/approved/ (approve, reject, replace and levels.mjs place
//   run it too): locked/P####.* the pictures locked to levels 1–3, pool/P####.* every other approved picture, README.md
//   the index with each code's state, free or in a round (read from content/rounds/levels/)
// node tools/rounds/pictures.mjs tag <ids…> [--family …] [--direction …] [--device …] [--subject …] [--source …] [--reference …]
//   set a picture's theme catalog tags (metadata only, the matrix stays)
// node tools/rounds/pictures.mjs rights <ids…> --owner "<note>" | --clear   the owner confirmed the rights to a third-party
//   universe or meme picture (theme catalog §4): rights 'owner' with the note and date, in the picture and the manifest; such a
//   picture passes the franchise filters (lib.mjs franchiseBlocked: rounds.mjs, levels.mjs place, audit, export); --clear
//   takes it back
// node tools/rounds/pictures.mjs status [--free|--used]   approved pictures by code: free, or the level that uses them
// node tools/rounds/pictures.mjs remove <ids…>   the owner's word only: takes free pictures out for good (picture, bank, manifest, approved/;
//   git keeps them, what they showed stays in removed.json for screen.mjs, their numbers are not given again); refuses one a level or another
//   picture uses
// node tools/rounds/pictures.mjs motifs [--status approved] [--max 3]   recurring motifs (fish, lighthouse, watering a
//   flower …) in titles and subjects, main or secondary; a motif at --max or more is not drawn again unless the owner asks
// node tools/rounds/pictures.mjs verify <batch.mjs> [--cells a-b] [--colours a-b] [--target n] [--level n] [--out <png>]
//   count and check a module's matrices without recording them (skill bloomlings-board-picture), sheet from the matrices
// A batch module: export default {theme, pictures:[{title, theme?, forLevel?, family, direction?, device?, subject?, source?,
// reference?, rows:[…top first…]}]} (tags: product/design/Bloomlings-picture-theme-catalog.md); rows use the
// palette letters GPBACDVYOLMRKNSETUFHXWZJ, '.' for empty, '#' for an impassable strip and 'b' for a bridge site on it. A strip
// may run in any direction (17 §8, 2026-10-28): a stream across, a fence or wall along; each site's anchor is its one
// neighbour on the near bank (below, left or right), a colour cell, and exactly two sites make the choice.
import fs from 'node:fs';import path from 'node:path';import {pathToFileURL} from 'node:url';
import {usage,FIXED_VOLUMES,APPROVED,BANK,PICTURES,CODES,PALETTE,manifest,saveManifest,nextSeq,pid,picture,writeJSON,measure,stageOf,fitsStage,sizeBin,png,FONT,rgbOf,arg,flag,motifsOf,boardOf,DIR_RU} from './lib.mjs';
const cmd=process.argv[2];
const idsFrom=args=>{const m=manifest(),st=arg('--status');let ids=args.filter((a,i)=>/^P?\d+$/.test(a)&&!(args[i-1]||'').startsWith('--')).map(a=>a.startsWith('P')?a:pid(+a));
 if(!ids.length&&st)ids=m.pictures.filter(p=>p.status===st).map(p=>p.id);if(!ids.length)ids=m.pictures.map(p=>p.id);return ids;};
async function load(file){return (await import(pathToFileURL(path.resolve(file)).href+'?t='+Date.now())).default;}
function validRows(rows){if(!Array.isArray(rows)||!rows.length)return 'нет строк';const w=rows[0].length;if(rows.some(r=>r.length!==w))return 'строки разной длины';
 const bad=new Set(rows.join('').replace(new RegExp('['+CODES+'.#b]','g'),''));return bad.size?'чужие символы: '+[...bad].join(''):null;}
function record(entry,seq,batch,version=1,history=[]){const err=validRows(entry.rows);if(err)throw Error(`#${seq} «${entry.title}»: ${err}`);
 const pic={id:pid(seq),seq,version,title:entry.title,theme:entry.theme||batch.theme||null,...tagsOf(entry,batch),forLevel:entry.forLevel||seq,w:entry.rows[0].length,h:entry.rows.length,rows:entry.rows,...(entry.scene?{scene:entry.scene}:{}),...measure(entry),status:'draft',batch:batch.name||null,createdAt:new Date().toISOString().slice(0,10),history};
 writeJSON(path.join(PICTURES,pic.id+'.json'),pic);return pic;}
// the theme catalog's tags (product/design/Bloomlings-picture-theme-catalog.md): family (one main theme family),
// direction (creative direction), device (composition device), subject, source (оригинальный / Bloomlings / сторонняя
// вселенная / интернет-мем/тренд, with the reference for the last two)
const THEMES=JSON.parse(fs.readFileSync(new URL('./themes.json',import.meta.url),'utf8'));
const FAMILIES=new Set([...THEMES.groups.flatMap(g=>g.families.map(f=>f.name)),...THEMES.internet.families]),DIRECTIONS=new Set(THEMES.directions.map(d=>d.name));
const TAGS=['family','direction','device','subject','source','reference'];
const tagsOf=(e,b={})=>Object.fromEntries(TAGS.map(k=>[k,e[k]??b[k]??null]).filter(([,v])=>v!==null));
const entryOf=p=>({id:p.id,seq:p.seq,version:p.version,title:p.title,theme:p.theme,family:p.family||null,direction:p.direction||null,forLevel:p.forLevel,w:p.w,h:p.h,N:p.N,colours:p.colours,status:p.status,batch:p.batch,note:p.note||null,usedBy:p.usedBy||null,...(p.rights?{rights:p.rights,rightsNote:p.rightsNote||null,rightsAt:p.rightsAt||null}:{})});
export function check(p){const issues=[],warn=[];const s=stageOf(p.forLevel),m=measure(p);
 if(!fitsStage(m,p.forLevel))issues.push(s.fixed?`уровень ${p.forLevel} требует ${s.fixed}: ${s.cells[0]} клеток, ${s.colours[0]} цв.`:`вне диапазона этапа L${p.forLevel}: ${s.cells.join('–')} клеток, ${s.colours.join('–')} цв.${s.compact?' (или компактная 200–399 / 3–6)':''}`);
 if(m.N>1400)issues.push('больше 1400 клеток — расширенный набор');if(m.colours>11)issues.push('больше 11 цветов — расширенный набор');
 if(!s.fixed&&m.N>=s.cells[0]&&m.N<s.cells[0]+(s.cells[1]-s.cells[0])/4)warn.push(`у нижней границы этапа (${s.cells.join('–')}): целиться ближе к середине`);
 if(!p.family)warn.push('нет семейства каталога тем (family)');else if(!FAMILIES.has(p.family))warn.push(`семейство «${p.family}» не из каталога тем`);
 if(p.direction&&!DIRECTIONS.has(p.direction))warn.push(`направление «${p.direction}» не из каталога тем`);
 // subjects the owner has banned (themes.json banned: a geode, 2026-10-30) never pass, whatever the drawing
 for(const b of THEMES.banned||[])if(new RegExp(b.match,'i').test(`${p.title} ${p.subject||''}`))issues.push(`запрещённый сюжет «${b.subject}» (${b.note})`);
 if(p.source&&/сторонн|мем|тренд/.test(p.source)&&!p.reference)warn.push('сторонний источник или мем без reference: нужна проверка прав (каталог тем §4, §10)');
 if(m.colours>=10)warn.push('10–11 цветов: не больше 2 в любых 20 уровнях, цвет должен улучшать читаемость');
 for(const [c,v] of Object.entries(m.volumes))if(v<3)warn.push(`цвет ${c} (${PALETTE[c].name}): ${v} кл. — очень маленькая деталь`);
 if(p.w+4>48||p.h+4>48)issues.push('поле с рамкой больше 48×48');
 // every coloured cell can be opened: joined to the entry through cells that are not walls once both bridges stand
 // (boardOf: strips of any direction, the ring closed outward of each strip cell on the picture's edge, anchors resolved)
 let board=null;try{board=boardOf(p);}catch(e){if(e.name!=='BridgeAnchorError')throw e;issues.push(e.message);}
 if(board){const {w,h,rowsBottomFirst:rb,entries}=board,g=rb.join(''),bridges=new Set((board.hero?board.hero.choices:[]).map(c=>c.cell)),seen=new Uint8Array(w*h),q=[...entries];for(const i of q)seen[i]=1;
  while(q.length){const i=q.pop(),x=i%w,y=Math.floor(i/w);for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy,j=v*w+u;if(u<0||v<0||u>=w||v>=h||seen[j]||(g[j]==='#'&&!bridges.has(j)))continue;seen[j]=1;q.push(j);}}
  let shut=0;for(let i=0;i<g.length;i++)if(CODES.includes(g[i])&&!seen[i])shut++;if(shut)issues.push(`${shut} цветных клеток отрезаны стенами`);
  // §8 (the owner, 2026-10-27): a bridge is not free at the start; its anchor (the near-bank neighbour on any side) is a
  // colour to clear first
  if(board.hero)for(const c of board.hero.choices)if(!CODES.includes(g[c.anchor]))issues.push(`мост (${c.cell%w-2}, ${h-3-Math.floor(c.cell/w)}) ${DIR_RU[c.dir]}: подход пустой — мост открывается сразу (§8)`);}
 const sites=p.rows.join('').split('b').length-1;if(sites&&sites!==2)issues.push(`мест моста ${sites}, нужно ровно 2`);
 return {id:p.id,seq:p.seq,forLevel:p.forLevel,N:m.N,colours:m.colours,size:sizeBin(m.N),ok:!issues.length,issues,warn};}
// a strip's colour on the sheets: water for a stream, the board's surface (board.surface) for a split picture's gap
// (bridge-scene.mjs make --mode split, 17 §8 «Одна цельная картинка», 2026-10-29)
const stripRgb=p=>p.scene&&p.scene.mode==='split'?[220,211,196]:[150,190,205];
// the contact sheet shows the cell grid (the owner, 2026-10-31: «Когда будешь давать мне картинки на просмотр то включай
// сетку»): every coloured cell a square with a one-pixel gap in the board's light surface, as the cubes stand in a level
// (--no-grid draws solid areas)
function sheet(pics,out,cols){const grid=!flag('--no-grid'),cs=Math.max(grid?8:5,Math.floor(360/Math.max(...pics.map(p=>Math.max(p.w,p.h)))));
 const tw=Math.max(...pics.map(p=>p.w))*cs+16,lab=34,th=Math.max(...pics.map(p=>p.h))*cs+lab+16,C=Math.min(cols,pics.length),R=Math.ceil(pics.length/C),Wt=C*tw,Ht=R*th,px=Buffer.alloc(Wt*Ht*3,255);
 const put=(x,y,[r,g,b])=>{if(x<0||y<0||x>=Wt||y>=Ht)return;const i=(y*Wt+x)*3;px[i]=r;px[i+1]=g;px[i+2]=b;};
 const rect=(x0,y0,w,h,c)=>{for(let y=y0;y<y0+h;y++)for(let x=x0;x<x0+w;x++)put(x,y,c);};
 const text=(s,x,y,k,c)=>{for(const ch of s){const f=FONT[ch]||FONT[' '];for(let j=0;j<5;j++)for(let i=0;i<3;i++)if(f[j*3+i]==='1')rect(x+i*k,y+j*k,k,k,c);x+=4*k;}};
 pics.forEach((p,n)=>{const ox=(n%C)*tw+8,oy=Math.floor(n/C)*th+8,ink=p.inUse?[150,150,150]:p.status==='approved'?[30,130,60]:p.status==='rejected'?[190,40,40]:[30,30,30];
  const name=String(p.label||p.seq);text(name,ox,oy,4,ink);text(p.inUse?`#${+p.inUse.slice(1)}`:`${p.N}/${p.colours}`,ox+4*4*(name.length+1),oy+8,2,[90,90,90]);
  p.rows.forEach((r,y)=>{for(let x=0;x<r.length;x++){const c=r[x],col=c==='.'?[248,247,243]:c==='#'?stripRgb(p):c==='b'?[160,110,60]:rgbOf(PALETTE[c].color);
   if(!grid||c==='.'){rect(ox+x*cs,oy+lab+y*cs,cs,cs,col);continue;}
   rect(ox+x*cs,oy+lab+y*cs,cs,cs,[232,228,220]);rect(ox+x*cs,oy+lab+y*cs,cs-1,cs-1,col);}});
  rect(ox-1,oy+lab-1,p.w*cs+2,1,[200,200,200]);rect(ox-1,oy+lab+p.h*cs,p.w*cs+2,1,[200,200,200]);});
 fs.mkdirSync(path.dirname(path.resolve(out)),{recursive:true});fs.writeFileSync(out,png(Wt,Ht,px));
 const md=out.replace(/\.png$/,'.md');fs.writeFileSync(md,`# Картинки на утверждение\n\nНомер на листе — порядковый номер картинки; рядом клетки/цвета. Ответь номерами: какие утвердить, какие переделать (и что поменять).\n\n| № | Название | Тема | Размер | Клеток | Цветов | Объёмы | Для уровня | Статус |\n|---:|---|---|---|---:|---:|---|---:|---|\n`+pics.map(p=>`| ${p.label||p.seq} | ${p.title} | ${p.theme||'—'} | ${p.w}×${p.h} | ${p.N} | ${p.colours} | ${Object.entries(p.volumes||{}).sort((a,b)=>b[1]-a[1]).map(([c,v])=>`${c} ${v}`).join(' · ')} | ${p.forLevel} | ${p.status||'—'} |`).join('\n')+'\n');
 return {out,md,count:pics.length};}
// ---- the approved folder: one place for every approved picture. Levels 1–3 are locked to their level; all others form
// one pool that the level skill places by its rules (a picture's number or forLevel is no level assignment) ----
const BANDS=[['4–9',4],['10–24',10],['25–60',25],['61+',61]];
function picturePng(p,cs=12){const W=p.w*cs,H=p.h*cs,px=Buffer.alloc(W*H*3,255);
 p.rows.forEach((r,y)=>{for(let x=0;x<r.length;x++){const c=r[x],col=c==='.'?[255,255,255]:c==='#'?stripRgb(p):c==='b'?[160,110,60]:rgbOf(PALETTE[c].color);
  for(let j=0;j<cs;j++)for(let i=0;i<cs;i++){const k=((y*cs+j)*W+x*cs+i)*3,edge=c!=='.'&&(i===cs-1||j===cs-1);px[k]=edge?Math.round(col[0]*.85):col[0];px[k+1]=edge?Math.round(col[1]*.85):col[1];px[k+2]=edge?Math.round(col[2]*.85):col[2];}}});
 return png(W,H,px);}
// usedBy comes from the placed levels; the manifest and picture files are brought in line with them
function syncUsage(){const u=usage(),m=manifest();let changed=false;
 for(const e of m.pictures){const by=u[e.id]||null;if((e.usedBy||null)!==by){e.usedBy=by;changed=true;const p=picture(e.id);p.usedBy=by;writeJSON(path.join(PICTURES,e.id+'.json'),p);}}
 if(changed)saveManifest(m);return u;}
function publish(){const u=syncUsage(),m=manifest(),pics=m.pictures.filter(e=>e.status==='approved').map(e=>picture(e.id));
 for(const d of ['locked','pool']){const dir=path.join(APPROVED,d);fs.rmSync(dir,{recursive:true,force:true});fs.mkdirSync(dir,{recursive:true});}
 const rows=[];
 for(const p of pics){const mm=measure(p),name=p.id,by=u[p.id]||null,dir=path.join(APPROVED,p.locked?'locked':'pool');
  const stages=p.locked?['L'+p.locked]:BANDS.filter(([,l])=>fitsStage(mm,l)||(stageOf(l).compact&&mm.N>=200&&mm.N<=399)).map(([b])=>b);
  writeJSON(path.join(dir,name+'.json'),{code:p.id,state:by?'used':'free',usedBy:by,version:p.version,title:p.title,theme:p.theme,...tagsOf(p),locked:p.locked||null,...(p.rights?{rights:p.rights,rightsNote:p.rightsNote||null}:{}),stages,w:p.w,h:p.h,N:mm.N,colours:mm.colours,
   volumes:Object.fromEntries(Object.entries(mm.volumes).sort((a,b)=>b[1]-a[1]).map(([c,v])=>[c,{cells:v,name:PALETTE[c].name,hex:PALETTE[c].color}])),approvedAt:p.decidedAt||null,rows:p.rows});
  fs.writeFileSync(path.join(dir,name+'.png'),picturePng(p));
  rows.push({key:(p.locked?0:1)+p.id,row:`| **${p.id}** | ${by?'в раунде '+by:'свободна'} | ${p.locked?'закреплена за L'+p.locked:'пул'} | [${p.title}](${p.locked?'locked':'pool'}/${name}.png) | ${p.family||'—'} | ${p.direction||'—'} | v${p.version} | ${p.w}×${p.h} | ${mm.N} | ${mm.colours} | ${stages.join(', ')||'—'} |`});}
 rows.sort((a,b)=>a.key.localeCompare(b.key));const nUsed=pics.filter(p=>u[p.id]).length;
 fs.writeFileSync(path.join(APPROVED,'README.md'),`# Approved round pictures\n\nGenerated by \`node tools/rounds/pictures.mjs publish\` (approve, reject, replace and \`levels.mjs place\` run it). Do not edit by\nhand.\n\nEvery picture has a code, \`P####\`: its file name, its JSON's \`code\` and the number on \`sheet.png\`. A code is **free** until a placed\nlevel in \`content/rounds/levels/\` uses it, then **in a round** (\`usedBy\`: the level). Free now: **${pics.length-nUsed}**, in rounds: **${nUsed}**.\n\n- \`locked/P####.*\`: the pictures locked to levels 1–3 (rule 17 §4); only that level may use them.\n- \`pool/P####.*\`: every other approved picture. They are interchangeable between rounds: a code does not assign a\n  level. \`bloomlings-round-levels\` places each one by its measured class and the stage ranges it fits (Stages).\n- \`sheet.png\`: all of them; a green number is free, a grey one is in a round (#N: its level).\n\nEach JSON holds the code, state, matrix (\`rows\`, top first, \`.\` empty), size, cell count, colours and the volume of each\nmaterial.\n\n| Code | State | Use | Picture | Family | Direction | Version | Size | Cells | Colours | Stages |\n|---|---|---|---|---|---|---|---|---:|---:|---|\n${rows.map(r=>r.row).join('\n')}\n`);
 if(pics.length){sheet(pics.map(p=>({...p,label:String(p.seq),inUse:u[p.id]||null})),path.join(APPROVED,'sheet.png'),5);fs.rmSync(path.join(APPROVED,'sheet.md'),{force:true});}
 return pics.length;}
if(cmd==='next'){console.log(nextSeq(manifest()));}
else if(cmd==='render'){const b=await load(process.argv[3]);const m=manifest();let seq=+arg('--start',nextSeq(m));
 if(m.pictures.some(p=>p.seq>=seq&&p.seq<seq+b.pictures.length))throw Error('номера заняты: используй next или replace');
 b.name=b.name||path.basename(process.argv[3],'.mjs');for(const e of b.pictures){const pic=record(e,seq++,b);m.pictures.push(entryOf(pic));console.log(pic.id,pic.title,`${pic.w}×${pic.h}`,pic.N,'кл.',pic.colours,'цв.');}saveManifest(m);}
else if(cmd==='replace'){const b=await load(process.argv[4]),first=+String(process.argv[3]).replace(/^P/,'');b.name=b.name||path.basename(process.argv[4],'.mjs');
 // --all: the whole module, its pictures onto the numbers from <id> on, approved/ rebuilt once
 const jobs=flag('--all')?b.pictures.map((_,k)=>[pid(first+k),k]):[[pid(first),+arg('--index',0)]];
 for(const [id] of jobs)if(!picture(id))throw Error('нет '+id);
 const m=manifest();for(const [id,k] of jobs){const old=picture(id),pic=record({forLevel:old.forLevel,...tagsOf(old),...b.pictures[k]},old.seq,b,old.version+1,[...(old.history||[]),{version:old.version,title:old.title,status:old.status,note:old.note||null,rows:old.rows}]);
  m.pictures=m.pictures.filter(p=>p.id!==id).concat([entryOf(pic)]);console.log(pic.id,'v'+pic.version,pic.title,pic.N,'кл.',pic.colours,'цв.');}
 saveManifest(m);publish();}
else if(cmd==='check'){let bad=0;for(const id of idsFrom(process.argv.slice(3))){const p=picture(id);if(!p)continue;const r=check(p);if(!r.ok)bad++;
  console.log(`${r.ok?'OK ':'НЕТ'} ${r.id} L${r.forLevel} ${r.N} кл. ${r.colours} цв. (${r.size})${r.issues.length?' — '+r.issues.join('; '):''}${r.warn.length?' · '+r.warn.join('; '):''}`);}if(bad)process.exitCode=1;}
else if(cmd==='sheet'){let pics=idsFrom(process.argv.slice(3)).map(picture).filter(Boolean);
 // --by-level: a picture in a level is labelled by the level ("L23", its number small beside it) and the sheet goes by
 // level, the free ones after it by number
 if(flag('--by-level')){const lv=p=>p.usedBy?+String(p.usedBy).replace(/\D/g,''):null;pics=pics.map(p=>lv(p)?{...p,label:'L'+lv(p),inUse:p.id}:p).sort((a,b)=>(lv(a)??1e6+a.seq)-(lv(b)??1e6+b.seq));}
 const r=sheet(pics,arg('--out','content/rounds/pictures/sheets/sheet.png'),+arg('--columns',5));console.log(r.out,r.md,r.count,'картинок');}
else if(cmd==='approve'||cmd==='reject'){const m=manifest(),note=arg('--note');for(const id of idsFrom(process.argv.slice(3).filter(a=>a!=='--note'&&a!==note))){const p=picture(id);if(!p)continue;
  if(cmd==='approve'&&!check(p).ok)throw Error(id+' не проходит проверку правил — сначала исправить');
  p.status=cmd==='approve'?'approved':'rejected';p.note=note;p.decidedAt=new Date().toISOString().slice(0,10);
  if(cmd==='approve'&&p.forLevel<=3){const other=m.pictures.find(x=>x.id!==id&&x.status==='approved'&&picture(x.id).locked===p.forLevel);if(other)throw Error(`L${p.forLevel} уже закреплён за ${other.id}`);p.locked=p.forLevel;}
  if(cmd==='reject')delete p.locked;writeJSON(path.join(PICTURES,id+'.json'),p);
  m.pictures=m.pictures.filter(x=>x.id!==id).concat([entryOf(p)]);console.log(id,p.status);}saveManifest(m);console.log('approved/:',publish(),'утверждённых');}
else if(cmd==='verify'){const b=await load(process.argv[3]),range=v=>v?v.split(/[-–]/).map(Number):null;
 const cells=range(arg('--cells')),cols=range(arg('--colours')),target=arg('--target')?+arg('--target'):null,level=arg('--level')?+arg('--level'):null;let bad=0;
 const pics=b.pictures.map((e,k)=>{const err=validRows(e.rows);if(err){bad++;console.log(`НЕТ #${k+1} «${e.title}»: ${err}`);return null;}
  const p={...e,label:e.label||null,seq:e.forLevel||level||k+1,forLevel:e.forLevel||level||k+1,w:e.rows[0].length,h:e.rows.length,...measure(e)};
  const r=check(p),issues=[...r.issues],sum=Object.values(p.volumes).reduce((a,v)=>a+v,0),occupied=e.rows.join('').replace(/[.#b]/g,'').length;
  if(sum!==occupied)issues.push(`сумма объёмов ${sum} ≠ занятым клеткам ${occupied}`);
  if(cells&&(p.N<cells[0]||p.N>cells[1]))issues.push(`клеток ${p.N}, задано ${cells.join('–')}`);
  if(cols&&(p.colours<cols[0]||p.colours>cols[1]))issues.push(`цветов ${p.colours}, задано ${cols.join('–')}`);
  const fixed=FIXED_VOLUMES[p.forLevel],have=Object.values(p.volumes).sort((a,b)=>b-a);
  if(fixed&&have.join('/')!==fixed.join('/'))issues.push(`объёмы ${have.join('/')}, по §4 нужно ${fixed.join('/')}`);
  if(issues.length)bad++;
  console.log(`${issues.length?'НЕТ':'OK '} ${p.label||'#'+(k+1)} «${p.title}» L${p.forLevel} ${p.w}×${p.h}: ${p.N} кл., ${p.colours} цв.${target?` (цель ${target}, ${p.N-target>=0?'+':''}${p.N-target})`:''}${issues.length?' — '+issues.join('; '):''}${r.warn.length?' · '+r.warn.join('; '):''}`);
  console.log('    '+Object.entries(p.volumes).sort((a,b)=>b[1]-a[1]).map(([c,v])=>`${c} ${PALETTE[c].name} ${PALETTE[c].color} ${v}`).join(' · '));
  return p;}).filter(Boolean);
 const out=arg('--out');if(out&&pics.length)console.log(sheet(pics,out,+arg('--columns',5)).out);if(bad)process.exitCode=1;}
else if(cmd==='status'){const u=publish()&&usage(),want=flag('--free')?'free':flag('--used')?'used':null;
 for(const e of manifest().pictures.filter(e=>e.status==='approved')){const p=picture(e.id),by=u[e.id]||null;if(want&&(want==='free')===!!by)continue;
  console.log(e.id,(by?'в раунде '+by:'свободна').padEnd(16),(p.locked?'L'+p.locked+' закреплена':'пул').padEnd(13),String(e.N).padStart(5),'кл.',e.colours,'цв.',e.title);}}
else if(cmd==='tag'){const ids=idsFrom(process.argv.slice(3).filter((a,i,all)=>!a.startsWith('--')&&!(all[i-1]||'').startsWith('--')));const m=manifest();
 for(const id of ids){const p=picture(id);if(!p)continue;for(const k of TAGS){const v=arg('--'+k);if(v!==null)p[k]=v;}writeJSON(path.join(PICTURES,id+'.json'),p);
  m.pictures=m.pictures.filter(x=>x.id!==id).concat([entryOf(p)]);console.log(id,TAGS.map(k=>p[k]?`${k}=${p[k]}`:'').filter(Boolean).join(' · '));}
 saveManifest(m);publish();}
else if(cmd==='rights'){const note=arg('--owner'),clear=flag('--clear');if(!clear&&!(note&&note.trim()))throw Error('rights: нужно --owner "<слова владельца>" или --clear');
 const raw=process.argv.slice(3).filter((a,i,all)=>!a.startsWith('--')&&!(all[i-1]||'').startsWith('--owner'));if(!raw.some(a=>/^P?\d+$/.test(a)))throw Error('rights: нужны коды картинок (P0425 …)');
 const ids=idsFrom(raw);const m=manifest();
 for(const id of ids){const p=picture(id);if(!p)throw Error('нет '+id);
  if(clear){delete p.rights;delete p.rightsNote;delete p.rightsAt;}else Object.assign(p,{rights:'owner',rightsNote:note.trim(),rightsAt:new Date().toISOString().slice(0,10)});
  writeJSON(path.join(PICTURES,id+'.json'),p);m.pictures=m.pictures.filter(x=>x.id!==id).concat([entryOf(p)]);console.log(id,p.source||'—',clear?'права сняты':`права владельца: «${p.rightsNote}»`);}
 saveManifest(m);publish();}
else if(cmd==='remove'){const raw=process.argv.slice(3);if(!raw.length||raw.some(a=>!/^P?\d+$/.test(a)))throw Error('remove: нужны коды картинок (P0425 …)');
 const m=manifest(),u=usage(),gone=new Set(idsFrom(raw)),top=nextSeq(m)-1;
 for(const id of gone){const p=picture(id);if(!p)throw Error('нет '+id);if(u[id]||p.locked)throw Error(`${id} в уровне ${u[id]||p.locked}: не удаляется`);if(p.seq===top)throw Error(`${id} — последний номер: его получила бы новая картинка`);}
 for(const e of m.pictures)if(!gone.has(e.id)){const s=picture(e.id).scene;if(s&&gone.has(s.from))throw Error(`${e.id} сделана из ${s.from}`);}
 const rf=path.join(PICTURES,'removed.json'),rem=JSON.parse(fs.readFileSync(rf,'utf8'));for(const id of gone){const p=picture(id);rem.pictures.push({id,title:p.title,subject:p.subject||''});}writeJSON(rf,rem);
 for(const id of gone){fs.rmSync(path.join(PICTURES,id+'.json'));fs.rmSync(path.join(BANK,id+'.json'),{force:true});}
 m.pictures=m.pictures.filter(e=>!gone.has(e.id));saveManifest(m);console.log('удалено',gone.size,'· approved/:',publish(),'утверждённых');}
else if(cmd==='motifs'){const st=arg('--status','approved'),max=+arg('--max',3),pics=manifest().pictures.filter(e=>!st||st==='all'||e.status===st).map(e=>picture(e.id)).filter(Boolean);
 const hits={};for(const p of pics){const text=`${p.title} ${p.subject||''}`.toLowerCase();for(const m of motifsOf(p))(hits[m]=hits[m]||[]).push(p.id);}
 const rows=Object.entries(hits).sort((a,b)=>b[1].length-a[1].length);for(const [m,ids] of rows)console.log((ids.length>=max?'ХВАТИТ ':'       ')+m.padEnd(18),String(ids.length).padStart(3),ids.join(' '));
 console.log(`${pics.length} картинок (${st}); «ХВАТИТ» — мотив уже есть ${max}+ раз: не рисовать снова ни главным, ни заметной второй деталью, пока владелец не попросит`);}
else if(cmd==='publish'){console.log('approved/:',publish(),'утверждённых');}
else if(cmd==='list'){const st=arg('--status');for(const p of manifest().pictures.filter(p=>!st||p.status===st))console.log(p.id,p.status.padEnd(8),`L${p.forLevel}`.padEnd(6),`${p.w}×${p.h}`.padEnd(6),String(p.N).padStart(5),'кл.',p.colours,'цв.',p.usedBy?'→ '+p.usedBy:'',p.title);}
else if(cmd!=='noop'){console.log(fs.readFileSync(new URL(import.meta.url),'utf8').split('\n').filter(l=>l.startsWith('//')).join('\n'));}
