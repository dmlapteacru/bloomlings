"""P1142: an orange summer sandal seen from above at an angle, a thick cream sole, broad red straps, a large daisy for a buckle."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
s=Scene(yaw=36,pitch=34)
def foot(g=0.):
    """The sole's outline (toe at -x), grown by g."""
    p=[(-4.2,-.1),(-3.9,-1.15),(-3.0,-1.75),(-1.8,-1.85),(-.4,-1.55),(1.0,-1.3),(2.4,-1.4),(3.4,-1.1),(3.85,0),(3.4,1.1),(2.4,1.45),(1.0,1.45),(-.4,1.75),(-1.8,1.95),(-3.0,1.75),(-3.9,1.0)]
    c=[];n=len(p);q=[np.array(a,float) for a in p]
    for i in range(n):
        a,b,d,e=q[i-1],q[i],q[(i+1)%n],q[(i+2)%n]
        for t in(0,.33,.66): c.append(.5*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t**3))
    return [tuple(v*(1+g/ln(v))) for v in c]
sole=Mat('ZC',share=(.35,.65),line='E');ins=Mat('OY',share=(.4,.6),line='E');red=Mat('ERP',share=(.16,.58,.26),line='E');w=Mat('HW',share=(.3,.7),line='E');gold=Mat('OY',share=(.4,.6),line='E')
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
s.add(flo(at(arch(1.75,2.02,1.15,.24),-1.55,-.2,.05)),red)
# the heel: a band round the back, high, its ends going down to the sole
def heel(P):
    q=np.stack([(P[:,0]-1.6)/2.35,P[:,2]/1.62],-1);k0=ln(q);k1=ln(q/np.array([2.35,1.62]));d=np.abs(k0*(k0-1)/np.maximum(k1,1e-6))-.2+.1
    m=1.55-.0*P[:,0];y=np.abs(P[:,1]-m)-.68+.1;e=np.stack([d,y,np.full(len(P),-9.)],-1);return np.maximum((np.minimum(e.max(-1),0)+ln(np.maximum(e,0))-.1)*.8,-(P[:,0]-.3))
s.add(heel,red)
for z in(-1.6,1.6): s.add(at(box(.62,1.15,.24,.1),.75,.75,z,rx=0),red)
D=dict(x=-1.6,y=1.80,z=.15,rx=-50,ry=-20)
for i in range(8):
    a=math.radians(i*45+10);q=local(**D);
    s.add((lambda a:at(lambda P:at(ell(.80,.42,.26),1.05*math.cos(a),1.05*math.sin(a),.12,rz=math.degrees(a))(P),**D))(a),w)
s.add(at(at(ell(.62,.62,.42),0,0,.25),**D),gold)
ART="""
 0 ..........................EEEEEEEEEEE.....
 1 ........................EEPPPPPPPPPPPEE...
 2 ......................EEPPPPEEEEEEEPPPPE..
 3 ....................EEPPPEEERRRRRRREPPPE..
 4 ...................EPPPEERRRRRRRRRRREPPPE.
 5 .............EEEEEEPPEERRRRRRRRRRRRREPPPE.
 6 ........EEEE.EWWWEEEEEERRRRRRRRRRRREPPPRE.
 7 .......EWWWWEEWWWEEWWWWERRRRRREEEEEEPPPRE.
 8 .......EWWWWWEWWWEWWWWWERREEEE.....EPPRRE.
 9 .......EWWWWWWWWWWWWWWWEEEE..EEEEEEPPRRRE.
10 ........EWWWWEEEEEWWWWERREE.ECOOOEPPRRRE..
11 .........EWWEYYYYYEWWERRREOOOOOOEPPRRREE..
12 ......EEEEWEYCCYYYOEWEEEEOOOOOOEPPRRREEE..
13 ......EWWWWEYCYYYYOEWWWWEOOOOOEPRRREEEOCE.
14 ...EEEEWWWWEYYYYYYOEWWWWEEOOOOEPRRREEOOCCE
15 ..EPPEEWWHHEYYYYYOOEWHHHEOOOOOEPPREEOOOCCE
16 ..ERREEEEEWEYYYYOOOEWEEEEOOOOOEPPREEOOOCCE
17 .ERRREEEEEWWEYYOOOEWWEPPPPEOOOEPPREEOCCCZE
18 .ERREYYEEWWWWEEEEEWWWHEPPPEOOOEPRREECCZZZE
19 .ERREYYEWWWWWWWWWWWWWWHEPPEOOOEPRREEZZZZZE
20 ..EEYYYEWWWWWEWWHEWWWHHEPPEOOOEPRREEZZZZZE
21 .EZYYYYEWWHHEEWWHEEWWHEPPRREOCEPRREEZZZZZE
22 ECZYYYYYEEEEOEWWHEPEEEPRRRRECZEPRREEZZZZE.
23 ECZYYYYYYOOOOEEEEEPPPRRRRRRECZEPRREEZZZE..
24 ECZYYYYOOOOOOOOEEPPPRRRRRRRREZEPRREEZZE...
25 ECCZYOOOOOOOOOOEEPPRRRRRRRREEZEEEEZZEE....
26 ECCCZOOOOOOOOOOOEPRRRRRRRRREEZZZZZEE......
27 ECCCCZOOOOOOOOOOEPRRRRRRRREEEZZZEE........
28 ECCCCCZZZOOOOOOOEEPRRRRRREEEEZEE..........
29 ECCCCCCCCZZZZZZZCEPRRRRREEEEZE............
30 EZCCCCCCCCCCCCCCCEPRRRREEEEZE.............
31 EZZCCCCCCCCCCCCCCERRRREEZZEE..............
32 .EZZZCCCCCCCCCCCCEEEEEZZEE................
33 ..EZZZZZCCCCCCCCCZEZZZEE..................
34 ...EEZZZZZZZZZZZZZZZEE....................
35 .....EEEZZZZZZZZZEEE......................
36 ........EEEEEEEEE.........................
"""
if __name__=='__main__': run('P1142',s,40,38,art=ART)
