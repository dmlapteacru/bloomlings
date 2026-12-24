"""P0975: a low blue stool with a pink cushion on four soft cream paws, a friendly face on its front bar."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
blue=Mat('NBS',share=(.26,.60,.14),line='N');leg=Mat('NBS',share=(.34,.54,.12),line='N');pink=Mat('RPK',share=(.24,.60,.16),line='R')
paw=Mat('ZC',share=(.26,.74),line='E');eye=Mat('J',line='J');btn=Mat('R',line='R')
s=Scene(yaw=24,pitch=17)
s.add(melt(.5,at(box(2.35,.50,1.95,.48),0,3.0,0),at(ell(1.9,.5,1.5),0,3.25,0)),pink)
s.add(at(ell(.26,.10,.26),0,3.72,0),btn)
s.add(at(box(2.08,.52,1.68,.22),0,2.05,0),blue)
for sx in(-1,1):
    for sz in(-1,1):
        s.add(cap((sx*1.62,1.75,sz*1.25),(sx*1.75,.6,sz*1.38),.40,.36),leg)
        X,Z=sx*1.80,sz*1.38+.22
        s.add(melt(.16,at(ell(.66,.52,.78),X,.46,Z),*[at(ell(.27,.30,.34),X+q*.42,.30,Z+.62-abs(q)*.12) for q in(-1,0,1)]),paw)
for sx in(-1,1): s.add(at(ell(.36,.42,.16),sx*.72,2.06,1.68),eye)
s.add(tube([(-.26,1.92,1.70),(0,1.80,1.72),(.26,1.92,1.70)],.07),eye)
# the model's outlines (hi) carried into cells and painted by hand
c=C(44,42)
def stamp(x,y,rows):
    for j,r in enumerate(rows.split()):
        for i,q in enumerate(r):
            if q!='.': c.g[y+j,x+i]=q
def leg(x0,x1,y0,y1):
    q=c.poly([(x0,y0),(x1,y0),(x1,y1),(x0,y1)]);c.rim(q,'N');c.put(q,'B');c.g[y0:y1,x0]='S';c.g[y0:y1,x1-1]='N'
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
..EEEEEE..
.EZZZZZZE.
EZZZZZZZZE
EZZEZZEZZE
.EZEZZEZE.
..EEEEEE..
"""
leg(23,27,20,26);stamp(21,24,HIND)
leg(5,9,17,26);stamp(1,24,SMALL)
leg(32,36,17,27);stamp(30,25,SMALL)
leg(13,18,21,32);stamp(9,30,PAW)
# --- the frame: the lit left side, the front with the face
left=c.poly([(5,10),(5,19.6),(13.6,25.6),(13.6,14)]);front=c.poly([(13.6,14),(13.6,25.6),(36,20.8),(36,8)])
c.rim(left|front,'N');c.put(left,'S');c.put(front,'B')
c.put(front&(c.X>33.5),'N')
# --- the cushion
cush=c.poly([(2,9.8),(3,7.3),(7.5,5.4),(17,3.6),(28,2.1),(31.4,2.7),(37.6,7),(38.8,9),(38.4,11.2),(36.4,12.6),(28,14.6),(17.5,16.6),(13.5,16.9),(11.3,15.9),(4,12.0),(2.4,11)],8)
top=c.poly([(1,9.6),(5,10.9),(10,13),(13.6,14.3),(18,14.3),(28,12.4),(36,10.4),(41,9),(41,0),(1,0)],0)&cush
c.put(c.shift(cush,0,2)&(left|front),'N')
c.rim(cush,'R');c.put(cush,'P')
c.put(cush&~top&~c.shift(cush,0,-2)&(c.X>13),'R')
c.put(top&c.poly([(3,8),(8,6),(18,4),(24,3),(20,6.5),(12,9.5),(7,10.5),(3,9.6)],6),'K')
# --- the face
EYE="""
.JJJ.
JCCJJ
JCCJJ
JJJJJ
JJJCJ
.JJJ.
"""
stamp(17,18,EYE);stamp(28,16,EYE)
stamp(23,21,"J..J .JJ.")
stamp(14,22,"PP PP");stamp(33,18,"PP PP")
if __name__=='__main__': run('P0975',s,39,38,art='\n'.join(c.rows()),edge=.13)
