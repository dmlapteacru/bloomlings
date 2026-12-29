from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)
def wheel(c,x,y,z,r,rim='X',hub='W'):
    k=c.l['k'];c.disc(x,y,z,(r*k+.8,'E'),(r*k,'J'),(r*k*.52,rim),(1,hub));return c

@pic('P1224',40,39)
def _():
    s=S(2)
    s.add(tube([(-1.5,-1.5,-.6),(1.6,1.4,-.6),(5.2,5.4,-.6)],2.9,.35),Mat('OY',share=(.3,.7)))
    s.add(tube([(-2.6,.4,-.4),(-.6,3.0,-.4),(1.8,6.0,-.4)],1.6,.25),Mat('B'));s.add(tube([(.4,-2.6,-.4),(3.0,-.6,-.4),(6.0,1.8,-.4)],1.6,.25),Mat('B'))
    s.add(at(ball(3.1),-2.2,-2.2,.6),Mat('SW',share=(.45,.55)))
    return s
@hand('P1224')
def _(c): c.pair(1.25,-1.7,3.6,BIG,cx=-2.2).mid(-3.1,3.7,'E...E|EEEEE|.ERE.',cx=-2.2).pair(2.2,-2.9,2.8,'PPP|PPP',cx=-2.2).cut()

@pic('P1226',40,34)
def _():
    s=S(10)
    for z in(-1.4,1.4): s.add(tube([(5.4,-2.6,z),(-3.6,-2.6,z),(-5.4,-2.0,z),(-6.0,-.4,z),(-5.2,.8,z)],.4,n=40),Mat('R'))
    for x in(-2.6,1.0,4.4): s.add(at(box(.36,1.1,1.5,.1),x,-1.3,0),Mat('X'))
    for y in(0,): s.add(at(box(5.1,.5,2.0,.2),.5,.2,0),Mat('OY',share=(.3,.7)))
    s.add(at(box(2.6,1.7,1.5,.2),1.6,2.3,0),Mat('B'))
    for x in(-1,1): s.add(at(ell(1.25,.75,.7),1.6+x*1.15,4.7,0,rz=x*20),Mat('R'))
    s.add(at(ball(.55),1.6,4.4,.5),Mat('R'))
    s.add(tube([(-5.0,.8,1.6),(-6.6,2.4,1.6),(-6.2,4.6,1.6)],.3),Mat('A'))
    return s
@hand('P1226')
def _(c):
    n=c.col(1.6,2.5,1.6);a=round(c.p(0,4.2,1.6)[1]);b=round(c.p(0,.7,1.6)[1]);c.dab(n-1,a+1,['WWW']*(b-a-1)).dab(n-c.col(0,0,0)+c.col(-1.0,2.5,1.6)-n+c.col(0,0,0),round(c.p(0,2.5,1.6)[1])-1,['W'*round(5.2*c.l['k'])]*2)
    c.st(-3.3,.2,2.1,'AAAAAA').cut()

@pic('P1228',38,37)
def _():
    s=S(5);s.add(at(plate([(-4.7,-3.4),(4.7,-3.4),(1.0,3.6),(-1.0,3.6)],1.7,.9),0,0,0),Mat('W'))
    s.add(at(box(2.2,1.75,1.9,.15),0,-2.6,.1),Mat('M'))
    s.add(at(ell(5.8,.6,2.8),0,-4.6,0),Mat('S',line='B'))
    return s
@hand('P1228')
def _(c): c.pair(1.35,1.0,1.9,BIG).mid(-.35,1.9,'E...E|.EEE.').pair(2.5,-.1,1.6,'PPP|PPP').mid(3.0,1.7,'.RR.RR.'[:7]+'|RRRRRRR|.RRRRR.').cut()

@pic('P1230',38,38)
def _():
    s=S(6);p=lambda sh=(.25,.75):Mat('RP',share=sh)
    s.add(at(box(5.2,.6,2.0,.4),0,-5.0,0),p());s.add(at(box(1.35,3.3,1.5,.5),3.4,-1.6,0),p());s.add(at(ell(5.1,1.75,1.7),0,2.6,0),p())
    s.add(at(cyl(.75,.4,.1),-2.3,.9,0),Mat('X'));s.add(at(turned([(1.5,-4.2),(2.6,-3.4),(3.0,-1.4),(3.05,-.9)],.1),-1.6,0,.2),Mat('XW',share=(.25,.75)))
    s.add(at(cyl(3.2,.22,.1),-1.6,-.9,.2),Mat('X'));s.add(at(ell(2.7,.8,2.4),-1.6,-.75,.2),Mat('C'))
    s.add(cap((-2.3,.6,0),(-2.3,-.6,0),.3),Mat('X'))
    return s
