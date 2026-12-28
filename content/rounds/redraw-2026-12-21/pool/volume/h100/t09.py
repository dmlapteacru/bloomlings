from kit import *

@pic('P1304',38,40)
def _():
    s=Scene(yaw=-20,pitch=14)
    s.add(at(box(4.6,.28,3.2,.12),0,-4.7,0),Mat('C'))
    s.add(at(turned([(2.6,-1.9),(2.75,-1.2),(2.5,.4),(1.5,1.4),(1.3,1.9)],.2),-.3,-2.5,0),Mat('NB',share=(.45,.55),pattern=lambda Q:np.where(np.abs(Q[:,1]+1.5)<.24,0,-1),subs=[Mat('Y')]));s.add(at(cyl(1.75,.35,.15),-.3,-.4,0),Mat('Y'))
    a=np.array([-.1,-.3,.1]);b=np.array([3.6,6.0,.1]);d=(b-a)/np.linalg.norm(b-a);rz=-math.degrees(math.atan2(d[0],d[1]))
    s.add(cap(a,b,.2,.14),Mat('E',small=True))
    m=a+d*4.7;s.add(cut(at(ell(1.35,3.2,.35),*m,rz=rz),at(box(.7,.5,1),m[0]+1.2,m[1]-1.6,0,rz=rz+30),at(box(.7,.4,1),m[0]-1.5,m[1]+.2,0,rz=rz-30)),Mat('RP',share=(.4,.6)))
    return s
@hand('P1304')
def _(c):
    for t in range(0,18): x=.9+t*.2;c.st(x,-.3+(x+.1)*1.70+.9,.5,'W')
    c.st(-1.6,-1.6,2.2,'SSS|SS.').st(2.9,-4.4,2.6,'NNN|.N.').st(-3.4,-4.4,2.6,'NNNN').cut()

@pic('P1305',37,38)
def _():
    s=Scene(yaw=-22,pitch=10)
    fr=both(at(ell(4.3,2.9,1.6)),at(box(4.2,2.7,1.2,.6)));nose=at(ell(1.25,1.2,1.4),0,-2.2,.3)
    s.add(at(cut(melt(.4,fr,nose),at(ell(1.75,1.75,3),-1.85,.35,1.5),at(ell(1.75,1.75,3),1.85,.35,1.5)),0,0,0),Mat('OY',share=(.35,.65)))
    for x in(-1.85,1.85): s.add(at(ell(1.95,1.9,.5),x,.35,.5),Mat('BS',share=(.4,.6)))
    s.add(at(box(.9,.75,2.2,.3),4.4,.3,-1.6),Mat('J'));s.add(at(box(.9,.75,1.6,.3),-4.4,.3,-1.2),Mat('J'))
    s.add(tube([(1.4,-3.6,1.4),(3.6,-4.0,1.0),(5.2,-2.6,.6),(5.5,.6,.2),(5.4,4.6,0)],.62,n=34),Mat('RP',share=(.5,.5)));s.add(at(cyl(.75,.65,.15),5.4,4.9,0),Mat('W'));s.add(at(ell(1.0,.6,.6),.8,-3.7,1.6),Mat('J'))
    return s
@hand('P1305')
def _(c): c.st(-2.4,1.0,1.2,'WWW|WW.|W..').st(1.3,1.0,1.2,'WWW|WW.|W..').st(-4.6,-3.4,1,'.SS.|SWSS|SSSS|.SS.').st(-5.4,-1.8,1,'SS|SS').cut()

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

@pic('P1307',40,40)
def _():
    s=Scene(yaw=-24,pitch=14)
    aw=lambda Q:np.where(np.floor((Q[:,0]+8)/1.15)%2==0,0,-1)
    s.add(at(box(3.6,.3,2.4,.1),0,-4.9,0),Mat('A'));s.add(at(box(3.3,1.0,.6,.1),0,-3.6,1.4),Mat('AZ',share=(.4,.6)));s.add(at(box(3.4,.22,1.0,.1),0,-2.5,1.5),Mat('A'))
    s.add(at(box(3.2,3.2,.2,.05),0,-1.4,-1.8),Mat('Z'));
    for x in(-3.2,3.2): s.add(cap((x,-4.8,2.0),(x,2.0,2.0),.26),Mat('A'));s.add(cap((x,-4.8,-1.8),(x,2.0,-1.8),.26),Mat('A'))
    s.add(at(box(3.9,.35,2.9,.1),0,2.6,.3,rx=22),Mat('W',pattern=aw,subs=[Mat('G')]));
    for i in range(7): s.add(at(ball(.62),-3.45+i*1.15,1.35,3.0),Mat('W' if i%2 else 'G'))
    for x,z,c_ in((-2.1,1.5,'P'),(0,1.5,'Y'),(2.1,1.5,'R')):
        s.add(at(cone(.55,.8,.62,.1),x,-1.7,z),Mat('B'))
        for dx,dy,dz in((-.6,0,0),(.6,.0,0),(0,.65,0),(0,.0,.5)): s.add(at(ball(.62),x+dx,-.55+dy,z+dz),Mat(c_))
    return s
