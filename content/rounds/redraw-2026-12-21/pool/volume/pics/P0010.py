"""P0010: a small friendly dragon sitting on a thick red book."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
import numpy as np
s=Scene(yaw=-24,pitch=18)
sk=Mat('MGL',share=(.27,.60,.13),line='M');bel=Mat('ZC',share=(.3,.7),line='Z');pk=Mat('P',line='M');eye=Mat('E',line='E')
red=Mat('ER',share=(.25,.75),line='E');pg=Mat('ZC',share=(.3,.7),line='Z');gd=Mat('Y',line='E')
# book
s.add(box(3.6,.28,2.5,.12),red) if False else None
s.add(at(box(3.55,.25,2.45,.1),0,.25,0),red);s.add(at(box(3.35,.45,2.25,.05),.1,.9,0),pg,);s.add(at(box(3.55,.25,2.45,.1),0,1.55,0),red)
s.add(at(box(.3,.85,2.45,.15),-3.45,.9,0),red)
# body, belly
s.add(at(ell(1.85,1.9,1.6),.2,3.35,-.1),sk);s.add(at(ell(1.2,1.5,.6),.2,3.15,1.25,rx=-8),bel)
# head
s.add(at(ell(2.35,2.0,1.9),-.1,6.35,.25),sk)
s.add(at(ell(1.45,.95,.9),-.1,5.55,1.85),sk)
for x in(-.55,.35): s.add(at(ball(.17),x,5.85,2.68),Mat('M',line='M',small=True))
for x in(-1.25,1.05):
    s.add(at(ell(.55,.68,.3),x,6.85,1.95,ry=x*14),eye)
    s.add(at(ball(.22),x-.18,7.12,2.28),Mat('C',line='C',small=True))
for x,r in((-1.3,22),(1.2,-22)): s.add(cap((x,7.8,0),(x*1.35,9.3,-.3),.48,.16),bel)
for x in(-1,1): s.add(at(ell(.9,.45,.35),x*2.45,6.6,-.2,rz=x*28),sk)
# wings
for x in(-1,1):
    w=plate([(0,0),(.7,2.3),(2.4,2.9),(2.2,1.7),(2.5,.9),(1.6,1.0),(1.5,.0)],.2,.1)
    s.add(at(w,x*1.2,3.5,-1.2) if x>0 else at(lambda P,w=w:w(P*np.array([-1,1,1])),-.9,3.5,-1.2),pk)
# paws
for x in(-1,1):
    s.add(at(ell(.95,.75,1.0),.2+x*1.55,2.45,1.0),sk)
    s.add(cap((.2+x*1.3,4.2,.9),(.2+x*.55,3.4,1.75),.45,.45),sk)
# tail
s.add(tube([(1.6,2.6,-.8),(3.0,2.3,.4),(2.6,2.2,1.9),(1.2,2.2,2.3)],.65,.3),sk)
s.parts=[(at(f,0,-4.7*1,0,s=1),m,k) for f,m,k in s.parts]
# --- the cells gone over by hand (painted with e3_p0010.py, then retouched) ---
ART="""
 1 ...........EE............EE...........
 2 ..........ECZE..........ECZE..........
 3 ..........ECZEMMMMMMMMMECCZE..........
 4 .........ECCMMLLGGGGGGGMMCZE..........
 5 .........EMMLLLLLLLLGGGGGMMZE.........
 6 .........MLLLLLLLLGGGGGGGGMM..........
 7 ..MMM...MLLLLLLLLGGGGGGGGGMMM...MMM...
 8 .MMGGMMMLEEEELLLGGGGGEEEEGGMMMMMGGMM..
 9 .MMGGGGMECCEEELGGGGGECCEEEGMMMGGGGMM..
10 ..MGGGMGECCEEEGGGGGGECCEEEGMMMMGGGM...
11 ..MGGGMGEEEEEEGGGGGGEEEEEEGMMMMGGGM...
12 EMMMMMMGEEEECEGGGGGGEEEECEGMMMMMMMMME.
13 PMMMMMMGGEEEELLLLLLGGEEEEGMMMMMMMMMMPE
14 ERMMMMMGGGLLLLLLLLLLGGGGGGMMMMMMMMMRE.
15 EPPRRRPPGLLMMLLLLLMMLGGGGMPPPMPRRRPPE.
16 EPPPPRRMLLLMMLLLLLMMLGGGMMMMMMRRPPPPE.
17 EPPPPPPPLLLLLLLLLLLLGGGMMMMMMPPPPPPPE.
18 EPPPPPPPPLLLLLLLLLLGGGMMMMMMPPPPPPPPE.
19 EPPPPPPPPRLLELLLLGGEGMMMMMMRPPPPPPPPE.
20 PPPPPPPPPMGGGEEEEEEMMMMMMMRPPPPPPPPPPE
21 EEEEPPPPMGGGGMMMMMMMMMMGGGMPPPPPPEEEE.
22 ...EPPPPMGGGGMCCCCCGGMGGGMMPPPPPPE....
23 ...EPPPPMMGGGMCCCCCZGMGGGMMMMMMPPE....
24 ...EPEEEPMGGGMMMCMMMMGGGMMMLLLLMME....
25 ....E...EMGGGGGGMGGGGGGGMLLGGGGLLM....
26 .........MMMGGGGMGGGGGGMMGGGGGGGGLM...
27 .....EEMMLMMMMMMMMMMMMMMGGGGGGGGGGLM..
28 ....ERMLLLGGMMMMZMMMMMMMGGMMMMMGGGGM..
29 ...ERRMLGGGGGGMMCCZGEEMMMMMMMMLGGGGM..
30 ..ERRRMLGGGGGGMMZZZELLELLLLLLLGGGGMRE.
31 .EPPPPMLGCGCMCMMZEELLLEGGGGGGGGGGMEEE.
32 .ERRRRRMMMMMMMMMELLLLLEGGGGGGGGGMEEEE.
33 .ERRRCCCCMMMMCCCCEEGGGEGGGGGGMMMZZZZE.
34 .ERRRCCCCCCCCCCCCCCEEGEMMMMMMCZZZZZZE.
35 .ERRRZZZZZZZZZZZZZZZZEZZZZZZZZZZZZEEE.
36 .ERRRRRRRRRRRRRRRZZZZZZZZZZZZZZEEEEE..
37 .ERRRRRRRRRRRRRRRRRRRRRRRRRRRREEEEE...
38 ..EEEEEEEEEEEEEERRRRRRRRRRRRRREEE.....
39 ................EEEEEEEEEEEEEEE.......
"""
run('P0010',s,35,37,art=ART)
