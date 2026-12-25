"""P0898: a cheese dairy in a pumpkin seed: the cream shell stands with its tip up, cut open, a green lining, inside a golden wheel of cheese on a blue table and a big wooden spoon; a small pumpkin at its foot."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-20,pitch=12)
def drop(k,n=40):
    """The seed's outline: a broad round foot, a blunt tip."""
    p=[]
    for t in np.linspace(0,2*np.pi,n,endpoint=False):
        y=np.cos(t);x=np.sin(t)*(1-.34*y-.10*y*y);p.append((3.1*x*k,3.9*y*k+(.25 if y>.97 else 0)))
    return p
hull=Mat('ZC',share=(.3,.7),line='E');grn=Mat('MG',share=(.45,.55),line='M');wall=Mat('EA',share=(.5,.5),line='E')
sh=plate(drop(1),1.1,.6);inn=plate([(x*.78,y*.70-.6) for x,y in drop(1)],1.2,.2);inn2=plate([(x*.68,y*.60-.6) for x,y in drop(1)],1.0,.1)
s.add(cut(sh,at(inn,0,0,.8),at(cut(plate([(x*.93,y*.93) for x,y in drop(1)],.12),plate([(x*.87,y*.87) for x,y in drop(1)],.3)),0,0,1.1)),hull)
s.add(cut(at(plate([(x*.80,y*.72-.6) for x,y in drop(1)],1.0,.1),0,0,-.2),at(inn2,0,0,.4)),grn)
s.add(at(plate([(x*.70,y*.62-.6) for x,y in drop(1)],.1,.05),0,-.0,-.25),wall)
blu=Mat('NB',share=(.45,.55),line='N')
s.add(at(cyl(1.75,.2,.08),-.15,-1.75,.6),blu);s.add(at(cone(.9,.4,.45,.08),-.15,-2.3,.6),blu)
ch=Mat('AY',share=(.4,.6),line='E')
s.add(cut(at(cyl(1.45,.7,.15),-.15,-.85,.6),at(plate([(0,0),(.2,3),(2.4,3)],2),-.15,-.85,.6,rx=90)),ch)
sp=Mat('EAZ',share=(.2,.55,.25),line='E')
for x,y,z,r in((-1.1,-.6,1.5,.24),(-.5,-1.15,1.95,.2),(.0,-.7,2.05,.26),(-.9,-.15,.9,.2)): s.add(at(ball(r),x,y,z),Mat('A',line='A'))
s.add(melt(.2,cap((2.6,-3.4,1.7),(2.0,.6,1.5),.26,.24),at(ell(.72,1.0,.35),1.9,1.5,1.5,rz=8)),sp)
s.add(at(join(ell(.62,.78,.75),*[at(ell(.45,.74,.6),sx*.55,0,-.05) for sx in(-1,1)]),-2.9,-3.25,2.1),Mat('AO',share=(.35,.65),line='E'));s.add(at(cyl(.14,.3,.05),-2.9,-2.3,2.1),Mat('G',line='E'))
# --- painted in cells after the model ---
from set23 import P as Pt
p=Pt(46,46);X,Y=p.X,p.Y;q=p.put
def seed(cx,W,y0,y1,m=.60,a=1.6,b=.9):
    """A drop: its tip at y0, its round foot at y1, W its half width, m where it is widest."""
    yw=y0+(y1-y0)*m;u=np.clip((yw-Y)/(yw-y0),0,1);v=np.clip((Y-yw)/(y1-yw),0,1)
    hw=np.where(Y<yw,W*(1-u**a)**b,W*np.sqrt(1-v*v));return (Y>y0)&(Y<y1)&(np.abs(X-cx)<=hw)
F=seed(17.5,16.0,1,40.6);hull=F.copy()
for k in range(1,4): hull|=p.shift(F,k,0)
p.rim(hull,'E');q(hull,'Z');q(F,'C')
q(F&~seed(17.0,15.6,.4,39.2),'Z')
r1=seed(17.5,14.2,3.6,38.8);q(r1&~p.er(r1,1),'Z')
gr=seed(17.5,12.8,6.4,37.4);q(gr,'G');inn=seed(18.8,11.3,7.8,35.4)&gr
q(inn,'A');q(inn&~p.shift(inn,1,2),'E')
# the table: a round top on three legs
tb=p.ell(18.5,27.6,10.6,3.0);side=tb|p.shift(tb,0,1)|p.shift(tb,0,2)
for x in(10,17,24):
    lg=p.poly([(x,30),(x+3,30),(x+3,36.2),(x,36.2)])&gr;p.rim(lg,'E');q(lg,'N');q(lg&(X<x+1),'B')
