"""P0965: a yellow hard hat turned over and planted with three big flowers."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
yel=Mat('AOYC',share=(.10,.24,.54,.12),line='A');soil=Mat('EA',share=(.6,.4),line='E');blue=Mat('NB',share=(.4,.6),line='N')
pink=Mat('RPK',share=(.2,.6,.2),line='R');sky=Mat('NBS',share=(.22,.6,.18),line='N');mid=Mat('OY',share=(.35,.65),line='O');leaf=Mat('MGL',share=(.3,.5,.2),line='M')
s=Scene(yaw=31,pitch=7)
T=dict(rz=-10,rx=-14)
A,B,C_=2.35,2.45,2.05                                               # the crown: half length, depth, half width
def helmet(P): return np.maximum(ell(A,B,C_)(P),P[:,1])
def rib(z,w=.26,h=.20):
    def f(P):
        k=math.sqrt(1-(z/C_)**2);e=np.hypot(P[:,0]/(A*k),P[:,1]/(B*k));d=np.stack([np.abs((e-1)*A*k)-h,np.abs(P[:,2]-z)-w],-1)+.12
        return np.maximum((np.minimum(d.max(-1),0)+ln(np.maximum(d,0))-.12)*.8,P[:,1])
    return f
put=lambda f:at(f,0,2.5,0,**T)
s.add(put(helmet),yel)
s.add(put(rib(0,.30,.30)),yel)
for z in(-.95,.95): s.add(put(rib(z,.20,.2)),yel)
def brim(P):
    f=np.clip(-P[:,0]/3.,0,1);e=np.hypot(P[:,0]/np.where(P[:,0]<0,3.6,2.6),P[:,2]/2.45);d=np.stack([(e-1)*2.45,np.abs(P[:,1]+.02+.25*f**2)-.20],-1)+.14
    return (np.minimum(d.max(-1),0)+ln(np.maximum(d,0))-.14)*.9
s.add(put(brim),yel);s.add(put(at(ell(2.0,.5,1.75),0,.1,0)),soil)
def flower(x,y,z,m,r,rx,ry,rz=0):
    F=lambda f:at(f,x,y,z,rx=rx,ry=ry,rz=rz)
    for a in range(5):
        t=math.radians(90+72*a);s.add(F(at(ell(.55*r,.50*r,.24*r),.60*r*math.cos(t),.60*r*math.sin(t),0,rz=90+72*a)),m)
    s.add(F(at(ell(.34*r,.34*r,.24*r),0,0,.2*r)),mid)
def V(x,y,z):                                                           # a place given as the viewer sees it: right, up, near
    a=math.radians(31);return x*math.cos(a)-z*math.sin(a),y,x*math.sin(a)+z*math.cos(a)
flower(*V(-1.35,4.05,.4),pink,1.25,-10,-31-14);flower(*V(1.35,3.95,.5),sky,1.25,-8,-31+14,20);flower(*V(.05,5.05,-.6),pink,1.15,-8,-31,10)
for x,y,z,rz in((-2.5,3.9,-.4,56),(2.5,3.7,-.4,-54),(-1.3,5.2,-.9,32),(1.4,5.1,-.9,-38)):
    a=V(x,y,z);s.add(at(at(ell(.45,.95,.18),0,0,0,rz=rz),*a,ry=-31),leaf)
bk=Mat('W',line='N')
def on(x,y,o=.12):                                                       # a place on the crown's right side
    return (x,y,C_*math.sqrt(max(0,1-(x/A)**2-(y/B)**2))+o)
for q in([(-1.05,0,2.45),on(-.75,-.5,.2),on(-.1,-1.15)],[(.95,0,2.4),on(.7,-.5,.2),on(-.1,-1.15)],[on(-.1,-1.15),on(-.25,-1.7),on(-.35,-2.05,.25)]): s.add(put(tube(q,.17)),blue)
s.add(put(at(box(.30,.24,.16,.08),*on(-.1,-1.2,.15),rx=25)),bk)
def paint():
    from paint import C as Canvas
    c=Canvas(46,46)
    def leaf_(x,y,a,b,r): m=c.ell(x,y,a,b,r);c.rim(m,'M');c.put(m,'G');c.put(m&~c.shift(m,-1,-1),'M');return m
    leaf_(39.4,18.0,2.6,2.6,-10);leaf_(12.6,5.2,4.0,2.4,50);leaf_(32.4,5.0,4.0,2.4,-50)
    c.put(c.poly([(17,13),(29,13),(38,18),(38,23),(9,23),(10,17)]),'M')
    def flower_(x,y,a0,dk,bd,r=3.4,q=4.2):
        P=[(x+q*math.sin(math.radians(a0+72*i)),y-q*math.cos(math.radians(a0+72*i))) for i in range(5)];E=[c.ell(u,v,r,r) for u,v in P]
        al=np.any(E,0);c.rim(al,dk);c.put(al,bd)
        for i in range(5):                                                   # the dark seams between the petals, then each petal's own light
            a=math.radians(a0+72*i+36);c.put(c.line([(x+2.4*math.sin(a),y-2.4*math.cos(a)),(x+6.8*math.sin(a),y-6.8*math.cos(a))],1.05),dk,al)
        for i,(u,v) in enumerate(P):
            u+=.12*(u-x);v+=.12*(v-y);U,W_=int(u-1.2),int(v-1.2);c.put((((c.X.astype(int)-U)+(c.Y.astype(int)-W_))<2)&(c.X>U)&(c.Y>W_)&(c.g==bd),'C')
        m=c.ell(round(x)+.0,round(y)+.0,2.3,2.3);c.rim(m,dk);c.put(m,'Y');c.put(m&~c.shift(m,-1,-1),'O')
    flower_(22.5,8.6,0,'R','P');flower_(11.6,14.6,-12,'R','P');flower_(33.6,14.4,12,'N','B')
    # the crown hanging down
    dome=c.poly([(9.0,23),(9.4,28),(11.8,33.6),(16.4,38.4),(22.8,40.8),(29.6,39.6),(35.4,35.4),(39.0,29.6),(40.0,23.5),(24,21)],8)
    c.rim(dome,'A');c.put(dome,'Y');
    G=[]
    def rib(pts,w):
        m=c.line(pts,w)&dome;c.put(c.grow(m)&~m,'O',dome);c.put(m,'Y');c.put(c.line(pts[:4],1.3),'C',dome);G.append(m)
    rib([(10.8,23),(11.4,28),(14.2,33.4),(19.0,37.6),(24.6,38.8),(30.6,36.8),(35.4,32.4),(38.2,26)],3.0)
    rib([(18.0,23),(18.8,27),(21.4,31.2),(26.0,33.6),(30.8,32.4),(34.2,28.6),(35.6,24)],3.0)
    c.put(dome&~c.shift(dome,-1,-1)&(c.X>16),'O')
    # the strap
    for pts in([(24.8,25),(25.8,28),(29.4,30.6)],[(37.0,25),(35.0,28),(31.0,30.6)],[(30.2,32),(29.2,34.6),(28.2,37.2)]):
        m=c.line(pts,2.1);c.put(c.shift(m,1,1),'N');c.put(m,'B')
    m=(abs(c.X-30)<1.6)&(abs(c.Y-31)<1.1);c.rim(m,'N');c.put(m,'C')
    # the brim: short behind, a long peak to the left
    e=c.ell(25,23.2,16.0,2.4)|c.ell(37.6,23.4,3.6,1.9);v=c.poly([(12.4,20.9),(7,18.4),(3.6,17.9),(2.5,19.6),(4.8,22.6),(9.4,24.8),(16,25.6),(24,25)],8);b=e|v
    c.put(c.shift(b,0,1)&dome,'A');c.rim(b,'A');c.put(b,'Y');c.put(b&~c.shift(b,0,1),'C');c.put(b&~c.shift(b,0,-1),'O')
    return c
STROKES=[]
for y,x,d in((13,10,'R'),(7,20,'R'),(12,32,'N')): STROKES+=[(y,x,d+'YY'+d),(y+1,x,'YYYO'),(y+2,x,'YYOO'),(y+3,x,d+'OO'+d)]      # round hearts of the flowers
STROKES+=[(21,34,'CC'),(22,35,'YCCCCCA'),(24,38,'OOOOA'),(3,11,'M'),(4,12,'M'),(5,13,'M'),(3,33,'M'),(4,32,'M')]
ART="""
 0 ....................RRR...................
 1 .........MMM.......RPPPR.......MMM........
 2 ........MGGGM.....RPCCPPR.....MGGGM.......
 3 .......MGGMGGM..RRPPCPPPPRR..MGGMMMM......
 4 ........MGGMGGMRPPRPPPPPRPPRMGGMGMM.......
 5 ........MGGGMGRCCPPRPPPRCCPPRGGGMMM.......
 6 ........RRRGGRPCPPPRRRRRCPPPPRGMNNN.......
 7 .......RPPPRGRPPPPRRYYRRPPPPPRMNBBBN......
 8 ......RPCCPPRRRRPPRYYYORPPPNNNNBCCBBN.....
 9 .....RPPCPPPRPPPRRRYYOORRRNBBBNBCBBBBN....
