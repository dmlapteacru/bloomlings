"""P1159: a big golden buckle shaped as a sun; the brown strap runs through its ring, the prong lies across it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-20,pitch=12)
gold=Mat('AOYC',share=(.16,.26,.46,.12),line='E',gloss=.1);lea=Mat('EAZ',share=(.22,.62,.16),line='E')
def bend(f): return lambda P:f(np.stack([P[:,0],P[:,1],P[:,2]+.055*P[:,0]**2],-1))*.8
tip=[(-5.2,-1.45),(4.4,-1.45),(5.6,0),(4.4,1.45),(-5.2,1.45)]
holes=[at(cyl(.3,2,0,'z'),x,0,0) for x in(3.3,4.35)]
s.add(bend(cut(plate(tip,.28,.12),*holes)),lea)
s.add(at(torus(2.25,.55),0,0,.35),gold)
for i in range(12):
    a=i*30+15;s.add(at(at(cone(.72,.08,.85),0,3.35,0),0,0,.3,rz=a),gold)
s.add(cap((-2.2,0,.75),(2.5,0,.95),.34,.28),gold)
ART=None
if __name__=='__main__': run('P1159',s,40,30,art=ART)
