"""The second hundred (hundred2.json), P1324–P1348. python3 h200/g1.py [codes…]"""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),'h100'))
from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)
def legs(s,x,y,z,m,shoe,r=.8,h=1.0,foot=(1.05,.6,1.3)):
    for q in(-1,1): s.add(at(cyl(r,h,.3),q*x,y,z),m);s.add(at(ell(*foot),q*x,y-h-.1,z+.4),shoe)

@pic('P1324',38,38)
def _():
    s=S(5);b=lambda sh=(.3,.7):Mat('DX',share=sh)
    s.add(at(ell(3.3,3.4,2.4),0,-2.2,0),b());s.add(at(ell(2.0,2.4,1.0),0,-2.8,1.7),Mat('X'))
    s.add(at(ell(3.1,2.7,2.3),0,1.7,.3),b((.2,.8)));s.add(at(ell(1.5,1.1,1.6),0,.9,2.2),Mat('X'));s.add(at(ball(.72),0,1.3,3.7),Mat('P'))
    s.add(both(at(ell(3.3,2.6,2.6),0,2.9,.2),at(box(9,3,9),0,5.9,0)),Mat('OY',share=(.35,.65)));s.add(at(cyl(3.6,.3,.2),0,2.95,.4),Mat('O'))
    s.add(at(cyl(1.0,.5,.2,'z'),0,4.3,2.4),Mat('E'))
    for x in(-1,1): s.add(at(ell(1.1,.6,1.3),x*1.6,-5.5,.9),Mat('P'))
    s.add(at(ell(1.0,1.3,.9),-3.4,-2.0,1.4,rz=-20),b())
    s.add(cap((4.6,-5.0,1.6),(4.6,2.6,1.6),.42),Mat('A'));s.add(tube([(2.3,1.9,1.7),(3.6,3.3,1.7),(4.6,3.5,1.7),(5.6,3.3,1.7),(6.9,1.9,1.7)],.5),Mat('W',line='E'))
    s.add(at(ell(1.05,.95,.8),4.5,-1.7,2.0),Mat('P'))
    return s
@hand('P1324')
def _(c): c.disc(0,4.3,2.9,(3.4,'E'),(2.4,'W')).pair(1.35,1.9,2.4,EYE3).mid(.05,3.0,'E...E|.EEE.').pair(1.6,-5.4,2.2,'E.E').cut()

@pic('P1325',37,38)
def _():
    s=S(4);R=4.9
    s.add(cut(at(cyl(R,1.3,.7,'z'),0,-.4,0),at(cyl(4.1,3,.1,'z'),-2.9,.5,0)),Mat('OY',share=(.3,.7)))
    s.add(at(ell(.9,.7,.8),1.1,-1.0,1.0),Mat('Y'))
    s.add(at(cone(2.9,.7,2.0,.3),1.9,4.6,0,rz=22),Mat('NB',share=(.35,.65)));s.add(tube([(1.0,6.2,0),(-.8,7.0,0),(-2.4,5.6,0),(-2.7,4.2,0)],.95,.6),Mat('NB',share=(.35,.65)));s.add(at(ball(1.0),-2.7,3.3,.2),Mat('W'))
    s.add(at(torus(2.5,.62,'y'),2.65,2.75,0,rz=22),Mat('W',line='E'))
    return s
@hand('P1325')
def _(c):
    c.st(2.7,-.1,1.6,'J...J|.JJJ.').st(3.6,-1.6,1.6,'PP|PP').st(1.7,-2.7,1.6,'E..E|.EE.')
    for x,y in((1.5,4.4),(2.9,5.3),(.2,6.4),(3.1,3.9)): c.st(x,y,1.5,'.Y.|YYY|.Y.')
    c.cut()

@pic('P1326',40,38)
def _():
    s=S(5);b=lambda sh=(.25,.75):Mat('EA',share=sh)
    for x in(-1,1):
        s.add(melt(.5,cap((x*1.5,3.0,-.3),(x*3.0,3.9,-.3),.62),at(ell(2.5,1.25,.7),x*5.0,4.4,-.3,rz=x*20),*[cap((x*(3.4+i*1.25),4.7+i*.35,-.3),(x*(3.2+i*1.45),6.9+i*.1,-.3),.52) for i in range(4)]),Mat('AZ',share=(.25,.75)))
        s.add(at(ell(1.4,.75,.5),x*3.4,1.4,0,rz=x*-14),b())
    s.add(at(ell(3.3,1.9,1.7),0,-6.3,-.9),b((.2,.8)));s.add(at(torus(2.0,.75,'y'),0,-4.8,.2),Mat('R'))
    s.add(at(ell(2.5,2.7,1.8),0,1.0,0),b((.15,.85)));s.add(at(ell(2.5,2.1,2.0),0,-2.4,.8),Mat('AZ',share=(.2,.8)))
    return s
@hand('P1326')
def _(c):
    c.pair(1.3,.7,1.8,BIG).pair(1.0,-1.9,2.6,'EE|EE').mid(-3.3,2.6,'E.....E|.EEEEE.')
    P=[(0,3.4),(1.5,3.2),(3.0,4.5),(4.6,4.4),(6.1,5.5),(7.0,5.9)]
    for q in(-1,1):
        for (a,b),(d,e) in zip(P,P[1:]):
            for i in range(9): t=i/8;X=c.col(0,0,.4)+q*(c.col(a+(d-a)*t,0,.4)-c.col(0,0,.4));Y=round(c.p(0,b+(e-b)*t,.4)[1]);c.g[Y][X]='E'
    for i,(x,y) in enumerate(((1.6,2.6),(3.2,3.9),(4.7,3.8),(6.2,4.9))): a='BRYB'[i];c.pair(x,y,.4,f'{a}{a}{a}|{a}{a}{a}|.{a}.')
    c.mid(2.75,.4,'YYY|YYY|.Y.').st(-1.0,-4.9,2.6,'YY').st(1.0,-4.9,2.6,'YY').cut()

