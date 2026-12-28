from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)

@pic('P1227',38,30)
def _():
    s=S(8);s.add(at(box(5.5,.5,1.5,.2),0,-2.0,0),Mat('X'))
    s.add(at(box(3.4,1.7,1.6,.2),2.0,-.1,0),Mat('RP',share=(.75,.25)));s.add(at(box(1.9,2.1,1.6,.4),-3.5,.3,0),Mat('RP',share=(.75,.25)))
    s.add(at(box(4.3,.5,.4,.1),1.0,2.7,.6),Mat('Y'));s.add(at(box(.6,.45,.6,.2),-3.9,2.8,.4),Mat('B'))
    for x in(-3.3,2.9): s.add(at(cyl(1.1,.5,.1,'z'),x,-2.2,1.3),Mat('J',line='J'))
    return s
@hand('P1227')
def _(c):
    y=c.p(0,2.7,1)[1];a=c.col(1.0,2.7,1)
    c.dab(a-16,round(y)-2,['Y'*33,('YEE'*11),'Y'*33])
    c.rect(-3.7,1.1,1.7,8,5,'S','E').rect(-4.4,1.4,1.7,2,2,'W').rect(-3.4,-.75,1.7,13,2,'W').rect(2.0,-.75,1.7,24,2,'W')
    for x in(.0,2.0,4.0): c.rect(x,.75,1.7,5,3,'X','E')
    for x in(-3.3,2.9): c.disc(x,-2.3,1.9,(5.3,'E'),(4.4,'J'),(2.3,'X'),(1,'W'))
    c.rect(-5.35,-.2,1.6,1,3,'Y').cut()

@pic('P1229',37,36)
def _():
    s=S(10);b=lambda sh=(.12,.88):Mat('AZ',share=sh)
    s.add(at(ell(5.8,.7,3.2),0,-5.0,0),Mat('S',line='B'))
    s.add(at(ell(3.7,2.9,2.6),0,-2.0,-.5),b((.14,.86)));s.add(at(ell(2.8,2.35,2.0),0,1.9,.5),b((.2,.8)))
    for x in(-1,1): s.add(at(ell(1.35,1.05,.9),x*1.1,.9,2.2),Mat('C'));s.add(at(ell(1.9,.6,1.2),x*3.6,-4.0,1.2,rz=-x*14),b((.4,.6)));s.add(cap((x*1.15,.0,2.6),(x*1.05,-2.3,2.9),.5,.3),Mat('W'))
    s.add(at(ell(.7,.5,.45),0,1.8,2.7),Mat('J'))
    return s
@hand('P1229')
def _(c): c.pair(1.5,2.7,2.2,BIG).pair(1.25,.9,3.1,'A.A|...|A.A').pair(2.45,1.5,1.9,'PP|PP').cut()

@pic('P1231',37,40)
def _():
    s=S(12);g=lambda sh=(.18,.34,.48):Mat('AOY',share=sh)
    s.add(turned([(1.0,-3.0),(.6,-2.7),(.55,-1.9),(1.7,-1.2),(2.7,.4),(3.0,2.4),(3.15,4.2)],.1),g());s.add(at(cyl(3.3,.3,.15),0,4.2,0),Mat('Y'));s.add(at(cyl(2.75,.1),0,4.45,0),Mat('A'))
    s.add(at(cyl(2.0,.4,.1),0,-3.4,0),g());s.add(at(box(2.6,.95,2.0,.15),0,-4.7,0),Mat('NB',share=(.25,.75)))
    for x in(-1,1): s.add(tube([(x*2.9,3.3,0),(x*4.7,3.4,0),(x*4.7,1.2,0),(x*2.5,.1,0)],.46),g((.2,.4,.4)))
    return s
@hand('P1231')
def _(c): c.mid(1.9,2.9,'.....R.....|....RRR....|....RRR....|RRRRRRRRRRR|.RRRRRRRRR.|..RRRRRRR..|..RRRRRRR..|.RRRR.RRRR.|.RR.....RR.').rect(0,-4.7,2.0,11,3,'Y','E').st(-2.3,3.0,2.0,'CC|CC|CC|CC').cut()