10 ....RRRPPPPPRPPPPRRROORRRNBCCBNBBBBBNNN...
11 ...RPPRRPPPRRCCPPRPRRRRCCNBCBBBNNNNNNBBN..
12 ..RPCCPRRRRRRCPPPPRPPRPCPNBBBBNNYYNNCCBBN.
13 ..RPCPPPRRYYRRPPPRPPPRPPPNBBBBNYYYONCBBBN.
14 ..RPPPPPRYYYORRPPRPPPRPPPNBNNNNYYOONBBBBN.
15 ..RPPPPPRYYOORRRRRRRRMRRRRNBBBNNOONNBBBBN.
16 ...RPPRRRROORRPPPRMMMMMMMNBCCBBNNNNNNBBNMM
17 ..AAAARCCRRRRPPPPRMMMMMMMNBCBBBNBCCBBNNGMM
18 .ACCCCAAPPPRPPPPPRMMMMMMMNBBBBBNBCBBBBNGMM
19 AOYYYYCCAAPRPPPPRMMMMMMMMMNBBBBNBBBBBNMMMM
20 .AOYYYYYCCAAAAAAAAAAAAAAAAAAAAAAAAABBNMMM.
21 ..AOYYYYYYCCCCCCCCCCCCCCCCCCCCCCCCCAAAAA..
22 ...AOYYYYYYYYYYYYYYYYYYYYYYYYYYYYYYCCCCCA.
23 .....AAOOOOOOYYYYYYYYYYYYYYYYOOOOOOOOOOOOA
24 ......AAAAAAAOOOOOOOOOOOOOOOOAAAAAAAAAAAA.
25 .......AOCCYOAAAAAAAAAAAAAAAAYYOYYBBNNOOA.
26 .......AOYCYOYYOYCCYOYYBBBYYYYYOYBBBNOOA..
27 ........AYCYOYYYOYCYOYYYBBBYYYOBBBBNNOOA..
28 ........AYCCYOYYOYCCYOYYYBBNNNNBBBNNYOA...
29 ........AOYCYOYYYOYCCYOYYYNCCCCNNNNYOOA...
30 .........AYCCYOYYYOYCCYOOONCCCCNNOYYOA....
31 .........AOYCYOYYYYOYCCCYYYNNNNNOYYOOA....
32 ..........AYCCYOYYYYOYYCCCYBBBNOYYOOA.....
33 ..........AOYCCYOYYYYOOYYYYBBNNYYOOA......
34 ...........AOYCCYOOYYYYOOOOBBNYYOOA.......
35 ............AOYYCCYOOOOOOOBBBNYOOA........
36 .............AOYYCCYYYYYYYBBNNOOA.........
37 ..............AAOYYYYYYYYYYNNOOA..........
38 ................AOOYYYYYYOOOOAA...........
39 .................AAAOOOOOOAAA.............
40 ....................AAAAAA................
"""
if __name__=='__main__':
    if 'geo' in sys.argv:                                               # the construction and the hand strokes ART came from
        from set02_patch import *
        g=patch(paint().rows(),STROKES);g.pop(23);ruler(g)
    else: run('P0965',s,39,39,art=ART,edge=.09)
