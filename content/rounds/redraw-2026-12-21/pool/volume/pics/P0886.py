"""P0886: a big good-natured violet hippo holding out a stack of three thick folded towels."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
s=Scene(yaw=-24,pitch=12);DY=-4.0;SC=.98
hip=Mat('VH',share=(.38,.62),line='E');eye=Mat('E',line='E');white=Mat('W',line='E',small=True);pink=Mat('P',line='E');nail=Mat('ZC',share=(.3,.7),line='E');hole=Mat('V',line='V')
def add(f,m): s.add(at(f,y=DY,s=SC),m)
def on(g): L=local(y=DY,s=SC);return lambda P:g(L(P))
body=at(ell(2.45,2.5,2.0),0,2.65,-.3)
skull=at(ell(1.75,1.45,1.35),0,6.75,.35);muz=at(ell(2.25,1.35,1.45),0,5.65,1.75,rx=-6)
add(melt(.5,body,melt(.6,skull,muz,at(ell(1.2,.8,.7),0,6.4,1.4))),hip)
for x in(-1,1):
    add(at(ell(.56,.60,.34),x*1.45,8.0,.1,rz=-x*30),hip);add(at(ell(.30,.34,.24),x*1.47,8.0,.34,rz=-x*30),pink)
    add(at(ell(.42,.55,.25),x*.86,7.15,1.50,ry=x*22),eye);add(at(ball(.17),x*.86-.14,7.36,1.80),white)
    add(at(ell(.32,.24,.24),x*.80,6.55,2.85,rz=-x*18),hole)
    add(melt(.2,cap((x*2.1,3.7,.2),(x*2.75,2.5,1.5),.70,.64),at(ell(.72,.62,.72),x*2.35,2.15,3.2)),hip)
    add(at(cyl(.92,.62,.35),x*1.3,.6,.6),hip)
    for k in(-1,0,1): add(at(ell(.24,.26,.14),x*1.3+k*.54,.30,1.52-.18*abs(k)),nail)
def towel(y,main,seam,w,x0,side):
    """Folded in two: a groove along the front, the rounded fold at one side."""
    def pat(P): r=np.full(len(P),-1);r[(np.abs(P[:,1]-y)<.07)&((P[:,0]-x0)*side<w-.55)&(P[:,2]>2.9)]=0;return r
    add(at(box(w,.56,1.2,.42),x0,y,2.75),Mat(main,share=(.25,.55,.20) if len(main)==3 else (.35,.65),line='E',pattern=on(pat),subs=(Mat(seam,line=seam),)))
towel(2.05,'NBS','N',2.15,.05,-1);towel(3.13,'ZC','Z',2.05,-.08,1);towel(4.20,'RPK','R',2.0,.08,-1)
# ---------------------------------------------------------------- the cells, painted on the model's lay-out, far parts first
g=C(40,44);X,Y=g.X,g.Y
def part(m,c,line='E'): g.rim(m,line);g.put(m,c);return m
def shade(m,cx,cy,rx,ry,c='V'):
    """Everything of m outside the lit ellipse goes into shadow."""
    g.put(m&~g.ell(cx,cy,rx,ry),c)
# the body
b=part(g.ell(22.0,28.0,13.0,11.6),'H');shade(b,17.5,23.0,14.2,11.0)
# the feet with their nails
for x0,x1 in((9,18),(21,31)):
    c=(x0+x1)/2;m=part((g.ell(c,36.5,(x1-x0)/2,6.4)|((X>x0)&(X<x1)&(Y>36)))&(Y<41)&(Y>33),'H');shade(m,c-1.6,33.6,(x1-x0)/2,5.6)
    for k in range(3): g.put((X>x0+k*3)&(X<x0+k*3+2)&(Y>38)&(Y<41),'C')
# the arm on the right, inside the body's outline
arm=part(g.line([(28.6,20.5),(31.0,25.5),(29.4,30.6),(25.6,33.0)],6.6),'H','V');shade(arm,27.0,23.6,5.8,9.2)
# the towels: thick, folded, their round fold to the left or to the right
TL=.06                                                                              # they run a little down to the right
stack=[]
def towel_(x0,x1,y0,h,ln,bd,lt,fold,band,bc):
    yy=Y-(X-x0)*TL;v=yy-y0
    m=(X>x0)&(X<x1)&(v>0)&(v<h)&~((X<x0+1)&((v<1)|(v>h-1)))&~((X>x1-1)&((v<1)|(v>h-1)))
    stack.append(m);g.put(g.grow(m)&(g.g!='.'),'E');g.put(g.grow(m)&(g.g=='.'),'E');g.put(m,bd)
    g.put(m&(v<1.6)&(X<x1-6)&(X>x0+1),lt)
    g.put(m&(v>h-1.0),ln);g.put(m&(X>x1-3.2)&(v>1.6),ln)
    bn=m&(X>band)&(X<band+2);g.put(bn,bc[0]);g.put(bn&(v>h-1.0),bc[1])
    gr=m&(np.abs(v-h*.56)<.5)&((X>x0+3.2) if fold<0 else (X<x1-4.2));g.put(gr,ln)
    return m
towel_(4,27,31.0,5.4,'N','B','B',-1,18,'CZ')
towel_(5,26,25.4,5.8,'Z','C','C',1,8,'PR')
towel_(4,27,19.6,5.9,'R','P','K',-1,20,'CZ')
al=np.logical_or.reduce(stack)
g.put(al&False,'E')
# the hands under and round the stack
for x,y,rx,ry in((4.0,32.4,3.2,3.4),(25.6,34.2,4.0,3.2)):
    m=part(g.ell(x,y,rx,ry),'H');shade(m,x-.9,y-1.1,rx+.1,ry)
    for k in(-1,1): g.put(g.line([(x+k*1.4-.3,y+ry-1.4),(x+k*1.5-.3,y+ry+.2)],.9)&m,'E')
# the ears, the head, the muzzle
for x,y,a in((12.4,4.2,-24),(26.6,4.4,30)):
    m=part(g.ell(x,y,3.1,3.4,a),'H');g.put(m&g.ell(x,y-.1,1.6,1.9,a),'P');g.put(m&(X>x+1.9),'V')
sk=g.ell(19.6,10.2,9.2,7.0);mz=g.ell(15.8,14.6,12.0,6.0)
hd=part(sk|mz,'H');shade(hd,15.8,10.2,12.2,9.4)
# eyes, nostrils, the smile, the cheek
for x in(13,22):
    e=g.ell(x,8.4,2.05,2.7);g.put(e,'E');g.put((X>x-1)&(X<x+1)&(Y>6)&(Y<8),'C')
for x in(9.0,16.8): g.put(g.ell(x,12.9,1.5,1.05,18),'V')
g.put(g.line([(5.8,16.6),(9.5,18.2),(15.5,18.4),(21.4,16.8),(24.0,14.4)],1.05)&hd,'E')
g.put(g.ell(24.6,12.4,1.8,1.3)&hd,'P')
# ---------------------------------------------------------------- the cells above gone over by hand
ART="""
 0 ..........EEEE...........EEE........
 1 .........EHHHHE.........EHHHE.......
 2 .........EHPPHVE.EEEEE.EHHHHHE......
 3 ........EHHPPPEEEHHHHHEEEPPPHVE.....
 4 ........EHHPPEHHHHHHHHHHHEPPHVE.....
 5 .........EHPEHHHHHHHHHHHHHEPHVE.....
 6 .........EHEEEEHHHHHHEEEHHHEVE......
 7 ..........EECCEEHHHHECCEEHVVE.......
 8 .........EEECEEEHHHHECEEEHVVVE......
 9 .......EEHHEEEEEHHHHEEEEEHVVVE......
