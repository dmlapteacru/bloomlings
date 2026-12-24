"""P1096: an orange road roller toy with a huge steel drum in front. The smooth model set the view; the cells follow its construction."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from set02_geo import V
# ---- the smooth model
org=Mat('AOY',share=(.24,.58,.18),line='E');steel=Mat('DXW',share=(.26,.56,.18),line='D');dsc=Mat('DX',share=(.35,.65),line='D')
hub=Mat('OY',share=(.4,.6),line='E');tyre=Mat('DX',share=(.80,.20),line='D');roof=Mat('AYC',share=(.12,.25,.63),line='E');glass=Mat('BS',share=(.6,.4),line='E')
YAW,PIT=33,17;s=Scene(yaw=YAW,pitch=PIT)
DX,DY,DR,DH=-1.75,1.55,1.55,1.45;WX,WY,WR=1.55,1.15,1.15
s.add(at(cyl(DR,DH,.12,axis='z'),DX,DY,0),steel);s.add(at(cyl(1.15,.06,.03,axis='z'),DX,DY,DH+.02),dsc);s.add(at(cyl(.36,.16,.06,axis='z'),DX,DY,DH+.2),hub)
s.add(at(box(1.15,.70,1.0,.25),1.45,2.05,0),org);s.add(at(box(.75,.45,.9,.2),.25,1.75,0),org)
for z in(-DH-.25,DH+.25): s.add(cap((DX,DY,z),(.1,1.85,z),.25,.27),org)
s.add(at(box(.24,.27,DH+.35,.15),.1,1.85,0),org)
for z in(-1.1,1.1): s.add(at(cyl(WR,.42,.2,axis='z'),WX,WY,z),tyre)
s.add(at(cyl(.5,.1,.06,axis='z'),WX,WY,1.55),hub)
s.add(at(box(.88,1.0,.88,.12),.45,3.30,0),org);s.add(at(box(.62,.68,.06,.05),.45,3.38,.88),glass);s.add(at(box(.06,.68,.62,.05),-.43,3.38,0),glass)
s.add(at(box(1.2,.20,1.18,.18),.45,4.45,0),roof);s.add(at(ell(.28,.34,.28),.45,4.75,0),hub)
# ---- the cells
def paint():
    c=V(50,46,YAW,PIT,6.2,21.5,36.5);G=c.grow
    def faces(x0,x1,y0,y1,z0,z1):
        return (c.quad((x0,y1,z0),(x1,y1,z0),(x1,y1,z1),(x0,y1,z1)),c.quad((x0,y0,z0),(x0,y1,z0),(x0,y1,z1),(x0,y0,z1)),c.quad((x0,y0,z1),(x1,y0,z1),(x1,y1,z1),(x0,y1,z1)))
    m=c.wheel(WX,WY,WR,-1.5,-.7);c.put(m,'D')                                           # the wheel behind
    # the engine
    t,l,f=faces(.3,2.62,1.2,2.78,-1.0,1.0);b=t|l|f;c.rim(b,'E');c.put(b,'O');c.put(t,'Y');c.put(c.quad((.3,1.2,1),(2.62,1.2,1),(2.62,1.75,1),(.3,1.75,1)),'A',b)
    # the drum: its side in bands, then the near end
    m=c.wheel(DX,DY,DR,-DH,DH);c.rim(m,'D');c.put(m,'X')
    c.put(c.band(DX,DY,DR,-DH,DH-.16,97,134),'W',m);c.put(c.band(DX,DY,DR,-DH,DH,196,300),'D',m)
    e=c.disc(DX,DY,DH,DR);c.put(e,'X');lit=c.poly(c.ring(DX,DY,DH,DR*1.1,70,235)+[c.p(DX,DY,DH)]);c.put(e&lit,'W')
    c.put(c.disc(DX,DY,DH,DR*.79),'D')
    # the cab
    t,l,f=faces(-.43,1.33,2.15,4.4,-.88,.88);b=l|f;c.rim(b,'E');c.put(l,'Y');c.put(f,'O')
    wl=c.quad((-.43,2.75,-.6),(-.43,4.2,-.6),(-.43,4.2,.62),(-.43,2.75,.62));wf=c.quad((-.15,2.75,.88),(1.05,2.75,.88),(1.05,4.2,.88),(-.15,4.2,.88))
    c.put(wl,'S');c.put(wf,'B')
    # the roof and its lamp
    t,l,f=faces(-.80,1.70,4.28,4.70,-1.22,1.22);b=t|l|f;c.rim(b,'E');c.put(f,'Y');c.put(l,'C');c.put(t,'C')
    q=c.p(.45,4.72,0);m=c.ell(round(q[0]),round(q[1])-.5,2.1,2.6)&(c.Y<round(q[1])+1);c.rim(m,'E');c.put(m,'O')
    # the near wheel
    m=c.wheel(WX,WY,WR,.68,1.5);c.rim(m,'D');c.put(m,'D');c.put(c.band(WX,WY,WR,.68,1.5,75,165),'X',m)
    f=c.disc(WX,WY,1.5,WR);c.put(f,'D');h=c.disc(WX,WY,1.5,.60);c.put(h,'O');c.put(c.shift(h,-1,-1)&h,'Y')
    # the near arm
    a_=c.p(DX,DY,DH+.2);b_=c.p(.12,1.95,DH+.2);m=c.line([a_,b_],3.3);c.rim(m,'E');c.put(m,'O');c.put(m&~c.shift(m,0,1),'Y')
    h=c.ell(a_[0],a_[1],2.7,2.7);c.rim(h&True,'E');c.put(h,'O');c.put(h&~c.shift(h,1,1),'Y')
    return c
ART="""
 3 .......................EEEE...............
 4 ......................EYOOOE..............
 5 ..................EEEEEYOOOEEEE...........
 6 ..............EEEECCCCEOOOAECCCEE.........
 7 .............ECCCCCCCCEEEEEECCCCCE........
 8 ............ECCCCCCCCCCCCCCCCCCCCCE.......
 9 ............ECCCCCCCCCCCCCCCCCYYYYE.......
