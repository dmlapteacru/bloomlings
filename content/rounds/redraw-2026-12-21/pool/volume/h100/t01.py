from kit import *

@pic('P1224',40,34)
def _():
    s=Scene(yaw=0,pitch=16)
    def pt(Q): y=Q[:,1]*.96-Q[:,0]*.25;return np.where((np.abs(y-2.75)<.42)|(np.abs(y+1.9)<.5),0,-1)
    s.add(ball(3.8),Mat('VH',share=(.36,.64),pattern=pt,subs=[Mat('P')]))
    s.add(at(cut(cyl(6.0,.36,.15),cyl(4.6,2)),rz=14,rx=10),Mat('OY',share=(.45,.55)))
    s.add(at(STAR(1.35),-4.7,3.5,0),Mat('Y'));s.add(at(STAR(1.2),4.7,-3.4,0),Mat('Y'))
    return s
@hand('P1224')
def _(c): c.eyes(1.3,1.25,3.5).st(0,.05,3.8,'J...J|.JJJ.').eyes(2.5,.35,3.0,'PP|PP').st(-1.6,3.1,2.4,'WWW|WW.').cut()

@pic('P1225',38,38)
def _():
    s=Scene(yaw=-22,pitch=10);f=lambda sh=(.22,.6,.18):Mat('AOY',share=sh);c=lambda:Mat('ZC',share=(.3,.7))
    s.add(at(ell(2.2,2.6,1.9),.1,-2.3,0),f());s.add(at(ell(1.5,2.0,1),0,-2.2,1.2),c())
    s.add(at(ell(2.45,2.1,1.95),-.1,1.7,.6),f());s.add(at(ell(1.3,.85,.9),-.1,.85,1.95),c())
    for x in(-1,1): s.add(at(cone(.8,.2,1.0,.1),x*1.5,3.9,.3,rz=-x*14),f((.3,.7,0)));s.add(at(ell(1.15,.55,1.4),x*1.35,-4.7,1.3),f())
    s.add(tube([(1.0,-3.9,-1.6),(4.0,-3.9,-2),(5.2,-1.0,-2),(4.4,1.8,-2),(5.0,3.9,-2),(3.4,4.6,-1.7),(2.9,3.2,-1.6)],1.3,1.05),f((.25,.45,.3)))
    s.add(at(ell(1.35,1.3,1.2),-.1,-2.5,2.7),Mat('Z'));s.add(at(cut(ell(1.7,1.25,1.6),at(box(3,1,3),0,-1.0,0)),-.1,-1.75,2.7),Mat('A'))
    s.add(cap((-.1,-.7,2.7),(0,-.25,2.7),.28),Mat('E',small=True))
    for x in(-1,1): s.add(cap((x*1.9,-1.3,1.2),(x*1.45-.1,-2.5,3.3),.55),f())
    return s
@hand('P1225')
def _(c): c.eyes(1.1,1.95,2.4).st(-.1,1.2,2.9,'EE').st(-.1,.65,2.9,'E..E|.EE.').eyes(1.75,.75,2.3,'PP|PP').cut()

@pic('P1226',34,38)
def _():
    s=Scene(yaw=-18,pitch=10);w=lambda:Mat('HW',share=(.3,.7),line='N')
    s.add(at(ell(3.2,2.7,3.0),0,-3.2,0),w());s.add(at(ball(2.35),0,1.0,.1),w())
    s.add(at(cyl(2.5,.3,.12),0,2.75,0,rz=-6),Mat('JD',share=(.4,.6),line='J'));s.add(at(cyl(1.65,1.35,.2),.18,4.2,0,rz=-6),Mat('JD',share=(.4,.6),line='J'));s.add(at(cyl(1.78,.42,.1),.07,3.4,0,rz=-6),Mat('R',line='J',noline=True))
    s.add(at(torus(1.8,.6,'y'),0,-.65,.1),Mat('RP',share=(.5,.5),line='E'));s.add(cap((.9,-.9,1.8),(1.5,-2.9,2.6),.6),Mat('RP',share=(.5,.5),line='E'))
    s.add(at(cone(.5,.12,1.0),0,.6,3.1,rx=90),Mat('O',line='E'))
    for x in(-1,1): s.add(tube([(x*2.2,-1.6,0),(x*3.7,-.4,0),(x*4.7,.9,0)],.2),Mat('E',small=True));s.add(cap((x*3.8,-.4,0),(x*4.9,-.4,0),.18),Mat('E',small=True))
    s.add(at(ell(4.6,.9,3.4),0,-5.8,0),w())
    return s
