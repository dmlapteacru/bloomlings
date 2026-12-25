"""P0896: a green garden glove lying palm up, its fingers curled round a woven nest with three blue eggs; a pink flower on its knitted cuff."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=12,pitch=34)
gl=Mat('MGL',share=(.30,.52,.18),line='M');cuff=Mat('BS',share=(.40,.60),line='E')
# hand along z: fingers at the back (-z) curling up, the cuff to the viewer
palm=at(ell(3.1,1.15,2.6),0,-.35,-.1)
wrist=tube([(0,-.35,1.2),(0,-.55,2.2),(0,-.75,2.6)],2.0,1.85)
F=[]
for x,a,h in((-2.5,-.75,2.6),(-.88,-.22,3.35),(.88,.22,3.35),(2.5,.75,2.6)):
    F.append(tube([(x*.8,-.35,-1.2),(x+a*.5,-.05,-2.6),(x+a,1.3,-3.0),(x+a*1.0,h,-2.3)],.84,.76,n=18))
th=tube([(-1.5,-.5,1.4),(-3.1,-.2,1.2),(-4.0,.9,.9),(-3.8,2.2,.5)],.92,.76,n=18)
s.add(melt(.30,palm,wrist,th,*F),gl)
C0=dict(x=0,y=-1.35,z=3.5,rx=90+22)
s.add(at(cone(2.40,2.2,.80,.25),**C0),cuff)
# the nest
def weave(P):
    a=np.arctan2(P[:,0],P[:,2]);r=np.hypot(P[:,0],P[:,2]);b=np.arctan2(P[:,1]-.9,r-2.0);z=np.sin(b*3+a*4)+.6*np.sin(a*9-b*2);k=np.full(len(P),-1);k[z>.75]=0;k[z<-.85]=1;return k
nest=Mat('EA',share=(.3,.7),line='E',pattern=weave,subs=(Mat('O',line='E'),Mat('E',line='E')))
s.add(melt(.2,at(torus(2.15,.72,axis='y'),0,1.0,-.2),at(ell(2.45,.8,2.45),0,.7,-.2)),nest)
egg=Mat('BS',share=(.4,.60),line='E')
for x,y,z,rz in((-.98,1.85,.35,14),(1.0,1.85,.30,-14),(0,2.1,-1.0,0)): s.add(at(ell(.96,1.22,.94),x,y,z-.2,rz=rz),egg)
for i in range(5):
    a=math.radians(72*i+18);s.add(at(ell(.52,.2,.52),-.1+.72*math.cos(a),.95+.40*math.sin(a),3.75-.6*math.sin(a),rx=60),Mat('P',line='E'))
s.add(at(ball(.38),-.1,1.2,3.85),Mat('O',line='E'))
# --- drawn by hand over the model's pose ---
ART="""
 0 ...............EEEE......EEE...........
 1 .......EEE....EGGMME....EGMME..........
 2 ......EGMME..EGGLLMME..EGGLLME...EEEE..
 3 .....EGGLLME.EGLLGMME.EGGLLMME..EGGMME.
 4 .....EGLLGMMEEGLLGMME.EGLLGMME.EGGLLME.
 5 .....EGLLGMMEEGMMMMME.EGMMMMME.EGLLGME.
 6 .....EGMMMMMEEGLLGMME.EGLLGMMEEGGMMMME.
 7 .....EGLLGGMMEGEEEEME.EGLEEEEEEGLLGMME.
 8 ......ELLGGMMEESSSBEE.EGESSBBEEGLLGMME.
 9 ......EGLGGMMESSSSSBEEEESSSSBBEGLLGMME.
10 ......EGLMMMESSSSSSEESSEESSSBBEGLLGMME.
11 ......EGMLGGESSSSBESSSSBBESSBBBEMMMME..
12 ...EEEEELLGGESSSSBESSSSBBESSBBBELGMME..
13 ..EGGGEEGLGGMESSBESSSSSSBBEBBBELLGMME..
14 .EGGLLGEGLGGMEBBBESSSSSBBBEBBBELLGMME..
15 EGGLLGGEGLLEEOEBBEBSSSBBBBEBBEAELGMME..
16 EGLLGGGGELEOOAAEBEBBBBBBBBEBEAAAEGMEE..
17 EGLLGGGGEEOOAEEEEEEBBBBBBEEEEEAAAEMEE..
18 EGLLGGGGEEOAAEEEEEEBBBBBBEEEEEAAAEGEE..
19 EGLLGGGGGEOOAAEEEEEEBBBBEEEEEAAAAEGME..
20 EGLLGGGGGEOOOOAAEEEEEEEEEEEAAAAAAEGME..
21 EGLLGGGGGMEOOOOOOAOOOOOAOOOAAAAAEGGME..
22 EGLLGGGGGGEAAEOOOOAEOOOOAEAAAAAEEGGME..
23 EGLLGGGGGGMEOOOAEOOOOAEAAAAAEAAAEGGME..
24 EGLLGGGGGGGMEAEOOOOAEOOOAAEAAAAEMGGME..
25 .EMGGGGGGGGGMEAAAEOOOAAEAAAAEAEMGGGME..
26 .EMMGGGGGGGGGMEAAAAEAAAAEAAAAEMGGGME...
27 ..EMMGGGGGGGGGMEEAAEEEEEAAEEEMGGGGME...
28 ...EMMGGGGGGGGGMMEEPPEPPEEMMGGGGMME....
29 ....EMMGGGGGGGGGMEPPPPPPPEGGGGGMME.....
30 .....EMMMGGGGGGGGEPPOOOPPEGGGGMME......
31 ......EEMMMGGGGGGEEPOOOPEEEEEEEEE......
32 ........EEMMMESBSEPPOOOPPEBSSBSBBE.....
33 ..........EEEESBSEPPPPPPPEBSSBSBBE.....
34 .............ESBSSEPPEPPESBSSBSBBE.....
35 .............ESBSSBEESEESSBSSBSBBE.....
36 .............ESBSSBSSSBSSSBSSBSBBE.....
37 ............ESEEEEESSSBSSSEEEEEEBBE....
38 ............ESSSSSEEEEEEEEESSBBBBBE....
39 ............ESSSSSSSSSSSSSSSBBBBBBE....
40 .............EESSSSSSSSSSSSSBBBBEE.....
41 ...............EEEEEEEEEEEEEEEEE.......
"""
if __name__=='__main__': run('P0896',s,40,40,art=ART)
