from kit import *

@pic('P1314',38,40)
def _():
    s=Scene(yaw=-16,pitch=10)
    s.add(at(ell(4.6,.8,3.0),0,-5.3,0),Mat('G'));s.add(at(cyl(.55,5.2,.1),0,-.4,-.4),Mat('A'));s.add(at(cone(.75,.1,.5),0,5.2,-.4),Mat('A'))
    ar=lambda d,w:plate([(-w,.85),(w-.9,.85),(w,0),(w-.9,-.85),(-w,-.85)] if d>0 else [(w,.85),(-w+.9,.85),(-w,0),(-w+.9,-.85),(w,-.85)],.35,.12)
    for y,d,w,x,rz,m in((3.5,1,3.4,.9,6,'RP'),(1.2,-1,3.4,-1.0,-4,'NB'),(-1.1,1,2.9,.9,3,'Y')): s.add(at(ar(d,w),x,y,.5,rz=rz),Mat(m,share=(.35,.65)))
    for x,z in((-2.8,1.6),(2.8,1.8)): s.add(at(ell(1.05,.8,.8),x,-4.7,z),Mat('X') if 0 else Mat('G'))
    return s
@hand('P1314')
def _(c): c.st(.3,3.5,1.0,'WWWWWW').st(-.5,1.2,1.0,'WWWWWW').st(.3,-1.1,1.0,'WWWWW').st(-2.8,-4.5,2.6,'.W.|WYW|.W.').st(2.6,-4.7,2.8,'.P.|PYP|.P.').cut()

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

@pic('P1316',38,40)
def _():
    s=Scene(yaw=-20,pitch=10);h=lambda sh=(.4,.6):Mat('AO',share=sh)
    s.add(at(cone(2.3,1.7,1.6,.4),0,-2.7,0),Mat('R',pattern=lambda Q:np.where((np.sin(Q[:,0]*3.6)>.55)&(np.sin(Q[:,1]*3.6)>.55),0,-1),subs=[Mat('W')]))
    s.add(at(ell(2.7,2.4,2.1),0,1.6,-.3),h());s.add(at(ball(1.75),0,1.4,.9),Mat('Z'))
    for a in(-70,-42,-14,14,42,70): r=math.radians(a);s.add(at(ell(.55,1.3,.6),2.3*math.sin(r),1.6+2.2*math.cos(r),0,rz=-a),h())
    s.add(melt(.4,at(ell(1.9,1.0,.9),0,.1,1.6),at(ell(1.2,1.6,.8),0,-1.3,1.9)),h((.35,.65)));s.add(at(ball(.62),0,1.2,2.7),Mat('P'));s.add(at(cyl(2.12,.3,.1),0,-3.0,0),Mat('W'))
    s.add(at(ell(1.3,.4,.5),0,.5,2.55),h((.5,.5)))
    for x in(-1,1): s.add(at(cyl(.62,.7,.1),x*.95,-4.6,0),Mat('B'));s.add(at(ell(.95,.5,1.25),x*1.05,-5.3,.5),Mat('Y'))
    s.add(tube([(-1.7,-1.6,.3),(-2.8,-2.4,1.0),(-2.2,-3.2,1.8)],.6),Mat('R'));s.add(at(ball(.5),-2.0,-3.4,2.0),Mat('Z'));s.add(tube([(1.7,-1.6,.3),(3.0,-1.8,.9),(3.6,-1.2,1.6)],.6),Mat('R'));s.add(at(ball(.55),3.7,-1.0,1.9),Mat('Z'))
    s.add(cap((3.7,3.6,1.9),(3.7,-3.0,1.9),.28),Mat('A'));s.add(at(cone(1.35,.5,1.35,.1),3.7,-4.2,1.9),Mat('Y',pattern=lambda Q:np.where(np.mod(np.arctan2(Q[:,0]-3.7,Q[:,2]-1.9)*2.6,1)<.24,0,-1),subs=[Mat('O')]));s.add(at(cyl(.72,.3,.1),3.7,-2.9,1.9),Mat('R'))
    return s
@hand('P1316')
def _(c): c.eyes(.85,1.75,2.4,EYE3).cut()

@pic('P1317',42,38)
def _():
    s=Scene(yaw=-16,pitch=20);y=lambda:Mat('OY',share=(.4,.6))
    s.add(at(ell(3.3,2.9,3.0),0,.4,0),Mat('RP',share=(.6,.4)))
    s.add(at(lambda P:np.hypot(ln(P[:,[0,2]])-3.75,P[:,1]*1.0)-.95,0,-2.6,0),Mat('W'))
    s.add(at(cyl(3.75,.55,.15),0,-1.3,0),y())
    for i in range(8):
        a=2*math.pi*i/8+.2;x,z=3.7*math.sin(a),3.7*math.cos(a);s.add(tube([(x,-1.0,z),(x*1.12,.8,z*1.12),(x*.85,2.6,z*.85),(0,3.4,0)],.42,.36,n=18),y())
    s.add(at(ball(.85),0,4.1,0),y());s.add(at(box(.32,.95,.32,.08),0,5.5,0),y());s.add(at(box(.8,.32,.32,.08),0,5.6,0),y())
    for i in range(8): a=2*math.pi*i/8+.2;s.add(at(ball(.58),3.95*math.sin(a),-1.25,3.95*math.cos(a)),Mat('B' if i%2 else 'R'))
    return s
