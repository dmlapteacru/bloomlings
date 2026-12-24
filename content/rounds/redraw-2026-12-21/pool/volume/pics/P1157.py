"""P1157: a bunch of lavender, five long spikes of small buds, tied with a golden ribbon."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=8)
bud=Mat('VHK',share=(.4,.45,.15),line='E');st=Mat('MG',line='M');gold=Mat('OYC',share=(.3,.6,.1),line='E')
for i,a in enumerate((-34,-17,0,17,34)):
    r=math.radians(a);z=-abs(i-2)*.5;L=(5.6,6.6,7.2,6.6,5.6)[i];d=np.array([math.sin(r),math.cos(r),0]);n=np.array([math.cos(r),-math.sin(r),0])
    s.add(cap((d*-3.2+[0,0,z]),(d*(L-1)+[0,0,z]),.24),st)
    for j in range(6):
        t=L-j*.95+1.2;w=.28+.13*min(j,3)
        for k in(-1,0,1): s.add(at(ell(.5,.62,.5),*(d*t+n*k*w*1.1+[0,0,z+.4*(k==0)]),rz=-a-k*18),bud)
s.add(at(ell(1.1,.75,1.0),0,-.2,.2),gold)
for q in(-1,1): s.add(at(ell(1.7,1.0,.6),q*2.1,.1,.9,rz=q*14),gold);s.add(cap((q*.4,-.6,1.0),(q*1.7,-3.0,1.0),.5,.62),gold)
s.add(at(ball(.75),0,-.1,1.2),gold)
if __name__=='__main__': run('P1157',s,37,38)
