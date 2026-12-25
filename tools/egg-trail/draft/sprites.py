import os
ROOT=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..'))
import numpy as np, math, os
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageEnhance
from deco import *
OUT=S+'pack/Assets/decor/'; os.makedirs(OUT,exist_ok=True)
rng=np.random.default_rng(3)
def nest(w,h,front):
    k=2; im=Image.new('RGBA',(w*k,h*k),0); d=ImageDraw.Draw(im)
    cx=w/2; ry=h*(.17 if front else .30); y0=h*(.06 if front else .34); foot=h*.93
    top=lambda x:y0+ry*math.sqrt(max(0,1-((x-cx)/(w*.47))**2)); low=lambda x:y0+(foot-y0)*max(0,1-abs((x-cx)/(w*.47))**2.6)**.62
    if front:
        X=np.linspace(w*.035,w*.965,90); d.polygon([(x*k,top(x)*k) for x in X]+[(x*k,low(x)*k) for x in X[::-1]],fill=(140,86,32,255))
    else: d.ellipse([w*.05*k,h*.05*k,w*.95*k,h*.66*k],fill=(104,60,20,255))
    L=[]
    for _ in range(760 if front else 190):
        if front:
            x=cx+w*.46*math.sin(rng.uniform(-1,1)*math.pi/2); u=rng.random(); a,b=top(x),low(x); y=a+(b-a)*u; sl=(1-u)*-ry/(w*.47)*((x-cx)/(w*.47))/max(.25,math.sqrt(max(0.02,1-((x-cx)/(w*.47))**2)))-u*1.1*((x-cx)/(w*.47))**3
            L.append((u,x,y,math.atan(sl)+rng.uniform(-.38,.38)))
        else:
            a=rng.uniform(math.pi,2*math.pi); q=rng.uniform(.84,1.03); L.append((0,cx+math.cos(a)*w*.45*q,y0+math.sin(a)*ry*q,math.atan2(math.cos(a)*ry,-math.sin(a)*w*.45)+rng.uniform(-.3,.3)))
    rng.shuffle(L)
    for u,x,y,t in L:
        l=rng.uniform(30,70); f=np.array([(243,200,104),(230,178,80),(208,150,58),(252,222,138),(188,126,44)][rng.integers(5)])*(1.03-.30*u); f=tuple(int(min(255,v)) for v in f)
        dx,dy=math.cos(t)*l/2,math.sin(t)*l/2; b=rng.uniform(-6,6); P=[((x-dx)*k,(y-dy)*k),(x*k,(y+b)*k),((x+dx)*k,(y+dy)*k)]
        d.line([(p[0],p[1]+3*k) for p in P],fill=(104,60,20,150),width=int(5.5*k),joint='curve'); d.line(P,fill=f+(255,),width=int(4.6*k),joint='curve')
    return im.resize((w,h),Image.LANCZOS)
def leaf(w,ang,g=(96,178,38)):
    k=3; q=w*k; im=Image.new('RGBA',(q,q),0); d=ImageDraw.Draw(im); P=[]
    for t in np.linspace(0,1,30): P.append((q*(.06+.88*t),q*(.5-.23*math.sin(math.pi*t**.8))))
    for t in np.linspace(1,0,30): P.append((q*(.06+.88*t),q*(.5+.23*math.sin(math.pi*t**.8))))
    d.polygon(P,fill=tuple(int(v*.72) for v in g)+(255,)); d.polygon([(x,q*.5+(y-q*.5)*.8-q*.012) for x,y in P],fill=g+(255,)); d.polygon([(x,q*.5+(y-q*.5)*.8) for x,y in P[:30]]+[(q*.94,q*.5),(q*.06,q*.5)],fill=tuple(min(255,int(v*1.2)+12) for v in g)+(255,)); d.line([(q*.08,q*.5),(q*.9,q*.5)],fill=(66,132,24,255),width=int(q*.018))
    return im.resize((w,w),Image.LANCZOS).rotate(ang,Image.BICUBIC,expand=True)
def clasp(sz):
    k=3; q=sz*k; im=Image.new('RGBA',(q,q),0); d=ImageDraw.Draw(im)
    for r_,f in((.5,(168,104,10)),(.47,(255,206,56)),(.40,(224,150,24)),(.36,(255,226,110)),(.32,(196,116,16)),(.29,(255,96,150))): d.ellipse([q*(.5-r_),q*(.5-r_),q*(.5+r_),q*(.5+r_)],fill=f+(255,))
    fl=flower(int(q*.46),(255,255,255),(255,200,40)); im.alpha_composite(fl,(int(q*.27),int(q*.29))); d=ImageDraw.Draw(im); d.ellipse([q*.26,q*.22,q*.40,q*.31],fill=(255,255,255,150))
    return im.resize((sz,sz),Image.LANCZOS)