@hand('P1230')
def _(c): c.rect(3.4,-1.9,1.6,3,5,'W','E').st(3.4,-1.5,1.7,'R').rect(0,2.4,1.8,15,2,'W').st(-3.7,3.4,1.4,'WW').st(4.1,2.8,1.4,'YY|YY').rect(0,-4.9,2.1,18,1,'R').st(-3.4,-2.1,2.6,'W|W|W|W').cut()

@pic('P1233',39,39)
def _():
    s=S(0);a=lambda sh=(.3,.7):Mat('AO',share=sh)
    s.add(at(torus(3.7,.75),0,0,0),a())
    for i in range(8):
        t=i*math.pi/4;s.add(cap((.8*math.sin(t),.8*math.cos(t),0),(5.0*math.sin(t),5.0*math.cos(t),0),.36),a((.4,.6)));s.add(cap((5.0*math.sin(t),5.0*math.cos(t),0),(6.0*math.sin(t),6.0*math.cos(t),0),.62,.5),a())
    s.add(at(cyl(1.45,.6,.3,'z'),0,0,.3),Mat('Y'))
    return s
@hand('P1233')
def _(c):
    k=c.l['k'];c.disc(0,0,1,(1.75*k,'E'),(1.4*k,'Y')).mid(0,1.2,'..R..|.RRR.|RRRRR|.RRR.|..R..')
    for i in range(8):
        t=(i+.5)*math.pi/4;c.st(3.7*math.sin(t),3.7*math.cos(t),.8,'YY|YY')
    c.cut()

@pic('P1235',40,33)
def _():
    s=S(6);s.add(at(box(5.6,.5,1.5,.1),0,-1.7,0),Mat('D'));s.add(at(box(1.9,2.1,1.5,.35),-3.7,.7,0),Mat('OY',share=(.2,.8)))
    s.add(at(plate([(-3.6,-1.4),(3.0,-1.4),(4.2,1.8),(-3.6,1.8)],1.7,.2),1.9,.6,0),Mat('OY',share=(.2,.8)));s.add(at(box(1.9,.35,1.7,.2),-3.4,3.0,0),Mat('OY',share=(.2,.8)))
    s.add(melt(.6,at(ell(3.0,1.5,1.3),1.9,2.6,0),at(ell(1.7,1.4,1.2),3.2,3.0,0)),Mat('A'))
    for x in(-3.5,1.6,4.2): s.add(at(cyl(.9,.5,.1,'z'),x,-2.5,1.3),Mat('J',line='J'))
    return s
@hand('P1235')
def _(c):
    for x in(-3.5,1.4,4.4): wheel(c,x,-2.6,1.9,1.25)
    c.rect(-3.9,1.4,1.6,6,5,'S','E').st(-4.4,1.8,1.7,'WW|W.').rect(-3.7,-.75,1.6,6,1,'O')
    for x in(0,1.8,3.6): c.st(x,.5,1.8,'O|O|O|O|O|O|O')
    c.st(-5.4,-.9,1.6,'WW|WW').st(.9,3.1,1.3,'EE|EE').st(3.0,3.6,1.2,'EE|EE').st(4.0,2.7,1.2,'EE').cut()

