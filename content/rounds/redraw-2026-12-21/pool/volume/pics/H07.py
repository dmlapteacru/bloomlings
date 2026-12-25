"""H07: Zmey Gorynych of the Russian tales: one plump green body sitting, three necks fanned out: a merry, a cross and a sleepy head, small orange wings, a cream belly."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-16,pitch=10)
gr=Mat('MGL',share=(.27,.58,.15),line='E');cr=Mat('ZC',share=(.3,.7),line='E');wi=Mat('RO',share=(.35,.65),line='E');wh=Mat('W',line='E');pu=Mat('J',line='J');mo=Mat('E',line='E');to=Mat('R',line='E')
def bel(P):
    r=np.full(len(P),-1);f=P[:,2]>.5;r[f&((P[:,0]/1.35)**2+((P[:,1]+2.6)/1.75)**2<1)]=0;return r
gb=Mat('MGL',share=(.27,.58,.15),line='E',pattern=bel,subs=(cr,))
s.add(melt(.5,at(ell(2.45,2.35,2.1),0,-2.6,0),cap((0,-1.4,0),(-2.6,1.1,.3),1.05,.75),cap((0,-1.4,0),(0,2.2,0),1.15,.85),cap((0,-1.4,0),(2.7,.9,.3),1.05,.75)),gb)
def head(x,y,z,rz,r=1.):
    A=dict(x=x,y=y,z=z,rz=rz,s=r)
    s.add(at(melt(.35,ell(1.45,1.25,1.25),at(ell(1.15,.8,1.1),0,-.45,1.0)),**A),gr)
    for sx in(-1,1):
        s.add(at(at(cone(.42,.08,.55,.05),sx*.85,1.3,-.2,rz=-sx*22),**A),wi)
        s.add(at(at(ball(.16),sx*.4,-.2,2.0),**A),mo)
    return A
def eye(A,sx):
    s.add(at(at(ell(.5,.56,.3),sx*.62,.42,1.05,ry=sx*14),**A),wh);s.add(at(at(ell(.28,.34,.2),sx*.55,.38,1.3,ry=sx*14),**A),pu)
a=head(-3.3,1.9,.8,16);[eye(a,q) for q in(-1,1)];s.add(at(at(ell(.8,.4,.3),0,-.85,1.8),**a),mo);s.add(at(at(ell(.45,.22,.3),0,-1.0,1.95),**a),to)
b=head(0,3.5,.5,0,1.12);[eye(b,q) for q in(-1,1)]
for sx in(-1,1): s.add(at(at(box(.6,.2,.3,.08),sx*.62,.95,1.2,rz=sx*22),**b),gr)
s.add(at(at(box(.65,.1,.2),0,-.85,1.95),**b),mo)
c=head(3.4,1.5,.8,-20)
for sx in(-1,1): s.add(at(at(box(.45,.1,.2),sx*.62,.3,1.25),**c),mo)
s.add(at(at(box(.4,.1,.2),0,-.8,2.0),**c),mo)
for sx in(-1,1):
    s.add(plate([(sx*1.6,-1.6),(sx*3.9,-.5),(sx*4.9,-1.6),(sx*4.0,-2.0),(sx*3.7,-2.9),(sx*2.9,-2.5),(sx*2.0,-3.0)],.3,.12),wi)
    s.add(at(ell(1.0,.6,1.3),sx*1.5,-4.6,1.3,ry=sx*14),gr);s.add(cap((sx*1.9,-1.7,1.2),(sx*1.4,-2.6,2.0),.5,.45),gr)
s.add(tube([(1.8,-4.2,-.6),(3.6,-4.7,0),(4.8,-4.2,.4),(4.9,-3.3,.5)],.85,.3),gr)
s.add(at(cone(.6,.05,.55,.05),4.9,-2.8,.5),wi)
ART='''
 0 ..............E....EE....E...............
 1 .............EOE..EOOE..EOE..............
 2 .............EOOEEEOREEEOOE..............
 3 ..............EOREGGGGEORE...............
 4 ...............EELLGGGGEE................
 5 ..............ELLLGGGGGGME...............
 6 .E........E...EEELGGGGGEEE...............
 7 EOE......EOE..ECEEEGGEEECE...............
 8 EOOEEEEEEOOE..ECCJEEEEJCCE...............
 9 .EORLLGGGORE..ECCJJGGJJCCE...E........E..
10 ..ELLGGGGGME..EGCCCGGCCCME..EOE......EOE.
11 .ELCCCGCCCGE.ELLLLLLLLLLGME.EOOEEEEEEOOE.
12 .EGCJJGCJJGE.ELLELLLLLELGME..EORLLGGORE..
13 .EGCJJGCJJGMEELLLLLLLLLLGME..ELLLGGGGGME.
14 .EGGCCGGCCGMEEGGLEEEEEELGME..ELGGGGGGGME.
15 ELLLLLLLLGGGMEGGEGGGGGGEGME..EGGGGGGGGGME
16 ELELLLLLELGGMEEMGGGGGGGGME...EGEGGEGEGGEM
17 ELLLLLLLLLGGME.EEEEEEEEEE....EGGEEGGGEEGM
18 EGEEEEEEEEEGME.ELGGGGGMME...ELLLLLLLLGGME
19 .EGEJJJJJEGME..ELGGGGGMME...ELELLLLLELGME
20 ..EGERRREGMEE..ELGGGGGGME...ELLLLLLLLLGME
21 ...EEEEEEEEGGE.ELGGGGGMME..EEGGGEEEEGGGME
22 ...EEEGGGGGGGGEEGGGGGGGME.ELLEMGGGGGGMME.
23 ..EOOOEGGGGGGGGLGGGGGGGMGELLGGEEEEEEEEE..
24 .EOOOOEGGGGGGLLLLGMMMMGMGGGGGGGMMEOOOOE..
25 EOOOOOOEGGGGLLLLMMCCCCMMGGGGGGMMMEOOOOOE.
26 .ERROOOOEGEEELLMCCCCCCCYMGGEEEMMEOOORRE..
27 ..EROOOOEELLGEEMCCCCCCCYMEELGMEEOOOORE...
28 ..EROORROEGGGGGEYYCCCCYYEGLGGMEORROORE...
29 ...ERRERREEGGGGGECYYYYCEGGGGMEERRERREOE..
30 ....EE.EREGEGGGGECCCCCCEGGGMEMERE.EEOORE.
31 ........EEGGEEEEYYCCCCYYEEEEMMEE...EOORE.
32 ..........EGGMCCCCYYYYCCYYMMME....EOOORRE
33 ..........EGGMCCCCCCCCCCYYMMME....EOOORE.
34 ..........EEEECCYYCCCCYYYYEEEEEEEELEOORE.
35 ........EEELGGEEECYYYYCEEELGGEEELLLGEEE..
36 .......ELLLLGGGGGECCCCELLLLGGGGGEGGGME...
37 ......EGLLGGGGGGGMECCEGLLGGGGGGGMEGME....
38 ......EGGGGGGGGMMMECCEGGGGGGGGMMMEME.....
39 .......EGGEGGEMMMECCYYEGGEGGEMMMEEE......
40 ........EEEMMMEEEMMMMMMEEEMMMEEEE........
41 ...........EEE............EEE............
'''
# painted in cells over the model by hA_H07.py and gone over by hand
if __name__=='__main__': run('H07',s,40,40,art=ART)
