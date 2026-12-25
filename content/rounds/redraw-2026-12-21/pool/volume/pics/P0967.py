"""P0967: a big blue comb standing on its teeth; a golden path winds along its broad back, behind one bush and in front of the other."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-10,pitch=28)
arch=lambda x:.55-.036*np.asarray(x)**2*1.0
# back
def back(P):
    x=P[:,0];Q=np.stack([x,P[:,1]-arch(x),P[:,2]],-1);return box(4.1,.85,1.25,.42)(Q)*.9
comb=Mat('NBS',share=(.24,.60,.16),line='N')
teeth=[]
for i in range(6):
    x=-2.75+1.1*i;teeth.append(cap((x,-.3,0),(x,-3.6,0),.36,.26))
for x in(-3.72,3.72): teeth.append(cap((x,-.3,0),(x*1.01,-3.55,0),.46,.36))
s.add(join(back,*teeth),comb)
def wave(x): return -.55+1.0/(1+np.exp(-(x+.4)*1.6))
def top(P):
    x=P[:,0];y=arch(x)+.85;Q=np.stack([x,P[:,1]-y,P[:,2]],-1);return box(3.85,.16,1.08,.14)(Q)*.9
def path(P): return np.where(np.abs(P[:,2]-wave(P[:,0]))<.48,0,-1)
s.add(top,Mat('MG',share=(.3,.7),line='M',pattern=path,subs=[Mat('OY',share=(.25,.75),line='A')]))
bush=Mat('MGL',share=(.30,.50,.20),line='M')
def b(x,z,k): 
    y=arch(x)+.95;return melt(.12,*[at(ball(r*k),x+u*k,y+v*k,z+w*k) for u,v,w,r in((0,.62,0,.78),(-.68,.35,.1,.52),(.68,.38,.05,.55),(.1,.35,.45,.5))])
s.add(b(-2.75,.45,1.0),bush);s.add(b(1.7,-.62,1.05),bush)
# the painted cells: set03_comb.py and set03_c2.py laid them out, the rest is by hand
ART="""
............................MMMMM........
..........................MMGGGGGMM......
.........................MGGLLLGGGGM.....
.........................MGLLLLGGGGM.....
........................MGGLLLGGGGGMM....
........................MGGGLGGPGGGMMM...
.........MMMMMMMMMMMMMMMMGGGGGPYPGMGGGM..
...MMMMMMGGYYYYYYYYYGGGMGLLGGGGPGMGLLGM..
..MGGGGGGGGYYCCCCYYYYGGMLLLLGGGGMMLLLGM..
..MGGGMMMMGOYYYYCCCYYYGMGLLGPGGMMGLLGGMMM
..MGMMGGGGMMOOOYYYCCYYYMGGGPYPMMMGGGGMMGM
..MMGGLLLGGGMGGOOOYYYYYYMGGGPMMMMMGGMMGGM
...MGLLLLGGGMGGGGGOOYYYYYMMMMMMMMMMMMMGGM
.MMMMLLLGGGGMMGGGGGGOOYYYYCCCCCCYYYYYYYYM
MGGGMGLGGPGMGGMGGGGGGGOOYYYYYYYCCCCCCYYYM
MGLLGMGGPYPGLLGMGGGGGGGGOOOOOYYYYYYYYYYYM
MLLLGGMGGPGLLLGMGGGGGGGGGGGGGOOOOOOOYYYYM
MLLGPGGMMMGGLGGMMGGGGGGGGGGGGGGGGGGGOOOMN
MGGPYPGMMMGGGGMMMMMMMMMGGGGGGGGGGGGGGGGMN
MMGGPGMMMMMGGMMMMMMMMMMMMMMMMMMGGGGGGGGMN
NMMMMMMMMMMMMMMMSSSSSSSSMMMMMMMMMMMMMMMMN
NBBSSMMMMMMMMMBBBBBBBBBBSSSSSSSMMMMMMMMNN
NBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBSSSSSSSSN.
NBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBN.
NBBBBBBNNNNNNNNNNNNNNNBBBBBBBBBBBBBBBBBN.
NNNNNNNNN..NNN..NNN..NNNNNNNNNBBBBBBBBBN.
NNNN..NNN..BNN..BNN..NNN..NNN..NNNNNBBNN.
BBNN..BBN..BSN..BSN..BBN..BNN..NNN..NNNN.
BSBN..BSN..BSN..BSN..BSN..BSN..BBN..BNNN.
BSBN..BSN..BSN..BSN..BSN..BSN..BSN..BSBN.
BSBN..BSN..BSN..BSN..BSN..BSN..BSN..BSBN.
BSBN..BSN..BSN..BSN..BSN..BSN..BSN..BSBN.
BSBN..BSN..BSN..BSN..BSN..BSN..BSN..BSBN.
BSBN..BSN..BSN..BSN..BSN..BSN..BSN..BSBN.
BSBN..BSN..BSN..BSN..BSN..BSN..BSN..BSBN.
BSBN..BSN..BBN..BBN..BSN..BSN..BSN..BSBN.
BBBN..BBN..NNN..NNN..BBN..BBN..BSN..BSBN.
NNNN..NNN............NNN..NNN..BBN..BSBN.
...............................NNN..BBBN.
....................................NNNN.
"""
if __name__=='__main__': run('P0967',s,40,36,art=ART)
