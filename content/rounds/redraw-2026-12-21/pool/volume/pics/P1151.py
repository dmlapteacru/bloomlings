"""P1151: an open round compact, turned three-quarter: the mirror in the lid, the purple powder in the base, a gold hinge."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-32,pitch=33)
_add=s.add;s.add=lambda f,m:_add(at(f,y=-2.2,s=.8),m)                              # into the field of view
pink=Mat('RPK',share=(.27,.58,.15),line='R');cream=Mat('ZC',share=(.3,.7),line='A');gold=Mat('AOY',share=(.2,.35,.45),line='A')
pow_=Mat('VH',share=(.45,.55),line='V');glass=Mat('BSW',share=(.2,.6,.2),line='B')
s.add(at(cut(cyl(3,.62,.38),at(cyl(2.52,.3,.05),0,.55,0)),0,0,0),pink)
s.add(at(cut(cyl(2.55,.12,.04),at(cyl(1.98,.3),0,.2,0)),0,.36,0),cream)
s.add(at(torus(1.95,.12,axis='y'),0,.44,0),gold)
s.add(at(turned([(1.9,0),(1.9,.2),(1.2,.34),(.1,.4)],.05),0,.1,0),pow_)
LX=-14;L=dict(x=0,y=.72,z=-2.95,rx=LX)
def lid(f,x=0,y=0,z=0): return at(at(f,x,y+3.0,z),**L)
s.add(lid(cut(cyl(3,.42,.30,axis='z'),at(cyl(2.52,.3,axis='z'),0,0,.42))),pink)
s.add(lid(cut(cyl(2.55,.10,.04,axis='z'),at(cyl(2.15,.3,axis='z'),0,0,0)),z=.26),cream)
s.add(lid(cyl(2.2,.08,axis='z'),z=.16),glass)
s.add(at(cyl(.36,.95,.12,axis='x'),0,.72,-3.0),gold)
s.add(at(box(.5,.34,.2,.14),0,.1,3.0),gold)
if __name__=='__main__': run('P1151',s,38,40)