@pic('P1236',38,40)
def _():
    s=S(5)
    for x in(-1,1): s.add(at(ell(2.6,1.7,.3),x*3.3,.6,-1.2,rz=x*32),Mat('S'));s.add(at(ell(1.9,1.2,.3),x*2.9,-1.9,-1.2,rz=-x*25),Mat('S'))
    s.add(at(cone(2.7,.9,2.0,.3),0,-2.9,0),Mat('G'))
    for a in(-2.0,-.7,.7,2.0): s.add(at(ell(.75,1.3,.8),a,-4.3,1.4-abs(a)*.4),Mat('G'))
    s.add(at(ell(1.15,1.4,.9),0,-1.0,0),Mat('G'))
    for x in(-1,1): s.add(cap((x*.8,-5.0,0),(x*.8,-5.8,.3),.5),Mat('Z'))
    s.add(tube([(-1.0,-.6,.3),(-2.2,-1.6,.8),(-1.4,-2.4,1.3)],.45),Mat('Z'));s.add(tube([(1.0,-.6,.3),(2.4,-1.0,.8),(3.2,-.2,1.0)],.45),Mat('Z'));s.add(cap((3.3,-.8,1.2),(3.9,2.6,1.2),.24),Mat('E'));s.add(at(STAR(1.35),4.0,3.4,1.2),Mat('Y'))
    s.add(at(ell(2.8,2.6,2.0),0,2.5,0),Mat('O'));s.add(at(ell(2.2,1.95,1.4),0,2.0,1.0),Mat('Z'));s.add(at(ell(1.1,1.0,.8),0,5.3,0),Mat('O'));s.add(both(at(ell(2.5,2.2,1.5),0,2.3,1.05),at(box(3,1.0,3),0,4.2,2)),Mat('O'))
    return s
@hand('P1236')
def _(c): c.pair(1.05,1.8,2.4,EYE).mid(.75,2.5,'E...E|.EEE.').pair(1.65,.95,2.1,'PP|PP').mid(3.9,2.0,'..W...W..|.WYW.WYW.|..W...W..').cut()

@pic('P1238',40,33)
def _():
    s=S(6);d=lambda sh=(.3,.7):Mat('DX',share=sh)
    s.add(at(ell(3.3,2.1,1.7),.6,-.3,0),d());s.add(tube([(-1.6,.4,0),(-3.4,.6,.1),(-5.2,-1.0,.2),(-6.4,-3.0,.2)],1.45,.42),d((.2,.8)))
    s.add(tube([(3.4,.0,0),(5.4,1.6,0),(6.2,3.6,-.2),(5.0,5.2,-.2)],1.1,1.9),Mat('D'))
    for x,z in((-1.4,.7),(2.8,.7)): s.add(cap((x,-1.4,z),(x,-3.6,z),.75),d());s.add(at(ell(.95,.45,.9),x-.2,-4.0,z+.1),Mat('D'))
    for x in(-2.6,-1.7): s.add(at(ell(.5,.7,.35),x-.1,2.2,.2),d())
    return s
@hand('P1238')
def _(c):
    c.st(-3.0,.95,1.3,EYE);a=c.p(-1.3,1.0,1.5);b=c.p(2.6,-1.0,1.6)
    for i in range(30):
        t=i/29;x=int(a[0]+(b[0]-a[0])*t);y=int(a[1]+(b[1]-a[1])*t);c.dab(x-1,y-2,['W','J','J','J','W'])
    c.st(-6.3,-3.4,.8,'P|P|P').st(-3.9,-.3,1.3,'PP|PP')
    for x,y in((4.7,2.8),(5.6,4.2),(4.6,5.6),(6.4,5.2),(6.6,3.2)): c.st(x,y,1.0,'XX|X.|X.')
    c.cut()

@pic('P1240',39,37)
def _():
    s=S(5);L=dict(rz=32)
    s.add(at(cone(1.5,2.0,3.9,.2),.3,1.2,0,rz=-58),Mat('NB',share=(.3,.7)));s.add(at(cyl(2.35,.5,.2),3.9,3.45,0,rz=-58),Mat('OY',share=(.3,.7)));s.add(at(ball(1.6),-3.2,-1.0,0),Mat('NB',share=(.3,.7)));s.add(at(ball(.7),-4.9,-1.9,0),Mat('R'))
    s.add(at(cyl(2.6,.4,.1,'z'),-.6,-2.4,1.6),Mat('R'))
    s.add(cap((-1.0,-2.6,.3),(4.6,-4.6,.3),.5),Mat('A'))
    return s
@hand('P1240')
def _(c):
    k=c.l['k'];c.disc(-.6,-2.4,2.0,(2.75*k,'E'),(2.75*k-1,'R'),(1.75*k,'E'),(1.75*k-1,'C'));a,b=c.col(-.6,-2.4,2.0),math.floor(c.p(-.6,-2.4,2.0)[1])
    for i in range(-5,6): c.dab(a,b+i,['R']).dab(a+i,b,['R'])
    c.disc(-.6,-2.4,2.0,(2,'Y'));st='..Y..|YYYYY|.YYY.|.Y.Y.';c.st(1.7,2.0,1.9,st).st(-.6,1.0,1.8,'.W.|WWW|.W.').st(-2.6,-.0,1.6,'.W.|WWW|.W.').cut()

