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
p=P(38,38);X,Y=p.X,p.Y
cx,cy,rx,ry=12.4,24.6,10.9,11.8
face=p.ell(cx,cy,rx,ry);back=p.ell(cx+3.4,cy+.4,rx,ry);case=face|back|p.ell(cx+1.7,cy+.2,rx,ry)
p.put(case,'O');p.put(case&(Y>cy+.55*(X-cx)+1),'A')
p.put(back&~p.ell(cx+1.2,cy-1.4,rx+.6,ry+.6),'A')
# the rim: light above and at the left, darker below at the right, its inner wall the other way round
p.put(face,'Y');p.put(face&~p.ell(cx-2.0,cy-2.0,rx+.6,ry+.6),'O')
inn=p.ell(cx+.3,cy,rx-2.9,ry-2.9);p.put(inn,'A')
dial=p.ell(cx+.9,cy+.7,rx-3.6,ry-3.6)&inn;p.put(dial,'C')
p.rim(case,'E')
p.put(p.arc(cx,cy,rx-1.4,ry-1.4,188,250,1.2),'C',on=face&~inn)
# the four marks
for x,y in((cx+.9,cy-7.4),(cx+.9,cy+8.0)): p.put(p.line([(x,y-.8),(x,y+.8)],1.9),'A',on=dial)
for x,y in((cx-5.7,cy+.6),(cx+7.0,cy+.6)): p.put(p.line([(x-.7,y),(x+.7,y)],1.9),'A',on=dial)
# the needle: a slim rhombus along the diagonal, each half with its lit side
nx,ny=13,24
for y in range(38):
    for x in range(38):
        a,q=(x-nx)-(y-ny),(x-nx)+(y-ny)
        if abs(a)<=11 and abs(q)<=3.4*(1-abs(a)/13): p.g[y,x]=('R' if q>-2 else 'P') if a>0 else ('N' if q>0 else 'B')
p.lay(nx-1,ny-1,".Y. YYY .Y.")
# the ice cream by hand, standing where the needle points
p.lay(19,2,"""
.....EEEEEE.....
...EEPPPPPPEE...
..EPPKKKPPPPPE..
.EPPKKKKPPPPPRE.
.EPKKKKPPPPPPRE.
EPPKKKPPPPPPPRRE
EPPKKPPPPPPPPRRE
EPPPPPPPPPPPRRRE
EPPPPPPPPPPPRRRE
ERPPPRPPPPRRRRRE
.ERPRERPPREERRE.
..EREAERRAYOEE..
..EYYAYAAYOOAE..
..EAYYAYYAOAOE..
...EAAYYYAAOE...
...EYAYYAYOAE...
....EYAAYYAE....
....EYYAYAOE....
.....EAYAOE.....
.....EYAYAE.....
......EYAE......
......EYOE......
.......EE.......
""")
finish('P0405',s,p,31,31)
