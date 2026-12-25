"""The film's pictures: the nest in two layers, nine eggs whole and cut along a crack, the golden one with its wings and crown, prints, glow, logo."""
import os
ROOT=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..'))
import json
from deco import *
import sprites as sp
O=S+'pack/Assets/decor/'; os.makedirs(O,exist_ok=True)
NINE=EGGS+[('#5D7CEB','stripes','#FFFFFF','#FFB0CC')]
GEO={}
def zig(x0,x1,y,amp,n,seed):
    r=np.random.default_rng(seed); P=[]
    for i in range(n+1): P.append((x0+(x1-x0)*i/n+(0 if i in(0,n) else r.uniform(-.18,.18)*(x1-x0)/n),y+(amp if i%2 else -amp)*r.uniform(.7,1.1)))
    return P
def below(P,w,h):
    xs=np.array([p[0] for p in P]); ys=np.array([p[1] for p in P]); X=np.arange(w); l=np.interp(X,xs,ys); return l
def cut(g,name,seed,frac=.375,n=9,amp=.036,clear=1.0):
    """g: the egg's picture on its own canvas. Writes whole, low (front shell), back (the shell's far side) and cap."""
    a=np.asarray(g).astype(np.float32)/255; h,w=a.shape[:2]; yy,xx=np.mgrid[0:h,0:w].astype(np.float32)
    P=zig(-2,w+2,h*frac,h*amp,n,seed); l=below(P,w,h)[None,:]; edge=h*.017
    al=a[...,3]
    def soft(d): return np.clip(d+.5,0,1)
    low=a.copy(); low[...,3]=al*soft(yy-l); t=np.clip(1-(yy-l)/edge,0,1)*(yy>l-1); t=(t>0.02)*1.0; t=nd.gaussian_filter(t,.8)
    shell=np.array([1,.965,.88]); low[...,:3]=low[...,:3]*(1-t[...,None])+shell*(.80+.2*np.clip(1-xx/w,0,1))[...,None]*t[...,None]
    cap=a.copy(); cap[...,3]=al*soft(l-yy); t=((l-yy)<edge)*1.0; t=nd.gaussian_filter(t,.8); cap[...,:3]=cap[...,:3]*(1-t[...,None])+shell*(.72+.18*np.clip(1-xx/w,0,1))[...,None]*t[...,None]
    # the far side: the same mouth turned round, seen from a little above: its zigzag higher in the middle, warm light on the inside
    Q=zig(-2,w+2,h*(frac-.02),h*amp*.8,n+1,seed+50); m=below(Q,w,h)-h*.035*np.sqrt(np.clip(1-((np.arange(w)-w/2)/(w/2))**2,0,1)); m=m[None,:]
    inside=np.clip((yy-m)/(h*.22),0,1); col=np.array([1,.93,.72])*(1-inside[...,None])+np.array([.93,.60,.20])*inside[...,None]; rim=((yy-m)<edge*.7)[...,None]; col=np.where(rim,shell*.93,col)
    sil=nd.binary_erosion(al>.5,iterations=2); back=np.dstack([col,nd.gaussian_filter((sil&(yy>m)&(yy<h*(frac+.16))).astype(np.float32),.8)])
    for k,v in(('low',low),('cap',cap),('back',back)): Image.fromarray((np.clip(v,0,1)*255).astype(np.uint8),'RGBA').save(O+f'egg-{name}-{k}.png')
    g.save(O+f'egg-{name}.png'); GEO[name]=dict(w=w,h=h,crack=[(round(x,1),round(y,1)) for x,y in P if True])
