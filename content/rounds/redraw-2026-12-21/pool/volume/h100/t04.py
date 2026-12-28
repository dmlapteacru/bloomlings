from kit import *

@pic('P1254',40,36)
def _():
    s=Scene(yaw=26,pitch=12);g=lambda:Mat('MG',share=(.35,.65))
    s.add(at(box(2.7,1.15,1.15,.35),-2.2,.1,0),g());s.add(at(box(2.0,.4,1.3,.2),1.5,-1.0,0),g())
    s.add(at(box(1.75,1.75,1.45,.15),1.7,1.6,0),Mat('S'));s.add(at(box(2.05,.3,1.75,.2),1.7,3.5,0),g())
    for x in(.0,3.4): s.add(at(box(.2,1.8,1.55,.1),x,1.6,0),g())
    s.add(at(box(.16,.75,.8,.1),-4.9,.1,0),Mat('X'));s.add(at(box(2.2,.18,.2,.05),-2.2,.1,1.15),Mat('Y',noline=True))
    s.add(cap((-2.7,1.2,.3),(-2.7,3.0,.3),.3),Mat('X'));s.add(at(cyl(.45,.25,.05),-2.7,3.1,.3),Mat('R'))
    for z in(-1.9,1.9): s.add(at(cyl(2.35,.6,.25,'z'),2.6,-1.4,z),Mat('J',line='J'));s.add(at(cyl(1.3,.2,.1,'z'),2.6,-1.4,z+.55),Mat('Y',line='J'));s.add(at(cyl(1.4,.5,.2,'z'),-3.4,-2.35,z*.85),Mat('J',line='J'));s.add(at(cyl(.7,.2,.1,'z'),-3.4,-2.35,z*.85+.45),Mat('Y',line='J'))
    return s
@hand('P1254')
def _(c): c.st(2.6,-1.4,2.8,'RR|RR').st(-3.4,-2.35,2.4,'R').st(1.2,2.2,1.6,'WWW|WW.').cut()

@pic('P1255',38,40)
def _():
    s=Scene(yaw=-22,pitch=10);b=lambda sh=(.72,.28):Mat('AZ',share=sh)
    s.add(at(ell(2.0,2.4,1.8),0,-2.3,0),b());s.add(at(ell(1.35,1.8,1),0,-2.3,1.05),Mat('C'))
    s.add(at(ell(2.4,2.1,1.9),0,1.9,.4),b());s.add(at(ell(1.75,1.1,.9),0,1.15,1.7),Mat('C'));s.add(at(join(at(ell(.95,.95,.7),-.8,2.2,1.6),at(ell(.95,.95,.7),.8,2.2,1.6))),Mat('C',noline=True))
    for x in(-1,1): s.add(at(ell(1.05,1.05,.5),x*2.6,1.9,.1),b());s.add(at(ell(.55,.55,.3),x*2.6,1.9,.6),Mat('P'));s.add(at(ell(.85,.6,1.3),x*1.35,-4.5,1.2),b())
    s.add(tube([(-1.7,-1.0,.6),(-2.7,-1.9,1.6),(-1.4,-2.0,2.8)],.55),b());s.add(tube([(1.7,-1.0,.6),(2.9,-.9,1.6),(2.7,.3,2.6)],.55),b())
    s.add(tube([(1.3,-3.8,-1.0),(3.6,-4.2,-1.5),(4.8,-2.6,-1.5),(4.4,-.9,-1.5),(5.2,.3,-1.5)],.42),b())
    s.add(tube([(1.4,-.5,3.1),(3.0,-.2,3.2),(4.2,1.4,3.0),(4.1,3.2,2.8)],.75,.5),Mat('OY',share=(.35,.65)));s.add(at(ball(.4),4.1,3.6,2.8),Mat('E'))
    return s
@hand('P1255')
def _(c): c.eyes(.85,2.25,2.3).st(0,1.35,2.7,'EE').st(0,.7,2.6,'E....E|.EEEE.').cut()

