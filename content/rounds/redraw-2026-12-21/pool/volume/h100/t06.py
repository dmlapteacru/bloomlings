from kit import *

@pic('P1274',38,38)
def _():
    s=Scene(yaw=-22,pitch=10)
    sp=lambda Q:np.where((np.hypot(Q[:,0]-1.6,Q[:,1]+2.0)<1.25)|(np.hypot(Q[:,0]+1.3,Q[:,1]+3.6)<.9)&(Q[:,2]<1.6),0,-1)
    hd=lambda Q:np.where((Q[:,0]>.45)&(Q[:,1]>1.4),0,-1)
    w=lambda p=None:Mat('HW',share=(.22,.78),pattern=p,subs=[Mat('A')])
    s.add(at(ell(2.4,2.5,2.0),0,-2.4,0),w(sp));s.add(at(ell(2.45,2.15,1.9),0,1.8,.6),w(hd));s.add(at(ell(1.65,1.05,1.0),0,.65,2.0),Mat('PK',share=(.35,.65)))
    for x in(-1,1):
        s.add(at(ell(1.35,.65,.4),x*2.9,2.3,.3,rz=x*18),Mat('A'));s.add(at(cone(.5,.15,.6,.1),x*1.2,4.1,.3,rz=-x*20),Mat('Y'))
        s.add(at(ell(.8,1.5,.8),x*1.15,-3.2,1.6),w());s.add(at(ell(.95,.55,1.1),x*1.2,-4.6,1.9),Mat('E'));s.add(at(ell(1.0,.95,1.5),x*2.1,-4.0,.6),w())
    s.add(tube([(2.0,-3.6,-1.2),(3.8,-3.8,-1.5),(4.4,-2.4,-1.5)],.3),w());s.add(at(ell(.6,.85,.5),4.5,-1.6,-1.5,rz=-10),Mat('A'))
    for i in range(6): a=i*math.pi/3;s.add(at(ball(.52),-2.2+.75*math.cos(a),3.9+.75*math.sin(a),1.3),Mat('Y'))
    s.add(at(ball(.5),-2.2,3.9,1.7),Mat('R'))
    return s
@hand('P1274')
def _(c): c.eyes(1.15,2.1,2.3).st(0,.85,3.0,'E..E|E..E').st(0,.05,2.9,'E..E|.EE.').cut()

@pic('P1275',38,40)
def _():
    s=Scene(yaw=-14,pitch=10)
    s.add(cut(at(ell(3.9,3.7,3.3),0,1.4,0),at(box(6,3,6),0,-2.6,0)),Mat('VH',share=(.35,.65)))
    for i in range(7): x=(i-3)*1.2;s.add(at(ball(.82),x,.35,2.7*math.sqrt(max(0,1-(x/4.2)**2))),Mat('P'))
    for i,x in enumerate((-2.7,-1.35,0,1.35,2.7)):
        k=1 if i%2 else -1;s.add(tube([(x,0,.6),(x+.55*k,-1.8,.8),(x-.45*k,-3.6,.8),(x+.4*k,-5.4+.5*abs(i-2)*.6,.8)],.62,.36),Mat('PK' if i%2 else 'VH',share=(.35,.65)))
    return s
@hand('P1275')
def _(c): c.eyes(1.35,2.1,3.0).st(0,1.15,3.3,'J...J|.JJJ.').eyes(2.4,1.2,2.6,'PP|PP').st(-2.0,3.7,2.0,'WWW|WW.').st(1.6,4.4,1.2,BOW).cut()

