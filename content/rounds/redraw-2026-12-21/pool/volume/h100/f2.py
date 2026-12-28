from kit import *
S=lambda p=10,y=0:Scene(yaw=y,pitch=p)

@pic('P1225',38,39)
def _():
    s=S(6);o=lambda sh=(.25,.75):Mat('AO',share=sh)
    s.add(tube([(1.5,-3.6,-1.5),(4.2,-3.6,-1.8),(5.0,-.6,-1.8),(4.6,2.2,-1.8),(5.2,4.6,-1.8)],1.5,1.6),Mat('OY',share=(.4,.6)))
    s.add(at(ell(2.7,2.7,2.0),0,-2.6,0),o());s.add(at(ell(2.7,2.2,1.8),0,1.6,.4),o((.15,.85)));s.add(at(ell(1.6,1.0,.9),0,.7,1.7),Mat('C'))
    for x in(-1,1):
        s.add(at(ell(.75,1.3,.5),x*1.8,3.9,0,rz=-x*14),o());s.add(at(ell(1.3,.6,1.2),x*1.5,-4.9,1.2),o());s.add(tube([(x*2.3,-1.0,.4),(x*2.9,-2.2,1.2),(x*1.7,-2.7,2.0)],.62),o())
    s.add(at(ell(1.75,1.7,1.1),0,-2.7,2.0),Mat('Z'));s.add(at(ell(2.0,.95,1.35),0,-1.3,2.0),Mat('A'));s.add(at(cyl(.3,.35,.1),0,-.2,2.0),Mat('E'))
    return s
@hand('P1225')
def _(c): c.pair(1.4,1.9,2.0,BIG).mid(1.15,2.6,'JJJ|.J.').mid(.35,2.6,'E.E|.E.').pair(2.2,.8,1.8,'PP|PP').pair(1.8,3.8,.6,'P|P|P').cut()

@pic('P1237',38,39)
def _():
    s=S(4)
    s.add(at(plate([(-4.6,2.6),(4.6,2.6),(.55,-5.6),(-.55,-5.6)],.5,.2),0,0,0),Mat('OY',share=(.12,.88)));s.add(cap((-4.5,3.2,.3),(4.5,3.2,.3),1.15),Mat('AO',share=(.35,.65)))
    for x,y in((-2.3,.7),(1.7,1.1),(-.2,-2.2)): s.add(at(cyl(1.25,.25,.15,'z'),x,y,.6),Mat('R'))
    return s
@hand('P1237')
def _(c):
    for x,y in((-2.3,.7),(1.7,1.1),(-.2,-2.2)): c.st(x-.35,y+.35,.9,'PP|PP')
    lf='.MM|MMM|MM.';c.st(-.3,.9,.6,lf).st(1.5,-1.3,.6,lf).st(3.3,1.6,.6,'MM|.M').cut()

@pic('P1245',30,40)
def _():
    s=S(6)
    s.add(at(box(2.5,3.6,2.2,.1),0,-2.6,0),Mat('C'));s.add(at(box(2.9,1.75,2.4,.1),0,2.0,0),Mat('Z'));s.add(at(box(3.3,.35,2.6,.1),0,.1,0),Mat('X'));s.add(at(box(3.4,.4,2.7,.1),0,-6.4,0),Mat('X'));s.add(at(box(3.3,.35,2.6,.1),0,3.8,0),Mat('X'))
    s.add(at(plate([(-3.3,0),(3.3,0),(0,3.6)],2.2,.1),0,4.0,0),Mat('NB',share=(.25,.75)));s.add(at(ball(.5),0,7.8,0),Mat('Y'))
    return s
@hand('P1245')
def _(c):
    k=c.l['k'];c.disc(0,1.95,2.5,(1.6*k,'E'),(1.6*k-1,'W')).mid(2.25,2.6,'.J...|.J...|.J...|.JJJJ')
    for y in(-1.4,-3.2): c.rect(0,y,2.3,5,4,'Y','E')
    c.mid(-5.3,2.3,'..EEEEE..|.EAAAAAE.|EAAAAAAAE|EAAAAAAAE|EAAAAAYAE|EAAAAAAAE|EAAAAAAAE').cut()

@pic('P1246',38,34)
def _():
    s=S(6);s.add(at(box(5.6,3.9,1.6,.5),0,.6,0),Mat('R'));s.add(at(box(5.2,.45,1.5,.3),0,4.6,0),Mat('W'))
    for x in(-3.2,3.2): s.add(at(cyl(.9,.5,.1,'z'),x,-3.1,1.4),Mat('J',line='J'))
    return s
