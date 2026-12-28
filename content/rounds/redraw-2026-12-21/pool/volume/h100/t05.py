from kit import *

@pic('P1264',40,39)
def _():
    s=Scene(yaw=-16,pitch=14)
    s.add(at(cyl(5.6,.4,.15),0,-5.0,0),Mat('NB',share=(.3,.7),line='N'));s.add(at(ell(4.0,1.5,2.8),0,-4.5,0),Mat('YC',share=(.45,.55)))
    s.add(tube([(1.2,-4.0,0),(1.0,-1.6,0),(.2,.8,0),(-.6,2.6,0)],.75,.5),Mat('A',pattern=lambda Q:np.where(np.mod(Q[:,1],1.15)<.26,0,-1),subs=[Mat('E')]))
    for i,(x,y,z) in enumerate(((-4.4,2.9,.6),(-3.2,.4,1.2),(3.0,3.6,.6),(3.0,1.0,1.0),(-2.7,5.0,-.4),(1.4,5.4,-.4))):
        a=np.array([-.6,3.0,0.]);b=np.array([x,y,z]);m=(a+b)/2+np.array([0,1.2,.1]);s.add(tube([tuple(a),tuple(m),tuple(b)],.95,.28,n=14),Mat('MG' if i%2 else 'GL',share=(.35,.65) if i%2 else (.5,.5)))
    for x,y in((-1.2,2.0),(.1,1.8)): s.add(at(ball(.68),x,y,.9),Mat('A'))
    return s

@pic('P1265',40,37)
def _():
    s=Scene(yaw=-10,pitch=10);an=lambda n:(lambda Q:np.where(np.floor((np.arctan2(Q[:,0],Q[:,2])+math.pi/n)/(2*math.pi/n))%2==0,0,-1))
    s.add(at(cyl(4.4,1.9,.1),0,-2.8,0),Mat('W',pattern=an(16),subs=[Mat('R')]))
    s.add(at(cone(5.3,.9,2.1,.1),0,1.3,0),Mat('W',pattern=an(16),subs=[Mat('RP',share=(.6,.4))]))
    for i in range(16): a=2*math.pi*(i+.5)/16;s.add(at(ball(.95),5.0*math.sin(a),-.9,5.0*math.cos(a)),Mat('Y' if i%2 else 'B'))
    s.add(at(cyl(.95,.5,.1),0,3.7,0),Mat('Y'));s.add(cap((0,4,0),(0,6.4,0),.18),Mat('E',small=True));s.add(at(plate([(0,-.8),(2.4,0),(0,.8)],.2,.05),.1,5.7,0),Mat('B'))
    s.add(at(both(cyl(1.5,2.2,.0,'z'),box(1.5,3,3)),0,-2.6,3.0),Mat('J')) if 0 else None
    s.add(at(cyl(5.4,.3,.1),0,-4.9,0),Mat('G'))
    return s
@hand('P1265')
def _(c): c.st(0,-3.3,4.6,'....EE....|..EEJJEE..|.EYJJJJYE.|.EYJJJJYE.|EYYJJJJYYE|EYYJJJJYYE|EYJJJJJJYE|EYJJJJJJYE|EYJJJJJJYE').cut()

@pic('P1266',40,36)
def _():
    s=Scene(yaw=-26,pitch=20);r=lambda sh=(.72,.28):Mat('RP',share=sh)
    s.add(cut(at(box(3.9,1.7,2.0,.2),0,-2.0,0),at(box(3.6,1.2,1.7,.1),0,-.9,0)),r());s.add(at(box(3.6,.2,1.7,.05),0,-1.4,0),Mat('D'))
    for x in(-3.9,3.9): s.add(at(plate([(-1.2,-1.6),(1.2,-1.6),(.5,2.4),(-.5,2.4)],.22,.1),x,.4,0,ry=90),r())
    s.add(cap((-4.0,2.4,0),(4.0,2.4,0),.42),Mat('A'))
    s.add(cap((-2.4,-1.2,.5),(-3.0,1.6,.6),.42),Mat('Y'));s.add(at(box(1.35,.6,.6,.15),-3.1,2.0,.9,rz=12),Mat('XW',share=(.6,.4)))
    s.add(cap((-.9,-1.2,.9),(-.7,.6,.9),.3),Mat('X'));s.add(cap((-.7,.6,.9),(-.5,2.4,.9),.62),Mat('B'))
    s.add(cap((1.3,-1.2,.9),(1.7,1.6,.9),.42),Mat('X'));s.add(cut(at(cyl(1.05,.3,.1,'z'),1.85,2.5,.9),at(box(.42,.9,1),2.0,3.3,.9,rz=-10)),Mat('XW',share=(.6,.4)))
    s.add(at(box(.7,.6,.2,.1),0,-1.3,2.05),Mat('Y'))
    return s
