from kit import *

@pic('P1294',38,40)
def _():
    s=Scene(yaw=-18,pitch=12);r=lambda:Mat('RP',share=(.6,.4))
    u=cut(join(at(cyl(3.6,1.1,.2,'z'),0,-1.0,0),at(box(3.6,2.6,1.1,.2),0,1.4,0)),at(cyl(1.6,3,.0,'z'),0,-1.0,0),at(box(1.6,4,3),0,3.0,0))
    s.add(both(u,at(box(9,3.4,9),0,-1.9,0)),r());s.add(both(u,at(box(9,1.6,9),0,3.1,0)),Mat('XW',share=(.35,.65)))
    hexn=lambda R:cut(plate([(R*math.cos(i*math.pi/3),R*math.sin(i*math.pi/3)) for i in range(6)],.4,.1),cyl(R*.42,2,.0,'z'))
    for x,y,k,rz in((-2.7,5.1,1.15,10),(2.5,5.3,1.2,-14),(.0,4.4,1.0,24),(.9,6.4,.95,5)): s.add(at(hexn(k),x,y,.2,rz=rz),Mat('OY',share=(.4,.6)))
    return s
@hand('P1294')
def _(c): c.st(-2.6,-1.6,1.3,'WW|WW|.WW').st(-5.2,2.6,0,BOLT).st(5.0,3.2,0,BOLT).cut()

@pic('P1295',40,38)
def _():
    s=Scene(yaw=24,pitch=12);b=lambda sh=(.3,.7):Mat('AO',share=sh)
    s.add(at(ell(5.6,.7,3.6),0,-4.3,0),Mat('MG',share=(.35,.65)))
    s.add(at(ell(3.3,1.9,2.0),1.1,-2.4,0),b());s.add(cap((-1.4,-2.0,.2),(-2.0,1.0,.4),1.25,.95),b());s.add(at(ell(1.95,1.65,1.55),-2.3,2.1,.6),b((.2,.8)));s.add(at(ell(1.25,.9,.9),-3.2,1.4,1.4),Mat('C'))
    for x,z,a in((-3.9,-.4,62),(-.5,.6,-62)): s.add(at(ell(.75,1.55,.4),x,3.7,z,rz=a),b((.25,.75)));s.add(at(ell(.38,1.0,.2),x,3.7,z+.38,rz=a),Mat('P'))
    for x,z in((-2.7,2.0),(-1.0,2.5)): s.add(at(ell(1.4,.6,.7),x,-3.7,z),b());s.add(at(ell(.55,.5,.6),x-1.3,-3.8,z+.1),Mat('E'))
    s.add(at(ell(1.6,1.35,1.0),2.7,-2.9,1.6),b());s.add(at(ell(.6,.9,.6),4.5,-1.0,0,rz=-30),Mat('C'))
    return s
@hand('P1295')
def _(c):
    c.st(-3.0,2.3,2.2,EYE).st(-1.4,2.3,2.1,EYE).st(-3.5,1.7,2.3,'EEE|.E.').st(-.8,1.4,1.9,'PP|PP')
    for x,y,z in((.4,-1.3,1.6),(1.6,-1.0,1.5),(2.8,-1.2,1.4),(1.0,-2.3,2.0),(3.6,-2.2,1.6)): c.st(x,y,z,'CC|CC')
    c.st(-4.8,-3.7,2.0,'.W.|WYW|.W.').st(4.8,-3.6,1.8,'.W.|WYW|.W.').cut()