@hand('P1246')
def _(c):
    k=c.l['k'];n=c.col(0,0,1.7);y=lambda v:round(c.p(0,v,1.7)[1])
    for x0 in(-16,-10,-4,2,8): c.dab(n+x0,y(3.3),['EEEEEEE','ESSSSSE','ESSSSSE','ESSSSSE','ESSSSSE','EEEEEEE'])
    for x0 in(-16,-10,-4,2): c.dab(n+x0,y(-.2),['EEEEEEE','ESSSSSE','ESSSSSE','ESSSSSE','ESSSSSE','EEEEEEE'])
    c.dab(n+9,y(-.2),['EEEEEEE','ESSESSE','ESSESSE','ESSESSE','ESSESSE','ESSESSE','ESSESSE','EEEEEEE']).dab(n-17,y(.95),['Y'*35,'Y'*35])
    for x0 in(-15,-9,-3,3,9): c.dab(n+x0,y(3.3)+1,['WW','W']).dab(n-15,y(-2.4),['YY','YY']).dab(n-16,y(3.95),['P'*33,'P'*33]).dab(n-17,y(-1.75),['P'*20])
    for x in(-3.2,3.2): c.disc(x,-3.2,2.0,(1.45*k,'E'),(1.2*k,'J'),(.6*k,'X'),(1,'W'))
    c.cut()

@pic('P1252',40,38)
def _():
    s=S(4)
    pts=[(5.6*(1 if i%2==0 else .52)*math.sin(i*math.pi/5),5.6*(1 if i%2==0 else .52)*math.cos(i*math.pi/5)) for i in range(10)]
    s.add(melt(1.2,*[cap((0,0,0),(5.0*math.sin(i*2*math.pi/5),5.0*math.cos(i*2*math.pi/5),0),2.3,.95) for i in range(5)]),Mat('OY',share=(.35,.65)))
    return s
@hand('P1252')
def _(c):
    c.mid(.75,2.3,'EEEEEEE...EEEEEEE|ENNNNNEEEENNNNNEE'[:17]+'|ENWNNNEEENWNNNE|ENNNNNE.ENNNNNE|.ENNNE...ENNNE.|..EEE.....EEE..')
    c.g=c.g;c.mid(-1.0,2.3,'E.....E|.EEEEE.|..RRR..').pair(1.9,-.5,2.0,'PP|PP')
    for i,r in((0,4.6),(0,3.3)): c.mid(r,1.4,'.R.|RRR|.R.')
    c.pair(4.2,1.3,1.2,'.R.|RRR|.R.').pair(2.4,-3.4,1.2,'.R.|RRR|.R.').cut()

@pic('P1255',38,40)
def _():
    s=S(6);b=lambda sh=(1.,):Mat('A')
    s.add(tube([(2.0,-4.0,-1.4),(4.3,-4.2,-1.4),(5.0,-2.2,-1.4),(4.0,-.8,-1.4)],.45),b())
    s.add(at(ell(2.5,2.6,1.9),0,-2.6,0),b());s.add(at(ell(1.6,1.9,.9),0,-2.7,1.3),Mat('C'));s.add(at(ell(3.0,2.5,1.9),0,2.2,.3),b())
    for x in(-1,1): s.add(at(ell(1.1,1.2,.5),x*3.2,2.2,0),Mat('Z'));s.add(at(ell(1.25,1.2,.7),x*1.05,2.6,1.6),Mat('C'));s.add(at(ell(1.3,.6,1.2),x*1.5,-5.0,1.0),b());s.add(tube([(x*2.0,-1.2,.3),(x*2.9,-2.2,.9),(x*1.6,-2.5,1.9)],.6),b())
    s.add(at(ell(1.9,1.1,.9),0,.9,1.8),Mat('C'));s.add(tube([(-2.5,-1.0,2.4),(-1.4,-2.6,2.6),(.9,-2.9,2.6),(2.6,-1.6,2.4)],.72,.5),Mat('Y'))
    return s
@hand('P1255')
def _(c): c.pair(1.1,2.5,2.4,BIG).mid(1.25,2.8,'J.J').mid(.55,2.8,'E...E|.EEE.').pair(1.9,1.0,2.2,'PP|PP').pair(3.4,2.2,.6,'PP|PP|PP').mid(4.4,.8,'..A..|AAAAA').cut()

