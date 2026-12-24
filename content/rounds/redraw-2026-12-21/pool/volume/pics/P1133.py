"""P1133: a smiling meerkat standing upright: a big face with dark eye patches, small low ears, two paws on its chest."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set18_ed import *
HD=dict(x=-.25,y=5.0,z=.6,ry=-8);L=local(**HD)
cr=Mat('ZC',share=(.25,.75),line='E');pat=Mat('E',line='E')
def hp(P):
    q=L(P);r=np.full(len(P),-1);a=np.abs(q[:,0])
    r[(q[:,2]>.3)&(q[:,1]<-.35)&(a<1.5)]=0
    r[(((a-1.02)/.78)**2+((q[:,1]-.12)/.72)**2<1)&(q[:,2]>.2)]=1
    return r
fur=Mat('AZC',share=(.25,.63,.12),line='E')
hd=Mat('AZC',share=(.25,.63,.12),line='E',pattern=hp,subs=(cr,pat))
def bp(P): return np.where((((P[:,0]+.1)/.95)**2+((P[:,1]-1.6)/1.75)**2<1)&(P[:,2]>.2),0,-1)
s=Scene(yaw=-14,pitch=10)
s.add(at(melt(.5,ell(2.25,1.7,1.65),at(ell(1.15,.85,1.1),0,-.62,1.25)),**HD),hd)
s.add(melt(.6,at(ell(1.45,1.5,1.2),0,2.2,0),at(ell(1.7,1.35,1.4),0,1.0,0)),Mat('AZC',share=(.25,.63,.12),line='E',pattern=bp,subs=(cr,)))
for k in(-1,1):
    s.add(at(at(ell(.62,.7,.3),k*2.15,.25,-.3,ry=k*25),**HD),Mat('EA',share=(.6,.4),line='E'))
    s.add(at(at(ell(.42,.5,.25),k*.98,.12,1.5,ry=k*24),**HD),Mat('J',line='J'))
    s.add(melt(.2,cap((k*1.35,3.0,.4),(k*1.45,2.0,1.0),.45,.42),cap((k*1.45,2.0,1.0),(k*.5,2.35,1.55),.42,.36)),fur)
    s.add(at(ell(.42,.36,.36),k*.42,2.4,1.65),Mat('EA',share=(.4,.6),line='E'))
    s.add(at(ell(.72,.34,.95),k*.85,-.15,.9,ry=k*14),fur)
s.add(at(at(ell(.42,.3,.3),0,-.35,2.35),**HD),Mat('J',line='J'))
s.add(tube([(1.2,.3,-.6),(2.4,.2,-.8),(3.0,1.2,-.9),(2.9,2.2,-.9)],.42,.26),Mat('AZ',share=(.4,.6),line='E'))
lower(s,3.2)
if __name__=='__main__': run('P1133',s,28,34)
