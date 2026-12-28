"""The second hundred (hundred2.json), P1349–P1373. python3 h200/g2.py [codes…]"""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),'h100'))
from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)
def legs(s,x,y,z,m,shoe,r=.8,h=1.0,foot=(1.05,.6,1.3)):
    for q in(-1,1): s.add(at(cyl(r,h,.3),q*x,y,z),m);s.add(at(ell(*foot),q*x,y-h-.1,z+.4),shoe)

def fl(s,x,y,z,k,m,mid='Y',n=5,line='E'):
    """A flower of n round petals facing us."""
    for i in range(n): a=i*2*math.pi/n;s.add(at(ell(.75*k,.75*k,.5),x+.95*k*math.sin(a),y+.95*k*math.cos(a),z),Mat(m,line=line))
    s.add(at(ball(.62*k),x,y,z+.5),Mat(mid,line=line))

@pic('P1349',38,40)
def _():
    s=S(6);a=lambda sh=(.3,.7):Mat('AO',share=sh)
    s.add(at(turned([(.5,-3.6),(2.2,-2.2),(3.9,.2),(4.2,1.8),(3.2,3.0),(1.2,3.4)],.3),0,2.9,0),Mat('FR',share=(.25,.75)))
    for i in range(7): b=math.radians(-100+i*200/6);s.add(at(ell(.6,1.5,.5),1.5*math.sin(b),6.0+.55*math.cos(b),.6,rz=-math.degrees(b)),Mat('G'))
    s.add(at(ell(2.1,1.7,1.6),0,-5.4,-.8),a());s.add(at(ell(2.7,2.2,1.9),0,-2.9,.9),a((.2,.8)))
    for x in(-1,1):
        s.add(tube([(x*1.8,-3.9,-.2),(x*4.9,-2.6,.2),(x*5.0,.3,.8),(x*4.0,1.4,1.4)],.62),Mat('A'))
        s.add(tube([(x*1.5,-5.0,-.4),(x*3.4,-4.7,0),(x*4.6,-6.6,.4)],.58),Mat('A'));s.add(tube([(x*1.0,-6.2,-.4),(x*2.0,-6.4,0),(x*2.4,-7.2,.4)],.55),Mat('A'))
    return s
@hand('P1349')
def _(c):
    c.pair(1.15,-2.6,2.7,BIG).mid(-4.0,2.7,'E.....E|.EEEEE.').pair(2.1,-3.6,2.2,'RR')
    for x,y in((2.6,3.9),(0,4.2),(1.4,2.5),(0,1.0),(2.7,1.6)): c.pair(x,y,3.5,'Y|Y') if x else c.mid(y,3.6,'Y|Y')
    c.cut()

@pic('P1350',36,40)
def _():
    s=S(6);b=lambda sh=(.3,.7):Mat('NB',share=sh)
    s.add(at(cone(4.3,1.7,3.0,.3),0,-3.6,0),b());s.add(at(cone(1.7,1.0,2.9,.2),0,-3.6,2.0),Mat('S',line='N'))
    for x in(-1,1): s.add(at(ell(1.0,1.9,.9),x*2.7,-2.2,1.2,rz=x*30),b((.35,.65)))
    s.add(melt(.4,*[at(ball(1.15),x,-.6-abs(x)*.12+(.0 if abs(x)>1 else -.3),.8-abs(x)*.12) for x in(-2.8,-1.5,0,1.5,2.8)]),Mat('W',line='B'))
    s.add(at(ell(2.8,2.9,1.7),0,2.4,-.6),Mat('XW',share=(.25,.75)));s.add(at(ell(2.15,2.1,1.7),0,2.4,.4),Mat('Z'))
    s.add(both(at(ell(2.45,2.3,1.9),0,2.7,.3),at(box(9,2,9),0,5.6,0)),Mat('W',line='X'))
    for x,h in((-2.2,1.5),(-1.1,2.1),(0,2.9),(1.1,2.1),(2.2,1.5)): s.add(at(cone(.75,.1,h/2+.3,.05),x,4.6+h/2-abs(x)*.12,.4,rz=-x*7),Mat('S',line='N'))
    return s
@hand('P1350')
def _(c):
    c.pair(1.0,2.4,2.1,'JJJ|BWJ|BBJ|JJJ',flip=True).pair(1.0,3.35,2.1,'..EE|EE..',flip=True).mid(1.0,2.2,'RRR').pair(1.6,1.6,1.9,'P|P')
    for x,h in((-1.1,4.9),(0,5.3),(1.1,4.9)): c.st(x,h,1.0,'W|W')
    c.mid(-3.6,3.6,'..W..|W.W.W|.WWW.|W.W.W|..W..').mid(4.4,1.4,'NNNNNNN').cut()

STR=lambda k,o=0,sl=0:(lambda P:np.where(np.floor((P[:,1]+np.abs(P[:,0])*sl+o)/k)%2==0,(np.floor((P[:,1]+np.abs(P[:,0])*sl+o)/k/2)%5).astype(int),-1))
@pic('P1351',40,38)
def _():
    s=S(8)
    C='RYGBO';w=lambda f:Mat('W',pattern=lambda P:np.where(np.floor(f(P)/.62)%2==0,(np.floor(f(P)/1.24)%5).astype(int),-1),subs=[Mat(c,line='E') for c in C])
    for x,z in((-3.6,-.9),(2.2,-.9),(-2.6,.9),(3.2,.9)): s.add(at(cone(.8,.95,2.0,.2),x,-3.9,z),w(lambda P:P[:,1]+20) if z>0 else Mat('X'));s.add(at(cyl(.92,.45,.15),x,-6.1,z),Mat('J'))
    s.add(at(ell(4.6,2.4,1.9),0,-.6,0),w(lambda P:P[:,0]+.25*(P[:,1]+.6)**2*np.sign(P[:,0])*.25+20))
    s.add(tube([(2.9,.4,.2),(4.2,2.4,.2),(4.9,3.9,.2)],1.75,1.45),w(lambda P:P[:,1]*.9-P[:,0]*.35+20))
    s.add(melt(.5,at(ell(2.0,1.75,1.5),5.3,4.6,.4),at(ell(1.5,1.15,1.2),7.2,3.5,.4)),Mat('W'));s.add(at(ell(1.15,1.05,1.25),8.0,3.2,.45),Mat('J'))
    for z,x in((-.8,4.6),(.9,4.9)): s.add(at(ell(.5,1.15,.4),x,6.7,z,rz=12),Mat('W'))
    for i,(x,y) in enumerate(((3.9,6.4),(3.0,5.3),(2.4,4.1),(1.9,2.9),(1.4,1.8))): s.add(at(ball(.95),x,y,.1),Mat(C[i]))
    s.add(tube([(-4.4,.6,0),(-5.8,.4,0),(-6.2,-1.6,0)],.42,.7),Mat('J'))
    return s