@hand('P1266')
def _(c): c.st(0,-1.45,2.3,'EE|EE').st(-2.6,-2.6,2.2,'WW').cut()

@pic('P1267',38,39)
def _():
    s=Scene(yaw=-24,pitch=10)
    d=np.array([-.80,.60,0.]);o=np.array([.2,1.6,0.]);q=lambda t:tuple(o+d*t)
    rz=math.degrees(math.atan2(-d[0],d[1]))
    for a,b,r,m in((-3.4,-1.6,.8,'OY'),(-1.8,1.2,1.15,'NB'),(1.0,4.0,1.5,'NB')): s.add(at(cyl(r,(b-a)/2,.12),*q((a+b)/2),rz=rz),Mat(m,share=(.35,.65)))
    for t,r in((-1.7,1.25),(1.1,1.6),(3.9,1.72)): s.add(at(cyl(r,.3,.1),*q(t),rz=rz),Mat('OY',share=(.35,.65)))
    s.add(at(cyl(1.35,.1,.05),*q(4.2),rz=rz),Mat('S'));s.add(at(cyl(.55,.35,.1),*q(-3.6),rz=rz),Mat('D'))
    s.add(at(ball(.85),.3,.3,0),Mat('Y'))
    for x,z in((-2.6,1.4),(3.2,1.2),(.6,-2.4)): s.add(cap((.3,.1,0),(x,-5.4,z),.42,.36),Mat('A'));s.add(at(ball(.5),x,-5.4,z),Mat('D'))
    s.add(at(cyl(1.25,.22,.1),.35,-2.5,0),Mat('Y'))
    s.add(at(STAR(1.0),3.6,4.2,0),Mat('W'))
    return s
@hand('P1267')
def _(c): c.st(-2.6,3.6,1.6,'SSS|SS.').cut()

@pic('P1268',40,39)
def _():
    s=Scene(yaw=-26,pitch=10);b=lambda sh=(.3,.7):Mat('AO',share=sh)
    s.add(melt(1.0,at(ell(2.4,2.8,2.1),0,-1.9,0),at(ell(1.5,2.0,1.3),0,.9,.4)),b());s.add(at(ell(1.75,1.45,1.5),0,3.3,.9),b((.2,.8)));s.add(at(ell(1.1,.8,1.1),0,2.8,2.1),Mat('ZC',share=(.3,.7)))
    for x in(-1,1):
        s.add(at(ell(.75,1.45,.4),x*1.15,5.0,.3,rz=-x*20),b());s.add(at(ell(.4,.95,.2),x*1.15,5.0,.7,rz=-x*20),Mat('P'))
        s.add(at(ell(1.0,1.8,1.7),x*1.95,-3.2,.2),b());s.add(at(ell(.85,.55,2.0),x*1.75,-4.9,1.5),b());s.add(tube([(x*1.4,1.0,.8),(x*2.3,.2,1.5),(x*2.0,-.6,2.3)],.45),b())
    s.add(tube([(1.0,-3.6,-1.6),(3.2,-4.6,-2.4),(5.2,-3.6,-3),(6.0,-2.0,-3)],1.1,.5),b())
    s.add(at(ell(1.7,1.6,1.0),0,-3.0,1.75),Mat('ZC',share=(.35,.65)));s.add(at(ell(1.2,1.0,.9),0,-1.1,2.2),b((.1,.9)))
    for x in(-1,1): s.add(at(ell(.42,.85,.25),x*.75,.1,2.1,rz=-x*18),b())
    s.add(at(ell(1.6,.42,.5),0,-2.1,2.6),Mat('ZC',share=(.5,.5)))
    return s
