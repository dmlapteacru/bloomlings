"""The second hundred (hundred2.json), P1399–P1423. python3 h200/g4.py [codes…]"""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),'h100'))
from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)
def legs(s,x,y,z,m,shoe,r=.8,h=1.0,foot=(1.05,.6,1.3)):
    for q in(-1,1): s.add(at(cyl(r,h,.3),q*x,y,z),m);s.add(at(ell(*foot),q*x,y-h-.1,z+.4),shoe)

@pic('P1399',40,34)
def _():
    s=S(8)
    s.add(at(ell(6.6,1.1,2.6),0,-4.6,0),Mat('S'))
    s.add(at(ell(4.3,2.3,2.0),-.3,-2.4,0),Mat('W'));s.add(at(ell(2.2,2.0,1.9),2.6,-2.0,.2),Mat('V'))
    s.add(at(ell(2.8,1.4,1.4),-1.6,-1.9,1.0),Mat('A'));s.add(tube([(-3.4,-2.0,0),(-5.2,-1.0,0),(-6.2,.4,0)],1.0,.35),Mat('T'))
    s.add(plate([(-3.2,-.6),(-2.6,2.6),(-1.0,3.0),(.6,-.4)],.5,.2) if 0 else at(both(ell(2.2,3.4,.7),at(box(9,3,9),0,3.0,0)),-1.4,-1.0,1.0,rz=16),Mat('O'))
    s.add(at(ball(2.2),3.2,2.1,.2),Mat('W'));s.add(at(ell(2.6,1.15,1.7),2.2,3.8,.1,rz=16),Mat('T'));s.add(at(ell(1.9,.75,1.3),1.0,2.7,.5,rz=30),Mat('R'));s.add(at(ell(1.5,1.0,.8),2.6,.9,1.6,rz=20),Mat('O'))
    s.add(at(ell(1.25,.55,.9),5.7,1.8,.2),Mat('R'))
    return s
@hand('P1399')
def _(c):
    c.st(3.7,2.6,2.2,EYE3).st(-1.6,.6,1.8,'W|W|W|W')
    for x in(-5.0,-1.6,2.0,5.0): c.st(x,-4.7,2.7,'WWWW')
    c.st(3.0,-1.0,2.2,'.WW|WW.|WW.|WW.').cut()

@pic('P1400',38,40)
def _():
    s=S(5)
    s.add(at(cyl(3.9,1.2,.5,'z'),0,.4,0),Mat('R'))
    for x in(-1,1): s.add(at(both(ell(1.7,1.5,1.3),at(box(9,2,9),0,1.7,0)),x*2.6,3.9,0,rz=-x*32),Mat('OY',share=(.25,.75)));s.add(at(ball(.45),x*3.5,5.6,0),Mat('E'))
    s.add(cap((0,4.2,0),(0,5.6,0),.35),Mat('X'));s.add(at(ell(1.1,.5,.6),0,5.7,0),Mat('X'))
    s.add(tube([(-1.5,-2.9,.2),(-3.2,-4.0,.2),(-5.2,-3.6,.2)],.45),Mat('E'));s.add(at(ell(.75,1.25,.9),-5.9,-3.4,.4,rz=-18),Mat('B'))
    s.add(tube([(1.4,-2.9,.4),(2.6,-4.4,.6),(1.6,-6.0,.6)],.45),Mat('E'));s.add(at(ell(1.4,.7,1.0),2.2,-6.5,.8),Mat('B'))
    s.add(tube([(-3.6,.2,.4),(-5.0,1.4,.8),(-4.4,2.6,1.0)],.42),Mat('E'));s.add(at(ball(.8),-4.6,2.9,1.0),Mat('W'));s.add(tube([(3.6,.2,.4),(5.0,-.8,.8),(6.0,.4,1.0)],.42),Mat('E'));s.add(at(ball(.8),6.1,.8,1.0),Mat('W'))
    return s
@hand('P1400')
def _(c):
    c.disc(0,.4,1.4,(8.6,'E'),(7.6,'W'))
    c.pair(1.25,1.1,1.5,'JJJ|JWJ|JJJ|JJJ').mid(-.7,1.5,'.EEEEE.|ERRRRRE|.EEEEE.').mid(2.6,1.5,'E|E')
    c.st(-2.5,.0,1.5,'PP|PP').st(2.5,.0,1.5,'PP|PP').cut()

@pic('P1401',40,40)
def _():
    s=S(6);g=lambda sh=(.3,.7):Mat('DX',share=sh)
    for x in(-1,1):
        s.add(plate([(x*1.8,-1.0),(x*3.4,2.6),(x*6.6,4.4),(x*6.2,2.0),(x*6.8,.2),(x*5.4,-.6),(x*5.2,-2.4),(x*3.6,-2.4),(x*2.0,-3.6)][::-x],.45,.2),g((.45,.55)))
        s.add(at(ell(1.3,1.6,1.4),x*2.2,-4.6,.8),g());s.add(at(ell(1.1,.6,1.2),x*2.3,-5.9,1.4),g());s.add(cap((x*1.4,-2.0,1.2),(x*.9,-5.2,2.2),.62),g((.25,.75)))
        s.add(at(cone(.6,.1,.9,.05),x*2.3,3.6,.2,rz=-x*34),g())
    s.add(at(ell(2.5,2.9,1.8),0,-3.0,0),g());s.add(at(ell(2.5,2.1,1.9),0,1.6,.6),g((.18,.82)));s.add(at(ell(1.5,1.0,1.1),0,.5,2.0),g((.2,.8)))
    s.add(at(box(4.4,.7,2.2,.2),0,-6.8,.6),Mat('D'))
    s.add(at(ell(1.9,1.4,1.3),0,4.5,.4),Mat('B'));s.add(at(ball(1.15),.9,6.2,.5),Mat('B'));s.add(at(ell(1.2,.5,.5),-2.1,4.9,.3,rz=-20),Mat('N'));s.add(at(ell(.65,.32,.4),2.2,6.1,.6),Mat('O'))
    for x,y in((-3.8,-6.0),(3.4,-6.0)): s.add(at(ell(1.2,.5,1.0),x,y,2.2),Mat('G'))
    return s
