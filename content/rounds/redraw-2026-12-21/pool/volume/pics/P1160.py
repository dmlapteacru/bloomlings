"""P1160: a cut half of red cabbage, its cream folded layers facing us, on two broad green leaves."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-24,pitch=12)
vio=Mat('NVH',share=(.3,.55,.15),line='N');crm=Mat('ZC',share=(.25,.75),line='Z');gr=Mat('MGL',share=(.35,.5,.15),line='M')
s.add(cut(ell(3.2,3.1,2.6),at(box(5,5,4),0,0,4.4)),vio)
def bands(P):
    d=np.hypot(P[:,0]*1.05,P[:,1]+1.9);return np.where((np.mod(d,1.3)<.45)&(P[:,2]>.3),0,-1)
s.add(at(cyl(2.75,.15,.05,axis='z'),0,0,.45),Mat('NV',line='N',pattern=bands,subs=(crm,)))
for sx in(-1,1): s.add(at(ell(2.6,1.2,1.2),sx*1.9,-2.5,.5,rz=sx*28),gr)
# --- painted in cells ---
from e2_lib import *
p=C(42,42);X,Y=p.X,p.Y;q=p.put;sh=p.shift
# back leaves peeping at the sides
for sx in(-1,1):
    c=20.5
    lf=p.poly([(c+sx*9,21),(c+sx*14,17.5),(c+sx*19,19),(c+sx*19.5,25),(c+sx*17,31),(c+sx*10,34),(c+sx*3,32)],smooth=8)
    p.rim(lf,'M');q(lf,'G' if sx<0 else 'M')
    if sx>0: q(lf&sh(lf,1,1)&sh(lf,3,3),'G')
    q(p.line([(c+sx*9,31),(c+sx*14,26),(c+sx*16.8,21)],1.6),'L' if sx<0 else 'G',on=lf)
# the head: the outer skin, turned, showing at the right
head=p.ell(21.5,18.3,15.4,15.6);p.rim(head,'N');q(head,'V')
q(p.line([(23,4.6),(29,7),(33,12),(34.6,18)],2.2)&head,'H')
# the cut face
face=p.ell(18.8,19.2,13.4,14.6)&head;p.rim(face&head,'N',out=False);q(face&~p.grow(~face),'V')
q(p.ell(11,11.5,5,7,40)&face&~p.grow(~face),'H')
inner=face&~p.grow(~face)
# three folded layers, arches over the heart, then the heart itself
def band(pts,w):
    m=p.line(pts,w)&inner;q(m,'C');q(m&~sh(m,-1,-1),'Z');return m
band([(8.2,27),(7.6,18),(10,12),(14.5,9.6),(18,8.4),(22,9.4),(26.5,8.8),(29.3,13),(29.8,20),(28,27)],2.0)
band([(12.5,28),(11.6,20.5),(13.6,15.3),(17.3,14.6),(20,13),(23.5,14.8),(25.6,18),(25,24.5),(23.8,28)],2.0)
band([(16.4,27),(15.8,22),(17.2,19.4),(19.3,20.2),(21.6,18.6),(22,22),(21.4,27)],1.9)
core=p.poly([(14.5,33.8),(16.6,28),(18,23),(20,23),(21.2,28),(23.5,33.8)])&face
q(core,'C');q(core&~sh(core,-2,0),'Z')
for pts in([(17.5,30),(13,27),(10,24)],[(20,30),(25,27),(27,23)]): q(p.line(pts,1.5)&inner,'C')
# front leaves hugging the foot
def leaf(pts,mid,col,lit,litm):
    m=p.poly(pts,smooth=8);p.rim(m,'M');q(m,col);q(m&~sh(m,-2,-2),'M');q(p.line(mid,1.7)&m&~p.grow(~m),lit)
    q(m&~sh(m,2,2)&litm,lit)
leaf([(1.5,25),(8,26),(14,29.5),(19.5,36),(13,39),(6,37),(2.5,32)],[(4.5,28),(10,31.5),(16,35.5)],'G','L',Y<33)
leaf([(38,23.5),(33,26),(26,29),(19.5,36),(25,39.3),(33,37),(37,31)],[(35,27),(29,31.5),(23,35.5)],'G','L',(X<0))
if 'paint' in sys.argv: out(p,'P1160');sys.exit()
# --- the cells gone over by hand ---
ART="""
 1 .................NNNNNNNNN...............
 2 ..............NNNVVVVVVVVVNNN............
 3 .............NVVVVVVVVHHHHVVVN...........
 4 ...........NNVNNNNNNNNNHHHHHHVNN.........
 5 ..........NVNNHHVVVVVVVNNHHHHHVVN........
 6 .........NVNHHHHHCCVVVVVVNNVHHHVVN.......
 7 .........NNHHHCCZZCCCCCCCCCNVHHHVN.......
 8 ........NNHHCCZZZVVZZZZZZZCCNVHHHVN......
 9 .......NNHCZZZZHHVVVVVVVVVVCZNVHHVVN.....
