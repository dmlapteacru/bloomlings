"""P0910: a wicker picnic basket, a rope ladder rises out of it to one plump cloud."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-16,pitch=24)
wick=Mat('EAY',share=(.24,.50,.26),line='E');dk=Mat('E',line='E');rope=Mat('ZC',share=(.3,.7),line='E');rung=Mat('AY',share=(.3,.7),line='E')
cl=Mat('SW',share=(.3,.7),line='B');red=Mat('RW',share=(.5,.5),line='E')
def st(f,k): return lambda P:f(P*np.array([1/k,1,1]))*.8
K=1.4
s.add(cut(at(st(cone(1.95,2.45,1.5,.25),K),0,1.5,0),at(st(cyl(2.1,1.0),K),0,3.0,0)),wick)
s.add(at(st(cyl(2.1,.1),K),0,2.2,0),dk)
s.add(at(st(torus(2.38,.3,'y'),K),0,2.95,0),wick)
def clo(P): q=at(st(cone(2.05,2.72,1.35,.1),K),0,1.95,0)(P);return np.maximum(q,at(plate([(-2.0,1.4),(2.0,1.4),(0,-1.5)],9,.1),-1.0,2.0,0)(P)*.9)
s.add(both(clo,lambda P:-P[:,2]),red)
for x in(-.95,.95): s.add(tube([(x,2.2,0),(x+.15,4.0,-.1),(x-.1,6.0,-.1),(x+.1,8.3,-.1)],.2),rope)
for y in(3.9,5.1,6.3): s.add(cap((-1.15,y,0),(1.2,y,0),.22),rung)
s.add(melt(.5,at(ell(1.5,1.2,1.1),0,9.0,0),at(ell(1.35,.95,1.0),-1.75,8.5,0),at(ell(1.45,1.0,1.0),1.8,8.55,0),at(ell(2.9,.62,.9),0,8.05,0)),cl)
s.parts=[(at(f,0,-4.6,0),m,k) for f,m,k in s.parts]
ART=None
if __name__=='__main__': run('P0910',s,34,41,art=ART)
