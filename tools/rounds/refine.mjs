// The local search of a Super Hard whose water channel has one better exit (17 §8, channelKind better; levels.mjs build --refine): the
// builder's candidates give two exits of about the same strength on a picture whose island has two like halves, so pairs of pods change places
// (their colours and counts; links, latches, hidden pods and accents stay where they are) while the random games with only one exit come nearer
// to the class for the better one and at least 12 points lower for the other, the spring still opening at 20–30 % W. levels.mjs evaluate checks
// the result as any candidate.
// (LV and M come from tune.mjs: levels.mjs is still running its command when this file loads)
export async function refineExits(level,{LV,M,r,lo,hi,accents=[],seconds=60}){if(!level.channel)return level;const t0=Date.now(),mid=(lo+hi)/2,GAP=.13,cols=level.tray.length;
 const rate=async(lv,k)=>{let q=await Promise.all([0,1].map(i=>M.quickShare(lv,24,11+k,null,i)));const f=q=>{const a=Math.max(...q),b=Math.min(...q);return (a<lo?lo-a:a>hi?a-hi:0)+.8*Math.max(0,GAP-(a-b))+(b?0:.015)+.05*Math.abs(a-mid);};
  if(f(q)<.08){const x=await Promise.all([0,1].map(i=>M.quickShare(lv,72,31+k,null,i)));q=q.map((v,i)=>(v+3*x[i])/4);}
  let e=f(q);if(e<.12){const s=LV.springTiming(lv);e+=s==null?.2:s<.21?.21-s:s>.29?s-.29:0;}
  if(e<.04){e+=.6*Math.max(0,await M.forcedShare(lv)-.32);if(e<.04){const o=await M.openingTest(lv,'Super Hard');if(!o.ok)e+=.03;if(!M.greedyBeaten(await M.greedy(lv),'Super Hard'))e+=.03;if(e<.04){const each=(await M.channelExits(lv)).each;if(!each.every(x=>x.win===true))e+=.05;}}}
  return {q,e};};
 let cur=level,{q,e}=await rate(cur,0),k=0;
 while((Date.now()-t0)/1000<seconds&&e>.02){let nx=cur;for(let j=0;j<1+Math.floor(r()*2);j++){const c=Math.floor(r()*cols),t=nx.tray[c],i=Math.floor(r()*t.length),c2=Math.floor(r()*cols),i2=Math.max(0,Math.min(nx.tray[c2].length-1,i+Math.floor(r()*7)-3)),a=t[i],b=nx.tray[c2][i2];
   if(a===b||nx.pods[a].color===nx.pods[b].color||accents.includes(nx.pods[a].color)||accents.includes(nx.pods[b].color))continue;const p=nx.pods.map(x=>({...x})),x=p[a],y=p[b];[x.color,y.color]=[y.color,x.color];[x.count,y.count]=[y.count,x.count];nx={...nx,pods:p};}
  if(nx===cur)continue;const n=await rate(nx,++k%3);if(n.e<=e+.01*r()){cur=nx;q=n.q;e=n.e;}}
 return {level:cur,q,e,steps:k};}
