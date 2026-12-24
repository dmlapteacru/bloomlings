"""P0967: a big blue comb standing on its teeth like a bridge; a golden path with two bushes runs along its broad back."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-19,pitch=27)
arch=lambda x:.55-.036*np.asarray(x)**2*1.0
# back
def back(P):
    x=P[:,0];Q=np.stack([x,P[:,1]-arch(x),P[:,2]],-1);return box(4.1,.85,1.25,.42)(Q)*.9
comb=Mat('NBS',share=(.24,.60,.16),line='N')
teeth=[]
for i in range(6):
    x=-2.75+1.1*i;teeth.append(cap((x,-.3,0),(x,-3.6,0),.36,.26))
for x in(-3.72,3.72): teeth.append(cap((x,-.3,0),(x*1.01,-3.55,0),.46,.36))
s.add(join(back,*teeth),comb)
def wave(x): return .32*np.sin(x*1.35+.6)
def top(P):
    x=P[:,0];y=arch(x)+.85;Q=np.stack([x,P[:,1]-y,P[:,2]],-1);return box(3.85,.16,1.08,.14)(Q)*.9
def path(P): return np.where(np.abs(P[:,2]-wave(P[:,0]))<.48,0,-1)
s.add(top,Mat('MG',share=(.3,.7),line='M',pattern=path,subs=[Mat('OY',share=(.25,.75),line='A')]))
bush=Mat('MGL',share=(.30,.50,.20),line='M')
def b(x,z,k): 
    y=arch(x)+.95;return melt(.12,*[at(ball(r*k),x+u*k,y+v*k,z+w*k) for u,v,w,r in((0,.62,0,.78),(-.68,.35,.1,.52),(.68,.38,.05,.55),(.1,.35,.45,.5))])
s.add(b(-2.35,-.45,1.15),bush);s.add(b(1.9,-.45,1.0),bush)
from set03 import *
def draw():
    c=C(46,46);X,Y=c.X-2,c.Y
    top=lambda x:17.3+.0048*np.maximum(x-9,0)**2                                   # the front edge of the back
    W0=36.;H0=6.6;DX,DY=4.4,-8.                                                    # its length, its height, the way back into the picture
    low=lambda x:top(x)+H0
    L=13.
    # the teeth: two broad ones at the ends, five between them, each a glossy rod
    for x0,pat in [(0,'NBSSBN')]+[(8+5*i,'BSN') for i in range(5)]+[(33,'BSSBN')]:
        n=len(pat);m0=x0+n/2
        if n==3: pass
        for j,q in enumerate(pat):
            x=x0+j;b=int(low(m0)+L-(0 if n<5 else -.6));e=b-(1 if j in(0,n-1) else 0)
            for y in range(int(low(x+.5))-1,e+1): c.g[y,x+2]=q
            c.g[e if j in(0,n-1) else b,x+2]='N'
    # the right end of the back, in the shade
    R=W0+2;side=c.poly([(R-1.5,top(W0)),(R+DX-.4,top(W0)+DY+1.5),(R+DX-.4,low(W0)+DY+3.),(R-1.5,low(W0)+.2)]);part(c,side,'N','N')
    # the long front of the back
    f=(X>=0)&(X<=W0)&(Y>top(X))&(Y<=low(X));f&=~((X<1.6)&(Y>low(X)-1.6+X));f&=~((X>W0-1.6)&(Y>low(X)-1.6+(W0-X)))
    part(c,f,'B','N');c.put(f&(Y<=top(X)+2.5)&(X>1),'S');c.put(f&(X>2)&(X<9)&(Y>top(X)+1.5)&(Y<=top(X)+2.5),'W');c.put(f&(Y>low(X)-.9),'N')
    # the lawn on the top and the path along it
    lawn=np.zeros(X.shape,bool);K=np.zeros(X.shape)
    for k in np.linspace(0,1,40):
        m=(X-DX*k>=.4)&(X-DX*k<=W0-.4)&(np.abs(Y-(top(X-DX*k)+DY*k))<=.55);K[m&~lawn]=k;lawn|=m
    part(c,lawn,'G','M')
    wind=.40+.13*np.sin((X-DX*K)*.33+.6);path=lawn&(np.abs(K-wind)<.23);c.put(path,'Y');c.put(path&~sh(path,0,-1),'O')
    c.put(lawn&(K>.93),'M')
    # two bushes
    def bush(x,y,k,fl):
        ps=[(-4.6,-2.9,3.3),(4.6,-2.6,3.),(0,-5.6,4.5)]
        m=c.ell(x,y-2.4*k,5.*k,2.9*k)
        for a,b,r in ps: m|=c.ell(x+a*k,y+b*k,r*k,r*k*.95)
        c.put(sh(m,2,1)&lawn&~path,'M');c.put(sh(m,2,1)&path,'O')
        part(c,m,'G','M')
        for a,b,r in ps:
            d=c.ell(x+a*k,y+b*k,r*k,r*k*.95);c.put(d,'G',m);c.put(d&~c.ell(x+(a-.9)*k,y+(b-1.)*k,r*k,r*k*.95),'M',m);c.put(c.ell(x+(a-.28*r)*k,y+(b-.36*r)*k,r*k*.5,r*k*.42),'L',m)
        c.put(m&~sh(m,0,-1),'M')
        for a,b in fl: stamp(c,int(x+a),int(y+b),('.P.','PYP','.P.'))
    bush(15.,11.8,.98,[(0,-5),(-6,-4)]);bush(31.6,13.2,.9,[(-2,-5),(3,-4)])
    return c
# the painted cells, retouched by hand
ART="""
............MMMM..........................
...........MGGGGM.........................
..........MLLLGGGM...........MMMM.........
.........MGLLLLGGMM.........MGGGGM........
........MGGLLLLGGGM........MLLLGGGM.......
.......MLLGGLLGPGMGMM.....MLLLLGGGM.......
......MLLPGGGGPYPMLGGM..MMMGLLLGGGMM......
.....MGLPYPGGGGPMMLLGMMMGLGGGPGGGMMGM.....
....MMGGGPGGMMMMMGGGGMMMLLLGPYPGGMPGGM....
....MGGGGGGGGGGGGGGMMMMMGLLGGPGGMPYPGM....
...MYYYMMGGGGGGGMMMMMMMMMGGGGGMMMGPGGMMMM.
...MYYYYYMMMMMMMMMMMMYYYMMMGGGGGGGGGMMGGMM
..MYOOOYYYYYYYYYYYYYYYYYYYMMMMMMMMMMMGGGGM
..MOGGGOOYYYYYYYYYYYYYYYYYYYYMMMMMGGGGGGM.
.MGGGGGGGOOYYYYOOOOOOYYYYYYYYYYYYYYYYYYGMN
.MGGGGGGGGGOOOOGGGGGGOOOOOYYYYYYYYYYYYYMNN
MGGGGGGGGGGGGGGGGGGGGGGGGGOOOYYYYYYYYYOMNN
MMMMMMMMMMMMMMMGGGGGGGGGGGGGGOOOYYYYYOMNNN
NBSWWWWWWSSSSSSMMMMMMMGGGGGGGGGGOOOOOGMNNN
NBBSSSSSSBBBBBBSSSSSSSMMMMMMMGGGGGGGGMNNNN
NBBBBBBBBBBBBBBBBBBBBBSSSSSSSMMMMGGGGMNNNN
NBBBBBBBBBBBBBBBBBBBBBBBBBBBBSSSSMMMMNNNNN
.NBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBSSSSNNNN.
.NNNNNNNNNNNNNNNNNNNBBBBBBBBBBBBBBBBBNNN..
.NBSSBN..BSN..BSN..NNNNNNNNBBBBBBBBBBNN...
.NBSSBN..BSN..BSN..BSN..BSNNNNNNNBBBBNN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN.NNNNBN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN..BSSBN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN..BSSBN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN..BSSBN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN..BSSBN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN..BSSBN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN..BSSBN...
.NBSSBN..BSN..BSN..BSN..BSN..BSN..BSSBN...
.NBSSBN..BBN..BSN..BSN..BSN..BSN..BSSBN...
.NBBBBN...N...BBN..BBN..BSN..BSN..BSSBN...
..NNNN.........N....N...BBN..BBN..BSSBN...
.........................N....N...BSSBN...
..................................BBBBN...
...................................NNN....
"""
if __name__=='__main__': run('P0967',s,40,36,art=ART)