@pic('P1296',38,40)
def _():
    s=Scene(yaw=-22,pitch=12)
    s.add(at(cone(3.2,2.5,1.5,.25),0,-3.0,0),Mat('RP',share=(.65,.35),pattern=lambda Q:np.where(np.abs(Q[:,1]+3.0)<.5,0,-1),subs=[Mat('W')]));s.add(at(cyl(2.7,.25,.1),0,-1.4,0),Mat('X'))
    for a in(8,188): x,z=2.5*math.cos(math.radians(a)),2.5*math.sin(math.radians(a));s.add(cap((x,-1.2,z),(x*.62,3.4,z*.62),.3),Mat('X'))
    s.add(at(cyl(1.7,.28,.1),0,3.5,0),Mat('X'));s.add(turned([(1.45,-1.0),(1.2,-.5),(.95,.6),(.5,1.5)],.1),Mat('OY',share=(.35,.65)));s.parts[-1]=((lambda P,f=s.parts[-1][0]:f(P-np.array([0,1.3,0]))),)+s.parts[-1][1:]
    s.add(at(ball(.5),0,.0,0),Mat('R'));s.add(at(cyl(.8,.55,.2),0,4.4,0),Mat('R'));s.add(at(ball(.62),0,5.2,0),Mat('Y'))
    lean(s,-11);s.add(at(cyl(5.4,.45,.15),0,-4.6,0),Mat('NB',share=(.3,.7),line='N'))
    for x,z,r in((-3.9,2.0,.95),(-2.2,3.2,.85),(3.2,2.6,.95),(4.5,1.2,.8)): s.add(at(ell(r,r*.7,r*.7),x,-4.0,z),Mat('SW',share=(.4,.6),line='N'))
    return s
@hand('P1296')
def _(c): c.cut()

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

@pic('P1298',34,40)
def _():
    s=Scene(yaw=-20,pitch=14)
    s.add(at(cone(2.0,2.9,4.0,.3),0,-1.0,0),Mat('OY',share=(.35,.65),pattern=lambda Q:np.where(Q[:,1]>1.3,0,np.where(Q[:,1]<-4.3,0,-1)),subs=[Mat('S')]))
    s.add(at(torus(2.85,.22,'y'),0,3.0,0),Mat('W'))
    s.add(cap((-.4,2.6,.2),(-2.2,7.2,.2),.42),Mat('W',pattern=lambda Q:np.where(np.mod(Q[:,1],1.3)<.65,0,-1),subs=[Mat('R')]))
    s.add(at(cyl(2.0,.35,.1,'z'),2.7,3.6,1.2),Mat('Y'));s.add(at(cyl(1.6,.35,.05,'z'),2.7,3.6,1.3),Mat('C'));s.add(at(cyl(1.3,.35,.05,'z'),2.7,3.6,1.42),Mat('Y',noline=True))
    for x,a in((-1.0,40),(.4,-10)): s.add(at(ell(.75,1.35,.3),x-.6,3.9,1.2,rz=a),Mat('MG',share=(.4,.6)))
    for x,y,rz in((-1.0,.2,14),(.9,-.9,-20)): s.add(at(box(.75,.75,.4,.15),x,y,2.3,rz=rz),Mat('S'))
    return s
@hand('P1298')
def _(c): c.st(2.7,3.6,1.9,'..C..|..C..|CCCCC|..C..|..C..').st(-1.2,.5,2.8,'WW|W.').st(.7,-.6,2.8,'WW|W.').st(-1.5,-2.2,2.2,'W|W|W|W').cut()

@pic('P1299',40,38)
def _():
    s=Scene(yaw=-24,pitch=16);m=lambda sh=(.4,.6):Mat('DX',share=sh)
    s.add(at(cyl(2.7,1.5,.15),0,-3.9,0),Mat('A'));s.add(at(cyl(2.5,.1,.05),0,-2.4,0),Mat('Z'))
    s.add(at(box(2.2,.45,1.5,.2),0,-1.9,0),m());s.add(at(box(1.2,.8,1.0,.3),0,-1.0,0),m());s.add(at(box(2.9,.8,1.5,.2),.5,.4,0),m());s.add(at(cone(1.1,.12,1.6,.1),-3.8,.6,0,rz=90),m())
    s.add(cap((-.3,1.9,.7),(5.2,3.9,1.2),.4),Mat('A'));s.add(at(box(1.5,1.05,1.05,.2),-.7,2.1,.6,rz=20),Mat('OY',share=(.35,.65)))
    s.add(at(cut(torus(1.05,.38,'z'),at(box(.7,1,1),0,-1.1,0)),2.4,-3.4,2.8,rz=10),Mat('R')) 
    return s
