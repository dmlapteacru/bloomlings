// The hero bake entry point. Since the owner removed the 3D Wardrobe on 2026-12-09 the game ships only the eight stock
// frames (stock-heroes.json, StockHeroArt.cs); the outfit bakes, their frames and kit data are kept in
// archive/wardrobe-3d/ (see its README for what bringing them back needs). Running this file therefore refuses instead
// of re-baking outfit layers into the client. backdrops.mjs and layers.mjs still import sha256 from here.
import {createHash} from 'node:crypto';
import path from 'node:path';
import {fileURLToPath} from 'node:url';
export const sha256 = bytes => createHash('sha256').update(bytes).digest('hex');
if(process.argv[1]&&path.resolve(process.argv[1])===fileURLToPath(import.meta.url)){
 console.error('bake.mjs: the outfit bakes are archived (archive/wardrobe-3d/README.md); the stock frames are pinned by stock-heroes.json. Nothing was baked.');
 process.exit(1);
}
