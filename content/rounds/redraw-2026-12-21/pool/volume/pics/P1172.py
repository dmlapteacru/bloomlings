"""P1172: a round yellow cheese with a wedge cut out and dark-orange holes, riding on two red toy wheels."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-18,pitch=24)
ch=Mat('AOYC',share=(.12,.33,.43,.12),line='E');hole=Mat('AO',share=(.4,.6),line='A')
def holes(P):
    r=np.full(len(P),-1)
    for c,q in(((-1.8,1.1,.5),.55),((-2.3,-.4,2),.6),((-.6,-.3,3),.45),((.8,1.1,-1),.5),((2.8,-.3,.8),.5)): r[ln(P-np.array(c))<q]=0
    return r
wedge=at(plate([(0,0),(1.5,-6),(6,-2)],2,0),0,0,0,rx=-90)
s.add(cut(cyl(3.3,1.2,.3),wedge),Mat('AOYC',share=(.12,.33,.43,.12),line='E',pattern=holes,subs=(hole,)))
red=Mat('ERP',share=(.2,.6,.2),line='E')
for sx in(-1,1):
    s.add(at(cyl(1.15,.4,.25,axis='z'),sx*2.3,-1.7,2.9),red);s.add(at(ball(.4),sx*2.3,-1.7,3.3),Mat('ZC'))
s.add(cap((-2.3,-1.7,2.7),(2.3,-1.7,2.7),.35),Mat('NB',line='N'))
# --- painted in cells ---
from e2_lib import *
p=C(38,40);p.X=p.X/.9;p.Y=p.Y/.9;X,Y=p.X,p.Y;q=p.put;sh=p.shift   # drawn at nine tenths
cx,cy,rx,ry,h=20,10,18.4,8.6,15
top=p.ell(cx,cy,rx,ry);low=p.ell(cx,cy+h,rx,ry)
body=top|low|((np.abs(X-cx)<=rx)&(Y>=cy)&(Y<=cy+h))
# the front right quarter cut out: its two faces meet at the middle of the wheel
K=(21,9);A_=(18,18.8);B_=(39,11.6)
wedge=p.poly([K,A_,(A_[0],45),(45,45),(45,B_[1]),B_])
cheese=body&~wedge
p.rim(cheese,'E')
# the rind round the side: orange, lit at the left
q(cheese,'O');q(cheese&(X<5),'Y');q(cheese&~sh(cheese,0,-2),'A')
t=top&~wedge;q(t,'Y');q(p.ell(10.5,8.4,6.4,3.4,-22)&t,'C');q(sh(t,0,1)&cheese&~t&(Y>cy),'E')
q(t&~sh(t,0,-1)&(Y>cy),'C')
# the pale inside: the left face in shade, the right one in the light
f1=p.poly([K,A_,(A_[0],A_[1]+h),(K[0],K[1]+h+2)]);f2=p.poly([K,B_,(B_[0],B_[1]+h),(K[0],K[1]+h+2)])
q(f1,'Y');q(f2,'C');q(f2&~sh(f2,-2,-2),'Y')
q(p.line([K,(K[0],K[1]+h+2)],1.2),'E')
q(p.line([K,A_],1.1),'E');q(p.line([K,B_],1.1),'E')
# holes
def holeat(x,y,a,b,on,dk='A',fill='O'):
    m=p.ell(x,y,a,b)&on;q(m,fill);q(m&~sh(m,1,1),dk);return m
on_top=t&~p.grow(~t)
holeat(27,5.6,3.4,2.1,on_top);holeat(9,13.6,3.2,2.0,on_top);holeat(17,4.6,2.0,1.4,on_top)
wall=cheese&~t&~p.grow(~cheese)
holeat(7.5,21.5,2.8,2.8,wall,'E','A')
in2=f2&~p.grow(~f2)
holeat(27,17,2.6,2.6,in2,'A','O');holeat(34,20,2.3,2.4,in2,'A','O')
holeat(19.6,22,1.4,2.2,f1&~p.grow(~f1),'A','O')
# the chunky blue axle bed and the two wheels
ax=p.poly([(14,27),(28,27),(32,35),(10,35)],smooth=0)
p.rim(ax,'E');q(ax,'B');q(ax&~sh(ax,0,-2),'N');q(p.line([(15,29),(27,29)],1.0)&ax,'C')
def wheel(x,y):
    t_=p.ell(x+1.2,y,6.6,6.8);p.rim(t_,'E');q(t_,'E')
    w=p.ell(x,y,6.4,6.6);p.rim(w,'E');q(w,'R')
    q(w&~sh(w,2,2)&(X<x+3)&(Y<y+2),'P')
    hb=p.ell(x,y,3.0,3.1);p.rim(hb,'E');q(hb,'Y');q(hb&~sh(hb,1,1),'C');q(p.ell(x+.3,y+.3,1.1,1.1),'E')
wheel(10,33);wheel(31,33)
if 'paint' in sys.argv: out(p,'P1172');sys.exit()
# --- the cells gone over by hand ---
ART="""
 1 ..............EEEEEEEE..............
 2 .........EEEEEYYYYYYYYEEEEE.........
 3 ......EEEYYYYYYYYYYYYYYYYYYEEE......
 4 .....EYYYYYYYYAAAYYYYYYAAAYYYYE.....
 5 ...EEYYYYCCCCCAOOYYYYAAAOOOYYYYEE...
 6 ..EYYYYCCCCCCCCYYYYYYAOOOOOYYYYYYE..
 7 .EYYYCCCCCCCCCCYYYYYYYOOOOYYYYYYYYE.
 8 .EYYYCCCCCCCCCYYYYYYYYYYYYYYYYYYYYE.
 9 EYYYCCCCCCCCCCYYYYEEEEEEEYYYYYYYYYYE
