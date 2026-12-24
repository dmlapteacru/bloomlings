"""P1139: a plump pink waist bag with a blue zipped pocket and a purple strap looped above it."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
ART=None
s=Scene(yaw=20,pitch=20)
pink=Mat('RPK',share=(.22,.60,.18),line='R');blue=Mat('NBS',share=(.24,.64,.12),line='N');gold=Mat('Y',line='E');pull=Mat('OY',share=(.35,.65),line='E',small=True);strap=Mat('VH',share=(.5,.5),line='V');buck=Mat('D',line='D')
def bend(f,k): # bends the bag round the hip: x far from the middle goes back
    return lambda P:f(np.stack([P[:,0],P[:,1],P[:,2]+k*P[:,0]**2],-1))*.8
def smooth(p,n=8):
    p=[np.array(q,float) for q in p];c=[]
    for i in range(len(p)):
        a,b,d,e=p[i-1],p[i],p[(i+1)%len(p)],p[(i+2)%len(p)]
        for t in np.linspace(0,1,n,endpoint=False): c.append(.5*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t**3))
    return c
body=smooth([(-2.3,1.35),(0,1.45),(2.3,1.35),(2.95,.75),(2.45,-.75),(1.25,-1.75),(-1.25,-1.75),(-2.45,-.75),(-2.95,.75)],5)
s.add(bend(plate(body,1.25,.95),.09),pink)
pk=smooth([(-1.7,.35),(0,.40),(1.7,.35),(1.95,-.1),(1.55,-.95),(.7,-1.45),(-.7,-1.45),(-1.55,-.95),(-1.95,-.1)],4)
s.add(bend(at(plate(pk,.62,.45),0,-.05,1.05),.09),blue)
s.add(bend(at(box(1.85,.17,.40,.15),0,.47,1.15),.09),gold)
s.add(bend(join(at(box(.22,.55,.14,.12),-1.05,-.12,1.85),at(ell(.30,.28,.2),-1.05,.47,1.62)),.09),pull)
# the strap: a flat band along an ellipse, leaning back and up
def band(a,b,h,t):
    def f(P):
        q=np.stack([P[:,0]/a,P[:,2]/b],-1);r=ln(q);g=np.stack([P[:,0]/a**2,P[:,2]/b**2],-1);dr=r*(r-1)/np.maximum(ln(g),1e-6)
        d=np.stack([np.abs(dr)-t+.08,np.abs(P[:,1])-h+.08],-1);return (np.minimum(d.max(-1),0)+ln(np.maximum(d,0))-.08)*.8
    return f
s.add(at(band(2.6,1.9,.44,.17),0,1.7,-1.5,rx=22),strap)
s.add(at(box(.62,.56,.26,.14),.35,2.42,-3.25,rx=22),buck)
if __name__=='__main__': run('P1139',s,31,30,art=ART)
