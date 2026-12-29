// Round levels from approved pictures (skill bloomlings-round-levels; rules: product/17_LEVEL_GENERATION_RULES.md
// §1, §3–§8, §10–§11, §13–§14).
//
// node tools/rounds/levels.mjs calendar <from> <to>        class, mechanic introduction and allowed mechanics per level
// node tools/rounds/levels.mjs build <pictureId…|--approved> [--classes Normal,Hard,"Super Hard"] [--candidates 64]
//      [--recipes none,links,hidden,links+hidden,bridge,…] [--seed 1] [--fresh: search again a combination already searched]
//      [--overlay up,left,right,two: on a wall the generator lays over the picture, lib.mjs wallOverlay; none = the
//      picture's own board] [--pairs Normal:links,Hard:bridge+links@up: only these class:recipe(@overlay side) pairs]
//      [--no-intro] [--accents auto|on|off: accents of 17 §6 (2026-11-01) painted as the level's recolouring, auto = every
//      Hard and Super Hard attempt and every third regular Normal attempt]
//      [--slot regular|after-hard|breather] [--want n] [--want-loss] [--minutes m] [--intro] [--max-colours n] [--legacy]: every non-bridge level of a
//      free picture is built by the generator's tuning (tune.mjs, README «The generator (2026-11-02)»): the model's blend, ≤ 5
//      quick tests, links under the forced limit, hidden pods / cells after the class; --legacy the old random blend
//      [--face x0,y0,x1,y1[;…]]: the picture's cells (y from the top) no well, shutter, bud or key may cover: the hero's face, after
//      a look at the built level (the builder cannot see a face)
//      [--channel-kind single]: a Super Hard with a water channel must decide (exactly one exit wins) and its class is
//      measured with that exit only (17 §5, the owner, 2026-11-05; evaluate's channelKind)
//      candidates for each picture, recipe and class: balance → queue → saved solution → random test → bank. Recipes put
//      the lead first (17 §7): none, links, hidden, bridge, links+hidden, hidden+links, bridge+links, bridge+hidden,
//      hidden+bridge, links+bridge, links+bridge+hidden, bridge+links+hidden; hidden cells (17 §8, 2026-11-01) as 'cells':
//      cells, links+cells, cells+links, bridge+cells, bridge+links+cells … (never with hidden); the latch with its acorn key
//      (17 §8, 2026-11-01) as 'latch': latch, links+latch, latch+links, latch+cells, links+cells+latch …; a board with a strip takes bridge recipes only,
//      a board without one the others
// node tools/rounds/levels.mjs place <from> <to> [--pick <level>:<candidate>,…]  fill calendar positions from the bank (variety rules),
//      write levels and cards, list what is still missing in content/rounds/needs.json; a position of an approved
//      mechanics plan (content/rounds/runs/<wave>/mechanics.json) takes only its planned recipe and bridge side; the wave's
//      pinned pictures (mechanics.json pin, reserved by rounds.mjs plan) go to their positions first; no two neighbouring
//      levels from one picture pack while another candidate fits (lib.mjs packOf); a franchise picture only with the
//      owner's rights (rights 'owner')
// node tools/rounds/levels.mjs unplace <from> <to>         put placed levels back into the bank (to place again)
// node tools/rounds/levels.mjs adopt <level> <preview.json> place a hand-built level (17 §13 «Кто строит уровни»: the
//      experiment's full.mjs output, checked by evaluate) on its calendar position and so lock it: place keeps it; its
//      picture must be approved, its class the calendar's and its recipe and bridge side the mechanics plan's
// node tools/rounds/levels.mjs bank                        the bank: candidates by picture and measured class
// node tools/rounds/levels.mjs card <level>                the level card (§14)
// node tools/rounds/levels.mjs checks [--shard i/n] [--levels] [--calm]  add missing checks (17 §5–§9, §13 layer B) to banked candidates and placed
//      levels (the §5 calm test only with --calm: place measures the candidates it weighs)
import fs from 'node:fs';import path from 'node:path';
import {franchiseBlocked,packOf,waveRange,siteChoice,ROUNDS,PICTURES,LEVELS,BANK,CODES,PALETTE,manifest,saveManifest,picture,readJSON,writeJSON,lid,pid,arg,flag,measure,stageOf,fitsStage,sizeBin,budget,columnsFor,classOf,slotOf,INTRO,MECH_RU,SUPPORTED,recipeAllowed,boardOf,usage,motifsOf,overlaid,bridgeSide,wallOverlay,planOf,fitsPlan,mechanicsPlans} from './lib.mjs';import {execFileSync} from 'node:child_process';
import {fitness} from './fitness.mjs';import {deltaE,labOf} from './colour-distance.mjs';
import {tuneJob,ZONES} from './tune.mjs';
import {GEN,breatherRecipeOk,BREATHER_ZONE,repeatClash,wideClash,medianPenalty,greedyQuota,MEDIAN} from './wave.mjs';
import {channelExits,channelCheck,winningExit,shutterCheck,budCheck,wellCheck,seedCheck,seedColumns,repairCheck,latchCheck,LATCH_DEPTH,LATCH_BEHIND,cellsHiddenAtStart,cellFairness,randomTest,quickShare,solve,fairness,strategies,rhythm,bridgeChoicesWin,bridgeChoices,greedy,greedyBeaten,openingTest,forcedShare,holdPod,hiddenMatters,bridgeSingle,bridgeLoss,pressure,calmTest,calmFails,calmBorderline,trapLinks,classKeep} from './measure.mjs';
// layer B of 17 §13: the bounds of the metrics of interest (content/rounds/quality.json)
const QUALITY=readJSON(path.join(ROUNDS,'quality.json'),{pressure:{min:{},games:30,mode:'soft'}});import {engine,rulesSync} from './engine.mjs';import {createRequire as _cr} from 'node:module';
// the engine synchronously (the latch timing runs inside candidate, which is synchronous)
const _req=_cr(import.meta.url),engineSync=()=>({R:_req('./engine/rules.cjs'),idle:_req('./engine/idle-rules.cjs')});
const cmd=process.argv[2];const CLASSES=['Normal','Hard','Super Hard'];
const rnd=seed=>{let s=seed>>>0||1;return()=>{s^=s<<13;s^=s>>>17;s^=s<<5;return(s>>>0)/4294967296;};};

// ---- §3: pods of each material ----
const FIXED={1:{split:[[26,26,26,25,25],[16,16,16],[5]]},2:{split:[[40,40,40],[33,32,32],[10,9],[4]]},3:{split:[[26,25,25],[24,23,23],[35,34],[26,25],[13],[2]]}};
const even=(v,k)=>Array.from({length:k},(_,i)=>Math.floor(v/k)+(i<v%k?1:0));
export function splitPods(volumes,W,level){
 if(FIXED[level]){const vs=Object.entries(volumes).sort((a,b)=>b[1]-a[1]),fx=FIXED[level].split.slice().sort((a,b)=>b.reduce((x,y)=>x+y)-a.reduce((x,y)=>x+y));
  if(vs.length!==fx.length||vs.some(([,v],i)=>fx[i].reduce((x,y)=>x+y)!==v))return {error:`объёмы цветов не совпадают с §4 для уровня ${level}`};
  return {pods:vs.flatMap(([c],i)=>fx[i].map(n=>({color:c,count:n})))};}
 const k={};for(const [c,v] of Object.entries(volumes)){if(v<20)k[c]=1;else{const max=Math.min(60,Math.ceil(v/2));k[c]=Math.max(2,Math.ceil(v/max),v>=60?3:0);}}
 const [lo,hi]=budget(W),P=()=>Object.values(k).reduce((a,b)=>a+b,0);
 // more pods inside the budget: the colour with the largest average pod first, never below ~8 per pod (§3)
 while(P()<lo){const c=Object.keys(k).filter(c=>volumes[c]/(k[c]+1)>=8&&!(volumes[c]<20&&k[c]>=2)).sort((a,b)=>volumes[b]/k[b]-volumes[a]/k[a])[0];if(!c)break;k[c]++;}
 if(P()>hi)return {error:`минимум подов ${P()} больше бюджета ${lo}–${hi} по W=${W}`};
 if(P()<lo)return {error:`подов ${P()} меньше бюджета ${lo}–${hi}: цвета слишком мелкие для этой площади`};
 return {pods:Object.entries(k).flatMap(([c,n])=>even(volumes[c],n).map(x=>({color:c,count:x})))};}
export function checkPods(pods,volumes){const errs=[];const sum={};for(const p of pods){sum[p.color]=(sum[p.color]||0)+p.count;if(!(Number.isInteger(p.count)&&p.count>=1&&p.count<=60))errs.push(`под ${p.color}${p.count} вне 1–60`);}
 for(const [c,v] of Object.entries(volumes)){if(sum[c]!==v)errs.push(`баланс ${c}: поды ${sum[c]||0} ≠ работа ${v}`);const ps=pods.filter(p=>p.color===c);
  if(v>=20){if(ps.length<2)errs.push(`${c}: объём ${v} ≥ 20 требует минимум 2 пода`);const max=Math.min(60,Math.ceil(v/2));if(ps.some(p=>p.count>max))errs.push(`${c}: под больше ${max}`);}
  else if(ps.length>2)errs.push(`${c}: объём ${v} < 20 — не больше 2 подов`);}
 return errs;}

// ---- access depth of each cell: how many coloured cells stand between it and the entry (0-1 search) ----
// a bridge site counts as a path here (one bridge is built before the far bank opens); `only` keeps one bridge, so the
// queue is ordered for that bridge and the other one opens the far bank in a less handy order (a real choice); a well
// (board.wells, 17 §8 «Drop Колодец», 2026-12-27) is a wall here: it opens only with its last delivery
function depths(board,only=null){const {w,h,rowsBottomFirst:rows,entries}=board,sites=new Set((board.hero?board.hero.choices:[]).filter((c,i)=>only===null||i===only).map(c=>c.cell)),g=[...rows.join('')].map((ch,i)=>sites.has(i)?'.':ch).join(''),d=new Float64Array(w*h).fill(Infinity),dq=[],well=new Set(wellCells(board));
 for(const e of entries){d[e]=0;dq.push(e);}
 while(dq.length){const c=dq.shift(),x=c%w,y=Math.floor(c/w);for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(u<0||v<0||u>=w||v>=h)continue;const n=v*w+u,ch=g[n];if(ch==='#'||well.has(n))continue;
  const cost=CODES.includes(g[c])?1:0,nd=d[c]+cost;if(nd<d[n]){d[n]=nd;cost?dq.push(n):dq.unshift(n);}}}
 return {d,g};}

// with a water channel (17 §8): the access depth when exit `exit` is chosen the moment the spring is reached: a cell is
// reached either from the entries or, after the spring's depth, from the exit (depth from the exit as an entry)
export function channelDepths(board,exit,only=null){const a=depths(board,only),ch=board.channel,ds=a.d[ch.spring];if(!(ds<Infinity))return a;
 const b=depths({...board,entries:[ch.exits[exit].cell]},only),d=a.d.map((x,i)=>Math.min(x,ds+b.d[i]));return {d,g:a.g};}
// ---- doses (§7, §9): ranges by class and role; a small queue (< 16 pods) has its own table ----
// hidden cells ('cells', 17 §8 «Скрытые клетки», 2026-11-01): shares of N (the colour cells), counting only the cells still
// hidden after the start reveal; the small-queue table (P < 16) gives them the lead range
const DOSE_T={links:{lead:[[.1,.3],[.2,.45],[.35,.6]],add:[[.05,.15],[.1,.2],[.15,.25]]},hidden:{lead:[[.05,.15],[.1,.25],[.15,.35]],add:[[.05,.1],[.05,.1],[.05,.15]]},
 cells:{lead:[[.05,.1],[.1,.2],[.15,.3]],add:[[.05,.08],[.05,.08],[.05,.08]]}};
// latch + acorn key (17 §7 table, §8; the owner's amendment of 2026-11-03): counts of latch/key pairs, Normal 1, Hard 2–3,
// Super Hard exactly 3, lead and additional alike; a small queue 1
const LATCH_T={lead:[[1,1],[2,3],[3,3]],add:[[1,1],[2,3],[3,3]]};
// wooden shutters (17 §7 table, §8 «Twig Деревянные створки», the owner, 2026-11-05): objects, lead Normal 1, Hard 1–2,
// Super Hard 2–3, an additional one 1; a small queue 1. Their area and counters: SHUTTER below. The water channel (17 §7,
// §8 «Drop Водный канал») is always one channel with two exits.
export const SHUTTER_T={lead:[[1,1],[1,2],[2,3]],add:[[1,1],[1,1],[1,1]]};
// Bloom's closed bud (17 §7 table, §8 «Bloom Закрытый бутон», §9, the owner, 2026-12-24): objects as the shutters, lead
// Normal 1, Hard 1–2, Super Hard 2–3, an additional one 1, an introduction 1; a small queue 1. Area and counters: BUD below.
// Drop's well (17 §7 table, §8 «Drop Колодец», §9, the owner, 2026-12-27): Normal 1, Hard and Super Hard 1–2, an additional
// one 1, an introduction 1; a small queue 1. Its deliveries and place: WELL below.
export const WELL_T={lead:[[1,1],[1,2],[1,2]],add:[[1,1],[1,1],[1,1]]};
export const BUD_T={lead:[[1,1],[1,2],[2,3]],add:[[1,1],[1,1],[1,1]]};
// Bloom's seed (17 §7 table, §8 «Bloom Семечко», §9, the owner, 2026-12-28): Normal and Hard 1, Super Hard 1–2, an additional
// one 1, an introduction 1; a small queue 1. Its parent, its capsule and its two columns: SEED, pickSeeds below.
export const SEED_T={lead:[[1,1],[1,1],[1,2]],add:[[1,1],[1,1],[1,1]]};
function doseRange(m,cls,role,P,N=0){const i=CLASSES.indexOf(cls);
 if(m==='latch')return P<16?[1,1]:LATCH_T[role][i].slice();
 if(m==='shutters')return P<16?[1,1]:SHUTTER_T[role][i].slice();
 if(m==='bud')return P<16?[1,1]:BUD_T[role][i].slice();
 if(m==='well')return P<16?[1,1]:WELL_T[role][i].slice();
 if(m==='seed')return P<16?[1,1]:SEED_T[role][i].slice();
 if(m==='canal'||m==='repair')return [1,1];
 if(m==='cells'){const [a,b]=DOSE_T.cells[P<16?'lead':role][i];return [Math.ceil(a*N),Math.floor(b*N)];}
 if(P<16)return m==='hidden'?[[1,2],[2,3],[3,4]][i]:m==='links'?[[2,2],[4,4],[4,6]][i]:[1,1];
 const T=DOSE_T;
 if(!T[m])return [1,1];const [a,b]=T[m][role][i];return [Math.ceil(a*P),Math.floor(b*P)];}
// the roles of a recipe's pod mechanics (17 §7): the difficulty is the pods' (the owner, 2026-10-30), so a bridge takes no
// part: the pod mechanics get the doses of the recipe without it (links lead, hidden never leads after a bridge)
function podRoles(types){const pod=types.filter(m=>m!=='bridge'),bridge=pod.length<types.length;
 return {count:pod.length,role:m=>(bridge&&m==='hidden')||pod.indexOf(m)>0?'add':'lead',first:m=>pod.indexOf(m)===0};}
// the doses of a recipe as shares of P (17 §7, a queue of 16+ pods), for the wave plan's breakdown: the lead its range
// (three pod types: its lower half), an additional one its minimum (alone after a bridge: its range), a bridge one choice
// of two sites
export function doseShares(recipe,cls){const types=recipe==='none'?[]:recipe.split('+'),i=CLASSES.indexOf(cls),pr=podRoles(types);
 if(types.length>=4){const d=doses(recipe,cls,cls==='Super Hard'?28:24,false),q=QUARTET.links;return types.map(m=>m==='links'&&cls==='Super Hard'&&types.includes('latch')?{m,role:pr.role(m),range:q.slice()}:{m,role:pr.role(m),count:m==='links'?d[m].map(x=>x/2):d[m]||[1,1]});}
 return types.map(m=>{if(m==='canal'||m==='repair')return {m,role:pr.role(m),count:[1,1]};
  if(m==='shutters'||m==='bud'||m==='well'||m==='seed'){const role=pr.role(m);let [a,b]=(m==='bud'?BUD_T:m==='well'?WELL_T:m==='seed'?SEED_T:SHUTTER_T)[role][i];if(!pr.first(m))b=a;else if(role==='lead'&&pr.count>=3)b=Math.floor((a+b)/2);return {m,role,count:[a,b]};}
  if(m==='latch'){const role=pr.role(m);let [a,b]=LATCH_T[role][i];if(!pr.first(m))b=a;else if(role==='lead'&&pr.count>=3)b=Math.floor((a+b)/2);return {m,role,count:[a,b]};}
  if(!DOSE_T[m])return {m,role:'lead',choice:1};const role=pr.role(m);let [a,b]=DOSE_T[m][role][i];if(!pr.first(m))b=a;else if(role==='lead'&&pr.count>=3)b=(a+b)/2;return {m,role,range:[a,b]};});}
export {doses};
// Four types at once (17 §7 «Редкие сочетания четырёх типов», built since 2026-12-28 for L500): only the compositions listed
// here, each with the small doses of its row, which go before every other range and before the limit of two or three types;
// the rest of 17 §7's six are refused until a plan asks for one. «Связки + скрытые поды + засов + створки»: 2 pairs, 1–2
// hidden pods, one latch with its key, one shutter on 2–4 % N with the class's lowest counter, 24–48 pods; a Super Hard its
// stronger form: 28–48 pods, 20–30 % of them linked, one hidden pod. «Семечко + связки + скрытый под + бутон» (2026-12-29,
// for the plan of L501–L550): one seed with a capsule of 10–25, one pair, one hidden pod outside the two columns, one bud on
// 2–4 % N opening at 10–20 % W, 24–48 pods in every class. At most one level of four types in any 20 (audit.mjs).
export const QUARTET={sets:[['hidden','latch','links','shutters'],['bud','hidden','links','seed']],pods:{Normal:[24,48],Hard:[24,48],'Super Hard':[28,48]},links:[.2,.3],shutterArea:[.02,.04],colours:9,window:20};
export const quartetOf=types=>{const t=(types||[]).filter(x=>x&&x!=='none');return t.length===4&&QUARTET.sets.some(q=>q.every(m=>t.includes(m)));};
function quartetDoses(types,cls,P){if(!quartetOf(types))return {error:`четыре типа ${types.join('+')}: такого состава сборщик не строит (§7)`};
 if(types.includes('seed')){const [lo,hi]=QUARTET.pods.Normal,out={seed:[1,1],links:[2,2],hidden:[1,1],bud:[1,1]};if(P<lo||P>hi)out.error=`четыре типа: подов ${P}, нужно ${lo}–${hi} (§7)`;return out;}
 const strong=cls==='Super Hard',[lo,hi]=QUARTET.pods[cls],out={links:strong?[2*Math.ceil(QUARTET.links[0]*P/2),2*Math.floor(QUARTET.links[1]*P/2)]:[4,4],hidden:strong?[1,1]:[1,2],latch:[1,1],shutters:[1,1]};
 if(P<lo||P>hi)out.error=`четыре типа: подов ${P}, нужно ${lo}–${hi} для ${cls} (§7)`;return out;}
// what 17 §7 asks of the four types together (dosesOk, audit.mjs): the hidden pods not behind the latch; the key reached and
// the shutter opened without each other: with the shutter a wall the key still has a way, and the pods before the latch hold
// the shutter's whole counter; at most nine materials; the seed's parent and capsule single and
// open, the hidden pod outside the two columns it may be planted in (the choice rests on what the player sees there)
export function quartetErrors(level){const errs=[],behind=new Set((level.latches||[]).flatMap(l=>level.tray[l.column].slice(l.depth)));
 if(level.pods.some((p,i)=>p.mystery&&behind.has(i)))errs.push('четыре типа: скрытый под за засовом (§7)');
 const dw=depthsWith(level,shutterCells(level));if((level.latches||[]).some(l=>!(dw[l.key]<Infinity)))errs.push('четыре типа: к ключу не пройти, пока закрыты створки (§7)');
 for(const s of level.shutters||[]){const free=level.pods.reduce((n,p,i)=>n+(p.color===s.material&&!behind.has(i)?p.count:0),0);if(free<s.count)errs.push(`четыре типа: материал створок ${s.material} заперт за засовом (${free} из ${s.count}, §7)`);}
 for(const q of level.seeds||[]){if([q.parent,q.child].some(i=>level.pods[i].group||level.pods[i].mystery))errs.push('четыре типа: семечко в связке или скрыто (§7)');
  if(q.columns.some(c=>level.tray[c].some(i=>level.pods[i].mystery)))errs.push('четыре типа: скрытый под в колонке посадки (§7)');}
 const k=new Set(level.pods.map(p=>p.color)).size;if(k>QUARTET.colours)errs.push(`четыре типа: материалов ${k}, не больше ${QUARTET.colours} (§7)`);return errs;}
// recipe → concrete doses: one type uses its full range, two types: the additional at its minimum, three: the lead in
// the lower half (§7); the introduction levels use the minimum teaching doses (§9)
// the dose cycle of 17 §7 (the owner's amendment of 2026-10-27): the lead dose sits at these places of its range
export const DOSE_CYCLE=[.5,.8,.4,.7,1,.6];
// the dose place a banked candidate was built for, read back from its attempt number (P####-…-k)
export const posOf=(id,recipe,intro)=>{if(intro||(recipe||'none')==='none')return null;const k=+String(id).split('-').pop();return Number.isInteger(k)?DOSE_CYCLE[k%DOSE_CYCLE.length]:null;};
// N: the colour cells of the board (the doses of hidden cells are shares of N)
// breather (17 §5 «Передышка», the owner, 2026-11-02): its link dose is one plain pair
function doses(recipe,cls,P,intro,N=0,{breather=false}={}){const types=recipe==='none'?[]:recipe.split('+'),out={},pr=podRoles(types);if(types.length>=4&&recipeAllowed(recipe))return quartetDoses(types,cls,P);
 // hidden pods and hidden cells never on one level (17 §8, the owner, 2026-11-01)
 if(!recipeAllowed(recipe))out.error='скрытые поды и скрытые клетки не бывают на одном уровне (§8)';
 types.forEach(m=>{if(m==='bridge'){out.bridge=1;return;}const role=pr.role(m),j=pr.first(m)?0:1;let [a,b]=doseRange(m,cls,role,P,N);
  // the engine plays at most six hidden (depth) pods
  if(m==='hidden'){a=Math.min(a,6);b=Math.min(b,6);}
  // teaching doses (§9): 1 pair of links, 2–3 hidden pods (the owner's second amendment of 2026-10-27)
  // an additional mechanic takes the minimum admissible dose of its range: for links the smallest even count in it (pairs,
  // §7: 10 % of 24 pods is 2.4 → 3 → 4 participants, still inside 10–20 %)
  // 5–10 really hidden cells on a hidden-cell introduction (§9); one latch with its key on a latch introduction
  // latches keep their whole count range in any role (the owner's amendment of 2026-11-03: Hard 2–3, Super Hard 3)
  if(intro){if(m==='hidden'){a=2;b=3;}else if(m==='cells'){a=5;b=10;}else a=b=m==='links'?2:1;}else if(m==='latch'){}else if(j>0){if(m==='links')a+=a%2;b=a<=b?a:b;}else if(role==='lead'&&pr.count>=3){b=Math.floor((a+b)/2);}
  if(m==='links'){a+=a%2;b-=b%2;}if(breather&&m==='links')a=b=2;if(a>b)out.error=`нет целых доз ${m} для ${cls} при P=${P}`;out[m]=[a,b];});
 return out;}
// the colour cells of a level's board (N)
export const cellsOf=level=>{let n=0;for(const ch of level.rowsBottomFirst.join(''))if(CODES.includes(ch))n++;return n;};
// the work of a level's board (17 §3: W = N + E + D): its colour cells and the deliveries of its wells, of one material or
// of all; the counters of shutters, buds and the repair are shares of it
export const workOf=(level,material=null)=>{let n=0;for(const ch of level.rowsBottomFirst.join(''))if(material===null?CODES.includes(ch):ch===material)n++;for(const o of level.wells||[])if(material===null||o.material===material)n+=o.count;return n;};
export function dosesOk(level,cls,{breather=false}={}){const P=level.pods.length,hidden=level.pods.filter(p=>p.mystery).length,linked=level.pods.filter(p=>p.group).length,types=(level.recipe||'none')==='none'?[]:level.recipe.split('+');
 const d=doses(level.recipe||'none',cls,P,false,cellsOf(level),{breather});if(d.error)return d.error;
 if(types.includes('cells')!==!!(level.hiddenCells&&level.hiddenCells.length))return 'рецепт и скрытые клетки не совпадают';
 if(types.includes('cells')){const k=cellsHiddenAtStart(level);if(k<d.cells[0]||k>Math.max(d.cells[1],d.cells[0]))return `скрытых клеток после стартового раскрытия ${k} вне ${d.cells.join('–')} для ${cls}`;}
 if(types.includes('links')&&(linked<d.links[0]||linked>Math.max(d.links[1],d.links[0])))return `связанных ${linked} вне ${d.links.join('–')} для ${cls}`;
 if(types.includes('hidden')&&(hidden<d.hidden[0]||hidden>Math.max(d.hidden[1],d.hidden[0])))return `скрытых ${hidden} вне ${d.hidden.join('–')} для ${cls}`;
 // latch + key (17 §7, §8): the recipe and the level's latches agree, their count in the dose for the class and role
 {const nl=(level.latches||[]).length;if(types.includes('latch')!==(nl>0))return 'рецепт и засовы не совпадают';
  if(types.includes('latch')&&(nl<d.latch[0]||nl>Math.max(d.latch[1],d.latch[0])))return `засовов ${nl} вне ${d.latch.join('–')} для ${cls}`;}
 // the water channel (17 §7, §8): the recipe and the level's channel agree (one channel, two exits: R.validate)
 if(types.includes('canal')!==!!level.channel)return 'рецепт и канал не совпадают';
 // wooden shutters (17 §7, §8): the recipe and the level's shutters agree, their number in the dose, each counter of its
 // material's work in the class range (a multiple of 5, at least 10, the material at least 40 units)
 {const sh=level.shutters||[];if(types.includes('shutters')!==(sh.length>0))return 'рецепт и створки не совпадают';
  if(sh.length){if(sh.length<d.shutters[0]||sh.length>Math.max(d.shutters[1],d.shutters[0]))return `створок ${sh.length} вне ${d.shutters.join('–')} для ${cls}`;
   const bad=shutterCountErrors(level,cls,{special:quartetOf(types)});if(bad.length)return bad[0];}}
 // Bloom's closed bud (17 §7, §8): the recipe and the level's buds agree, their number in the dose, each counter of all the
 // work W and their area of N in the class range for its role (an additional one the lowest counter; three types the lead's
 // lower half), and with shutters the combined closed area at most 15 / 20 / 25 % N
 {const bs=level.buds||[];if(types.includes('bud')!==(bs.length>0))return 'рецепт и бутоны не совпадают';
  if(bs.length){if(bs.length<d.bud[0]||bs.length>Math.max(d.bud[1],d.bud[0]))return `бутонов ${bs.length} вне ${d.bud.join('–')} для ${cls}`;
   const role=podRoles(types).role('bud'),o={special:budSpecial(types),half:budHalf(types)},bad=[...budCountErrors(level,cls,role,o),...budAreaErrors(level,cls,role,o)];if(bad.length)return bad[0];}
  const ca=closedAreaError(level,cls,{special:budSpecial(types)});if(ca)return ca;}
 // Drop's well (17 §7, §8, 2026-12-27): the recipe and the level's wells agree, their number in the dose, their deliveries
 // in the class range of N for the role
 {const ws=level.wells||[];if(types.includes('well')!==(ws.length>0))return 'рецепт и колодцы не совпадают';
  if(ws.length){if(ws.length<d.well[0]||ws.length>Math.max(d.well[1],d.well[0]))return `колодцев ${ws.length} вне ${d.well.join('–')} для ${cls}`;
   const pw=podRoles(types),bad=wellErrors(level,cls,pw.role('well'),{half:wellHalf(types)});if(bad.length)return bad[0];}}
 // Twig's repair (17 §8): the recipe and the level's repair agree, its count by class and role
 if(types.includes('repair')!==!!level.repair)return 'рецепт и ремонт не совпадают';
 if(level.repair){const bad=repairCountErrors(level,cls,podRoles(types).role('repair'));if(bad.length)return bad[0];}
 // Bloom's seed (17 §7, §8, 2026-12-28): the recipe and the level's seeds agree, their number in the dose, each capsule's quota
 {const sd=level.seeds||[];if(types.includes('seed')!==(sd.length>0))return 'рецепт и семечки не совпадают';
  if(sd.length){if(sd.length<d.seed[0]||sd.length>Math.max(d.seed[1],d.seed[0]))return `семечек ${sd.length} вне ${d.seed.join('–')} для ${cls}`;
   const bad=seedErrors(level,{special:types.length>=4});if(bad.length)return bad[0];}}
 // a Normal takes two types, three when one is the latch (the owner's amendment of 2026-11-03: keys, links and hidden)
 if(quartetOf(types)){const bad=quartetErrors(level);if(bad.length)return bad[0];}
 const max=quartetOf(types)?4:cls==='Normal'&&!types.includes('latch')?2:3;if(types.length>max)return `типов ${types.length} больше ${max} для ${cls}`;if(P<16&&types.length>1)return 'очередь меньше 16 подов — только один тип';return null;}

