"""P0924: a crescent moon cut from thick orange peel: orange skin with a sleeping face outside, white pith inside, a leaf on its tip and a star in its lap."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=0)
ori=Mat('AOY',share=(.22,.58,.20),line='E',gloss=.12);pith=Mat('ZCW',share=(.34,.46,.20),line='E')
R=5.;T=.85
def wedge(P):
    """The part of the peel between two half planes through the y axis: from the left limb to the front and to the back."""
    a=np.degrees(np.arctan2(P[:,2],-P[:,0]));r=np.hypot(P[:,0],P[:,2]);d1=np.radians(a-78);d2=np.radians(-58-a);k=np.maximum(d1,d2);return r*np.sin(np.clip(k,-1.5,1.5))
W0=dict(rz=14,rx=0)
s.add(at(both(ball(R),lambda P:4.92-ln(P),wedge),**W0),ori)
s.add(at(both(ball(R-.12),lambda P:(R-T)-ln(P),lambda P:wedge(P)-.03),**W0),pith)
s.add(at(ell(1.7,.75,.25),1.4,5.0,1.2,rz=24,rx=20),Mat('MGL',share=(.25,.55,.2),line='M'))
t=np.radians(np.arange(10)*36+90);st=[((1.55 if i%2==0 else .78)*math.cos(a),(1.55 if i%2==0 else .78)*math.sin(a)) for i,a in enumerate(t)]
s.add(at(plate(st,.4,.25),2.2,-1.8,.6,rz=-10,ry=-15),Mat('OYC',share=(.2,.6,.2),line='E'))
ART=None
if __name__=='__main__': run('P0924',s,40,40,art=ART)