@pic('P1242',30,40)
def _():
    s=S(3);s.add(at(plate([(-2.6,-4.6),(2.6,-4.6),(2.2,2.2),(-2.2,2.2)],1.0,.3),0,0,0),Mat('XW',share=(.15,.85)));s.add(at(box(2.9,.65,.5,.1),0,-5.0,0),Mat('X'))
    s.add(at(cone(2.0,1.0,.6,.1),0,2.8,0),Mat('X'));s.add(at(cyl(.95,.6,.05),0,3.7,0),Mat('X'));s.add(melt(.4,at(ell(1.35,1.1,1.0),0,5.0,0),at(ell(.8,.9,.7),.5,6.0,0),at(ell(1.1,1.5,.9),1.7,4.2,.2)),Mat('NB',share=(.3,.7)))
    return s
@hand('P1242')
def _(c):
    n=c.col(0,0,1);y0=round(c.p(0,1.2,1)[1]);y1=round(c.p(0,-3.4,1)[1])
    for y in range(y0,y1):
        for x in range(len(c.g[0])):
            if c.g[y][x] in 'XW': c.g[y][x]='B' if x<n+4 else 'N'
    c.pair(.95,-.5,1.2,BIG).mid(-1.9,1.2,'E...E|.EEE.').pair(1.65,-1.5,1.2,'PP|PP').st(-.7,5.3,1.0,'S|S').mid(-5.0,.7,'WWWWWWWWWWW').cut()

@pic('P1243',40,40)
def _():
    s=S(6);g=lambda sh=(.3,.7):Mat('DX',share=sh)
    s.add(at(box(2.9,2.2,1.7,.7),0,-1.6,0),g());s.add(at(box(2.1,1.7,1.5,.6),0,2.5,.4),g((.2,.8)))
    for x in(-1,1): s.add(at(ball(1.55),x*3.6,-.1,0),g());s.add(at(box(1.25,1.5,1.2,.6),x*4.2,-2.6,.4),g());s.add(at(box(1.25,1.2,1.3,.5),x*1.5,-4.9,.1),g())
    s.add(melt(.4,*[at(ell(1.2,.6,1.2),x,4.3,.2) for x in(-1.3,0,1.3)]),Mat('MG',share=(.3,.7)));s.add(at(ell(1.3,.5,1.0),-3.7,1.3,.1),Mat('G'))
    return s
@hand('P1243')
def _(c): c.pair(1.0,2.7,2.1,'.BBB.|BSSBB|BSSBB|BBBBB|.BBB.').mid(1.35,2.1,'EEEEEEE|EWEWEWE').mid(-1.4,1.8,'...E...|..EBE..|.EBBBE.|EBSSBBE|EBSBBBE|.EBBBE.|..EBE..|...E...').pair(4.3,-2.4,1.7,'E..|EE.|.E.').pair(1.6,-4.6,1.5,'E.|EE|.E').st(1.7,-3.0,1.8,'EE.|.EE').st(3.7,1.5,.8,'PP|PP').cut()

@pic('P1247',38,40)
def _():
    s=S(5);r=lambda:Mat('R')
    s.add(at(box(2.2,2.0,1.4,.4),0,-2.4,0),r());s.add(at(plate([(-2.9,-1.3),(2.9,-1.3),(2.2,1.0),(-2.2,1.0)],1.5,.2),0,-4.1,.1),r())
    for x in(-1,1): s.add(at(plate([(-1.3,-1.6),(1.3,-1.6),(1.0,1.3),(-1.0,1.3)],.9,.3),x*2.9,-1.5,.2,rz=x*12),r());s.add(at(ball(.65),x*3.4,-3.5,.7),Mat('Z'));s.add(at(box(1.0,.7,1.0,.3),x*1.3,-5.8,.3),Mat('D'))
    s.add(at(ell(2.4,2.0,1.7),0,1.4,.3),Mat('Z'));s.add(cut(at(ell(3.0,2.7,2.3),0,2.4,0),at(box(6,3,6),0,-.7,3.0)),Mat('D'))
    s.add(at(cyl(3.5,.35,.15),0,2.5,.2),Mat('D'));s.add(tube([(-3.4,5.9,1.6),(-2.5,4.4,1.8),(0,3.5,2.3),(2.5,4.4,1.8),(3.4,5.9,1.6)],.42),Mat('Y'))
    return s
