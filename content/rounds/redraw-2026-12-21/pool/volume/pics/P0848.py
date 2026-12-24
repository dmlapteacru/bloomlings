"""P0848: a half peeled banana strikes from a violet storm cloud as its lightning."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
peel=Mat('AOY',at=(.36,.55),line='E');fruit=Mat('ZC',at=(.45,),line='E');tip=Mat('E',line='E')
cloud=Mat('NVH',at=(.36,.68),line='N');rain=Mat('NBS',at=(.35,.7),line='N',gloss=.2)
s=Scene(yaw=-18,pitch=10)
s.add(melt(.3,*[at(ell(a,b,c),x,y,z) for x,y,z,a,b,c in((0,3.2,0,2.6,1.0,1.3),(-1.0,4.1,0,1.35,1.25,1.2),(.9,4.3,-.1,1.3,1.2,1.1),(-2.4,3.4,.1,1.1,.95,1.0),(2.4,3.5,0,1.15,1.0,1.0))]),cloud)
V=sys.argv[-1] if sys.argv[-1] in 'AB' else 'A'
if V=='A':
    s.add(cap((.7,3.0,.3),(.2,1.0,.4),.75,.8),fruit)
    s.add(melt(.25,cap((.35,.9,.4),(-1.2,-.9,.4),.9,.75),cap((-1.2,-.9,.4),(.75,-1.1,.4),.55,.6),cap((.75,-1.1,.4),(-.9,-3.5,.4),.75,.3)),peel)
    s.add(tube([(.8,1.2,.5),(1.9,1.5,.6),(2.6,.7,.6),(2.7,-.2,.5)],.5,.25),peel)
    s.add(tube([(-.3,1.0,.7),(-1.4,1.4,.9),(-2.2,.8,.9),(-2.5,-.1,.8)],.5,.25),peel)
    s.add(cap((-.9,-3.5,.4),(-1.1,-3.9,.4),.28,.25),tip)
else:
    s.add(melt(.2,cap((1.0,3.0,.3),(-.9,.9,.4),.8,.8),cap((-.9,.9,.4),(1.1,.8,.4),.6,.65)),peel)
    s.add(cap((1.0,.6,.4),(-.6,-3.2,.5),.72,.42),fruit)
    s.add(tube([(1.0,.8,.6),(1.9,.7,.7),(2.7,.0,.6),(2.9,-.9,.5)],.5,.22),peel)
    s.add(tube([(.6,.6,.9),(-.4,.1,1.2),(-1.4,-.5,1.0),(-1.7,-1.4,.8)],.5,.22),peel)
def dr(x,y,r): return melt(.3,at(ball(r),x,y,.3),cap((x,y,.3),(x+.12,y+r*2.3,.3),r*.62,r*.2))
s.add(dr(-2.7,-2.2,.55),rain);s.add(dr(2.6,-2.4,.55),rain)
ART=None
if __name__=='__main__': run('P0848',s,36,40,art=ART)