10 ......EHHHHHEEEHHHHHHEEEHHVVVE......
11 .....EHHHHHHHHHHHHHHHHHPPPVVVE......
12 ....EHHHVVHHHHHVVVHHHHHPPPVVE.......
13 ...EHHHHVVHHHHHHVVHHHHHHPPVVE.......
14 ...EVHHHHHHHHHHHHHHHHHHEEVVVE.......
15 ...EVVHHHHHHHHHHHHHHHHEEHVVVE.......
16 ...EVVEHHHHHHHHHHHHHHEEHVVVEVE......
17 ....EVVEEHHHHHHHHHEEEHHVVVEHHHE.....
18 .....EVVVEEEEEEEEEHHHHVVVEHHHHHE....
19 ......EEEVVVVVHHHHVVVVVEEHHHHHHHE...
20 ....EKKKKEEEEEEEEEEEEEPPPEHHHHHHE...
21 ...EKKKKKKPPPPPPPPPPPPPPPRREHHHHHE..
22 ...EKPPPPPPPPPPPPPPPPPPPPRREHHHHHVE.
23 ...EPPRRRRRRRRRRRRRRRRRRRRREHHHHHVE.
24 ....EPPPPPPPPPPPPPPPPPPRRREHHHHHHVE.
25 ....EPPEPPEPPEPPEPPEPPERREVHHHHHHVVE
26 .....ECCCCCCCCCCCCCCCCCZZZEVHHHHHVVE
27 ....ECCCCCCCCCCCCCCCCCCCZZZEHHHHVVVE
28 ....ECCZZZZZZZZZZZZZZZZZZZZEHHHHVVVE
29 ..EEECCCCCCCCCCCCCCCCCCCZZZEHHHHVVVE
30 .EHHHHECCCCCCCCCCCCCCZZEEEEEHHHVVVVE
31 EHHHHHVECCECCECCECCECCEHHHHHEHVVVVE.
32 EHHHHHVEBBBBBBBBBBBBBEHHHHHHHEVVVVE.
33 EHHHHHVEBBBBBBBBBBBBBEHHHHHHHVEVVE..
34 EHHHHHVENNNNNNNNNNNNNEHHHHHHVVEEVE..
35 EHVHHVVEBBBBBBBBBBBBBEHHHHHVVEVEE...
36 .EEVVEEEBBEBBEBBEBBEBEEEEVVVEVVE....
37 ...EEEEEEEEEEEEEEEEEEEEEEEEEVVVE....
38 ........EHHHHHHHVVEEEHHHHHHHVVVE....
39 ........ECCVCCVCCVEEECCVCCVCCVVE....
40 ........ECCVCCVCCVE.ECCVCCVCCVVE....
41 .........EEEEEEEEE...EEEEEEEEEE.....
"""
if __name__=='__main__': run('P0886',s,38,40,art=ART)
