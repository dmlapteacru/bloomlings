"""P1146: a small white delivery scooter with a red front, a blue seat and a big gold parcel box behind."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
ART=None
s=Scene(yaw=26,pitch=14)
cr=Mat('XW',share=(.28,.72),line='D',up=.1);red=Mat('ERP',share=(.16,.70,.14),line='E');seat=Mat('NB',share=(.4,.6),line='N');bx=Mat('OY',share=(.42,.58),line='A');tape=Mat('A',line='A');tyre=Mat('D',line='D');hub=Mat('XW',share=(.4,.6),line='D',small=True);bar=Mat('D',line='D');lamp=Mat('Y',line='E',small=True)
for x in(-2.15,1.95):
    s.add(at(cyl(1.02,.40,.24,axis='z'),x,.0,0),tyre);s.add(at(cyl(.46,.10,.05,axis='z'),x,0,.40),hub)
# the front: the mudguard, the shield, the lamp's head, the bar
s.add(at(cut(cyl(1.28,.56,.25,axis='z'),at(box(3,1.2,3),0,-1.05,0,rz=14)),-2.15,.0,0),cr)
s.add(at(box(.36,1.40,.98,.34),-1.62,1.85,0,rz=-14),red)
s.add(at(box(.16,1.25,.78,.14),-1.26,1.72,0,rz=-14),cr)
s.add(at(ell(.60,.56,.62),-1.32,3.35,0),red);s.add(at(ell(.22,.38,.38),-1.86,3.38,0),lamp)
s.add(cap((-1.0,3.72,-1.25),(-1.0,3.72,1.25),.21),bar)
# the floor and the back
s.add(melt(.35,at(box(1.5,.26,.78,.2),-.1,.32,0),at(ell(1.50,1.25,.95),1.80,.95,0),at(box(.45,.7,.75,.3),.75,1.2,0)),cr)
s.add(at(box(1.05,.34,.74,.30),.70,2.12,0),seat)
s.add(at(box(1.10,.14,.80,.10),2.35,2.10,0),bar)
s.add(at(box(1.22,1.12,1.10,.14),2.45,3.30,0),bx)
s.add(at(box(.24,1.15,1.13,.10),2.45,3.30,0),tape)
if __name__=='__main__': run('P1146',s,40,38,art=ART)
