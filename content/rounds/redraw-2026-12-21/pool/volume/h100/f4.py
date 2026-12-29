from kit import *
from f3 import wheel
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)

@pic('P1272',38,39)
def _():
    s=S(4);a=lambda sh=(.3,.7):Mat('AO',share=sh)
    s.add(at(ell(3.9,3.5,1.6),0,-1.8,0),a())
    for x,y,rz in((-3.0,2.4,22),(-1.05,3.5,8),(1.05,3.5,-8),(3.0,2.4,-22)): s.add(at(ell(1.15,2.6,1.1),x,y,0,rz=rz),a())
    s.add(at(ell(1.2,2.5,1.2),4.6,-1.2,.2,rz=-38),a());s.add(at(box(3.0,.8,1.3,.3),0,-5.1,.1),Mat('R'))
    s.add(at(ball(2.35),0,-.9,1.8),Mat('W'))
    return s
@hand('P1272')
def _(c):
    k=c.l['k'];n=c.col(0,-.9,4);y=math.floor(c.p(0,-.9,4)[1]);R=2.35*k
    for j in range(-9,10):
        for i in range(-9,10):
            if i*i+j*j<(R-.7)**2 and abs(math.hypot(abs(i)-R*1.15,j)-R*.72)<.55: c.dab(n+i,y+j,['R'])
    c.mid(-5.1,1.5,'YYYYYYYYYYYYYYY').cut()

@pic('P1276',38,39)
def _():
    s=S(5);s.add(cap((-2.8,-6.0,0),(1.8,3.4,0),.85,.95),Mat('AZ',share=(.4,.6)))
    s.add(at(plate([(-4.4,-1.2),(-1.2,-2.1),(3.0,-3.2),(4.6,-.8),(4.6,1.2),(3.0,3.0),(-1.2,2.1),(-4.4,1.2)],1.1,.5),2.0,3.6,.2,rz=-26),Mat('DX',share=(.35,.65)))
    return s
@hand('P1276')
def _(c):
    for x,y in((-.2,3.0),(1.6,2.1)): pass
    a=c.p(.1,5.6,1.4);b=c.p(2.4,1.6,1.4)
    for t in range(14):
        x=int(a[0]+(b[0]-a[0])*t/13);y=int(a[1]+(b[1]-a[1])*t/13)
        c.dab(x-1,y,['EYYE' if t%3 else 'EAAE']) 
    c.dab(int(b[0]),int(a[1])+1,['.YY','YY.']) if 0 else None
    for v in(-.6,-1.6,-2.6): c.st(-.95+(v+1.6)*.49,v,.8,'YYYYY')
    c.st(4.3,3.2,1.4,'WW|.W').st(4.6,1.6,1.4,'E.|.E').cut()

@pic('P1277',34,38)
def _():
    s=S(5);s.add(at(cyl(4.3,1.0,.5,'z'),0,-1.8,0),Mat('MG',share=(.3,.7)));s.add(at(cyl(1.15,.7,.1),0,3.0,0),Mat('X'));s.add(at(cyl(1.45,.75,.2),0,4.3,0),Mat('D'))
    s.add(tube([(-3.4,.6,-.4),(-4.6,3.6,-.4),(-2.6,6.2,-.4),(0,6.7,-.4),(2.6,6.2,-.4),(4.6,3.6,-.4),(3.4,.6,-.4)],.42,n=40),Mat('A'))
    return s
@hand('P1277')
def _(c):
    k=c.l['k'];c.disc(0,-1.8,1,(3.1*k,'E'),(3.1*k-1,'Y')).mid(-1.7,1.1,'.....E.....|....EWE....|...EWWWE...|...EWWWE.E.|..EXXXXXEWE|..EXXXXEWWW|.EXXXXXXXXX|EXXXXXXXXXX'.replace('E.E.','EEE.')) if 0 else c.disc(0,-1.8,1,(3.1*k,'E'),(3.1*k-1,'Y'))
    c.mid(-1.6,1.1,'.....M.....|....MMM....|...MMMMM...|..MMMMMMM..|....MMM....|...MMMMM...|..MMMMMMM..|.MMMMMMMMM.|MMMMMMMMMMM|.....A.....|.....A.....').mid(4.3,1.5,'X.X.X.X|X.X.X.X').st(-3.4,.4,1.1,'L|L').cut()

