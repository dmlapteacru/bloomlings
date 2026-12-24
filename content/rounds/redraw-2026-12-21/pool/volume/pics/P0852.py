"""P0852: a sagging woven bridge between two wooden thread spools, a big needle lying in front."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=20,pitch=28)
wood=Mat('AZC',share=(.34,.5,.16),line='E');hole=Mat('E',line='E')
def rings(per,ax=1): 
    return lambda P:np.where(np.mod(P[:,ax]/per,1)<.3,0,-1)
pk=Mat('RP',share=(.33,.67),line='E',pattern=rings(.42),subs=(Mat('R',line='E'),))
bl=Mat('NBS',share=(.25,.58,.17),line='N',pattern=rings(.42),subs=(Mat('N',line='N'),))
D=2.95;R=1.55
for sx,m in((-1,pk),(1,bl)):
    x=sx*D
    s.add(at(cyl(1.18,1.65,.15),x,1.95,0),m)
    s.add(at(cyl(R,.30,.14),x,.30,0),wood)
    s.add(cut(at(cyl(R,.30,.14),x,3.6,0),at(cyl(.46,.6),x,3.8,0)),wood)
    s.add(at(cyl(.47,.1),x,3.55,0),hole)
L=D-.55;W=1.3;SAG=.85;Q=D-R+.12
yc=lambda x:4.06-SAG*np.clip(1-(x/Q)**2,0,None)
def deck(P):
    x=P[:,0];dy=np.abs(P[:,1]-yc(x));sl=2*SAG*np.abs(x)/Q**2*(np.abs(x)<Q);k=1/np.sqrt(1+sl*sl)
    return np.max([dy*k-.13,np.abs(P[:,2])-W,np.abs(x)-L],0)*.9
def weave(P):
    a=np.floor((P[:,0]+L)/(2*L)*9).astype(int);b=np.floor((P[:,2]+W)/(2*W)*4).astype(int)
    r=np.where((a+b)%2==0,0,-1);return r
dk=Mat('RP',share=(.2,.8),line='E',pattern=weave,subs=(Mat('NB',share=(.2,.8),line='N'),))
s.add(deck,dk)
st=Mat('SW',share=(.5,.5),line='N')
nd=dict(x=.95,y=.28,z=3.1,ry=10)
s.add(cut(at(cap((-3.1,0,0),(2.0,0,0),.10,.40),**nd),at(ell(.55,1.2,.15),2.75,.28,2.80,ry=10)),st)
# The model gave the view; the spools, the runner and the needle were built in cells on its geometry (set11_p852.py) and gone over by hand here.
ART="""
 1 ..............................EEEEEEEEE....
 2 ............................EEEWWWWWWWWEE..
 3 .....EEEEEEEEEEE...........EESBEZZZZZZZZZE.
 4 ...EEWWWWWWWEBBBEE........EESSBEZEEEZZZZZE.
 5 ..EWWWZZZZZZEBBBNNEE.....EESSKPEEEEEEZZZZE.
 6 .EWWZZZEEEEZEPPPNNNNEEEEESSSKKPEZAAAZZZZZE.
 7 .EWZZZEEEEEEEPPPRRNNNBBBBSSKKKBEZZZZZZZAAE.
 8 .EWZZZZAAAAZEPBBRRRRNBBBBKKKKKBEZZZZAAAAAE.
 9 .EZZZZZZZZZZEPPPRRRRRPPPPKKSKKPEZZZZAAAAE..
10 .EZWWWZZZZZZEPPPRRNNRPPPPKSKKSBEAAAAAAEEN..
11 ..EAWWWZZZZAEBBBRRRRRPBBPKKKSSBEEEEEEENNN..
12 ...EAAAAAAAAEBBBNNRRRPPPPKKSSNNESBBBBNNNN..
13 ...EEEEEEEEEENNNNNNNRPPPPSSSNEEBBNNNNNNNN..
14 ...ERKKPPPPPREEENNNNNBBBBSSNEBBSSBBBBNNNN..
15 ...EPPPRRRRRRRE.EENNNBBBBNNENBBSSBBBBNNNN..
16 ...EPKKPPPPPRRE...EENNNNNEE.NBBBBNNNNNNNN..
17 ...ERKKPPPPPRREEEEE.EEEEE...NBBSSBBBBNNNN..
18 ...EPPPRRRRRREKKKKPE........NBBSSBBBBNNNN..
19 ...EPKKPPPPPREPPPPKPE......ENBBBBNNNNNNNNE.
20 ...ERKKPPPPPRREEEEKPE.....EZNBBSSBBBBNNNAE.
21 ...EPPPRRRRRRRE..EKPPE....EZZNNSSBBBBNNAAE.
22 ..EEPKKPPPPPRREE..EKPE....EZZZANNNNNNNAAAE.
23 .EZERKKPPPPPRREAE.EKPPENN.EZZWWZAAAAAAAAAE.
24 .EZAEPPRRRRRREAAE.NWKPWWWNNNAAWWZZZZAAAAAE.
25 .EZZAEEEEEEEEAAAE.NSWKPNNWWWNNAAAAAAAAAEE..
26 .EZWWZAAAAAAAAAAE.NSSNNNNNWWWWNNNEEEEEE....
27 ..EAWWWZZZZAAAAE...NSSSSSSSSWWWWWNNN.......
28 ...EAAAZZZZAAAE.....NNNNSSSSSSSSWWWWNNN....
29 ....EEEAAAAEEE..........NNNNNNSSSSSSWWWNN..
30 .......EEEE...................NNNNNNSSSWWN.
31 ....................................NNNNN..
"""
if __name__=='__main__': run('P0852',s,40,38,art=ART)
