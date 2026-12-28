from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)

@pic('P1232',38,40)
def _():
    s=S(6);g=lambda sh=(.3,.7):Mat('MG',share=sh)
    s.add(at(ell(4.6,1.3,2.6),0,-4.3,0),Mat('A'))
    s.add(cap((0,-3.4,0),(0,1.0,0),.62),g())
    for x in(-1,1): s.add(at(ell(2.2,.75,.8),x*2.4,-1.7,.5,rz=x*28),g());s.add(tube([(x*.2,-1.0,-.4),(x*2.6,.2,-.4),(x*4.0,1.4,-.4)],.4),g())
    s.add(both(at(ell(3.6,3.2,2.4),0,3.4,0),at(box(9,9,9),0,0,0)),g((.2,.8)))
    for x in(-1,1): s.add(at(ell(1.15,1.0,.8),x*4.2,2.0,-.2),g())
    return s
@hand('P1232')
def _(c):
    c.pair(1.35,4.9,2.0,BIG);n=c.col(0,2.4,2.4);y=round(c.p(0,3.1,2.3)[1]);w=8
    m=['E'*17,'EWWRWWRWWRWWRWWRE'[:17],'ERRRRRRRRRRRRRRRE','.ERRRPPPPPPPRRRE.','..EWRPPPPPPPRWE..','...EEEEEEEEEEE...'];m[1]='EWWRWWRRRRRWWRWWE';c.dab(n-w,y,m)
    c.pair(4.2,2.0,.8,'RRRR|RRRR').cut()

@pic('P1291',36,38)
def _():
    s=S(5);p=lambda sh=(.25,.75):Mat('PK',share=sh)
    s.add(at(cyl(1.25,4.2,.3,'x'),0,-4.7,0),Mat('AZ',share=(.65,.35)));s.add(melt(.4,*[at(ell(1.3,.55,1.2),x,-3.6,.2) for x in(-1.4,0,1.4)]),Mat('MG',share=(.35,.65)))
    s.add(tube([(0,-3.4,0),(-.4,-.4,-.6),(-.2,3.0,-.6)],.34),Mat('G'))
    for x in(-1,1): s.add(at(ell(2.6,.7,.7),x*2.5,-2.6,.4,rz=x*20),Mat('MG',share=(.3,.7)))
    def fl(x,y,k):
        for a in(-128,0,128): s.add(at(ell(.95*k,1.5*k,.35),x+1.35*k*math.sin(math.radians(a)),y+1.35*k*math.cos(math.radians(a)),0,rz=-a),p())
        for q in(-1,1): s.add(at(ell(1.7*k,1.2*k,.4),x+q*1.5*k,y+.2*k,.3,rz=q*8),p())
        s.add(at(ell(.75*k,.85*k,.5),x,y-.35*k,.9),Mat('F'))
    fl(0,3.4,1.3);fl(-3.3,.1,.8) if 0 else None;fl(3.2,-.2,.72);fl(-3.2,-.2,.72);s.add(tube([(-.3,-1.6,-.5),(1.6,-.8,-.5),(3.0,-.4,-.5)],.28),Mat('G'));s.add(tube([(-.3,-1.6,-.5),(-1.8,-.8,-.5),(-3.0,-.4,-.5)],.28),Mat('G'))
    return s
@hand('P1291')
def _(c): c.mid(3.0,1.8,'Y.Y|YYY|.Y.').pair(2.6,-4.9,1.3,'EEE|...|.EEE',flip=True).mid(-5.1,1.4,'E...E').cut()

@pic('P1298',37,33)
def _():
    s=S(34);s.add(cut(at(turned([(2.4,-2.6),(3.4,-2.2),(5.0,-.2),(5.6,1.2)],.2),0,0,0),at(cyl(4.7,1.0,.1),0,1.4,0)),Mat('W'));s.add(at(cyl(4.7,.3,.05),0,.75,0),Mat('R'))
    s.add(at(ell(1.7,.7,1.4),0,1.3,.2),Mat('W'))
    for x,z in((-3.0,-1.0),(2.9,-1.2),(-2.6,1.8),(2.7,1.9)): s.add(at(box(.7,.35,.6,.1),x,1.15,z,ry=x*20),Mat('O'))
    return s
