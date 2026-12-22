// Hand levels with two bridges by local search (17 §8; the queue decides, not the picture): a queue in the order the cells open (levels.mjs
// candidate), its links, hidden pods, hidden cells and accents set once, then pairs of pods change places while the random games come nearer to
// the class and the bridges' kind. A queue on its target goes through the exact checks (both or one bridge won, §5 opening, forced, greedy);
// full.mjs of ../../experiments/contour-bridges-51 does the rest.
// node bridge.mjs <outDir> <seed> <seconds>    env: ROUNDS_DIR, PIC, CLS, KIND (better | single), RECIPE, COLS, ACCENTS=1, WANT
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath} from 'node:url';
const REPO=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../../..'),E=process.env,[out,seed,secs]=process.argv.slice(2);
process.argv.splice(2,0,'noop');
const LV=await import(path.join(REPO,'tools/rounds/levels.mjs')),L=await import(path.join(REPO,'tools/rounds/lib.mjs')),M=await import(path.join(REPO,'tools/rounds/measure.mjs'));
fs.mkdirSync(out,{recursive:true});
let s=(+seed*2654435761)>>>0||1;const r=()=>{s^=s<<13;s>>>=0;s^=s>>17;s^=s<<5;s>>>=0;return s/4294967296;};
const pic=L.picture(E.PIC),CLS=E.CLS,KIND=E.KIND||'better',RECIPE=E.RECIPE,cols=+(E.COLS||4),DOSE={Normal:[.1,.3],Hard:[.2,.45],'Super Hard':[.35,.6]}[CLS];
const GOAL=KIND==='single'?[.11,.16]:{Normal:[.55,.64],Hard:[.28,.4],'Super Hard':[.08,.15]}[CLS],GAP=.15,t0=Date.now(),left=()=>+secs*1000-(Date.now()-t0),cnt={};const no=k=>{cnt[k]=(cnt[k]||0)+1;};
const start=()=>{let recolor=null,accents=[];if(E.ACCENTS){const a=LV.pickAccents(pic,null,r,{materials:1});if(a){recolor=a.recolor;accents=a.accents;}}
 const m=L.measure(L.overlaid(pic,null,recolor)),board=L.boardOf(pic,null,recolor),v=m.volumes;
 const base=LV.splitPods(v,m.N,null).pods,lv=LV.candidate(pic,board,base,cols,'bridge',CLS,Math.floor(r()*1e9),false,null,{}).level;if(!lv)return null;
 const pods=lv.pods.map(({color,count})=>({color,count})),tray=lv.tray.map(t=>[...t]);let g=0;const used=new Set(),P=pods.length;
 if(RECIPE.includes('links')){const lo=Math.ceil(DOSE[0]*P/2),hi=Math.floor(DOSE[1]*P/2),pairs=Math.round(lo+(hi-lo)*(.3+.5*r()));
  const put=(a,b)=>{used.add(a);used.add(b);const n=String.fromCharCode(65+g++);pods[a].group=n;pods[b].group=n;},opts=[];
  for(let c=0;c+1<cols;c++)for(let q=0;q<3;q++)opts.push([tray[c][q],tray[c+1][q],q]);opts.sort((a,b)=>a[2]-b[2]+r()-.5);
  for(const [a,b,q] of opts){if(g>=Math.min(3,pairs))break;if((g===0&&q)||used.has(a)||used.has(b))continue;put(a,b);}
  const dep=Math.min(...tray.map(t=>t.length)),mids=[],rows=new Set();for(let c=0;c+1<cols;c++)for(let q=3;q<dep-1;q++)mids.push([tray[c][q],tray[c+1][q],q]);mids.sort(()=>r()-.5);
  for(const [a,b,q] of mids){if(g>=pairs)break;if(used.has(a)||used.has(b)||rows.has(q)&&r()<.7)continue;rows.add(q);put(a,b);}}
 if(RECIPE.includes('hidden'))tray.flatMap(t=>t.slice(1)).filter(p=>!pods[p].group).sort(()=>r()-.5).slice(0,2).forEach(p=>pods[p].mystery='depth');
 // KEEP=1: one pod of each approach stands in the first two rows and stays there, so that either bridge can be offered first
 let lock=new Set();if(E.KEEP){const g=board.rowsBottomFirst.join('');for(const [i,c] of board.hero.choices.entries()){const col=g[c.anchor],n=pods.map((p,k)=>k).filter(k=>pods[k].color===col).sort((a,b)=>pods[a].count-pods[b].count)[0];
   const top=tray.flatMap(t=>t.slice(0,1+(i&1)*(r()<.5))).filter(p=>!lock.has(p)),to=top.find(p=>p===n)??top[Math.floor(r()*top.length)],a=pods[n],b=pods[to];[a.color,b.color]=[b.color,a.color];[a.count,b.count]=[b.count,a.count];lock.add(to);}}
 const level={id:1,title:pic.title,subject:pic.id,w:board.w,h:board.h,rowsBottomFirst:board.rowsBottomFirst,entries:board.entries,capacity:5,pods,tray,recipe:RECIPE,hero:board.hero,...(recolor?{recolor}:{}),strip:'gap'};
 if(RECIPE.includes('cells')){const avoid=new Set((recolor||[]).map(([x,y])=>(board.h-1-(y+2))*board.w+x+2)),hc=LV.pickHiddenCells(board,Math.ceil(.05*LV.cellsOf(level)),r,{avoid});if(!hc)return null;level.hiddenCells=hc;}
 const [blo,bhi]=L.budget(m.N);if(P<blo||P>bhi||LV.checkPods(pods,v).length||LV.dosesOk(level,CLS)){no('start '+(LV.dosesOk(level,CLS)||P));return null;}
 return {level,lock,accent:accents.map(a=>a.code)};};
