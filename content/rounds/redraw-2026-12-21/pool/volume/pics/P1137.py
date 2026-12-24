"""P1137: an enormous round lily pad with an upturned rim and a notch, a plump closed pink bud on its far edge."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
s=Scene(yaw=-14,pitch=48)
R=5.0;NA=28.                                              # the notch opens towards the viewer, a little to the right
def ang(P): return np.degrees(np.arctan2(P[:,0],P[:,2]))
def pad(P):
    q=ln(P[:,[0,2]]);top=.35+.95*np.clip((q-3.9)/1.1,0,1)**2;
    d=np.maximum(np.maximum(q-R-.10*np.minimum(P[:,1],1),P[:,1]-top),-.55-P[:,1]+.35*np.clip((q-3.4)/1.6,0,1))
    c=np.array([.9,0,1.2]);v=P-c;a=(np.degrees(np.arctan2(v[:,0],v[:,2]))-NA);r=ln(v[:,[0,2]]);n=np.where(np.abs(a)<90,r*np.sin(np.radians(17-np.minimum(np.abs(a),90))),-1)
    return np.maximum(d,n)*.55
def veins(P):
    q=ln(P[:,[0,2]]);v=P-np.array([.9,0,1.2]);a=np.degrees(np.arctan2(v[:,0],v[:,2]))-NA;r=ln(v[:,[0,2]]);z=np.full(len(P),-1);top=P[:,1]>.25
    k=np.abs(((a+180)%360)-180);z[top&(k>140)&(r*np.abs(np.sin(np.radians(180-k)))<.26)&(q<4.2)]=0
    for w in(60,102,-60,-102,140,-140):
        d=np.radians((a-w+180)%360-180);z[top&(np.abs(d)<1)&(r*np.abs(np.sin(d))<.13)&(q<4.1)&(r>.9)&(z<0)]=1
    return z
s.add(pad,Mat('MGL',share=(.22,.60,.18),line='D',pattern=veins,subs=(Mat('C',line='C'),Mat('L',line='L'))))
B=dict(x=1.5,y=1.1,z=-3.7,rx=-12,rz=-10)
pet=Mat('RPK',share=(.25,.5,.25),line='R')
def petal(a,w,h,t=.35,lean=0,r=.5):
    """A petal hugging the bud: a flattened egg with a pointed top, turned round the bud by a degrees."""
    def f(P): y=P[:,1]/h;k=np.clip(1-y*.62,.12,1.5);Q=np.stack([P[:,0]/k,P[:,1],P[:,2]/np.maximum(k,.5)],-1);return ell(w,h,t)(Q)*.5
    return at(at(f,0,h*.92,r,rx=lean),0,0,0,ry=a)
bud=lambda f:at(f,**B)
s.add(bud(petal(0,1.55,2.2,1.5,0,0)),pet)
for a_,w_,h_,l_ in((-52,1.15,1.85,-9),(62,1.15,1.85,-9),(5,1.2,1.65,-9)): s.add(bud(petal(a_,w_,h_,.5,l_,1.15)),pet)
for a_ in(-30,38,-95,100): s.add(bud(petal(a_,.95,1.0,.4,-22,1.35)),Mat('MGL',share=(.3,.5,.2),line='M'))
# ---------------------------------------------------------------- the cells, painted on the model's construction
g=C(42,42);X,Y=g.X,g.Y
cx,cy,rx,ry,hh=20.6,23.6,18.6,12.6,4.6
top=g.ell(cx,cy,rx,ry);AP=(22.2,25.0);far=[(AP[0],AP[1]),(22.4,60),(52,60)]
wedge=g.poly([AP,(22.6,42),(41,42)]) if 0 else g.poly([AP,(22.9,44),(38.5,44)])
low=np.zeros_like(top)
for k in range(1,6): low|=g.ell(cx,cy+k*hh/5,rx,ry)
surf=top&~wedge
wall=(low&~top&~wedge)
cutw=np.zeros_like(top)
for k in range(1,6): cutw|=C.shift(surf,0,k)
cutw=cutw&wedge&(low|top)                                                             # the notch's own sides, seen below its edges
body=surf|wall|cutw
g.put(wall,'M');g.put(cutw,'M')
u=(X-cx)/rx
g.put(wall&(u<-.12)&C.shift(top,0,3),'G')
in2=g.ell(cx,cy,rx-1.6,ry-1.4);fl=g.ell(cx+.2,cy+1.5,rx-3.2,ry-2.8)
g.put(surf,'L');g.put(in2&surf,'G');bw=in2&~fl&surf
g.put(bw&((X-cx)*.55+(Y-cy)*.35<0),'M')
g.put(bw&(X>cx+9),'L')
fs=fl&surf;g.put(fs,'G')
def vein(p,k=0,fork=0):
    q=((AP[0]+p[0])/2+k,(AP[1]+p[1])/2-abs(k)*.4);g.put(g.line([AP,q,p],1.1)&fs,'M')
g.put(g.ell(27.2,20.6,9.6,3.0)&(fs|bw),'M')                                           # the bud's shadow
for p,k in(((8,31.6),0),((4.0,24.4),0),((8.0,17.0),.6),((25.2,14.6),0),((36,20.2),0),((35,29),0)): vein(p,k)
mid=g.line([AP,(19.2,19.6),(16.2,14.4)],2.6)&fs;g.put(C.shift(mid,1,1)&fs&~mid,'M');g.put(mid,'C')
g.rim(body,'D')
g.put(C.shift(surf,0,1)&(wall|cutw),'D') if 0 else None
# the bud, leaning to the right, sitting on the far edge
BX,BY=28.6,19.0;an=math.radians(8);ca,sa=math.cos(an),math.sin(an)
def T(p): x,y=p;return (BX+x*ca+y*sa,BY+x*sa-y*ca)
def pet_(pts): return g.poly([T(p) for p in pts],8)
def leafm(x,w,h,lean=0,y0=0): return pet_([(x*.5,y0),(x-w*.62,y0+h*.12),(x-w,y0+h*.40),(x-w*.60+lean*.6,y0+h*.76),(x+lean,y0+h),(x+w*.60+lean*.6,y0+h*.76),(x+w,y0+h*.40),(x+w*.62,y0+h*.12)])
def petal_(m,li,dk):
    g.rim(m,'R');g.put(m,'P');g.put(m&li,'K');g.put(m&dk,'R')
no=X<0
petal_(leafm(0,5.6,18.2),X<BX+2.0,X>BX+5.4)
petal_(leafm(4.6,4.6,14.6,.8),no,X>BX+9.0)
petal_(leafm(-4.4,4.6,15.0,-.6),X<BX-4.2,no)
m=leafm(.2,5.4,13.6,0,-.6);petal_(m,m&(X<BX-.2)&~(~C.shift(m,2,0)&(Y<8)),(X>BX+4.6)&(Y>8))
for q,k in(([(-1.6,-1.4),(-6.6,-.2),(-8.6,3.6),(-8.8,8.4),(-6.2,5.8),(-4.0,2.4)],0),([(1.6,-1.4),(6.6,-.2),(8.6,3.6),(9.4,8.4),(6.4,5.8),(4.0,2.4)],1)):
    m=pet_(q);g.rim(m,'D');g.put(m,'G');g.put(m&C.shift(~m,0,-1),'M');g.put(m&~C.shift(m,0,1),'L')
# ---------------------------------------------------------------- the cells above gone over by hand
ART="""
 0 .............................RR........
 1 ............................RKPR.......
 2 .......................RR..RKKPPR......
 3 ......................RPPRRKKKPPR......
 4 .....................RKPPPRKKKPPRRR....
 5 .....................RKPPPRKKRPPRPPR...
 6 ....................RKKPPPPRRPRPRPPPR..
 7 ....................RKKPPPRKPPPRRPPPR..
 8 ....................RKKPPRKKPPPPRPPPRR.
 9 ....................DKKPPRKWKPPPRRPPRR.
