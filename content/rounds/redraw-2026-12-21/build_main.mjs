// node build_main.mjs [--jobs 2] [--round 1] [level…]: a candidate for every main level of was.json on its redrawn picture: the same class,
// recipe and slot, a level «по цветам» loses where the old one did. --round 2, 3 … searches the ones without a candidate again with another seed.
import fs from 'node:fs';import path from 'node:path';import {spawn} from 'node:child_process';import {fileURLToPath} from 'node:url';
const H=path.dirname(fileURLToPath(import.meta.url)),R=path.resolve(H,'../../..'),a=process.argv.slice(2),opt=(k,d)=>{const i=a.indexOf(k);return i>=0?+a[i+1]:d;},jobs=opt('--jobs',2),round=opt('--round',1);
const only=a.filter((x,i)=>/^\d+$/.test(x)&&!String(a[i-1]).startsWith('--')),was=JSON.parse(fs.readFileSync(path.join(H,'was.json'))),MIN={regular:6,'after-hard':6,breather:4,intro:6,Hard:12,'Super Hard':30};
const bank=i=>JSON.parse(fs.readFileSync(path.join(R,'content/rounds/bank',i+'.json'))).candidates,good=(w,c)=>c.cls===w.cls&&c.recipe===w.recipe&&!!c.intro===!!w.intro&&c.inZone!==false&&(round>1||!c.random.borderline);
const q=Object.entries(was).filter(([n,w])=>(!only.length||only.includes(n))&&!fs.existsSync(path.join(R,`content/rounds/levels/L${n.padStart(4,'0')}.json`))&&!bank(w.picture).some(c=>good(w,c)));
q.sort(([,x],[,y])=>MIN[x.slot]-MIN[y.slot]);let k=0;const t0=Date.now();
await Promise.all(Array.from({length:jobs},async()=>{while(k<q.length){const [n,w]=q[k++],args=['-n','8',process.execPath,path.join(R,'tools/rounds/levels.mjs'),'build',w.picture,'--classes',w.cls,'--recipes',w.recipe,'--pairs',`${w.cls}:${w.recipe}`,'--slot',w.slot,'--want','1','--minutes',String(MIN[w.slot]),'--candidates','64',w.intro?'--intro':'--no-intro',
  ...(w.greedyLoses&&w.slot==='regular'&&round<3?['--want-loss']:[]),...(w.channelKind&&w.cls==='Super Hard'?['--channel-kind',w.channelKind,'--accents','on']:[]),...(round>1?['--fresh','--seed',String(round)]:[])];
 await new Promise(d=>{const c=spawn('nice',args,{cwd:R,env:{...process.env,ROUNDS_NO_PUBLISH:'1'}});let o='';c.stdout.on('data',s=>o+=s);c.stderr.on('data',s=>o+=s);c.on('close',()=>{const m=/@@tune (.*)/.exec(o),j=m?JSON.parse(m[1]):{};const ok=bank(w.picture).filter(c=>good(w,c));
  console.log(`L${n} ${w.picture} ${w.cls}/${w.slot} ${w.recipe}: ${ok.length?'OK '+ok.map(c=>Math.round(c.random.share*100)).join(','):'—'} (was ${Math.round(w.share*100)} %) ${j.attempts??'?'} attempts ${j.seconds??'?'} s ${ok.length?'':JSON.stringify(j.reasons||o.slice(-300)).slice(0,500)}`);d();});});}}));
console.log('done',q.length,Math.round((Date.now()-t0)/1000)+' s');
