"""P0351: an old wooden tape recorder whose two reels are blue water wheels turning in a trough of water."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
from set05_tools import over
wood=Mat('EAZ',share=(.26,.58,.16),line='E');lip=Mat('EAZ',share=(.2,.5,.3),line='E');blue=Mat('NB',share=(.3,.7),line='N');hub=Mat('OY',share=(.35,.65),line='E')
water=Mat('BSW',share=(.3,.5,.2),line='N');spray=Mat('S',line='N');key=Mat('ZC',share=(.3,.7),line='E');red=Mat('R',line='E');grip=Mat('ER',share=(.3,.7),line='E');hole=Mat('N',line='N')
s=Scene(yaw=-24,pitch=16)
s.add(at(box(2.55,1.85,.85,.28),0,0,0),wood)
s.add(tube([(-1.5,1.7,0),(-1.35,2.45,0),(0,2.62,0),(1.35,2.45,0),(1.5,1.7,0)],.17),grip)
def reel(X,Y,q0):
    def f(P):
        x=P[:,0]-X;y=P[:,1]-Y;r=np.hypot(x,y);a=(np.degrees(np.arctan2(y,x))-q0)%120;d=np.minimum(a,120-a)*np.pi/180*r
        return np.where((r>.30)&(r<.64)&(d>.13)&(P[:,2]>1.0),0,-1)
    return f
for sx in(-1,1):
    X,Y=sx*1.27,.62;turn=10 if sx<0 else 32
    s.add(at(cyl(1.14,.10,.04,axis='z'),X,Y,.90),spray)
    for k in range(8): s.add(at(at(box(.15,.30,.30,.05),0,1.02,0),X,Y,1.06,rz=k*45+turn),blue)
    s.add(at(cyl(.86,.22,.06,axis='z'),X,Y,1.08),Mat('NBS',share=(.14,.66,.20),line='N',pattern=reel(X,Y,90 if sx<0 else 50),subs=(hole,)))
    s.add(at(cyl(.25,.34,.08,axis='z'),X,Y,1.14),hub)
s.add(at(box(2.40,.26,.40,.10),0,-.62,1.05),water)
s.add(at(box(2.55,.14,.50,.08),0,-.98,1.05),lip)
for i in range(5): s.add(at(box(.27,.24,.20,.08),-1.5+i*.75,-1.42,.95),red if i==4 else key)
s.add(tube([(2.35,-.55,1.1),(2.75,-.75,1.15),(2.85,-1.4,1.15),(2.9,-1.95,1.15)],.27,.34),water)
s.add(at(ell(1.25,.14,.85),2.6,-1.98,1.25),water)
# the model's outlines (hi) carried into cells and painted by hand
c=C(46,46);g=c.g
def stamp(x,y,rows):
    for j,r in enumerate(rows.split()):
        for i,q in enumerate(r):
            if q!='.': g[y+j,x+i]=q
T=.1;Q=lambda x,y:y+T*(x-3)                                              # the front's level lines fall a little to the right
band=lambda x0,x1,y0,y1:c.poly([(x0,Q(x0,y0)),(x1,Q(x1,y0)),(x1,Q(x1,y1)),(x0,Q(x0,y1))])
# --- the case: the front, the lit top, the side in the shade
front=band(3,34,9,33);top=c.poly([(3,9),(6.6,6.4),(35.6,9.3),(34,12.1)]);side=c.poly([(34,12.1),(35.6,9.3),(37,10.4),(37,34.2),(34,36.1)])
c.rim(front|top|side,'E');c.put(front,'A');c.put(top,'Z');c.put(side,'E')
g[11:19,3]='Z';g[15:32,35]='A'
# --- the handle
h=c.line([(11,8.4),(11.2,4.0),(14,2.2),(25,3.2),(28,4.9),(28.3,10)],2.3);c.rim(h,'E');c.put(h,'R');c.put(h&~c.shift(h,0,1)&(c.X<26)&(c.X>11),'P')
# --- the wheels: water behind, eight boards on a ring with four spokes, a brass hub
WHEEL="""
....SBBNS....
..SSSBBNSSS..
.SBBSBBNSBNS.
.SBBBBBBBBNS.
SSBNNNBNNNBSS
BBBNNYYYNNBBB
BBBBBYYYBBBBB
NNBNNYYYNNBNN
SSBNNNBNNNBSS
.SBBBBBBBBNS.
.SBNSBBNSBNS.
..SSSBBNSSS..
....SBBNS....
"""
for X,Y in((5,10),(20,12)):
    d=c.ell(X+6.5,Y+6.5,6.95,6.95);c.rim(d,'E');c.put(d,'S');stamp(X,Y,WHEEL)
# --- the trough: water under a crest of foam, its wooden lip, the keys
WAVE=[0,-1,-1,-1,-1,0,1,1]                                               # crests eight cells apart
for x in range(3,34):
    y=int(round(Q(x,22)))+WAVE[(x+2)%8];y1=int(Q(x+.5,26))
    g[y:y1,x]='S';g[y,x]='W';g[y1-1,x]='B';g[y1,x]='Z';g[y1+1,x]='E'
for i in range(5): s.add(at(box(.27,.24,.20,.08),-1.5+i*.75,-1.42,.95),red if i==4 else key)
s.add(tube([(2.35,-.55,1.1),(2.75,-.75,1.15),(2.85,-1.4,1.15),(2.9,-1.95,1.15)],.27,.34),water)
s.add(at(ell(1.25,.14,.85),2.6,-1.98,1.25),water)
# the model's outlines (hi) carried into cells and painted by hand
c=C(46,46);g=c.g
def stamp(x,y,rows):
    for j,r in enumerate(rows.split()):
        for i,q in enumerate(r):
            if q!='.': g[y+j,x+i]=q
T=.1;Q=lambda x,y:y+T*(x-3)                                              # the front's level lines fall a little to the right
band=lambda x0,x1,y0,y1:c.poly([(x0,Q(x0,y0)),(x1,Q(x1,y0)),(x1,Q(x1,y1)),(x0,Q(x0,y1))])
# --- the case: the front, the lit top, the side in the shade
front=band(3,34,9,33);top=c.poly([(3,9),(6.6,6.4),(35.6,9.3),(34,12.1)]);side=c.poly([(34,12.1),(35.6,9.3),(37,10.4),(37,34.2),(34,36.1)])
c.rim(front|top|side,'E');c.put(front,'A');c.put(top,'Z');c.put(side,'E')
g[11:19,3]='Z';g[15:32,35]='A'
# --- the handle
h=c.line([(11,8.4),(11.2,4.0),(14,2.2),(25,3.2),(28,4.9),(28.3,10)],2.3);c.rim(h,'E');c.put(h,'R');c.put(h&~c.shift(h,0,1)&(c.X<26)&(c.X>11),'P')
# --- the wheels: water behind, eight boards on a ring with four spokes, a brass hub
WHEEL="""
....SBBNS....
..SSSBBNSSS..
.SBBSBBNSBNS.
.SBBBBBBBBNS.
SSBNNNBNNNBSS
BBBNNYYYNNBBB
BBBBBYYYBBBBB
NNBNNYYYNNBNN
SSBNNNBNNNBSS
.SBBBBBBBBNS.
.SBNSBBNSBNS.
..SSSBBNSSS..
....SBBNS....
"""
for X,Y in((5,10),(20,12)):
    d=c.ell(X+6.5,Y+6.5,6.95,6.95);c.rim(d,'E');c.put(d,'S');stamp(X,Y,WHEEL)
# --- the trough: water under a crest of foam, its wooden lip, the keys
WAVE=[0,-1,-1,-1,-1,0,1,1]                                               # crests eight cells apart
for x in range(2,35):
    y=int(round(Q(x,22)))+WAVE[(x+2)%8];y1=int(Q(x+.5,26))
    g[y:y1,x]='S';g[y,x]='W';g[y1-1,x]='B'
c.put(band(2,35,26,27),'Z');c.put(band(2,35,27,28),'E')
for i in range(5):
    x=4+i*5;y=int(Q(x+2,29));stamp(x,y,"RRRR RRRR RRRR EEEE" if i==4 else "WWWZ WWWZ ZZZZ EEEE")
# --- the fall over the trough's end and the pool under it
pool=c.ell(30,38.0,8.4,2.1);c.rim(pool,'N');c.put(pool,'S');c.put(pool&~c.shift(pool,0,-1),'B')
FALL="""
WWWWW...
SSSSWWN.
SSSSSWSN
SSWSSSSBN
NSWSSSSBN
NSWSSBSBN
NSWSSBSBN
NSWWSBSBN
NSSWSBSBN
NSSWSBSBN
NSSWSSSBN
NBSWSSSBN
NBSWSSWBN
NBSWWSWBN
.WWSWWWWN
WWWWWWWWW
SWWSWWWWS
"""
stamp(28,23,FALL)
# --- the hand: the crest runs on, no gap between the water and its lip
HAND="""
21: E0
22: E0
23: E0 W10-11
24: E0 S10-11 
23: W21-25
25: S6-10
26: E0 B6-10 S16-20
27: B16-20
20: B6
22: B21 B25
39: W29
40: N22-34
"""
if __name__=='__main__': run('P0351',s,40,38,art='\n'.join(over(c.rows(),HAND)),edge=.13)