@pic('P1257',38,37)
def _():
    s=S(6)
    s.add(at(box(4.2,1.0,1.4,.3),0,-1.4,0),Mat('W'));s.add(at(box(4.4,.35,1.5,.1),0,-.3,0),Mat('Y'))
    s.add(at(box(1.9,1.0,1.1,.3),2.0,1.1,0),Mat('R'));s.add(cap((-2.4,0,0),(-2.4,3.0,0),.36),Mat('X'));s.add(at(box(1.35,.95,.8,.3),-2.4,3.8,0),Mat('W'))
    s.add(at(plate([(-2.9,-.25),(2.9,-.25),(2.9,.25),(-2.9,.25)],1.2,.1),2.2,3.2,0,rz=14),Mat('B'));s.add(cap((2.2,2.0,0),(2.2,3.1,0),.3),Mat('X'))
    for x in(-3.3,0,3.3): s.add(at(cyl(1.0,.5,.1,'z'),x,-3.1,1.2),Mat('D',line='D'))
    s.add(at(ell(6.0,.6,2.0),0,-4.9,.2),Mat('H',line='V'))
    return s
@hand('P1257')
def _(c):
    k=c.l['k']
    for x in(-3.3,0,3.3): c.disc(x,-3.2,1.8,(1.35*k,'D'),(.6*k,'X'),(1,'W'))
    c.disc(-2.9,3.8,.9,(2.3,'E'),(1.6,'B')).rect(-1.7,3.8,.9,2,2,'R').rect(2.0,1.1,1.2,5,3,'B','E').st(1.7,1.4,1.3,'WW').rect(-1.6,-1.2,1.5,7,2,'R').rect(1.6,-1.2,1.5,7,2,'R').pair(4.6,-4.9,2.0,'VVV').mid(-5.0,2.2,'VVVV.').cut()

@pic('P1275',36,40)
def _():
    s=S(4);v=lambda sh=(.3,.7):Mat('VH',share=sh)
    for x,m in((-1,'K'),(1,'K')): s.add(tube([(x*1.0,-.6,.3),(x*1.5,-2.0,.5),(x*.7,-3.6,.4),(x*1.2,-5.4,.4)],.62,.4),Mat('P'));s.add(tube([(x*3.0,-.6,0),(x*3.6,-2.0,.1),(x*2.7,-3.4,.1),(x*3.4,-5.0,.1)],.6,.35),v())
    s.add(both(at(ell(4.3,4.2,3.6),0,0,0),at(box(6,3,6),0,2.6,0)),v());s.add(cap((-4.1,-.3,.6),(4.1,-.3,.6),.75),Mat('K'))
    return s
@hand('P1275')
def _(c):
    c.pair(1.5,1.8,3.4,BIG).mid(.95,3.4,'E...E|.EEE.').pair(2.6,.95,2.9,'PP|PP').mid(3.9,1.0,'RRR.....RRR|RRRRR.RRRRR|RRRRRRRRRRR|RRRRR.RRRRR|RRR.....RRR').st(-2.6,3.0,2.0,'WW|W.').cut()

@pic('P1286',38,40)
def _():
    s=S(4);b=lambda sh=(.3,.7):Mat('NB',share=sh)
    s.add(cap((0,2.6,0),(0,-4.8,0),.72),b());s.add(at(torus(1.05,.5),0,4.2,0),b());s.add(at(box(3.0,.6,.6,.3),0,1.6,0),b())
    s.add(tube([(-4.4,-1.4,0),(-4.0,-3.4,0),(-2.2,-5.0,0),(0,-5.5,0),(2.2,-5.0,0),(4.0,-3.4,0),(4.4,-1.4,0)],.8,n=40),b())
    for x in(-1,1): s.add(at(plate([(-1.5,-.8),(1.5,-.8),(0,1.5)],.5,.1),x*4.4,-.7,.1,rz=x*8),b())
    s.add(at(torus(2.0,.42),0,-1.5,.9,rx=0),Mat('Z'))
    return s
@hand('P1286')
def _(c):
    c.pair(3.1,1.6,.7,'YY|YY|YY').mid(-5.5,.9,'..O..|.OOO.|OOOOO|.OOO.|.O.O.')
    k=c.l['k']
    for i in range(12):
        a=i*math.pi/6;c.st(2.0*math.sin(a),-1.5+2.0*math.cos(a),1.3,'A')
    c.cut()

