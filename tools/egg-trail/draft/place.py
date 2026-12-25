import os
ROOT=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..'))
import json, math, numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance
from deco import *
rng=np.random.default_rng(12)
base=Image.open(S+'ground.png').convert('RGBA'); dist=np.load(S+'dist.npy'); pos=json.load(open(S+'cut/pos.json'))
Y=lambda up:H-up
def small(e,h,t):
    im=egg(200,*e[:3],ink2=e[3],tilt=t); return ImageEnhance.Brightness(im.resize((int(im.width*h/im.height),h),Image.LANCZOS)).enhance(1.1)
def load(n):
    p={'hen':E+'easter-egg_trail_parade-hen.png','sign':E+'easter-egg_trail_parade-sign.png','chick':E+'easter-egg_trail_parade-chick.png','barrow':E+'easter-egg_trail_parade-wheelbarrow.png','bunny':E+'easter-easter_bunny_garden-bunny.png','can':E+'easter-easter_bunny_garden-watering_can.png','cookies':E+'easter-easter_bunny_garden-cookies.png','wreath':E+'easter-easter_bunny_garden-wreath.png'}.get(n,S+f'cut/{n}.png')
    return Image.open(p).convert('RGBA')
def shadow(x,y,w,h,a=95):
    m=Image.new('RGBA',(int(w*1.5),int(h*2.2)),0); d=ImageDraw.Draw(m); d.ellipse([w*.25,h*.6,w*1.25,h*1.6],fill=(38,74,14,a)); m=m.filter(ImageFilter.GaussianBlur(h*.22)); paste(m,x-m.width/2,y-m.height/2)
def paste(im,x,y):
    x,y=int(round(x)),int(round(y)); sx=max(0,-x); sy=max(0,-y)
    im=im.crop((sx,sy,min(im.width,W-x),min(im.height,H-y)))
    if im.width>0 and im.height>0: base.alpha_composite(im,(x+sx,y+sy))
items=[]
def put(n,x,up,w,flip=False,sh=.8,tone=None,shy=0):
    im=load(n) if isinstance(n,str) else n; k=w/im.width; im=im.resize((int(w),int(im.height*k)),Image.LANCZOS)
    if flip: im=im.transpose(Image.FLIP_LEFT_RIGHT)
    if tone: im=ImageEnhance.Color(im).enhance(tone)
    items.append((Y(up),im,x,sh,shy))