const shares=async(lv,n,k=11)=>Promise.all([0,1].map(i=>M.quickShare(lv,n,k,i)));
// while neither bridge wins a game, how much of the picture the best game clears with the better bridge says which queue is nearer
const EN=await (await import(path.join(REPO,'tools/rounds/engine.mjs'))).engine(),G=await import(path.join(REPO,'tools/rounds/perf/games.mjs'));
const reach=(lv,seed,keep)=>{const {R,T}=EN,t=new T.Timeline(R.create(lv,5)),rr=G.rng?G.rng(seed):null,rng=rr||(()=>r());let g=0;
 const settle=()=>{while(t.pending&&t.steps[0].at<=t.now+1e-7)t.advance(0);},wait=()=>{while(t.pending){const e=t.steps[0];t.advance(Math.max(0,e.at-t.now));if(G.isStateEvent(e))break;}settle();};
 while(g++<9e4){settle();if(t.state.status==='Won')break;const mv=R.legal(t.state).filter(a=>!t.check(a)&&keep(a));if(!mv.length){if(t.pending){wait();continue;}break;}t.commit(mv[Math.floor(rng()*mv.length)]);if(rng()<.4)wait();}
 let n=0;for(const v of t.state.board)if(v>=0)n++;return n;};
const soft=async lv=>{const W=lv.pods.reduce((n,p)=>n+p.count,0),k=[0,1].map(i=>{const q=Array.from({length:10},(_,g)=>reach(lv,g*31+7,G.keepBridge(i))/W).sort((a,b)=>a-b);return .5*q[0]+.5*(q[1]+q[2]+q[3])/3;});return 1+2*Math.min(...k);};
const rate=async(lv,k=11)=>{let q=await shares(lv,24,k);if(loss(q)<.07){const x=await shares(lv,72,k+20);q=q.map((v,i)=>(v+3*x[i])/4);}let e=loss(q)+(Math.max(...q)<.04?.3*await soft(lv,k):0);
 // near its target: both bridges offered in at least a sixth of the games
 if(e<.08){const o=(await M.bridgeSingle(lv,24,3,[true,false])).offered,m=Math.min(...o)/24;e+=.6*Math.max(0,.12-m);
  // and the other exact checks as slopes: forced decisions, the opening (§5), the bridge that has to lose
  if(CLS!=='Normal'&&e<.05){const fo=await M.forcedShare(lv);e+=.6*Math.max(0,fo-.32);if(e<.05){const op=await M.openingTest(lv,CLS);if(!op.ok)e+=.02+.1*(op.first.wins/Math.max(1,op.first.openings))+.1*Math.max(0,op.three.share-.3);}}}return {q,e};};
