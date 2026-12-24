"""P1007: a smooth blue boulder with a wide golden vein, a plump pink cable-knit cuff round it, a cream tassel at the side."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set10 import move
import numpy as np
s=Scene(yaw=20,pitch=20)
def seg(P,a,b,w):
    a=np.array(a);b=np.array(b);d=b-a;p=P[:,:2];t=np.clip(((p-a)@d)/(d@d),0,1);return ln(p-a-t[:,None]*d)<w
VE=[(-4.6,3.2),(-3.3,3.0),(-2.7,2.0),(-1.6,1.5),(-1.2,.3),(-.4,-.6)]
def pat(P):
    o=np.full(len(P),-1);m=np.zeros(len(P),bool)
    for a,b in zip(VE,VE[1:]): m|=seg(P,a,b,.33)
    m|=seg(P,(-2.7,2.0),(-1.9,3.2),.26)|seg(P,(-1.9,3.2),(-2.0,4.6),.26)
    m|=seg(P,(2.9,3.6),(3.6,2.4),.3)|seg(P,(3.6,2.4),(3.3,1.2),.3)|seg(P,(3.3,1.2),(3.9,0),.3)
    o[m&(P[:,2]>-1.2)]=0;return o
vein=Mat('AY',share=(.3,.7),line='A')
stone=Mat('NBS',share=(.30,.52,.18),line='N',pattern=pat,subs=(vein,))
def smax(k,*fs):
    def f(P):
        d=fs[0](P)
        for g in fs[1:]: e=g(P);h=np.maximum(k-np.abs(d-e),0)/k;d=np.maximum(d,e)+h*h*k/4
        return d
    return f
def plane(n,c): n=np.array(n,float);n/=ln(n);return lambda P:P@n-c
body=smax(.7,at(ell(4.7,3.3,3.0),0,2.0,0),lambda P:-P[:,1],plane((-.25,1,.18),4.15),plane((-1,.55,.55),4.05),plane((1,.45,.35),4.35),plane((-.25,-.35,1),2.05),plane((.55,.15,1),3.0),plane((-1,-.7,.3),3.0))
s.add(body,stone)
X0=.95;HW=1.35
def band(P):
    a=np.arctan2(P[:,1]-1.9,P[:,2]);d=body(P);u=P[:,0]-X0;puff=.45+.18*np.cos(np.clip(u/HW,-1,1)*math.pi)
    return np.maximum(d-puff,np.abs(u)-HW)*.7
def roll(x):
    def f(P): d=body(P)-.30;return (np.hypot(d,P[:,0]-x)-.42)*.8
    return f
def cable(P):
    """Two strands plaited down the middle of the cuff, a groove each side of them."""
    a=np.arctan2(P[:,1]-1.9,P[:,2])*3.4;u=(P[:,0]-X0);o=np.full(len(P),-1);T=2.0
    c1=.42*np.sin(a*math.pi/T);d=np.full(len(P),9.);
    f1=np.abs(u-c1);f2=np.abs(u+c1);over=np.cos(a*math.pi/T)>0;top=np.where(over,f1,f2);bot=np.where(over,f2,f1)
    in1=top<.36;in2=bot<.36
    edge=((top>=.36)&(top<.50))|((~in1)&(bot>=.36)&(bot<.5)&(top>.5));o[edge]=0
    o[in1&(top<.16)]=1
    return o
dk=Mat('R',line='R');lt=Mat('K',line='R')
s.add(band,Mat('RP',share=(.2,.8),line='R',pattern=cable,subs=(dk,lt)))
edge=Mat('RPK',share=(.25,.55,.20),line='R')
for x in(X0-HW-.05,X0+HW+.05): s.add(roll(x),edge)
tas=Mat('ZC',share=(.3,.7),line='A')
s.add(tube([(X0+1.5,2.5,2.9),(X0+2.3,2.1,3.3),(X0+2.6,1.4,3.5)],.24),tas)
s.add(at(ball(.58),X0+2.6,1.25,3.6),tas)
s.add(at(cone(.95,.5,.85,.15),X0+2.75,.25,3.75,rz=8),tas)
move(s,0,-2)
def paint():
    """The boulder in broad planes with its vein; the cuff round its lower half: a folded brim and a ribbed body, the ribs closing up at the sides; the tassel."""
    from set10 import C,tone,ball_
    c=C(48,44);c.X=c.X-1;X,Y=c.X,c.Y;cx=18.0
    st=c.poly([(2.2,20),(2.8,13.2),(7.2,5.4),(14.4,0.8),(22.6,1.4),(25.4,5.2),(31.6,8.4),(34.6,15.2),(34.0,28),(30.0,34.2),(23,37.4),(12,37.4),(5.4,33.8),(2.4,28)]);c.rim(st,'N');c.put(st,'B')
    c.put(st&c.poly([(5.6,6.8),(14.4,-1),(22.8,0),(21.6,7.0),(14.6,9.8),(8.4,9.8)]),'S')
    c.put(st&c.poly([(22.6,9.2),(26.4,10.8),(32.4,8.0),(45,8),(45,45),(18,45),(24,33),(26.0,18)]),'N')
    c.put(st&(Y>34.6)&(X>8),'N')
    c.put(st&c.poly([(7.4,8.6),(10.0,5.4),(13.6,4.0),(13.6,5.8),(10.8,7.2),(9.0,9.2)]),'C')
    V=[(20.8,.5),(18.8,5.6),(21.0,10.4),(16.4,14.4),(17.4,22)]
    v=st&(c.line(V,3.5,0)|c.line([(16.4,14.4),(11.0,15.0),(8.2,19.4)],2.7,0));c.put(v,'Y')
    c.put(v&~c.shift(v,-1,0),'A');c.put(v&~c.shift(v,1,0)&(Y<12),'C')
    ST=13.4;sag=4.6
    def ribs(rx,y0,h,puff,lit,foot):
        u=np.clip((X-cx)/rx,-1,1);top=y0+sag*np.sqrt(1-u*u);d=Y-top;w=rx+puff*np.sin(np.clip(d/h,0,1)*np.pi)
        m=(np.abs(X-cx)<w)&(d>0)&(d<h);c.rim(m,'R');c.put(m,'P')
        deg=lambda x:np.degrees(np.arcsin(np.clip((x-cx)/(rx+puff+.2),-1,1)));ix=lambda x:np.floor((deg(x)+ST/2)/ST);th=deg(X)
        first=ix(X)!=ix(X-1);second=ix(X-1)!=ix(X-2);groove=ix(X)!=ix(X+1)
        c.put(m&first&(th<40)&(d<h*lit),'K')
        c.put(m&(th>50)&~first,'R');c.put(m&groove,'R');c.put(m&(d>h-foot),'R')
        return m,d,th
    # the body: rows of knitted stitches, zigzags closing up at the sides
    rx,y0,h=16.6,18.0,11.2;u=np.clip((X-cx)/(rx+1.6),-1,1);d=Y-y0-sag*np.sqrt(1-u*u);w=rx-1.6+3.2*np.sin(np.clip(.14+.80*d/h,0,1)*np.pi)
    m=(np.abs(X-cx)<w)&(d>0)&(d<h);c.rim(m,'R');c.put(m,'P');th=np.degrees(np.arcsin(u))
    B=[-1,1,3,6,10,15,21,26,30,33,35,37];O={2:(0,1),3:(0,1,0),4:(0,1,1,0),5:(0,1,2,1,0),6:(0,1,2,2,1,0)};M=m.copy();per=5
    for x0,x1 in zip(B,B[1:]):
        n=x1-x0;uc=((x0+x1)/2-cx)/(rx+1.6);tp=int(round(y0+sag*math.sqrt(max(0,1-uc*uc))))
        for i,o in enumerate(O[n]):
            s_=M&(np.floor(X)==x0+i);k=(np.floor(Y)-tp-o-1)%per
            c.put(s_&(k==0),'R');c.put(s_&((k==1)|(k==2))&(2*i<n)&(th<40)&(d<h*.8),'K');c.put(s_&(k>=3)&(th>48),'R')
    c.put(m&(d>h-1.3),'R')
    m,d,th=ribs(17.9,13.4,5.2,.5,.8,0);c.put(m&(d<1.2)&(th<42)&(c.g!='R'),'K')
    # the tassel
    kx=34.6;kn=c.ell(kx,23.6,3.1,2.9);sk=c.poly([(kx-2,26),(kx+2,26),(kx+4.6,36.0),(kx,37.2),(kx-4.6,36.2)]);cord=c.line([(31.4,16.8),(33.8,17.6),(34.8,21)],2.0)
    m=cord|sk|kn;c.rim(m,'A');c.put(m,'C');c.put(kn&(ball_(c,kx,23.6,3.1,2.9)<-.4),'Z');c.put((Y>26)&(Y<27)&sk,'A')
    c.put(sk&(Y>27)&(X>kx+.4+(Y-25)*.24),'Z')
    for a in(-.24,.04): c.put(sk&(Y>30)&(np.abs(X-kx-(Y-25)*a)<.5),'Z')
    return c
ART="""
 0 ...............NNNNNNNNN.................
 1 .............NNSSSSSCYANN................
 2 ...........NNSSSSSSCYYABN................
 3 ..........NSSSSSSSSCYYABBN...............
 4 ........NNSSSCCSSSCYYASBBBN..............
 5 .......NSSSCCCCSSSCYYASBBBBNN............
 6 .......NSSCCCSSSSSCYYASBBBBBBNN..........
 7 ......NSSCCCSSSSSSSCYYABBBBBBBBNN........
 8 .....NBBCCCSSSSSSSSCYYABBBBBBBBBNN.......
 9 .....NBBBSSSSSSSBBBBCYYABBBBBBNNNN.......
