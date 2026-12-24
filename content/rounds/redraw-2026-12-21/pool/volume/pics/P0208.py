"""P0208: Kolobok, a round loaf with a smile and three scored cuts on its crust, on a tree stump with rings."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
cutm=Mat('ZC',share=(.35,.65),line='A');crust=Mat('AO',share=(.4,.6),line='A')
R=2.6;C=np.array([0,3.0,.15]);LOC=local(*C,rx=0,ry=0,rz=0)
def pat(P):
    q=LOC(P)/R;r=np.full(len(P),-1)
    # three cuts running over the crown, front to back, a little slanted
    for k in(-.42,0,.42):
        u=q[:,0]-k-.18*(q[:,2]-.3);w=np.abs(u);n=(q[:,1]>.40)&(q[:,2]>-.2)
        t=np.clip((q[:,1]-.52)/.35,0,1)
        r[n&(w<.12)&(q[:,1]>.52)]=1
        r[n&(w<.075)&(q[:,1]>.60)]=0
    return r
bun=Mat('AOY',share=(.12,.30,.58),line='E',pattern=pat,subs=(cutm,crust))
def rings(P):
    d=np.hypot(P[:,0],P[:,2]);r=np.full(len(P),-1);t=P[:,1]>.5
    r[t&(d<2.38)]=0;r[t&(np.abs(d-1.95)<.13)]=1
    return r
wood=Mat('ZC',share=(.35,.65),line='A');ring=Mat('A',line='A')
def bark(P):
    r=rings(P);a=np.degrees(np.arctan2(P[:,0],P[:,2]));return r
stump=Mat('EA',share=(.35,.65),line='E',pattern=bark,subs=(wood,ring))
eye=Mat('J',line='J');cheek=Mat('P',line='P');mouth=Mat('E',line='E')
grass=Mat('MG',share=(.35,.65),line='M')
s=Scene(yaw=-20,pitch=18)
s.add(at(ell(R,R*.95,R),*C),bun)
S0=turned([(2.75,-1.6),(2.6,-1.1),(2.5,.3),(2.55,.62)],.10)
roots=[cap((2.2*math.sin(math.radians(a)),-.9,2.2*math.cos(math.radians(a))),(2.95*math.sin(math.radians(a)),-1.5,2.95*math.cos(math.radians(a))),.5,.36) for a in(-70,-12,48,110,200)]
s.add(melt(.5,S0,*roots),stump)
for sx in(-1,1):
    v=np.array([sx*.37,.2,.92]);v/=ln(v);p=C+v*R*.97
    s.add(at(ell(.36,.50,.22),*p,ry=sx*21,rx=-6),eye)
    v=np.array([sx*.68,-.1,.72]);v/=ln(v);p=C+v*R*.95
    s.add(at(ell(.42,.30,.18),*p,ry=sx*43,rx=8),cheek)
# --- painted in cells after the model: the loaf a true circle, its tones crescents of the same light; the stump's cut top one clear ellipse ---
from set01 import P,finish
import numpy as np
p=P(44,46);X,Y=p.X,p.Y
bx,by,br=20.5,13.5,12.5
tx,ty,rx,ry=20.5,26.4,14.6,6.2
# the trunk: four roots, the ground's edge curved between them
top=p.ell(tx,ty,rx,ry)
side=p.poly([(5.9,26.4),(35.1,26.4),(35.0,31),(35.6,34),(36.6,36.4),(38.6,38.0),(38.4,40.0),(35.4,40.4),(32.4,39.0),(30.4,39.6),(28.6,40.9),(23.6,40.9),(21.4,39.2),(19.4,39.2),(17.4,40.9),(12.4,40.9),(10.8,39.2),(7.6,39.8),(5.6,39.4),(3.4,39.0),(3.0,38.2),(4.0,36.6),(5.4,34),(6.0,31)])
st=side|top
p.put(st,'A')
bark=st&~top
dk=p.poly([(30.6,28),(31.0,33),(32.6,36.0),(35.0,38.4),(39,39.2),(39,42),(33.4,40.6),(30.6,38.0),(28.8,34.5),(28.4,30)])
p.put(dk,'E',on=bark)
for pts,w,c in ((((9.4,30.4),(9.0,34),(6.8,36.8),(3.6,38.4)),2.0,'Z'),(((15.9,35.6),(15.6,37.5),(14.6,39.8)),1.9,'Z'),(((25.0,34.6),(25.1,36)),1.9,'Z'),(((24.9,37.6),(24.6,39.8)),1.2,'Z'),
                (((12.5,33.2),(12.3,36),(10.4,39.6)),1.2,'E'),(((20.5,34.8),(20.5,37),(20.4,40)),1.2,'E'),(((17.6,32),(17.6,34.6)),1.1,'E')):
    p.put(p.line(pts,w),c,on=bark)
p.put(top,'C');p.put(p.ell(tx,ty,rx-1.9,ry-1.2),'Z')
r1=p.ell(tx,ty,rx-3.9,ry-2.3);p.put(r1,'A');p.put(p.ell(tx,ty,rx-5.1,ry-3.2),'Z')
p.put(p.ell(bx+1.2,by+br+.5,6.6,1.7)&top,'E')
p.rim(st,'E')
# the loaf
b=p.ell(bx,by,br,br)
p.put(b,'Y');p.put(b&~p.ell(bx-3.6,by-4.0,br+.4,br+.4),'O');p.put(b&~p.ell(bx-1.5,by-1.7,br+1.0,br+1.0),'A')
p.rim(b,'E')
# three slanting cuts over the crown: the crumb shows in them, the crust curls up along their lower side
for x,y in ((13.9,6.9),(20.0,5.1),(26.5,6.2)):
    k=(x-20)/14;a=np.array((x+1.8+k,y-2.8));c=np.array((x-1.8+k*.4,y+2.5));mid=(a+c)/2+np.array((-.5,-.2))
    p.put(p.shift(p.poly([a,mid+(1.7,.9),c,mid-(1.5,.9)],smooth=6),1,1),'A',on=b)
    p.put(p.poly([a+(.2,-.2),mid+(1.7,1.),c+(-.2,.3),mid-(1.6,1.)],smooth=6),'C',on=b)
# the face, turned a little to the left
for ex in(12,22): p.lay(ex-2,12,""".JJJ.
JCCJJ
JCCJJ
JJJJJ
JJJCJ
.JJJ.""")
p.lay(12,19,"""E........E
EEEEEEEEEE
.EPPPPPPE.
..EPPPPE..
...EEEE...""")
p.lay(9,17,"PP PP");p.lay(25,17,".PPP PPPP .PP.")
# a leaf at the stump's right, a tuft of grass at its left foot
lf=p.poly([(29.8,37.6),(31.6,32.2),(36.4,29.2),(42.0,28.6),(40.8,33.8),(36.6,37.4),(32.4,38.4)],smooth=8)
p.put(lf,'G');p.rim(lf,'M',out=False);p.put(p.line([(29.5,38.2),(35.2,33.9),(38.6,31.3)],1.1),'M',on=lf)
p.lay(0,33,"""....M....
.M..MM...
.MM.MGMMM
MGMMMGMGM
MGGMGGMGM
MGGGGGGGM
.MGGGGGM.
..MMMMM..""")
# --- the cells gone over by hand ---
ART="""
 1 ..................EEEEEEE...................
 2 ................EEYYYYYYYEE.................
 3 ..............EEYYYYYCCYYYYEE...............
 4 .............EYYYYYCCCCAYYYYCE..............
 5 ............EYCCCYYCCCCAYYCCCCE.............
 6 ...........EYCCCCYYCCCAAYCCCCCAE............
 7 ..........EYCCCCAYYCCCAYYCCCCAAOE...........
 8 ..........EYCCCCAYYCAAYYYCCCAAYOE...........
 9 .........EYYCCCAAYYYAYYYYCCAAYYOOE..........
