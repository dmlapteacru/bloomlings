// Proves the committed hero frames, Home layers and backgrounds still come from this tool: the eight stock hero frames
// of stock-heroes.json (since the owner removed the 3D Wardrobe on 2026-12-09) exist with the SHA-256 and crop of their
// family or Home bake, StockHeroArt.cs gives each that crop, nothing else sits in the frames folder, and the archived
// outfit frames (archive/wardrobe-3d/) are whole; every file listed in layers.json (in backgrounds/, the sources) and
// backdrops.json (its sources, and what the game shows in the Backgrounds folder) exists with its SHA-256, nothing else
// sits in the Backgrounds folder, and the models, references and identity outputs are the ones pinned. Needs no npm
// packages. Usage: node check.mjs
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '..', '..');
const framesRelative = path.join('client', 'Assets', 'Bloomlings', 'Art', 'Heroes', 'Resources', 'HeroMotion');
const framesDir = path.join(repo, framesRelative);
const archiveFramesDir = path.join(repo, 'archive', 'wardrobe-3d', framesRelative);
const backgroundsDir = path.join(repo, 'client', 'Assets', 'Bloomlings', 'Art', 'Backgrounds', 'Resources', 'Backgrounds');
const sourcesDir = path.join(here, 'backgrounds');
const sha = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const problems = [];
const expect = (ok, message) => { if (!ok) problems.push(message); };

const manifest = JSON.parse(fs.readFileSync(path.join(here, 'manifest.json'), 'utf8'));
expect(sha(path.join(here, manifest.config)) === manifest.configSha256, `${manifest.config} changed since the bake`);
expect(sha(path.join(repo, manifest.data)) === manifest.dataSha256, `${manifest.data} does not match the bake`);
expect(manifest.heroes.length === 0, 'The legacy motion publisher must stay empty');

// The stock heroes: each frame is its bake's output, unchanged, RGBA at its crop, and the kit's StockHeroArt gives that crop.
const stock = JSON.parse(fs.readFileSync(path.join(here, 'stock-heroes.json'), 'utf8'));
const stockArt = fs.readFileSync(path.join(repo, stock.data), 'utf8');
const listed = new Set();
expect(stock.frames.length === 8 && ['front', 'home'].every(v => ['sprig', 'bloom', 'drop', 'twig'].every(f => stock.frames.some(s => s.view === v && s.family === f))),
  'stock-heroes.json must hold one front and one Home frame for each of the four families');
for (const f of stock.frames) {
  const file = path.join(framesDir, f.file);
  listed.add(f.file);
  const bake = JSON.parse(fs.readFileSync(path.join(repo, f.bake), 'utf8'));
  const output = bake.outputs.find(o => o.file === f.file);
  expect(output && output.sha256 === f.sha256 && output.crop.join() === f.crop.join(), `${f.file} is not the output of ${f.bake}`);
  expect(fs.existsSync(file) && sha(file) === f.sha256, `${f.file} is missing or changed`);
  if (fs.existsSync(file)) {
    const png = fs.readFileSync(file);
    expect(png[24] === 8 && png[25] === 6 && png.readUInt32BE(16) === f.crop[2] && png.readUInt32BE(20) === f.crop[3], `${f.file} must retain RGBA pixels and its crop size`);
  }
  const name = f.file.slice(0, -4);
  expect(stockArt.includes(`new HeroFrame("${name}", ${f.crop.join(', ')},`), `${stock.data} must give ${name} its crop ${f.crop.join(', ')}`);
}
const folder = JSON.parse(fs.readFileSync(path.join(framesDir, 'manifest.json'), 'utf8'));
const folderFiles = new Map(folder.files.map(f => [f.path, f.sha256]));
expect(folderFiles.size === listed.size && [...listed].every(n => folderFiles.get(n) === stock.frames.find(s => s.file === n).sha256),
  'HeroMotion/manifest.json must list exactly the stock frames');
expect(folder.files.every(f => f.record && fs.existsSync(path.join(repo, f.record))), 'HeroMotion/manifest.json names a missing source record');
for (const f of fs.readdirSync(framesDir)) {
  if (f.endsWith('.meta') || f === 'manifest.json') continue;
  expect(listed.has(f), `HeroMotion/${f} is not a stock frame: outfit frames stay in archive/wardrobe-3d/`);
}

// The archive: every frame of the last shipped manifest is kept, either archived or (a stock frame) still shipped.
const archived = JSON.parse(fs.readFileSync(path.join(archiveFramesDir, 'manifest.json'), 'utf8'));
let archivedFrames = 0;
for (const f of archived.files) {
  const file = listed.has(f.path) ? path.join(framesDir, f.path) : path.join(archiveFramesDir, f.path);
  if (!listed.has(f.path)) archivedFrames++;
  expect(fs.existsSync(file) && sha(file) === f.sha256, `archive/wardrobe-3d: ${f.path} is missing or changed`);
}
for (const f of fs.readdirSync(archiveFramesDir)) {
  if (f === 'manifest.json') continue;
  expect(archived.files.some(a => a.path === f), `archive/wardrobe-3d: HeroMotion/${f} is not in its manifest.json`);
}

