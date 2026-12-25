"""P0961: a banana peel slung as a hammock between two posts, a pink pillow in it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=24)
wd=Mat('EAZ',share=(.3,.5,.2),line='E');yl=Mat('AOY',share=(.12,.28,.60),line='E');pl=Mat('ZC',share=(.3,.7),line='A');br=Mat('EA',line='E');pk=Mat('RPK',share=(.25,.55,.2),line='E')
for q in(-1,1):
    s.add(cap((q*4.7,-3.6,0),(q*4.7,2.6,0),.55),wd);s.add(at(ball(.8),q*4.7,2.9,0),wd)
# the peel: a sagging shell, its cross-section half a pipe
def sag(x): return -1.9*np.cos(np.clip(x/3.9,-1,1)*np.pi/2)**1.0
def shell(P):
    x,y,z=P[:,0],P[:,1]-1.3,P[:,2];w=1.75*np.sqrt(np.clip(1-(x/4.1)**2,.02,1));c=sag(x)*1.35+.0
    r=np.hypot(z,(y-c-w*.15)*1.05);d=np.abs(r-w)-.16;d=np.maximum(d,y-c-w*.35);return np.maximum(d,np.abs(x)-4.0)*.55
def inn(P):
    x,y,z=P[:,0],P[:,1]-1.3,P[:,2];w=1.75*np.sqrt(np.clip(1-(x/4.1)**2,.02,1));c=sag(x)*1.35;return np.where(np.hypot(z,(y-c-w*.15)*1.05)<w,0,-1)
yl.pattern=inn;yl.subs=[pl];s.add(shell,yl)
def flap(x,w,l,y): return at(plate([(-w,0),(w,0),(w*.75,-l*.5),(0,-l),(-w*.75,-l*.5)],.16,.1),x,y,1.62,rx=4)
for x,w,l,y in((-1.95,.8,1.9,.35),(0,.9,2.3,-.35),(1.95,.8,1.9,.35)): s.add(flap(x,w,l,y),pl)
s.add(tube([(-3.7,1.0,0),(-4.3,1.7,0),(-4.7,1.9,.3)],.42,.3),br);s.add(tube([(3.7,1.0,0),(4.3,1.7,0),(4.7,1.9,.3)],.3,.3),br)
s.add(at(box(1.35,.95,.5,.45),-.7,.35,-.3,rz=-14,rx=-32),pk)
ART="""
 0 ..EEE...............................EEE..
 1 .EZZZE.............................EZZZE.
 2 EZZZZZE...........................EZZZZZE
 3 EZZZAAE...........................EZZZAAE
 4 EZZAAAE......EE..........EE.......EZZAAAE
 5 .EEEEE......EPPEEEEEEEEEEPRE.......EEEEE.
 6 EZZZZZEE....EPPPPPPPPPPPPPRE......EEAAAE.
 7 EZZZAZZZE....EPCCCCPPPPPPRE......EAAAAAE.
 8 EZAAAAAZZE...EPCCPPPPPPPRRE.....EAAAAAAE.
 9 .EAAAAAAAEE..EPPPPPPPPPPRRE...EEAAAAAAEE.
10 .EEEAAAAZZZEEEPPPPPPPPPPRREEEEZZZAAAEEAE.
11 .EZAEAYAAZZZZEPPPPPPPPPRRREZZZZZAAOEZAAE.
12 .EZAAEYYAACCEPPPPPPPPPRRRRRECCCAAOOEZAAE.
13 .EZAAEEYYAACEPPEEEEEEEEEERRECCAAYOEEZAAE.
14 .EZAAEEYYYAACEECCCCCCCCCCEECCAAYOOEEZAAE.
15 .EZAAEEYYYYYACCCCCCCCCCCCCCCAYYYOOEEZAAE.
16 .EZAAE.EYYYYYAACCCCCCCCCCCAAYYYYOE.EZAAE.
17 .EZAAE.EYAAYYYYAAACCCCCAAAYYYYYOOE.EZAAE.
18 .EZAAE.EYYAYYYYYYYAAAAAYYYYYYYOOOE.EZAAE.
19 .EZAAE.EEYYYYYYYCYYYYYYOOYYYYYOOEE.EZAAE.
20 .EZAAE..EEYYYYYCYYYYYYYYOOYYYOOEE..EZAAE.
21 .EZAAE..EEOYYYYCYYYYYYYYOOYYOOOEE..EZAAE.
22 .EZAAE..ECEOOYECYYYYYYYYOOEOOOEOE..EZAAE.
23 .EZAAE..ECYEOOOECYYAAYYOOEOOOEOOE..EZAAE.
24 .EZAAE..ECYYEEOECYYYAYYOOEOEEYOOE..EZAAE.
25 .EZAAE..ECYYYYEECYYYYYYOOEEYYYOOE..EZAAE.
26 .EZAAE..ECYYAYOOECYYYYYOOEYYYYOOE..EZAAE.
27 .EZAAE..ECYAAYOOECYYYYOOECYYYYOOE..EZAAE.
28 .EZAAE..ECYYYOOEECYYYYOOEECYYYOOE..EZAAE.
29 .EZAAE..ECYYOOE..ECYYYOOE.ECYYOOE..EZAAE.
30 .EZAAE..ECOOEE...ECYYOOE...EECOOE..EZAAE.
31 .EZAAE.ECOOE.....ECYYOOE.....ECOOE.EZAAE.
32 .EZAAE.ECOE.......ECYOOE......ECOE.EZAAE.
33 ..EEE...EE........ECOOE........EE...EEE..
34 ...................ECOE..................
35 ...................ECE...................
36 ....................E....................
"""
if __name__=='__main__': run('P0961',s,40,34,art=ART)