@pic('P1278',40,37)
def _():
    s=S(5);a=lambda:Mat('A')
    s.add(at(ell(3.6,2.7,1.9),2.4,.4,-.4),Mat('AZ',share=(.75,.25)));s.add(at(ell(3.1,3.2,2.1),-.8,.9,0),Mat('E',line='J'))
    for x in(4.2,5.2): s.add(cap((x,-1.2,-.2),(x,-3.8,-.2),.62),a())
    for x in(-.4,1.0): s.add(cap((x,-1.4,.2),(x,-3.8,.2),.62),a())
    s.add(tube([(5.8,1.4,-.4),(6.8,.4,-.4),(6.8,-1.0,-.4)],.3),a());s.add(at(ell(.5,.8,.4),6.8,-1.6,-.4),Mat('E',line='J'))
    s.add(at(ell(2.2,2.5,1.6),-3.4,-.4,1.2),Mat('E',line='J'));s.add(at(ell(1.35,1.0,1.0),-3.6,-1.8,2.2),Mat('Z'))
    for x in(-1,1): s.add(tube([(-3.4+x*1.7,1.0,1.4),(-3.4+x*2.9,1.4,2.0),(-3.4+x*3.0,2.9,2.4)],.55,.25),Mat('C'))
    s.add(at(ell(1.7,.9,1.0),-3.4,1.9,1.4),Mat('A'));s.add(at(plate([(-.9,.6),(.9,.6),(0,-1.4)],.5,.3),-3.5,-3.2,1.6),Mat('E',line='J'))
    return s
@hand('P1278')
def _(c): c.pair(1.05,.35,2.8,'.WWW.|WWJJW|WWJJW|.WWW.',cx=-3.4,flip=True).mid(-1.7,3.2,'J...J|J...J',cx=-3.4).st(1.0,2.6,1.6,'AAA|.AA').st(-.2,.4,2.0,'AA.|.AA').st(1.0,-.4,1.9,'AA|.A').cut()

@pic('P1280',36,40)
def _():
    s=S(8);w=lambda i:Mat('XW' if i%2==0 else 'BS',share=(.35,.65))
    for i,(y,r,x,h) in enumerate(((5.6,5.0,0,.9),(3.2,4.3,0,1.9),(1.1,3.0,-.3,.95),(-.3,2.4,.3,.95),(-1.6,1.8,-.2,.9),(-2.8,1.3,.3,.85),(-3.9,.9,0,.8),(-4.8,.6,-.2,.7))): s.add(at(ell(r,h,r*.7),x,y,0),w(i+1))
    s.add(at(ell(3.4,.6,1.8),0,-5.7,0),Mat('AZ',share=(.35,.65)))
    return s
@hand('P1280')
def _(c): c.pair(1.45,3.6,3.0,EYE).mid(2.35,3.0,'E...E|.EEE.').pair(2.6,2.6,2.3,'PPP|PPP').cut()

@pic('P1281',40,30)
def _():
    s=S(4);r=lambda sh=(.75,.25):Mat('RP',share=sh)
    s.add(at(plate([(-5.8,-.45),(5.6,-.45),(5.6,.45),(-5.8,.45)],1.3,.2),0,-3.4,0),Mat('D'));s.add(at(box(1.0,.9,1.1,.2),4.3,-2.2,0),Mat('D'))
    s.add(at(plate([(-5.6,-.7),(4.8,-.7),(4.8,.5),(-5.6,.5)],1.0,.1),0,-.6,0,rz=-9),Mat('X'))
    s.add(at(plate([(-6.0,-.6),(4.6,-1.0),(5.3,.4),(4.2,1.7),(-2.0,1.5),(-5.6,.9)],1.3,.5),-.2,1.2,0,rz=-9),r())
    return s
@hand('P1281')
def _(c): c.rect(4.3,-.7,1.2,3,3,'Y','E').st(-1.4,2.2,1.4,'WWWWWW').st(-.4,1.0,1.4,'YYYYYYYYYY|YYYYYYYYYY').st(-5.2,-2.7,1.4,'WWWW|W..W').cut()

