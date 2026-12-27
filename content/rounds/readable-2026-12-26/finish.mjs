// node finish.mjs [--jobs 4] [--hards] [event...]: after build.mjs, the pictures still without a candidate the series takes (one recipe after another
// until one is found), and with --hards more Hard levels until an event has enough of them (one for every fifth position and three to choose from).
import fs from 'node:fs';import path from 'node:path';import {spawn} from 'node:child_process';import {fileURLToPath} from 'node:url';
const R=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../..'),a=process.argv.slice(2),ji=a.indexOf('--jobs'),jobs=ji>=0?+a[ji+1]:4,hards=a.includes('--hards');
const evs=a.filter(x=>!x.startsWith('--')&&!/^\d+$/.test(x)),EV=evs.length?evs:['valentine','easter','summer-fest'],D=ev=>path.join(R,'content/events',ev),read=f=>JSON.parse(fs.readFileSync(f));
const ok=c=>c.random.cls===c.cls&&['Normal','Hard'].includes(c.cls)&&(!c.random.borderline||c.cls==='Hard'||c.random.share>=.5)&&!(c.level.recolor||[]).length;
const good=(ev,id,cls)=>read(path.join(D(ev),'rounds/bank',id+'.json')).candidates.some(c=>ok(c)&&(!cls||c.cls===cls&&!c.random.borderline));
const NR=['none','links','hidden','links+hidden','links+cells','latch+links','cells','latch','latch+hidden'],HR=['links+hidden','links+cells','latch+links','latch+hidden']; // the first two gave a Hard for nine pictures of fourteen, the latch for two of seventeen
const t0=Date.now(),busy=new Set(),q=[];
const build=(ev,id,args)=>new Promise(d=>{const c=spawn('nice',['-n','5',process.execPath,path.join(R,'tools/rounds/levels.mjs'),'build',id,...args,'--no-intro','--accents','off'],{cwd:R,env:{...process.env,ROUNDS_DIR:path.join(D(ev),'rounds'),ROUNDS_NO_PUBLISH:'1'}});let o='';c.stdout.on('data',s=>o+=s);c.stderr.on('data',s=>o+=s);
 c.on('close',code=>{for(const m of o.matchAll(/@@tune (.*)/g)){const j=JSON.parse(m[1]);console.log(ev,id,j.cls,j.recipe,j.accepted,j.banked,j.share,j.seconds+'s',Math.round((Date.now()-t0)/1000)+'s');}if(code)console.log('EXIT',code,id,o.slice(-300));d();});});
for(const ev of EV){const clean=read(path.join(D(ev),"palette-clean.json")),ids=read(path.join(D(ev),"event.json")).pictures.filter(id=>clean[id]),size=id=>read(path.join(D(ev),'rounds/pictures',id+'.json')).rows.join('').replace(/\./g,'').length,s=new Map(ids.map(id=>[id,size(id)]));
 if(!hards){ids.forEach((id,i)=>{if(!good(ev,id))q.push({n:s.get(id),run:async()=>{const l=s.get(id)>1450?NR.slice(1):NR;for(let k=0;k<l.length&&!good(ev,id);k++)await build(ev,id,['--classes','Normal','--recipes',l[(k+i)%l.length],'--candidates','8','--want','1','--minutes','0.8']);if(!good(ev,id))console.log('NONE',ev,id);}});});}
 else{const need=Math.floor(ids.length/5)+2,have=()=>ids.filter(id=>good(ev,id,'Hard')).length,l=ids.filter(id=>s.get(id)>=700&&s.get(id)<=1850&&!good(ev,id,'Hard')).sort((x,y)=>s.get(x)-s.get(y));
  // one picture out of the small, the middle and the large in turn, so the Hards are not all of one size
  const mix=[],t=Math.ceil(l.length/3);for(let i=0;i<t;i++)for(const k of [1,2,0])if(l[k*t+i])mix.push(l[k*t+i]);
  for(let r=0;r<HR.length;r++)mix.forEach((id,i)=>q.push({n:r*1e5+i,run:async()=>{if(have()>=need||good(ev,id,'Hard')||busy.has(id))return;busy.add(id);await build(ev,id,['--classes','Hard','--recipes',HR[r<2?(r+i)%2:2+(r+i)%2],'--candidates','16','--want','1','--minutes','0.8']);busy.delete(id);}}));}}
q.sort((x,y)=>x.n-y.n);let k=0;await Promise.all(Array.from({length:jobs},async()=>{while(k<q.length)await q[k++].run();}));
console.log('done',q.length,Math.round((Date.now()-t0)/1000)+'s');
