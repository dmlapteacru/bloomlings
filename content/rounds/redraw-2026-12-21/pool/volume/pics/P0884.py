"""P0884: a steel tea ball open on a saucer: a green mound with one pink flower in its lower half, light through the holes of its lid, a golden chain."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
R0=2.3
def holes(P):
    """Round holes in rows along the ball's parallels (y is the ball's own axis), offset row by row."""
    r=np.full(len(P),-1);n=P/np.maximum(ln(P),1e-6)[:,None];la=np.degrees(np.arcsin(np.clip(np.abs(n[:,1]),0,1)));lo=np.degrees(np.arctan2(n[:,0],n[:,2]))
    for i,(L,k) in enumerate(((16,14),(36,12),(56,8),(76,4))):
        st=360/k;d=((lo+(i%2)*st/2+st/2)%st-st/2)*np.cos(np.radians(L));r[np.hypot(d,la-L)<5.2]=0
    return r
LID=dict(x=0,y=.1,z=-R0,rx=-98)
lq=local(**LID);O=np.array([0,0,R0])
steel=Mat('DXW',share=(.2,.5,.3),line='D',pattern=holes,subs=(Mat('D',small=True),),gloss=.2)
inner=Mat('DX',share=(.6,.4),line='D',pattern=lambda P:holes(lq(P)-O),subs=(Mat('W',small=True),))
outl=Mat('DXW',share=(.25,.5,.25),line='D');grass=Mat('MGL',share=(.25,.5,.25),line='M');pet=Mat('PK',share=(.35,.65),line='P');yel=Mat('OY',share=(.3,.7),line='A')
gold=Mat('OY',share=(.35,.65),line='E');sau=Mat('PKW',share=(.3,.5,.2),line='R')
s=Scene(yaw=-32,pitch=18)
s.add(both(ball(R0),lambda P:P[:,1]),steel)
s.add(at(torus(R0+.05,.18,'y'),0,0,0),outl)
def mound(P):
    a=np.arctan2(P[:,2],P[:,0]);b=.06*np.sin(a*9);return (ell(2.05,1.15+0,2.05)(P-np.array([0,.0,0]))+b)*.8
s.add(both(mound,lambda P:-P[:,1]-.1),grass)
FX=(-.5,2.45,.7)
s.add(cap((-.1,.8,.3),(FX[0],FX[1],FX[2]-.2),.2),grass)
for k in range(6):
    a=k*60+8;s.add(at(at(ell(.50,.72,.22),0,.86,0),*FX,rx=-12,ry=6,rz=a),pet)
s.add(at(ell(.52,.52,.34),FX[0],FX[1],FX[2]+.15),yel)
s.add(at(ell(.65,.28,.16),.65,1.55,.75,rz=30),grass)
s.add(at(cut(both(ball(R0),lambda P:-P[:,1]),ball(R0-.22)),0,0,0) if 0 else at(at(cut(both(ball(R0),lambda P:-P[:,1]),ball(R0-.2)),0,0,R0),**LID),inner)
s.add(at(at(torus(R0+.02,.17,'y'),0,0,R0),**LID),outl)
s.add(at(turned([(1.3,0),(2.4,.12),(3.5,.6),(3.4,.67),(2.2,.3)],.05),0,-2.45,0),sau)
top=[(.6,4.7,-2.6),(1.8,4.9,-2.3),(3.1,3.9,-1.2),(3.4,2.1,-.3),(3.2,.3,.5),(3.2,-1.1,1.2)]
import itertools
p=[np.array(q,float) for q in top]
s.add(tube(top,.24),gold)
s.add(at(torus(.5,.17),3.2,-1.65,1.3,ry=32),gold)
ART="""
 0 ...............DDDDDDDDDDDDDDDD...........
 1 .............DDWWWWWWWWDDDDYYYOD..........
 2 ...........DDWWWWWWWWWWWWDYYYYYOD.DDDD....
 3 ........DDDWWWWDDDDDDDDWWDYYDDOODDYYYOD...
 4 .......DKKDWWDDDDDDDDDDDDDYYDDOOYYYYYYOD..
 5 ......DKKKKDDDDDWWDDDWWDDDYYYOOOOYYDDOOD..
 6 .....DKKKKKPDDDDWWDDDWWDDXDOOOODDYYDDOOD..
 7 ..DDDDKKKKKPDDDDDDDDDDDDDXXDDDDXDYYYOOOD..
 8 .DKKKKPKKKPPKKKPDDDDDDDDDXXXXWDXXDOOOOD...
 9 .DKKKKKPYYPKKKKPDDWWDDDWWXXXXWDXXDDDYOD...
