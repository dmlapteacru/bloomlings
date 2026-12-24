"""P0873: a small tapir florist: sits like a plush toy, its short trunk over three huge flowers held in its arms, a cream band round its body."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=30,pitch=12)
dark=Mat('DX',share=(.48,.52),line="J");inner=Mat('P',line='J');eye=Mat('J',line='J');green=Mat('MG',share=(.35,.65),line='M')
cream=Mat('ZC',share=(.32,.68),line='J')
s.add(at(ell(1.85,1.95,1.7),-.1,1.85,-.3),cream)
s.add(at(ell(1.55,.8,1.35),0,3.25,-.15),dark)
H=dict(x=.0,y=4.95,z=.2)
head=at(ell(1.72,1.5,1.6),**H)
snout=at(ell(.95,.85,1.1),0,4.45,1.5,rx=10)
trunk=tube([(0,4.55,1.7),(0,4.45,2.5),(0,4.15,2.95),(0,3.75,3.05)],.70,.44)
s.add(melt(.45,head,snout,trunk),dark)
for sx in(-1,1):
    s.add(at(ell(.58,.72,.28),sx*1.2,6.35,-.2,rz=-sx*28),dark);s.add(at(ell(.34,.45,.1),sx*1.2,6.3,.06,rz=-sx*28),inner)
    s.add(at(ell(.36,.46,.24),sx*.98,5.1,1.45,ry=sx*30),eye)
    s.add(melt(.3,at(ell(.75,.62,1.0),sx*1.5,.6,.9,ry=sx*18),at(ell(.62,.72,.42),sx*1.7,.7,1.8,ry=sx*18)),dark)
def flower(x,y,z,ry,rx,m,mid,r=1.):
    for k in range(5):
        a=math.radians(90+72*k);s.add(at(at(ell(.56*r,.56*r,.26*r),.62*r*math.cos(a),.62*r*math.sin(a),0),x,y,z,rx=rx,ry=ry),m)
    s.add(at(at(ell(.36*r,.36*r,.3*r),0,0,.18),x,y,z,rx=rx,ry=ry),mid)
yc=Mat('Y',line='A')
flower(.15,2.75,2.9,-8,-14,Mat('P',line='R'),yc,1.05)
flower(1.55,1.75,2.9,-20,-10,Mat('B',line='N'),Mat('C',line='N'),1.05)
flower(1.75,3.4,2.6,-24,-16,Mat('Y',line='A'),Mat('O',line='A'),1.05)
s.add(tube([(1.0,2.6,2.4),(.8,1.4,2.3),(.5,.5,2.4)],.4,.3),green)
s.add(tube([(-1.3,3.0,.4),(-1.2,2.2,1.7),(-.1,1.55,2.6),(.5,1.45,2.8)],.50,.46),dark)
s.parts=[((lambda f:lambda P:f(P+np.array([0,1.4,0])))(f),m,k) for f,m,k in s.parts]          # the whole thing lower, inside the view
# The model gives the pose; its masses are painted in cells.
import paint
W,HH=46,46;c=paint.C(W,HH);X,Y=c.X,c.Y;g=c.g
def put(m,ch,on=None): g[m if on is None else m&on]=ch
def ol(m,ch='J'): g[c.grow(m)&~m]=ch
def mass(m,light,line='J'): ol(m,line);put(m,'D');put(m&light,'X')
def stroke(p,w0,w1):
    m=np.zeros(X.shape,bool);q=[np.array(a,float) for a in p]
    for k in range(len(q)-1):
        for t_ in np.linspace(0,1,14):
            a=q[k]+(q[k+1]-q[k])*t_;f=(k+t_)/(len(q)-1);m|=np.hypot(X-a[0],Y-a[1])<=(w0+(w1-w0)*f)/2
    return m
def lay(rows,x0,y0):
    for b,r in enumerate(rows):
        for a,ch in enumerate(r):
            if ch!='.' and 0<=y0+b<HH and 0<=x0+a<W: g[y0+b,x0+a]=ch
# body: the big cream patch, the dark shoulders over it
body=c.ell(12.2,29.6,10.8,9.6);ol(body);put(body,'C')
sh=c.ell(15.4,22.4,8.8,4.4);mass(sh,c.ell(10.4,21.8,4.4,2.6))
arm=stroke([(12.6,25.2),(13.6,30.4),(17.6,34.6),(24.0,35.8)],5.8,5.2)
fl=c.ell(10.4,37.3,6.1,3.7);fr=c.ell(32.2,38.4,4.4,2.5)
dk=c.grow(arm)|c.grow(fl);near=body&(g=='C')&~dk
put(near&(c.shift(dk,-1,0)|c.shift(dk,-2,0)|c.shift(dk,0,-1)|c.shift(dk,-1,-1)),'Z')
mass(fr,c.ell(30,37.4,0,0)|(X<0));mass(fl,c.ell(8.6,36.0,4.4,2.2))
stem_=c.line([(27,33),(26,39)],4.6);ol(stem_,'M');put(stem_,'G')
F=""".....MMMMM.....
....MPPPPPM....
....MPCCPPM....
.MMMMPCPPPMMMM.
MPPPMPPPPPMPPPM
MPCPPMPPPMPPPPM
MPCPPPYYYPPPPPM
MPPPPYYYYYPPPPM
.MPPPYYYYYPPPM.
..MMPYYYYYPMM..
..MPPPYYYPPPM..
.MPPPPPMPPPPPM.
.MPPPPM.MPPPPM.
.MPPPPM.MPPPPM.
..MMMM...MMMM..""".split()
def fl_(ch,mid,x,y): lay([r.replace('Y','#').replace('P',ch).replace('#',mid) for r in F],x,y)
fl_('B','Y',27,25);fl_('Y','D',27,12);fl_('P','Y',17,22)
mass(arm,stroke([(11.6,24.4),(12.6,30),(16.8,33.4)],2.8,1.6))
HEAD="""
.....................JJJJ......
.......JJJ..........JCCCCJ.....
......JCCCJ........JCPPPDJ.....
.....JCCPPDJ.JJJJ..JDPPPDJ.....
.....JCPPPDJJXXXDJJJDPPPDJ.....
.....JCPPPJXXXXXXXXDJPPPDJ.....
.....JDPPJXXXXXXXXXXDJPDJ......
......JDJXXXXXXXXXXXXDJJJ......
......JXXXXXXXXXXXXXXXDDJ......
.....JXXXXJJJXXXXXXXJJXDJ......
....JXXXXJCCJJXXXXXCCJJXDJ.....
....JXXXXJCCJJXXXXXCCJJXDJ.....
....JXXXXJJJJJXXXXXJJJJXXDJJ...
....JDXXXJJJCJXXXXXJJCJXXXDDJ..
....JDXPPXJJJXXXXXXXJJXXXXXDDJ.
.....JDPPPXXXXXXXXXXXXXXXXXDDJ.
......JDDDDDDXXXXXXXXXXXXXXDDDJ
.......JDDDDDDDDDDDDXXXXXXXXDDJ
........JDDDDDDDDDDDDDDXXXXXDDJ
.........JJDDDDDDDDDDDDDXXXXDDJ
...........JJJJJJJJJJDDDXXXXDDJ
.....................JJDXXXXDDJ
......................JZZZZZZZJ
.......................JZZZZZJ.
........................JJJJJ..
""".split()
lay(HEAD,0,1)
# The hand: the painted cells gone over (toes, fingers, the flowers' rims closed).
ART="""
 1 ......................JJJJ..................
 2 ........JJJ..........JCCCCJ.................
 3 .......JCCCJ........JCPPPDJ.................
 4 ......JCCPPDJ.JJJJ..JDPPPDJ.................
 5 ......JCPPPDJJXXXDJJJDPPPDJ.................
 6 ......JCPPPJXXXXXXXXDJPPPDJ.................
 7 ......JDPPJXXXXXXXXXXDJPDJ..................
 8 .......JDJXXXXXXXXXXXXDJJJ..................
 9 .......JXXXXXXXXXXXXXXXDDJ..................
