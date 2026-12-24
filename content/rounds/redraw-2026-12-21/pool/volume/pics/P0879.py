"""P0879: a grape carousel: a vine leaf for its roof, three bunches of round grapes on golden poles for its cabins, a golden post, a pink platform."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set18_ed import *
vein=Mat('Y',line='M')
N5=6
def rad(P):
    a=np.arctan2(P[:,0],P[:,2]);return 3.9+1.3*np.abs(np.cos(N5*a/2))**1.3
def leaf(P):
    r=ln(P[:,[0,2]]);R=rad(P);q=r/R;h=1.8*(1-np.minimum(q,1.3)**2)-.5*np.maximum(q-.7,0)
    d=np.stack([(np.abs(P[:,1]-h)-.24)*.55,(r-R)*.6],-1);return np.minimum(d.max(-1),0)+ln(np.maximum(d,0))-.10
def lp(P):
    r=ln(P[:,[0,2]]);a=np.arctan2(P[:,0],P[:,2]);k=np.round(a/(2*np.pi/N5))*(2*np.pi/N5);t=np.abs(a-k)*r;return np.where((t<.15)&(r<4.4),0,-1)
lf=Mat('MG',share=(.3,.7),line='M',pattern=lp,subs=(vein,))
gold=Mat('EY',share=(.3,.7),line='E');gr=Mat('EVH',share=(.12,.62,.26),line='E',gloss=.2)
s=Scene(yaw=0,pitch=16)
s.add(at(leaf,0,3.7,0),lf);s.add(at(ball(.7),0,6.0,0),gold)
s.add(cyl(.5,3.4),gold)
s.add(at(cyl(4.5,.36,.12),0,-3.3),Mat('RP',share=(.4,.6),line='R'));s.add(at(cyl(4.0,.3,.12),0,-2.9),Mat('RP',share=(.2,.8),line='R'))
for x,z,k in((0,3.0,1.24),(-3.2,-.6,1.12),(3.2,-.6,1.12)):
    s.add(cap((x,-2.8,z),(x,4.4,z),.18),gold)
    for y,n,r in((1.35,3,.55),(.55,5,1.0),(-.25,4,.72),(-1.0,1,.0)):
        for i in range(n):
            a=2*math.pi*(i+(.5 if n!=4 else .0))/n;s.add(at(ball(.64*k),x+r*k*math.sin(a),y*k+.1,z+r*k*math.cos(a)),gr)
    s.add(at(ell(.75,.16,.4),x+.45,2.05*k+.1,z+.3,rz=20),Mat('MG',line='M'))
# the cells gone over by hand
ART="""
 0 ...................EYYE...................
 1 ..................EYYYYE..................
 2 ...............MMMEYYYYEMMM...............
 3 ..........MMMMMMMMEYYYYEMMMMMMMM..........
 4 ......MMMMGGGMMGGGMEYYEMGGMMMGGMMMMM......
 5 ....MMGGGGLMMGGGGMGGEEGGMGGGMMMLGGGMMM....
 6 ...MGGGLLLMGGGGGLMGGLLGGMLGGGGMMLLLGGMM...
 7 ..MGGLLLMMGGLGGLMGGGLLGGGMLGGLGMMMLLLGMM..
 8 .MGLLLGMGGLLLLLMGGGLLLLGGGMLLLLLGGMGLLLMM.
 9 .MGLGGGMGLGGGLGMGGLGLLGLGGMGLGGGLGMGGGLMM.
10 .MGGGGGMGGGGLLGMGLGGLLGGLGMGLLGGGGMGGGGMM.
11 ..MMMGGMGGGLGLGGLGGGLLGGGLGGLGLGGMMGMMMM..
12 .....MMMGGLGGLGGGGGLLLLGGGGGLGGLGMMMM.....
13 ...EEEEMGLGGGLGGGGLGLLGLGGGGLGGGLMMEEEE...
14 ..EEHHEEMGGGGGMGGGLGLLGLGGGMGGGGMMEEHHEE..
15 ..EHHVVHHMMGGGGMMGGGLLGGGMMGGGMMMVVHHVVE..
16 .EEHVVVHVVVMMMM..MMMGGMMM..MMMMHVVVHVVVEE.
17 EEHHEVEEVEHHEE...EEEMMEEE...EEHHEVEEVEHHEE
18 EHHVVEHHEHHVVE..EHVVEEHVVE..EHHVVEHHEHHVVE
19 EHVVVHHVVHVVVE.EHHHVEHHHVVE.EHVVVHHVVHVVVE
20 EEVVEHVVVEVVEE.EEHHVEEHHVVE.EEVVEHVVVEVVEE
21 .EEEHEVVEHEEE.EEEEVEEEEVEEEE.EEEHEVVEHEEE.
22 ..EHHVVHHVVE.EHHVVEVHVVEHHVVE.EHHVVHHVVE..
23 ..EHVVVHVVVE.EHHHVEHHHVEHHHVE.EHVVVHVVVE..
24 ..EEVEHHEVEE.EVHVVVHHVVVVHVVE.EEVEHHEVEE..
25 ...EEHHVVEE..EVVVEEVVVVEEVVVE..EEHHVVEE...
26 ....EHVVVE....EEEHEVVVVEVEEE....EHVVVE....
27 ....EEVVEE.....EHHHEEEEHVVE.....EEVVEE....
28 .....EEEE......EVHHVEEHHVVE......EEEE.....
29 .....EYYE......EVVVEEEEVVVE......EYYE.....
30 .....EYYE.EEEEEEEVEHHVVEVEEEEEEE.EYYE.....
31 .....EYYEEPPPPPPPEEHHHVEEPPPPPPPEEYYE.....
32 ...EEEYYEPPPPPPPPPEVHVVEPPPPPPPPPEYYEEE...
33 ..EPPEYYEPPPPPPPPPEVVVVEPPPPPPPPPEYYEPPE..
34 .EPPPPEERRPPPPPPPPPEEEEPPPPPPPPPPPEERRPPE.
35 .EPPPRRRRRRPPPPPPPPEYYEPPPPPPPPPPRRRRRRPE.
36 .ERPPPPPPPPPPPPPPPPEYYEPPPPPPPPPPPPPPPPRE.
37 .ERRRRPPPPPPPPPPPPPEYYEPPPPPPPPPPPPPRRRRE.
38 ..ERRYYRRRRPPPPPPPPPEEPPPPPPPPPRRRRYYRRE..
39 ...EEYYRRRYYRRRYYRRRYYRRRYYRRRYYRRRYYEE...
40 .....EEERRYYRRRYYRRRYYRRRYYRRRYYRREEE.....
41 ........EEEEEEEEEEEEEEEEEEEEEEEEEE........
"""
if __name__=='__main__': run('P0879',s,40,40,art=ART)
