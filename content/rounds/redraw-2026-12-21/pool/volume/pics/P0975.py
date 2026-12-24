"""P0975: a low blue stool with a pink cushion on four soft cream paws, a friendly face on its front bar."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
from set05_tools import over
blue=Mat('NBS',share=(.26,.60,.14),line='N');leg=Mat('NBS',share=(.34,.54,.12),line='N');pink=Mat('RPK',share=(.24,.60,.16),line='R')
paw=Mat('ZC',share=(.26,.74),line='E');eye=Mat('J',line='J')
s=Scene(yaw=33,pitch=19)
s.add(melt(.4,at(box(2.35,.58,2.0,.42),0,3.32,0),at(ell(1.95,.42,1.6),0,3.72,0)),pink)
s.add(at(box(2.08,.50,1.72,.20),0,2.36,0),blue)
for sx in(-1,1):
    for sz in(-1,1):
        s.add(cap((sx*1.60,2.0,sz*1.25),(sx*1.72,.6,sz*1.36),.44,.38),leg)
        X,Z=sx*1.78,sz*1.36+.18;k=.86 if sx>0 and sz<0 else 1
        s.add(melt(.16,at(ell(.68*k,.54*k,.78*k),X,.46,Z),*[at(ell(.27*k,.30*k,.34*k),X+q*.42*k,.30,Z+(.62-abs(q)*.12)*k) for q in(-1,0,1)]),paw)
for sx in(-1,1): s.add(at(ell(.40,.42,.14),sx*.80,2.36,1.72),eye)
s.add(tube([(-.26,2.24,1.74),(0,2.10,1.76),(.26,2.24,1.74)],.08),eye)
# the model's outlines (hi) carried into cells and painted by hand
c=C(44,41);X,Y=c.X,c.Y
def stamp(x,y,rows):
    for j,r in enumerate(rows.split()):
        for i,q in enumerate(r):
            if q!='.': c.g[y+j,x+i]=q
def leg(x,y0,y1,rows):
    for y in range(y0,y1):
        for i,q in enumerate(rows): c.g[y,x+i]=q
PAW="""
...EEEEEEE...
.EECCCCCCCEE.
ECCCCCCCCCCZE
ECCCCCCCCCCZE
ECCCCCCCCCZZE
ECCCECCCECZZE
EZCCECCZEZZZE
.EZZEZZZEZZE.
..EEEEEEEEE..
"""
SMALL="""
...EEEEEE...
.EECCCCCCEE.
ECCCCCCCCCZE
ECCCCCCCCCZE
ECCECCCECZZE
EZCECCZEZZZE
.EZEZZZEZZE.
..EEEEEEEE..
"""
HIND="""
..EEEE..
.EZZZZE.
EZZZZZZE
EZEZZEZE
.EEEEEE.
"""
leg(22,22,29,'NNNN');stamp(20,28,HIND)
leg(4,17,27,'NSBBNN');stamp(1,25,SMALL)
leg(32,18,28,'NSBBNN');stamp(30,26,SMALL)
# --- the frame: the lit left side, the front with the face, a dark edge under both
left=c.poly([(3,11),(3,20.4),(15,26.2),(15,16)]);front=c.poly([(15,16),(15,26.2),(37,21.2),(37,10)])
leg(13,24,32,'NSBBBNN');stamp(10,31,PAW)
c.rim(left|front,'N');c.put(left,'S');c.put(left&~c.shift(left,0,-1),'B');c.put(front,'B');c.put(front&(X>34.6),'N')
# --- the cushion: the top, a lit seam round it, the side band
cush=c.poly([(1,9.4),(2.4,7),(9,4.6),(17,2.4),(23,1.2),(27,2),(34,5.7),(38.2,8.2),(39.2,10.2),(37.6,12.4),(30,14.7),(22,16.8),(16.5,18),(13,17.4),(7,15.4),(2.3,13.4),(1,11.6)],8)
seam=[(0,9.2),(3,10.9),(8,12.7),(13,14.6),(15.6,14.9),(20,13.9),(30,11.2),(36.5,9.3),(41,8)]
top=c.poly(seam+[(41,0),(0,0)])&cush;side=cush&~top
c.put(c.shift(cush,0,2)&front,'N');c.put(c.shift(cush,0,2)&left,'B')
c.rim(cush,'R');c.put(cush,'P');c.put(side&(X>15),'R');c.put(side&(X<=15),'R')
for x in range(1,33): c.g[int(np.interp(x+.5,*zip(*seam))),x]='K'
for x in range(3,15): c.g[int(np.interp(x+.5,*zip(*seam)))+1,x]='P'
# the lit piping between the top and the side
c.put(top&c.ell(13.4,6.6,7.6,2.0,-16),'K')
# --- the face
EYE="""
.JJJ.
JSSJJ
JSSJJ
JJJJJ
JJJSJ
.JJJ.
"""
stamp(18,19,EYE);stamp(29,17,EYE);stamp(15,22,'PP PP');stamp(34,20,'PP PP')
stamp(24,21,"J..J .JJ.")
# --- the hand: the gaps between the legs, the corner of the band
HAND="""
25: E10
26: E12 .22
27: .22
31: E12
"""
if __name__=='__main__': run('P0975',s,39,38,art='\n'.join(over(c.rows(),HAND)),edge=.13)
