// node check.mjs [codes…]: size, colours, small colours, lone cells and the queue fitness of the new pictures
import fs from 'node:fs';import {fitness} from '/home/user/bloomlings/tools/rounds/fitness.mjs';
const V='/tmp/claude-0/s/053257380659/scratchpad/mem/volume/pics/';let codes=process.argv.slice(2);if(!codes.length)codes=fs.readdirSync(V).filter(f=>/^P\d{4}\.json$/.test(f)).map(f=>f.slice(0,5));
const all=JSON.parse(fs.readFileSync(V+'../all.json'));const out=[];
for(const c of codes){let r=JSON.parse(fs.readFileSync(V+c+'.json')).rows;while(/^\.+$/.test(r[0]))r=r.slice(1);while(/^\.+$/.test(r.at(-1)))r=r.slice(0,-1);
 const a=Math.min(...r.map(q=>q.length-q.replace(/^\.+/,'').length)),b=Math.max(...r.map(q=>q.replace(/\.+$/,'').length));r=r.map(q=>q.slice(a,b));
 const w=r[0].length,h=r.length,vol={};for(const q of r)for(const x of q)if(x!=='.')vol[x]=(vol[x]||0)+1;
 let lone=0;for(let y=0;y<h;y++)for(let x=0;x<w;x++){const c0=r[y][x];if(c0==='.')continue;if(![[1,0],[-1,0],[0,1],[0,-1],[1,1],[1,-1],[-1,1],[-1,-1]].some(([i,j])=>r[y+j]?.[x+i]===c0))lone++;}
 const f=fitness({id:c,title:c,rows:r,w,h}),n=Object.keys(vol).length,small=Object.entries(vol).sort((p,q)=>p[1]-q[1]).slice(0,3).map(e=>e.join('')).join(' ');
 out.push({c,t:all.find(o=>o.id===c)?.title,w,h,N:f.N,n,small,lone,hidden:f.hiddenColours,visible:f.visible});}
for(const o of out)if(process.env.LIST||o.n>=10||o.lone>6||o.hidden<=1||o.visible>=6||o.w>44||o.h>44||o.N>1400||o.N<400)console.log(o.c,`${o.w}x${o.h}`,o.N,'кл',o.n,'цв | мало:',o.small,'| одиночных',o.lone,'| скрыто',o.hidden,'видно',o.visible,'|',o.t);
const h={};for(const o of out)h[o.n]=(h[o.n]||0)+1;console.log(out.length,'цветов:',JSON.stringify(h),'слабых для очереди:',out.filter(o=>o.hidden<=1||o.visible>=6).length,'N:',['<700','700-900','900-1200','1200-1400','>1400'].map((k,i)=>k+' '+out.filter(o=>[0,700,900,1200,1401,9999].slice(i,i+2).every((v,j)=>j?o.N<v:o.N>=v)).length).join(', '));
