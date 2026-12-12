// An event pack (events.json): the bank candidates of its own rounds folder (ROUNDS_DIR, built from src/<id>.mjs) →
// round-level.v1 / round-picture.v1 files in <id>/levels and <id>/pictures, numbered 1..N in the sheet's order, pictures
// P<base+1>.., and <id>/palette.json: each picture's own colours (material code → the owner's hex), shown by the playtest
// in that pack's levels instead of the round palette (the owner, 2026-12-10: new colours as needed, every shade told apart).
// usage: node content/experiments/publish-set.mjs <id> <rounds dir>
// then:  dotnet run --project playtest/check -- --publish-dev $PWD/content/experiments/<id>/published --from $PWD/content/experiments/<id>
import fs from 'node:fs';import path from 'node:path';import {fileURLToPath,pathToFileURL} from 'node:url';
const HERE=path.dirname(fileURLToPath(import.meta.url)),repo=path.resolve(HERE,'../..'),[id,dir]=process.argv.slice(2);
const ev=JSON.parse(fs.readFileSync(path.join(HERE,'events.json'),'utf8')).events.find(e=>e.id===id);
if(!ev||!dir)throw Error('usage: publish-set.mjs <id of events.json> <rounds dir>');
const {levelV1,pictureV1}=await import(pathToFileURL(path.join(repo,'tools/rounds/export.mjs')));
const {fingerprints}=await import(pathToFileURL(path.join(repo,'tools/rounds/conformance.mjs')));
const src=(await import(pathToFileURL(path.join(HERE,id,'src',id+'.mjs')))).default.pictures;
const engine=fingerprints(),out=path.join(HERE,id),palette={},missing=[];
for(const d of ['levels','pictures'])fs.rmSync(path.join(out,d),{recursive:true,force:true}),fs.mkdirSync(path.join(out,d),{recursive:true});
const write=(f,o)=>fs.writeFileSync(f,JSON.stringify(o)+'\n');
for(let n=1;n<=src.length;n++){const pid=`P${String(n).padStart(4,'0')}`,code=`P${ev.pictureBase+n}`;
 const pic=JSON.parse(fs.readFileSync(path.join(dir,'pictures',pid+'.json'),'utf8'));
 const bankFile=path.join(dir,'bank',pid+'.json'),bank=fs.existsSync(bankFile)?JSON.parse(fs.readFileSync(bankFile,'utf8')):{candidates:[]};
 const plain=c=>!(c.level.recolor&&c.level.recolor.length)&&!c.level.pods.some(p=>p.group||p.mystery);
 const c=bank.candidates.find(c=>c.cls==='Normal'&&plain(c))||bank.candidates.find(c=>c.cls==='Normal')||bank.candidates[0];
 if(!c){missing.push(n);continue;}
 const lv=levelV1({level:n,cls:'Normal',picture:code,recipe:c.recipe,definition:c.level},engine,1);lv.picture.version=pic.version;
 write(path.join(out,'levels',`L${String(n).padStart(4,'0')}.json`),lv);
 // the owner's own pictures for this experiment (he asked to see them in the game)
 write(path.join(out,'pictures',`${code}.json`),pictureV1({...pic,id:code,decidedAt:'2026-12-10'}));
 if(src[n-1].colors)palette[code]=src[n-1].colors;}
fs.writeFileSync(path.join(out,'palette.json'),JSON.stringify(palette,null,1)+'\n');
console.log(`${id}: written ${src.length-missing.length} levels; missing: ${missing.join(', ')||'none'}`);