@hand('P1298')
def _(c):
    c.mid(1.5,.6,'.GG...G.|...GG..'[:0]+'GG...|.GGG.|...GG');c.st(-1.2,1.2,-2.6,'GG|.G').st(1.3,1.2,-2.8,'G.|GG').st(0,1.2,3.2,'GGG').st(-3.7,1.2,.6,'GG').st(3.7,1.2,.4,'GG')
    fl='.B.|BYB|.B.'
    for x in(-3.4,-1.7,0,1.7,3.4):
        X=c.col(x,0,5.0);Y=round(c.p(0,-.55+abs(x)*.16,4.6)[1])
        for j,q in enumerate(('B.B','.B.','B.B')):
            for i,ch in enumerate(q):
                if ch=='B' and 0<=Y+j<len(c.g) and c.g[Y+j][X-1+i]=='W': c.g[Y+j][X-1+i]='B'
    c.cut()

@pic('P1234',38,40)
def _():
    s=S(6);g=lambda sh=(.25,.75):Mat('DX',share=sh)
    s.add(tube([(2.2,-4.2,-1),(4.0,-4.4,-1),(4.6,-3.0,-1)],.34),g());s.add(at(ell(.75,1.0,.5),4.8,-2.0,-1),Mat('J'))
    s.add(at(ell(2.7,2.5,2.0),0,-3.0,0),g());s.add(at(ell(1.5,1.7,1.0),0,-3.0,1.3),Mat('W'));s.add(at(ell(2.5,2.4,1.9),0,1.0,.4),g((.2,.8)));s.add(at(ell(2.0,1.25,1.1),0,-.3,1.6),Mat('W'))
    for x in(-1,1):
        s.add(at(ell(.85,2.3,.5),x*2.0,4.6,0,rz=x*16),g((.2,.8)));s.add(at(ell(.42,1.6,.3),x*2.0,4.5,.4,rz=x*16),Mat('P'))
        s.add(at(cyl(.8,1.1,.3),x*1.4,-4.4,1.3),g());s.add(at(cyl(.88,.36,.15),x*1.4,-5.5,1.3),Mat('J'))
    s.add(melt(.4,at(ell(.8,1.1,.7),0,3.7,.6),at(ell(.7,.9,.6),0,2.9,1.6)),Mat('J'))
    return s
@hand('P1234')
def _(c): c.pair(1.4,1.35,2.1,BIG).pair(.75,.0,2.7,'EE|EE').mid(-.8,2.7,'E.....E|.EEEEE.').pair(2.05,.35,2.0,'PP').cut()

@pic('P1320',36,40)
def _():
    s=S(5);b=lambda sh=(.25,.75):Mat('NB',share=sh)
    s.add(at(ell(2.7,2.6,2.0),0,-2.4,0),b());s.add(at(ell(3.1,2.7,2.1),0,1.9,.2),b((.15,.85)));s.add(at(cone(.75,.12,1.0,.1),0,5.2,.2),Mat('Y'))
    for x in(-1,1):
        s.add(at(ell(.95,.7,.5),x*3.3,1.9,0,rz=x*20),b());s.add(tube([(x*2.2,-1.2,.2),(x*3.6,-1.6,.5),(x*4.2,-.2,.8)],.75),b());s.add(at(ell(1.2,.65,1.3),x*1.4,-5.0,.7),b())
    s.add(at(plate([(-2.75,1.0),(2.75,1.0),(2.4,-1.0),(-2.4,-1.0)],1.95,.4),0,-3.5,.2),Mat('A'))
    return s
@hand('P1320')
def _(c):
    c.disc(0,2.5,2.4,(5.4,'E'),(4.4,'W'),(2.5,'G'),(1.5,'J')).mid(2.9,2.5,'W....').mid(.35,2.6,'E.......E|EEEEEEEEE|EWWEEEWWE|.EERRREE.|...EEE...').pair(2.35,.75,2.0,'PP|PP').pair(1.3,-3.3,2.3,'YY|YY').mid(-4.2,2.3,'YYY|YYY').mid(-1.3,2.1,'E').cut()