10 ..............DDDDDDLDKPRKWWKPPPPRPPRR.
11 ...........DDDLLLLLDGLDRRKWWKPPPPRRPPRD
12 ........DDDLLLLLLMMDGGDRKKWKPPPPPRRPDLD
13 .......DLLLLMMMMMMMDGGLDKKWKPPPPPRRDLGD
14 .....DDLLLMMMMMMMMMDGGGDKKKKPPPPRRDLGMD
15 ....DLLLMMMMMMMMMGGDGGGLDKKPPPPPRDLGGMD
16 ...DLLMMMMMMGGGCCCGDMGGGDKKPPPPRDLGGMD.
17 ..DLLMMMMMGGGGGCCCMDMGGGLDKPPPPRDLGGMD.
18 ..DLMMMMGMMGGGGGCCCMDMGGGDKPPPRDLGGMDD.
19 .DLLMMMGGGGMMMGGGCCCMDMMGLDPPRDLGGMDLD.
20 .DLMMMGGGGGGGMMGGCCCMMDDMMDDDDLMMMDMLLD
21 DLLMMGGGGGGGGGGMMMCCCMMMDDDMMDDDDDMLLLD
22 DLLMMGGGGGGGGGGGGMCCCMMMMMMMMMMMMMGLLLD
23 DLLMMGGGGGGGGGGGGGMCCCMGMMMMMGGGGGGLLLD
24 DLLMMMMMMMMMMMMMMMMCCCMMGGGGGGGGGGGLLLD
25 DLLMGGGGGGGGGGGGGGGMCMMMMGGGGGGGGGGLLLD
26 DLLMMGGGGGGGGGGGGMMMMMGGMMMMGGGGGGGLLLD
27 DGLLMGGGGGGGGGGMMGGGGMMGGGGMMMMGGGGLLMD
28 DGLLMGGGGGGGMMMGGGGGGMMMGGGGGGGMMMLLLMD
29 DGGLLMGGGGMMGGGGGGGGGMMMMGGGGGGGGGLLMMD
30 DGGGLLMGMMGGGGGGGGGGGDMMMMGGGGGGGLLMMMD
31 .DGGGLLLMGGGGGGGGGGGGDMMMMMGGGGLLLMMMMD
32 .DMGGGLLLMGGGGGGGGGGGDDMMMMMGGLLLMMMMD.
33 ..DMGGGGLLLLGGGGGGGGGGDDMMMMLLLMMMMMD..
34 ..DMMGGGGGLLLLLGGGGGGGD.DMMMMMMMMMMMD..
35 ...DMMGGGGGGGLLLLLLLLLD..DMMMMMMMMMD...
36 ....DDMMGGGGGGGGGMMMMMD...DMMMMMMMD....
37 ......DMMMGGGGGGGMMMMMD....DMMMMDD.....
38 .......DDMMMMGGGGMMMMMD.....DMDD.......
39 .........DDMMMMMMMMMMMD.....DD.........
40 ...........DDDDDMMMMMMD................
41 ................DDDDDD.................
"""
if __name__=='__main__': run('P1137',s,40,40,art=ART)

# after this script the lime rim was turned leaf green by hand in the json (it read as a slice of lime)
