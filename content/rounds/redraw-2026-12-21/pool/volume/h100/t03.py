from kit import *

@pic('P1244',42,36)
def _():
    s=Scene(yaw=30,pitch=12)
    sp=lambda Q:np.where((np.sin(Q[:,0]*2.6+1)*np.sin(Q[:,1]*2.6)*np.sin(Q[:,2]*2.2+.6)>.42)&(Q[:,1]>-2.2),0,-1)
    f=lambda sh=(.3,.7),p=None:Mat('OY',share=sh,pattern=p,subs=[Mat('A')])
    s.add(at(ell(3.3,1.9,1.7),1.2,-1.2,0),f(p=sp));s.add(at(ell(1.6,1.9,1.6),-1.2,-.8,0),f(p=sp))
    s.add(at(ell(2.3,2.0,1.9),-2.6,1.6,.7,ry=-40),f())
    for z in(-1,1): s.add(at(ell(.75,.8,.45),-2.6-.6*z+.3,3.3,.7+1.5*z*.8,ry=-40),f())
    s.add(at(ell(1.2,.85,.95),-4.0,.85,2.3,ry=-40),Mat('C'))
    for x,z in((-1.6,1.1),(3.2,1.1),(-1.0,-1.1),(3.8,-1.1)): s.add(at(ell(.85,1.5,.8),x,-3.1,z),f());s.add(at(ell(1.05,.5,.95),x-.25,-4.3,z+.1),Mat('C'))
    s.add(tube([(4.2,-.6,0),(5.4,.4,0),(5.6,1.8,0)],.55,.7),f(p=lambda Q:np.where(Q[:,1]>1.0,0,-1)))
    return s
@hand('P1244')
def _(c):
    c.st(-4.3,2.0,2.3,EYE).st(-2.6,2.0,3.0,EYE).st(-4.4,1.25,3.2,'JJJ|.J.').st(-4.75,-.35,2.9,'EWWE|EWWE|EWWE|EWWE|.EE.').st(-3.3,-.35,3.1,'EWWE|EWWE|EWWE|EWWE|.EE.').st(-2.0,.8,2.8,'PP|PP').cut()

@pic('P1245',34,39)
def _():
    s=Scene(yaw=-28,pitch=12);w=lambda sh=(.4,.6):Mat('ZC',share=sh)
    s.add(at(box(2.1,3.4,2.1,.1),0,-1.6,0),w());s.add(at(box(2.6,.35,2.6,.1),0,-5.0,0),Mat('X'));s.add(at(box(2.5,.3,2.5,.1),0,1.7,0),Mat('X'))
    s.add(at(box(2.2,1.6,2.2,.1),0,3.0+.3,0),w());s.add(at(box(2.6,.25,2.6,.1),0,4.9,0),Mat('X'))
    pyr=lambda P:np.maximum((np.maximum(np.abs(P[:,0]),np.abs(P[:,2]))/2.7+P[:,1]/3.4-1)*1.9,-P[:,1])
    s.add(at(pyr,0,5.1,0),Mat('NB',share=(.45,.55)));s.add(at(ball(.45),0,8.6,0),Mat('Y'))
    s.parts=[((lambda P,f=f:f(P*1.28+np.array([0,1.8,0]))/1.28),m,sh) for f,m,sh in s.parts]
    return s
@hand('P1245')
def _(c):
    q=lambda x,y,z:(x/1.28,(y-1.8)/1.28,z/1.28)
    c.st(*q(0,3.3,2.2),'..EEEE..|.EWWWWE.|EWWEWWWE|EWWEWWWE|EWWEEEWE|EWWWWWWE|.EWWWWE.|..EEEE..')
    c.st(*q(2.2,3.3,0),'.EEE.|EWWWE|EWEWE|EWEWE|EWEEE|EWWWE|.EEE.')
    c.st(*q(0,-3.6,2.2),'.EEEE.|EAAAAE|EAAAAE|EAAAYE|EAAAAE|EAAAAE')
    c.st(*q(0,-.3,2.2),'.EE.|EYYE|EYYE|EYYE|EEEE');c.st(*q(2.2,-.3,0),'.E.|EYE|EYE|EYE|EEE');c.st(*q(2.2,-3.2,0),'.E.|EYE|EYE|EYE|EEE');c.cut()

