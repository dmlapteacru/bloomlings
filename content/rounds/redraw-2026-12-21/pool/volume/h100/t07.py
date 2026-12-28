from kit import *

@pic('P1284',40,38)
def _():
    s=Scene(yaw=-14,pitch=12)
    for x in(-1,1):
        for i,(a,b,c_) in enumerate(((3.6,3.0,6.2),(4.3,1.1,6.4),(4.0,-.9,5.4),(2.8,-2.4,3.6))): s.add(tube([(x*1.6,-.6-.4*i,.2*i),(x*a,b,.3*i),(x*c_,(.4,-2.0,-3.9,-5.0)[i],.4*i)],.4,.34),Mat('V',line='J'))
    s.add(at(ell(2.9,2.6,2.5),0,-1.0,0),Mat('VH',share=(.45,.55),line='J'))
    s.add(at(cyl(2.35,.3,.12),0,1.5,0,rz=5),Mat('RP',share=(.4,.6),line='J'));s.add(at(cone(1.65,1.4,1.0,.2),-.1,2.7,0,rz=5),Mat('RP',share=(.4,.6),line='J'));s.add(at(cyl(1.68,.32,.1),0,2.05,0,rz=5),Mat('Y',line='J',noline=True))
    return s
@hand('P1284')
def _(c): c.st(-1.1,-.5,2.6,'.WWWW.|WWWWWW|WWJJWW|WWJJWW|WWWWWW|.WWWW.').st(1.1,-.5,2.6,'.WWWW.|WWWWWW|WWJJWW|WWJJWW|WWWWWW|.WWWW.').st(0,-2.3,2.5,'J.....J|.JJJJJ.|..W.W..').st(-2.1,-1.8,2.0,'PP').st(2.1,-1.8,2.0,'PP').st(-.1,2.9,1.6,'.W.|WYW|.W.').cut()

@pic('P1285',38,40)
def _():
    s=Scene(yaw=-8,pitch=10);pin=turned([(.9,-3.6),(1.15,-3.2),(1.6,-1.6),(1.45,-.2),(.75,1.4),(.68,1.9),(1.0,2.8),(.8,3.6),(.3,3.95)],.05)
    st=lambda y0:(lambda Q:np.where((np.abs(Q[:,1]-y0-1.25)<.26)|(np.abs(Q[:,1]-y0-1.95)<.24),0,-1))
    for x,y,z in((-3.6,.9,-1.6),(3.6,.9,-1.6),(0,1.6,-2.2)): s.add(at(pin,x,y,z),Mat('HW',share=(.3,.7),pattern=st(y),subs=[Mat('R')]))
    s.add(at(ball(2.5),1.6,-2.9,2.0),Mat('NB',share=(.4,.6)));s.add(at(pin,-2.4,-2.4,1.6,rz=68),Mat('HW',share=(.3,.7)))
    return s
@hand('P1285')
def _(c): c.st(1.5,-2.2,4.5,'JJ.JJ|JJ.JJ|.....|..JJ.|..JJ.').st(.3,-1.3,3.8,'SSS|SS.').cut()

@pic('P1286',38,40)
def _():
    s=Scene(yaw=-16,pitch=8);m=lambda sh=(.35,.65):Mat('NB',share=sh)
    s.add(at(torus(1.05,.42,'z'),0,4.7,0),m());s.add(at(box(.6,4.2,.5,.2),0,-.2,0),m());s.add(at(box(2.6,.5,.5,.25),0,2.4,0),m());
    for x in(-1,1): s.add(at(ball(.7),x*2.8,2.4,0),m())
    s.add(tube([(-4.2,-1.2,0),(-3.4,-3.6,0),(0,-5.0,0),(3.4,-3.6,0),(4.2,-1.2,0)],.72,n=30),m())
    for x in(-1,1): s.add(at(plate([(-1.35,-.5),(1.35,-.5),(0,1.7)],.35,.15),x*4.3,-.9,0,rz=-x*12),m())
    s.add(tube([(1.2,4.9,.3),(2.6,3.6,.9),(-.6,1.2,1.1),(-1.9,-.2,.6),(.9,-1.6,1.1),(2.2,-2.6,.8),(1.6,-4.2,1.3)],.36,n=40),Mat('AZ',share=(.4,.6)))
    s.add(at(STAR(1.35),-2.4,-4.2,1.4,rx=-10,rz=14),Mat('OY',share=(.4,.6)));s.add(at(ell(1.05,.95,.5),3.0,-4.4,1.3),Mat('P'))
    return s
