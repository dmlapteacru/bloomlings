import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=14,pitch=14)
plum=Mat('EVH',share=(.14,.72,.14),line='E',gloss=.3)
s.add(at(melt(.25,at(ell(2.3,2.7,2.0),-.45,0,0),at(ell(2.3,2.65,2.0),.45,0,0)),-1.1,.2,-.8,rz=8),plum)
# the cut half in front, face to the viewer
H=dict(x=1.2,y=-.85,z=1.15,rz=-20,ry=14)
half=cut(ell(2.05,2.45,1.5),at(box(4,4,4),0,0,4.35))
s.add(at(half,**H),plum)
s.add(at(at(ell(1.86,2.25,.14),0,0,.36),**H),Mat('OY',share=(.3,.7),line='E'))
s.add(at(at(ell(.95,1.25,.55),0,-.1,.45),**H),Mat('EA',share=(.35,.65),line='E'))
s.add(tube([(-.7,2.6,-.5),(-.5,3.4,-.5),(-.1,3.9,-.5)],.28),Mat('EA',line='E'))
leaf=Mat('MGL',share=(.35,.5,.15),line='M')
s.add(at(ell(1.55,.8,.3),1.3,3.3,-.4,rz=18),leaf)
s.add(at(ell(1.35,.7,.3),-1.85,3.25,-.6,rz=-25),leaf)
# --- the cells gone over by hand (painted with e1_p1164.py, then retouched) ---
ART="""
 1 ................EE..............
 2 ...............EAAE..MMMMMMMMMM.
 3 ..MMMMMM......EAAAEMMGGGGGGGGGGM
 4 .MGGGGGGMM...EAAAEMGGGGGGGGYYGMM
 5 MMGGGGGGGGM..EAAEMGGGGGGGYYGGMMM
 6 .MMGYYGGGGGMEAAAMGGGGGGYYGGGMMM.
 7 .MMMGGYYGGGGMAAAMGGGGYYGGGGMMM..
 8 ..MMMGGGYYGGGMAMMGGYYGGGGMMMM...
 9 ...MMMMMGMYYMMAMMMMMMMMMMMMM....
10 ....MMMMMMMMMMAAMMMMMMMMMMM.....
11 .....MMMMMMMMAAAEMMMMMMMM.......
12 .....EHHMHHHHEEEVVVEEEEE........
13 ....EHHHHHHVVVEHVEEVVVVVEE......
14 ...EHHHHHVVVVVEEEHVEEEEEVVE.....
15 ...EHHHHVVVVVEEHVEECCCYYEEVE....
16 ..EHHHCCVVVVVEEHECCCCCYYYYEVE...
17 ..EHHCCVVVVVVEHECCCCYYYYYYOEVE..
18 .EHHHCVVVVVVVEHECCYYOOOOYYYOEVE.
19 .EHHHVVVVVVVEHECCYYOAAAAOYYOEVE.
20 .EHHHVVVVVVVEHECCYOAAAAAEOYYOEVE
21 .EVHHVVVVVVVEHECYYOACCAAEEOYOEVE
22 .EVHHVVVVVVVEHECYOAACAAAAEOYOOEE
23 .EVHHVVVVVVVEHEYYOAAAAAAAEOYOOEE
24 .EVVHVVVVVVVEHEYYYOAAAAAEEEOOOEE
25 .EVVVVVVVVVVEHEYYYOAAAAAEEEOOOEE
26 ..EVVVVVVVVVVEHEYYOAAAAEEEOOOOEE
27 ..EVVVVVVVVVVEHEYYYOEEEEEEOOOEVE
28 ...EVVVVVVVVVVEHEYYYOEEEEOOOOEE.
29 ....EVVVVVVVVVEHVEYYYOOOOOOOEVE.
30 ....EEVVVVVVVVVEHVEOOOOOOOOEVE..
31 .....EEEVVVVVVVVEHVEOOOOOOEVE...
32 .......EEEEEEEEEEEEVEEEEEEVE....
33 .........EEEEEEEE..EEEVVEEE.....
34 ......................EE........
"""
run('P1164',s,31,31,art=ART)