@hand('P1351')
def _(c): c.st(6.0,4.9,1.9,EYE3).st(8.3,3.5,1.7,'W').st(7.6,2.6,1.7,'WW').cut()

@pic('P1352',38,40)
def _():
    s=S(12)
    s.add(at(cyl(4.2,2.8,.9),0,-1.8,0),Mat('R'));s.add(at(torus(4.1,.45,'y'),0,.9,0),Mat('X'))
    for x in(-1,1): s.add(at(torus(1.0,.45,'z'),x*4.8,-.6,0),Mat('X'))
    s.add(at(ell(4.3,1.5,4.0),.5,2.6,0,rz=-10),Mat('XW',share=(.3,.7)));s.add(at(ball(.9),.8,4.4,.2),Mat('R'))
    for x,y,k in((-4.4,3.6,1.1),(-3.4,5.3,1.3),(-5.0,5.8,.9),(5.0,2.8,1.0),(5.4,4.6,.9)): s.add(at(ball(k),x,y,-1),Mat('S',line='B'))
    for i in range(5): x=-3.6+i*1.8;s.add(melt(.2,at(ball(.85),x,-6.6,1.0),at(cone(.8,.1,1.0,.05),x,-5.6,1.0)),Mat('O'));s.add(at(ell(.42,.75,.4),x,-6.7,1.8),Mat('Y',noline=True))
    return s
@hand('P1352')
def _(c): c.pair(1.7,-1.3,4.0,BIG).pair(1.75,0,4.0,'...EEE|.EEEE.|EEE...',flip=True).mid(-3.0,4.2,'.EEEEEEE.|EWWWWWWWE|EWEWEWEWE|.EEEEEEE.').cut().swap('R','X',(14,17,0,40))

@pic('P1353',30,40)
def _():
    s=S(5)
    for x in(-1,1): s.add(at(cyl(.95,1.1,.3),x*1.15,-5.7,.1),Mat('B'));s.add(at(ell(1.15,.6,1.3),x*1.2,-6.8,.5),Mat('J'))
    s.add(at(cone(2.6,2.1,2.0,.4),0,-2.9,0),Mat('R'))
    for x in(-1,1): s.add(cap((x*2.2,-1.6,0),(x*3.0,-3.9,.4),.82),Mat('R'));s.add(at(ball(.75),x*3.05,-4.6,.6),Mat('W'));s.add(at(ell(1.0,.5,.9),x*2.1,-1.0,.1),Mat('Y'))
    s.add(at(ell(2.2,1.9,1.8),0,.9,.2),Mat('Z'));s.add(melt(.6,at(ell(2.9,2.9,2.2),0,4.6,-.1),at(ell(2.7,1.8,2.1),0,2.6,-.1)),Mat('JD',share=(.6,.4)))
    return s
@hand('P1353')
def _(c):
    c.pair(1.0,.75,2.0,'JJ|JJ').mid(-.15,2.1,'EEE').mid(-.65,1.6,'YYYYYYY').pair(1.5,.1,1.9,'RR').mid(-3.6,2.7,'WWWWWWWWWWW|WWWWWYWWWWW')
    for y in(-1.6,-2.3,-3.0): c.mid(y,2.5,'Y').pair(.75,y,2.4,'YY')
    c.cut()

@pic('P1354',38,40)
def _():
    s=S(6)
    pat=lambda P:np.where(np.floor((np.arctan2(P[:,0],P[:,2]+5.0)*180/np.pi+90)/13)%2==0,0,-1)
    s.add(cut(both(at(ell(6.0,4.2,4.4),0,2.6,0),at(box(9,4,9),0,6.4,0)),at(ell(5.2,.9,3.8),0,2.3,0)),Mat('Y',line='A',pattern=pat,subs=[Mat('R',line='A')]))
    for x in(-5.4,-1.9,1.9,5.4): s.add(cap((x,2.4,.6),(x*.35 if abs(x)>3 else x*.55,-2.2,.6),.2),Mat('E',small=True))
    w=lambda sh=(.2,.8):Mat('XW',share=sh)
    s.add(at(ell(2.5,2.3,1.8),0,-4.9,0),w())
    for x in(-1,1): s.add(at(ell(.75,1.2,.7),x*2.2,-3.2,.6,rz=x*-24),w());s.add(at(ell(.85,1.0,.9),x*1.5,-6.8,.9),w());s.add(at(ell(1.1,.55,.5),x*2.6,-1.6,0,rz=x*12),Mat('J'));s.add(at(cone(.42,.15,.6),x*1.3,.2,0,rz=-x*14),Mat('Y',line='A'))
    s.add(at(ell(2.1,1.9,1.7),0,-1.8,.6),w((.1,.9)));s.add(at(ell(1.6,1.0,1.0),0,-2.9,1.7),Mat('P'))
    return s
