"""P1138: a chunky praying mantis, its huge three-cornered head to the viewer, two thick forelegs folded in prayer, dark wings behind."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
gr=Mat('MGL',share=(.24,.58,.18),line='M');bel=Mat('GL',share=(.35,.65),line='M');wing=Mat('DM',share=(.35,.65),line='D')
eye=Mat('ZC',share=(.2,.8),line='D');pup=Mat('J',line='J')
s=Scene(yaw=-16,pitch=13)
H=(-1.0,5.4,.9)
s.add(melt(1.0,at(ell(2.1,.8,.9),H[0],H[1]+.45,H[2]),at(ell(.6,.95,.7),H[0],H[1]-.85,H[2]+.2)),gr)
for k in(-1,1):
    s.add(at(ell(.95,1.12,.85),H[0]+k*1.85,H[1]+.7,H[2]+.25,rz=k*-32),eye)
    s.add(at(ell(.44,.56,.3),H[0]+k*1.62,H[1]+.55,H[2]+1.02,rz=k*-20),pup)
    s.add(tube([(H[0]+k*.4,H[1]+1.0,H[2]),(H[0]+k*.8,H[1]+2.0,H[2]),(H[0]+k*1.9,H[1]+2.3,H[2]+.1)],.16,.18),gr)
# the slim breast stands upright, the plump belly lies back to the right under the folded wings
s.add(melt(.5,cap((-.9,4.4,.6),(-.5,1.9,.1),.55,.7),at(ell(2.3,1.0,1.0),1.9,1.35,-.8,rz=6,ry=20)),bel)
s.add(at(ell(2.7,.85,1.1),2.4,2.15,-1.0,rz=10,ry=20),wing)
for x,z,q in((-1.2,1.0,-.5),(.2,1.0,.4),(2.0,.4,.2),(3.6,-.6,.4)): s.add(melt(.2,cap((x,1.2,z-.7),(x+q*.6,.3,z),.36,.32),at(ell(.55,.27,.6),x+q*.6,.2,z+.2)),gr)
for k in(-1,1):
    s.add(cap((-.8+k*.5,3.7,.9),(-.9+k*2.1,2.3,1.5),.36,.42),gr)
    s.add(cap((-.9+k*2.1,2.2,1.6),(-.9+k*.75,3.55,2.3),.62,.46),gr)
    s.add(cap((-.9+k*.62,3.6,2.45),(-.9+k*.48,2.1,2.6),.38,.17),gr)
from set17 import lower
lower(s,3.6)
def paint():
    """The model in clean cells, far to near: the far legs, the belly, the folded wings over it, the breast, the near legs, the forelegs, the head."""
    from paint import C
    c=C(44,42);X,Y=c.X,c.Y
    def leg(pts,fx,fy,near):
        m=c.line(pts,2.6)|(c.ell(fx,fy,2.9,1.7)&(Y<fy+1.3));c.rim(m,'M' if near else 'D');c.put(m,'G' if near else 'M')
        if near: c.put(c.ell(fx-.6,fy-.6,1.6,.9)&m,'L')
    leg([(17.5,27),(18.4,32)],18.0,33.0,False);leg([(28.6,26),(30.4,32)],30.2,32.4,False)
    b=c.ell(23.4,25.6,10.4,4.5,-4)|c.poly([(10,18),(15,18),(19,24),(19,29.6),(11,28.6)],5);c.rim(b,'M');c.put(b,'L');c.put(b&~c.shift(b,-1,-2),'G')
    for x in(23.5,27.5,31): c.put(b&(np.abs(X-x-.10*(Y-26)**2)<.5),'G')
    w=c.poly([(16.5,23.4),(21,18.8),(27,17.0),(32.8,17.6),(35.8,20.2),(35.0,22.8),(29.8,24.8),(22,25.0)],7);c.rim(w,'D');c.put(w,'M');c.put(w&~c.shift(w,-1,-2),'D')
    c.put(c.line([(20.5,22.0),(26,19.6),(33,19.6)],1.0)&w,'G');c.put(c.line([(23,23.0),(28,21.8),(32,21.8)],1.0)&w,'G')
    ch=c.poly([(10,17),(15.4,17),(16.6,24),(15.6,30),(10.6,30),(9.6,24)],5);c.rim(ch,'M');c.put(ch,'M')
    leg([(12.4,27),(11.2,32)],10.8,33.2,True);leg([(24.2,28.6),(24.4,32.4)],24.0,33.4,True)
    # forelegs: the fat thigh from the elbow up to the chin, the thin end folded down
    for ex,ey,hx,hy in((4.0,25.2,9.2,19.0),(21.0,25.8,15.4,19.2)):
        th=c.line([(ex,ey),(hx,hy)],5.0);c.rim(th,'M');c.put(th,'G');c.put(th&~c.shift(th,1,2),'L') if ex<10 else c.put(th&~c.shift(th,-1,2),'L')
    for hx,tx in((9.6,10.6),(15.0,14.2)):
        f=c.poly([(hx-1.8,18.8),(hx,17.4),(hx+1.8,18.8),(tx+1.3,24),(tx,28),(tx-1.3,24)],5);c.rim(f,'D');c.put(f,'G');c.put(f&(X<hx-.0)&(Y<24),'L')
    # feelers
    for q in([(10.4,7.0),(9.4,3.9),(7.4,2.0),(4.6,1.7)],[(14.8,7.0),(15.8,4.2),(17.8,2.5),(20.6,2.2)]):
        m=c.line(q,1.5);c.rim(m,'M');c.put(m,'G')
    # head
    h=c.poly([(6.4,7.2),(12.6,6.0),(19.0,7.2),(18.0,11.4),(15.0,16.2),(12.6,18.6),(10.2,16.2),(7.2,11.4)],6);c.rim(h,'M');c.put(h,'G')
    c.put(h&(((X-11.4)/4.6)**2+((Y-8.6)/4.0)**2<1),'L')
    for ex,rx,px in((4.9,4.4,5.9),(20.4,4.3,19.1)):
        e=c.ell(ex,9.2,rx,4.9,12 if ex<13 else -12);c.rim(e,'D');c.put(e,'C');c.put(e&~c.shift(e,-1,-1),'Z')
        p=c.ell(px,9.9,2.1,2.7);c.put(p,'J');x0=int(px-1.4);c.g[8:10,x0:x0+2]='W';c.g[11,x0+3]='W'
    for x,y in((11,15),(12,16),(13,16),(14,15)): c.g[y,x]='D'
    return trim(c.rows())
def show(r):
    print('   '+''.join(str(i//10) if i%10==0 else ' ' for i in range(len(r[0]))));print('   '+''.join(str(i%10) for i in range(len(r[0]))))
    for i,q in enumerate(r): print(f'{i:2d} '+q)
    save('P1138',r)
ART='''
 0 ...MMMMM..........MMMMM............
 1 ..MGGGGGM........MGGGGGM...........
 2 ...MMMGGGM......MGGGMMM............
 3 ......MGGGM....MGGGM...............
 4 ...DDDDMGGMMMMMMGGMDDDD............
 5 .DDCCCCDDGLLLLLGGDDCCCCDD..........
 6 .DCCJJJCDGLLLLLGGDCJJJCCD..........
 7 DCCJWWJJCDLLLLLGDCJWWJJCCD.........
 8 DCCJWWJJCDLLLLGGDCJWWJJCCD.........
 9 DCCJJJJJZDLLLLGGDCJJJJJCZD.........
10 DCCJJJWJZDGLLGGGDCJJJWJCZD.........
11 DCCCJJJZZDGGGGGGDCCJJJCZZD.........
12 .DCCCZZZDGGGGGGGGDCCCCZZD..........
13 .DDZZZZDDGGGGGGGGDDZZZZDD..........
14 ...DDDD..MGDGGDGM..DDDD............
15 ..........MGDDGM...................
16 ......MMMMMMGGMMMMMM...DDDDDDDD....
17 .....MLLDLLMMMMLGDLLMDDMMMMMMMMDD..
18 ....MLLGDLLGMMLGGDGLLMMMMMMMMMMMMD.
19 ....MLLGDLLGDLLGGDGLLMMMGGGGGGGGMD.
20 ...MLLGGDLLGDLLGGDGGLLMGMMMMMMMMMMD
21 ..MLLGGGDLLGDLLGGDGGGLLMMMMGGGGGMMD
22 .MLLGGGGDLLGDLLGGDGGGLLMMMGMMMMMMDD
23 .MLLGGGGDLGGDLGGGDGGGGLLMMMMMMMMDDD
24 .MLGGGGM.DGGDLGGDMGGGGGLMDDDDDDDDM.
25 .MGGGGM..MDGDGGDMMMGGGGGMLLGLLLGGM.
26 ..MGGM...MMDMDGDMLLMGGGGMLLGLLGGGM.
27 ...MM....MMMMMDMMLLLMGGMLLGLGGGGM..
28 .........MGGMMMDMMLLGMMMGGMGGGMM...
29 .........MLGGMMMMGGGGGMMLGMMMMMD...
30 .........MLGGMDMMMD...MLGGM.DMMMD..
31 ........MLGGGMDMMMMD.MLGGGM.DMMMMD.
32 .......MLLGGGGMMMMMDMLLGGGGMDMMMMMD
33 .......MGGGGGGMDDDD.MGGGGGGM.DDDDD.
34 ........MMMMMM.......MMMMMM........
'''
if __name__=='__main__':
    if 'paint' in sys.argv: show(paint())
    else: run('P1138',s,31,34,art=ART)
