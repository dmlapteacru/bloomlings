"""P0880: an open brown leather travel bag; in its lid's lining a blue mountain, in it a green hill with one big daisy."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
ART=None
s=Scene(yaw=-24,pitch=20)
lea=Mat('EA',share=(.30,.70),line='E');rim=Mat('EY',share=(.25,.75),line='E')
sky=Mat('S',line='E');mou=Mat('NB',share=(.45,.55),line='N');snow=Mat('W',line='N')
hill=Mat('MGL',share=(.25,.52,.23),line='M');pet=Mat('SW',share=(.18,.82),line='M');eye=Mat('Y',line='A',small=True);gold=Mat('AY',share=(.3,.7),line='E',small=True);hand=Mat('AY',share=(.4,.6),line='E')
# the base: an open box
BC=(0,-1.35,.25)
s.add(at(cut(box(2.75,1.0,1.55,.30),at(box(2.45,1.0,1.25,.15),0,.45,0)),*BC),lea)
# the lid, leaning back
L=dict(x=0,y=1.05,z=-1.75,rx=-12)
s.add(at(cut(box(2.75,1.75,.42,.30),at(box(2.40,1.40,.30,.12),0,0,.35)),**L),lea)
s.add(at(at(box(2.42,1.42,.06),0,0,.05),**L),sky)
big=[(-1.75,-1.4),(.05,1.15),(1.8,-1.4)];sm=[(.3,-1.4),(1.45,.35),(2.4,-.75),(2.4,-1.4)];sl=[(-2.4,-1.4),(-2.4,-.3),(-1.9,.15),(-.9,-1.4)]
s.add(at(at(plate(sl,.10),0,0,.12),**L),mou);s.add(at(at(plate(sm,.10),0,0,.12),**L),mou)
s.add(at(at(plate(big,.14),0,0,.18),**L),mou)
s.add(at(at(plate([(-.62,.18),(.05,1.15),(.72,.18),(.42,.42),(.18,.02),(-.10,.42),(-.32,.08)],.17),0,0,.19),**L),snow)
# the hill
s.add(melt(.5,at(ell(2.45,1.25,1.25),-.05,-.70,.2),at(ell(1.45,1.1,1.05),-.95,-.15,.15)),hill)
# the daisy
D=(1.0,.42,1.05);R0=dict(x=D[0],y=D[1],z=D[2],rx=-14,ry=16)
def petals(n=9,r=1.12):
    f=[]
    for i in range(n):
        a=2*math.pi*(i+.25)/n;c,q=math.cos(a),math.sin(a);f.append(at(ell(.46,.30,.14),c*.66*r,q*.66*r,0,rz=math.degrees(a)))
    return join(*f)
s.add(at(petals(),**R0),pet);s.add(at(ell(.38,.38,.24),*D[:2],D[2]+.12,rx=-14,ry=16),eye)
# the lock and the handle on the front
F=BC[2]+1.55
s.add(at(box(.36,.34,.12,.08),0,-.72,F+.05),gold)
s.add(tube([(-.95,-1.35,F),(-.90,-1.35,F+.30),(-.70,-1.88,F+.38),(0,-1.98,F+.40),(.70,-1.88,F+.38),(.90,-1.35,F+.30),(.95,-1.35,F)],.19),hand)
if __name__=='__main__': run('P0880',s,40,40,art=ART)
