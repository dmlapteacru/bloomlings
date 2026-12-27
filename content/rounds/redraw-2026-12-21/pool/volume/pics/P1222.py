"""A plump taco, open at the top, full to the brim."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *

s=Scene(yaw=-24,pitch=20)
sh=Mat('AOY',share=(.2,.5,.3),line='A')
def half(th,z,rx): return at(at(both(cyl(4.4,.32,.2,'z'),at(box(6,3,2),0,-2.9,0)),0,1.6,0,s=1),0,0,z,rx=rx)
front=at(both(cyl(4.4,.32,.2,'z'),at(box(6,3,2),0,3.0,0)),0,-2.2,1.2,rx=12);back=at(both(cyl(4.4,.32,.2,'z'),at(box(6,3,2),0,3.0,0)),0,-1.6,-1.2,rx=-12)
s.add(back,sh);s.add(front,sh);s.add(cap((-2.9,-2.0,0),(2.9,-2.0,0),1.1),sh)
def arc(r,a): return r*math.cos(math.radians(a)),-1.9+r*math.sin(math.radians(a))
let=Mat('GL',share=(.5,.5),line='E')
for i,a in enumerate(range(12,176,18)): x,y=arc(4.05,a);s.add(at(ell(.85,.75,.75),x,y,(.35,-.35)[i%2]),let)
for i,a in enumerate((30,68,104,146)): x,y=arc(4.6,a);s.add(at(box(.62,.62,.62,.2),x,y,.15,rz=a+20,ry=20),Mat('R',line='E'))
for a in(48,87,126): x,y=arc(4.7,a);s.add(at(box(.75,.42,.5,.2),x,y,.2,rz=a-70),Mat('W',line='E'))
ART="""
...........EEEEEE...................
.......EEEERRRRRREEEEEE.............
......EWWWERRRRRREWWWWEAAAA.........
.....EWWWWERRRRRREWWWWEEEEEAA.......
.....EWWWWERRRRRREWWWERRRRREAA......
..EEEEWWWLLERRRREGLLLERRRRREAYY.....
.ERRRREGLLLLEEEEGLLLLERRRRREAYYY....
ERRRRREGLLLLLLGGLLLLLGERRRRWWEAYY...
ERRRRREEEEEYYYYYEEEGLLGEEEWWWWEAY...
ERRRRREYYYYYYYYYYYYEEGGLLEWWWWEAYY..
ERRREEYYYYYYOOOOYYYYYEEGLLLWWWWEAY..
.EREYYYYOOOOOOOOOOOYYYYEGLLLWWEEAYY.
.EEYYYOOOOOOOAAOOOOOOYYYEGLLEERRRAY.
.AYYYOOOOOOOOAAOOOOOOOYYYEGERRRRRAY.
.AYYOOOOOOOOOOOOOOOOOOOYYYEERRRRREA.
AYYOOOAAOOOOOOOOOAAOOOOOYYYERRRRREA.
AYYOOOAAOOOOOOOOOAAOOOOOOYYYERRRREA.
AYOOOOOOOOOOOOOOOOOOOOOOOOYYYEEELLEA
AYOOOOOOOOOOOOOOOOOOOOAAOOOYYEGLLLEA
AYOOOOOOOOOAAOOOOOOOOOAAOOOYYEGLLLEA
AYOOOAAOOOOAAOOOOOOOOOOOOOOYYYEGGEAA
AYYOOAAOOOOOOOOOOOOOOOOOOOOOYYAEEAA.
.AAAAAAAOOOOOOOOOOOOOOOOOOOOOYAAAA..
...AAAAAAAAAAOOOOOOOOOOOOOOOOAAAA...
.........AAAAAAAAAAAOOOOOOOAAAAA....
..............AAAAAAAAAAAAAAAA......
....................AAAAAAAA........
"""
if __name__=='__main__': run('P1222',s,34,30,art=ART)
