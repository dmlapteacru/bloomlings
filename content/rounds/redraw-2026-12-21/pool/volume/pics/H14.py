"""H14: Humpty Dumpty of the nursery rhyme: a big egg with a face, a bow tie and a belt, short legs in striped stockings, sitting on a short brick wall; one little crack."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=22,pitch=12)
eg=Mat('ZCW',share=(.27,.55,.18),line='E');tr=Mat('NB',share=(.35,.65),line='N');be=Mat('E',line='E');go=Mat('Y',line='E')
def low(P):
    r=np.full(len(P),-1);y=P[:,1]+.12*P[:,0];r[y<-1.1]=0;r[(y>=-1.1)&(y<-.55)]=1;return r
egg=Mat('ZCW',share=(.27,.55,.18),line='E',pattern=low,subs=(tr,be))
s.add(turned([(1.0,-2.5),(2.3,-1.9),(3.1,-.4),(3.2,.7),(2.8,2.3),(2.0,3.8),(1.0,4.7),(.3,4.95)],.5),egg)
def br(P):
    r=np.full(len(P),-1);v=(P[:,1]+5.6)/.95;k=np.floor(v);u=(P[:,0]+.45*P[:,2]*0)/1.9+.5*(k%2);r[((v%1)<.2)|((u%1)<.11)]=0;return r
s.add(at(box(4.6,1.45,1.7,.1),0,-4.1,-.2),Mat('ER',share=(.25,.75),line='E',pattern=br,subs=(Mat('Z',line='E'),)))
for x in(-1.1,1.0):
    st=Mat('W',line='E',pattern=lambda P:np.where((P[:,1]%.8)<.4,0,-1),subs=(Mat('N',line='E'),))
    s.add(cap((x,-2.0,1.8),(x,-2.4,2.6),.75),tr);s.add(cap((x,-2.5,2.5),(x+.1,-4.2,2.5),.55),st);s.add(at(ell(.75,.5,1.0),x+.1,-4.9,2.9),be)
s.add(at(ell(.75,.55,.35),0,-.82,3.05),go)
s.add(at(join(at(cone(.8,.2,.55,.1),-.75,0,0,rz=-90),at(cone(.8,.2,.55,.1),.75,0,0,rz=90),ball(.4)),0,.2,3.2),Mat('RY',share=(.4,.6),line='E'))
for sx in(-1,1): s.add(at(ell(.5,.62,.3),sx*.95,2.5,2.45,ry=sx*14),be)
s.add(tube([(-1.0,1.4,2.75),(0,1.0,3.05),(1.0,1.4,2.75)],.14),be)
s.add(tube([(-2.9,.2,.4),(-4.2,1.0,.6),(-4.5,2.2,.7)],.62,.5),tr);s.add(at(ball(.7),-4.5,2.9,.7),eg)
s.add(tube([(2.9,.0,.4),(3.9,-1.0,.8),(3.7,-2.1,1.0)],.62,.5),tr);s.add(at(ell(.75,.55,.7),3.8,-2.5,1.0),eg)
ART='''
 0 ..................EEEE................
 1 ...............EEECCCCEE..............
 2 ..............EWCCCCCCECE.............
 3 .............EWWWCCCCCCECE............
 4 ..EEEE......EWWWWCCCCCECCCE...........
 5 .ECCCCE....EWWWWWCCCCCCEECCE..........
 6 ECCCCCZE..EWEEEWWCCCEEECCECCE.........
 7 ECCCCCZE..EEWWWWCCCCCCCECCCCCE........
 8 .ECCCZE..EWWEEWWCCCCCEECCCCCCE........
 9 .EEZZEE..EWEWWECCCCCEWWECCCCCZE.......
10 .EBEENE.EWWEWEECCCCCEWEECCCCCZE.......
11 .EBBBNE.EWWEEEECCCCCEEEECCCCCZE.......
12 .EBBBNE.ECPPEECCCCCCCEECPPCCCZZE......
13 .EBBBNEECCPPPCCECCCECCCCPPCCZZZE......
14 .EBBBBEECCCCCCCEEEEECCCCCCCCZZZE......
15 .EBBBBBEEECCCCCCRRRCCCCCCCCZZZEE......
16 ..EBBBBBBBECCCCCCCCCCCCCCCCZZEBEE.....
17 ..EBBBBBBBBECEEEECCCEEEECCZZEBBBBEE...
18 ...EBBBBBBBECEPRREEERRRECCZEBBBBBBBE..
19 ....EEBBBBNECEPRRERERRRECZZZEBBBBBBBE.
20 ......EENNEECERRREEERRREZZZEEEBBBBBBE.
21 .......EEEEEEEEEEEEEEEEEEEEEEEEEBBBBNE
22 ........EBBBEEEEEYYYEEEEEEENNNNEEBBBNE
23 ........EBBBBBBBEYEYEBBBBNNNNNEEEBBBE.
24 .........EBBBBBBEYYYEBBBBNNNNNEEEEEBE.
25 .........EBBBEEBEEEEEBBBEENNNEEEECCEE.
26 ..........EEEBBEEBBBBBEEBBEEEEECCCCCZE
27 ....EEEEEEEBBBBBBEBBBEBBBBBBEEECCCCCZE
28 ...EZZZZZEBBBBBBBNEBEBBBBBBNEZZECCCZE.
29 ...EZZZZZZEBBBBBNEEEEBBBBBNNEZZZEEEE..
30 ...EPPRRRREBBBNNNERRREBBNNNERRRZPPPE..
31 ...ERRRRRRENNNNNNERRRENNNNNERRRZRRRE..
32 ...ERRRRRREWWWWWWERRREWWWWWERRRZRRRE..
33 ...EZZZZZZENNNNNNEZZZENNNNNEZZZZZZZE..
34 ...ERRZPPPEWWWWWWEPPPEWWWWWEPPPRRRRE..
35 ...ERRZRRRENNNNNNERRRENNNNNERRRRRRRE..
36 ...ERRZRRREEEEEEEERREEEEEEEERRRRRRRE..
37 ...EZZZZZEEZZZEEEEZEEZZZEEEEEZZZZZZE..
38 ...EPPRREEEEEEEEEEREEEEEEEEEERRZPPPE..
39 ...ERRRRREEEEEEEEERREEEEEEEERRRZRRRE..
40 ...ERRRRRREEEEEEERRRREEEEEERRRRZRRRE..
41 ....EEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE...
'''
# painted in cells over the model by hA_H14.py and gone over by hand
if __name__=='__main__': run('H14',s,40,40,art=ART)
