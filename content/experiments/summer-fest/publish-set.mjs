// Summer Fest experiment: the bank candidates of a separate rounds folder (ROUNDS_DIR) → round-level.v1 / round-picture.v1
// files in levels/ and pictures/ next to this script, numbered 1–20 in the sheet's order, pictures P9001–P9020.
// usage: node content/experiments/summer-fest/publish-set.mjs <rounds dir>
// then:  dotnet run --project playtest/check -- --publish-dev $PWD/content/experiments/summer-fest/published --from $PWD/content/experiments/summer-fest
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath,pathToFileURL} from 'node:url';
const HERE=path.dirname(fileURLToPath(import.meta.url)),repo=path.resolve(HERE,'../../..'),dir=process.argv[2];
const {levelV1,pictureV1}=await import(pathToFileURL(path.join(repo,'tools/rounds/export.mjs')));
const {fingerprints}=await import(pathToFileURL(path.join(repo,'tools/rounds/conformance.mjs')));
const engine=fingerprints();
for(const d of ['levels','pictures'])fs.rmSync(path.join(HERE,d),{recursive:true,force:true}),fs.mkdirSync(path.join(HERE,d),{recursive:true});
const write=(f,o)=>fs.writeFileSync(f,JSON.stringify(o)+'\n');const missing=[];
for(let n=1;n<=20;n++){const pid=`P${String(n).padStart(4,'0')}`,id=`P${9000+n}`;
 const pic=JSON.parse(fs.readFileSync(path.join(dir,'pictures',pid+'.json'),'utf8'));
 const bankFile=path.join(dir,'bank',pid+'.json'),bank=fs.existsSync(bankFile)?JSON.parse(fs.readFileSync(bankFile,'utf8')):{candidates:[]};
 const plain=c=>!(c.level.recolor&&c.level.recolor.length)&&!c.level.pods.some(p=>p.group||p.mystery);
 const c=bank.candidates.find(c=>c.cls==='Normal'&&plain(c))||bank.candidates.find(c=>c.cls==='Normal')||bank.candidates[0];
 if(!c){missing.push(n);continue;}
 const lv=levelV1({level:n,cls:'Normal',picture:id,recipe:c.recipe,definition:c.level},engine,1);lv.picture.version=pic.version;
 write(path.join(HERE,'levels',`L${String(n).padStart(4,'0')}.json`),lv);
 // the owner's own pictures for this experiment (he asked to see them in the game, 2026-12-09)
 write(path.join(HERE,'pictures',`${id}.json`),pictureV1({...pic,id,decidedAt:'2026-12-09'}));}
console.log(`written ${20-missing.length} levels; missing: ${missing.join(', ')||'none'}`);