@pic('P1317',34,40)
def _():
    s=S(5);s.add(at(turned([(2.5,-6.0),(2.6,-5.6),(2.6,1.6),(1.6,3.0),(1.2,3.4)],.25),0,0,0),Mat('RP',share=(.75,.25)));s.add(at(cyl(1.35,.45,.1),0,3.7,0),Mat('X'));s.add(at(box(1.5,.36,.6,.15),0,4.7,0),Mat('D'));s.add(at(box(1.9,.36,.6,.15),.6,5.8,0,rz=10),Mat('D'))
    s.add(tube([(-1.2,3.8,0),(-3.2,3.8,.2),(-4.2,2.0,.3),(-4.2,-2.6,.3)],.42),Mat('D'));s.add(at(cone(1.0,.5,1.0,.1),-4.2,-3.4,.3),Mat('J'))
    return s
@hand('P1317')
def _(c): c.rect(0,-1.9,2.7,11,11,'W','E').mid(-1.9,2.8,'....O....|...OO....|...OOO.O.|..OOOOOO.|.OOOYOOO.|.OOYYYOO.|.OOYYYOO.|..OYYYO..').mid(1.6,2.6,'YYYYYYYYYYY|YYYYYYYYYYY').st(-1.6,.55,2.4,'PP|PP').cut()

@pic('P1273',36,40)
def _():
    s=S(2);s.add(at(cyl(4.3,.9,.6,'z'),0,-1.9,0),Mat('NB',share=(.3,.7)));s.add(at(torus(1.0,.36),0,6.0,0),Mat('Y'))
    return s
@hand('P1273')
def _(c):
    k=c.l['k'];n=c.col(0,0,1);a=round(c.p(0,4.9,.2)[1]);b=round(c.p(0,2.6,.2)[1]);c.dab(n-1,a,['EYE']*(b-a+1)).disc(0,-1.9,1,(3.5*k,'Y'),(2.6*k,'R'),(1.9*k,'E'),(1.9*k-1,'W')).pair(.65,-1.6,1.1,'JJ|JJ|JJ').mid(-2.6,1.1,'E...E|.EEE.').st(-2.7,.6,1.0,'WW|W.').cut()

@pic('P1267',38,38)
def _():
    s=S(8);d=np.array([-.80,.60,0.]);o=np.array([.2,1.2,0.]);q=lambda t:tuple(o+d*t);rz=math.degrees(math.atan2(-d[0],d[1]))
    for x,z in((-2.8,1.0),(2.8,1.0),(0,-.6)): s.add(cap((0,-.2,0),(x,-6.0,z),.5,.42),Mat('A'));s.add(at(ball(.55),x,-6.0,z),Mat('D'))
    for a,b,r,m in((-3.8,-1.6,1.15,'OY'),(-1.8,1.4,1.6,'NB'),(1.2,4.4,2.05,'NB')): s.add(at(cyl(r,(b-a)/2,.12),*q((a+b)/2),rz=rz),Mat(m,share=(.35,.65)))
    for t,r in((-1.7,1.72),(1.3,2.15),(4.3,2.3)): s.add(at(cyl(r,.36,.1),*q(t),rz=rz),Mat('OY',share=(.35,.65)))
    s.add(at(cyl(.8,.4,.1),*q(-4.1),rz=rz),Mat('D'));s.add(at(ball(.95),0,-.6,.9),Mat('Y'));s.add(at(STAR(1.4),3.9,4.4,0),Mat('Y'))
    return s
@hand('P1267')
def _(c): c.st(-2.5,3.7,1.9,'SSSS|SSS.').st(-.3,1.8,1.6,'SS').cut()

@pic('P1260',42,38)
def _():
    s=Scene(yaw=0,pitch=8);r=lambda sh=(.45,.55):Mat('RP',share=(.72,.28))
    s.add(at(ell(3.9,3.0,2.6),0,.6,0),r());s.add(at(ell(3.2,1.3,1.6),0,-1.0,1.6),Mat('OY',share=(.4,.6)))
    s.add(at(ell(2.7,1.15,1.6),0,-2.6,1.2),Mat('R'));s.add(at(ell(3.1,.7,1.7),0,-3.7,1.2),Mat('OY',share=(.4,.6)))
    s.add(at(ell(1.05,.75,.7),0,.1,3.0),Mat('G'))
    for x in(-1,1):
        s.add(at(ball(1.2),x*1.75,1.3,2.0),Mat('W'));s.add(tube([(x*.7,2.5,2.5),(x*2.0,3.0,2.2),(x*3.3,2.5,1.4)],.6,.5),Mat('Y'))
        s.add(at(ell(1.0,1.3,.5),x*3.9,2.4,-.2,rz=-x*35),Mat('OY',share=(.4,.6)));s.add(at(ball(.75),x*4.3,.4,.6),Mat('W'));s.add(at(ball(.75),x*4.2,-1.0,.6),Mat('W'));s.add(at(ball(.75),x*3.8,-2.4,.6),Mat('W'))
    for i in range(5): s.add(at(ell(.72,1.25,.5),(i-2)*1.35,-4.9+.12*abs(i-2)**2,1.2),Mat('HW',share=(.3,.7)))
    s.add(at(ball(.95),0,3.9,.9),Mat('G'))
    return s