@hand('P1307')
def _(c):
    for x,k in((-2.1,'W'),(0,'R'),(2.1,'Y')): c.st(x,-.5,2.6,k*2+'|'+k*2)
    c.st(-1.4,-3.6,2.2,'.P.P.|PPPPP|.PPP.|..P..').cut()

@pic('P1308',37,38)
def _():
    s=Scene(yaw=-26,pitch=18)
    s.add(at(box(1.6,1.9,1.5,.2),0,0,0),Mat('OY',share=(.4,.6)));s.add(at(box(1.75,.3,1.65,.1),0,1.2,0),Mat('X'));s.add(at(box(1.75,.3,1.65,.1),0,-1.2,0),Mat('X'))
    for x in(-1,1):
        s.add(cap((x*1.6,0,0),(x*2.6,0,0),.3),Mat('X'));s.add(at(box(2.0,1.7,.2,.05),x*4.6,0,0,rx=-12),Mat('B',pattern=lambda Q,x=x:np.where((np.abs(np.mod(Q[:,0]-x*4.6+2.0,1.33))<.16)|(np.abs(Q[:,1])<.1),0,-1),subs=[Mat('N')]))
    s.add(at(cyl(1.9,.3,.15,'z'),-.6,3.5,.9,rx=-38,ry=-16),Mat('W'));s.add(at(cyl(1.25,.3,.1,'z'),-.6,3.55,1.05,rx=-38,ry=-16),Mat('X'));s.add(cap((-.6,3.5,1.1),(-1.0,4.6,2.6),.2),Mat('E',small=True));s.add(at(ball(.42),-1.05,4.7,2.7),Mat('R'));s.add(cap((0,1.8,0),(-.4,3.0,.4),.35),Mat('X'))
    s.add(cap((.6,-1.9,0),(1.1,-4.4,0),.18),Mat('E',small=True));s.add(at(ball(.5),1.15,-4.6,0),Mat('R'));s.add(cap((-.8,-1.9,0),(-1.4,-3.6,0),.18),Mat('E',small=True));s.add(at(ball(.45),-1.45,-3.7,0),Mat('R'))
    s.add(at(STAR(1.15),4.6,4.4,0),Mat('Y'));s.add(at(STAR(1.0),-4.9,-3.9,0),Mat('Y'))
    return s
@hand('P1308')
def _(c): c.st(0,0,1.6,'.EEE.|ESSSE|ESWSE|ESSSE|.EEE.').cut()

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

@pic('P1311',40,36)
def _():
    s=Scene(yaw=-16,pitch=14);g=lambda sh=(.3,.7):Mat('MG',share=sh,line='M')
    s.add(melt(1.0,cut(at(ell(3.9,3.9,3.3),0,-1.6,0),at(box(9,3,9),0,-7.4,0)),at(ell(5.0,.8,3.9),0,-4.2,0),at(ell(1.2,.7,1.0),-4.4,-4.1,1.6),at(ell(1.2,.7,1.0),4.6,-4.1,1.0)),Mat('MGL',share=(.2,.5,.3),line='M'))
    cr=cut(at(cyl(2.1,1.1,.05),0,3.1,0,rz=6),at(cyl(1.7,2,.0),0,3.5,0,rz=6))
    pts=lambda P:np.maximum(cr(P),(P[:,1]-3.1-1.0*np.abs(np.mod(np.arctan2(P[:,0],P[:,2])*6/(2*math.pi)+.5,1)-.5)*2)*.7)
    s.add(pts,Mat('OY',share=(.35,.65),line='M'));s.add(at(cyl(1.75,.3,.1),0,2.5,0),Mat('R',line='M'))
    for a in(-60,0,60): r=math.radians(a);s.add(at(ball(.45),2.1*math.sin(r)-.15,2.6,2.1*math.cos(r)),Mat('R',line='M',noline=True))
    return s
