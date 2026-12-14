// C3: the owner's hive C, same silhouette; its yellow cells on the edge are shaded orange (the grooves' colour), so the
// yellow opens only once the shade is cleared; an entrance of a dark hole (D) in an amber rim (A); bees outlined in
// charcoal; leaves optional.
function build({W,H,cx,top,rings,bees,groove=4,ent,rim,branchHalf=13,beeArt,leaves=true,shade=true,stalk='E'}){
 const g=Array.from({length:H},()=>Array(W).fill('.'));
 const row=(y,w,c)=>{const x0=Math.round(cx-w/2);for(let x=x0;x<x0+w;x++)g[y][x]=c;};
 const c0=Math.round(cx);
 let y=top;
 for(let i=0;i<rings.length;i++){const [w,n]=rings[i];for(let k=0;k<n;k++)row(y++,w,'Y');
  if(i<rings.length-1)row(y++,Math.min(w,rings[i+1][0])-groove,'O');}
 const end=y;
 rim.forEach(([w,dy])=>row(end+dy,w,'A'));
 ent.forEach(([w,dy])=>row(end+dy,w,'D'));
 if(shade){const edge=[];
  for(let yy=0;yy<H;yy++)for(let x=0;x<W;x++)if(g[yy][x]==='Y'&&[[1,0],[-1,0],[0,1],[0,-1]].some(([dx,dy])=>{const a=x+dx,b=yy+dy;return a<0||b<0||a>=W||b>=H||g[b][a]==='.';}))edge.push([x,yy]);
  for(const [x,yy] of edge)g[yy][x]='O';}
 if(branchHalf){for(let x=c0-branchHalf;x<c0+branchHalf;x++){g[1][x]='E';g[2][x]='E';}}
 if(leaves)for(const [dx,yy] of [[-10,0],[-9,0],[-8,0],[-9,3],[-8,3],[-7,3],[-8,4],[8,0],[9,0],[10,0],[7,3],[8,3],[9,3],[8,4]])g[yy][c0+dx]='G';
 for(let yy=3;yy<top;yy++){g[yy][c0-1]=stalk;g[yy][c0]=stalk;}
 const flip=beeArt.map(r=>[...r].reverse().join(''));
 for(const [x0,y0,left] of bees)(left?flip:beeArt).forEach((r,j)=>[...r].forEach((c,i)=>{if(c!=='.')g[y0+j][x0+i]=c==='w'?'S':c;}));
 let rows=g.map(r=>r.join(''));while(/^\.+$/.test(rows[0]))rows.shift();while(/^\.+$/.test(rows[rows.length-1]))rows.pop();return rows;}
const bee=["....ww.ww...",
           "...wwwwwwJJ.",
           "..JYJYYJYJJJ",
           "JJYYJYYJYJwJ",
           ".JYYJYYJYJJJ",
           "..JJJJJJJJJ."];
const base={W:40,H:40,cx:20,top:5,rings:[[4,1],[8,1],[12,2],[16,2],[18,3],[20,3],[22,3],[20,3],[16,1],[10,1]],
 rim:[[6,-9],[8,-8],[8,-7],[8,-6],[6,-5]],ent:[[4,-8],[6,-7],[4,-6]],bees:[[0,10,false],[28,29,true]],beeArt:bee};
const meta={forLevel:4,family:'Насекомые и маленькие существа',source:'оригинальный',subject:'золотой улей кольцами на ветке, две пчёлы'};
export default {theme:'hive-concept-4',pictures:[
 {...meta,title:'C3 тень, листья',rows:build({...base})},
 {...meta,title:'C3 тень, без листьев',rows:build({...base,leaves:false})},
 {...meta,title:'C3 тень, без ветки',rows:build({...base,leaves:false,branchHalf:0,top:4,stalk:'A'})}]};
const wide={...base,leaves:false,branchHalf:0,top:4,stalk:'A',rings:[[4,1],[8,1],[12,2],[16,2],[20,3],[22,3],[22,3],[20,3],[16,1],[10,1]],bees:[[0,6,false],[28,28,true]]};
export const finals=[
 {...meta,title:'C3 без ветки, шире, пчела выше',rows:build(wide)},
 {...meta,title:'C3 без ветки, шире, пчела выше, W38',rows:build({...wide,W:38,cx:19,bees:[[0,6,false],[26,28,true]]})}];
export const v3=[
 {...meta,title:'C3 (утверждён)',rows:build(wide)},
 {...meta,title:'v3: нижние кольца шире',rows:build({...wide,rings:[[4,1],[8,1],[12,2],[16,2],[20,3],[22,3],[22,3],[20,3],[18,1],[12,1]]})},
 {...meta,title:'v3b: верх и низ шире',rows:build({...wide,rings:[[6,1],[10,1],[14,2],[16,2],[20,3],[22,3],[22,3],[20,3],[18,1],[12,1]]})}];
