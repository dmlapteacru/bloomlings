"""P1142: an orange summer sandal seen from above at an angle, a thick cream sole, broad red straps, a large daisy for a buckle."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
s=Scene(yaw=38,pitch=36)
def foot(g=0.):
    """The sole's outline (toe at -x), grown by g."""
    p=[(-4.2,-.1),(-3.9,-1.15),(-3.0,-1.75),(-1.8,-1.85),(-.4,-1.55),(1.0,-1.3),(2.4,-1.4),(3.4,-1.1),(3.85,0),(3.4,1.1),(2.4,1.45),(1.0,1.45),(-.4,1.75),(-1.8,1.95),(-3.0,1.75),(-3.9,1.0)]
    c=[];n=len(p);q=[np.array(a,float) for a in p]
    for i in range(n):
        a,b,d,e=q[i-1],q[i],q[(i+1)%n],q[(i+2)%n]
        for t in(0,.33,.66): c.append(.5*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t**3))
    return [tuple(v*(1+g/ln(v))) for v in c]
sole=Mat('ZC',share=(.35,.65),line='E');ins=Mat('AOY',share=(.22,.58,.20),line='A');red=Mat('ERP',share=(.16,.58,.26),line='E');w=Mat('HW',share=(.3,.7),line='E');gold=Mat('OY',share=(.45,.55),line='A')
s.add(at(plate(foot(.12),.55,.22),0,-.55,0,rx=90),sole)
s.add(at(plate(foot(-.12),.22,.12),0,.12,0,rx=90),ins)
def arch(a,b,half,th):
    """A band over the foot: an elliptic hoop round the x axis, a up, b to the sides."""
    r=np.array([a,b],float)
    def f(P):
        q=P[:,[1,2]];k0=ln(q/r);k1=ln(q/(r*r));d=np.abs(k0*(k0-1)/np.maximum(k1,1e-6))-th+.1;x=np.abs(P[:,0])-half+.1
        e=np.stack([d,x],-1);return (np.minimum(e.max(-1),0)+ln(np.maximum(e,0))-.1)*.8
    return f
flo=lambda f:both(f,lambda P:-.7-P[:,1])
s.add(flo(at(arch(1.75,2.0,.85,.2),-1.75,-.2,.05)),red)
# the heel: a band round the back, high, its ends going down to the sole
def heel(P):
    q=np.stack([(P[:,0]-1.6)/2.35,P[:,2]/1.62],-1);k0=ln(q);k1=ln(q/np.array([2.35,1.62]));d=np.abs(k0*(k0-1)/np.maximum(k1,1e-6))-.2+.1
    m=1.55-.0*P[:,0];y=np.abs(P[:,1]-m)-.62+.1;e=np.stack([d,y,np.full(len(P),-9.)],-1);return np.maximum((np.minimum(e.max(-1),0)+ln(np.maximum(e,0))-.1)*.8,-(P[:,0]-.3))
s.add(heel,red)
for z in(-1.6,1.6): s.add(at(box(.5,1.15,.2,.1),.75,.75,z,rx=0),red)
D=dict(x=-1.85,y=1.72,z=.35,rx=-52,ry=-20)
for i in range(8):
    a=math.radians(i*45+10);q=local(**D);
    s.add((lambda a:at(lambda P:at(ell(.80,.42,.26),1.05*math.cos(a),1.05*math.sin(a),.12,rz=math.degrees(a))(P),**D))(a),w)
s.add(at(at(ell(.62,.62,.42),0,0,.25),**D),gold)
if __name__=='__main__': run('P1142',s,38,36)
