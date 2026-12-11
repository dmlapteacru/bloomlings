// The four heroes' base stills for the owner's videos (2026-12-11): each V2 model in its stock look (the game's
// stock-heroes.json), rendered as the Sprig pilot of 2026-12-09 (render-sprig-still.mjs: the game's light and
// materials, orthographic front camera of the bakes), large and transparent.
//   node product/previews/hero-base-stills-2026-12-11/render-hero-still.mjs <hero> <scale> <out.png>
// Needs the models in content/work/ (tools/heroanim/README.md: prepare-*-v2.py) and `npm ci` in tools/heroanim.
import fs from 'node:fs';import path from 'node:path';import http from 'node:http';
import {fileURLToPath} from 'node:url';
const repo=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../..'),H=repo+'/tools/heroanim';
const {chromium}=await import(H+'/node_modules/playwright-core/index.mjs');
const HEROES={
 sprig:{model:'content/work/sprig-v2/build/SprigHeroV2.glb',show:['SprigV2_base','SprigV2_HairLeafy']},
 bloom:{model:'content/work/bloom-v2/build/BloomHeroV2.glb',show:['BloomV2_base','BloomV2_HairPetals']},
 drop:{model:'content/work/drop-v2/game/DropHeroV2.glb',show:['DropHeroV2_Base_Arm_L','DropHeroV2_Base_Arm_R','DropHeroV2_Base_Body','DropHeroV2_Base_Leg_L','DropHeroV2_Base_Leg_R','DropHeroV2_Base_Neck','DropHeroV2_Base_Tail','DropHeroV2_NativeDrop']},
 twig:{model:'content/work/twig-v2/build/TwigHeroV2.glb',show:['TwigV2_base','TwigV2_PumpkinHat']},
};
const [hero,scaleArg,out]=process.argv.slice(2),cfg=HEROES[hero];if(!cfg||!out){console.error('usage: <sprig|bloom|drop|twig> <scale> <out.png>');process.exit(2);}
const model=path.join(repo,cfg.model),three=H+'/node_modules/three',K=+scaleArg||5;
const html=`<script type="importmap">{"imports":{"three":"/three/build/three.module.js"}}</script><script type="module">
import * as T from 'three';import{GLTFLoader}from'/three/examples/jsm/loaders/GLTFLoader.js';
const renderer=new T.WebGLRenderer({antialias:true,alpha:true,preserveDrawingBuffer:true});renderer.setPixelRatio(1);renderer.outputColorSpace=T.SRGBColorSpace;renderer.setClearColor(0,0);renderer.toneMapping=T.NoToneMapping;
const scene=new T.Scene();scene.add(new T.HemisphereLight(0xffffff,0xffffff,2));for(const[p,k]of[[[-3,4,5],1],[[3,2,4],.4]]){const l=new T.DirectionalLight(0xffffff,k);l.position.set(...p);scene.add(l);}
const gltf=await new GLTFLoader().loadAsync('/model.glb');scene.add(gltf.scene);
gltf.scene.traverse(o=>{if(o.isMesh){o.frustumCulled=false;
 o.material=(Array.isArray(o.material)?o.material:[o.material]).map(m=>new T.MeshLambertMaterial({map:m.map,color:m.color.clone().multiplyScalar(.25),emissiveMap:m.map,emissive:m.color.clone().multiplyScalar(.75),side:T.DoubleSide,transparent:m.opacity<1,opacity:m.opacity,depthWrite:m.opacity>=1}));
 if(o.material.length===1)o.material=o.material[0];}});
const show=new Set(${JSON.stringify(cfg.show)});for(const c of gltf.scene.children)c.visible=show.has(c.name);
const camera=new T.OrthographicCamera(-.64,.64,1,0,.01,30);
const top=1.296+96/350,bottom=-.144,center=(top+bottom)/2;
camera.top=(top-bottom)/2;camera.bottom=-(top-bottom)/2;camera.position.set(0,center,5);camera.lookAt(0,center,0);renderer.setSize(448*${K},600*${K});
camera.updateProjectionMatrix();gltf.scene.updateMatrixWorld(true);renderer.render(scene,camera);
window.png=renderer.domElement.toDataURL().split(',')[1];window.ready=true;</script>`;
const server=http.createServer((req,res)=>{const u=new URL(req.url,'http://x').pathname;if(u==='/'){res.end(html);return;}const f=u==='/model.glb'?model:u.startsWith('/three/')?path.resolve(three,u.slice(7)):null;if(!f||(f!==model&&!f.startsWith(three+path.sep))||!fs.existsSync(f)){res.writeHead(404);res.end();return;}res.setHeader('Content-Type',f.endsWith('.js')?'text/javascript':'application/octet-stream');fs.createReadStream(f).pipe(res);});
await new Promise(r=>server.listen(0,'127.0.0.1',r));
const browser=await chromium.launch({executablePath:'/opt/pw-browsers/chromium',args:['--use-angle=swiftshader','--enable-unsafe-swiftshader','--ignore-gpu-blocklist']});
try{const page=await browser.newPage();page.on('pageerror',e=>console.error(e));await page.goto('http://127.0.0.1:'+server.address().port);await page.waitForFunction(()=>window.ready,{},{timeout:300000});
fs.writeFileSync(out,Buffer.from(await page.evaluate(()=>window.png),'base64'));}finally{await browser.close();server.close();}