p.rim(side,'E');q(side,'N');q(tb,'B')
p.lay(10,14,"""
.....EEEEEEE.....
..EEEYYYYYYYEEE..
.EYYCCCCYYYYYYYE.
EYYCCCYYYYYYYYYYE
EYYYYYYYYYYYYYYYE
ECYYYYYYYYYYYYYYE
EOCCYYYYYYYYYYYOE
EOOOCCCCCYYYYOOOE
EOEEOOOOOOOOOOAAE
EOAAOOEEEOOOOOAAE
EOAAOOEAAAOOEEOAE
EOOOOOEAAAOOAAOAE
.EOOOOOOOOOOAAAE.
..EEOOOOOOOAAEE..
....EEEEEEEEE....""")
p.lay(30,9,"""
...EEEE..
.EEAAAAE.
.EAAEEAAE
EAAEZZAAE
EAEEZZZAE
EAEZZZZAE
EAEZZZZAE
EAEZZZZAE
EAAZZZAAE
.EAAAAAE.
.EEAAAEE.
...EZAAE.""")
for y in range(21,42): p.lay(33+(y>=28)+(y>=35),y,'EZAAE' if y<41 else 'EEEEE')
if 'show' in sys.argv: p.show();sys.exit()
# --- the cells gone over by hand: the cheese a flat-topped wheel with holes, the wall, the foot of the shell ---
ART="""
 1 ...................EEEE....................
 2 ..................ECZZZE...................
 3 ................EECCCZZZEE.................
 4 ...............ECCCCCCCZZZE................
 5 ..............ECCCCZCCCCZZZE...............
 6 .............ECCCZZCZZCCZZZZE..............
 7 ............ECCCZCCGCCZCCZZZZE.............
 8 ...........ECCCZCCGGGCCZCCZZZZE............
 9 ...........ECCZCCGGGEECCZCCZZZE............
10 ..........ECCZCCGGGEEEECCZCCZZZE...EEEE....
11 .........ECCZCCGGGEEEAAECCZCCZZZEEEAAAAE...
12 ........ECCCZCGGGEEEAAAAECZCCCZZZEAAEEAAE..
13 ........ECCZCGGGEEEAAAAAAECZCCZZEAAEZZAAE..
14 .......ECCZCGGGEEEAAAAAAAAECZCCZEAEEZZZAE..
15 ......ECCZCGGGEEEEEEEEEEEEEECZCZEAEZZZZAE..
16 ......ECCZCGGEEEYYYYYYYYYYYEEZCCEAEZZZZAE..
17 .....ECCZCGGGEYYYCCCCYYYAAYYYEZCEAEZZZZAE..
18 .....ECCZGGGEEYYCCCYYYYYYYYYYEZCEAAZZZAAE..
19 ....ECCZCGGEAECYYYAAAYYYYYYYYECZCEAAAAAE...
20 ....ECCZGGGEAEOCCYYYYYYYYYYCCEAZCEEAAAEE...
21 ...ECCZCGGEAAEOOOCCCCCCCCCCAAEACCZEZAAE....
22 ...ECCZGGGEAAEOOOOOOAAOOOOAAEACCZCEZAAE....
23 ...ECCZGGGEAAEOOOOOOAAOOOOAAEAACZCEZAAE....
24 ...ECZCGGGEAAEOAAAOOOOOOOOAAEAACZCEZAAE....
25 ...ECZCGGGEAAEOAAAOOOOOAAOAAEAACZCEZAAE....
26 ...ECZCGGGEAAEAAAAOOOOOAAOAAEAACZCEZAAE....
27 ...ECZCGGGEBBEAAOOOOOOOOOAAAAEAACZCEZAAE...
28 ...ECCZGGEBBBBEEAAOOOOOOAAAEEBBEZCZEZAAE...
29 ...ECCZGGEBBBBBBEEEEEEEEEEEBBBBEZCZEZAAE...
30 ...ECCZCGENNBBBBBBBBBBBBBBBBBNNEZZZEZAAE...
31 ....ECCZGENNNNNNNNBBBBBNNNNNNNNEZZZEZAAE...
32 ....ECCZGGEENNNNNNNNNNNNNNNNNEEZZZZZEZAAE..
33 .....EGGEEEEEEEEEENNNNNEEEEEEEZZZZZZEZAAE..
34 ...EEEGEEEEEBNNEAAEEEEEAAEBNNEZZZZZZEZAAE..
35 ..EOAOOOAOEEBNNEAAEBNNEAAEBNEZZZZZZEEZAAE..
36 .EYOAYYOOAOEENNEGGEBNNEGGGEEZZZZZZE.EZAAE..
37 EYOAOYOOOAAEZEEGGGGEEEGGCCZZZZZZZE...EZAAE.
38 EYOAOOOOOAAECZCCCCCCCCCZZZZZZZZZE....EZAAE.
39 EOOAOOOOOAAEZCCCZZZZZZZZZZZZZZEE.....EZAAE.
40 EAOAOOOOOAAEEEZZZZZZZZZZZZZZEE.......EZAAE.
41 .EAOAOOOAAE...EEEEZZZZZZEEEE.........EZAAE.
42 ..EEEEEEEE........EEEEEE..............EEE..
"""
run('P0898',s,34,40,art=ART)
