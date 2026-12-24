"""P1173: a red panda's head and shoulders with big cream cheeks, open eyes and its ringed tail beside the face."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-20,pitch=12)
fur=Mat('AOY',share=(.2,.65,.15),line='E');crm=Mat('ZC',share=(.25,.75),line='Z');dk=Mat('E');eye=Mat('J',line='J')
s.add(ell(2.7,2.3,2.0),fur)
for sx in(-1,1):
    s.add(at(ell(1.0,1.3,.55),sx*2.0,2.0,0,rz=-sx*35),crm);s.add(at(ell(.6,.85,.4),sx*2.0,2.05,.35,rz=-sx*35),dk)
    s.add(at(ell(1.25,.95,.8),sx*1.8,-.85,1.25,rz=sx*18),crm)
    s.add(at(ball(.45),sx*1.0,.1,1.8),eye);s.add(at(ell(.4,.25,.2),sx*1.0,1.0,1.75),crm)
s.add(at(ell(.95,.7,.7),0,-.85,1.85),crm);s.add(at(ell(.35,.25,.25),0,-.5,2.55),eye)
s.add(at(ell(2.2,1.6,1.5),0,-2.8,-.2),Mat('EA',share=(.7,.3),line='E'))
rings=lambda P:np.where(np.mod(P[:,1],1.3)<.55,0,-1)
s.add(tube([(1.5,-3.6,-.5),(3.6,-3,0),(4.2,-.8,0),(3.8,1.2,0)],1.1,.9),Mat('AOY',share=(.25,.6,.15),line='E',pattern=rings,subs=(crm,)))
# --- painted in cells ---
from e2_lib import *
K=.8
p=C(34,34);p.X=p.X/K;p.Y=p.Y/K;X,Y=p.X,p.Y;q=p.put;sh=p.shift
# the tail: thick, curled up beside the face, ringed
path=[(20,35),(29,36),(35,31.5),(36,23),(33.5,15.5),(30,13)]
tail=p.line(path,9.4)
p.rim(tail,'E');q(tail,'O')
def ring(a,b,c):
    m=p.poly([a,b,c[0],c[1]])&tail;return m
rings=p.poly([(27,28),(28,45),(32,45),(30,28)])|p.poly([(28,33.5),(45,27.5),(45,23.5),(27,31)])|p.poly([(27,23),(45,21),(45,17),(27,19.5)])
q(tail&rings,'C')
tip=tail&p.ell(30,12.5,6,4.6);q(tip,'E')
q(tail&~sh(tail,-2,-2)&~tip,'A');q(tail&rings&~sh(tail,-2,-2),'Z')
q(tail&~sh(tail,2,2)&~rings&~tip&(X>30),'Y')
# shoulders and paws
bust=p.ell(16,37,12,8)&(Y<40);p.rim(bust,'E');q(bust,'E')
q(bust&~sh(bust,3,2)&(X<16),'A')
q(p.ell(16,32,5.5,5)&bust,'A')
# ears
def ear(pts,inner):
    e=p.poly(pts,smooth=8);p.rim(e,'E');q(e,'C');q(e&~sh(e,-1,-1),'Z')
    i=p.poly(inner,smooth=8)&e;q(i,'E');q(i&~sh(i,1,1),'A')
ear([(3,13),(2,6),(4,2),(8,2),(13,6),(10,12)],[(5,11),(4.6,6),(6,4.6),(10,7),(9,11)])
ear([(29,13),(30,6),(28,2),(24,2),(19,6),(22,12)],[(27,11),(27.4,6),(26,4.6),(22,7),(23,11)])
# the head with its fluffy cheeks
head=p.poly([(9,7),(16,5.2),(23,7),(28,11),(29.5,17),(29,21),(32,24.5),(27.5,26),(27.5,29),(22,30),(16,31.5),(10,30),(4.5,29),(4.5,26),(0,24.5),(3,21),(2.5,17),(4,11)])
p.rim(head,'E');q(head,'O')
q(p.ell(10.5,10.5,5.2,3.6,-35)&head,'Y')
q(head&~sh(head,-2,-2)&(X>17),'A')
# cheeks, brows, muzzle
for pts in([(0,24.5),(3,21),(4,18),(7,20),(11,22),(12,26),(10,29.6),(4.5,29),(4.5,26)],
           [(32,24.5),(29,21),(28,18),(25,20),(21,22),(20,26),(22,29.6),(27.5,29),(27.5,26)]):
    m=p.poly(pts,smooth=4)&head;q(m,'C');q(m&~sh(m,-1,-2),'Z')
for cx_,a in((9.5,-18),(22.5,18)): q(p.ell(cx_,11.8,3.0,1.8,a),'C')
# the dark tear marks from the eyes down
for pts in([(9.5,18),(10,22),(12,25.5)],[(22.5,18),(22,22),(20,25.5)]): q(p.line(pts,3.2)&head,'A')
mz=p.ell(16,24.6,6.0,4.9)&head;q(mz,'C');q(mz&~sh(mz,-1,-2),'Z')
# eyes
for x in(6,17): p.lay(x,11,".JJJ. JWWJJ JWWJJ JJJJJ .JJJ.")
p.lay(12,18,"JJJJ JWJJ .JJ.")
p.lay(10,21,"J......J .J.JJ.J. ..J..J..")
p.lay(13,23,"PP")
p.lay(4,18,"PP PP");p.lay(22,18,"PP PP")
if 'paint' in sys.argv: out(p,'P1173');sys.exit()
# --- the cells gone over by hand ---
ART="""
 1 ...EEE.............EEE............
 2 ..ECCCEE.........EECCCE...........
 3 .ECCCCCCEE......ECCCCCCE..........
 4 .ECCCCCCCZEEEE.ECCCCCCCZE.........
 5 .ECCAAACEEEOOOEEEECAAACZE.........
 6 .ECCAEEEYYYOOOOOOOEEEECZE.........
 7 .ECCAEYYYYYYOOOOOOOOEECZEEE.......
 8 .ECCEYYYYYYYOOOOOOOOOECZEEEE......
 9 .ECEOYCCCCYYOOOOCCCOOAEZEEEEE.....