@pic('P1239',38,39)
def _():
    s=S(4)
    for k,(x,rz,a,b,c_) in enumerate(((2.6,-28,'RP','Y','W'),(-2.6,28,'B','Y','W'))):
        L=local(x,2.2,0,rz=rz);f=lambda Q,L=L:np.where(np.abs(L(Q)[:,1]-.1)<.45,0,np.where((np.abs(L(Q)[:,1]-1.35)<.3)|(np.abs(L(Q)[:,1]+1.15)<.3),1,-1))
        s.add(at(ell(2.1,2.6,2.05),x,2.2,0,rz=rz),Mat(a,share=(.4,.6) if len(a)>1 else None,pattern=f,subs=[Mat(b),Mat(c_)]))
        d=np.array([math.sin(math.radians(rz)),-math.cos(math.radians(rz)),0]);p0=np.array([x,2.2,-.2*k])+d*2.3;p1=np.array([x,2.2,-.2*k])+d*8.0;s.add(cap(p0,p1,.55,.62),Mat('A'));s.add(at(ball(.85),*p1),Mat('Y'))
    return s
@hand('P1239')
def _(c): c.mid(-2.3,1.6,'.EEEE.....EEEE.|EGGGGE.E.EGGGGE|EGGGGGEGEGGGGGE|EGGGGGGGGGGGGGE|EMGGGGGGGGGGGME|EMMGGGEGEGGGMME|.EMMME.E.EMMME.|..EEEGEEEGEEE..|...EGGE.EGGE...|...EGME.EGME...|...EEE...EEE...').cut()

@pic('P1241',41,30)
def _():
    s=S(14)
    lf=at(plate([(-6.2,-.2),(-4.0,1.2),(-.5,1.7),(3.0,1.3),(6.2,0),(3.0,-1.3),(-.5,-1.7),(-4.0,-1.2)],.35,.2),0,-2.4,0,rx=-55);s.add(lf,Mat('MG',share=(.2,.8)));s.add(tube([(6.0,-2.4,0),(7.0,-2.7,0),(7.7,-3.4,0)],.34),Mat('M'))
    for i,(x,y) in enumerate(((4.4,-.6),(3.0,-.3),(1.5,-.1),(0,-.1))): s.add(at(ball(1.25),x,y,.2+.1*i),Mat('GL' if i%2 else 'Y',share=(.3,.7) if i%2 else None))
    s.add(at(ball(2.25),-2.6,1.1,.8),Mat('GL',share=(.3,.7)))
    for x in(-1,1): s.add(tube([(-2.6+x*.8,3.0,.8),(-2.6+x*1.1,3.9,.8),(-2.6+x*1.4,4.4,.8)],.2),Mat('E',small=True));s.add(at(ball(.6),-2.6+x*1.5,4.6,.8),Mat('R'))
    return s
@hand('P1241')
def _(c):
    c.pair(1.05,1.5,2.8,EYE,cx=-2.6).mid(.15,3.0,'E...E|.EEE.',cx=-2.6).pair(1.65,.5,2.4,'PP|PP',cx=-2.6)
    for i,x in enumerate((-4.4,-2.6,-.8,1.0,2.8,4.4)): c.st(x,-3.1,1.0,'L..|.L.|..L')
    c.cut()

@pic('P1244',38,39)
def _():
    s=S(8);f=lambda sh=(.3,.7):Mat('OY',share=sh)
    s.add(at(ell(2.7,2.7,2.0),0,-2.6,0),f());s.add(at(ell(1.5,2.0,.9),0,-2.4,1.4),Mat('C'))
    s.add(at(ell(3.0,2.5,2.1),0,2.0,.4),f((.2,.8)))
    for x in(-1,1):
        s.add(at(ell(1.0,1.0,.5),x*2.3,4.2,0),f());s.add(at(ell(.55,.55,.3),x*2.3,4.2,.35),Mat('P'));s.add(at(ell(1.05,.85,.8),x*.85,.85,2.1),Mat('C'))
        s.add(at(cyl(.8,1.2,.3),x*1.15,-3.5,1.5),f());s.add(at(ell(1.0,.55,.9),x*1.2,-4.8,1.8),Mat('C'));s.add(at(ell(1.1,1.2,1.4),x*2.4,-3.9,.2),f())
    s.add(tube([(2.6,-4.0,-1),(4.4,-4.0,-1),(4.9,-2.2,-1),(4.5,-.8,-1)],.6,.7),f())
    return s