@hand('P1268')
def _(c): c.eyes(1.0,3.65,2.1,EYE3).st(0,3.05,3.2,'JJ').st(0,2.4,3.0,'E..E|.EE.').st(0,-1.0,3.2,'JJ..JJ|JJ..JJ|..EE..').cut()

@pic('P1269',40,34)
def _():
    s=Scene(yaw=-22,pitch=18)
    s.add(melt(.5,at(ell(4.3,2.3,2.4),0,.6,0),at(box(3.9,1.3,2.1,.7),0,-.7,0)),Mat('AOY',share=(.33,.45,.22)))
    for x in(-2.4,-.8,.8,2.4): s.add(at(ell(.5,.45,1.5),x,2.75-.13*x*x,.5,ry=-24,rz=-9*x),Mat('C'))
    s.add(at(box(5.0,.4,3.0,.3),0,-2.4,0),Mat('AZ',share=(.4,.6)))
    for k,(x0,y,z,a) in enumerate(((-4.2,-1.2,3.2,-14),(-3.4,-2.6,4.0,6))):
        r=math.radians(a);q=lambda t,u:(x0+t*math.cos(r)-u*math.sin(r),y+t*math.sin(r)+u*math.cos(r),z)
        s.add(cap(q(1.0,0),q(7.4,0),.2),Mat('G',small=True))
        for i in range(4):
            for sg in(-1,1): s.add(at(ell(.66,.42,.45),*q(i*.95,sg*.42),rz=sg*28+a),Mat('Y'))
        s.add(at(ell(.6,.4,.4),*q(-.8,0),rz=a),Mat('Y'))
    return s
@hand('P1269')
def _(c): c.cut()

@pic('P1270',40,40)
def _():
    s=Scene(yaw=0,pitch=14)
    s.add(at(ell(2.3,2.0,2.2),0,3.6,0),Mat('BS',share=(.3,.7)))
    s.add(at(ell(5.2,1.25,4.0),0,2.3,0),Mat('VH',share=(.4,.6)));s.add(at(cyl(2.7,.3,.15),0,3.2,0),Mat('Y'));s.add(at(cyl(2.2,.4,.1),0,1.1,0),Mat('Y'))
    for i in range(12): a=2*math.pi*i/12;s.add(at(ball(.55),4.7*math.sin(a),2.2,3.65*math.cos(a)),Mat('Y'))
    s.add(cone(4.0,2.0,2.5,.1) if 0 else at(cone(3.7,1.9,2.4,.1),0,-1.6,0),Mat('C',line='Y'));s.add(at(cyl(4.4,.3,.1),0,-4.2,0),Mat('G'))
    return s
@hand('P1270')
def _(c): c.st(0,-1.7,3.6,'...EEEE.....|.EEWWWWEE...|EWWWWWWWWEE.|EWWWWWWWEEEE|EWWWWWWWEWEE|EWWWWWWWWEE.|.EWWWWWWWE..|..EEEEEEE...|..E.E..E.E..|..E.E..E.E..').st(-.8,4.7,1.8,'WWW|WW.').cut()

@pic('P1271',40,39)
def _():
    s=Scene(yaw=-20,pitch=8);n=lambda sh=(.4,.6):Mat('NB',share=sh)
    s.add(at(cone(3.1,1.4,2.7,.3),0,-3.0,0),n());s.add(at(ball(1.75),0,.9,.3),Mat('Z'));s.add(at(cone(1.9,.12,1.9,.1),.15,3.6,.1,rz=-6),n());s.add(at(cyl(2.7,.25,.12),0,1.85,.2,rx=-6),n())
    s.add(at(cyl(1.95,.3,.1),0,2.3,.15),Mat('Y',noline=True))
    s.add(melt(.6,at(ell(1.7,1.2,.9),0,-.3,1.4),at(ell(1.15,2.0,.7),0,-1.7,1.9)),Mat('W'))
    for x in(-1,1): s.add(at(ell(.9,.4,.4),x*.65,.3,2.15,rz=-x*16),Mat('W'))
    s.add(at(ball(.45),0,.75,2.1),Mat('P'))
    s.add(tube([(1.5,-.8,.3),(2.7,-1.6,.9),(3.3,-1.4,1.6)],.72),n());s.add(at(ball(.55),3.4,-1.2,1.8),Mat('Z'));s.add(tube([(-1.5,-.8,.3),(-2.6,-2.0,1.0),(-1.9,-2.7,2.0)],.72),n());s.add(at(ball(.5),-1.7,-2.8,2.4),Mat('Z'))
    s.add(cap((3.6,-5.6,1.9),(3.4,3.2,1.7),.3),Mat('A'));s.add(at(ball(.95),3.4,3.9,1.7),Mat('P'))
    s.add(at(cyl(3.15,.3,.1),0,-5.4,0),Mat('Y'))
    return s