@hand('P1260')
def _(c): c.pair(1.65,1.25,3.2,'JJJ|JWJ|JJJ').mid(-1.9,2.9,'WW.WWW.WW|WW.WWW.WW').st(0,4.0,1.9,'WW|W.').cut()

@pic('P1284',40,38)
def _():
    s=Scene(yaw=0,pitch=8)
    for x in(-1,1):
        for i,(a,b,c_) in enumerate(((3.6,3.0,6.2),(4.3,1.1,6.4),(4.0,-.9,5.4),(2.8,-2.4,3.6))): s.add(tube([(x*1.6,-.6-.4*i,.2*i),(x*a,b,.3*i),(x*c_,(.4,-2.0,-3.9,-5.0)[i],.4*i)],.4,.34),Mat('V',line='J'))
    s.add(at(ell(2.9,2.6,2.5),0,-1.0,0),Mat('VH',share=(.45,.55),line='J'))
    s.add(at(cyl(2.35,.3,.12),0,1.6,0),Mat('RP',share=(.4,.6),line='J'));s.add(at(cone(1.65,1.4,1.0,.2),0,2.8,0),Mat('RP',share=(.4,.6),line='J'));s.add(at(cyl(1.68,.32,.1),0,2.1,0),Mat('Y',line='J',noline=True))
    return s
@hand('P1284')
def _(c): c.pair(1.15,-.5,2.6,'.WWWW.|WWWWWW|WWJJWW|WWJJWW|WWWWWW|.WWWW.').mid(-2.3,2.5,'J.....J|.JJJJJ.|..W.W..').pair(2.1,-1.8,2.0,'PP').mid(3.0,1.6,'.W.|WYW|.W.').cut()

@pic('P1297',42,38)
def _():
    s=Scene(yaw=26,pitch=10);b=lambda sh=(.35,.65):Mat('AO',share=sh)
    s.add(at(ell(3.0,1.9,1.7),1.4,-2.0,0),b());s.add(melt(.6,cap((-1.2,-1.4,0),(-2.2,1.4,.1),1.6,1.25),at(ell(1.9,1.65,1.5),-2.6,2.6,.2)),Mat('HW',share=(.25,.75)))
    s.add(melt(.4,at(ell(1.3,.75,.8),-4.6,2.4,.4,rz=-8),at(ell(.55,1.0,.5),-5.5,1.7,.4)),Mat('OY',share=(.35,.65)))
    for x,y,a in((-1.6,4.4,-20),(-.8,3.7,-48),(-.5,2.7,-70)): s.add(at(ell(.5,1.15,.45),x,y,.1,rz=a),Mat('HW',share=(.35,.65)))
    for z,k in((1.5,1.0),(-1.5,.9)):
        for i,(a,l) in enumerate(((-18,3.0),(-42,2.9),(-66,2.5),(-90,2.0))): r=math.radians(a);s.add(at(ell(.85*k,l*.62,.35),1.0-math.sin(r)*l*.75*k,.4+math.cos(r)*l*.8*k,z+.12*i,rz=a),Mat('NB',share=(.35,.65)))
    for x,z in((-1.3,1.1),(-.7,-1.1)): s.add(cap((x,-2.0,z),(x-.2,-4.3,z),.62,.5),Mat('Y'));s.add(at(ell(1.0,.45,.8),x-.5,-4.7,z),Mat('Y'))
    for x,z in((3.0,1.1),(3.6,-1.1)): s.add(at(ell(1.05,1.4,.8),x,-2.8,z),b());s.add(at(ell(1.1,.55,.8),x-.3,-4.6,z),b());s.add(cap((x+.2,-3.4,z),(x,-4.4,z),.55),b())
    s.add(tube([(4.2,-1.6,0),(5.6,-1.4,0),(6.0,.2,0),(5.6,1.4,0)],.36),b());s.add(at(ell(.65,.9,.55),5.4,2.1,0,rz=14),Mat('A'))
    return s