@pic('P1276',39,36)
def _():
    s=Scene(yaw=-20,pitch=10);n=30;t=np.linspace(0,1,n);a=np.radians(-60+t*560);r=.3+3.2*t**1.1;X=1.2+r*np.cos(a);Y=.9+r*np.sin(a);R=.4+1.4*t**1.15
    seg=[cap((X[i],Y[i],0),(X[i+1],Y[i+1],0),R[i],R[i+1]) for i in range(n-1)];f=lambda P:np.min([g(P) for g in seg],0)
    def pt(Q):
        Q=np.stack([Q[:,0],Q[:,1],0*Q[:,2]],-1);D=np.stack([g(Q) for g in seg]);i=D.argmin(0);far=np.abs(np.arange(n-1)[:,None]-i)>6;b=np.where(far,D,9).min(0)-D.min(0)
        an=np.degrees(np.arctan2(Q[:,1]-.9,Q[:,0]-1.2));return np.where((b<.42)&(i>8),0,np.where((np.mod(an,36)<11)&(i>13),1,-1))
    s.add(f,Mat('OY',share=(.4,.6),pattern=pt,subs=[Mat('E'),Mat('R')]))
    x,y=X[-1],Y[-1];s.add(at(ell(2.0,1.7,1.6),x-1.4,y-1.6,.3),Mat('PK',share=(.35,.65)))
    for a_,b in((-3.4,-.6),(-3.2,-1.9),(-2.3,-2.9),(-1.0,-3.4)): s.add(tube([(x-1.6,y-2.2,.8),(x-1.7+a_*.55,y-2.2+b*.7,1.4),(x-1.5+a_,y-1.8+b*.8,1.7)],.62,.4),Mat('PK',share=(.35,.65)))
    return s
@hand('P1276')
def _(c): c.st(-3.4,2.1,1.8,EYE).cut()

@pic('P1277',40,40)
def _():
    s=Scene(yaw=-20,pitch=12)
    for a,b in(((-4.4,-4.6,1.6),(.5,5.2,-.2)),((4.6,-4.6,1.2),(-.5,5.2,.1)),((.4,-4.2,-3.0),(0,5.0,-.4))): s.add(cap(a,b,.36),Mat('A'))
    s.add(at(torus(.55,.3,'y'),0,4.2,0),Mat('Y'));s.add(cap((0,4.0,.2),(0,2.6,.2),.18),Mat('E',small=True))
    s.add(tube([(-2.3,.9,.2),(-1.7,2.4,.2),(0,2.8,.2),(1.7,2.4,.2),(2.3,.9,.2)],.24),Mat('X'))
    s.add(both(at(ell(2.6,2.3,2.4),0,.2,.2),at(box(4,2.2,4),0,-1.3,0)),Mat('JD',share=(.35,.65),line='J'));s.add(at(cyl(2.7,.3,.15),0,.95,.2),Mat('X'));s.add(at(cyl(2.3,.2,.1),0,1.15,.2),Mat('O'))
    for x,z in((-3.0,1.4),(-1.4,2.6),(.5,2.9),(2.3,2.2),(3.4,.8)): s.add(at(ell(1.0,.75,.8),x,-4.6,z),Mat('X'))
    for x,h,z in((-1.6,2.0,1.0),(0,2.7,1.4),(1.6,2.0,1.0)): s.add(at(turned([(.55,-1.4),(.95,-.7),(.7,.1),(.12,1.3)],.05),x,-3.0,z,s=h/2),Mat('R'));s.add(at(turned([(.4,-1.2),(.65,-.7),(.45,-.1),(.08,.7)],.05),x,-3.3,z+.75,s=h/2.1),Mat('Y',noline=True))
    return s
@hand('P1277')
def _(c): c.st(-.9,1.5,2.0,'RR').st(.6,1.3,2.2,'GG').st(-.2,1.2,2.2,'YY').st(-1.2,.1,2.6,'XXX|XX.').cut()

@pic('P1278',40,37)
def _():
    s=Scene(yaw=26,pitch=8);b=lambda sh=(.3,.7):Mat('AO',share=sh)
    s.add(melt(.7,at(ell(3.3,1.8,1.6),1.1,-1.2,0),at(ell(1.0,1.7,1.0),1.1,1.0,0),at(ell(1.0,1.7,1.0),3.4,.7,0)),b());s.add(cap((-1.3,-.6,0),(-2.4,1.8,0),1.35,1.05),b())
    s.add(melt(.5,at(ell(1.75,1.6,1.4),-2.7,2.7,.1),at(ell(1.6,1.05,1.1),-4.1,1.9,.2,rz=22)),b((.2,.8)))
    for x,z,a in((-3.0,-.5,14),(-1.7,.5,-12)): s.add(at(ell(.72,1.75,.45),x,5.2,z,rz=a),b((.2,.8)));s.add(at(ell(.38,1.15,.2),x,5.1,z+.4,rz=a),Mat('P'))
    for x,z in((-1.1,1.0),(3.3,1.0),(-.5,-1.0),(3.9,-1.0)): s.add(cap((x,-1.8,z),(x-.1,-4.4,z),.8,.65),b());s.add(at(cyl(.88,.48,.15),x-.1,-4.8,z),Mat('Y'))
    for x,y in((-1.6,3.7),(-1.0,2.6),(-.55,1.5),(-.3,.4)): s.add(at(ell(.95,.8,.8),x,y,.75,rz=30),Mat('RP',share=(.5,.5)))
    s.add(tube([(4.3,-.4,0),(5.7,.8,0),(6.2,-1.2,0),(5.7,-3.2,0)],.85,.5),Mat('RP',share=(.4,.6)))
    return s