@hand('P1401')
def _(c):
    c.pair(1.05,1.9,2.4,'EEEE.|EWWJE|.EEE.',flip=True).mid(.0,3.0,'.EEEEE.|EWEEEWE').pair(.45,.75,3.0,'E').st(1.2,6.4,1.6,'JW|JJ').st(-.5,4.3,1.6,'NNNN|.NNN').st(.6,5.0,1.7,'PP').cut()

@pic('P1402',31,36)
def _():
    s=S(6);g=lambda sh=(.25,.75):Mat('MG',share=sh)
    pat=lambda P:np.where(np.floor((P[:,0]*.9+.12*P[:,1]**2+20)/.95)%2==0,(np.floor((P[:,0]*.9+.12*P[:,1]**2+20)/1.9)%3).astype(int),-1)
    s.add(cap((-6.4,-4.4,-.2),(5.2,-3.9,-.2),.65),Mat('A'))
    s.add(tube([(-2.6,-1.2,0),(-4.8,-.4,0),(-6.3,1.6,0),(-5.6,3.9,0),(-3.7,4.3,0),(-2.9,2.8,0),(-4.0,2.0,0)],1.0,.45,40),Mat('G'))
    s.add(at(ell(3.7,2.5,1.7),-.4,-.6,0),Mat('G',pattern=pat,subs=[Mat('Y'),Mat('T'),Mat('O')]))
    for x in(-2.0,1.8): s.add(cap((x,-1.8,1.0),(x+.3,-3.6,1.0),.62),Mat('G'));s.add(at(ell(.95,.55,.7),x+.5,-4.0,1.1),Mat('T'))
    s.add(melt(.5,at(ell(2.4,1.9,1.6),3.6,.9,.2),at(cone(1.6,.2,1.3,.1),2.3,2.9,0,rz=30)),Mat('G'))
    s.add(at(ball(1.25),4.0,1.7,1.2),Mat('Y'))
    return s