@hand('P1297')
def _(c): c.st(-3.1,3.0,1.6,EYE).cut()

@pic('P1306',42,38)
def _():
    s=Scene(yaw=28,pitch=10);k=lambda sh=(.45,.55):Mat('JD',share=sh,line='J')
    s.add(at(ell(3.0,1.9,1.7),.4,-1.8,0),k());s.add(at(ell(2.0,1.8,1.7),-2.7,.4,.4),k((.35,.65)));s.add(at(cone(.75,.1,.85),-4.5,-.2,.9,rz=88),Mat('W',line='J')) if 0 else s.add(at(ell(1.25,.85,.95),-4.1,-.1,.9),Mat('W',line='J'))
    for z in(-.8,1.1): s.add(at(ell(.62,.75,.4),-2.3,2.1,z),k());
    for x,z in((-1.6,1.1),(2.0,1.1),(-1.2,-1.1),(2.4,-1.1)): s.add(at(cyl(.72,.95,.25),x,-3.8,z),k())
    s.add(tube([(2.8,-1.6,0),(4.6,-.8,0),(5.0,1.8,0),(3.8,4.0,0),(1.6,4.4,0)],1.15,1.7,n=36),k())
    s.add(tube([(3.0,-1.2,.9),(4.6,-.4,1.0),(4.6,1.8,1.35),(3.4,3.6,1.55),(1.6,4.0,1.6)],.5,.95,n=30),Mat('HW',share=(.25,.75),line='J'))
    s.add(at(ell(2.2,.55,1.0),.5,-.3,1.0),Mat('HW',share=(.25,.75),line='J'))
    s.add(tube([(-5.0,-1.0,1.6),(-5.6,-2.4,1.6),(-5.4,-4.4,1.6)],.2),Mat('G',small=True,line='J'))
    for i in range(5): a=2*math.pi*i/5+.3;s.add(at(ball(.55),-5.0+.72*math.cos(a),-.4-.9+.72*math.sin(a),1.9),Mat('P',line='J'))
    s.add(at(ball(.48),-5.0,-1.3,2.3),Mat('Y',line='J',noline=True))
    return s
@hand('P1306')
def _(c): c.st(-5.0,-1.3,2.4,'YYY|YYY|YYY').st(-3.2,.9,2.0,'WWWW|WJJW|WJWW|WWWW').st(-5.2,.35,1.2,'PP|PP').st(-2.3,-.3,2.0,'PP').cut()

@pic('P1309',42,40)
def _():
    s=Scene(yaw=26,pitch=10)
    def pt(Q): return np.floor((Q[:,1]+10+.18*np.sin(Q[:,0]*7))/.82).astype(int)%5-1
    m=lambda:Mat('R',pattern=pt,subs=[Mat('Y'),Mat('G'),Mat('B'),Mat('P')])
    s.add(at(ell(3.1,1.7,1.6),1.1,-1.2,0),m());s.add(cap((-1.2,-.6,0),(-2.3,2.0,0),1.3,1.05),m());s.add(melt(.4,at(ell(1.7,1.4,1.3),-2.7,3.0,.1),at(ell(1.4,.95,1.0),-4.1,2.3,.2,rz=22)),m())
    for x,z,a in((-3.0,-.5,12),(-1.7,.5,-14)): s.add(at(ell(.62,1.5,.4),x,5.2,z,rz=a),m())
    for x,z in((-1.1,1.0),(3.2,1.0),(-.5,-1.0),(3.8,-1.0)): s.add(cap((x,-1.8,z),(x-.1,-4.6,z),.85,.8),m())
    s.add(tube([(4.1,-.4,0),(5.4,.2,0),(5.7,-1.4,0)],.62,.5),m())
    for x,y in((-1.4,4.2),(-.8,3.0),(-.4,1.8)): s.add(at(ell(.75,.7,.7),x,y,.5),Mat('W'))
    return s
@hand('P1309')
def _(c):
    c.st(-3.2,3.3,1.4,'.WWW.|WWJJW|WWJJW|.WWW.').st(-4.8,1.8,1.3,'E.|EE')
    for i in range(30): c.st(1.0,.75+i*.2,0,'AA')
    c.cut()