@hand('P1271')
def _(c): c.eyes(.75,1.15,1.7,EYE2).st(.3,3.6,1.3,'.Y.|YYY|.Y.').st(-1.3,-4.3,2.5,'..Y..|YYYYY|.YYY.|.Y.Y.').st(1.6,-3.5,2.3,'.Y.|YYY|.Y.').st(3.2,4.2,2.6,'W').cut()

@pic('P1272',38,38)
def _():
    s=Scene(yaw=20,pitch=10);w=lambda sh=(.3,.7):Mat('HW',share=sh)
    s.add(melt(1.0,at(cone(1.75,1.9,2.4,.3),1.5,1.6,0),at(ell(2.9,1.3,1.5),-.6,-1.0,0),at(ell(1.6,1.15,1.5),-2.3,-1.2,0)),w());s.add(at(cyl(2.1,.5,.25),1.5,4.0,0),Mat('P'))
    s.add(at(ell(1.75,1.0,1.55),-2.6,-1.35,0),Mat('RP',share=(.4,.6)));s.add(at(box(3.7,.35,1.3,.15),-.4,-2.5,0),Mat('X'));
    s.add(at(box(.7,.6,1.3,.15),2.7,-1.8,0),Mat('R'))
    for x in(-2.7,2.0):
        s.add(at(box(.5,.5,.8,.1),x,-3.1,0),Mat('X'))
        for z in(-1.3,1.3): s.add(at(cyl(1.15,.55,.2,'z'),x,-3.8,z),Mat('OY',share=(.35,.65)));s.add(at(cyl(.42,.2,.05,'z'),x,-3.8,z+.5),Mat('X'))
    s.add(at(cyl(.75,.5,.2,'x'),-4.4,-2.7,0),Mat('R'))
    return s
@hand('P1272')
def _(c):
    for x,y in((.3,2.7),(.1,1.6),(-.1,.5)): c.st(x,y,1.5,'RRRR')
    c.st(1.9,1.3,1.9,'.P.P.|PPPPP|PPPPP|.PPP.|..P..').cut()

@pic('P1273',38,40)
def _():
    s=Scene(yaw=-20,pitch=16)
    s.add(at(box(4.2,1.3,2.9,.9),0,-4.0,0),Mat('VH',share=(.4,.6)))
    for x in(-4.0,4.0):
        for z in(2.7,): s.add(at(ball(.7),x,-4.0,z),Mat('Y'))
    s.add(at(torus(2.7,.55,'z'),0,-.4,.2),Mat('AOY',share=(.25,.35,.4)))
    gem=lambda P:np.maximum.reduce([(np.abs(P[:,0])*.0+P[:,1])-1.15,*[(P[:,0]*math.cos(a)+P[:,2]*math.sin(a))*.72+P[:,1]*.70-1.75 for a in np.arange(8)*math.pi/4],*[(P[:,0]*math.cos(a)+P[:,2]*math.sin(a))*.72-P[:,1]*.70-1.55 for a in np.arange(8)*math.pi/4+.39]])
    s.add(at(gem,0,3.9,.2,rx=10),Mat('RP',share=(.5,.5)))
    for x in(-1.2,1.2): s.add(cap((x*.7,2.2,.6),(x*1.15,3.6,1.6),.3),Mat('Y'))
    return s
@hand('P1273')
def _(c): c.st(-.9,4.6,1.6,'.WW|WWW|WW.').st(3.6,5.0,0,'..W..|..W..|WWWWW|..W..|..W..').st(-3.7,3.2,0,'.W.|WWW|.W.').cut()

if __name__=='__main__': main()
