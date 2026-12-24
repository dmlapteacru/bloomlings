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
# The hand: the pencil lies exactly on the diagonal, so its edges are clean stairs; a = x-y runs along it (the point first), b across it (- the lit side).
def draw():
    from set04 import stamp,outline
    W=48;g=[['.']*W for _ in range(W)];B0=46;TIP=-36;H=8;RING=13;PINK=18
    def edge(a):                                            # the lit and the shaded edge at a
        if a<TIP: return 1,-1
        if a<-16: h=1.4+(H-1.4)*(a-TIP)/21.;return -h,h
        if a<PINK+5: return -H,H                              # the body; the recorder's head, then its beak cut away from below
        if a<=37: t=(a-PINK-5)/(32.-PINK);return -H+2.2*t*t-(a==37)*-1,-.5+(H+.5)*(1-t)**3.4-(a==37)
        return 1,-1
    for y in range(W):
        for x in range(W):
            a=x-y;b=x+y-B0;l,r=edge(a)
            if not l<=b<=r: continue
            f=0 if b<-5 else 1 if b<=4 else 2                  # the three facets
            m=(-6.5,-.5,6.5)[f];h=(2.4,5.,2.6)[f];paint=-14.6-4.8*(1-min(1,((b-m)/h)**2))   # the paint ends in a scallop on each facet
            if a<-29: c='N' if b>.5 else 'B'
            elif a<paint: k=b/r;c='C' if k<-.35 and a<paint-2.5 else 'E' if k>.84 and a<paint-3 else 'Z'
            elif a<RING: c='CYO'[f]
            elif a<PINK: c='C' if b<-5 else 'E' if b>6 else 'X'
            else:
                k=(2*b-l-r)/(r-l);c='R' if k>.40 or a==PINK else 'C' if -.72<k<-.25 and PINK+2<=a<=PINK+13 else 'P'
                if a in(34,35) and l+1<=b<=r-.6: c='E'
            g[y][x]=c
    for a0 in(-13,-5,3): hole(g,a0,B0)
    for y in range(W):
        for x in range(W):
            a=x-y;b=x+y-B0
            if RING-4<=a<=RING-2 and -4<=b<=3: g[y][x]='E'
    outline(g,lambda c:'N' if c in 'NB' else 'E')
    stamp(g,1,3,NOTE);stamp(g,32,1,BEAK)
    return [''.join(r) for r in g]
HOLE="""
.EE..
EEEE.
EEEEC
.EECC
..CC.
"""
def hole(g,a,B0):
    from set04 import stamp
    x=(a+B0-1)//2;y=(B0-1-a)//2
    stamp(g,x-1,y-1,HOLE)
BEAK="""
.....EE_____
....EPPE____
...EPEPPE___
..EPPEEPPE__
.EPCCPEERE__
EPCCPPPRE___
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
ART='\n'.join(draw())
if __name__=='__main__': run('P0340',s,31,31,art=ART)
