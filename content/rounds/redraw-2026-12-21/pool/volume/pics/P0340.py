"""P0340: a thick yellow pencil that is a flute: a blue lead, a row of finger holes, a silver ring, a pink end, a blue note beside it."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
R=1.0;L0,L1=-1.75,2.05                                  # the body from the wood to the ring
def hexd(P,r):                                          # a hexagon in x,z with a flat facet to the viewer
    a=np.abs(P[:,2]);b=np.abs(P[:,0]);return np.maximum(a,b*.8660254+a*.5)-r
AX=dict(x=.35,y=-.25,rx=-20,rz=-45)
def body(P):
    c=ln(P[:,[0,2]])-(P[:,1]+3.62)*.60; return np.max([hexd(P,R)-.04,c*.857,P[:,1]-L1],0)
loc=local(**AX)
HOLES=[(-1.15,.38),(-.25,.38),(.65,.38)]
def pat(P):
    q=loc(P);r=np.full(len(P),-1);c=ln(q[:,[0,2]])-(q[:,1]+3.62)*.60;w=c>hexd(q,R)-.06
    r[w]=0;r[w&(q[:,1]<-2.72)]=1
    r[(q[:,2]>.5)&(np.abs(q[:,0])<.42)&(np.abs(q[:,1]-1.52)<.26)]=2
    for y,s in HOLES: r[(q[:,2]>.5)&(np.hypot(q[:,0],(q[:,1]-y))<s)]=2
    return r
wood=Mat('ZC',share=(.45,.55),line='E');lead=Mat('NB',share=(.5,.5),line='N');hole=Mat('E',line='E')
yel=Mat('AOYC',share=(.10,.24,.52,.14),line='E',pattern=pat,subs=(wood,lead,hole))
ring=Mat('EXC',share=(.15,.6,.25),line='E');pink=Mat('RPK',share=(.3,.55,.15),line='E')
note=Mat('NB',share=(.35,.65),line='N')
s=Scene(yaw=0,pitch=0)
holes=[at(cyl(q*.95,.3,axis='z'),0,y,R) for y,q in HOLES]
win=at(box(.42,.26,.45),0,1.52,R+.05)
s.add(at(cut(body,win,*holes),**AX),yel)
s.add(at(at(cyl(1.14,.24,.08),0,L1+.2,0),**AX),ring)
beak=cut(join(at(cyl(1.02,.42,.2),0,L1+.72,0),at(turned([(1.0,-.7),(.9,-.2),(.62,.35),(.55,1.05)],.12),0,L1+1.45,0)),at(box(1.5,1.2,.5),0,L1+2.75,.78,rx=-24),at(box(.34,.4,.07),0,L1+2.6,.16))
s.add(at(beak,**AX),pink)
N=dict(x=-1.75,y=1.75,z=-1.6,ry=-14,rz=8)
s.add(at(join(at(ell(.62,.47,.36),-.35,-.95,0,rz=22),cap((.12,-.85,0),(.12,1.15,0),.17),plate([(.0,1.3),(.25,1.3),(.6,.85),(1.05,.5),(1.12,-.05),(.92,-.25),(.8,.1),(.3,.35),(.0,.4)],.2,.06)),**N),note)
# The hand: the pencil lies exactly on the diagonal, so its edges are clean stairs; a runs along it, b across it.
def draw():
    from set04 import stamp,outline
    W=46;g=[['.']*W for _ in range(W)];B0=43;TIP=-31;H=8
    def half(a):                                            # half the width across at a
        if a<TIP: return -1
        if a<16: return min(H,(a-TIP)*.62+1)
        if a<20: return H+1
        if a<24: return H-(a>22)
        if a<30: return H-1-(a-23)*.62
        return 3.3 if a<35 else 2.3 if a<36 else -1
    for y in range(W):
        for x in range(W):
            a=x-y;b=x+y-B0                                     # b: -8 the lit edge, +8 the shaded one
            if abs(b)>half(a): continue
            f=0 if b<-4 else 1 if b<=4 else 2                  # the three facets
            m=(-6.5,0,6.5)[f];h=(2.2,4.6,2.2)[f];paint=-15.5-3.4*(1-((b-m)/h)**2)
            if a<-24-(abs(b)<3): c='N' if b>0 else 'B'
            elif a<paint: c='C' if abs(b+1.5+(a+31)*.16)<1.6 and a<-18 else 'Z'
            elif a<15: c='CYO'[f] if not(11<=a<=13 and abs(b)<=4) else 'O' if b>2 else 'E'
            elif a<=16: c='E' if a==16 else 'CYO'[f]
            elif a<=19: c='C' if b<-3 else 'N' if b>4 else 'X'
            else:
                k=b/half(a);c='R' if k>.38 or a==20 else 'C' if -.75<k<-.38 and 21<a<29 else 'P'
            g[y][x]=c
    outline(g,lambda c:'N' if c in 'NB' else 'E')
    for x,y in((14,25),(18,21),(22,17)): stamp(g,x,y,HOLE)
    stamp(g,1,3,NOTE);stamp(g,6,WY,WOOD)
    return [''.join(r) for r in g]
HOLE="""
.EE.
EEEE
EEEO
.EO.
"""
NOTE="""
.....NNN......
.....NBBNN....
.....NBBBBNN..
.....NBBBBBBN.
.....NBBNBBBBN
.....NBBNNNBBN
.....NBBN..NBN
.....NBBN..NBN
.....NBBN...N.
.NNNNNBBN.....
NBCCBBBBN.....
NBCBBBBBN.....
NBBBBBBNN.....
.NBBBBNN......
..NNNNN.......
"""
WY=27
WOOD="""
..CCCC
.EZCCC
.EZZCC
.EZZZZ
.EZZZZ
ECZZZZZ
.CCZZZZ
..CCZZZ
...CZZZ
"""
ART='\n'.join(draw())
if __name__=='__main__': run('P0340',s,31,31,art=ART)