@pic('P1282',36,40)
def _():
    s=S(5);w=lambda:Mat('C')
    s.add(at(ell(2.7,2.4,1.9),0,2.4,.2),w());s.add(at(box(1.9,2.1,1.3,.8),0,-1.9,0),w())
    for x in(-1,1): s.add(at(box(.85,1.2,.9,.4),x*1.05,-4.5,.1),w());s.add(tube([(x*1.6,-.7,.3),(x*3.3,-.5,1.0),(x*4.3,.3,1.6)],.72),w())
    s.add(tube([(1.8,-2.6,.6),(3.4,-3.0,.6),(3.8,-4.4,.6),(4.8,-4.8,.6)],.34),w())
    return s
@hand('P1282')
def _(c):
    c.mid(2.5,2.2,'.EEEEEEEEEEEEE.|EJJJJJJJJJJJJJE|EJJJJJJJJJJJJJE|EJJJJJJJJJJJJJE|EJJJJJJJJJJJJJE|.EEEEEEEEEEEEE.').pair(1.15,2.5,2.4,'YYY|YWY|YYY|YYY')
    n=c.col(0,0,2);g=lambda v:round(c.p(0,v,1.8)[1])
    def band(v,w,d):
        for i in range(-w,w+1):
            y=g(v)+round(i*d)
            if c.g[y][n+i]=='C': c.g[y][n+i]='Z'
    for v,w,d in((4.1,9,.25),(.95,10,-.2),(-.6,7,.3),(-1.7,7,-.3),(-2.8,7,.3),(-3.7,7,-.2),(-4.8,7,.2)): band(v,w,d)
    c.mid(.45,2.0,'EEEEE').pair(3.3,-.5,1.7,'Z..|.Z.|..Z',flip=True).cut()

@pic('P1283',37,34)
def _():
    s=S(8);s.add(at(cyl(4.7,1.9,.2),0,-2.4,0),Mat('W'));s.add(at(cone(5.1,1.1,1.6,.3),0,1.0,0),Mat('C'));s.add(at(cyl(1.25,.4,.15),0,2.8,0),Mat('R'));s.add(at(cyl(4.85,.36,.1),0,-.6,0),Mat('R'))
    s.add(at(cyl(4.85,.3,.1),0,-3.9,0),Mat('R'));s.add(at(ell(6.3,.6,4.6),0,-4.8,0),Mat('MG',share=(.3,.7)))
    return s
@hand('P1283')
def _(c):
    c.mid(-2.3,4.8,'EEEEEEEEE|EOOOEOOOE|EOYOEOYOE|EYYYEYYYE|EOYOEOYOE|EOOOEOOOE|EOYOEOYOE|EYYYEYYYE|EOYOEOYOE|EOOOEOOOE|EOOOEOOOE'.replace('|EOOOEOOOE|EOOOEOOOE','|EOOOEOOOE'))
    for x in(2.3,3.9): c.pair(x,-2.2,4.2,'..B..|.BBB.|BBWBB|.BBB.|..B..')
    n=c.col(0,0,0)
    for a in(-2,-1,1,2):
        for i in range(12):
            t=i/11;y=round(c.p(0,2.2-t*2.4,1.6+t*3.2)[1]);x=n+round((1.0+t*3.6)*a/2*c.l['k']*.9)
            if 0<=x<len(c.g[0]) and c.g[y][x]=='C': c.g[y][x]='O'
    c.cut()

@pic('P1285',39,39)
def _():
    s=S(4)
    for x,m in((-1,'B'),(1,'R')): s.add(cap((x*4.6,5.4,.3*x),(-x*2.2,-3.6,.3*x),.5),Mat('AZ',share=(.2,.8)));s.add(cap((x*4.6,5.4,.3*x),(x*3.2,3.5,.3*x),.62),Mat(m));s.add(tube([(-x*1.9,-3.2,.3*x),(-x*2.6,-4.5,.3*x),(-x*3.6,-4.9,.3*x),(-x*5.4,-4.7,.3*x)],.72,n=30),Mat(m))
    s.add(at(cyl(1.7,.6,.15),0,-5.0,1.4,rx=16),Mat('JD',share=(.6,.4),line='J'))
    return s
