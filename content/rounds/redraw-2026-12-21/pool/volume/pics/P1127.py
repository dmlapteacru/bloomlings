"""P1127: one enormous scarlet hibiscus, five broad ruffled petals lying over each other, a dark throat, one thick golden stamen, two leaves."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-16,pitch=8)
def pat(P):
    r=np.full(len(P),-1);q=np.hypot(P[:,0],P[:,1]);a=np.arctan2(P[:,1],P[:,0]);r[(P[:,2]>-1.2)&(q<.95+.35*np.cos(5*(a-math.pi/2)))]=0;return r
thr=Mat('E',line='E')
def petal(i):
    a=90+72*i
    def f(P):
        rr=np.hypot(P[:,0],P[:,1]);t=np.arctan2(P[:,0],P[:,1]+2.2)
        z=P[:,2]-.055*(P[:,1]+2.0)**2*-1*0-.13*np.sin(t*9+i)*np.clip((P[:,1]+1.2)/2.4,0,1)+.10*P[:,0]**2*.8
        w=1.95+.10*np.sin(t*7+i)
        q=np.stack([P[:,0]/w,P[:,1]/2.05],-1);d=(ln(q)-1)*1.9
        return (np.maximum(d,np.abs(z)-.22)+0)*.7
    M=dict(rx=-16,ry=14)
    g=at(f,0,2.05,0,**M)
    return at(g,0,0,0,rz=a-90)
for i in range(5):
    s.add(petal(i),Mat('ERP',share=(.14,.62,.24),line='E',pattern=pat,subs=(thr,)))
gold=Mat('OYC',share=(.30,.55,.15),line='A')
s.add(tube([(0,0,-.2),(.75,.55,1.4),(1.25,1.7,2.6)],.42,.36),gold)
for x,y,z in((1.25,2.0,2.7),(.85,1.75,2.5),(1.7,1.65,2.5),(1.35,1.45,3.0),(.65,1.15,2.1),(1.45,1.0,2.1)): s.add(at(ball(.33),x,y,z),gold)
leaf=Mat('MGL',share=(.25,.55,.20),line='M')
s.add(at(ell(1.7,.95,.3),-3.2,-2.9,-1.0,rz=35),leaf)
s.add(at(ell(1.7,.95,.3),3.0,-3.1,-1.0,rz=-40),leaf)
# painted over the model in smooth masks (set12.py) and gone over by hand (set12_h1127.py)
ART="""
 0 ..................EE..EEE...............
 1 .................EPPEEPPPE..............
 2 ............EEEEEPPPPPPPPPE.............
 3 ...........EPPPPPPPPPPPPRRRE............
 4 ..........EPPPPPPPPRRRRREEEEE...........
 5 ..........EPPPPPPRRRRRRECYYOEEEE........
 6 .......EEEPPPRPPPRRRRRREYYOOEPPPEE......
 7 .....EEPPPEPPRRPPRRRRREECYYCYEPPPPE.....
 8 ....EPPPPPEPPRRPPRRRRRECYYOYYOEPPRE.....
 9 ...EPPPPPREPPRRPRRRRRREYYOOYOOEPPRE.....
10 ...EPPPPPRREPRRPRRRRREECYYCYEPPPRRRE....
11 ...EPPRPPPRRERRRRRRRRECYYOYYOEPPRRRRE...
12 ...EPPRRPPPPRERRRERRREYYOOYOOEPRRRRRRE..
13 ..EPPPRRRRRPPRERRRERREECYYOEERRRRRRRRE..
14 .EPPPPRRRRRRRRRERREREECYYYOEERRRRRRRRE..
15 .EPPPRRRRRRRREEREREREECYYYOERRRRRRRRRE..
16 ..EPRRRRRRRRRRREEREEECYYYOERRRRRRRRRRRE.
17 ..EPRRRRRRRRRRRRREEEECYYYOERRRRRRRRRRRE.
18 ..EPPRRRRRRRRRRRRREEECYYOERRRRRRRRRRRRE.
19 ..EPPRRRRRRRRRRREEEEECYYOEEERRRRRRRRRRE.
20 .EPPPRRRRRRRREEEEEEEEEYOEEEEEEEERRRRRRE.
21 .EPPPRRRRRRRREEEEEEEEEEEERRRPPPPEERRRE..
22 ..EPRRRRRRRREERRERREEEERERRRPPPPPPEEE...
23 ...ERRRRRREEPPRRERRRRERRRERRRRRPPPPE....
24 ....EEEEEEPPPRRERRRRRERRRRERRRRRRPPRE...
25 ....EPPPPPPPRRRERRRRREPRRRRERRRRRRRRE...
26 ....EPPPPPRRPPRERRRRREPRRRRREPPRRRRRE...
27 ...MEPPPPRRPPRRERRRRREPPRRRREPPPRRRRE...
28 ..MLEPPPRRPPPRERRRRRREPPRRRRREPPRRREGM..
29 .MLLEPPPRRPPRRRRRRRRREPPRRRRRRPPREEGGGM.
30 .MLLLEPRRPPRRRRRRRRRREPRRRRRRRRPREGGGGM.
31 MLLLLEPRRPRRRRRRRRRRREPRRRRRRRRREGGGGGGM
32 MLLLLLEEERRRRRRRRRRRRERRRRRRRRRREMGGGGGM
33 MLLLLMGGGERRRRRRRRRRRERRRRRRRREEMMMGGGGM
34 MLLMMGGGGGEEEERRRRRREERRRRRRREMMMMMMMGGM
35 MLMMGGGGGGM...ERRRRE..ERRRRREMMMMMMMMMGM
36 MMMGGGGGGGM....EEEE....EEEEE.MMMMMMMMMMM
37 ..MMMMMMM......................MMMMMMM..
"""
run('P1127',s,38,38,art=ART)