Ch=[(511.5,507),(278,1373.5),(733,2238.5),(652,3198.5),(286,4183.5),(731,5198.5),(360,6123.5),(751,7053.5),(310,8128.5)]
# bridges over the two streams, straight up the trail
def bridge(cx,up,w=196,n=11):
    k=3; hh=250; im=Image.new('RGBA',(int(w*1.5)*k,int(hh*1.35)*k),0); d=ImageDraw.Draw(im); ox=im.width/2; top=.22*hh*k
    for i in range(n):
        y=top+i*hh*k/n*.86; t=(i+.5)/n; bow=math.sin(t*math.pi)*10*k; y-=bow; hp=hh*k/n*.80; ww=w*k*(1+.02*((i*7)%3-1))
        g=[(226,160,88),(214,146,76),(234,170,98)][i%3]
        d.rounded_rectangle([ox-ww/2,y+4*k,ox+ww/2,y+hp+6*k],5*k,fill=(120,70,30,255)); d.rounded_rectangle([ox-ww/2,y,ox+ww/2,y+hp],5*k,fill=g+(255,)); d.rounded_rectangle([ox-ww/2+4*k,y+2*k,ox+ww/2-4*k,y+5*k],2*k,fill=(250,200,136,255))
        for s in(-1,1): d.ellipse([ox+s*(ww/2-13*k)-2.4*k,y+hp*.5-2.4*k,ox+s*(ww/2-13*k)+2.4*k,y+hp*.5+2.4*k],fill=(132,80,36,255))
    for s in(-1,1):
        P=[]
        for j in range(4):
            y=top-14*k+j*hh*k*.86/3-math.sin(j/3*math.pi)*10*k; x=ox+s*(w/2+2)*k; P.append((x,y-20*k))
        for a,b in zip(P,P[1:]):
            q=[(a[0]+(b[0]-a[0])*t+s*5*k*math.sin(t*math.pi),a[1]+(b[1]-a[1])*t+15*k*math.sin(t*math.pi)) for t in np.linspace(0,1,14)]
            d.line(q,fill=(150,98,36,255),width=8*k,joint='curve'); d.line(q,fill=(240,196,112,255),width=5*k,joint='curve')
        for x,y in P:
            d.rounded_rectangle([x-11*k,y-8*k,x+11*k,y+50*k],6*k,fill=(166,98,44,255)); d.rounded_rectangle([x-9*k,y-8*k,x+3*k,y+48*k],5*k,fill=(222,150,80,255)); d.ellipse([x-11*k,y-14*k,x+11*k,y-2*k],fill=(248,204,140,255)); d.rounded_rectangle([x-12*k,y+3*k,x+12*k,y+11*k],3*k,fill=(242,206,130,255))
    im=im.resize((im.width//k,im.height//k),Image.LANCZOS); return im
for x,up in((589,3575),(590,7455)): items.append((Y(up)-1,bridge(0,0),x,0,0))
# soft clusters of the Easter scene (eggs in the stones, daffodils), their own grass feathered into ours
bg=Image.open(E+'easter-egg_trail_parade-background.jpg').convert('RGBA')
def cluster(poly,f=9):
    xs=[p[0] for p in poly]; ys=[p[1] for p in poly]; b=(min(xs)-20,min(ys)-20,max(xs)+20,max(ys)+20); b=(max(0,b[0]),max(0,b[1]),min(bg.width,b[2]),min(bg.height,b[3]))
    m=Image.new('L',bg.size,0); ImageDraw.Draw(m).polygon(poly,fill=255); m=m.filter(ImageFilter.GaussianBlur(f)).point(lambda v:max(0,min(255,int((v-90)*1.9)))); q=bg.copy(); q.putalpha(m); return q.crop(b)
A=cluster([(6,985),(60,945),(140,975),(182,1050),(205,1075),(262,1085),(312,1105),(300,1150),(225,1178),(120,1138),(40,1118),(6,1100)])
B=cluster([(20,1200),(60,1150),(150,1140),(235,1165),(255,1225),(330,1235),(358,1290),(330,1335),(240,1345),(150,1372),(95,1360),(90,1290),(30,1260)])
F=cluster([(612,1440),(650,1375),(700,1385),(728,1330),(790,1290),(885,1345),(870,1440),(800,1470),(748,1520),(660,1515),(612,1470)])
for im,x,up,w,fl in((B,170,150,330,False),(A,910,1180,330,True),(F,930,1650,260,False),(A,170,2920,320,False),(F,900,3290,270,True),(B,900,4010,330,True),(F,180,4560,250,False),(A,905,5560,320,True),(B,150,6300,330,False),(F,700,6120,250,True),(A,430,6420,300,False),(F,930,7330,250,False),(B,880,7800,320,True),(A,130,8480,310,False)): put(im,x,up,w,fl,sh=0)
put('sign',760,330,230)
put('hen',360,720,270); put('tree',930,560,330)
put('house2',820,1330,400); put('can',560,1450,190)
put('barrow',330,2130,300); put('tree',170,2230,330); put('bunny',900,2660,190,True)
put('chick',250,3180,200,True); put('tree',940,3420,320,True)
put('house',790,4230,420); put('cookies',560,4160,190,sh=.7)
put('tree',240,4830,350); put('hen',470,4720,200,True)
put('barrow',300,5190,250,True); put('mill',720,5700,440)
put('can',930,6120,200,True); put('tree',260,6640,360); put('sign',560,6560,190,True)
put('house2',260,7030,400,True); put('chick',150,7748,180)
put('bunny',850,8060,240); put('tree',640,8060,300)
put('hen',330,8620,270); put('tree',930,8250,300,True); ar=load('arch'); e2=small(EGGS[2],50,0); ar.alpha_composite(e2,(int(ar.width*.512-e2.width/2),int(ar.height*.105-25))); put(ar,822,8450,300,sh=0)
for i,(x,up) in enumerate(Ch):
    n=['landA','landC'][i%2]; im=load(n); k=430/im.width; fl=i in(2,3,5,7); im=im.resize((430,int(im.height*k)),Image.LANCZOS)
    cx,cy=(.483*430,.355*im.height) if n=='landA' else(.478*430,.40*im.height)
    if fl: im=im.transpose(Image.FLIP_LEFT_RIGHT); cx=430-cx
    items.append((Y(up)+66+60,im,('abs',x-cx,Y(up)+69-cy),0,0))
# flowers, bushes and hidden eggs scattered off the trail
P=[]
def free(x,y,r):
    if not(30<x<W-30 and 760<y<H-20) or dist[int(y),int(x)]<92+r*.4: return False
    if any(abs(x-a)<b+r and abs(y-d)<(b+r)*.6 for a,d,b in P): return False
    for f,im,q,s,_ in items:
        if isinstance(q,tuple): l,t=q[1],q[2]
        else: l,t=q-im.width/2,f-im.height
        if l-6<x<l+im.width+6 and t+im.height*.45<y<t+im.height+10: return False
    for u in(3700,7600):
        if abs(y-Y(u))<150: return False
    P.append((x,y,r)); return True
WHT=((255,255,255),(255,200,40)); PNK=((255,146,182),(255,208,64)); YEL=((255,219,74),(255,150,30)); LIL=((206,160,246),(255,220,90))
fl={(k,s):flower(s,*k) for k in(WHT,PNK,YEL,LIL) for s in(26,34,44)}
for _ in range(900):
    x,y=rng.uniform(20,W-20),rng.uniform(780,H-20)
    if not free(x,y,34): continue
    q=rng.random()
    if q<.16:
        e=EGGS[rng.integers(len(EGGS))]; items.append((y,small(e,int(rng.uniform(54,78)),float(rng.uniform(-24,24))),x,.9,0)); continue
    k=[WHT,WHT,PNK,YEL,LIL][rng.integers(5)]
    for j in range(rng.integers(2,6)):
        s=int(rng.choice([26,34,34,44])); items.append((y+rng.uniform(-22,22),fl[(k if rng.random()<.8 else WHT,s)],x+rng.uniform(-46,46),0,0))
items.sort(key=lambda i:i[0])
for f,im,q,sh,_ in items:
    if isinstance(q,tuple): paste(im,q[1],q[2]); continue
    if sh: shadow(q,f-im.height*.05,im.width*sh,max(10,im.width*sh*.2))
    paste(im,q-im.width/2,f-im.height)
# the top: the grand stage on its hill, the trail's last steps under it
g=load('grand'); gx,gy=pos['grand']; g=g.crop((0,0,g.width,g.height)); a=np.asarray(g).copy(); hh=a.shape[0]
h_=np.arange(hh)[:,None]; a[...,3]=np.where((h_>hh*.80)&((a[...,1].astype(int)-a[...,2])<18)&(a[...,0]<205),0,a[...,3]); a[int(hh*.86):,:,3]=np.where((a[int(hh*.86):,:,0]>205),a[int(hh*.86):,:,3],0); g=Image.fromarray(a)
e_=small(EGGS[0],66,0)
shadow(gx+g.width/2,gy+hh*.80,g.width*.92,120,120); paste(g,gx,gy); paste(e_,540-e_.width/2,283-34)
base.convert('RGB').save(S+'map.png')
b=base.convert('RGB'); o=Image.new('RGB',(2200,1200),(255,255,255))
for i in range(5): t=[7680,5760,3840,1920,0][i]; o.paste(b.crop((0,t,1080,t+1920)).resize((432,768),Image.LANCZOS),(440*i,0))
o.crop((0,0,2200,768)).save(S+'map-v.png')