10 .EEOOCCCCCYOOOOOCCCCOAAEEEEEEE....
11 ..EOOYCCCYOOOOOOOCCCOAAEEEEEEAE...
12 ..EOOOYJJJOOOOOOOOJJJOAEEEEEOAAE..
13 .EOOOOJWWJJOOOOOOJWWJJAEEEEEOOAE..
14 .EOOOOJWWJJOOOOOOJWWJJAAEOOOOOAE..
15 .EOCOOJJJJJOOOOOOJJJJJAEOOOOOOZZE.
16 .EOCCOAJJJOOOOOOOAJJJCCECCCCCCZZE.
17 .EOCCCAAAOCCCCCCOAACCCCEECCCCCCZE.
18 .ECCCCCAACCCCCCCCAACCCCCECCCCCOAE.
19 EZCCPPCACCCCJJJJZAACCCPPZEYOOOOAAE
20 ZZZCPPCCCCCCJWJJZZCCCZPPZZEOOOOAAE
21 EEECCCCCCCCCCJJZZCCCCZZEEEYOOOOAZE
22 ...ECCCZZZJCCZZZZJCZZZE.EYYOOOZZZE
23 ...EZZZZZZZJZJJZJZZZZZE.EYYCCCZZZE
24 ....EZZZOOOOJPPJAZZZEE..ECCCCCZZE.
25 .....EEEEEOOOOAAEEEEEEEECCCCCOAAE.
26 ....EAAAAAEEEEEEAEEEEOCCCCYOOAAAE.
27 ...EAAAAAAAAAAAAAEEEEECCYYOOAAAAE.
28 ...EAAAAEAAAAAAAAEEEEEECCOOAAAAE..
29 ..EAAAAEEEAAAAAAEEEEEEECCOAAAAE...
30 ..EAAAAEEEEEAAEEEEEEEEECCAAAAE....
31 ..EAAAEEEEEEEEEEEEEEEEEZZAAAE.....
32 ...EAAEEEEEEEEEEEEEEEEEZZAAE......
33 ....EEEEEEEEEEEEEEEEEEZZEEE.......
34 ....................EEEE..........
"""
run('P1173',s,40,40,art=ART)