@pic('P1287',40,34)
def _():
    s=S(8);s.add(at(box(4.4,.32,.5,.2),0,2.4,0),Mat('X'));s.add(at(ell(2.1,1.15,1.5),0,2.3,0),Mat('W'));s.add(at(ball(.75),0,2.1,1.4),Mat('J'))
    for x in(-1,1): s.add(cap((x*4.3,2.4,0),(x*4.3,3.6,0),.42),Mat('D'));s.add(at(ell(2.35,.35,.9),x*4.3,4.0,0),Mat('BS',share=(.3,.7),line='N'));s.add(cap((x*1.2,1.3,.3),(x*1.7,.0,.6),.25),Mat('X'))
    s.add(at(box(2.5,2.1,1.6,.2),0,-2.0,.3),Mat('AZ',share=(.12,.88)))
    return s
@hand('P1287')
def _(c):
    n=c.col(0,-2,1.9);t=round(c.p(0,.1,1.9)[1]);b=round(c.p(0,-4.1,1.9)[1]);c.dab(n-1,t,['RRR']*(b-t)).dab(n-7,round(c.p(0,-1.2,1.9)[1]),['R'*15]*2)
    c.mid(.35,1.9,'.RR...RR.|RRRR.RRRR|.RRRRRRR.|...RRR...').st(-.2,2.35,2.2,'W').rect(1.7,-3.2,1.9,3,3,'W').cut()

@pic('P1289',38,40)
def _():
    s=S(6)
    s.add(at(box(1.9,1.8,1.2,.5),0,-2.3,0),Mat('W'));s.add(at(box(1.9,.35,1.3,.1),0,-3.7,0),Mat('J'))
    for x in(-1,1): s.add(at(box(.85,.7,.8,.2),x*1.0,-4.6,0),Mat('N'));s.add(at(ell(1.15,.6,1.2),x*1.15,-5.5,.3),Mat('J'));s.add(tube([(x*1.8,-1.2,0),(x*3.1,-1.9,.5),(x*3.3,-2.9,.8)],.66),Mat('W'));s.add(at(ball(.68),x*3.3,-3.3,.9),Mat('Z'))
    s.add(at(ell(2.7,2.35,1.9),0,1.3,.3),Mat('Z'));s.add(at(ell(2.2,1.35,1.0),0,-.2,1.4),Mat('O'))
    s.add(at(plate([(-4.4,-.4),(4.4,-.4),(3.4,1.0),(1.6,1.5),(1.2,2.6),(-1.2,2.6),(-1.6,1.5),(-3.4,1.0)],1.2,.3),0,3.2,.8),Mat('J'))
    return s
@hand('P1289')
def _(c):
    c.mid(4.6,2.1,'..WWW..|.WWWWW.|.WJWJW.|..WWW..|..WJW..').pair(1.25,1.65,2.2,EYE).mid(.85,2.6,'PPP|PPP').mid(-.2,2.5,'EEEEE')
    for y in(-1.5,-2.5): c.mid(y,1.4,'RRRRRRRRRRR|RRRRRRRRRRR')
    c.mid(-3.7,1.5,'YYYYY|YJJJY|YYYYY').st(-1.25,1.65,2.3,'JJJJ.|JJJJJ|JJJJJ|JJJJJ|.JJJ.').cut()

@pic('P1290',38,36)
def _():
    s=S(8);s.add(at(box(4.6,1.0,2.0,.2),0,-3.6,0),Mat('MT',share=(.2,.8)));s.add(at(plate([(-4.0,-2.2),(4.0,-2.2),(3.2,1.7),(-3.2,1.7)],1.8,.2),0,-.5,0),Mat('MT',share=(.2,.8)))
    s.add(at(box(3.0,1.1,1.2,.3),0,2.7,-.2),Mat('MT',share=(.2,.8)));s.add(at(plate([(-1.0,-1.4),(1.0,-1.4),(1.0,1.4),(-1.0,1.4)],.2,.05),0,4.7,-.6),Mat('C'))
    return s
