# Cuts the set pieces of Heart Week's map off its sky, road and island rocks (a draft for the Easter map; not in the repo).
import os
ROOT=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..'))
import numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage as nd
D=ROOT+'/client/Assets/Bloomlings/Art/Decor/Resources/Decor/'
S=os.environ['EGG_OUT'].rstrip('/')+'/'
T=[np.asarray(Image.open(D+f'heartweek-map-{i}.jpg').convert('RGB')).astype(np.float32)/255 for i in (1,2,3,4)]
M=np.concatenate(T,0)
def hsv(a):
    mx=a.max(-1); mn=a.min(-1); d=mx-mn+1e-6; r,g,b=a[...,0],a[...,1],a[...,2]
    h=np.where(mx==r,(g-b)/d%6,np.where(mx==g,(b-r)/d+2,(r-g)/d+4))*60
    return h,d/(mx+1e-6),mx
def cut(name,x0,y0,x1,y1,rock=True,road=True,water=False,keep=None,big=1):
    a=M[y0:y1,x0:x1]; h,s,v=hsv(a)
    sky=(h>185)&(h<262)&(v>.55)&~((s<.10))            # blue and lavender air
    cloud=(h>215)&(h<330)&(s<.33)&(v>.72)              # clouds
    pale=(s<.12)&(v>.9)&((h>200)&(h<340))
    bg=sky|cloud|pale
    if water: bg&=~((h>185)&(h<212)&(v>.5))
    if road: bg|=(h>325)&(h<358)&(s<.47)&(v>.8)
    if rock: bg|=(h>225)&(h<345)&(s<.42)&(v>.25)&(v<.86)
    fg=~bg
    fg=nd.binary_opening(fg,iterations=1)
    lab,n=nd.label(fg)
    if n:
        sz=nd.sum(fg,lab,range(1,n+1)); order=np.argsort(sz)[::-1][:big]
        fg=np.isin(lab,[o+1 for o in order if sz[o]>400])
    # close holes that are not open to the outside
    fill=nd.binary_fill_holes(fg)
    hole=fill&~fg; lab,n=nd.label(hole)
    if n:
        sz=nd.sum(hole,lab,range(1,n+1)); fg|=np.isin(lab,[i+1 for i in range(n) if sz[i]<(keep or 260)])
    al=nd.gaussian_filter(nd.binary_erosion(fg,iterations=1).astype(np.float32),.8)
    al=np.clip(al*1.15,0,1)
    # the edge takes the colours of the inside
    inside=nd.binary_erosion(fg,iterations=3)
    idx=nd.distance_transform_edt(~inside,return_distances=False,return_indices=True)
    col=np.where(inside[...,None],a,a[idx[0],idx[1]])
    out=np.dstack([col,al]); im=Image.fromarray((np.clip(out,0,1)*255).astype(np.uint8),'RGBA')
    b=im.getchannel('A').point(lambda q:255 if q>20 else 0).getbbox(); im=im.crop(b); im.save(S+'cut/'+name+'.png'); POS[name]=(x0+b[0],y0+b[1]); return im
POS={}
o={}
o['landA']=cut('landA',535,2400+130,985,2400+330)
o['landB']=cut('landB',135,2400+1065,595,2400+1260)
o['landC']=cut('landC',515,2400+1985,965,2400+2200)
o['mill']=cut('mill',5,2400+325,275,2400+610,road=False)
o['bridge']=cut('bridge',280,2400+535,730,2400+805,road=True,rock=False)
o['arch']=cut('arch',385,2400+1375,730,2400+1680,big=3)
o['pondR']=cut('pondR',805,2400+825,1075,2400+1010,water=True,road=False)
o['pondT']=cut('pondT',65,2400+1745,355,2400+1945,water=True,road=False)
o['grand']=cut('grand',95,170,965,790,keep=100,road=True)
o['castle']=cut('castle',20,780,290,1060,road=False)
o['tree']=cut('tree',600,1510,880,1790,road=False)
o['gazebo']=cut('gazebo',4800+840,4800+60,1080,4800+320,road=False) if False else cut('gazebo',820,4800+55,1080,4800+310,road=False)
o['house']=cut('house',770,4800+755,1060,4800+1010,road=False)
o['house2']=cut('house2',720,7200+1090,985,7200+1340,road=False)
o['rosearch']=cut('rosearch',345,7200+430,650,7200+750,big=3)
W=Image.new('RGB',(1700,1250),(150,205,60)); x=y=0; rowh=0
for n,i in o.items():
    k=min(1,400/i.width); j=i.resize((int(i.width*k),int(i.height*k)))
    if x+j.width>1690: x=0;y+=rowh+10;rowh=0
    W.paste(j,(x,y),j); x+=j.width+12; rowh=max(rowh,j.height)
W.save(S+'cuts.png')

import json; json.dump(POS,open(S+'cut/pos.json','w'))
