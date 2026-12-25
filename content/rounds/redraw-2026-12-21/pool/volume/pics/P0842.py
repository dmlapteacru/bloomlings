"""P0842: a low round stone well, its windlass lifting a wooden bucket with one big golden star; deep blue inside."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
from set10 import move
import numpy as np
s=Scene(yaw=-18,pitch=25)
R,T,Hh=3.75,.80,2.5
joint=Mat('D',line='D')
def stones(P):
    r=ln(P[:,[0,2]]);a=np.degrees(np.arctan2(P[:,0],P[:,2]))+360;o=np.full(len(P),-1)
    top=P[:,1]>Hh-.12;v=P[:,1]/1.2;row=np.floor(v).astype(int)
    k=(a+row*22)%44;o[(~top)&((k<4.4)|((v%1)<.16))]=0
    kt=(a+9)%36;o[top&(kt<4.4)]=0
    return o
stone=Mat('DXW',share=(.20,.55,.25),line='D',pattern=stones,subs=(joint,))
s.add(cut(at(cyl(R,Hh/2,.22),0,Hh/2,0),at(cyl(R-T,Hh,.1),0,Hh/2+.4,0)),stone)
s.add(at(cut(cyl(R-T+.12,Hh/2,0),cyl(R-T-.02,Hh)),0,Hh/2-.35,0),Mat('N',line='N'))
s.add(at(cyl(R-T+.1,.1),0,Hh-1.5,0),Mat('NB',share=(.4,.6),line='N'))
wood=Mat('EAZ',share=(.24,.56,.20),line='E')
top=Hh+6.0
for k in(-1,1): s.add(at(box(.46,(top+.9-Hh+.6)/2,.46,.12),k*(R-.40),(top+.9+Hh-.6)/2,0),wood)
s.add(at(cyl(.66,R-.6,.1,'x'),0,top,0),wood)
s.add(at(cyl(.36,.75,.1,'x'),R+.45,top,0),wood);s.add(at(box(.34,1.05,.34,.1),R+1.0,top-.75,0),wood);s.add(at(cyl(.36,.6,.1,'x'),R+1.6,top-1.6,0),wood)
by=Hh-1.0
hoop=Mat('D',line='D')
def hoops(P):
    o=np.full(len(P),-1);y=P[:,1]-by;o[(np.abs(y-.75)<.2)|(np.abs(y-2.05)<.2)]=0;return o
s.add(at(cut(cone(1.35,1.75,1.3,.12),at(cone(1.1,1.55,1.2),0,.4,0)),0,by+1.3,0),Mat('EAZ',share=(.25,.50,.25),line='E',pattern=hoops,subs=(hoop,)))
st=[]
for i in range(10):
    q=math.radians(90+36*i);r=2.45 if i%2==0 else 1.32;st.append((r*math.cos(q),r*math.sin(q)))
s.add(at(plate(st,.55,.3),0,by+3.75,.1,ry=18,rz=-6),Mat('OYC',share=(.24,.60,.16),line='A'))
s.add(cap((0,by+5.2,0),(0,top,0),.2),Mat('Z',line='E'))
s.add(at(both(torus(1.0,.2,'x')),0,top,0),Mat('Z',line='E'))
move(s,-.4,-5)
LT='C'
def paint():
    """The model in clean cells: the well's ring, its water, the posts and the windlass, the star, the bucket before it."""
    from set10 import C,tone,ball_
    c=C(44,46);cx,cy=18.0,27.0;X,Y=c.X,c.Y
    rx,ry=16.8,7.4;ix,iy=13.3,5.4;H=8.0
    top=c.ell(cx,cy,rx,ry);u=np.clip((X-cx)/rx,-1,1);front=cy+ry*np.sqrt(1-u*u)
    wall=(np.abs(X-cx)<rx)&(Y>cy)&(Y<front+H);body=top|wall
    c.rim(body,'D');deg=lambda x:np.degrees(np.arcsin(np.clip((x-cx)/rx,-1,1)));a=deg(X);dy=Y-front
    # the wall: under the ring two courses of stones, each lit on its upper left
    c.put(wall&~top,'X')
    for k,(y0,y1,ph) in enumerate(((0.0,4.4,4),(4.4,H+.2,25))):
        m=wall&~top&(dy>=y0)&(dy<y1);n=42;q=(a+ph+90)%n
        if k: c.put(m&(dy>=y0+1)&(dy<y0+2.)&(a<25)&(a>-45)&(q<28),LT)
        else: c.put(m&(dy>=y0+1)&(dy<y0+2.)&(a<25)&(a>-60)&(q<24)&(q>5),LT)
        c.put(m&(np.floor((deg(X-.5)+ph+90)/n)!=np.floor((deg(X+.5)+ph+90)/n))&(np.abs(a)<64),'D')
        if k: c.put(m&(dy<y0+1.0),'D')
    # the ring's stones
    c.put(top,LT);ang=np.degrees(np.arctan2((X-cx)/rx,(Y-cy)/ry));c.put(top&(ang>30)&(ang<152),'X')
    hole=c.ell(cx,cy-.1,ix,iy)
    for q in(-150,-112,-66,-34,34,66,112,150):
        s_,k_=np.sin(np.radians(q)),np.cos(np.radians(q));m=c.line([(cx+ix*.96*s_,cy+iy*.96*k_),(cx+rx*1.0*s_,cy+ry*1.0*k_)],1.05);c.put(m&top&~hole,'D')
    c.put(hole,'N');c.rim(hole,'D',out=False)
    water=hole&c.ell(cx,cy+4.2,ix-1.,iy)&~c.grow(~hole);c.put(water,'B')
    # posts and roller
    def quad(x0,x1,ya,yb,w): return c.poly([(x0,ya-w),(x1,yb-w),(x1,yb+w),(x0,ya+w)])
    def post(x,y0,y1):
        m=(np.abs(X-x)<2.0)&(Y>y0)&(Y<y1);c.rim(m,'E');c.put(m,'A');c.put(m&(X<x-1),'Z');c.put(m&(X>x+1),'E');c.put(m&(Y<y0+1.),'Z')
    yl,yr=5.0,7.6;sl=(yr-yl)/27.
    rol=quad(4,33,yl,yr,2.1);c.rim(rol,'E');v=Y-(yl+(X-4)*sl);c.put(rol,'A');c.put(rol&(v<-.9),'Z');c.put(rol&(v>1.1),'E')
    post(4.0,1.6,26.5);post(32.0,4.0,29.0)
    # crank
    ax=(X>35)&(X<38.4)&(Y>6)&(Y<9);arm=(X>36)&(X<39)&(Y>6)&(Y<15);hd=(X>37)&(X<41.)&(Y>12)&(Y<15)
    m=ax|arm|hd;c.rim(m&(X>35),'E');c.put(m,'A');c.put((ax|arm)&(Y<7),'Z');c.put(hd&(Y<13)&(X>39),'Z')
    return c