@hand('P1290')
def _(c):
    c.rect(0,2.7,1.1,15,4,'W','E').pair(1.35,2.7,1.1,'RR|RR').mid(2.7,1.1,'YYY|YYY')
    n=c.col(0,0,2)
    for j,v in enumerate((.65,-.45,-1.55)):
        for i,x0 in enumerate((-10,-5,-1,4,8)): c.dab(n+(-9,-5,-1,3,7)[i],round(c.p(0,v,1.9)[1]),[('Y' if i==4 else 'WBR'[j])*3]*2)
    c.rect(0,-3.6,2.1,9,2,'Y','E').mid(5.2,-.3,'EEEEE|.....|EEEEE').cut()

@pic('P1294',36,39)
def _():
    s=S(4);f=lambda sh=(.3,.7):Mat('RP',share=(.72,.28))
    s.add(tube([(-2.9,.6,0),(-2.9,-1.6,0),(-2.0,-3.9,0),(0,-4.8,0),(2.0,-3.9,0),(2.9,-1.6,0),(2.9,.6,0)],1.35,n=44),f())
    for x in(-1,1): s.add(at(box(1.38,1.15,1.35,.1),x*2.9,2.0,0),Mat('XW',share=(.25,.75)))
    for x,y in((-3.7,4.4),(-1.7,4.4),(1.7,4.4),(3.7,4.4)): pass
    for x in(-2.9,2.9): s.add(at(cyl(1.35,.4,.1,'z'),x,4.6,0),Mat('OY',share=(.3,.7)))
    return s
@hand('P1294')
def _(c):
    k=c.l['k']
    for x in(-2.9,2.9): c.disc(x,4.6,.5,(2.2,'E'),(1.2,'?'))
    c.swap('?','_') if 0 else None
    for x in(-2.9,2.9):
        a,b=c.col(x,4.6,.5),math.floor(c.p(x,4.6,.5)[1])
        for j in(-1,0,1):
            for i in(-1,0,1):
                if c.g[b+j][a+i]=='?': c.g[b+j][a+i]='X'
    b='..Y|.YY|YY.|.YY|.Y.|Y..';c.st(-3.4,-1.2,1.3,'P|P|P|P').cut()

@pic('P1296',38,39)
def _():
    s=S(8)
    s.add(at(ell(5.6,.95,3.0),0,-4.9,0),Mat('NB',share=(.3,.7),line='N'));s.add(at(cone(3.3,3.0,.85,.3),0,-3.4,0),Mat('R'));s.add(at(cyl(3.1,.28,.1),0,-3.0,0),Mat('W'))
    for x in(-1,1): s.add(cap((x*2.7,-2.4,1.0),(x*2.0,3.6,.4),.42),Mat('X'))
    s.add(at(box(2.7,.3,1.0,.1),0,-.3,.3),Mat('X'));s.add(at(cyl(2.4,.4,.15),0,3.7,.2),Mat('X'));pass
    s.add(at(cyl(.95,.75,.2),0,4.8,.2),Mat('R'));s.add(at(cyl(1.1,.25,.1),0,5.7,.2),Mat('X'))
    return s
@hand('P1296')
def _(c): c.mid(1.75,.6,'.....E.....|...EEEEE...|..EYYYYYE..|..EWYYYYE..|..EWYYYYE..|..EYYYYYE..|.EYYYYYYYE.|EYYYYYYYYYE|EEEEEEEEEEE|....ERE....').pair(4.2,-4.8,2.0,'SSSS|.SS.').mid(-5.4,2.6,'SSS.SSS|.SSSSS.').cut()

@pic('P1299',39,38)
def _():
    s=S(6);s.add(at(cyl(3.0,1.7,.2),0,-4.0,0),Mat('EA',share=(.2,.8)));s.add(at(box(2.6,.55,1.3,.2),0,-1.9,0),Mat('DX',share=(.35,.65)));s.add(at(box(1.35,.7,.9,.1),0,-1.0,0),Mat('DX',share=(.35,.65)))
    s.add(join(at(box(3.4,1.0,1.2,.2),.8,.5,0),at(plate([(0,1.0),(0,-.6),(-3.2,.5),(-3.2,.9)],.8,.2),-2.4,.5,0)),Mat('DX',share=(.35,.65)))
    s.add(at(box(1.9,1.15,1.1,.3),0,2.9,.2),Mat('OY',share=(.3,.7)));s.add(cap((0,3.9,.2),(0,7.4,.2),.5),Mat('A'))
    return s
@hand('P1299')
def _(c): c.pair(3.0,4.2,.5,'..YY|.YY.|YY..',flip=True).mid(-4.2,3.0,'.RRRRR.|RRRRRRR|RRE.ERR|RRE.ERR|RRE.ERR|RRR.RRR').st(-1.6,1.0,1.2,'WWWW').cut()

