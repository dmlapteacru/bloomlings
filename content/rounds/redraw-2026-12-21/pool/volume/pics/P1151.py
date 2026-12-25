"""P1151: an open round compact, turned three-quarter: the mirror in the lid, the purple powder in the base, a gold hinge."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-30,pitch=33)
_add=s.add;s.add=lambda f,m:_add(at(f,y=-2.2,s=.8),m)                              # into the field of view
pink=Mat('RPK',share=(.27,.58,.15),line='R');cream=Mat('KC',share=(.3,.7),line='O');gold=Mat('OY',share=(.4,.6),line='R')
pow_=Mat('VH',share=(.45,.55),line='V');glass=Mat('SC',share=(.8,.2),line='S')
s.add(at(cut(cyl(3,.70,.38),at(cyl(2.52,.3,.05),0,.62,0)),0,0,0),pink)
s.add(at(cut(cyl(2.55,.12,.04),at(cyl(1.98,.3),0,.2,0)),0,.43,0),cream)
s.add(at(turned([(1.9,0),(1.9,.2),(1.2,.34),(.1,.4)],.05),0,.17,0),pow_)
LX=-12;L=dict(x=0,y=.72,z=-2.95,rx=LX)
def lid(f,x=0,y=0,z=0): return at(at(f,x,y+3.0,z),**L)
s.add(lid(cut(cyl(3,.48,.30,axis='z'),at(cyl(2.52,.3,axis='z'),0,0,.48))),pink)
s.add(lid(cut(cyl(2.55,.10,.04,axis='z'),at(cyl(2.15,.3,axis='z'),0,0,0)),z=.30),cream)
s.add(lid(cyl(2.2,.08,axis='z'),z=.20),glass)
s.add(at(cyl(.40,1.0,.12,axis='x'),0,.72,-3.0),gold)
s.add(at(box(.55,.36,.2,.14),0,.1,3.0),gold)
# --- painted in cells after the model ---
from set01 import P as Canvas
import numpy as np
p=Canvas(41,44);X,Y=p.X,p.Y
def hull(cx,cy,rx,ry,dx,dy,a=0):
    m=p.ell(cx,cy,rx,ry,a)
    for q in np.linspace(0,1,10): m=m|p.ell(cx+dx*q,cy+dy*q,rx,ry,a)
    return m
# the lid: a disc leaning back, its thickness at the right
LC=(23.0,12.6);LA=-8
side=hull(*LC,11.2,11.4,2.8,.6,LA);face=p.ell(*LC,11.2,11.4,LA)
p.rim(side,'E');p.put(side,'R');p.put(face,'P')
p.put(face&~p.ell(LC[0]+1.0,LC[1]+1.2,11.2,11.4,LA),'K')
p.put(p.ell(*LC,9.0,9.3,LA),'R')
well=p.ell(LC[0]+.2,LC[1]+.2,8.8,9.0,LA)
p.put(well&p.ell(LC[0]+.6,LC[1]+.6,8.6,8.8,LA),'C')
glass=p.ell(LC[0]+.4,LC[1]+.4,7.1,7.4,LA);p.put(glass,'S')
p.put(glass&~p.ell(LC[0]-.9,LC[1]-1.0,7.1,7.4,LA),'H')
g2=p.ell(LC[0]+.4,LC[1]+.4,6.1,6.4,LA);D=(X-LC[0])+(Y-LC[1])
p.put(g2&(D>-6.6)&(D<-2.4),'C');p.put(g2&(D>-.6)&(D<1.4),'C')
# the base: a drum seen from above
BC=(15.0,29.6);RX,RY=14.0,7.6;TH=4.0
drum=hull(*BC,RX,RY,0,TH);top=p.ell(*BC,RX,RY)
# the hinge first: behind the base, before the lid
p.rim(drum,'E');p.put(drum,'P');p.put(drum&~p.ell(BC[0]-4.5,BC[1]+TH-1.6,RX,RY+.2),'R');p.put(drum&p.ell(BC[0]-7.0,BC[1]+3.6,5.6,4.6)&~p.ell(BC[0]-6.0,BC[1]+1.9,7.2,5.6),'K')
p.put(top,'P');p.put(top&~p.ell(BC[0]+1.0,BC[1]+1.0,RX,RY),'K')
p.put(p.ell(BC[0],BC[1]-.1,11.7,6.0),'R')
p.put(p.ell(BC[0]+.1,BC[1]+.35,11.5,5.7),'C')
pan=p.ell(BC[0]+.1,BC[1]+.4,9.0,4.3);p.put(pan,'V');p.put(p.ell(BC[0]+.6,BC[1]+1.0,8.6,3.8)&pan,'H')
# the hinge, a gold barrel on the back rim; the clasp in front
p.lay(16,20,"""
.EEEEEEEEE.
EYCCEYYEYYE
EYYYEYYEYYE
.EEEEEEEEE.""")
p.lay(6,36,"""
.EEEEE.
EYCCYYE
EYYYYYE
.EEEEE.""")
# --- the cells gone over by hand ---
ART="""
 0 ....................EEEEE.............
 1 ..................EEKKKKKEEEE.........
 2 ................EEKKKKKPPPPRREE.......
 3 ...............EKKKPPRRRRPPPPRRE......
 4 ..............EKKPRRRCCCRRRPPPRRE.....
 5 .............EKKPRRCCCCCCCRRPPPRRE....
 6 .............EKPRRCCSSSSSCCCPPPRRRE...
 7 ............EKKRRCSSSSSSSSSCCPPPRRE...
 8 ............EKPRCCSSSSSCCCSHCCPPRRRE..
 9 ...........EKKRRCSSSSSCCCSSHHCPPPRRE..