@pic('P1310',38,38)
def _():
    s=Scene(yaw=26,pitch=12);b=lambda sh=(.35,.65):Mat('AY',share=(.3,.7))
    s.add(at(ell(6.2,.6,3.4),.2,-5.0,0),Mat('C'))
    s.add(melt(.7,at(ell(3.2,1.7,1.6),1.2,-.6,0),at(ell(1.1,1.7,1.1),-.2,1.2,0),at(ell(1.1,1.7,1.1),2.8,1.2,0)),b());s.add(tube([(-1.4,-.8,0),(-2.8,-1.0,0),(-3.4,1.0,0),(-3.4,2.8,.1)],1.0,.78),b())
    s.add(melt(.4,at(ell(1.25,1.05,1.0),-3.7,3.4,.1),at(ell(1.1,.8,.85),-4.8,2.9,.2)),b());
    for z in(-.6,.7): s.add(at(ell(.35,.55,.25),-3.0,4.5,z,rz=-20),b())
    for x,z in((-.9,1.0),(3.2,1.0),(.3,-1.0),(4.4,-1.0)): s.add(cap((x,-1.4,z),(x-.1,-4.3,z),.68,.55),b());s.add(at(ell(.85,.4,.65),x-.2,-4.6,z),Mat('A'))
    s.add(at(box(1.3,.3,1.75,.2),1.3,1.25,0),Mat('R'));s.add(at(box(1.3,1.25,.25,.1),1.3,.15,1.7),Mat('R',pattern=lambda Q:np.where(np.abs(Q[:,1]-.75)<.2,0,np.where(Q[:,1]<-.72,0,-1)),subs=[Mat('B')]))
    s.add(at(ell(.5,.5,.4),-1.6,3.6,0),Mat('E')) if 0 else None
    s.add(tube([(4.2,.2,.4),(5.4,.6,.4),(5.8,-.4,.4)],.34),b());s.add(at(ell(.5,.7,.4),5.9,-1.1,.4),Mat('A'))
    return s
@hand('P1310')
def _(c): c.st(-3.9,3.6,1.1,EYE3).st(-5.6,2.7,.9,'EE').st(-4.7,2.5,1.0,'PP').st(1.3,.0,2.1,'..W..|.WPW.|WPPPW|.WPW.|..W..').cut()

@pic('P1315',42,40)
def _():
    s=Scene(yaw=-18,pitch=12)
    s.add(at(ell(5.6,.75,3.4),0,-5.0,0),Mat('MG',share=(.3,.7)))
    s.add(tube([(.9,-5.0,0),(.6,-3.0,0),(-.6,-1.4,0),(-.2,.6,0),(1.0,2.2,0)],.85,.5),Mat('A'));s.add(tube([(-.5,-1.2,0),(-2.2,.2,0),(-3.2,1.6,0)],.5,.32),Mat('A'))
    for x,y,z,r in((-3.6,2.3,0,1.75),(-1.4,3.8,.2,1.95),(1.2,4.4,0,2.0),(3.4,2.9,0,1.75),(1.4,2.2,1.1,1.5),(-1.4,1.9,1.2,1.35)): s.add(at(ell(r,r*.82,r*.85),x,y,z),Mat('PK',share=(.42,.58)))
    s.add(at(ell(1.75,1.35,1.3),-3.2,-3.9,1.4),Mat('DX',share=(.4,.6)));s.add(at(ell(1.0,.75,.8),-1.3,-4.3,2.2),Mat('DX',share=(.4,.6)))
    return s
@hand('P1315')
def _(c):
    for x,y,z in((-3.9,2.9,1.6),(-1.8,4.6,1.9),(.9,5.2,1.7),(3.5,3.6,1.6),(1.6,2.6,2.6),(-1.3,2.2,2.5)): c.st(x,y,z,'.W.|WRW|.W.')
    for x,y in((3.6,-.4),(4.6,-2.4),(2.6,-2.6),(-4.8,-.6),(-3.0,-1.4)): c.st(x,y,0,'PP|.P')
    c.cut()