def star(c,cx,cy,R,r,tilt,line='A'):
    """A star with ridges: every point has a lit side and a shaded side."""
    import math
    p=[]
    for i in range(10): q=math.radians(-90+tilt+36*i);k=R if i%2==0 else r;p.append((cx+k*math.cos(q),cy+k*math.sin(q)))
    m=c.poly(p);c.rim(m,line)
    for i in range(10):
        A=p[i];B=p[(i+1)%10];t=c.poly([(cx,cy),A,B]);n=np.array([B[1]-A[1],-(B[0]-A[0])]);mid=np.array([(A[0]+B[0])/2-cx,(A[1]+B[1])/2-cy]);n=n if n@mid>0 else -n;n/=np.hypot(*n)
        l=n@np.array([-.62,-.78]);c.put(t&m,LT if l>.80 else 'Y' if l>-.55 else 'O')
    return m
def paint2():
    c=paint();X,Y=c.X,c.Y;x=18.0
    # rope round the roller
    for k in range(-2,3): c.put((np.abs(X-x-.5-k)<.5)&(Y>4)&(Y<9),LT if k%2==0 else 'A')
    star(c,x,17.6,9.4,4.7,-7)
    # bucket: a shallow oval mouth, two hoops bent with it
    y0,y1=22.6,31.0;w=lambda y:6.6-(y-y0)*.16
    u=np.clip((X-x)/w(Y),-1,1);arc=1.7*np.sqrt(1-u*u);b=(np.abs(X-x)<w(Y))&(Y>y0)&(Y<y1+arc);c.rim(b&(Y>y0+arc),'E')
    bb=b&(Y>y0+arc);c.put(bb,'A');c.put(bb&(X<x-3.),'Z');c.put(bb&(X>x+4),'E')
    d=Y-arc-y0
    for q in(2.0,6.0): c.put(bb&(d>=q)&(d<q+1.),'D')
    c.put((np.abs(X-x)<w(Y))&(np.abs(Y-y0-arc)<=.5),'Z')
    return c