@pic('P1327',36,40)
def _():
    s=S(8);r=turned([(.8,-4.3),(2.6,-4.1),(4.1,-2.6),(4.5,-.8),(4.0,1.1),(2.6,2.5),(1.2,3.5),(.7,4.6)],.3)
    s.add(r,Mat('AOY',share=(.2,.55,.25)))
    for x,k in((-1,-30),(0,0),(1,30)): s.add(tube([(x*.3,4.2,0),(x*.7,5.6,0),(x*2.2,7.0,0)] if x else [(0,4.2,.2),(0,5.8,.2),(.1,7.6,.2)],.6,.35),Mat('G'))
    s.add(at(ell(4.6,.8,2.6),0,-4.6,.6),Mat('BS',share=(.3,.7)))
    for x in(-1,1): s.add(at(ell(.75,1.15,.5),x*3.0,-1.9,3.0),Mat('S',line='B'));s.add(at(ell(.6,.9,.5),x*3.5,-3.7,2.4),Mat('S',line='B'))
    return s
@hand('P1327')
def _(c):
    c.pair(1.6,.3,3.9,'.JJJJ.|JWWJJJ|JWWJJJ|JJJJJJ|SSSSSS').pair(1.7,1.7,3.4,'EEE..|...EE',flip=True)
    c.mid(-1.6,4.3,'.EEEEE.|ERRRRRE|EE...EE').cut()

@pic('P1328',40,40)
def _():
    s=S(4)
    for i in range(16):
        a=i*math.pi*2/16;k=1.25 if i%2 else .75;s.add(at(cone(.85,.12,.95*k,.1),(5.0+.7*k)*math.sin(a),(5.0+.7*k)*math.cos(a),-1.2,rz=-math.degrees(a)),Mat('R'))
    s.add(at(torus(4.7,.75),0,0,-1.0),Mat('OY',share=(.45,.55),line='R'))
    t=lambda sh=(.25,.75):Mat('AO',share=sh)
    for x in(-1,1): s.add(at(cyl(1.0,.5,.3,'z'),x*2.1,3.3,.6),t());s.add(at(cyl(.55,.5,.2,'z'),x*2.1,3.25,.9),Mat('P'))
    s.add(at(ell(3.0,2.75,2.0),0,.7,.8),t((.15,.85)));s.add(at(ell(1.65,1.15,1.2),0,-.5,2.3),Mat('W'))
    for x in(-1,1): s.add(at(ell(1.15,1.7,1.2),x*2.2,-3.0,2.4,rz=x*14),t((.3,.7)))
    return s
@hand('P1328')
def _(c):
    c.pair(1.35,1.2,2.6,EYE).mid(.2,3.4,'PPP|EPE|.E.').mid(-.75,3.4,'E.E.E|.E.E.').mid(2.75,2.5,'E...E...E|EE.EEE.EE|.E..E..E.').pair(2.7,.3,2.2,'..EE|....|.EEE').pair(2.2,-3.9,3.5,'E.E.E|E.E.E').cut()

@pic('P1329',34,40)
def _():
    s=S(6);m=lambda sh=(.3,.7):Mat('AO',share=sh)
    p=[(-1.35,4.2),(1.35,4.2),(1.6,1.4),(2.2,-1.5),(3.3,-4.2),(4.6,-6.2),(2.4,-6.2),(1.5,-4.9),(0,-4.1),(-1.5,-4.9),(-2.4,-6.2),(-4.6,-6.2),(-3.3,-4.2),(-2.2,-1.5),(-1.6,1.4)]
    s.add(plate(p,1.0,.12),m((.2,.8)));s.add(at(box(3.0,.42,1.3,.12),0,-3.2,0),Mat('A'))
    s.add(at(ell(3.3,1.25,1.7),.5,5.0,0,rz=-8),Mat('R'));s.add(at(cap((0,0,0),(.2,.8,0),.3),.7,6.0,0),Mat('R'))
    s.add(at(box(2.15,.72,1.5,.4),0,.5,0),Mat('W'));s.add(at(box(.75,1.5,.4,.2),1.5,-.9,1.4,rz=6),Mat('W'))
    return s
@hand('P1329')
def _(c):
    c.pair(.75,3.0,1.2,'JJ|JW|JJ|JJ').mid(1.65,1.2,'E...E|.EEE.').pair(1.0,2.1,1.2,'P' ).st(-1.4,5.4,1.7,'PPPP|PP..'.replace('P','P'))
    n=c.col(0,0,1);y0=round(c.p(0,-.35,1.1)[1])
    for y in range(y0,y0+20):
        if y>=len(c.g): break
        r=c.g[y];o=[x for x in range(len(r)) if r[x]=='O' or r[x]=='A']
        for x in o:
            if ((x-n)+y)%6==0 or ((x-n)-y)%6==0:
                if c.g[y][x]=='O': c.g[y][x]='A'
    a=round(c.p(0,1.15,1.5)[1]);b=round(c.p(0,-2.6,1.8)[1])
    for y in range(a-1,b+1):
        for x in range(len(c.g[0])):
            if c.g[y][x]=='W':
                k=(x-n+40)%6;c.g[y][x]='B' if k in(0,1) else 'R' if k in(3,4) else 'W'
    c.cut()

