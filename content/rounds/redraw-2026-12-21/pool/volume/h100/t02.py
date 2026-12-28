from kit import *
OCT=lambda r,h:(lambda P:((np.abs(P[:,0])+np.abs(P[:,2]))/r+np.abs(P[:,1])/h-1)*min(r,h)*.6)

@pic('P1234',38,38)
def _():
    s=Scene(yaw=-22,pitch=12);b=lambda sh=(.2,.62,.18):Mat('RPK',share=sh)
    s.add(at(ell(2.7,2.3,2.4),.3,-2.4,-.4),b());s.add(at(ell(2.6,2.3,2.1),0,1.2,.8),b())
    s.add(at(ell(1.15,.85,.7),0,.55,2.95),Mat('PK',share=(.3,.7)))
    for x in(-1,1):
        s.add(at(ell(.85,1.2,.35),x*2.25,2.5,.7,rz=-x*48),b((.4,.6,0)))
        s.add(at(ell(.85,1.0,1.0),x*1.5,-4.1,1.5),b());s.add(at(ell(.6,1.0,.7),x*1.5,-2.0,1.9,rz=x*20),b())
    s.add(at(cyl(3.0,.28,.14),0,2.75,.5,rx=-8,rz=4),Mat('ZC',share=(.35,.65)));s.add(at(cone(2.0,1.55,.85,.3),.05,3.7,.4,rx=-8,rz=4),Mat('ZC',share=(.35,.65)));s.add(at(cyl(2.02,.34,.1),0,3.15,.45,rx=-8,rz=4),Mat('B',noline=True))
    s.add(tube([(2.6,-2.6,-1.6),(3.4,-2.4,-1.8),(3.6,-1.7,-1.8),(3.1,-1.5,-1.6)],.24),Mat('P'))
    return s
@hand('P1234')
def _(c): c.eyes(1.15,1.55,2.6).st(0,.55,3.6,'R..R|R..R').st(0,-.6,2.9,'E..E|.EE.').cut()

@pic('P1235',40,34)
def _():
    s=Scene(yaw=26,pitch=13);r=lambda:Mat('RP',share=(.6,.4))
    s.add(melt(.6,at(ell(3.0,1.35,1.3),-1.4,0,0),cap((0,0,0),(4.9,.6,0),1.15,.45)),r())
    for y,x in((-1.0,-1.2),(2.7,-1.8)): s.add(at(box(1.3,.26,5.0,.22),x,y,0),Mat('RP',share=(.35,.65)))
    for z in(-3.6,3.4):
        for x in(-2.3,-.8): s.add(cap((x,-.9,z),(x-.2,2.6,z),.15),Mat('E',small=True))
    for x in(-2.2,-.9): s.add(cap((x,.9,.5),(x-.1,2.6,.5),.15),Mat('E',small=True))
    s.add(at(box(.8,.2,2.1,.12),4.6,.6,0),r());s.add(at(box(.8,1.05,.2,.12),4.7,1.6,0),Mat('B'))
    s.add(at(cyl(1.38,.45,.2,'x'),-4.1,0,0),Mat('Y'));s.add(at(ball(.55),-4.8,0,0),Mat('X'))
    s.add(at(box(.14,2.7,.36,.1),-4.95,0,0,rx=24),Mat('X'))
    for z in(1.2,): s.add(at(cyl(1.15,.3,.1,'z'),-2.2,-2.9,z),Mat('J',line='J'));s.add(cap((-1.8,-.9,z*.6),(-2.4,-2.6,z),.18),Mat('E',small=True))
    s.add(at(ell(.85,.75,.7),.7,1.3,0),Mat('S'))
    return s
@hand('P1235')
def _(c): c.st(-1.8,3.0,3.3,'WWW|WWW').st(-2.2,-2.9,1.6,'XXX|XXX|XXX',-1,-1).st(2.0,.4,1.2,'WWW|WYW|WWW').cut()

@pic('P1236',38,38)
def _():
    s=Scene(yaw=-20,pitch=16);v=lambda sh=(.42,.58):Mat('VH',share=sh)
    s.add(at(ell(5.2,.5,4.0),0,-3.2,0,rz=3),v());s.add(cut(tube([(0,-3.0,0),(-.1,-1.2,0),(.3,1.0,0),(1.2,2.8,0),(3.0,3.8,.2),(4.3,3.0,.3)],2.75,.42,n=40),at(box(9,3,9),0,-6.2,0)),v((.4,.6)))
    s.add(at(cyl(2.75,.5,.15),0,-2.25,0,rz=3),Mat('RP',share=(.55,.45)))
    s.add(at(box(.95,.8,.3,.1),0,-2.2,2.7,rz=3),Mat('Y'))
    s.add(at(ball(.62),4.5,2.3,.4),Mat('OY',share=(.35,.65)))
    return s