@hand('P1226')
def _(c): c.eyes(1.0,1.2,2.1,EYE3).st(0,-.35,2.2,'J...J|.JJJ.').st(-.3,-2.6,3.0,'JJ|JJ').st(-.3,-4.0,3.0,'JJ|JJ').cut()

@pic('P1227',40,32)
def _():
    s=Scene(yaw=24,pitch=14);r=lambda:Mat('RP',share=(.75,.25));g=lambda:Mat('S')
    s.add(at(box(5.1,.55,1.7,.2),.2,-1.9,0),Mat('D'))
    s.add(at(box(3.2,1.45,1.65,.25),2.1,-.1,0),r());s.add(at(box(1.75,1.9,1.65,.35),-3.1,.35,0),r())
    s.add(at(box(2.95,.3,.2,.05),2.1,-.6,1.6),Mat('W',noline=True));s.add(at(box(1.5,.3,.2,.05),-3.1,-.6,1.6),Mat('W',noline=True))
    s.add(at(box(1.0,.75,.2,.1),-3.0,1.0,1.6),g());s.add(at(box(.2,.8,1.2,.1),-4.8,1.0,0),g())
    s.add(at(box(.2,.35,1.3,.1),-4.95,-1.0,0),Mat('Y'))
    for x in(.0,1.9,3.8): s.add(at(box(.72,.42,.15,.05),x+.3,.65,1.65),Mat('X'))
    for x in(-3.2,.6,3.7): s.add(at(cyl(1.1,.4,.15,'z'),x,-2.4,1.5),Mat('J',line='J'));s.add(at(cyl(.55,.2,.05,'z'),x,-2.4,2.0),Mat('X',line='J',noline=True))
    for z in(-.7,.7): s.add(cap((-3.0,3.0,z),(5.2,2.1,z),.24),Mat('Y',small=True))
    for i in range(6): x=-2.6+i*1.45;y=3.0-(x+3.0)*.11;s.add(cap((x,y,-.7),(x,y,.7),.2),Mat('Y',small=True))
    s.add(at(box(.6,.5,.9,.2),-3.6,2.6,0),Mat('S'))
    return s
@hand('P1227')
def _(c):
    for x in(-3.2,.6,3.7): c.st(x,-2.4,2.2,'XX|XX')
    c.cut();c.put(1,10,'Y'*30).put(2,10,('EEY'*10)).put(3,10,'Y'*30).put(1,9,'E|E|E').put(1,40,'E|E|E').put(0,9,'E'*32).put(4,11,'E'*29)

@pic('P1228',38,36)
def _():
    s=Scene(yaw=-10,pitch=16);d=Mat('AOY',share=(.3,.48,.22))
    t=tube([(-2.5,-3.4,1.0),(-1.6,-1.6,1.1),(-.2,-.4,1.0),(.5,.7,.6),(2.6,2.6,.3),(4.7,2.0,.1),(4.6,-1.0,.1),(2.4,-3.5,.1),(-2.4,-3.5,.1),(-4.6,-1.0,.1),(-4.7,2.0,.1),(-2.6,2.6,.3),(-.5,.7,1.1),(.2,-.4,1.5),(1.6,-1.6,1.5),(2.5,-3.4,1.2)],.82,n=64)
    s.add(at(t,rz=-16),d)
    return s
