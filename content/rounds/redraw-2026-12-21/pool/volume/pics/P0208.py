"""P0208: Kolobok, a round loaf with a smile and three scored cuts on its crust, on a tree stump with rings."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
cutm=Mat('ZC',share=(.35,.65),line='A');crust=Mat('AO',share=(.4,.6),line='A')
R=2.6;C=np.array([0,3.0,.15]);LOC=local(*C,rx=0,ry=0,rz=0)
def pat(P):
    q=LOC(P)/R;r=np.full(len(P),-1)
    # three cuts running over the crown, front to back, a little slanted
    for k in(-.42,0,.42):
        u=q[:,0]-k-.18*(q[:,2]-.3);w=np.abs(u);n=(q[:,1]>.40)&(q[:,2]>-.2)
        t=np.clip((q[:,1]-.52)/.35,0,1)
        r[n&(w<.12)&(q[:,1]>.52)]=1
        r[n&(w<.075)&(q[:,1]>.60)]=0
    return r
bun=Mat('AOY',share=(.12,.30,.58),line='E',pattern=pat,subs=(cutm,crust))
def rings(P):
    d=np.hypot(P[:,0],P[:,2]);r=np.full(len(P),-1);t=P[:,1]>.5
    r[t&(d<2.38)]=0;r[t&(np.abs(d-1.95)<.13)]=1
    return r
wood=Mat('ZC',share=(.35,.65),line='A');ring=Mat('A',line='A')
def bark(P):
    r=rings(P);a=np.degrees(np.arctan2(P[:,0],P[:,2]));return r
stump=Mat('EA',share=(.35,.65),line='E',pattern=bark,subs=(wood,ring))
eye=Mat('J',line='J');cheek=Mat('P',line='P');mouth=Mat('E',line='E')
grass=Mat('MG',share=(.35,.65),line='M')
s=Scene(yaw=-20,pitch=18)
s.add(at(ell(R,R*.95,R),*C),bun)
S0=turned([(2.75,-1.6),(2.6,-1.1),(2.5,.3),(2.55,.62)],.10)
roots=[cap((2.2*math.sin(math.radians(a)),-.9,2.2*math.cos(math.radians(a))),(2.95*math.sin(math.radians(a)),-1.5,2.95*math.cos(math.radians(a))),.5,.36) for a in(-70,-12,48,110,200)]
s.add(melt(.5,S0,*roots),stump)
for sx in(-1,1):
    v=np.array([sx*.37,.2,.92]);v/=ln(v);p=C+v*R*.97
    s.add(at(ell(.36,.50,.22),*p,ry=sx*21,rx=-6),eye)
    v=np.array([sx*.68,-.1,.72]);v/=ln(v);p=C+v*R*.95
    s.add(at(ell(.42,.30,.18),*p,ry=sx*43,rx=8),cheek)
# --- painted in cells after the model: the loaf a true circle, its tones crescents of the same light ---
from set01 import P,finish
p=P(42,44);X,Y=p.X,p.Y
bx,by,br=20.5,14.6,13.3
# the stump first, the loaf stands on it
tx,ty=20.5,29.2
top=p.ell(tx,ty,13.6,5.4)
side=p.poly([(6.9,29.2),(34.1,29.2),(34.4,33),(35.8,35.8),(39,38),(38.4,40),(35,40.2),(31.8,39.8),(28.6,41.2),(24.6,41.3),(21.6,40.4),(17.6,41.4),(13.4,41.4),(10.6,40),(6.4,40.3),(2.6,40),(2,38.4),(5.2,36),(6.6,33)])
st=side|top
p.put(st,'A')
p.put(st&(X>27.5+.35*(Y-32))&~top,'E')
for pts,w,c in ((((8.4,33.),(8.2,35),(5.4,38.4)),1.9,'Z'),(((13.4,35.8),(13.2,37.5),(12.2,39.9)),1.9,'Z'),(((19.6,36.4),(19.6,38),(18.6,40.4)),1.3,'Z'),
                (((10.9,34.4),(10.7,37),(8.8,40)),1.1,'E'),(((16.6,35.8),(16.6,38),(15.6,41)),1.1,'E'),(((22.8,35.8),(23,38),(22.6,41)),1.1,'E'),
                (((29.8,34.8),(30.2,37),(31.4,40)),1.6,'A'),(((33,33),(33.6,35.6),(36.6,38.6)),1.6,'A')):
    p.put(p.line(pts,w),c,on=st&~top)
face=p.ell(tx,ty-.3,12.8,4.6)
p.put(top,'A');p.put(face,'C');r1=p.ell(tx,ty-.3,10.3,3.3);p.put(r1&~p.ell(tx,ty-.3,9.3,2.5),'A')
sh=p.ell(bx+3.2,28.6,11.4,3.5)&face;p.put(sh&(p.g=='C'),'Z')
p.put(p.ell(bx+.8,27.2,7.6,1.9)&face,'E')
p.rim(st,'E')
# the loaf
b=p.ell(bx,by,br,br)
p.put(b,'Y');p.put(b&~p.ell(bx-3.1,by-3.2,br+.3,br+.3),'O');p.put(b&~p.ell(bx-3.6,by-4.2,br+2.7,br+2.7),'A')
p.rim(b,'E')
# three slanting cuts over the crown: the crumb shows in them, the crust curls up along their lower side
for x,y in ((13.9,7.3),(20.0,5.5),(26.5,6.6)):
    k=(x-20)/14;a=np.array((x+1.8+k,y-2.8));c=np.array((x-1.8+k*.4,y+2.5));mid=(a+c)/2+np.array((-.5,-.2))
    p.put(p.shift(p.poly([a,mid+(1.7,.9),c,mid-(1.5,.9)],smooth=6),1,1),'A',on=b)
    p.put(p.poly([a+(.2,-.2),mid+(1.7,1.),c+(-.2,.3),mid-(1.6,1.)],smooth=6),'C',on=b)
# the face, turned a little to the left
for ex in(12.,22.): p.lay(int(ex)-2,13,""".JJJ.
JCCJJ
JCCJJ
JJJJJ
JJJCJ
.JJJ.""")
p.lay(12,20,"""E........E
EEEEEEEEEE
.EPPPPPPE.
..EPPPPE..
...EEEE...""")
p.lay(7,18,".PP .PPP .PP");p.lay(25,18,".PPP. PPPPP .PPP.")
# a sprig on the stump's side and grass at its foot
p.lay(28,29,"""......MMMM.
.....MGGGGM
.MMMMGGGMGM
MGGGMGMMGM.
MGMGGMGGM..
.MGMMMMM...
..MMM......
...MM......""")
p.lay(0,35,"""...M...
..MGM..
M.MGMMM
GMMGMGG
GGMGGGM
MGGGGMM
MMGGMM.""")
finish('P0208',s,p,34,39)
