"""P1143: a black lamb's portrait, a white woolly fringe, broad ears, a red neckerchief."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-20,pitch=10)
dark=Mat('JDX',share=(.24,.62,.14),line='J');wool=Mat('XZCW',share=(.10,.24,.36,.30),line='E');red=Mat('ERP',share=(.2,.6,.2),line='E')
eye=Mat('W',line='J');pup=Mat('J');pk=Mat('RP',share=(.4,.6),line='J')
# the wool behind the face and the chest
cur=[(-1.75,.6,-.5,.85),(1.75,.6,-.5,.85),(-1.9,-.5,-.6,.8),(1.9,-.5,-.6,.8),(-1.5,-1.5,-.6,.8),(1.5,-1.5,-.6,.8),(0,0,-.9,2.1)]
s.add(melt(.18,*[at(ball(r),x,y,z) for x,y,z,r in cur]),wool)
# the face
s.add(melt(.5,at(ell(1.62,1.72,1.35),0,0,.25),at(ell(1.18,.86,.95),0,-1.0,1.0)),dark)
# the cap and the fringe
cap_=[(0,2.15,.1,.95),(-.95,1.9,.3,.82),(.95,1.9,.3,.82),(-1.5,1.35,.35,.62),(1.5,1.35,.35,.62),(-.55,1.45,1.05,.62),(.45,1.35,1.12,.66),(0,1.75,.9,.7)]
s.add(melt(.14,*[at(ball(r),x,y,z) for x,y,z,r in cap_]),wool)
for q in(-1,1):
    f=dict(x=q*2.45,y=.45,z=.1,rz=q*-22,ry=q*-16)
    s.add(at(ell(1.12,.60,.34),**f),dark);s.add(at(ell(.78,.34,.2),f['x']+q*.02,f['y']-.02,f['z']+.22,rz=f['rz'],ry=f['ry']),pk)
    s.add(at(ell(.56,.66,.30),q*.68,.20,1.42,ry=q*18),eye);s.add(at(ell(.32,.42,.2),q*.60,.14,1.66,ry=q*14),pup)
s.add(at(ell(.42,.27,.25),0,-.72,1.92),pk)
# the neckerchief
s.add(at(torus(1.55,.36,axis='y'),0,-2.15,0,rx=8),red)
s.add(at(plate([(-1.6,.35),(1.6,.35),(0,-1.55)],.22,.18),0,-2.25,1.45,rx=-10),red)
if __name__=='__main__': run('P1143',s,33,33)
