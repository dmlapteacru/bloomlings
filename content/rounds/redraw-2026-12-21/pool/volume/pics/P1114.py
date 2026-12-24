"""P1114: half a papaya, its cut turned to the viewer: green to orange skin, orange flesh, a hollow full of shiny dark seeds, one leaf."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from set07 import smooth
RZ,RY,RX=-34,-34,-20                                                # the neck to the upper right, the cut to the left and up
prof=smooth([(.05,-3.5),(1.05,-3.3),(1.95,-2.4),(2.3,-1.1),(2.05,.35),(1.5,1.65),(1.05,2.6),(.6,3.15),(.05,3.3)])
hollow=smooth([(.05,-2.45),(.72,-2.2),(1.2,-1.5),(1.28,-.6),(1.02,.35),(.55,1.3),(.05,1.75)])
B=turned(prof);Ho=turned(hollow)
def pat(P):
    r=np.full(len(P),-1);top=P[:,2]>-.03;d=B(np.stack([P[:,0],P[:,1],np.zeros(len(P))],-1))
    r[top&(d>-.30)]=0;r[top&(d<=-.30)]=1
    h=Ho(np.stack([P[:,0],P[:,1],np.zeros(len(P))],-1));r[top&(h<.26)]=2;r[Ho(P)<.06]=3
    return r
G_=local(0,0,0,rx=RX,ry=RY,rz=RZ)
border=Mat('C',line='A');flesh=Mat('O',line='A');inner=Mat('P',line='A');well=Mat('EA',share=(.5,.5),line='E')
skin=Mat('AOY',share=(.35,.50,.15),line='A',pattern=lambda P:pat(G_(P)),subs=(border,flesh,inner,well))
seed=Mat('JX',share=(.88,.12),line='J');leaf=Mat('MGL',share=(.35,.5,.15),line='M');stem=Mat('MG',line='M')
s=Scene(yaw=0,pitch=8)
def on(f,**k): return at(at(f,**k),0,0,0,rx=RX,ry=RY,rz=RZ)
def deep(f,q=1.4): return lambda P:f(P/np.array([1,1,q]))/q
s.add(on(cut(both(deep(turned(prof)),at(box(9,9,9),0,0,-9)),at(turned(hollow),0,0,0))),skin)
for x,y in((0,.85),(-.45,.05),(.5,.05),(-.8,-.9),(.05,-.85),(.85,-.85),(-.4,-1.75),(.45,-1.75)): s.add(on(ball(.41),x=x,y=y,z=-.22),seed)
s.add(on(cap((0,3.1,-.5),(.1,3.9,-.5),.24,.2)),stem)
s.add(at(plate([(0,0),(-.7,.85),(-1.8,1.15),(-3.0,.75),(-3.9,-.1),(-2.8,-.6),(-1.6,-.75),(-.6,-.55)],.2,.18),1.55,3.35,-.5,rx=-20,ry=10,rz=10),leaf)
ART=None
if __name__=='__main__': run('P1114',s,33,34,art=ART)
