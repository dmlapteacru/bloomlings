"""P0877: a wicker basket with one huge down pillow in it, plump like a mountain: a cream cap over a blue foot, a pink button pulling the cloth in."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
s=Scene(yaw=-16,pitch=20)
B0,B1,R0,R1=0,3.0,2.75,3.75
wall=turned([(R0,B0),(R1,B1),(R1-.55,B1),(R0-.4,B0+.4)],.12)
ST=16
def weave(P):
    a=np.arctan2(P[:,0],P[:,2])/(2*np.pi)*ST*1.0;row=np.floor((P[:,1]-.1)/.62);k=(np.floor(a)+row)%2;fy=((P[:,1]-.1)/.62)%1
    r=np.where(k==0,-1,0);r[(fy<.16)]=1;return r
wk=Mat('AOY',share=(.25,.5,.25),line='E',pattern=weave,subs=(Mat('AO',share=(.6,.4),line='E'),Mat('E',line='E')))
s.add(wall,wk)
rim=Mat('AOY',share=(.25,.5,.25),line='E')
s.add(at(torus(R1-.2,.42,'y'),0,B1+.1,0),rim)
for k in(-1,1): s.add(at(torus(1.0,.32,'x'),k*(R1+.05),B1+.85,0,rz=k*-20),rim)
# the pillow: a big square one standing on its corner in the basket, so that its top corner is the mountain's peak
A_,T_=3.45,2.05;PL=dict(x=0,y=4.95,z=.1,rx=-8);BT=(1.25,-.75)
def pil(P):
    Q=local(**PL)(P);c=math.sqrt(.5);u=(Q[:,0]+Q[:,1])*c;v=(Q[:,1]-Q[:,0])*c
    eu=A_*(1-.13*np.cos(np.clip(v/A_,-1,1)*np.pi/2));ev=A_*(1-.13*np.cos(np.clip(u/A_,-1,1)*np.pi/2))
    a=np.clip(1-(u/eu)**2,0,1);b=np.clip(1-(v/ev)**2,0,1);h=.16+T_*(a*b)**.42
    dd=np.hypot(Q[:,0]-BT[0],Q[:,1]-BT[1]);an=np.arctan2(Q[:,1]-BT[1],Q[:,0]-BT[0])
    h=h-.75*np.exp(-(dd/.62)**2)-.10*np.exp(-((dd-1.1)/.7)**2)*np.cos(an*7)
    return np.maximum((np.abs(Q[:,2])-h)*.45,np.maximum(np.abs(u)-eu,np.abs(v)-ev)*.8)
def cap_(P):
    Q=local(**PL)(P);return np.where(Q[:,1]>1.75+.45*np.cos(Q[:,0]*2.9+.4),0,-1)
s.add(pil,Mat('NBS',share=(.24,.58,.18),line='N',pattern=cap_,subs=(Mat('ZCW',share=(.25,.5,.25),line='A'),)))
s.add(at(at(ell(.60,.60,.34),BT[0],BT[1],T_*.62),**PL),Mat('RPK',share=(.3,.5,.2),line='R'))
from set17 import lower
lower(s,4.4)
def paint():
    """The model in clean cells: the pillow's drawn-in sides with their cord, the creases of its button, the wicker's bricks bent round the basket, the rim, two ears."""
    from paint import C
    c=C(44,46);X,Y=c.X,c.Y;CX=21.
    RY,rx,ry=23.0,13.6,3.8;FT,fx,fy=37.6,10.2,2.6
    half=lambda y:rx+(fx-rx)*np.clip((y-RY)/(FT-RY),0,1)**1.3
    u=(X-CX)/half(Y);bow=np.sqrt(np.clip(1-u*u,0,1));wall=(np.abs(u)<1)&(Y>RY)&(Y<FT+fy*bow)
    for k in(-1,1):                                                                     # the ears
        ex,ey=CX+k*15.6,26.6;o=c.ell(ex,ey,4.4,4.6);i=c.ell(ex,ey,1.7,1.9);c.rim(o,'E');c.put(o,'O');s_=(X-ex)*.6+(Y-ey)*.8
        c.put(o&(s_<-1.9),'Y');c.put(o&(s_>2.0),'A');c.rim(i,'E');c.put(i,'.')
    c.rim(wall,'E')
    ang=np.degrees(np.arcsin(np.clip(u,-1,1)));q=Y-(RY+ry*bow+2.2);v=np.floor(q);row=np.floor(v/3);f=v-3*row;w=27.;h_=(ang+row*w/2+4)/w;pc=np.floor(h_);p_=h_%1;dk=ang>34
    c.put(wall,'O');c.put(wall&(f==0)&(p_>.12)&(p_<.70)&~dk,'Y');c.put(wall&(f==2),'A');c.put(wall&dk,'A');c.put(wall&dk&(f==0)&(p_>.1)&(p_<.75)&(ang<62),'O');c.put(wall&dk&(f==2),'E')
    edge=np.zeros_like(wall);edge[:,1:]=(pc[:,1:]!=pc[:,:-1])&(row[:,1:]==row[:,:-1]);c.put(wall&edge&(f<2),'E')
    # the pillow: a square on its corner, its sides drawn in, its foot down in the basket
    pil=c.poly([(21.0,.9),(22.4,2.4),(24.8,6.6),(28.8,11),(34.2,14.4),(39.8,16.8),(40.6,17.9),(39.8,19.0),(36.6,21.8),(34.0,25),(21,36),(8,25),(5.4,21.8),(2.2,19.0),(1.4,17.9),(2.2,16.8),(7.8,14.4),(13.2,11),(17.4,6.6),(19.6,2.4)])
    top=RY+ry*np.sqrt(np.clip(1-((X-CX)/rx)**2,0,1))-1.5
    pil&=(Y<top)|(np.abs(X-CX)>rx-.3);c.rim(pil,'N');c.put(pil,'B')
    zig=np.interp(X,[7,10.5,13.5,16.5,20.5,24,27.5,30.2,36],[12.6,11.8,15.8,13.0,17.6,13.4,16.6,12.4,12.6]);cap=pil&(Y<zig)
    inn=pil&c.shift(pil,1,0)&c.shift(pil,-1,0)&c.shift(pil,0,1)&c.shift(pil,0,-1)
    lit=c.poly([(12.4,11.6),(14.6,15.6),(10,18),(6.0,18.4),(2.6,17.6)],5);c.put(lit&pil&~cap,'S')
    dk=c.poly([(28.5,11),(33.4,15),(40.4,17.6),(36,21.6),(32.4,26.6),(32.4,20.6),(33.6,18.6),(29.8,15.8)],5);c.put(dk&pil&~cap,'N')
    c.put(inn&~cap&c.shift(cap,1,1),'N')
    c.put(cap,'C');sh=c.poly([(20.8,0),(43,14),(30,17),(26.4,12.4),(23.0,8),(21.2,4)]);c.put(cap&sh,'Z')
    bx,by=25.4,20.4                                                                      # the creases drawn in by the button
    for a,l,g in((192,10,2.0),(228,7.0,1.6),(322,7.4,1.8),(158,8.5,1.8),(20,6.6,1.6)):
        r=np.radians(a);d=np.array([np.cos(r),np.sin(r)]);n=np.array([-d[1],d[0]])*g/2;o=np.array([bx,by])
        c.put(c.poly([o+n+d,o-n+d,o+d*l])&pil&~cap,'N')
    c.put(pil&(Y>top-1.2)&(np.abs(X-CX)<rx-1),'N')
    b=c.ell(bx,by,2.6,2.6);c.rim(b,'N');c.put(b,'P');c.put(b&(X<bx-.4)&(Y<by-.6),'C')
    # the rim: three cells thick, plaited, coming round at both ends
    rm=(np.abs(X-CX)<rx+1)&(Y>top)&(Y<top+3.2);c.rim(rm&(Y>top+1),'E');c.put(rm,'O');st=np.floor(X-Y+top-CX)%5;c.put(rm&(st<3)&(Y<top+1.1),'Y');c.put(rm&(st==1)&(Y>top+1.1)&(Y<top+2.1),'Y');c.put(rm&(st==4),'A');c.put(rm&(Y>top+2.1)&(X>CX+9),'A')
    return c
def show(c):
    r=trim(c.rows());print('   '+''.join(str(i//10) if i%10==0 else ' ' for i in range(len(r[0]))));print('   '+''.join(str(i%10) for i in range(len(r[0]))))
    for i,q in enumerate(r): print(f'{i:2d} '+q)
    save('P0877',r)
def paint2():
    """paint() gone over by hand: the wicker laid brick by brick along the bend, the rim's strands even, the pillow's right side one clean shadow."""
    g=[list(r) for r in trim(paint().rows())];o0=[q[:] for q in g]
    off=lambda x:0 if 14<x<27 else 1 if 11<x<30 else 2 if 9<x<32 else 3
    out=lambda x,y:o0[y][x]=='.' or any(o0[y+b][x+a]=='.' for a,b in((1,0),(-1,0),(0,1),(0,-1)))
    for x in range(8,34):
        o=off(x);dk=x>26
        for y in range(29-o,40):
            if (y>31 and out(x,y)) : continue
            d=y-(29-o);k,f=divmod(d,3);sep=(10,15,20,25,30) if k%2==0 else (12,17,22,28,32)
            g[y][x]=('E' if dk else 'A') if f==2 else 'E' if x in sep else ('O' if dk else 'Y' if x-1 in sep or x-2 in sep else 'O') if f==0 else 'A' if dk and x>27 else 'O'
    P=[(12,30,'N'),(13,29,'NBBBN'),(14,29,'NBBBBBNN'),(15,28,'NBBBBBBNNNN'),(16,3,'S'),(16,28,'NBBBBBBNNNNN'),(17,2,'S'),(17,21,'NBB'),(17,28,'BNBBBBNNNNNNN'),
       (18,2,'SSSSSS'),(18,15,'NNNBBBBB'),(18,28,'NBBBBBNNNNNNN'),(19,18,'NNNNN'),(19,29,'BBBBBNNNNNN'),(20,28,'NNNBBNNNNNN'),(21,4,'NBBBBBBBBBBBBBBBBNN'),(21,28,'NBBBBNNNNNE'),
       (22,5,'NNYYOBBBBBBBBNNNBBNPPPNNBBBOAENN'),(23,6,'EYOOYYNNBBBBBBBBBBNNNBNNOAAAEE'),(24,6,'EOOAOOYYANNNNNNNNNNNNOAOOAAAEEE'),(25,6,'EEEEOOOAYYYYOAYYYOAYYAOOAAEEEE'),
       (26,7,'EOOEEAOOOOOAYYOOAYYOOOAEEAAE'),(27,12,'EEEOOAOOOOAOOOOEEE'),(28,15,'EEEEEEEEEEEE')]
    for y,x,q in P: g[y][x:x+len(q)]=list(q)
    return [''.join(r) for r in g]
def show(r):
    print('   '+''.join(str(i//10) if i%10==0 else ' ' for i in range(len(r[0]))));print('   '+''.join(str(i%10) for i in range(len(r[0]))))
    for i,q in enumerate(r): print(f'{i:2d} '+q)
    save('P0877',r)
ART='''
 0 ....................NN....................
 1 ...................NCZN...................
 2 ...................NCZN...................
 3 ..................NCCZZN..................
 4 .................NCCCZZZN.................
 5 .................NCCCCZZN.................
 6 ................NCCCCCZZZN................
 7 ................NCCCCCCZZZN...............
 8 ...............NCCCCCCCZZZZN..............
 9 ..............NCCCCCCCCCZZZN..............
10 ............NNCCCCCCCCCCCZZZNN............
11 ...........NCCCCCCCCCCCCCCZZZZN...........
12 .........NNCCCCCCCCCCCCCCCZZZZNNN.........
13 ........NSSSCCCCNCCCCCCCCCCZZNBBBN........
14 .....NNNSSSSSCCNNBCCCCCNNCCCZNBBBBBNN.....
15 ...NNSSSSSSSSCNNBBBCCCNNBBCCNBBBBBBNNNN...
16 ..NSSSSSSSSSSSNBBBBBCNNBBBBCNBBBBBBNNNNN..
17 .NSSNNNSSSSBBBBBBBBBCNBBNNNBBNBBBBNNBBNNN.
18 .NSSSSSNNBBBBBBNNNBBBBBNCPPNNBBBBBNNBBNNN.
19 ..NBBBBBBNNBBBBBBBNNNNNCCPPPNBBBBBNNNNNN..
20 ...NBBBBBBBBBBBBBBBBBBNPPPPPNNNBBNNNNNN...
21 ...ENBBBBBBBBBBBBBBBBNNPPPPPNBBBBNNNNNE...
22 ..EYYNNYYOBBBBBBBBNNNBBNPPPNNBBBAAENNYYE..
23 .EYYYEEYOOYYNNBBBBBBBBBBNNNNNNOAAAEEEYOOE.
24 EYYYEEEOOOOOYYANNNNNNNNNNNNOAOOAAAEEEEOOOE
25 EYYE..EEEEOOOAYYYYOAYYYOAYYAOOAAEEEE..EOOE
26 EYOE...EOOEEAOOOOOAYYOOAYYOOOAEEAAE...EOAE
27 EOOE...EOOEYEEEOOAOOOOAOOOOEEEEAAAE...EAAE
28 EOOOEEEEAAEOYOOEEEEEEEEEEEEOOOEAEEEEEEAAAE
29 .EOOOAAAOOAAOOOEYYOOEYYOOEOOAAEEEOOOAAAAE.
30 ..EOAAAAOOOOAAAEOOOOEOOOOEOEEEOOEAOAAAAE..
31 ...EEEEEAAOOEYYAAAAAAAAAAAAOEOAAEEEEEEE...
32 ........EOAAEOOOOEYYOOEYYOOOEAEEOE........
33 .........EEYAAAOOEOOOOEOOOOEEEEOE.........
34 .........EEOYOOAAAAAAAAAAAAOOOEAE.........
35 .........EAAOOOEYYOOEYYOOEOOAAEEE.........
36 .........EOOAAAEOOOOEOOOOEOEEEOOE.........
37 ..........EOEYYAAAAAAAAAAAAOEOAE..........
38 ..........EAEOOOOEYYOOEYYOOOEAEE..........
39 ...........EEEAOOEOOOOEOOOOEEEE...........
40 ..............EEEEEEEEEEEEEE..............
'''
if __name__=='__main__':
    if 'paint' in sys.argv: show(paint2())
    else: run('P0877',s,38,39,art=ART)