@hand('P1402')
def _(c):
    c.st(4.2,1.8,2.5,'JJJ|JWJ|JJJ').st(4.7,-.1,1.8,'.....E|EEEEE.')
    X,Y=c.col(5.6,0,1),round(c.p(0,.35,1)[1])
    c.cut();h=len(c.g)
    # the tongue and the fly
    w=max(x for y in range(h) for x in range(len(c.g[0])) if c.g[y][x]!='.')
    y=next(y for y in range(h) if c.g[y][w]!='.')
    ys=[q for q in range(h) if c.g[q][w-1] in 'GMEYT'];y=ys[len(ys)//2]
    c.put(y,w-1,'EEEEEEEE'[:0]+'RRRRRRR').put(y+1,w-1,'RRRRRRR').put(y-1,w+5,'RRR|RRR|RRR|RRR').put(y-7,w+2,'.SS.SS.|SSS.SSS|.SJJJS.|..JJJ..|..JJJ..'.replace('.S','.S')).cut()

@pic('P1403',38,40)
def _():
    s=S(6);w=lambda sh=(.18,.82):Mat('XW',share=sh)
    legs(s,1.4,-5.3,0,w(),Mat('A'),1.05,1.0)
    s.add(at(ell(3.0,2.7,1.9),0,-2.4,0),w());s.add(at(ell(2.3,2.1,1.8),0,1.7,0),Mat('Z'));s.add(at(cone(2.7,2.5,1.6,.3),0,1.0,.3),Mat('Z')) if 0 else None
    s.add(at(cyl(4.4,.35,.2),0,3.6,.1),Mat('OY',share=(.2,.8)));s.add(at(cone(2.7,2.1,1.1,.4),0,4.8,0),Mat('OY',share=(.2,.8)));s.add(at(cyl(2.72,.35,.05),0,4.2,.05),Mat('A'))
    for x in(-1,1): s.add(cap((x*2.5,-1.4,.2),(x*3.6,-3.4,1.2),.9),w());s.add(at(ball(.95),x*3.7,-3.9,1.5),Mat('O'))
    return s
@hand('P1403')
def _(c):
    c.pair(.95,2.0,1.9,'JJ|JW|JJ').mid(1.0,1.9,'E...E|.EEE.').pair(1.6,1.3,1.7,'OO')
    n=c.col(0,0,0);a,b=round(c.p(0,3.1,2.0)[1]),round(c.p(0,-.2,2.0)[1])
    for y in range(a,b+1):
        for q in(-1,1):
            for x in range(7,10):
                X=n+q*x
                if 0<=X<len(c.g[0]): c.g[y][X]='X' if (x+y)%2 else 'W'
            c.g[y][n+q*10]='E'
        for x in(-6,-5,5,6): c.g[y][n+x]='X' if (x+y)%2 else c.g[y][n+x] if c.g[y][n+x]!='E' else 'W'
    c.dab(n-10,b+1,['E'*21])
    c.mid(-2.0,2.0,'E|.|E|.|E').pair(1.4,-3.1,1.9,'EEEE|E..E|EEEE').cut()
    c.put(1,34 if len(c.g[0])>33 else len(c.g[0])-3,'.SS.SS..|SSSSSSS.|.EYEYEE.|EYYEYEYE|EYJEYEYE|EYYEYEYE|.EYEYEE.|..EEEE..'.replace('EYEYEE','EEYEYE')).cut()

@pic('P1404',40,40)
def _():
    s=S(6)
    s.add(cap((-5.6,-3.6,.8),(4.2,-3.6,.8),.42),Mat('O'));s.add(at(cone(1.7,.6,1.7,.2),5.4,-3.6,.8,rz=90),Mat('Y'));s.add(at(cyl(.75,.35,.1,'x'),3.6,-3.6,.8),Mat('R'))
    s.add(at(cone(2.7,1.4,1.7,.4),0,-1.8,0),Mat('V'))
    for x in(-1,1): s.add(cap((x*1.0,-3.8,1.3),(x*1.2,-6.0,1.5),.5),Mat('W',pattern=lambda P:np.where(np.floor(P[:,1]/.45)%2==0,0,-1),subs=[Mat('R')]));s.add(at(ell(1.0,.55,1.1),x*1.4,-6.5,1.8),Mat('J'));s.add(cap((x*1.7,-1.0,.2),(x*2.6,-3.0,1.2),.65),Mat('V'));s.add(at(ball(.65),x*2.7,-3.4,1.5),Mat('Z'))
    s.add(at(ell(3.0,2.5,1.7),0,1.4,-.6),Mat('O'));s.add(at(ell(2.2,2.1,1.8),0,1.6,.3),Mat('Z'));s.add(both(at(ell(2.5,2.3,2.0),0,1.9,.2),at(box(9,2,9),0,4.6,0)),Mat('O'))
    s.add(at(cyl(4.2,.35,.2),0,3.5,.1),Mat('V'));s.add(at(cone(2.4,1.2,1.3,.2),0,4.9,0),Mat('V'));s.add(tube([(0,5.8,0),(.4,7.0,0),(1.8,7.8,0)],1.1,.4),Mat('V'));s.add(at(cyl(2.42,.4,.05),0,4.15,.05),Mat('R'))
    return s
@hand('P1404')
def _(c):
    c.pair(1.0,1.6,2.1,EYE).mid(.35,2.2,'E...E|.EEE.').pair(1.7,.7,1.9,'RR').mid(4.15,2.5,'YYYYY|Y.R.Y|YYYYY'.replace('.','R'))
    for x,y in((-4.9,5.6),(5.0,1.2),(-5.2,.4)): c.st(x,y,0,'..Y..|..Y..|YYYYY|.YYY.|.Y.Y.')
    for x in(4.6,5.4,6.2): c.st(x,-3.6,2.2,'O..')
    c.cut()

@pic('P1405',38,40)
def _():
    s=S(8)
    s.add(at(cyl(2.7,2.1,.35),0,-2.6,0),Mat('JD',share=(.45,.55)));s.add(at(cyl(2.7,2.2,.35),0,1.6,0),Mat('AO',share=(.25,.75)));s.add(at(cyl(2.75,.35,.1),0,-.5,0),Mat('Y'))
    s.add(at(cyl(1.2,.55,.15),0,4.3,0),Mat('X'))
    for x in(-1,1):
        s.add(tube([(x*2.6,-.6,.2),(x*4.8,-.9,.3),(x*5.2,.4,.3),(x*4.8,2.4,.3)],.72,.6),Mat('W'));s.add(at(ell(1.1,.9,.8),x*3.9,.1,.4),Mat('W'));s.add(at(ball(.95),x*4.7,3.0,.4),Mat('W'))
        s.add(cap((x*1.2,-4.6,.2),(x*1.4,-5.7,.2),.5),Mat('W'));s.add(at(ell(1.35,.75,1.2),x*1.7,-6.3,.6),Mat('R'))
    return s
@hand('P1405')
def _(c):
    c.pair(1.05,2.2,2.6,EYE).pair(1.05,3.1,2.5,'EEE.|...E'[:0]+'EEE',flip=True).mid(.75,2.7,'EEEEEEE|EWWWWWE|.EEEEE.').pair(1.95,1.2,2.3,'RR').mid(-2.6,2.8,'..YYY..|..YYY..|YYYYYYY|YYYYYYY|..YYY..|..YYY..').cut()

@pic('P1406',38,40)
def _():
    s=S(5)
    s.add(cap((-1.3,-4.4,0),(-2.8,-5.8,0),.85),Mat('Z'));s.add(cap((1.3,-4.4,0),(2.8,-5.8,0),.85),Mat('Z'))
    for x in(-1,1): s.add(at(ell(1.25,.7,1.2),x*3.3,-6.4,.5),Mat('J'));s.add(cap((x*1.1,-3.7,.1),(x*1.9,-4.8,.1),1.05),Mat('B'))
    s.add(at(ell(2.5,2.4,1.7),0,-1.9,0),Mat('MG',share=(.2,.8)))
    for x in(-1,1): s.add(tube([(x*2.0,-.8,0),(x*3.9,.6,.2),(x*3.3,3.6,.6)],.85,.7),Mat('MG',share=(.25,.75)));s.add(at(ell(1.25,1.6,1.0),x*2.5,5.0,.8,rz=-x*14),Mat('O'))
    s.add(at(ball(2.2),0,5.8,.4),Mat('W'))
    s.add(at(ell(2.2,2.0,1.8),0,1.5,.5),Mat('Z'));s.add(both(at(ell(2.45,2.2,2.0),0,1.7,.35),at(box(9,2,9),0,4.4,0)),Mat('A'))
    return s
@hand('P1406')
def _(c):
    c.pair(.95,1.5,2.3,'JJ|JW|JJ').mid(.45,2.4,'EEEEE|EWWWE|.EEE.').pair(1.7,.7,2.1,'OO')
    c.mid(5.8,2.7,'....J....|...JJJ...|...JJJ...|.........|J.......J|JJ.....JJ'[:0]+'...J...|..JJJ..|.JJJJJ.|..JJJ..').pair(1.5,6.9,1.8,'JJ|.J',flip=False).mid(-1.8,1.9,'.WW|..W|..W|.WWW'[:0]+'W|W|W|W|W').cut()

@pic('P1407',38,40)
def _():
    s=S(6)
    s.add(at(ell(5.6,.8,2.8),0,-6.4,.4),Mat('S'));s.add(at(cone(3.7,1.7,2.7,.4),0,-3.6,0),Mat('B'))
    s.add(at(ell(2.5,2.4,1.9),0,1.6,.2),Mat('Z'));s.add(melt(.3,at(ell(2.7,1.7,1.9),0,2.8,-.2)),Mat('Y'));s.add(at(both(cyl(3.6,.5,.3,'z'),at(box(9,2.4,9),0,2.4,0)),0,2.7,-.4),Mat('R'))
    for x in(-1,1):
        s.add(cap((x*1.9,-1.4,.4),(x*2.5,.2,1.9),.75),Mat('B'));s.add(at(ball(.75),x*2.3,.5,2.2),Mat('Z'))
        s.add(tube([(x*1.4,1.3,2.0),(x*3.4,1.9,2.0),(x*4.7,-.2,1.8),(x*4.9,-3.0,1.6)],.42,.8),Mat('S'))
    for i in range(5): s.add(at(ball(.7),2.4+(.12 if i%2 else -.12),-1.6-i*.95,2.0),Mat('Y'))
    return s
@hand('P1407')
def _(c):
    c.pair(1.05,1.7,2.2,'JJJJ|EJJE'[:0]+'JJJJ|.JJ.|SSSS').pair(1.1,2.5,2.1,'EE..|..EE',flip=False) if 0 else c.pair(1.05,1.6,2.2,'J..J|.JJ.|SSSS').pair(1.1,2.45,2.1,'..EE|EE..',flip=True)
    c.mid(.2,2.3,'.EEEEE.|ERRRRRE|ERPPPRE|EE...EE'[:0]+'.EEEEE.|ERRRRRE|ERPPPRE|.EEEEE.')
    c.mid(5.0,.3,'.Y.|YWY|.Y.').pair(1.6,4.6,.3,'.Y.|YWY|.Y.').pair(2.9,3.6,.2,'Y|W|Y')
    c.mid(-3.4,3.2,'Y|.|Y|.|Y|.|Y').pair(1.7,-6.4,3.0,'WWW').cut()

@pic('P1408',38,40)
def _():
    s=S(8);g=Mat('MGL',share=(.25,.55,.2))
    s.add(at(ell(3.7,3.9,3.4),0,-.6,0),g);k=[]
    n=64
    for i in range(n):
        y=1-2*(i+.5)/n;r=math.sqrt(1-y*y);a=i*2.39996;x,z=r*math.cos(a),r*math.sin(a)
        if z<-.35 or (z>.35 and abs(x)<.52 and -.42<y<.4): continue
        d=np.array([x,y,z]);p=d*np.array([3.7,3.9,3.4])+np.array([0,-.6,0]);k.append(cap(tuple(p-d*.2),tuple(p+d*.95),.72,.1))
    s.add(join(*k),Mat('MGL',share=(.3,.5,.2)))
    s.add(at(cyl(.7,.95,.2),0,4.6,0),Mat('A'))
    for x in(-1,1): s.add(at(ell(1.3,.65,1.2),x*1.7,-5.4,.8),Mat('A'))
    return s
@hand('P1408')
def _(c):
    n=c.col(0,0,0)
    a,b=round(c.p(0,1.3,3.4)[1]),round(c.p(0,-2.4,3.2)[1])
    for y in range(a,b+1):
        w=8-max(0,abs(y-(a+b)//2)-3)//1
        for x in range(-w,w+1):
            if c.g[y][n+x]=='E': c.g[y][n+x]='G'
    c.pair(1.35,-.2,3.6,'.WWWW.|WWWWWW|WWWJJW|WWWJJW|.WWWW.',flip=True).pair(1.35,.95,3.5,'EE....|EEEE..|..EEEE',flip=False) if 0 else c.pair(1.35,-.2,3.6,'.WWWW.|WWWWWW|WJJWWW|WJJWWW|.WWWW.').pair(1.35,.9,3.6,'....EE|..EEEE|EEEE..',flip=False)
    c.mid(-2.0,3.6,'.EEEEEEE.|EWEWEWEWE|EEEEEEEEE').cut()

@pic('P1409',36,40)
def _():
    s=S(6)
    s.add(at(box(4.3,2.3,1.8,.7),0,-2.6,0),Mat('G'));s.add(melt(.4,at(box(1.9,2.4,1.2,.9),0,-2.3,1.8),at(ell(2.2,1.2,1.3),0,-1.0,1.6)),Mat('Y'))
    for x in(-1,1): s.add(at(cyl(1.25,.55,.25,'x'),x*3.8,-5.4,-.4),Mat('J'));s.add(at(box(.35,2.6,.5,.1),x*3.7,1.6,.2),Mat('Y'))
    s.add(at(cyl(1.35,.5,.25,'x'),0,-5.3,2.2),Mat('J'));s.add(at(box(3.5,2.2,.3,.2),0,1.8,-.2),Mat('S'));s.add(at(ell(4.9,1.5,2.4),0,4.7,0),Mat('Y'))
    return s
@hand('P1409')
def _(c):
    y=round(c.p(0,3.6,2.2)[1]);n=c.col(0,0,0)
    for x in range(-15,16):
        X=n+x
        if 0<=X<len(c.g[0]) and c.g[y-1][X]!='.':
            k=abs(x)%4
            c.g[y-1][X]='E' if abs(x)==15 else 'R';c.g[y][X]='R' if abs(x)<15 else 'E'
            if k in(0,1) and abs(x)<15: c.g[y+1][X]='R'
            if k==0 and abs(x)<15: c.g[y+2][X]='R'
    c.mid(-1.4,3.2,'.EEEEE.|EWWWWWE|EWWWWWE|EWWWWWE|.EEEEE.'[:0]+'.EEE.|EWWWE|EWWWE|EWWWE|.EEE.').pair(3.2,-1.6,1.9,'WWW|WOW|WWW').mid(-3.2,3.2,'RRRRR|OOOOO')
    c.st(-1.6,2.6,.3,'..WW|.WW.|WW..').pair(3.1,-3.4,1.9,'EEE|...|EEE').mid(5.0,2.4,'.O.O.|OOOOO|.OOO.|..O..'.replace('O','R')).cut()

@pic('P1410',38,40)
def _():
    s=S(5)
    legs(s,1.2,-5.3,0,Mat('A'),Mat('J'),.95,1.0)
    s.add(at(cone(2.8,1.9,2.2,.4),0,-2.4,0),Mat('B'))
    for x in(-1,1): s.add(cap((x*2.0,-1.2,.2),(x*3.6,-2.7,1.2),.85),Mat('W'));s.add(at(ball(.8),x*3.7,-3.2,1.6),Mat('A'))
    s.add(at(ell(2.2,2.1,1.8),0,1.9,.2),Mat('Z'));s.add(melt(.3,at(ell(2.8,2.0,1.6),0,1.2,-.6),at(ell(1.0,.9,.6),-2.3,-.2,-.2),at(ell(1.0,.9,.6),2.3,-.2,-.2)),Mat('A'))
    s.add(at(cyl(4.6,.4,.25),0,3.9,.1,rz=4),Mat('B'));s.add(at(ell(2.5,1.6,2.0),0,5.0,0),Mat('B'));s.add(at(cyl(2.5,.35,.05),0,4.5,.05),Mat('Y'))
    s.add(tube([(1.6,4.6,1.4),(3.6,6.4,1.0),(5.6,5.4,.8)],.95,.5),Mat('W'))
    s.add(cap((-3.9,-2.6,2.0),(-5.6,4.4,2.0),.32),Mat('X',small=True));s.add(at(torus(.85,.3,'y'),-3.8,-2.5,2.0,rz=14),Mat('Y'))
    return s
@hand('P1410')
def _(c):
    c.pair(.95,2.2,2.0,'JJ|JW|JJ').mid(1.15,2.2,'A.......A|.AAA.AAA.|...A.A...'[:0]+'A.......A|AAAA.AAAA|.AAA.AAA.').mid(.35,2.2,'.R.|AAA|.A.').mid(-2.4,2.5,'...W...|...W...|WWWWWWW|...W...|...W...|...W...'.replace('W','Y')).pair(1.5,-.7,1.7,'WWW|.WW',flip=True).cut()

@pic('P1411',38,37)
def _():
    s=S(6)
    for x in(-1,1):
        f=lambda P,x=x:P
        s.add(melt(.7,at(cone(1.95,2.05,3.6,.4),x*2.7,1.6,0),at(ell(2.7,1.8,1.9),x*3.7,-3.6,.4)),Mat('XW',share=(.2,.8)))
        s.add(at(torus(1.75,.5,'y'),x*2.7,5.0,0),Mat('R'));s.add(both(at(ell(2.95,1.75,2.1),x*3.75,-4.0,.4),at(box(9,1.2,9),0,-5.2,0)),Mat('J'))
    return s
@hand('P1411')
def _(c):
    F='.R.R.|RRRRR|.RYR.|RRRRR|.R.R.';N='B..B..B|.B.B.B.|..BBB..|BBBWBBB|..BBB..|.B.B.B.|B..B..B'
    for x in(2.7,): c.pair(x,2.9,2.1,N).pair(x,-.4,2.1,F).pair(x-.95,-1.9,2.0,'GG.|.GG',flip=True).pair(x+.95,-1.9,2.0,'.GG|GG.',flip=True).pair(x+1.0,-5.0,2.4,'RRRR',flip=True) if 0 else c.pair(x,2.9,2.1,N).pair(x,-.4,2.1,F).pair(x-.95,-1.9,2.0,'GG.|.GG',flip=True).pair(x+.95,-1.9,2.0,'.GG|GG.',flip=True)
    c.pair(4.8,-3.9,2.2,'WW' if 0 else 'XX').cut()

@pic('P1412',38,40)
def _():
    s=S(6);r=lambda sh=(.25,.75):Mat('FR',share=sh)
    s.add(melt(.6,at(ell(4.4,3.9,3.2),0,-1.9,0),at(ell(3.9,3.5,3.0),0,1.7,0)),r((.2,.8)))
    s.add(at(ell(3.1,2.5,1.4),0,1.4,2.1),Mat('Z'))
    return s
@hand('P1412')
def _(c):
    for x in(-1.35,1.35): c.disc(x,1.4,3.5,(3.4,'E'),(2.4,'W'))
    c.disc(-1.35,1.4,3.5,(1.4,'J'))
    c.pair(1.45,3.1,3.2,'...JJJJJ|.JJJJJJ.|JJJ.....',flip=True).mid(.55,3.6,'E.E').mid(-.35,3.6,'EEEEE|.RRR.').pair(1.6,-.2,3.2,'JJJJ|..JJ|...J'[:0]+'JJJJ.|..JJJ|....J',flip=True)
    c.mid(-3.1,3.4,'..YYY..|.YRRRY.|YRRYRRY|YRYYYRY|YRRYRRY|.YRRRY.|..YYY..').pair(2.9,-2.6,2.8,'..YYY|.Y...|Y..YY|Y.Y..|.Y.Y.'[:0]+'YYYY..|....Y.|.YY..Y|Y..Y.Y|.Y..Y.|..YY..',flip=True).mid(4.4,2.2,'Y...Y...Y|.Y.YYY.Y.|..Y...Y..'[:0]+'.Y.Y.Y.|YYYYYYY').cut()

@pic('P1413',38,40)
def _():
    s=S(6);g=lambda sh=(.25,.75):Mat('MG',share=sh)
    legs(s,1.3,-5.3,0,Mat('A'),Mat('E'),1.0,1.0)
    s.add(at(ell(2.5,2.5,1.7),0,-2.4,0),Mat('B'))
    for x in(-1,1): s.add(cap((x*2.2,-1.2,.2),(x*3.9,-1.0,2.2),.85),Mat('B'));s.add(at(ell(.95,.9,.9),x*4.2,-1.0,3.2),g());s.add(at(ball(.75),x*3.2,1.8,0),g())
    s.add(at(ell(3.1,2.8,2.1),0,2.3,.2),g((.15,.85)));s.add(melt(.3,both(at(ell(3.3,2.9,2.3),0,2.6,-.1),at(box(9,2,9),0,6.0,0)),*[at(cone(.75,.1,.7),x,5.6-abs(x)*.25,.2,rz=-x*14) for x in(-1.6,-.4,.9,2.0)]),Mat('J'))
    return s
@hand('P1413')
def _(c):
    c.disc(-1.4,2.3,2.4,(3.4,'E'),(2.4,'W'));c.disc(-1.2,2.3,2.4,(1.0,'J'));c.disc(1.5,2.2,2.4,(2.4,'E'),(1.4,'Y'));c.disc(1.5,2.2,2.4,(.5,'J'))
    c.mid(.4,2.4,'EEEEEEEEE|EWWEEEWWE|.EEEEEEE.').st(1.9,3.6,2.1,'E.E.E|EEEEE|E.E.E'[:0]+'RRRRR|R.R.R').mid(-2.4,2.0,'.....WW|......W|WW.....|W......'[:0]+'YYYYY|YRYRY|YYYYY').pair(1.6,-4.0,1.9,'E.E').cut()

@pic('P1414',36,40)
def _():
    s=S(4);b=lambda sh=(.25,.6,.15):Mat('EAO',share=sh)
    for x in(-1,1):
        s.add(tube([(x*1.1,2.6,.2),(x*3.4,3.8,.2),(x*3.6,6.4,.2),(x*1.5,7.8,.2)],.95,.35),Mat('R'));s.add(cap((x*3.2,5.2,.3),(x*1.9,5.4,.3),.5,.25),Mat('R'))
        for y0,y1 in((-.2,1.2),(-2.6,-2.8),(-4.6,-6.4)): s.add(tube([(x*2.2,y0,0),(x*4.4,(y0+y1)/2+.4,.2),(x*5.0,y1-.6,.3)],.45),Mat('E'))
    s.add(at(ell(3.0,4.0,1.8),0,-3.4,0),b());s.add(at(ell(2.7,1.25,1.7),0,.1,.4),b((.3,.7,.0001)) if 0 else Mat('A'));s.add(at(ell(2.2,1.4,1.5),0,1.9,.6),Mat('A'))
    return s
@hand('P1414')
def _(c):
    n=c.col(0,0,1);a,b=round(c.p(0,-1.2,1.8)[1]),round(c.p(0,-7.2,1.0)[1])
    for y in range(a,b): c.g[y][n]='E'
    c.pair(1.25,2.1,2.0,'JJJ|JWJ|JJJ').mid(1.2,2.2,'E.E|.E.').pair(1.4,-2.6,1.8,'WW|W.|W.').pair(1.7,.2,2.0,'OO')
    for y,x in((-4.2,1.6),(-5.4,1.2)): c.pair(x,y,1.7,'YY|YY')
    c.cut()

@pic('P1415',38,38)
def _():
    s=S(12);a=lambda sh=(.25,.75):Mat('EA',share=sh)
    s.add(at(ell(6.2,1.0,3.4),0,-5.2,0),Mat('S'))
    s.add(at(ell(2.6,2.6,1.8),0,-1.9,0),a());s.add(at(ell(2.7,2.4,1.9),0,2.4,.2),a((.15,.85)))
    ring=lambda P:np.where(np.floor((np.arctan2(P[:,0],P[:,2])*180/np.pi+360+22.5)/45)%2==0,0,-1)
    s.add(at(torus(3.7,1.25,'y'),0,-3.3,0),Mat('W',pattern=ring,subs=[Mat('R')]))
    s.add(at(ell(3.0,.85,1.9),0,1.3,2.0),Mat('AO',share=(.25,.75)))
    for x in(-1,1): s.add(at(ell(1.3,.6,.9),x*3.3,-1.5,1.4,rz=x*20),a())
    s.add(tube([(0,4.4,0),(.3,5.4,0),(1.0,5.9,0)],.5,.25),a())
    return s
@hand('P1415')
def _(c):
    c.pair(1.3,3.2,2.1,EYE).pair(.6,1.75,3.8,'E').mid(.95,3.9,'E.........E|.EEEEEEEEE.').pair(2.2,2.2,1.9,'PP')
    for x in(-4.4,-1.4,1.8,4.6): c.st(x,-5.6,3.2,'WWWW')
    c.cut()

@pic('P1416',38,40)
def _():
    s=S(10);w=lambda sh=(.2,.8):Mat('XW',share=sh)
    for i in range(3): s.add(at(cyl(2.7-.08*i,1.55,.1),0,-3.4+i*3.6,0),w());s.add(at(cyl(3.1-.08*i,.32,.1),0,-1.65+i*3.6,0),Mat('Z'))
    s.add(at(cyl(3.3,.6,.15),0,-5.4,0),Mat('Z'));s.add(at(cyl(1.8,.7,.15),0,6.5,0),Mat('R'))
    lean(s,-11)
    s.add(at(ell(5.8,.7,2.8),1.0,-6.5,0),Mat('G'))
    s.add(cap((5.6,-6.0,1.0),(4.4,.4,1.0),.45),Mat('A'));s.add(cap((3.2,1.0,1.0),(5.6,.4,1.0),.55),Mat('O'))
    return s
@hand('P1416')
def _(c):
    t=math.radians(-11);R=lambda x,y:(x*math.cos(t)-y*math.sin(t),x*math.sin(t)+y*math.cos(t))
    for lv in(0,2):
        for x in(-1.5,0,1.5): u,v=R(x,-3.6+lv*3.6);c.st(u,v,2.7,'JJ|JJ|JJ')
    for x in(-1.0,1.0): u,v=R(x,.55);c.st(u,v,2.7,'JJJ|JWJ|JJJ')
    u,v=R(0,-.75);c.st(u,v,2.8,'E..E|.EE.');
    for x in(-1.9,1.9): u,v=R(x,-.6);c.st(u,v,2.7,'RR')
    c.cut()

@pic('P1417',40,40)
def _():
    s=S(6)
    s.add(at(ell(3.2,2.8,1.9),0,-3.0,-.2),Mat('Z'));s.add(at(ell(6.0,1.5,2.8),0,-6.2,.4),Mat('BS',share=(.4,.6)))
    for x in(-1,1): s.add(cap((x*2.8,-2.0,.2),(x*4.4,-3.2,1.2),.9),Mat('Z'))
    s.add(at(ell(3.0,2.6,1.7),0,1.8,-.4),Mat('T'));s.add(at(ell(2.2,2.1,1.8),0,2.2,.3),Mat('Z'))
    s.add(melt(.6,at(ell(2.5,1.8,1.5),0,.1,1.1),at(ell(1.7,1.8,1.2),0,-1.9,1.6),at(ell(.9,1.2,.8),0,-3.4,1.8)),Mat('T'))
    s.add(at(plate([(-2.2,-.9),(-2.7,1.6),(-1.4,.5),(0,2.0),(1.4,.5),(2.7,1.6),(2.2,-.9)],.8,.08),0,5.0,.0),Mat('Y'))
    s.add(cap((5.0,-6.0,1.6),(5.0,4.4,1.6),.42),Mat('Y'));s.add(at(box(1.9,.42,.4,.1),5.0,3.4,1.6),Mat('Y'))
    for x in(-1.5,0,1.5): s.add(at(cone(.55,.1,1.3,.05),5.0+x,5.0+(.5 if x==0 else 0),1.6),Mat('Y'))
    s.add(at(ball(.95),4.9,-3.3,2.2),Mat('Z'));s.add(at(ball(.95),-4.7,-3.5,1.6),Mat('Z'))
    return s
@hand('P1417')
def _(c):
    c.pair(.95,2.5,2.1,'JJJ|JWJ|JJJ').pair(1.0,3.4,2.0,'TTTT|T...',flip=True).mid(1.0,2.6,'TTT...TTT|.TTTTTTT.').mid(.45,2.7,'RRR').mid(4.8,.9,'R...R|R...R'[:0]+'.R.|RRR|.R.').pair(1.7,4.6,.9,'R|R')
    c.st(-.6,-1.0,2.9,'E..|.E.|.E.').st(.8,-1.6,2.9,'.E|E.|E.').st(-3.4,-6.0,3.2,'WWW..WWW|..WWW..W').st(2.4,-6.0,3.2,'WWW..WWW|..WWW..W').cut()

@pic('P1418',28,40)
def _():
    s=S(0);s.add(at(box(3.4,4.8,.3,.5),0,0,0),Mat('W'));return s
@hand('P1418')
def _(c):
    W,H2=29,41;T=['.'*W]*0
    top=['..EEEEEEEEEEEEEEEEEEEEEEEEE..',
'.EWWWWWWWWWWWWWWWWWWWWWWWWWE.',
'EWRRWRRWWWWWWWWWWWWWWWWWWWWWE',
'EWRRRRRWWWWYWWYYYWWYWWWWWWWWE',
'EWRRRRRWWWWYYWYRYWYYWWWWWWWWE',
'EWWRRRWWWWWYYYYYYYYYWWWWWWWWE',
'EWWWRWWWWWWYRYYBYYRYWWWWWWWWE',
'EWWWWWWWWWWEEEEEEEEEWWWRRWRRE',
'EWWWWWWWWWAAZZZZZZZAAWWRRRRRE',
'EWWWWWWWWWAZZEEZEEZZAWWRRRRRE',
'EWWWWWWWWWAZZJJZJJZZAWWWRRRWE',
'EWWWWWWWWWAZZJJZJJZZAWWWWRWWE',
'EWWWWWWWWWAZPZZZZZPZAWWWWWWWE',
'EWWWWWWWWWAZAAAZAAAZAWWWWWWWE',
'EWWWWWWWWWAAAARRRAAAAWWWWWWWE',
'EWWWWWWWWWWAAAAAAAAAWWWWWWWWE',
'EWWWWBBBBBWWAAAAAAAWWBBBBBWWE',
'EWWWBBBBBBBYWWAAAWWYBBBBBBBWE',
'EWWBBBBBBBYYYYWAWYYYYBBBBBBBE',
'EWBBYBBRRRRYYYYYYYYYRRRRBBYBE',
'EWBBBBRRRRRRRYRRRYRRRRRRBBBBE']
    top=[r.ljust(W,'W')[:W] for r in top];mid=list('EWBBRRRRRRYYYRRYRRYYYRRRRRRBWE'[:W]) if 0 else None
    bot=[r[::-1] for r in top[::-1]][1:]
    c.g=[list(r) for r in top+bot];c.swap('P','R').cut()

@pic('P1419',40,40)
def _():
    s=S(5)
    s.add(at(cone(4.2,2.2,3.0,.4),0,-3.4,-1.2),Mat('R'));legs(s,1.3,-5.3,0,Mat('B' if 0 else 'A'),Mat('E'),1.0,1.0)
    s.add(at(ell(2.8,2.7,1.8),0,-2.3,0),Mat('DX',share=(.25,.75)))
    for x in(-1,1): s.add(cap((x*2.5,-1.2,.2),(x*3.8,-2.8,1.0),.95),Mat('DX',share=(.3,.7)));s.add(at(ball(.8),x*4.0,-3.4,1.4),Mat('Z'))
    s.add(at(ell(2.4,2.2,1.9),0,1.9,.2),Mat('Z'));s.add(melt(.5,at(ell(2.6,1.6,1.6),0,.4,.8),at(ell(1.6,1.4,1.2),0,-1.0,1.2)),Mat('A'))
    s.add(at(turned([(2.75,2.4),(2.75,3.4),(2.2,4.8),(1.0,6.2),(.35,7.6)],.15),0,0,0),Mat('DX',share=(.2,.8)));s.add(at(cyl(2.9,.5,.2),0,2.9,.0),Mat('Y'));s.add(at(ball(.55),0,7.9,0),Mat('R'))
    s.add(at(cyl(2.5,.4,.3,'z'),-4.2,-3.2,2.2),Mat('R'))
    s.add(cap((4.2,-5.0,1.8),(4.9,1.0,1.8),.4),Mat('A'));s.add(at(ball(1.35),5.1,2.2,1.8),Mat('D'));
    for a in range(0,360,60): s.add(at(ball(.45),5.1+1.35*math.cos(math.radians(a)),2.2+1.35*math.sin(math.radians(a)),2.0),Mat('X'))
    s.add(at(ball(.85),4.3,-3.3,2.4),Mat('Z'))
    return s
@hand('P1419')
def _(c):
    c.pair(.95,2.05,2.1,'JJ|JW|JJ').mid(1.3,2.4,'ZZZ|ZZZ').mid(.65,2.6,'E...E|.EEE.')
    c.disc(-4.2,-3.2,2.7,(6.0,'Y'),(5.0,'R'));c.st(-4.2,-3.2,2.7,'...Y...|...Y...|..YYY..|YYYWYYY|..YYY..|...Y...|...Y...').cut()

@pic('P1420',38,40)
def _():
    s=S(8);w=lambda sh=(.2,.8):Mat('SW',share=sh)
    s.add(at(ell(6.0,.9,3.0),0,-6.0,0),Mat('Y'));s.add(at(ell(4.4,.7,2.6),0,-5.5,.4),Mat('S'))
    s.add(at(ell(3.5,3.0,2.6),0,-3.2,0),w());s.add(at(ell(2.8,2.5,2.2),0,1.4,.2),w((.15,.85)))
    s.add(at(cyl(4.3,.35,.2),0,3.2,.1),Mat('OY',share=(.2,.8)));s.add(at(cone(2.5,2.0,1.0,.5),0,4.3,0),Mat('OY',share=(.2,.8)));s.add(at(cyl(2.55,.35,.05),0,3.7,.05),Mat('R'))
    s.add(at(cone(.55,.1,1.0,.05),.0,.9,2.8,rx=80),Mat('O'))
    s.add(tube([(-2.9,-1.6,.4),(-4.6,-.6,.8),(-5.4,.6,1.0)],.35),Mat('A'));s.add(tube([(2.9,-1.6,.4),(4.3,-1.4,1.2),(4.6,-.4,1.8)],.35),Mat('A'))
    s.add(at(cone(.9,1.35,1.3,.15),4.7,.7,1.8),Mat('O'));s.add(cap((4.9,1.6,1.8),(5.6,3.2,1.8),.25),Mat('R',small=True))
    return s
@hand('P1420')
def _(c):
    c.mid(1.9,2.5,'JJJJJJJ.JJJJJJJ|JWJJJJJJJWJJJJJ|JWJJJJJ.JWJJJJJ|.JJJJJ...JJJJJ.').mid(.9,3.6,'OOO|OOO').mid(.0,2.5,'E.....E|.EEEEE.').pair(1.9,.4,2.3,'RR|RR'[:0]+'RR')
    c.mid(-2.2,2.7,'JJ.|JJ.'[:0]+'JJJ|JJJ').mid(-3.7,2.8,'JJJ|JJJ').st(-1.6,-1.0,2.2,'S') .cut()

@pic('P1421',40,38)
def _():
    s=S(6);a=lambda sh=(.25,.75):Mat('AZ',share=sh)
    s.add(tube([(-2.0,-1.0,-.4),(-4.6,.4,-.4),(-5.2,3.0,-.4),(-6.6,4.4,-.4)],.4),Mat('A'));s.add(at(ell(1.1,.75,.6),-6.9,5.0,-.4,rz=40),Mat('J'));s.add(at(ell(.6,.5,.5),-7.6,5.7,-.4),Mat('W'))
    s.add(at(ell(2.8,2.4,1.9),-.6,.2,0),a());s.add(at(ell(1.7,1.3,1.2),.2,-.7,1.1),Mat('W'))
    s.add(at(ell(2.3,2.0,1.8),2.4,2.6,.3),a((.15,.85)));s.add(at(ell(1.2,.9,1.0),3.9,1.9,1.0),Mat('W'));s.add(at(ball(.45),5.0,2.1,1.2),Mat('P'))
    for x,r in((.9,14),(2.9,-10)): s.add(at(ell(1.05,2.7,.5),x,6.0,-.1,rz=r),a());s.add(at(ell(.55,1.9,.3),x,5.9,.35,rz=r),Mat('P'))
    for z,d in((1.0,0),(-.9,-.9)): s.add(tube([(-1.6+d,-.8,z),(.2+d,-2.4,z),(-2.6+d,-3.6,z),(-.6+d,-5.2,z)],.62,.45),a());s.add(at(ell(1.2,.42,.6),.2+d,-5.4,z),Mat('W'))
    s.add(cap((2.0,.2,1.6),(3.2,-.6,1.9),.45),a())
    s.add(at(ell(6.2,.75,2.6),-.6,-7.2,0),Mat('OY',share=(.3,.7)))
    return s
@hand('P1421')
def _(c): c.st(3.0,3.0,2.1,BIG).st(4.3,1.2,1.9,'.E|E.').st(3.4,1.6,2.0,'PP').cut()

@pic('P1422',36,40)
def _():
    s=S(8)
    s.add(at(cyl(2.9,3.3,.5),0,-3.2,0),Mat('FR',share=(.22,.78)));s.add(at(cyl(2.5,.4,.1),0,.4,0),Mat('X'));s.add(at(cyl(2.5,.35,.1),0,-6.7,0),Mat('X'))
    s.add(melt(.6,at(cone(1.2,1.5,1.4,.2),0,1.8,0),at(ball(1.7),0,4.4,0),at(ball(1.5),-1.9,3.9,0),at(ball(1.5),1.9,3.9,0),at(ball(1.1),-3.2,2.6,0),at(ball(1.1),3.2,2.6,0),at(ball(1.0),-1.0,5.8,0),at(ball(1.1),1.1,5.7,0)),Mat('SW',share=(.3,.7),line='B'))
    for x,y,k in((-4.6,4.6,.6),(4.5,5.0,.7),(-4.7,.8,.65),(4.8,.9,.6)): s.add(at(ball(k),x,y,0),Mat('S',line='B'))
    return s
@hand('P1422')
def _(c):
    c.pair(1.2,-1.8,2.9,EYE).mid(-3.0,3.0,'EEEEEEE|EPPPPPE|.EPPPE.|..EEE..').pair(2.1,-2.9,2.5,'PP')
    n=c.col(0,0,0);y=round(c.p(0,-4.7,2.9)[1])
    for x in range(len(c.g[0])):
        d=round(1.3*math.sin((x-n)*.45))
        for k in range(3):
            if c.g[y+d+k][x] in 'RF': c.g[y+d+k][x]='W'
    c.cut()

@pic('P1423',38,40)
def _():
    s=S(8)
    s.add(at(box(3.1,2.6,2.2,.1),0,-4.4,0),Mat('R'));s.add(at(box(3.6,.55,2.6,.1),0,-1.7,0),Mat('O'))
    s.add(at(ell(2.4,1.9,1.5),0,-.1,-.2),Mat('JD',share=(.35,.65)))
    s.add(at(ell(2.3,2.1,1.8),0,2.6,.2),Mat('Z'));s.add(melt(.3,at(ell(2.5,1.6,1.8),0,3.4,-.3)),Mat('A'))
    s.add(at(cyl(3.3,.35,.2),0,4.2,.1),Mat('JD',share=(.4,.6)));s.add(at(cone(2.0,2.2,1.5,.15),0,5.8,0),Mat('JD',share=(.4,.6)));s.add(at(cyl(2.05,.35,.05),0,4.8,.05),Mat('R'))
    s.add(cap((-1.8,.4,.2),(-3.0,-1.0,1.6),.75),Mat('D'));s.add(at(ball(.75),-2.7,-1.1,2.4),Mat('Z'))
    s.add(cap((1.8,.4,.2),(4.2,.6,1.0),.75),Mat('D'));s.add(cap((4.6,-3.2,1.2),(4.6,4.0,1.2),.36),Mat('A'));s.add(at(ball(.8),4.6,.6,1.6),Mat('Z'))
    for i in range(9): a=math.radians(-120+30*i);s.add(cap((4.6,4.6,1.2),(4.6+1.9*math.sin(a),4.6+1.9*math.cos(a),1.2),.36),Mat('J'))
    s.add(at(ball(.8),4.6,4.6,1.6),Mat('X'))
    return s
@hand('P1423')
def _(c):
    c.pair(.95,2.8,2.0,'JJ|JW|JJ').mid(1.7,2.2,'EEEEE|EWWWE|.EEE.').st(-1.5,1.8,1.9,'DD|.D').st(1.6,2.1,1.9,'DD')
    n=c.col(0,0,0);a,b=round(c.p(0,-2.4,2.2)[1]),round(c.p(0,-6.9,2.2)[1])
    for y in range(a,b):
        for x in range(len(c.g[0])):
            if c.g[y][x]=='R':
                k=(y-a)%4
                if k==3 or (x-n+(0 if ((y-a)//4)%2 else 4))%8==0: c.g[y][x]='O' if 0 else 'E'
    c.mid(-.4,1.6,'Y|.|Y').cut()
if __name__=='__main__': main()