10 ....NBBBBBBBBBBBBBBCYYYANNNNNNNNNNN......
11 ....NBBBBBBBBBBBBBCYYYABNNNNNNNNNNN......
12 ...NBBBBBBBBBBBBBYYYYABBBNNNNNNNNNN......
13 ...NBBBBBBBBBYYYYYYYABBBBNNNNNNNNNNNR....
14 RKRNBBBBBBBYYYYYYYYABBBBBBNNNNNNNNNRRR...
15 RKRRRRBBBBYYYYYYYYABBBBBBBNNNNNAAAAPRR...
16 RKRKRKRRRRRYBBBBYYABBBBBBBNRRRACCCCARR...
17 RKRKRKKKRKKRRRRRRRRRRRRRRRRKRKKACCCCAR...
18 RKRKRKPPRKKKRKKKRKKKRKKKRKKKRKPPAACCAR...
19 RPRKRKPPRKPPRKPPRKPPRKPPRKPPRKPPRACCAR...
20 .RRPRKPPRKPPRKPPRKPPRKPPRKPPRKPPRAACCA...
21 RRRRRPPPRPPPRKPPRKPPRKPPRKPPRPPPACCCCCA..
22 RPKRRRRRRRPPRPPPRPPPRPPPRPPPRRRRACCCCCA..
23 RRPPRPPPPPRRRRRRRRRRRRRRRRRRPPPPACCCCCZA.
24 RKRRPRPPPRPPPPPPPPPPPPPPPPPPRPPPACCCZZZA.
25 RPKPPKRPRPRPPPPRRPPPPRRPPPPRKRPRACCZZZA..
26 RPPPPPKRPPKRPPRPKRPPRPKRPPRPPKRPAAAAAAA..
27 .RPPPPPKPPPKRRPPPKRRPPPKRRPPPPKPACCCCZA..
28 .RPPRPPPPPPPKPPPPPKPPPPPKPPPPPPPACCCCZA..
29 .RRRPRPPPRPPPPPPPPPPPPPPPPPPRPPPACCZCCZA.
30 ..RPPKRPRPRPPPPRRPPPPRRPPPPRKRPACCCZCCZA.
31 ..RRPPKRPPKRPPRPKRPPRPKRPPRPPKRACCCZCCZA.
32 ...RRRRPPPPKRRPPPKRRPPPKRRPPPPRACZCZCCZA.
33 .....NRRRRRRRRRRRRRRRRRRRRRRRRRACZCCZCCZA
34 ......NNBBBBBRRRRRRRRRRRRNNNNNACCZCCZCCZA
35 ........NNNNNNNNNNNNNNNNNNNNNNACZCCCZCCZA
36 ...........NNNNNNNNNNNNNNN.....AZCCCZCAA.
37 ................................AAAAAA...
"""
if __name__=='__main__':
    if 'paint' in sys.argv:
        from set10 import finish
        finish('P1007',paint(),save,trim)
    else: run('P1007',s,38,32,art=ART)