@hand('P1311')
def _(c): c.eyes(1.3,-.7,3.2,'.JJJ.|JWWJJ|JWWJJ|JJJJJ|.JJJ.').st(0,-2.1,3.4,'J.....J|JJJJJJJ|.JRRRJ.|..JJJ..').eyes(2.5,-1.8,2.6,'PP|PP').st(-2.2,1.0,2.2,'WWW|WWW|WW.').st(2.2,.7,2.0,'LL|LL').st(2.7,-3.2,2.0,'LL|LL').cut()

@pic('P1312',38,40)
def _():
    s=Scene(yaw=-16,pitch=12)
    s.add(at(box(4.4,3.2,.3,.25),0,2.6,-2.6),Mat('HW',share=(.2,.8)));s.add(at(cut(box(3.4,2.3,.2,.05),box(3.0,1.9,1)),0,2.8,-2.25),Mat('B',noline=True))
    s.add(at(ball(2.45),0,1.7,.4),Mat('AO',share=(.35,.65)))
    s.add(at(torus(2.75,.34,'y'),0,-.9,.4),Mat('RP',share=(.6,.4)))
    dg=lambda Q:np.where((np.abs(np.mod(Q[:,0]*1.0+Q[:,1]*.9,1.5)-.75)<.17)|(np.abs(np.mod(Q[:,0]*1.0-Q[:,1]*.9,1.5)-.75)<.17),0,-1)
    s.add(at(cone(1.35,2.45,1.75,.1),0,-3.1,.4),Mat('W',pattern=dg,subs=[Mat('X')]))
    return s
@hand('P1312')
def _(c):
    for t in range(-9,10):
        u=t*.24
        if abs(u)<2.3: c.st(u,1.75-.12*u,2.6,'E')
        if -1.6<u<2.2: c.st(.12*u-.1,1.9+u,2.6,'E')
        if abs(u)<1.75: c.st(-1.55+.29*u*u,1.9+u,2.2,'E').st(1.45-.29*u*u,1.9+u,2.2,'E')
    c.st(-1.0,3.3,2.0,'YY|Y.').cut()

@pic('P1313',40,40)
def _():
    s=Scene(yaw=16,pitch=10);r=lambda sh=(.4,.6):Mat('RP',share=sh)
    s.add(at(box(5.2,.5,2.0,.15),0,-4.9,0),Mat('A'))
    s.add(at(cyl(1.75,3.4,.35,'x'),-1.2,-1.3,-.4),r())
    for x in(-3.6,1.2): s.add(at(cyl(1.88,.3,.1,'x'),x,-1.3,-.4),Mat('Y'))
    for x in(-3.2,.6): s.add(at(box(.55,.8,1.4,.1),x,-3.7,-.4),Mat('D'))
    s.add(at(cyl(.7,1.5,.1),-3.3,1.6,-.4),Mat('D'));s.add(at(cone(.75,1.15,.5,.1),-3.3,3.3,-.4),Mat('Y'));s.add(at(cone(.85,.45,.6,.2),-.6,.9,-.4),Mat('Y'))
    for x,y,k in((-2.9,5.0,.95),(-1.3,5.6,1.2),(.7,5.2,.95)): s.add(at(ball(k),x,y,-.4),Mat('HW',share=(.3,.7)))
    s.add(at(torus(2.25,.42,'z'),3.0,-1.5,1.8),Mat('D'))
    for i in range(3): a=math.pi*i/3+.5;s.add(cap((3.0+2.1*math.cos(a),-1.5+2.1*math.sin(a),1.8),(3.0-2.1*math.cos(a),-1.5-2.1*math.sin(a),1.8),.24),Mat('D',small=True))
    s.add(at(cyl(.75,.45,.1,'z'),3.0,-1.5,1.9),Mat('Y'));s.add(at(cyl(.7,1.3,.15,'x'),-2.2,-2.0,1.7),Mat('Y'));s.add(cap((-1.0,-2.0,1.8),(3.0,-1.2,2.5),.26),Mat('W'))
    return s
@hand('P1313')
def _(c): c.st(-2.3,-.6,1.6,'WWW').cut()

if __name__=='__main__': main()