@hand('P1286')
def _(c): c.st(3.0,-4.5,1.9,'W.W.W|W.W.W|.WWW.').cut()

@pic('P1287',39,38)
def _():
    s=Scene(yaw=-26,pitch=20)
    s.add(at(ell(1.9,.9,1.6),0,2.0,0),Mat('W'));s.add(at(ball(.62),0,1.7,1.6),Mat('J'))
    for x,z in((-3.7,2.6),(3.7,2.6),(-3.7,-2.6),(3.7,-2.6)):
        s.add(cap((0,2.1,0),(x,2.4,z),.36),Mat('D'));s.add(at(cyl(.55,.6,.1),x,2.6,z),Mat('D'));s.add(at(cyl(1.75,.14,.05),x,3.4,z),Mat('BS',share=(.3,.7)))
    for x in(-1.1,1.1): s.add(cap((x,1.4,.2),(x*1.1,-.8,.2),.2),Mat('D',small=True))
    s.add(at(box(2.3,1.7,1.9,.12),0,-2.6,.2),Mat('AZ',share=(.4,.6)));s.add(at(box(.5,1.75,1.95,.05),0,-2.6,.2),Mat('R',noline=True));s.add(at(box(2.35,1.75,.45,.05),0,-2.6,.2),Mat('R',noline=True))
    for x in(-1,1): s.add(at(ell(.95,.5,.5),x*.85,-.75,.2,rz=x*24),Mat('R'))
    return s
@hand('P1287')
def _(c): c.st(0,1.7,2.2,'W').st(1.4,-3.3,2.2,'EE|EE').cut()

@pic('P1288',42,38)
def _():
    s=Scene(yaw=26,pitch=12);g=lambda sh=(.35,.65):Mat('BS',share=sh)
    s.add(at(ell(3.0,2.5,2.2),1.0,-.4,0),g());s.add(at(ell(2.0,2.0,1.9),-2.5,1.2,.2),g((.2,.8)))
    s.add(tube([(-3.9,.7,.6),(-4.9,-.6,.8),(-4.9,-2.4,.9),(-5.8,-3.2,.9)],.78,.5),g());s.add(at(ell(1.45,1.75,.4),-1.0,1.4,1.7,ry=20),Mat('RP',share=(.35,.65)))
    for x,z in((-1.0,1.1),(3.0,1.1),(-.6,-1.1),(3.4,-1.1)): s.add(at(cyl(.95,1.2,.25),x,-3.0,z),g());s.add(at(cyl(1.02,.32,.1),x,-3.9,z),Mat('Y'))
    s.add(at(box(1.5,.35,2.35,.2),1.3,1.9,0),Mat('RP',share=(.5,.5)));s.add(at(box(1.35,1.2,.3,.2),1.3,.8,2.05),Mat('RP',share=(.5,.5)))
    s.add(cap((1.4,2.2,0),(1.4,3.6,0),.3),Mat('Y'))
    for x in(-1,1): s.add(at(torus(.85,.36,'z'),1.4+x*1.05,4.5,0),Mat('Y'))
    for x,y in((3.4,.6),(3.4,-1.3),(-.6,-1.4)): s.add(at(ball(.3),x,y,1.95),Mat('Y',noline=True))
    return s
@hand('P1288')
def _(c): c.st(-3.2,1.7,2.0,EYE).st(-3.4,.4,2.1,'PP').st(1.3,.8,2.5,'.Y.|YYY|.Y.').cut()