@pic('P1246',40,38)
def _():
    s=Scene(yaw=30,pitch=14);r=lambda:Mat('RP',share=(.72,.28))
    s.add(at(box(4.4,2.9,1.9,.45),0,.5,0),r());s.add(at(box(4.45,.3,1.95,.1),0,.55,0),Mat('W',noline=True))
    for x in(-2.9,-.9,1.1,3.1): s.add(at(box(.82,.72,.2,.1),x,2.0,1.85),Mat('S'))
    for x in(-2.9,-.9,1.1): s.add(at(box(.82,.68,.2,.1),x,-.65,1.85),Mat('S'))
    s.add(at(box(.7,1.25,.2,.1),3.2,-1.1,1.85),Mat('Y'))
    for y in(2.0,-.6): s.add(at(box(.2,.75,1.5,.1),-4.35,y,0),Mat('S'))
    for z in(-1.2,1.2): s.add(at(ball(.42),-4.5,-1.85,z),Mat('Y'))
    for x in(-2.4,2.0): s.add(at(cyl(1.15,.35,.1,'z'),x,-2.6,1.7),Mat('J',line='J'));s.add(at(cyl(.5,.2,.05,'z'),x,-2.6,2.1),Mat('X',noline=True))
    s.add(at(box(4.3,.3,1.8,.1),0,-2.5,0),Mat('J'))
    return s
@hand('P1246')
def _(c):
    for x in(-2.4,2.0): c.st(x,-2.6,2.4,'XX|XX')
    c.cut()

@pic('P1247',38,38)
def _():
    s=Scene(yaw=-20,pitch=10);m=lambda sh=(.3,.7):Mat('XW',share=sh)
    s.add(at(ell(2.35,2.3,2.2),0,2.0,.2),m((.4,.6)));s.add(at(box(.22,2.0,2.3,.2),0,2.3,.25),Mat('Y',noline=True))
    s.add(at(box(1.9,.5,.5,.2),0,1.9,2.0),Mat('J'))
    s.add(tube([(0,4.2,.6),(.3,5.4,0),(1.8,5.6,-.8),(3.0,4.4,-1.2),(3.1,3.0,-1.2)],.8,.6),Mat('RP',share=(.5,.5)))
    s.add(at(ell(1.9,1.9,1.5),0,-1.5,0),m());s.add(at(box(1.9,.32,1.5,.2),0,-2.6,.1),Mat('A'))
    for x in(-1,1): s.add(at(ell(.85,1.35,.9),x*.95,-3.9,.2),m());s.add(at(ell(1.0,.55,1.3),x*1.05,-5.0,.7),Mat('X'));s.add(at(ball(.95),x*2.05,-.5,.2),m());
    s.add(cap((2.1,-.8,.3),(3.0,-1.9,1.3),.6),m());s.add(at(ball(.62),3.1,-2.0,1.6),Mat('A'))
    s.add(at(box(.36,3.0,.2,.1),3.1,1.6,1.6),Mat('W'));s.add(at(box(1.15,.3,.35,.1),3.1,-1.2,1.6),Mat('Y'));s.add(at(ball(.42),3.1,-3.0,1.6),Mat('Y'))
    sh=plate([(-1.75,1.7),(1.75,1.7),(1.75,-.4),(0,-2.4),(-1.75,-.4)],.3,.15)
    s.add(at(sh,-2.2,-2.0,2.2),Mat('B'))
    return s
@hand('P1247')
def _(c): c.st(-.95,1.9,2.6,'WW|WW').st(.95,1.9,2.6,'WW|WW').st(-2.2,-2.0,2.6,'.YY.|.YY.|YYYY|YYYY|.YY.|.YY.|.YY.').cut()

@pic('P1248',39,34)
def _():
    s=Scene(yaw=28,pitch=16);y=lambda sh=(.35,.65):Mat('OY',share=sh)
    hull=both(at(ell(5.2,2.2,2.0),0,-.9,0),at(box(6,1.6,3),0,-1.4,0));s.add(hull,y());s.add(at(ell(5.3,.35,2.15),0,-1.4,0),Mat('J'))
    s.add(at(ell(2.7,1.15,1.35),-2.2,.7,0,rz=12),y((.3,.7)));s.add(at(box(2.1,.55,.85,.4),2.0,.9,0),Mat('J'))
    s.add(at(box(.5,1.0,.7,.3),-.9,1.7,0,rz=-20),Mat('J'));s.add(cap((-1.0,2.7,-1.7),(-1.0,2.7,1.7),.3),Mat('X'));
    for z in(-1.8,1.8): s.add(cap((-1.0,2.7,z*.75),(-.9,2.7,z*1.15),.42),Mat('J'))
    s.add(at(ell(5.8,.8,3.2),0,-3.0,0),Mat('NB',share=(.3,.7),line='N'))
    for x,yy,z,r in((-5.4,-2.1,1.0,1.0),(-4.3,-2.4,2.3,.85),(5.2,-1.6,.6,1.1),(5.9,-.4,.2,.7),(4.6,-2.4,2.0,.85)): s.add(at(ball(r),x,yy,z),Mat('SW',share=(.4,.6),line='N'))
    return s