@hand('P1278')
def _(c): c.st(-3.2,3.0,1.4,EYE).st(-5.1,2.0,1.1,'EE').st(-4.4,1.3,1.2,'E..|.EE').st(1.7,-1.4,1.7,'.W.|WYW|.W.').cut()

@pic('P1279',36,40)
def _():
    s=Scene(yaw=-28,pitch=16)
    s.add(at(box(2.5,1.9,2.2,.2),0,-2.7,0),Mat('AZ',share=(.45,.55)));s.add(at(box(3.0,.38,2.7,.15),0,-4.7,0),Mat('A'));s.add(at(box(2.9,.35,2.6,.15),0,-.6,0),Mat('A'))
    s.add(at(box(1.7,.85,.2,.1),0,-3.1,2.2),Mat('R'));s.add(at(ball(.42),0,-3.1,2.6),Mat('Y'))
    s.add(cut(at(ball(2.3),0,-.3,0),at(box(4,3,4),0,-3.3,0)),Mat('OY',share=(.35,.65)));s.add(at(cyl(.6,.6,.1),0,2.3,0),Mat('X'))
    s.add(cap((0,2.9,0),(3.6,3.3,1.6),.36),Mat('X'));s.add(cap((3.6,3.4,1.6),(3.6,4.8,1.6),.62,.55),Mat('R'))
    for x,z,a in((-3.4,2.9,20),(-2.2,3.9,-30),(3.4,2.2,50)): s.add(at(ell(.95,.55,.65),x,-4.6,z,rz=a),Mat('A'))
    return s
@hand('P1279')
def _(c): c.st(-.9,1.2,1.8,'WWW|WW.').st(-3.4,-4.5,3.6,'EEE').st(-2.2,-4.5,4.6,'EEE').cut()

@pic('P1280',39,32)
def _():
    s=Scene(yaw=0,pitch=6);hf=lambda f:cut(f,at(box(9,4,9),0,-5.8,0))
    for i,m in enumerate('ROYGBV'):
        r=5.6-i*.62;s.add(hf(at(cut(cyl(r+.31,.55,.0,'z'),cyl(r-.31,2,.0,'z')),0,-1.4,0)),Mat(m,line='N',noline=True))
    for x in(-1,1):
        s.add(melt(.3,at(ball(1.35),x*3.9,-2.2,1.0),at(ball(1.05),x*5.2,-2.7,1.0),at(ball(1.05),x*2.6,-2.8,1.0),at(ell(2.3,.75,1),x*3.9,-3.2,1.0)),Mat('HW',share=(.25,.75),line='N'))
    return s

@pic('P1281',39,36)
def _():
    s=Scene(yaw=-20,pitch=14);t=lambda sh=(.35,.65):Mat('NB',share=sh)
    s.add(at(box(5.0,.6,2.0,.2),0,-3.6,0),Mat('A'));s.add(at(box(4.4,.45,1.5,.2),0,-2.6,0),t())
    s.add(at(box(1.1,2.6,1.2,.4),3.0,-.3,0),t());s.add(at(box(4.2,1.05,1.15,.5),-.1,1.7,0),t());s.add(at(box(1.0,1.3,1.1,.35),-3.2,.9,0),t())
    s.add(at(cyl(1.35,.4,.15,'x'),4.6,1.3,0),Mat('Y'));s.add(at(cyl(.45,.3,.1,'x'),5.0,1.3,0),Mat('R'))
    s.add(cap((-3.2,-.4,.2),(-3.2,-1.9,.2),.26),Mat('X'));s.add(at(box(.7,.18,.6,.05),-3.2,-2.0,.3),Mat('X'))
    s.add(at(ell(2.8,.35,1.7),-2.9,-2.25,1.2,rz=4),Mat('RP',share=(.4,.6)));s.add(at(ell(1.0,1.2,.35),-4.2,-3.2,2.2),Mat('RP',share=(.4,.6)))
    s.add(at(cyl(.75,.7,.1),.6,3.4,0),Mat('R'));s.add(at(cyl(.95,.2,.05),.6,4.2,0),Mat('Y'));s.add(at(cyl(.95,.2,.05),.6,2.8,0),Mat('Y'))
    return s