@hand('P1247')
def _(c):
    c.pair(1.05,1.3,2.0,EYE).mid(.25,2.1,'E...E|.EEE.').disc(0,3.6,2.8,(2.9,'E'),(2,'R'))
    for y in(-1.3,-2.3): c.mid(y,1.5,'YYYYYYYYYYYYY')
    c.mid(-3.1,1.6,'WWWWWWWWWWWWW|WWWWYYYYYWWWW|WWWWWWWWWWWWW')
    for y in(-.9,-1.9): c.pair(2.9,y,1.2,'YYYY')
    for x in(0,): c.mid(-4.4,1.7,'E|E|E|E|E')
    c.pair(1.7,-4.4,1.6,'E|E|E|E').pair(1.75,.45,1.9,'PP').cut()

@pic('P1249',39,34)
def _():
    s=S(8);s.add(at(turned([(3.6,-3.0),(3.5,-2.4),(2.7,1.6),(2.4,2.0)],.3),0,0,0),Mat('OY',share=(.2,.8)));s.add(at(ell(5.7,.65,3.4),0,-3.4,0),Mat('W',line='E'))
    s.add(melt(.5,at(cyl(2.6,.5,.35),0,2.0,0),*[at(ell(.62,h,.62),r*math.sin(a),1.6-h*.5,r*math.cos(a)) for a,h,r in((-1.25,1.2,2.7),(-.55,1.9,2.75),(.55,1.6,2.75),(1.25,1.9,2.7))]),Mat('AO',share=(.6,.4)))
    s.add(at(ell(1.7,.75,1.4),0,2.9,0),Mat('W'));s.add(at(ball(1.05),0,4.1,0),Mat('R'));s.add(tube([(0,5.0,0),(.5,5.9,0),(1.2,6.3,0)],.2),Mat('M'))
    return s
@hand('P1249')
def _(c): c.pair(1.15,-.55,3.0,EYE).mid(-1.75,3.4,'E...E|.EEE.').pair(2.2,-1.6,2.8,'PPP|PPP').st(-.4,4.5,.9,'W').cut()

@pic('P1250',30,38)
def _():
    s=S(6);s.add(at(plate([(-2.7,-1.6),(2.7,-1.6),(2.0,1.4),(-2.0,1.4)],1.8,.4),0,-5.0,0),Mat('MT',share=(.25,.75)))
    s.add(at(turned([(1.7,-3.4),(1.9,-2.6),(2.7,2.6)],.1),0,0,0),Mat('P'));s.add(at(cyl(2.85,.55,.2),0,3.3,0),Mat('MT',share=(.25,.75)));s.add(at(cyl(1.0,.45,.15),0,4.3,0),Mat('MT',share=(.25,.75)))
    s.add(tube([(2.4,2.0,0),(4.0,1.8,0),(3.9,-1.2,0),(2.1,-1.8,0)],.42),Mat('MT',share=(.25,.75)))
    return s
@hand('P1250')
def _(c):
    n=c.col(0,0,2);y0=round(c.p(0,2.5,2.6)[1]);y1=round(c.p(0,1.5,2.6)[1])
    for y in range(y0-1,y1+1):
        for x in range(n-15,n+12):
            if 0<=x<len(c.g[0]) and c.g[y][x]=='P': c.g[y][x]='S'
    c.st(-1.5,-.4,2.4,'RRR|RRR|.R.').st(1.2,.4,2.4,'RRR|RRR|.R.').st(.5,-1.7,2.2,'BB|BB').st(-.6,.7,2.6,'BB|BB').st(-1.9,1.0,2.2,'W|W|W|W').pair(1.2,-4.9,2.0,'YYY|YYY').mid(-4.9,2.0,'RRR|RRR').mid(-6.2,2.0,'EEEEEEEEE').cut()

