"""P1123: a plump raccoon dog, a big head with a dark mask and round furry cheeks, its two paws holding a red apple under the chin."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set10 import move
import numpy as np
s=Scene(yaw=-20,pitch=8)
mask=Mat('D',line='D');cream=Mat('ZC',share=(.2,.8),line='A')
def pat(P):
    Q=P-np.array([0,4.8,0]);o=np.full(len(P),-1);x=np.abs(Q[:,0]);y=Q[:,1];f=Q[:,2]>.2
    o[f&(((x-1.45)/1.30)**2+((y+.10+.45*(x-1.3))/.88)**2<1)]=0
    o[f&(((x-1.25)/.85)**2+((y-1.12)/.36)**2<1)]=1
    o[f&(x>.8)&(y<-1.10-.12*x)]=1
    return o
fur=Mat('AZ',share=(.32,.68),line='E',pattern=pat,subs=(mask,cream))
plain=Mat('AZ',share=(.35,.65),line='E')
ch=[at(ell(1.45,1.2,1.25),k*1.9,4.0,.4) for k in(-1,1)]+[at(cone(.55,.05,.6,.05),k*3.25,3.75,.4,rz=k*-115) for k in(-1,1)]
s.add(melt(.5,at(ell(2.75,2.15,2.0),0,4.8,0),*ch),fur)
for k in(-1,1):
    s.add(at(ell(.95,.95,.5),k*2.0,6.65,-.2,rz=-k*20),plain);s.add(at(ell(.55,.55,.3),k*2.0,6.62,.18,rz=-k*20),mask)
    s.add(at(ell(.50,.62,.3),k*1.15,4.85,1.93,ry=k*16),Mat('J',line='J'))
s.add(at(ell(1.05,.78,.95),0,4.0,1.75),cream);s.add(at(ell(.42,.32,.3),0,4.42,2.62),Mat('J',line='J'))
s.add(at(ell(2.2,2.2,1.7),0,1.7,-.7),Mat('EA',share=(.35,.65),line='E'))
ap=melt(.5,at(ball(1.30),-.45,0,0),at(ball(1.30),.45,0,0));s.add(at(ap,0,1.5,2.2),Mat('ERP',share=(.20,.62,.18),line='E',gloss=.15))
for k in(-1,1): s.add(melt(.3,cap((k*2.1,2.3,.3),(k*2.0,1.2,2.0),.66),at(ell(.75,.62,.72),k*1.62,1.0,2.9)),Mat('ED',share=(.35,.65),line='E'))
s.add(tube([(.1,2.5,2.4),(.15,2.9,2.7),(.45,3.2,2.9)],.16),Mat('E',line='E'))
s.add(at(ell(.75,.34,.2),1.15,3.0,2.9,rz=18),Mat('MG',line='M'))
move(s,0,-3.6)
def paint():
    """The model in clean cells: ears, body, head with its mask, the apple, the two paws round it."""
    from set10 import C,tone,ball_
    c=C(40,42);X,Y=c.X,c.Y
    def stamp(rows,x,y):
        for j,r in enumerate(rows):
            for i,q in enumerate(r):
                if q!='.': c.g[y+j,x+i]=q
    b=c.ell(16.5,27.5,11.0,8.2);c.rim(b,'E');tone(c,b,ball_(c,16.5,27.5,11,8.2),'EA',(-.45,))
    for x,y in((7.6,5.4),(23.6,5.6)):
        e=c.ell(x,y,3.9,3.9);c.rim(e,'E');tone(c,e,ball_(c,x,y,3.9,3.9),'AZ',(-.45,));c.put(c.ell(x+.2,y+.8,2.3,2.5),'D')
    hx,hy=15.8,13.6
    h=c.ell(hx,hy,11.4,8.5)|c.poly([(4.2,12),(1.8,18.2),(6,21.0),(25.5,21.2),(30.2,18.6),(27.4,12)],4)
    c.rim(h,'E');v=ball_(c,hx,hy,12.8,9.4);tone(c,h,v,'AZ',(-.56,))
    c.put(h&(Y>17)&(X<27)&~((X>24)&(Y>19)),'C');c.put(h&(Y>17)&(X>=26),'Z')
    fx=14.0
    c.put(c.ell(8.4,9.4,3.3,2.3,-10)&h,'C');c.put(c.ell(19.8,9.4,3.6,2.3,10)&h,'C')
    c.put(c.ell(7.4,14.6,4.6,4.0,-30)&h,'D');c.put(c.ell(20.9,14.6,5.2,4.0,30)&h,'D')
    c.put(c.ell(fx,17.8,4.2,3.6)&h,'C')
    eye=('.CCCC.','CCJJJC','CJCCJC','CJCJJC','CCJJJC','.CCCC.')
    stamp(eye,6,11);stamp(eye,17,11)
    stamp(('JJJJ','JJJJ','.JJ.'),12,16);stamp(('.J..','JJJJ'),12,19)
    ax,ay=14.8,28.2;a=c.ell(ax-2.3,ay,5.2,5.9)|c.ell(ax+2.3,ay,5.2,5.9);c.rim(a,'E');v=ball_(c,ax,ay,7.5,5.9);tone(c,a,v,'ERP',(-.78,.55))
    for k,x in((-1,6.6),(1,23.2)):
        m=c.line([(x+k*1.6,25.0),(x+k*1.0,28.6),(x-k*1.3,31.0)],4.6);c.rim(m,'E');v=ball_(c,x,28.5,4,5);tone(c,m,v,'DX',(.35,))
    c.put(c.line([(15.2,25),(16.0,22.3)],1.6),'E');l=c.ell(19.6,22.6,3.2,1.6,-14);c.rim(l,'E');c.put(l,'G')
    return c
ART="""
 0 ......EEE.............EEE.......
 1 ....EEZZZEE.........EEZZZEE.....
 2 ...EZZDDDZZEEEEEEEEEZZDDDZZE....
 3 ...EZZDDDDEEZZZZZZZEEEDDDDZE....
 4 ...EZZDDEEZZZZZZZZZZZZEEDDAE....
 5 ...EZZDEZZZZZZZZZZZZZZZZEDAE....
 6 ....EZEZCCCCZZZZZCCCCCZZZEE.....
 7 .....EZCCCCCCZZZCCCCCCCZZZE.....
 8 ....EZCCDDDDCCZCCDDDDDCCZZE.....
 9 ...EEZCDDDDDDCZCDDDDDDDDCZZE....
