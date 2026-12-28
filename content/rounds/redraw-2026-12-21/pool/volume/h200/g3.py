"""The second hundred (hundred2.json), P1374–P1398. python3 h200/g3.py [codes…]"""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),'h100'))
from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)
def legs(s,x,y,z,m,shoe,r=.8,h=1.0,foot=(1.05,.6,1.3)):
    for q in(-1,1): s.add(at(cyl(r,h,.3),q*x,y,z),m);s.add(at(ell(*foot),q*x,y-h-.1,z+.4),shoe)

@pic('P1374',36,40)
def _():
    s=S(4)
    for i in range(12): a=i*math.pi/6;s.add(at(cone(.85,.1,.9,.05),4.4*math.sin(a),2.5+4.4*math.cos(a),-.6,rz=-math.degrees(a)),Mat('O'))
    s.add(at(ball(3.6),0,2.5,0),Mat('OY',share=(.2,.8)))
    s.add(at(ell(3.0,2.5,1.7),0,-5.0,0),Mat('MT',share=(.3,.7)));s.add(at(ell(2.2,1.0,1.4),0,-2.9,.4),Mat('B'));s.add(at(ell(1.25,.75,1.1),0,-1.9,.7),Mat('T'))
    for x in(-1,1):
        s.add(tube([(x*1.9,-2.8,.6),(x*3.9,-2.4,1.0),(x*4.3,-.4,1.4),(x*3.4,.6,2.0)],.5),Mat('E'))
        s.add(tube([(x*2.6,-4.4,.2),(x*4.4,-4.2,.4),(x*4.9,-5.4,.6)],.48),Mat('E'));s.add(tube([(x*2.3,-6.0,.2),(x*4.0,-6.4,.4),(x*4.3,-7.4,.6)],.48),Mat('E'))
    return s
@hand('P1374')
def _(c):
    c.pair(1.3,3.0,3.3,EYE).mid(1.7,3.5,'E.....E|.EEEEE.').pair(2.4,1.9,2.8,'RR|RR')
    n=c.col(0,0,2);a,b=round(c.p(0,-3.9,1.6)[1]),round(c.p(0,-7.2,1.0)[1])
    for y in range(a,b): c.g[y][n]='E' if c.g[y][n] in 'MT' else c.g[y][n]
    c.pair(1.3,-4.6,1.6,'WW|W.').pair(.5,-1.7,1.7,'W').mid(-2.9,1.8,'Y.Y.Y').cut()

@pic('P1375',40,38)
def _():
    s=S(6);h=lambda sh=(.25,.75):Mat('VH',share=sh)
    s.add(at(ell(3.6,2.2,2.0),0,-5.2,-.6),h())
    s.add(melt(.6,at(ell(3.3,2.3,2.0),0,3.0,0),at(ell(4.3,1.7,2.1),0,1.0,1.0)),h((.15,.85)))
    s.add(at(ell(4.1,2.3,1.9),0,-2.3,.8),h((.4,.6)))
    s.add(at(ell(3.5,2.2,1.6),0,-1.4,1.6),Mat('R',line='E'));s.add(at(ell(2.1,1.0,.9),0,-2.5,2.7),Mat('P'))
    for x in(-1,1): s.add(at(ell(.75,.85,.6),x*2.3,5.4,-.2),h());s.add(at(box(.6,.65,.5,.2),x*1.5,-2.95 if 0 else .2,3.0),Mat('W'));s.add(at(ell(1.0,.7,.6),x*2.0,2.3 if 0 else 1.6,2.7),h((.1,.9)))
    s.add(cap((1.2,-1.2,3.6),(7.4,-2.6,3.6),.52),Mat('B'));s.add(at(ell(1.3,1.1,1.0),6.4,-3.0,3.4),h())
    s.add(at(box(1.35,.75,.5,.15),.2,-.2,3.8,rz=-12),Mat('W'))
    return s
@hand('P1375')
def _(c):
    c.pair(1.5,3.8,2.0,EYE).pair(1.9,1.7,3.2,'EE|EE')
    c.st(-2.5,-.6,3.4,'.SS.SS.|SSWSSWS|SWSSSSS|.SS.SS.').cut()

@pic('P1376',40,40)
def _():
    s=S(0)
    for i in range(9): a=math.radians(-172+i*21.0);s.add(at(cone(.95 if i%2 else 1.1,.08,1.0 if i%2 else 1.5,.03),(5.0+(.3 if i%2 else .75))*math.sin(a),(5.0+(.3 if i%2 else .75))*math.cos(a),-.5,rz=-math.degrees(a)),Mat('O'))
    s.add(both(at(ell(4.7,4.7,2.0),0,0,0),at(box(6,9,9),-6,0,0)),Mat('OY',share=(.12,.88)))
    s.add(both(at(cyl(5.9,.6,.2,'z'),0,0,-.6),at(box(6,9,9),6.05,0,0)),Mat('N'));s.add(both(at(ell(4.7,4.7,2.0),0,0,0),at(box(6,9,9),6.05,0,0)),Mat('SW',share=(.4,.6)))
    return s
@hand('P1376')
def _(c):
    c.mid(-.1,2.2,'..E|..E|..E|..E|.EE|EEE').pair(2.0,1.3,1.8,'.EEEEE.|EWWWWWE|EWWJJWE|.EWJJE.|..EEE..',flip=True).pair(2.0,2.75,1.6,'.EEEE.|E....E',flip=True)
    c.mid(-2.3,2.0,'.RR.RR.|RRRRRRR|EEEEEEE|.RRRRR.|..RRR..').pair(3.0,-1.0,1.8,'.PP.|PPPP|.PP.')
    for x,y in((5.3,.4),(3.9,4.0),(3.9,-3.9),(5.0,2.4),(5.0,-2.3)): c.st(x,y,0,'.Y.|YYY|.Y.')
    c.cut()

