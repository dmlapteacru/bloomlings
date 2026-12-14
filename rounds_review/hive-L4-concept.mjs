// Concept: a clear hive for L4 (replacing the rejected P0116). Golden skep of stacked rings (Y) with darker grooves (O)
// so the outline is scalloped, a dark entrance (E), a stalk (A) from a branch (E) with leaves (G), two bees flying in.
function build({W,H,cx,top,rings,bees,branch=true,entrance=true,groove=2,wing='S'}){
 const g=Array.from({length:H},()=>Array(W).fill('.'));
 const row=(y,w,c)=>{const x0=Math.round(cx-w/2);for(let x=x0;x<x0+w;x++)g[y][x]=c;};
 if(branch){for(let x=Math.round(cx-13);x<Math.round(cx+13);x++){g[1][x]='E';g[2][x]='E';}
  for(const [dx,y] of [[-10,0],[-9,0],[-8,0],[-9,3],[-8,3],[-7,3],[-8,4],[8,0],[9,0],[10,0],[7,3],[8,3],[9,3],[8,4]])g[y][Math.round(cx)+dx]='G';
  for(let y=3;y<top;y++){g[y][Math.round(cx)-1]="E";g[y][Math.round(cx)]="E";}}
 let y=top;const ys=[];
 for(let i=0;i<rings.length;i++){const [w,n]=rings[i];for(let k=0;k<n;k++){ys.push([y,w]);row(y++,w,'Y');}
  if(i<rings.length-1)row(y++,Math.min(w,rings[i+1][0])-groove,'O');}
 if(entrance){const e=entrance===true?[[4],[6],[6],[4]]:entrance;const y0=y-8;e.forEach(([w],j)=>row(y0+j,w,'E'));}
 const bee=["...ww.ww...","..wwwwww...","...wwww.JJ.","..YJYYJYJJJ","JYYJYYJYJwJ",".YYJYYJYJJJ","..YJYYJYJJ."];
 const flip=bee.map(r=>[...r].reverse().join(''));
 for(const [x0,y0,left] of bees)(left?flip:bee).forEach((r,j)=>[...r].forEach((c,i)=>{if(c!=='.')g[y0+j][x0+i]=c==="w"?wing:c;}));
 // trim empty rows at the bottom
 let rows=g.map(r=>r.join(''));while(rows.length&&/^\.+$/.test(rows[rows.length-1]))rows.pop();return rows;}
const rings=[[4,1],[8,1],[12,2],[16,2],[18,3],[20,3],[20,3],[18,2],[14,1],[10,1]];
const A=build({W:40,H:40,cx:20,top:5,rings,bees:[[0,9,false],[29,28,true]]});
const B=build({W:40,H:40,cx:20,top:5,rings,groove:4,bees:[[0,9,false],[29,28,true]]});
export default {theme:'hive-concept',pictures:[
 {title:'Улей с пчёлами (новый)',forLevel:4,family:'Насекомые и маленькие существа',subject:'золотой плетёный улей кольцами висит на ветке, к нему летят две пчёлы',source:'оригинальный',rows:A},
 {title:'Улей с пчёлами (новый), глубокие кольца',forLevel:4,family:'Насекомые и маленькие существа',subject:'то же, кольца глубже',source:'оригинальный',rows:B}]};