def with_clasp(e,hh,cs,yc,band):
    g=egg(hh,*e[:3],ink2=e[3],band=band); im=Image.new('RGBA',g.size,0); im.alpha_composite(g); im.alpha_composite(sp.clasp(cs),((g.width-cs)//2,int(hh*yc))); return im
for i,e in enumerate(NINE): cut(with_clasp(e,392,92,.43,'#FFC93A'),str(i+1),20+i)
b=Image.new('RGBA',(563,456),0); b.alpha_composite(sp.nest(520,250,False),(21,196)); b.save(O+'egg-nest-back.png')
f=Image.new('RGBA',(563,456),0); f.alpha_composite(sp.nest(530,220,True),(16,226))
for x,y,a_,w in((6,300,150,120),(20,350,200,120),(440,300,30,120),(424,352,-22,120)): l=sp.leaf(w,a_); f.alpha_composite(l,(max(0,min(563-l.width,x)),max(0,min(456-l.height,y))))
for x,y,s,p in((34,318,92,(255,255,255)),(108,372,64,(255,146,182)),(440,322,88,(255,146,182)),(396,378,62,(255,255,255))): f.alpha_composite(flower(s,p,(255,200,40)),(x,y))
f.save(O+'egg-nest-front.png')
# the golden one, its canvas 923 x 691 as the grand chest's
sp.wl.save(O+'egg-gold-wing.png'); 
g=with_clasp(('#FFC629','flowers','#FFF6C8','#FF7FA8'),520,120,.43,'#FF86AE'); gw,gh=g.size
full=Image.new('RGBA',(max(gw,sp.cr.width),gh+110),0); full.alpha_composite(g,((full.width-gw)//2,110)); full.alpha_composite(sp.cr,((full.width-sp.cr.width)//2,0))
cut(full,'gold',40,frac=(110+520*.375)/(gh+110),amp=.032)
b=Image.new('RGBA',(923,691),0); b.alpha_composite(sp.nest(640,270,False),((923-640)//2,410)); b.save(O+'egg-gold-nest-back.png')
f=Image.new('RGBA',(923,691),0); f.alpha_composite(sp.nest(660,230,True),((923-660)//2,440))
for x,y,a_,w in((120,530,160,150),(700,530,20,150)): f.alpha_composite(sp.leaf(w,a_),(x-20,y-20))
for x,y,s,p in((150,540,112,(255,255,255)),(240,600,78,(255,146,182)),(660,545,108,(255,146,182)),(600,604,76,(255,255,255))): f.alpha_composite(flower(s,p,(255,200,40)),(x,y))
f.save(O+'egg-gold-nest-front.png')
# a hare's print: two long hind feet side by side ahead, two small fore ones behind, pressed into the sand
k=6; q=96*k; im=Image.new('L',(q,q),0); d=ImageDraw.Draw(im)
for x,a_ in((30,-7),(66,7)):
    t=Image.new('L',(q,q),0); td=ImageDraw.Draw(t); td.ellipse([(x-11)*k,16*k,(x+11)*k,60*k],fill=255)
    for j,(u,v) in enumerate(((-8,14),(0,9),(8,14))): td.ellipse([(x+u-5)*k,(v-6)*k,(x+u+5)*k,(v+6)*k],fill=255)
    im=Image.fromarray(np.maximum(np.asarray(im),np.asarray(t.rotate(a_,Image.BICUBIC,center=(x*k,40*k)))))
d=ImageDraw.Draw(im)
for x,y in((40,72),(57,82)): d.ellipse([(x-7)*k,(y-9)*k,(x+7)*k,(y+9)*k],fill=255)
m=np.asarray(im.resize((192,192),Image.LANCZOS)).astype(np.float32)/255; lit=np.clip(np.roll(m,5,0)-m,0,1); out=np.zeros((192,192,4),np.float32); a1=m*.80; a2=lit*.75
grad=np.linspace(1,0,192)[:,None]; c1=np.array([.46,.27,.10]); c2=np.array([1,.95,.78]); A=np.clip(a1+a2*(1-a1),0,1); out[...,:3]=(c1*a1[...,None]+c2*(a2*(1-a1))[...,None])/np.maximum(A,1e-3)[...,None]; out[...,3]=A
Image.fromarray((out*255).astype(np.uint8),'RGBA').save(O+'egg-print.png')
y,x=np.mgrid[0:256,0:256]; r=np.hypot(x-127.5,y-127.5)/127.5; ga=np.clip(1-r,0,1)**1.8; Image.fromarray(np.dstack([np.full((256,256),v,np.uint8) for v in(255,240,170)]+[(ga*255).astype(np.uint8)]),'RGBA').save(O+'egg-glow.png')
n=900; y,x=np.mgrid[0:n,0:n]; r=np.hypot(x-n/2,y-n/2)/(n/2); an=np.arctan2(y-n/2,x-n/2); ray=np.clip(.5+1.5*np.cos(an*12),0,1); ra=ray*np.clip(1-r,0,1)**.9*np.clip(r*5,0,1)*.62; Image.fromarray(np.dstack([np.full((n,n),v,np.uint8) for v in(255,226,120)]+[(ra*255).astype(np.uint8)]),'RGBA').save(O+'egg-rays.png')
for i,(p,c_) in enumerate((((255,255,255),(255,200,40)),((255,146,182),(255,208,64)),((255,219,74),(255,150,30)),((206,160,246),(255,220,90)))): flower(96,p,c_).save(O+f'egg-petal-{i+1}.png')
Image.open(S+'cut/fly.png').save(O+'egg-fly.png'); Image.open(O+'heartweek-balloon.png').save(O+'egg-balloon.png')
# the logo, calmer: the words, an egg at each end, a cream sticker's edge round all of it
k=2; LW,LH=1200*k,348*k; lg=Image.new('RGBA',(LW,LH),0)
import PIL.ImageFont as IF
ft=IF.truetype(sp.F,214*k); 
def word(t,x,top,bot):
    m=Image.new('L',(LW,LH),0); ImageDraw.Draw(m).text((x,38*k),t,font=ft,fill=255); a=np.asarray(m); ds=nd.distance_transform_edt(a<128); o=np.zeros((LH,LW,4),np.uint8); o2=ds<18*k; o[np.roll(o2,15*k,0)|np.roll(o2,8*k,0)|o2]=(84,40,12,255); o1=ds<10*k; o[np.roll(o1,5*k,0)|o1]=(150,84,24,255)
    ys=np.where(a.any(1))[0]; tt=np.clip((np.arange(LH)-ys[0])/(ys[-1]-ys[0]),0,1)[:,None,None]; col=np.broadcast_to(np.array(top)*(1-tt)+np.array(bot)*tt,(LH,LW,3)); s_=a>127; o[s_,:3]=col[s_]; o[s_,3]=255
    return Image.fromarray(o,'RGBA').filter(ImageFilter.GaussianBlur(.8))
w1,w2=ft.getlength('Egg'),ft.getlength('Trail'); gap=50*k; x0=(LW-w1-w2-gap)/2
for x,e,t in((84,0,-14),(1116,1,14)): g=egg(196*k,*EGGS[e][:3],ink2=EGGS[e][3],tilt=t); lg.alpha_composite(g,(int(x*k-g.width/2),84*k))
lg.alpha_composite(word('Egg',x0,(255,255,250),(255,226,180))); lg.alpha_composite(word('Trail',x0+w1+gap,(255,240,96),(255,168,28)))
for x,y,s_,p in((28,236,84,(255,255,255)),(1088,236,84,(255,255,255)),(112,262,56,(255,146,182)),(1032,262,56,(255,146,182))): lg.alpha_composite(flower(s_*k,p,(255,200,40)),(x*k,y*k))
a=np.asarray(lg); ds=nd.distance_transform_edt(a[...,3]<128); e_=np.clip(9*k-ds+.5,0,1); st=np.zeros((LH,LW,4),np.uint8); st[...,:3]=(255,250,232); st[...,3]=(e_*255).astype(np.uint8); st=Image.fromarray(st,'RGBA'); st.alpha_composite(lg); st.resize((1200,348),Image.LANCZOS).save(O+'egg-logo.png')
# the prints' places: along the trail, the way from each landing to the next, clear of the landings themselves
way=eval([l for l in open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'map.py')) if l.startswith('way=')][0][4:])
A=np.array(way,float); A=np.vstack([2*A[0]-A[1],A,2*A[-1]-A[-2]]); T=[]
for i in range(1,len(A)-2):
    for u in np.linspace(0,1,40,endpoint=False):
        a,b_,c_,d_=A[i-1:i+3]; T.append(.5*((2*b_)+(-a+c_)*u+(2*a-5*b_+4*c_-d_)*u*u+(-a+3*b_-3*c_+d_)*u**3))
T.append(A[-2]); T=np.array(T); L=np.concatenate([[0],np.cumsum(np.hypot(*np.diff(T,axis=0).T))])
STOPS=[(511.5,507),(278,1373.5),(733,2238.5),(652,3198.5),(286,4183.5),(731,5198.5),(360,6123.5),(751,7053.5),(310,8128.5),(540,9157.5)]
at=[L[int(np.argmin(np.hypot(T[:,0]-x,T[:,1]-y)))] for x,y in STOPS]; prints=[]
OVER=np.abs(np.asarray(Image.open(S+'map.png').convert('RGB')).astype(int)-np.asarray(Image.open(S+'ground.png').convert('RGB')).astype(int)).max(2)>14
for k in range(10):
    lo=at[k-1] if k else 0; hi=at[k]; seg=[]; n=int((hi-lo)/62)
    for j in range(1,n):
        q=lo+(hi-lo)*j/n; x=np.interp(q,L,T[:,0]); y=np.interp(q,L,T[:,1]); x2=np.interp(q+14,L,T[:,0]); y2=np.interp(q+14,L,T[:,1])
        if any(abs(x-a)<205 and -172<y-b_<78 for a,b_ in STOPS[:9]) or y>8960: continue
        # none on what stands over the trail (a tree's crown, the arch): the hare ran under it; the two footbridges take them
        yy_=int(H-y); xx_=int(x); over_=OVER[max(0,yy_-24):yy_+24,max(0,xx_-28):xx_+28].mean()
        if over_>.12 and not(3440<y<3710 or 7320<y<7590): continue
        seg.append([round(float(x),1),round(float(y),1),round(math.degrees(math.atan2(x2-x,y2-y)),1)])
    prints.append(seg)
print([len(s_) for s_ in prints])
json.dump(dict(eggs=GEO,prints=prints),open(S+'geo.json','w'))
m_=Image.open(S+'map.png')
for i in range(4): m_.crop((0,2400*i,1080,2400*(i+1))).save(O+f'egg-map-{i+1}.jpg',quality=93)
v=Image.new('RGB',(2000,1300),(150,205,60)); x=10
for i in(1,4,9):
    for j,kk in enumerate(('','-back','-low','-cap')): q=Image.open(O+f'egg-{i}{kk}.png'); q=q.resize((q.width//2,q.height//2)); v.paste(q,(x,10),q); x+=q.width+8
x=10
for kk in('','-back','-low','-cap'): q=Image.open(O+f'egg-gold{kk}.png'); q=q.resize((q.width//2,q.height//2)); v.paste(q,(x,230),q); x+=q.width+8
for nme in('egg-gold-wing','egg-print','egg-fly','egg-petal-2','egg-nest-front'): q=Image.open(O+nme+'.png'); v.paste(q,(x,230),q); x+=q.width+8
q=Image.open(O+'egg-logo.png'); v.paste(q,(10,700),q); q=Image.open(O+'egg-rays.png').resize((420,420)); v.paste(q,(1300,760),q); v.save(S+'film-art.png')
