"""P0390: a small wooden harp whose three strings are golden ears of wheat with big grains."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from set07 import smooth
wood=Mat('EAZ',share=(.26,.58,.16),line='E');wood2=Mat('EAZ',share=(.26,.58,.16),line='E')
grain=Mat('OYC',share=(.30,.50,.20),line='A');stalk=Mat('OY',share=(.4,.6),line='A')
s=Scene(yaw=16,pitch=9)
s.add(tube([(-1.9,-3.5,0),(-3.05,-2.2,0),(-3.75,-.4,0),(-3.8,1.5,0),(-3.45,3.0,0)],.48,.48),wood)
s.add(tube([(-3.55,3.2,0),(-2.4,3.6,0),(-.9,3.2,0),(.8,2.85,0),(2.6,3.2,0),(4.1,3.65,0)],.48,.56),wood)
s.add(at(ball(.82),-3.6,3.35,0),wood)
s.add(tube([(4.05,3.45,0),(3.45,1.0,0),(1.85,-1.6,0),(-1.3,-3.7,0)],.52,.86),wood2)
s.add(at(box(1.8,.36,1.0,.25),-1.25,-4.35,0),wood)
def ear(x,top,n,low):
    s.add(cap((x,top,0),(x,low,0),.17,.17),stalk)
    for i in range(n):
        y=top-.75-i*.62
        for sx in(-1,1): s.add(at(ell(.27,.46,.27),x+sx*.30,y,.12,rz=-sx*24),grain)
    s.add(at(ell(.25,.46,.25),x,top-.35,.15),grain)
if 'frame' not in sys.argv: ear(-2.15,3.0,5,-3.0);ear(-.35,2.6,5,-2.6);ear(1.5,2.4,3,-.9)
ART=None
if __name__=='__main__': run('P0390',s,41,39,art=ART)