@hand('P1354')
def _(c):
    c.pair(1.0,-1.4,2.2,'JJ|JW|JJ|JJ').st(-1.25,-.5,2.0,'.JJJ|JJJJ|JJJ.' if 0 else 'JJJ|JJ.').pair(.6,-2.7,2.7,'EE').mid(-3.3,2.7,'E...E|.EEE.').st(-1.0,-4.8,1.8,'.JJJ|JJJJ|JJJ.').st(1.2,-5.5,1.8,'.JJ|JJJ|JJJ').pair(1.5,-7.2,1.7,'JJJJJ').cut()

@pic('P1355',34,40)
def _():
    s=S(6);g=lambda sh=(.3,.7):Mat('DX',share=sh)
    s.add(melt(.5,at(box(2.9,4.6,2.2,1.0),0,1.0,0),at(box(3.3,1.0,2.4,.5),0,2.6,.3),at(box(2.6,1.5,2.1,.7),0,-2.6,.4)),g((.25,.75)))
    s.add(melt(.3,at(box(.85,2.2,.8,.4),0,.5,2.6),at(ell(1.3,.75,.8),0,-1.3,2.7)),g((.3,.7)))
    for x in(-1,1): s.add(at(box(.5,2.2,.8,.3),x*3.3,.4,-.2),g())
    s.add(at(ell(4.4,1.5,2.4),0,-6.0,0),g());s.add(at(torus(3.4,.8,'y'),0,-4.3,0),Mat('G'))
    for x in(-1,1): s.add(at(ell(1.6,.6,.4),x*2.6,5.6,.6,rz=x*-24),Mat('G'))
    return s
@hand('P1355')
def _(c):
    c.pair(1.7,1.4,2.5,'EEEEEE|EJJJJE|.EJJE.').mid(-2.7,2.8,'EEEEEEEEE|EDDDDDDDE|.EEEEEEE.').pair(.6,-1.6,3.4,'E')
    F=lambda k,m='Y':'..EEE..|.E#E#E.|E##E##E|E##@##E|.E###E.|E##E##E|.EE.EE.'.replace('.E#E#E.','.E###E.').replace('E##E##E|E##@##E','E#####E|E##@##E').replace('#',k).replace('@',m)
    G=lambda k:f'.EE.EE.|E{k}{k}E{k}{k}E|E{k}{k}{k}{k}{k}E|.E{k}Y{k}E.|E{k}{k}{k}{k}{k}E|E{k}{k}E{k}{k}E|.EE.EE.'
    c.pair(3.5,-3.9,1.6,G('W')).pair(1.75,-4.5,3.2,G('R')).mid(-4.5,3.9,G('P')).pair(1.55,5.5,1.6,G('P')).mid(5.6,1.9,G('R')).cut()

@pic('P1356',38,40)
def _():
    s=S(8);b=lambda sh=(.25,.75):Mat('NB',share=sh)
    s.add(at(ell(4.6,3.6,2.9),0,-2.4,0),b());s.add(at(ell(3.3,1.7,2.0),0,-4.0,1.5),Mat('W',line='N'))
    for x in(-1,1): s.add(at(ell(1.9,.75,.9),x*5.0,-3.2,.5,rz=x*24),b())
    s.add(at(cone(.85,.12,3.4,.05),0,4.0,.6),Mat('W'))
    for y,k,m in((1.5,1.75,'R'),(2.9,1.55,'Y'),(4.2,1.35,'G')): s.add(at(torus(k,.52,'y'),0,y,.6,rx=8,rz=(-6 if m=='Y' else 6)),Mat(m))
    s.add(at(ell(6.2,1.0,3.0),0,-6.1,.4),Mat('S',line='B'))
    return s
@hand('P1356')
def _(c):
    c.pair(2.0,-1.6,3.0,BIG).mid(-2.8,3.2,'E.....E|.EEEEE.').pair(3.0,-2.8,2.7,'RRR|RRR')
    for x in(-4.2,-1.6,1.4,4.0): c.st(x,-6.1,3.2,'.WWW')
    c.cut()

@pic('P1357',40,30)
def _():
    s=S(4)
    s.add(at(box(6.6,.35,1.6,.1),-.2,-2.5,0),Mat('J'))
    s.add(melt(.5,at(box(4.2,.95,1.4,.5),-1.4,-1.0,0),at(ell(4.4,.75,1.0),3.2,-1.3,0),at(ell(2.0,1.7,1.2),-2.7,.3,0)),Mat('FR',share=(.2,.8)))
    s.add(at(box(1.7,.4,1.8,.12),7.2,-2.2,.2),Mat('Y'));s.add(cap((-6.0,-.6,0),(-6.0,2.0,0),.45),Mat('X'));s.add(at(box(1.7,.75,1.8,.15),-6.2,2.6,0),Mat('Y'))
    s.add(at(ball(1.9),.4,1.7,.2),Mat('B'))
    for x in(-4.6,4.4): s.add(at(cyl(2.4,.8,.35,'z'),x,-2.25,1.7),Mat('J'))
    return s
@hand('P1357')
def _(c):
    c.st(1.4,1.6,1.9,'.EEEE|EWWWW|EWWWW|.EEEE').st(-.3,2.5,1.9,'WW')
    for x in(-4.6,4.4): c.disc(x,-2.2,2.6,(3.4,'X'),(2.0,'W'));c.st(x,-2.2,2.6,'.R.|RRR|.R.')
    c.disc(-1.2,-.9,1.6,(2.6,'W')).st(-1.2,-.9,1.6,'.R.|RR.|.R.|.R.'[:0]+'YY|YY').st(1.9,-1.4,1.3,'WWWW').cut()