@hand('P1236')
def _(c):
    c.st(0,-2.2,3.0,'RRR|RRR').st(-.6,-.2,2.2,'..Y..|YYYYY|.YYY.|.Y.Y.').st(1.4,.9,1.6,'.Y.|YYY|.Y.').st(.6,2.3,1.6,'.WW|WW.|WW.|.WW').st(-3.8,-2.9,2.2,'.Y.|YYY|.Y.').st(3.4,-2.9,2.6,'.Y.|YYY|.Y.').cut()

@pic('P1237',36,38)
def _():
    s=Scene(yaw=-14,pitch=24)
    s.add(at(plate([(-4.0,3.0),(4.0,3.0),(.6,-5.0),(-.6,-5.0)],.45,.25),0,0,-.35),Mat('AO',share=(.45,.55)))
    s.add(melt(.4,at(plate([(-3.75,2.9),(3.75,2.9),(.45,-4.6),(-.45,-4.6)],.3,.25),0,0,.25),cap((-2.0,-.4,.3),(-2.25,-1.9,.2),.42),cap((1.7,-1.5,.3),(1.95,-2.9,.2),.42)),Mat('OY',share=(.15,.85)))
    s.add(tube([(-3.5,3.0,0),(-1.8,3.7,.1),(1.8,3.7,.1),(3.5,3.0,0)],1.0),Mat('AOY',share=(.35,.45,.2)))
    for x,y,r in((-2.0,1.5,1.1),(1.2,.9,1.15),(-.7,-1.6,1.1)): s.add(at(cyl(r,.28,.12,'z'),x,y,.55),Mat('RP',share=(.7,.3)))
    return s
@hand('P1237')
def _(c): c.st(-2.3,-.5,.6,'.GG|GGG|GG.').st(2.6,1.9,.6,'.JJ.|J..J|J..J|.JJ.').st(1.0,-1.6,.6,'.GG|GGG').st(.1,-3.5,.6,'JJ|JJ').st(-2.3,1.8,.6,'WW|W.').st(.9,1.3,.6,'WW|W.').st(-1.0,-1.3,.6,'WW|W.').cut()

@pic('P1238',38,38)
def _():
    s=Scene(yaw=-22,pitch=10);J=Mat('E')
    def body(Q): return np.where((np.sin(Q[:,1]*3.6+np.abs(Q[:,0])*.8)>.62)&(np.abs(Q[:,0])>1.0),0,-1)
    def head(Q): x,y,z=Q[:,0],Q[:,1]-1.7,Q[:,2]-.6;return np.where(((np.abs(x)<.28)&(y>1.0))|((np.abs(np.abs(x)-.95)<.24)&(y>1.25))|((np.abs(x)>1.75)&(np.abs(np.abs(y-.1)-.45)<.22)),0,-1)
    o=lambda p=None:Mat('OY',share=(.55,.45),pattern=p,subs=[J])
    s.add(at(ell(2.1,2.5,1.9),0,-2.4,0),o(body));s.add(at(ell(1.3,1.9,1),0,-2.3,1.2),Mat('W'))
    s.add(at(ell(2.6,2.15,2.0),0,1.7,.6),o(head));s.add(at(ell(1.35,.9,.9),0,.8,2.0),Mat('W'))
    for x in(-1,1):
        s.add(at(ell(.85,.85,.5),x*1.85,3.6,.3),o());s.add(at(ell(.45,.45,.3),x*1.8,3.5,.75),Mat('P',noline=True))
        s.add(at(ell(.75,1.7,.75),x*1.05,-3.3,1.5),o(lambda Q:np.where(np.abs(Q[:,1]+3.0)<.25,0,-1)));s.add(at(ell(1.0,.55,1.1),x*1.1,-4.7,1.9),Mat('W'));s.add(at(ell(.9,1.2,1.4),x*2.0,-3.9,.4),o(body))
    s.add(tube([(1.8,-4.0,-1.2),(3.8,-3.9,-1.6),(4.5,-2.0,-1.6),(4.0,-.2,-1.5),(4.8,1.0,-1.4)],.55,.5),o(lambda Q:np.where(np.sin(Q[:,1]*3.2)>.75,0,-1)))
    return s