10 ......JXXXXJJJXXXXXXXJJXDJ..................
11 .....JXXXXJCCJJXXXXXCCJJXDJ.................
12 .....JXXXXJCCJJXXXXXCCJJXDJ......MMMMM......
13 .....JXXXXJJJJJXXXXXJJJJXXDJJ...MYYYYYM.....
14 .....JDXXXJJJCJXXXXXJJCJXXXDDJ..MYCCYYM.....
15 .....JDXPPXJJJXXXXXXXJJXXXXXDDJMMYCYYYMMMM..
16 ......JDPPPXXXXXXXXXXXXXXXXXDDJYMYYYYYMYYYM.
17 .......JDDDDDDXXXXXXXXXXXXXXDDDJYMYYYMYYYYM.
18 ........JDDDDDDDDDDDDXXXXXXXXDDJYYDDDYYYYYM.
19 ........JJDDDDDDDDDDDDDDXXXXXDDJYDDDDDYYYYM.
20 .......JXXJJDDDDDDDDDDDDDXXXXDDJYDDDDDYYYM..
21 ......JJXXXXJJJJJJJJJJDDDXXXXDDJYDDDDDYMM...
22 .....JCJXXXJJDDJDDDDDDJJDXXXXDDJYYDDDYYYM...
23 ....JCCJXXJDXXDDJDDDDDMJZZZZZZZJYYYMYYYYYM..
24 ...JCCCCJDJXXXDDJDDDDDMPJZZZZZJYYYMMMYYYYM..
25 ..JCCCCCZJJXXXDDDJDMMMMPPJJJJJMMYYMMMYYYYM..
26 ..JCCCCCZZJDXXDDDJMPPPMPPPPPMPPPMMBBBMMMM...
27 ..JCCCCCZZJDXXDDDJMPCPPMPPPMPPPPMBCCBBM.....
28 .JCCCCCCZZJDXXXDDJMPCPPPYYYPPPPPMBCBBBMMMM..
29 .JCCCCCCCZZJXXXDDDJPPPPYYYYYPPPPMBBBBBMBBBM.
30 .JCCCCCCCZZJDXXXDDJMPPPYYYYYPPPMBMBBBMBBBBM.
31 ..JCCCCCCZZJDDXXXDDJJJPYYYYYPMMBBBYYYBBBBBM.
32 ..JCCCZZZZZZJDDXXXDDDDJJJJYPPPMBBYYYYYBBBBM.
33 ..JCCZZJJJJJJJDDDXXDDDDDDDJPPPPMBYYYYYBBBM..
34 ...JZZJXXXXXXDJDDDDDDDDDDDDJPPPMBYYYYYBMM...
35 ....JJXXXXXXXXDJDDDDDDDDJJDDJPPMBBYYYBBBM...
36 ....JXXXXXXXXXDDJDDDDDDDDDDDJMMBBBBMBBBBBM..
37 ....JDXXXXXXXDDDDJJJDDDDDDDJGMBBBBMMMBBBBM..
38 .....JDDDDDDDDDDDJJ.JJJJJJJGGMBBBBMMMBBBBM..
39 .....JDDJDDJDDDDJ.......MGGGGMMMMMMMMMMMM...
40 ......JJJDDJDDJJ........MGGGGMJDDDDDJ.......
41 ........JJJJJJ...........MMMM..JJJJJ........
"""
if __name__=='__main__': run('P0873',s,40,40,art=ART)