@hand('P1228')
def _(c):
    for x,y in((-4.9,.9),(-4.6,-1.4),(-2.3,-4.0),(.2,-4.2),(2.9,-3.4),(4.6,-1.3),(4.9,1.2),(3.3,2.6),(-3.6,3.0),(-1.0,-1.1),(1.4,-1.5)):
        a=math.radians(-16);c.st(x*math.cos(a)-y*math.sin(a),x*math.sin(a)+y*math.cos(a),.9,'WW')
    c.st(.75,2.0,1.6,BOW).cut()

@pic('P1229',40,34)
def _():
    s=Scene(yaw=-26,pitch=12);b=lambda:Mat('AZ',share=(.78,.22));t=lambda:Mat('C')
    s.add(melt(1.2,at(ell(2.9,2.7,2.6),0,-1.6,-.6),at(ell(2.2,1.7,3.2),.3,-2.8,-2.4)),b());s.add(at(ell(2.5,2.25,2.1),0,1.8,.9),b())
    for x in(-1,1):
        s.add(at(ell(1.25,.95,.95),x*.95,.85,2.7),t());s.add(tube([(x*1.0,.2,3.0),(x*1.15,-1.2,3.3),(x*1.0,-2.5,3.2)],.5,.26),Mat('W'))
        s.add(at(ell(2.0,.5,1.15),x*2.9,-3.9,1.6,ry=-x*20),b())
    s.add(at(ell(.65,.42,.4),0,1.75,3.1),Mat('J'))
    for x in(-1,1): s.add(at(ell(1.5,.45,.9),1.0+x*.9,-3.6,-5.6,ry=x*30),b())
    s.add(at(torus(2.05,.6,'y'),0,-.3,.4,rx=12),Mat('RP',share=(.55,.45)))
    return s
@hand('P1229')
def _(c):
    c.eyes(1.2,2.6,2.6).eyes(1.3,.75,3.6,'A.A|...|A.A').eyes(2.2,1.5,2.2,'PP|PP').cut()

@pic('P1230',34,38)
def _():
    s=Scene(yaw=-20,pitch=10);g=lambda sh=(.45,.55):Mat('OY',share=sh);r=lambda:Mat('RP',share=(.74,.26))
    s.add(turned([(1.3,-3.6),(1.2,-3.1),(2.3,-2.5),(3.0,-.9),(3.1,1.2),(2.6,2.2)],.15),r());s.add(turned([(2.2,-4.7),(2.0,-4.2),(1.2,-3.6)],.1),g())
    s.add(at(cyl(2.8,.34,.15),0,2.3,0),g());s.add(turned([(2.2,2.6),(1.5,3.5),(.8,3.8)],.1),r());s.add(at(cyl(.7,.4,.1),0,4.1,0),g());s.add(at(cyl(1.3,.38,.1),0,4.8,0),g())
    for x in(-1,1): s.add(at(torus(1.0,.34,'z'),x*3.6,1.0,0),g())
    s.add(cap((0,-1.6,2.7),(0,-1.7,4.4),.42),g());s.add(cap((0,-1.7,4.3),(0,-2.8,4.4),.38),g());s.add(at(box(.9,.28,.25,.1),0,-.9,4.3),g())
    s.add(at(torus(1.2,.56,'z'),3.9,-3.5,1.6,ry=-6),Mat('AZ',share=(.35,.65)));s.add(at(torus(1.2,.56,'z'),2.3,-3.7,3.4,ry=-6),Mat('AZ',share=(.35,.65)));s.add(at(cyl(4.6,.34,.15),.8,-5.2,.8),Mat('A'))
    return s
@hand('P1230')
def _(c): c.st(-.1,.7,3.1,'..WW..|.WWWW.|GWYYWG|GWYYWG|.WWWW.|..WW..').cut()