@pic('P1289',38,40)
def _():
    s=Scene(yaw=-22,pitch=8)
    s.add(at(cone(2.2,1.6,1.7,.3),0,-2.4,0),Mat('W',pattern=lambda Q:np.where(np.mod(Q[:,1],1.1)<.5,0,-1),subs=[Mat('R')]));s.add(at(ell(2.35,2.0,1.9),0,1.0,.3),Mat('Z'))
    s.add(melt(.4,at(ell(3.3,.75,1.6),0,2.7,.1),at(ell(2.0,1.3,1.4),0,3.4,.0)),Mat('J',line='J'));s.add(tube([(-3.0,2.65,1.3),(0,2.2,2.0),(3.0,2.65,1.3)],.22),Mat('Y',noline=True))
    s.add(melt(.4,at(ell(1.9,.9,.9),0,-.4,1.3),at(ell(1.1,1.1,.8),0,-1.0,1.4)),Mat('O'));s.add(at(ball(.55),0,.8,2.3),Mat('P'))
    for x in(-1,1): s.add(at(cyl(.75,1.0,.2),x*.95,-4.6,0),Mat('N'));s.add(at(ell(.95,.5,1.2),x*1.0,-5.4,.5),Mat('J',line='J'))
    s.add(at(cyl(2.0,.35,.1),0,-3.6,0),Mat('E'))
    s.add(tube([(-1.7,-1.2,.3),(-3.0,-1.4,1.0),(-3.2,.3,1.9)],.62),Mat('W'));s.add(at(ball(.6),-3.2,.6,2.1),Mat('Z'))
    a=np.array([-2.0,.9,2.4]);b=np.array([-6.0,2.4,2.4]);s.add(cap(a,b,.42,.75),Mat('Y'));s.add(cap(b*.55+a*.45,b,.72,.85),Mat('Y'))
    s.add(tube([(1.7,-1.2,.3),(2.8,-2.2,.8),(1.9,-3.1,1.4)],.62),Mat('W'));s.add(at(ball(.55),1.8,-3.1,1.7),Mat('Z'))
    return s
@hand('P1289')
def _(c): c.st(.95,1.35,2.1,'JJJJ|JJJJ|.JJ.').st(-.95,1.35,2.1,EYE2).st(0,3.4,1.4,'.WWW.|WJWJW|WWWWW|.W.W.').st(0,-.2,2.3,'RRR').cut()

@pic('P1290',38,38)
def _():
    s=Scene(yaw=-26,pitch=20);t=lambda sh=(.4,.6):Mat('MT',share=sh)
    s.add(at(box(3.4,1.0,2.9,.2),0,-3.6,0),t());s.add(at(box(2.7,.55,.3,.1),0,-3.6,2.9),Mat('Y'))
    s.add(at(both(box(3.1,2.0,2.4,.25),at(box(6,3.0,4),0,-.8,2.0,rx=-36)),0,-.9,-.2),t());s.add(at(box(2.7,1.15,.8,.2),0,2.4,-1.4),t());s.add(at(box(2.15,.75,.2,.1),0,2.4,-.6),Mat('W'))
    s.add(at(box(1.0,1.6,.12,.05),1.2,4.6,-1.6,rx=-10),Mat('C'));s.add(at(ball(.4),0,-3.5,3.3),Mat('R'))
    return s
@hand('P1290')
def _(c):
    c.st(0,2.4,-.3,'WWWWWWWWW|WRRWYYWBB|WRRWYYWBB|WWWWWWWWW').st(1.2,5.1,-1.4,'EEE|...|EEE').cut()
    for j,k in enumerate('BCR'):
        for i in range(4): c.put(19+3*j,5+4*i,(k if i<3 else 'Y')*2+'|'+(k if i<3 else 'Y')*2)

@pic('P1291',38,40)
def _():
    s=Scene(yaw=-14,pitch=8)
    for x0,x1,y1 in((-.7,-3.0,1.6),(0,0,3.0),(.7,3.0,1.4)): s.add(tube([(x0,-5.0,0),((x0+x1)/2,-1.6,0),(x1,y1-1.0,0)],.36),Mat('G'))
    for x,a,l in((-1.8,26,2.6),(1.9,-28,2.4),(-.9,12,2.8),(1.1,-12,2.7)): s.add(at(ell(.7,l,.3),x*1.2,-2.4,.3,rz=a),Mat('G'))
    for x,y,m in((-3.0,2.0,'VH'),(0,3.6,'NB'),(3.0,1.8,'VH')):
        for a in(-24,24): s.add(at(ell(.75,1.35,.5),x-math.sin(math.radians(a))*1.3,y+1.3,-.1,rz=a),Mat(m,share=(.45,.55)))
        for a in(-62,62): s.add(at(ell(.85,1.5,.5),x+(1.25 if a>0 else -1.25),y-.55,.5,rz=a+180),Mat(m,share=(.35,.65)))
        s.add(at(ell(1.0,1.45,.5),x,y-.9,1.0),Mat(m,share=(.25,.75)));s.add(at(ell(.32,.75,.3),x,y-.45,1.5),Mat('Y',noline=True))
    s.add(at(cone(.9,1.7,1.0,.2),0,-4.3,.4),Mat('P'));s.add(at(cyl(1.35,.3,.1),0,-4.2,.4),Mat('R'))
    return s
