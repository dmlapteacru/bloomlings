"""P1141: a golden royal seal: a crowned knob with a huge ruby, a wide blue foot with a cream rim, pressed into red wax on a parchment."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
gold=Mat('AOYC',share=(.12,.25,.53,.10),line='E',gloss=.2);ruby=Mat('ERPC',share=(.10,.55,.27,.08),line='E',gloss=.25);blue=Mat('NBS',share=(.3,.55,.15),line='N',gloss=.15)
cream=Mat('ZC',share=(.35,.65),line='E');wax=Mat('ERP',share=(.15,.62,.23),line='E',gloss=.12);paper=Mat('ZC',share=(.25,.75),line='A')
s=Scene(yaw=-24,pitch=22)
s.add(at(box(2.75,.10,2.1,.05),0,-.1,.1),paper)
s.add(at(cyl(.42,2.8,.1,'x'),0,.12,2.2),paper);s.add(at(cyl(.42,2.8,.1,'x'),0,.12,-2.0),paper)
def blob(P):
    a=np.arctan2(P[:,2],P[:,0]);R=2.62+.20*np.sin(a*5+.6)+.10*np.sin(a*3);r=ln(P[:,[0,2]]);q=np.stack([r-R+.2,np.abs(P[:,1]-.25)-.28+.2],-1);return (np.minimum(q.max(-1),0)+ln(np.maximum(q,0))-.2)*.7
s.add(blob,wax)
s.add(at(turned([(2.0,0),(2.05,.35),(1.95,.42)],.08),0,.4,0),cream)
s.add(at(turned([(1.85,0),(1.85,.6),(1.4,.9),(.8,1.05)],.12),0,.72,0),blue)
s.add(at(turned([(.95,0),(.6,.35),(.55,.8),(.9,1.1)],.08),0,1.6,0),gold)
HY=3.55
s.add(at(ell(1.75,1.5,1.4),0,HY,0),gold)
s.add(at(ell(1.25,1.02,.62),.22,HY,1.0,ry=12),ruby)
s.add(at(lambda P:torus(1.05,.2)(P*np.array([.84,1,1])),.22,HY,1.02,ry=12),gold)
CY=4.6
def crown(P):
    q=P-np.array([0,CY,0]);a=np.arctan2(q[:,0],q[:,2]);r=ln(q[:,[0,2]]);R=1.12+.22*q[:,1];tri=np.abs(((a/(2*np.pi)*5)%1)-.5)*2;h=.45+.6*tri
    d=np.maximum(np.abs(r-R)-.14,np.maximum(-q[:,1],(q[:,1]-h)*.6));return d*.7
s.add(crown,gold);s.add(at(ell(1.05,.75,1.05),0,CY+.35,0),wax)
for k in range(5):
    a=k*2*math.pi/5+math.pi/5*0;s.add(at(ball(.26),1.38*math.sin(a),CY+1.18,1.38*math.cos(a)),ruby if 0 else gold)
ART=None
if __name__=='__main__': run('P1141',s,38,40,art=ART)
