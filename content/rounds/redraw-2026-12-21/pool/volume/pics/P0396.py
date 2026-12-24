"""P0396: an ice cube made of wood, melting in a blue puddle: the tree rings on its top, the grain running down its sides."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
H_=2.15
line=Mat('EA',share=(.5,.5),line='E')
def pat(P):
    r=np.full(len(P),-1);top=P[:,1]>2*H_-.16
    q=np.hypot(P[:,0]+.1,P[:,2]-.1)*(1+.05*np.sin(3*np.arctan2(P[:,0],P[:,2])));k=(q%.62)<.2
    r[top&k&(q>.1)]=0
    x=np.where(np.abs(P[:,0])>np.abs(P[:,2]),P[:,2],P[:,0]);w=x+.12*np.sin(P[:,1]*1.6+x*2)
    r[~top&((w%.8)<.2)]=0
    return r
wood=Mat('AZC',at=(.45,.74),line='E',pattern=pat,subs=(line,))
water=Mat('NBSW',at=(.3,.62,.9),line='N',gloss=.1)
drop=Mat('BSW',at=(.4,.85),line='N',gloss=.3)
s=Scene(yaw=-38,pitch=27)
s.add(at(box(H_,H_,H_,.45),0,H_+.1,0),wood)
s.add(melt(.6,at(ell(3.3,.3,3.2),.0,.02,.1),at(ell(1.4,.27,1.1),2.4,0,2.2),at(ell(1.2,.27,1.1),-2.5,0,1.7)),water)
def dr(x,z,y,r): return melt(.25,at(ball(r),x,y,z),cap((x,y,z),(x,y+r*2.6,z),r*.6,r*.35))
s.add(dr(-.6,H_,2.2,.42),drop);s.add(dr(H_,.2,1.5,.40),drop)
ART=None
if __name__=='__main__': run('P0396',s,38,38,art=ART)