@pic('P1330',40,30)
def _():
    s=S(8);X=[-5.6,-3.5,-1.4,.7,2.8];Y=[-1.0,-.5,-.9,-.5,-.9]
    for i,(x,y) in enumerate(zip(X,Y)): s.add(at(ell(1.5,2.1,1.5),x,y,0),Mat('GL',share=(.35,.65)) if i%2==0 else Mat('G'))
    s.add(at(ball(2.6),5.5,1.1,.4),Mat('GL',share=(.25,.75)))
    for i,x in enumerate([-6.0,-4.0,-1.9,.1,2.1,4.1]): col='RBYORB'[i];s.add(cap((x,-2.0,.9),(x,-3.8,.9),.34),Mat('E'));s.add(melt(.3,at(ell(1.0,.7,1.0),x+.25,-4.6,1.0),at(cyl(.6,.5,.15),x-.1,-3.9,.9)),Mat(col))
    for a in(-1,1): s.add(tube([(5.5+a*1.0,3.2,.2),(5.5+a*1.5,4.5,.2),(5.5+a*2.2,4.8,.2)],.3),Mat('E'));s.add(at(ball(.68),5.5+a*2.2,5.0,.2),Mat('R'))
    return s
@hand('P1330')
def _(c):
    c.pair(1.05,1.6,2.7,EYE,cx=5.5).mid(.05,2.8,'E...E|.EEE.',cx=5.5).pair(1.9,.35,2.3,'OO',cx=5.5)
    for i,x in enumerate([-6.0,-4.0,-1.9,.1,2.1,4.1]): c.st(x+.3,-4.85,2.0,'WWWW')
    for x in(-5.6,-1.4,2.8): c.st(x-.3,.2,1.4,'WW')
    c.cut()

@pic('P1331',34,40)
def _():
    s=S(10);g=lambda sh=(.3,.7):Mat('DX',share=sh)
    s.add(melt(.5,at(ell(4.9,2.3,3.0),0,-4.6,0),at(ell(3.0,2.2,2.4),-.6,-3.2,.8),at(ell(2.4,1.7,2.0),2.2,-3.8,.6)),g((.35,.65)))
    s.add(plate([(-1.15,-3),(-1.15,2.2),(1.15,2.2),(1.15,-3)],.45,.1),Mat('W',line='E'))
    s.add(at(box(3.4,.6,.75,.25),0,2.5,.2),Mat('OY',share=(.35,.65)))
    for x in(-1,1): s.add(at(ball(.9),x*3.4,2.5,.2),Mat('OY',share=(.35,.65)))
    s.add(at(cyl(.75,1.35,.1),0,4.3,.2),Mat('R'));s.add(at(ball(1.1),0,6.1,.2),Mat('OY',share=(.35,.65)))
    s.add(at(ell(5.2,.7,3.2),0,-6.3,.4),Mat('G'))
    for x,y,z in((-3.6,-3.6,1.6),(3.9,-3.9,1.6)): s.add(at(ell(1.4,.6,.9),x,y,z,rz=-x*5),Mat('G'))
    return s
@hand('P1331')
def _(c):
    n=c.col(0,0,.5);a,b=round(c.p(0,1.7,.5)[1]),round(c.p(0,-1.6,.5)[1])
    for y in range(a,b+3):
        if c.g[y][n]=='W': c.g[y][n]='X';c.g[y][n+1]='S';c.g[y][n+2]='S'
    c.mid(4.3,.9,'YYYYY|RRRRR|RRRRR|YYYYY|RRRRR|RRRRR|YYYYY').mid(2.5,1.1,'.R.|RRR|.R.')
    c.st(-2.2,-4.6,3.0,'EE..|..E.|..EE').st(2.6,-4.8,2.9,'..EE|.E..|E...')
    for x,y in((-3.6,.2),(3.8,-.8),(4.4,5.2),(-4.0,5.6)): c.st(x,y,0,'.Y.|YYY|.Y.')
    c.cut()

@pic('P1332',36,40)
def _():
    s=S(6);w=lambda sh=(.2,.8):Mat('XW',share=sh)
    s.add(melt(.6,at(ell(3.6,2.7,2.4),0,-4.0,-.2),at(cone(1.7,1.15,2.8,.2),0,-.2,0)),w())
    for x in(-1,1): s.add(at(ell(1.1,2.3,1.5),x*3.5,-3.8,0,rz=x*14),w());s.add(at(ell(1.35,.45,1.3),x*1.4,-6.7,1.0),Mat('O'))
    s.add(at(ell(2.5,2.3,1.9),0,3.6,.2),w());s.add(both(at(ell(2.75,2.55,2.1),0,3.8,.05),at(box(9,3,9),0,8.1,0)),Mat('EA',share=(.2,.8)))
    s.add(at(ell(2.0,.95,1.7),0,1.7,2.3),Mat('AO',share=(.3,.7)))
    s.add(at(torus(1.7,.75,'y'),0,-1.2,.1),Mat('R'));s.add(at(box(.75,1.6,.4,.2),2.0,-2.9,2.2,rz=14),Mat('R'))
    return s
@hand('P1332')
def _(c):
    for x in(-1.15,1.15): c.disc(x,4.0,2.0,(3.6,'E'),(2.5,'S'))
    c.pair(1.15,3.9,2.1,'WJJ|JJJ|JJJ').mid(4.0,2.1,'E|E').pair(2.55,4.2,1.4,'EE|EE').mid(1.45,3.9,'E.......E|.EEEEEEE.').mid(2.2,3.9,'E.E').pair(1.4,-6.8,2.2,'A.A').st(2.1,-4.0,2.8,'WWWW').cut()

