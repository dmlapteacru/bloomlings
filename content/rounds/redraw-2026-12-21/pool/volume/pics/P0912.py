"""P0912: a little ram whose body is three balls of cream yarn, big golden curled horns, a pink face, blue hooves."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-24,pitch=13)
st=Mat('A',line='E')
def wound(c,A,w=.30,t=.17):
    """Strands: planes across the axis of the patch the point is in."""
    A=[np.array(a,float)/np.linalg.norm(a) for a in A]
    def f(P):
        q=P-np.array(c);n=q/np.maximum(ln(q),1e-6)[:,None];r=np.full(len(P),-1);u=n@A[0];v=n@A[1]
        a=np.where(np.abs(v)<.34,1,0);z=np.where(a==1,v,u);r[np.abs(((z/w)%1)-.5)<t]=0;r[(np.abs(np.abs(v)-.34)<.03)]=0;return r
    return f
B=[((-1.35,2.05,.55),1.62,[(.5,1,.1),(1,-.6,.2)]),((1.65,2.05,.15),1.72,[(.2,1,.4),(1,-.2,.5)]),((.45,3.75,-.45),1.62,[(1,.5,0),(-.4,1,.3)])]
for c,r,A in B: s.add(at(ball(r),*c),Mat('AZC',share=(.12,.30,.58),line='E',pattern=wound(c,A),subs=(st,)))
s.add(at(ball(.55),3.45,2.6,-.2),Mat('ZC',share=(.4,.6),line='E'))
leg=Mat('PK',share=(.4,.6),line='E');hoof=Mat('NB',share=(.45,.55),line='N')
for x,z in((-1.9,1.2),(-.4,1.2),(1.1,1.0),(2.5,.6)):
    s.add(cap((x,1.2,z),(x,.3,z),.48,.46),leg);s.add(at(cone(.68,.58,.40,.14),x,-.05,z+.06),hoof)
H=(-1.75,3.05,2.1)
face=Mat('PK',share=(.32,.68),line='E')
s.add(melt(.3,at(ell(1.22,1.25,1.0),*H),at(ell(.98,.74,.74),H[0]-.05,H[1]-.66,H[2]+.62)),face)
s.add(join(*[at(ball(r),H[0]+x,H[1]+y,H[2]+z) for x,y,z,r in((0,1.2,.1,.72),(-.68,1.0,.1,.55),(.68,1.0,.1,.55),(0,.9,.6,.52))]),Mat('ZC',share=(.35,.65),line='E'))
horn=Mat('AOY',share=(.22,.38,.40),line='E')
for q in(-1,1):
    c=[];n=9
    for i in range(n):
        t=i/(n-1);a=math.radians(120-t*400);R=1.12*(1-.62*t);c.append((H[0]+q*(1.72+R*math.cos(a)*1),H[1]+.45+R*math.sin(a),H[2]-.45+.75*t))
    s.add(tube(c,.52,.28,n=30),horn)
    s.add(at(ell(.28,.38,.14),H[0]+q*.56,H[1]+.05,H[2]+.92,ry=q*22),Mat('J'))
if __name__=='__main__': run('P0912',s,40,38)