@pic('P1256',40,36)
def _():
    s=Scene(yaw=28,pitch=14);w=lambda sh=(.3,.7):Mat('HW',share=sh,line='N')
    s.add(melt(.8,at(ell(3.7,2.7,2.5),.4,-.6,0),at(ell(2.1,1.9,1.9),-2.6,.1,0)),w());s.add(at(cyl(1.05,.6,.25,'x'),-4.7,-.2,0),Mat('B',line='N'))
    for z in(-1.1,1.1): s.add(at(cone(.75,.1,.75),-2.3,2.1,z,rz=18),Mat('B',line='N'))
    for x,z in((-1.6,1.3),(2.4,1.3),(-1.4,-1.3),(2.6,-1.3)): s.add(at(cyl(.8,.85,.2),x,-3.2,z),w());s.add(at(cyl(.86,.28,.1),x,-3.9,z),Mat('N',line='N'))
    s.add(tube([(3.9,-.2,0),(4.7,.4,.1),(4.6,1.2,.2),(4.1,.9,.3)],.27),Mat('B',line='N'))
    s.add(at(cyl(1.55,.24,.1,'z'),.6,3.0,0,rz=0),Mat('OY',share=(.35,.65)))
    return s
@hand('P1256')
def _(c):
    c.st(-3.3,.6,1.8,EYE3).st(-5.3,-.2,.3,'N.N|N.N').st(.6,3.0,.3,'.O.|OO.|.O.|.O.')
    fl='.N..N.|NBNNBN|.NYYN.|.NYYN.|NBNNBN|.N..N.';c.st(.9,-.6,2.5,fl).st(3.0,.5,1.7,'.B.|BYB|.B.').st(2.9,-1.7,1.6,'.B.|BYB|.B.').st(-1.0,.9,2.2,'.B.|BYB|.B.').st(-2.7,-.6,1.9,'PP|PP').cut()

@pic('P1257',42,36)
def _():
    s=Scene(yaw=26,pitch=16)
    s.add(at(ell(6.0,.8,3.6),0,-3.9,0),Mat('H'))
    s.add(at(box(3.4,.6,1.7,.2),0,-.8,0),Mat('XW',share=(.4,.6)));s.add(at(box(1.5,.75,1.2,.2),-1.6,.5,0),Mat('OY',share=(.4,.6)))
    for x in(-3.0,0,3.0):
        for z in(-1.9,1.9): s.add(at(cyl(1.25,.55,.2,'z'),x,-2.4,z),Mat('D'));s.add(at(cyl(.5,.2,.1,'z'),x,-2.4,z+.5),Mat('X'))
    s.add(at(box(2.0,.18,1.6,.05),2.2,1.6,0,rz=0,rx=48),Mat('B',line='N',pattern=lambda Q:np.where((np.abs(np.mod(Q[:,0]-2.2+1.0,1.33)-.0)<.17)|(np.abs(Q[:,1]-1.6)<.1),0,-1),subs=[Mat('N')]))
    s.add(cap((2.0,-.2,0),(2.0,.9,0),.25),Mat('X'));s.add(cap((-1.6,1.2,-.3),(-1.6,3.0,-.3),.24),Mat('X'))
    s.add(at(cyl(1.75,.22,.1,'z'),-2.0,3.7,.2,rx=-24,ry=-20),Mat('W'));s.add(at(cyl(1.05,.1,.05,'z'),-2.0,3.75,.42,rx=-24,ry=-20),Mat('X'));s.add(cap((-2.0,3.7,.5),(-2.3,4.0,1.6),.22),Mat('E',small=True))
    s.add(cap((-3.1,.3,.6),(-3.4,1.6,.6),.2),Mat('X'));s.add(at(box(.6,.42,.5,.1),-3.6,1.9,.6),Mat('W'))
    return s
@hand('P1257')
def _(c): c.st(-4.0,1.9,1.1,'NN|NN').st(.6,-.8,1.8,'YY.OO|YY.OO').cut()