@pic('P1358',38,38)
def _():
    s=S(8);p=lambda sh=(.25,.75):Mat('PK',share=sh)
    s.add(melt(.35,*[at(ell(a,b,1.6),x*q,y,z) for q in(-1,1) for x,y,z,a,b in((1.7,3.4,0,1.9,1.5),(3.4,2.0,0,1.5,1.6),(3.7,-.1,.1,1.4,1.5),(1.6,1.2,.6,2.0,1.9),(2.2,-1.4,.3,2.0,1.4))]),p((.2,.8)))
    s.add(at(ell(2.0,1.3,1.6),0,-2.1,.6),p((.2,.8)))
    for x in(-1,1): s.add(cap((x*1.2,-3.2,.2),(x*1.6,-4.7,.2),.42),Mat('E'));s.add(at(ell(1.2,.65,1.2),x*1.8,-5.3,.5),Mat('B'));s.add(tube([(x*4.3,-1.2,.2),(x*5.4,-1.9,.4),(x*5.3,-3.2,.8)],.4),Mat('E'));s.add(at(ball(.7),x*5.2,-3.5,.8),Mat('W'))
    return s
@hand('P1358')
def _(c):
    c.mid(3.3,1.8,'F|F|F|F|F|F|F')
    c.pair(2.0,3.7,1.6,'FFFF.|...FF|....F|..FF.',flip=True).pair(3.7,2.6,1.4,'FFF.|..FF|...F',flip=True).pair(4.2,-.5,1.4,'FFF|..F',flip=True).pair(3.2,-1.9,1.8,'.FFF|FF..',flip=True)
    for x in(-1.75,1.75): c.disc(x,.5,2.4,(4.3,'J'),(3.1,'W'))
    c.mid(-.6,2.4,'KKK|KKK|KKK|KKK').mid(.7,2.4,'JJJ').pair(1.6,.4,2.5,'JJJ|JWJ|JJJ|JJJ').mid(-1.9,2.4,'KKKKKKKKK|KEKKKKKEK|KKEEEEEKK|KKKRRRKKK'.replace('R','F')).cut()

@pic('P1359',36,41)
def _():
    s=S(4)
    s.add(at(cyl(2.7,1.9,.25),0,-5.0,0),Mat('R'));s.add(at(cyl(2.7,1.9,.25),0,-1.1,0),Mat('T'));s.add(at(melt(.4,cyl(2.6,1.5,.4),at(ell(2.6,1.5,2.6),0,1.2,0)),0,2.7,0),Mat('Y'))
    for x in(-1,1):
        s.add(plate([(x*2.2,4.0),(x*7.4,4.9),(x*7.0,3.4),(x*6.2,2.9),(x*5.9,2.0),(x*4.8,1.8),(x*4.4,1.0),(x*2.2,1.2)][::x],.5,.15),Mat('B'))
        s.add(at(ball(.95),x*2.7,.5,-.2),Mat('T'));s.add(at(cone(.6,.1,.8,.05),x*1.5,5.9,0,rz=-x*16),Mat('Y'))
    s.add(at(ell(1.0,.85,1.2),0,2.4,2.7),Mat('O'))
    s.add(at(cyl(3.3,.5,.2),0,-7.2,0),Mat('A'))
    return s
@hand('P1359')
def _(c):
    c.pair(1.35,3.6,2.4,'WWWW|WJJW|WJJW|WWWW').pair(1.3,4.6,2.2,'EEEE').mid(2.2,3.6,'EEE')
    c.pair(1.35,-.4,2.6,'.WWW.|WWJJW|WWJJW|.WWW.',flip=True).mid(-1.2,2.8,'EEE|.E.').mid(-2.2,2.7,'EEEEEEEEEEE|EWEWEWEWEWE|EEEEEEEEEEE')
    c.pair(1.35,-4.1,2.6,'YYYYY|YJJJY|YJWJY|YYYYY').mid(-5.0,2.8,'E.E').mid(-5.9,2.7,'.WWWWWWWWW.|WWEWWEWWEWW'[:0]+'EEEEEEEEE|EWWEWEWWE|EEEEEEEEE')
    for x,y in((3.6,3.6),(4.8,3.7),(6.0,4.1)): c.pair(x,y,.6,'WW|WW|W.' if 0 else 'W|W|W')
    c.cut()

@pic('P1360',40,40)
def _():
    s=S(6);o=lambda sh=(.2,.8):Mat('XW',share=sh)
    for i,(a,m) in enumerate(((-70,'T'),(-48,'R'),(-26,'T'),(-4,'R'))): s.add(at(ell(1.05,2.9,.5),-3.2+2.6*math.sin(math.radians(a)),-1.6+2.9*math.cos(math.radians(a)),-1.4-.1*i,rz=-a),Mat(m))
    s.add(melt(.6,at(ell(3.2,2.9,2.2),-.6,-3.0,0),at(cone(1.9,1.4,1.8,.2),-.6,-.2,0)),o())
    for x in(-1,1): s.add(at(ell(1.2,.45,1.2),-.6+x*1.3,-6.2,.8),Mat('O'))
    s.add(at(ell(2.3,2.1,1.8),-.6,2.4,.2),o((.12,.88)))
    for x,y in((-1.5,4.7),(0,5.4),(1.5,4.7)): s.add(at(ell(.75,1.15,.6),-.6+x,y,0,rz=-x*12),Mat('R'))
    s.add(at(ell(.7,1.0,.5),-.6,.2,1.9),Mat('R'))
    s.add(at(cone(.7,2.4,1.9,.1),3.6,1.7,2.2,rz=-78),Mat('Y'));s.add(at(ell(.6,2.6,1.6),5.6,2.1,2.2,rz=12),Mat('R'));s.add(at(ell(1.7,.85,.8),2.3,-.9,1.8,rz=40),o())
    s.add(at(ell(1.1,.8,1.0),-.4,1.6,2.0),Mat('O'))
    return s
@hand('P1360')
def _(c): c.pair(1.05,2.8,2.1,EYE,cx=-.6).mid(1.6,3.0,'EEEEE',cx=-.4).pair(.95,3.9,1.9,'EEE',cx=-.6).st(-.9,-2.6,2.3,'X..X..X|.XX.XX.').st(-.9,-3.9,2.3,'X..X..X|.XX.XX.').st(3.2,2.2,3.4,'WWW').cut()