@hand('P1248')
def _(c): c.st(-3.2,1.3,1.0,'SSSS|.SSS').st(-1.6,-.7,2.0,'WWWWWW|.WWWWW').cut()

@pic('P1249',30,40)
def _():
    s=Scene(yaw=-20,pitch=8)
    b=cut(both(at(box(2.7,4.0,1.1,.55),0,1.2,0),at(join(at(cyl(2.7,2,.0,'z'),0,2.5,0),at(box(2.7,3.0,2),0,-.2,0)),0,0,0)),at(ball(1.15),2.9,4.6,0),at(ball(1.0),1.6,5.5,0))
    s.add(b,Mat('EA',share=(.0,1.0)) if 0 else Mat('RP',share=(.3,.7)));s.add(cut(at(box(2.45,3.6,.9,.4),0,1.2,0),at(ball(1.0),3.0,4.8,0)),Mat('C'))
    s.add(at(box(.75,1.9,.4,.35),0,-4.2,0),Mat('ZC',share=(.4,.6)))
    return s
@hand('P1249')
def _(c):
    c.eyes(1.15,1.2,1.1).st(0,.2,1.1,'J....J|.JJJJ.|..RR..').eyes(1.9,.3,1.1,'RR|RR')
    for x,y,k in((-1.6,3.4,'YY'),(.2,4.1,'WW'),(1.1,2.9,'Y|Y'),(-.5,2.9,'S|S'),(-1.7,-1.5,'S|S'),(.1,-1.6,'YY'),(1.6,-1.3,'W|W'),(-.9,-2.1,'WW'),(1.0,-2.2,'SS'),(-1.9,2.3,'W|W'),(-.9,4.6,'SS'),(1.9,1.9,'SS')): c.st(x,y,1.1,k)
    c.cut()

@pic('P1250',36,38)
def _():
    s=Scene(yaw=-26,pitch=14)
    st=lambda k,o=0:(lambda Q:np.where((np.floor(Q[:,0]/k+o)+np.floor(Q[:,2]/k+o))%2==0,0,-1))
    s.add(at(box(2.7,1.5,1.9,.15),0,-2.1,0),Mat('R',pattern=lambda Q:np.where(np.where(Q[:,2]>1.85,np.floor(Q[:,0]/.78),np.floor(Q[:,2]/.78))%2==0,0,-1),subs=[Mat('W')]))
    s.add(at(box(2.9,.28,2.1,.1),0,-.45,0),Mat('Y'));s.add(at(box(2.5,1.4,1.7,.1),0,1.1,0),Mat('S'))
    for x,y,z,r in((-1.4,.3,1.6,.75),(0,.5,1.75,.85),(1.4,.3,1.6,.75),(-.6,1.1,1.55,.6),(.8,1.1,1.55,.65),(2.3,.4,.3,.75),(2.2,.4,-1.0,.6)): s.add(at(ball(r),x,y,z),Mat('C',noline=True))
    s.add(at(box(2.9,.25,2.1,.1),0,2.65,0),Mat('Y'))
    s.add(at(cone(3.6,.9,.95,.1),0,3.75,0,ry=45),Mat('R',pattern=lambda Q:np.where(np.floor((np.arctan2(Q[:,2],Q[:,0])+.2)/(math.pi/7))%2==0,0,-1),subs=[Mat('W')]))
    s.add(at(ball(.6),0,5.0,0),Mat('Y'))
    s.add(at(cyl(1.5,.3,.1,'z'),-.6,-3.9,2.1),Mat('A'));s.add(at(cyl(1.0,.2,.05,'z'),-.6,-3.9,2.4),Mat('Y'));s.add(at(cyl(.4,.3,.05,'z'),-.6,-3.9,2.5),Mat('A'))
    s.add(at(cyl(1.5,.3,.1,'z'),1.9,-3.9,-1.8),Mat('A'));s.add(cap((2.7,-1.2,0),(4.3,-.7,0),.3),Mat('A'))
    return s
@hand('P1250')
def _(c):
    for x,y,z in((-1.9,.4,2.0),(-1.1,.9,2.2),(-.2,.1,2.4),(.5,1.1,2.2),(1.2,.3,2.2),(-1.2,0,2.2),(1.9,.7,1.9),(-.4,1.4,1.9),(.6,.5,2.4),(2.6,.5,.2),(2.6,.7,-1)): c.st(x,y,z,'YY|.Y')
    c.cut()

