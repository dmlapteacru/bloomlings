// More cells: C stays inside L4's 500–600, D is a bigger, more detailed hive (~900 cells)
function build({W,H,cx,top,rings,bees,groove=4,wing='S',ent,branchHalf=13,hl=false,beeArt}){
 const g=Array.from({length:H},()=>Array(W).fill('.'));
 const row=(y,w,c)=>{const x0=Math.round(cx-w/2);for(let x=x0;x<x0+w;x++)g[y][x]=c;};
 const c0=Math.round(cx);
 for(let x=c0-branchHalf;x<c0+branchHalf;x++){g[1][x]='E';g[2][x]='E';}
 for(const [dx,y] of [[-10,0],[-9,0],[-8,0],[-9,3],[-8,3],[-7,3],[-8,4],[8,0],[9,0],[10,0],[7,3],[8,3],[9,3],[8,4]])g[y][c0+dx]='G';
 for(let y=3;y<top;y++){g[y][c0-1]='E';g[y][c0]='E';}
 let y=top;
 for(let i=0;i<rings.length;i++){const [w,n]=rings[i];
  for(let k=0;k<n;k++){row(y,w,'Y');
   // a cream highlight on the left of each wide ring (two cells in from its edge)
   if(hl&&w>=14&&k<n-1){const x0=Math.round(cx-w/2);g[y][x0+2]='C';g[y][x0+3]='C';}
   y++;}
  if(i<rings.length-1)row(y++,Math.min(w,rings[i+1][0])-groove,'O');}
 ent.forEach(([w,dy])=>row(y+dy,w,'E'));
 const flip=beeArt.map(r=>[...r].reverse().join(''));
 for(const [x0,y0,left] of bees)(left?flip:beeArt).forEach((r,j)=>[...r].forEach((c,i)=>{if(c!=='.')g[y0+j][x0+i]=c==='w'?wing:c;}));
 let rows=g.map(r=>r.join(''));while(/^\.+$/.test(rows[rows.length-1]))rows.pop();return rows;}
const small=["...ww.ww...","..wwwwww...","...wwww.JJ.","..YJYYJYJJJ","JYYJYYJYJwJ",".YYJYYJYJJJ","..YJYYJYJJ."];
const big=["....www..www....","...wwwwwwwwww...","...wwwwwwwwww...","....wwww.ww.JJJ.","..YYJJYYJJYYJJJJ",".YYYJJYYJJYYJwJJ","JYYYJJYYJJYYJJJJ",".YYYJJYYJJYYJJJ.","..YYJJYYJJYYJJ.."];
const C=build({W:40,H:40,cx:20,top:5,rings:[[4,1],[8,1],[12,2],[16,2],[18,3],[20,3],[22,3],[20,3],[16,1],[10,1]],
 ent:[[4,-8],[6,-7],[6,-6],[4,-5]],bees:[[0,9,false],[29,29,true]],beeArt:small});
const D=build({W:44,H:50,cx:25,top:5,rings:[[6,1],[10,1],[16,2],[20,2],[24,3],[26,3],[26,3],[24,2],[18,1],[10,1]],
 ent:[[6,-10],[8,-9],[8,-8],[8,-7],[6,-6]],bees:[[0,4,false],[28,31,true]],beeArt:big,branchHalf:15});
const B=build({W:40,H:40,cx:20,top:5,rings:[[4,1],[8,1],[12,2],[16,2],[18,3],[20,3],[20,3],[18,2],[14,1],[10,1]],
 ent:[[4,-8],[6,-7],[6,-6],[4,-5]],bees:[[0,9,false],[29,28,true]],beeArt:small});
const meta={forLevel:4,family:'Насекомые и маленькие существа',source:'оригинальный'};
export default {theme:'hive-concept-2',pictures:[
 {...meta,title:'Улей B (прошлый)',subject:'золотой улей кольцами на ветке, две пчёлы',rows:B},
 {...meta,title:'Улей C (для L4, до 600)',subject:'золотой улей кольцами на ветке, две пчёлы',rows:C},
 {...meta,title:'Улей D (крупнее, детальнее)',subject:'то же крупнее: блики на кольцах, большие пчёлы',rows:D}]};