@pic('P1361',38,38)
def _():
    s=S(6)
    for x in(-1,1):
        s.add(at(ell(3.3,2.7,.5),x*3.9,1.3,-.8,rz=x*24),Mat('AZ',share=(.25,.75)));s.add(at(ell(2.4,1.9,.5),x*3.2,-2.6,-.9,rz=x*-30),Mat('AZ',share=(.3,.7)))
        s.add(at(ell(1.2,1.2,.4),x*4.6,1.6,-.2),Mat('O'))
        s.add(tube([(x*.9,4.0,.2),(x*1.7,5.6,.2),(x*3.2,6.4,.2)],.36),Mat('A'))
        for q,(u,v) in enumerate(((1.35,5.0),(2.1,5.9))): s.add(cap((x*u,v,.2),(x*(u-.55),v+.95,.2),.32),Mat('A'));s.add(cap((x*u,v,.2),(x*(u+.9),v-.45,.2),.32),Mat('A'))
    s.add(at(ell(2.5,3.0,1.8),0,-2.5,.2),Mat('R'))
    for x in(-1,1): s.add(at(ell(.85,1.5,.7),x*2.5,-2.0,.9,rz=x*24),Mat('R'));s.add(at(ball(.65),x*3.0,-3.6,1.1),Mat('A'))
    s.add(at(torus(1.4,.65,'y'),0,.1,.3),Mat('G'));s.add(at(ell(2.5,2.2,1.8),0,2.4,.4),Mat('W'))
    return s
@hand('P1361')
def _(c):
    c.pair(1.05,2.4,2.2,BIG).mid(1.1,2.2,'E.E|.E.').pair(1.9,1.3,1.9,'OO').pair(4.6,1.6,.3,'EE|EE')
    n=c.col(0,0,2);y=round(c.p(0,-1.6,2.0)[1])
    for j,t in enumerate(('W..','.W.','..W','...','GGG','...','..W','.W.','W..')):
        for x in range(n-9,n+10):
            k=abs(x-n)%4;k=k if k<3 else 1
            if 0<=y+j<len(c.g) and 0<=x<len(c.g[0]) and c.g[y+j][x]=='R' and t[k]!='.': c.g[y+j][x]=t[k]
    c.cut()

@pic('P1362',34,40)
def _():
    s=S(5);t=lambda sh=(.25,.75):Mat('MT',share=sh)
    s.add(at(cone(3.2,2.0,3.2,.4),.4,-4.0,0),t());s.add(at(ell(2.4,1.4,1.6),.4,-1.0,0),t())
    s.add(at(ell(2.7,2.0,1.6),.4,2.0,-.4),Mat('M'));s.add(at(ell(2.2,2.2,1.8),.4,1.5,.3),t((.1,.9)))
    for i in range(5): a=math.radians(-60+30*i);s.add(at(cone(.62,.12,1.25,.05),.4+3.0*math.sin(a),2.5+3.0*math.cos(a),0,rz=-math.degrees(a)),Mat('T'))
    s.add(at(box(2.6,.62,1.6,.25),.4,3.4,.5),t())
    s.add(cap((-1.8,-.9,.2),(-4.0,.6,.4),.85),t());s.add(at(ball(.95),-4.3,1.2,.5),t((.2,.8)))
    s.add(at(cone(.4,1.4,1.4,.1),-4.4,3.0,.6),Mat('O'));s.add(melt(.3,at(ball(1.6),-4.4,5.0,.6),at(ball(1.15),-4.4,6.5,.6)),Mat('PK',share=(.3,.7)))
    s.add(at(box(1.2,1.7,.5,.15),2.9,-2.7,1.6,rz=-12),Mat('W'));s.add(cap((2.2,-1.0,.2),(3.6,-3.4,1.6),.75),t())
    return s
@hand('P1362')
def _(c):
    c.pair(.95,1.5,2.1,'JJ|JW|JJ',cx=.4).mid(.2,2.1,'E...E|.EEE.',cx=.4).pair(1.55,.7,1.9,'PP',cx=.4).st(-4.8,6.6,1.8,'WW|W.').mid(3.5,2.1,'M.M.M',cx=.4)
    c.st(3.0,-2.0,2.2,'MMM|...|MM.')
    for x in(-1.0,.6): c.st(x,-3.9,2.8,'M..|M..|M..|.M.|.M.|.M.|..M|..M')
    c.cut()

@pic('P1363',38,37)
def _():
    s=S(0)
    for a in(-126,126,-54,54): s.add(at(ell(1.7,3.4,.5),4.0*math.sin(math.radians(a)),4.0*math.cos(math.radians(a)),-1.4,rz=-a),Mat('G'))
    for i in range(5): a=math.radians(i*72);s.add(at(ell(2.45,2.75,.8),3.5*math.sin(a),3.5*math.cos(a),-.2*(i%2),rz=-i*72),Mat('FR',share=(.2,.8)))
    s.add(at(torus(1.95,.8),0,0,.8),Mat('AO',share=(.3,.7)));s.add(at(cyl(1.7,.3,.1,'z'),0,0,.7),Mat('F'))
    return s
@hand('P1363')
def _(c):
    for i in range(5):
        a=i*72
        for r,d,t in((3.6,-20,'WW|WW'),(3.6,20,'WW|WW'),(4.6,0,'WWW|WWW'),(5.4,-14,'WW'),(5.4,14,'WW')):
            b=math.radians(a+d);x,y=r*math.sin(b),r*math.cos(b)
            if i==0 and d==0: c.mid(y,.9,t)
            elif i==0 and d>0: c.pair(x,y,.9,t)
            elif i in(1,2): c.pair(x,y,.9,t)
    c.mid(0,1.4,'..Y..|.....|Y.Y.Y|.....|..Y..').cut()

