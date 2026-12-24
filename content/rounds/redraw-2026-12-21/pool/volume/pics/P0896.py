"""P0896: a green garden glove lying palm up, its fingers curled round a woven nest with three blue eggs; a pink flower on the cuff."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=14,pitch=34)
gl=Mat('MGL',share=(.30,.52,.18),line='M');cuff=Mat('AOY',share=(.2,.3,.5),line='A');inn=Mat('E',line='E')
# hand along z: fingers at the back (-z) curling up, the cuff to the viewer
palm=at(ell(2.75,1.15,2.5),0,-.35,-.1)
wrist=tube([(0,-.35,1.2),(0,-.55,2.4),(0,-1.1,3.6)],1.75,1.6)
F=[]
for x,a,h in((-2.0,-.45,2.7),(-.70,-.15,3.35),(.68,.15,3.35),(2.0,.45,2.8)):
    F.append(tube([(x*.8,-.35,-1.2),(x+a*.5,-.05,-2.6),(x+a,1.3,-3.0),(x+a*1.0,h,-2.3)],.74,.66,n=18))
th=tube([(-1.5,-.5,1.2),(-2.8,-.2,.9),(-3.45,.9,.5),(-3.2,2.1,.1)],.85,.68,n=18)
s.add(melt(.35,palm,wrist,th,*F),gl)
C0=dict(x=0,y=-1.45,z=4.1,rx=90+24)
s.add(at(cut(cone(2.05,2.0,.62,.25),at(cyl(1.6,1.2),0,1.0,0)),**C0),cuff)
s.add(at(cyl(1.7,.1),**C0),inn)
# the nest
def weave(P):
    a=np.arctan2(P[:,0],P[:,2]);r=np.hypot(P[:,0],P[:,2]);b=np.arctan2(P[:,1]-.9,r-2.0);z=np.sin(b*3+a*4)+.6*np.sin(a*9-b*2);k=np.full(len(P),-1);k[z>.75]=0;k[z<-.85]=1;return k
nest=Mat('EAO',share=(.25,.45,.30),line='E',pattern=weave,subs=(Mat('Y',line='E'),Mat('E',line='E')))
s.add(melt(.2,at(torus(1.80,.62,axis='y'),0,.95,-.2),at(ell(2.1,.7,2.1),0,.7,-.2)),nest)
egg=Mat('NBS',share=(.25,.55,.20),line='N',gloss=.12)
for x,y,z,rz in((-.82,1.75,.35,14),(.85,1.75,.30,-14),(0,1.95,-.85,0)): s.add(at(ell(.82,1.05,.80),x,y,z-.2,rz=rz),egg)
P0=Mat('P',line='E');
for i in range(5):
    a=math.radians(72*i+18);s.add(at(ell(.46,.2,.46),-.1+.58*math.cos(a),.98,3.0+.58*math.sin(a)),Mat('RP',share=(.3,.7),line='E'))
s.add(at(ball(.34),-.1,1.08,3.0),Mat('Y',line='E'))
if __name__=='__main__': run('P0896',s,40,40)
