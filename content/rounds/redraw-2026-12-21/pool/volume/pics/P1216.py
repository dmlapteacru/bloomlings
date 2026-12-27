"""Toucan on a branch, turned to the right."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *

s=Scene(yaw=24,pitch=12)
blk=Mat('JD',share=(.62,.38),line='J');bib=Mat('W',line='J')
def pat(P):
    r=np.full(len(P),-1);r[(ln((P-np.array([.1,1.6,1.3]))/np.array([1.9,1.75,1.7]))<1)]=0;return r
bod=Mat('JD',share=(.6,.4),line='J',pattern=pat,subs=(bib,))
beak=Mat('OY',share=(.42,.58),line='E');tip=Mat('J',line='J')
def bp(P): r=np.full(len(P),-1);r[(P[:,1]<2.0)&(P[:,0]>3.4)]=0;return r
beak.pattern=bp;beak.subs=[tip]
s.add(melt(.6,at(ell(2.25,2.7,2.0),-.4,-.6,0,rz=-14),at(ell(1.95,1.85,1.75),.35,3.0,.2)),bod)
s.add(tube([(1.5,3.0,.4),(3.2,3.45,.5),(4.8,3.0,.5),(5.6,1.7,.5)],1.65,.85),beak)
s.add(at(ell(.95,1.0,.4),1.0,3.5,1.65,ry=20),Mat('B',line='J'));s.add(at(ell(.55,.62,.3),1.15,3.5,2.0,ry=20),Mat('J',line='J'))
s.add(at(ell(1.0,2.2,.75),-1.7,-.9,1.35,rz=-22),Mat('JD',share=(.45,.55),line='J'))
s.add(at(box(.75,2.1,.4,.3),-2.4,-4.1,-.3,rz=-24),blk);s.add(at(ell(.95,.7,.8),-1.2,-2.9,.3),Mat('O',line='E'))
s.add(tube([(-5.2,-3.7,.7),(-1.5,-3.5,.7),(2.4,-3.2,.7),(5.4,-3.7,.7)],.8,.65),Mat('EA',share=(.35,.65),line='E'))
for x in(-.5,.9): s.add(melt(.15,cap((x-.35,-2.75,1.35),(x-.35,-3.5,1.5),.3),cap((x+.3,-2.75,1.35),(x+.3,-3.5,1.5),.3)),Mat('O',line='E',small=True))
for x,y,z,a in((3.7,-1.9,.8,-35),(5.0,-2.5,.4,-70),(-4.6,-2.5,.7,25)): s.add(at(ell(.72,1.35,.35),x,y,z,rz=a),Mat('G',line='E'))
s.parts=[((lambda P,f=f:f(P+np.array([1.1,0,0]))),m,sh) for f,m,sh in s.parts]
ART="""
..................JJJJJJJ...EEEEEEE......
................JJDDDDDDJEEEYYYYYYYEE....
...............JDDDDDDDJEYYYYYYYYYYYYE...
..............JDDDDDDJJJEYYWWWYYYYYYYYE..
..............JDDDDJJBBBBEYYYYYYYYYYYYYE.
.............JDDDDJJBBJJBBYYYYYYYYYYYYYE.
.............JDDDDJJBJWWJBYYYYYOOOOYYYYOE
.............JJDDJJJBJWJJBYYYOOOOOOOOYYOE
.............JJJJJJJBBJJBBOOOOOOOOOOOOOOE
.............JJJJJJJJBBBBEOOOOOEEEOOOOOOE
..............JJJJJWWWWWEOOOOOEE.JJJJJJJJ
..............JJJJWWWWWWWEOOOEE..JJDDJJJJ
.............JJJJJWWWWWWWWEEE....JJDJJJJ.
............JDDJJJWWWWWWWWJ.......JJJJJ..
...........JDDDDJJWWWWWWWWJ........JJJ...
..........JDDDDDDJJWWWWWWJJ..............
..........JDDDDDDDJWWWWWWJJ..............
.........JDDDDDDDDJJWWWWJJJ..............
.........JDDDDDDDDJJJWWJJJJ.....EEE......
.........JDDDDDDDDJJJJJJJJJ....EGGGEE....
.........JDDDDDDDJJJJJJJJJJ...EGGGGGE....
.........JJDDDDDDJJJJJJJJJ....EGGGGGEEEE.
....EE...JJDDDDDDJJJJJJJJJ...EGGYGGGEGGGE
...EGGE...JDDDDDDJJJJJJJJJ...EGGYGGGEGGGE
..EGGGGE..JDDDDDJJJJJJJJJ....EGYGGGEGGYGE
..EGYGGE..JJDDDDJJJJJJJJ.EEEEEGYGGGEGYGGE
..EGGYGGE.JJDDDJJJJJJJJEEAAAAEGGYGEGYGGE.
..EGGYGGE.JJDDJJJJEEEEEEEAAAAAEEEEEGGGEE.
...EGGYGEEJJDJJJEOOEOOEAAAAAAAAAAAAEEEAE.
.EEEEGEEAAJJJJJEOOOEOOOEAAAAAAAAAAAAAAAE.
EAAAAAAAAAAAAAAEOOOEOOOEAAAAEEEEEAAAAAAAE
EAAEAAAAAAAAAAAEOOOEOOOEEEEEEEEEEEEEEEEE.
EAEAAAAAAEEEEEEEEOEEEOEEEEEE.............
EEEAAAEEEEEEEEEE.E...E...................
.EEEEEE.JJJDDJJJ.........................
........JJDDJJJJ.........................
.......JJDDDJJJ..........................
.......JDDDJJJJ..........................
.......JDDJJJJ...........................
.......JJJJJJ............................
........JJJJ.............................
"""
if __name__=='__main__': run('P1216',s,38,38,art=ART)
