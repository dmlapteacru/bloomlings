"""P1105: a toy pinwheel: four puffed paper blades, each a corner curled over to the middle, a round button and a thick stick."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
S2=2.75                                                   # the side of a blade: from the middle to a corner of the paper
# profile of the curl in (s, z): flat, round over, back to the middle
def prof(rad=.70,flat=1.22,n=9):
    p=[(0.,0.),(flat*.5,0.),(flat,0.)]
    for i in range(1,n+1): a=math.radians(200*i/n);p.append((flat+rad*math.sin(a),rad-rad*math.cos(a)))
    e=p[-1];m=(.10,.42)
    for t in(.34,.67,1.): p.append((e[0]+(m[0]-e[0])*t,e[1]+(m[1]-e[1])*t))
    return np.array(p)
PR=prof();SEG=np.hypot(*(PR[1:]-PR[:-1]).T);CUM=np.r_[0,np.cumsum(SEG)];TOT=CUM[-1]
def curl(P,want=False):
    q=P[:,[0,2]];best=np.full(len(P),1e9);side=np.zeros(len(P))
    for i in range(len(SEG)):
        a=PR[i];d=PR[i+1]-a;t=np.clip(((q-a)@d)/(d@d),0,1);w=q-a-t[:,None]*d;h=ln(w)
        sA=CUM[i]+t*SEG[i];lim=S2*(1-sA/TOT*.97)
        e=np.stack([h,np.maximum(np.maximum(P[:,1]-lim,-P[:,1]),0)],-1);D=ln(e)-.12
        k=D<best;best[k]=D[k];side[k]=np.sign(d[0]*w[k,1]-d[1]*w[k,0])
    return side if want else best
def mk(front,back,a):
    L=local(rz=a);
    return at(curl,rz=a),Mat(front.ramp,share=front.share,line=front.line,pattern=lambda P:np.where(curl(L(P),True)>0,-1,0),subs=(back,))
F=lambda r,l='E',sh=None:Mat(r,share=sh,line=l)
C=[(F('NB','N',(.5,.5)),F('NBC','N',(.18,.68,.14))),(F('ER','E',(.25,.75)),F('RPC','E',(.2,.66,.14))),(F('AY','E',(.35,.65)),F('AYC','E',(.12,.6,.28))),(F('MG','M',(.5,.5)),F('MGC','M',(.18,.68,.14)))]
s=Scene(yaw=-20,pitch=8)
for i,a in enumerate((8,98,188,278)):
    f,m=mk(*C[i],a);s.add(f,m)
s.add(at(ell(.56,.56,.34),0,0,.62),Mat('YC',share=(.3,.7),line='E'))
s.add(cap((0,-.2,-.42),(.0,-3.95,-.42),.40,.46),Mat('EAY',share=(.3,.5,.2),line='E'))
# The hand: the model's one blade drawn as two smooth shapes (the sail and its corner curled over to the button) and turned three times,
# so all four are equal; the light on each curl follows its side.
from paint import C as Cells
def smooth(p,n=8):
    p=[np.array(q,float) for q in p];r=[]
    for i in range(len(p)):
        a,b,d,e=p[i-1],p[i],p[(i+1)%len(p)],p[(i+2)%len(p)]
        for t in np.linspace(0,1,n,endpoint=False): r.append(.5*(2*b+(d-a)*t+(2*a-5*b+4*d-e)*t*t+(3*b-a-3*d+e)*t**3))
    return r
def draw(CX=21.5,CY=18.5,TURN=-40,K=.117,W=46,H=48):
    c=Cells(W,H);sh=c.X.shape
    def turn(p,a):
        a=math.radians(a);return [(CX+K*(x*math.cos(a)-y*math.sin(a)),CY+K*(x*math.sin(a)+y*math.cos(a))) for x,y in p]
    def coord(a):                                              # a cell's place in a blade's own frame
        a=math.radians(-a);x=(c.X-CX)/K;y=(c.Y-CY)/K;return x*math.cos(a)-y*math.sin(a),x*math.sin(a)+y*math.cos(a)
    SAIL=[(0,0),(-12,-40),(-22,-158),(-8,-160),(30,-143),(66,-122),(86,-102),(93,-80),(60,-30)]
    CURL=[(4,4),(0,-26),(30,-46),(62,-74),(84,-100),(94,-92),(100,-60),(103,-14),(96,2),(60,2)]
    BL=[('N','B','N','B','C'),('E','R','R','P','C'),('A','Y','A','Y','C'),('M','G','M','G','C')]
    # the stick
    st=c.poly([(CX-2.5,CY),(CX+2.5,CY),(CX+2.5,H-6.5),(CX+1.6,H-5.2),(CX-1.6,H-5.2),(CX-2.5,H-6.5)])
    c.put(st,'A');c.put(st&(c.X>CX+1),'E');c.put(st&(c.X<CX-1)&(c.X>CX-2.1)&(c.Y>CY+16.5)&(c.Y<H-7),'Y');c.rim(st,'E')
    order=[(2,180),(3,90),(0,0),(1,-90)]
    full=np.zeros(sh,bool)
    for k,a in order:
        dk,bd,cd,cb,cl=BL[k];an=a+TURN
        m=c.poly(turn(SAIL,an));q=c.poly(turn(smooth(CURL,4),an));u,v=coord(an);b=m|q
        c.rim(b,'E');c.put(m,bd)
        edge=(v+100)*.93/1.0                                   # the pocket's shadow: beside the curl's rim
        c.put(m&(u>(20 if k==1 else -4)+(-(v)-20)*.62),dk)
        if k==1: c.put(m&~c.shift(m,2,0)&(c.Y>CY+4),'P')          # the light on the red sail's outer edge
        if k==2: c.put(m&~c.shift(m,-1,-2)&(c.X>CX+3),'A')         # the shade on the yellow one's lower edge
        c.rim(q,'E');c.put(q,cb)
        L=-(math.cos(math.radians(an))*.6+math.sin(math.radians(an))*.8) # how much the curl's outer side looks at the light
        p=60 if L<-.5 else 72 if L<.5 else 84
        c.put(q&(u>p-30)&(u<p-8)&(v<-16),cl)
        c.put(q&((u>p+14)|(v>-9)),cd)
    h=c.ell(CX,CY,3.3,3.3);c.rim(h,'E');c.put(h,'C');c.put(h&((c.X-CX)+(c.Y-CY)>1.7),'Y')
    r=trim(c.rows())
    from set04 import setc
    return setc(r,FIX)
FIX='E 28,15 4,17 G 28,16 C 4,16'
ART='\n'.join(draw())
if __name__=='__main__': run('P1105',s,41,41,art=ART,edge=.06)