// ---- one candidate: order pods by access depth with noise, deal them into columns, add the recipe's mechanics ----
// a water channel (17 §8): the queue is ordered for one exit (opts.exit, else drawn), as if that exit were chosen as soon as
// the spring is reached (channelDepths), so the pods of its region come earlier and with the other exit they wait
export function candidate(pic,board,base,cols,recipe,cls,seed,intro,pos=null,opts={}){const r=rnd(seed),intended=recipe.includes('bridge')&&board.hero?(k=>Number.isInteger(opts.intended)?opts.intended:k)(Math.floor(r()*board.hero.choices.length)):null,pods=base.map(p=>({...p}));
 const exitOf=board.channel?(Number.isInteger(opts.exit)?opts.exit:Math.floor(r()*board.channel.exits.length)):null,{d,g}=exitOf!==null?channelDepths(board,exitOf,intended):depths(board,intended);
 const byColour={};for(let i=0;i<g.length;i++)if(CODES.includes(g[i]))(byColour[g[i]]=byColour[g[i]]||[]).push(d[i]);
 // a well's deliveries are work at its edge (17 §8 «Drop Колодец»)
 for(const [m,x,k] of wellWork(board,d))for(let q=0;q<k;q++)(byColour[m]=byColour[m]||[]).push(x);
 const maxD=Math.max(1,...Object.values(byColour).flat());
 for(const [c,ds] of Object.entries(byColour)){ds.sort((a,b)=>a-b);const ps=pods.filter(p=>p.color===c);let k=0;for(const p of ps){const slice=ds.slice(k,k+p.count);k+=p.count;p.key=slice.reduce((a,b)=>a+b,0)/slice.length/maxD;}}
 // a bridge that alone is the solution (§8, from the second introduction): pods whose cells are near the intended bridge
 // but far from the other one come earlier, so with the other bridge their pods wait in places without work and jam
 // (every non-introduction bridge level needs one deciding bridge, so it always leans; an introduction in 60 % of candidates)
 let lean=0;if(intended!==null&&board.hero.choices.length>1&&(r()<.6||!intro)){lean=.5+2.5*r();const o=depths(board,1-intended).d,byO={};
  for(let i=0;i<g.length;i++)if(CODES.includes(g[i]))(byO[g[i]]=byO[g[i]]||[]).push(o[i]);for(const [m,x,k] of wellWork(board,o))for(let q=0;q<k;q++)(byO[m]=byO[m]||[]).push(x);
  for(const [c,ds] of Object.entries(byO)){ds.sort((a,b)=>a-b);let k=0;for(const p of pods.filter(p=>p.color===c)){const sl=ds.slice(k,k+p.count);k+=p.count;p.keyO=sl.reduce((a,b)=>a+b,0)/sl.length/maxD;}}}
 // a deciding water channel (a hand Super Hard, channelKind single, the owner, 2026-11-05): as the deciding bridge above, the
 // pods whose cells are near the chosen exit's region but far when the other exit is chosen come earlier, so with the other
 // exit they wait in places without work and jam (opts.channelLean; no draw is made without it, other builds unchanged)
 if(exitOf!==null&&opts.channelLean&&board.channel.exits.length>1){lean=.5+2.5*r();const o=channelDepths(board,1-exitOf,intended).d,byO={};
  for(let i=0;i<g.length;i++)if(CODES.includes(g[i]))(byO[g[i]]=byO[g[i]]||[]).push(o[i]);for(const [m,x,k] of wellWork(board,o))for(let q=0;q<k;q++)(byO[m]=byO[m]||[]).push(x);
  for(const [c,ds] of Object.entries(byO)){ds.sort((a,b)=>a-b);let k=0;for(const p of pods.filter(p=>p.color===c)){const sl=ds.slice(k,k+p.count);k+=p.count;p.keyO=sl.reduce((a,b)=>a+b,0)/sl.length/maxD;}}}
 const sigma=opts.sigma??{Normal:.06,Hard:.16,'Super Hard':.26}[cls];
 for(const p of pods){const z=Math.sqrt(-2*Math.log(r()+1e-9))*Math.cos(2*Math.PI*r());p.order=p.key-lean*Math.max(0,(p.keyO??p.key)-p.key)+sigma*z;}
 // Normal blends a little towards the reverse access order too, so its random test lands in 50–75 % (§5, median 50–60 %)
 // (a bridge level leans to its intended bridge instead; a split search, bridge-scene.mjs, may still steer it with opts.t)
 // (the generator's tuning, tune.mjs, gives t for every Normal, an introduction and a breather too)
 if(cls==='Normal'&&(!intro||opts.t!=null)&&(!lean||opts.t!=null)){const t0=r(),t=opts.t??t0;for(const p of pods)p.order=(1-t)*p.order+t*(1-p.key);}
 // harder classes (§6.1): the queue is blended between the access order and its reverse by t, drawn per candidate, so
 // outer colours move deeper and inner ones come earlier and wait in places; a careless tap jams the places. The
 // measured class decides where a candidate may go (§5), the saved solution proves it stays winnable.
 // (opts.tStrong: a split search, bridge-scene.mjs, steers this blend by the shares it measures)
 if(cls!=='Normal'){const t=opts.tStrong??(cls==='Hard'?.25+.65*r():.45+.55*r());for(const p of pods)p.order=(1-t)*p.order+t*(1-p.key);}
 const ord=pods.map((p,i)=>i).sort((a,b)=>pods[a].order-pods[b].order),tray=Array.from({length:cols},()=>[]);
 for(let i=0;i<ord.length;i+=cols){const row=ord.slice(i,i+cols),cs=[...Array(cols).keys()].sort(()=>r()-.5).sort((a,b)=>tray[a].length-tray[b].length);row.forEach((p,j)=>tray[cs[j]].push(p));}
 // a bridge scene (bridge-scene.mjs; opts.gate = a row of the tray, the owner, 2026-10-28: "подшаманить с лотами в
 // начале, чтобы был только один выигрышный мост"): the strip right behind the other bridge is a gate of one colour; that
 // colour's pods (but its first one when the colour also lies on the near bank, where that pod clears its bed) stand at least that deep, so with the other
 // bridge the places fill with pods that find no work before the gate's pods come up
 if(opts.gate&&intended!==null&&board.hero.choices.length===2){const o=board.hero.choices[1-intended],gc=g[2*o.cell-o.anchor];
  if(CODES.includes(gc)){const d0=depths(board,-1).d,nearHas=[...g].some((ch,i)=>ch===gc&&d0[i]<Infinity),late=pods.map((p,i)=>i).filter(i=>pods[i].color===gc).sort((a,b)=>pods[a].key-pods[b].key).slice(nearHas?1:0);
   for(const i of late){const c=tray.findIndex(st=>st.includes(i)),k=tray[c].indexOf(i);if(k>=opts.gate)continue;
    const to=[];tray.forEach((st,c2)=>st.forEach((q,k2)=>{if(k2>=opts.gate&&pods[q].color!==gc)to.push([c2,k2]);}));if(!to.length)break;
    const [c2,k2]=to[Math.floor(r()*to.length)];[tray[c][k],tray[c2][k2]]=[tray[c2][k2],tray[c][k]];}
   // opts.delay (a row): the pods of the other bridge's approach (its anchor's colour) stand at least that deep, so the
   // winning bridge tends to be offered first and the other one later, in part of the games
   const wc=g[o.anchor];if(opts.delay&&CODES.includes(wc)&&wc!==gc)for(const i of pods.map((p,i)=>i).filter(i=>pods[i].color===wc)){const c=tray.findIndex(st=>st.includes(i)),k=tray[c].indexOf(i);if(k>=opts.delay)continue;
    const to=[];tray.forEach((st,c2)=>st.forEach((q,k2)=>{if(k2>=opts.delay&&k2<opts.gate&&pods[q].color!==gc&&pods[q].color!==wc)to.push([c2,k2]);}));if(!to.length)break;
    const [c2,k2]=to[Math.floor(r()*to.length)];[tray[c][k],tray[c2][k2]]=[tray[c2][k2],tray[c][k]];}}}
 // opts.expose (a split search for a single deciding bridge, bridge-scene.mjs): a pod of the other bridge's approach colour
 // stands in the second row, so random games also clear that approach first in part of the games (17 §8: both sites
 // reachable at the choice; measure.mjs bridgeSingle)
 if(opts.expose&&intended!==null&&board.hero.choices.length===2){const o=board.hero.choices[1-intended],wc=g[o.anchor],gc=g[2*o.cell-o.anchor];
  if(CODES.includes(wc)&&wc!==gc&&!tray.some(st=>st.slice(0,2).some(p=>pods[p].color===wc))){const i=pods.map((p,i)=>i).filter(i=>pods[i].color===wc).sort((a,b)=>pods[a].key-pods[b].key)[0];
   const cs=[...Array(cols).keys()].filter(c=>tray[c].length>=2);if(i!==undefined&&cs.length){const c=tray.findIndex(st=>st.includes(i)),k=tray[c].indexOf(i),c2=cs[Math.floor(r()*cs.length)];[tray[c2][1],tray[c][k]]=[tray[c][k],tray[c2][1]];}}}
 // accents (17 §6 «Акценты для давления на места», the owner, 2026-11-01; opts.accents = the accent materials): each accent
 // pod stands in an early or middle row (the second row to the middle of the tray), so it comes up before its few deep
 // cubes are reachable and holds a place while the rest is played
 if(opts.accents&&opts.accents.length){const acc=new Set(opts.accents),rows=Math.max(...tray.map(t=>t.length)),lo=1,hi=Math.max(1,Math.floor((rows-1)/2));
  for(const i of pods.map((p,i)=>i).filter(i=>acc.has(pods[i].color))){const c=tray.findIndex(st=>st.includes(i)),k=tray[c].indexOf(i);if(k>=lo&&k<=hi)continue;
   const to=[];tray.forEach((st,c2)=>st.forEach((q,k2)=>{if(k2>=lo&&k2<=hi&&!acc.has(pods[q].color))to.push([c2,k2]);}));if(!to.length)break;
   const [c2,k2]=to[Math.floor(r()*to.length)];[tray[c][k],tray[c2][k2]]=[tray[c2][k2],tray[c][k]];}}
 // §6: at the start at least one visible launch has reachable work; else the shallowest pod swaps with a column's top
 const frontier=new Set();for(let i=0;i<g.length;i++)if(CODES.includes(g[i])&&d[i]===0)frontier.add(g[i]);
 if(!tray.some(st=>st.length&&frontier.has(pods[st[0]].color))){const best=ord.filter(i=>frontier.has(pods[i].color)).sort((a,b)=>pods[a].key-pods[b].key)[0];
  if(best!==undefined){const c=Math.floor(r()*cols),[bc,bi]=(()=>{for(let k=0;k<cols;k++){const j=tray[k].indexOf(best);if(j>=0)return [k,j];}})();[tray[c][0],tray[bc][bi]]=[tray[bc][bi],tray[c][0]];}}
 // §6 (the owner's second amendment of 2026-10-27): a Normal keeps a pod of a deep colour (no reachable cell at the
 // start) in the first two rows, so it holds a place until its work opens; the shallowest deep pod moves up to row 2
 // (opts.noHold: a breather or the first Normal after a Hard, 17 §5, needs none)
 if(cls==='Normal'&&!intro&&!opts.noHold&&!pic.locked&&!tray.some(st=>st.slice(0,2).some(p=>!frontier.has(pods[p].color)))){
  const deep=[];tray.forEach((st,c)=>st.forEach((p,row)=>{if(row>=2&&!frontier.has(pods[p].color))deep.push([c,row]);}));deep.sort((a,b)=>pods[tray[a[0]][a[1]]].key-pods[tray[b[0]][b[1]]].key);
  const cs=[...Array(cols).keys()].filter(c=>tray[c].length>=2);if(deep.length&&cs.length){const [dc,dr]=deep[0],c=cs[Math.floor(r()*cs.length)];[tray[c][1],tray[dc][dr]]=[tray[dc][dr],tray[c][1]];}}
 const types=recipe==='none'?[]:recipe.split('+'),dz=doses(recipe,cls,pods.length,intro,[...g].filter(ch=>CODES.includes(ch)).length);if(dz.error)return {error:dz.error};
 // Bloom's seed (17 §8, 2026-12-28): each capsule leaves its column for the seed its parent carries, before the links, the
 // hidden pods and the latches are chosen, which then keep off the parents (seedPods)
 let seeds=null;
 if(types.includes('seed')){const want=dz.seed[0]+(intro||dz.seed[1]<=dz.seed[0]?0:pos===null?Math.floor(r()*(dz.seed[1]-dz.seed[0]+1)):Math.round(pos*(dz.seed[1]-dz.seed[0]))),
   sp=pickSeeds(board,tray,pods,want,cls,r,{intro,special:types.length>=4,avoid:opts.accents});if(sp.error)return {error:sp.error};seeds=sp.seeds;}
 const seedy=new Set(seeds?seeds.flatMap(s=>[s.parent,s.child]):[]);
 // opts.noLinks: the generator chooses the links itself, one pair at a time (tune.mjs chooseLinks)
 if(types.includes('links')&&!opts.noLinks){const want=pos===null||intro?dz.links[0]+2*Math.floor(r()*((dz.links[1]-dz.links[0])/2+1)):dz.links[0]+2*Math.round(pos*(dz.links[1]-dz.links[0])/2),pairs=[];const used=new Set();
  // pairs of neighbouring columns at the same depth; harder classes prefer a useful-now pod with a later one (§6.3)
  const opts=[];for(let c=0;c+1<cols;c++)for(let row=0;row<Math.min(tray[c].length,tray[c+1].length);row++)opts.push([tray[c][row],tray[c+1][row],row]);
  opts.sort((x,y)=>(cls==='Normal'?Math.abs(pods[x[0]].key-pods[x[1]].key)-Math.abs(pods[y[0]].key-pods[y[1]].key):Math.abs(pods[y[0]].key-pods[y[1]].key)-Math.abs(pods[x[0]].key-pods[x[1]].key))+(r()-.5)*.2);
  for(const [a,b,row] of opts){if(pairs.length*2>=want)break;if(used.has(a)||used.has(b)||seedy.has(a)||seedy.has(b)||(intro&&row<1))continue;used.add(a);used.add(b);pairs.push([a,b]);}
  if(pairs.length*2<want)return {error:'не хватило пар соседних подов для дозы связок'};pairs.forEach(([a,b],i)=>{const gname=String.fromCharCode(65+i%26)+(i>=26?String(Math.floor(i/26)):'');pods[a].group=gname;pods[b].group=gname;});}
 // opts.noInfo: hidden pods and hidden cells come after the class is set (tune.mjs addInfo; the calibration: they change
 // none of the §5 tests)
 if(types.includes('hidden')&&!opts.noInfo){const want=pos===null||intro||types[0]!=='hidden'?dz.hidden[0]+Math.floor(r()*(dz.hidden[1]-dz.hidden[0]+1)):dz.hidden[0]+Math.round(pos*(dz.hidden[1]-dz.hidden[0]));
  // from the second row down, never in a group (the engine reveals a pod on reaching the top only)
  let opts=tray.flatMap(st=>st.map((p,row)=>[p,row])).filter(([p,row])=>row>=1&&!pods[p].group&&!seedy.has(p)).sort(()=>r()-.5);
  // an introduction puts its first hidden pod in the second row, to reveal within the first launches (§8)
  if(intro){const k=opts.findIndex(([,row])=>row===1);if(k<0)return {error:'нет подходящего места во втором ряду для скрытого'};opts=[opts[k],...opts.filter((_,i)=>i!==k)];}
  if(opts.length<want)return {error:'не хватило подов для скрытых'};opts.slice(0,want).forEach(([p])=>pods[p].mystery='depth');}
 // hidden cells (17 §8, 2026-11-01): the lead its dose place, an additional one its minimum, an introduction 5–10
 let hiddenCells=null;
 if(types.includes('cells')&&!opts.noInfo){const [a,b]=dz.cells,lead0=types.filter(m=>m!=='bridge')[0]==='cells',want=pos===null||intro||!lead0?a+Math.floor(r()*(b-a+1)):a+Math.round(pos*(b-a));
  // never a recoloured cell (an accent must be seen to read as the reason its pod waits)
  const avoid=new Set([...(board.recolor||[]).map(([x,y])=>(board.h-1-(y+2))*board.w+x+2),...shutterCells(board),...budCells(board)]);
  hiddenCells=pickHiddenCells(board,want,r,{intro,avoid});if(!hiddenCells)return {error:'не хватило глубоких клеток для скрытых клеток'};}
 // latch + acorn key (17 §8, 2026-11-01): the lead its dose place, an additional one its minimum, an introduction one
 let latches=null;
 if(types.includes('latch')){const [a,b]=dz.latch,lead0=types.filter(m=>m!=='bridge')[0]==='latch',want=opts.latchWant!=null?opts.latchWant:pos===null||intro||!lead0?a+Math.floor(r()*(b-a+1)):a+Math.round(pos*(b-a));
  const lp=pickLatches(seeds?{...board,seeds}:board,tray,pods,want,cls,r,{intro,special:types.length>=4});if(lp.error)return {error:lp.error};latches=lp.latches;}
 // Twig's repair of the fifth place (17 §8, 2026-12-13): its material and count; the level then has no fixed capacity (the
 // engine starts it with four places)
 let repair=null;
 if(types.includes('repair')){repair=pickRepair(board,g,d,tray,pods,cls,podRoles(types).role('repair'),intro,pos,r);if(!repair)return {error:'ремонт: нет материала от 40 единиц с допустимым требованием'};}
 if(types.includes('canal')!==!!board.channel)return {error:types.includes('canal')?'канал: на поле нет канала (placeChannel)':'на поле канал, а в рецепте его нет'};
 if(types.includes('shutters')!==!!(board.shutters&&board.shutters.length))return {error:types.includes('shutters')?'створки: на поле нет створок (placeShutters)':'на поле створки, а в рецепте их нет'};
 if(types.includes('bud')!==!!(board.buds&&board.buds.length))return {error:types.includes('bud')?'бутон: на поле нет бутона (placeBuds)':'на поле бутон, а в рецепте его нет'};
 if(types.includes('well')!==!!(board.wells&&board.wells.length))return {error:types.includes('well')?'колодец: на поле нет колодца (placeWells)':'на поле колодец, а в рецепте его нет'};
 if(types.includes('bridge')&&!board.hero)return {error:'на картинке нет мест моста (b)'};
 // a strip cuts a part off: without a bridge its cells cannot be reached
 if(board.hero&&!types.includes('bridge'))return {error:'на поле полоса с местами моста — нужен рецепт с мостом'};
 // a level on the generator's wall keeps the wall (picture coordinates), so its board is rebuilt from the approved picture
 const level={id:1,title:pic.title,subject:pic.id,w:board.w,h:board.h,rowsBottomFirst:board.rowsBottomFirst,entries:board.entries,...(repair?{repair}:{capacity:5}),pods:pods.map(({key,keyO,order,...p})=>p),tray,recipe,...(types.includes('bridge')?{hero:board.hero}:{}),...(board.overlay?{overlay:board.overlay}:{}),...(board.recolor?{recolor:board.recolor}:{}),...(board.strip?{strip:board.strip}:{}),...(hiddenCells?{hiddenCells}:{}),...(latches?{latches}:{}),...(seeds?{seeds}:{}),...objectsOf(board)};
 return {level};}

// ---- latch + acorn key (17 §8 «Засов и жёлудь-ключ», the owner, 2026-11-01; README «Latch and key») ----
// The holes a key may lie in: 4-connected areas of empty '.' cells that the start board does not reach from an entry
// (open cells only, bridge sites closed) but that clearing colour cells reaches without a bridge (access depth finite with
// every site a wall, so a key never hangs on the bridge choice). Each hole: its cells, its depth (the fewest colour cells
// to clear on the way, depths()), the key cell (its cell nearest the hole's centre, ties by index). Sorted by depth.
// A hole holding a cell of `skip` (board indices; default the board's water channel: its spring and exits, 17 §8) is no
// key hole (a key never stands on the channel's cells), nor is a well's area.
export function keyHoles(board,skip=objectCells(board)){const {w,h,rowsBottomFirst:rows,entries}=board,g=rows.join(''),n=w*h,{d}=depths(board,-1),start=new Uint8Array(n),q=[];
 for(const e of entries)if(g[e]==='.'){start[e]=1;q.push(e);}
 const nb=i=>{const x=i%w,o=[];if(i>=w)o.push(i-w);if(i+w<n)o.push(i+w);if(x>0)o.push(i-1);if(x<w-1)o.push(i+1);return o;};
 while(q.length){const i=q.pop();for(const j of nb(i))if(!start[j]&&g[j]==='.'){start[j]=1;q.push(j);}}
 const seen=new Uint8Array(n),holes=[];
 for(let i=0;i<n;i++){if(seen[i]||g[i]!=='.'||start[i]||!(d[i]<Infinity))continue;const cells=[i];seen[i]=1;
  for(let k=0;k<cells.length;k++)for(const j of nb(cells[k]))if(!seen[j]&&g[j]==='.'&&!start[j]){seen[j]=1;cells.push(j);}
  const cx=cells.reduce((s,c)=>s+c%w,0)/cells.length,cy=cells.reduce((s,c)=>s+Math.floor(c/w),0)/cells.length;
  const key=cells.slice().sort((a,b)=>Math.hypot(a%w-cx,Math.floor(a/w)-cy)-Math.hypot(b%w-cx,Math.floor(b/w)-cy)||a-b)[0];
  if(skip&&cells.some(c=>skip.has(c)))continue;
  holes.push({cells:cells.sort((a,b)=>a-b),depth:Math.min(...cells.map(c=>d[c])),key});}
 return holes.sort((a,b)=>a.depth-b.depth||a.key-b.key);}
// When the candidate's queue reaches what (latchTiming): one patient game on the queue without latches (each launch
// settles before the next; the launch with the most reachable work now, a buildable bridge first): top[c][d] = the
// launches made when column c's head reaches d (a latch at depth d would be on top from then), hole[k] = the launches made
// when hole k's key is first reached (Infinity if never in that game).
// (a board may carry the level's `seeds` here: a ripe one is planted before its first column, no launch of its own)
export function latchTiming(board,tray,pods,holes){const {idle:R}=engineSync(),lv={id:1,title:'t',w:board.w,h:board.h,rowsBottomFirst:board.rowsBottomFirst,entries:board.entries,capacity:5,pods,tray,...(board.hero?{hero:board.hero}:{}),...(board.seeds?{seeds:board.seeds}:{}),...objectsOf(board)};
 let s=R.create(lv,5),n=0;const top=tray.map(st=>new Array(st.length+1).fill(Infinity)),hole=holes.map(()=>Infinity);
 const mark=()=>{tray.forEach((_,c)=>{if(top[c][s.heads[c]]===Infinity)top[c][s.heads[c]]=n;});const d=R.reach(s).distance;holes.forEach((h,k)=>{if(hole[k]===Infinity&&d[h.key]>0)hole[k]=n;});};
 mark();
 for(let g=0;g<4*pods.length&&s.status==='Playing';g++){const mv=R.legal(s);if(!mv.length)break;let a=mv.find(x=>x.type==='bridge'||x.type==='channel'||x.type==='plant');
  if(!a){const t=R.reach(s).targets,work=c=>t.reduce((k,i)=>k+(R.targetColour(s,i)===c),0);a=mv.slice().sort((x,y)=>work(s.meta.colours[y.pod])-work(s.meta.colours[x.pod]))[0];}
  s=R.step(s,a).state;if(a.type==='tap')n++;mark();}
 return {top,hole};}
// `want` latches with their keys on a candidate's tray: each in its own column (17 §8: one active latch per column), at a
// depth of the class's range (LATCH_DEPTH: Normal 3–6, Hard 2–6, Super Hard 2–8 pods before it) with 2–8 pods behind
// (at most 12), never with a hidden pod behind it (§7), its key in a hole of its own (keyHoles). The key opens partway:
// on the candidate's queue (latchTiming) its hole is reached a few launches after the latch comes on top, so the latch
// waits closed on top for a while (an introduction 1–3 launches, Normal 0–3, Hard 1–5, Super Hard 2–8; the pair nearest
// the middle of that band, a little noise); without such a pair the nearest. Refuses a set the cheap key check
// (rules.cjs latchKeysBlocked) finds unreachable; up to 12 draws. Returns {latches:[{column, depth, key}]} sorted by
// column, or {error}.
// Key spots carved out of the picture (17 §8 «Засов», the owner's amendment of 2026-11-03: «чтобы ставить где-то 3 ключа,
// мы спокойно можем убирать какие-то 4 кубика и вместо них ставить ключ в пустое пространство… в 3 разных местах
// картинки»): when the picture has fewer holes than `need` keys, 2×2 blocks of colour cells (the level's overlay.keys,
// picture coordinates; the approved picture stays as it is) become empty, each enclosed by colour all round, in the middle
// band of the access depth (opens partway, never on the start front), only out of colours of 30+ cells, spread over the
// picture (at least 5 cells from another spot or hole). Returns the overlay with its keys (walls and sites kept), the
// overlay unchanged (null when none) when the picture has holes enough, or false when no such blocks can be found.
// avoid: picture cells [x, y] the level already took for something else (a water channel's spring and exits, levels.mjs
// placeChannel): never a key hole, and a carved spot keeps 5 cells from each like from another spot.
export function carveKeySpots(pic,overlay,need,r=Math.random,{avoid=[]}={}){if(need<=0)return overlay;
 const skipOf=b=>new Set(avoid.map(([x,y])=>(b.h-1-(y+2))*b.w+x+2));
 const base=boardOf(pic,overlay),holes=keyHoles(base,skipOf(base));if(holes.length>=need)return overlay;
 const p=overlaid(pic,overlay),rows=p.rows,pw=rows[0].length,ph=rows.length,vol=measure(p).volumes,{d}=depths(base,-1),w=base.w,h=base.h;
 const di=(x,y)=>d[(h-1-(y+2))*w+x+2],cell=(x,y)=>x>=0&&y>=0&&x<pw&&y<ph?rows[y][x]:'.';
 let maxD=0;for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(CODES.includes(rows[y][x])&&di(x,y)<Infinity)maxD=Math.max(maxD,di(x,y));
 const lo=Math.max(2,Math.floor(maxD*.3)),hi=Math.max(lo,Math.ceil(maxD*.85));
 const taken=holes.map(hh=>{const i=hh.key,bx=i%w,by=h-1-Math.floor(i/w);return [bx-2,by-2];});
 const opts=[];for(let y=1;y+2<ph;y++)for(let x=1;x+2<pw;x++){let ok=true,dsum=0;
  for(let yy=y;yy<y+2&&ok;yy++)for(let xx=x;xx<x+2&&ok;xx++){const c=cell(xx,yy),dd=di(xx,yy);if(!CODES.includes(c)||!((vol[c]||0)>=30)||!(dd>=lo&&dd<=hi))ok=false;else dsum+=dd;}
  // the ring round the block is colour all round, so the spot is a hole of its own (never open to the start front)
  for(let yy=y-1;yy<=y+2&&ok;yy++)for(let xx=x-1;xx<=x+2&&ok;xx++){if(yy>=y&&yy<y+2&&xx>=x&&xx<x+2)continue;if(!CODES.includes(cell(xx,yy)))ok=false;}
  if(ok)opts.push({x,y,depth:dsum/4});}
 const keys=[...((overlay&&overlay.keys)||[])],spots=[...taken,...avoid.map(([x,y])=>[x,y])];
 for(let k=holes.length;k<need;k++){const dist=o=>spots.length?Math.min(...spots.map(([sx,sy])=>Math.max(Math.abs(o.x+.5-sx),Math.abs(o.y+.5-sy)))):99;
  const cand=opts.filter(o=>dist(o)>=5);if(!cand.length)return false;
  const mid=(lo+hi)/2,best=cand.map(o=>({o,sc:Math.min(dist(o),14)-Math.abs(o.depth-mid)*.6+r()*1.5})).sort((a,b)=>b.sc-a.sc)[0].o;
  for(let yy=best.y;yy<best.y+2;yy++)for(let xx=best.x;xx<best.x+2;xx++)keys.push([xx,yy]);spots.push([best.x+.5,best.y+.5]);}
 const out={walls:(overlay&&overlay.walls)||[],sites:(overlay&&overlay.sites)||[],keys,...(overlay&&overlay.water&&overlay.water.length?{water:overlay.water}:{})};
 const made=boardOf(pic,out);return keyHoles(made,skipOf(made)).length>=need?out:false;}
