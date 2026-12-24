import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-24,pitch=16)
yel=Mat('AOY',share=(.18,.3,.52),line='E',gloss=.3)
leg=cone(1.45,1.7,2.0,.2)
s.add(melt(.5,at(leg,.6,.6,0),at(ell(1.5,1.35,1.55),.5,-1.4,0),at(ell(2.0,1.25,1.5),-1.1,-1.75,.25,ry=14)),yel)
s.add(melt(.2,at(ell(2.35,.45,1.75),-1.0,-2.75,.2,ry=14),at(ell(1.75,.45,1.75),.6,-2.75,0)),Mat('EA',share=(.55,.45),line='E'))
s.add(at(torus(1.6,.42,axis='y'),.6,2.65,0),Mat('OYC',share=(.3,.55,.15),line='E'))
s.add(at(cyl(1.4,.15),.6,2.5,0),Mat('E',line='E'))
g=Mat('MG',line='M')
s.add(tube([(.6,2.4,0),(.5,3.7,.1),(.55,4.9,.3)],.3),g)
s.add(at(ell(1.25,.55,.35),-.6,3.55,.4,rz=-28),g)
s.add(at(ell(1.25,.55,.35),1.75,3.7,.3,rz=30),g)
pk=Mat('RPK',share=(.2,.6,.2),line='E')
for k in range(5):
    a=math.radians(k*72+90)
    s.add(at(ell(.85,.85,.4),.5+.95*math.cos(a),5.4+.95*math.sin(a),.35),pk)
s.add(at(ball(.62),.5,5.4,.75),Mat('OY',line='A'))
# --- the cells gone over by hand (painted with e1_p0070.py, then retouched) ---
ART="""
 1 ...............RPPPPPR.........
 2 .............RRRPCCPPRRR.......
 3 ............RPPPRPPPRPPPR......
 4 ...........RPPPPPRRRPPPPPR.....
 5 ..........RCCPPPRYYYRPPPPRR....
 6 ..........RPPPPRYCCYORPPPRR....
 7 ..........RPPPRRYCYYORRPPRR....
 8 ..........RPPRPRYYYYORPRRRR....
 9 ...........RRPPRYYYYORPRRR.....
10 ............RPPROOOOORPPR......
11 ...........RPPPPRRRRRPPPRR.....
12 ...........RPPPPPPRRPPPRRR.MMM.
13 .......MMM..RPPPPRRRPPRRRMMGGGM
14 ......MGGGMMMRRRRRRRRRRRGGGGGGM
15 ......MGGMGGGGRRRRGRRRRGGMMMGMM
16 ......MMGMMMMGGGMGGMMGMMMMGGMM.
17 .......MMGGGGMMMGMGMMMMGGGMMM..
18 ........MMMGGGGGGGMMMMMMMMMM...
19 .........MMMMMMMMMMMMMMMMME....
20 .........EEMMMMMMMGGMEEOOOYEE..
21 ........EYCOEEEEEMGGMEEEEEOYYE.
22 ........EOCOEEEEEMGGMEEEEEOOOE.
23 ........EOOOOOOEEEMMEEEOOOOOOE.
24 .........EEOOOOOOOOOOOOOOOOEE..
25 ..........EEEOOOOOOOOOOOOEEAE..
26 ..........EYYEEEEEEEEEEEEAAAE..
27 ..........EYYCCYYYYYYYOOOAAAE..
28 ......EEEEEYYCCYYYYYYYOOOAAAE..
29 ....EEYYYYYYYCCYYYYYYYOOOAAAE..
30 ...EYYYYYYYOOCYYYYYYYYOOOAAAE..
31 ..EYYYYYYYYCCOOYYYYYYYOOOAAAE..
32 .EYYYYCCCCCCCYYOYYYYYYYYYAAAE..
33 .EYYYCCCCYYYYYYYYYYYYYYYYAAAAE.
34 .EYYYYYYYYYYYYYYYYYYYYYYYAAAAE.
35 EYYYYYYYOOOOOOOOOOOOOOOOOAAAAE.
36 EEEEEEEEEEEEEEEEEEEEEEEEEEEEE..
37 EAAAAAAAAAAAAAAAAAAAAAAAAAAAE..
38 EEEAAAAAAAAAAAAAAEEEEEEEAAAAE..
39 .EEEEEEEEEEEEEEEEEEEEEEEEEEEE..
40 ...EEEEEEEEEEEEEE.......EEEE...
"""
run('P0070',s,29,35,art=ART)