@pic('P1364',40,38)
def _():
    s=S(6);z=lambda sh=(.25,.75):Mat('AZ',share=sh)
    for x in(-1,1): s.add(at(ell(1.7,1.9,1.6),x*3.4,-4.2,.4,rz=x*-26),z());s.add(at(ell(1.3,.6,1.3),x*3.9,-6.0,.8),z())
    s.add(at(ell(3.9,3.4,2.7),0,-1.9,0),z((.18,.82)));s.add(at(cyl(3.5,.8,.4),0,-4.0,.1),Mat('NB',share=(.35,.65)));s.add(at(box(1.1,1.4,.5,.2),0,-4.8,2.7),Mat('NB',share=(.3,.7)))
    for x in(-1,1): s.add(tube([(x*3.0,.4,.2),(x*5.1,-1.2,.6),(x*4.6,-3.2,1.8)],1.05,.8),z())
    s.add(at(ell(2.5,2.2,1.9),0,2.6,.4),z((.15,.85)));s.add(both(at(ell(2.7,2.4,2.1),0,2.8,.2),at(box(9,2,9),0,5.7,0)),Mat('J'));s.add(at(ell(.85,.9,.8),0,5.5,0),Mat('J'))
    for x in(-1,1): s.add(at(ball(.65),x*2.5,2.2,.1),z())
    return s
@hand('P1364')
def _(c):
    c.pair(1.05,2.5,2.3,'.EEE|EEE.' if 0 else 'EE..|.EEE|.JJJ|.JWJ' if 0 else 'EEE.|.EEE|.JJ.|.JJ.',flip=True).mid(1.35,2.4,'.EEEEE.|EWWWWWE|.EEEEE.').pair(1.8,1.6,2.0,'PP')
    c.mid(-1.0,2.9,'E.......E|.EE...EE.'.replace('.......','.......')).mid(-2.6,2.9,'E').mid(4.75,1.0,'WWW').pair(.7,-5.0,3.3,'W|W|W').cut()

@pic('P1365',34,40)
def _():
    s=S(10);w=lambda sh=(.2,.8):Mat('XW',share=sh)
    s.add(at(cone(2.8,3.2,2.2,.2),0,-4.3,0),Mat('JD',share=(.45,.55)));s.add(at(cyl(4.6,.35,.2),0,-1.9,0),Mat('D',line='J'));s.add(at(cone(3.1,3.2,.5,.0),0,-3.0,.05),Mat('R'))
    s.add(at(ell(2.5,2.3,1.9),0,1.0,0),w());
    for x in(-1,1):
        s.add(at(ell(.85,2.5,.5),x*1.4,5.0,-.3,rz=x*-10),w());s.add(at(ell(.42,1.8,.3),x*1.4,4.9,.1,rz=x*-10),Mat('P'));s.add(at(ell(.9,.75,.8),x*2.1,-1.4,2.0),w())
        s.add(at(ell(1.1,.85,.8),x*.85,.1,1.5),w((.1,.9)))
    return s
@hand('P1365')
def _(c):
    c.pair(1.2,1.6,2.0,EYE).mid(.55,2.6,'PPP|.P.').mid(-.5,2.5,'EEE|WEW|WEW'.replace('W','W'))
    for x,y,t in((-4.4,4.4,1),(4.3,2.7,1),(4.6,5.6,0),(-4.3,1.2,0)): c.st(x,y,0,'..Y..|..Y..|YYYYY|..Y..|..Y..' if t else '.Y.|YYY|.Y.')
    c.cut()

@pic('P1366',36,40)
def _():
    s=S(6)
    legs(s,1.3,-5.2,0,Mat('B'),Mat('D'),.95,1.0)
    s.add(at(ell(2.6,2.6,1.8),0,-2.6,0),Mat('B'));s.add(at(box(1.9,2.0,.6,.4),0,-3.0,1.5),Mat('A'))
    for x in(-1,1): s.add(cap((x*2.2,-1.3,.2),(x*(3.4),-2.7,1.6),.85),Mat('B'));s.add(melt(.2,at(ball(1.0),x*3.5,-3.2,2.0),at(cyl(1.0,.5,.2),x*3.4,-2.4,1.8)),Mat('O'))
    s.add(at(ell(3.0,2.8,2.2),0,2.7,-.2),Mat('B'));s.add(melt(.5,at(box(2.6,2.6,1.7,1.1),0,2.0,.9),at(ell(2.0,1.2,1.6),0,-.2,.9)),Mat('DX',share=(.2,.8)))
    s.add(cap((3.5,-3.2,2.6),(5.0,-4.4,2.8),.45),Mat('D'))
    return s
@hand('P1366')
def _(c):
    c.mid(2.6,2.7,'EEEEEEEEEEE|EGGGGGGGGGE|EGWWGGGGGGE|EGWGGGGGGGE|EGGGGGGGGGE|EEEEEEEEEEE').mid(.2,2.6,'E.E.E|E.E.E')
    c.st(5.5,-5.0,3.0,'....Y....|.Y..Y..Y.|..YYYYY..|..YWWWY..|YYYWWWYYY|..YWWWY..|..YYYYY..|.Y..Y..Y.|....Y....').mid(-2.9,2.2,'E.....E|.EEEEE.').cut()

@pic('P1367',39,39)
def _():
    s=S(5)
    for i in range(7):
        a=math.radians(-84+28*i);m='R' if i%2==0 else 'O';s.add(at(ell(1.35,3.5,.4),3.7*math.sin(a),-.4+3.7*math.cos(a),-1.4-.08*(i%2),rz=-math.degrees(a)),Mat(m));s.add(at(ell(.85,.95,.4),5.6*math.sin(a),-.4+5.6*math.cos(a),-1.0,rz=-math.degrees(a)),Mat('Y'))
    s.add(at(ell(2.2,2.7,1.7),0,-3.2,.2),Mat('OY',share=(.3,.7)));s.add(at(ell(1.9,1.8,1.6),0,.6,.5),Mat('OY',share=(.2,.8)))
    for x in(-1,1): s.add(at(ell(1.2,2.3,.7),x*2.6,-3.0,.5,rz=x*18),Mat('FR',share=(.3,.7)));s.add(at(ell(1.0,.4,1.0),x*1.0,-6.1,.8),Mat('A'))
    for x in(-.9,0,.9): s.add(at(ell(.42,1.0,.3),x,2.8-abs(x)*.3,.4,rz=-x*22),Mat('R'))
    s.add(at(cone(.6,.05,.55),0,.2,2.3,rx=60),Mat('A'))
    return s