// Home's bake record stays pinned (models/home-heroes/manifest.json) and its models' provenance with it.
const homeHeroes = JSON.parse(fs.readFileSync(path.join(here, 'home-heroes.json'), 'utf8'));
const homeLook = JSON.parse(fs.readFileSync(path.join(here, 'home-heroes-look.json'), 'utf8'));
expect(homeHeroes.models.length === 4, 'Home must retain all four families');
for (const model of homeHeroes.models) {
  const report = JSON.parse(fs.readFileSync(path.join(here, 'models', model.family + '-v2', model.family === 'drop' ? 'game-build.json' : 'build-report.json')));
  expect(model.sha256 === report.export.sha256 && model.yawDegrees === homeLook.yawDegrees[model.family], 'Home ' + model.family + ' model / yaw provenance changed');
}
// Current accepted references, identity outputs and source proofs are pinned independently.
for (const relative of ['references/twig-v2/manifest.json','references/sprig-v2/manifest.json','references/bloom-v2/manifest.json','references/drop-v2/manifest.json','references/current-identity/manifest.json','models/drop-clothing-study/manifest.json','models/drop-v2/manifest.json','models/drop-v2/game-review.json','models/home-heroes/manifest.json']) {
 const recordPath=path.join(here,relative),record=JSON.parse(fs.readFileSync(recordPath));
 for(const f of record.files){const file=path.join(path.dirname(recordPath),f.path);expect(fs.existsSync(file)&&sha(file)===f.sha256,relative+': '+f.path+' changed');}
}
const currentIdentity=JSON.parse(fs.readFileSync(path.join(here,'current-identity.json')));
for(const f of [...currentIdentity.sources,...currentIdentity.outputs])expect(fs.existsSync(path.join(repo,f.path))&&sha(path.join(repo,f.path))===f.sha256,'Accepted hero identity '+f.path+' changed');
const blanks=JSON.parse(fs.readFileSync(path.join(here,'current-blanks.json')));
expect(blanks.scriptSha256===sha(path.join(here,'bake-current-blanks.mjs')),'Current blank render recipe changed');
for(const f of blanks.outputs){
 const report=JSON.parse(fs.readFileSync(path.join(here,'models',f.family+'-v2',f.family==='drop'?'game-build.json':'build-report.json')));
 expect(f.modelSha256===report.export.sha256&&sha(path.join(repo,f.path))===f.sha256,'Current blank '+f.family+' source changed');
}
for(const f of ['heroes.glb','sprig-lab.glb','sprig-outfit-study.glb','sprig-plant-study.glb'])expect(!fs.existsSync(path.join(here,'models',f)),'Retired model must not return: '+f);
const identity=JSON.parse(fs.readFileSync(path.join(here,'twig-identity.json')));
for(const f of [...identity.sources,...identity.outputs]){const file=path.join(repo,f.path);expect(fs.existsSync(file)&&sha(file)===f.sha256,'Twig identity '+f.path+' changed');}

const layers = JSON.parse(fs.readFileSync(path.join(here, 'layers.json'), 'utf8'));
expect(sha(path.join(repo, layers.data)) === layers.dataSha256, `${layers.data} does not match layers.json`);
for (const o of layers.outputs) {
  const file = path.join(sourcesDir, o.name);
  expect(fs.existsSync(file) && sha(file) === o.sha256, `backgrounds/${o.name} is missing or changed since layers.mjs`);
}

// The backgrounds' finish (backdrops.mjs, spec 005 FR-049): each shown picture from its source as delivered.
const backdrops = JSON.parse(fs.readFileSync(path.join(here, 'backdrops.json'), 'utf8'));
const finished = new Set(backdrops.outputs.map(o => o.name));
for (const o of backdrops.outputs) {
  const source = path.join(sourcesDir, o.name);
  const file = path.join(backgroundsDir, o.name);
  expect(fs.existsSync(source) && sha(source) === o.sourceSha256, `backgrounds/${o.name} changed since backdrops.mjs: run node backdrops.mjs`);
  expect(fs.existsSync(file) && sha(file) === o.sha256, `Backgrounds/${o.name} is missing or changed: run node backdrops.mjs`);
}
for (const f of fs.readdirSync(backgroundsDir)) {
  if (f.endsWith('.meta') || f === '.gitkeep') continue;
  expect(finished.has(f), `Backgrounds/${f} is not in backdrops.json`);
}
for (const f of fs.readdirSync(sourcesDir)) expect(finished.has(f), `backgrounds/${f} is not in backdrops.json`);

if (problems.length) {
  for (const p of problems) console.error('FAIL ' + p);
  process.exit(1);
}
if(fs.existsSync(path.join(here,'products/rig-fix-v1/manifest.json')))await import('./rigging/check.mjs');
console.log(`heroanim check: OK (${listed.size} stock hero pictures, ${archivedFrames} archived outfit pictures, ${layers.outputs.length} Home layers, ${backdrops.outputs.length} backgrounds finished)`);
