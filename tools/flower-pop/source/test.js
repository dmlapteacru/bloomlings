const assert=require('node:assert/strict'),plan=require('./logic');
for(const [name,path] of [['play',[21,4,19,5]],['mix',[0,23,24]],['reference',[12]]]){
 const cfg=require('./config/'+name+'.json');let b=cfg.rows.join(' ').split(' ');
 assert.equal(b.length,25);
 for(let i=0;i<25;i++){
  const s=plan(cfg,b,i);assert.equal(new Set(s.hits.map(x=>x.i)).size,s.hits.length);
  if(b[i]==='.')assert.equal(s.hits.length,0);else if(name==='reference')assert.equal(s.hits.length,21)
 }
 if(name==='play')assert.equal(plan(cfg,b,12).hits.length,12)
 for(const i of path){assert.notEqual(b[i],'.');b=plan(cfg,b,i).after}
 assert(b.every(f=>f==='.'));console.log(name,'OK')
}