@pic('P1258',40,38)
def _():
    s=Scene(yaw=-22,pitch=18)
    wv=lambda Q:np.where((np.floor(np.arctan2(Q[:,2],Q[:,0])*7/math.pi*1.4)+np.floor((Q[:,1]+5)/.75))%2==0,0,-1)
    s.add(at(ell(3.9,3.0,2.9),0,-1.6,0),Mat('A')) if 0 else None
    b=both(at(ell(4.1,3.4,3.0),0,-.7,0),at(box(6,1.9,6),0,-2.2,0));s.add(b,Mat('A',pattern=wv,subs=[Mat('Z')]));s.add(at(lambda P:np.hypot(ln(P[:,[0,2]]*np.array([1,1.35]))-4.0,P[:,1]*1.2)*.75-.38,0,-.3,0),Mat('A'))
    s.add(tube([(-3.9,-.2,0),(-3.4,2.8,0),(0,4.6,0),(3.4,2.8,0),(3.9,-.2,0)],.36),Mat('A'))
    def mush(x,y,z,r,m,rz=0):
        s.add(at(cyl(r*.42,r*.7,.1),x,y-r*.5,z,rz=rz),Mat('C'));s.add(at(cut(ell(r,r*.85,r),at(box(3,1,3),0,-1.15,0)),x,y,z,rz=rz),Mat(m,share=(.45,.55) if len(m)==2 else None))
    mush(-2.0,.9,.6,1.55,'RP',12);mush(1.8,1.1,.4,1.6,'RP',-14);mush(0,1.6,-.6,1.75,'O');mush(0,.2,1.9,1.15,'O')
    for x,z,a in((-3.0,1.9,50),(3.0,1.8,-50)): s.add(at(ell(.6,1.3,.25),x,.3,z,rz=a),Mat('G'))
    return s
@hand('P1258')
def _(c):
    for x,y,z in((-2.5,1.6,1.7),(-1.5,1.9,1.5),(-1.7,1.1,2.0),(1.3,1.9,1.6),(2.4,1.6,1.4),(1.9,1.2,1.9)): c.st(x,y,z,'WW|WW')
    c.cut()

@pic('P1259',40,40)
def _():
    s=Scene(yaw=-30,pitch=18);r=lambda sh=(.4,.6):Mat('RP',share=sh)
    s.add(at(box(3.0,.75,3.6,.2),0,-3.2,0),Mat('A'));s.add(at(box(2.8,.6,3.4,.35),0,-2.1,0),Mat('W'));s.add(at(box(2.95,.7,2.3,.4),0,-2.0,1.3),Mat('VH',share=(.35,.65)))
    s.add(at(box(3.0,2.0,.3,.2),0,-1.0,-3.6),Mat('A'));s.add(at(box(1.9,.5,.8,.4),0,-1.2,-2.2),Mat('W'))
    for x in(-2.9,2.9):
        for z in(-3.6,3.6): s.add(cap((x,-4.4,z),(x,3.2,z),.32),Mat('OY',share=(.4,.6)))
    s.add(at(box(3.4,.75,4.1,.2),0,3.5,0),r());s.add(at(ell(2.6,1.0,3.0),0,4.3,0),r())
    for x in(-2.8,-1.4,0,1.4,2.8): s.add(at(ball(.72),x,2.7,3.9),r((.3,.7)))
    for z in(-2.8,-1.4,0,1.4,2.8): s.add(at(ball(.72),3.2,2.7,z),r((.7,.3)))
    for x in(-2.9,): s.add(tube([(x,2.6,3.5),(x+.2,.8,3.5),(x+.5,-.4,3.5)],.75,.3),r())
    s.add(at(ball(.55),0,5.4,0),Mat('Y'))
    return s
@hand('P1259')
def _(c): c.cut()

@pic('P1260',42,38)
def _():
    s=Scene(yaw=-14,pitch=8);r=lambda sh=(.45,.55):Mat('RP',share=(.72,.28))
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
def _(c): c.eyes(1.6,1.25,3.2,'JJJ|JWJ|JJJ').st(0,-1.9,2.9,'WW.WW.WW|WW.WW.WW').st(0,4.0,1.9,'WW|W.').cut()

@pic('P1261',38,38)
def _():
    s=Scene(yaw=-24,pitch=10);v=lambda sh=(.4,.6):Mat('VH',share=sh)
    s.add(tube([(-3.6,-1.6,0),(-3.8,.8,0),(-2.4,3.2,0),(0,4.1,0),(2.4,3.2,0),(3.8,.8,0),(3.6,-1.6,0)],.72,n=36),v())
    for x in(-1,1):
        s.add(at(ell(1.05,2.0,2.0),x*3.6,-2.2,0),v());s.add(at(ell(.75,1.6,1.7),x*2.7,-2.2,0),Mat('J'));s.add(at(cyl(1.05,.3,.15,'x'),x*4.5,-2.2,0),Mat('P'))
        ear=plate([(-1.25,-.6),(1.25,-.6),(.1,1.9)],.45,.2);s.add(at(ear,x*2.2,4.3,0,rz=-x*30),v());s.add(at(plate([(-.65,-.3),(.65,-.3),(.05,1.05)],.2,.08),x*2.2,4.3,.42,rz=-x*30),Mat('P'))
    s.add(tube([(-3.4,-3.8,.6),(-3.0,-5.0,1.4),(-1.4,-4.9,2.4),(-.5,-4.0,2.7)],.26),Mat('J'));s.add(at(ball(.55),-.4,-3.8,2.8),Mat('J'))
    return s
