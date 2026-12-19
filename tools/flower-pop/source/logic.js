const dirs=[[0,-1],[1,-1],[1,0],[1,1],[0,1],[-1,1],[-1,0],[-1,-1]];
function plan(cfg,board,start){
 const hits=[],rays=[],todo=[{i:start,t:cfg.timingMs.water}],seen=new Set();
 let end=0;
 while(todo.length){
  todo.sort((a,b)=>a.t-b.t||a.i-b.i);
  const {i,t}=todo.shift(),f=board[i];
  if(!f||f==='.'||seen.has(i))continue;
  seen.add(i);hits.push({i,t});end=Math.max(end,t+cfg.timingMs.pop);
  for(const d of cfg.types[f[0]].slice(1)){
   const [dx,dy]=dirs[d],from=t+cfg.timingMs.relay;
   for(let k=1;k<=Number(f[1]);k++){
    const x=i%5+k*dx,y=Math.floor(i/5)+k*dy;
    if(x<0||x>=5||y<0||y>=5)break;
    const j=5*y+x,at=from+k*cfg.timingMs.step;
    rays.push({a:j-5*dy-dx,b:j,t:at-cfg.timingMs.step,end:at,d});
    todo.push({i:j,t:at});end=Math.max(end,at);
   }
  }
 }
 return {hits,rays,end,after:board.map((v,i)=>seen.has(i)?'.':v)};
}
if(typeof module!=='undefined')module.exports=plan;
