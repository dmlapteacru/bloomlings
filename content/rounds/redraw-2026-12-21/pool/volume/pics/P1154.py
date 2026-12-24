"""P1154: two thick half slices of pink grapefruit, one leaning on the other."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-24,pitch=12)
def half(R,h): return both(cyl(R,h,.15,axis='z'),lambda P:P[:,1]-.15)
peel=Mat('OY',share=(.4,.6),line='E');pith=Mat('C',line='E');fl=Mat('RP',share=(.6,.4),line='R')
def slice_(**k):
    s.add(at(half(4.2,.85),**k),peel);s.add(at(both(cyl(3.8,.95,.1,axis='z'),lambda P:P[:,1]-.17),**k),pith)
    for i in range(4):
        a0=math.radians(180+45*i+5);a1=math.radians(180+45*(i+1)-5);p=[(.35*math.cos((a0+a1)/2),.35*math.sin((a0+a1)/2)-.15)]+[(3.3*math.cos(a0+(a1-a0)*t),3.3*math.sin(a0+(a1-a0)*t)) for t in np.linspace(0,1,7)]
        s.add(at(at(plate(p,1.05,.12)),**k),fl)
slice_(x=1.2,y=2.0,z=-1.4,rz=38);slice_(x=-.8,y=.3,z=.9,rz=-14)
if __name__=='__main__': run('P1154',s,32,30)