const mid=(GOAL[0]+GOAL[1])/2,loss=q=>{const a=Math.max(...q),b=Math.min(...q),d=a<GOAL[0]?GOAL[0]-a:a>GOAL[1]?a-GOAL[1]:0;return d+(KIND==='single'?b*1.5:Math.max(0,GAP-(a-b))*.8+(b?0:.02))+.05*Math.abs(a-mid);};
const swap=(lv,a,b)=>{const p=lv.pods.map(x=>({...x})),x=p[a],y=p[b];[x.color,y.color]=[y.color,x.color];[x.count,y.count]=[y.count,x.count];return {...lv,pods:p};};
let found=0;
while(left()>0&&found<+(E.WANT||1)){const st=start();if(!st)continue;let cur=st.level,{q,e}=await rate(cur),still=0;const e0=e;
 for(let i=0;i<160&&left()>0&&still<36;i++){
  if(e<.035){const c=await check(cur,st);if(c)break;}
  let nx=cur;const n=q[0]+q[1]<.05?3:1+Math.floor(r()*2);for(let j=0;j<n;j++){const c=Math.floor(r()*cols),t=cur.tray[c],k=Math.floor(r()*t.length),c2=Math.floor(r()*cols),k2=Math.max(0,Math.min(cur.tray[c2].length-1,k+Math.floor(r()*7)-3)),a=t[k],b=cur.tray[c2][k2];
   if(a===b||st.lock.has(a)||st.lock.has(b)||nx.pods[a].color===nx.pods[b].color)continue;nx=swap(nx,a,b);
   if(st.accent.some(x=>nx.tray.some(t=>t.some((p,row)=>nx.pods[p].color===x&&(row<1||row>Math.floor(t.length/2))))))nx=cur;}
  if(nx===cur)continue;const {q:qn,e:en}=await rate(nx,11+i%3);if(en<=e+.015*r()){if(en<e-.01)still=0;cur=nx;q=qn;e=en;}else still++;}
 no('climb');console.log('climb end from',e0.toFixed(2),'to',e.toFixed(2),q.map(x=>Math.round(x*100)).join('/'),'loss',e.toFixed(2),Math.round((Date.now()-t0)/1000)+' s');}
console.log('done',found,JSON.stringify(cnt));process.exit(0);
async function check(lv,st){const q=await shares(lv,80,5);if(loss(q)>.05){no('80 games');return false;}
 if(CLS!=='Normal'){if(RECIPE.includes('links')&&!M.trapLinks(lv).some(x=>x.trap)){no('no trap');return false;}if(!LV.levels&&!M.greedyBeaten(await M.greedy(lv),CLS)){no('greedy');return false;}}
 const fo=await M.forcedShare(lv);if(fo>.33){no('forced');return false;}
 if(CLS!=='Normal'&&!(await M.openingTest(lv,CLS)).ok){no('opening');return false;}
 const w=(await M.bridgeChoicesWin(lv)).each;if(KIND==='single'?w.filter(x=>x===true).length!==1||w.filter(x=>x===false).length!==1:!w.every(x=>x===true)){no('bridges '+JSON.stringify(w));return false;}
 const off=(await M.bridgeSingle(lv,60,3,w)).offered;if(Math.min(...off)<6){no('offered '+off);return false;}
 {const calm=await M.calmTest(lv,{bridge:KIND==='single'?w.indexOf(true):q[0]>=q[1]?0:1});if(M.calmFails(CLS,calm)||(CLS==='Normal'&&calm.share<.53)){no('calm '+Math.round(calm.share*100));return false;}}
 const f=`${out}/b-${seed}-${found++}.json`;fs.writeFileSync(f,JSON.stringify(lv));console.log('FOUND',f,'shares',q.map(x=>Math.round(x*100)).join('/'),'wins',JSON.stringify(w),'offered',off,'forced',Math.round(fo*100));return true;}
