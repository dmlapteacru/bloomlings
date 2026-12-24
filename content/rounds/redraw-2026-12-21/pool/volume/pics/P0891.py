"""P0891: a rocking chair cut out of a big watermelon slice: the back is the slice's tip, the seat is cut into the flesh, the rind is the rockers."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set18_ed import *
CX,CY,R=0.,4.3,4.6
def rr(P): return np.hypot(P[:,0]-CX,P[:,1]-CY)
flesh2=plate([(-4.2,2.9),(.2,2.3),(1.35,6.9),(2.15,7.1),(4.6,2.2),(3.5,-1),(-3.5,-1)],1.75,.22)
def fl(lo,hi): return lambda P:np.maximum(flesh2(P),np.maximum(rr(P)-hi,lo-rr(P)))
def rind(P):
    a=np.degrees(np.arctan2(P[:,0]-CX,CY-P[:,1]));q=np.stack([np.abs(rr(P)-R+.02)-.42,np.abs(P[:,2])-1.9,(np.abs(a-2)-74)*.075],-1)+.2
    return np.minimum(q.max(-1),0)+ln(np.maximum(q,0))-.2
def rp(P):
    a=np.degrees(np.arctan2(P[:,0]-CX,CY-P[:,1]));return np.where(((a+90)%22)<9,0,-1)
s=Scene(yaw=30,pitch=20)
s.add(fl(0,3.85),Mat('RP',share=(.72,.28),line='R'))
s.add(fl(3.8,4.2),Mat('ZC',share=(.3,.7),line='Z'))
s.add(rind,Mat('MG',share=(.35,.65),line='M',pattern=rp,subs=(Mat('M',line='M'),)))
for x,y in((-1.3,1.4),(1.6,1.6),(1.75,4.3)): s.add(at(ell(.34,.55,.2),x,y,1.74,rz=(x-0)*-9),Mat('J',line='E'))
lower(s,3.2)
if __name__=='__main__': run('P0891',s,38,38)
