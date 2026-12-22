// node median.mjs <from> <to>: the regular Normals of a wave (share, does «most work now» lose) and what their banks still hold instead.
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath} from 'node:url';
const H=path.dirname(fileURLToPath(import.meta.url)),R=path.resolve(H,'../../..'),[a,b]=process.argv.slice(2).map(Number),was={...JSON.parse(fs.readFileSync(path.join(H,'was.json'))),...JSON.parse(fs.readFileSync(path.join(H,'ten/was.json')))},rd=f=>JSON.parse(fs.readFileSync(path.join(R,'content/rounds',f)));
const lost=c=>!c.strategies['most-now|left']&&!c.strategies['most-now|right'],show=c=>`${Math.round(c.random.share*100)}${c.random.borderline?'~':''}${lost(c)?'L':''}`,L=n=>{try{return rd(`levels/L${String(n).padStart(4,'0')}.json`);}catch{return null;}};
for(let n=a;n<=b;n++){const l=L(n),p=L(n-1);if(!l||l.cls!=='Normal'||l.intro||l.breather||(n-1)%5===0)continue;const w=was[n];
 console.log(n,w?'*':' ',l.recipe.padEnd(22),show(l),w?`(was ${Math.round(w.share*100)}${w.greedyLoses?'L':''}) bank ${(fs.existsSync(path.join(R,`content/rounds/bank/${l.picture}.json`))?rd(`bank/${l.picture}.json`):{candidates:[]}).candidates.filter(c=>c.cls==='Normal'&&c.recipe===w.recipe).map(c=>show(c)+':'+c.id).join(' ')}`:'');}
// the wave's two sequence rules at once (audit.mjs measures the same): the windows whose median leaves 50–60 %, and the greedy quota
const {medianWindows,greedyQuota}=await import('../../../tools/rounds/wave.mjs');const reg=[];
for(let n=a;n<=b;n++){const l=L(n),p=L(n-1);if(!l||l.cls!=='Normal'||n<=3||l.intro||l.breather||(p&&p.cls!=='Normal'))continue;reg.push({level:n,share:l.random.share,lost:lost(l)});}
console.log("out:",medianWindows(reg,a,b).filter(w=>w.out).map(w=>`L${w.from}–L${w.to} ${w.median}`).join(", ")||"none",JSON.stringify(greedyQuota(reg,a,b)));
