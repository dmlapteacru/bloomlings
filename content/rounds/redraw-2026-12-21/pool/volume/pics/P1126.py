"""P1126: a plump green quad bike, its nose to the left, fat tyres with golden hubs, golden mudguards, a blue seat."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
s=Scene(yaw=-38,pitch=17)
grn=Mat('MGL',share=(.26,.54,.20),line='M');gold=Mat('OYC',share=(.34,.54,.12),line='O',up=-.12);tyre=Mat('DX',share=(.80,.20),line='D');hub=Mat('MGL',share=(.3,.5,.2),line='M')
blue=Mat('NB',share=(.4,.6),line='N');dark=Mat('D',line='D');lamp=Mat('C',line='O')
WR,WW=1.62,.86
def wheel(x,z,rs=1.):
    r=WR*rs
    def tread(P):
        Q=P-np.array([x,r,z]);a=np.degrees(np.arctan2(Q[:,1],Q[:,2]));k=np.full(len(P),-1);return k
    s.add(at(cyl(r,WW,.42,'x'),x,r,z),tyre)
    sx=1 if x>0 else -1
    s.add(at(cyl(r*.55,.16,.08,'x'),x+sx*(WW),r,z),hub)
    s.add(at(cyl(r*.2,.14,.06,'x'),x+sx*(WW+.16),r,z),dark)
ZF,ZR=2.15,-2.0
for z,q in((ZF,1.),(ZR,1.)):
    for x in(-2.05,2.05): wheel(x,z,q)
# mudguards: a piece of a shell over each wheel
def guard(x,z,w=1.10):
    f=at(cut(cyl(2.36,w,.25,'x'),cyl(1.92,3,0,'x')),x,WR,z)
    return lambda P:np.maximum(f(P),WR+1.05-P[:,1])
for z in(ZF,ZR):
    for x in(-1.95,1.95): s.add(guard(x,z),gold)
# the body: a plump nose with two lamps, the waist, the tail
nose=melt(.6,at(box(1.35,1.15,1.5,.7),0,3.35,2.2,rx=10),at(box(1.0,.85,2.2,.5),0,2.8,-.2),at(box(1.1,.7,1.0,.5),0,3.5,-2.4))
s.add(nose,grn)
for x in(-.74,.74): s.add(at(cyl(.60,.2,.15,'z'),x,3.45,3.68,rx=6),lamp)
s.add(at(box(.95,.26,.2,.15),0,2.45,3.65),dark)
s.add(at(box(1.35,.30,.30,.25),0,1.4,3.6),dark)
s.add(melt(.4,at(ell(1.1,.6,1.4),0,4.3,-1.5),at(ell(1.05,.75,.6),0,4.8,-2.6)),blue)
s.add(cap((0,4.1,1.6),(0,5.6,.9),.42),dark)
s.add(cap((-1.7,5.8,.7),(1.7,5.8,.7),.36),dark)
for x in(-1,1): s.add(cap((x*1.35,5.8,.7),(x*2.3,5.8,.5),.52),Mat('MGL',line='D'))
# ---------------------------------------------------------------- the cells: the model's own construction, laid out part by part from the far to the near
W,H_=44,42;g=C(W,H_);X,Y=g.X,g.Y;K=4.25;M=s.cam();OX,OY=20.6,28.2
def pr(x,y,z): p=M@np.array([x,y,z],float);return OX+p[0]*K,OY-(p[1]-1.6)*K
def disc(x,y,z,r,n=40): return g.poly([pr(x,y+r*math.cos(a),z+r*math.sin(a)) for a in np.linspace(0,2*np.pi,n,endpoint=False)])
def sweep(x0,x1,y,z,r,e=.28,n=24):
    m=np.zeros(X.shape,bool)
    for q in np.linspace(0,1,n): x=x0+(x1-x0)*q;d=min(abs(x-x0),abs(x-x1));m|=disc(x,y,z,r-e*(1-min(1,d/e))**2)
    return m
def part(m,c,line='D'): g.rim(m,line);g.put(m,c);return m
def quad(*q): return g.poly([pr(*p) for p in q])
def tyre_(x0,x1,z,r=1.66,side=True):
    m=part(sweep(x0,x1,r,z,r),'D')
    for k,a in enumerate(np.arange(-34,170,34)):                          # the lugs, two staggered rows across the tread
        for j,(u,v) in enumerate(((.07,.45),(.57,.95))):
            b=a+(17 if j else 0);c0,c1=(math.radians(b+w) for w in(-11.5,11.5));xa,xb=x0+(x1-x0)*u,x0+(x1-x0)*v
            f=lambda x,c:(x,r+(r+.02)*math.sin(c),z+(r+.02)*math.cos(c))
            if b<100: g.put(quad(f(xa,c0),f(xb,c0),f(xb,c1),f(xa,c1))&m,'X')
    if side:
        sd=disc(x1,r,z,r-.22);g.put(sd,'D')
        hb=disc(x1+.12,r,z,.98);g.put(hb,'O');h2=disc(x1+.2,r+.10,z+.12,.80);g.put(h2,'Y');g.put(disc(x1+.2,r+.34,z+.40,.30),'C');g.put(disc(x1+.25,r,z,.30),'D')
    return m
def guard_(x0,x1,z,r=1.66,a0=42,a1=150,R0=1.98,R1=2.40):
    """A mudguard: the outside of an arched band, its near edge as thick as the metal."""
    A=np.radians(np.linspace(a0,a1,26));f=lambda x,a,R:(x,r+R*math.sin(a),z+R*math.cos(a))
    m=np.zeros(X.shape,bool)
    for a,b in zip(A,A[1:]): m|=quad(f(x0,a,R1),f(x1,a,R1),f(x1,b,R1),f(x0,b,R1))
    e=np.zeros(X.shape,bool)
    for a,b in zip(A,A[1:]): e|=quad(f(x1,a,R0),f(x1,a,R1),f(x1,b,R1),f(x1,b,R0))
    return m,e
def hull(ps): 
    p=sorted(set((round(a,3),round(b,3)) for a,b in ps));L=[];U=[]
    for q in p:
        while len(L)>1 and (L[-1][0]-L[-2][0])*(q[1]-L[-2][1])-(L[-1][1]-L[-2][1])*(q[0]-L[-2][0])<=0: L.pop()
        L.append(q)
    for q in reversed(p):
        while len(U)>1 and (U[-1][0]-U[-2][0])*(q[1]-U[-2][1])-(U[-1][1]-U[-2][1])*(q[0]-U[-2][0])<=0: U.pop()
        U.append(q)
    return g.poly(L[:-1]+U[:-1])
def boxh(x,y,z,a,b,c): return hull([pr(x+i*a,y+j*b,z+k*c) for i in(-1,1) for j in(-1,1) for k in(-1,1)])
def egg(x,y,z,a,b,c): 
    A=M@np.diag([a,b,c]);S=A@A.T;S=S[:2,:2]*K*K;Q=np.linalg.inv(S);p=pr(x,y,z);u=X-p[0];v=-(Y-p[1]);return Q[0,0]*u*u+2*Q[0,1]*u*v+Q[1,1]*v*v<=1
XN=(1.15,2.9)
# far wheels, the dark belly between the wheels
tyre_(-2.9,-1.2,ZR,side=False)
tyre_(-2.9,-1.15,ZF,side=False)
part(boxh(0,1.75,.1,1.1,.5,2.2),'D')
# far mudguard
m,e=guard_(-2.95,-1.2,ZF);part(m,'Y')
# the tail and the seat
b=part(egg(0,3.4,-2.2,1.35,1.0,1.6)|boxh(0,3.0,-.6,1.1,.7,1.6),'G');g.put(b&(X>pr(1.0,3,-1)[0]),'M')
st=part(egg(0,4.6,-1.1,1.25,.72,1.7)|egg(0,5.3,-2.6,1.25,.95,.65),'N')
g.put(egg(-.15,4.85,-.9,1.1,.50,1.5)&st,'B');g.put(egg(-.2,5.55,-2.6,1.0,.70,.5)&st,'B')
# near rear wheel and its guard
tyre_(*XN,ZR)
m,e=guard_(*XN,ZR);part(m|e,'Y');g.put(e,'O')
# the nose
ns=part(egg(0,3.75,1.9,1.75,1.35,2.0)|boxh(0,3.3,1.6,1.25,.9,1.6),'G')
g.put(egg(-.25,4.55,1.6,1.15,.62,1.5)&ns,'L');g.put(ns&(Y>pr(0,2.65,3.6)[1]),'M')
ch=part(boxh(-.1,2.55,3.1,1.0,.75,.55),'G');g.put(ch&(Y>pr(0,2.35,3.6)[1]),'M');g.put(C.grow(ns)&ch,'G')
part(boxh(-.1,1.5,3.7,1.5,.17,.1),'X')
for x in(-1.0,.62): m=part(g.poly([pr(x+.70*math.sin(a),3.55+.70*math.cos(a),3.8) for a in np.linspace(0,2*np.pi,30,endpoint=False)]),'C')
# near front wheel and its guard
tyre_(*XN,ZF)
m,e=guard_(*XN,ZF);part(m|e,'Y');g.put(e,'O')
# the handlebars
part(g.line([pr(0,4.7,1.9),pr(0,6.1,1.5)],2.0),'D')
part(g.line([pr(-1.5,6.2,1.5),pr(1.4,6.2,1.5)],1.5),'X')
for q in(-1,1): m=part(g.line([pr(q*1.35,6.2,1.5),pr(q*2.0,6.2,1.3)],3.4),'G');g.put(m&~C.shift(m,0,1),'L');g.put(m&~C.shift(m,0,-1),'M')
# ---------------------------------------------------------------- the cells above gone over by hand
ART="""
 0 ........DDDD..............................
 1 .......DLLLLDD.............DDDDD..........
 2 .......DGGGGLLD...........DBBBBBDD........
 3 .......DMGGGGGDDDDDDDDDD.DBBBBBBNND.......
 4 ........DMMGGMDXXXXXDLLLLDBBBBBBNND.......
 5 .........DDMMDXXXXXXDGGGLLDBBBBNNND.......
 6 ...........DDDDDDXDDDGGGGGDBBBBNNND.......
 7 ..............DXXDDDDMMGGMDBBBNNNND.......
 8 ............DDDXDDDBBBDMMDBBBBNNND........
 9 ..........DDLLDXDDBBBBBDDBBBBNNNDGDD......