ART="""
 0 ..EEEE....................................
 1 .EZZZZEEEEE...............................
 2 .EZAAEEZZZZEEEEEEEEEEE........EEEE........
 3 .EZAAEEAZZZZZZZZCACACZEEEEEEEEZZZZE.......
 4 .EZAAEEAAAAAAAAACACACZZZZZZZZEZAAEEEEEE...
 5 .EZAAEEEAAAAAAAACACACAAAAAAAAEZAAEEZZZZE..
 6 .EZAAEEEEEEEEEEECACACAAAAAAAAEZAAEEAAAAE..
 7 .EZAAEE.EEEEEEEEAACACEEEEEEEEEZAAEEAAAAE..
 8 .EZAAEE........ACYA.EEEEEEEEEEZAAEEEAAAE..
 9 .EZAAEE........ACYA..........EZAAEEEAAAE..
10 .EZAAEE........ACYYA.........EZAAEEEAAAEE.
11 .EZAAEE.......ACCYYYA........EZAAEEEAAAZZE
12 .EZAAEE.......ACCYYYYAAAAA...EZAAEEEAAAAAE
13 .EZAAEE...AAAACCCCYYYYYYYOA..EZAAEEEAAAAAE
14 .EZAAEE..ACCCCCCCCYYYYYOOA...EZAAEE.EEEEE.
15 .EZAAEE..AYYCCCCCCYYOOOOA....EZAAEE.......
16 .EZAAEE...AYYYYYYCOOOOOA.....EZAAEE.......
17 .EZAAEE....AYYYYYYYYYYYA.....EZAAEE.......
18 .EZAAEE...DDAAYYYOYYYYYADD...EZAAEE.......
19 .EZAAEEDDDCCCAYYOOYYYYYACCDDDEZAAEE.......
20 .EZAAEECCCDCCAYYOOYYYYYYADXXXEZAAEE.......
21 .EZAAEECCCDZEAYOOOAYYYYEZDXXXEZAAEE.......
22 .EZAAEECDDNEZZEEEEEEEEZZENDDXEZAAEE.......
23 .EZAAEEDNNNEZZZZZZZZZZEEENNNDEZAAEE.......
24 .EZAAEENNNNEDZZAAAAAAAEDENNNNEZAAEE.......
25 DCEEEENNNNNEZDDDDDDDDDDEENNNNEZAAEED......
26 DCCCCDNNNBBEZZZAAAAAAAEEEBBNNEZAAEED......
27 DCCCCDNBBBBEZZZAAAAAAAEEEBBBBEZAAEED......
28 DXCCCCDDBBBBEZZAAAAAAAEEBBBBDDEEEEXD......
29 DXXCCCCCDDDBEDDDDDDDDDDEBDDDXXXXXXDD......
30 DXXXCCCCDCCDEZZAAAAAAAEEDXXDXXXXXDXD......
31 DXXXXCCCDCCCCEEEAAAAEEECCXXDXXXDDXXD......
32 DXXXXXCDCCCCCCCCEEEECCCCCXXXDDDXXXXD......
33 DXXXXXDXXCCCCCCCCCCCCCCCCXDDDXXXDXXD......
34 DXDXXXDXCCCXXXXDXCCCCCXXXDXXXXXXDDXD......
35 .DXDDXDXCXXXXXXDXCXXXXXXXDXXXXXDDXD.......
36 .DXXXDDXXXXXXXXDXXXXXXXXXDXXXDDXXXD.......
37 ..DCCXXDDDDXXXXDXXXXXXXXXDDDDXXXXD........
38 ...DDCXXXXDDDDDDDDDDDDDDDXXXXDXDD.........
39 .....DDXXXDXCCCCXXXXDXXXXXXXXDD...........
40 .......DDDDXXXXXXXXXDXXXXXDDD.............
41 ..........DDDDDDDDDDDDDDDD................
"""
if __name__=='__main__':
    if 'paint' in sys.argv:
        from set10 import finish
        finish('P0842',paint2(),save,trim)
    else: run('P0842',s,40,40,art=ART)
