"""P1119: a knitted winter hat with two red pompoms on its upper corners, a broad ribbed cream brim and a golden diamond."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
import numpy as np
s=Scene(yaw=-20,pitch=14)
di=Mat('OY',share=(.3,.7),line='N')
def pat(P):
    r=np.full(len(P),-1);r[(np.abs(P[:,0])/.80+np.abs(P[:,1]-1.35)/1.05<1)&(P[:,2]>0)]=0;return r
blue=Mat('NBS',share=(.26,.58,.16),line='N',pattern=pat,subs=(di,))
rib=Mat('EZ',share=(.25,.75),line='E')
def ribs(P): a=np.degrees(np.arctan2(P[:,0],P[:,2]))+360;r=np.full(len(P),-1);r[(a%24)<7]=0;return r
cream=Mat('ZC',share=(.24,.76),line='E',pattern=ribs,subs=(rib,))
red=Mat('ERP',share=(.20,.62,.18),line='E')
crown=melt(1.0,at(ell(2.35,2.3,1.75),0,.5,0),cap((-1.2,1.9,0),(-2.0,2.75,0),.75,.5),cap((1.2,1.9,0),(2.0,2.75,0),.75,.5))
s.add(both(crown,lambda P:-P[:,1]-.6),blue)
s.add(lambda P:(np.hypot(np.hypot(P[:,0]/1.0,P[:,2]/.78)-2.35,(P[:,1]+.55)*.52)-.45)*.78,cream)
def pom(x,y,z,q):
    rng=np.random.default_rng(q);v=rng.normal(size=(46,3));v/=np.linalg.norm(v,axis=1)[:,None]
    def f(P):
        p=P-np.array([x,y,z]);l=ln(p);u=p/np.maximum(l,1e-6)[:,None];b=(np.maximum(0,(u@v.T).max(1)-.86)/.14);return (l-1.02-.16*b)*.75
    return f
s.add(pom(-2.3,3.2,.1,3),red);s.add(pom(2.3,3.2,.1,5),red)
ART="""
....EEE.EE.........................
..EERRRERREE..............EEE.EE...
.ERRPPRRRRRRE...........EERRRERREE.
.ERPPPPRRRRE...........ERRPPRRRRRRE
EPPPPPRRRRRRE..........ERPPPPRRRRE.
ERPPPPPRRRRRE.........EPPPPPRRRRRRE
ERRPPPRRRRRE..........ERPPPPPRRRRRE
.ERPPRRRRRERE.........ERRPPPRRRRRE.
ERRPRRRRRRERENNNNNNNNNNERPPRRRRRERE
ERRRRRRERREEBNBBBBBBBNERRPRRRRRRERE
.EERRRRERREEBNSSBBBBBNERRRRRRERREE.
..ERRERREEENNSSSBBBBBBNEERRRRERREE.
..EEE.EEENNBNSSSBYBBBBNNERRERREEE..
......NBBNSBNSSSYYYBBBNNNEENNEEE...
......NBBNSNBBBYYYYYBBBNBBNNN......
......NBBNSNBBYYYYYYOBBNBBNNN......
......NBBNSNBBYYYYYOOBBNBNNNN......
......NBNBBNBBYYYYOOOBBNBNNNN......
.....NBBNBBNBBBYYOOOBBBNBNNNNN.....
.....NBBNBBNBBBBOOOBBBBNBNNNNN.....
.....NBBNBBNBBBBBOBBBBBNBNNNNN.....
...EEEEBNBBNBBBBBBBBBBBNBNNNEEEE...
..EZCZCEEEEEEEEEEEEEEEEEEEEECZZZE..
..EZCZCCZCCCZCCCCZCCCZCCCCZCCZZZE..
..EZCZCCZCCCZCCCCZCCCZCCCCZCCZZZE..
..EZCZCCZCCCZCCCCZCCCZCCCCZCCZZZE..
..EZCZCCZCCCZCCCCZCCCZCCCCZCCZZZE..
..EZCZCCZCCCZCCCCZCCCZCCCCZCCZZE...
...EZZCCZCCCZCCCCZCCCZCCCCZCCZZE...
....EZZZZCCCZCCCCZCCCZCCCCZZZEE....
.....EEEZZZZZCCCCZCCCZZZZZZEE......
........EEEEZZZZZZZZZZEEEEE........
............EEEEEEEEEE.............
"""
if __name__=='__main__': run('P1119',s,33,32,art=ART)