@hand('P1367')
def _(c):
    c.pair(.95,.9,2.1,'JJJ|JWJ|JJJ|JJJ').mid(-.05,2.8,'AAA|.A.')
    for i in range(7):
        a=math.radians(-84+28*i);c.st(5.6*math.sin(a),-.4+5.6*math.cos(a),-.6,'.B.|BBB|.B.')
    c.mid(-2.6,2.0,'O.O.O|.O.O.|O.O.O|.O.O.').cut()

@pic('P1368',34,40)
def _():
    s=S(6);g=lambda sh=(.3,.7):Mat('X')
    for x in(-1,1):
        s.add(at(ell(3.0,1.5,.35),x*3.6,3.4,-1.2,rz=x*26),Mat('S'))
        s.add(tube([(x*1.6,1.0,0),(x*3.6,.4,.6),(x*3.4,-2.4,1.2),(x*2.1,-3.4,1.6)],.36),Mat('E'))
    s.add(at(ell(1.7,2.0,1.4),0,1.0,-1.0),g());s.add(at(ell(2.7,2.4,2.0),0,3.6,.4),g((.2,.8)))
    for x in(-1,1): s.add(tube([(x*.9,5.4,.2),(x*1.5,6.6,.2),(x*2.4,6.9,.2)],.3),Mat('E'))
    s.add(cap((0,2.2,2.2),(0,-3.4,2.0),.5),Mat('W',pattern=lambda P:np.where(np.floor(P[:,1]/.55)%2==0,0,-1),subs=[Mat('R')]))
    s.add(at(cone(1.9,2.5,2.2,.2),0,-4.6,1.0),Mat('O'));s.add(at(torus(2.4,.3,'y'),0,-2.4,1.0),Mat('W',line='X'));s.add(at(cyl(1.4,.42,.15,'z'),2.7,-2.2,1.6),Mat('Y'))
    return s
@hand('P1368')
def _(c):
    c.pair(1.35,3.9,2.4,'.WWWW.|WWWWWW|WWJJWW|WWJJWW|WWJJWW|.WWWW.').pair(1.35,5.1,2.1,'EEEE') if 0 else c.pair(1.45,3.8,2.4,'.WWWWW.|WWWWWWW|WWJJJWW|WWJJJWW|WWJJJWW|.WWWWW.')
    c.pair(2.2,2.5,2.0,'RR').st(-1.3,-4.4,3.2,'W|W|W|W').cut()

@pic('P1369',40,34)
def _():
    s=S(4)
    for x in(-1,1):
        s.add(at(cyl(2.7,.4,.1,'z'),x*3.5,1.5,0),Mat('J'))
        s.add(at(ell(2.6,.95,.7),x*3.4,5.3,.4,rz=x*8),Mat('A'))
        s.add(melt(.5,at(ell(2.2,1.3,.9),x*1.7,-3.3,.9,rz=x*-10),at(ell(1.8,.85,.8),x*4.0,-3.7,.7,rz=x*24),at(ball(.6),x*5.5,-2.7,.6)),Mat('A'))
    s.add(cap((-1.2,2.2,.2),(1.2,2.2,.2),.45),Mat('J'))
    s.add(melt(.6,at(ell(1.0,2.3,1.1),0,.8,.8),at(ell(1.95,1.5,1.5),0,-1.0,1.3),*[at(ball(.9),x*1.7,-1.2,.9) for x in(-1,1)]),Mat('AZ',share=(.12,.88)))
    return s
@hand('P1369')
def _(c):
    for x in(-3.5,3.5): c.disc(x,1.5,.4,(6.0,'S'));c.disc(x,1.1,.4,(3.0,'J'))
    for x in(-3.5,3.5): c.st(x-.5,1.5,.4,'WW|WW').st(x+1.0,3.0,.4,'WWW|.WW')
    c.pair(.85,-1.9,2.2,'EE').st(-.8,-.3,2.7,'WW|W.').mid(-.9,2.8,'.....PP|.....PP')
    for q,y in enumerate((-2.9,-3.6)): c.pair(1.7,y,1.8,'EEE...|...EEE',flip=True).pair(3.9,y-.1,1.5,'EEE|...' ,flip=True)
    c.pair(3.4,5.4,1.1,'EE..EE|..EE..',flip=True).cut()

@pic('P1370',32,40)
def _():
    s=S(6)
    s.add(turned([(4.1,-6.6),(4.2,-5.8),(3.4,-3.6),(2.0,-1.6),(1.6,-.8)],.2),Mat('W'));s.add(at(ell(2.0,1.5,1.4),0,-.2,0),Mat('R'))
    for x in(-1,1): s.add(tube([(x*1.7,.3,0),(x*3.6,-.5,.5),(x*2.4,-1.9,1.3)],.75),Mat('R'));s.add(at(ball(.6),x*2.2,-2.0,1.6),Mat('W'))
    s.add(at(ell(2.1,2.0,1.7),0,2.8,.2),Mat('W'));s.add(both(at(ell(2.35,2.2,1.9),0,3.0,.05),at(box(9,2,9),0,5.7,0)),Mat('E'));s.add(at(both(cyl(3.2,.5,.2,'z'),at(box(9,2,9),0,2.4,0)),0,3.4,.3),Mat('Y'))
    return s