10 .........EYYYCAAYYYYYYYYYYYAYYYOOE..........
11 ........EYYYYYYYYYYYYYYYYYYYYYYOOAE.........
12 ........EYYYYYYYYYYYYYYYYYYYYYYOOAE.........
13 ........EYYYJJJYYYYYYYJJJYYYYYOOOAE.........
14 ........EYYJCCJJYYYYYJCCJJYYYYOOOAE.........
15 ........EYYJCCJJYYYYYJCCJJYYYYOOOAE.........
16 ........EYYJJJJJYYYYYJJJJJYYYOOOOAE.........
17 ........EYYJJJCJYYYYYJJJCJYYYOOOOAE.........
18 .........EPPJJJYYYYYYYJJJYYPPPOOAE..........
19 .........EPPYYYYYYYYYYYYYYPPPPOOAE..........
20 ..........EYYEYYYYYYYYEYYYOPPOOAE...........
21 ..........EYYEEEEEEEEEEYYOOOOOAAE...........
22 ..........EEOOEPPPPPPEOOOOOOOAAEE...........
23 .........ECCEOOEPPPPEOOOOOOOAAECCE..........
24 ........ECCZZEOOEEEEOOOOOOOAAEZZCCE.........
25 .......ECCZZAAEEOOOOOOOOOAAEEAAZZCCE........
26 ......ECCZZAZZZZEEAAAAAAAEEEZZZAZZCCE.......
27 ......ECCZZAZZZZEEEEEEEEEEEEEZZAZZCCE.......
28 ......ECCZZAAZZZZEEEEEEEEEEEZZAAZZCCE.......
29 ......EACCZZAAAZZZZZZZZZZZZZAAAZZCCAE...MMM.
30 ......EAACCCZZZAAAAAAAAAAAAAZZZCCCAAEMMMGGM.
31 ......EAAZZCCCZZZZZZZZZZZZZZZCCCAAAMMGGGGGM.
32 ......EAAZZAACCCCCCCCCCCCCCCCCEEAMMGGGMMGGM.
33 ......EAAZZAAAAAAAECCCCCAAAAAAEEMGGGGMMGGM..
34 .....MAAAZZAAEAAAAEAAAAAAAAAAAEEMGGGMMGGGM..
35 ..M..MMAAZZAAEAAAAEAAEAAAZZAAAEMGGMMGGGGM...
36 ..MM.MGMAMAAAEAAZZAAAEAAAZZAAAEMGMMGGGGM....
37 .MGMMMGMGMAAEEAAZZAAAEAAAZZAAAAMMMGGGMM.....
38 .MGGMGGMGMAAEAAAZZAAAEAAAZAAAAAMMMMMMAAE....
39 .MGGGGGGGMAEEAAZZAAAAEAAAZAAAAAAEEEEEAAAE...
40 ..MGGGGGMAEEAAAZZAAAEEEAAZAAAAAAEAAAAAAE....
41 ...MMMMMEE..EAAZAAAE...EAAAAAAEE.EEEEEE.....
42 .............EEEEEE.....EEEEEE..............
"""
run('P0208',s,34,39,art=ART)