@pic('P1302',34,40)
def _():
    s=S(8);g=lambda sh=(.3,.7):Mat('DX',share=sh)
    s.add(at(ell(3.0,2.6,2.4),0,-1.6,0),g());s.add(cap((0,0,.2),(0,2.8,.3),1.05),Mat('Z'));s.add(at(ell(2.4,2.0,1.8),0,3.4,.4),g())
    for x in(-1,0,1): s.add(cap((x*.5,5.0,.2),(x*1.2,6.6-abs(x)*.5,.2),.35),Mat('D'))
    s.add(at(ell(1.35,.55,1.2),0,2.5,2.0),Mat('OY',share=(.35,.65)))
    s.add(cut(at(ell(4.0,4.3,3.4),0,-2.2,0),at(box(9,4,9),0,2.6,0)),Mat('ZC',share=(.25,.75)))
    for x in(-1,1): s.add(at(ell(1.1,1.7,.6),x*3.5,-.6,1.2,rz=x*30),g())
    return s
@hand('P1302')
def _(c):
    c.pair(1.15,3.7,2.2,'.WWWW.|WWJJWW|WJWJWW|WJJJWW|WWJJWW|.WWWW.')
    n=c.col(0,0,3);y=round(c.p(0,-1.2,3.2)[1])
    c.dab(n-13,y-1,['...EE.....EEE.....EE.......','..ECCE...ECCCE...ECCE......']) if 0 else None
    c.pair(2.0,-3.2,3.0,'AA|AA').mid(-4.4,3.0,'AAA').pair(.9,-2.4,3.2,'A').cut()

@pic('P1304',37,40)
def _():
    s=S(8);s.add(at(box(4.7,.4,2.4,.2),0,-5.0,0),Mat('A'));s.add(at(turned([(2.9,-4.4),(3.1,-3.6),(3.0,-1.6),(1.9,-.6),(1.7,-.2)],.2),0,0,0),Mat('NB',share=(.3,.7)));s.add(at(cyl(2.0,.45,.15),0,.2,0),Mat('OY',share=(.3,.7)))
    s.add(cap((0,.5,0),(1.6,3.0,0),.28),Mat('C'));s.add(at(plate([(-.4,-3.4),(.5,-3.2),(1.5,-.8),(1.5,1.6),(.4,3.8),(-.9,2.6),(-1.4,.4),(-1.2,-1.6)],.45,.3),2.6,4.6,0,rz=-28),Mat('RP',share=(.4,.6)))
    return s
@hand('P1304')
def _(c):
    c.rect(0,-2.7,3.0,11,6,'C','E').mid(-2.6,3.1,'.R.R.|RRRRR|.RRR.|..R..').st(-2.3,-1.6,2.6,'SS|S.')
    a=c.p(1.3,2.0,.6);b=c.p(4.0,7.4,.6)
    for i in range(24): t=i/23;c.dab(int(a[0]+(b[0]-a[0])*t),int(a[1]+(b[1]-a[1])*t),['C'])
    c.cut()

@pic('P1308',40,38)
def _():
    s=S(6);s.add(at(box(1.9,2.4,1.7,.3),0,-.4,0),Mat('OY',share=(.25,.75)));s.add(at(box(2.1,.35,1.9,.1),0,1.9,0),Mat('X'));s.add(at(box(2.1,.35,1.9,.1),0,-2.6,0),Mat('X'))
    for x in(-1,1): s.add(at(box(.9,.3,.3,.1),x*2.6,-.4,0),Mat('X'));s.add(at(box(2.2,2.0,.25,.1),x*5.2,-.4,0),Mat('B',line='N'));s.add(cap((x*.9,-2.9,0),(x*1.6,-4.8,0),.25),Mat('X'));s.add(at(ball(.55),x*1.7,-5.0,0),Mat('R'))
    s.add(at(cyl(.4,.6),0,2.6,0),Mat('X'));s.add(cut(at(ell(2.7,2.4,1.6),0,5.2,0),at(box(6,3,6),0,7.6,0)),Mat('W'));s.add(cap((0,4.4,.2),(0,6.0,.2),.24),Mat('X'));s.add(at(ball(.6),0,6.3,.2),Mat('R'))
    return s