@pic('P1231',36,38)
def _():
    s=Scene(yaw=-18,pitch=12);g=lambda sh=(.18,.34,.48):Mat('AOY',share=sh)
    s.add(turned([(1.0,-3.0),(.6,-2.7),(.55,-1.9),(1.7,-1.2),(2.7,.4),(3.0,2.4),(3.15,4.2)],.1),g());s.add(at(cyl(3.3,.3,.15),0,4.2,0),Mat('Y'));s.add(at(cyl(2.75,.1),0,4.45,0),Mat('A'))
    s.add(at(cyl(2.0,.4,.1),0,-3.4,0),g());s.add(at(box(2.4,.95,2.0,.15),0,-4.7,0),Mat('NB',share=(.25,.75)));s.add(at(box(1.3,.45,.2,.1),0,-4.7,2.0),Mat('Y'))
    for x in(-1,1): s.add(tube([(x*2.9,3.3,0),(x*4.7,3.4,0),(x*4.7,1.2,0),(x*2.5,.1,0)],.44),g((.2,.4,.4)))
    return s
@hand('P1231')
def _(c): c.st(-.1,1.9,2.9,'....R....|...RRR...|RRRRRRRRR|.RRRRRRR.|..RRRRR..|.RRRRRRR.|.RR...RR.').st(-1.9,3.0,2.2,'CC|CC|CC|.C').cut()

@pic('P1232',38,37)
def _():
    s=Scene(yaw=-20,pitch=6);g=lambda:Mat('MGL',share=(.25,.55,.2))
    s.add(tube([(0,0,-.6),(.3,-3,-.6),(0,-5.4,-.4)],.5),g())
    for x,y in((-1,-3.7),(1,-4.2)): s.add(at(ell(2.2,1.05,.4),x*2.3,y,-.1,rz=-x*22),g())
    for k,(n,r,z) in enumerate(((9,3.5,-.45),(9,3.05,.15))):
        for i in range(n):
            a=2*math.pi*(i+.5*k)/n;s.add(at(ell(1.0,1.75,.35),r*math.sin(a),1.7+r*math.cos(a),z,rz=-math.degrees(a)),Mat('O' if k==0 else 'Y'))
    s.add(at(ell(2.35,2.35,.95),0,1.7,.4),Mat('A'))
    return s
@hand('P1232')
def _(c):
    x,y=c.p(0,1.7,1.3);x=int(x);y=int(y)
    for j in range(-5,6):
        for i in range(-5,6):
            if (i+j)%4==0 and (i-j)%4==0 and i*i+j*j<30: c.g[y+j][x+i]='E';c.g[y+j][x+i+1]='E'
    g=[r[:] for r in c.g]
    for j in range(1,len(g)-1):
        for i in range(1,len(g[0])-1):
            if g[j][i]=='Y' and any(g[j+b][i+a]=='A' for a in(-1,0,1) for b in(-1,0,1)): c.g[j][i]='O'
    c.cut()

@pic('P1233',40,36)
def _():
    s=Scene(yaw=26,pitch=14);w=lambda:Mat('HW',share=(.25,.75),line='N')
    s.add(at(ell(4.0,1.7,2.3),.6,-2.2,0),w())
    s.add(tube([(-2.6,-1.8,0),(-4.2,-.4,0),(-3.7,1.8,0),(-2.9,3.4,0)],1.05,.9),w());s.add(at(ell(1.6,1.35,1.25),-3.2,4.1,0),w())
    s.add(at(cone(.85,.2,.9),-5.1,3.8,0,rz=80),Mat('O',line='N'))
    s.add(at(ell(1.7,1.5,.6),4.1,-.6,1.0,rz=-35),w());s.add(at(ell(1.7,1.5,.6),4.1,-.6,-1.0,rz=-35),w())
    s.add(at(box(.45,1.5,1.5,.3),2.3,.6,0),Mat('RP',share=(.5,.5),line='N'));s.add(at(box(1.6,.45,1.5,.25),.8,-.5,0),Mat('RP',share=(.4,.6),line='N'))
    s.add(at(cyl(5.4,.4,.1),0,-3.7,0),Mat('NBS',share=(.2,.55,.25),line='N'))
    return s
@hand('P1233')
def _(c): c.st(-3.7,4.4,1.2,'JJ|WJ|JJ|JJ').st(-3.0,3.6,1.3,'PP|PP').cut()

if __name__=='__main__': main()
