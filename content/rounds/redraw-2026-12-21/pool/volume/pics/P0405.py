"""P0405: a round golden compass whose red needle points not to the north but to an ice-cream cone."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=24,pitch=14)
gold=Mat('AOY',share=(.2,.34,.46),line='E',gloss=0)
TIL=dict(rx=-8)
tick=Mat('A',line='A')
def pat(P):
    a=np.degrees(np.arctan2(P[:,0],P[:,1]))%90;d=np.hypot(P[:,0],P[:,1]);r=np.full(len(P),-1)
    r[(d>1.45)&(d<1.95)&((a<7)|(a>83))]=0
    return r
dial=Mat('ZC',share=(.22,.78),line='A',pattern=pat,subs=(tick,))
red=Mat('ER',share=(.35,.65),line='E');blu=Mat('NB',share=(.4,.6),line='N')
s.add(cut(cyl(2.75,.62,.22,axis='z'),at(cyl(2.12,.5,0,axis='z'),0,0,.62)),gold)
s.add(at(cyl(2.14,.12,0,axis='z'),0,0,.2),dial)
A=-42
def pt(poly): return at(at(plate(poly,.12,.04),0,0,.62),rz=A)
s.add(pt([(-.52,0),(0,1.95),(.52,0)]),red);s.add(pt([(-.52,0),(0,-1.95),(.52,0)]),blu)
s.add(at(ball(.27),0,0,.72),gold)
# the ice cream: a waffle cone with its tip at the needle's end, tilted along the needle
T=lambda f:at(f,2.5,2.55,1.0,rz=-30)
waf=Mat('AO',share=(.3,.7),line='E')
s.add(T(at(cone(.12,.92,1.15,.08),0,-.9,0)),waf)
sc=Mat('RPK',share=(.2,.58,.22),line='E')
s.add(T(melt(.25,at(ell(1.18,1.05,1.1),0,.95,0),*[at(ball(.36),.82*math.sin(a),.28,.82*math.cos(a)) for a in np.linspace(0,2*math.pi,7)[:-1]])),sc)
s.add(T(at(ball(.4),.1,2.15,0)),Mat('ER',share=(.3,.7),line='E'))
# --- painted in cells after the model: the case a turned disc with its side at the right, the cone tilted along the needle ---
from set01 import P,finish
import numpy as np
p=P(40,40);X,Y=p.X,p.Y;xi,yi=X.astype(int),Y.astype(int)
nx,ny=13,25;cx,cy,rx,ry=13.1,25.5,12.1,12.1                              # the hub's cell; the case's face
face=p.ell(cx,cy,rx,ry);case=face
for q in np.linspace(0,1,8): case=case|p.ell(cx+3.0*q,cy,rx,ry-.1*q)
p.put(case,'O');p.put(case&(Y>cy+.45*(X-cx-6)+3.5),'A')
# the rim: light above and at the left, darker below at the right, its inner wall the other way round
p.put(face,'Y');p.put(face&~p.ell(cx-2.0,cy-2.4,rx+.7,ry+.7),'O')
dx,dy=nx+.5,ny+.5
p.put(p.ell(dx,dy,9.4,9.4),'A')
dial=p.ell(dx,dy,8.4,8.4);p.put(dial,'C');p.put(dial&~p.ell(dx+1.3,dy+1.5,8.4,8.4),'Z')
p.rim(case,'E')
p.put(p.arc(cx,cy,rx-1.5,ry-1.5,192,248,1.3),'C',on=face)
# the four marks, clear of the ring
for x,y,w,h in ((nx-1,ny-7,3,2),(nx-1,ny+6,3,2),(nx-7,ny-1,2,3),(nx+6,ny-1,2,3)): p.g[y:y+h,x:x+w]='A'
# the needle: a slim rhombus along the diagonal, each half with its lit side
for y in range(40):
    for x in range(40):
        a,q=(x-nx)-(y-ny),(x-nx)+(y-ny);k=abs(a)
        if k<=11 and abs(q)<=(2 if k<6 else 1 if k<10 else 0): p.g[y,x]=('R' if q>=0 else 'P') if a>0 else ('N' if q>0 else 'B')
p.lay(nx-1,ny-1,"YYY YYO YOO")
# the ice cream, standing where the needle points
cone=p.poly([(24.4,12.5),(35.6,12.5),(29.2,24.6),(27.2,24.6)])
p.rim(cone,'E');p.put(cone,'Y')
p.put(cone&p.poly([(32.4,12),(37,12),(30,25),(28.6,25)]),'O')
p.put(cone&(((xi+yi)%6==45%6)|((xi-yi)%6==13%6)),'A')
p.put(p.poly([(23,12),(37,12),(37,14.2),(23,14.2)])&cone,'A')
p.lay(22,1,"""
.....EEEEEE.....
...EEPPPPPPEE...
..EPPPPPPPPPPE..
.EPPCCCPPPPPPPE.
.EPCCCCPPPPPPRE.
EPPCCCPPPPPPPRRE
EPPCCPPPPPPPPRRE
EPPPPPPPPPPPPRRE
EPPPPPPPPPPPRRRE
ERPPPPPPPPPRRRRE
ERRPPPPPPRRRRRRE
ERRREPRRRREERRRE
.EEE.ERRRE..EEE.
......EEE.......""")
# --- the cells gone over by hand ---
ART="""
 1 ............................EEEEEE......
 2 ..........................EEPPPPPPEE....
 3 .........................EPPPPPPPPPPE...
 4 ........................EPPCCCPPPPPPPE..
 5 ........................EPCCCCPPPPPPRE..
 6 .......................EPPCCCPPPPPPPRRE.
 7 .......................EPPCCPPPPPPPPRRE.
 8 .......................EPPPPPPPPPPPPRRE.
 9 .......................EPPPPPPPPPPPRRRE.
