// node picks.mjs <from> <to>: the --pick list of levels.mjs place for the main levels built again (was.json), the best candidate of
// each: its share nearest the old level's (a regular Normal's nearest 55 %), a firm class before a borderline one; and the open levels.
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath} from 'node:url';
const H=path.dirname(fileURLToPath(import.meta.url)),R=path.resolve(H,'../../..'),[a,b]=process.argv.slice(2).map(Number),was={...JSON.parse(fs.readFileSync(path.join(H,'was.json'))),...JSON.parse(fs.readFileSync(path.join(H,'ten/was.json')))},out=[],open=[];
for(const [n,w] of Object.entries(was)){if(+n<a||+n>b||fs.existsSync(path.join(R,`content/rounds/levels/L${n.padStart(4,'0')}.json`)))continue;
 const l=JSON.parse(fs.readFileSync(path.join(R,'content/rounds/bank',w.picture+'.json'))).candidates.filter(c=>c.cls===w.cls&&c.recipe===w.recipe&&!!c.intro===!!w.intro);
 const lost=c=>!c.strategies['most-now|left']&&!c.strategies['most-now|right'],aim=w.slot==='regular'?.55:w.share,k=c=>Math.abs(c.random.share-aim)+(c.random.borderline?.15:0)+(c.inZone===false?.2:0)+(w.slot==='regular'&&w.greedyLoses&&!lost(c)?.12:0);
 if(l.length)out.push(`${n}:${l.sort((x,y)=>k(x)-k(y))[0].id}`);else open.push(n);}
console.log(out.join(','));console.error('open:',open.join(','));