@hand('P1317')
def _(c):
    for a in(-64,-38,-12,14,40,66): r=math.radians(a+6);c.st(4.5*math.sin(r),-2.5,4.5*math.cos(r),'J|J')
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

@pic('P1320',37,36)
def _():
    s=Scene(yaw=-24,pitch=16);d=lambda sh=(.4,.6):Mat('JD',share=sh)
    for x in(-2.0,2.0):
        s.add(at(cone(1.9,1.35,1.9,.2),x,0,.8,rx=-90) if 0 else at(cone(1.35,1.95,2.1,.2),x,-.2,.6,rx=90),d());s.add(at(cyl(2.05,.45,.15,'z'),x,-.2,2.8),Mat('OY',share=(.4,.6)));s.add(at(ell(1.6,1.6,.35),x,-.2,3.2),Mat('BS',share=(.45,.55)))
        s.add(at(cyl(1.15,1.1,.15,'z'),x*.85,.2,-2.4),d());s.add(at(cyl(1.3,.35,.15,'z'),x*.85,.2,-3.4),Mat('Y'))
    s.add(at(box(1.0,.75,1.2,.2),0,.4,.3),d());s.add(at(cyl(.62,.7,.15,'z'),0,1.0,1.3),Mat('Y'))
    s.add(tube([(-3.6,.6,-1.0),(-5.4,2.2,-.6),(-3.6,4.6,-.4),(0,5.0,-.6),(3.6,4.4,-1.0),(5.0,2.2,-1.4),(3.6,.6,-1.4)],.36,n=40),Mat('A'))
    return s
@hand('P1320')
def _(c):
    for x in(-2.0,2.0): c.st(x-.5,.5,3.6,'WWW|WW.|W..')
    c.cut()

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

@pic('P1322',34,40)
def _():
    s=Scene(yaw=-14,pitch=10);r=lambda sh=(.45,.55):Mat('RP',share=(.72,.28))
    s.add(at(ball(3.0),0,-2.6,0),r());s.add(at(ball(2.2),0,1.8,.1),r());s.add(at(ell(1.6,1.5,.8),0,1.6,1.65),Mat('Z'))
    s.add(at(ball(.75),0,4.2,.1),Mat('Y'));s.add(at(torus(1.75,.42,'y'),0,.1,.1),Mat('W'))
    for x in(-1,1): s.add(at(ball(.95),x*2.9,-1.2,.6),r())
    s.add(at(cyl(1.5,.3,.1,'z'),0,-2.8,2.75,rx=8),Mat('Y'))
    s.add(at(ell(3.6,.45,2.6),0,-5.7,0),Mat('A'))
    lean(s,-9,9)
    return s
@hand('P1322')
def _(c):
    c.st(-.45,1.9,2.4,EYE3).st(1.05,1.75,2.4,EYE3).st(.35,.95,2.5,'E..E|.EE.').st(-.9,1.1,2.2,'PP').st(1.4,.85,2.2,'PP')
    c.st(-.45,-2.75,3.2,'..WWW..|WWWWWWW|WWBBBWW|WWBBBWW|WWBBBWW|WWWWWWW|..WWW..').cut()

@pic('P1323',42,40)
def _():
    s=Scene(yaw=-12,pitch=8)
    for x in(-1,1): s.add(at(plate([(-1.1,2.4),(1.1,2.4),(1.1,-2.6),(0,-1.7),(-1.1,-2.6)],.25,.05),x*1.7,-4.2,-.9,rz=x*18),Mat('NB',share=(.4,.6)))
    arms=[cap((0,.8,0),(4.1*math.sin(2*math.pi*i/5),.8+4.1*math.cos(2*math.pi*i/5),0),2.0,.95) for i in range(5)]
    s.add(melt(1.0,at(ell(2.9,2.9,1.9),0,.8,0),*arms),Mat('OYC',share=(.3,.57,.13)))
    s.add(at(STAR(1.1),-5.0,5.0,0),Mat('Y'));s.add(at(STAR(1.1),5.2,4.8,0),Mat('Y'))
    return s
@hand('P1323')
def _(c): c.eyes(1.25,1.2,2.0,'.JJJ.|JWWJJ|JWWJJ|JJJJJ|JJJJJ|.JJJ.').st(0,-.5,2.1,'J.....J|JJJJJJJ|.JRRRJ.|..JJJ..').eyes(2.6,.0,1.6,'PPP|PPP').cut()

if __name__=='__main__': main()
