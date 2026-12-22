// node hand.mjs <level>…: a Super Hard the wave plan leaves to hand building (`by: 'hand'`), taken from its bank as the builder made it and
// adopted at its place (levels.mjs adopt runs its own checks).
import fs from 'node:fs';import os from 'node:os';import path from 'node:path';import {execFileSync} from 'node:child_process';import {fileURLToPath} from 'node:url';
const H=path.dirname(fileURLToPath(import.meta.url)),R=path.resolve(H,'../../..'),was={...JSON.parse(fs.readFileSync(path.join(H,'was.json'))),...JSON.parse(fs.readFileSync(path.join(H,'ten/was.json')))};
for(const n of process.argv.slice(2)){const w=was[n],l=JSON.parse(fs.readFileSync(path.join(R,'content/rounds/bank',w.picture+'.json'))).candidates.filter(c=>c.cls===w.cls&&c.recipe===w.recipe).sort((a,b)=>a.random.borderline-b.random.borderline||Math.abs(a.random.share-w.share)-Math.abs(b.random.share-w.share));
 if(!l.length){console.log(n,'—');continue;}const {level,...c}=l[0],{id,...def}=level,f=path.join(os.tmpdir(),`adopt-${n}.json`);fs.writeFileSync(f,JSON.stringify({...c,definition:{id:+n,...def}}));
 try{execFileSync(process.execPath,[path.join(R,'tools/rounds/levels.mjs'),'adopt',n,f],{cwd:R,env:{...process.env,ROUNDS_NO_PUBLISH:'1'},stdio:['ignore','ignore','pipe']});console.log(n,'adopted',c.id,c.random.share);}catch(e){console.log(n,'НЕТ',String(e.stderr).slice(0,400));}fs.rmSync(f);}
