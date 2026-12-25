"""P0849: a plump corn cob as a tower: blue windows between the golden kernels, two big green leaves hugging its foot, a little door."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set10 import move
import numpy as np
s=Scene(yaw=0,pitch=14)
prof=[(2.35,0),(2.65,1.2),(2.72,2.8),(2.6,4.8),(2.2,6.8),(1.6,8.2),(.85,9.0),(.2,9.3)]
win=Mat('NBS',share=(.2,.55,.25),line='N')
NC=16;RH=.82
def cell(P): a=np.degrees(np.arctan2(P[:,0],P[:,2]))+360;return a/(360/NC)+.5,P[:,1]/RH
def pat(P):
    u,v=cell(P);o=np.full(len(P),-1);i=np.floor(u).astype(int);j=np.floor(v).astype(int);fu=u-i;fv=v-j
    o[(i%2==0)&(j%2==1)&(j>2)&(j<10)&(np.abs(fu-.5)<.40)&(np.abs(fv-.5)<.40)]=0;return o
def cob(P):
    u,v=cell(P);fu=u-np.floor(u)-.5;fv=v-np.floor(v)-.5;b=.16*np.sqrt(np.clip(1-(2*np.abs(fu))**3,0,1)*np.clip(1-(2*np.abs(fv))**3,0,1))
    return (turned(prof,.1)(P)-b+.05)*.7
s.add(cob,Mat('AOYC',share=(.12,.25,.5,.13),line='A',pattern=pat,subs=(win,)))
leaf=Mat('MGL',share=(.3,.5,.2),line='M')
def lf(k):
    """A husk leaf: wide at the foot, hugging the cob, its tip bent outwards."""
    c=[(k*1.0,.3,2.35),(k*2.0,1.5,2.2),(k*2.75,3.0,1.6),(k*3.45,4.5,1.1),(k*4.3,5.5,.9)];r=[1.05,1.35,1.15,.75,.18]
    return melt(.5,*[at(cap((0,0,0),tuple(np.array(b)-np.array(a)),p,q),*a) for a,b,p,q in zip(c,c[1:],r,r[1:])])
for k in(-1,1): s.add(lf(k),leaf)
s.add(at(box(.72,1.0,.3,.25),0,1.0,2.85),Mat('EA',line='E'))
move(s,0,-4.6)
def paint():
    """The model in clean cells: kernels laid round the cob (columns closer at its sides, rows bent), blue windows for some of them, the leaves, the door."""
    from set10 import C
    c=C(44,46);X,Y=c.X,c.Y;ox=9;cx=ox+12
    def stamp(rows,x,y,on=None):
        for j,r in enumerate(rows):
            for i,q in enumerate(r):
                if q!='.' and 0<=y+j<46 and (on is None or on[y+j,x+i]): c.g[y+j,x+i]=q
    yy=[1.0,2.4,4.6,7.6,11.0,15,44];rr=[2.2,4.4,6.6,8.8,10.4,11.02,11.02]
    rad=np.interp(Y,yy,rr);cob=(np.abs(X-cx)<rad)&(Y>1.0)&(Y<41);c.rim(cob,'A');c.put(cob,'O');c.put(cob&(X>cx+7),'A')
    win=('NNNN','SSBB','SBBB');K=[(-11,3,3),(-7,4,1),(-2,4,0),(3,4,1),(8,3,3)]
    for k in range(-1,11):
        for i,(x0,w,off) in enumerate(K):
            y=1+4*k-off+4
            if i in(0,2,4) and k%2==1 and k<8 and (k>1 or i==2): r=[q[:w] if i<4 else q[-w:] for q in win];r=('NNN','BBB','BBN') if i==4 else ('NNN','SBB','BBB') if i==0 else win
            else: r={0:('CCY','CYY','YYY'),1:('CCYY','CYYY','YYYY'),2:('CCYY','CYYY','YYYY'),3:('CYYY','YYYO','YYOO'),4:('YYO','YOO','OOO')}[i]
            stamp(r,cx+x0,y,cob)
    def leaf(side,pts,rib,ramp):
        P=[(cx+side*x,y) for x,y in pts];m=c.poly(P,8)&(Y<43);c.rim(m,'M');c.put(m,ramp[1]);c.put(m&~c.shift(m,-side*0+(-2 if side>0 else 0) or 0,0) ,ramp[1])
        return m
    PT=[(16.3,17.6),(12.9,22.2),(9.8,27.2),(6.6,32.6),(4.4,37.4),(3.4,41.2),(7.6,42.2),(12.0,39.6),(15.2,34.2),(16.6,27.6),(17.2,21.6)]
    for side in(-1,1):
        m=leaf(side,PT,None,'MGL')
        ry=[17,19,25,32,38,43];rx=[16.4,16.0,13.8,11.0,8.0,6.4]
        rib=c.line([(cx+side*a,b) for a,b in zip(rx[1:-1],ry[1:-1])],1.3);xr=np.interp(Y,ry,[cx+side*v for v in rx])
        if side<0: c.put(m&(X<xr-1.6)&(X>xr-3.7)&(Y>21)&(Y<36),'L');c.put(m&(X>xr+3.0)&(Y>27),'M')
        else: c.put(m&(X>xr+2.0),'M');c.put(m&(X<xr-1.5)&(X>xr-3.6)&(Y>23)&(Y<37),'L')
        c.put(m&rib,'M');c.put(m&(Y>39.5),'M')
    door=(np.abs(X-cx)<3)&(Y>32)&(Y<42)&~((np.abs(X-cx)>2)&(Y<33));c.put(c.grow(door)&(Y<42),'A');c.put(door,'N')
    stamp(('SSBB','SBBB','BBBB','NNNN','SBBB','BBBB','BBBB'),cx-2,34)
    c.put((np.abs(X-cx)<5)&(Y>41)&(Y<42),'A')
    return c
ART="""
 0 ................AAAA................
 1 ..............AACCYYAA..............
 2 .............AYOCYYYOYA.............
 3 ............AOOOYYYYOOOA............
 4 ...........ACYYOOOOOOCYYA...........
 5 ..........ACYYYOCCYYOYYYOA..........
 6 .........AOYYYYOCYYYOYYOOAA.........
 7 ........AYOOOOOOYYYYOOOOOAAA........
 8 ........AYOCCYYOOOOOOCYYYAAA........
 9 .......AOOOCYYYONNNNOYYYOAAAA.......