@pic('P1377',38,40)
def _():
    s=S(5);z=lambda sh=(.2,.8):Mat('AZ',share=sh)
    legs(s,1.35,-5.0,0,z(),Mat('J'),1.0,1.0)
    s.add(at(ell(2.7,2.6,1.8),0,-2.0,0),Mat('R'));s.add(at(cyl(2.55,.5,.2),0,-3.2,.1),Mat('J'))
    for x in(-1,1): s.add(tube([(x*2.2,-.6,0),(x*3.9,.4,.2),(x*3.8,2.8,.3),(x*3.3,5.4,.4)],1.05,.7),z());s.add(at(ball(1.9),x*5.4,6.1,.3),Mat('JD',share=(.4,.6)))
    s.add(cap((-5,6.1,.3),(5,6.1,.3),.42),Mat('X'))
    for x in(-1,1): s.add(at(ell(.85,.75,.7),x*3.1,6.1,.8),Mat('Z'))
    s.add(at(ell(2.4,2.35,1.8),0,2.2,.4),z((.1,.9)))
    return s
@hand('P1377')
def _(c):
    c.pair(1.0,2.7,2.2,'JJ|JW|JJ').mid(1.55,2.3,'.EE...EE.|EEEEEEEEE|E.EE.EE.E').mid(.55,2.2,'EEE').pair(1.0,3.55,2.1,'EEE').mid(-3.2,2.5,'YYY|YYY')
    c.pair(5.4,6.7,1.9,'WW|WW')
    a,b=round(c.p(0,-.3,1.7)[1]),round(c.p(0,-2.6,1.8)[1])
    for y in range(a,b):
        if (y-a)%4>1: c.g[y]=['W' if q=='R' else q for q in c.g[y]]
    c.cut()

@pic('P1378',40,40)
def _():
    s=S(6);b=lambda sh=(.45,.55):Mat('JD',share=sh)
    s.add(cap((-6.4,-5.4,0),(5.6,-5.0,0),.75),Mat('EA',share=(.3,.7)));s.add(at(ell(1.7,.75,.6),4.8,-3.8,.3,rz=30),Mat('G'));s.add(at(ell(1.5,.7,.6),-5.4,-6.6,.3,rz=-20),Mat('G'))
    s.add(melt(.5,at(ell(3.3,2.6,2.0),-1.2,-1.4,0,rz=28),at(ell(2.3,2.1,1.9),1.0,2.4,.2)),b((.3,.7)))
    s.add(at(ell(1.4,2.6,.8),-4.2,-3.4,-.4,rz=-52),b());s.add(at(ell(2.7,1.4,1.0),-1.7,-1.6,1.4,rz=34),b((.6,.4)))
    for x,y,r in((-.6,4.3,34),(.4,4.8,12)): s.add(at(ell(.4,1.1,.3),x,y,0,rz=r),b())
    for x in(-.7,.9): s.add(cap((x,-3.4,.6),(x+.1,-4.4,.6),.35),Mat('O'));s.add(at(ell(.95,.4,.8),x+.3,-4.6,.7),Mat('O'))
    s.add(at(cone(1.05,.15,2.1,.1),4.3,2.5,.3,rz=-96),Mat('X'));s.add(at(cone(.75,.15,1.6,.1),3.9,1.4,.2,rz=-108),Mat('X'))
    s.add(at(plate([(-1.3,1.1),(2.6,.9),(2.6,-1.3),(-1.3,-1.8)],1.0,.15),5.2,.9,1.0,rz=-6),Mat('OY',share=(.12,.88)))
    return s
@hand('P1378')
def _(c):
    c.st(1.6,2.9,2.2,'.WWWW.|WWWWWW|WWWJJW|WWWJJW|.WWWW.').st(5.0,1.2,2.0,'OO.|OOO|.OO').st(6.7,.2,2.0,'OO|OO').st(6.6,1.6,2.0,'O')
    c.st(-2.6,-1.2,2.5,'EE..|.EE.|..EE').st(-1.0,-2.0,2.5,'EE..|.EE.|..EE').cut()

@pic('P1379',36,39)
def _():
    s=S(8);w=lambda sh=(.2,.8):Mat('XW',share=sh)
    s.add(at(box(4.6,3.0,2.6,.3),0,-3.6,0),w());s.add(at(box(4.9,.5,2.8,.2),0,-.4,0),w());s.add(at(box(1.3,3.0,1.3,.2),3.0,2.4,-1.0),w());s.add(at(box(1.6,.45,1.5,.15),3.0,5.4,-1.0),Mat('R'))
    s.add(at(box(5.0,.5,2.9,.2),0,-6.7,0),Mat('R'))
    s.add(at(ell(2.9,1.4,1.5),-1.0,1.1,.4),Mat('B'));s.add(at(ell(1.9,1.8,1.6),-2.2,2.8,.7),Mat('Z'));s.add(at(ell(2.15,1.0,1.7),-2.2,4.3,.5),Mat('R'));s.add(at(ell(2.2,.55,1.8),-2.2,3.6,.6),Mat('Y'))
    for x in(-3.4,.6): s.add(at(ball(.65),x,.5,2.2),Mat('Z'))
    return s