@hand('P1281')
def _(c): c.st(.0,1.6,1.3,'.WW..WW.|WWWWWWWW|.WWYYWW.|.WWYYWW.|WWWWWWWW|.WW..WW.').st(-3.4,-2.1,2.4,'W.W.W').st(3.0,-.6,1.3,'WW|WW').cut()

@pic('P1282',36,40)
def _():
    s=Scene(yaw=-14,pitch=8)
    h=melt(.35,at(ball(2.2),-2.1,.9,0),at(ball(2.2),2.1,.9,0),at(ball(1.5),0,-1.4,0),at(ball(.8),0,-3.4,0),cap((-2.6,.1,0),(0,-3.4,0),1.45,.8),cap((2.6,.1,0),(0,-3.4,0),1.45,.8))
    s.add(h,Mat('RP',share=(.4,.6),pattern=lambda Q:np.where(Q[:,1]>1.05+.18*np.sin(Q[:,0]*2.2),0,-1),subs=[Mat('S')]))
    s.add(at(cyl(.85,1.6,.1),0,2.6,0),Mat('S'));s.add(at(cyl(1.4,.35,.15),0,4.0,0),Mat('S'));s.add(at(cyl(.95,.75,.2),0,4.9,0),Mat('AZ',share=(.4,.6)))
    s.add(at(torus(1.0,.32,'y'),0,2.9,0),Mat('Y'));s.add(at(cyl(2.4,.35,.15),0,-4.6,0),Mat('Y'))
    return s
@hand('P1282')
def _(c): c.st(-2.6,.4,1.8,'WW.|WW.|W..|...|W..').st(.9,.1,2.1,'WW|WW').st(1.9,-.9,1.7,'WW').st(-.4,-1.2,1.9,'WW|WW').st(.6,-2.4,1.4,'WW').st(-1.4,-.5,2.0,'W').st(3.9,3.4,0,'..Y..|..Y..|YYYYY|..Y..|..Y..').st(-3.6,3.6,0,'.Y.|YYY|.Y.').cut()

@pic('P1283',39,34)
def _():
    s=Scene(yaw=-24,pitch=14)
    def br(Q):
        y=Q[:,1]+2.6;r=np.floor(y/1.15);a=np.arctan2(Q[:,0],Q[:,2]);return np.where((np.mod(y,1.15)<.2)|(np.mod(a*4.2+r*.5*1.25,1.25)<.16),0,-1)
    s.add(cut(at(ball(4.1),0,-2.6,0),at(box(9,3,9),0,-5.6,0)),Mat('SW',share=(.3,.7),line='N',pattern=br,subs=[Mat('B',line='N')]))
    s.add(both(at(cyl(1.9,1.5,.1,'z'),0,-2.0,4.0),at(box(3,2,3),0,-.6,4.0)),Mat('SW',share=(.35,.65),line='N'));s.add(both(at(cyl(1.25,.3,.0,'z'),0,-2.0,5.5),at(box(3,2,3),0,-.6,5.5)),Mat('J',line='N'))
    s.add(at(ell(6.0,.65,5.2),0,-2.9,.6),Mat('HW',share=(.25,.75),line='N'))
    s.add(cap((.6,1.2,-.4),(.6,4.4,-.4),.2),Mat('E',small=True));s.add(at(plate([(0,-.9),(2.6,-.1),(0,.9)],.2,.05),.75,3.6,-.4),Mat('R',line='E'))
    return s
@hand('P1283')
def _(c): c.cut()

if __name__=='__main__': main()