10 .......ACYOYYYYOSSBBOYYOOAYYA.......
11 .......AYYOOOOOOSBBBOOOOOAYOA.......
12 ......AYYYOCCYYOOOOOOCYYYAOOOA......
13 ......AOOOOCYYYOCCYYOYYYOAAAAA......
14 ......ANNNOYYYYOCYYYOYYOOANNNA......
15 ......ASBBOOOOOOYYYYOOOOOABBBA......
16 ......ABBBOCCYYOOOOOOCYYYABBBA......
17 .MM...AOOOOCYYYONNNNOYYYOAAAAA...MM.
18 MGGM..ACCYOYYYYOSSBBOYYOOAYYOA..MGGM
19 MGMGM.ACYYOOOOOOSBBBOOOOOAYOOA.MGMGM
20 MGMGM.AYYYOCCYYOOOOOOCYYYAOOOA.MGMGM
21 MGMMGMAOOOOCYYYOCCYYOYYYOAAAAAMGMMGM
22 MLGMGMANNNOYYYYOCYYYOYYOOANNNAMGMGGM
23 MLGMGGMSBBOOOOOOYYYYOOOOOABBBMLGMGMM
24 MLGMMGGMBBOCCYYOOOOOOCYYYABBMLGMMGMM
25 MLLGMGGMOOOCYYYONNNNOYYYOAAAMLGMGGMM
26 MLLGMGGGMYOYYYYOSSBBOYYOOAYMLLGMGMMM
27 MLLLMMGGMYOOOOOOSBBBOOOOOAYMLGMMGMMM
28 .MLLGMGGGMOCCYYOOOOOOCYYYAMLLGMGMMM.
29 .MLLGMMGGMMCYYYOCCYYOYYYOMLLGMMGMMM.
30 .MGLLGMGGMMYYYYOCYYYOYYOOMLLGMGGMMM.
31 .MGLLGMGGGMMOOOOAAAAOOOOMGLLGMGMMMM.
32 .MGGLLGMGGMMCYYANNNNACYYMLLGMGGMMMM.
33 ..MGLLGMGGGMMYANNNNNNAYMGLLGMGMMMM..
34 ..MGGLLMMGGMMYANSSBBNAYMLLGMMGMMMM..
35 ..MGGLLGMGGGMMANSBBBNAMGLLGMGMMMMM..
36 ...MGGGGGMGGMMANBBBBNAMLLGMGGMMMM...
37 ...MGGGGGMGGGMANNNNNNAGGGGMGMMMMM...
38 ....MGGGGGGGGMANSBBBNAGGGGGGMMMM....
39 .....MGGGGGGGMANBBBBNAGGGGGGMMM.....
40 ......MMMMMMMMANBBBBNAMMMMMMMM......
41 .......MMMMMMAAAAAAAAAAMMMMMM.......
"""
if __name__=='__main__':
    if 'paint' in sys.argv:
        from set10 import finish
        finish('P0849',paint(),save,trim)
    else: run('P0849',s,34,40,art=ART)