export const LATCH_WAIT={intro:[1,3],Normal:[0,3],Hard:[1,5],'Super Hard':[2,8]};
// special (four types, 17 §7): only a hole the closed shutters leave open, and never a column whose latch would lock up what
// their counters need (quartetErrors)
export function pickLatches(board,tray,pods,want,cls,r,{intro=false,special=false}={}){const dw=special?depthsWith(board,shutterCells(board)):null,holes=keyHoles(board).filter(h=>!dw||dw[h.key]<Infinity);
 const locks=(c,dep)=>special&&(board.shutters||[]).some(s=>pods.reduce((n,p)=>n+(p.color===s.material?p.count:0),0)-tray[c].slice(dep).reduce((n,p)=>n+(pods[p].color===s.material?pods[p].count:0),0)<s.count);
 if(holes.length<want)return {error:holes.length?`мест для ключа ${holes.length} — меньше ${want} засовов`:'нет пустой клетки для ключа, закрытой работой (засов)'};
 const [lo,hi]=LATCH_DEPTH[cls],band=LATCH_WAIT[intro?'intro':cls],mid=(band[0]+band[1])/2,R=rulesSync(),tm=latchTiming(board,tray,pods,holes),parents=new Set((board.seeds||[]).map(s=>s.parent));
 for(let attempt=0;attempt<12;attempt++){const used=new Set(),usedCols=new Set(),out=[];
  for(let j=0;j<want;j++){const opts=[];
   for(let c=0;c<tray.length;c++){if(usedCols.has(c))continue;const len=tray[c].length,dmin=Math.max(lo,len-LATCH_BEHIND.want[1],len-LATCH_BEHIND.max),dmax=Math.min(hi,len-LATCH_BEHIND.want[0]);
    for(let dep=dmin;dep<=dmax;dep++){if(tray[c].slice(dep).some(p=>pods[p].mystery||parents.has(p))||locks(c,dep))continue;
     // a second latch of a three-column tray stands deeper than the first, so the two tend to block one after the other
     if(out.length&&tray.length<=3&&dep<Math.max(...out.map(l=>l.depth))+2)continue;
     holes.forEach((h,k)=>{if(used.has(h.key))return;const wait=tm.hole[k]-tm.top[c][dep],inside=wait>=band[0]&&wait<=band[1];
      opts.push({c,dep,k,score:(inside?0:10+Math.min(50,Math.abs(wait-mid)))+Math.abs(wait-mid)*.3+r()*(attempt?1.5:.6)});});}}
   if(!opts.length)break;opts.sort((a,b)=>a.score-b.score);const o=opts[0];used.add(holes[o.k].key);usedCols.add(o.c);out.push({column:o.c,depth:o.dep,key:holes[o.k].key});}
  if(out.length<want)continue;out.sort((a,b)=>a.column-b.column);
  const lv={w:board.w,h:board.h,rowsBottomFirst:board.rowsBottomFirst,entries:board.entries,pods,tray,latches:out,...(board.hero?{hero:board.hero}:{}),...(board.seeds?{seeds:board.seeds}:{}),...objectsOf(board)};
  if(!R.latchKeysBlocked(lv).length)return {latches:out};}
 return {error:'засов: ключ недоступен (материал пути заперт за засовом) или не хватило колонок нужной глубины'};}

// ---- hidden cells (17 §8 «Скрытые клетки», the owner, 2026-11-01) ----
// `want` colour cells of the board, none on the start front (so each stays hidden after the start reveal and counts in the
// dose), none behind a bridge (the far bank: the bridge choice must not hang on a colour the player cannot know yet,
// §8) and no bridge anchor; in one to three compact patches grown from deep seeds, so the «?» reads as fog over a part of
// the picture. An introduction takes one patch round a seed of middle depth, so it reveals in the course of the round.
// Returns the sorted cell indices (rows bottom first, y*w+x) or null when the picture has too few such cells.
export function pickHiddenCells(board,want,r,{intro=false,avoid=null}={}){const {d,g}=depths(board,-1),w=board.w,n=g.length,anchors=new Set((board.hero?board.hero.choices:[]).map(c=>c.anchor));
 const ok=i=>CODES.includes(g[i])&&d[i]>=1&&d[i]<Infinity&&!anchors.has(i)&&!(avoid&&avoid.has(i)),nb=i=>{const x=i%w,out=[];if(i>=w)out.push(i-w);if(i+w<n)out.push(i+w);if(x>0)out.push(i-1);if(x<w-1)out.push(i+1);return out;};
 const pool=[];for(let i=0;i<n;i++)if(ok(i))pool.push(i);if(want<1||pool.length<want)return null;
 const maxD=Math.max(...pool.map(i=>d[i])),lo=Math.max(1,Math.floor(maxD*(intro?.3:.5))),hi=intro?Math.max(lo,Math.ceil(maxD*.6)):maxD;
 const patches=intro||want<=12?1:want<=40?2:3,chosen=new Set();
 for(let k=0;chosen.size<want&&k<patches+6;k++){const size=Math.min(want-chosen.size,k<patches-1?Math.round(want/patches):want);
  const free=i=>!chosen.has(i)&&!nb(i).some(j=>chosen.has(j));let seeds=pool.filter(i=>free(i)&&d[i]>=lo&&d[i]<=hi);if(!seeds.length)seeds=pool.filter(free);if(!seeds.length)seeds=pool.filter(i=>!chosen.has(i));if(!seeds.length)break;
  const patch=[seeds[Math.floor(r()*seeds.length)]];chosen.add(patch[0]);
  // grow: the frontier cell with the most patch neighbours first (a compact patch), ties at random
  while(patch.length<size){const front=[...new Set(patch.flatMap(nb))].filter(j=>ok(j)&&!chosen.has(j));if(!front.length)break;
   let best=null,bs=-1;for(const j of front){const sc=nb(j).filter(q=>chosen.has(q)).length+r()*.5;if(sc>bs){bs=sc;best=j;}}patch.push(best);chosen.add(best);}}
 return chosen.size>=want?[...chosen].slice(0,want).sort((a,b)=>a-b):null;}

// ---- the Drop water channel, the Twig wooden shutters and Bloom's closed buds on the board (17 §8, §9; the owner,
// 2026-11-05, 2026-12-24; README «Channel», «Shutters», «Bud», «Channel and shutters in the builder») ----
// A board may carry `channel` ({spring, exits: [{cell, route, rideUs} × 2]}, board indices), `shutters` ([{cells,
// material, count}]) and `buds` ([{cells, count}]) in the engine's format (rules.cjs); a candidate copies them into its
// level (objectsOf).
export const objectsOf=b=>({...(b&&b.channel?{channel:b.channel}:{}),...(b&&b.shutters&&b.shutters.length?{shutters:b.shutters}:{}),...(b&&b.buds&&b.buds.length?{buds:b.buds}:{}),...(b&&b.wells&&b.wells.length?{wells:b.wells}:{})});
export const channelCells=b=>b&&b.channel?new Set([b.channel.spring,...b.channel.exits.map(e=>e.cell)]):null;
export const shutterCells=b=>b&&b.shutters?b.shutters.flatMap(s=>s.cells):[];
export const budCells=b=>b&&b.buds?b.buds.flatMap(s=>s.cells):[];
export const wellCells=b=>b&&b.wells?b.wells.flatMap(s=>s.cells):[];
// the empty cells the board's objects stand on (a channel's spring and exits, a well's area): never a key hole
export const objectCells=b=>{const c=channelCells(b),w=wellCells(b);return c||w.length?new Set([...(c||[]),...w]):null;};
export function withObjects(board,{channel=board.channel,shutters=board.shutters,buds=board.buds,wells=board.wells}={}){const b={...board};delete b.channel;delete b.shutters;delete b.buds;delete b.wells;if(wells&&wells.length)b.wells=wells;if(channel)b.channel=channel;if(shutters&&shutters.length)b.shutters=shutters;if(buds&&buds.length)b.buds=buds;return b;}
// The channel's ride: stepMs a step of the route, at least minRideMs (README «Channel»); its places: placeIsland below
// (ISLAND; the open placement of 2026-11-05, spring in 8–35 % of the depth and two deep exits, retired on 2026-11-07).
export const CHANNEL={stepMs:60,minRideMs:400};
export const rideUsOf=route=>Math.max(CHANNEL.minRideMs,CHANNEL.stepMs*(route.length-1))*1000;
// an orthogonal route from a to b (picture or board coordinates [x, y]): one leg along a row and one along a column, the
// column first when vertFirst; both ends included, no repeat
export function channelRoute([x0,y0],[x1,y1],vertFirst=false){const out=[[x0,y0]];let x=x0,y=y0;const sx=Math.sign(x1-x0),sy=Math.sign(y1-y0);
 const vert=()=>{while(y!==y1){y+=sy;out.push([x,y]);}},hor=()=>{while(x!==x1){x+=sx;out.push([x,y]);}};if(vertFirst){vert();hor();}else{hor();vert();}return out;}
// Places the water channel on a picture (with its overlay) as an island behind water (17 §8 «Остров за водой», the owner,
// 2026-11-07: «выходы вообще ничего не решали … концептуально я хочу, чтобы он на что-то влиял»). An inner part of the
// picture, 25–40 % of its colour cells (ISLAND.share), is ringed by water: the one-cell ring round it (8-neighbours, the
// corners too, so the moat reads as one) becomes '#' water (overlay.water; drawn in cream stone banks, the approved picture
// stays as it is), so the island is reached only through the channel. The island is a union of whole one-colour areas
// (4-connected), grown from a seed area by the neighbour sharing the longest border per cell (a compact part of the
// subject, its outline by the picture's own colours), holes filled; never touching the picture's edge (its ring stays
// inside; never next to the bottom edge, where the entry is), off the start front (its shallowest colour cell at least
// ISLAND.front of the deepest one's access depth, or its nearest cell at least ISLAND.away of the farthest colour cell's
// walking distance from the entry; preferred deeper and farther), every colour
// cell outside it still reachable from the entry. Preferred: a ring through empty cells and few colour cells (water round
// the object's silhouette), a share near ISLAND.aim, a compact island with materials of its own. Both exits stand on
// island cells next to the water, on different sides of it (turned at least ISLAND.angle° from each other as seen from the
// island's centre), splitting the island into halves of different materials (the choice decides which side opens first);
// a colour exit cell is carved out (overlay.keys). The spring is outside the island, a colour cell enclosed by colour or
// water on its four sides (carved) or an empty pocket the start does not reach, behind a short approach: with the outside
// cleared nearest first (walking distance plus twice the access depth) its first neighbour goes at about ISLAND.beforeAim
// of N (the candidate's queue is then fitted to 20–30 % W, fitSpring), near the water and between the exits (short
// routes). The island is closed against its ring (a notch or pocket the ring would shut off joins it). With {blob: true}
// (experiments only) a picture of few big areas where no union of whole areas lands in the share takes a round blob of
// colour cells cut through them; the builder never asks for it (17 §8: the water outlines the picture's own parts, never a
// random frame), so such a picture carries no channel and the plan gives the position another picture. Each route two straight legs (row then column or column then
// row; the pair sharing fewest cells), ride 60 ms a step, at least 400 ms. Deterministic by r. Returns {overlay (walls,
// sites, keys + the carved cells, water), at: {spring, exits, routes}, island: {cells, ring, share}, depth: {spring, max}}
// or null when the picture has no such island.
const DBGS={};const DBG=k=>{if(process.env.ISLAND_DEBUG)DBGS[k]=(DBGS[k]||0)+1;};export const islandDebug=()=>DBGS;
export const ISLAND={share:[.25,.4],aim:.32,front:.15,away:.15,ringCost:.15,angle:100,gap:3,before:[.12,.3],beforeAim:.2,minDepth:6,balance:.3};
export function placeIsland(pic,overlay=null,r=Math.random,{blob=false}={}){const p=overlaid(pic,overlay),rows=p.rows,pw=rows[0].length,ph=rows.length,base=boardOf(pic,overlay),{d}=depths(base,-1),w=base.w,h=base.h;
 const bi=(x,y)=>(h-1-(y+2))*w+x+2,inP=(x,y)=>x>=0&&y>=0&&x<pw&&y<ph,cell=(x,y)=>inP(x,y)?rows[y][x]:'.',col=(x,y)=>CODES.includes(cell(x,y)),pi=(x,y)=>y*pw+x;
 const N=measure(p).N;let maxD=0;for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(col(x,y)&&d[bi(x,y)]<Infinity)maxD=Math.max(maxD,d[bi(x,y)]);if(maxD<ISLAND.minDepth)return null;
 // one-colour areas (4-connected)
 const comp=new Int32Array(pw*ph).fill(-1),areas=[];
 for(let y0=0;y0<ph;y0++)for(let x0=0;x0<pw;x0++){if(comp[pi(x0,y0)]>=0||!col(x0,y0))continue;const k=areas.length,c=cell(x0,y0),cells=[[x0,y0]];comp[pi(x0,y0)]=k;
  for(let i=0;i<cells.length;i++){const [x,y]=cells[i];for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(inP(u,v)&&cell(u,v)===c&&comp[pi(u,v)]<0){comp[pi(u,v)]=k;cells.push([u,v]);}}}
  const edge=cells.some(([x,y])=>x<1||y<1||x>pw-2||y>ph-3);areas.push({k,c,cells,edge,minD:Math.min(...cells.map(([x,y])=>d[bi(x,y)]))});}
 // shared border (4-neighbour pairs) between areas
 const border=areas.map(()=>new Map());
 for(let y=0;y<ph;y++)for(let x=0;x<pw;x++){const a=comp[pi(x,y)];if(a<0)continue;for(const [dx,dy] of [[1,0],[0,1]]){const u=x+dx,v=y+dy;if(!inP(u,v))continue;const b=comp[pi(u,v)];if(b<0||b===a)continue;border[a].set(b,(border[a].get(b)||0)+1);border[b].set(a,(border[b].get(a)||0)+1);}}
 const vol={};for(const a of areas)vol[a.c]=(vol[a.c]||0)+a.cells.length;
 const front=Math.max(2,Math.round(ISLAND.front*maxD));
 // the walking distance from the entry (every cell but a strip passable): the island stands away from the start
 const geo=new Float64Array(w*h).fill(Infinity),gb=base.rowsBottomFirst.join(''),gq=[];for(const e of base.entries){geo[e]=0;gq.push(e);}
 for(let i=0;i<gq.length;i++){const c=gq[i],x=c%w;for(const j of [c-w,c+w,x>0?c-1:-1,x<w-1?c+1:-1])if(j>=0&&j<w*h&&geo[j]===Infinity&&gb[j]!=='#'){geo[j]=geo[c]+1;gq.push(j);}}
 let maxGeo=0;for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(col(x,y)&&geo[bi(x,y)]<Infinity)maxGeo=Math.max(maxGeo,geo[bi(x,y)]);
 // fills the holes of a set of cells (cells not reachable from the picture's border through cells outside the set)
 const filled=set=>{const out=new Uint8Array(pw*ph),q=[];for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if((x===0||y===0||x===pw-1||y===ph-1)&&!set[pi(x,y)]){out[pi(x,y)]=1;q.push([x,y]);}
  while(q.length){const [x,y]=q.pop();for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(inP(u,v)&&!out[pi(u,v)]&&!set[pi(u,v)]){out[pi(u,v)]=1;q.push([u,v]);}}}
  const s=new Uint8Array(pw*ph);for(let i=0;i<s.length;i++)s[i]=out[i]?0:1;return s;};
 // closes a set against its ring: the outside is what the picture's border reaches past the set's one-cell ring (8-neighbours);
 // everything else but the layer touching the outside is the island, so a narrow notch or a pocket the ring would shut off
 // joins the island instead of being lost behind water (a '#' of the picture stays a wall)
 const closed=set=>{const D=new Uint8Array(pw*ph);for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(set[pi(x,y)])for(let dy=-1;dy<=1;dy++)for(let dx=-1;dx<=1;dx++){const u=x+dx,v=y+dy;if(inP(u,v))D[pi(u,v)]=1;}
  const out=new Uint8Array(pw*ph),q=[];for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if((x===0||y===0||x===pw-1||y===ph-1)&&!D[pi(x,y)]&&cell(x,y)!=='#'){out[pi(x,y)]=1;q.push([x,y]);}
  while(q.length){const [x,y]=q.pop();for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(inP(u,v)&&!out[pi(u,v)]&&!D[pi(u,v)]&&cell(u,v)!=='#'){out[pi(u,v)]=1;q.push([u,v]);}}}
  const isl=new Uint8Array(pw*ph);for(let y=0;y<ph;y++)for(let x=0;x<pw;x++){if(out[pi(x,y)]||cell(x,y)==='#')continue;let edge=false;for(let dy=-1;dy<=1&&!edge;dy++)for(let dx=-1;dx<=1;dx++){const u=x+dx,v=y+dy;if(!inP(u,v)||out[pi(u,v)]){edge=true;break;}}if(!edge)isl[pi(x,y)]=1;}
  return isl;};
 const seen=new Set(),cands=[];
 const consider=(set,blob=null)=>{const key=blob?'blob:'+blob.key:[...set].sort((a,b)=>a-b).join(',');if(seen.has(key))return null;seen.add(key);
  let mark=blob&&blob.mark;if(!mark){mark=new Uint8Array(pw*ph);for(const k of set)for(const [x,y] of areas[k].cells)mark[pi(x,y)]=1;}const isl=closed(filled(mark));
  let ic=0,cells=[],touches=false,shallow=Infinity,geoMin=Infinity;for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(isl[pi(x,y)]){cells.push([x,y]);if(col(x,y)){ic++;shallow=Math.min(shallow,d[bi(x,y)]);}if(x<1||y<1||x>pw-2||y>ph-3)touches=true;geoMin=Math.min(geoMin,geo[bi(x,y)]);}
  if(touches||(geoMin<ISLAND.away*maxGeo&&shallow<front)){DBG(touches?'touches':'near entry');return {grow:true};}
  const ring=[],rset=new Uint8Array(pw*ph);for(const [x,y] of cells)for(let dy=-1;dy<=1;dy++)for(let dx=-1;dx<=1;dx++){const u=x+dx,v=y+dy;if(inP(u,v)&&!isl[pi(u,v)]&&!rset[pi(u,v)]){rset[pi(u,v)]=1;ring.push([u,v]);}}
  if(!cells.length)return {grow:true};
  const rc=ring.filter(([x,y])=>col(x,y)).length,n2=N-rc,share=ic/n2;if(share<ISLAND.share[0]){DBG('small');return {grow:true};}if(share>ISLAND.share[1]){DBG('big');return {stop:true};}
  if(rc/n2>ISLAND.ringCost){DBG('ringcost');return {grow:true};}
  // materials of its own: the share of the island's colour cells whose material lies mostly (70 %+) on it
  const im={};for(const [x,y] of cells)if(col(x,y))im[cell(x,y)]=(im[cell(x,y)]||0)+1;const own=Object.entries(im).filter(([c,k])=>k>=.7*vol[c]).reduce((s,[,k])=>s+k,0)/ic;
  const xs=cells.map(c=>c[0]),ys=cells.map(c=>c[1]),bbox=(Math.max(...xs)-Math.min(...xs)+1)*(Math.max(...ys)-Math.min(...ys)+1),fill=cells.length/bbox;
  const rim=ring.filter(([x,y])=>x===0||y===0||x===pw-1||y===ph-1).length/ring.length,sc=4*rc/n2+2.5*Math.abs(share-ISLAND.aim)+1.2*(1-fill)+1.5*rim+.5*Math.max(0,1-shallow/front)-.8*Math.min(1,geoMin/maxGeo)-.6*own-.3*Math.min(1,Object.keys(im).length/3)+(blob?.6:0)+.15*r();
  cands.push({blob:!!blob,set:blob?[]:[...set],isl,cells,ring,rset,share,rc,own,sc,materials:Object.keys(im).length});return {grow:true};};
 for(const a0 of areas){if(a0.edge||a0.cells.length<4)continue;const set=new Set([a0.k]);
  for(let step=0;step<14;step++){const res=consider(set);if(res&&res.stop)break;
   // the next area: the neighbour (not on the edge, off the front) with the longest border per cell
   let best=null;for(const k of set)for(const [b,n] of border[k]){if(set.has(b)||areas[b].edge)continue;const sc=n/Math.sqrt(areas[b].cells.length);if(!best||sc>best.sc)best={b,sc};}
   if(!best)break;set.add(best.b);}}
 // a picture of few big areas (no union of whole areas lands in the share): round blobs of colour cells nearest a seed,
 // cut through the areas (the ring then crosses them), scored lower than an outline of whole areas
 if(blob&&cands.length<3){const step=Math.max(2,Math.round(Math.sqrt(pw*ph)/9));
  for(let sy=2;sy<ph-2;sy+=step)for(let sx=1;sx<pw-1;sx+=step){if(!col(sx,sy))continue;const near=[];for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(col(x,y))near.push([Math.hypot(x-sx,(y-sy)*1.05),x,y]);near.sort((a,b)=>a[0]-b[0]);
   for(const f of [.27,.31,.35]){const mark=new Uint8Array(pw*ph),k=Math.round(f*N);for(const [,x,y] of near.slice(0,k))mark[pi(x,y)]=1;consider(null,{key:sx+','+sy+','+f,mark});}}}
 cands.sort((a,b)=>a.sc-b.sc);DBG('cands '+cands.length);
 for(const c of cands.slice(0,30)){const out=exitsAndSpring(c);if(out)return out;}
 return null;
 function exitsAndSpring(c){const {isl,ring,rset}=c;
  const water=ring.map(([x,y])=>[x,y]),ov0={walls:(overlay&&overlay.walls)||[],sites:(overlay&&overlay.sites)||[],keys:[...((overlay&&overlay.keys)||[])],water};
  let b2;try{b2=boardOf(pic,ov0);}catch{return null;}const d2=depths(b2,-1).d;
  // every colour cell outside the island stays reachable from the entry, none on it is
  for(let y=0;y<ph;y++)for(let x=0;x<pw;x++){if(!col(x,y)||rset[pi(x,y)])continue;const fin=d2[bi(x,y)]<Infinity;if(fin===!!isl[pi(x,y)]){DBG('reach');return null;}}
  // exits: island cells next to the water (4-neighbour), different sides, halves of different materials
  const cx=c.cells.reduce((s,q)=>s+q[0],0)/c.cells.length,cy=c.cells.reduce((s,q)=>s+q[1],0)/c.cells.length;
  let shore=c.cells.filter(([x,y])=>[[1,0],[-1,0],[0,1],[0,-1]].some(([dx,dy])=>rset[pi(x+dx,y+dy)]));
  if(shore.length>90){const step=shore.length/90;shore=Array.from({length:90},(_,i)=>shore[Math.floor(i*step)]);}
  const ang=([x,y])=>Math.atan2(y-cy,x-cx),distIn=(sx,sy)=>{const dd=new Int32Array(pw*ph).fill(-1),q=[[sx,sy]];dd[pi(sx,sy)]=0;for(let i=0;i<q.length;i++){const [x,y]=q[i];for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(inP(u,v)&&isl[pi(u,v)]&&dd[pi(u,v)]<0){dd[pi(u,v)]=dd[pi(x,y)]+1;q.push([u,v]);}}}return dd;};
  const far=new Map(),dOf=q=>{const k=q+'';if(!far.has(k))far.set(k,distIn(q[0],q[1]));return far.get(k);};
  let pair=null;
  for(let i=0;i<shore.length;i++)for(let j=i+1;j<shore.length;j++){const a=shore[i],b=shore[j];let da=Math.abs(ang(a)-ang(b));if(da>Math.PI)da=2*Math.PI-da;if(da*180/Math.PI<ISLAND.angle)continue;
   if(Math.max(Math.abs(a[0]-b[0]),Math.abs(a[1]-b[1]))<ISLAND.gap)continue;
   pair=pair||[];pair.push({a,b,da});}
  if(!pair||!pair.length){DBG('no pair');return null;}
  // the halves: each island colour cell goes to the nearer exit (by the island's own paths); balance and the materials
  pair=pair.sort((u,v)=>v.da-u.da+.2*(r()-.5)).slice(0,40);let best=null;
  for(const {a,b,da} of pair){const A=dOf(a),B=dOf(b),ha={},hb={};let na=0,nb=0;for(const [x,y] of c.cells){if(!col(x,y))continue;const k=pi(x,y);if(A[k]<B[k]){na++;ha[cell(x,y)]=(ha[cell(x,y)]||0)+1;}else if(B[k]<A[k]){nb++;hb[cell(x,y)]=(hb[cell(x,y)]||0)+1;}}
   if(!na||!nb)continue;const bal=Math.min(na,nb)/Math.max(na,nb);if(bal<ISLAND.balance)continue;
   const ms=new Set([...Object.keys(ha),...Object.keys(hb)]);let diff=0;for(const m of ms)diff+=Math.abs((ha[m]||0)/na-(hb[m]||0)/nb);diff/=2;
   const sc=-diff-.5*bal-.3*da/Math.PI+.1*r();if(!best||sc<best.sc)best={sc,a,b,diff,bal};}
  if(!best){DBG('no halves');return null;}
  // the spring: outside the island, behind a short approach
  // (when it opens: the outside is modelled as cleared nearest first, by walking distance from the entry plus twice the
  // access depth; the spring opens when its earliest neighbour goes, at that cell's rank of N)
  const n2=N-c.rc,geo2=new Float64Array(w*h).fill(Infinity),gq2=[],gs=b2.rowsBottomFirst.join('');for(const e of b2.entries){geo2[e]=0;gq2.push(e);}
  for(let i=0;i<gq2.length;i++){const k=gq2[i],x=k%w;for(const j of [k-w,k+w,x>0?k-1:-1,x<w-1?k+1:-1])if(j>=0&&j<w*h&&geo2[j]===Infinity&&gs[j]!=='#'){geo2[j]=geo2[k]+1;gq2.push(j);}}
  const wave=[];for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(col(x,y)&&!isl[pi(x,y)]&&!rset[pi(x,y)])wave.push(bi(x,y));wave.sort((u,v)=>geo2[u]+2*d2[u]-geo2[v]-2*d2[v]||u-v);
  const rank=new Map(wave.map((k,i)=>[k,i/n2]));
  const shareBelow=(x,y)=>Math.min(...[[1,0],[-1,0],[0,1],[0,-1]].map(([dx,dy])=>rank.has(bi(x+dx,y+dy))&&inP(x+dx,y+dy)?rank.get(bi(x+dx,y+dy)):Infinity));
  const start=new Uint8Array(w*h),g2=b2.rowsBottomFirst.join(''),q=[];for(const e of b2.entries)if(g2[e]==='.'){start[e]=1;q.push(e);}
  while(q.length){const i=q.pop(),x=i%w;for(const j of [i-w,i+w,x>0?i-1:-1,x<w-1?i+1:-1])if(j>=0&&j<w*h&&!start[j]&&g2[j]==='.'){start[j]=1;q.push(j);}}
  const wet=(x,y)=>inP(x,y)&&rset[pi(x,y)],ringDist=(x,y)=>{let m=99;for(const [u,v] of ring){const k=Math.max(Math.abs(u-x),Math.abs(v-y));if(k<m)m=k;}return m;};
  const mid=[(best.a[0]+best.b[0])/2,(best.a[1]+best.b[1])/2],springs=[];
  for(let y=0;y<ph;y++)for(let x=0;x<pw;x++){if(isl[pi(x,y)]||rset[pi(x,y)])continue;const dd=d2[bi(x,y)];if(!(dd>=1&&dd<Infinity))continue;
   const carve=col(x,y)&&[[1,0],[-1,0],[0,1],[0,-1]].every(([dx,dy])=>col(x+dx,y+dy)&&!rset[pi(x+dx,y+dy)]||wet(x+dx,y+dy));
   if(!carve&&!(cell(x,y)==='.'&&!start[bi(x,y)]))continue;
   const sb=shareBelow(x,y);if(!(sb<Infinity))continue;
   if([best.a,best.b].some(([u,v])=>Math.max(Math.abs(u-x),Math.abs(v-y))<ISLAND.gap))continue;
   const rd=ringDist(x,y),len=Math.abs(x-best.a[0])+Math.abs(y-best.a[1])+Math.abs(x-best.b[0])+Math.abs(y-best.b[1]);
   springs.push({x,y,d:dd,carve,sb,sc:Math.abs(sb-ISLAND.beforeAim)*6+(sb<ISLAND.before[0]||sb>ISLAND.before[1]?3:0)+.15*Math.min(rd,8)+len/(pw+ph)+.2*Math.hypot(x-mid[0],y-mid[1])/(pw+ph)+.1*r()});}
  if(!springs.length){DBG('no spring');return null;}springs.sort((u,v)=>u.sc-v.sc);const s=springs[0];
  const P=o=>Array.isArray(o)?o:[o.x,o.y],a=best.a,b=best.b;let rt=null;
  for(const va of [false,true])for(const vb of [false,true]){const ra=channelRoute(P(s),a,va),rb=channelRoute(P(s),b,vb),ka=new Set(ra.slice(1).map(q=>q+'')),shared=rb.slice(1).filter(q=>ka.has(q+'')).length;
   const through=ra.some(q=>q[0]===b[0]&&q[1]===b[1])||rb.some(q=>q[0]===a[0]&&q[1]===a[1])?100:0,sc=shared+through+(va===vb?0:.1);if(!rt||sc<rt.sc)rt={sc,ra,rb};}
  const carved=[...(s.carve?[P(s)]:[]),...[a,b].filter(([x,y])=>col(x,y))];
  const ov={walls:ov0.walls,sites:ov0.sites,keys:[...ov0.keys,...carved],water};
  return {overlay:ov,at:{spring:P(s),exits:[a,b],routes:[rt.ra,rt.rb]},island:{cells:c.cells.length,colour:Math.round(c.share*1000)/1000,ring:ring.length,ringColour:c.rc,materials:c.materials,own:Math.round(c.own*100)/100,halves:{diff:Math.round(best.diff*100)/100,balance:Math.round(best.bal*100)/100}},depth:{spring:s.d,before:Math.round(s.sb*1000)/1000,max:maxD}};}}
export const placeChannel=placeIsland;
// When the spring opens on a queue (17 §8 «Остров за водой»: at 20–30 % W of the saved solution): the saved solution's
// first path, the solver's depth-first search taking the first legal action each time (an exit as soon as one may be
// chosen, exit 0 first), each action settled. Returns the share of W cleared when the spring is first reached (0 at the
// start, null when that path never reaches it).
export function springTiming(level){const {idle:R}=engineSync(),W=level.pods.reduce((n,p)=>n+p.count,0),ch=level.channel;if(!ch)return null;
 let s=R.create(level,level.capacity||5);const left=st=>{let k=0;for(const v of st.board)if(v>=0)k++;return k;},W0=left(s);
 if(s.springReached)return 0;
 for(let g=0;g<4*level.pods.length+4&&s.status==='Playing';g++){const mv=R.legal(s);if(!mv.length)break;const a=mv.find(x=>x.type==='channel')||mv[0];s=R.step(s,a).state;if(s.springReached)return Math.round((W0-left(s))/W*1000)/1000;}
 return null;}
