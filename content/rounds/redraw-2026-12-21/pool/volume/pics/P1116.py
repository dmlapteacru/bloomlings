"""P1116: a chubby red scissor lift: two thick golden crosses, a blue platform, big dark wheels."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-26,pitch=16)
red=Mat('ERP',share=(.24,.62,.14),line='E');yel=Mat('OY',share=(.38,.62),line='A');dk=Mat('AO',share=(.4,.6),line='A');blu=Mat('NBS',share=(.3,.5,.2),line='N')
tyre=Mat('JDX',share=(.3,.5,.2),line='J');hub=Mat('XW',share=(.4,.6),line='D');pin=Mat('D',line='D',small=True)
s.add(at(box(2.7,.72,1.25,.4),0,-2.4,0),red)
s.add(at(box(2.0,.2,1.0,.1),0,-1.7,0),Mat('ER',share=(.5,.5),line='E'))
for x in(-1.6,1.6):
    for z in(-1.1,1.1): s.add(at(cyl(.95,.38,.2,'z'),x,-2.95,z),tyre)
    s.add(at(cyl(.46,.12,.08,'z'),x,-2.95,1.48),hub)
s.add(at(ball(.3),2.6,-2.2,.7),Mat('Y',line='A'));
Y0,Y1,Y2=-1.45,.15,1.75;X=1.75;z=.35
for a,b in((Y0,Y1),(Y1,Y2)):
    s.add(at(box(math.hypot(X,(b-a)/2),.27,.26,.12),0,(a+b)/2,z-.3,rz=-math.degrees(math.atan2(b-a,2*X))),dk)
    s.add(at(box(math.hypot(X,(b-a)/2),.27,.26,.12),0,(a+b)/2,z+.3,rz=math.degrees(math.atan2(b-a,2*X))),yel)
    s.add(at(cyl(.2,.1,.05,'z'),0,(a+b)/2,z+.6),pin)
s.add(at(box(2.85,.42,1.35,.25),0,2.25,0),blu)
if __name__=='__main__': run('P1116',s,36,38)