@pic('P1333',40,34)
def _():
    s=S(0);tilt=14
    s.add(at(ball(3.9),0,.9,0),Mat('OY',share=(.25,.75)))
    s.add(at(cut(ell(6.6,1.7,6.6),ell(5.0,.95,9.9)),0,-1.5,0,rz=tilt),Mat('VH',share=(.4,.6)))
    for x in(-1,1): s.add(cap((x*3.6,1.4,.2),(x*5.2,2.9,.4),.42),Mat('Y'));s.add(at(ball(.8),x*5.5,3.3,.4),Mat('W'));s.add(cap((x*1.3,-2.6,.2),(x*1.7,-4.4,.2),.45),Mat('Y'));s.add(at(ell(1.15,.65,1.1),x*1.9,-4.9,.5),Mat('B'))
    return s
@hand('P1333')
def _(c):
    c.pair(1.35,2.4,3.2,BIG).mid(1.1,3.5,'E.....E|.EEEEE.|..RRR..').pair(2.65,1.5,2.6,'RR')
    for y,w in((4.4,3),(3.95,7)): c.mid(y,1.6,'O'*w)
    c.cut()

@pic('P1334',40,32)
def _():
    s=S(18)
    s.add(at(box(6.2,.6,3.4,.3),0,-3.7,0),Mat('EA',share=(.4,.6)))
    for x in(-1,1): s.add(at(box(.8,.7,2.8,.2),x*4.0,-4.8,0),Mat('E'))
    s.add(at(ell(2.7,1.3,2.6),-4.0,-2.1,-.6),Mat('G'))
    s.add(at(box(5.5,2.4,2.3,2.1),.2,-.8,0),Mat('XW',share=(.12,.88)))
    s.add(at(box(2.9,2.7,2.7,1.6),3.0,-.6,0),Mat('AO',share=(.2,.8)));s.add(at(box(.7,2.8,2.8,.65),.2,-.6,0),Mat('K'))
    return s
