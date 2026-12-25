// node raster.mjs <out.json> <file.svg>… : one unit of the viewBox is one cell; each cell takes the fill covering most of it.
import fs from 'node:fs';import {createRequire} from 'node:module';import path from 'node:path';
const {chromium}=createRequire('/opt/node22/lib/node_modules/')('playwright');
const pal=JSON.parse(fs.readFileSync(new URL('./pal.json',import.meta.url)));
const [out,...files]=process.argv.slice(2);const b=await chromium.launch({args:['--no-sandbox']}),pg=await b.newPage(),res={};
for(const f of files){let s=fs.readFileSync(f,'utf8').replace(/\{([A-Z])\}/g,(_,c)=>pal[c]);
 if(!/xmlns=/.test(s))s=s.replace('<svg','<svg xmlns="http://www.w3.org/2000/svg"');s=s.replace('<svg','<svg shape-rendering="crispEdges"');
 const vb=s.match(/viewBox="([^"]+)"/)[1].split(/[ ,]+/).map(Number),W=vb[2],H=vb[3];const fills=[...new Set([...s.matchAll(/#[0-9a-fA-F]{6}/g)].map(m=>m[0].toUpperCase()))];
 try{res[path.basename(f,'.svg')]=await pg.evaluate(async([s,W,H,fills])=>{const K=15,im=new Image();im.src='data:image/svg+xml;base64,'+btoa(unescape(encodeURIComponent(s.replace(/<svg([^>]*?)>/,(m,a)=>`<svg${a.replace(/\s(width|height)="[^"]*"/g,'')} width="${W*K}" height="${H*K}">`))));await im.decode();
  const c=document.createElement('canvas');c.width=W*K;c.height=H*K;const g=c.getContext('2d');g.drawImage(im,0,0,W*K,H*K);const d=g.getImageData(0,0,W*K,H*K).data,F=fills.map(h=>[1,3,5].map(i=>parseInt(h.slice(i,i+2),16)));
  const rows=[];for(let y=0;y<H;y++){const r=[];for(let x=0;x<W;x++){const n={};for(let j=1;j<K-1;j++)for(let i=1;i<K-1;i++){const p=((y*K+j)*W*K+x*K+i)*4;let k=-1;if(d[p+3]>127){let m=1e9;F.forEach((q,t)=>{const e=(q[0]-d[p])**2+(q[1]-d[p+1])**2+(q[2]-d[p+2])**2;if(e<m){m=e;k=t;}});}n[k]=(n[k]||0)+1;}
   r.push(+Object.entries(n).sort((a,b)=>b[1]-a[1])[0][0]);}rows.push(r);}return {W,H,fills,rows};},[s,W,H,fills]);}catch(e){res[path.basename(f,'.svg')]={error:String(e).slice(0,200)};}}
fs.writeFileSync(out,JSON.stringify(res));await b.close();
