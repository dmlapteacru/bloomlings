"""P0971: a thick blue snowflake on a wide gold spring that stands on a wound-up drum with a round pink key."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
blue=Mat('NBS',share=(.25,.55,.2),line='N',gloss=.1);cream=Mat('ZC',share=(.3,.7),line='N')
gold=Mat('AYC',share=(.3,.52,.18),line='E');drum=Mat('RPK',share=(.3,.55,.15),line='E');key=Mat('RPK',share=(.3,.55,.15),line='E')
s=Scene(yaw=-20,pitch=17)
Y0,Y1,RS,RT,TURNS=1.05,3.05,1.30,.235,2.75
pts=[(RS*math.cos(a),Y0+(Y1-Y0)*i/40,RS*math.sin(a)) for i in range(41) for a in [2*math.pi*TURNS*i/40+2.2]]
s.add(tube(pts,RT,n=84),gold)
s.add(at(cyl(1.62,.46,.16),0,.46,0),drum)
s.add(cap((1.5,.5,.3),(2.35,.5,.3),.16),gold)
def loop(P): return np.maximum(ln(P[:,:2])-.52,np.abs(P[:,2])-.16)*.9
s.add(at(cut(melt(.12,at(cyl(.56,.18,.1,axis='z'),0,.52,0),at(cyl(.56,.18,.1,axis='z'),0,-.52,0)),at(cyl(.2,1,axis='z'),0,.56,0),at(cyl(.2,1,axis='z'),0,-.56,0)),2.75,.8,.3,ry=20,s=1.15),key)
def flake(R=2.55):
    A=[];T=[]
    for k in range(6):
        a=math.radians(90+60*k);u=np.array([math.cos(a),math.sin(a),0]);v=np.array([-math.sin(a),math.cos(a),0])
        A.append(cap((0,0,0),u*(R-.25),.34,.34))
        for q in(-1,1): A.append(cap(u*R*.50,u*R*.50+(u*.62+q*v*.78)*.82,.26,.26))
        T.append(at(ball(.46),*(u*R)))
    A.append(at(cyl(.80,.34,.2,axis='z'),0,0,0));return melt(.12,*A),join(*T)
a,t=flake();F=dict(x=0,y=5.75,z=0,rz=0)
s.add(at(a,**F),blue);s.add(at(t,**F),cream);s.add(at(ell(.52,.52,.2),F['x'],F['y'],.36),cream)
s.parts=[(at(f,0,-4.4,0),m,q) for f,m,q in s.parts]
# The hand: the flake, the coils, the drum and the key drawn as masks in cells after the model.
from paint import C as Cells
from set04 import setc
def draw(W=46,H=48):
    c=Cells(W,H);X,Y=c.X,c.Y;CX,CY=17.5,15.5;none=np.zeros(X.shape,bool)
    # ---- the drum
    bx,by,rx,ry,h=17.5,36.2,9.6,2.6,3.2
    top=c.ell(bx,by,rx,ry);side=(np.abs(X-bx)<=rx)&(Y>by)&(Y<by+h+ry*np.sqrt(np.clip(1-((X-bx)/rx)**2,0,1)))
    dr=top|side;c.rim(dr,'E');c.put(dr,'P');u=(X-bx)/rx
    c.put(side&(u>.45),'R');c.put(side&(u<-.55)&(u>-.8)&(Y<by+h+.6),'C')
    # ---- the key
    kx,ky=33.5,33.5
    sh=(X<kx-3)&(np.abs(Y-ky-1)<1.6)&(X>bx+rx);c.rim(sh,'E');c.put(sh,'Y');c.put(sh&(Y>ky+1.5),'A')
    lo=[c.ell(kx,ky+d,3.9,3.9) for d in(-3.5,3.5)];k=lo[0]|lo[1]
    c.rim(k,'E');c.put(k,'P')
    for d in(-3.5,3.5):
        c.put(k&~c.ell(kx-.9,ky+d-.9,3.6,3.6)&(((X-kx)+(Y-ky-d))>1),'R');c.put(k&c.ell(kx-1.9,ky+d-2.0,1.5,.9,-45),'C')
        c.put((np.abs(X-kx)<1)&(np.abs(Y-ky-d)<1),'E')
    # ---- the spring: the coils' backs, then their fronts
    RX,P,Y0,SL=8.2,4.7,25.4,1.5
    def coil(yc,sg,w):
        u=(X-CX)/RX;bow=sg*1.5*np.sqrt(np.clip(1-u*u,0,1));q=Y-(yc+bow+sg*u*SL);return (np.abs(u)<=1)&(np.abs(q)<=w*np.clip(1-np.abs(u)**9,0,1)**.5),u,q
    c.put((np.abs(X-CX)<RX-2)&(Y>Y0-1)&(Y<Y0+2*P+2),'E')
    for n in range(2): m,u,q=coil(Y0+(n+.5)*P,-1,1.1);c.put(m,'A')
    for n in(2,1,0): m,u,q=coil(Y0+n*P,1,1.6);c.rim(m,'E')
    for n in(2,1,0): m,u,q=coil(Y0+n*P,1,1.6);c.put(m,'Y');c.put(m&((q>.6)|(u>.68)),'A');c.put(m&(q<-.3)&(u<-.2)&(u>-.8),'C')
    g=[list(r) for r in c.rows()];from set04 import stamp
    stamp(g,3,1,FLAKE);return trim([''.join(r) for r in g])
FLAKE="""
.............NNN............
............NCCCN...........
............NCCCN...........
............NCCZN...........
...........NNCCZNN..........
..........NSSNZNSSN.........
..NNNN.NN.NBSSNSBBN.NN.NNNN.
.NCCCCNSSNNNNSBBNNNNSSNCCCCN
.NCCCCZNSBNNNSBBNNNSBNCCCCZN
.NCCCZZNSBNNNSBBNNNSBNCCCZZN
..NZZZNSBBSNNSBBNNSSBBNZZZN.
...NNNSBBBBBBSSSBBBBBBBNNN..
....NSBNBBBBSCCSSBBBBNBBN...
....NNNNNNBBSCCSBBBNNNNNN...
....NSSNSSBBSSSBBBBBBNSSN...
...NNNBBSBBBBBBBBBBBBSBNNN..
..NCCCNSBBSNNSBBNNSSBBNCCCN.
.NCCCCZNSBNNNSBBNNNSBNCCCCZN
.NCCCCZNSBNNNSBBNNNSBNCCCCZN
.NCCCZNSBBNNNSBBNNNSBBNCCZZN
..NNNNNNNNNSBBNSBBNNNNNNNNN.
...NNN.NN.NSBNCNBBN.NN.NNN..
...........NNCCZNN..........
............NCCCN...........
............NCCCN...........
............NCCZN...........
.............NNN............
"""
FIX='E 19,22 22,22 Y 18-19,23 A 20-21,23 E 22,23 A 17-20,24 E 21,24'
ART='\n'.join(setc(draw(),FIX))
if __name__=='__main__': run('P0971',s,40,40,art=ART)
