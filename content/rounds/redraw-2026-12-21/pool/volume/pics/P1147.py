"""P1147: a big golden ginkgo leaf, plump and pleated like a shell, a small lime one behind it, one thick golden stem.
The model gave the form; the cells were painted (set20_1147.py) and gone over by hand."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
def fan(R,half,lobes,notch,th,amp,bowl):
    """A ginkgo fan: its foot at 0,0; `half` its half angle (degrees), pleats running from the foot, the middle split by a notch."""
    H_=math.radians(half)
    def f(P):
        x,y,z=P[:,0],P[:,1],P[:,2];a=np.arctan2(x,y+.02);r=np.hypot(x,y);u=a/H_
        e=R*(1-.10*u*u)+.30*np.abs(np.sin(u*lobes*np.pi/2+np.pi/2*(lobes%2)))
        e=e-notch*np.exp(-(a/.085)**2)
        k=np.clip(r/R,0,1);h=amp*np.sin(u*lobes*np.pi+np.pi/2)*k**1.2+bowl*(k**2)*(u*u-.5)
        t=th*np.sqrt(np.clip(1-np.clip(k,0,1)**6*.6,0,1))
        d=np.stack([(r-e)*.8,(np.abs(a)-H_+.20*np.sin(np.clip(r/R,0,1)*np.pi))*np.maximum(r,.15)*.8,np.abs(z-h)-t],-1)
        q=d+.14;return (np.minimum(q.max(-1),0)+ln(np.maximum(q,0))-.14)*.55
    return f
def veins(n,lim):
    def g(P,Q):
        a=np.arctan2(Q[:,0],Q[:,1]+.02);r=np.hypot(Q[:,0],Q[:,1]);return a,r
    return g
BIG=dict(x=0,y=0,z=0,rx=-6,ry=-10,rz=9);SM=dict(x=.35,y=-.55,z=-1.0,rz=-100,ry=-20)
gold=Mat('AOYC',share=(.08,.24,.56,.12),line='E');lime=Mat('MGL',share=(.15,.3,.55),line='M',up=.2);stem=Mat('MGL',share=(.3,.5,.2),line='M')
s=Scene(yaw=16,pitch=8)
s.add(at(fan(4.5,74,6,1.7,.34,.26,1.0),**BIG),gold)
s.add(at(fan(3.2,58,4,1.0,.28,.18,.3),**SM),lime)
s.add(melt(.3,tube([(0,.35,.05),(-.2,-.7,.15),(-.75,-1.8,.3),(-1.6,-2.5,.35)],.36,.30),at(ball(.42),-1.65,-2.52,.35)),stem)
ART="""
 0 .......................EEE................
 1 .............EEEE.....EYYYEE..............
 2 ............EYYYYE....EYYYOOE.............
 3 ...........ECYYYYOE..ECYYYOOOEEEE.........
 4 .........EEYCCYYYOE..ECYYYOOOYYCCEE.......
 5 .......EEOOYCCYYYOOE.ECYYYOOOYCCYYYE......
 6 ......EYOOOYYCYYYYOEEYCYYYOOYYCYYYYE......
 7 .....EYYOOOOYYCYYYOEEYCYYOOOYCCYYYOOE.....
 8 ....EYYYYOOOYYCYYYOOEYYYYOOAYCYYYYOOE.....
 9 ....ECYYYYOOOYYYYYOOEYYYYOOAYCYYYOOOOEE...
10 ...EYCCYYYYOOAYYYYYOEYYYYOAYCYYYOOOOYYYE..
11 ...EYYCCYYYOOAAYYYYOYYYYYOAYYYYOOOOYYYYYE.
12 ..EOOYYCCYYYOOAYYYYOYYYYOOAYYYYOOAYYYYYYE.
13 .EOOOOYYCYYYYOOAYYYOOYYYOAYYYYOOAYYYYYYYYE
14 .EOOOOOAYYCYYYOAYYYOOYYYOAYYYOOAYYYYYYYYYE
15 ECCYOOOOAAYCYYYOAYYYOYYYAYYYYOAYYYYYYYYOOE
16 ECYYYYOOOAAYYYYOAYYYOYYYAYYYOAYYYYYYYOOOOE
17 EYYYYYYYOOOAYYYYOAYYOYYOAYYOAYYYYYEEEEEEE.
18 EYYYYYYYYYOOAAYYYAAYOYYAYYYAYYYEEE........
19 .EEEEEEEEEYYOAAYYYAYYYYAYYAYEEE...........
20 ..........EEEEOAAYYAYYAYYAYE..............
21 ..............EEAAYAYYAYAEE...............
22 ................EEAAYYAAE.................
23 ..................EAYYOE..........MMMMM...
24 ...................EAYOEMMMMMMMMMMLLLLMM..
25 ...................EYYOEGGLLLLLLLLLLLLLLM.
26 ...................EYYOEGMGGLLLLLLLLLLLLM.
27 ...................ECYOEGMMMMMMGGLLLLLLLLM
28 ...................ECYOEGGMGGGGMMMGLLLLLLM
29 ...................ECYOEMGGMLLGGGGMMGLLLLM
30 ..................ECYYOEMGGLMLLLLGGGGMMLLM
31 ..................ECYYOEMGGLLMLLLLLLGGGGM.
32 ..................ECYOE..MGMLGMLLLLLLLMMM.
33 .................ECYYOE..MGMGLGMLLLLLLM...
34 ...............EECYYOE...MGGMLLGMLLLLLLM..
35 ............EEECYYYYOE....MGMGLLGMLLLLLLM.
36 ...........ECYYYYYYOE.....MGGMLLLGMLLLLLM.
37 ..........ECYYYYYOEE......MGGMGLLLGMLLLM..
38 ..........ECYYYYOE.........MGGMLLLLLLLM...
39 ...........ECYOEE..........MGGGLLLLLLM....
40 ............EEE.............MMGGLLLMM.....
41 ..............................MMMMM.......
"""
if __name__=='__main__': run('P1147',s,38,38,art=ART)