@pic('P1251',39,40)
def _():
    s=S(5);b=lambda sh=(.3,.7):Mat('A')
    s.add(at(turned([(2.6,-5.4),(2.2,-4.4),(2.1,-1.0),(2.4,2.0),(2.2,3.2)],.3),0,0,0),b())
    for x in(-1,1): s.add(at(ell(1.4,.6,1.4),x*1.7,-5.3,.7),b());s.add(tube([(x*2.0,-.6,0),(x*3.8,-1.4,.3),(x*4.6,-.2,.5)],.6,.45),b());s.add(tube([(x*1.6,3.0,0),(x*2.6,4.6,0),(x*2.2,6.2,0)],.45,.3),b());s.add(cap((x*2.6,4.6,0),(x*4.0,5.4,0),.35,.25),b());s.add(at(ell(.9,.5,.4),x*4.6,5.9,0,rz=x*30),Mat('G'));s.add(at(ell(.8,.5,.4),x*5.0,.4,.6,rz=x*50),Mat('G'))
    s.add(melt(.5,*[at(ball(1.15),x,3.7-abs(x)*.25,.5) for x in(-2.2,-1.1,0,1.1,2.2)]),Mat('MG',share=(.3,.7)));s.add(at(plate([(-2.4,1.3),(2.4,1.3),(1.6,-1.4),(0,-3.2),(-1.6,-1.4)],.7,.5),0,-.9,1.8),Mat('MG',share=(.25,.75)))
    s.add(at(ell(.65,.55,.7),0,1.0,2.7),Mat('O'))
    return s
@hand('P1251')
def _(c): c.pair(1.15,1.7,2.3,'.WWW.|WWJJW|WWJJW|WWJJW|.WWW.',flip=True).mid(-.35,2.9,'EEEEE|.EEE.').pair(1.6,.4,2.3,'PP').mid(-4.6,2.6,'E...E|E...E').pair(1.2,-3.6,2.5,'E|E|E').mid(4.7,1.3,'.RRR.|RWRWR|RRRRR').cut()

@pic('P1259',37,32)
def _():
    s=S(10);v=lambda sh=(.25,.75):Mat('MT',share=sh)
    s.add(at(box(4.6,2.6,.9,.7),0,1.2,-1.4),v((.12,.88)));s.add(at(box(4.4,.95,1.7,.3),0,-2.0,.3),v());
    for x in(-1,1): s.add(at(box(2.15,.65,1.7,.35),x*2.15,-.5,.4),Mat('MT',share=(.15,.85)));s.add(at(cyl(1.15,1.9,.4,'z'),x*5.2,.3,.2),v());s.add(at(box(1.0,1.6,1.8,.2),x*5.2,-1.5,.2),v());s.add(at(cone(.3,.45,.55),x*4.8,-3.6,1.2),Mat('A'))
    s.add(at(box(1.45,1.35,.6,.6),-2.6,1.4,.7,rz=6),Mat('OY',share=(.2,.8)));s.add(at(box(1.45,1.35,.6,.6),2.6,1.4,.7,rz=-6),Mat('RP',share=(.25,.75)))
    return s
@hand('P1259')
def _(c): c.st(-2.6,1.4,1.1,'.R.R.|RRRRR|.RRR.|..R..').st(2.6,1.4,1.1,'..W..|.WWW.|WWWWW|.WWW.|..W..').mid(-.6,2.2,'E|E|E|E|E|E').rect(0,-1.55,2.1,25,1,'E').cut()

@pic('P1264',40,38)
def _():
    s=S(6);s.add(at(turned([(3.4,-5.0),(2.7,-3.8),(2.5,-1.4),(2.8,1.0),(2.2,2.0)],.3),0,0,0),Mat('AZ',share=(.35,.65)))
    for a,b,cx in((-1,4.0,0),(1,4.0,0)): s.add(tube([(a*1.4,1.0,0),(a*2.6,2.6,0),(a*4.4,3.4,0)],.8,.45),Mat('AZ',share=(.35,.65)))
    s.add(cap((0,1.6,0),(0,3.8,0),.8,.5),Mat('AZ',share=(.35,.65)))
    for x,y,r in((-4.5,4.4,1.75),(4.5,4.4,1.75),(0,5.2,2.2),(-2.4,4.9,1.6),(2.4,4.9,1.6)): s.add(at(ell(r,r*.68,r*.9),x,y,.3),Mat('MG',share=(.3,.7)))
    s.add(at(ell(6.0,.7,2.6),0,-5.2,0),Mat('OY',share=(.2,.8)))
    return s
