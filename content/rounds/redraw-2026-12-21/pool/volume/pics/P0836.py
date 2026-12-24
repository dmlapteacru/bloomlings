"""P0836: a wooden chess knight carries a big red apple on its back, four squares of the board under it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
wood=Mat('AYC',share=(.26,.56,.18),line='E');mane=Mat('EA',share=(.30,.70),line='E');red=Mat('ERP',share=(.16,.68,.16),line='E')
leaf=Mat('MGL',share=(.3,.5,.2),line='M');stem=Mat('E',line='E');eye=Mat('J',line='J',small=True)
BX=.15
def squares(P): return np.where(P[:,1]<-.05,1,np.where((P[:,0]>BX)==(P[:,2]>0),0,-1))
side=Mat('AY',share=(.6,.4),line='E');lite=Mat('C',line='E',pattern=squares,subs=(Mat('E',line='E'),side))
s=Scene(yaw=-30,pitch=25)
s.add(at(box(2.6,.28,2.6,.06),BX,-.28,0),lite)
s.add(at(turned([(1.62,0),(1.68,.25),(1.60,.5),(1.32,.60),(1.32,.85),(1.1,1.05)],.1),.15,0,0),wood)
neck=tube([(.15,1.0,0),(.40,2.0,0),(.15,3.0,0),(-.35,3.9,0)],1.05,.92)
back=at(ell(1.25,.62,1.0),.70,1.45,0)
head=melt(.45,at(ell(1.15,.98,.80),-.55,4.10,0,rz=20),cap((-1.1,3.95,0),(-2.10,3.30,0),.68,.62),at(ell(.72,.72,.55),-.55,3.55,0))
s.add(melt(.5,neck,back,head),wood)
for z in(-.40,.40): s.add(at(cone(.33,.07,.52,.05),.0,5.15,z,rz=-10,rx=z*24),wood)
for x,y,r in((-.75,5.02,.40),(-.1,5.05,.42),(.52,4.75,.50),(.98,4.15,.52),(1.12,3.45,.5)): s.add(at(ell(r,r*.88,.62),x,y,.05),mane)
for z in(-1,1): s.add(at(ell(.26,.34,.16),-.98,4.28,z*.76),eye)
A=(2.0,2.95,.45)
s.add(at(melt(.5,at(ball(1.1),-.38,.22,0),at(ball(1.1),.38,.22,0),at(ball(1.1),0,.22,.38),at(ball(1.1),0,.22,-.38),at(ball(1.),0,-.42,0)),*A),red)
s.add(cap((A[0],A[1]+1.05,A[2]),(A[0]+.12,A[1]+1.75,A[2]),.17,.15),stem);s.add(at(ell(.66,.18,.36),A[0]+.76,A[1]+1.62,A[2]+.1,rz=24,rx=25),leaf)
def paint():
    """The board and the turned foot by construction, the horse and the apple from the model over them."""
    from set02_geo import V
    s.cells(40,40);l=s.last;cx,cy,k=l['cx'],l['cy'],l['k'];w,h=46,46;c=V(w,h,s.yaw,s.pitch,k,w/2-cx*k,h/2+cy*k);B=2.6;L,R,F,K=BX-B,BX+B,B,-B;D=-.56
    f=c.quad((L,0,F),(R,0,F),(R,D,F),(L,D,F));r=c.quad((R,0,F),(R,0,K),(R,D,K),(R,D,F));t=c.quad((L,0,F),(R,0,F),(R,0,K),(L,0,K));c.rim(t|f|r,'E');c.put(f,'Y');c.put(r,'A')
    c.put(t,'C');c.put(c.quad((BX,0,F),(R,0,F),(R,0,0),(BX,0,0)),'E');c.put(c.quad((L,0,0),(BX,0,0),(BX,0,K),(L,0,K)),'E')
    def ring(r,y0,y1,ln='E'):
        x0,v0=c.p(BX,y0,0);x1,v1=c.p(BX,y1,0);q=math.sin(math.radians(s.pitch));lo=c.ell(x0,v0,r*k,r*k*q);up=c.ell(x1,v1,r*k,r*k*q)
        m=lo|up|((abs(c.X-x0)<r*k)&(c.Y>v1)&(c.Y<v0));c.rim(m,ln);u=(c.X-x0)/(r*k);c.put(m,'Y');c.put(m&(u>.38),'A');c.put(m&(u<-.35)&(u>-.8),'C');c.put(up,'Y');c.put(up&(u<-.1),'C');return m
    ring(1.74,0,.48);ring(1.46,.54,.90,'E')
    # the horse
    body=c.poly([(14.6,30.2),(13.9,26.8),(14.9,22.8),(15.6,19.8),(14.6,18.5),(11.6,16.9),(8.8,17.4),(6.6,16.4),(6.1,13.9),(7.8,11.4),(10.6,8.9),(13.4,6.6),(16.5,4.7),(20,4.2),(24,6),(26.5,11),(27.5,18),(28.5,24),(31.5,27.5),(30.5,30.2),(23,31.2)],8)
    ear2=c.poly([(21.6,6.5),(23.8,1.9),(25.2,7.6)]);c.rim(ear2,'E');c.put(ear2,'A')
    for x,y,r in((25.6,8.0,2.9),(27.4,11.8,2.9),(28.0,15.8,2.7)): m=c.ell(x,y,r,r*.95);c.rim(m,'E');c.put(m,'A')
    c.rim(body,'E');c.put(body,'Y')
    c.put(body&~c.shift(body,2,2)&(c.X<20),'C');c.put(body&~c.shift(body,-2,-1)&(c.X<20)&(c.Y>16),'A');c.put(body&(c.X>21.4)&(c.Y>12),'A')
    ck=c.ell(14.6,13.6,3.9,4.2);c.put(ck&~c.shift(ck,-1,-1)&(c.X>13.5)&(c.Y>12),'A',body)
    for x,y,r in((23.6,16.8,2.6),(24.2,12.4,3.0),(22.2,8.2,3.1),(17.6,5.6,2.7)): m=c.ell(x,y,r,r*.95);c.rim(m,'E');c.put(m,'A')
    ear=c.poly([(17.4,7.2),(19.0,1.2),(21.6,7.4)]);c.rim(ear,'E');c.put(ear,'Y');c.put(ear&~c.shift(ear,1,0),'C')
    c.put((abs(c.X-13)<1.5)&(abs(c.Y-10.5)<2),'J');c.put((abs(c.X-12)<.6)&(abs(c.Y-9.5)<.6),'C');c.put((abs(c.X-8.5)<.6)&(abs(c.Y-13)<1),'E');c.put(c.line([(7,16),(10.5,15.4)],.9),'E',body)
    # the apple on its back
    ap=c.poly([(30.8,13.6),(27.4,11.8),(24.0,13.4),(22.7,18),(24.3,23.4),(27.9,27.2),(30.8,26.6),(33.8,27.2),(37.4,23.4),(38.9,18),(37.6,13.4),(34.2,11.8)],8)
    c.rim(ap,'E');c.put(ap,'R');c.put(ap&~c.shift(ap,-1,-1)&(c.X+c.Y>50),'E');c.put(c.ell(27.6,16.2,2.7,2.9),'P',ap);c.put((abs(c.X-27)<1)&(abs(c.Y-15)<1),'C')
    c.put(c.ell(30.8,13.4,2.6,1.2),'E',ap);c.put(c.line([(30.8,13.5),(31.4,8.6)],2),'E')
    lf=c.ell(35.4,8.9,4.0,2.1,-18);c.rim(lf,'M');c.put(lf,'G');c.put(lf&~c.shift(lf,0,1),'L')
    return c
STROKES=[
(1,16,'......'),
(2,15,'....EE.'),
(3,14,'....ECYE'),
(4,13,'..EEEECYYE'),
(5,13,'EEAAAECYYEAAEAAE'),
(6,12,'EAAAAAECYYEAAAEAAE'),
(7,11,'EEAAAAEEYYEAAAAEAAE'),
(8,10,'ECCEAAECYYEEAAAEEEEE'),
(9,9,'ECCCCEECYYYYEEEEAAAAE'),
(10,8,'ECCCCJJJYYYYYEAAAEAAAE'),
(11,7,'ECCCCCJCJYYYYYEAAAAEAE'),
(12,6,'EECCCCCJJJYYYYYEAAAAE'),
(13,5,'ECEECCCYJJJYYYAYYEAAE'),
(14,5,'ECCCCCYYYYYYYYAYYEAE'),
(15,5,'EYEEEEYYYYYYYAAYYEAE'),
(16,6,'EAAAAYYYYYAAYYYEAE'),
(29,32,'E'),
(30,12,'ECEAAAAAAAAAAAAAAAEAE'),
(31,12,'ECCEEEEEEEEEEEEEEEEAAE'),
(32,12,'ECCCCCCYYYYYYYAAAAAAE'),
(33,13,'ECCCCCCYYYYYYYAAAAAE'),
(34,14,'ECCCCCYYYYYYYAAAAE'),
(35,15,'EECCCYYYYYYYAEE'),
]
if __name__=='__main__':
    from set02_patch import *
    if 'geo' in sys.argv: g=paint().rows();ruler(g);g=patch(g,STROKES);ruler(g);save('P0836',g)
    else: run('P0836',s,40,40,edge=.16)
