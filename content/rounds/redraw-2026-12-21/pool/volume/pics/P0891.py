"""P0891: a rocking chair cut out of one thick round slice of watermelon: the rind under it is the rocker, the seat and the back are cut into the flesh."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set18_ed import *
R=4.6
def rr(P): return np.hypot(P[:,0],P[:,1])
prof=plate([(-6,-6),(-6,.55),(-3.4,.25),(-1.6,-.35),(-.5,-.15),(.05,.7),(.3,2.4),(.45,6),(6,6),(6,-6)],2.15,.4)
def ang(P): return np.degrees(np.arctan2(P[:,0],-P[:,1]))
def fl(lo,hi): return lambda P:np.maximum(prof(P),np.maximum(rr(P)-hi,lo-rr(P)))
def rind(P):
    a=ang(P);q=np.stack([np.abs(rr(P)-R)-.5,np.abs(P[:,2])-2.3,np.maximum(-84-a,a-166)*.08],-1)+.25
    return np.minimum(q.max(-1),0)+ln(np.maximum(q,0))-.25
def rp(P): return np.where(((ang(P)+90)%24)<9,0,-1)
one=lambda c,l='M':Mat(c,line=l)
def fp(P):
    r=np.full(len(P),-1);f=P[:,2]>1.98;q=rr(P);x,y,z=P.T
    r[(~f)&(y>.55)&(z>-1.75)&(z<-.75)&(y<3.3)]=2;r[(~f)&(x<-1.1)&(z>-1.75)&(z<-.95)&(x>-3.2)]=2
    r[(~f)&(np.hypot(x+.25,y-.1)<.62)]=0
    r[f]=0;r[f&(q>3.5)]=1;return r
def rp(P):
    a=ang(P);st=((a+92)%23)<8.5;f=P[:,2]>2.05;r=np.where(f,0,1);r[(~f)&(np.abs(P[:,2]+.3)<.55)&(a>-80)]=2;r[st]=3;return r
s=Scene(yaw=34,pitch=20)
s.add(fl(0,3.85),Mat('P',line='R',pattern=fp,subs=(one('R','R'),one('P','R'),one('K','R'))))
s.add(fl(3.8,4.2),Mat('C',line='C'))
s.add(rind,Mat('G',line='M',pattern=rp,subs=(one('G'),one('G'),one('L'),one('M'))))
for x,y in((-1.9,-1.7),(.3,-2.5),(2.0,-1.0),(1.4,1.2),(2.5,2.0)): s.add(at(ell(.40,.62,.2),x,y,2.14,rz=-x*9),Mat('J',line='J'))
# the cells gone over by hand
ART="""
 0 ......................MMMM................
 1 ..................MMMMGGGGMMM.............
 2 .................MGLLLLGGGGGGMM...........
 3 .................MGGGLLLLLGGGGGMM.........
 4 .................MCCGGGGLLLLGGGGMMM.......
 5 .................RCCCCGGGGGLLGGGMMMM......
 6 .................RPPCCCCGGGGGGGGMMMGGM....
 7 .................RPPPPCCCCGGGGGGGMMGGGM...
 8 ................RKKPPPPPCCCGGCCCCMGGGGGM..
 9 ................RKKKPPPPPPCCCCCCCCCGGGMM..
10 ................RKKKPPPPPPPCPPPPPCCCGMMMM.
11 ................RKKKPPPPPPPPRRRRRPPCCMMMM.
12 ................RKKKPPPPPPPRRRJJRRRPCCMGM.
13 ................RKKKPPPPPPPRRJJJRRRRPCGGM.
14 ................RKKKPPPPPPRRRJJJRRRRPCCGGM
15 ...............RKKKPPPPPPPRRRRJRRRRRRPCGMM
16 ...............RKKKPPPPPPPRRRRRRRRRRRPCMMM
17 ...............RPPPPPPPPPPRRRRRRRRRRRPCMMM
18 ...............RRPPPPPPPPPRRRRRRRRRRRPCGGM
19 ..RRRRRRRRRRRRRRRRRPPPPPPPRRRRRRRRJJRPCGGM
20 .RCCCKKKKKPPPPPPPRRRRPPPPPRRRRRRRJJJRPCGGM
21 .MLCCCCKKKKKPPPPPPPRRRRPPRRRRRRRRJJJRPCGMM
22 .MLLLCCCCKKKKPPPPPPPPRRRRRRJJRRRRJJRRPCMMM
23 MGLLLLLCCCCPPPPPPPPPPPRRRRJJJRRRRRRRRPCMM.
24 MGGGLLLLLCCCCPPPPPPPPRRRRRJJJRRRRRRRRPCGM.
25 MMMGGGLLLLLCCCRRPPPRRRRRRRJJRRRRRRRRPCCGM.
26 MGGMMGGGLLLGMCRRRRRRRRRRRRRRRRRRRRRRPCGGM.
27 .MGGGMMGGGGGMCRRRRRRRRRRRRRRRRRRRRRRPCGGM.
28 .MLGGGGMMMGGMCRRRRJRRRRRRRRRRRRRRRRPCCMMM.
29 ..MLLGGGGGMMMCCRRJJJRRRRRRRRJRRRRRRPCMMM..
30 ..MMMLLGGGGGMCCRRJJJRRRRRRRJJJRRRRPCCGMM..
31 ...MGMMMGGGGGCCCRRJJRRRRRRRJJJRRRRPCGGM...
32 ....MGGGMMMGGMCCRRRRRRRRRRRRJJRRRPCCGGM...
33 .....MMGGGGMMMCCCRRRRRRRRRRRRRRRPCCGGM....
34 ......MMMGGGGMGCCCPPRRRRRRRRRRRPCCMGM.....
35 .......MMGGMMGGGGCCCPPPPPPPPPPCCCMMM......
36 .........MMGGMMGGGMCCCCCCCCCCCCGGMM.......
37 ...........MMMMGGMMMGCCCCCCCCGGGMM........
38 .............MMGGMMMGGGGMMMMGGGMM.........
39 ...............MMMMGGGGGMMMGGMMM..........
40 .................MMMMMMMMMMMMM............
"""
if __name__=='__main__': run('P0891',s,37,37,art=ART)