@hand('P1285')
def _(c): c.pair(4.2,-4.8,1.0,'WW|WW').pair(2.7,-3.8,1.0,'WW|WW').cut()

@pic('P1288',36,38)
def _():
    s=S(4);t=lambda:Mat('MT',share=(.25,.75))
    s.add(at(ell(2.9,.75,1.9),0,-5.6,0),t());s.add(cap((0,-5.0,0),(0,-2.6,0),.6),t());s.add(at(torus(3.9,.42),0,1.4,.2),Mat('X'));s.add(at(cyl(3.7,.2,.05,'z'),0,1.4,-.4),Mat('C'))
    for i in range(3): a=i*2*math.pi/3;s.add(at(ell(1.05,1.75,.3),1.75*math.sin(a),1.4+1.75*math.cos(a),.2,rz=-math.degrees(a)),Mat('B'))
    s.add(at(cyl(.9,.4,.2,'z'),0,1.4,.6),Mat('OY',share=(.3,.7)))
    return s
@hand('P1288')
def _(c): c.pair(1.3,-5.5,1.8,'RR').mid(-5.5,1.8,'YYY').cut()

@pic('P1292',36,38)
def _():
    s=S(3);s.add(at(box(3.6,.4,.5,.15),0,5.7,.4),Mat('A'));s.add(at(box(.5,.4,.5,.1),0,6.3,.4),Mat('A'))
    s.add(at(box(2.0,1.5,1.1,.4),0,-1.7,0),Mat('R'));s.add(at(ell(2.2,2.0,1.6),0,1.7,.2),Mat('Z'));s.add(both(at(ell(2.45,2.2,1.8),0,1.8,.1),at(box(4,2,4),0,4.4,0)),Mat('O'))
    for x in(-1,1):
        s.add(cap((x*2.0,-.8,0),(x*3.1,.6,.2),.5),Mat('R'));s.add(cap((x*3.1,.6,.2),(x*3.3,2.4,.3),.45),Mat('Z'));s.add(at(ball(.62),x*3.3,2.9,.3),Mat('Z'))
        s.add(at(box(.75,.9,.7,.2),x*.95,-3.7,0),Mat('B'));s.add(at(box(.6,.7,.6,.2),x*1.05,-5.0,0),Mat('Z'));s.add(at(ell(1.0,.55,1.0),x*1.2,-5.9,.3),Mat('A'))
    return s
@hand('P1292')
def _(c):
    n=c.col(0,0,0);t=round(c.p(0,5.3,.9)[1])
    b=round(c.p(0,3.4,.3)[1]);X=c.col(3.3,3,.3)-n
    for y in range(t,b):
        for x in(X,-X): c.g[y][n+x]='E'
    for y in range(t,round(c.p(0,3.9,0)[1])): c.g[y][n]='E'
    c.pair(.95,1.5,1.9,EYE).mid(.85,2.0,'PPP').mid(.2,1.9,'E...E|.EEE.').pair(1.6,.55,1.7,'PP|PP').mid(-1.5,1.2,'Y|.|Y|.|Y').pair(.95,-3.0,.9,'YY').pair(1.0,-4.4,.8,'EEE').pair(3.2,1.5,.8,'EEE').cut()

@pic('P1293',40,37)
def _():
    s=S(6);p=lambda sh=(.25,.75):Mat('PK',share=sh)
    s.add(tube([(2.0,-3.6,-.8),(4.2,-4.0,-.8),(5.6,-2.6,-.8),(5.4,-.6,-.8)],1.15,.45),p());s.add(at(ell(2.6,2.2,1.8),0,-3.2,0),p())
    for x in(-1,1):
        for a,y in((38,2.9),(8,1.6),(-22,.4)): s.add(at(ell(1.75,.55,.45),x*4.3,y,-.2,rz=x*a),Mat('R'))
        s.add(at(ell(.75,1.15,.8),x*1.5,-4.3,1.4,rz=x*14),p())
    s.add(at(ell(3.9,2.7,2.2),0,1.3,.4),p((.18,.82)))
    s.add(at(ell(1.6,1.4,1.0),0,-3.2,1.2),Mat('W'))
    return s
