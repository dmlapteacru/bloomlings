# The draft of the Easter map (1080 x 9600, Heart Week's landings), painted from noise and the owner's own pictures.
import os
ROOT=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..'))
import numpy as np, math, os
from PIL import Image, ImageDraw, ImageFilter
from scipy import ndimage as nd
S=os.environ['EGG_OUT'].rstrip('/')+'/'
E=ROOT+'/content/events/easter/scenes/'
D=ROOT+'/client/Assets/Bloomlings/Art/Decor/Resources/Decor/'
W,H=1080,9600
rng=np.random.default_rng(7)
def noise(h,w,cell,seed):
    r=np.random.default_rng(seed); g=r.random((h//cell+3,w//cell+3)).astype(np.float32)
    return nd.zoom(g,cell,order=3)[:h,:w]
yy,xx=np.mgrid[0:H,0:W].astype(np.float32)
c=lambda s:np.array([int(s[i:i+2],16) for i in (1,3,5)],np.float32)
def mix(a,b,t): return a+(b-a)*t[...,None]
# ---- the hills, from the far ones at the top down to the near ones
SKY=620
img=np.zeros((H,W,3),np.float32)
t=np.clip(yy/SKY,0,1); img[:]=mix(np.broadcast_to(c('#58BDF5'),img.shape),np.broadcast_to(c('#FFF3C9'),img.shape),t**1.3)
crests=[(560,38,900,.4,'#8FD08A','#6DBB62')]
y=700; k=0
while y<H+300:
    crests.append((y,26+14*rng.random(),620+500*rng.random(),rng.random()*6.28,None,None)); y+=430+120*rng.random(); k+=1
for i,(y0,a,wl,ph,top,bot) in enumerate(crests):
    cr=y0+a*np.sin(xx/wl*6.283+ph)+a*.4*np.sin(xx/wl*13.1+ph*2.1)
    d=yy-cr
    m=np.clip(d/2.2,0,1)
    hue=i%3
    topc=c(top) if top else c(['#C6EB5C','#BCE650','#CDEB66'][hue]); botc=c(bot) if bot else c(['#74BE2B','#6BB52A','#7CC132'][hue])
    g=np.clip(d/520,0,1)**.62
    col=mix(np.broadcast_to(topc,img.shape),np.broadcast_to(botc,img.shape),g)
    img=mix(img,col,m)
grass=yy>SKY-40
n1=noise(H,W,90,1)-.5; n2=noise(H,W,26,2)-.5; n3=noise(H,W,7,3)-.5
f=(1+.13*n1+.07*n2+.05*n3)[...,None]; img=np.where(grass[...,None],img*f,img)
base=Image.fromarray(np.clip(img,0,255).astype(np.uint8)).convert('RGBA')
arr=np.asarray(base.convert('RGB')).astype(np.float32)
# ---- blades of grass
SS=2
def blades(im,pts,lo,hi,seed,light=.5):
    dr=ImageDraw.Draw(im,'RGBA'); r=np.random.default_rng(seed)
    for (x,y) in pts:
        n=r.integers(3,6); s=r.uniform(lo,hi); a=arr[int(min(H-1,max(0,y))),int(min(W-1,max(0,x)))]
        up=r.random()<light; q=np.clip(a*(1.16 if up else .82)+(10 if up else -4),0,255)
        for j in range(n):
            o=(j-(n-1)/2)*s*.34; lean=o*.9+r.uniform(-.15,.15)*s; h=s*r.uniform(.75,1.15)
            dr.polygon([(x+o-s*.12,y),(x+o+s*.12,y),(x+o+lean,y-h)],fill=(int(q[0]),int(q[1]),int(q[2]),215))
N=5200; px=rng.uniform(0,W,N); py=rng.uniform(SKY+60,H,N); o=np.argsort(py)
blades(base,[(px[i],py[i]) for i in o],9,19,5)
# ---- the streams (under the trail)
def spline(P,n=60):
    P=np.array(P,float); P=np.vstack([2*P[0]-P[1],P,2*P[-1]-P[-2]]); out=[]
    for i in range(1,len(P)-2):
        for u in np.linspace(0,1,n,endpoint=False):
            a,b,cc,d=P[i-1:i+3]
            out.append(.5*((2*b)+(-a+cc)*u+(2*a-5*b+4*cc-d)*u*u+(-a+3*b-3*cc+d)*u**3))
    out.append(P[-2]); return np.array(out)
def ribbon_dist(P):
    m=Image.new('L',(W,H),255); dr=ImageDraw.Draw(m); dr.line([tuple(p) for p in P],fill=0,width=1)
    return nd.distance_transform_edt(np.asarray(m)>0).astype(np.float32)
def over(col,al):
    global base
    A=np.dstack([np.clip(col,0,255),np.clip(al,0,1)*255]).astype(np.uint8); base.alpha_composite(Image.fromarray(A,'RGBA'))
Y=lambda up:H-up
streams=[[(-60,Y(3560)),(260,Y(3640)),(560,Y(3740)),(840,Y(3660)),(1140,Y(3770))],[(-60,Y(7560)),(280,Y(7650)),(600,Y(7560)),(860,Y(7660)),(1140,Y(7600))]]
for q,st in enumerate(streams):
    d=ribbon_dist(spline(st))+8*(noise(H,W,40,20+q)-.5)
    over(np.broadcast_to(c('#5B8F2A'),img.shape),np.clip((78-d)/5,0,1)*.55)
    over(np.broadcast_to(c('#F2DDA2'),img.shape),np.clip((70-d)/3,0,1))
    wv=.5+.5*np.sin(xx/26+yy/9+6*noise(H,W,60,30+q)); wat=mix(np.broadcast_to(c('#37B5EE'),img.shape),np.broadcast_to(c('#8FE4FF'),img.shape),np.clip(.25+.35*wv*(wv>.72)+.5*np.clip(1-d/60,0,1)*.4,0,1))
    over(wat,np.clip((58-d)/3,0,1))
    over(np.broadcast_to(c('#FFFFFF'),img.shape),np.clip(1-np.abs(d-55)/3,0,1)*.75)
# ---- the trail
Cx=[(511.5,507),(278,1373.5),(733,2238.5),(652,3198.5),(286,4183.5),(731,5198.5),(360,6123.5),(751,7053.5),(310,8128.5),(540,9157.5)]
way=[(470,-120),(500,180),(511,470),(690,690),(860,880),(700,1060),(400,1180),(278,1340),(190,1560),(330,1760),(640,1900),(800,2060),(733,2210),(560,2420),(300,2560),(210,2760),(400,2960),(640,3060),(652,3170),(640,3370),(594,3540),(588,3700),(590,3860),(530,3990),(390,4060),(286,4150),(200,4380),(330,4600),(640,4720),(850,4880),(850,5060),(731,5170),(560,5400),(290,5560),(170,5740),(240,5960),(360,6095),(560,6260),(820,6420),(900,6640),(830,6880),(751,7025),(590,7230),(592,7420),(590,7580),(588,7740),(470,7850),(270,7920),(220,8020),(310,8100),(520,8260),(800,8400),(840,8600),(680,8790),(545,8900),(540,9010)]
P=spline([(x,Y(u)) for x,u in way],24); dist=ribbon_dist(P); wob=10*(noise(H,W,22,41)-.5)+5*(noise(H,W,9,42)-.5)
R=80; d=dist+wob
over(np.broadcast_to(c('#4C8A1C'),img.shape),np.clip((R+13-dist-6*(noise(H,W,14,44)-.5))/7,0,1)*.5)
over(np.broadcast_to(c('#C98F4A'),img.shape),np.clip((R+2-d)/2.5,0,1))
sand=mix(np.broadcast_to(c('#F1C987'),img.shape),np.broadcast_to(c('#FBE3AE'),img.shape),np.clip(1-dist/R,0,1)**.8)*(1+.10*(noise(H,W,34,45)-.5)+.09*(noise(H,W,8,46)-.5)+.05*(noise(H,W,4,47)-.5))[...,None]
over(sand,np.clip((R-6-d)/2.5,0,1))
def ell(dr,x,y,w,h,f): dr.ellipse([x-w/2,y-h/2,x+w/2,y+h/2],fill=f)
lay=Image.new('RGBA',(W*SS,3),0)
def stones(n,seed):
    r=np.random.default_rng(seed); dr=ImageDraw.Draw(base,'RGBA'); used=[]
    for i in range(n):
        j=r.integers(3,len(P)-3); t_=P[j+1]-P[j-1]; t_/=np.hypot(*t_)+1e-6; o=r.uniform(-52,52); x,y=P[j][0]-t_[1]*o,P[j][1]+t_[0]*o
        w=r.uniform(38,74); h=w*.42
        if any(abs(x-a)<62 and abs(y-b)<44 for a,b in used): continue
        used.append((x,y)); ell(dr,x,y+4,w+5,h+5,(150,108,62,150)); ell(dr,x,y,w,h,(176,160,150,255)); ell(dr,x-1,y-2,w-6,h-6,(201,188,178,255)); ell(dr,x-w*.1,y-h*.16,w*.5,h*.4,(219,208,198,200))
stones(230,8)
# grass over the trail's edges
r=np.random.default_rng(9); pts=[]
for j in range(1,len(P)-1):
    t_=P[j+1]-P[j-1]; t_/=np.hypot(*t_)+1e-6
    for s in (-1,1):
        for _ in range(2):
            o=s*(R+r.uniform(-9,12)); pts.append((P[j][0]-t_[1]*o+r.uniform(-5,5),P[j][1]+t_[0]*o+r.uniform(-5,8)))
pts.sort(key=lambda p:p[1]); blades(base,pts,11,20,10,.55)
np.save(S+'dist.npy',dist)
base.save(S+'ground.png'); base.convert('RGB').resize((270,2400)).save(S+'ground-s.png')
z=Image.open(S+'ground-s.png'); o=Image.new('RGB',(1110,1200)); [o.paste(z.crop((0,600*i,270,600*(i+1))),(280*i,0)) for i in range(4)]; o=Image.new('RGB',(1640,1000))
big=base.convert('RGB'); o.paste(big.crop((0,H-1900,1080,H)).resize((540,950)),(0,0)); o.paste(big.crop((0,H-4600,1080,H-2700)).resize((540,950)),(550,0)); o.paste(big.crop((0,0,1080,1900)).resize((540,950)),(1100,0)); o.save(S+'ground-v.png')