@hand('P1308')
def _(c):
    for x in(-5.2,5.2):
        for d in(-1.1,0,1.1): c.st(x+d,-.4,.4,'|'.join('N'*11))
        c.st(x,-.4,.4,'N'*13)
    c.disc(0,-.3,1.8,(3.4,'E'),(2.5,'S'),(1,'W')).cut()

@pic('P1311',40,36)
def _():
    s=S(6);g=lambda sh=(.25,.75):Mat('GL',share=sh)
    s.add(melt(1.4,at(ell(3.8,3.6,2.8),0,-.6,0),at(ell(5.2,1.1,3.0),0,-3.6,0)),g((.3,.7)));s.add(at(box(2.1,.55,1.3,.2),0,3.2,.2),Mat('Y'))
    s.add(at(plate([(-2.1,0),(2.1,0),(2.6,2.4),(1.2,1.2),(0,2.9),(-1.2,1.2),(-2.6,2.4)],.8,.1),0,3.4,.2),Mat('Y'))
    return s
@hand('P1311')
def _(c): c.pair(1.7,.2,2.9,BIG).mid(-1.1,2.9,'E.....E|EEEEEEE|.ERRRE.|..EEE..').pair(2.7,-1.0,2.5,'PPP|PPP').mid(3.3,1.6,'.R.|RRR|.R.').pair(1.3,3.3,1.6,'BB|BB').st(-2.7,1.6,2.2,'WW|WW|W.').pair(3.4,-3.6,2.4,'GGG').cut()

@pic('P1312',36,38)
def _():
    s=S(6);s.add(at(box(4.4,3.3,.3,.2),0,2.6,-1.4),Mat('W'))
    s.add(at(ball(2.35),0,2.6,.9),Mat('AO',share=(.2,.8)));s.add(at(box(2.9,.36,1.0,.2),0,-.2,.8),Mat('R'))
    s.add(at(plate([(-2.6,0),(2.6,0),(1.7,-4.4),(-1.7,-4.4)],.8,.2),0,-.4,.6),Mat('XW',share=(.02,.98)))
    return s
@hand('P1312')
def _(c):
    k=c.l['k'];n=c.col(0,2.6,3.2);y=math.floor(c.p(0,2.6,3.2)[1]);R=2.35*k
    for j in range(-12,13):
        for i in range(-12,13):
            if i*i+j*j<(R-.6)**2 and(i==0 or j==0 or abs(math.hypot(abs(i)-R*1.05,j)-R*.62)<.55): c.dab(n+i,y+j,['E'])
    t=round(c.p(0,-1.0,1.2)[1]);w=round(2.5*k)
    for j in range(0,round(4.0*k)):
        for i in range(-w,w+1):
            if (i+j)%6==0 or (i-j)%6==0:
                if c.g[t+j][n+i] in 'WX': c.g[t+j][n+i]='X'
    for x,v in((-3.5,5.0),(3.5,5.0)): pass
    a=round(c.p(-3.6,5.2,-1.1)[0]);q=round(c.p(0,5.2,-1.1)[1]);b=2*n-a
    for x in range(a,b+1):
        for d in(0,1):
            if c.g[q+d][x]=='W': c.g[q+d][x]='B'
    for v in range(q,round(c.p(0,.4,-1.1)[1])):
        for x in(a,a+1,b-1,b):
            if c.g[v][x]=='W': c.g[v][x]='B'
    c.cut()

@pic('P1313',40,38)
def _():
    s=S(6);s.add(at(box(5.2,.6,1.6,.1),0,-4.2,0),Mat('A'))
    s.add(at(cyl(1.75,3.0,.4,'x'),-1.0,-1.2,0),Mat('RP',share=(.6,.4)));s.add(cap((-3.0,.4,0),(-3.0,3.6,0),.62),Mat('D'));s.add(at(cone(.8,1.2,.55,.1),-3.0,4.0,0),Mat('Y'))
    s.add(at(ell(.9,.8,.9),-.4,.9,0),Mat('Y'));s.add(at(box(.5,1.0,.8,.1),-3.0,-3.0,.4),Mat('D'));s.add(at(box(.5,1.0,.8,.1),.6,-3.0,.4),Mat('D'))
    s.add(at(cyl(2.7,.4,.1,'z'),3.1,-.9,1.2),Mat('D',line='J'))
    for x,y,r in((-3.1,5.9,.95),(-1.9,6.4,1.15),(-.4,6.5,.9)): s.add(at(ball(r),x,y,0),Mat('W'))
    return s
