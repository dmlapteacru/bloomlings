function flowerCanvas(make,A,cfg){
 for(let [id,[color,...ds]] of Object.entries(cfg.types)){
 const c=make(512,512),g=c.getContext('2d'),slim=ds.length>4,w=slim?184:256;
 for(let d of ds){g.save();g.translate(256,256);g.rotate(d*Math.PI/4);g.drawImage(A[slim?'blade_slim':'blade'],-128,-256,256,256);g.restore()}
 g.globalCompositeOperation='multiply';g.fillStyle=cfg.colors[color];g.fillRect(0,0,512,512)
 g.globalCompositeOperation='destination-in';let m=make(512,512),h=m.getContext('2d');
 for(let d of ds){h.save();h.translate(256,256);h.rotate(d*Math.PI/4);h.drawImage(A[slim?'blade_slim':'blade'],-128,-256,256,256);h.restore()}
 g.drawImage(m,0,0);g.globalCompositeOperation='source-over'
 for(let d of ds){g.save();g.translate(256,256);g.rotate(d*Math.PI/4);g.drawImage(A.shine,-w/2,-256,w,256);g.restore()}
 g.shadowColor='#63231a80';g.shadowBlur=16;g.shadowOffsetY=8;g.drawImage(A.core,136,136,240,240);A['f'+id]=c
 }
}
