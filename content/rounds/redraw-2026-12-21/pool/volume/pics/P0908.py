"""P0908: a plump blue toaster turned three quarters, two big maple leaves popping out of its slots like toast."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-30,pitch=24)
blue=Mat('NBSW',share=(.30,.48,.19,.03),line='N',gloss=.08);dk=Mat('N',line='N');cr=Mat('ZC',share=(.3,.7),line='E');red=Mat('ERO',share=(.2,.6,.2),line='E')
sl=[at(box(2.35,1.2,.36,.12),0,4.2,z) for z in(-.78,.78)]
s.add(cut(at(box(3.1,1.95,2.0,1.0),0,2.35,0),*sl),blue)
for z in(-.78,.78): s.add(at(box(2.35,.1,.36),0,3.5,z),dk)
for x in(-2.2,2.2):
    for z in(-1.25,1.25): s.add(at(cyl(.42,.35,.12),x,.2,z),Mat('E',line='E'))
s.add(at(box(.12,1.05,.22,.1),3.08,2.55,.35),dk)
s.add(at(box(.5,.36,.75,.25),3.55,3.0,.35),red)
s.add(at(cyl(.5,.3,.12,'z'),-1.9,1.35,2.05),cr)
h=[(0,2.3),(.36,1.5),(.78,1.75),(.64,.8),(1.1,1.22),(1.25,.9),(2.0,1.0),(1.62,.48),(1.85,.2),(.95,-.35),(1.05,-.72),(.14,-.6),(.14,-1.5)]
leaf=[p for p in h]+[(-a,b) for a,b in reversed(h[1:])]
def L(k): return plate([(a*k,b*k) for a,b in leaf],.2,.1)
s.add(at(L(1.18),1.15,5.35,-.78,rz=-9),Mat('ERO',share=(.2,.6,.2),line='E'))
s.add(at(L(1.18),-1.15,5.0,.78,rz=9),Mat('AOY',share=(.2,.55,.25),line='E'))
ART=None
if __name__=='__main__': run('P0908',s,40,40,art=ART)