@hand('P1244')
def _(c):
    c.pair(1.4,2.5,2.4,BIG).mid(1.55,2.9,'EEE|.E.').pair(.95,-.55,2.9,'EWWE|EWWE|EWWE|EWWE|EWWE|.EE.').pair(2.2,1.2,2.0,'PP|PP').mid(4.2,1.2,'.A.A.A.|.A.A.A.|...A...').pair(2.75,2.4,1.2,'AAA|...|AAA')
    c.pair(2.5,-2.2,1.0,'AA.|AAA').pair(1.15,-3.0,2.4,'AAA').st(4.75,-1.5,-.4,'AAAA').st(4.75,-2.8,-.4,'AAAA').cut()

@pic('P1248',38,32)
def _():
    s=S(8);y=lambda sh=(.3,.7):Mat('OY',share=sh)
    s.add(at(plate([(-6.0,1.2),(-3.4,2.3),(.5,2.0),(5.2,2.0),(5.4,.2),(4.6,-1.2),(-3.0,-1.2),(-5.0,-.2)],1.5,.4),0,-1.2,0),y());s.add(at(plate([(-3.6,.0),(-1.6,2.3),(.4,2.1),(1.0,.0)],1.0,.35),0,.9,0),y())
    s.add(at(box(2.5,.6,.9,.4),2.6,1.4,0),Mat('X'));s.add(cap((-1.0,3.0,.6),(.6,4.0,.8),.42),Mat('X'));s.add(at(box(.9,.42,.6,.3),.9,4.2,.8),Mat('R'))
    s.add(at(ell(7.0,.95,2.6),0,-3.1,.6),Mat('NB',share=(.3,.7),line='N'))
    for x,yy,r in((-6.0,-2.3,1.0),(-4.6,-2.7,.85),(6.0,-1.7,1.25),(6.9,-.5,.75),(4.8,-2.6,.9)): s.add(at(ball(r),x,yy,1.4),Mat('SW',share=(.35,.65),line='N'))
    return s
@hand('P1248')
def _(c): c.rect(.6,-.9,1.6,30,2,'R').rect(-1.8,2.1,1.2,4,2,'S').st(-3.6,.6,1.6,'WWW').cut()

@pic('P1254',40,38)
def _():
    s=S(6);g=lambda:Mat('MG',share=(.25,.75))
    s.add(at(box(2.9,1.35,1.1,.4),-2.6,.1,0),g());s.add(at(box(2.6,.7,1.2,.2),2.0,-.8,0),g());s.add(at(box(2.1,2.1,1.2,.2),2.0,1.9,0),g());s.add(at(box(2.6,.4,1.5,.25),2.0,4.2,0),g())
    s.add(cap((-3.4,1.3,.3),(-3.4,3.2,.3),.36),Mat('X'));s.add(at(cyl(.6,.3,.1),-3.4,3.4,.3),Mat('R'))
    s.add(at(cyl(2.55,.5,.1,'z'),2.7,-2.0,1.2),Mat('J',line='J'));s.add(at(cyl(1.6,.5,.1,'z'),-3.6,-2.95,1.2),Mat('J',line='J'))
    return s
@hand('P1254')
def _(c):
    c.rect(1.9,2.1,1.3,10,9,'S','E').st(.9,2.9,1.3,'WWW|WW.|W..').rect(-2.8,.2,1.2,14,2,'Y')
    for i in range(3): c.rect(-5.0+i*.55,-.6,1.2,1,3,'E')
    k=c.l['k'];c.disc(2.7,-2.0,1.8,(2.6*k,'J'),(1.75*k,'E'),(1.5*k,'Y'),(.5*k,'R')).disc(-3.6,-2.95,1.8,(1.65*k,'J'),(1.0*k,'E'),(.8*k,'Y'),(1,'R')).st(-5.3,.9,1.0,'WW|WW').cut()

@pic('P1256',38,39)
def _():
    s=S(10);w=lambda sh=(.2,.8):Mat('HW',share=sh,line='N')
    s.add(at(ell(3.9,3.3,2.8),0,-.8,0),w());s.add(at(cyl(1.5,.6,.3,'z'),0,-1.2,2.9),Mat('B',line='N'))
    for x in(-1,1): s.add(at(cone(.95,.1,1.0,.1),x*2.4,2.4,.4,rz=-x*28),Mat('B',line='N'));s.add(at(cyl(.95,.95,.25),x*2.0,-4.1,.6),w((.4,.6)))
    s.add(at(cyl(1.75,.3,.1,'z'),0,3.7,0),Mat('OY',share=(.3,.7)))
    return s