@hand('P1334')
def _(c):
    c.pair(1.15,-.3,2.5,'J...J|.JJJ.',cx=-2.6).mid(-1.4,2.6,'E.E|.E.',cx=-2.6).pair(1.75,-1.3,2.4,'PP|PP',cx=-2.6)
    for x in(1.9,3.3,4.7):
        X=c.col(x,0,2.6);t=round(c.p(x,2.0,1.5)[1]);b=round(c.p(x,-3.0,2.6)[1])
        for y in range(t-3,b+1):
            for d in(0,1):
                xx=X+d+(1 if (y//3)%2 else 0)
                if 0<=y<len(c.g) and 0<=xx<len(c.g[0]) and c.g[y][xx]=='O': c.g[y][xx]='K'
    c.swap('X','W').cut()

@pic('P1335',34,40)
def _():
    s=S(5)
    s.add(at(ell(1.15,2.6,2.2),0,-4.2,.4),Mat('XJ'[::-1],share=(.7,.3),line='J'))
    s.add(at(ell(1.6,1.2,1.4),0,-2.6,1.9),Mat('R'))
    for x in(-1,1): s.add(cap((x*1.2,-5.0,1.8),(x*1.5,-.9,1.8),.36),Mat('X'));s.add(at(ell(1.5,1.4,1.3),x*2.6,-3.3,-.6),Mat('R'));s.add(cap((x*.8,-.6,1.8),(x*4.6,-.3,1.4),.4),Mat('X'));s.add(cap((x*4.0,-.35,1.5),(x*5.2,-.2,1.3),.62),Mat('J'))
    s.add(at(ell(2.7,2.3,1.6),0,.3,-.4),Mat('V'))
    for x in(-1,1): s.add(cap((x*2.2,1.0,-.2),(x*4.4,-.1,.9),.85),Mat('V'));s.add(at(ball(.75),x*4.4,-.1,1.5),Mat('Z'))
    s.add(at(cyl(1.5,.5,.3,'z'),0,-1.3,2.5),Mat('X'))
    s.add(at(ell(2.6,2.4,2.1),0,4.0,0),Mat('Z'));s.add(both(at(ell(2.95,2.7,2.4),0,4.2,-.1),at(box(9,3,9),0,8.1,0)),Mat('R'))
    for x in(-1,1): s.add(at(ell(.8,1.0,.8),x*2.5,3.0,.2),Mat('X'))
    s.add(at(torus(1.4,.55,'y'),0,1.9,.4),Mat('Y'))
    return s
@hand('P1335')
def _(c):
    c.disc(0,-1.3,3.1,(4.0,'E'),(3.0,'Y'));c.mid(-1.0,3.2,'WW.')
    for x in(-1.1,1.1): c.disc(x,4.0,2.1,(3.0,'J'),(2.0,'W'))
    c.pair(1.1,3.95,2.2,'JJ|JJ').mid(4.0,2.2,'J').mid(3.0,2.2,'EEE').mid(2.5,2.2,'R...R|.RRR.').mid(5.9,2.0,'WWWWW|WWWWW').st(-1.6,6.0,1.6,'P').cut()

@pic('P1336',34,40)
def _():
    s=S(12);r=lambda sh=(.25,.75):Mat('FR',share=sh)
    s.add(at(box(3.4,2.4,2.8,.2),0,-4.5,0),Mat('NB',share=(.3,.7)));s.add(at(box(3.6,2.6,.35,.15),0,-.1,-3.0,rx=-14),Mat('NB',share=(.45,.55)))
    for i in range(4): s.add(at(torus(1.25,.4,'y'),(.25 if i%2 else -.25),-1.7+i*.95,0),Mat('Y',line='A'))
    s.add(at(ell(2.8,2.6,2.0),0,3.7,.3),r((.15,.85)))
    for x in(-1,1):
        s.add(tube([(x*1.6,5.6,0),(x*2.3,6.7,0),(x*1.9,7.9,0)],.55,.22),Mat('Y',line='A'));s.add(at(ell(1.1,.6,.4),x*3.1,4.6,0,rz=x*30),r())
        s.add(tube([(x*1.2,1.4,0),(x*3.2,.9,.4),(x*4.6,1.9,.6)],.45),r());s.add(at(ball(.9),x*4.8,2.4,.6),r())
    return s
@hand('P1336')
def _(c):
    c.pair(1.2,4.2,2.3,BIG).mid(2.5,2.6,'EEEEEEE|EWWWWWE|.EWPWE.|..EEE..').pair(1.2,5.5,2.0,'EEE.|...E',flip=True)
    y=round(c.p(0,-4.6,2.9)[1]);n=c.col(0,-4.7,2.9);c.dab(n-3,y-4,['...Y...','...Y...','YYYYYYY','.YYYYY.','..YYY..','.YYYYY.','.YY.YY.']).cut()

@pic('P1337',42,38)
def _():
    s=S(8);b=lambda sh=(.3,.7):Mat('JD',share=sh)
    for x in(-1,1): s.add(cap((x*1.6,-4.4,.6),(x*5.0,-4.0,1.2),1.25),b());s.add(at(ell(1.4,.75,1.0),x*1.7,-5.0,2.5,rz=x*-8),Mat('X'))
    s.add(at(ell(3.3,3.2,2.3),0,-1.6,-.2),b());s.add(at(ell(2.2,1.6,1.0),0,-.2,1.6),Mat('X'));s.add(at(ell(2.0,1.4,.9),0,-2.6,1.6),Mat('X'))
    for x in(-1,1): s.add(tube([(x*3.0,.6,0),(x*4.8,-1.2,.8),(x*4.9,-2.9,1.8)],1.15,.95),b());s.add(at(ell(1.0,.7,.9),x*4.9,-3.0,2.2),Mat('X'));s.add(at(cyl(.75,.5,.2,'z'),x*2.6,3.4,0),Mat('X'))
    s.add(melt(.4,at(ell(2.6,2.4,2.0),0,3.4,.2),at(ell(1.5,1.4,1.4),0,5.3,-.2)),b((.2,.8)));s.add(melt(.3,at(ell(1.9,1.0,1.0),0,3.8,1.6),at(ell(2.0,1.3,1.3),0,2.2,1.7)),Mat('Z'))
    s.add(at(box(6.4,.4,2.8,.3),0,-5.9,1.2),Mat('VH',share=(.4,.6)))
    return s
@hand('P1337')
def _(c):
    c.pair(1.0,3.9,2.7,'J...J|.JJJ.').pair(.5,2.7,3.0,'EE').mid(1.7,3.1,'E.....E|.EEEEE.').pair(4.9,-2.9,3.1,'.EE.|EWWE|.EE.'[:0]+'E.E').mid(-2.9,2.6,'E').cut()

@pic('P1338',34,40)
def _():
    s=S(6)
    s.add(at(cone(3.7,2.7,2.7,.4),0,-4.0,0),Mat('AZ',share=(.3,.7)))
    for x in(-1,1): s.add(cap((x*2.9,-2.2,0),(x*4.1,-4.6,1.0),1.05),Mat('AZ',share=(.35,.65)));s.add(at(ball(1.0),x*4.2,-5.7,1.3),Mat('W',line='E'))
    s.add(at(torus(1.9,.85,'y'),0,-.7,.2),Mat('R'));s.add(at(box(.8,1.6,.4,.2),1.3,-2.5,2.7,rz=8),Mat('R'))
    s.add(at(cyl(3.9,.35,.2),0,4.4,.2),Mat('D'));s.add(at(cone(2.6,2.1,1.35,.4),0,5.9,0),Mat('D'));s.add(at(cyl(2.62,.42,.05),0,5.1,.05),Mat('R'))
    s.add(cap((-2.6,2.3,1.5),(2.6,2.3,1.5),.3),Mat('J'))
    return s
@hand('P1338')
def _(c):
    c.pair(1.35,2.1,1.6,'JJJJJJJ|JSSJJJJ|JSJJJJJ|JJJJJJJ|.JJJJJ.').mid(-3.6,3.2,'EEE|EYE|EEE').mid(-5.2,3.5,'EEE|EYE|EEE').st(1.4,-3.6,3.2,'WWWW').cut()

@pic('P1339',36,40)
def _():
    s=S(10)
    s.add(at(box(5.3,.5,2.6,.2),0,-6.5,0),Mat('A'))
    for x in(-1,1): s.add(at(box(.6,2.2,2.4,.2),x*5.2,-4.8,0),Mat('A'));s.add(at(ball(.8),x*5.2,-2.4,0),Mat('Y',line='A'))
    for i,m in enumerate('BPYBP'): s.add(at(box(4.6-i*.12,.85,2.5,.65),(.12 if i%2 else -.12),-5.2+i*1.55,0),Mat(m))
    s.add(at(ell(2.1,.9,1.5),-2.3,2.2,-.2),Mat('W'))
    s.add(melt(.5,at(ell(2.4,1.6,1.6),.9,2.5,.2),at(ell(1.4,1.4,1.2),.9,3.4,.2)),Mat('B'))
    s.add(at(ell(2.4,2.2,1.6),.7,5.0,-.3),Mat('Y',line='A'));s.add(at(ell(1.8,1.75,1.4),.7,4.8,.5),Mat('Z'))
    s.add(at(plate([(-1.2,-.6),(-1.3,.9),(-.6,.2),(0,1.1),(.6,.2),(1.3,.9),(1.2,-.6)],.4,.05),.7,7.3,.3),Mat('Y',line='A'))
    return s
@hand('P1339')
def _(c):
    c.pair(.8,4.9,1.8,'JJ|JJ|JJ',cx=.7).mid(3.8,1.9,'E.E|.E.',cx=.7).pair(1.3,4.15,1.6,'P',cx=.7).mid(6.2,1.4,'AYYYYYA',cx=.7)
    for i in range(5):
        y=round(c.p(0,-5.2+i*1.55,2.6)[1])
        for x in range(len(c.g[0])):
            if i%2==0 and c.g[y][x] in 'BYP' and (x+i*2)%5<2: c.g[y][x]='W'
    c.mid(-6.0,2.8,'.EEEEE.|EGGGGGE|EGWGGGE|EGGGGGE|.EEEEE.').cut()

@pic('P1340',40,40)
def _():
    s=S(6);r=lambda sh=(.25,.75):Mat('FR',share=sh)
    s.add(tube([(-1.2,3.9,0),(-1.6,1.4,0),(-1.2,-1.6,0),(.6,-4.3,0),(3.8,-5.6,0)],2.7,.45,36),r((.3,.7)))
    s.add(at(ell(2.5,.9,2.2),-1.2,5.6,0),Mat('MG',share=(.35,.65)));s.add(tube([(-1.2,6.0,0),(-1.0,7.0,0),(-.1,7.7,0)],.5),Mat('G'))
    s.add(melt(.4,at(ell(2.2,1.3,1.2),3.4,2.0,1.2),at(ell(1.7,1.5,1.2),5.6,3.0,1.0),at(ell(1.4,1.2,1.0),5.4,1.0,1.0)),Mat('O',line='R'));s.add(at(ell(2.0,.95,1.0),4.0,2.0,2.0),Mat('Y',line='O'));s.add(at(ell(.9,.5,.6),3.4,2.0,2.9),Mat('W',line='Y'))
    s.add(at(ell(1.0,1.2,.9),-4.3,-.6,.9,rz=-30),r())
    return s
@hand('P1340')
def _(c):
    c.st(-2.4,3.4,2.6,BIG).st(.1,3.4,2.6,BIG).st(-2.7,4.7,2.5,'EEE.|...E').st(.4,4.7,2.5,'.EEE|E...').st(.6,1.7,2.7,'.EEEE|EWWWW|EFFFF|.EEEE').st(-2.6,-1.2,2.6,'P.|P.|.P').cut()

@pic('P1341',36,40)
def _():
    s=S(5)
    legs(s,1.2,-5.2,.2,Mat('D'),Mat('J'),.85,1.0)
    s.add(at(ell(2.3,2.6,1.6),0,-2.4,0),Mat('W'))
    for x in(-1,1): s.add(cap((x*1.8,-1.2,.2),(x*4.0,.4,1.2),.72),Mat('W'));s.add(at(ell(1.1,1.35,.5),x*4.6,1.4,1.7),Mat('W',line='E'))
    s.add(at(ell(2.7,2.6,2.1),0,2.8,0),Mat('W',line='E'));s.add(both(at(ell(2.95,2.85,2.3),0,2.95,-.2),at(box(9,3,9),0,6.6,0)),Mat('A'))
    s.add(at(ell(2.8,1.0,1.9),.4,5.3,0,rz=-6),Mat('D'));s.add(at(ball(.4),.6,6.4,0),Mat('D'))
    s.add(at(torus(1.3,.6,'y'),0,.1,.3),Mat('R'));s.add(at(ell(.95,.6,.5),.0,-.6,1.9),Mat('R'))
    return s
@hand('P1341')
def _(c):
    c.pair(1.15,2.9,2.2,'.J.|JJJ|JWJ|JJJ|.J.').mid(1.35,2.2,'RRRRR|.RRR.').pair(1.9,1.9,1.9,'PP|PP')
    a=round(c.p(0,-.9,1.6)[1]);b=round(c.p(0,-4.6,1.6)[1])
    for y in range(a,b+1):
        if (y-a)%3==1: c.g[y]=['B' if q=='W' else q for q in c.g[y]]
    for x in(-1,1): c.st(x*4.6,2.5,2.2,'E.E.E|E.E.E')
    c.cut()

@pic('P1342',40,38)
def _():
    s=S(5);n=11
    for i in range(n):
        a=math.radians(-105+210*i/(n-1));s.add(at(ell(1.35,3.1,.4),3.0*math.sin(a),1.6+3.0*math.cos(a),-.6-.06*(i%2),rz=-math.degrees(a)),Mat('R' if i%2 else 'OY',share=None if i%2 else (.35,.65)))
    g=lambda sh=(.3,.7):Mat('MG',share=sh)
    s.add(at(ell(2.0,2.9,1.6),0,-3.4,0),g());s.add(at(ell(1.3,2.3,1.0),0,-3.6,.9),Mat('L'))
    for x in(-1,1): s.add(tube([(x*1.6,-2.4,.4),(x*3.0,-3.0,.8),(x*3.2,-4.3,1.2)],.55),g());s.add(at(ell(1.2,.55,1.2),x*1.7,-6.1,.8),g());s.add(at(ell(.75,.4,.7),x*3.3,-4.7,1.4),g())
    s.add(at(ell(2.5,2.1,1.9),0,1.8,.8),g((.15,.85)))
    for x in(-1,1): s.add(at(ball(1.05),x*1.5,3.3,1.2),g((.2,.8)))
    s.add(at(ell(1.6,.95,1.0),0,.7,2.1),Mat('R'))
    return s
@hand('P1342')
def _(c): c.pair(1.5,3.3,2.2,BIG).mid(.6,3.2,'EEEEEEEEE|EWRRRRRWE|ERRRRRRRE|.ERRRRRE.|..EEEEE..').pair(.45,1.9,2.8,'E').mid(-3.2,2.0,'GGG|...|GGG|...|GGG|...|GGG').cut()

@pic('P1343',36,40)
def _():
    s=S(5);w=lambda sh=(.25,.75):Mat('XW',share=sh)
    s.add(melt(.6,at(ell(4.2,3.7,3.0),0,1.0,0),at(box(2.4,1.8,1.9,.7),0,-3.2,.4)),w((.2,.8)))
    for x,y,k,m in((0,5.0,1.15,'R'),(-2.9,4.2,.95,'P'),(2.9,4.2,.95,'P'),(-4.6,2.3,.75,'O'),(4.6,2.3,.75,'O')):
        for i in range(5): a=i*2*math.pi/5;s.add(at(ell(.75*k,.75*k,.5),x+.95*k*math.sin(a),y+.95*k*math.cos(a),1.6),Mat(m))
        s.add(at(ball(.62*k),x,y,2.1),Mat('Y',line='O'))
    for x in(-1,1): s.add(at(ell(1.3,.55,.4),x*1.55,5.9,1.0,rz=x*-30),Mat('T'));s.add(at(ell(1.2,.5,.4),x*4.2,3.6,.9,rz=x*-50),Mat('T'))
    return s
@hand('P1343')
def _(c):
    for x in(-1.8,1.8): c.disc(x,.7,2.8,(4.3,'T'),(3.0,'J'))
    for x in(-1.8,1.8):
        a,b=c.col(x,.7,2.8),math.floor(c.p(x,.7,2.8)[1])
        for i,j in((0,-4),(0,4),(-4,0),(4,0),(3,3),(-3,3),(3,-3),(-3,-3)): c.g[b+j][a+i]='Y'
    c.mid(-1.2,3.0,'.E.|EEE|E.E').mid(-2.9,2.6,'E.E.E.E.E|EEEEEEEEE|E.E.E.E.E').mid(2.6,3.0,'.R.|RRR|.R.').pair(2.7,-1.7,2.6,'.P.|P.P|.P.').cut()

@pic('P1344',38,32)
def _():
    s=S(14);b=lambda sh=(.3,.7):Mat('EA',share=sh)
    s.add(at(ell(6.4,1.7,3.0),0,-3.4,0),Mat('BS',share=(.45,.55)))
    s.add(at(ell(4.0,1.9,2.0),1.0,-1.2,0),b());s.add(at(ell(3.0,1.2,1.4),1.2,-.3,.5),Mat('Z'))
    s.add(at(ell(2.8,2.6,1.9),-3.5,1.0,.5),b((.15,.85)));s.add(at(ell(1.9,1.3,1.0),-3.5,.1,1.9),Mat('Z'))
    for x in(-1,1): s.add(at(ball(.75),-3.5+x*2.2,3.0,0),b());s.add(at(ell(.65,1.1,.6),1.4+x*1.3,1.1,1.2,rz=x*28),b());s.add(at(ell(.8,1.3,.6),4.8+x*.9,.6,.4,rz=-14+x*14),b())
    return s
@hand('P1344')
def _(c):
    c.pair(1.15,1.7,2.4,EYE,cx=-3.5).mid(.65,3.0,'EEE|.E.',cx=-3.5).mid(-.2,2.8,'E.E.E|.E.E.',cx=-3.5).pair(1.7,.5,2.2,'PP',cx=-3.5)
    c.mid(2.9,1.6,'...EEEEE...|..EPRPRPE..|.EPRPRPRPE.|EPPRPRPRPPE|EPPRPRPRPPE|.EPPRPRPPE.|..EPPRPPE..|...EPPPE...|...ERRRE...|....EEE....',cx=1.4)
    for x,y in((-4.6,-3.4),(-1.5,-3.8),(1.8,-3.4),(4.4,-3.6)): c.st(x,y,2.9,'WW..WW|..WW..')
    c.cut()

@pic('P1345',34,40)
def _():
    s=S(4)
    s.add(at(ell(3.6,4.6,1.9),0,-.4,0),Mat('W',line='J'))
    for x in(-1,1): s.add(at(ball(.95),x*3.9,.2,-.2),Mat('R'))
    s.add(at(ell(3.6,1.6,1.7),0,4.0,-.2),Mat('NB',share=(.4,.6)))
    for x in(-2.9,-1.45,0,1.45,2.9): s.add(at(ball(.78),x,5.5-abs(x)*.22,.2),Mat('R' if x in(-2.9,0,2.9) else 'Y',line='A'))
    s.add(at(ell(1.1,1.0,.6),0,3.7,1.5),Mat('Y',line='A'))
    return s
@hand('P1345')
def _(c):
    c.pair(1.8,1.0,1.8,'.RRRRR.|RRRRRRR|RJJJJRR|JWWJJJR|RJJJJRR|RRRRRR.|.RRRR..',flip=True)
    c.pair(1.8,2.35,1.7,'JJ....|.JJJJ.|...JJJ'[::1] if 0 else '...JJJ|.JJJJJ|JJJ...',flip=True).mid(2.5,1.9,'.R.|RRR|RRR|.R.').mid(-.4,2.0,'J.J|JJJ')
    c.mid(-2.0,2.0,'.RR.RR.|RRRRRRR|JJJJJJJ|.RRRRR.|..RRR..').pair(2.2,-1.5,1.6,'RR.|.RR|..R|.RR',flip=True).mid(-3.6,1.6,'JJJ|JJJ|.J.').pair(1.4,-3.1,1.6,'BB|BB').cut()

@pic('P1346',38,38)
def _():
    s=S(6);b=lambda sh=(.3,.7):Mat('EA',share=sh)
    for x in(-1,1): s.add(at(cyl(.85,.8,.2),x*1.9,-5.6,.6),Mat('D'))
    s.add(at(ell(4.4,3.6,2.5),0,-2.0,-.4),b((.35,.65)))
    for i in range(7): x=-3.6+i*1.2;s.add(at(ell(.85,1.7,.7),x,-4.0-.1*(i%2),1.6-abs(x)*.25),b((.35,.65)))
    for x in(-1,1): s.add(tube([(x*2.0,3.4,.2),(x*3.9,3.7,.2),(x*4.6,5.6,.2)],.75,.3),Mat('ZW',share=(.4,.6)));s.add(at(ell(1.2,.6,.5),x*2.9,2.3,.3,rz=x*-16),b())
    s.add(at(ell(2.5,2.3,2.0),0,1.5,.9),b((.15,.85)));s.add(at(ell(1.8,1.25,1.2),0,-.1,2.1),Mat('Z'))
    s.add(melt(.3,*[at(ell(.95,1.0,.8),x,3.5-abs(x)*.3,1.9) for x in(-1.2,0,1.2)]),Mat('O'))
    for x in(-1,1):
        for i in range(4): s.add(at(ell(.95-.06*i,.72,.8),x*(2.9+.12*i),1.1-i*1.05,2.2),Mat('O'))
        s.add(at(cone(.85,.45,.6),x*3.4,-4.2,2.2),Mat('O'))
    return s
@hand('P1346')
def _(c): c.pair(1.05,1.6,2.7,EYE).pair(.65,.1,3.3,'EE').mid(-.6,3.2,'E...E|.EEE.').pair(3.3,-3.2,3.0,'EEE.EEE|EPPEPPE|EPPPPPE|EPPEPPE|EEE.EEE').cut()

@pic('P1347',34,40)
def _():
    s=S(6);r=lambda sh=(.25,.6,.15):Mat('MGL',share=sh)
    s.add(at(ell(2.9,2.9,1.9),0,-2.2,0),r());s.add(at(ell(2.7,2.4,1.9),0,2.7,.2),r())
    for x in(-1,1): s.add(at(ball(1.15),x*2.2,4.7,0),r());s.add(at(ell(1.05,1.6,1.1),x*2.7,-.6,.9,rz=x*32),r());s.add(at(ell(1.35,1.5,1.5),x*1.8,-5.0,.9),r())
    s.add(at(ell(1.25,.9,.8),0,1.9,1.9),r((.1,.4,.5)))
    return s
@hand('P1347')
def _(c):
    c.pair(1.15,3.2,2.1,'JJ|JJ|JJ').mid(2.3,2.7,'JJJ|.J.').mid(1.5,2.6,'E.E|.E.')
    W='WW.|W..'
    for x,y,z in((-1.4,4.4,1.7),(-1.5,-.7,1.7),(-2.4,5.2,.9),(-2.1,-4.3,2.1)): c.st(x,y,z,W)
    c.st(1.5,-4.3,2.1,W).st(2.0,5.2,.9,'W').mid(-2.4,2.0,'.RR.RR.|RRRRRRR|RRRRRRR|.RRRRR.|..RRR..|...R...').cut()

@pic('P1348',36,40)
def _():
    s=S(6);g=lambda sh=(.3,.7):Mat('MG',share=sh)
    s.add(at(ell(2.7,2.4,1.6),0,-1.2,-.4),g())
    s.add(at(ell(2.6,2.2,1.9),0,1.8,.1),Mat('Z'));s.add(cut(at(ell(3.2,2.6,2.0),0,1.0,.0),at(ell(2.1,1.6,3),0,2.2,1.2)),Mat('O'))
    s.add(at(cyl(4.2,.4,.2),0,3.8,.2),g());s.add(at(cone(2.5,2.1,1.5,.2),0,5.4,0),g());s.add(at(cyl(2.55,.55,.05),0,4.6,.05),Mat('J'))
    for x in(-1,1): s.add(cap((x*2.4,-1.0,.2),(x*4.2,-2.5,1.2),.8),g());s.add(at(ball(.85),x*4.1,-3.3,1.7),Mat('Z'))
    s.add(at(ell(4.0,2.5,2.2),0,-5.2,1.2),Mat('JD',share=(.45,.55)));s.add(at(torus(3.2,.5,'y'),0,-3.5,1.2),Mat('D',line='J'))
    s.add(melt(.2,*[at(ell(.95,.75,.8),x,y,1.4+z) for x,y,z in((-2.3,-2.8,.4),(-.8,-2.5,.9),(.8,-2.5,.9),(2.3,-2.8,.4),(0,-1.9,0),(-1.5,-2.2,0),(1.5,-2.2,0))]),Mat('Y',line='O'))
    return s
@hand('P1348')
def _(c):
    c.pair(1.15,2.5,2.0,'JJJJ|JWWJ|JWWJ|JJJJ',flip=True).mid(1.7,2.2,'PPP').mid(1.05,2.1,'E.....E|.EEEEE.').mid(4.55,2.6,'YYYYYYY|YYJJJYY|YYYYYYY').mid(-5.4,3.4,'..GGG..|..GGG..|GGGGGGG|GGGEGGG|GG.G.GG|...G...|...GG..').cut()

if __name__=='__main__': main()
