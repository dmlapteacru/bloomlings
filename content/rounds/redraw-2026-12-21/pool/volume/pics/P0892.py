"""P0892: a small waffle tractor with a blue cab, pushing whipped cream with a wide pink plough."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
ART=None
s=Scene(yaw=32,pitch=17)
line=Mat('O',line='A')
def waffle(c,h,q=.62,w=.16):
    """A square grid on every face of a box at c with half sizes h."""
    c=np.array(c,float);h=np.array(h,float)
    def f(P):
        Q=P-c;k=np.argmax(np.abs(Q)-h,-1);a=np.abs(((Q/q)+.5)%1-.5)*q<w/2;a[np.arange(len(P)),k]=False;return np.where(a.any(-1),0,-1)
    return f
H1=(1.35,.90,1.0);C1=(-.95,1.45,0)
waf=Mat('OYC',share=(.20,.66,.14),line='A',pattern=waffle(C1,H1),subs=(line,))
cab=Mat('NB',share=(.36,.64),line='N');glass=Mat('S',line='N');tyre=Mat('EA',share=(.55,.45),line='E');hub=Mat('OY',share=(.3,.7),line='E',small=True)
blade=Mat('RPK',share=(.28,.52,.20),line='R');cream=Mat('ZC',share=(.26,.74),line='A')
s.add(at(box(*H1,.30),*C1),waf)
s.add(at(box(1.9,.35,.85,.14),-.1,.55,0),waf)
C=(1.05,2.35,0)
s.add(at(box(.95,1.20,1.05,.20),*C),cab)
s.add(at(box(1.18,.24,1.24,.20),C[0],C[1]+1.33,0),cab)
s.add(at(box(.60,.50,.2,.08),C[0]+.05,C[1]+.42,.95),glass);s.add(at(box(.2,.50,.70,.08),C[0]-.85,C[1]+.42,0),glass)
for x,r in((1.10,1.22),(-1.55,.98)):
    s.add(at(cyl(r,.45,.22,axis='z'),x,r-.45,1.20),tyre);s.add(at(cyl(r*.46,.10,.05,axis='z'),x,r-.45,1.63),hub)
    s.add(at(cyl(r,.45,.22,axis='z'),x,r-.45,-1.20),tyre)
# the plough: a slice of a pipe, hollow to the front
pl=both(cut(cyl(1.55,2.0,.1,axis='z'),cyl(1.22,3,.0,axis='z')),lambda P:np.maximum(-P[:,0]+.35,P[:,1]-1.25))
s.add(at(pl,-3.75,.85,.1),blade)
s.add(at(box(.6,.2,.3),-2.3,.4,0),blade)
s.add(melt(.22,at(ell(.85,.80,.85),-3.95,.05,1.25),at(ell(.95,1.05,1.0),-3.85,.40,.15),at(ell(.80,.85,.85),-3.9,.10,-1.05),at(ell(.65,.55,.7),-4.55,-.15,.55),at(ell(.55,.45,.6),-4.6,-.2,-.6)),cream)
if __name__=='__main__': run('P0892',s,39,37,art=ART)