@hand('P1299')
def _(c): c.st(-3.0,3.6,.6,'.Y.|YYY|.Y.').st(-4.4,2.4,.6,'.Y.|YYY|.Y.').st(-2.2,5.0,.6,'.O.|OOO|.O.').st(-4.6,4.6,.6,'.O.|OOO|.O.').st(0,-3.9,2.8,'ZZZZ|....|..ZZZ').cut()

@pic('P1300',38,40)
def _():
    s=Scene(yaw=-16,pitch=12)
    for y,r,h in((-2.6,3.7,1.9),(-.4,3.0,1.7),(1.7,2.25,1.6)):
        s.add(at(cone(r,.35,h,.25),0,y,0),Mat('MG',share=(.42,.58)));
        n=7
        for i in range(n): a=2*math.pi*(i+.5*(y>-1))/n;s.add(at(ell(r*.3,.42,r*.26),r*.86*math.sin(a),y-h+.55,r*.86*math.cos(a)),Mat('W',noline=True))
    s.add(at(cyl(.75,.9,.1),0,-5.0,0),Mat('A'));s.add(at(ell(4.4,.75,3.2),0,-5.7,0),Mat('HW',share=(.3,.7)))
    s.add(at(STAR(1.35),0,4.1,.2),Mat('Y'))
    return s
@hand('P1300')
def _(c):
    for x,y,z,k in((-1.6,-2.7,2.4,'RR|RR'),(.9,-2.9,2.8,'PP|PP'),(2.2,-2.2,1.6,'RR|RR'),(-.5,-.4,1.9,'BB|BB'),(1.3,-.7,1.9,'RR|RR'),(-1.7,-1.1,1.7,'PP|PP'),(.2,1.5,1.4,'PP|PP'),(-.6,2.3,.9,'BB|BB'),(-.2,-3.6,3.0,'BB|BB')): c.st(x,y,z,k)
    c.cut()

@pic('P1301',38,40)
def _():
    s=Scene(yaw=-24,pitch=20);v=lambda sh=(.4,.6):Mat('VH',share=sh)
    s.add(at(box(3.4,1.5,2.5,.2),0,-3.4,0),v());s.add(at(box(3.55,.25,2.65,.1),0,-1.9,0),Mat('Y'));s.add(at(box(3.55,.3,2.65,.1),0,-4.9,0),Mat('Y'))
    s.add(at(box(3.4,2.1,.4,.2),0,.6,-2.7,rx=-10),v());s.add(at(box(2.7,1.5,.2,.1),0,.7,-2.25,rx=-10),Mat('P'))
    s.add(at(cyl(1.3,.2,.1),0,-1.5,.3),Mat('Y'));s.add(at(cone(1.75,.45,.55,.1),0,.3,.3),Mat('KW',share=(.3,.7)));s.add(cap((0,-1.4,.3),(0,0,.3),.26),Mat('W'));s.add(at(ell(.62,.75,.55),0,1.3,.3),Mat('P'))
    s.add(at(ball(1.15),0,3.0,.3),Mat('Z'));s.add(at(cut(ball(1.3),at(box(2,1.4,1),0,-.7,.75)),0,3.15,.2),Mat('A'));s.add(at(ball(.62),0,4.6,.2),Mat('A'))
    for x in(-1,1): s.add(tube([(x*.6,1.6,.3),(x*1.5,1.2,.6),(x*1.7,.5,.9)],.26),Mat('Z'))
    s.add(at(cyl(.3,.5,.05,'x'),3.8,-3.3,.3),Mat('Y'));
    for z in(-.55,1.15): s.add(at(torus(.52,.26,'x'),4.4,-3.3,z),Mat('Y'))
    return s