// Fits a candidate's queue to the spring's moment (17 §8 «Остров за водой»): while springTiming is out of
// SPRING_AIM[0]–SPRING_AIM[1], one swap of two unlinked visible pods in the tray, a pod of a material round the spring
// (the approach) with a pod of another material, the swap that lands nearest SPRING_AIM[2]; at most `rounds` swaps.
// Returns {level, at} (the level unchanged when nothing helps).
export const SPRING_AIM=[.2,.3,.24];
export function fitSpring(level,{rounds=3}={}){if(!level.channel)return {level,at:null};let cur=level,at=springTiming(cur);
 const g=level.rowsBottomFirst.join(''),w=level.w,sp=level.channel.spring,near=new Set([sp-w,sp+w,sp-1,sp+1].filter(i=>i>=0&&i<g.length&&CODES.includes(g[i])).map(i=>g[i]));
 const inAim=x=>x!=null&&x>=SPRING_AIM[0]&&x<=SPRING_AIM[1],miss=x=>x==null?9:Math.abs(x-SPRING_AIM[2]);
 for(let k=0;k<rounds&&!inAim(at);k++){const pods=cur.pods,free=i=>!pods[i].group&&!pods[i].mystery,slots=[];cur.tray.forEach((st,c)=>st.forEach((p,r)=>{if(free(p))slots.push([c,r]);}));
  let best=null;
  for(const [c1,r1] of slots){const p=cur.tray[c1][r1];if(!near.has(pods[p].color))continue;
   for(const [c2,r2] of slots){const q=cur.tray[c2][r2];if(near.has(pods[q].color))continue;
    const tray=cur.tray.map(st=>st.slice());tray[c1][r1]=q;tray[c2][r2]=p;const lv={...cur,tray},t=springTiming(lv);if(!best||miss(t)<miss(best.t))best={lv,t};}}
  if(!best||miss(best.t)>=miss(at))break;cur=best.lv;at=best.t;}
 return {level:cur,at};}
// the channel of placeChannel's `at` on a board of that picture, in the engine's format (board indices, rideUs)
export function channelOf(board,at){const bi=([x,y])=>(board.h-1-(y+2))*board.w+x+2;
 return {spring:bi(at.spring),exits:at.exits.map((e,i)=>({cell:bi(e),route:at.routes[i].map(bi),rideUs:rideUsOf(at.routes[i])}))};}
// the picture cells of a channel (spring and exits; never a key's place, levels.mjs carveKeySpots avoid)
export const channelSpots=at=>at?[at.spring,...at.exits]:[];

// Wooden shutters (17 §8 «Twig Деревянные створки», the owner, 2026-11-05): the closed area of all shutters as a share of N
// (lead by class, an additional one 2–5 %; an introduction Normal's minimum, 17 §9), each a rectangle with sides 3–8; its
// counter a share of its material's work (the material's cells on the board) by class, a multiple of 5, at least 10, the
// material at least 40 units, an additional shutter and an introduction at the class's lower bound; at most `outMax` of
// the material's work outside every shutter (so it opens while that work goes on).
export const SHUTTER={area:{lead:[[.03,.08],[.05,.12],[.08,.15]],add:[[.02,.05],[.02,.05],[.02,.05]]},count:[[.2,.35],[.3,.5],[.4,.6]],minWork:40,minCount:10,step:5,side:[3,8],outMax:.85,depth:[.15,.8],gap:2};
// the counter values a material of W units admits for a class: multiples of 5 in the class range, at least 10
export function shutterCounts(cls,W){const [lo,hi]=SHUTTER.count[CLASSES.indexOf(cls)],out=[];if(W<SHUTTER.minWork)return out;
 for(let c=Math.max(SHUTTER.minCount,Math.ceil(lo*W/SHUTTER.step-1e-9)*SHUTTER.step);c<=hi*W+1e-9;c+=SHUTTER.step)out.push(c);return out;}
// the dose errors of a level's shutters for a class (dosesOk): each counter one of shutterCounts of its material's work
// special: with four types (17 §7) the lowest of them, and the area 2–4 % N (a dose under the smallest shape takes 3 × 3)
export function shutterCountErrors(level,cls,{special=false}={}){const errs=[];
 if(special){const N=cellsOf(level),A=shutterCells(level).length,[lo,hi]=QUARTET.shutterArea;if(A<lo*N-1e-9||A>Math.max(hi*N,9)+1e-9)errs.push(`створки: площадь ${A} (${Math.round(A/N*1000)/10} % N) вне ${lo*100}–${hi*100} % N для четырёх типов (§7)`);}
 for(const [i,s] of (level.shutters||[]).entries()){const W=workOf(level,s.material),ok=shutterCounts(cls,W);
  if(W<SHUTTER.minWork)errs.push(`створки ${i+1}: работы материала ${s.material} ${W} < ${SHUTTER.minWork} (§8)`);
  else if(!ok.includes(s.count))errs.push(`створки ${i+1}: счётчик ${s.count} из ${W} ${s.material} вне ${ok.length?ok[0]+'–'+ok.at(-1):'—'} для ${cls} (§8: доля по классу, кратно 5, минимум 10)`);
  else if(special&&s.count!==ok[0])errs.push(`створки ${i+1}: счётчик ${s.count}, для четырёх типов нужен наименьший ${ok[0]} (§7)`);}
 return errs;}
// Twig's repair of the fifth place (17 §8 «Twig Ремонт пятого места», the owner's wave plan of 2026-12-13): one repair; its
// count a share of its material's work (the material's cells on the board) by class (Normal 10–20 %, Hard 20–35 %, Super
// Hard 30–45 %), a multiple of 5, at least 5, the material at least 40 units; an additional one and an introduction at the
// class's lower bound (an introduction Normal's); repaired on the saved solution by 60 % W (measure.mjs repairCheck).
export const REPAIR={count:[[.1,.2],[.2,.35],[.3,.45]],minWork:40,minCount:5,step:5};
// the count values a material of W units admits for a class: multiples of 5 in the class range, at least 5
export function repairCounts(cls,W){const [lo,hi]=REPAIR.count[CLASSES.indexOf(cls)],out=[];if(W<REPAIR.minWork)return out;
 for(let c=Math.max(REPAIR.minCount,Math.ceil(lo*W/REPAIR.step-1e-9)*REPAIR.step);c<=hi*W+1e-9;c+=REPAIR.step)out.push(c);return out;}
// the dose errors of a level's repair for a class and role (dosesOk, audit.mjs): its count one of repairCounts of its
// material's work, an additional one (or an introduction, called with role 'add') the lowest
export function repairCountErrors(level,cls,role='lead'){const r=level.repair;if(!r)return [];const W=workOf(level,r.material),ok=repairCounts(cls,W);
 if(W<REPAIR.minWork)return [`ремонт: работы материала ${r.material} ${W} < ${REPAIR.minWork} (§8)`];
 if(!ok.includes(r.count))return [`ремонт: требование ${r.count} из ${W} ${r.material} вне ${ok.length?ok[0]+'–'+ok.at(-1):'—'} для ${cls} (§8: доля по классу, кратно 5, минимум 5)`];
 if(role==='add'&&r.count!==ok[0])return [`ремонт: в дополнительной роли требование ${r.count}, нужно наименьшее ${ok[0]} (§8)`];
 return [];}
// the repair for a candidate (17 §8): among the materials of 40+ units, the one whose count is reached soonest: the later of
// where its first `count` cells lie (their mean access depth `d` as a share of the deepest) and where in the dealt queue
// (`tray`, read row by row) its pods have brought `count` units, so the fifth place comes in the first part of the level
// whatever the class's blend did to the queue (a little noise between close materials); the count at the dose place `pos`
// of its range (an additional one and an introduction the lowest)
function pickRepair(board,g,d,tray,pods,cls,role,intro,pos,r){const by={};for(let i=0;i<g.length;i++)if(CODES.includes(g[i]))(by[g[i]]=by[g[i]]||[]).push(d[i]);
 for(const [m,x,k] of wellWork(board,d))for(let q=0;q<k;q++)(by[m]=by[m]||[]).push(x);
 const maxD=Math.max(1,...Object.values(by).flat().filter(x=>x<Infinity)),rows=Math.max(...tray.map(t=>t.length)),queue=[];
 for(let k=0;k<rows;k++)for(const st of tray)if(k<st.length)queue.push(st[k]);
 const opts=[];
 for(const [c,ds] of Object.entries(by)){const counts=repairCounts(intro?'Normal':cls,ds.length);if(!counts.length)continue;
  const count=intro||role==='add'?counts[0]:counts[pos===null?Math.floor(r()*counts.length):Math.round(pos*(counts.length-1))];
  ds.sort((a,b)=>a-b);const first=ds.slice(0,count);if(first.some(x=>!(x<Infinity)))continue;
  let got=0,at=queue.length;for(let q=0;q<queue.length;q++)if(pods[queue[q]].color===c&&(got+=pods[queue[q]].count)>=count){at=q+1;break;}
  opts.push({material:c,count,score:Math.max(first.reduce((a,b)=>a+b,0)/count/maxD,at/queue.length)+.1*r()});}
 if(!opts.length)return null;opts.sort((a,b)=>a.score-b.score);return {material:opts[0].material,count:opts[0].count};}
// Bloom's seed (17 §8 «Bloom Семечко», the owner, 2026-12-28; README «Seed»): one capsule of a pod's own material and count
// waits in the pod that carries it (the parent) until the parent's work is done, then the player plants it before the top
// of one of two columns, known from the start. SEED.quota: the capsule's count (preferred; the four-type recipe's 10–25,
// 17 §7), smaller only for a material of less than SEED.small units; SEED.at: when the parent's work is done, a share of
// the launches of a patient game; SEED.late: how many launches later than that the capsule's pod stood in the queue, the
// more the longer it lies on its column without work (the choice of the column is which pods wait behind it); on the saved
// solution the seed is ripe before 80 % W (measure.mjs SEED_BY, seedCheck).
export const SEED={quota:[10,30],special:[10,25],small:20,
 at:{intro:[.12,.4],Normal:[.12,.5],Hard:[.15,.55],'Super Hard':[.15,.6]},late:{intro:[1,5],Normal:[1,8],Hard:[3,14],'Super Hard':[4,18]}};
// the pods of a level's seeds: parents and capsules, never linked, never hidden
export const seedPods=level=>new Set((level.seeds||[]).flatMap(s=>[s.parent,s.child]));
// the quota errors of a level's seeds (dosesOk, audit.mjs); the pods, columns and stages are the engine's to check (validate)
export function seedErrors(level,{special=false}={}){const errs=[],[lo,hi]=special?SEED.special:SEED.quota;
 for(const [i,s] of (level.seeds||[]).entries()){const p=level.pods[s.child],W=workOf(level,p.color);
  if(p.count>hi||(p.count<lo&&W>=SEED.small))errs.push(`семечко ${i+1}: квота капсулы ${p.count} (${p.color}) вне ${lo}–${hi} (§8)`);}
 return errs;}
// One patient game on a queue (as latchTiming: every launch settles, the pod with the most reachable work first): the launch
// each pod is made at (`tap`), the launch after which its work is done (`done`, Infinity if never in that game), and each
// column's head after every launch (`heads`). (A board may carry seeds already picked, as latchTiming.)
export function queueTiming(board,tray,pods){const {idle:R}=engineSync(),lv={id:1,title:'t',w:board.w,h:board.h,rowsBottomFirst:board.rowsBottomFirst,entries:board.entries,capacity:5,pods,tray,...(board.hero?{hero:board.hero}:{}),...(board.seeds?{seeds:board.seeds}:{}),...objectsOf(board)};
 let s=R.create(lv,5),n=0;const tap=pods.map(()=>Infinity),done=pods.map(()=>Infinity),heads=[[...s.heads]];
 for(let g=0;g<4*pods.length&&s.status==='Playing';g++){const mv=R.legal(s);if(!mv.length)break;let a=mv.find(x=>x.type!=='tap');
  if(!a){const t=R.reach(s).targets,work=c=>t.reduce((k,i)=>k+(R.targetColour(s,i)===c),0);a=mv.slice().sort((x,y)=>work(s.meta.colours[y.pod])-work(s.meta.colours[x.pod]))[0];}
  s=R.step(s,a).state;if(a.type==='tap'){for(const p of a.pods||[a.pod])tap[p]=n;n++;heads.push([...s.heads]);}
  for(let p=0;p<pods.length;p++)if(done[p]===Infinity&&tap[p]<Infinity&&s.remaining[p]===0)done[p]=n;}
 return {tap,done,heads,launches:n};}
// `want` seeds on a candidate's dealt queue (`tray` is changed: each capsule leaves its column). On a patient game of the
// queue (queueTiming) the parent is a pod of the upper half whose work is done in SEED.at of the launches; the capsule a pod
// of the quota from the third row down, of another material, launched SEED.late after that moment (a pod that game never
// reached counts as its last); the two columns still hold two pods at that moment, not on an introduction rather those
// whose tops that game wants at different times (one now, one later), so that it matters which one waits. The start heights
// stay within 2 (17 §6: the capsules are not part of them). avoid: the accents' materials. Returns {seeds} or {error}.
export function pickSeeds(board,tray,pods,want,cls,r,{intro=false,special=false,avoid=null}={}){const key=intro?'intro':cls,[qLo,qHi]=special?SEED.special:SEED.quota,[aLo,aHi]=SEED.at[key],[lLo,lHi]=SEED.late[key],
  acc=new Set(avoid||[]),work={},seeds=[],used=new Set();for(const p of pods)work[p.color]=(work[p.color]||0)+p.count;
 for(let k=0;k<want;k++){const tm=queueTiming(seeds.length?{...board,seeds}:board,tray,pods),row=new Map(),col=new Map(),n=Math.max(1,tm.launches),order=pods.length;
  tray.forEach((st,c)=>st.forEach((p,i)=>{row.set(p,i);col.set(p,c);}));const half=Math.ceil(Math.max(...tray.map(t=>t.length))/2);
  const at=p=>tm.tap[p]<Infinity?tm.tap[p]:n+row.get(p),free=p=>!used.has(p)&&!pods[p].group&&!pods[p].mystery&&row.has(p),opts=[];
  for(const p of row.keys()){if(!free(p)||row.get(p)>half||!(tm.done[p]<Infinity))continue;const share=tm.done[p]/order;
   const early=share<aLo?aLo-share:share>aHi?share-aHi:0;if(early>.15)continue;
   for(const q of row.keys()){if(q===p||!free(q)||row.get(q)<2||pods[q].color===pods[p].color||acc.has(pods[q].color))continue;const c=pods[q].count;
    if(c>qHi||(c<qLo&&(intro||work[pods[q].color]>=SEED.small)))continue;
    const hs=tray.map((t,i)=>t.length-(i===col.get(q)));if(Math.max(...hs)-Math.min(...hs)>2)continue;
    const late=at(q)-tm.done[p];if(late<1)continue;const off=late<lLo?lLo-late:late>lHi?late-lHi:0;
    opts.push({p,q,score:early*20+off+(intro?.05*c:0)+r()*3});}}
  if(!opts.length)return {error:'семечко: нет родителя и капсулы на 10–30 с нужным временем созревания (17 §8)'};
  opts.sort((a,b)=>a.score-b.score);let made=null;
  for(const o of opts.slice(0,8)){const heads=tm.heads[tm.done[o.p]]||tm.heads.at(-1),next=tray.map((st,c)=>st.slice(heads[c]).filter(p=>p!==o.q)),pairs=[];
   for(let a=0;a<tray.length;a++)for(let b=a+1;b<tray.length;b++){if(next[a].length<2||next[b].length<2)continue;
    pairs.push({a,b,score:(intro?0:-Math.min(6,Math.abs(at(next[a][0])-at(next[b][0]))))+r()*3});}
   if(!pairs.length)continue;pairs.sort((x,y)=>x.score-y.score);made={parent:o.p,child:o.q,columns:[pairs[0].a,pairs[0].b]};break;}
  if(!made)return {error:'семечко: к созреванию нет двух колонок с подами (17 §8)'};
  tray[col.get(made.child)].splice(row.get(made.child),1);used.add(made.parent);used.add(made.child);seeds.push(made);}
 return {seeds:seeds.sort((a,b)=>a.parent-b.parent)};}
// the access depth of every cell with `walls` (board indices) closed, as depths()
function depthsWith(board,walls){const {w,h,rowsBottomFirst:rows,entries}=board,g=rows.join(''),wall=new Uint8Array(w*h),d=new Float64Array(w*h).fill(Infinity),dq=[];for(const i of [...walls,...wellCells(board)])wall[i]=1;
 for(const e of entries){d[e]=0;dq.push(e);}
 while(dq.length){const c=dq.shift(),x=c%w,y=Math.floor(c/w);for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(u<0||v<0||u>=w||v>=h)continue;const n=v*w+u;if(g[n]==='#'||g[n]==='b'||wall[n])continue;
  const cost=CODES.includes(g[c])?1:0,nd=d[c]+cost;if(nd<d[n]){d[n]=nd;cost?dq.push(n):dq.unshift(n);}}}
 return d;}
// Places `n` shutters on a board (17 §7, §8): each a full rectangle of colour cells (sides 3–8, aspect at most 2, the area
// of the dose), never an entry, a cell of `avoid` (board indices: a channel's cells and routes, accents), off the start front
// (every cell at access depth 1+), its mean depth near 45 % of the deepest colour cell's (in depth[0]–depth[1]), never
// closing another colour cell off (with the rectangle as a wall every colour cell outside stays reachable), gap 2 from
// another shutter; its material the one whose counter (shutterCounts: the lead its dose place pos in the range, an
// additional one and an introduction the lower bound) is at most outMax of its work outside every shutter, preferably a
// material scarce under the rectangle (so the player opens it working elsewhere). role: 'lead' | 'add'. Deterministic by r.
// Returns [{cells (sorted), material, count, rect: [x, y, w, h] (board, bottom first)}] or null.
export function placeShutters(board,{n=1,cls='Normal',role='lead',intro=false,pos=null,r=Math.random,avoid=null,special=false}={}){const {w,h}=board,g=board.rowsBottomFirst.join(''),{d}=depths(board,-1),ci=CLASSES.indexOf(intro?'Normal':cls),bad=new Set(avoid||[]);
 const isCol=i=>CODES.includes(g[i]),N=[...g].filter(c=>CODES.includes(c)).length,vol={};for(const c of g)if(CODES.includes(c))vol[c]=(vol[c]||0)+1;
 // (a well's deliveries are its material's work too, and it keeps its gap)
 for(const o of board.wells||[])vol[o.material]=(vol[o.material]||0)+o.count;const wellRects=(board.wells||[]).map(o=>rectOf(o.cells,w));
 let maxD=0;for(let i=0;i<g.length;i++)if(isCol(i)&&d[i]<Infinity)maxD=Math.max(maxD,d[i]);if(maxD<4)return null;
 const [aLo,aHi]=special?QUARTET.shutterArea:SHUTTER.area[intro?'lead':role][ci],share=intro?aLo:aLo+(aHi-aLo)*(pos??r()),area=Math.max(9,share*N/n);
 const shapes=[];for(let a=SHUTTER.side[0];a<=SHUTTER.side[1];a++)for(let b=SHUTTER.side[0];b<=SHUTTER.side[1];b++)if(Math.max(a,b)<=2*Math.min(a,b))shapes.push([a,b,Math.abs(a*b-area)/area]);
 shapes.sort((u,v)=>u[2]-v[2]);const near=shapes.filter(s=>s[2]<=shapes[0][2]+.15).slice(0,4);
 const placed=[],under=new Set(),near2=(rc,o)=>rc[0]<o[0]+o[2]+SHUTTER.gap&&o[0]<rc[0]+rc[2]+SHUTTER.gap&&rc[1]<o[1]+o[3]+SHUTTER.gap&&o[1]<rc[1]+rc[3]+SHUTTER.gap;
 const [dLo,dHi]=SHUTTER.depth,aim=.45*maxD;
 for(let k=0;k<n;k++){const opts=[];
  for(const [sw,sh] of near){if(special&&(sw*sh<aLo*N-1e-9||sw*sh>Math.max(aHi*N,9)))continue;for(let y=2;y+sh<=h-2;y++)for(let x=2;x+sw<=w-2;x++){const rc=[x,y,sw,sh];if(placed.some(o=>near2(rc,o.rect))||wellRects.some(o=>near2(rc,o)))continue;let ok=true,sum=0;
   for(let yy=y;yy<y+sh&&ok;yy++)for(let xx=x;xx<x+sw;xx++){const i=yy*w+xx;if(!isCol(i)||bad.has(i)||under.has(i)||board.entries.includes(i)||!(d[i]>=1&&d[i]<Infinity)){ok=false;break;}sum+=d[i];}
   if(!ok)continue;const md=sum/(sw*sh);if(md<dLo*maxD||md>dHi*maxD)continue;opts.push({rc,sc:Math.abs(md-aim)/maxD+.15*r()});}}
  opts.sort((u,v)=>u.sc-v.sc);let pick=null;
  for(const o of opts.slice(0,60)){const [x,y,sw,sh]=o.rc,cells=[];for(let yy=y;yy<y+sh;yy++)for(let xx=x;xx<x+sw;xx++)cells.push(yy*w+xx);
   const all=[...under,...cells],dw=depthsWith(board,all),inside=new Set(all);let closes=false;for(let i=0;i<g.length;i++)if(isCol(i)&&!inside.has(i)&&d[i]<Infinity&&!(dw[i]<Infinity)){closes=true;break;}if(closes)continue;
   // the material and its counter
   const inRect={};for(const i of cells)inRect[g[i]]=(inRect[g[i]]||0)+1;let mat=null;
   for(const [m,W] of Object.entries(vol)){const counts=shutterCounts(intro?'Normal':cls,W);if(!counts.length)continue;const out=W-all.filter(i=>g[i]===m).length,t=intro||special||role==='add'?0:(pos??r());
    const want=counts[Math.round(t*(counts.length-1))],c=[...counts].sort((u,v)=>Math.abs(u-want)-Math.abs(v-want)).find(c=>c<=SHUTTER.outMax*out);if(c==null)continue;
    const sc=(inRect[m]||0)/cells.length+.5*(placed.some(s=>s.material===m)?1:0)-.2*Math.min(1,W/(N/4))+.1*r();if(!mat||sc<mat.sc)mat={m,c,sc};}
   if(!mat)continue;pick={cells:cells.sort((u,v)=>u-v),material:mat.m,count:mat.c,rect:o.rc};break;}
  if(!pick)return null;placed.push(pick);for(const i of pick.cells)under.add(i);}
 return placed;}
// The same shutters on a board whose materials changed a little (an accent painted over a counted material, 17 §6): each
// counter kept when shutterCounts of the material's work there still holds it, else the nearest that does (at most outMax
// of the work outside every shutter and every cell of `also`: the level's buds, which placeBuds kept out of that work too);
// null when one has none.
// (special: four types keep the lowest counter, 17 §7)
export function refitShutters(board,shutters,cls,{also=[],special=false}={}){const g=board.rowsBottomFirst.join(''),under=new Set([...shutters.flatMap(s=>s.cells),...also]);
 const out=[];for(const s of shutters){const W=workOf(board,s.material),outside=W-[...under].filter(i=>g[i]===s.material).length;
  const c=shutterCounts(cls,W).filter(c=>c<=SHUTTER.outMax*outside).sort((a,b)=>special?a-b:Math.abs(a-s.count)-Math.abs(b-s.count))[0];if(c==null)return null;out.push({...s,count:c});}
 return out;}
// the shutters in the engine's format (a level's `shutters`)
export const shuttersOf=list=>list.map(s=>({cells:s.cells.slice(),material:s.material,count:s.count}));

// Bloom's closed bud (17 §8 «Bloom Закрытый бутон», §9, the owner, 2026-12-24; README «Bud», «Bud in the builder»): as the
// shutters, but with no material: the counter is a share of ALL the work W (the board's colour cells) by class (Normal
// 20–35 %, Hard 30–50 %, Super Hard 40–60 %; the special recipes of 17 §7 that name «бутон на 2–4% N», four types, 10–20 %),
// a multiple of 5, at least 10, an additional bud and an introduction at the class's lower bound (an introduction Normal's);
// at most `outMax` of the work outside every bud and shutter (so it opens while that work goes on). The closed area of the
// lead buds 3–8 / 5–12 / 8–15 % N, an additional one 2–5 % N, an introduction Normal's minimum; each a rectangle with sides
// 3–12 (the owner approved the look on a 10 × 12 one), aspect at most 2, `gap` from every other bud and shutter; every bud opens on the saved solution before `by` of W
// (measure.mjs budCheck).
export const BUD={area:{lead:[[.03,.08],[.05,.12],[.08,.15]],add:[[.02,.05],[.02,.05],[.02,.05]]},count:[[.2,.35],[.3,.5],[.4,.6]],special:[.1,.2],specialArea:[[.02,.04],[.02,.03]],specialCap:.06,minCount:10,step:5,side:[3,12],outMax:.85,depth:[.15,.8],gap:2,by:.8,hold:.25};
// the areas of a bud's admissible shapes (sides 3–12, aspect at most 2), smallest first
export const BUD_SHAPES=(()=>{const s=new Set();for(let a=BUD.side[0];a<=BUD.side[1];a++)for(let b=BUD.side[0];b<=BUD.side[1];b++)if(Math.max(a,b)<=2*Math.min(a,b))s.add(a*b);return [...s].sort((u,v)=>u-v);})();
// with shutters on the same level the closed area of both kinds together (17 §8): at most 15 / 20 / 25 % N by class
export const CLOSED_MAX=[.15,.2,.25];
// a special recipe of 17 §7 (four types, «… + бутон на 2–4% N»): the bud's threshold 10–20 % W, its area 2–4 % N (2–3 % N
// beside shutters, the two together at most 6 % N: BUD.specialArea, specialCap). (dosesOk takes only the four types of QUARTET.)
export const budSpecial=types=>(types||[]).filter(t=>t&&t!=='none').length>=4;
// three pod types with the bud leading (17 §7: «для трёх типов нижняя половина диапазона ведущей механики применяется к
// каждой её численной дозе»): the lower half of its number (doses), its area and its counter (budDose)
export const budHalf=types=>{const t=(types||[]).filter(x=>x&&x!=='none'),pr=podRoles(t);return t.includes('bud')&&pr.count>=3&&pr.role('bud')==='lead';};
// a bud's dose ranges for a class and role (17 §7, §8, §9): area as shares of N, counter as shares of all the work W; an
// introduction Normal's lead ranges (the builder takes their minimum); `half` the lower half of the lead's (budHalf);
// `special` the special recipes' (budSpecial; `shutters`: the recipe has shutters too)
export function budDose(cls,{role='lead',intro=false,half=false,special=false,shutters=false}={}){const ci=CLASSES.indexOf(intro?'Normal':cls);
 const area=special?BUD.specialArea[shutters?1:0].slice():BUD.area[intro?'lead':role][ci].slice(),count=special?BUD.special.slice():BUD.count[ci].slice();
 if(half&&role==='lead'&&!intro&&!special){area[1]=(area[0]+area[1])/2;count[1]=(count[0]+count[1])/2;}
 return {area,count};}
// the counter values all the work W admits for a class: multiples of 5 in the class range (`half`: its lower half), at least 10
export function budCounts(cls,W,{special=false,half=false}={}){const [lo,hi]=budDose(cls,{special,half}).count,out=[];
 for(let c=Math.max(BUD.minCount,Math.ceil(lo*W/BUD.step-1e-9)*BUD.step);c<=hi*W+1e-9;c+=BUD.step)out.push(c);return out;}
// the dose errors of a level's buds for a class and role (dosesOk, audit.mjs): each counter one of budCounts of all the
// work (the lead with three types its lower half, `half`), an additional one (or an introduction, called with role 'add')
// the lowest
export function budCountErrors(level,cls,role='lead',{special=false,half=false}={}){const W=workOf(level),ok=budCounts(cls,W,{special,half:half&&role==='lead'}),errs=[];
 for(const [i,b] of (level.buds||[]).entries()){
  if(!ok.includes(b.count))errs.push(`бутон ${i+1}: счётчик ${b.count} из всей работы ${W} вне ${ok.length?ok[0]+'–'+ok.at(-1):'—'} для ${cls} (§8: доля по классу, кратно 5, минимум 10)`);
  else if(role==='add'&&b.count!==ok[0])errs.push(`бутон ${i+1}: в дополнительной роли счётчик ${b.count}, нужен наименьший ${ok[0]} (§8)`);}
 return errs;}
// the area errors of a level's buds (dosesOk, audit.mjs; 17 §7, §8, §9): the lead buds' total area in the class's range of N
// (`half`: its lower half), an additional one in 2–5 % N, an introduction at Normal's minimum, each rounded to whole shapes as
// placeBuds does (a dose under the smallest shape takes the 3 × 3 one; an introduction the shapes nearest the minimum)
export function budAreaErrors(level,cls,role='lead',{special=false,half=false,intro=false}={}){const bs=level.buds||[];if(!bs.length)return [];
 const N=cellsOf(level),k=bs.length,A=bs.reduce((s,b)=>s+b.cells.length,0),[lo,hi]=budDose(cls,{role,intro,half,special,shutters:!!(level.shutters&&level.shutters.length)}).area;
 const top=Math.max(hi*N,BUD_SHAPES[0]*k),max=intro?Math.min(top,(BUD_SHAPES.find(a=>a>=lo*N-1e-9)??Infinity)+.15*Math.max(BUD_SHAPES[0],lo*N)):top;
 const pc=x=>Math.round(x*1000)/10;
 return A<lo*N-1e-9||A>max+1e-9?[`бутоны: площадь ${A} (${pc(A/N)} % N) вне ${pc(lo)}–${pc(intro?max/N:hi)} % N для ${intro?'знакомства':cls}${role==='add'?' в дополнительной роли':''} (§8)`]:[];}