@pic('P1318',36,40)
def _():
    s=Scene(yaw=20,pitch=6);y=lambda sh=(.35,.65):Mat('OY',share=sh)
    s.add(tube([(-.9,3.4,0),(1.0,2.4,0),(1.5,.2,0),(1.2,-2.0,0),(.0,-3.8,0),(-1.6,-4.4,0),(-2.5,-3.4,0),(-1.7,-2.6,0),(-1.0,-3.1,0)],1.55,.42,n=56),y())
    s.add(at(ell(1.75,1.6,1.4),-1.2,3.7,.1),y((.2,.8)));s.add(tube([(-2.2,3.2,.2),(-3.8,2.8,.3),(-4.6,2.7,.3)],.68,.6),y());
    s.add(at(ell(1.15,2.3,1.0),.2,-.1,.75,rz=4),Mat('C',pattern=lambda Q:np.where(np.mod(Q[:,1],.95)<.24,0,-1),subs=[Mat('O')]))
    for x,yy,a in((-1.6,5.4,16),(-.5,5.5,-8),(.5,5.0,-34)): s.add(at(ell(.45,.95,.4),x,yy,0,rz=a),Mat('RP',share=(.4,.6)))
    s.add(at(ell(1.5,1.55,.35),3.2,.4,-.3),Mat('RP',share=(.4,.6),pattern=lambda Q:np.where(np.mod(np.arctan2(Q[:,1]-.4,Q[:,0]-1.6)*2.6,1)<.25,0,-1),subs=[Mat('R')]))
    s.add(at(ell(.7,.5,.4),2.1,3.0,0,rz=-30),Mat('R'));s.add(at(ell(.6,.45,.4),2.8,-1.7,0),Mat('R'))
    for x,yy,r in((-4.4,.4,.75),(-3.6,-1.4,.5),(4.4,4.0,.7)): s.add(at(ball(r),x,yy,0),Mat('BS',share=(.4,.6)))
    return s
@hand('P1318')
def _(c): c.st(-1.4,4.0,1.5,EYE).st(-.4,3.0,1.5,'PP|PP').st(-4.5,.7,.7,'W').cut()

@pic('P1319',42,40)
def _():
    s=Scene(yaw=24,pitch=16)
    s.add(at(ell(6.4,.5,3.6),0,-5.2,0),Mat('G'))
    for x in(1.4,4.6):
        for z in(-1.4,1.4): s.add(cap((x,-5.0,z),(x,3.6,z),.34),Mat('B'))
    s.add(at(box(1.9,.3,1.7,.1),3.0,-.2,0),Mat('A'))
    pyr=lambda P:np.maximum((np.maximum(np.abs(P[:,0]),np.abs(P[:,2]))/2.6+P[:,1]/2.2-1)*1.4,-P[:,1])
    s.add(at(pyr,3.0,3.5,0),Mat('RP',share=(.5,.5)));s.add(at(ball(.5),3.0,5.8,0),Mat('Y'))
    sl=lambda y0:tube([(1.6,.1+y0,0),(.2,-.5+y0,0),(-2.0,-3.0+y0,0),(-3.6,-4.2+y0,0),(-5.6,-4.4+y0,0)],.32)
    pts=[(1.7,.2),(.2,-.4),(-2.0,-2.9),(-3.6,-4.1),(-5.6,-4.3)]
    for a,b in zip(pts,pts[1:]):
        m=((a[0]+b[0])/2,(a[1]+b[1])/2);l=math.hypot(b[0]-a[0],b[1]-a[1])/2+.15;rz=math.degrees(math.atan2(a[1]-b[1],a[0]-b[0]))
        s.add(at(box(l,.2,1.1,.05),*m,0,rz=rz),Mat('Y'))
        for z in(-1.2,1.2): s.add(at(box(l,.5,.2,.1),m[0],m[1]+.25,z,rz=rz),Mat('O'))
    for y in(-4.0,-2.8,-1.6): s.add(cap((4.9,y,-1.2),(4.9,y,1.2),.24),Mat('Y'))
    for z in(1.5,): s.add(at(box(1.6,.55,.15,.05),3.0,.7,z),Mat('R'))
    return s
@hand('P1319')
def _(c): c.st(-1.2,-4.8,3.0,'.W.|WPW|.W.').st(-4.6,-4.9,3.0,'.W.|WPW|.W.').cut()

