"""P1140: a golden pattypan squash from a little above: a flying saucer with a scalloped rim, a low dome and a bowl under it, one big leaf at the left."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set18_ed import *
n=10;Q=2*math.pi/n
lob=[at(ell(1.0,.66,1.12),3.35*math.sin(i*Q),-.15,3.35*math.cos(i*Q),ry=math.degrees(i*Q)) for i in range(n)]
rid=[cap((.9*math.sin(i*Q),1.0,.9*math.cos(i*Q)),(3.0*math.sin(i*Q),.12,3.0*math.cos(i*Q)),.45,.62) for i in range(n)]
body=melt(.34,*lob,*rid,at(ell(3.3,1.6,3.3),0,-.7,0),at(ell(2.5,1.25,2.5),0,.3,0))
s=Scene(yaw=0,pitch=30)
def pat(P): return np.where(ln(P[:,[0,2]])<1.15+.12*np.cos(n*np.arctan2(P[:,0],P[:,2])),0,-1)
s.add(body,Mat('AOYC',share=(.10,.28,.48,.14),line='E',pattern=pat,subs=(Mat('AO',share=(.3,.7),line='E'),)))
s.add(melt(.25,at(cone(.72,.45,.3,.1),0,1.65,0),cap((0,1.7,0),(.5,2.7,-.1),.42,.5)),Mat('EAZ',share=(.3,.5,.2),line='E'))
P0=frame((-.5,1.75,-.3),(-1,.22,.12),(-.12,.62,.8))
_=leaf([(0,-.1),(1.1,.35),(1.75,1.4),(1.8,2.6),(1.2,3.9),(0,5.2)],20)
def lp(P): return np.where(np.abs(P0(P)[:,0])<.15,0,-1)
s.add(lambda P:_(P0(P)),Mat('MG',share=(.3,.7),line='M',pattern=lp,subs=(Mat('L',line='M'),)))
if __name__=='__main__': run('P1140',s,31,31)
