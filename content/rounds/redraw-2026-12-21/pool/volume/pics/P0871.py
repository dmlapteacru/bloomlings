"""P0871: two fat cream garden columns with ball tops, an open pink gate between them, the orange sun sinking behind a blue hill."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-17,pitch=14)
def seen(x,y,d):
    """The world point that stands on the picture where (x, y, 0) stands, d further away: for what is seen through the gate."""
    return np.array([x,y,0.])+np.array([0,0,-d])@s.cam()
cr=Mat('ZC',share=(.36,.64),line='E')
for x in(-2.95,2.95):
    s.add(at(box(1.05,.42,1.05,.14),x,.42,0),cr);s.add(at(box(.80,2.3,.80,.16),x,2.7,0),cr);s.add(at(box(1.1,.32,1.1,.14),x,5.05,0),cr);s.add(at(ball(.86),x,6.1,0),cr)
def planks(P): return np.full(len(P),-1)
pk=Mat('RP',share=(.3,.7),line='E')
for sx,a in((-1,-48),(1,56)):
    g=plate([(0,.25),(-sx*1.9,.25),(-sx*1.9,2.9),(-sx*1.3,3.15),(-sx*.65,3.6),(0,4.2)],.17,.08)
    s.add(at(g,sx*2.15,0,.6,ry=a),pk)
s.add(at(ball(2.0),*seen(.0,3.3,8)),Mat('OY',share=(.5,.5),line='E'))
hill=at(ell(3.0,2.3,1.2),*seen(-.15,.2,5));up=s.cam()[1]
s.add(both(hill,lambda P:-.2-P@up),Mat('NB',share=(.3,.7),line='N'))
s.add(at(box(4.25,.16,1.7,.14),0,-.10,.6),Mat('G',line='E'))
s.add(at(box(4.15,.2,1.6,.1),0,-.38,.6),Mat('E',line='E'))
# The model gives the view; the cells follow its construction with straight edges: the left column stands two rows higher than the right one.
import paint
W,HH=42,44;c=paint.C(W,HH);X,Y=c.X,c.Y;g=c.g
def rect(x0,y0,x1,y1): return (X>x0)&(X<x1+1)&(Y>y0)&(Y<y1+1)
def put(m,ch,on=None): g[m if on is None else m&on]=ch
def ol(m,ch='E'): g[c.grow(m)&~m]=ch
# grass on its earth
top=c.poly([(.4,31.4),(13,27.5),(41.6,31.4),(41.6,33.2),(28,36.4),(.4,32.8)]);earth=top|c.shift(top,0,1)
ol(earth);put(earth,'E');put(top,'G');put(c.poly([(18.4,28),(23.6,28),(26.4,38),(17.4,38)]),'Z',top)
# the sun and the hill, only between the columns
gap=rect(11,0,30,36)
sun=c.ell(21,12.4,8.0,8.0);ol(sun,'E');put(sun,'O');put(c.ell(19.2,10.0,5.2,4.6),'Y',sun)
hill=c.ell(21,31.5,13,13.6)&gap&(Y<30);put(c.grow(hill)&~hill&gap&(Y<29),'N');put(hill,'B');put(hill&~c.ell(17.6,28.6,11.4,11.6),'N')
def column(x,y):
    """x: the front face's left cell, y: the ball's top row."""
    def slab(a,b,y0,y1,side=2):                                          # a block: its front and its side
        m=rect(a,y0,b+side,y1);ol(m);put(m,'C');put(rect(b+1,y0,b+side,y1),'Z')
    slab(x-1,x+6,y+26,y+29);slab(x,x+5,y+13,y+25);slab(x-1,x+6,y+9,y+12)
    put(rect(x,y+13,x+5,y+13),'Z');put(rect(x-1,y+12,x+6,y+12),'Z')
    for k in(17,21): put(rect(x,y+k,x+5,y+k),'Z')
    b=c.ell(x+4,y+4,4.2,4.2);ol(b);put(b,'C');put(b&~c.ell(x+3.2,y+3.2,4.0,4.0),'Z')
column(3,1);column(31,3)
def leaf(pts,cols,rail):
    m=c.poly(pts);ol(m);put(m,'P')
    for x in cols: put(rect(x,0,x,43),'R',m)
    put(c.poly(rail),'P',m);put(c.shift(c.poly(rail),0,1)&~c.poly(rail),'R',m)
    return m
leaf([(12,22),(17,25),(17,34),(12,31.6)],(14,),[(12,25),(17,28),(17,30),(12,27)])
leaf([(30,23.4),(24,27),(24,36),(30,33.4)],(27,),[(30,26.4),(24,30),(24,32),(30,28.4)])
# The hand: a true circle for the sun, straight planks with golden hinges, the slabs' edges closed.
ART="""
 1 ......EEEE..................................
 2 .....ECCCCE.................................
 3 ....ECCCCCCE......................EEEE......
 4 ...ECCCCCCCZE......EEEEEE........ECCCCE.....
 5 ...ECCCCCCCZE....EEOOOOOOEE.....ECCCCCCE....
 6 ...ECCCCCCCZE...EOYYYYYOOOOE...ECCCCCCCZE...
 7 ...ECCCCCCZZE..EYYYYYYYYOOOOE..ECCCCCCCZE...
 8 ....ECCCCZZE..EYYYYYYYYYYOOOOE.ECCCCCCCZE...
 9 .....EZZZZE...EYYYYYYYYYYOOOOE.ECCCCCCZZE...