// the combined closed area of shutters and buds on one level (17 §8): with both kinds at most CLOSED_MAX of N (a special
// recipe of 17 §7 6 % N), never overlapping (the engine refuses an overlap); null when it holds
export function closedAreaError(level,cls,{special=false}={}){const sh=(level.shutters||[]).flatMap(s=>s.cells),bs=(level.buds||[]).flatMap(b=>b.cells);if(!sh.length||!bs.length)return null;
 const N=cellsOf(level),cap=special?BUD.specialCap:CLOSED_MAX[CLASSES.indexOf(cls)],share=(sh.length+bs.length)/N;
 return share>cap+1e-9?`створки и бутоны вместе закрывают ${Math.round(share*1000)/10} % N, больше ${Math.round(cap*100)} % для ${cls} (§8)`:null;}
// the material a bud holds most of (its cells under the bud as a share of that material's cells), for the notes (17 §8
// «Раскрытие должно менять полезность лотов»): {material, under, share}
export function budHeld(g,cells){const vol={},inR={};for(const c of g)if(CODES.includes(c))vol[c]=(vol[c]||0)+1;for(const i of cells)if(CODES.includes(g[i]))inR[g[i]]=(inR[g[i]]||0)+1;
 let best=null;for(const [m,k] of Object.entries(inR)){const share=k/vol[m];if(!best||share>best.share||(share===best.share&&k>best.under))best={material:m,under:k,share:Math.round(share*1000)/1000};}return best;}
// the bounding rectangle [x, y, w, h] of a list of cells (a shutter's, for the gap between objects)
const rectOf=(cells,w)=>{const xs=cells.map(c=>c%w),ys=cells.map(c=>Math.floor(c/w)),x=Math.min(...xs),y=Math.min(...ys);return [x,y,Math.max(...xs)-x+1,Math.max(...ys)-y+1];};
// Places `n` buds on a board (17 §7, §8), after its shutters (board.shutters): each a full rectangle of colour cells (sides
// 3–12, aspect at most 2, the area of the dose, with shutters the combined area at most CLOSED_MAX of N), never an entry, a
// hidden cell, a cell of `avoid` (board indices: a channel's cells and routes, accents) or a cell under a shutter or another
// bud, `gap` from each of them, off the start front (every cell at access depth 1+), its mean depth near 45 % of the
// deepest colour cell's (in depth[0]–depth[1]), never closing another colour cell off; preferred a rectangle holding much of
// one material (at least `hold` of its own cells that material), so that material's pods taken early wait (17 §8:
// «Раскрытие должно менять полезность лотов»). Its counter (budCounts of all the work: the lead its dose place pos in the
// range, the next ones drawn, an additional one and an introduction the lower bound) at most outMax of the work outside
// every bud and shutter, and each shutter's counter still at most SHUTTER.outMax of its material outside them.
// role: 'lead' | 'add'. Deterministic by r. Returns [{cells (sorted), count, rect: [x, y, w, h], held}] or null.
export function placeBuds(board,{n=1,cls='Normal',role='lead',intro=false,pos=null,r=Math.random,avoid=null,special=false,half=false}={}){const {w,h}=board,g=board.rowsBottomFirst.join(''),{d}=depths(board,-1),ci=CLASSES.indexOf(intro?'Normal':cls),bad=new Set([...(avoid||[]),...(board.hiddenCells||[])]);
 const isCol=i=>CODES.includes(g[i]),N=[...g].filter(c=>CODES.includes(c)).length,vol={};for(const c of g)if(CODES.includes(c))vol[c]=(vol[c]||0)+1;
 let maxD=0;for(let i=0;i<g.length;i++)if(isCol(i)&&d[i]<Infinity)maxD=Math.max(maxD,d[i]);if(maxD<4)return null;
 const shut=board.shutters||[],shutN=shut.reduce((k,s)=>k+s.cells.length,0),others=[...shut,...(board.buds||[]),...(board.wells||[])].map(o=>({rect:rectOf(o.cells,w)}));
 const [aLo,aHi]=budDose(cls,{role,intro,half,special,shutters:shut.length>0}).area,cap=shut.length?(special?BUD.specialCap:CLOSED_MAX[ci])*N-shutN:Infinity;
 let share=intro?aLo:aLo+(aHi-aLo)*(pos??r());const area=Math.min(Math.max(9,share*N/n),cap/n);if(area<9)return null;
 // the shapes nearest the area, inside the dose's range and the combined cap where one fits
 let shapes=[];for(let a=BUD.side[0];a<=BUD.side[1];a++)for(let b=BUD.side[0];b<=BUD.side[1];b++)if(Math.max(a,b)<=2*Math.min(a,b)&&a*b*n<=cap+1e-9)shapes.push([a,b,Math.abs(a*b-area)/area]);
 // (a dose under the smallest shape takes the 3 × 3 one; none in the dose: no bud, the caller tries another number)
 shapes=shapes.filter(s=>s[0]*s[1]*n>=aLo*N-1e-9&&(s[0]*s[1]*n<=aHi*N+1e-9||s[0]*s[1]===BUD_SHAPES[0]));if(!shapes.length)return null;
 shapes.sort((u,v)=>u[2]-v[2]);const near=shapes.filter(s=>s[2]<=shapes[0][2]+.15).slice(0,4);
 const placed=[],under=new Set(shut.flatMap(s=>s.cells)),near2=(rc,o)=>rc[0]<o[0]+o[2]+BUD.gap&&o[0]<rc[0]+rc[2]+BUD.gap&&rc[1]<o[1]+o[3]+BUD.gap&&o[1]<rc[1]+rc[3]+BUD.gap;
 for(const b of board.buds||[])for(const i of b.cells)under.add(i);
 const [dLo,dHi]=BUD.depth,aim=.45*maxD,counts=budCounts(intro?'Normal':cls,workOf(board),{special,half:half&&role==='lead'&&!intro});if(!counts.length)return null;
 for(let k=0;k<n;k++){const opts=[];
  for(const [sw,sh] of near)for(let y=2;y+sh<=h-2;y++)for(let x=2;x+sw<=w-2;x++){const rc=[x,y,sw,sh];if(others.some(o=>near2(rc,o.rect))||placed.some(o=>near2(rc,o.rect)))continue;let ok=true,sum=0;
   for(let yy=y;yy<y+sh&&ok;yy++)for(let xx=x;xx<x+sw;xx++){const i=yy*w+xx;if(!isCol(i)||bad.has(i)||under.has(i)||board.entries.includes(i)||!(d[i]>=1&&d[i]<Infinity)){ok=false;break;}sum+=d[i];}
   if(!ok)continue;const md=sum/(sw*sh);if(md<dLo*maxD||md>dHi*maxD)continue;
   const inRect={};for(let yy=y;yy<y+sh;yy++)for(let xx=x;xx<x+sw;xx++){const c=g[yy*w+xx];inRect[c]=(inRect[c]||0)+1;}
   let hold=0;for(const [m,q] of Object.entries(inRect))if(q>=BUD.hold*sw*sh)hold=Math.max(hold,q/vol[m]);
   opts.push({rc,sc:Math.abs(md-aim)/maxD-.5*hold+.15*r()});}
  opts.sort((u,v)=>u.sc-v.sc);let pick=null;
  for(const o of opts.slice(0,60)){const [x,y,sw,sh]=o.rc,cells=[];for(let yy=y;yy<y+sh;yy++)for(let xx=x;xx<x+sw;xx++)cells.push(yy*w+xx);
   const all=[...under,...cells],dw=depthsWith(board,all),inside=new Set(all);let closes=false;for(let i=0;i<g.length;i++)if(isCol(i)&&!inside.has(i)&&d[i]<Infinity&&!(dw[i]<Infinity)){closes=true;break;}if(closes)continue;
   // the shutters' counters keep enough of their material outside every object
   if(shut.some(s=>s.count>SHUTTER.outMax*(vol[s.material]-all.filter(i=>g[i]===s.material).length)))continue;
   // the counter: of all the work, at most outMax of the work outside every bud and shutter
   const out=workOf(board)-all.filter(isCol).length,t=intro||role==='add'?0:k===0?(pos??r()):r(),want=counts[Math.round(t*(counts.length-1))];
   const c=[...counts].sort((u,v)=>Math.abs(u-want)-Math.abs(v-want)).find(c=>c<=BUD.outMax*out);if(c==null)continue;
   pick={cells:cells.sort((u,v)=>u-v),count:c,rect:o.rc,held:budHeld(g,cells)};break;}
  if(!pick)return null;placed.push(pick);for(const i of pick.cells)under.add(i);}
 return placed;}
// The same buds on a board whose materials or cells changed a little (an accent painted over cells under or outside them,
// 17 §6): each counter kept when budCounts of the board's work still holds it, else the nearest that does (at most outMax of
// the work outside every bud and shutter); null when one has none. (A recolouring keeps every colour cell, so the counters
// normally stay as they are.) With `pos` the first bud's counter goes to that dose place of its range instead (17 §7: the
// lead's counter follows the attempt's place, tune.mjs; `half` the lead's lower half with three types).
export function refitBuds(board,buds,cls,{special=false,half=false,pos=null}={}){const g=board.rowsBottomFirst.join(''),N=workOf(board),under=new Set([...buds.flatMap(b=>b.cells),...shutterCells(board)]);
 const out=N-[...under].filter(i=>CODES.includes(g[i])).length,res=[],counts=budCounts(cls,N,{special,half});
 for(const [k,b] of buds.entries()){const want=k===0&&pos!=null&&counts.length?counts[Math.round(pos*(counts.length-1))]:b.count;
  const c=counts.filter(c=>c<=BUD.outMax*out).sort((u,v)=>Math.abs(u-want)-Math.abs(v-want))[0];if(c==null)return null;res.push({...b,count:c});}
 return res;}
// the buds in the engine's format (a level's `buds`)
export const budsOf=list=>list.map(b=>({cells:b.cells.slice(),count:b.count}));

// Drop's well (17 §8 «Drop Колодец», §9, the owner, 2026-12-27; README «Well», «Well in the builder»): deliveries D of the
// lead wells together 5–10 / 10–20 / 15–25 % of N by class, a multiple of 5 for each well, at least 5; an additional one
// the lowest value of 5–8 % N, an introduction Normal's lowest; the material of the level's palette, two wells two
// materials. The place (not in 17; the builder's own rule): the level takes a rectangle of the picture's cells out (the
// level's overlay.keys, as a latch's key spots), `side` cells a side and about `wide` of the board's width, so that the
// number and the jumps read on a phone, nearly square; inside one flat colour area (at least `flat` of its cells one
// colour; it touches at most `parts` of the picture's features, one-colour areas of up to `feature` of N: an eye, a mouth), enclosed all round (never open at the start), `gap` from other objects, its edge at `depth`
// of the deepest cell, never closing a colour cell off; preferred where it stands in the way (its opening shortens the way
// to many cells). A well that some cell is reached only through is filled on the saved solution before 80 % of W
// (measure.mjs wellCheck).
export const WELL={share:{lead:[[.05,.1],[.1,.2],[.15,.25]],add:[[.05,.08],[.05,.08],[.05,.08]]},step:5,minCount:5,most:120,side:[5,10],wide:.17,depth:[.1,.7],aim:.35,gap:2,minWork:20,keep:.4,flat:.6,parts:2,feature:.015};
// three pod types with the well leading: the lower half of its deliveries (17 §7), as budHalf
export const wellHalf=types=>{const t=(types||[]).filter(x=>x&&x!=='none'),pr=podRoles(t);return t.includes('well')&&pr.count>=3&&pr.role('well')==='lead';};
// the totals of deliveries a board of N colour cells admits for a class and role: multiples of 5 in the range (an
// introduction Normal's lead range), an additional one and an introduction only the lowest
export function wellTotals(cls,N,{role='lead',intro=false,half=false}={}){let [lo,hi]=WELL.share[intro?'lead':role][CLASSES.indexOf(intro?'Normal':cls)];if(half&&role==='lead'&&!intro)hi=(lo+hi)/2;
 const out=[];for(let c=Math.max(WELL.minCount,Math.ceil(lo*N/WELL.step-1e-9)*WELL.step);c<=hi*N+1e-9;c+=WELL.step)out.push(c);return intro||role==='add'?out.slice(0,1):out;}
// the errors of a level's wells for a class and role (dosesOk, audit.mjs): the total one of wellTotals, each a multiple of 5
// and at least 5, a material that has cells on the board
export function wellErrors(level,cls,role='lead',{intro=false,half=false}={}){const ws=level.wells||[];if(!ws.length)return [];
 const N=cellsOf(level),ok=wellTotals(cls,N,{role,intro,half}),D=ws.reduce((s,o)=>s+o.count,0),errs=[],g=level.rowsBottomFirst.join('');
 for(const [i,o] of ws.entries()){if(o.count%WELL.step||o.count<WELL.minCount)errs.push(`колодец ${i+1}: доставок ${o.count}, нужно кратно 5 и не меньше 5 (§8)`);
  if(!g.includes(o.material))errs.push(`колодец ${i+1}: материала ${o.material} нет в палитре уровня (§8)`);}
 if(!ok.includes(D))errs.push(`колодцы: доставок ${D} (${Math.round(D/N*1000)/10} % N) вне ${ok.length?ok[0]+(ok.length>1?'–'+ok.at(-1):''):'—'} для ${intro?'знакомства':cls}${role==='add'?' в дополнительной роли':''} (§8)`);
 return errs;}
// the deliveries of a board's wells as work at their edge: [material, access depth of the nearest cell, count] each
function wellWork(board,d){const {w,h}=board,g=board.rowsBottomFirst.join('');return (board.wells||[]).map(o=>{const inside=new Set(o.cells);let best=Infinity;
 for(const i of o.cells){const x=i%w;for(const j of [i>=w?i-w:-1,i+w<w*h?i+w:-1,x>0?i-1:-1,x<w-1?i+1:-1])if(j>=0&&!inside.has(j)&&g[j]!=='#')best=Math.min(best,d[j]+(CODES.includes(g[j])?1:0));}
 return [o.material,best,o.count];});}
// a picture's measure with the deliveries of its wells added to their materials' work: volumes, D and W = N + D (17 §3: the
// pods are split and budgeted by W, the areas and shares stay with N)
export function withWork(m,wells){if(!wells||!wells.length)return m;const volumes={...m.volumes};let D=0;for(const o of wells){volumes[o.material]=(volumes[o.material]||0)+o.count;D+=o.count;}return {...m,volumes,wells,D,W:m.N+D};}
// Places `n` wells on a picture under `overlay` (picture coordinates; before the key spots and every object with cells):
// returns {overlay (its keys with the taken cells), at: [{x, y, w, h, material, count}]} or null. avoid: picture cells
// [x, y] taken by something else (a channel's spring and exits). Deterministic by r.
export function placeWells(pic,overlay=null,{n=1,cls='Normal',role='lead',intro=false,half=false,pos=null,r=Math.random,avoid=[]}={}){const p=overlaid(pic,overlay),rows=p.rows,pw=rows[0].length,ph=rows.length,base=boardOf(pic,overlay),{d}=depths(base,-1),{w,h}=base;
 const bi=(x,y)=>(h-1-(y+2))*w+x+2,inP=(x,y)=>x>=0&&y>=0&&x<pw&&y<ph,at=(x,y)=>inP(x,y)?rows[y][x]:'.',col=(x,y)=>CODES.includes(at(x,y)),g=base.rowsBottomFirst.join('');
 // the empty cells the start reaches: never under a well nor beside one
 const start=new Uint8Array(w*h),q=[...base.entries];for(const e of q)start[e]=1;for(let k=0;k<q.length;k++){const i=q[k],x=i%w;for(const j of [i-w,i+w,x>0?i-1:-1,x<w-1?i+1:-1])if(j>=0&&j<w*h&&!start[j]&&g[j]==='.'){start[j]=1;q.push(j);}}
 const solid=(x,y)=>inP(x,y)&&at(x,y)!=='#'&&!start[bi(x,y)],vol={};let N=0,maxD=0;
 for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(col(x,y)){N++;vol[at(x,y)]=(vol[at(x,y)]||0)+1;if(d[bi(x,y)]<Infinity)maxD=Math.max(maxD,d[bi(x,y)]);}
 if(maxD<4)return null;
 // the one-colour areas (4-connected) and their sizes: the small ones are the picture's features (an eye, a highlight, a mouth)
 const comp=new Int32Array(pw*ph).fill(-1),size=[];for(let y0=0;y0<ph;y0++)for(let x0=0;x0<pw;x0++){if(comp[y0*pw+x0]>=0||!col(x0,y0))continue;const k=size.length,c=at(x0,y0),st=[[x0,y0]];comp[y0*pw+x0]=k;let n=0;
  while(st.length){const [x,y]=st.pop();n++;for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(inP(u,v)&&comp[v*pw+u]<0&&at(u,v)===c){comp[v*pw+u]=k;st.push([u,v]);}}}size.push(n);}
 const small=Math.max(6,Math.round(WELL.feature*N));
 // the side: about `wide` of the board's width; nearly square, never taller than wide
 const lo=Math.min(WELL.side[1],Math.max(WELL.side[0],Math.round(WELL.wide*w))),shapes=[];for(let a=lo;a<=Math.min(WELL.side[1],lo+2);a++)for(let b=Math.max(WELL.side[0],a-1);b<=a;b++)shapes.push([a,b]);
 const placed=[],bad=avoid.map(([x,y])=>[x,y,1,1]),near=(a,b)=>a[0]<b[0]+b[2]+WELL.gap&&b[0]<a[0]+a[2]+WELL.gap&&a[1]<b[1]+b[3]+WELL.gap&&b[1]<a[1]+a[3]+WELL.gap;
 const cellsOfRect=([x,y,a,b])=>{const cs=[];for(let yy=y;yy<y+b;yy++)for(let xx=x;xx<x+a;xx++)cs.push([xx,yy]);return cs;};
 for(let k=0;k<n;k++){const opts=[];
  for(const [a,b] of shapes)for(let y=1;y+b<ph;y++)for(let x=1;x+a<pw;x++){const rc=[x,y,a,b];if([...placed,...bad].some(o=>near(rc,o)))continue;
   let ok=true,md=Infinity;const inn={},ring={},parts=new Set();let nr=0,nc=0;
   for(let yy=y-1;yy<=y+b&&ok;yy++)for(let xx=x-1;xx<=x+a;xx++){if(!solid(xx,yy)){ok=false;break;}const edge=yy<y||yy>=y+b||xx<x||xx>=x+a,c=at(xx,yy);
    if(edge){nr++;ring[c]=(ring[c]||0)+1;if((yy<y||yy>=y+b)!==(xx<x||xx>=x+a))md=Math.min(md,d[bi(xx,yy)]+(col(xx,yy)?1:0));}else if(col(xx,yy)){nc++;inn[c]=(inn[c]||0)+1;}
    const k=inP(xx,yy)?comp[yy*pw+xx]:-1;if(k>=0&&size[k]<=small)parts.add(k);}
   if(!ok||!(md>=Math.max(1,WELL.depth[0]*maxD)&&md<=WELL.depth[1]*maxD))continue;
   // the materials it takes cells of keep most of theirs
   if(Object.entries(inn).some(([c,v])=>vol[c]-v<Math.max(WELL.minWork,WELL.keep*vol[c])))continue;
   const [mc,mv]=Object.entries(inn).sort((u,v)=>v[1]-u[1])[0]||[null,0],flat=nc?mv/nc:1,flatRing=mc?(ring[mc]||0)/nr:1;if(flat<WELL.flat||parts.size>WELL.parts)continue;
   opts.push({rc,md,mc,inn,sc:Math.abs(md/maxD-WELL.aim)+1.4*(1-flat)+.5*(1-flatRing)+.3*parts.size+.12*r()});}
  opts.sort((u,v)=>u.sc-v.sc);
  // of the best forty: none closes a colour cell off, and the one whose opening shortens the way to the most cells
  const taken=placed.flatMap(cellsOfRect);let best=null;
  for(const o of opts.slice(0,40)){const mine=[...taken,...cellsOfRect(o.rc)],ids=mine.map(([x,y])=>bi(x,y)),gone=new Set(ids),gg=[...g];for(const i of ids)gg[i]='.';
   const bb={w,h,entries:base.entries,rowsBottomFirst:Array.from({length:h},(_,y)=>gg.slice(y*w,(y+1)*w).join(''))},dw=depthsWith(bb,ids),dn=depthsWith(bb,[]);let closes=false,gain=0;
   for(let i=0;i<g.length;i++){if(gone.has(i)||!CODES.includes(g[i])||!(d[i]<Infinity))continue;if(!(dw[i]<Infinity)){closes=true;break;}if(dn[i]<dw[i])gain++;}
   if(closes)continue;const sc=o.sc-.6*Math.min(.5,gain/N);if(!best||sc<best.sc)best={...o,sc,gain};}
  if(!best)return null;placed.push(best.rc);best.rc.mc=best.mc;for(const [c,v] of Object.entries(best.inn)){vol[c]-=v;N-=v;}}
 // the deliveries: the total at its dose place, shared evenly in fives (17 §8)
 const totals=wellTotals(cls,N,{role,intro,half});if(!totals.length)return null;const D=totals[Math.round((pos??r())*(totals.length-1))],fives=even(D/WELL.step,n);if(fives.some(x=>x<1))return null;
 // the materials: 20+ cells, not the colour the well stands in (the water must read against it), its work near the well's
 // depth, two wells two materials
 const mean={},cnt={};for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(col(x,y)&&d[bi(x,y)]<Infinity){const c=at(x,y);mean[c]=(mean[c]||0)+d[bi(x,y)];cnt[c]=(cnt[c]||0)+1;}
 const used=new Set(),out=[];
 for(const [k,rc] of placed.entries()){const c=Object.keys(vol).filter(c=>vol[c]>=WELL.minWork&&!used.has(c)&&c!==rc.mc).map(c=>({c,sc:-Math.min(1,vol[c]/(N/5))*.4+.3*r()})).sort((a,b)=>a.sc-b.sc)[0];if(!c)return null;used.add(c.c);
  out.push({x:rc[0],y:rc[1],w:rc[2],h:rc[3],material:c.c,count:fives[k]*WELL.step});}
 const keys=[...((overlay&&overlay.keys)||[])];for(const [x,y] of placed.flatMap(cellsOfRect))if(col(x,y))keys.push([x,y]);
 return {overlay:{walls:(overlay&&overlay.walls)||[],sites:(overlay&&overlay.sites)||[],keys,...(overlay&&overlay.water&&overlay.water.length?{water:overlay.water}:{})},at:out};}
// placeWells' wells on a board of that picture, in the engine's format; the picture cells they stand on (carveKeySpots avoid)
export const wellsOf=(board,at)=>at.map(o=>{const cells=[];for(let y=o.y;y<o.y+o.h;y++)for(let x=o.x;x<o.x+o.w;x++)cells.push((board.h-1-(y+2))*board.w+x+2);return {cells:cells.sort((a,b)=>a-b),material:o.material,count:o.count};});
export const wellSpots=at=>at?at.flatMap(o=>{const cs=[];for(let y=o.y;y<o.y+o.h;y++)for(let x=o.x;x<o.x+o.w;x++)cs.push([x,y]);return cs;}):[];

// ---- accents for pressure on the places (17 §6 «Акценты для давления на места», §3; the owner, 2026-11-01) ----
// Colony Flow's main trick on Hard and Super Hard (sometimes Normal): a few small elements of the picture — 2–4 cubes of
// stars, decorations, details in the middle or on the background — in a material of their own whose pods come early or
// mid queue, so the player parks them and plays the rest for a while. The builder paints them as the level's recolouring
// (definition.recolor, picture coordinates); the approved picture stays as it is.
// The cluster shapes (2–4 cells, 4-connected), offsets [dx, dy]
const ACCENT_SHAPES=[[[0,0],[1,0]],[[0,0],[0,1]],[[0,0],[1,0],[2,0]],[[0,0],[0,1],[0,2]],[[0,0],[1,0],[0,1]],[[0,0],[1,0],[1,1]],[[0,0],[0,1],[1,1]],[[1,0],[0,1],[1,1]],
 [[0,0],[1,0],[0,1],[1,1]],[[0,0],[1,0],[2,0],[1,1]],[[1,0],[0,1],[1,1],[2,1]],[[0,0],[0,1],[0,2],[1,1]],[[1,0],[1,1],[1,2],[0,1]]];
// an accent sits in an area of one colour of at least this many cells (so it reads as a decoration of that area), at
// least this access depth share of the deepest colour cell (and 2), with at least this CIEDE2000 to its ground
export const ACCENT={area:30,depthShare:.3,minDepth:2,minDE:10,gap:3};
// what reads as a decoration on a ground (the owner's examples: Солнце / Снег stars on a dark sky, Фуксия / Лаванда
// flowers on green): stars and snow on a dark or blue ground, flowers on green, dark or saturated dots on a light one,
// a bright spot elsewhere; 0–1
export function decorScore(ground,a){const [L,A,B]=labOf(ground),h=(Math.atan2(B,A)*180/Math.PI+360)%360,ch=Math.hypot(A,B),La=labOf(a)[0];
 if(L<42)return ({Y:1,W:1}[a])??(La>75?.5:0);
 if(ch>18&&h>=95&&h<=180)return ({F:1,H:1,K:.8,P:.8,Y:.7,R:.6,W:.4}[a])??0;
 if(ch>15&&h>=190&&h<=290)return ({W:1,Y:.9,C:.6}[a])??(La>80?.4:0);
 if(L>80)return ({R:.8,F:.8,N:.6,V:.6,E:.5}[a])??0;
 return ({Y:.7,W:.7,F:.6,R:.5}[a])??0;}
// Picks `materials` (1–2) accent materials absent from the picture (with its overlay) and paints each in 1–maxClusters
// clusters of 2–4 cells: every cluster cell and its eight neighbours in one colour area of ACCENT.area+ cells (so the
// silhouette never changes and the accent reads as a detail of that area), deep (access depth ≥ ACCENT.minDepth and
// ACCENT.depthShare of the deepest colour cell), at least ACCENT.gap cells (Chebyshev) from any other accent cell, the
// clusters of one material spread apart. One material is painted over one ground colour (so the card's comparison can
// put it back), its CIEDE2000 to every neighbour at least ACCENT.minDE (17 §3). Deterministic by r; returns
// {recolor: [[x, y, code], …] (reading order), accents: [{code, from, cells, clusters: [[[x, y], …], …]}]} or null.
export function pickAccents(pic,overlay,r,{materials=1,maxClusters=3}={}){const p=overlaid(pic,overlay),rows=p.rows,pw=rows[0].length,ph=rows.length,board=boardOf(pic,overlay),{d}=depths(board,null);
 const at=(x,y)=>x<0||y<0||x>=pw||y>=ph?'.':rows[y][x],dep=(x,y)=>d[(board.h-1-(y+2))*board.w+x+2],present=new Set([...rows.join('')].filter(c=>CODES.includes(c)));
 // one-colour areas (4-connected) and their sizes
 const comp=new Int32Array(pw*ph).fill(-1),size=[];
 for(let y0=0;y0<ph;y0++)for(let x0=0;x0<pw;x0++){if(comp[y0*pw+x0]>=0||!CODES.includes(at(x0,y0)))continue;const k=size.length,c=at(x0,y0),q=[[x0,y0]];comp[y0*pw+x0]=k;let n=0;
  while(q.length){const [x,y]=q.pop();n++;for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const u=x+dx,v=y+dy;if(at(u,v)===c&&comp[v*pw+u]<0){comp[v*pw+u]=k;q.push([u,v]);}}}size.push(n);}
 let maxD=0;for(let y=0;y<ph;y++)for(let x=0;x<pw;x++)if(CODES.includes(at(x,y))&&dep(x,y)<Infinity)maxD=Math.max(maxD,dep(x,y));
 const dmin=Math.max(ACCENT.minDepth,Math.round(ACCENT.depthShare*maxD));
 // every placement of every shape that fits, by ground colour
 const spots={};
 for(let y=0;y<ph;y++)for(let x=0;x<pw;x++){const g=at(x,y);if(!CODES.includes(g))continue;
  for(const sh of ACCENT_SHAPES){const cells=sh.map(([dx,dy])=>[x+dx,y+dy]),inside=new Set(cells.map(([u,v])=>u+','+v));
   if(!cells.every(([u,v])=>at(u,v)===g&&comp[v*pw+u]===comp[y*pw+x]&&dep(u,v)>=dmin&&dep(u,v)<Infinity))continue;if(size[comp[y*pw+x]]<ACCENT.area)continue;
   let ring=true;for(const [u,v] of cells){for(let dy=-1;dy<=1&&ring;dy++)for(let dx=-1;dx<=1;dx++){if(inside.has((u+dx)+','+(v+dy)))continue;if(at(u+dx,v+dy)!==g){ring=false;break;}}if(!ring)break;}
   if(ring)(spots[g]=spots[g]||[]).push(cells);}}
 // the materials: absent from the picture, readable on the ground, ranked by how much they look like a decoration there
 const opts=[];for(const a of CODES)if(!present.has(a))for(const g of Object.keys(spots)){const de=deltaE(g,a);if(de<ACCENT.minDE)continue;opts.push({a,g,score:25*decorScore(g,a)+Math.min(de,50)+4*r()});}
 opts.sort((x,y)=>y.score-x.score);
 const taken=[],out=[],far=(cells)=>Math.min(Infinity,...taken.flatMap(([u,v])=>cells.map(([x,y])=>Math.max(Math.abs(x-u),Math.abs(y-v)))));
 for(const o of opts){if(out.length>=materials)break;if(out.some(m=>m.code===o.a))continue;
  const want=1+Math.floor(r()*maxClusters),clusters=[];
  for(let k=0;k<want;k++){const len=2+Math.floor(r()*3),free=spots[o.g].filter(c=>far(c)>=ACCENT.gap);if(!free.length)break;
   // spread: the first cluster anywhere, the next ones among the farthest from what is painted
   const mine=clusters.flat(),dist=c=>mine.length?Math.min(...mine.flatMap(([u,v])=>c.map(([x,y])=>Math.max(Math.abs(x-u),Math.abs(y-v))))):0;
   let pool=free.filter(c=>c.length===len);if(!pool.length)pool=free;if(mine.length){const top=Math.max(...pool.map(dist));pool=pool.filter(c=>dist(c)>=.6*top);}
   const c=pool[Math.floor(r()*pool.length)];clusters.push(c);taken.push(...c);}
  if(!clusters.length)continue;
  // readable next to every neighbour (17 §3: CIEDE2000 ≥ 10), the other accents included
  const cells=clusters.flat(),inside=new Set(cells.map(([x,y])=>x+','+y));let readable=true;
  for(const [x,y] of cells)for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1],[1,1],[1,-1],[-1,1],[-1,-1]]){const n=at(x+dx,y+dy);if(inside.has((x+dx)+','+(y+dy))||!CODES.includes(n))continue;if(deltaE(n,o.a)<ACCENT.minDE)readable=false;}
  if(!readable){taken.splice(taken.length-cells.length,cells.length);continue;}
  out.push({code:o.a,from:o.g,cells:cells.length,clusters});}
 if(!out.length)return null;
 const recolor=out.flatMap(m=>m.clusters.flat().map(([x,y])=>[x,y,m.code])).sort((a,b)=>a[1]-b[1]||a[0]-b[0]);
 return {recolor,accents:out};}
