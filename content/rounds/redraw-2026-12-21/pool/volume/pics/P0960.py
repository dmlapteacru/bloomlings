"""P0960: a big blue glass prism on a cream stand: a thick golden beam goes in, three pink petals come out as a fan."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-30,pitch=15)
def ray(P):
    r=np.full(len(P),-1);t=(P[:,0]+1.2)/2.2;c=2.0-.06*t;r[(P[:,2]>1.02)&(np.abs(P[:,1]-c)<.24+.20*t)]=0;return r
light=Mat('YC',share=(.3,.7),line='Y')
glass=Mat('NBS',share=(.3,.36,.34),line='N',pattern=ray,subs=(light,))
stand=Mat('AZC',share=(.2,.35,.45),line='A')
gold=Mat('YC',share=(.55,.45),line='A')
pink=Mat('FPK',share=(.2,.55,.25),line='F')
s.add(at(plate([(-2.15,-1.6),(2.15,-1.6),(0,2.2)],1.1,.1),0,1.9,0),glass)
s.add(at(box(2.6,.32,1.55,.16),0,0,0),stand)
s.add(at(box(2.2,.3,1.25,.12),0,-.5,0),stand)
s.add(cap((-3.95,1.15,.4),(-1.0,2.0,.4),.46,.42),gold)
M=s.cam().T                                      # the fan lies in the viewer's plane
O=np.array([1.2,2.05,.1])
def petal(a,l=3.0,w=.74,dz=0):
    U=math.radians(a);d=M@np.array([math.cos(U),math.sin(U),.12]);n=M@np.array([-math.sin(U),math.cos(U),0]);k=np.cross(d,n)
    def f(P):
        q=P-O-dz*k;u=q@d;v=q@n;t=q@k;x=np.clip(u/l,0,1);r=w*np.sin(np.pi*np.clip(x,.02,.98)**1.6)**.8+.12
        b=ln(np.stack([np.maximum(np.abs(v)-r+.25,0),t*1.6],-1))-.3;return np.maximum(b*.7,np.maximum(-u,u-l)*.8)
    return f
for a,z in((52,0),(-46,0),(3,.25)): s.add(petal(a,dz=z),pink)
ART=None
run('P0960',s,40,36,art=ART)
