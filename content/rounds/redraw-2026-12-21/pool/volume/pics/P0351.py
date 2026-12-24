"""P0351: an old wooden tape recorder whose two reels are blue water wheels turning in a trough of water."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
from set05_tools import over
wood=Mat('EAZ',share=(.26,.58,.16),line='E');lip=Mat('EAZ',share=(.2,.5,.3),line='E');blue=Mat('NB',share=(.3,.7),line='N');hub=Mat('OY',share=(.35,.65),line='E')
water=Mat('BSW',share=(.3,.5,.2),line='N');dark=Mat('E',line='E');key=Mat('AY',share=(.3,.7),line='E');red=Mat('R',line='E');grip=Mat('ERP',share=(.2,.6,.2),line='E');hole=Mat('N',line='N')
s=Scene(yaw=-27,pitch=17)
s.add(at(box(2.65,1.95,.95,.25),0,0,0),wood)
s.add(tube([(-1.3,1.8,0),(-1.2,2.5,0),(0,2.66,0),(1.2,2.5,0),(1.3,1.8,0)],.22),grip)
def reel(X,Y,q0):
    def f(P):
        x=P[:,0]-X;y=P[:,1]-Y;r=np.full(len(P),-1)
        for k in range(3): a=math.radians(q0+k*120);r[(np.hypot(x-.60*math.cos(a),y-.60*math.sin(a))<.24)&(P[:,2]>1.0)]=0
        return r
    return f
for sx in(-1,1):
    X,Y=sx*1.30,.52;turn=22 if sx<0 else 0
    s.add(at(cyl(1.22,.04,.02,axis='z'),X,Y,.95),dark)
    for k in range(8): s.add(at(at(box(.19,.26,.26,.06),0,1.10,0),X,Y,1.12,rz=k*45+turn),blue)
    s.add(at(cyl(.98,.20,.06,axis='z'),X,Y,1.12),Mat('NBS',share=(.14,.66,.20),line='N',pattern=reel(X,Y,90 if sx<0 else 30),subs=(hole,)))
    s.add(at(cyl(.27,.36,.08,axis='z'),X,Y,1.18),hub)
s.add(at(box(2.62,.24,.44,.10),0,-.78,1.15),water)
s.add(at(box(2.78,.15,.55,.08),0,-1.12,1.15),lip)
for i in range(4): s.add(at(box(.36,.22,.28,.08),-1.75+i*.92,-1.56,1.0),red if i==3 else key)
s.add(tube([(2.5,-.70,1.15),(2.95,-.85,1.2),(3.1,-1.4,1.2),(3.12,-2.05,1.2)],.34,.40),water)
s.add(at(ell(1.15,.14,.85),2.9,-2.05,1.35),water)
# the model's outlines (hi) carried into cells and painted by hand
c=C(46,46);g=c.g;X_,Y_=c.X,c.Y
def stamp(x,y,rows):
    for j,r in enumerate(rows.split()):
        for i,q in enumerate(r):
            if q!='.': g[y+j,x+i]=q
T=1/7;Q=lambda x,y:y+T*(x-4);st=lambda x:max(0,(x-5)//7)                  # the front's level lines fall one cell in seven, a key's width
band=lambda x0,x1,y0,y1:c.poly([(x0,Q(x0,y0)),(x1,Q(x1,y0)),(x1,Q(x1,y1)),(x0,Q(x0,y1))])
# --- the case: the front, the lit top, the side in the shade
front=band(4,34,7,29.6);top=c.poly([(4,7),(9,4),(39,8.3),(34,11.3)]);side=c.poly([(34,11.3),(39,8.3),(39,31),(34,34)])
c.rim(front|top|side,'E');c.put(side,'A');c.put(front,'Z');c.put(top,'C')
c.put(side&(X_<35),'E')
# --- the handle
h=c.line([(13.5,7.2),(13.7,4.4),(16,2.3),(25.6,3.4),(28.2,5.2),(28.5,9.4)],2.2);c.rim(h,'E');c.put(h,'R');g[2,16:21]='C'
# --- the trough: water under its foam, and the panel with the keys under it
for x in range(4,34):
    s_=st(x);g[21+s_,x]='W';g[22+s_:25+s_,x]='S';g[25+s_,x]='Z';g[26+s_:(32 if x>4 else 30)+s_,x]='E' if x>4 else 'Z'
for i in range(4): stamp(5+i*7,27+i,".RRRRRR .RRRRRR .AAAAAA" if i==3 else ".YYYYYY .YYYYYY .AAAAAA")
# --- the wheels: a dark well, eight boards past its edge, a ring with four spokes and a brass hub
WHEEL="""
......BBN......
...EEEBBNEEE...
..BBBEBBNEBBN..
.EBBBSSSSSBBNE.
.EBBSEESEEBBNE.
.EESEEESEEENEE.
BBBSEEYYYEENBBN
BBBSSSYYYSSNBBN
NNNSEEYYAEENNNN
.EESEEESEEENEE.
.EBBSEESEENBBE.
.EBBBSBBNNBBNE.
..BNNEBBNENNN..
...EEEBBNEEE...
......NNN......
"""
stamp(2,7,WHEEL);stamp(17,9,WHEEL)
# --- the fall over the trough's end and the pool under it
g[23,13:17]='B';g[24,6:10]='B';g[26,20:24]='B';g[25,27:31]='B'
pool=c.ell(34,36.6,7.2,2.2);c.rim(pool,'N');c.put(pool,'S');c.put(pool&~c.shift(pool,0,-1),'B')
fall=c.poly([(33,25),(36,24.9),(38.2,26.2),(39,28.6),(39,36),(34,36),(34,29),(33,29)]);e=c.grow(fall)&~fall&(Y_<35)&((X_>34)|(Y_<25)|(Y_>29));g[e]='N';c.put(fall,'S');c.put(fall&(X_>38)&(Y_<35),'B')
c.put(fall&(X_>35)&(X_<37)&(Y_>27)&(Y_<34),'W')
if __name__=='__main__': run('P0351',s,40,38,art='\n'.join(over(c.rows(),'34: N30')),edge=.13)
