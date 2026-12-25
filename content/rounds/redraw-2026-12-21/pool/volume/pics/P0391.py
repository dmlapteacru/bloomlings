"""P0391: a chunky compact cassette whose brown tape is a roller coaster: a track along its back, a loop over it, a red wagon with two riders."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-24,pitch=17)
HX,HY,HZ=3.3,1.95,.72;CY=-1.75
def face(P):
    x=P[:,0];y=P[:,1]-CY;f=P[:,2]>HZ-.06;r=np.full(len(P),-1)
    lab=(np.abs(x)<2.85)&(y>-1.0)&(y<1.6);r[lab&f]=0
    r[lab&f&(y>1.05)&(y<1.32)]=1
    r[f&(np.abs(x)<2.45)&(np.abs(y+.05)<.80)]=2
    for sx in(-1,1):
        d=np.hypot(x-sx*1.38,y+.05);a=np.degrees(np.arctan2(y+.05,x-sx*1.38));r[f&(d<1.0)]=2;r[f&(d<.72)]=3;r[f&(d<.40)&((d<.26)|((a%60)<999))]=2
    r[f&(np.abs(x)<2.0-.0*y)&(y<-1.28)]=4
    return r
body=Mat('NBS',share=(.25,.62,.13),line='N',pattern=face,subs=[Mat('ZC',share=(.2,.8),line='A'),Mat('R'),Mat('E'),Mat('ZC'),Mat('NB',line='N')])
s.add(at(box(HX,HY,HZ,.26),0,CY,0),body)
TY=CY+HY+.16;W2=.62
def ties(c):
    def f(P):
        z=np.abs(P[:,2]);u=P[:,0] if c is None else np.arctan2(P[:,1]-c[1],P[:,0]-c[0])*c[2]
        return np.where((z<W2-.2)&((u%.62)<.28),0,-1)
    return f
tk=lambda c:Mat('EA',share=(.35,.65),line='E',pattern=ties(c),subs=[Mat('Z')])
s.add(at(box(3.55,.16,W2,.08),0,TY,0),tk(None))
R=1.72;C=(1.35,TY+R-.05)
def hoop(P): q=np.hypot(P[:,0]-C[0],P[:,1]-C[1])-R;return ln(np.maximum(np.stack([np.abs(q)-.15,np.abs(P[:,2])-W2],-1),0))+np.minimum(np.maximum(np.abs(q)-.15,np.abs(P[:,2])-W2),0)
s.add(hoop,tk((C[0],C[1],R)))
red=Mat('ERP',share=(.2,.62,.18),line='E');wx=-1.75;wy=TY+.75
s.add(at(box(1.15,.52,.72,.3),wx,wy,0),red)
s.add(at(box(1.2,.12,.76,.1),wx,wy+.42,0),Mat('OY',share=(.4,.6),line='A'))
for x in(-.65,.65): s.add(at(cyl(.3,.1,.05,'z'),wx+x,wy-.45,.72),Mat('EY',share=(.4,.6),line='E'))
for x in(-.5,.55):
    s.add(at(ball(.5),wx+x,wy+1.05,0),Mat('ZC',share=(.3,.7),line='E'))
    for e in(-.16,.2): s.add(at(ball(.09),wx+x+e,wy+1.05,.46),Mat('E'))
# painted cells: set08_tape.py laid them out in the model's own projection, then retouched by hand
ART="""
.......................EEEEE........
....................EEEAZAAAEE......
....EEE....EEE...EEEYYAAZZZZZAE.....
...EYYYE..EBBBE.EYYYAEYYYAAAAAZE....
..EYYYYYEEBBBBBEYEEAAEEEEYZZZZZZE...
.EYYYYYYYEBBBBBBEAAEE...EAYZAAAAAE..
.EYCCCCCZECCCCCZEEEE.....EEYAAAZZE..
.ECECCECZECECCEZEAAE......EYZZZZZZE.
.ECECCECZECECCEZEEEE......EAYZAAAAE.
.ECCEECCZECCEECZEEAE.......EYAAAAZE.
..EEEEEEEEEEEEAAEAAE.......EYZZZZZE.
.EYYYYYYYYYYYYAAEEEE.......EYZZZAAE.
.EYYYYYYYYYYYYEEEEEE.......EYAAAAAE.
.EPPPPPPPPRRRREEEAAE.......EYAAZZE..
.EPRRRRRRRRRRREEEEEEE.....EAYZZZZE..
.EPRRRRRRRRRRREEEEEAAE....EYZAAAE...
.ERREERRRREERREEEAAAEEE..EYYAAZZE...
..EEYYERREYYEEEEEEEEEAAEEAYZZZEE....
..EYYYYEEYYYYEEZYYAAAEEAYYAAZEEE....
.EEYYYYEEYYYYEZAAYYYYYYYYAZZAAZZEEE.
.EEEYYEEEEYYEYYYYYYYYYZAAZZAAZZAAAE.
.NSSEESSSSEEEEEEEEEEEEYYYYYYYYYEEE..
.NSBCCCCCCCCSSSSSSSSSSEEEEEEEEENNN..
.NSBRRRRRRRRCCCCCCCCCCSSSSSSSNNNNN..
.NSBCCAAAAAARRRRRRRRRRCCCCCBBNNNNN..
.NSBCAAACCCCCAAAEEEEEERRRRRBBNNNNN..
.NSBCAACCCCCCCAAEECCCCCEECCBBNNNNN..
.NSBCACCCEEECCCAACCCCCCCEECBBNNNNN..
.NSBCACCEEEEECZACCCEEECCCECBBNNNNN..
.NSBCACCEEEEECZACCEEEEECZECBBNNNNN..
.NSBCACCEEEEECZACCEEEEECZECBBNNNNN..
.NSBCACCCEEECCZACCEEEEECZECBBNNNNN..
.NBBCAACCCCCZZAACCCEEECCZECBBNNNNN..
.NBBCAAACZZZZAAAECCCCCZZEECBBNNNNN..
.NBBCCAAAAAAAAAEEECZZZZEEECBBNNNNN..
.NBBBCCCCCCCAEEEEEEEEEEEEECBBNNNNN..
.NBBBBBBBNNNCCCCCCCCCCEEECCBBNNNNN..
.NBBBBBBNNNNNNNNNNNNNNCCCCBBBNNNNN..
..NBBBBNNNNNNNNNNNNNNNBBBBBBBNNNN...
....NNNNNNNNNNNNNNNNNNNBBBBBBNNNN...
............NNNNNNNNNNNNBBBBBNNN....
.......................NNNNNN.......
"""
if __name__=='__main__': run('P0391',s,36,40,art=ART)