@hand('P1256')
def _(c):
    c.pair(1.75,.6,2.6,BIG).pair(.55,-1.2,3.6,'NN|NN|NN').pair(2.7,-.7,2.0,'PP|PP').mid(3.8,.4,'..O..|OOOOO|.OOO.|.O.O.').mid(2.2,1.6,'NNNNNNNNNNN')
    c.pair(2.0,-4.2,1.6,'NNNNNNN').cut()

@pic('P1261',38,38)
def _():
    s=S(4);v=lambda sh=(.35,.65):Mat('VH',share=sh)
    s.add(tube([(-4.0,-1.0,0),(-4.0,1.4,0),(-2.4,3.4,0),(0,4.1,0),(2.4,3.4,0),(4.0,1.4,0),(4.0,-1.0,0)],.8,n=40),v())
    for x in(-1,1):
        s.add(at(ell(1.5,2.2,1.6),x*4.0,-2.4,0),v());s.add(at(ell(.85,1.8,1.2),x*2.55,-2.4,0),Mat('D'))
        s.add(at(plate([(-1.4,-.6),(1.4,-.6),(x*.2,2.2)],.45,.2),x*2.5,4.2,0,rz=-x*26),v());s.add(at(plate([(-.75,-.3),(.75,-.3),(x*.1,1.25)],.2,.08),x*2.5,4.2,.42,rz=-x*26),Mat('P'))
    return s
@hand('P1261')
def _(c): c.pair(4.2,-2.3,1.5,'.R.R.|RRRRR|RRRRR|.RRR.|..R..').pair(1.7,3.8,.8,'WWW').cut()

@pic('P1262',37,30)
def _():
    s=S(58)
    s.add(cut(cone(4.4,4.9,.75,.2),at(cyl(4.3,.7,.1),0,.5,0)),Mat('X'));s.add(at(cyl(4.4,.25,.05),0,-.35,0),Mat('D'));s.add(at(box(2.0,.4,.75,.35),7.0,.3,0),Mat('A'));s.add(at(box(.5,.35,.5,.1),5.0,.3,0),Mat('R'))
    s.add(melt(.5,at(ell(2.0,.3,1.9),-1.6,.15,0),at(ell(2.0,.3,1.9),1.6,.15,0),at(ell(1.6,.3,1.2),0,.15,.6),at(ell(1.0,.3,.8),-2.2,.15,-1.5),at(ell(1.0,.3,.8),2.2,.15,1.5)),Mat('W'))
    for x in(-1.6,1.6): s.add(at(ell(1.15,.7,1.15),x,.4,0),Mat('OY',share=(.3,.7)))
    for x,z in((-.3,-2.9),(-3.0,2.3),(2.4,-2.4)): s.add(at(ell(.8,.4,.8),x,.2,z),Mat('R'))
    return s
@hand('P1262')
def _(c): c.pair(1.85,.9,-.4,'WW|W.').st(0,.4,3.1,'G.GG|GGG.').st(3.4,.4,.6,'GG|.G').st(-3.5,.4,-.8,'GG|G.').cut()

@pic('P1263',40,38)
def _():
    s=S(8);N=lambda sh=(.3,.7):Mat('NB',share=sh,line='N')
    s.add(tube([(3.6,-3.4,0),(3.4,-1.6,0),(2.2,.6,0),(-.2,1.6,.1),(-2.2,1.3,.2)],.8,2.15,n=30),N())
    s.add(tube([(2.0,-1.9,.9),(1.2,-.5,1.0),(-.3,.2,1.1),(-2.2,-.1,1.3)],.55,1.25,n=20),Mat('W',line='N'))
    s.add(at(ell(2.2,2.05,1.9),-2.4,1.3,.3),N((.15,.85)));s.add(at(ell(1.8,.85,1.5),-2.7,-.1,.9),Mat('W',line='N'));s.add(at(ell(1.35,.62,.75),-4.7,.7,.5,rz=10),N((.2,.8)))
    s.add(at(ell(.95,1.7,.4),1.0,3.3,-.2,rz=-40),N());s.add(at(ell(.8,1.7,.45),-.6,-1.5,1.9,rz=-28),N())
    for x,a in((4.6,-55),(2.4,48)): s.add(at(ell(.95,1.7,.45),x,-4.6,0,rz=-a+180),N())
    s.add(at(ball(1.9),-4.3,4.7,.3),Mat('W',line='N',pattern=lambda Q:np.array([(0,-1,1)[int(k)%3] for k in np.floor((np.arctan2(Q[:,1]-4.7,Q[:,0]+4.3)+math.pi+.4)/(math.pi/3))]),subs=[Mat('R',line='N'),Mat('Y',line='N')]))
    return s