@pic('P1251',40,38)
def _():
    s=Scene(yaw=26,pitch=12);J=Mat('X')
    sp=lambda Q:np.where(np.sin(Q[:,0]*3.1)*np.sin(Q[:,1]*3.1+.5)*np.sin(Q[:,2]*2.3+.9)>.38,0,-1)
    w=lambda p=None:Mat('CW',share=(.35,.65),pattern=p,subs=[J])
    s.add(melt(1.0,at(ell(3.1,2.3,2.2),.6,-.8,0),at(ell(1.5,2.2,1.4),-1.8,1.0,0,rz=20)),w(sp));s.add(at(ball(1.5),-2.2,3.0,.1),w())
    for a,k in((60,0),(35,1),(10,2)): s.add(at(ell(.75,1.9,.5),3.4+.3*k,.9-.6*k,0,rz=-a+8),Mat('X' if k!=1 else 'W'))
    s.add(at(cone(.55,.08,.65),-3.9,2.8,.2,rz=88),Mat('O'))
    for x,y in((-2.9,4.4),(-2.2,4.8),(-1.5,4.5)): s.add(at(ball(.62),x,y,.1),Mat('R'))
    s.add(at(ell(.42,.75,.35),-3.5,1.7,.5),Mat('R'))
    s.add(at(ell(1.7,1.15,.5),1.2,-.6,2.0,rz=-15),Mat('W'))
    s.add(at(ell(4.6,1.0,3.0),.4,-3.7,0),Mat('AY',share=(.6,.4)))
    s.add(at(ell(1.35,1.65,1.3),-2.6,-2.3,2.7,rz=12),Mat('OY',share=(.35,.65)))
    return s
@hand('P1251')
def _(c): c.st(-2.6,3.2,1.5,EYE3).st(-3.0,-1.6,3.9,'WW|W.|W.').cut()

@pic('P1252',40,38)
def _():
    s=Scene(yaw=-14,pitch=8)
    arms=[cap((0,0,0),(4.6*math.sin(2*math.pi*i/5),4.6*math.cos(2*math.pi*i/5),0),1.75,.8) for i in range(5)]
    s.add(melt(.9,ell(2.6,2.6,1.7),*arms),Mat('OY',share=(.42,.58)))
    for i in range(5):
        for r in(3.2,4.5): a=2*math.pi*i/5;s.add(at(ball(.42),r*math.sin(a),r*math.cos(a),1.25-.12*r+.2),Mat('R',noline=True))
    for x in(-1,1): s.add(at(ell(1.25,.95,.35),x*1.35,.75,1.75),Mat('NB',share=(.5,.5)))
    s.add(at(box(.7,.22,.2,.1),0,1.0,1.9),Mat('E'))
    return s
@hand('P1252')
def _(c): c.eyes(1.6,1.0,2.1,'WW|W.',x2=1.1).st(.05,-.75,1.8,'J.....J|JJJJJJJ|.JRRRJ.|..JJJ..').eyes(2.05,-.55,1.6,'PP|PP').cut()

@pic('P1253',38,36)
def _():
    s=Scene(yaw=-24,pitch=14);t=lambda sh=(.4,.6):Mat('MT',share=sh)
    s.add(at(both(at(box(3.6,2.5,1.9,.5)),at(box(3.9,2.7,1.9,.3),0,-.4,0)),0,-1.6,0),t());s.add(at(box(3.3,.45,1.3,.3),0,1.1,0),Mat('Y'))
    s.add(tube([(-1.5,1.4,0),(-1.4,2.9,0),(0,3.3,0),(1.4,2.9,0),(1.5,1.4,0)],.42),Mat('A'))
    s.add(at(cyl(1.5,.2,.1,'z'),.1,-1.7,1.95),Mat('W'))
    s.add(tube([(-3.0,1.3,1.4),(-3.6,.2,2.0),(-3.3,-2.0,2.4),(-2.4,-3.4,2.8),(-1.0,-3.9,3.1)],.32),Mat('X'));s.add(at(cyl(.95,.3,.1,'z'),-.4,-3.9,3.3),Mat('X'))
    for x in(-2.0,2.2): s.add(at(box(.45,.6,.25,.1),x,.75,1.6),Mat('Y'))
    return s
@hand('P1253')
def _(c): c.st(.1,-1.7,2.2,'.RR.RR.|RPRRRRR|RRRRRRR|.RRRRR.|..RRR..|...R...').st(-.4,-3.9,3.7,'WWW|WWW|WWW').cut()

if __name__=='__main__': main()