10 .......................ERPPPPPPPPPRRRRE.
11 .......................ERRPPPPPPRRRRRRE.
12 .......................ERRREPPRRREERRRE.
13 .........EEEEEEEEEEEEE..EEEAERRREAAEEE..
14 .......EEYYYYYYYYYYOOOEE.EAAAEEEAAAAE...
15 ......EYYCCYYYYYYYYYYOOOEEYYYAYAOOOE....
16 .....EYCCCYYAAAAAYYYYYOOOEYYYYAYOOE.....
17 ....EYCCYYAAZZZZZAAYYYYOOOEYYAYAOOE.....
18 ...EYCCYAAZZZAAAZZZAAYYYOOEYAYYOAE......
19 ...EYCYAAZZZCAAACCCCAAYYOOEAYYYOOE......
20 ..EYCCYAZZCCCCCCCCPRCAYYYOEYAYYOE.......
21 ..EYCYAZZCCCCCCCCPRRCCAYYOEYYAYAE.......
22 .EYCCYAZZCCCCCCPPRRCCCAYYOOEYYAE........
23 .EYCYAZZCCCCCCPPRRCCCCCAYOOEYAYE........
24 .EYYYAZAACCCCYYYRRCCAACAYOOEAYE.........
25 .EYYYAZAACCCBYYORCCCAACAYOOOEE..........
26 .EYYYAZAACCBBYOOCCCCAACAOOOOOE..........
27 .EYYYAZCCCCBBNNCCCCCCCCAOOOOOE..........
28 .EYYYYAZCCBBNNCCCCCCCCAOOOOOOE..........
29 ..EYYYAZCBBNCCCCCCCCCCAOOOOOOE..........
30 ..EYYYYACBNCCCCCCCCCCAOOOOOOE...........
31 ...EYYYAACCCCAAACCCCAAOOOAOOE...........
32 ...EYYYYAACCCAAACCCAAOOOAAAE............
33 ....EYYYYYAACCCCCAAOOOOAAAE.............
34 .....EYYYYYYAAAAAOOOOOAAAE..............
35 ......EOOYYYYYYOOOOOOAAAE...............
36 .......EEOOOOOOOOOOAAAEE................
37 .........EEEEEEEEEEEEE..................
"""
run('P0405',s,31,31,art=ART)
