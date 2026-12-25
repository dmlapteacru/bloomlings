"""P0839: two plump cherries are a tram: windows round their bellies, four gold wheels, the stems joined over the roof."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
CXS=(-1.42,1.42);CYY=2.05;RR=1.72
def pat(P):
    r=np.full(len(P),-1)
    for i,cx in enumerate(CXS):
        o=(P[:,0]<0) if i==0 else (P[:,0]>=0)
        x=P[:,0]-cx;y=P[:,1]-CYY;f=np.degrees(np.arctan2(x,P[:,2]));f=np.where(f>120,f-360,f)
        for a,w in(((-64,31),(5,21)) if i==0 else ((-24,20),(24,20))):
            dx=np.abs(f-a)/w;dy=np.abs(y-.30)/.46;d=np.maximum(dx,dy);k=(dx**4+dy**4)
            r[o&(k<1.0)]=0;r[o&(k>=1.0)&(k<1.0)]=1
        r[o&(np.abs(y+.62)<.13)]=1
    return r
glass=Mat('BS',share=(.45,.55),line='E');cream=Mat('YC',share=(.45,.55),line='E')
red=Mat('ERP',share=(.07,.75,.18),line='E',pattern=pat,subs=(glass,cream),gloss=.12)
lamp=Mat('YC',share=(.4,.6),line='E',small=True);gold=Mat('AY',share=(.3,.7),line='E');hub=Mat('C',line='E',small=True);stem=Mat('MG',share=(.4,.6),line='M');leaf=Mat('MG',share=(.4,.6),line='M');wood=Mat('EA',share=(.5,.5),line='E')
s=Scene(yaw=26,pitch=15)
def cherry(P):
    d=ell(RR,RR*.95,RR)(P);return np.maximum(d,-(ln(P*np.array([1,1.3,1])-np.array([0,RR*1.30,0]))-.52))
b=melt(.30,*[at(cherry,cx,CYY,0) for cx in CXS]);s.add(cut(b,at(box(6,1,6),0,-.42,0)),red)
s.add(at(box(2.55,.16,.95,.12),0,.52,0),wood)
for x in(-2.15,-.85,.75,2.05):
    s.add(at(cyl(.50,.17,.06,axis='z'),x,.42,1.02),gold);s.add(at(ball(.19),x,.42,1.17),hub)
J=(.05,5.1,0)
s.add(tube([(CXS[0],3.35,0),(CXS[0]+.12,4.2,0),(-.7,4.8,0),J],.21,.22),stem);s.add(tube([(CXS[1],3.35,0),(CXS[1]-.15,4.2,0),(.8,4.8,0),J],.21,.22),stem)
s.add(at(ell(1.05,.22,.62),1.2,5.12,.25,rz=6,rx=38),leaf);s.add(at(ball(.3),*J),stem)
for f in(-98,-48): s.add(at(ball(.25),CXS[0]+1.62*math.sin(math.radians(f)),1.30,1.62*math.cos(math.radians(f))),lamp)
# The hand: two true circles; the stripe is laid on them by the ball's own angles, the windows are stamps bowed with the ball (WL, WR ...).
from paint import C as Cells
from set04 import setc,stamp
WHEEL="""
..EEEEE..
.EYYYYYE.
EYYAAAYAE
EYACCCAAE
EYACCCAAE
EYACCYAAE
EYYAAAYAE
.EYYYAAE.
..EEEEE..
"""
LAMP="""
..EEE..
.ECCCE.
ECCCCYE
ECCCCYE
ECCCYYE
.EYYYE.
..EEE..
"""
WFL="""
.CCCCCCC.
CSSSSSSBC
CSSSSSBBC
CSSSSBBBC
CSSSBBBBC
CSSBBBBBC
.CCCCCCC.
"""
WFR="""
.CCCCC.
CSSSSBC
CSSSBBC
CSSBBBC
CSBBBBC
CBBBBBC
.CCCCC.
"""
WRL="""
.CCCCCC.
CSSSSBBC
CSSSBBBC
CSSBBBBC
CSBBBBBC
CBBBBBBC
.CCCCCC.
"""
WRR="""
.CCCC.
CSSSBC
CSSBBC
CSBBBC
CBBBBC
CBBBBC
.CCCC.
"""
def draw(W=48,H=48):
    c=Cells(W,H);X,Y=c.X,c.Y;g=c.g
    def ball(cx,cy,rx,ry,pit=15):
        nx=(X-cx)/rx;ny=-(Y-cy)/ry;m=nx*nx+ny*ny<=1;nz=np.sqrt(np.clip(1-nx*nx-ny*ny,0,1));p=math.radians(pit)
        y=ny*math.cos(p)+nz*math.sin(p);z=-ny*math.sin(p)+nz*math.cos(p)
        return m,np.degrees(np.arctan2(nx,z)),np.degrees(np.arcsin(np.clip(y,-1,1)))
    fr=c.poly([(5,34),(39,30.6),(39,32.8),(5,36.2)]);c.rim(fr,'E');c.put(fr,'A');c.put(fr&~c.shift(fr,0,1)&(X<30),'Y')
    def cherry(cx,cy,rx,ry,panes,dim):
        m,f,l=ball(cx,cy,rx,ry);c.rim(m,'E');c.put(m,'R')
        c.put(m&~c.ell(cx+1.9,cy+1.9,rx,ry)&(Y<cy+4),'P')              # the light, a crescent on the upper left
        c.put(m&~c.ell(cx-.9,cy-1.1,rx,ry),'E')                        # the shade along the lower right and under the belly
        c.put(c.ell(cx-rx*.50,cy-ry*.68,2.3,1.0,-36),'C')
        st=m&(l<-19)&(l>-29);c.put(st,'Y');c.put(st&(f>-62)&(f<-8),'C');c.put(st&(f>48),'A')
        for x0,y0,txt in panes:
            r=txt.split()
            for a in range(len(r[0])):
                u=(x0+a+.5-cx)/rx;k=int(round(2.7*(1-math.sqrt(max(0,1-u*u)))))
                for j in range(len(r)):
                    y=y0+j-k
                    if r[j][a]!='.' and m[y,x0+a]: g[y,x0+a]=r[j][a]
        c.put(c.ell(cx+dim,cy-ry*.90,3.2,1.4)&(Y>cy-ry-.6),'E')
    # ---- the stems, the balls, the leaf
    b=c.line([(30.6,14),(30.3,11.4),(27.6,8.8),(21.5,7)],3.1);a=c.line([(13.5,15.5),(13.7,12.4),(16.2,8.6),(21.5,7)],3.2)
    cherry(30,22,10.,9.6,[(24,19,WRL),(33,19,WRR)],.6)
    c.rim(b,'M');c.put(b,'G');c.put(b&~c.shift(b,-1,0),'M')
    cherry(12.5,24,10.6,10.,[(3,21,WFL),(14,21,WFR)],1.)
    c.rim(a,'M');c.put(a,'G');c.put(a&~c.shift(a,-1,-1),'M')
    leaf=c.poly([(21.5,6.6),(22.8,3.8),(26,1.8),(31,1.2),(35.8,2),(39.8,4.6),(36.4,7.),(31.5,8.4),(25.8,8.4)],smooth=6)
    c.rim(leaf,'M');c.put(leaf,'G');c.put(leaf&~c.shift(leaf,-1,-1),'M');c.put(c.line([(23,6.4),(27,5.2),(33,4.5)],1.)&leaf,'M')
    # ---- the lamps and the wheels
    stamp(g,3,28,LAMP)
    for x,y in((37,34),(28,35),(17,36),(8,37)): stamp(g,x-4,y-4,WHEEL)
    return trim(c.rows())
FIX='R 2,28 8,29 Y 9,30 E 4,33'
ART='\n'.join(setc(draw(),FIX))
if __name__=='__main__': run('P0839',s,40,40,art=ART)