// the pods of the accent materials: the quota is the accent's volume (always below 20 cells, so 1–2 pods, 17 §3); a
// volume of 4+ is split into two pods in about half the candidates. Returns the pods (the other materials' as given)
export function accentPods(pods,accents,r){const acc=new Set(accents.map(a=>a.code)),out=[];
 for(const p of pods){if(!acc.has(p.color)){out.push(p);continue;}const v=pods.filter(q=>q.color===p.color).reduce((s,q)=>s+q.count,0);if(out.some(q=>q.color===p.color))continue;
  for(const n of v>=4&&r()<.5?even(v,2):[v])out.push({color:p.color,count:n});}
 return out;}
// The same level without its accents (the card's comparison, «стоят без работы» with / without): the accent cubes back in
// the colour they were painted over, each accent pod playing that colour; the same queue, the same places, the same
// mechanics. null when the level has no recolouring or one of its materials is not an accent (also on the picture, or
// painted over more than one colour, so a pod could not tell which).
export function accentTwin(level,pic){const rc=level.recolor;if(!rc||!rc.length)return null;const from={},present=new Set([...pic.rows.join('')].filter(c=>CODES.includes(c)));
 for(const [x,y,c] of rc){const was=pic.rows[y][x];if(present.has(c)||(from[c]&&from[c]!==was))return null;from[c]=was;}
 const g=level.rowsBottomFirst.map(r=>[...r]);for(const [x,y] of rc)g[level.h-1-(y+2)][x+2]=pic.rows[y][x];
 const {recolor:_,...rest}=level;return {...rest,rowsBottomFirst:g.map(r=>r.join('')),pods:level.pods.map(p=>from[p.color]?{...p,color:from[p.color]}:p)};}
// the tray row (0 = the top) of each pod of a level
const rowOfPod=(level,i)=>{for(const st of level.tray){const k=st.indexOf(i);if(k>=0)return k;}return -1;};

// ---- the checks of one candidate level (17 §5–§9, §13 layer B), shared by build and the bridge scene search ----
// Returns {reason} for the first failed check, else the measured parts of a bank entry: random, solution, fairness,
// strategies, rhythm, bridge, checks. kind (the wave plan's bridgeKind, single | better) asks for that bridge kind and
// tests it early (the two solver runs come before the random test). A bridge level is 'first' (an introduction: both
// win, one 10+ points better, 90 %+), 'single' (exactly one bridge wins, proven for the other, and the loss with the
// other comes later through materials and places, not at the choice: bridgeLoss), 'better' (not an introduction: both
// win, one 10+ points better by the random test) or 'any' (single or better). The owner, 2026-10-28 (second decision):
// Normal any, Hard half single and half better, Super Hard single.
// channelKind 'single' (the wave plan's channelKind of a hand Super Hard with a water channel, the owner, 2026-11-05): the
// channel must decide (exactly one exit wins, measure.mjs channelExits), and the class is measured with that exit only, as a
// bridge level's with its best bridge (17 §5): the quick estimate, the random test and the calm test keep the winning exit,
// the test over both exits stays as randomAll; checks.channelKind records it. Without it nothing changes.
export async function evaluate(level,{m,cls,intro=false,fixed=null,kind=null,channelKind=null,breather=false,tick=()=>{}}){const W=m.W??m.N,recipe=level.recipe||'none';
 const errs=checkPods(level.pods,m.volumes);if(errs.length)return {reason:'баланс'};
 {const {R}=await engine(),ve=R.validate(level);if(ve&&ve.length)return {reason:'движок отклоняет: '+ve[0]};}
 // hidden cells (17 §8, §9): never with hidden pods; an introduction has 5–10 cells still hidden after the start reveal
 if(!recipeAllowed(recipe))return {reason:'скрытые поды и скрытые клетки на одном уровне (§8)'};
 if(intro&&recipe==='cells'){const k=cellsHiddenAtStart(level);if(k<5||k>10)return {reason:`знакомство: скрытых клеток после стартового раскрытия ${k}, нужно 5–10 (§9)`};}
 // latch + key (17 §9): an introduction has exactly one latch with its key
 if(intro&&recipe==='latch'&&(level.latches||[]).length!==1)return {reason:`знакомство: засовов ${(level.latches||[]).length}, нужен один с ключом (§9)`};
 if(level.hero){const {R}=await engine();if(R.bridgeChoices(R.create(level,level.capacity||5)).length)return {reason:'мост доступен сразу — нужен расчищенный подход (§8)'};}
 // the water channel (17 §8): its spring sits behind work, the player clears an approach first (never ready at the start)
 if(level.channel){const {R}=await engine();if(R.channelChoices(R.create(level,level.capacity||5)).length)return {reason:'канал: родник доступен сразу — нужен расчищенный подход (§8)'};}
 // wooden shutters (17 §9): an introduction has exactly one
 if(intro&&recipe==='shutters'&&(level.shutters||[]).length!==1)return {reason:`знакомство: створок ${(level.shutters||[]).length}, нужны одни (§9)`};
 // Bloom's closed bud (17 §9): an introduction has exactly one
 if(intro&&recipe==='bud'&&(level.buds||[]).length!==1)return {reason:`знакомство: бутонов ${(level.buds||[]).length}, нужен один (§9)`};
 // Drop's well (17 §8, §9): an introduction has exactly one; its way opens with work, never at the start
 if(intro&&recipe==='well'&&(level.wells||[]).length!==1)return {reason:`знакомство: колодцев ${(level.wells||[]).length}, нужен один (§9)`};
 // Bloom's seed (17 §9): an introduction has exactly one
 if(intro&&recipe==='seed'&&(level.seeds||[]).length!==1)return {reason:`знакомство: семечек ${(level.seeds||[]).length}, нужно одно (§9)`};
 if(level.wells){const {R}=await engine(),s=R.create(level,level.capacity||5);if(R.reach(s).targets.some(t=>R.wellAt(s,t)>=0))return {reason:'колодец доступен сразу — нужен расчищенный подход'};}
 // a breather (17 §5 «Передышка», the owner, 2026-11-02): the mandatory checks only
 if(breather)return evaluateBreather(level,{m,tick});
 // a deciding-exit channel (channelKind single, 17 §5, the owner, 2026-11-05): each exit solved alone first; exactly one wins
 let ch=null,exit=null;if(channelKind!==null){if(channelKind!=='single'&&channelKind!=='better')throw Error('channelKind: single или better');if(!level.channel)return {reason:`канал: план ${channelKind}, а на уровне нет канала`};if(cls!=='Super Hard')return {reason:`канал: ${channelKind} только на Super Hard (§5)`};
  ch=await channelExits(level);tick('выходы канала '+JSON.stringify(ch.each));
  if(channelKind==='single'){if(!ch.decides)return {reason:'канал: решает не ровно один выход (single)'};exit=winningExit(ch);}
  // 'better' (the owner, 2026-11-06, L110 and L130: «один выход лучше»): both exits win, one 10+ points better by the random
  // games with only that exit (as a Hard's 'better' bridge); the class is measured with the better exit
  else{if(!ch.each.every(x=>x.win===true))return {reason:'канал: выигрывают не оба выхода (better)'};if(ch.gap<.1)return {reason:`канал: выходы различаются на ${Math.round(ch.gap*100)} пунктов, нужно 10+ (better)`};exit=ch.better;}}
 // a bridge introduction may be the second one, where one bridge only wins: its target is the Normal zone (§9)
 // a bridge level's class is its best bridge's (17 §5, the owner, 2026-10-30): the quick estimate takes the better bridge
 const q=level.hero?Math.max(...await Promise.all(level.hero.choices.map((_,i)=>quickShare(level,40,11,i)))):exit!==null?await quickShare(level,40,11,null,exit):await quickShare(level,40);tick('быстрая оценка '+q);const target=intro&&recipe==='bridge'?[.5,1]:intro?[.9,1]:fixed===1?[1,1]:fixed?[.9,1]:{Normal:[.5,.75],Hard:[.2,.5],'Super Hard':[.05,.2]}[cls];
 if(q<target[0]-.15||q>target[1]+.15)return {reason:'не тот класс по быстрой оценке',quick:q};
 // the planned bridge kind first: each bridge alone solved (17 §8)
 let win=null,early=null;if(kind&&level.hero){win=(await bridgeChoicesWin(level)).each;const t=win.filter(x=>x===true).length,f=win.filter(x=>x===false).length;tick('мосты '+JSON.stringify(win));
  const one=t===1&&f===win.length-1;
  if(kind==='single'&&!one)return {reason:'мост: решает не ровно один (план single)'};
  if(kind==='better'&&t!==win.length)return {reason:'мост: выигрывают не оба (план better)'};
  if(kind==='any'&&!one&&t!==win.length)return {reason:'мост: ни ровно один, ни оба (план any)'};
  // the owner, 2026-10-29: on a Super Hard the wrong bridge may lose right at the choice (17 §8)
  if((kind==='single'||(kind==='any'&&one))&&cls!=='Super Hard'){early=await bridgeLoss(level,win.indexOf(false));if(!early.ok)return {reason:'мост: с другим мостом проигрыш сразу при выборе (§8)'};}}
 // §5: a Hard or Super Hard that the greedy strategies win is not that class, whatever the random test says
 const gr=cls==='Normal'?null:await greedy(level);if(gr&&!greedyBeaten(gr,cls))return {reason:'жадная стратегия выигрывает (§5)'};
 // §5: at most 35 % of the decisions may offer a single launch
 const forced=await forcedShare(level);if(!fixed&&forced>.35)return {reason:'вынужденных решений больше 35 % (§5)'};
 const sol=await solve(level);tick('решение '+sol.win);if(sol.win!==true||sol.replay!=='won')return {reason:sol.win===null?'решение не найдено за бюджет (не проверено)':'нет решения'};
 // the water channel (17 §8, §9): each exit solved alone and its random share (the class test itself takes the exit as one
 // of the bot's uniform actions, §5); on both introductions each exit keeps a winning continuation
 if(!ch&&level.channel){ch=await channelExits(level);tick('выходы канала '+JSON.stringify(ch.each));}
 if(ch&&intro&&recipe==='canal'&&!ch.each.every(x=>x.win===true))return {reason:'знакомство с каналом: не каждый выход ведёт к победе (§9)'};
 // the island behind water (17 §8 «Остров за водой», 2026-11-07): 25–40 % of N reached only through the channel, both exits
 // on it, the spring reached at 20–30 % W on the saved solution (measure.mjs channelCheck)
 const cc=level.channel?await channelCheck(level,sol.route):null;if(cc)tick('остров '+JSON.stringify({share:cc.island.share,ready:cc.ready&&cc.ready.atW}));if(cc&&!cc.ok)return {reason:cc.problems[0]};
 // wooden shutters (17 §8): every shutter opens on the saved solution before 80 % W
 const sc=level.shutters?await shutterCheck(level,sol.route):null;if(sc)tick('створки '+JSON.stringify(sc.shutters.map(x=>x.atW)));if(sc&&!sc.ok)return {reason:'створки: '+sc.problems[0]};
 // Bloom's closed bud (17 §8): every bud opens on the saved solution before 80 % W
 const bk=level.buds?await budCheck(level,sol.route):null;if(bk)tick('бутоны '+JSON.stringify(bk.buds.map(x=>x.atW)));if(bk&&!bk.ok)return {reason:'бутон: '+bk.problems[0]};
 // Drop's well (17 §8): filled on the saved solution, one that opens the next part before 80 % W
 const wk=level.wells?await wellCheck(level,sol.route):null;if(wk)tick('колодцы '+JSON.stringify(wk.wells.map(x=>x.atW)));if(wk&&!wk.ok)return {reason:wk.problems[0]};
 // Bloom's seed (17 §8, §9): every seed ripe on the saved solution before 80 % W, its capsule before a column that still holds
 // pods; each column solved alone with its random share (measure.mjs seedColumns); on both introductions each column wins
 const sd=level.seeds?await seedCheck(level,sol.route):null;if(sd)tick('семечки '+JSON.stringify(sd.seeds.map(x=>x.ripeAtW)));if(sd&&!sd.ok)return {reason:sd.problems[0]};
 const sk=level.seeds?await seedColumns(level):null;if(sk)tick('колонки посадки '+JSON.stringify(sk));
 if(sk&&intro&&recipe==='seed'&&!sk.every(x=>x.each.every(y=>y.win===true)))return {reason:'знакомство с семечком: не каждая колонка ведёт к победе (§9)'};
 // Twig's repair (17 §8): the fifth place repaired on the saved solution by 60 % W (the places before and after, §10)
 const rc=level.repair?await repairCheck(level,sol.route):null;if(rc)tick('ремонт '+JSON.stringify({atW:rc.atW,before:rc.before,after:rc.after}));if(rc&&!rc.ok)return {reason:rc.problems[0]};
 // §5 for a bridge level (the owner, 2026-10-30): the class is measured with the best bridge, the one that alone wins or,
 // when both win, the one the random games win more often; the test over both bridges stays as randomAll
 let best=null,bc0=null,rtAll=null;if(level.hero){win=win||(await bridgeChoicesWin(level)).each;const t=win.filter(x=>x===true).length;
  if(t===1)best=win.indexOf(true);else{bc0=await bridgeChoices(level,60,5,win);best=bc0.better;}}
 // a deciding-exit channel (channelKind single): with the winning exit only, the test over both exits as randomAll
 const only={...(best===null?{}:{bridge:best}),...(exit===null?{}:{exit})};
 const rt=await randomTest(level,only);tick('случайный тест '+rt.share+(best===null?'':` (мост ${best})`)+(exit===null?'':` (выход ${exit})`));if(rt.cls==='too hard')return {reason:'ниже 5 %'};
 if(best!==null){rtAll=await randomTest(level);tick('случайный тест с обоими мостами '+rtAll.share);}
 if(exit!==null){rtAll=await randomTest(level);tick('случайный тест с обоими выходами '+rtAll.share);}
 if(rt.cls!=='Normal'){const g2=gr||await greedy(level);if(!greedyBeaten(g2,rt.cls))return {reason:'жадная стратегия выигрывает измеренный класс (§5)'};}
 // §5 "opening + colours" (the owner's second amendment of 2026-10-27): no first launch then greedy wins, ≤ 35 % after three
 const opening=rt.cls==='Normal'?null:await openingTest(level,rt.cls);tick('дебют '+JSON.stringify(opening));if(opening&&!opening.ok)return {reason:opening.first.wins?'дебют + цвета: выигрывает после первого запуска (§5)':'дебют + цвета: больше 35 % после трёх запусков (§5)'};
 // §5 the calm test (the owner's amendment of 2026-10-31): a Hard or Super Hard stays hard when the board settles before
 // every tap (only the order of choices counts); a Normal's calm share is kept for the placer, which holds a regular
 // Normal to 50 % and more
 const calm=await calmTest(level,only);tick('спокойно '+calm.share);{const cf=calmFails(rt.cls,calm);if(cf&&!intro)return {reason:cf};}
 // §8 trap links (2026-10-31): a Hard or Super Hard with links has a group with a member whose material is hidden at the
 // start, so the group holds two places long
 const traps=trapLinks(level),trapN=traps.filter(x=>x.trap).length;
 if(!intro&&(rt.cls==='Hard'||rt.cls==='Super Hard')&&traps.length&&!trapN)return {reason:'нет связки-ловушки: у каждой связки материалы открыты с самого начала (§8)'};
 if(intro&&recipe!=='bridge'&&rt.share<.9)return {reason:'знакомство ниже 90 %'};
 const dErr=dosesOk(level,rt.cls);if(dErr&&!intro)return {reason:'дозы не подходят фактическому классу: '+dErr};
 // latch + key (17 §8): the depth for the measured class, the pods behind, every latch open on the saved solution before
 // 80 % W, at most the allowed columns blocked at once on it
 const lc=level.latches?await latchCheck(level,sol.route,rt.cls):null;if(lc)tick('засовы '+JSON.stringify({maxBlocked:lc.maxBlocked,last:lc.lastOpenAtW}));if(lc&&!lc.ok)return {reason:'засов: '+lc.problems[0]};
 // hidden pods and hidden cells are separate sources of the unknown (17 §8), each with its own fairness check
 const fair=level.pods.some(p=>p.mystery)?await fairness(level,sol.route):level.hiddenCells?await cellFairness(level,sol.route):{fair:true,checked:0};if(!fair.fair)return {reason:level.hiddenCells?'честность скрытых клеток не подтверждена':'честность скрытых не подтверждена'};
 // §8: on a hidden-pod introduction one hidden pod matters (reveals early with a new colour and is launched soon)
 const hm=level.pods.some(p=>p.mystery)?await hiddenMatters(level,sol.route):null;if(intro&&recipe==='hidden'&&!hm.ok)return {reason:'скрытый под не влияет на выбор (§8)'};
 // a bridge level measures each bridge (§8, §9): the first introduction needs both to win and one clearly better; the
 // second introduction and three quarters of the later bridge levels exactly one winning bridge, the rest both winning
 // with one 10+ points better (the wave plan's bridgeKind decides which a position takes)
 const bc=level.hero?bc0||await bridgeChoices(level,60,5,win):null,bs=level.hero?await bridgeSingle(level,60,3,win||bc.each.map(x=>x.win)):null;let bridgeKind=null,bl=null;
 if(bc){const both=bc.each.every(x=>x.win===true)&&bc.gap>=.1;
  if(intro&&both&&rt.share>=.9)bridgeKind='first';else if(bs.ok)bridgeKind='single';else if(!intro&&both)bridgeKind='better';
  else return {reason:intro?'мост: ни «оба выигрывают, один лучше на 10 пунктов при 90 %+», ни «решает ровно один мост» (§8, §9)':'мост: ни «решает ровно один мост», ни «оба выигрывают, один лучше на 10 пунктов» (§8)'};
  if(kind&&kind!=='any'&&bridgeKind!==kind)return {reason:`мост: вид ${bridgeKind}, по плану ${kind} (§8)`};
  // §8: with the other bridge the loss comes later, through materials and places, not at the choice
  if(bridgeKind==='single'){bl=early||await bridgeLoss(level,bs.each.indexOf(false));tick('проигрыш с другим мостом '+JSON.stringify(bl));if(!bl.ok&&cls!=='Super Hard'&&rt.cls!=='Super Hard')return {reason:'мост: с другим мостом проигрыш сразу при выборе (§8)'};}}
 const st=await strategies(level),rh=rhythm(sol.trace,W),greedyLoses=!st['most-now|left']&&!st['most-now|right'],hold=await holdPod(level);
 return {random:rt,...(rtAll?{randomAll:rtAll}:{}),solution:{route:sol.route,forks:sol.decisions.forks,singleSafe:sol.decisions.single,unknown:sol.decisions.unknown,fast:sol.fast},fairness:fair,strategies:st,rhythm:rh,...(bc?{bridge:bc}:{}),
  checks:{forced,opening,hold,greedyLoses,hiddenMatters:hm,bridgeKind,bridgeSingle:bs,...(bl?{bridgeLoss:bl}:{}),pressure:await pressure(level,QUALITY.pressure.games),calm,traps:{links:traps.length,traps:trapN,top:traps.filter(x=>x.trap&&x.row<=2).length},...(lc?{latch:lc}:{}),...(ch?{channel:ch}:{}),...(cc?{island:cc}:{}),...(exit!==null?{channelKind}:{}),...(sc?{shutters:sc}:{}),...(bk?{buds:bk}:{}),...(wk?{wells:wk}:{}),...(sd?{seeds:{...sd,columns:sk}}:{}),...(rc?{repair:rc}:{})}};}

// A breather (17 §5 «Передышка», the owner, 2026-11-02: «некоторые играются как "передышка", особенно те что < 500–550
// клеток»): a Normal on a picture up to ~550 cells (BREATHER_N) or a position the wave plan marks `breather`. Zero or one
// light mechanic (hidden pods or hidden cells, or one plain link pair: wave.mjs LIGHT), its zone 75–90 % (the owner,
// 2026-11-02; was 75–95 %), and only the mandatory checks of layer A: the engine's validation and
// the exact balance (evaluate's start), the saved solution, the doses, the class by the random test (Normal), the §8
// rules of a latch on the solution and the fairness of hidden information. No calm test, opening test, «по цветам»,
// holding pod, pressure or accents; forced decisions are recorded, not required. Not in the Normal median nor the
// «по цветам» quota (levels.mjs place, audit.mjs).
export const BREATHER_N=550;
async function evaluateBreather(level,{m,tick=()=>{}}){const W=m.W??m.N,types=(level.recipe||'none')==='none'?[]:level.recipe.split('+');
 if(types.length>1)return {reason:'передышка: не больше одной механики (§5)'};if(!breatherRecipeOk(level.recipe||'none'))return {reason:`передышка: механика ${level.recipe} не лёгкая (§5: скрытые поды, скрытые клетки, одна связка или один бутон по плану)`};
 const traps=trapLinks(level),trapN=traps.filter(x=>x.trap).length;if(trapN)return {reason:'передышка: связка-ловушка (§5)'};
 const q=await quickShare(level,40);tick('быстрая оценка '+q);if(q<.6)return {reason:'не тот класс по быстрой оценке',quick:q};
 const sol=await solve(level);tick('решение '+sol.win);if(sol.win!==true||sol.replay!=='won')return {reason:sol.win===null?'решение не найдено за бюджет (не проверено)':'нет решения'};
 const rt=await randomTest(level);tick('случайный тест '+rt.share);if(rt.cls!=='Normal')return {reason:'передышка: случайный тест ниже 50 % (§5)'};
 const dErr=dosesOk(level,'Normal',{breather:true});if(dErr)return {reason:'дозы не подходят: '+dErr};
 const lc=level.latches?await latchCheck(level,sol.route,'Normal'):null;if(lc&&!lc.ok)return {reason:'засов: '+lc.problems[0]};
 // a breather's closed bud (the owner, 2026-12-25) opens on the saved solution before 80 % W as any bud (17 §8)
 const bk=level.buds?await budCheck(level,sol.route):null;if(bk&&!bk.ok)return {reason:'бутон: '+bk.problems[0]};
 const wk=level.wells?await wellCheck(level,sol.route):null;if(wk&&!wk.ok)return {reason:wk.problems[0]};
 const fair=level.pods.some(p=>p.mystery)?await fairness(level,sol.route):level.hiddenCells?await cellFairness(level,sol.route):{fair:true,checked:0};if(!fair.fair)return {reason:level.hiddenCells?'честность скрытых клеток не подтверждена':'честность скрытых не подтверждена'};
 return {random:rt,solution:{route:sol.route,forks:sol.decisions.forks,singleSafe:sol.decisions.single,unknown:sol.decisions.unknown,fast:sol.fast},fairness:fair,strategies:{},rhythm:rhythm(sol.trace,W),
  checks:{breather:true,forced:await forcedShare(level),opening:null,hold:null,greedyLoses:null,hiddenMatters:null,bridgeKind:null,bridgeSingle:null,pressure:await pressure(level,QUALITY.pressure.games),traps:{links:traps.length,traps:0,top:0},...(lc?{latch:lc}:{}),...(bk?{buds:bk}:{}),...(wk?{wells:wk}:{})}};}

// a bridge scene (bridge-scene.mjs, a picture whose record carries scene.win): the queue leans to the winning site and
// the gate of the other strip stands deep (candidate opts), one of the last three rows of the tray by attempt
// (a split picture, bridge-scene.mjs make --mode split: its scene.win is the bridge its search leaned to; planned
// 'better', both bridges must win, so the gate stands only in every other attempt and not as deep)
export function sceneOpts(pic,board,P,cols,k){if(!pic.scene||!board.hero||!Array.isArray(pic.scene.win))return {};const rows=Math.ceil(P/cols),i=siteChoice(board,pic.scene.win);
 const gate=pic.scene.mode==='split'&&pic.scene.kind==='better'?(k%2?0:Math.max(2,rows-4)):Math.max(3,rows-1-k%3);
 return {...(gate?{gate}:{}),...(i>=0?{intended:i}:{})};}

// ---- build: candidates for each picture, recipe and class, measured and banked ----
const SIDES=['up','left','right','two'];
// which attempts try accents (--accents auto|on|off; 17 §6, the owner, 2026-11-01): auto = every Hard and Super Hard
// attempt and every third attempt of a regular Normal; on = every attempt; never an introduction or L1–3
export const accentWanted=(mode,cls,intro,fixed,k)=>!intro&&!fixed&&mode!=='off'&&(mode==='on'||cls!=='Normal'||k%3===1);
// the card's record of a candidate's accents: materials, cells, clusters, their pods' tray rows, and «стоят без работы»
// with them and without (accentTwin: the accent cubes back in their ground, the accent pods playing it)
export async function accentCheck(level,pic,accents,withP=null){const twin=accentTwin(level,pic),games=QUALITY.pressure.games;
 const w=withP||await pressure(level,games),wo=twin?await pressure(twin,games):null;
 return {materials:accents.map(a=>({code:a.code,name:PALETTE[a.code].name,from:a.from,cells:a.cells,clusters:a.clusters.length,
   pods:level.pods.map((p,i)=>p.color===a.code?i:-1).filter(i=>i>=0).map(i=>({pod:i,count:level.pods[i].count,row:rowOfPod(level,i)}))})),
  cells:accents.reduce((s,a)=>s+a.cells,0),pressure:{with:w.stuck,without:wo?wo.stuck:null}};}
// One attempt's accents (17 §6, the owner, 2026-11-01), shared by build and the generator's tuning (tune.mjs): when the
// attempt wants them (accentWanted), 1–2 accent materials painted over the picture (the level's recolouring) and the pods
// of the recoloured board; null when the attempt wants none or the picture has no room (the reason counted by no)
// maxColours: the colours the level may reach (the stage's palette, 10; an accent colour does not count in the §2 window of
// 10+ colour pictures, the owner, 2026-11-02, so the runner no longer lowers it)
export function accentVariant(pic,overlay,m,fixed,cls,intro,k,mode,cseed,no=()=>{},maxColours=10){if(!accentWanted(mode,cls,intro,fixed,k))return null;
 const ar=rnd(cseed^0x2545f491),room=(m.N<400?6:Math.min(10,maxColours))-m.colours,a=room>0?pickAccents(pic,overlay,ar,{materials:room>=2&&m.colours<=7&&ar()<.4?2:1}):null;
 if(!a){no(room>0?'акценты: нет места в картинке (строим без них)':'акценты: цветов уже предел (строим без них)');return null;}
 const am=withWork(measure(overlaid(pic,overlay,a.recolor)),m.wells),ab=splitPods(am.volumes,am.W??am.N,fixed);if(ab.error){no('акценты: '+ab.error+' (строим без них)');return null;}
 let ps=accentPods(ab.pods,a.accents,ar);if(ps.length>budget(am.W??am.N)[1])ps=ab.pods;return {accents:a.accents,recolor:a.recolor,m:am,pods:ps,board:boardOf(pic,overlay,a.recolor)};}
// the hero's face of a build (--face x0,y0,x1,y1, several joined by ';'): the picture's cells in it, both corners in, y from the top
export function faceCells(s){if(!s)return [];return s.split(';').flatMap(b=>{const v=b.split(',').map(Number);if(v.length!==4||v.some(n=>!Number.isInteger(n)||n<0)||v[2]<v[0]||v[3]<v[1])throw Error(`--face: x0,y0,x1,y1 of the picture's cells, not "${b}"`);
 const c=[];for(let y=v[1];y<=v[3];y++)for(let x=v[0];x<=v[2];x++)c.push([x,y]);return c;});}
