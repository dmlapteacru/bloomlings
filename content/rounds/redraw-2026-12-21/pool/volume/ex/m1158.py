"""P1158: a plump newt with a finned tail, sitting, its head turned to the left."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
import numpy as np
belly=Mat('ZC',share=(.3,.7),line='E');spot=Mat('R',line='E')
s=Scene(yaw=-18,pitch=13)
TP=[(1.3,1.25,-1.3),(2.75,1.15,-1.6),(3.6,2.3,-1.6),(3.55,4.0,-1.6),(2.7,5.4,-1.5),(1.75,6.0,-1.4)]
TR=(1.25,.14)
def crom(pts,m=10):
    p=[np.array(q,float) for q in pts];p=[2*p[0]-p[1]]+p+[2*p[-1]-p[-2]];c=[]
    for i in range(1,len(p)-2):
        for t in np.linspace(0,1,m,endpoint=False): c.append(.5*((2*p[i])+(p[i+1]-p[i-1])*t+(2*p[i-1]-5*p[i]+4*p[i+1]-p[i+2])*t*t+(3*p[i]-p[i-1]-3*p[i+1]+p[i+2])*t**3))
    c.append(p[-2]);return np.array(c)
c=crom(TP);n=len(c)-1
fin=[]
for i in range(6,n+1):
    a=c[max(0,i-1)];b=c[min(n,i+1)];T=(b-a)/np.linalg.norm(b-a);o=np.array([T[1],-T[0],0]);o/=np.linalg.norm(o)
    r=TR[0]+(TR[1]-TR[0])*i/n;w=.34+.12*math.sin(i*.95);fin.append((c[i]+o*(r+.10),w*(1-.30*i/n)))
def finf(P):
    d=np.full(len(P),1e9)
    for q,w in fin: d=np.minimum(d,(ln((P-q)*np.array([1,1,2.]))-w)*.6)
    return d
HD=dict(x=-.75,y=3.55,z=1.0,ry=2)
def pat(P):
    r=np.full(len(P),-1);Q=local(**HD)(P)
    head=Q[:,1]>-1.45
    r[(~head)&(((P[:,0]+.25)/1.15)**2+((P[:,1]-1.0)/1.6)**2<1)&(P[:,2]>.2)]=0
    r[head&(Q[:,2]>.2)&(Q[:,1]<-.72+.10*Q[:,0]**2)&(P[:,1]>1.9)]=0
    for x,y,z,q in SP: r[ln(P-np.array([x,y,z]))<q]=1
    return r
SP=[(-.2,4.85,1.3,.42),(.9,4.4,.6,.32),(2.1,2.75,.2,.48),(3.1,2.0,-.45,.5),(3.6,3.5,-.7,.45),(3.0,4.95,-1.0,.34)]
org=Mat('AOY',share=(.24,.60,.16),line='E',pattern=pat,subs=(belly,spot))
leg=Mat('AOY',share=(.28,.55,.17),line='E');fm=Mat('OY',share=(.35,.65),line='E');eye=Mat('J',line='J')
head=at(ell(2.05,1.4,1.5),**HD)
snout=at(ell(1.65,.85,.95),-.8,3.1,1.95,ry=2)
body=at(ell(2.0,2.0,1.8),.45,1.85,-.4,rz=8)
s.add(melt(.4,head,snout,body,tube(TP,*TR)),org)
s.add(finf,fm)
for sx,x,z in((-1,-2.15,2.05),(1,.68,2.05)):
    s.add(at(ell(.44,.54,.34),x,3.85,z,ry=sx*24),eye)
def leg_(a,b,f,ry): s.add(melt(.25,cap(a,b,.50,.44),at(ell(.62,.28,.66),*f,ry=ry)),leg)
leg_((-1.1,1.7,.8),(-1.75,.6,1.3),(-1.95,.28,1.6),-22)
leg_((1.0,1.6,.9),(1.4,.6,1.5),(1.5,.28,1.8),18)
s.add(melt(.25,at(ell(.8,.95,.95),2.35,.95,-.1),at(ell(.68,.28,.62),2.85,.28,.75,ry=30)),leg)
# The model gave the pose; vol/b2/newtp.py painted its masses with their own light (bsolid.py); these are the cells gone over by hand.
HAND="""
............................................
...........................EEEEE............
........................EEEOOOYYYEE.........
.......................EOOOOOOOYYYYE........
........................EEAOOOOOOYYYE.......
.........EEEEEE...........EYYOOOOOAYE.......
.......EEOOOOOOEE..........EYYOOOOAYYE......
.....EEOOOOOORRRROE.........EYYOOOOAYYE.....
....EOOYYYYYORRRRROE........EYYOOOOAYYYE....
...EOYYYYYYOOORRRROOE........EYYOOOAAYYE....
..EOYYYYYOOOOOORROOOAE.......EYYOOOAAOYE....
..EOJJOOOOOOOOOJJJOOAE........EYORROAYYYE...
.EOJWWJOOOOOOOJWWJJOAAE.......EYRRRRAAYYYE..
.EOJWWJOOOOOOOJWWJJOAAE.......EORRRRAAYYYYE.
.EOJJJJOOOOOOOJJJJJOAAEEEEEEE.EOORROAAYYYYE.
.EOJJWJOAOOAOOJJJWJOAAEYYYOOOEEEOOOOAAOYYYE.
.EOOJJOOOOOOOOOJJJOEZZEYYOOOOAEEOOOOAAOOYYE.
.EOEPPOOOOOOOOPPPEECZZEYOOOOOOAEOOOOAAOYYYE.
.ECCEPPOOOOOOOPPEECZZZEOYORRROAAEOOOAAYYYYE.
.ECCCEEEOOOOOEEECCZZZEAYYRRRRROAAEOOAAAYYYE.
..ECCCCCEEEEECCCCZZZEAAYOORRRROAAEOOAAAYYYE.
...ECCCCCCCCCCCCZZZEEAAOOOORROOAAAEOAAAOYE..
....ECCCCCCCCCZZZZEEEAAAOOOOOOOAAAEOAAAOYE..
.....EEEECCCCZEEEEEAAAAAAOEEEEEEEAEOAAAOYE..
......EAAEEEEEZZZZEAAAAAEEYYYOOOAEEOAAAYYYE.
......EAAEZZZZZZZZEYYOOAEYYYYOOOOAEOOAAYYYE.
......EOOEZZZZCCCCEYYOOAEYYYOOOOOAEOAAAYYYE.
.....EYOOECCCCCCCZEYOOOAAEYYORRROAAEAAAYYYE.
.....EYOAECCCCCCCZEOOOOAAEOOORRROAAEAAAYYYE.
.....EOOAECCCCCCCZEOOOOAAEOOORRRAAAEAAAYYE..
.....EOOAECCCCCCZZEOOOOAAEOOOOOAAAAEAAOYYE..
....EOOOAEZCCCCZZZEOOOOAAEOOOOAAAAAEAAYYE...
...EYYYOOAEZCCZZZZEOOOOOAEOOOAAAAAAEAYYE....
..EYYYOOOOEEZZZZZEYYYYOOOEAYYYOOOOAEAYE.....
..EOOOOOOAEEEZZZZEOOOOOOAEOOOOOOOOAEYE......
...EOEOEAAE..EZZZEOOEOEAAEOOEOOEAAAEE.......
....EEEEEE....EEEEEEEEEEEEEEEEEEEEEE........
............................................
""".split()
if __name__=='__main__':
    assert len({len(q) for q in HAND})==1,[(i,len(q)) for i,q in enumerate(HAND)]
    if 'base' in sys.argv: print('\n'.join(s.cells(39,39,edge=.05)))
    save('main-1158',HAND)
    if 'hi' in sys.argv: s.hi('vol/m1158-hi.png')
