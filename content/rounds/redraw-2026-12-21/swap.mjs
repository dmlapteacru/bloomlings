// node swap.mjs <levelA>:<levelB> …: two redrawn main levels of one wave change pictures (was.json and the wave plan's `assign`), where the
// redrawn picture cannot carry its level's mechanic (no island for the water channel) and the other's can. The levels keep their own
// class, slot and recipe; the pictures keep their codes.
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath} from 'node:url';
const H=path.dirname(fileURLToPath(import.meta.url)),R=path.resolve(H,'../../..'),W=path.join(H,'was.json'),was=JSON.parse(fs.readFileSync(W)),lid=n=>'L'+String(n).padStart(4,'0');
for(const s of process.argv.slice(2)){const [a,b]=s.split(':'),pa=was[a].picture,pb=was[b].picture;was[a].picture=pb;was[b].picture=pa;was[a].swapped=was[b].swapped=true;
 for(const d of fs.readdirSync(path.join(R,'content/rounds/runs'))){const f=path.join(R,'content/rounds/runs',d,'plan.json');if(!fs.existsSync(f))continue;const [x,y]=d.slice(1).split('-L').map(Number);if(+a<x||+a>y)continue;if(+b<x||+b>y)throw new Error(`${s}: not one wave`);
  const t=fs.readFileSync(f,'utf8'),j=JSON.parse(t);let k=0;for(const e of j.assign||[])for(const [n,p] of [[+a,pb],[+b,pa]])if(e.level===n){console.log(d,lid(n),e.picture,'→',p,JSON.stringify(e).slice(0,200));e.picture=p;k++;}
  if(k)fs.writeFileSync(f,JSON.stringify(j,null,(/\n( +)/.exec(t)||[,' '])[1].length)+'\n');}}
fs.writeFileSync(W,JSON.stringify(was,null,1)+'\n');
