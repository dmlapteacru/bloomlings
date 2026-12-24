"""P1121: a small arch of seven coloured stones on two brown feet, seen a little from the side."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
red=Mat('ERP',at=(.40,.80),line='E');gold=Mat('AYC',at=(.40,.86),line='E');green=Mat('MGL',at=(.40,.80),line='E');blue=Mat('NBS',at=(.40,.80),line='E');foot=Mat('EAZ',at=(.42,.80),line='E')
s=Scene(yaw=-30,pitch=15)
RI,RO,D=1.75,3.55,1.15;CY=2.2
def block(a,b,gap=1.0,n=5):
    A=[math.radians(a+gap+(b-a-2*gap)*i/n) for i in range(n+1)];return at(plate([(-RO*math.cos(t),RO*math.sin(t)) for t in A]+[(-RI*math.cos(t),RI*math.sin(t)) for t in A[::-1]],D,.22),0,CY,0)
C=[gold,green,red,blue,gold,green,red]
s.add(at(box(.9,.62,D,.2),-2.65,CY-.66,0),C[0]);s.add(at(box(.9,.62,D,.2),2.65,CY-.66,0),C[6])
for i in range(5): s.add(block(36*i,36*i+36),C[i+1])
for sx in(-1,1): s.add(at(box(1.25,.62,D+.3,.2),sx*2.65,.3,0),foot)
ART=None
if __name__=='__main__': run('P1121',s,39,38,art=ART)
