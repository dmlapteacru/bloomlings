"""P1095: a cream ceramic bell with a blue band, swung a little so that its golden clapper shows, under a big red bow."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-16,pitch=4)
B=dict(x=0,y=0,z=0,rx=-24,rz=12);T=lambda f:at(f,**B);L=local(**B)
prof=[(2.75,-1.75),(2.70,-1.45),(2.05,-.75),(1.72,.1),(1.55,.95),(1.15,1.6),(.35,1.85)]
inn=[(2.35,-1.95),(2.3,-1.5),(1.7,-.75),(1.4,.1),(1.2,.9),(.8,1.3)]
blue=Mat('NB',share=(.36,.64),line='N');inside=Mat('E',line='E')
def pat(P):
    q=L(P);d=np.hypot(q[:,0],q[:,2]);y=q[:,1];r=np.full(len(P),-1)
    # inside the bell
    k=np.interp(y,[p[1] for p in inn],[p[0] for p in inn])
    r[(d<k+.09)&(y<1.4)]=1
    o=r<0
    r[o&(y>-.35)&(y<.55)]=0
    return r
cer=Mat('ZCW',share=(.25,.60,.15),line='E',pattern=pat,subs=(blue,inside))
s.add(T(cut(turned(prof,.12),turned(inn))),cer)
gold=Mat('OY',share=(.35,.65),line='E')
s.add(T(at(ball(.72),0,-1.95,.1)),gold);s.add(T(cap((0,-1.6,0),(0,.5,0),.2)),gold)
red=Mat('ERP',share=(.2,.62,.18),line='E')
def loop(sx):
    return cut(melt(.3,at(ell(1.35,.95,.62),sx*1.45,.35,0,rz=sx*20),at(ell(.5,.4,.4),sx*.5,.05,.1)),at(ell(.62,.36,2),sx*1.75,.48,.55,rz=sx*20))
BT=lambda f:at(f,-.4,2.35,.6,rz=6,rx=-6)
for sx in(-1,1):
    s.add(BT(loop(sx)),red)
    s.add(BT(at(plate([(0,.2),(sx*.7,-.2),(sx*1.75,-1.9),(sx*1.15,-1.75),(sx*.75,-2.2),(-sx*.05,-.5)],.18,.1),0,0,.35,rx=-14)),red)
s.add(BT(at(ell(.55,.55,.5),0,.05,.35)),red)
# --- painted in cells after the model: circles round the bell's own axis, the bow in its own turned axes ---
from set01 import P,finish
import numpy as np
p=P(42,43);X,Y=p.X,p.Y
o=np.array((17.6,11.5));d=np.array((.17,.985));n=np.array((.985,-.17))
a=(X-o[0])*d[0]+(Y-o[1])*d[1];l=(X-o[0])*n[0]+(Y-o[1])*n[1]
wa=lambda q:np.interp(q,[-1,0,2,6,11,15,18.5,22],[0,4.5,7,8.3,9.4,11.2,14,16.2])
AM,RX,RY=22.4,16.2,5.7                                                  # the mouth: where on the axis, its half axes
m=((l/RX)**2+((a-AM)/RY)**2)<=1;hole=((l/(RX-1.9))**2+((a-AM-.3)/(RY-1.6))**2)<=1
body=(a>-.5)&(a<AM)&(np.abs(l)<wa(a))
u=np.clip(l/np.maximum(wa(a),1e-3),-1,1);ac=a+.38*wa(a)*np.sqrt(1-u*u)      # which circle of the bell a cell lies on
bell=body|m
p.put(bell,'C');p.put(body&(u>.56),'Z')
p.put(body&(np.abs(u+.52)<.10)&(ac>9)&(ac<21.5),'W')
band=body&~m&(ac>11.6)&(ac<15.6);p.put(band,'B');p.put(band&(u>.42),'N')
p.put(m,'C');p.put(m&(a<AM)&~hole,'W');p.put(m&~hole&(l>4)&(a>AM-2),'Z')
p.put(p.grow(m)&~m&body,'Z')
p.put(hole,'E');p.put(hole&~p.shift(p.shift(hole,-2,-1),0,-1)&(l>-2),'A')
# the clapper
k=o+d*(AM+2.9);b=p.ell(k[0],k[1],4.45,4.45)
st_=p.line([o+d*(AM-4.5),k],3.0);p.put(st_,'Y',on=hole);p.put(st_&(l>.4),'A',on=hole)
p.put(b,'Y');p.put(b&~p.ell(k[0]-1.4,k[1]-1.5,4.8,4.8),'A');p.lay(int(k[0]-2.4),int(k[1]-2.6),"CC C.")
p.rim(b,'E');p.rim(bell|b,'E');p.lay(19,31,'YYA')
# the bow: two plump loops, a knot, two short tails
K=np.array((17.6,10.6));th=np.radians(-7);R2=np.array(((np.cos(th),-np.sin(th)),(np.sin(th),np.cos(th))))
at2=lambda q:[tuple(K+R2@np.array(z,float)) for z in q]
def part(q,smooth=6): return p.poly(at2(q),smooth=smooth)
for sx in(-1,1):
    tail=part([(sx*-.6,1),(sx*3.6,.6),(sx*8.0,4.6),(sx*12.6,7.6),(sx*9.6,8.7),(sx*9.2,12.2),(sx*4.6,8.0)],smooth=0)
    p.put(p.shift(tail,1,1)&bell&~tail&((p.g=='C')|(p.g=='Z')|(p.g=='W')),'Z');p.put(p.shift(tail,1,1)&bell&~tail&(p.g=='B'),'N')
    p.rim(tail,'E');p.put(tail,'R');p.put(tail&~p.shift(tail,2,1),'P')
for sx in(-1,1):
    lp=part([(0,-1.6),(sx*4,-5.6),(sx*9,-7.6),(sx*13.6,-6.2),(sx*15.4,-1.6),(sx*13.6,3.2),(sx*8.8,4.4),(sx*4,3.0),(0,1.8)])
    hol=part([(sx*5.2,.2),(sx*8.4,-2.2),(sx*11.2,-3.4),(sx*12.2,-2.4),(sx*10.6,-.4),(sx*8.2,.8)])
    p.rim(lp,'E');p.put(lp,'R')
    hi_=part([(sx*3.4,-3.6),(sx*8.6,-6.4),(sx*12.6,-5.4),(sx*11.6,-4.0),(sx*8.4,-4.4),(sx*4.6,-2.2)]);p.put(hi_&lp,'P')
    p.put(hol,'E')
    p.put(p.line(at2([(sx*4.6,1.9),(sx*8.2,2.8)]),1.1),'E',on=lp)
kn=p.ell(K[0],K[1]+.2,3.4,3.3);p.rim(kn,'E');p.put(kn,'R');p.put(p.ell(K[0]-1.0,K[1]-1.1,1.7,1.3),'P')
finish('P1095',s,p,38,38)