@hand('P1370')
def _(c):
    c.pair(.95,2.7,1.9,'JJ|JJ|JJ').pair(1.5,1.9,1.8,'RR|RR').mid(1.6,2.0,'R.R|.R.').pair(.95,3.55,1.9,'EEE')
    F=lambda k:f'.{k}{k}{k}.|{k}{k}{k}{k}{k}|{k}{k}Y{k}{k}|{k}{k}{k}{k}{k}|.{k}{k}{k}.'
    c.mid(-3.3,3.4,F('R')).pair(1.95,-3.5,2.8,F('G'),flip=True).mid(-5.05,3.9,F('B')).pair(1.75,-5.05,3.4,F('O'),flip=True).pair(3.45,-5.2,2.0,'.R|RR|RY|RR|.R',flip=True)
    y=round(c.p(0,-6.35,3.9)[1])
    for x in range(len(c.g[0])):
        if c.g[y][x]=='W': c.g[y][x]='B' if (abs(x-c.col(0,0,0))//2)%2 else 'R'
    for i in range(5): c.pair(i*.62,5.25-.05*i*i,.9,'R|R' if i%2==0 else 'B|B')
    c.mid(-.3,1.5,'Y|.|Y').cut()

@pic('P1371',34,40)
def _():
    s=S(8);g=lambda sh=(.3,.7):Mat('MG',share=sh)
    s.add(turned([(1.6,-6.8),(3.2,-6.2),(4.1,-4.6),(3.6,-3.2),(2.4,-2.4),(2.7,-1.9)],.25),Mat('AO',share=(.3,.7)));s.add(at(torus(2.4,.5,'y'),0,-1.9,0),Mat('AO',share=(.35,.65)))
    s.add(tube([(0,-2.0,0),(.5,-.6,0),(.2,1.2,0)],1.15),g());s.add(melt(.6,at(ell(4.0,2.7,.9),0,2.7,-.2),at(ell(2.2,2.6,.9),0,.6,-.2)),g((.25,.75)));s.add(at(ell(1.45,3.3,.7),0,1.2,.6),Mat('Y'))
    s.add(at(ell(2.2,1.75,1.7),0,5.2,.8),g((.15,.85)))
    return s
@hand('P1371')
def _(c):
    c.pair(1.15,5.5,2.2,'JJJJ|JWWJ|JWWJ|JJJJ').mid(4.2,2.5,'E.....E|.EEEEE.|...R...|...R...|..R.R..')
    for y in(2.2,1.4,.6,-.2,-1.0): c.mid(y,1.4,'AAAAAAA' if y>0 else 'AAAAA')
    c.pair(2.75,2.7,.6,'.JJJ.|JYYYJ|JYJYJ|JYYYJ|.JJJ.')
    y=round(c.p(0,-4.4,3.9)[1])
    for x in range(len(c.g[0])):
        for d,t in enumerate(('Y','R','R','Y')):
            if c.g[y-1+d][x] in 'AO' and (d in(0,3) or (abs(x-c.col(0,0,0))%4)<2): c.g[y-1+d][x]=t
    c.cut()

@pic('P1372',34,40)
def _():
    s=S(12);y=-6.4
    def slab(m,h,w,dz=0,x=0,r=.3,**k):
        nonlocal y;s.add(at(box(w,h/2,2.9+dz,min(r,h/2)),x,y+h/2,0),Mat(m,**k));y+=h
    br=lambda h=1.35,x=0:slab('AZ',h,4.5,0,x,.6,share=(.3,.7))
    br();slab('G',.8,4.9,.3,.1,.35);slab('R',1.0,4.3,.1,-.1,.4);slab('Y',.7,4.7,.2,.15,.1);br(2.9);slab('G',.8,4.9,.3,0,.35);slab('P',.85,4.5,.2,-.2,.35);slab('Y',.7,4.7,.2,-.1,.1);br(1.35,-.05)
    s.add(cap((0,y-.2,0),(0,y+3.3,0),.24),Mat('A',small=True));s.add(at(ell(1.5,1.15,1.05),0,y+1.3,0),Mat('G'));s.add(at(ball(.6),0,y+3.4,0),Mat('R'))
    return s
@hand('P1372')
def _(c): c.pair(1.7,-1.0,3.2,EYE).mid(-1.45,3.2,'E...E|EEEEE|.EEE.').pair(3.0,-1.7,3.1,'PP|PP').cut()

@pic('P1373',40,40)
def _():
    s=S(8);z=lambda:Mat('ZW',share=(.2,.8))
    s.add(melt(.5,at(cyl(4.8,1.1,.3),0,-4.3,0),*[at(ell(1.3,.8,1.3),x,-5.3,z0) for x,z0 in((-4.6,.8),(4.6,.8),(0,2.6))]),Mat('EA',share=(.2,.8)));s.add(at(cyl(4.5,.3,.1),0,-3.0,0),Mat('Z'));s.add(at(ell(6.2,.7,3.2),0,-6.0,.2),Mat('G'))
    for x,y,k,h,zz in((0,3.2,2.9,5.6,-.8),(-3.9,.6,2.2,3.0,.6),(3.9,.6,2.2,3.0,.6)):
        s.add(cap((x,y-h,zz),(x,y,zz),1.45 if x==0 else 1.2),z());s.add(both(at(ell(k,k*.95,k*.9),x,y,zz+.1),at(box(9,4,9),x,y+3.9,0)),Mat('AO',share=(.3,.7)));s.add(at(ell(k*.55,k*.32,k*.5),x-.05*k,y+.62*k,zz+.35*k),Mat('Y',noline=True))
    return s
@hand('P1373')
def _(c):
    c.pair(.75,1.6,.8,'JJ|JW|JJ|JJ').mid(.3,.9,'EEEEE|ERRRE|.EEE.')
    for x in(-3.9,3.9): c.pair(.6,-.5,1.8,'JJ|JJ',cx=x);c.mid(-1.5,1.8,'E.E|.E.',cx=x)
    c.cut()

if __name__=='__main__': main()