@hand('P1264')
def _(c):
    c.mid(-1.0,2.8,'..EEE..|.EJJJE.|EJJJJJE|EJJJJJE|EJJJJJE|.EJJJE.|..EEE..').pair(1.5,-3.6,2.6,'E|E|E|E').pair(.6,-4.2,2.8,'E|E|E').mid(1.0,2.6,'A.A|A.A|A.A')
    for x,y in((-4.5,4.5),(4.5,4.5),(0,5.6)): c.st(x,y,1.8,'RR|RR').st(x+1.0,y-.45,1.8,'RR|RR')
    c.pair(1.7,.5,2.5,'A|A|A').cut()

@pic('P1265',40,39)
def _():
    s=S(0);s.add(at(cyl(4.6,.5,.2,'z'),0,.6,0),Mat('A'))
    for x in(-1,1): s.add(cap((x*2.4,-3.2,-.3),(x*3.4,-5.6,-.3),.5),Mat('A'))
    return s
@hand('P1265')
def _(c):
    k=c.l['k'];c.disc(0,.6,.6,*[(4.75*k-i*3,'E' if i==0 else 'RWRWR'[i-1]) for i in range(5)]);c.disc(0,.6,.6,(3.2,'R'),(1.5,'Y'))
    d='YY......|YYYY....|.YYYY...|.YYEEE..|...EXXE.|....EXXE|.....EXE|......E.'
    def dart(x,y,a,b):
        X,Y=c.col(x,y,.6),math.floor(c.p(x,y,.6)[1])
        g=['EEE.......','EaaE......','EaaaE.....','.EaaaEE...','..EabbE...','...EbbbE..','....EbbbE.','.....EbbE.','......EEE.','.........E'];c.dab(X-9,Y-9,[q.replace('a',a).replace('b',b) for q in g])
    dart(0,.6,'B','Y');dart(-.4,-2.2,'G','Y');dart(2.9,.2,'B','Y');c.cut()

@pic('P1269',36,38)
def _():
    s=S(5);w=lambda sh=(.25,.75):Mat('HW',share=sh)
    s.add(melt(1.0,at(ell(4.2,3.4,3.0),0,-1.6,0),at(cone(1.6,.55,1.8,.2),0,2.8,0)),w());s.add(cap((0,4.2,0),(.5,6.2,0),.62,.5),Mat('G'))
    for x in(-1,1): s.add(tube([(x*.6,1.4,2.0),(x*2.9,-.6,2.2),(x*2.4,-3.8,2.0)],.12),Mat('H',noline=True))
    for x in(-1.2,0,1.2): s.add(cap((x*.8,-4.8,.6),(x*1.4,-5.8,.6),.22),Mat('A'))
    for x in(-1,1): s.add(at(ell(1.1,.5,.5),x*1.2,3.9,.6,rz=x*34),Mat('G'))
    return s
@hand('P1269')
def _(c): c.pair(1.45,-1.3,3.1,BIG).mid(-2.5,3.2,'E...E|EEEEE|.EPE.').pair(2.6,-2.3,2.6,'PPP|PPP').cut()

@pic('P1270',32,38)
def _():
    s=S(5);s.add(at(box(3.2,.5,1.8,.1),0,-6.2,0),Mat('X'));s.add(at(box(2.5,4.3,1.4,.4),0,-1.7,0),Mat('R'));s.add(at(box(2.7,.9,1.5,.35),0,3.4,0),Mat('W'));s.add(at(cyl(1.5,.5,.2,'z'),0,5.3,0),Mat('Y'))
    s.add(tube([(2.4,-3.2,.2),(4.2,-4.4,.2),(4.7,-1.0,.2),(4.3,1.6,.2)],.32),Mat('D'));s.add(at(box(.55,1.0,.5,.2),4.0,2.3,.2),Mat('Y'))
    return s
@hand('P1270')
def _(c): c.mid(5.3,.6,'..R..|.RRR.|.RRR.|RRRRR|RRRRR|.RRR.').rect(0,.9,1.5,11,6,'S','E').mid(1.2,1.6,'BBBBBBB|.......|BBBBBBB|.......|.......').rect(0,-1.6,1.5,11,1,'W').rect(0,-3.6,1.5,11,5,'W','E').mid(-3.5,1.6,'..G..|.GGG.|GGGGG|.GGG.|..E..').mid(3.4,1.6,'RRRRRRRRR|RRRRRRRRR').cut()

if __name__=='__main__': main()