@hand('P1263')
def _(c): c.st(-2.7,1.6,2.0,BIG).st(-1.4,.7,2.0,'PP|PP').st(-.2,2.9,1.2,'SSSS|.SS.').disc(-4.3,4.7,1.9,(1.2,'N')).cut()

@pic('P1266',37,36)
def _():
    s=S(12);r=lambda sh=(.25,.75):Mat('RP',share=sh)
    s.add(cap((-2.9,-1.0,-.4),(-2.9,2.2,-.4),.46),Mat('Y'));s.add(at(box(1.7,.75,.7,.2),-2.9,2.7,-.4),Mat('XW',share=(.35,.65)))
    s.add(cap((0,-1.0,-.4),(0,.8,-.4),.36),Mat('X'));s.add(at(cyl(.75,1.3,.3),0,2.2,-.4),Mat('B'))
    s.add(cap((2.9,-1.0,-.4),(2.9,2.0,-.4),.5),Mat('X'));s.add(cut(at(cyl(1.3,.35,.1,'z'),2.9,2.9,-.4),at(box(.5,1.0,1),2.9,3.7,-.4)),Mat('XW',share=(.35,.65)))
    s.add(at(box(4.6,1.75,1.6,.3),0,-2.4,.4),r());s.add(at(box(4.8,.4,1.8,.15),0,-.7,.4),Mat('R'))
    return s
@hand('P1266')
def _(c): c.rect(0,-1.5,2.2,7,5,'Y','E').mid(-1.6,2.2,'.E.|EEE|.E.|.E.').pair(3.2,-2.6,2.2,'YYY|YYY').rect(-3.9,-1.6,2.0,3,1,'W').st(-3.5,2.9,.4,'WWW').cut()

@pic('P1268',38,40)
def _():
    s=S(8);b=lambda sh=(.25,.75):Mat('AO',share=sh)
    s.add(tube([(1.6,-4.0,-1.6),(3.6,-4.6,-2),(5.2,-3.6,-2),(5.6,-1.6,-2)],1.1,.6),b())
    s.add(melt(1.0,at(ell(2.9,2.9,2.0),0,-2.3,0),at(ell(1.7,2.0,1.3),0,.6,0)),b());s.add(at(ell(2.6,1.9,1.6),0,3.2,.5),b((.2,.8)));s.add(at(ell(1.35,.95,.9),0,2.4,1.7),Mat('C'))
    for x in(-1,1):
        s.add(at(ell(.85,1.6,.4),x*1.5,5.4,0,rz=-x*20),b());s.add(at(ell(.45,1.05,.2),x*1.5,5.4,.4,rz=-x*20),Mat('P'))
        s.add(at(ell(1.15,.6,1.6),x*2.0,-5.0,1.2),b());s.add(tube([(x*1.6,1.0,.4),(x*2.8,.3,.9),(x*2.4,-.7,1.6)],.55),b())
        s.add(at(ell(.5,.75,.25),x*1.0,.15,1.9,rz=-x*20),Mat('Z'))
    s.add(at(ell(1.5,1.25,.9),0,-1.1,1.9),Mat('Z'));s.add(at(ell(2.15,1.6,1.1),0,-3.4,1.7),Mat('C'))
    return s
@hand('P1268')
def _(c): c.pair(1.4,3.6,1.9,EYE).mid(2.75,2.6,'JJJ|.J.').mid(2.0,2.6,'E.E|.E.').pair(2.0,2.7,1.5,'PP').pair(.65,-.85,2.8,'JJ|JW|JJ').mid(-1.45,2.8,'EEE').mid(-2.35,2.9,'EEEEEEEEEEE').cut()