10 ............EECCCCCCCCCCCCYYYYYYYYE.......
11 .............EEECCCCCCYYYYYYYYYYYEE.......
12 ...............EEEECCCYYYYYYEEEEEE........
13 ...............EAAEEEEYYEEEEEAAAE.........
14 ...............EYSSSSEEEAAAAAAOAE.........
15 ...............EYSSSSYOOBBBBSBOAE.........
16 ...............EYSWSSYOOBBBSBBOAEEE.......
17 .....DDDDDDD...EYSWSSYOOBBSBBBOAEYYEE.....
18 ...DDWWWXXXXDDDEYSSSSYOOBBBBBSOAEYYYYEE...
19 ..DWWWWWWXXXXXXEYSSSSYOOBBBBSBOAEYYYYYOE..
20 .DXWWWWWWWWXXXXEYSSSSYOOBBBBBBOAEYYOOOAE..
21 .DXXWWWWWWWWWXXEYYYSSYOOBBBBBBOAEOOOOOAE..
22 DXXXXWWWWWWWWWWEYYYYYYOOOOOOOOODDDDOOOAE..
23 DXXXXXXWWWWWWXWWEEYYYYOOOOOOODDXXXDDDAAE..
24 DXXXXXXXXWWWXWWWDDEEYYOOOOOADDXXXXXXDDDE..
25 DXXXXXXXXXXXXWWDDDDDEEEEEEEEDXXXDDDDDDDD..
26 DXXXXXXXXXXXWWDDDDDDDDDEEYYYEXXDDDDDDDDDD.
27 DXXXXXXXXXXXWDDDDDDDDEEYYYOOOEDDDYYYODDDD.
28 DXXXXXXXXXXWWDDDEEEEEYYYOOOOAEDDYWYYOODDDD
29 DXXXXXXXXXXWDDDEYYYYEOOOOOAAEDDDYYYYOODDDD
30 DXXXXXXXXXXWDDEYYYOOOEOOAAEEDDDDYYYYOODDDD
31 DDXXXXXXXXXWDDEYYOOOOEAEEDDDDDDDYYYOOODDDD
32 DDDDXXXXXXXWDDEYOOOOAEEDDXDDDDDDDOOOODDDD.
33 .DDDDDXXXXXWWDDEOOOAEDDDXXDDDDDDDDOODDDDD.
34 .DDDDDDDXXXXWDDDEEEEDDDDXXDDDDDDDDDDDDDD..
35 ..DDDDDDDXXXWWDDDDDDDDDXXD.DDDDDDDDDDDDD..
36 ....DDDDDDXXXWDDDDDDDDDXXD..DDDDDDDDDDD...
37 ......DDDDDXXWWDDDDDDDXXD.....DDDDDDDD....
38 ........DDDXXXWWDDDDXXXXD.................
39 ..........DDXXXXXXXXXXXD..................
40 ............DDDXXXXXDDD...................
41 ...............DDDDD......................
"""
if __name__=='__main__':
    if 'geo' in sys.argv: paint().show()                              # the construction the rows were retouched from
    else: run('P1096',s,40,38,art=ART,edge=.14)