10 ...EEEEEEEEEEEOYYYYYYYYYYOOOOOE.ECCCCZZE....
11 ..ECCCCCCCCZZEOYYYYYYYYYYOOOOOE..EZZZZE.....
12 ..ECCCCCCCCZZEOYYYYYYYYYYOOOOOEEEEEEEEEEE...
13 ..ECCCCCCCCZZEOOYYYYYYYYOOOOOOECCCCCCCCZZE..
14 ..EZZZZZZZZZZEOOOOYYYYOOOOOOOOECCCCCCCCZZE..
15 ...EZZZZZZZZEEOOOOOOOOOOOOOOOOECCCCCCCCZZE..
16 ...ECCCCCCZZE.EOOOOOOOOOOOOOOEEZZZZZZZZZZE..
17 ...ECCCCCCZZE.EOOOOOOOOOOOOOOE.EZZZZZZZZE...
18 ...ECCCCCCZZE..EOOONNNNNNOOOE..ECCCCCCZZE...
19 ...EZZZZZZZZE..NNNBBBBBBBBNNN..ECCCCCCZZE...
20 ...ECCCCCCZZENNNBBBBBBBBBBBNNNNECCCCCCZZE...
21 ...ECCCCCCZZENBBBBBBBBBBBBBBNNNEZZZZZZZZE...
22 ...ECCCCCCZZEEBBBBBBBBBBBBBBNNNECCCCCCZZE...
23 ...EZZZZZZZZEPEEBBBBBBBBBBBNNNNECCCCCCZZE...
24 ...ECCCCCCZZEPPPEEBBBBBBBBBBNEEECCCCCCZZE...
25 ...ECCCCCCZZEPPRPPEBBBBBBBBEEPPEZZZZZZZZE...
26 ...ECCCCCCZZEPPRPPEBBBBNNEEPRPPECCCCCCZZE...
27 ...EZZZZZZZZEYYYPPEGGGGGEPPPRPPECCCCCCZZE...
28 ...ECCCCCCZZEPPRPPEGZZGGEPPPYYYEZZZZZZZZE...
29 ..EEEEEEEEEEEPPRPPEGZZZGEPPPRPPECCCCCCZZE...
31 ..ECCCCCCCCZEYYYPPEZZZZZEPPPRPPEEEEEEEEEEE..
32 .EECCCCCCCCZEPPRPPEZZZZZEPPPYYYECCCCCCCCZE..
33 .GGEEEEEEEEEEEPRPPEZZZZZEPPPRPPECCCCCCCCZEE.
34 .GGGGGGGGGGGGGEEPPEZZZZZEPPPRPPECCCCCCCCZEG.
35 .EEEEEEGGGGGGGGGEEEZZZZZEPPPRPEEEEEEEEEEEEG.
36 .EEEEEEEEEEEEEGGGGZZZZZZEPPPEEGGGGGGGGGGEEE.
37 .......EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE...
"""
if __name__=='__main__': run('P0871',s,40,40,art=ART)