@hand('P1293')
def _(c): c.pair(2.2,1.4,2.2,'JJJJ|JWWJ|JWWJ|JJJJ|JJJJ').mid(.55,2.7,'E.......E|.EE...EE.|...EEE...').pair(3.0,.3,1.9,'PPP|PPP').mid(3.0,1.8,'P...P').cut()

@pic('P1295',38,38)
def _():
    s=S(6);a=lambda sh=(.25,.75):Mat('EA',share=sh)
    s.add(at(ell(3.5,2.9,2.4),0,-1.9,-.4),Mat('A'));s.add(at(ell(3.3,2.6,2.0),0,1.2,.5),Mat('A'))
    s.add(melt(.3,*[at(cone(.75,.1,1.1,.1),x,3.9-abs(x)*.35,.2,rz=-x*12) for x in(-1.8,-.9,0,.9,1.8)]),Mat('E'))
    for x in(-1,1):
        s.add(at(plate([(-1.0,-.8),(1.0,-.6),(x*.7,1.7)],.35,.2),x*2.7,3.0,.2,rz=-x*26),Mat('A'));s.add(at(plate([(-.5,-.4),(.5,-.4),(x*.35,.9)],.2,.1),x*2.7,3.0,.6,rz=-x*26),Mat('P'))
        s.add(at(cyl(.95,.95,.25),x*1.8,-4.4,.6),Mat('A'));s.add(at(cyl(1.0,.36,.15),x*1.8,-5.2,.6),Mat('J'))
    s.add(at(cyl(1.6,.6,.3,'z'),0,.1,2.6),Mat('Z'))
    return s
@hand('P1295')
def _(c): c.pair(1.5,1.9,2.3,BIG).pair(.6,.1,3.2,'EE|EE|EE').pair(1.75,-.75,2.6,'W..|WW.|WWW|EEE',flip=True).pair(2.4,.4,2.0,'PP|PP').pair(1.2,-2.7,2.2,'ZZ|ZZ|ZZ').pair(2.4,-2.4,1.9,'ZZ|ZZ|ZZ').mid(-2.9,2.3,'Z|Z|Z').cut()

@pic('P1300',32,38)
def _():
    s=S(6);b=lambda sh=(.4,.6):Mat('VH',share=sh)
    s.add(at(turned([(4.0,-6.2),(4.0,-5.3),(3.2,-5.0),(2.9,-4.2),(2.1,-3.0),(1.65,-.4),(2.0,1.8)],.15),0,0,0),b());s.add(at(cyl(2.7,.4,.15),0,2.0,0),Mat('Y'));s.add(at(cyl(3.4,.4,.15),0,-4.7,0),Mat('Y'))
    s.add(at(turned([(2.1,2.4),(2.6,3.4),(3.4,5.2)],.1),0,0,0),b())
    for x in(-3.0,-1.5,0,1.5,3.0): s.add(at(ball(.75),x,5.6+(.3 if x==0 else 0),.8),Mat('W'))
    s.add(at(ball(1.2),0,6.7,-.4),Mat('R'))
    return s
@hand('P1300')
def _(c): c.pair(1.2,4.0,2.6,EYE).mid(3.15,2.2,'E.E|.E.').mid(-1.6,1.4,'.R.|RRR|RRR|.R.').cut()

@pic('P1301',40,38)
def _():
    s=S(4)
    for i in range(9):
        a=math.radians(-100+i*25);s.add(at(ell(.95,2.3,.4),3.7*math.sin(a),.2+3.7*math.cos(a),-1.2-.05*(i%2),rz=-math.degrees(a)),Mat('R' if i%2 else 'O'))
    s.add(at(cyl(3.2,.3,.1,'z'),0,.2,-.9),Mat('Y'))
    s.add(at(ell(2.8,2.5,1.9),0,-2.1,0),Mat('A'));s.add(at(ell(1.45,2.0,1.2),0,.9,.7),Mat('B'))
    for x in(-1,1): s.add(at(ell(.8,1.6,1.0),x*2.5,-2.2,.4,rz=x*14),Mat('E'));s.add(cap((x*1.0,-4.4,.2),(x*1.0,-5.4,.3),.3),Mat('Y'));s.add(at(ell(.95,.34,.9),x*1.1,-5.7,.6),Mat('Y'))
    return s
