"""P0856: a friendly snail carries an open lunchbox in place of its shell: one apple, two big triangle sandwiches."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
skin=Mat('OYC',share=(.28,.58,.14),line='E');white=Mat('C',line='E');pup=Mat('J',line='J')
bx=Mat('NBS',share=(.24,.60,.16),line='N');inn=Mat('NB',share=(.6,.4),line='N');lidin=Mat('NB',share=(.25,.75),line='N')
apple=Mat('ERP',share=(.2,.62,.18),line='E',gloss=.15);stem=Mat('E',line='E',small=True);lf=Mat('G',line='E')
bread=Mat('ZC',share=(.25,.75),line='A');green=Mat('G',line='M');tom=Mat('R',line='E');latch=Mat('Y',line='A')
s=Scene(yaw=22,pitch=20)
s.add(melt(.6,cap((-2.2,.45,0),(3.9,.25,0),.85,.35),tube([(-1.8,.6,0),(-2.7,1.1,.1),(-3.05,2.2,.2),(-3.05,2.9,.2)],1.0,1.0),at(ell(1.3,1.15,1.15),-3.1,2.8,.35)),skin)
for x,z in((-3.8,.55),(-2.35,.45)):
    X=x+(-.2 if x<-3 else .12)
    s.add(cap((x,3.4,z),(X,4.4,z+.1),.34,.32),skin);s.add(at(ball(.74),X,4.75,z+.1),white);s.add(at(ell(.4,.46,.25),X-.02,4.75,z+.73),pup)
B=dict(x=1.35,y=2.15,z=0,rz=3)
bb=lambda f,x=0,y=0,z=0,**k:at(at(f,x,y,z,**k),**B)
s.add(cut(bb(box(2.5,1.35,1.75,.8)),bb(box(3,1,3),0,1.55,0),bb(box(2.2,1.3,1.45,.65),0,.4,0)),bx)
s.add(bb(box(2.1,.2,1.35,.1),0,.0,0),inn)
s.add(bb(cut(at(box(2.5,1.55,.5,.45),0,1.55,0),at(box(2.12,1.2,.5,.35),0,1.55,.5)),0,.55,-1.8,rx=-14),bx)
s.add(bb(at(box(2.05,1.15,.1),0,1.55,-.02),0,.55,-1.8,rx=-14),lidin)
s.add(bb(box(.38,.42,.15,.1),0,.2,1.8),latch)
tri=[(-1.4,0),(1.4,0),(0,2.35)]
def sand(x,z,ry):
    o=0
    for m,w in((bread,.42),(green,.3),(tom,.3),(bread,.36)):
        s.add(bb(at(plate(tri,w/2,.03),0,0,.7-o-w/2),x,.1,z,ry=ry),m);o+=w
sand(-1.15,.0,-58);sand(.35,-.15,-58)
s.add(bb(ell(.9,.85,.9),1.4,.85,.6),apple);s.add(bb(cap((1.4,1.5,.6),(1.5,2.15,.6),.14),0,0,0),stem);s.add(bb(ell(.5,.2,.25),1.98,2.0,.6,rz=20),lf)
ART="""
..................NNNNNNNNNNNNNNNNNNNN......
.................NSSSSSSSSSSSSSSSSSSSSN.....
................NSSSSSSSSSSSSSSNNNNNSSSN....
.............EEESSSNNNNNNNNNNNNNNNNNNBBBN...
....EEE....EECCCEENNNNNNNNNNNNNNNNNNNNBBN...
..EECCCEE..ECJJJCENNNNNNNNNNNNNNNBBBBBNBN...
..ECJJJCE.ECJCCJJCENNBBBBBBBBBBBBBBBBBNBN...
.ECJCCJJCEECJCCJJCENBBBBBBBBBBBBBBBBBBNGGG..
.ECJCCJJCEECJJJJJCENEEEEEEEBBBEEEEEEEEGGGG..
.ECJJJJJCEECJJJCJCEEOGGRRCCEBEOGGRRCCEGGG...
.ECJJJCJCEECCJJJCCEOCGGRRCCEEOCGGRRCCENBN...
.ECCJJJCCE.ECCCCCENOCGGRRCCEEOCGGRREEEEEN...
..ECCCCCE...EEEEENEOCCGGRRCCEOCCGGERRRRRE...
...EEEEE...EYYYENEOCCCGGRRCCECCCGECCRRRRRE..
....EYYYE..EYYYENEOCCCGGRRCCECCCERCCRRRRRRE.
....EYYEEEEEYYENEOCCCCCGGRRCCECCERRRRRRRRRE.
....EEEYYYYOEENNEOCCCCCGGRRCCECCERRRRRRRREE.
....EYYYYYYYOENNEOCCCCCCGGRRCCECERRRRRRREEE.
...EYYCCYYYYOOEEOCCCCCCCGGRRCCECCERRRRNNNE..
...EYCCCYYYYYOEENNNNNNNNNNNEEEENNNNNNNSSNN..
..EYYCCCYYYYYOOESSSSSSSSSSEYYYYESSSSSSSSNNN.
..EYYCCYYYYYYOOESSSSSSSSSSEYYYYESSSSSSBBNNN.
..EYYYYYYYYYYOOEBBBBBBBBBBEYYYYEBBBBBBBBNNN.
..EYYYEYYYYEYOOEBSSBBBBBBBEYYYYEBBBBBBBBNNN.
..EYYYYEYYEYOOOEBSSBBBBBBBEYYYYEBBBBBBBBNNN.
..EYYYYYEEYYOOEBBSSBBBBBBBBEEEEBBBBBBBBBNNN.
...EYYYYYYYYOOEBBSSBBBBBBBBBBBBBBBBBBBBNNNN.
...EYCCYYYYYOOEBBSBBBBBBBBBBBBBBBBBBBBBNNNN.
...EYCCYYYYYOOEBBBBBBBBBBBBBBBBBBBBBBBNNNN..
....ECCYYYYYYOEBBBBBBBBBBBBBBBBBBBBBNNNNNN..
....ECCYYYYYYOOENNNNNNNNNNNNNNNNNNNNNNNNN...
....EYYYYYYYYYOENNNNNNNNNNNNNNNEEEEEEEEN....
....EYYYYYYYYYOOEEEEEEEEEEEEEEEYYYYYYYYEE...
.....EYYYYYYYYOOEYYYYYYYYYYYYYYYYYYYYYYYYE..
.....EYYYYYYYYOOEYYYYYYYYYYYYYYYYYYYYYYYYOE.
......EYYYYYYOOOEYYYYYYYYYYYYYYOOOOOOOOOOE..
.......EYYOOOOOEYYOOOOOOOOOOOOOEEEEEEEEEE...
........EEOOEEEOOOEEEEEEEEEEEEE.............
.........EEEEEEEEE..........................
"""
if __name__=='__main__': run('P0856',s,41,40,art=ART)