@pic('P1321',38,40)
def _():
    s=Scene(yaw=24,pitch=10);J=lambda:Mat('J',line='J')
    s.add(at(ell(4.6,1.5,3.0),.2,-5.0,0),Mat('DX',share=(.4,.6)));s.add(at(ell(2.4,1.2,1.8),2.6,-4.4,.6),Mat('DX',share=(.4,.6)))
    s.add(at(ell(2.3,3.0,2.1),.2,-1.2,0,rz=-6),Mat('JD',share=(.5,.5),line='J'));s.add(at(ell(1.7,2.4,1.5),-.7,-1.3,.8),Mat('W',line='J'));s.add(at(ell(.9,2.1,1.3),1.7,-1.2,.9,rz=-10),Mat('JD',share=(.5,.5),line='J'))
    s.add(at(ell(2.0,1.85,1.8),-.4,2.7,.2),Mat('J',line='J'));s.add(at(ell(1.45,1.35,1.0),-.9,2.6,1.15),Mat('W',line='J'))
    s.add(at(plate([(0,1.35),(-1.7,.7),(-2.7,-.5),(-1.6,-1.05),(0,-1.1)],.62,.3),-1.7,2.7,.7),Mat('RO',share=(.2,.8),pattern=lambda Q:np.where(Q[:,0]>-2.75,0,np.where(np.abs(Q[:,0]+3.0)<.24,1,-1)),subs=[Mat('B'),Mat('Y')]))
    for x,z in((-.9,1.2),(.7,1.4)): s.add(at(ell(1.0,.4,.9),x,-4.1,z),Mat('O'))
    s.add(at(ell(.9,1.4,.5),2.2,-3.4,-.6,rz=40),J())
    return s
@hand('P1321')
def _(c): c.st(-1.0,3.0,2.2,'.RRR.|RJJJR|RJWJR|RJJJR|.RRR.').st(2.8,-3.6,2.2,'.Y.|YRY|.Y.').cut()

@pic('P1258',38,40)
def _():
    s=S(5);w=lambda sh=(.2,.8):Mat('HW',share=sh)
    for x in(.4,1.7): s.add(cap((x,-1.4,.2),(x,-4.8,.2),.32),Mat('R'))
    s.add(at(ell(3.3,2.0,1.7),1.2,.3,0,rz=-10),w());s.add(tube([(-1.0,1.2,.2),(-1.9,2.6,.3),(-1.6,4.4,.3)],1.15,.85),w());s.add(at(ell(1.45,1.3,1.2),-1.9,5.0,.4),w())
    s.add(at(cone(.62,.12,2.1,.05),-4.9,4.5,.5,rz=98),Mat('R'));s.add(at(ell(2.3,1.15,.6),2.6,.1,1.4,rz=-14),Mat('J'));s.add(at(plate([(-1.2,.6),(1.4,.3),(2.0,-.7),(-.6,-.6)],.5,.2),4.7,-.8,.2,rz=-10),Mat('J'))
    s.add(at(ell(4.9,1.45,2.6),1.0,-5.6,.2),Mat('AO',share=(.7,.3)))
    return s
@hand('P1258')
def _(c):
    c.st(-2.3,5.3,1.6,'JJJ|JWJ|JJJ').st(1.6,.9,2.1,'WWWWW')
    for x,y in((-2.4,-5.0),(-.4,-5.6),(1.6,-5.0),(3.6,-5.6),(.6,-6.4),(2.8,-6.4)): c.st(x,y,2.6,'YYY..|..YYY')
    for x,y in((-1.4,-5.8),(2.6,-5.6),(4.8,-5.2)): c.st(x,y,2.6,'..EEE|EEE..')
    c.cut()

@pic('P1253',36,40)
def _():
    s=S(6)
    for x in(-1,1): s.add(cap((x*1.6,4.0,-.6),(x*4.0,-6.0,-1.2),.42),Mat('X'));s.add(cap((x*1.5,4.0,.5),(x*3.1,-6.2,1.2),.5),Mat('Y'));s.add(at(box(.7,.36,.6,.1),x*3.1,-6.3,1.2),Mat('J'))
    for y in(1.7,-.6,-2.9,-5.0): s.add(at(box(1.75+(3.6-y)*.13,.4,.45,.1),0,y,.7),Mat('A'))
    s.add(at(box(2.5,.42,1.3,.1),0,3.6,0),Mat('Y'))
    s.add(at(cyl(1.75,1.35,.1),0,5.5,0),Mat('W'));s.add(at(cyl(1.95,.36,.1),0,6.9,0),Mat('N'))
    return s
@hand('P1253')
def _(c): c.mid(5.75,1.9,'BB.BBBBB.BB|B...BBB...B|....BBB....|....BBB....|....BB.....').cut()

if __name__=='__main__': main()
