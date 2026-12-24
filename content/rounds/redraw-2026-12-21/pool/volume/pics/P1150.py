"""P1150: a plump artichoke, three tiers of thick pointed scales, a purple heart opening at the top, a short cream stalk."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
s=Scene(yaw=-14,pitch=20)
def leaf(w,h,t,r=.16):
    """A pointed thick scale, w half wide, h half high, bulging to +z."""
    R=(w*w+h*h)/(2*w);d=R-w
    def f(P):
        a=np.hypot(P[:,0]-d,P[:,1])-R;b=np.hypot(P[:,0]+d,P[:,1])-R;q=np.maximum(a,b)+r
        z=np.abs(P[:,2]+.10*(P[:,1])**2/h+.18*P[:,0]**2/w)-t+r
        e=np.stack([q,z],-1);return (np.minimum(e.max(-1),0)+ln(np.maximum(e,0))-r)*.85
    return f
A,BB=3.05,3.0
def put(th,phi,w,h,t,mat,lean=0,out=0.):
    """A scale on the body's ellipsoid, th round (0 the front), phi up from the equator."""
    a,b=math.radians(th),math.radians(phi);r=A*math.cos(b)+out;y=BB*math.sin(b)
    s.add(at(leaf(w,h,t),r*math.sin(a),y,r*math.cos(a),rx=-(phi*.78+lean),ry=th),mat)
g1=Mat('MGL',share=(.30,.52,.18),line='M');g2=Mat('MGL',share=(.38,.52,.10),line='M');g3=Mat('MGL',share=(.26,.50,.24),line='M')
v=Mat('VH',share=(.55,.45),line='V');core=Mat('M',line='M')
s.add(ell(2.72,2.75,2.72),core)
s.add(at(cone(.85,1.05,1.0,.2),0,-3.35,0),Mat('AZC',share=(.25,.35,.40),line='E'))
for i in range(5): put(i*72+36-360,-38,1.5,1.55,.36,g3,lean=4,out=.12)
for i in range(6): put(i*60,-8,1.6,1.75,.36,g1,lean=2,out=.05)
for i in range(6): put(i*60+30,22,1.5,1.7,.34,g2,lean=-4,out=0.)
for i in range(5): put(i*72,50,1.15,1.45,.30,v,lean=-14,out=-.10)
s.add(at(ell(1.0,1.5,1.0),0,2.7,0),v)
if __name__=='__main__': run('P1150',s,35,38)
