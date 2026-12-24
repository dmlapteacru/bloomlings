"""P0964: a plump pink ball of yarn with two golden needles; its blue thread hangs down as a rope ladder."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
R=2.6;U=lambda a:np.array(a,float)/np.linalg.norm(a)
line=Mat('ER',share=(.3,.7),line='E')
# patches of parallel strands: a pole each; the strands are circles round the pole
POLES=[(U((.25,.9,.55)),.62),(U((-.95,.1,.35)),.55),(U((.3,-.75,.7)),0)]
def pat(P):
    q=P/ln(P)[:,None];r=np.full(len(P),-1);left=np.ones(len(P),bool)
    for ax,lim in POLES:
        c=q@ax;a=np.arccos(np.clip(np.abs(c),0,1));
        zone=left&((np.abs(c)<.62) if lim else True)
        f=(a/ .21)%1
        r[zone&(f<.34)]=0;left&=~zone
    return r
yarn=Mat('RPK',share=(.24,.60,.16),line='E',pattern=pat,subs=(line,))
blue=Mat('NBS',share=(.26,.50,.24),line='N');needle=Mat('OY',share=(.4,.6),line='E')
s=Scene(yaw=-14,pitch=16)
s.add(ball(R),yarn)
def rail(x): return [(x-1.3,2.55,-.6),(x-1.0,2.8,.45),(x-.45,2.25,1.65),(x+.15,1.0,2.5),(x+.75,-.6,2.75),(x+1.4,-2.6,2.7)]
for x in(.2,2.05): s.add(tube(rail(x),.25),blue)
a,b=rail(.2),rail(2.05)
from itertools import pairwise
def on(p,t):
    i=min(int(t),len(p)-2);f=t-i;p=[np.array(q) for q in p];return p[i]*(1-f)+p[i+1]*f
for t in(1.3,2.05,2.75,3.45,4.1,4.75): s.add(cap(on(a,t),on(b,t),.19),blue)
for p,q in(((1.0,.9,-1.2),(-2.9,3.0,-.4)),((-1.6,.9,-1.4),(-.7,3.75,-1.0))):
    s.add(cap(p,q,.2,.2),needle);s.add(at(ball(.4),*q),needle)
# --- painted in cells after the model: strands in three patches, each tone zone with its own strand and line ---
from set01 import P,finish
import numpy as np
p=P(44,44);X,Y=p.X,p.Y
bx,by,br=18.,25.,14.9
def needle(a,b,tip=None):
    """A golden needle through the ball: its knob at b, its point at tip."""
    m=p.line([a,b],3.0);k=p.ell(b[0],b[1],3.3,3.3)
    if tip is not None: m|=p.line([a,tip],2.6)
    p.rim(m|k,'E');p.put(m,'O');n=np.array((b[0]-a[0],b[1]-a[1]))/np.hypot(b[0]-a[0],b[1]-a[1]);s_=1 if n[0]>0 else -1
    p.put(p.line([np.array(a)+(-.75,-.4),np.array(b)+(-.75,-.4)],1.9),'Y',on=m)
    if tip is not None: p.put(p.line([np.array(a)+(-.75,-.4),np.array(tip)+(-.75,-.4)],1.6),'Y',on=m)
    p.put(k,'Y');p.put(k&~p.ell(b[0]-1.2,b[1]-1.2,3.3,3.3),'O');p.lay(int(b[0]-1.5),int(b[1]-1.5),'CC C.')
needle((18,25),(4.5,4.5));needle((18,25),(34.5,4.5),(5.2,39.6))
b=p.ell(bx,by,br,br)
light=p.ell(bx-6.6,by-6.6,6.4,6.0,-40)&b;dark=b&~p.ell(bx-2.8,by-2.7,br+.9,br+.9)
# three patches: the middle one runs round the ball, the strands above and below cross it
f=lambda x,y0:y0-.50*(x-bx)-.018*(x-bx)**2
xs=np.linspace(bx-16,bx+16,40);t1,t2=21.5,33.5
up=Y<f(X,t1);dn=Y>f(X,t2);mid=~up&~dn
L=np.zeros(b.shape,bool)
for y0 in np.arange(t1,t2+.1,4): L|=p.line(list(zip(xs,f(xs,y0))),1.15,smooth=0)&(mid|~mid)
h=np.linspace(0,22,20)
for x0 in np.arange(bx-15.5,bx+18,4.1): L|=p.line(list(zip(x0-.10*h-.0035*(x0-bx)*h*h,f(x0,t1)-h)),1.15,smooth=0)&up
for x0 in np.arange(bx-13,bx+22,4.6): L|=p.line(list(zip(x0+.35*h-.004*(x0-bx)*h*h,f(x0,t2)+h)),1.15,smooth=0)&dn
p.put(b,'P');p.put(b&L,'R');p.put(light,'K');p.put(light&L,'P');p.put(dark,'R');p.put(dark&L,'E')
p.rim(b,'E')
# the ladder: two rails of twisted thread hung over the crown, and five rungs
LP=[(13.4,9.6),(15.4,10.9),(17.6,17),(20.4,25),(23.6,34),(25.6,40)]
RP=[(22.2,9.2),(24.2,10.5),(26.8,17),(29.8,25),(33.2,34),(35.4,40)]
def xat(pts,y): return np.interp(y,[q[1] for q in pts],[q[0] for q in pts])
rungs=[(y,(Y>y)&(Y<y+2)&(X>xat(LP,y))&(X<xat(RP,y))) for y in(12,18,24,30,36)]
rails=[(q,p.line(q,3.0)) for q in(LP,RP)]
allm=rails[0][1]|rails[1][1]
for _,m in rungs: allm=allm|m
for y,m in rungs: p.put(p.shift(m,0,2)&b&~allm,'R');p.put(p.shift(m,0,1)&~allm&b,'E')
p.rim(allm,'N')
for y,m in rungs: p.put(m,'B');p.put(m&(Y<y+1),'S')
for q,m in rails:
    u=X-xat(q,Y);p.put(m,'B');p.put(m&((np.floor(Y+u+.5)%4<1.5))&(u<1.0),'S')
p.g[34,30]='N';p.put(p.ell(28.5,35,3,.6)&(p.g=='E')&(X>27)&(X<30.6),'R')
finish('P0964',s,p,38,40)
