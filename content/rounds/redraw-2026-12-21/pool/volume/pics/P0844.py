"""P0844: an aubergine flying as an airship: the blunt end is the nose, the calyx its tail, a cream cabin with two blue windows under it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from set07 import smooth
TILT=-9                                                            # the nose (left, towards the viewer) a little up
L=local(0,1.35,0,rz=TILT)
def pat(P):
    q=L(P);a=np.degrees(np.arctan2(q[:,1],q[:,2]))                  # round the long axis, 0 towards the viewer
    r=np.full(len(P),-1);tooth=np.abs(((a+20)%72)/36-1)             # six pointed sepals
    r[q[:,0]>2.7-1.9*tooth**1.1]=0
    for x in(-1.75,.35): r[(np.abs(q[:,0]-x)<.15)]=1
    return r
green=Mat('MG',share=(.30,.70),line='M');strap=Mat('ZC',share=(.35,.65),line='A',small=True)
aub=Mat('JVHW',share=(.09,.66,.21,.04),line='J',pattern=pat,subs=(green,strap))
fin=Mat('MG',share=(.45,.55),line='M');stem=Mat('MG',share=(.45,.55),line='M')
cab=Mat('ZC',share=(.35,.65),line='A');keel=Mat('A',line='A');glass=Mat('B',line='B');rim=Mat('A',line='A')
s=Scene(yaw=26,pitch=13)
def onbody(f,**k): return at(at(f,**k),0,1.35,0,rz=TILT)
# the body turned round x: nose at -x
prof=smooth([(.75,-3.2),(1.35,-2.0),(1.78,-.6),(2.12,.9),(2.05,2.1),(1.5,3.0),(.75,3.42),(.05,3.52)])
s.add(onbody(turned(prof,.0),rz=90),aub)
s.add(onbody(tube([(3.0,0,0),(3.7,.05,0),(4.25,.35,.05)],.42,.36)),stem)
F=[(-.9,0),(-.35,1.0),(.75,1.75),(1.2,1.7),(1.05,.8),(.75,0)]
for a in(0,95,180): s.add(onbody(at(plate(F,.25,.2),0,.72,0),x=2.65,rx=a),fin)
s.add(at(box(1.5,.72,.85,.36),-.35,-1.42,.1),cab);s.add(at(box(1.3,.26,.7,.2),-.35,-2.18,.1),keel)
for x in(-1.05,.35): s.add(at(cyl(.46,.10,.05,axis='z'),x,-1.42,.95),rim);s.add(at(cyl(.33,.10,.05,axis='z'),x,-1.42,1.03),glass)
ART=None
if __name__=='__main__': run('P0844',s,40,40,art=ART)