@hand('P1238')
def _(c): c.eyes(1.15,2.0,2.4).st(0,1.3,2.9,'PPP|.P.').st(0,.6,3.0,'.J.|J.J').cut()

@pic('P1239',38,38)
def _():
    s=Scene(yaw=-10,pitch=8)
    def pt(col):
        return lambda Q:col(Q)
    for k,(x,rz,a,b,c_) in enumerate(((2.5,-32,'RP','Y','W'),(-2.5,32,'NB','Y','W'))):
        L=local(x,1.9,.4*k,rz=rz)
        f=lambda Q,L=L:np.where(np.abs(L(Q)[:,1]-.1)<.42,0,np.where((np.abs(L(Q)[:,1]-1.35)<.3)|(np.abs(L(Q)[:,1]+1.15)<.3),1,-1))
        s.add(at(ell(2.05,2.55,2.05),x,1.9,.4*k,rz=rz),Mat(a,share=(.45,.55),pattern=f,subs=[Mat(b),Mat(c_)]))
        d=np.array([math.sin(math.radians(rz)),-math.cos(math.radians(rz)),0]);p0=np.array([x,1.9,.4*k])+d*2.3;p1=np.array([x,1.9,.4*k])+d*7.6
        s.add(cap(p0,p1,.52,.62),Mat('A'));s.add(at(ball(.85),*p1),Mat('Y'))
    for x in(-1,1): s.add(at(ell(1.35,.9,.6),x*1.25,-1.9,1.9,rz=x*18),Mat('G'));s.add(at(box(.42,1.2,.25,.15),x*.8,-3.3,1.6,rz=x*22),Mat('G'))
    s.add(at(ball(.62),0,-2.0,2.3),Mat('G'))
    return s

@pic('P1240',40,37)
def _():
    s=Scene(yaw=-14,pitch=4);
    s.add(at(torus(4.4,.3,'z'),0,1.0,0),Mat('W',line='E'))
    for i in range(4): a=math.pi*i/4+math.pi/8;s.add(cap((4.3*math.cos(a),1+4.3*math.sin(a),0),(-4.3*math.cos(a),1-4.3*math.sin(a),0),.2),Mat('W',line='E',small=True))
    for x in(-1,1): s.add(cap((0,1.0,.8),(x*3.0,-5.6,1.4),.4),Mat('A'))
    s.add(at(box(4.3,.4,1.8,.15),0,-5.9,.4),Mat('A'))
    s.add(at(cyl(.95,.4,.15,'z'),0,1.0,1.0),Mat('Y'))
    for i,m in enumerate(('RP','OY','G','B')*2):
        a=math.pi*i/4+math.pi/8;x,y=4.4*math.cos(a),1+4.4*math.sin(a);s.add(at(box(.98,.85,.8,.3),x,y-.55,.5),Mat(m,share=(.4,.6) if len(m)>1 else None))
    return s
@hand('P1240')
def _(c):
    for i in range(8): a=math.pi*i/4+math.pi/8;c.st(4.4*math.cos(a),1+4.4*math.sin(a)-.4,1.3,'WWW|WWW')
    c.st(0,1.0,1.6,'RR|RR').cut()

@pic('P1241',38,34)
def _():
    s=Scene(yaw=-16,pitch=24)
    leaf=at(ell(6.0,3.0,.4),0,-1.6,0,rx=-62,rz=10)
    L=local(0,-1.6,0,rx=-62,rz=10);v=lambda Q:np.where((np.abs(L(Q)[:,1])<.2)|(np.abs((L(Q)[:,0]+np.abs(L(Q)[:,1])*1.0)%2.4-1.2)<.16),0,-1)
    s.add(leaf,Mat('MG',share=(.25,.75),line='E',pattern=v,subs=[Mat('L')]));s.add(tube([(-6.0,-3.0,.4),(-7.0,-3.6,.6),(-7.4,-4.4,.8)],.36),Mat('M'))
    for i,(x,y) in enumerate(((3.6,.7),(2.3,1.3),(.9,1.5),(-.5,1.1))): s.add(at(ball(1.12),x,y,.6+.1*i),Mat('GL' if i%2==0 else 'Y',share=(.35,.65) if i%2==0 else None))
    s.add(at(ball(1.75),-2.3,2.5,1.2),Mat('GL',share=(.3,.7)))
    for x in(-1,1): s.add(tube([(-2.3+x*.7,4.0,1.2),(-2.3+x*1.0,4.8,1.2),(-2.3+x*1.5,5.3,1.2)],.2),Mat('E',small=True));s.add(at(ball(.5),-2.3+x*1.6,5.4,1.2),Mat('R'))
    return s
