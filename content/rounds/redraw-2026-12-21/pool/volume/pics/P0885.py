"""P0885: a blue hiking boot walks over a cream path and leaves flowers for footprints."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
s=Scene(yaw=20,pitch=24)
blue=Mat('NBS',share=(.30,.56,.14),line='N',gloss=.1);navy=Mat('N',line='N');sole=Mat('EA',share=(.55,.45),line='E');lace=Mat('Y',line='A',small=True);cuff=Mat('ZC',share=(.35,.65),line='E')
B=dict(x=1.2,y=.62,z=0,rz=-9)
def b(f,m): s.add(at(f,**B),m)
foot=melt(.7,at(ell(1.55,1.12,1.35),2.35,1.05,0),at(ell(1.6,1.15,1.2),.7,1.35,0),at(ell(1.35,1.3,1.25),-1.0,1.2,0),cap((-1.0,1.6,0),(-1.15,4.3,0),1.3,1.4))
hole=at(cyl(1.02,1.0,.1),-1.2,5.2,0,rz=3)
b(cut(both(foot,lambda P:.45-P[:,1],at(cyl(9,3.4,.0),0,1.9,0)),hole),blue)
b(at(torus(1.28,.36,'y'),-1.18,4.75,0,rz=3),cuff)
pts=[(-2.35,-.2),(-2.3,-.95),(-1.5,-1.3),(0,-1.2),(1.5,-1.35),(2.9,-1.45),(3.8,-.95),(4.1,0),(3.8,.95),(2.9,1.45),(1.5,1.35),(0,1.2),(-1.5,1.3),(-2.3,.95)]
sl=at(plate(pts,.42,.15),0,.25,0,rx=90)
b(cut(sl,*[at(box(.2,.25,3),x,-.2,0) for x in(-1.5,-.7,.35,1.2,2.05,2.9)],at(box(.35,.45,3,.1),-.2,-.1,0)),sole)
for i in range(4):
    t=i/3;b(tube([(.15+1.25*t,3.75-1.45*t,-.95),(.45+1.3*t,4.0-1.42*t,0),(.15+1.25*t,3.75-1.45*t,.95)],.17),lace)
# the path
path=[(-6.0,.6),(-5.2,-.8),(-3,-1.7),(0,-2.0),(3,-2.0),(5.2,-1.4),(5.9,0),(5.2,1.5),(3,2.2),(0,2.6),(-2.5,3.6),(-4.8,3.5),(-6.0,2.2)]
s.add(at(plate(path,.35,.2),0,-.55,.6,rx=90),Mat('AZC',share=(.12,.2,.68),line='A'))
def flower(x,z,m,c,r=1.):
    for i in range(6):
        a=math.radians(i*60+15);s.add(at(ell(.62*r,.2,.46*r),x+.72*r*math.cos(a),-.05,z+.72*r*math.sin(a),ry=-math.degrees(a)),m)
    s.add(at(ell(.45*r,.32,.45*r),x,.05,z),c)
yel=Mat('AY',share=(.4,.6),line='E')
flower(-2.35,.0,Mat('RP',share=(.25,.75),line='R'),yel,1.15)
flower(-3.2,2.6,Mat('AY',share=(.25,.75),line='A'),Mat('R',line='R'),1.2)
flower(-4.6,.55,Mat('ER',share=(.25,.75),line='E'),yel,1.1)
if __name__=='__main__': run('P0885',s,40,36)