10 .....DDDDDLLLLDXDDNBBBBBBBBNNNNDGGMDDDD...
11 ...DDYYYDGLLLLDDDLDNNNNNNNNNDDYCCCCYYYYDD.
12 ..DYYYYDGGLLLLLLLLLLGGDDDDDDYCCCYYYYYOOOOD
13 .DYYYYDDDDGGLLLLLLGGGGGGGDDYYYYYYYYOOODDOD
14 .DYYYDCCCDDGGGGGGGDDDDDGGDYYYYYYYYOODDDDDD
15 .DYYDCCCCCDGDDDDGDCCCYYDDDDYYYYYYOODDDDDDD
16 .DYYDCCCCCDDCCCCDCCYYYYYYOOODDYYYODDDDDDD.
17 ..DDDCCCCCDCCCCCDYYYYYYYOOOOODDYOODDMMMDD.
18 .DXXDCCCCYDCCCCCDYYYYYYOODDDOODDODDMLGGMDD
19 .DXXDDCYYDDCCCCCDYYYYYYODDDDDOODDDDMLGGGMD
20 .DDDXXDDDGDCCCCYDDYYYYOODDDDDDDXXDDGLDDGMD
21 .DXXXXDGGGGDCYYDDDDYYYODDDDDDDDXXDMGGDDGMD
22 .DXXDDDGGGGGDDDGDXXDDDDDDMGGMDDDDDMGGDDGMD
23 .DDDXXDMMGGGGGGGDXXDXXDDMLGGGMDXXDMGGGGMD.
24 .DXXXXDMMMMMMMMMDDDDXXDDMLGGGMDXXDDMGGGMD.
25 .DXXDDDDDDDDDDDDDXXDDDDMGLDDGGMDDDDDMMMDD.
26 .DDDXXDXXXXXXXXXDXXXDXXMGGDDGGMDXXDDDDDD..
27 ..DXXXDDDDDDDDDDDDDDDXXMGGDDGGMDXXDDDDDD..
28 ..DXXDXXDDDDD..DDXXDDDDMGGGGGMDDDDDDDDD...
29 ...DDDXXDDDD...DDXXXDXXDMGGGGMDDDDDDD.....
30 ....DDDDDDD.....DDDDDXXDDMMMMDD...........
31 .................DXXDDDDDDDDDD............
32 ..................DDDDDDDDDDD.............
33 ....................DDDDDDD...............
"""
if __name__=='__main__': run('P1126',s,40,38,art=ART)