@pic('P1271',38,40)
def _():
    s=S(8);n=lambda sh=(.3,.7):Mat('NB',share=sh)
    s.add(at(cone(3.3,1.5,2.6,.3),0,-3.1,0),n());s.add(at(ball(1.9),0,.8,.3),Mat('Z'));s.add(at(cone(2.1,.15,2.1,.1),0,3.9,0),n());s.add(at(cyl(3.1,.3,.12),0,1.95,.2),n())
    s.add(melt(.5,at(ell(1.8,1.2,.9),0,-.4,1.4),at(ell(1.2,2.1,.7),0,-1.8,1.7)),Mat('W'))
    for x in(-1,1): s.add(at(ell(.95,.42,.4),x*.75,.2,2.2,rz=-x*16),Mat('W'));s.add(tube([(x*1.6,-.9,.3),(x*3.0,-1.7,.8),(x*3.3,-1.5,1.4)],.75),n());s.add(at(ball(.6),x*3.4,-1.2,1.7),Mat('Z'))
    s.add(at(ball(.5),0,.65,2.2),Mat('P'));s.add(cap((3.6,-5.4,1.6),(3.6,3.0,1.6),.34),Mat('A'));s.add(at(ball(1.15),3.6,3.9,1.6),Mat('P'))
    s.add(at(cyl(3.35,.35,.1),0,-5.5,0),Mat('Y'))
    return s
@hand('P1271')
def _(c): c.pair(.95,1.15,2.0,'JJJ|JWJ|JJJ').mid(2.45,2.0,'Y'*15+'|'+'Y'*15).mid(3.9,1.2,'..Y..|YYYYY|.YYY.|.Y.Y.').pair(2.1,-3.9,2.2,'..Y..|YYYYY|.YYY.|.Y.Y.').st(3.3,4.3,2.5,'WW|W.').cut()

@pic('P1274',38,39)
def _():
    s=S(8);w=lambda sh=(.2,.8):Mat('HW',share=sh)
    s.add(tube([(2.2,-4.2,-1),(4.2,-4.2,-1),(4.7,-2.4,-1)],.36),w());s.add(at(ell(.75,1.0,.5),4.8,-1.4,-1),Mat('A'))
    s.add(at(ell(2.8,2.6,2.0),0,-2.6,0),w());s.add(at(ell(2.9,2.4,1.9),0,1.8,.4),w());s.add(at(ell(2.1,1.15,1.0),0,.6,1.7),Mat('PK',share=(.25,.75)))
    for x in(-1,1):
        s.add(at(ell(1.35,.75,.4),x*3.5,2.6,0,rz=x*16),Mat('A'));s.add(at(cone(.55,.15,.7,.1),x*1.6,4.4,.1,rz=-x*18),Mat('Y'))
        s.add(at(cyl(.85,1.2,.3),x*1.2,-3.6,1.5),w());s.add(at(ell(1.0,.6,.95),x*1.2,-4.9,1.7),Mat('E'));s.add(at(ell(1.1,1.0,1.3),x*2.5,-4.2,.2),w())
    return s
@hand('P1274')
def _(c):
    c.pair(2.05,2.6,1.6,'.AAAA|AAAAA|AAAAA|AAAAA|AAAA.|.AA..',flip=True).pair(1.35,2.3,2.1,BIG).pair(.75,.75,2.7,'EE|EE|EE').mid(-.05,2.7,'E.....E|.EEEEE.').pair(2.55,1.3,1.8,'PP')
    c.st(-1.9,-1.9,1.4,'.AAA.|AAAAA|AAAAA|.AAA.').st(1.7,-1.6,1.5,'AAA|AAA|.A.').mid(4.0,1.0,'.AAA.|AAAAA|.AAA.|..A..').cut()

@pic('P1279',36,38)
def _():
    s=S(12)
    s.add(at(box(2.9,2.0,2.2,.2),0,-2.6,0),Mat('AZ',share=(.25,.75)));s.add(at(box(3.6,.45,2.6,.15),0,-4.8,0),Mat('A'));s.add(at(box(3.4,.4,2.5,.15),0,-.5,0),Mat('A'))
    s.add(cut(at(ball(2.5),0,-.2,0),at(box(4,3,4),0,-3.2,0)),Mat('OY',share=(.3,.7)));s.add(at(cyl(.65,.6,.1),0,2.6,0),Mat('X'))
    s.add(at(box(2.1,.36,.4,.15),1.5,3.4,0),Mat('X'));s.add(at(cyl(.75,1.0,.3),3.3,4.7,0),Mat('R'))
    return s
@hand('P1279')
def _(c): c.rect(0,-2.8,2.3,15,7,'R','E').mid(-2.8,2.4,'.YYY.|YYYYY|YYYYY|.YYY.',dy=0).st(-1.2,1.5,1.8,'.WWW|WWW.|WW..').st(3.1,5.0,.7,'P|P|P').cut()

if __name__=='__main__': main()
