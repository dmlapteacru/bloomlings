"""P1168: a squat little horned toad, its wide face looking out of a hood made of one big leaf."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=16,pitch=12)
skin=Mat('AZC',share=(.27,.6,.13),line='E');bel=Mat('ZC',share=(.25,.75),line='A');leaf=Mat('MGL',share=(.27,.52,.21),line='M');horn=Mat('ZC',share=(.3,.7),line='E')
s.add(at(ell(2.45,1.75,2.0),0,1.6,0),skin)
s.add(at(ell(1.7,1.35,1.2),0,1.45,1.15),bel)
for x in(-1,1):
    s.add(at(ell(1.05,1.35,1.5),x*2.35,1.25,.1,rz=x*-12),skin)
    s.add(at(ell(.95,.36,.75),x*2.5,.32,1.5),skin)
    s.add(cap((x*1.35,1.7,1.7),(x*1.15,.45,2.3),.42,.42),skin);s.add(at(ell(.7,.3,.5),x*1.2,.3,2.55),skin)
s.add(at(ell(2.6,1.45,1.9),0,3.75,.45),skin)
for x in(-1,1):
    s.add(at(ball(.98),x*1.45,4.95,1.0),skin);s.add(at(ball(.72),x*1.5,5.02,1.42),Mat('Y',line='E'));s.add(at(ell(.42,.5,.3),x*1.5,5.0,1.98),Mat('J',line='J'))
    s.add(cap((x*1.5,5.85,1.1),(x*1.8,6.75,1.0),.36,.12),horn)
hood=melt(.5,at(ell(3.2,2.95,2.4),0,4.1,-.5),at(cone(1.2,.12,1.2),0,7.4,-.7,rx=-14))
s.add(cut(hood,lambda P:.55-P[:,2]+0*P[:,0],) if 0 else both(cut(hood,at(ell(2.75,2.5,3.2),0,3.9,.6)),lambda P:P[:,2]-1.0,lambda P:1.9-P[:,1]),leaf)
s.parts=[(at(f,0,-3.75,0),m,k) for f,m,k in s.parts]
ART=None
if __name__=='__main__': run('P1168',s,33,33,art=ART)