10 ..EZZDDDDDDDDDZDDDDDDDDDDZZZEE..
11 .EZZDDDDJJJJDDZDDJJJJDDDDDZZAAE.
12 EZZDDDDCJCCJCDZDCJCCJCDDDDDAAAE.
13 EZZDDDDCJCJJCDZDCJCJJCDDDDDAAAAE
14 EZZDDDDCJJJJCDCDCJJJJCDDDDDAAAAE
15 .EZDDDDDCCCCDCCCDCCCCDDDDDAAAAAE
16 .ECDDDDDDDDCJJJJJCDDDDDDDCZZZZE.
17 .ECCDDDDDCCCCJJJCCCCDDDDCCZZZZE.
18 ..ECCCCCCCCCCCJCCCCCCCCCCZZZZE..
19 ..EECCCCCCCCJJCJJCCCCCCCZZZZEE..
20 ...EEAAAAEEEEEEEEEGGGGEAAAEE....
21 ..EAAAAEEPPPPEEEGGGGGGEEAAAAE...
22 ..EXXXEPPPPPPREEEEEEERRREXXDE...
23 .EXXXXEPPCCPPREERRRRRRRREXXDDE..
24 .EXXXDEPPCPPRRRRRRRRRRRREXDDDE..
25 .EXXDDEPPPPRRRRRRRRRRRRREXDDDE..
26 .EXDDDDEPPRRRRRRRRRRRRAEXDDDDE..
27 .EDDDDDEPRRRRRRRRRRRRRAEXDDDDE..
28 .EDDEDDDERRRRRRRRRRRRAEDDDEDDE..
29 ..EDEDDDERRRRRRRRRRRAAEDDDEDE...
30 ...EEDDEEERRRRRRRAAAEEEDDEEE....
31 .....EEE..EEEERRREEEE..EEE......
"""
if __name__=='__main__':
    if 'paint' in sys.argv:
        from set10 import finish
        finish('P1123',paint(),save,trim)
    else: run('P1123',s,31,33,art=ART)