def nested(e,W_=563,H_=456):
    im=Image.new('RGBA',(W_,H_),0); b=nest(520,250,False); im.alpha_composite(b,(21,196))
    g=egg(392,*e[:3],ink2=e[3],band='#FFC93A'); im.alpha_composite(g,((W_-g.width)//2,8)); cl=clasp(92); im.alpha_composite(cl,((W_-92)//2,8+int(392*.415)))
    f=nest(530,220,True); im.alpha_composite(f,(16,226))
    for x,y,a,w in((6,300,150,120),(20,350,200,120),(440,300,30,120),(424,352,-22,120)): l=leaf(w,a); im.alpha_composite(l,(max(0,min(W_-l.width,x)),max(0,min(H_-l.height,y))))
    for x,y,s,p in((34,318,92,(255,255,255)),(108,372,64,(255,146,182)),(440,322,88,(255,146,182)),(396,378,62,(255,255,255))): fw=flower(s,p,(255,200,40)); im.alpha_composite(fw,(x,y))
    return im
nested(EGGS[0]).save(OUT+'heartweek-chest.png')
for i,e in enumerate(EGGS): nested(e).save(S+f'cut/nest{i}.png')
# the grand one: a golden egg with the grand chest's wings and crown
gc=Image.open(D+'heartweek-grand-chest.png').convert('RGBA'); a=np.asarray(gc); hh,ww=a.shape[:2]
im=Image.new('RGBA',(ww,hh),0)
wl=gc.crop((0,0,int(ww*.30),hh)); A=np.asarray(wl).copy(); r_,g_,b_=[A[...,i].astype(int) for i in range(3)]; A[...,3]=np.where((g_<r_*.62)&(b_>g_*.8),0,A[...,3]); wl=Image.fromarray(A).crop((0,0,int(ww*.235),int(hh*.80)))
wr=wl.transpose(Image.FLIP_LEFT_RIGHT)
im.alpha_composite(wl,(128,52)); im.alpha_composite(wr,(ww-wl.width-128,52))
b=nest(640,270,False); im.alpha_composite(b,((ww-640)//2,410))
G=egg(520,'#FFC629','flowers','#FFF6C8','#FF7FA8',band='#FF86AE'); im.alpha_composite(G,((ww-G.width)//2,110)); cl=clasp(120); im.alpha_composite(cl,((ww-120)//2,110+int(520*.42)))
cr=gc.crop((int(ww*.33),0,int(ww*.67),int(hh*.245))); im.alpha_composite(cr,((ww-cr.width)//2,0))
f=nest(660,230,True); im.alpha_composite(f,((ww-660)//2,440))
for x,y,a_,w in((120,530,160,150),(700,530,20,150)): l=leaf(w,a_); im.alpha_composite(l,(x-20,y-20))
for x,y,s,p in((150,540,112,(255,255,255)),(240,600,78,(255,146,182)),(660,545,108,(255,146,182)),(600,604,76,(255,255,255))): im.alpha_composite(flower(s,p,(255,200,40)),(x,y))
im.save(OUT+'heartweek-grand-chest.png')
# the balloon: its envelope an egg
bl=Image.open(D+'heartweek-balloon.png').convert('RGBA'); w,h=bl.size; g=egg(int(h*.72),*EGGS[6][:3],ink2=EGGS[6][3]); g=g.transpose(Image.ROTATE_180).transpose(Image.FLIP_LEFT_RIGHT); g=egg(int(h*.74),*EGGS[6][:3],ink2=EGGS[6][3])
im=Image.new('RGBA',(w,h),0); bk=bl.crop((0,int(h*.68),w,h)); im.alpha_composite(bk,(0,int(h*.68))); im.alpha_composite(g,((w-g.width)//2,0)); im.save(OUT+'heartweek-balloon.png')
for i in range(1,6): Image.new('RGBA',(8,8),0).save(OUT+f'heartweek-cloud-{i}.png')
bf=Image.open(E+'easter-egg_trail_parade-background.jpg').convert('RGB').crop((498,228,672,392)); q=np.asarray(bf).astype(float)/255; r,g_,b=q[...,0],q[...,1],q[...,2]
fg=(b<r+.06)|((r<.42)&(b<.62)&(g_<.42)); fg=nd.binary_opening(fg); lab,n=nd.label(fg); sz=nd.sum(fg,lab,range(1,n+1)); fg=lab==(1+int(np.argmax(sz))); fg=nd.binary_fill_holes(nd.binary_closing(fg,iterations=2)); al=nd.gaussian_filter(nd.binary_erosion(fg).astype(float),.7)
Image.fromarray((np.dstack([q,al])*255).astype(np.uint8),'RGBA').save(S+'cut/fly.png')
fl=Image.open(S+'cut/fly.png'); o=Image.new('RGBA',(492,640),0); o.alpha_composite(fl.resize((300,int(300*fl.height/fl.width)),Image.LANCZOS),(96,180)); o.save(OUT+'heartweek-hearts.png')
# the logo
F=ROOT+'/client/Assets/Bloomlings/UI/Fonts/Resources/LilitaOne-Regular.ttf'
k=2; LW,LH=1200*k,348*k; lg=Image.new('RGBA',(LW,LH),0); ft=ImageFont.truetype(F,178*k)
plank=Image.new('RGBA',(LW,LH),0); d=ImageDraw.Draw(plank)
for x,h_,e,t in((250,200,0,-16),(150,150,6,-26),(600,214,2,0),(950,200,3,16),(1050,150,4,26)):
    g=egg(h_*k,*EGGS[e][:3],ink2=EGGS[e][3],tilt=t); lg.alpha_composite(g,(int(x*k-g.width/2),int(8*k)))
for x,y,a_,w in((40,170,170,150),(70,220,200,140),(1010,170,10,150),(990,220,-20,140)): l=leaf(w*k,a_); lg.alpha_composite(l,(max(0,min(LW-l.width,int(x*k))),max(0,min(LH-l.height,int(y*k)))))
def word(t,x,top,bot):
    m=Image.new('L',(LW,LH),0); dm=ImageDraw.Draw(m); dm.text((x,104*k),t,font=ft,fill=255); a=np.asarray(m)
    def ring(px): return nd.distance_transform_edt(a<128)<px
    out=np.zeros((LH,LW,4),np.uint8)
    o2=ring(17*k); o3=np.roll(o2,14*k,0)|np.roll(o2,7*k,0)|o2
    out[o3]=(84,40,12,255); o1=ring(10*k); out[np.roll(o1,5*k,0)|o1]=(150,84,24,255)
    yy_=np.linspace(0,1,LH)[:,None]; tt=np.clip((yy_-.42)/.42,0,1)[...,None]; col=(np.array(top)*(1-tt)+np.array(bot)*tt); col=np.broadcast_to(col,(LH,LW,3)); s_=a>127; out[s_,:3]=col[s_].astype(np.uint8); out[s_,3]=255
    hi=(a>127)&(np.roll(a,-9*k,0)>127)&~((np.roll(a,9*k,0)>127)&(np.roll(a,5*k,1)>127)); out[hi,:3]=np.clip(out[hi,:3].astype(int)+46,0,255)
    return Image.fromarray(out,'RGBA').filter(ImageFilter.GaussianBlur(.8))
w1=ft.getlength('Egg'); w2=ft.getlength('Trail'); gap=46*k; x0=(LW-w1-w2-gap)/2
lg.alpha_composite(word('Egg',x0,(255,255,250),(255,226,180))); lg.alpha_composite(word('Trail',x0+w1+gap,(255,240,96),(255,168,28)))
for x,y,s_,p in((96,226,96,(255,255,255)),(1010,226,96,(255,255,255)),(176,282,60,(255,146,182)),(964,286,58,(255,146,182))): lg.alpha_composite(flower(s_*k,p,(255,200,40)),(x*k,y*k))
lg.resize((1200,348),Image.LANCZOS).save(OUT+'heartweek-logo.png')
v=Image.new('RGB',(1900,760),(150,205,60)); x=10
for n,s_ in(('heartweek-chest',.8),('heartweek-grand-chest',.7),('heartweek-balloon',.6),('heartweek-hearts',.5)): i=Image.open(OUT+n+'.png'); i=i.resize((int(i.width*s_),int(i.height*s_))); v.paste(i,(x,10),i); x+=i.width+10
i=Image.open(OUT+'heartweek-logo.png'); v.paste(i,(10,420),i); v.save(S+'sprites.png')