@hand('P1291')
def _(c): c.st(0,-4.1,2.0,'RR...RR|RRR.RRR|RRRRRRR|.RR.RR.').cut()

@pic('P1292',38,40)
def _():
    s=Scene(yaw=-28,pitch=20)
    s.add(at(box(3.2,2.3,3.0,.15),0,-2.4,0),Mat('BS',share=(.35,.65)));s.add(at(box(3.5,.7,3.3,.15),0,.2,0),Mat('BS',share=(.35,.65)))
    s.add(at(box(.75,2.35,3.05,.05),0,-2.4,0),Mat('RP',share=(.4,.6),noline=True));s.add(at(box(3.25,2.35,.75,.05),0,-2.4,0),Mat('RP',share=(.4,.6),noline=True));s.add(at(box(.75,.75,3.35,.05),0,.2,0),Mat('RP',share=(.4,.6)));s.add(at(box(3.55,.75,.75,.05),0,.2,0),Mat('RP',share=(.4,.6)))
    for x in(-1,1):
        s.add(at(cut(ell(1.9,1.35,1.0),at(ell(1.0,.6,2),x*.2,.05,0)),x*1.9,2.2,.2,rz=x*22),Mat('RP',share=(.35,.65)));s.add(at(box(.6,1.4,.3,.15),x*1.3,.9,2.4,rz=x*28,rx=-20),Mat('RP',share=(.35,.65)))
    s.add(at(ball(.85),0,1.7,.6),Mat('R'))
    return s
@hand('P1292')
def _(c):
    for x,y in((-2.0,-1.2),(-2.2,-3.4),(1.9,-1.4),(2.1,-3.6)): c.st(x,y,3.1,'.Y.|YYY|.Y.')
    for z,y in((-1.6,-1.6),(1.7,-3.0)): c.st(3.3,y,z,'Y|Y')
    c.cut()

@pic('P1293',39,38)
def _():
    s=Scene(yaw=24,pitch=12);r=lambda sh=(.4,.6):Mat('RO',share=sh)
    pr=[(2.9,-2.6),(3.0,-.6),(2.4,1.0),(1.5,2.4),(.7,3.8),(.1,4.8)];sh=turned(pr,.1)
    L=local(1.6,.6,-.6,rz=-34,rx=-10);s.add(at(sh,1.6,.6,-.6,rz=-34,rx=-10),Mat('YC',share=(.4,.6),pattern=lambda Q:np.where(np.mod(L(Q)[:,1]+.25*np.arctan2(L(Q)[:,0],L(Q)[:,2]),1.5)<.42,0,-1),subs=[Mat('P')]))
    s.add(at(ell(1.9,1.6,1.6),-1.9,-2.0,.6),r())
    for x,z in((-2.6,.2),(-1.5,1.3)): s.add(cap((x,-1.0,z+.4),(x-.3,.9,z+.6),.3),r());s.add(at(ball(.72),x-.35,1.2,z+.7),Mat('W'))
    for z,x,k in((2.4,-3.4,1.25),(-.9,-4.4,1.0)): s.add(cap((-2.0,-2.6,z*.5),(x,-3.0,z),.55),r());s.add(at(ell(1.35*k,1.0*k,.8*k),x-.9,-2.8,z+.2,rz=20),r());s.add(at(ell(.8*k,.4*k,.6*k),x-1.5,-1.9,z+.3,rz=-30),r())
    for i,(x,z) in enumerate(((-1.0,2.6),(.3,2.7),(1.5,2.6))): s.add(tube([(x*.6-.6,-2.8,1.2),(x,-2.9,z),(x+.1,-4.5,z+.5)],.42,.3),r())
    s.add(at(ell(5.6,.5,3.6),0,-4.7,.4),Mat('A'))
    return s
@hand('P1293')
def _(c): c.st(-2.95,1.2,1.6,'JJ|JJ').st(-1.85,1.2,2.7,'JJ|JJ').st(-2.3,-2.2,2.3,'J..J|.JJ.').cut()

if __name__=='__main__': main()
