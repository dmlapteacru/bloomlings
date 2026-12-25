"""P0838: a little chubby giant in a huge green beret paints a huge strawberry on a low easel."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=12)
skin=Mat('ZC',share=(.27,.73),line='E');cheek=Mat('P',line='E');eye=Mat('E',line='E')
ber=Mat('MGL',share=(.30,.55,.15),line='M');hair=Mat('EA',share=(.4,.6),line='E')
HX,HY=-2.15,1.75
T=dict(x=HX,y=HY,z=0,ry=22,rx=0)
s.add(melt(.2,at(ell(1.62,1.32,1.4),HX,HY,0,ry=22),at(ball(.34),HX+.78,HY-.22,1.42)),skin)          # head and nose
s.add(at(at(ball(.36),-1.55,-.1,.1),**T),skin)
s.add(at(at(ell(2.35,.88,2.0),-.15,1.35,-.15,rx=-6,rz=9),**T),ber)
s.add(at(cap((-.5,2.0,-.2),(-.62,2.55,-.2),.18,.2),**T),ber)
s.add(at(at(ell(1.72,.75,1.45),-.1,.42,-.22),**T),hair)
for x in(-.55,.62):
    s.add(at(at(ell(.25,.36,.2),x,.02,1.32,ry=x*22),**T),eye)
for x in(-1.05,1.08): s.add(at(at(ell(.3,.2,.2),x,-.5,1.05,ry=x*38),**T),cheek)
smock=Mat('ZW',share=(.28,.72),line='E');green=Mat('MGL',share=(.3,.5,.2),line='M')
s.add(at(cone(1.35,.75,.95,.25),HX+.05,-.1,0),smock)
s.add(join(at(ell(.42,.3,.2),HX-.3,.62,1.0,rz=-20),at(ell(.42,.3,.2),HX+.5,.62,1.0,rz=20)),green)
for x in(-.62,.68):
    s.add(cap((HX+x,-1.0,.1),(HX+x,-1.8,.15),.45),green)
    s.add(at(ell(.72,.45,.95),HX+x*1.15,-2.1,.45,ry=12),Mat('EAZ',share=(.25,.6,.15),line='E'))
s.add(tube([(HX-.8,.3,.4),(HX-1.35,-.3,.7),(HX-1.45,-.8,.9)],.34,.32),smock);s.add(at(ball(.4),HX-1.45,-1.1,1.),skin)
for y,r in((-2.2,.62),(-1.75,.48),(-1.3,.32)): s.add(at(cone(r,.05,.42),HX-2.1,y+.1,1.4),green)
s.add(tube([(HX+.75,.35,.6),(HX+1.45,-.15,1.3),(HX+1.95,.25,1.75)],.36,.32),smock)
s.add(at(ball(.42),HX+2.15,.45,1.85),skin)
s.add(cap((HX+1.85,.1,2.1),(HX+3.05,1.35,1.75),.13),Mat('A',line='E',small=True))
s.add(at(ell(.2,.3,.2),HX+3.05,1.4,1.75,rz=-40),Mat('R',line='E',small=True))
C=dict(x=2.25,y=1.25,z=.1,ry=-24,rx=-8)
def berry(P):
    q=local(**C)(P);x=q[:,0]-.1;y=q[:,1]-.12;r=np.full(len(P),-1);f=q[:,2]>.05
    b=(np.hypot(x/1.22,np.where(y>.25,(y-.25)/.85,(y-.25)/1.72))+.22*np.abs(x)*(y<.25)*np.clip(-(y-.25),0,2)*.5)<1
    r[b&f]=0;r[b&f&(np.hypot(x+.55,y-.5)<.33)]=2
    lf=(y>.62)&(y<1.45)&(np.abs(x)<1.0)&(y>.62+.5*np.abs(((x*2.2+1)%2)-1)-.05);r[lf&f&(np.hypot(x/1.05,(y-.95)/.5)<1)]=1
    return r
s.add(at(box(1.72,1.95,.16,.05),**C),Mat('ZXW',at=(.2,.45),line='E',pattern=berry,subs=[Mat('ER',share=(.12,.88),line='E'),Mat('G',line='M'),Mat('P')]))
wood=Mat('EA',share=(.3,.7),line='E')
s.add(at(box(1.9,.2,.38,.08),2.2,-.95,.45,ry=-24),wood)
s.add(cap((1.1,-1.0,-.1),(.75,-2.2,.45),.24),wood);s.add(cap((3.3,-1.0,.6),(3.7,-2.2,1.1),.24),wood);s.add(cap((2.4,-.9,-.5),(2.6,-1.7,-1.2),.22),wood)
s.add(at(box(.3,.35,.2,.06),2.25,3.25,-.2,ry=-24),wood)
# the painted cells: set03_giant.py laid them out, the rest is by hand
ART="""
..........MM..............................
.........MGGM.............................
.........MMMMMMMMMMMM.....................
......MMMGGGGGGGGGGGGM....................
....MMGGGGGGGGGGGGGGGGM...................
...MGLLLLLLLGGGGGGGGGGGM..................
..MGLLLLLLLLGGGGGGGGGGMM..................
.MGGGLLLLLLGGGGGGGGGGMMM..................
.MGGGGGGGGGGGGGGGGGGMMM...................
.MGGGGGGGGGGGGGGGGMMMM....................
.MMGGGGGGGGGGGGGMMMMM.....................
..MMMMMGGGMMMMMMMMMM............EEE.......
...MMMMMMMMMMMMMMMEEE..........EZZZE......
.....MMMMMMMMMEEEEEEEE.........EAEEEEEEE..
....EAAAZZZZZZZZZZZZZZE.....EEEEEWWWWWZZE.
...EEAAACCEECCCCCEECZZE....EWWWWGWWWWWZZE.
..ECEAACCEWWECCCEWWEZZE...EWWGGWGGGWGWZZE.
.ECCEAACCEWEECCCEWEEZZE...EWGGGGGGGGGWZZE.
.ECCEAACCEEEEZZZEEEEZZE...EWWGMGGGMGWWZZE.
.ECCECCCCCEEZCCZZEECZZE...EWPPRMGMRRRWZZE.
..ECECCPPCCCCZZZCCCPPPE...ERPPRRRRRCRWZZE.
...ECEPPPPCECCCCCECPPE...ERRRRCRRRRRRWZZE.
....EEEPPCCCEEEEEZZZE....EZZRRRRRRCRRWZZE.
.......EZCCCCCCCZZZZE...EAZEWRCRRCRRWWZZE.
......EEEEEZZZZZEEEEE..EAAEWWRRRRRRRWWZZE.
......EWEGGMMMMMGMWEEEEAAEEWWWRRCRRWWWZZE.
.....EWWZEGGMLLMGMWWECCCEEEWWWWRRRWWWWZZE.
.....EWWZEGMMLMMMEWWECCCCZEWWWWWRWWWWWZZE.
....EWWZZEMMWMWWMEWWWECCZZEWWWWWWWWWWWZZE.
....EEWZEWWWWWWWWEWWWWEZZEEEEEWWWWWWWWZZE.
....ECEZEWWWWWWWWEWWWWWEEEZZZZEEEEEEWWZZE.
...ECCZEWWWWWWWWWWEWWZZE.EAAAAZZZZZZEEEEE.
...ECCZEZZZZZZZZZZZEEEE..EAAAAAAAAAAZZZZZE
...EZZZEEEEEEEEEEEEEE.....EEEEEEEAAAAAAAAE
...MEEEGGGMMEEGGGMMM......EZAAE..EEEEEEEAE
..MGM..MGGMMEEMGGMMM......EZAAE...EAEZAAE.
..LGM.EEEEEEE.EEEEEEEE....EZAAE...EAEZAAE.
.MLGGMEZZZAAAEEAZZZAAAE..EZAAE....EAEZAAE.
..MGMEZZZAAAAEEZZZZAAAAE.EZAAE.....EEZAAE.
.MLGGMAAAAAAAEAAAAAAAAAE.EZAAE......EZAAE.
MLGGGGMEEEEEE.EEEEEEEEE..EZAAE.......EZAAE
MMMMMMM...................EEE.........EEE.
"""
if __name__=='__main__': run('P0838',s,40,38,art=ART)
