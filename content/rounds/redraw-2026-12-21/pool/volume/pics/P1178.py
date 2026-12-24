"""P1178: a butterfly with four rounded red-orange wings, one big blue eye spot on each."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=8)
w=Mat('EROY',share=(.1,.3,.45,.15),line='E')
for sx in(-1,1):
    for x,y,a,b,rz in((2.3,1.4,2.4,1.9,32),(1.8,-1.5,1.8,1.6,-30)):
        s.add(at(ell(a,b,.35),sx*x,y,0,rz=sx*rz,ry=-sx*18),w)
        s.add(at(ball(.8),sx*(x+.4),y+.2,0),Mat('ZC',line='Z'));s.add(at(ball(.55),sx*(x+.4),y+.2,.5),Mat('NB',line='N'))
    s.add(cap((sx*.2,2,.2),(sx*1.3,3.9,.3),.14),Mat('E'));s.add(at(ball(.3),sx*1.3,3.9,.3),Mat('AY'))
s.add(at(ell(.5,2.3,.6),0,-.4,.3),Mat('EA',line='E'));s.add(at(ball(.65),0,2,.3),Mat('EA',line='E'))
# --- painted in cells: one half drawn, the other mirrored, the light from the upper left on both ---
from e2_lib import *
p=C(35,34);X,Y=p.X,p.Y;q=p.put;sh=p.shift
# drawn on a 35-cell grid, so the mirror is exact: column c and column 34-c
up=[(16.5,13.5),(13,7.5),(9,3.6),(4,2.2),(1,4),(1.2,10),(3.8,15),(8,17.2),(16.5,17.8)]
dn=[(16.5,17.8),(8.5,18.4),(4.4,20.8),(3,25),(5,29),(9.5,30.8),(13,28.5),(16.5,22.5)]
for pts,(ex_,ey,r) in((dn,(9.5,24.5,3.6)),(up,(8.5,9.5,4.4))):
    wg=p.poly(pts,smooth=8);p.rim(wg,'E');q(wg,'R')
    q(p.ell(ex_-.5,ey-.5,r+2.6,r+2.4)&wg&~p.grow(~wg),'O')
    q(wg&~sh(wg,2,2)&~p.grow(~wg)&(Y<ey)&(X<ex_),'Y')
    ring=p.ell(ex_,ey,r,r)&wg;q(ring,'C');q(ring&~sh(ring,-1,-1),'Y')
    iris=p.ell(ex_,ey,r-1.4,r-1.4);q(iris,'N');q(iris&~sh(iris,1,1),'B')
    p.lay(int(ex_-1),int(ey-1),"CC C.")
# cream dots by the wing tips
for x,y in((3,4),(3,13),(5,27)): p.lay(x,y,"CC CC")
# the right wings are the left ones mirrored
p.g[:,18:]=p.g[:,:17][:,::-1]
# antennae
for pts in([(16,7),(13.5,3.5),(11,2)],[(19,7),(21.5,3.5),(24,2)]): q(p.line(pts,1.1),'E')
for x in(8,23): p.lay(x,0,".EE. EYAE EAAE .EE.")
# body
body=p.ell(17.5,20.5,2.4,9.6);p.rim(body,'E');q(body,'A');q(body&~sh(body,-1,0),'E')
for y in(19,23,27): q(body&(Y>y)&(Y<y+1),'E')
head=p.ell(17.5,9.5,3.4,3.1);p.rim(head,'E');q(head,'A');q(head&~sh(head,-1,-1),'E')
p.lay(15,8,"CE");p.lay(18,8,"CE");p.lay(15,9,"EE");p.lay(18,9,"EE");p.lay(17,11,"E")
if 'paint' in sys.argv: out(p,'P1178');sys.exit()
# --- the cells gone over by hand ---
ART="""
 1 .........EE.............EE.........
 2 ..EEEE..EYAE...........EYAE..EEEE..
 3 .ERRRREEEAAEE.........EEAAEEERRRRE.
 4 ERYYYYRRREE..E.......E..EERRRYYYYRE
 5 ERYCCOOOORE...E.....E...EROOOOCCYRE
 6 ERYCCOOCCCRE..EE.E.EE..ERCCCOOCCYRE
 7 ERYOOCCCBCCYE..EEAEE..EYCCBCCCOOYRE
 8 ERYOOCBBBNBCREEAAAAAEERCBNBBBCOOYRE
 9 ERYOCCBCCNNCYEACEACEEEYCNNCCBCCOYRE
10 EROOCBBCNNNNYEAEEAEEEEYNNNNCBBCOORE
11 EROOCCNNNNNYYEAAAAAEEEYYNNNNNCCOORE
12 .EROOCBNNNNYOOEEAEEEEOOYNNNNBCOORE.
13 .EROOYCCNYYYOOREEEEEROOYYYNCCYOORE.
14 ..ECCOOYYYOOORREAEEERROOOYYYOOCCE..
15 ..ECCOOOOOOORRREAAEERRROOOOOOOCCE..
16 ...ERROOOORRRREAAAAEERRRROOOORRE...
17 ....EERRRRRRRREAAAAEERRRRRRRREE....
18 ......EEEERRRREAAAAEERRRREEEE......
19 ......EERREEEEEAAAAEEEEEERREE......
20 .....ERRYOOOOREEEEEEEROOOOYRRE.....
21 ....ERYYYOOOOOEAAAAEEOOOOOYYYRE....
22 ...ERYYYCCCOOOEAAAAEEOOOCCCYYYRE...
23 ..ERYYYCCBCCOOEAAAAEEOOCCBCCYYYRE..
24 ..ERYYCCCCNCYOEEEEEEEOYCNCCCCYYRE..
25 ..EROOCBCNNNYOEAAAAEEOYNNNCBCOORE..
26 ..EROOCCNNNYYOEAAAAEEOYYNNNCCOORE..
27 ..EROOOCCNYYOREEAAEEEROYYNCCOOORE..
28 ...ERCCOYYYOOREEEEEEEROOYYYOCCRE...
29 ....ECCOOOOORE.EAAEE.EROOOOOCCE....
30 .....ERROOORE...EEE...EROOORRE.....
31 ......EERRRE.....E.....ERRREE......
32 ........EEE.............EEE........
"""
run('P1178',s,40,40,art=ART)