@hand('P1313')
def _(c):
    k=c.l['k'];c.disc(3.1,-.9,1.7,(2.75*k,'J'),(2.75*k-1.2,'D'),(1.75*k,'E'))
    a,b=c.col(3.1,-.9,1.7),math.floor(c.p(3.1,-.9,1.7)[1]);r=1.75*k-.4
    for j in range(-9,10):
        for i in range(-9,10):
            if i*i+j*j<r*r: c.g[b+j][a+i]='Y' if (abs(i)<1 or abs(j)<1 or i*i+j*j<5) else 'C'
    c.g[b][a]='R'
    for x in(-3.2,-.9): c.st(x,-1.2,1.8,'|'.join(['YY']*round(3.2*k))) if 0 else None
    c.rect(-1.0,-1.5,1.8,12,2,'Y').rect(-1.0,-.2,1.8,8,1,'W').cut()

@pic('P1316',36,40)
def _():
    s=S(6);s.add(at(turned([(2.6,-4.6),(2.5,-3.0),(1.9,-1.0),(1.5,.2)],.2),0,0,0),Mat('R'));s.add(at(cyl(2.35,.3,.1),0,-3.3,0),Mat('Y'))
    for x in(-1,1): s.add(at(ell(1.2,.6,1.3),x*1.3,-5.1,.6),Mat('E'));s.add(tube([(x*1.6,-.6,0),(x*3.0,-1.5,.5),(x*3.3,-2.4,.8)],.7),Mat('R'));s.add(at(ball(.65),x*3.4,-2.8,.9),Mat('Z'))
    s.add(melt(.5,at(ell(3.0,2.6,1.8),0,2.0,0),*[at(ball(.9),2.6*math.sin(a),2.6+2.3*math.cos(a),0) for a in np.linspace(-1.5,1.5,7)]),Mat('AO',share=(.2,.8)))
    s.add(at(ell(2.0,1.6,1.2),0,1.7,1.2),Mat('Z'));s.add(at(plate([(-2.2,1.2),(2.2,1.2),(1.8,-1.2),(0,-2.9),(-1.8,-1.2)],.6,.4),0,-.6,1.7),Mat('AO',share=(.15,.85)))
    s.add(cap((3.9,-3.6,1.3),(3.9,2.6,1.3),.34),Mat('A'));s.add(at(plate([(-.6,1.4),(.6,1.4),(1.3,-1.5),(-1.3,-1.5)],.5,.1),3.9,-4.3,1.3),Mat('Y'))
    return s
@hand('P1316')
def _(c): c.pair(1.0,1.9,2.4,EYE).mid(1.15,2.7,'PPP|PPP').mid(.25,2.6,'OO...OO|OOOOOOO|.OEEEO.').mid(-4.35,2.6,'W'*15).st(3.9,-3.2,1.9,'EEEE').st(3.9,-4.7,1.9,'E.E|E.E|E.E').cut()

@pic('P1322',34,40)
def _():
    s=S(6);r=lambda sh=(.75,.25):Mat('RP',share=sh)
    s.add(at(ball(3.5),0,-2.2,0),r());s.add(at(ell(2.7,2.6,2.3),0,2.8,.1),r());s.add(at(ell(2.05,1.8,1.2),0,2.5,1.5),Mat('Z'));s.add(at(cyl(2.0,.42,.2),0,.6,.3),Mat('W'));s.add(at(ball(.75),0,5.7,0),Mat('Y'))
    for x in(-1,1): s.add(at(ball(1.0),x*3.5,-.9,.2),r())
    return s
@hand('P1322')
def _(c):
    k=c.l['k'];c.pair(.95,2.6,2.7,EYE).mid(1.55,2.9,'E...E|.EEE.').pair(1.5,1.75,2.4,'PP').disc(0,-2.6,3.5,(5.4,'E'),(4.4,'Y')).disc(0,-2.6,3.5,(1.5,'R'))
    for a in range(0,360,60): c.st(3*math.sin(math.radians(a))/k,-2.6+3*math.cos(math.radians(a))/k,3.5,'WW|WW') if 0 else None
    c.mid(-2.6,3.5,'...W...|.WWWWW.|.WRRRW.|WWRRRWW|.WRRRW.|.WWWWW.|...W...').cut()

if __name__=='__main__': main()