@hand('P1379')
def _(c):
    c.mid(-4.4,2.7,'...EEEEEEE...|..EJJJJJJJE..|.EJJJJJJJJJE.|EJJJJJJJJJJJE|EJJJJOJJJJJJE|EJJJJOOJOJJJE|EJJOJOOOOJJJE|EJOOOOYOOOJJE|EJOOYYYYOOOJE|EJOYYWWYYOOJE|EEEEEEEEEEEEE')
    c.pair(.7,2.6,2.3,'JJ|JJ|JJ',cx=-2.2).mid(1.75,2.4,'E...E|.EEE.',cx=-2.2).pair(1.3,2.0,2.1,'RR',cx=-2.2)
    F='.R.R.|RRRRR|.RYR.|RRRRR|.R.R.'
    c.pair(3.6,-3.0,2.7,F).pair(3.6,-5.2,2.7,F.replace('R','B'));y=round(c.p(0,-1.3,2.7)[1])
    for x in range(len(c.g[0])):
        if c.g[y][x]=='W' or c.g[y][x]=='X': c.g[y][x]='R' if (abs(x-c.col(0,0,0))//2)%2 else 'B'
    c.st(3.0,6.8,-1,'.EEEEE.|EWWWWWE|EWWWWWE|.EEEEE.'[:0]+'.').cut()

@pic('P1380',38,40)
def _():
    s=S(6);w=lambda sh=(.18,.82):Mat('XW',share=sh)
    s.add(tube([(2.6,-5.6,-1.4),(5.6,-5.0,-1.4),(5.6,-2.2,-1.4),(6.4,-.6,-1.4)],1.05,.9),w());s.add(at(ell(1.0,1.4,.9),6.7,.5,-1.3,rz=-20),Mat('J'))
    s.add(at(cone(4.3,2.4,3.0,.4),0,-3.6,-.6),Mat('FR',share=(.25,.75)))
    s.add(at(ell(1.9,3.3,1.6),0,-3.4,1.4),w());s.add(at(torus(2.5,.95,'y'),0,-.9,.2),Mat('W'))
    for x in(-1,1): s.add(at(ball(.75),x*2.3,3.3,.2),w());s.add(at(ell(.75,1.2,.7),x*1.4,-2.6,2.8,rz=x*-30),w());s.add(cap((x*2.7,-1.6,1.8),(x*3.2,-6.3,2.0),.6),Mat('W'))
    s.add(at(ell(2.5,2.2,2.0),0,2.0,.4),w((.12,.88)));s.add(at(ell(1.3,.95,1.2),0,.9,2.2),w((.08,.92)))
    s.add(at(plate([(-1.7,-1.0),(-2.1,1.4),(-1.0,.5),(0,1.8),(1.0,.5),(2.1,1.4),(1.7,-1.0)],.7,.08),0,5.0,.2),Mat('OY',share=(.25,.75)))
    return s
@hand('P1380')
def _(c):
    c.pair(1.1,2.3,2.3,EYE).mid(1.3,3.4,'PPP|.P.').mid(.5,3.2,'E.E.E|.E.E.').pair(1.75,1.2,2.2,'PP').mid(4.5,1.2,'R..R..R|R..R..R')
    for x,y in((.9,-1.0),(2.3,-.6),(3.0,-3.0),(3.1,-4.4),(3.2,-5.8)): c.pair(x,y,2.8,'J|J')
    c.mid(-1.3,3.6,'YYY|YRY|YYY').cut()

@pic('P1381',34,40)
def _():
    s=S(5);z=lambda sh=(.25,.75):Mat('AZ',share=sh)
    sh=melt(1.2,at(ell(4.1,3.5,2.2),0,3.0,-.6),at(ell(4.6,3.8,2.3),0,-3.0,-.6));inn=melt(1.0,at(ell(3.0,2.65,3),0,3.0,1.6),at(ell(3.4,3.0,3),0,-3.0,1.6))
    s.add(cut(sh,inn),z((.2,.8)));s.add(melt(1.0,at(ell(3.1,2.7,.6),0,3.0,-.8),at(ell(3.5,3.0,.6),0,-3.0,-.8)),Mat('E'))
    for y,k in((3.0,2.4),(-3.0,2.75)): s.add(at(ell(k,k*.94,1.5),0,y,.8),Mat('FR' if 0 else 'AO',share=(.2,.8)))
    s.add(at(cone(.75,.4,.6,.1),0,6.5,-.5),Mat('A'))
    for x in(-1,1): s.add(at(ell(.95,.75,.5),x*.95,5.2,2.2,rz=x*-20),Mat('R'))
    s.add(at(ball(.5),0,5.2,2.5),Mat('R'));s.add(at(ell(2.0,.8,1.4),0,-.7,1.6),Mat('B'));s.add(at(ball(.55),0,.25,1.9),Mat('W'))
    return s
@hand('P1381')
def _(c):
    c.pair(1.0,3.2,2.2,EYE).mid(2.0,2.3,'E...E|.EEE.').pair(1.8,2.3,2.0,'RR|RR')
    c.pair(1.15,-3.0,2.4,'J...J|.JJJ.').mid(-4.2,2.5,'EEE|ERE|EEE').pair(2.0,-3.9,2.2,'RR|RR')
    n=c.col(0,0,0)
    for y,r in enumerate(c.g):
        for x,q in enumerate(r):
            if q=='Z' and ((abs(x-n)+y)%5==0 and (abs(x-n)-y)%3!=0): c.g[y][x]='A'
    c.cut()

@pic('P1382',40,40)
def _():
    s=S(6)
    for x in(-1,1): s.add(cap((x*2.4,-4.6,.5),(x*4.8,-7.2,2.0),.42),Mat('X'))
    for y,w in((-5.6,3.6),(-6.7,4.6)): s.add(at(box(w,.32,.4,.1),0,y,.4),Mat('A'))
    s.add(melt(.4,at(box(5.6,2.0,2.0,1.3),0,-2.8,1.6),at(ell(3.4,1.2,1.6),0,-4.2,2.0)),Mat('R'))
    for x,m,y in((-3.9,'G',1.0),(0,'P',2.0),(3.9,'A',1.0)): s.add(at(ell(1.8,1.75,1.4),x,y,.4 if x else 0),Mat(m))
    s.add(cap((-5.2,-.4,-.4),(-6.0,4.2,-.4),.55),Mat('G'));s.add(cap((5.2,-.4,-.4),(6.0,4.2,-.4),.55),Mat('A'))
    for q in(-1,1):
        s.add(cap((q*1.6,.6,-.8),(q*2.5,5.4,-.8),.5),Mat('P'))
        s.add(at(ball(.8),-3.9+q*.95,2.7,.5),Mat('G'));s.add(at(ell(.65,.75,.4),q*1.1,3.7,.1,rz=-q*24),Mat('P'));s.add(at(ball(.65),3.9+q*1.4,2.4,.2),Mat('A'))
    s.add(at(ell(1.15,.85,.8),3.9,.5,1.5),Mat('W'))
    return s
@hand('P1382')
def _(c):
    c.pair(.95,2.8,1.2,'WW|JJ',cx=-3.9).mid(.7,1.8,'.EEEEE.|EWWWWWE|ERRRRRE|.EEEEE.',cx=-3.9)
    c.pair(.85,2.5,1.5,'JJ|JJ').mid(1.75,1.6,'E.E').mid(.85,1.6,'.EEEEE.|ERRRRRE|ERRRRRE|.EEEEE.')
    c.pair(.75,1.6,1.8,'JJ|JJ',cx=3.9).mid(.85,2.2,'EE.'[:0]+'EEE',cx=3.9).mid(.2,2.2,'ERRRE|.EEE.',cx=3.9)
    c.mid(-2.6,3.6,'....YY.|...YY..|..YYYYY|...YYY.|...YY..|..YY...|..Y....').pair(4.2,-2.8,3.4,'YYY|YWY|YYY').cut()

@pic('P1383',39,39)
def _():
    s=S(5);g=lambda i:Mat('G' if i%2 else 'M')
    P=[((0,3.0),(.3,5.0),(-.4,6.6)),((1.6,2.8),(2.8,4.6),(2.6,6.4)),((2.4,2.0),(4.4,3.2),(5.4,4.8)),((2.6,1.0),(4.6,1.2),(5.9,2.2)),((2.4,0),(4.2,-1.0),(5.6,-.6)),((2.0,-.8),(3.2,-2.4),(4.9,-3.0))]
    s.add(at(ell(3.0,2.7,1.8),0,1.6,-.6),Mat('M'))
    for i,p in enumerate(P):
        for q in((1,) if i==0 else(-1,1)):
            s.add(tube([(q*x,y,-.2) for x,y in p],.62,.55),g(i));x,y=p[-1];s.add(at(ell(.95,.8,.8),q*x,y,.1),g(i))
    s.add(at(ell(2.4,2.4,1.9),0,.7,.6),Mat('Z'));s.add(at(cyl(.8,.8,.2),0,-2.4,0),Mat('Z'));s.add(at(ell(3.3,1.9,1.6),0,-4.6,-.2),Mat('W'));s.add(at(torus(1.5,.5,'y'),0,-3.0,.3),Mat('Y'))
    return s
@hand('P1383')
def _(c):
    c.pair(1.05,.8,2.4,'JJJJ.|JWJJJ|JJJJ.|.JJ..',flip=True).pair(1.05,1.8,2.3,'EEE',flip=True).mid(-.7,2.5,'R...R|.RRR.').pair(1.7,-.1,2.2,'PP')
    for i,(x,y) in enumerate(((-.4,6.6),(2.6,6.4),(5.4,4.8),(5.9,2.2),(5.6,-.6),(4.9,-3.0))):
        if i==0: c.st(x,y+.1,.9,'J.J').st(x,y+1.0,.5,'R|.'[:1])
        else: c.pair(x,y+.1,.9,'J.J')
    c.mid(-4.6,1.5,'Y.....Y|.Y...Y.|..YYY..|...Y...').cut()

@pic('P1384',32,38)
def _():
    s=S(3);s.add(at(box(3.6,6.0,1.6,.5),-1.9,0,0),Mat('S'));s.add(at(box(1.7,6.0,.8,.5),4.0,0,.6),Mat('S'))
    return s
@hand('P1384')
def _(c):
    W,Hh=33,39;c.g=[['.']*W for _ in range(Hh)];G=c.g
    def R(y,x,hh,ww,ch):
        for j in range(hh):
            for i in range(ww): G[y+j][x+i]=ch
    R(0,1,38,20,'E');R(1,0,36,22,'E');R(1,1,36,20,'S');R(2,3,11,16,'E');R(3,4,9,14,'W');R(14,3,22,16,'E');R(15,4,20,14,'W')
    for y in(21,28): R(y,4,1,14,'E')
    R(38,2,1,5,'E');R(38,15,1,5,'E')
    R(1,23,37,9,'E');R(2,22,35,11,'E');R(2,23,35,9,'S');R(4,24,31,7,'E');R(5,25,29,5,'W')
    for y in(13,23): R(y,25,1,5,'E')
    c.put(5,4,'.PPPPP.|PPWPPPP|PPPPPPP|EEEEEEE|EBBBBBE|EBWWWBE|EBBBBBE').put(3,13,'.RR.|RRRR|RRRR|RRRR|OOOO|OOOO|OOOO|.EE.|.EE.')
    c.put(15,4,'.EEE.|.EBE.|EWWWE|EBBBE|EWWWE|EWWWE').put(16,10,'.....YY|...YYYY|.YYYOOY|YYOYOOY|YYYYYYY')
    c.put(23,4,'GRRJRRJRRJRRG|GRRRRJRRRRRRG|.GRRRRRRRRRG.|..GGGGGGGGG..|...GGGGGGG...'.replace('J','E'))
    c.put(30,4,'.E..|RRRR|RWRR|RRRR|.RR.').put(30,9,'.E..|GGGG|GWGG|GGGG|.GG.').put(31,14,'YYYY|YWYY|YYYY|.YY.')
    c.put(6,25,'..O..|..O..|.OOO.|OOOOO|OWWWO|OOOOO|OOOOO').put(16,25,'..R..|..R..|.RRR.|RRRRR|RWWWR|RRRRR|RRRRR').put(26,25,'..G..|..G..|.GGG.|GGGGG|GWWWG|GGGGG|GGGGG|GGGGG')
    c.cut()

@pic('P1385',40,38)
def _():
    s=S(7)
    for x in(-1,1): s.add(at(cyl(2.9,1.35,.6,'x'),x*4.5,-3.2,1.0),Mat('JD',share=(.55,.45)));s.add(cap((x*1.6,-1.0,.2),(x*3.2,-3.0,.4),.42),Mat('X'))
    s.add(cap((-3.2,-3.4,.4),(3.2,-3.4,.4),.5),Mat('X'))
    s.add(at(box(4.2,1.7,2.0,.6),0,.9,.4),Mat('R'));s.add(at(cone(3.6,2.7,1.5,.3),0,4.0,-.4),Mat('R'));s.add(at(box(4.5,.5,.6,.2),0,-.8,2.6),Mat('X'))
    return s
@hand('P1385')
def _(c):
    c.mid(3.9,2.0,'..EEEEEEEEEEEEE..|.ESSSSSSSSSSSSSE.|.ESSWWSSSSSSSSSE.|ESSWWSSSSSSSSSSSE|ESSSSSSSSSSSSSSSE|EEEEEEEEEEEEEEEEE').pair(2.9,1.3,2.5,'EEEEE|EYYYE|EYWYE|EEEEE')
    c.mid(1.0,2.5,'EEEEEEEEEEE|EWEWEWEWEWE|EWWWWWWWWWE|EWEWEWEWEWE|EEEEEEEEEEE')
    for y in range(len(c.g)):
        a=round(c.p(0,-.6,2.4)[1]);b=round(c.p(0,-6.0,1.0)[1])
        if a<y<=b and (y-a)%3==0: c.g[y]=['X' if q in 'JD' and (i%5 in(1,2,3)) else q for i,q in enumerate(c.g[y])]
    for x in(2.0,): c.pair(x,5.9,.4,'EEE|EYE|EYE'[:0]+'YYY|YYY')
    c.cut()

@pic('P1386',36,40)
def _():
    s=S(6);x_=lambda sh=(.3,.7):Mat('DX',share=sh)
    s.add(melt(.5,at(ell(3.6,3.7,2.9),0,-.4,0),at(cyl(3.4,1.8,.5),0,-3.2,0)),x_((.25,.75)));s.add(at(cyl(3.9,.55,.25),0,-5.2,0),Mat('Y'))
    s.add(at(ell(2.7,2.5,1.2),0,-1.6,2.1),Mat('J'))
    s.add(at(ell(2.1,2.0,1.4),0,-1.7,2.8),Mat('OY',share=(.15,.85)))
    s.add(both(at(cut(ell(3.9,3.2,3.4),ell(3.2,2.6,2.9)),0,1.5,.4,rx=-20),at(box(9,1.3,9),0,2.6,3.0)),Mat('W',line='E'))
    for i,(a,b) in enumerate(((0,3.2),(-1.0,4.6),(-2.4,5.6),(-3.9,5.4))): pass
    s.add(tube([(0,3.2,-.2),(-.2,5.4,-.3),(-1.8,6.8,-.3),(-3.8,6.2,-.3)],.9,1.25),Mat('FR',share=(.25,.75)))
    return s
@hand('P1386')
def _(c):
    c.pair(.95,-1.3,4.1,EYE).mid(-2.2,4.3,'.OOO.|OOOOO|.OOO.').pair(1.65,-2.3,3.9,'RR')
    n=c.col(0,0,3);y=round(c.p(0,2.5,3.6)[1])
    for q in(-1,1):
        for i in(2,5,8): c.g[y][n+q*i]='E';c.g[y+1][n+q*i]='E'
    c.pair(3.4,-3.2,1.6,'YY|YY').cut()

@pic('P1387',35,40)
def _():
    s=S(4)
    pat=lambda P:np.where(np.floor((P[:,1]+20-.35*np.abs(P[:,0]))/.72)%2==0,0,-1)
    s.add(melt(.8,at(ell(4.0,3.0,1.6),0,3.2,-.4),at(plate([(-3.6,3.0),(-5.0,-3.4),(-3.6,-5.6),(3.6,-5.6),(5.0,-3.4),(3.6,3.0)],.8,.3),0,0,-.6)),Mat('Y',pattern=pat,subs=[Mat('B')]))
    s.add(at(ell(2.7,3.6,1.6),0,.7,.6),Mat('AO',share=(.15,.85)))
    for x in(-1,1): s.add(at(ell(.6,1.1,.5),x*2.75,1.0,.4),Mat('O'))
    s.add(at(box(2.9,.45,.6,.15),0,3.6,1.0),Mat('Y'));s.add(at(cone(.55,.75,1.4,.15),0,-4.3,1.6),Mat('N'));s.add(at(ell(.75,1.1,.6),0,5.0,1.4),Mat('Y'))
    return s
@hand('P1387')
def _(c):
    c.pair(1.25,1.4,2.2,'JJJJJ.|JWWJJJ|JWJJJ.'[:0]+'.JJJJJJJ|JWWJJWWJ|.JJJJJJ.',flip=True).pair(1.25,2.4,2.1,'NNNNNN',flip=True).mid(.1,2.4,'E|E|E|.'[:5]).mid(-.5,2.4,'EEE').mid(-1.35,2.3,'E.....E|.RRRRR.|..RRR..')
    c.mid(5.2,2.0,'R.R|.Y.|.R.'[:3]).mid(4.6,2.0,'R').mid(-3.9,2.4,'YYY').mid(-4.8,2.4,'YYY').cut()

@pic('P1388',36,40)
def _():
    s=S(6);v=lambda sh=(.3,.7):Mat('VH',share=sh)
    s.add(at(cone(3.6,2.0,2.4,.4),0,-2.4,-.6),v((.45,.55)))
    s.add(at(ell(2.3,2.2,1.8),0,2.0,.2),Mat('Z'));s.add(at(ell(3.0,2.0,2.2),0,4.4,0),v());s.add(at(ell(1.6,1.2,1.4),0,6.0,0),v((.2,.8)))
    for x in(-1,1): s.add(at(torus(.55,.2),x*2.5,.6,.4),Mat('Y'))
    s.add(at(cone(2.6,1.8,.7,.2),0,-6.6,1.6),Mat('Y'));s.add(at(ball(2.9),0,-3.4,1.8),Mat('S'))
    for x in(-1,1): s.add(cap((x*2.4,-.9,0),(x*4.4,-2.6,1.0),.95),v());s.add(at(ell(.85,1.4,.8),x*3.5,-3.4,2.8,rz=x*-10),Mat('Z'))
    return s
@hand('P1388')
def _(c):
    c.pair(1.0,2.1,2.0,EYE).mid(.8,2.1,'R...R|.RRR.').pair(1.6,1.3,1.8,'RR').mid(4.0,2.3,'.YYY.|YRRRY|YRWRY|YRRRY|.YYY.')
    c.mid(-3.4,4.7,'...Y...|...Y...|YYYYYYY|.YYYYY.|..YYY..|.YY.YY.|.Y...Y.').st(-1.6,-2.1,4.2,'WWW|WW.').st(1.7,-4.6,4.2,'W').cut()

@pic('P1389',36,40)
def _():
    s=S(14);p=lambda sh=(.25,.75):Mat('PK',share=sh)
    s.add(at(cyl(5.2,.35,.1),0,-4.6,0),Mat('B'));s.add(at(cyl(4.0,.45,.1),0,-4.5,0),Mat('J'))
    for x,z in((-4.4,1.5),(4.4,1.5),(-1.9,3.9),(1.9,3.9)): s.add(cap((x,-4.9,z),(x*1.04,-7.0,z),.36),Mat('X'))
    s.add(at(ell(2.5,2.3,1.9),0,.4,0),p())
    for x in(-1,1): s.add(cap((x*2.0,1.2,.2),(x*4.2,2.9,.4),.72),p());s.add(cap((x*1.4,-1.0,.4),(x*2.6,-2.4,.8),.8),p());s.add(at(ell(.8,1.0,.5),x*1.9,6.0,.1,rz=x*-24),p())
    s.add(at(ell(2.6,2.3,2.0),0,3.9,.4),p((.12,.88)));s.add(at(ell(1.25,.9,.8),0,3.3,2.2),p((.3,.7)))
    return s
@hand('P1389')
def _(c):
    c.pair(1.3,4.3,2.3,EYE).mid(3.3,3.0,'E.E').mid(2.2,2.4,'EEEEE|ERRRE|.EEE.').pair(4.2,3.2,1.2,'E').pair(2.6,-2.8,1.6,'EEE')
    c.cut()

@pic('P1390',38,40)
def _():
    s=S(5)
    legs(s,1.35,-5.1,0,Mat('B'),Mat('A'),1.0,1.0)
    s.add(at(ell(2.8,2.7,1.8),0,-2.2,0),Mat('R'))
    for x in(-1,1): s.add(cap((x*2.4,-1.0,.2),(x*3.6,-3.0,1.0),.9),Mat('R'));s.add(at(ball(.8),x*3.7,-3.6,1.3),Mat('Z'))
    s.add(at(ell(2.4,2.2,1.9),0,2.4,.1),Mat('Z'));s.add(melt(.4,at(ell(2.6,1.8,1.7),0,.8,.7),at(ell(1.5,1.2,1.2),0,-.8,1.0)),Mat('EA',share=(.2,.8)))
    s.add(both(at(ell(2.7,2.4,2.1),0,3.2,0),at(box(9,2,9),0,5.7,0)),Mat('D'));s.add(at(cyl(2.75,.5,.2),0,3.7,.05),Mat('X'))
    s.add(cap((4.6,-5.8,1.4),(4.6,3.6,1.4),.42),Mat('A'));s.add(plate([(4.2,3.4),(6.4,4.2),(6.9,2.6),(6.4,.9),(4.2,1.7)],.5,.12),Mat('W'));s.add(at(box(.75,.95,.6,.1),4.4,2.6,1.2),Mat('X'))
    s.add(at(ball(.85),4.5,-3.4,2.0),Mat('Z'))
    return s
@hand('P1390')
def _(c):
    c.pair(.95,2.5,2.0,'JJ|JW|JJ').mid(1.8,2.3,'ZZZ|ZZZ').mid(1.0,2.6,'E...E|.EEE.')
    a,b=round(c.p(0,.6,1.6)[1]),round(c.p(0,-4.8,1.6)[1]);n=c.col(0,0,0)
    for y in range(a,b+1):
        for x in range(len(c.g[0])):
            if c.g[y][x]=='R' and (abs(x-n)%4==2 or (y-a)%4==2): c.g[y][x]='J' if abs(x-n)%4==2 and (y-a)%4==2 else 'E' if 0 else 'J'
    c.pair(1.5,-3.6,1.9,'BB|BB|YY|BB|BB').cut()

@pic('P1391',38,40)
def _():
    s=S(4)
    s.add(at(box(4.4,4.3,.9,1.0),0,1.6,0),Mat('T'));s.add(at(cyl(3.7,.5,.15,'z'),0,1.6,.8),Mat('XW',share=(.12,.88)))
    s.add(tube([(-5.4,-6.6,.6),(-2.6,-7.0,.6),(-1.0,-5.6,.6)],.42),Mat('J'));s.add(melt(.3,at(box(1.7,1.2,.8,.5),.6,-4.8,.8),at(ell(1.0,.8,.7),-.5,-5.5,.8)),Mat('O'))
    for x in(-.1,1.2): s.add(cap((x,-3.7,.8),(x,-2.8,.8),.28),Mat('X'))
    return s
@hand('P1391')
def _(c):
    c.pair(1.45,2.3,1.6,'.EEE.|EJJJE|EJWJE|EJJJE|EJJJE|.EEE.'.replace('JWJ','WWJ'))
    c.pair(1.6,3.9,1.6,'EEE.|...E',flip=True).mid(-.2,1.6,'.EEE.|ERRRE|ERRRE|ERRRE|.EEE.').pair(2.5,.8,1.5,'PP|PP')
    c.pair(.65,-4.6,1.7,'JJ|JJ',cx=.6).mid(-5.4,1.7,'E.E|.E.',cx=.6)
    c.pair(3.4,-4.1,.5,'..YY|.YY.|YYYY|..YY|.YY.|YY..',flip=True,cx=.9).cut()

@pic('P1392',35,40)
def _():
    s=S(5);f=lambda sh=(.35,.65):Mat('EA',share=sh)
    for i in range(9): a=math.radians(-120+30*i);s.add(at(ell(1.4,2.0,.8),3.4*math.sin(a),1.0+3.4*math.cos(a),-.8,rz=-math.degrees(a)),f())
    for x in(-1,1): s.add(at(ball(.85),x*4.2,1.6,-.2),Mat('P'))
    s.add(at(ell(3.3,3.7,2.0),0,.8,0),f((.25,.75)));s.add(at(ell(2.5,2.4,1.3),0,-4.0,.4),Mat('OY',share=(.3,.7)));s.add(at(cone(.4,1.8,1.2,.2),0,-6.2,.5),Mat('Y'))
    for x in(-1,1): s.add(at(ell(1.15,2.6,1.0),x*1.65,-.9,1.7,rz=x*8),Mat('S'))
    s.add(at(ell(.75,2.9,1.1),0,-.5,2.2),Mat('R'));s.add(at(ell(1.35,.85,.9),0,-2.7,2.5),Mat('R'))
    s.add(at(ell(2.6,.75,1.0),0,2.9,1.6),f((.5,.5)))
    return s
@hand('P1392')
def _(c):
    c.pair(1.35,1.9,2.4,'.JJJ.|JOOJJ|JOWJJ|.JJJ.'.replace('O','O'))
    n=c.col(1.65,0,2);
    for i,y in enumerate((.6,-.2,-1.0,-1.8)): c.pair(1.8,y,2.6,'NNN|...' if 0 else '.BBB|BB..',flip=True)
    c.pair(.55,-2.7,3.3,'E').mid(-3.8,1.8,'E.......E|.EEEEEEE.').cut()

@pic('P1393',40,38)
def _():
    s=S(8);a=lambda sh=(.3,.7):Mat('EA',share=sh)
    s.add(at(box(5.4,.6,1.6,.15),0,-3.6,0),a());
    for x in(-2.8,1.4) if 0 else(-.6,): s.add(cap((-3.0,-3.4,1.1),(-.3,1.4,1.1),.55),a());s.add(cap((2.4,-3.4,1.1),(-.3,1.4,1.1),.55),a())
    s.add(cap((-4.6,-1.9,0),(3.6,4.0,0),.55),Mat('O'));s.add(at(ball(.75),-.3,1.3,1.3),Mat('X'))
    s.add(at(ell(2.0,.8,1.4),4.4,4.3,0,rz=36),Mat('O'));s.add(at(ell(2.3,2.1,1.9),4.6,6.0,0),Mat('MG',share=(.0001,.9999)))
    s.add(at(box(1.1,1.1,1.0,.2),-4.8,-1.0,0),Mat('DX',share=(.35,.65)))
    for x in(-3.9,3.9): s.add(at(cyl(1.75,.45,.15,'z'),x,-4.6,1.8),a((.2,.8)))
    return s
@hand('P1393')
def _(c):
    for x in(-3.9,3.9): c.disc(x,-4.6,2.3,(3.0,'O'),(1.6,'X'));c.st(x,-4.6,2.3,'..E..|..E..|EE.EE|..E..|..E..')
    for d in(-1.3,-.35,.6,1.5):
        for i in range(12):
            t=-1.8+i*.33;x=4.6+d*math.sqrt(max(0,1-(t/2.2)**2));X=c.col(x,0,1.8);Y=round(c.p(0,6.0+t,1.8)[1])
            if 0<=Y<len(c.g) and c.g[Y][X]=='G': c.g[Y][X]='M'
    c.pair(.75,6.2,1.9,'JW|JJ|JJ',cx=4.6).mid(5.3,1.9,'RRR',cx=4.6)
    c.cut()

@pic('P1394',38,40)
def _():
    s=S(6);g=lambda sh=(.25,.75):Mat('MG',share=sh)
    legs(s,1.3,-5.4,0,Mat('V'),Mat('E'),.95,.9)
    s.add(at(ell(2.7,2.5,1.7),0,-3.0,0),Mat('V'))
    for x in(-1,1): s.add(at(cone(1.15,.1,1.7,.1),x*3.3,3.5,-.2,rz=-x*38),g());s.add(at(ell(.5,.95,.3),x*3.1,3.2,.6,rz=-x*38),Mat('R'))
    s.add(at(ell(3.0,2.6,2.1),0,1.7,.2),g((.15,.85)))
    for i in range(5): y=5.6-abs(i-2)*.5;s.add(at(ell(.75,1.4,.7),(i-2)*.75,y-.6,.1,rz=-(i-2)*16),Mat('O'))
    s.add(at(ell(1.25,.95,1.5),0,1.3,2.4),g((.25,.75)))
    s.add(cap((-2.2,-1.8,.2),(-3.9,-3.4,.8),.8),g());s.add(at(ball(.85),-4.0,-3.9,1.0),g());s.add(cap((2.2,-1.8,.4),(3.6,-2.4,1.4),.8),g())
    s.add(at(cyl(2.2,.45,.15,'z'),4.3,-2.6,1.8),Mat('OY',share=(.2,.8)));s.add(at(ell(.6,.9,.5),2.4,-3.0,2.6),g())
    return s
@hand('P1394')
def _(c):
    c.pair(1.5,2.5,2.3,'WWWW|WWJJ|WWJJ|WWWW',flip=True).pair(1.5,3.35,2.2,'EEEE..|..EEEE',flip=True).pair(.5,.95,3.8,'E')
    c.mid(-.1,2.4,'E..........'[:0]+'EE.......EE|.EEEEEEEEE.').pair(1.0,.15,2.6,'WW|WW')
    c.st(4.5,-2.6,2.5,'..O..|.OOO.|OOOOO|.OOO.|..O..').mid(-3.8,1.9,'EEEEEEEEEEE|EEEEYYYEEEE').cut()

@pic('P1395',32,40)
def _():
    s=S(6)
    s.add(at(cone(3.7,3.0,3.1,.5),0,-3.6,0),Mat('FR',share=(.22,.78)))
    s.add(at(ell(4.0,3.5,3.4),0,2.7,0),Mat('J'));s.add(both(at(ell(3.7,3.1,3.3),0,2.2,.5),at(box(3.4,2.3,9,.6),0,1.3,0)),Mat('Z'));s.add(at(ell(1.9,1.1,1.4),0,6.3,-.2),Mat('J'))
    for x in(-1,1): s.add(at(ell(1.2,.85,.5),x*3.0,5.2,1.0,rz=x*-30),Mat('R'))
    s.add(at(torus(2.8,.5,'y'),0,-.9,0),Mat('Y'))
    return s
@hand('P1395')
def _(c):
    c.pair(1.5,2.0,3.6,'J...J|.JJJ.').mid(.8,3.7,'RRR|.R.').pair(2.4,1.2,3.2,'PP|PP')
    F=lambda k:f'.{k}{k}.{k}{k}.|{k}{k}{k}{k}{k}{k}{k}|.{k}{k}Y{k}{k}.|{k}{k}{k}{k}{k}{k}{k}|.{k}{k}.{k}{k}.'
    c.mid(-2.8,3.4,F('W')).pair(2.1,-4.6,2.9,F('P'),flip=True).mid(-6.1,3.6,F('W')).pair(2.5,-2.5,2.6,'.GG|GG.|G..',flip=True).mid(-4.5,3.4,'G|G')
    c.pair(3.0,5.2,1.6,'Y').mid(6.6,1.2,'YYY').cut()

@pic('P1396',38,40)
def _():
    s=S(6);w=lambda sh=(.2,.8):Mat('XW',share=sh)
    s.add(melt(.5,at(cone(5.6,1.6,2.4,.2),0,-5.6,-.4),at(cone(3.0,.6,1.6,.1),-3.8,-6.0,.2),at(cone(3.0,.6,1.4,.1),3.8,-6.2,.2)),Mat('DX',share=(.4,.6)))
    s.add(at(ell(2.3,1.9,1.6),0,-1.2,-.4),w())
    for x in(-1,1): s.add(at(cyl(.6,1.0,.2),x*1.1,-2.9,.6),w());s.add(at(cyl(.68,.35,.1),x*1.1,-3.9,.6),Mat('J'))
    for x in(-1,1): s.add(tube([(x*.9,3.6,.4),(x*2.6,5.6,0),(x*4.6,4.8,0),(x*4.9,2.9,.4),(x*3.8,2.2,.8)],.85,.42),Mat('A'));s.add(at(ell(1.1,.5,.4),x*2.4,2.5,.4,rz=x*-14),w())
    s.add(melt(.5,at(ell(1.9,1.8,1.6),0,2.4,.6),at(ell(1.35,1.4,1.3),0,.6,1.3)),w((.12,.88)));s.add(at(cone(.12,.75,.8,.1),0,-1.0,1.8),w((.4,.6)))
    return s
@hand('P1396')
def _(c):
    c.pair(.95,2.6,2.1,'JJJ|JWJ|JJJ').mid(.7,2.7,'P.P').mid(.0,2.6,'E.E|.E.')
    for q in(1,):
        for x,y in((1.8,5.0),(3.0,5.6),(4.3,5.1),(4.95,4.0),(4.7,2.9)): c.pair(x,y,.8,'E|E')
    c.pair(2.0,-4.6,1.8,'WWW.|.WWW|..WW',flip=False).pair(4.2,-5.0,1.8,'WWWW|WW.W').pair(1.4,-6.6,2.6,'E..|EE.|.EE').cut()

@pic('P1397',38,40)
def _():
    s=S(5);a=lambda sh=(.25,.75):Mat('EA',share=sh)
    legs(s,1.3,-5.3,0,a(),Mat('E'),.95,1.0,(1.0,.5,1.1))
    s.add(at(ell(3.2,2.7,1.9),0,-2.0,0),a());s.add(at(cyl(2.4,.85,.3),0,-4.3,.1),Mat('B'))
    for x in(-1,1):
        s.add(tube([(x*2.0,4.0,0),(x*4.0,4.2,0),(x*4.6,6.2,.2)],.8,.3),Mat('ZW',share=(.35,.65)));s.add(at(ell(1.1,.6,.5),x*3.0,2.7,.2,rz=x*-16),a())
        s.add(cap((x*2.9,-.8,.2),(x*3.2,-2.8,1.4),.95),a())
    s.add(at(ell(2.5,2.4,1.9),0,2.6,.3),a((.15,.85)));s.add(at(ell(1.8,1.2,1.2),0,1.0,1.7),Mat('Z'))
    s.add(at(ball(2.3),0,-3.0,2.8),Mat('R'))
    for x in(-1,1): s.add(at(ell(.75,.95,.7),x*2.45,-3.1,3.6),a((.1,.9)))
    s.add(tube([(1.0,-5.0,3.4),(2.9,-6.0,3.0),(4.4,-5.4,2.6),(5.6,-6.4,2.4)],.42),Mat('R',small=True))
    return s
@hand('P1397')
def _(c):
    c.pair(1.15,3.0,2.2,EYE).pair(.7,1.3,2.9,'EE').mid(.35,3.0,'Y.Y|Y.Y|YYY').pair(1.3,4.1,2.0,'EEE.|..EE',flip=True)
    c.mid(-3.0,5.0,'.FF....FF|...FF....|.....FF..|FF.....FF|..FFF....|.....FFF.|.FF.....F').cut()

@pic('P1398',38,40)
def _():
    s=S(6);o=lambda sh=(.2,.8):Mat('AO',share=sh)
    s.add(tube([(2.4,-5.0,-1.2),(4.6,-3.4,-1.2),(4.4,-.6,-1.2)],1.3,1.1),Mat('A'))
    s.add(at(ell(2.8,2.9,1.9),0,-3.4,-.2),o());s.add(at(ell(1.8,2.1,1.0),0,-3.6,1.2),Mat('W'))
    for x in(-1,1): s.add(at(ball(.95),x*2.0,5.0,-.1),o());s.add(at(ball(.5),x*2.0,5.0,.7),Mat('P'));s.add(at(ell(1.3,.55,1.2),x*1.5,-6.2,.8),Mat('A'))
    s.add(at(ell(2.8,2.5,2.0),0,2.9,.2),o((.12,.88)))
    for x in(-1,1): s.add(at(ell(2.3,1.9,1.8),x*2.3,1.0,.8),Mat('W'));s.add(at(ell(.7,1.0,.7),x*1.75,-2.7,2.4,rz=x*-26),o())
    s.add(at(ell(1.0,.75,.8),0,1.6,2.2),Mat('W'));s.add(at(ell(1.3,1.4,.9),0,-3.6,2.4),Mat('Y'));s.add(at(ell(1.5,.75,1.1),0,-2.5,2.5),Mat('A'))
    return s
@hand('P1398')
def _(c):
    c.pair(1.3,3.1,2.2,EYE).mid(2.0,3.1,'EEE|.E.').mid(1.0,3.0,'E.E.E|.E.E.').pair(2.8,1.0,2.6,'PPP|PPP|PPP')
    c.mid(4.3,2.0,'E|E|E|E').pair(.7,4.3,1.9,'W|W|W').pair(1.25,4.4,1.8,'E|E').st(-.5,-3.5,3.3,'W|W').cut()

if __name__=='__main__': main()