@hand('P1241')
def _(c):
    c.st(-3.2,3.0,2.8,EYE).st(-1.3,3.0,2.8,EYE).st(-2.3,1.95,3.0,'J...J|.JJJ.').st(-3.7,2.0,2.4,'PP|PP').st(-.9,2.0,2.8,'PP|PP')
    c.cut()

@pic('P1242',36,38)
def _():
    s=Scene(yaw=-24,pitch=12);b=lambda:Mat('NB',share=(.35,.65))
    for x,m,h in((-1.9,'Y',4.4),(-.3,'RP',5.0),(1.4,'G',4.5)):
        s.add(at(cyl(.62,2.2,.05),x,h-2.2,-.6),Mat(m,share=(.4,.6) if len(m)>1 else None));s.add(at(cone(.62,.06,.6),x,h+.5,-.6),Mat('C'))
    s.add(at(box(3.3,3.3,1.7,.8),0,-1.3,0),b());s.add(at(box(3.35,1.25,.5,.5),0,.75,1.5),b())
    s.add(at(box(2.4,1.35,.65,.4),0,-2.8,1.7),Mat('RP',share=(.6,.4)));s.add(at(box(2.45,.35,.3,.15),0,-1.75,2.3),Mat('R'))
    s.add(at(box(.7,1.1,.7,.4),3.6,-2.9,.3),Mat('RP',share=(.6,.4)))
    for x in(-1.3,1.3): s.add(at(box(.4,1.0,.2,.1),x,-.4,2.1),Mat('Y'))
    s.add(at(torus(.75,.25,'z'),0,2.2,.1),Mat('Y'))
    return s
@hand('P1242')
def _(c):
    for x in(-1.3,1.3): c.st(x,-1.0,2.4,'CC|CC')
    c.st(0,-3.0,2.6,'..Y..|YYYYY|.YYY.|.Y.Y.').st(0,1.0,2.2,'WWWW|WWWW')
    for x in(-1.7,-.3,1.2): pass
    c.cut()

@pic('P1243',40,34)
def _():
    s=Scene(yaw=-24,pitch=16)
    body=both(at(box(3.9,1.7,2.4,.2),0,-1.3,0),at(box(3.9,4,4,.1),.9,-1.3,0,rz=12),at(box(3.9,4,4,.1),-.9,-1.3,0,rz=-12))
    s.add(body,Mat('DX',share=(.3,.7)));s.add(cut(at(box(4.2,.35,2.6,.12),0,.4,0),at(box(3.6,1,2.0,.1),0,.4,0)),Mat('A'))
    s.add(at(box(.35,1.6,.15,.05),0,-1.5,2.45),Mat('A'))
    for x in(-2.1,2.1):
        for z in(2.2,): s.add(at(cyl(1.15,.35,.1,'z'),x,-3.5,z),Mat('D'));s.add(at(cyl(.55,.2,.05,'z'),x,-3.5,z+.4),Mat('X',noline=True))
    s.add(at(OCT(1.7,1.9),-2.0,1.5,.2,ry=25,rz=12),Mat('BS',share=(.5,.5)));s.add(at(OCT(2.0,2.4),.4,2.2,-.2,ry=40),Mat('RP',share=(.5,.5)));s.add(at(OCT(1.6,1.8),2.4,1.4,.1,ry=20,rz=-14),Mat('BS',share=(.5,.5)))
    s.add(at(OCT(1.2,1.2),-.7,1.0,1.4,ry=30),Mat('Y'));s.add(at(OCT(1.1,1.1),1.4,.9,1.5,ry=15),Mat('Y'))
    return s
@hand('P1243')
def _(c):
    for x in(-2.1,2.1): c.st(x,-3.5,2.9,'XX|XX')
    c.st(-2.6,2.0,1.0,'SS|S.').st(-.2,3.0,.8,'SS|S.|S.').st(1.9,2.0,1.0,'SS|S.').cut()

if __name__=='__main__': main()