10 .DKKKKKYYYYKKKKPPDWWDDDWWXXXXWDXXDDDYODD..
11 .DKKKKYYYYYOKKKPDDDDDDDDXXXXXWDXXDDDYYYOD.
12 .DKKKPYYYYOOKPPPDDDDDDDDXWWXXWDXXDDYYYYYOD
13 ..DDPPKYYOOKPPDDDDDDDWWXXWWXWWDXXDDYYDDOOD
14 ...DKKKKOOKKKKDDDDDDDWWXXXXXWWDDD.DYYDDOOD
15 ..DKKKKKPKKKKKPDDDDDDXXXXXXXWWDDD.DYYYOOOD
16 ..DKKKKKPKKKKPPDGGGGDDDXXXXXWWDD...DOOOOD.
17 ...DKKPPPPKKPPDLLLLLLGGDXXXWWDDD....DYOD..
18 ....DPPDGGDPPDLLLLLLLLLGDDDWDDD.....DYOD..
19 .....DDGGGGDDLLLLLLLLLGGGGDDDD.....DYYYOD.
20 .....DGLLLGGGGGGGGGGGGGGGGDD......DYYYYYOD
21 ...DDLLLLGGGGGGGGGGGGGGGGGGDD.....DYYDDOOD
22 ..DWDLLGGGGGGGGGGGGGGGGGGGGDXD....DYYDDOOD
23 ..DWDGGGGGGGGGGGGGGGGGGGGGGDXD....DYYYOOOD
24 ..DWWDDGGGGGGGGGGGGGGGGGGDDXXD.....DOOOOD.
25 ...DWWWDDDDGGGGGGGGGGDDDDXXXD......DYODD..
26 ...DDWWWWWWDDDDDDDDDDXXXXXXDD......DYODD..
27 ...DXDDWWWWWWWWWWXXXXXXXXDDDD.....DYYYOD..
28 ...DXXXDDDDDDDDDDDDDDDDDDDDDD....DYYYYYOD.
29 ....DXWWWXXXXXXXXXXXXXXXDDDD.....DYYDDOOD.
30 ....DXWWWXDDXXXDDXXXDDXXDDDD.....DYYDDOOD.
31 .....DWWWXDDXXXDDXXXDDXDDDD......DYYYOOOD.
32 .....DXWWXXXXXXXXXXXXXXDDDDDDDDDDDOOOOOD..
33 ..DDDWDXXXXXDDXXXDDXXXDDDDKKKDYYYOODDDD...
34 .DWWWKKDXXXXDDXXXDDXXDDDDKKKDYYYYYOD......
35 DWWKKKKKDDXXXXXXXXXDDDDDPPPKDYYDDOODD.....
36 DWKKKKKPPPDDDDDDDDDDDDPPPPKKDYYDDOODD.....
37 .DKKKKKKPPPPPPPPPPPPPPPPPPKKDYYYOOOD......
38 ..DDPKKKKKKKKKKKKKKKKKKKKKKKKDOOOOD.......
39 ....DPPPPPKKKKKKKKKKKKKKKKKPPPDDDD........
40 .....DDDDPPPPPPPPPPPPPPPPPPPDDDD..........
41 .........DDDDDDDDDDDDDDDDDDD..............
"""
if __name__=='__main__': run('P0884',s,40,40,art=ART)