@hand('P1301')
def _(c): c.pair(.7,1.6,1.8,'WWW|WJW|WJW|WWW').mid(.45,2.0,'EEEEE|EYYYE|.EYE.|.RER.|.RRR.|.RRR.|..R..').pair(.9,-2.6,2.0,'O.|OO').mid(-2.0,2.1,'O|O').mid(-3.2,2.0,'O.O').cut()

@pic('P1303',39,38)
def _():
    s=S(5);s.add(at(plate([(-4.4,-4.6),(4.4,-4.6),(4.4,.2),(2.6,3.2),(0,4.6),(-2.6,3.2),(-4.4,.2)],1.8,.1),0,0,0),Mat('R'))
    for x in(-1,1): s.add(at(box(2.0,.36,2.1,.1),x*3.8,1.7,0,rz=-x*58),Mat('D'));s.add(at(box(1.85,.36,2.1,.1),x*1.5,4.0,0,rz=-x*27),Mat('D'))
    s.add(at(ell(6.0,.55,2.8),0,-5.0,0),Mat('MG',share=(.3,.7)))
    return s
@hand('P1303')
def _(c):
    n=c.col(0,0,1.8);y=round(c.p(0,-.9,1.8)[1]);h=round(c.p(0,-4.5,1.8)[1])-y;w=8;D=[['A']*(2*w+1) for _ in range(h)]
    for j in range(h):
        for i in range(2*w+1):
            q=i%w if i<w else (2*w-i)
            if j in(0,h-1) or i in(0,w,2*w): D[j][i]='W'
            u=i if i<w else 2*w-i
            if 0<i<2*w and i!=w and(abs(u-(j/(h-1))*w)<.75 or abs(u-(1-j/(h-1))*w)<.75): D[j][i]='W'
    c.dab(n-w-1,y-1,['E'*(2*w+3)]*(h+1)).dab(n-w,y,[''.join(r) for r in D]).mid(1.9,1.9,'EEEEEEEEE|EWWWWWWWE|EWYYWYYWE|EWYYWYYWE|EWWWWWWWE|EWYYWYYWE|EWYYWYYWE|EWWWWWWWE|EEEEEEEEE').cut()

@pic('P1305',40,38)
def _():
    s=S(4);s.add(at(ell(1.7,2.6,1.4),1.6,-1.2,0,rz=-24),Mat('MT',share=(.25,.75)));s.add(at(ell(1.75,1.65,1.4),.0,2.2,.2),Mat('MT',share=(.2,.8)));s.add(at(ell(1.0,1.1,.9),.4,.6,.9),Mat('R'));s.add(cap((-1.5,2.3,.2),(-4.4,1.7,.2),.24,.16),Mat('J',line='J'))
    s.add(at(ell(1.3,3.0,.3),2.9,3.4,-.6,rz=-34),Mat('S'));s.add(at(ell(1.2,2.6,.3),4.4,1.2,-.4,rz=-74),Mat('S'));s.add(at(plate([(-.8,1.4),(.8,1.4),(1.5,-1.8),(.2,-1.2),(-1.0,-1.8)],.35,.15),3.5,-4.2,-.2,rz=24),Mat('M'))
    for a in range(5): t=math.radians(a*72);s.add(at(ell(.95,1.35,.4),-5.2+1.35*math.sin(t),.9+1.35*math.cos(t),-.4,rz=-a*72),Mat('P'))
    s.add(at(ball(.8),-5.2,.9,.1),Mat('Y'));s.add(tube([(-5.2,-.8,-.7),(-4.8,-3.2,-.7),(-5.0,-5.8,-.7)],.36),Mat('M'));s.add(at(ell(1.5,.6,.4),-3.6,-3.6,-.5,rz=30),Mat('M'))
    return s
@hand('P1305')
def _(c): c.st(-.4,2.5,1.7,EYE).st(1.4,-1.5,1.5,'WWW|WWW|.WW').cut()