@hand('P1261')
def _(c): c.st(4.8,-2.2,0,'.R.R.|RRRRR|.RRR.|..R..').st(-1.4,4.3,.8,'WWW|WW.').cut()

@pic('P1262',39,36)
def _():
    s=Scene(yaw=-26,pitch=52)
    s.add(cut(cone(4.0,4.6,.75,.2),at(cyl(4.1,.7,.1),0,.5,0)),Mat('X'));s.add(at(cyl(4.15,.25,.05),0,-.35,0),Mat('D'))
    s.add(cap((4.2,.2,1.4),(8.0,.8,2.8),.58,.7),Mat('A'));s.add(cap((4.0,.1,1.3),(5.0,.3,1.7),.6),Mat('X'))
    s.add(melt(.5,at(ell(1.9,.3,1.7),-1.2,.15,-.8),at(ell(1.9,.3,1.8),1.0,.15,.7),at(ell(1.0,.3,.9),-1.9,.15,1.0),at(ell(1.2,.3,1.0),1.4,.15,-1.3)),Mat('W'))
    for x,z in((-1.2,-.8),(1.1,.8)): s.add(at(ell(.95,.62,.95),x,.4,z),Mat('OY',share=(.3,.7)))
    for x,z in((-1.0,2.6),(3.0,-1.6)): s.add(at(ell(.85,.5,.85),x,.2,z),Mat('R'))
    return s
@hand('P1262')
def _(c): c.st(-2.6,.4,2.0,'GG.|.GG').st(.2,.4,-2.6,'.GG|GG.').st(2.7,.4,1.9,'GG|.G').st(-1.4,1.0,-1.0,'WW').st(.9,1.0,.6,'WW').st(-3.1,.4,.2,'GG|G.').cut()

@pic('P1263',40,38)
def _():
    s=Scene(yaw=0,pitch=8);N=lambda sh=(.3,.7):Mat('NB',share=sh,line='N')
    s.add(tube([(3.6,-3.4,0),(3.4,-1.6,0),(2.2,.6,0),(-.2,1.6,.1),(-2.2,1.3,.2)],.8,2.15,n=30),N())
    s.add(tube([(2.0,-1.9,.9),(1.2,-.5,1.0),(-.3,.2,1.1),(-2.2,-.1,1.3)],.55,1.25,n=20),Mat('W',line='N'))
    s.add(at(ell(2.2,2.05,1.9),-2.4,1.3,.3),N((.15,.85)));s.add(at(ell(1.8,.85,1.5),-2.7,-.1,.9),Mat('W',line='N'));s.add(at(ell(1.35,.62,.75),-4.7,.7,.5,rz=10),N((.2,.8)))
    s.add(at(ell(.95,1.7,.4),1.0,3.3,-.2,rz=-40),N());s.add(at(ell(.8,1.7,.45),-.6,-1.5,1.9,rz=-28),N())
    for x,a in((4.6,-55),(2.4,48)): s.add(at(ell(.95,1.7,.45),x,-4.6,0,rz=-a+180),N())
    s.add(at(ball(1.75),-4.3,4.6,.3),Mat('W',line='N',pattern=lambda Q:np.array([(0,-1,1)[int(k)%3] for k in np.floor((np.arctan2(Q[:,1]-4.6,Q[:,0]+4.3)+math.pi+.4)/(math.pi/3))]),subs=[Mat('R',line='N'),Mat('Y',line='N')]))
    return s
@hand('P1263')
def _(c): c.st(-2.7,1.6,2.0,EYE).st(-1.5,.7,2.0,'PP|PP').st(-.2,2.9,1.2,'SSSS|.SS.').st(-4.3,4.6,1.9,'NN|NN').cut()

if __name__=='__main__': main()