@hand('P1301')
def _(c): c.st(-1.6,-3.4,2.6,'.WW.WW|.W..W.|.W..W.|WW.WW.').st(1.4,-3.4,2.6,'.P.P.|PPPPP|.PPP.|..P..').cut().put(9,13,'EE|EE').put(9,17,'EE|EE').put(11,14,'PP').put(7,12,'AA....AA')

@pic('P1302',36,40)
def _():
    s=Scene(yaw=-20,pitch=12)
    n=7;ang=lambda Q:np.arctan2(Q[:,0],Q[:,2])*n/(2*math.pi)
    z=lambda Q:1.6*(np.abs(np.mod(ang(Q),1)-.5))
    egg=ell(3.4,3.6,3.2)
    s.add(at(lambda P:np.maximum(egg(P),(P[:,1]-.2-z(P))*.6),0,-2.4,0),Mat('ZC',share=(.35,.65)))
    s.add(at(lambda P:np.maximum(ell(3.05,3.2,2.85)(P),(P[:,1]-.1)*.6),0,-2.4,0),Mat('A'))
    s.add(at(ell(2.1,1.9,1.8),0,-1.2,.1),Mat('DX',share=(.4,.6)));s.add(cap((0,-.6,.1),(0,1.8,.2),.95,.85),Mat('Z'));s.add(at(ell(2.1,1.8,1.75),0,3.0,.4),Mat('DX',share=(.3,.7)))
    s.add(at(ell(.95,.45,.95),0,2.35,2.2),Mat('OY',share=(.4,.6)))
    for x,a in((-.5,22),(.1,-4),(.7,-28)): s.add(at(ell(.32,.95,.3),x*1.4,5.1,.1,rz=a),Mat('D'))
    for x in(-1,1): s.add(at(ell(.85,1.3,.5),x*2.3,-.3,1.0,rz=-x*40),Mat('DX',share=(.4,.6)))
    return s
@hand('P1302')
def _(c): c.st(-1.0,3.4,1.9,'.WWW.|WWJJW|WWJJW|WWJJW|.WWW.').st(1.0,3.4,1.9,'.WWW.|WJJWW|WJJWW|WJJWW|.WWW.').st(-1.6,-3.0,2.9,'AA|A.').st(1.0,-3.6,2.9,'AA|.A').st(-.2,-4.6,2.4,'AA').cut()

@pic('P1303',40,40)
def _():
    s=Scene(yaw=-20,pitch=12);w=lambda sh=(.35,.65):Mat('BS',share=sh,line='N')
    s.add(at(ell(5.4,.8,3.8),0,-4.9,0),Mat('W',line='N'))
    s.add(at(box(2.4,2.2,1.8,.15),0,-2.8,0),w());
    for x,z,r,h,t in((-3.4,.6,1.15,2.4,1.5),(3.4,.6,1.15,2.4,1.5),(0,-.6,1.45,3.9,1.9)):
        y0=-4.6;s.add(at(cyl(r,h,.1),x,y0+h,z),w());s.add(at(cyl(r+.3,.28,.1),x,y0+2*h,z),Mat('W',line='N'));s.add(at(cone(r+.35,.08,t,.05),x,y0+2*h+.25+t,z),Mat('VH',share=(.4,.6),line='N'));s.add(at(ball(.36),x,y0+2*h+2*t+.5,z),Mat('Y',line='N'))
    for x in(-1.8,-.6,.6,1.8): s.add(at(box(.38,.42,.4,.05),x,-.3,1.6),Mat('W',line='N'))
    return s
@hand('P1303')
def _(c): c.st(0,-3.6,1.9,'..NN..|.NPPN.|NPPPPN|NPPPPN|NPPPPN|NPPPPN|NPPPPN').st(-3.4,-1.6,1.8,'NN|YY|YY').st(3.4,-1.6,1.8,'NN|YY|YY').st(0,1.6,1.0,'.NN.|NYYN|NYYN|NNNN').cut()

if __name__=='__main__': main()