10 ECYYCCCCCCCCYYYYYYECCCCCCEEEEEEECCCE
11 EEYYYCCAACYYYYYYYYECCCCCCCCCCCCCEEEE
12 EYCYYAAAOOAYYYYYYEECCCCCCCCCCCCCCYY.
13 EYECCAOOOOOYYYYYYEECCCCCCCCCCCCCCYY.
14 EYYEECOOOOYYYYYYYEECCCCAAACCCCCCCYY.
15 EYYYOECCCYYYYYYYEYECCCAAOOCCCCCCCYY.
16 EYYYOOEEECCCCCYYEYECCCAOOOOCCCCCCYY.
17 EYYYOOOOOEEEEECCEYECCCAOOOCCCAAACYY.
18 EYYYOEEEOOOOOOEEYYECCCCCOCCCCAOOOYY.
19 EYYYEEAAAOOOOOOOYAECCCCCCCCCCAOOOYY.
20 EYYYEAAAAOOOOOOOYAECCCCCCCCCCAOOCYY.
21 EYYYOAAAAOOOOOOOYAECCCCCCCCCCCCCCYY.
22 EAYYOEAAOOOOOOOOYAEYCCCCCCCCCCCCCYY.
23 EAYYOOOOOOOOOOOOYYEYYYYYYYYYYYYYYYY.
24 .EAYOOEEEEEEEEEEEEEEEEEEEEEEEEEEYYY.
25 .EAAOEPPPPPPEEBBBBBBBBBBEPPPPPPEE...
26 ..EAEPPPPPPPREEBBBBBBBBEPPPPPPPREE..
27 ...EPPPEEEERRREECCCCCCEPPPEEEERRREE.
28 ...EPPECCCCERREEEBBBBBEPPECCCCERREEE
29 ..EPPPECYYYERRREEBBBBEPPECCYYYERRREE
30 ..EPPECCEEYYERREENNNNEPPECYEEYYERREE
31 ..EPPECYEEYYERREENNNNEPPECYEEYERRREE
32 ...ERREYYYYERREEEEEEEERRREYYYYERREEE
33 ...ERRREEEERRREE......ERRREEEERRREE.
34 ....ERRRRRRRREEE......ERRRRRRRRREEE.
35 .....ERRRRRREEE........EERRRRRREEE..
36 ......EERREEEE...........EERREEEE...
37 ........EEEE...............EEEE.....
"""
run('P1172',s,40,40,art=ART)