10 ...........EKPRCCSSSSCCCSSCSHCCPPRRRE.
11 ...........EKPRCSSSSCCCSSCSSHCCPPRRRE.
12 ...........EKPRCSSSCCCSSCSSSHCCPPRRRE.
13 ...........EKPRCSSCCCSSCSSSSHCCPPRRRE.
14 ...........EKPRCSSCCSSCSSSSSHCCPPRRRE.
15 ...........EKPRCCSSSSCSSSSSHHCCPPRRRE.
16 ...........EKPPRCSSSSSSSSSHHHCPPPRRRE.
17 ............EPPRCCSSSSSSSHHHCCPPRRRE..
18 ............EPPPRCCSSSSHHHHCCPPPRRRE..
19 .............EPPPRCCHHHHHHCCPPPRRRE...
20 ..............EPPEEEEEEEEEECPPPRRRE...
21 ..........EEEEEEEYCCEYYEYYEPPPRRRRE...
22 .......EEEKKKKKKEYYYEYYEYYEPPRRREE....
23 .....EEKKKKPPPPPPEEEEEEEEERRRRRE......
24 ...EEKKKPRRRCCCCCCRRRPPPPEEEEEE.......
25 ..EKKKPRRCCCCCCCCCCCCRRRPPPE..........
26 .EKKPRRCCCVVVVVVVVVCCCCRRPPE..........
27 .EKPRRCCVVVHHHHHHHHHHCCCRRPPE.........
28 EKKPRCCVVHHHHHHHHHHHHHHCCRPPE.........
29 EKPRCCVVHHHHHHHHHHHHHHHKCCPPE.........
30 EKPRCCVHHHHHHHHHHHHHHHHKCCPPE.........
31 EKPPCCCHHHHHHHHHHHHHHHKKCCPPE.........
32 EKPPPCCCHHHHHHHHHHHHKKKCCPPRE.........
33 EPKPPPCCCCHHHHHHHKKKCCCCPPPRE.........
34 EPPKKPPPCCCCCCCCCCCCCCPPPPRRE.........
35 EPPPKKKPPPPPCCCCCCPPPPPPRRRRE.........
36 .EPPPEEEEEEKKKPPPPPPPPRRRRRE..........
37 .EPPPEYCCYYEPPPPPPPPRRRRRRRE..........
38 ..EPPEYYYYYEPPPPPPRRRRRRRRE...........
39 ...EEREEEEERPPPPRRRRRRRRRE............
40 .....EERRRRRRRRRRRRRRREEE.............
41 .......EEEEEEEEEEEEEEE................
"""
if 'show' in sys.argv: p.show()
else: run('P1151',s,38,40,art=ART)