// the channelKind of a build (--channel-kind single): only a Super Hard whose recipe has the water channel takes it
const channelKindOf=(cls,recipe)=>{const k=arg('--channel-kind');if(!k)return null;if(k!=='single'&&k!=='better')throw Error('--channel-kind: single или better');return cls==='Super Hard'&&recipe.split('+').includes('canal')?k:null;};
async function build(ids){const accentMode=arg('--accents','auto');if(!['auto','on','off'].includes(accentMode))throw Error('--accents: auto, on или off');const classes=(arg('--classes','Normal,Hard,Super Hard')).split(','),seed0=+arg('--seed',+(process.env.ROUNDS_SEED||1)),sides=arg('--overlay')?arg('--overlay').split(','):null;
 if(sides&&sides.some(x=>x!=='none'&&!SIDES.includes(x)))throw Error(`--overlay: стороны none, ${SIDES.join(', ')}`);
 // --pairs (rounds.mjs run under a mechanics plan): only the planned class:recipe pairs, @side for a wall's side
 const pairs=arg('--pairs')?new Set(arg('--pairs').split(',')):null;
 // §13.5: the start budget is up to 64 candidates for one picture and requested class
 const budgetN=Math.min(64,+arg('--candidates',64));if(+arg('--candidates',64)>64)console.log('бюджет поиска ограничен 64 кандидатами (17 §13.5)');
 for(const id of ids){const pic=picture(id);if(!pic){console.log(id,'нет картинки');continue;}if(pic.status!=='approved'){console.log(id,'не утверждена — пропуск');continue;}
  const bankFile=path.join(BANK,id+'.json'),bank=readJSON(bankFile,{picture:id,candidates:[],rejected:[]});
  // the boards to build on: the picture's own, or with --overlay a wall the generator lays over it for each side (17 §8)
  const variants=sides?sides.map(side=>{if(side==='none')return {side:null,overlay:null};const ov=wallOverlay(pic,side,seed0);if(!ov)console.log(id,`стена «${side}» не ложится (25–45 % за стеной, подходы цветные)`);return ov?{side,overlay:{walls:ov.walls,sites:ov.sites}}:null;}).filter(Boolean):[{side:null,overlay:null}];
  for(const v of variants){
  const m=measure(overlaid(pic,v.overlay)),board=boardOf(pic,v.overlay),hasBridge=!!board.hero,side=bridgeSide(board),W=m.N,tag=v.overlay?`стена ${v.side}`:'';
  const fixed=pic.locked||null,base=splitPods(m.volumes,W,fixed);
  if(base.error){bank.rejected.push({reason:base.error,...(v.overlay?{overlay:v.side}:{})});writeJSON(bankFile,bank);console.log(id,tag,'отклонена:',base.error);continue;}
  // a board with a strip takes bridge recipes only (its far part needs a bridge), a board without one no bridge recipe
  const all=(arg('--recipes')||(fixed?'none':hasBridge?'bridge,bridge+links':'none,links,hidden,links+hidden')).split(','),recipes=all.filter(x=>x.split('+').every(t=>t==='none'||SUPPORTED.has(t))&&recipeAllowed(x)&&x.split('+').includes('bridge')===hasBridge);
  for(const cls of fixed?['Normal']:classes)for(const recipe of recipes){if(fixed&&recipe!=='none')continue;if(pairs&&!pairs.has(`${cls}:${recipe}${v.overlay?'@'+v.side:''}`))continue;
   for(const intro of recipe!=='none'&&!recipe.includes('+')&&cls==='Normal'&&!flag('--no-intro')?(flag('--intro')?[true]:[false,true]):[false]){
    // resumable: a combination already searched (bank.searched) is skipped; the bank is saved after each one
    // ROUNDS_FRESH=1 (or --fresh) searches again; ROUNDS_FRESH=<tag> searches again once per tag (a resumable re-search)
    const fresh=process.env.ROUNDS_FRESH,runTag=fresh&&fresh!=='1'?fresh:null;
    // the generator's tuning (tune.mjs, the owner, 2026-11-02) builds every non-bridge level of a free picture; --legacy keeps
    // the random / steered blend below. A Normal's slot (--slot regular | after-hard | breather) sets its zone; a picture
    // of up to BREATHER_N cells is a breather (17 §5 «Передышка»)
    const tuned=!fixed&&!recipe.includes('bridge')&&!v.overlay&&!flag('--legacy'),slot=intro?'intro':cls!=='Normal'?cls:arg('--slot')||(m.N<=BREATHER_N?'breather':'regular');
    // (a tuned combination carries the generator's revision, wave.mjs GEN: a new revision searches it again)
    const combo=`${cls}|${recipe}|${intro?'intro':''}${v.overlay?'|'+v.side:''}${tuned?'|tune'+(cls==='Normal'&&!intro&&slot!=='regular'?'|'+slot:'')+'|'+GEN:''}`;bank.searched=bank.searched||[];if(runTag?bank.searched.some(x=>x.combo===combo&&x.tag===runTag):!flag('--fresh')&&!fresh&&bank.searched.some(x=>x.combo===combo)){console.log(id,tag,cls.padEnd(10),recipe.padEnd(13),intro?'знакомство':'','уже искали — пропуск');continue;}
    if(tuned){await buildTuned({pic,id,cls,recipe,intro,slot,bank,bankFile,combo,runTag,seed0,accentMode,budgetN});continue;}
    let tried=0,found=0,foundLoss=0;const reasons={};
    // a regular Normal steers its blend t towards the reverse access order (candidate opts.t) by the shares measured on
    // this picture and recipe so far, aiming at the middle of the median band (17 §5: Normal 50–75 %, median 50–60 %).
    // On most pictures the share falls steeply with t (the access order ≈ 100 %, half way a random order, the reverse
    // often below 50 %), so a t drawn uniformly spent most attempts on 95–100 % or on Hard; ROUNDS_STEER=0 keeps that
    const steer=cls==='Normal'&&!intro&&!fixed&&!recipe.includes('bridge')&&process.env.ROUNDS_STEER!=='0'?{t:+(process.env.ROUNDS_T0||.55),aim:+(process.env.ROUNDS_AIM||.56),n:0}:null;const no=k=>{reasons[k]=(reasons[k]||0)+1;};
    // a Normal also looks for a candidate that "most work now" loses (§5: part of the regular Normals), up to 4 found;
    // ROUNDS_WANT_LOSS=n keeps a regular Normal search going until n such candidates (or ROUNDS_MAX_FOUND found, or the
    // budget), for a wave whose greedy quota fails on what the bank holds
    const wantLoss=+(process.env.ROUNDS_WANT_LOSS||1),maxFound=+(process.env.ROUNDS_MAX_FOUND||4);
    const enough=()=>cls==='Normal'&&!intro&&!fixed?(process.env.ROUNDS_WANT_LOSS?foundLoss>=wantLoss||found>=maxFound:found>=4||(found>=2&&foundLoss>=1)):found>=2;
    for(let k=0;k<budgetN&&!enough();k++){tried++;const cols=fixed?3:columnsFor(m.N)[k%columnsFor(m.N).length];
     const pos=recipe==='none'||intro?null:DOSE_CYCLE[k%DOSE_CYCLE.length];
     const cseed=seed0*1000003+k*7919+CLASSES.indexOf(cls)*31+all.indexOf(recipe)*131+(intro?17:0)+(v.overlay?(SIDES.indexOf(v.side)+1)*523:0);
     const blend=steer?Math.min(1,Math.max(0,steer.t+(rnd(cseed^0x5bd1e995)()-.5)*.12)):null;
     // accents (17 §6, the owner, 2026-11-01): this attempt paints 1–2 accent materials over the picture (the level's
     // recolouring) and puts their pods early or mid queue; a picture without room for them is built without
     const av=accentVariant(pic,v.overlay,m,fixed,cls,intro,k,accentMode,cseed,no),acc=av,cm=av?av.m:m,cboard=av?av.board:board,cpods=av?av.pods:base.pods;
     const c=candidate(pic,cboard,cpods,cols,recipe,cls,cseed,intro,pos,{...sceneOpts(pic,cboard,cpods.length,cols,k),...(blend!==null?{t:blend}:{}),...(acc?{accents:acc.accents.map(x=>x.code)}:{})});
     if(c.error){reasons[c.error]=(reasons[c.error]||0)+1;continue;}
     let quick=null;const trace=process.env.ROUNDS_TRACE?(l=>console.error(`  ${id} ${cls} ${recipe} #${k}${blend!==null?' t '+blend.toFixed(2):''} ${l} ${((Date.now()-t0)/1000).toFixed(1)} s`)):()=>{},t0=Date.now();
     const tick=l=>{const q=/^быстрая оценка ([\d.]+)/.exec(l);if(q)quick=+q[1];trace(l);};
     const ck=channelKindOf(cls,recipe),e=await evaluate(c.level,{m:cm,cls,intro,fixed,tick,...(ck?{channelKind:ck}:{})});
     // the steering step shrinks with the attempts (a noisy share: the same t gives 10–90 % on some pictures)
     if(steer){const q=e.random?e.random.share:quick;if(q!==null){steer.n++;steer.t=Math.min(1,Math.max(.3,steer.t+.45/Math.sqrt(steer.n)*(q-steer.aim)));}}
     if(e.reason){no(e.reason);continue;}
     // the accents and «стоят без работы» with / without them (the same queue, the accent pods playing their ground)
     if(acc)e.checks.accents=await accentCheck(c.level,pic,acc.accents,e.checks.pressure);
     bank.candidates.push({id:`${id}-${cls[0]}${recipe}${v.overlay?'~'+v.side:''}${runTag?'-'+runTag:''}${acc?'-a':''}-${k}${intro?'-intro':''}`,picture:id,requested:cls,cls:e.random.cls,intro,recipe,level:c.level,...(v.overlay?{overlay:v.overlay}:{}),...(side?{bridgeSide:side}:{}),N:cm.N,W:cm.W??cm.N,colours:cm.colours,P:c.level.pods.length,columns:cols,
      linked:c.level.pods.filter(p=>p.group).length,hidden:c.level.pods.filter(p=>p.mystery).length,...(c.level.hiddenCells?{cells:cellsHiddenAtStart(c.level)}:{}),...(c.level.latches?{latches:c.level.latches.length}:{}),...(c.level.channel?{channel:true}:{}),...(c.level.shutters?{shutters:c.level.shutters.length}:{}),...(c.level.buds?{buds:c.level.buds.length}:{}),...(c.level.repair?{repair:c.level.repair}:{}),random:e.random,...(e.randomAll?{randomAll:e.randomAll}:{}),solution:e.solution,fairness:e.fairness,strategies:e.strategies,rhythm:e.rhythm,dosePos:pos,...(blend!==null?{blend:Math.round(blend*1000)/1000}:{}),...(e.bridge?{bridge:e.bridge}:{}),checks:e.checks,engine:'tools/rounds/engine.mjs (pilot v9 + §8 link rule)',seed:seed0,attempt:k});
     found++;if(e.checks.greedyLoses)foundLoss++;}
    console.log(id,tag,cls.padEnd(10),recipe.padEnd(13),intro?'знакомство':'',`найдено ${found} из ${tried}`,Object.keys(reasons).length?JSON.stringify(reasons):'');
    bank.searched.push({combo,...(runTag?{tag:runTag}:{}),...(steer?{steer:{t:Math.round(steer.t*1000)/1000,aim:steer.aim}}:{}),tried,found,reasons});writeJSON(bankFile,bank);}}}
  writeJSON(bankFile,bank);}}

// one picture × class × recipe × slot by the generator's tuning (tune.mjs): plan from the model, ≤ 5 quick tests on the blend
// t (Newton, then bisection), links one pair at a time under the forced limit, hidden pods / cells after the class is set,
// evaluate and the slot's filters. The picture remembers the t that landed (bank.tune). --want n levels in the zone that
// pass the slot's filters (default 2), --refine a local search over the queue before the full checks (refine.mjs: a channel with one better exit), --want-loss also one that "most work now" loses (17 §5), --minutes m a time
// budget on top of --candidates (17 §13.5). The last console line is `@@tune {json}` for rounds.mjs run.
async function buildTuned({pic,id,cls,recipe,intro,slot,bank,bankFile,combo,runTag,seed0,accentMode,budgetN}){
 const want=+arg('--want',2),wantLoss=flag('--want-loss')&&slot==='regular',minutes=+arg('--minutes',Infinity),key=`${cls}|${recipe}|${slot}`;
 bank.tune=bank.tune||{};const memory=bank.tune[key]=bank.tune[key]||{};const trace=process.env.ROUNDS_TRACE?l=>console.error(`  ${id} ${cls} ${recipe} ${slot} ${l}`):()=>{};
 const ck=channelKindOf(cls,recipe),res=await tuneJob({pic,cls,recipe,...(flag('--refine')?{refine:(await import('./refine.mjs')).refineExits}:{}),slot,intro,...(ck?{channelKind:ck}:{}),want,wantLoss,attempts:budgetN,minutes,memory,seed:seed0,accentMode,maxColours:+arg('--max-colours',10),face:faceCells(arg('--face')),save:()=>writeJSON(bankFile,bank),log:trace});
 for(const x of res.banked){const lv=x.level,e=x.e,inZone=res.accepted.includes(x)&&!x.zoneMiss;
  const rc=x.recipe||recipe;bank.candidates.push({id:`${id}-${cls[0]}${rc}-g${GEN.slice(5).replace('-','')}${runTag?'-'+runTag:''}${x.acc?'-a':''}${slot==='breather'?'-br':''}${seed0!==1?'-s'+seed0:''}-${x.k}${intro?'-intro':''}`,picture:id,requested:cls,cls:e.random.cls,intro,recipe:rc,gen:GEN,level:lv,N:x.m.N,W:x.m.W??x.m.N,colours:x.m.colours,P:lv.pods.length,columns:lv.tray.length,
   linked:lv.pods.filter(p=>p.group).length,hidden:lv.pods.filter(p=>p.mystery).length,...(lv.hiddenCells?{cells:cellsHiddenAtStart(lv)}:{}),...(lv.latches?{latches:lv.latches.length}:{}),...(lv.channel?{channel:true}:{}),...(lv.shutters?{shutters:lv.shutters.length}:{}),...(lv.buds?{buds:lv.buds.length}:{}),...(lv.repair?{repair:lv.repair}:{}),...(slot==='breather'?{breather:true}:{}),slot,inZone,...(x.zoneMiss?{zoneMiss:true}:{}),
   random:e.random,solution:e.solution,fairness:e.fairness,strategies:e.strategies,rhythm:e.rhythm,dosePos:x.pos,blend:x.t,tune:{steps:x.steps,...(x.links?{links:x.links}:{}),seconds:Math.round(x.seconds)},checks:e.checks,engine:'tools/rounds/engine.mjs (pilot v9 + §8 link rule)',seed:seed0,attempt:x.k});}
 const st=res.stats;console.log(id,cls.padEnd(10),recipe.padEnd(13),slot,`принято ${res.accepted.length} из ${st.attempts} попыток (в банк ${res.banked.length}) за ${Math.round(res.seconds)} с`,JSON.stringify(st.reasons));
 bank.searched.push({combo,...(runTag?{tag:runTag}:{}),tune:{slot,t:memory.t??null,attempts:st.attempts,quick:st.quick,evaluated:st.evaluated,seconds:Math.round(res.seconds)},tried:st.attempts,found:res.accepted.length,reasons:st.reasons});writeJSON(bankFile,bank);
 console.log('@@tune '+JSON.stringify({picture:id,cls,recipe,slot,accepted:res.accepted.length,banked:res.banked.length,attempts:st.attempts,quick:st.quick,evaluated:st.evaluated,seconds:Math.round(res.seconds),first:res.accepted[0]?Math.round(res.accepted[0].seconds):null,share:res.accepted[0]?res.accepted[0].e.random.share:null,reasons:st.reasons}));}

// ---- place: calendar positions from the bank, with the variety rules of §11 and the windows of §2/§13 ----
const typesOf=c=>(c.recipe||'none')==='none'?[]:c.recipe.split('+');
// §7 as amended on 2026-10-27: Super Hard a lead and an additional mechanic once two types are open, Hard a mechanic
// (L5 is built by its queue, §9), a regular Normal a mechanic when needMech
function recipeOk(c,n,slot,needMech){const t=typesOf(c).length;if(slot.intro)return true;
 if(slot.cls==='Super Hard')return t>=Math.min(2,slot.allowed.length);if(slot.cls==='Hard')return n===5||!slot.allowed.length||t>=1;return !needMech||t>=1;}
// §5 (the owner's second amendment of 2026-10-27): a Hard or Super Hard passes "opening + colours" (which includes the
// greedy strategies losing from the start); every level from L4 offers a single launch in at most 35 % of decisions
// a breather (17 §5 «Передышка»): forced decisions are not required
function greedyOk(c,n,br=false){const k=c.checks||{};if(br)return c.cls==='Normal';if(n>=4&&!(k.forced<=.35))return false;if(c.cls==='Normal')return true;return !!(k.opening&&k.opening.ok);}
// §8, §9: the bridge introductions (first: both bridges win, one clearly better; second: exactly one wins), every later
// bridge level the wave plan's bridgeKind (single: exactly one wins and the loss with the other comes later; better: both
// win, one 10+ points better; any: either of the two), single without a plan; a hidden-pod introduction needs a hidden pod that matters
export function mechOk(c,n,slot,plan=null){const k=c.checks||{},second=slot.intro&&INTRO.some(([m,,b])=>m===slot.intro&&b===n);
 // a water channel is an island behind water since 2026-11-07 (17 §8 «Остров за водой»): a candidate of the open placement
 // (no island check passed) is no longer placed
 if((c.recipe||'').split('+').includes('canal')&&!(k.island&&k.island.ok))return false;
 if(c.recipe.includes('bridge')){if(slot.intro==='bridge'&&!second)return k.bridgeKind==='first';const want=(!slot.intro&&plan&&plan.bridgeKind)||'single';
  const ok=want==='any'?['single','better'].includes(k.bridgeKind):k.bridgeKind===want;
  return ok&&(k.bridgeKind!=='single'||!k.bridgeLoss||k.bridgeLoss.ok||c.cls==='Super Hard');}
 if(slot.intro==='hidden')return c.hidden>=2&&c.hidden<=3&&!!(k.hiddenMatters&&k.hiddenMatters.ok);
 // a hidden-cell introduction: 5–10 cells still hidden after the start reveal (§9)
 if(slot.intro==='cells')return c.cells>=5&&c.cells<=10;
 // a latch introduction: one latch with its key (§9), its §8 checks passed
 if(slot.intro==='latch')return c.latches===1&&(!k.latch||k.latch.ok);
 // a water channel introduction: each exit keeps a winning continuation (§9)
 if(slot.intro==='canal')return !!(k.channel&&k.channel.each.every(x=>x.win===true));
 // a shutters introduction: one shutter (§9), its §8 check passed
 if(slot.intro==='shutters')return c.shutters===1&&!!(k.shutters&&k.shutters.ok);
 // any level with shutters: every one opens on the saved solution before 80 % W (§8)
 if(k.shutters&&!k.shutters.ok)return false;
 // a bud introduction: one bud (§9), its §8 check passed; any level with buds: every one opens before 80 % W (§8)
 if(slot.intro==='bud')return c.buds===1&&!!(k.buds&&k.buds.ok);
 if(c.buds&&!(k.buds&&k.buds.ok))return false;
 // a repair level: repaired on the saved solution by 60 % W (§8)
 if(c.repair&&!(k.repair&&k.repair.ok))return false;
 // any level with latches: the §8 checks of its class
 if(k.latch&&!k.latch.ok)return false;return true;}
const greedyLost=L=>{const s=L.strategies||{};return !s['most-now|left']&&!s['most-now|right'];};
// §2 picture fitness: Hard and Super Hard need 3+ colours hidden at the start; a weak picture carries a Normal only with a mechanic
// measured on the board the level plays: a level on the generator's wall is measured with the wall
const fitCache={};const fitOf=c=>{const ov=c.overlay||(c.level||c.definition||{}).overlay||null,k=c.picture+(ov?JSON.stringify(ov):'');return fitCache[k]||(fitCache[k]=fitness(overlaid(picture(c.picture),ov)));};
function fitOk(c,n){if(n<=3)return true;const f=fitOf(c),weak=f.hiddenColours<=1||f.visible>=6;
 if(c.cls!=='Normal')return f.hiddenColours>=3;return !weak||typesOf(c).length>=1;}
// a regular Normal for the median of §5: not L1–3, not an introduction, not the first Normal after a Hard or Super Hard
// (a breather, 17 §5 «Передышка», is not in the median nor in the «по цветам» quota)
function regularNormal(L,placed){const p=placed[L.level-1];return L.cls==='Normal'&&L.level>3&&!L.intro&&!L.breather&&!(p&&p.cls!=='Normal');}
const lead=c=>(c.recipe||'none').split('+')[0];
export function reservedFamily(id,n){const w=mechanicsPlans().find(p=>n>=p.wave[0]&&n<=p.wave[1]);return !!(w&&(w.bridgeFamilies||[]).includes(picture(id).family));}
// a picture's family, motifs and own colours (accents aside: the 10+ window counts the picture's colours, 17 §2 as amended on
// 2026-11-02)
const infoCache=new Map();export const picInfo=id=>{if(!infoCache.has(id)){const p=picture(id);infoCache.set(id,{family:(p&&p.family)||null,motifs:p?motifsOf(p):[],colours:p?measure(p).colours:0});}return infoCache.get(id);};
// picture repeats (17 §11 as amended by the owner on 2026-11-02): a family or a motif at most twice in the wave and not
// within 10 levels of another appearance (wave.mjs repeatClash); the rule broken, else null
// owner exceptions to the repeat rule, by level and picture (the audit's matching sequence note is excused in export.mjs
// SEQUENCE_EXCEPTIONS); never add one without the owner's word
export const REPEAT_EXCEPTIONS={
 4:{picture:'P1185',rule:'theme family «Насекомые и маленькие существа» a third time in L1–L20 (L2, L4, L17; 17 §11)',
  reason:'the hive that replaced P0116 on L4 is the album forest scene\'s hive (with L1, L7, L17)',decidedBy:'owner',decidedAt:'2026-12-13',
  word:'Принимаю как исключение, ставь улей на L4'}};
export const repeatExcused=(id,n)=>!!(REPEAT_EXCEPTIONS[n]&&REPEAT_EXCEPTIONS[n].picture===id);
export function repeats(id,n,placed){return repeatClash(picInfo(id),n,Object.values(placed).filter(L=>L.level!==n&&L.picture!==id).map(L=>({level:L.level,...picInfo(L.picture)})),waveRange(n));}
// the pack rule of place (17 §11, 2026-11-01): candidates whose pack is a neighbour's are dropped while another candidate
// (or a pinned one) is left; a pinned candidate always stays
export function packRule(cands,nearPacks,isPinned,packOfCand){
 return cands.some(c=>!isPinned(c)&&!nearPacks.has(packOfCand(c)))?cands.filter(c=>isPinned(c)||!nearPacks.has(packOfCand(c))):cands;}
