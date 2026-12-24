"""P0911: a mandarin with a heart-shaped window in its thick peel, watermelon flesh and seeds inside, a slice of watermelon in front."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
s=Scene(yaw=-16,pitch=14)
def heart(k,n=48):
    t=np.linspace(0,2*np.pi,n,endpoint=False);x=16*np.sin(t)**3;y=13*np.cos(t)-5*np.cos(2*t)-2*np.cos(3*t)-np.cos(4*t);return [(a*k/16,(b+2.5)*k/16) for a,b in zip(x,y)]
hx0,hy0=-.35,-.15
win=lambda k:at(plate(heart(k),3.,.05),hx0,hy0,3.2)
peel=Mat('AOY',share=(.24,.58,.18),line='E',gloss=.12);pith=Mat('ZC',share=(.3,.7),line='A');flesh=Mat('RP',share=(.62,.38),line='R');seed=Mat('J',line='J',small=True)
def body(P):
    a=np.arctan2(P[:,0],P[:,2]);r=np.hypot(P[:,0],P[:,2]);top=np.exp(-(r/.9)**2)*(P[:,1]>0)*.55
    return ell(3.75,3.2,3.75)(P)+top*.6+.05*np.cos(a*9)*np.clip(r/3,0,1)
s.add(cut(body,win(2.35)),peel)
s.add(cut(ell(3.55,3.0,3.55),win(1.98)),pith)
s.add(ell(3.38,2.85,3.38),flesh)
for x,y in((-1.15,.75),(.45,.75),(-.35,-.1),(-1.25,-.35),(.55,-.55),(-.35,-1.25)):
    x+=0;z=3.38*math.sqrt(max(.01,1-(x/3.38)**2-(y/2.85)**2));s.add(at(ell(.17,.27,.12),x,y,z,ry=math.degrees(math.atan2(x,z)),rx=-15*y/2),seed)
s.add(tube([(0,2.75,0),(.05,3.3,0),(.25,3.8,-.1)],.26,.32),Mat('EA',line='E'))
grn=Mat('MGL',share=(.3,.52,.18),line='M')
def lf(L,w):
    R=(w*w+L*L)/(2*w);d=R-w
    def f(P):
        a=np.hypot(P[:,1]-d,P[:,0])-R;b=np.hypot(P[:,1]+d,P[:,0])-R;q=np.maximum(a,b)+.1;z=np.abs(P[:,2]+.12*P[:,0]**2-.25*np.abs(P[:,1]))-.2+.1
        e=np.stack([q,z],-1);return (np.minimum(e.max(-1),0)+ln(np.maximum(e,0))-.1)*.85
    return f
s.add(at(lf(1.75,.85),1.95,3.75,.2,rx=-50,rz=14),grn)
# the slice
S=dict(x=2.55,y=-2.35,z=3.3,ry=8,rz=-10)
tri=plate([(-1.55,-1.0),(-1.0,-1.32),(0,-1.45),(1.0,-1.32),(1.55,-1.0),(0,1.75)],.42,.12)
def slp(P):
    Q=local(**S)(P);r=np.hypot(Q[:,0],(Q[:,1]-1.75)*.98);o=np.full(len(P),-1);o[r>2.42]=1;o[r>2.75]=0;return o
s.add(at(tri,**S),Mat('RP',share=(.35,.65),line='E',pattern=slp,subs=(Mat('MG',share=(.4,.6),line='M'),Mat('C',line='E'))))
for x,y in((-.5,-.35),(.45,-.4),(0,.5)):
    q=rot(0,S['ry'],S['rz'])@np.array([x,y,.42])+np.array([S['x'],S['y'],S['z']]);s.add(at(ell(.15,.24,.1),*q),seed)
if __name__=='__main__': run('P0911',s,38,38)