@pic('P1307',40,39)
def _():
    s=S(6);w=lambda sh=(.2,.8):Mat('HW',share=sh)
    s.add(at(ell(3.0,1.75,1.5),1.4,-1.0,0),w());s.add(tube([(-.8,-.2,.1),(-1.9,1.6,.2),(-2.6,3.2,.3)],1.35,1.05),w());s.add(at(ell(1.35,1.2,1.1),-2.9,3.5,.4),w());s.add(at(ell(1.35,.9,.9),-4.2,2.9,.5,rz=14),Mat('PK',share=(.2,.8)))
    s.add(at(plate([(-.4,-.4),(.4,-.4),(.1,1.0)],.3,.15),-2.4,4.9,.4,rz=-8),w())
    for x,z in((-.4,.7),(.6,-.6),(3.0,.7),(3.9,-.6)): s.add(cap((x,-1.8,z),(x-.1,-4.6,z),.62,.52),w());s.add(at(cyl(.7,.36,.1),x-.1,-5.0,z),Mat('Y'))
    s.add(tube([(-1.9,5.0,0),(-.7,4.0,-.2),(.1,2.2,-.2),(.4,.8,-.2)],.62,.75),Mat('P'));s.add(tube([(4.2,-.4,0),(5.6,.2,0),(6.2,-1.6,0),(5.6,-3.6,0)],.62,.75),Mat('P'))
    for i,(l,r) in enumerate(((5.0,66),(4.4,44),(3.5,20))): s.add(at(ell(.8,l*.5,.3),1.0+math.sin(math.radians(r))*l*.5,.2+math.cos(math.radians(r))*l*.5+i*.1,1.5+.12*i,rz=-r),Mat('BS',share=(.25,.75)))
    return s
@hand('P1307')
def _(c): c.st(-3.1,3.8,1.5,EYE3).st(-5.0,3.0,1.2,'E').st(-3.2,2.6,1.4,'PP').cut()

@pic('P1314',37,30)
def _():
    s=S(5);s.add(at(plate([(-6.0,-1.6),(6.0,-1.6),(6.0,.6),(5.2,1.1),(-5.6,1.1),(-6.0,.6)],1.7,.35),0,-.6,0),Mat('Y'));s.add(at(plate([(-3.7,0),(3.9,0),(2.5,2.5),(-2.5,2.5)],1.4,.3),.2,.4,0),Mat('Y'))
    s.add(at(box(1.5,.6,.8,.15),.2,3.5,0),Mat('W'))
    for x in(-3.6,3.6): s.add(at(cyl(.9,.5,.1,'z'),x,-2.0,1.3),Mat('J',line='J'))
    return s
@hand('P1314')
def _(c):
    for x in(-3.6,3.6): wheel(c,x,-2.1,1.9,1.3)
    n=c.col(.2,1.5,1.5);y=round(c.p(0,2.5,1.5)[1]);a=['......EEEEEEEEEEEE......','.....ESSSSSEESSSSSE.....','....EWWSSSSEEWWSSSSE....','...EWWSSSSSEEWSSSSSSE...','..ESSSSSSSSEESSSSSSSSE..','..EEEEEEEEEEEEEEEEEEEE..'];c.dab(n-12,y,a)
    v=round(c.p(0,-.5,1.8)[1])
    for i in range(-15,17): c.dab(n+i,v,['J' if (i//2)%2 else 'W']).dab(n+i,v+1,['W' if (i//2)%2 else 'J'])
    c.st(-5.7,.2,1.7,'OO|OO').st(5.7,.2,1.7,'RR|RR').st(.2,3.5,.9,'JJ.JJ.JJ').cut()

@pic('P1323',39,36)
def _():
    s=S(6)
    for x,m in((-2.6,'XW'),(2.6,'AO')): s.add(at(turned([(2.1,-4.2),(2.3,-3.6),(2.0,1.0),(1.7,1.8)],.2),x,0,0),Mat(m,share=(.2,.8)));s.add(both(at(ell(1.95,2.0,1.95),x,1.9,0),at(box(9,2,9),0,3.9,0)),Mat('B' if x<0 else 'RP',share=None if x<0 else (.7,.3)))
    return s
@hand('P1323')
def _(c):
    for cx in(-2.6,2.6): c.pair(.9,-.4,2.2,EYE,cx=cx).mid(-1.55,2.4,'E...E|.EEE.',cx=cx).pair(1.4,-1.4,2.1,'PP',cx=cx).mid(3.1,1.6,'E.E.E',cx=cx).mid(2.5,1.9,'E.E',cx=cx)
    c.cut()

if __name__=='__main__': main()