// ROUNDS_HOLD_OPEN=59,62,…: positions the placement leaves open (rounds.mjs run --rebuild: the dry placement, so those
// positions are built again whatever the bank holds)
const HOLD=new Set(String(process.env.ROUNDS_HOLD_OPEN||'').split(',').filter(Boolean).map(Number));
const PICKS=new Map(String(arg('--pick','')).split(',').filter(Boolean).map(x=>{const [n,id]=x.split(':');return [+n,id];}));
async function place(from,to){const placed={};for(const f of fs.existsSync(LEVELS)?fs.readdirSync(LEVELS).filter(f=>/^L\d+\.json$/.test(f)):[]){const L=readJSON(path.join(LEVELS,f));placed[L.level]=L;}
 const banks=fs.existsSync(BANK)?fs.readdirSync(BANK).map(f=>readJSON(path.join(BANK,f))):[];const pool=banks.flatMap(b=>b.candidates);const m=manifest(),usedPic=new Set(Object.keys(usage()));const needs=[];
 const plans=mechanicsPlans();
 // pinned pictures (mechanics.json `pin`, the owner): they must go into their wave. The planner (rounds.mjs plan) reserves
 // each for a fitting position (runs/<wave>/plan.json pins[].reserved); a pin is kept off every position before its
 // reserved one, takes its reserved position (or, if it has no passing candidate there, the next position it fits)
 // with a strong preference, and is exempt from the pack rule below. Those left unused are reported.
 const waveOf=n=>plans.find(p=>n>=p.wave[0]&&n<=p.wave[1])||null,reservedOf=new Map();
 // the picture-first wave (rounds.mjs plan, the owner's principle 17): plan.json `assign` gives a position ONE picture;
 // such a position takes only that picture (or its recorded replacement), the others never take an assigned picture
 const assignOf=new Map(),assignedPics=new Set();
 for(const p of plans){const pj=readJSON(path.join(ROUNDS,'runs',`${lid(p.wave[0])}-${lid(p.wave[1])}`,'plan.json'));for(const x of (pj&&pj.pins)||[])if(x.reserved)reservedOf.set(x.id,x.reserved);
  for(const x of (pj&&pj.assign)||[])if(x.picture){assignOf.set(x.level,x);assignedPics.add(x.picture);}}
 const pinsOf=n=>{const w=waveOf(n);return new Set(w&&Array.isArray(w.pin)?w.pin:[]);};
 for(let n=from;n<=to;n++){if(placed[n])continue;const slot=slotOf(n),prev=[placed[n-1],placed[n-2]].filter(Boolean);
  // an approved mechanics plan (17 §13 step 1, amendment of 2026-10-28) fixes the position's recipe and bridge side
  const plan=planOf(n,plans);
  // a position the plan gives to hand building (17 §13 «Кто строит уровни», 2026-10-30: by 'hand') is left to adopt
  if(plan&&plan.by==='hand'){console.log(lid(n),plan.cls,'— вручную по плану (levels.mjs adopt), генератор не ставит');continue;}
  if(HOLD.has(n)){needs.push({level:n,cls:slot.cls,intro:slot.intro,allowed:slot.allowed,stage:stageOf(n),held:true,...(plan?{recipe:plan.recipe}:{})});continue;}
  // Normal after the introductions: a mechanic in two of three (17 §7); a third may go without when the last two had one
  const lastRegular=Object.values(placed).filter(L=>L.level<n&&L.cls==='Normal'&&!L.intro&&slotOf(L.level).allowed.length).sort((a,b)=>b.level-a.level).slice(0,2);
  const needMech=!plan&&slot.cls==='Normal'&&!slot.intro&&slot.allowed.length>0&&!(lastRegular.length===2&&lastRegular.every(L=>(L.recipe||'none')!=='none'));
  const regularSlot=slot.cls==='Normal'&&n>3&&!slot.intro&&!(placed[n-1]&&placed[n-1].cls!=='Normal')&&!(!placed[n-1]&&n>1&&classOf(n-1)!=='Normal');
  // a breather (17 §5 «Передышка», 2026-11-02): a Normal on a picture up to BREATHER_N cells or a position the plan marks
  // breather; its zone 75–90 %, zero or one light mechanic (the plan's, or one plain link pair in its place) without a trap
  // link, only the mandatory checks
  const brOf=c=>slot.cls==='Normal'&&!slot.intro&&n>3&&(!!(plan&&plan.breather)||c.N<=BREATHER_N),asg=assignOf.get(n)||null;
  const brBad=c=>!breatherRecipeOk(c.recipe,plan?plan.recipe:null)||(c.checks&&c.checks.traps&&c.checks.traps.traps)||(c.linked||0)>2;
  const placedInfo=Object.values(placed).map(L=>({level:L.level,...picInfo(L.picture)}));
  let ok=pool.filter(c=>!usedPic.has(c.picture)&&c.cls===slot.cls&&fitsStage({N:c.N,colours:c.colours},n)
   &&(asg?c.picture===asg.picture:!assignedPics.has(c.picture))
   &&!(c.breather&&!brOf(c))&&!(brOf(c)&&brBad(c))
   &&(slot.intro?(c.intro&&c.recipe===slot.intro):!c.intro&&(c.recipe==='none'||c.recipe.split('+').every(t=>slot.allowed.includes(t))))
   &&((picture(c.picture).locked||null)===(n<=3?n:null))
   // a third-party universe or a meme is not for release without rights (the audit's mandatory rule, theme catalog §4),
   // unless the owner confirmed them for this picture (rights 'owner')
   &&!franchiseBlocked(picture(c.picture))
   // a pinned picture reserved for a later position waits for it
   &&!(pinsOf(n).has(c.picture)&&reservedOf.get(c.picture)>n&&!placed[reservedOf.get(c.picture)])
   // §11: no lead mechanic or identical recipe 3 times in a row; the two teaching appearances do not count
   // (the owner, 2026-10-29: links dominate, so a links lead and links+hidden may repeat any number of times)
   &&!(prev.length===2&&!slot.intro&&lead(c)!=='none'&&lead(c)!=='links'&&prev.every(L=>!L.intro&&lead(L)===lead(c)))
   &&!(prev.length===2&&!slot.intro&&c.recipe!=='links+hidden'&&prev.every(L=>!L.intro&&L.recipe===c.recipe&&c.recipe!=='none'))
   // picture repeats (17 §11 as amended on 2026-11-02): a family or a motif at most twice in the wave, 10 levels apart
   &&(!repeats(c.picture,n,placed)||repeatExcused(c.picture,n))
   // the wave plan keeps some families for its bridge levels (bridgeFamilies): other positions leave them
   &&!(plan&&!plan.bridgeSide&&reservedFamily(c.picture,n))
   // §2: at most two pictures of 10+ colours in any 20 levels, the picture's own colours (an accent colour does not count,
   // the owner, 2026-11-02)
   &&!wideClash(n,picInfo(c.picture).colours,placedInfo)
   // the owner's amendment of 2026-10-27: recipes by class (§7), greedy strategies (§5), picture fitness (§2)
   &&recipeOk(c,n,slot,needMech)&&greedyOk(c,n,brOf(c))&&fitOk(c,n)&&mechOk(c,n,slot,plan)
   // §6: a regular Normal holds a place with a deep-colour pod in its first two rows
   // (a bridge level's task is the bridge choice; a gap split can leave no colour off the start front, so a bridge
   // level does not need the holding pod, 2026-10-29)
   &&!(regularSlot&&!brOf(c)&&!c.recipe.includes('bridge')&&!(c.checks&&c.checks.hold))
   &&(plan&&brOf(c)?breatherRecipeOk(c.recipe,plan.recipe):fitsPlan(c,plan)));
  // §5 calm test and §8 trap links (the owner's amendment of 2026-10-31), measured for the candidates that passed the other
  // filters when the bank has them not yet (kept in the bank): a Hard ≤ 50 %, a Super Hard ≤ 25 %, a regular Normal ≥ 50 %
  // calm; a Hard or Super Hard with links has a trap link. Hand positions are adopted, not placed
  for(const c of ok)if((!c.checks.calm&&!brOf(c))||!c.checks.traps){const lv=c.level;if(!c.checks.calm&&!brOf(c))c.checks.calm=await calmTest(lv,classKeep(c.random));
   if(!c.checks.traps){const t=trapLinks(lv);c.checks.traps={links:t.length,traps:t.filter(x=>x.trap).length,top:t.filter(x=>x.trap&&x.row<=2).length};}
   const b=banks.find(b=>b.picture===c.picture);if(b)writeJSON(path.join(BANK,b.picture+'.json'),b);}
  ok=ok.filter(c=>(brOf(c)||!calmFails(c.cls,c.checks.calm,regularSlot))&&!(c.cls!=='Normal'&&c.checks.traps.links&&!c.checks.traps.traps));
  // packs (17 §11, the owner's second amendment of 2026-11-01): no two neighbouring levels from one pack (lib.mjs packOf)
  // while another fitting candidate exists; a pinned picture is exempt
  const pins=pinsOf(n),pinned=c=>pins.has(c.picture),packAt=k=>placed[k]?packOf(picture(placed[k].picture)):null,near=new Set([packAt(n-1),packAt(n+1)].filter(Boolean));
  ok=packRule(ok,near,pinned,c=>packOf(picture(c.picture)));
  // preference: the preferred zone of the class (first Normal after Hard/Super Hard: 75–95 %), then the size mix per 30
  // Normal: the first after a Hard or Super Hard 75–95 %; otherwise steered so the median of the regular Normals stays 50–60 %
  // the median of §5 over any 20 consecutive levels (wave.mjs medianPenalty): a regular Normal is weighed by how far it moves
  // the windows of the wave that hold it out of 50–60 %, and aims at the middle of the zone itself
  // a hand position before it (a Super Hard built later, 17 §13) counts by the calendar
  const afterHard=prev[0]?prev[0].cls!=='Normal':(n>1&&!placed[n-1]&&classOf(n-1)!=='Normal'),wr=waveRange(n),regW=Object.values(placed).filter(L=>regularNormal(L,placed)&&L.level>=wr[0]&&L.level<=wr[1]);
  const high=Object.values(placed).filter(L=>regularNormal(L,placed)&&L.level>n-10&&L.random.share>=.95).length;
  const medPen=c=>regularSlot&&!brOf(c)?medianPenalty(n,c.random.share,regW.map(L=>({level:L.level,share:L.random.share})),wr):0;
  const zone=slot.cls==='Normal'?(afterHard?[.75,.95]:[.5,.65]):slot.cls==='Hard'?[.25,.4]:[.07,.15];
  // the dose cycle: the j-th placed level with a mechanic aims at DOSE_CYCLE[j]
  const j=Object.values(placed).filter(L=>L.level<n&&!L.intro&&(L.recipe||'none')!=='none').length,target=DOSE_CYCLE[j%DOSE_CYCLE.length];
  const bins=Object.values(placed).filter(L=>Math.floor((L.level-1)/30)===Math.floor((n-1)/30)).map(L=>sizeBin(L.N)),want={'200–499':6,'500–999':15,'1000–1400':9};
  // a borderline class (the Wilson interval crosses a border, §5) needs a manual decision: taken last
  // a picture that also has Hard/Super Hard candidates is kept for those scarcer positions when the slot is Normal
  const hardSlots=[...Array(to-n+1).keys()].map(k=>n+k).filter(k=>!placed[k]&&classOf(k)!=='Normal').length,hardPics=new Set(pool.filter(x=>x.cls!=='Normal'&&!usedPic.has(x.picture)).map(x=>x.picture)).size;
  const scarce=c=>slot.cls==='Normal'&&hardPics<2*hardSlots&&pool.some(x=>x.picture===c.picture&&x.cls!=='Normal')?.15:0;
  const doseScore=c=>(c.recipe==='none'||slot.intro)?0:c.dosePos==null?.1:Math.abs(c.dosePos-target)*.25;
  // an introduction prefers a weak picture (its mechanic carries the task) and keeps strong ones for regular levels
  const introScore=c=>{if(!slot.intro)return 0;const f=fitOf(c);return f.hiddenColours<=1||f.visible>=6?0:.1;};
  // §5: "most work now" loses about one in three regular Normals on L4–24 and one in two from L25, counted in the wave
  // (wave.mjs greedyQuota, this position counted as one it wins): a preference of 0.6, 0.2 more for each level the wave
  // is behind beyond the first (at most 1.2)
  const gq=greedyQuota([...regW.filter(L=>L.level!==n).map(L=>({level:L.level,lost:greedyLost(L)})),{level:n,lost:false}],wr[0],wr[1]).find(x=>n>=x.from&&n<=x.to),deficit=gq?gq.target-gq.lost:0;
  const needLoss=regularSlot&&deficit>0,lossW=Math.min(1.2,.6+.2*Math.max(0,deficit-1));
  // layer B (17 §13, quality.json): pods without work at least the class's bound; soft: a preference, hard: a filter
  const pMin=slot.intro?null:regularSlot?QUALITY.pressure.min.regularNormal:slot.cls!=='Normal'?QUALITY.pressure.min[slot.cls]:null;
  const pressureLow=c=>pMin!=null&&!brOf(c)&&!(c.checks&&c.checks.pressure&&c.checks.pressure.stuck>=pMin);
  const normalScore=c=>introScore(c)+(pressureLow(c)?.5:0)+(slot.cls!=='Normal'||slot.intro||brOf(c)?0:(c.random.share>=.95&&high>=1?.6:0)+(!needMech&&c.recipe!=='none'?.2:0)+(needLoss&&!greedyLost(c)?lossW:0));
  // a regular Normal aims at the middle of 50–60 % itself (MEDIAN.aim), not just anywhere in the zone
  const aim=slot.cls==='Normal'&&!slot.intro&&!afterHard?MEDIAN.aim:null;
  // layer B soft preference (quality.json pressure.prefer, 2026-11-01): more pods without work is better, up to a cap
  // the tuning zone of a regular Normal (tune.mjs ZONES.regular, 50–65 %): a candidate outside it only as a fallback; the
  // dry placement of rounds.mjs run (ROUNDS_DRY) leaves the position open instead, so it is built
  const RZ=ZONES.regular,outZone=c=>regularSlot&&!brOf(c)&&!(c.random.share>=RZ[0]-1e-9&&c.random.share<=RZ[1]+1e-9);
  if(process.env.ROUNDS_DRY)ok=ok.filter(c=>!outZone(c));
  const pPref=QUALITY.pressure.prefer,prefer=c=>pPref&&!slot.intro&&c.checks&&c.checks.pressure?-pPref.weight*Math.min(c.checks.pressure.stuck,pPref.cap)/pPref.cap:0;
  // packs spread over the wave (soft): each level of the wave already from the candidate's pack, and the same pack two
  // levels back, cost a little; a pinned picture is strongly preferred (it must be used); the first latch introduction
  // prefers a latch that stands closed on top for a while on the saved solution (the player sees it wait for its key)
  const w0=waveOf(n),packUse={};for(const L of Object.values(placed))if(w0&&L.level>=w0.wave[0]&&L.level<=w0.wave[1]){const k=packOf(picture(L.picture));packUse[k]=(packUse[k]||0)+1;}
  const packScore=c=>{const k=packOf(picture(c.picture));return .12*(packUse[k]||0)+(packAt(n-2)===k?.15:0);};
  const pinScore=c=>pinned(c)?-3:0,latchScore=c=>slot.intro==='latch'&&!INTRO.some(([m,,b])=>m==='latch'&&b===n)&&c.checks&&c.checks.latch&&c.checks.latch.waits?-.2:0;
  const score=c=>{const s=c.random.share,br=brOf(c),z=br?BREATHER_ZONE:zone,a=br?null:aim;return 4*medPen(c)+(outZone(c)?1.5:0)+pinScore(c)+packScore(c)+latchScore(c)+(br?0:prefer(c))+doseScore(c)+normalScore(c)+scarce(c)+(c.random.borderline?1:0)+(calmBorderline(c.cls,c.checks.calm)?.5:0)+(a!==null?2*Math.abs(s-a):s>=z[0]&&s<=z[1]?0:Math.min(Math.abs(s-z[0]),Math.abs(s-z[1])))+(bins.filter(b=>b===sizeBin(c.N)).length>=want[sizeBin(c.N)]?.3:0);};
  if(QUALITY.pressure.mode==='hard')for(let i=ok.length-1;i>=0;i--)if(pressureLow(ok[i]))ok.splice(i,1);
  ok.sort((a,b)=>score(a)-score(b));
  // --pick n:id takes that candidate at position n when it passes every filter above (a sequence rule of §5 that the
  // score cannot meet, e.g. the Normal median with the greedy quota); a pick that fails a filter leaves the position open
  const pick=PICKS.get(n);if(pick&&!ok.some(x=>x.id===pick))console.log(lid(n),'--pick',pick,'не проходит фильтры позиции');
  const c=pick?ok.find(x=>x.id===pick):ok[0];
  if(process.env.ROUNDS_TRACE)console.error(lid(n),'кандидатов',ok.length,ok.slice(0,6).map(c=>`${c.picture} ${c.recipe} ${Math.round(c.random.share*100)}% поз ${c.dosePos??'—'} балл ${score(c).toFixed(2)}`).join(' | '));
  if(!c){needs.push({level:n,cls:slot.cls,intro:slot.intro,allowed:slot.allowed,stage:stageOf(n),...(plan?{recipe:plan.recipe,...(plan.bridgeSide?{bridgeSide:plan.bridgeSide,strip:plan.strip||null,bridgeKind:plan.bridgeKind||'single'}:{})}:{})});continue;}
  const L={level:n,cls:slot.cls,intro:slot.intro,...(brOf(c)?{breather:true}:{}),...(c.zoneMiss?{zoneMiss:true}:{}),...(c.gen?{gen:c.gen}:{}),picture:c.picture,candidate:c.id,recipe:c.recipe,N:c.N,W:c.level.pods.reduce((n,p)=>n+p.count,0),colours:c.colours,P:c.P,columns:c.columns,linked:c.linked,hidden:c.hidden,...(c.cells!=null?{cells:c.cells}:{}),...(c.latches!=null?{latches:c.latches}:{}),random:c.random,...(c.randomAll?{randomAll:c.randomAll}:{}),solution:c.solution,fairness:c.fairness,strategies:c.strategies,rhythm:c.rhythm,dosePos:c.dosePos??null,...(c.bridge?{bridge:c.bridge,bridgeSide:c.bridgeSide??bridgeSide(c.level)}:{}),checks:c.checks,engine:c.engine,definition:{...c.level,id:n,difficulty:slot.cls}};
  writeJSON(path.join(LEVELS,lid(n)+'.json'),L);placed[n]=L;usedPic.add(c.picture);
  const e=m.pictures.find(p=>p.id===c.picture);if(e)e.usedBy=lid(n);const pf=path.join(PICTURES,c.picture+'.json'),pj=readJSON(pf);pj.usedBy=lid(n);writeJSON(pf,pj);
  for(const b of banks)if(b.picture===c.picture){b.candidates=b.candidates.filter(x=>x.id!==c.id);b.placed=(b.placed||[]).concat([c.id]);writeJSON(path.join(BANK,b.picture+'.json'),b);}
  console.log(lid(n),slot.cls.padEnd(10),slot.intro?'знакомство: '+MECH_RU[slot.intro]:'',c.picture,c.recipe,L.bridgeSide?`мост ${L.bridgeSide}${c.level.overlay?' (стена)':''}`:'',`случайный тест ${Math.round(c.random.share*100)} %`);}
 // pinned pictures of the waves in from–to still not in a round
 const pinsLeft=[];for(const p of plans){if(p.wave[1]<from||p.wave[0]>to||to<p.wave[1]||!Array.isArray(p.pin))continue;for(const id of p.pin)if(!usedPic.has(id))pinsLeft.push({id,wave:p.wave,reserved:reservedOf.get(id)||null,reason:franchiseBlocked(picture(id))?'сторонняя вселенная без прав владельца':picture(id)&&picture(id).status!=='approved'?'не утверждена':'нет прошедшего кандидата на подходящей позиции'});}
 if(pinsLeft.length)console.log(`закреплённые картинки не поставлены: ${pinsLeft.map(x=>`${x.id}${x.reserved?` (резерв L${x.reserved})`:''} — ${x.reason}`).join('; ')}`);
 saveManifest(m);if(!process.env.ROUNDS_NO_PUBLISH)execFileSync(process.execPath,[new URL('./pictures.mjs',import.meta.url).pathname,'publish'],{stdio:'inherit',env:process.env});const nf=path.join(ROUNDS,'needs.json'),old=readJSON(nf,{needs:[]});const keep=old.needs.filter(x=>x.level<from||x.level>to);
 const pinsKeep=(old.pins||[]).filter(x=>x.wave[1]<from||x.wave[0]>to);writeJSON(nf,{updated:new Date().toISOString().slice(0,10),needs:keep.concat(needs).sort((a,b)=>a.level-b.level),...(pinsKeep.length||pinsLeft.length?{pins:pinsKeep.concat(pinsLeft)}:{})});
 if(needs.length)console.log(`не заполнено ${needs.length}: ${needs.map(x=>`L${x.level} ${x.cls}${x.intro?' ('+x.intro+')':''}${x.recipe?' '+x.recipe+(x.bridgeSide?' '+x.bridgeSide+(x.strip?'/'+x.strip:''):''):''}`).join(', ')} → content/rounds/needs.json`);}

function card(n){const L=readJSON(path.join(LEVELS,lid(n)+'.json'));if(!L)return console.log('нет уровня',n);
 console.log(`${lid(n)} · ${L.cls}${L.intro?' · знакомство: '+MECH_RU[L.intro]:''} · картинка ${L.picture} «${L.definition.title}»\nN ${L.N} · W ${L.W} · материалов ${L.colours} · подов ${L.P} · колонок ${L.columns} · мест ${L.definition.capacity}\nрецепт: ${L.recipe} (связанных ${L.linked}, скрытых ${L.hidden}${L.cells!=null?`, скрытых клеток ${L.cells} из ${L.definition.hiddenCells.length}`:''}${L.definition.latches?`, засовов ${L.definition.latches.length}: ${L.definition.latches.map(l=>`колонка ${l.column+1} после ${l.depth} подов, ключ в клетке ${l.key}`).join('; ')}`:''})${L.definition.hero?` · мост: ${bridgeSide(L.definition)} (${L.definition.hero.choices.map(c=>c.label).join(', ')})${L.definition.overlay?', стена генератора поверх картинки':''}`:''}\nслучайный тест: ${Math.round(L.random.share*100)} % из ${L.random.runs}, Wilson95 ${L.random.wilson95.map(x=>Math.round(x*100)+' %').join('–')}${L.random.bridge!=null&&L.definition.hero?` (с мостом «${L.definition.hero.choices[L.random.bridge].label}»${L.randomAll?`; с обоими мостами ${Math.round(L.randomAll.share*100)} %`:''})`:''}${L.random.exit!=null&&L.definition.channel?` (с выходом канала ${L.random.exit+1} — ${L.checks&&L.checks.channelKind==='better'?'лучший из двух выигрывающих':'решает ровно один'}${L.randomAll?`; с обоими выходами ${Math.round(L.randomAll.share*100)} %`:''})`:''}\nрешение: ${L.solution.route.length} действий, опасных развилок ${L.solution.forks}, с одним безопасным ${L.solution.singleSafe}\nпосле 80 % W запусков: ${L.rhythm.launchesAfter80}, последний при ${L.rhythm.lastLaunchAtW} % W, время решения ${L.rhythm.seconds} с (×1, после окончания работы), тапы сразу: ${L.solution.fast?L.solution.fast.seconds+' с ('+L.solution.fast.status+')':'—'}\nэтапы: ${L.rhythm.segments.map(s=>`${s.from}–${s.to}%: своб. ${s.meanFree}/${s.minFree}, полный ${Math.round((s.fullShare||0)*100)} %`).join(' · ')}\nпростые стратегии: выиграли ${Object.values(L.strategies).filter(Boolean).length} из ${Object.keys(L.strategies).length}; «больше работы сейчас» ${greedyLost(L)?'проигрывает':'выигрывает'}\nвынужденных решений: ${L.checks?Math.round(L.checks.forced*100)+' %':'—'}${L.checks&&L.checks.opening?` · дебют + цвета: после первого запуска ${L.checks.opening.first.wins} из ${L.checks.opening.first.openings}, после трёх ${Math.round(L.checks.opening.three.share*100)} %`:''}${L.checks&&L.checks.hold!=null?' · под держит место: '+(L.checks.hold?'да':'нет'):''}${L.checks&&L.checks.pressure?' · стоят без работы: '+L.checks.pressure.stuck:''}${L.checks&&L.checks.bridgeKind?' · мост: '+(L.checks.bridgeKind==='single'?'решает ровно один':'оба выигрывают, один лучше'):''}${accentLine(L)}${L.checks&&L.checks.latch?`\nзасовы на решении: ${L.checks.latch.latches.map(x=>`${x.latch+1} открыт при ${x.atW==null?'—':Math.round(x.atW*100)+' % W'}${x.waitMs?` (ждал ${Math.round(x.waitMs/100)/10} с)`:''}`).join(', ')} · перекрыто колонок сразу до ${L.checks.latch.maxBlocked} из ${L.checks.latch.limit}`:''}`);}
// the card's accents (17 §6, 2026-11-01): each material, its clusters over which ground, its pods' rows, and «стоят без
// работы» with and without the accents; a recolouring that is no builder's accent is listed cell by cell
function accentLine(L){const d=L.definition,a=L.checks&&L.checks.accents;if(!a&&!(d.recolor&&d.recolor.length))return '';
 if(!a)return `\nперекраска: ${d.recolor.map(([x,y,c])=>`(${x}, ${y}) → ${PALETTE[c].name}`).join(', ')}`;
 const pr=a.pressure||{},diff=pr.without!=null?` (без акцентов ${pr.without}, ${pr.with-pr.without>=0?'+':''}${Math.round((pr.with-pr.without)*100)/100})`:'';
 return `\nакценты: ${a.materials.map(m=>`${m.name} ×${m.cells} (${m.clusters} скопл. на «${PALETTE[m.from].name}», поды ${m.pods.map(p=>`${m.code}${p.count} в ряду ${p.row+1}`).join(', ')})`).join('; ')} · стоят без работы ${pr.with}${diff}`;}

if(cmd==='calendar'){const a=+process.argv[3]||1,b=+process.argv[4]||30;for(let n=a;n<=b;n++){const s=slotOf(n);console.log(lid(n),s.cls.padEnd(10),s.intro?('знакомство: '+MECH_RU[s.intro]+(SUPPORTED.has(s.intro)?'':' — НЕ ПОДДЕРЖИВАЕТСЯ ДВИЖКОМ')).padEnd(46):''.padEnd(46),'разрешены:',s.allowed.map(x=>MECH_RU[x]+(SUPPORTED.has(x)?'':' (нет в движке)')).join(', ')||'без допов');}}
else if(cmd==='build'){const ids=flag('--approved')?(u=>manifest().pictures.filter(p=>p.status==='approved'&&!u[p.id]).map(p=>p.id))(usage()):process.argv.slice(3).filter(a=>/^P\d+$/.test(a));await build(ids);}
else if(cmd==='place'){await place(+process.argv[3],+process.argv[4]);}
else if(cmd==='unplace'){const a=+process.argv[3],b=+process.argv[4],m=manifest();
 // puts the placed candidates of levels a–b back into their banks and frees their pictures (to place again)
 for(let n=a;n<=b;n++){const f=path.join(LEVELS,lid(n)+'.json'),L=readJSON(f);if(!L)continue;
  // a hand-built level (adopt) has no bank: it is only taken off its position and its picture freed
  if(L.hand){fs.unlinkSync(f);const e=m.pictures.find(p=>p.id===L.picture);if(e)delete e.usedBy;const pf=path.join(PICTURES,L.picture+'.json'),pj=readJSON(pf);delete pj.usedBy;writeJSON(pf,pj);console.log(lid(n),'снят (ручной):',L.picture);continue;}
  const bf=path.join(BANK,L.picture+'.json'),bank=readJSON(bf,{picture:L.picture,candidates:[],rejected:[]});
  const {id,difficulty,...level}=L.definition;bank.candidates.push({id:L.candidate,picture:L.picture,requested:L.cls,cls:L.cls,intro:!!L.intro,recipe:L.recipe,level:{id:1,...level},N:L.N,W:L.W,colours:L.colours,P:L.P,columns:L.columns,linked:L.linked,hidden:L.hidden,...(L.cells!=null?{cells:L.cells}:{}),...(L.latches!=null?{latches:L.latches}:{}),random:L.random,solution:L.solution,fairness:L.fairness,strategies:L.strategies,rhythm:L.rhythm,dosePos:L.dosePos??posOf(L.candidate,L.recipe,L.intro),...(L.gen?{gen:L.gen}:{}),...(L.zoneMiss?{zoneMiss:true}:{}),...(L.breather?{breather:true}:{}),...(L.bridge?{bridge:L.bridge}:{}),...(level.overlay?{overlay:level.overlay}:{}),...(L.bridgeSide?{bridgeSide:L.bridgeSide}:{}),checks:L.checks,engine:L.engine});
  bank.placed=(bank.placed||[]).filter(x=>x!==L.candidate);writeJSON(bf,bank);fs.unlinkSync(f);
  const e=m.pictures.find(p=>p.id===L.picture);if(e)delete e.usedBy;const pf=path.join(PICTURES,L.picture+'.json'),pj=readJSON(pf);delete pj.usedBy;writeJSON(pf,pj);console.log(lid(n),'снят:',L.picture,L.candidate);}
 saveManifest(m);execFileSync(process.execPath,[new URL('./pictures.mjs',import.meta.url).pathname,'publish'],{stdio:'inherit',env:process.env});}
else if(cmd==='adopt'){const n=+process.argv[3],src=readJSON(path.resolve(process.argv[4]));if(!src||!src.definition)throw new Error('нужен уровень full.mjs (definition, random, checks)');
 const slot=slotOf(n),plan=planOf(n,mechanicsPlans()),pic=manifest().pictures.find(p=>p.id===src.picture),f=path.join(LEVELS,lid(n)+'.json'),errs=[];
 if(!pic||pic.status!=='approved')errs.push(`картинка ${src.picture} не утверждена`);if(pic&&pic.usedBy&&pic.usedBy!==lid(n))errs.push(`картинка ${src.picture} уже в ${pic.usedBy}`);
 if(src.random.cls!==slot.cls)errs.push(`класс ${src.random.cls}, по календарю ${slot.cls}`);if(fs.existsSync(f))errs.push(`${lid(n)} уже поставлен (сначала unplace)`);
 const side=src.definition.hero?bridgeSide(src.definition):null;if(plan&&!fitsPlan({recipe:src.recipe,bridgeSide:side,level:src.definition},plan))errs.push(`рецепт ${src.recipe}/${side} не по плану ${plan.recipe}/${plan.bridgeSide}`);
 // a hand Super Hard with a deciding channel (the plan's channelKind single, the owner, 2026-11-05): measured with its winning exit
 if(plan&&plan.channelKind==='single'){const ch=src.checks&&src.checks.channel;if(!src.definition.channel)errs.push('по плану канал single, а канала нет');
  else if(!ch||!ch.decides)errs.push('канал: решает не ровно один выход (single)');
  else if(src.random.exit!==ch.each.findIndex(x=>x.win===true)||!src.checks||src.checks.channelKind!=='single')errs.push('канал single: класс не измерен с выигрывающим выходом (evaluate channelKind single, §5)');}
 if(plan&&plan.channelKind==='better'){const ch=src.checks&&src.checks.channel;if(!src.definition.channel)errs.push('по плану канал better, а канала нет');
  else if(!ch||!ch.each.every(x=>x.win===true)||ch.gap<.1)errs.push('канал better: выигрывают не оба выхода или разница меньше 10 пунктов');
  else if(src.random.exit!==ch.better||!src.checks||src.checks.channelKind!=='better')errs.push('канал better: класс не измерен с лучшим выходом (evaluate channelKind better, §5)');}
 if(errs.length){console.error('НЕТ:',errs.join('; '));process.exit(1);}
 const {level:_l,cls:_c,intro:_i,definition,...rest}=src,{id:_id,difficulty:_d,...def}=definition;
 const L={level:n,cls:slot.cls,intro:slot.intro,...rest,dosePos:null,...(side?{bridgeSide:side}:{}),hand:true,definition:{...def,id:n,difficulty:slot.cls}};
 writeJSON(f,L);const m=manifest(),e=m.pictures.find(p=>p.id===src.picture);e.usedBy=lid(n);const pf=path.join(PICTURES,src.picture+'.json'),pj=readJSON(pf);pj.usedBy=lid(n);writeJSON(pf,pj);saveManifest(m);
 execFileSync(process.execPath,[new URL('./pictures.mjs',import.meta.url).pathname,'publish'],{stdio:'inherit',env:process.env});
 console.log(lid(n),slot.cls,'вручную:',src.picture,src.recipe,side?'мост '+side:'',`случайный тест ${Math.round(src.random.share*100)} %${src.random.bridge!=null?' (с решающим мостом)':''}${src.random.exit!=null?' (с решающим выходом канала)':''}`);}
else if(cmd==='bank'){for(const f of fs.existsSync(BANK)?fs.readdirSync(BANK):[]){const b=readJSON(path.join(BANK,f));const by={};for(const c of b.candidates){const k=c.cls+(c.intro?' (знакомство)':'');(by[k]=by[k]||[]).push(`${c.recipe} ${Math.round(c.random.share*100)}%`);}console.log(b.picture,JSON.stringify(by),b.rejected.length?'отклонения: '+b.rejected.map(x=>x.reason).join('; '):'');}}
else if(cmd==='card'){card(+process.argv[3]);}
else if(cmd==='checks'){
 // the checks of 17 §5–§9 and §13 (layer B) for banked candidates built before them, and with --levels for the placed
 // levels; a check already stored is kept. --shard i/n splits the bank files between processes
 const [si,sn]=(arg('--shard','0/1')).split('/').map(Number);
 const fill=async c=>{const lv=typeof c.level==='object'?c.level:c.definition,st=c.strategies||{};let n=0;
  if(!c.checks){const opening=c.cls==='Normal'?null:await openingTest(lv,c.cls),hm=lv.pods.some(p=>p.mystery)?await hiddenMatters(lv,c.solution.route):null;
   const bs=lv.hero?await bridgeSingle(lv):null,bc=c.bridge||null;let bridgeKind=null;
   if(bc){const both=bc.each.every(x=>x.win===true)&&bc.gap>=.1;if(c.intro&&both&&c.random.share>=.9)bridgeKind='first';else if(bs.ok)bridgeKind='single';else if(!c.intro&&both)bridgeKind='better';}
   const bl=bridgeKind==='single'?await bridgeLoss(lv,bs.each.indexOf(false)):null;
   c.checks={forced:await forcedShare(lv),opening,hold:await holdPod(lv),greedyLoses:!st['most-now|left']&&!st['most-now|right'],hiddenMatters:hm,bridgeKind,bridgeSingle:bs,...(bl?{bridgeLoss:bl}:{})};n++;}
  if(!c.checks.pressure){c.checks.pressure=await pressure(lv,QUALITY.pressure.games);n++;}
  if(lv.latches&&!c.checks.latch&&c.solution){c.checks.latch=await latchCheck(lv,c.solution.route,c.cls);n++;}
  // §8 trap links (2026-10-31); the §5 calm test only with --calm (a few seconds a candidate: the placer measures the
  // candidates it weighs and keeps the result, so a whole bank need not be measured)
  if(flag('--calm')&&!c.checks.calm){c.checks.calm=await calmTest(lv,classKeep(c.random));n++;}
  if(!c.checks.traps){const t=trapLinks(lv);c.checks.traps={links:t.length,traps:t.filter(x=>x.trap).length,top:t.filter(x=>x.trap&&x.row<=2).length};n++;}return n;};
 const files=(fs.existsSync(BANK)?fs.readdirSync(BANK):[]).sort().filter((f,i)=>i%sn===si);
 for(const f of files){const bf=path.join(BANK,f),b=readJSON(bf);let changed=0;for(const c of b.candidates)changed+=await fill(c);if(changed)writeJSON(bf,b);console.log(b.picture,'проверок добавлено',changed);}
 if(flag('--levels')&&si===0)for(const f of fs.existsSync(LEVELS)?fs.readdirSync(LEVELS).filter(f=>/^L\d+\.json$/.test(f)):[]){const lf=path.join(LEVELS,f),L=readJSON(lf);if(await fill(L)){writeJSON(lf,L);console.log(f,'проверки дополнены');}}}
else if(cmd!=='noop'){console.log(fs.readFileSync(new URL(import.meta.url),'utf8').split('\n').filter(l=>l.startsWith('//')).join('\n'));}
