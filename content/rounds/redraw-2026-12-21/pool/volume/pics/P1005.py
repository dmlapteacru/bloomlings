"""P1005: half a kiwi flying on two wings of thick golden springs."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
R_=2.35
seed=Mat('J',line='J',small=True);core=Mat('YC',share=(.3,.7),line='G');dark=Mat('MG',share=(.3,.7),line='M')
def face(P):
    r=np.full(len(P),-1);x=P[:,0];y=P[:,1]*1.0;q=np.hypot(x,y);a=np.degrees(np.arctan2(y,x))%360
    r[q>R_*.80]=2
    r[np.hypot(x/.85,(y+.25)/.62)<1]=1
    k=np.abs((a%24)-12)<3.2+0*a;r[k&(q>1.15)&(q<1.55)]=0
    return r
flesh=Mat('GL',share=(.3,.7),line='E',pattern=face,subs=(seed,core,dark))
skin=Mat('EAZ',at=(.4,.8),line='E')
gold=Mat('AOYC',at=(.35,.52,.86),line='E',gloss=.12)
pink=Mat('RPK',at=(.45,.8),line='E')
eye=Mat('J',line='J')
YAW=24
s=Scene(yaw=YAW,pitch=8)
half=both(ell(R_,R_,2.0),lambda P:P[:,2]-.0)
s.add(both(at(ell(R_+.22,R_+.22,2.1),0,0,-.1),lambda P:P[:,2]-.02),skin)
s.add(at(cyl(R_,.16,.12,axis='z'),0,0,.02),flesh)
def spring(sx):
    pts=[];n=5.;A=np.array([sx*1.7,.9,-.7]);B=np.array([sx*4.3,3.5,-.6]);d=(B-A)/ln(B-A);u=np.array([-d[1],d[0],0]);w=np.cross(d,u)
    for i in range(int(n*10)+1):
        t=i/(n*10);r=.95*(math.sin(math.pi*(.12+.80*t)))**.8+.05;p=A+(B-A)*t+r*(math.cos(2*math.pi*n*t)*u+.7*math.sin(2*math.pi*n*t)*w);pts.append(tuple(p))
    return tube(pts,.24,.20,n=100)
for sx in(-1,1):
    s.add(spring(sx),gold)
    s.add(melt(.2,cap((sx*.9,-2.1,-.3),(sx*1.0,-2.8,-.2),.26,.26),at(ell(.55,.32,.65),sx*1.05,-3.0,.1)),pink)
    s.add(at(ell(.42,.52,.2),sx*.95,.75,.2),eye)
ART=None
if __name__=='__main__': run('P1005',s,40,36,art=ART)