10 .......NNCZZHHHHHVVVVVVVVVVVCNVHHHVN.....
11 ......NNCZZHHHHHVVVCCCVVVVVVCZNVHHVVN....
12 ......NNCZHHHHHHVCZZCCCVVVVVCZNVHHHVN....
13 ......NNZZHHHCCCCZZVVZCCCVVVVCNVVHHVN....
14 .....NNCZHHHCZZZZZVVVVVCCZVVVCZNVHHVVN...
15 ....MNNCZHHHZZVVVVVVVVVVCCVVVCZNVHHVVN...
16 ..MMGNNCZHHCZVVVVVVVVVVVCCZVVCZNVHHHVNM..
17 .MGGGNNCZVVCZVVVVCVVCCZVVCZVVCZNVVHHVNMM.
18 MGGGGNNCZVVCZVVVZCCCCCZVVCZVVCZNVVVVVNMMM
19 MGGLGNNCZVVCZVVCZVZZCCZVVZZVVCZNVVVVVNGGM
20 MGGLLNNCZVVCZVVCZVVVVCZVCZVVVZZNVVVVVNGGM
21 MGGGLGNNZVVCZVVCZVVVVCZVCZCCCZVNVVVVNMGGM
22 MGGGLLNNZCCCZVVCZVZZVCZVCZCCCZVNVVVMMMMGM
23 MMMMMMMNZCCCZVVCZVZZVCZVCZCVZZNVVVMGMMMGM
24 MLLLLLLMMVCCZVVCZCCZZZZVZCCCZVNVMMGGMMMGM
25 MLLLLLLLLMMCCCVCZCCZZZVCCCVCZMMMGGLLMMMGM
26 MLLGLGGGGLLMMCCVZCCZZZVCCCVMMGGGGLLLMMMM.
27 MLLGLLLGGGGLLMCCCCCZZCCCZMMGGGGGLLGMMMMM.
28 .MLGGLLLGGGGGLMCCCCCCCCVMGGGGGLLLGGMMMGM.
29 .MLGGGGLLLGGGGGMCCCCCZVMGGGGGLLLGGMMMMM..
30 .MLLGGGGLLLLGGGGMCCCCZMGGGGGLLGGGGMMMM...
31 ..MLGGGGGGLLLGGGGMCCCMGGGGLLLGGGGMMMM....
32 ..MGGGGGGGGLLLLGGMMCMGGGLLLLGGGGGMMMM....
33 ...MGGGGGGGGGLLLGMMMGGGLLLGGGGGGMMMM.....
34 ...MMGGGGGGGGGLLLMMMGGLLLGGGGGMMMMMM.....
35 ....MMMGGGGGGGMMMMMMGGGGGGGGMMMMMMM......
36 .....MMMMMMMMMMMMMMMMMMMMMMMMMMMMM.......
37 .......MMMMMMMMMMM..MMMMMMMMMMMM.........
38 .........MMMMMMM......MMMMMMMM...........
"""
run('P1160',s,40,40,art=ART)
