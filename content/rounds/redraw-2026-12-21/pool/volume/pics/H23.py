"""H23: a capybara sitting blissfully with closed eyes in a round wooden tub of hot water, a folded towel on its head, a yellow duckling beside it, steam."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=0,pitch=20)
HD=dict(x=-.5,y=1.0,z=.2,ry=-48)
fur=Mat('EAZ',share=(.2,.62,.18),line='E');dk=Mat('E',line='E')
def staves(P):
    a=(np.degrees(np.arctan2(P[:,0],P[:,2]))+9)%20;r=np.full(len(P),-1);r[(a<2.6)&(np.hypot(P[:,0],P[:,2])>3.7)&(P[:,1]<-1.75)]=0;return r
wood=Mat('ZC',share=(.35,.65),line='E',pattern=staves,subs=(Mat('A',line='E'),))
s.add(cut(at(cone(3.7,4.25,1.75,.15),0,-3.2,0),at(cyl(3.75,1),0,-1.2,0)),wood)
for y,r in((-2.35,4.15),(-4.1,3.85)): s.add(at(torus(r,.24,'y'),0,y,0),Mat('EA',line='E'))
s.add(at(cyl(3.8,.3),0,-2.1,0),Mat('BS',share=(.6,.4),line='N'))
s.add(at(ell(2.2,2.3,1.9),.3,-1.6,-.3),fur)
s.add(melt(.6,at(ell(1.55,1.5,1.7),**HD),at(at(box(1.12,1.05,1.35,.6),0,-.3,1.75),**HD)),fur)
s.add(at(at(box(.72,.42,.3,.25),0,.25,3.0),**HD),dk)
for sx in(-1,1): s.add(at(at(ell(.42,.5,.3),sx*1.1,1.25,-.9),**HD),fur)
s.add(at(at(box(1.2,.55,1.0,.25),0,1.75,-.1),**HD),Mat('SW',share=(.3,.7),line='E'))
s.add(at(ell(1.0,.75,.8),2.3,-1.4,2.0),Mat('OY',line='E'));s.add(at(ball(.72),1.95,-.35,2.2),Mat('OY',line='E'));s.add(at(ell(.5,.2,.4),1.3,-.45,2.6),Mat('O',line='E'))
for x in(3.3,-4.3): s.add(tube([(x,.3,0),(x+.6,1.4,0),(x-.1,2.4,0),(x+.6,3.5,0)],.42,.36),Mat('SW',line='B'))
ART="""
 0 .................................BBB..
 1 ...BBB..........................BWWSB.
 2 ..BWWSB........EEEEEEE.........BWWSB..
 3 .BWWSB......EEEWWWWWWWE........BWWSB..
 4 .BWWSB.....EWWWWWWWWWWWE.......BWWWSB.
 5 .BWWWSB....EWWWWWWWWWWWE........BWWWSB
 6 ..BWWWSB...EWWWWWWSSSSSEEEEE.....BWWSB
 7 ...BWWSB...EWWSSSSBBBBBEZZZAE....BWWSB
 8 ..BWWSSB...EWWBBBBSSSSSEZAAAE...BWWSSB
 9 .BWWSSB....EWWSSSSEEEEEZZAAAE..BWWSSB.
10 .BWSSB..EEEEEWEEEEEZZZZZEAAEE..BWWSB..
11 ..BBB.EEZZZZEEZZZZZZZZZZZEEEE..BWWWSB.
12 ....EEEEEZZZZZZZZZZZZZZZZZAAE...BWWSSB
13 ...EEEEEEEZZZZZEZZZZZEZZZZAAAE...BWSSB
14 ...EEAAEEEZZZZZEEZZZEEZZZZAAAE....BBB.
15 ...EEEEEEEZZZZZZEEEEEZZZZZZAAE........
16 ...EZZEZZZZZZZZZPPPPZZZZZZAAAE........
17 ...EZZEZZZZZZZZZPPPPZZZZEEEEEE........
18 ...EZZZEEZZZZEZZZZZZZZZEEYYYYEE.......
19 ...EAZZZZEEEEZZZZZZZZAAEYWWYYYYE......
20 ...EAAZZZZZZZZZZZZZZAAEEYYYEEYYE......
21 ...EEAAAAZZZZZZZZAAAAEOOEYYEEYYE......
22 ..EEEEEAAAAAAAAAAAAEEEOOOYYYYYOEYYE...
23 .EYYSSEEEEEEEEEEEEEEEAEEYYYYYOEYYYOE..
24 EYYSSSSEZZZZZZZZZZZZAAEYYYYYYYYYYYOE..
25 EYSSWSSEZZZZZZZZZZZAAAEYYYYYYYYYYOOEE.
26 EYSSSWWSEZZZZZZZZZAAAAEYYYYYYYYYOOEOE.
27 EYYSSSSWWSBEEEEEEEEEEEBEOYYYYYOOOEEAE.
28 EEYYSSSSSWWWWSSSSSSBBBBBEOOOOOOEEAAEE.
29 .EEYYYSSSSSSSWWWWSSSSSBBSEEEEEEAAAEE..
30 .EYEEYYYYYSSSSSSSSSSSSSSSOOOOAAAEEAE..
31 .EYYYEEEEYYYYYYOOOOOOOOOOOOAEEEEAAAE..
32 .EYYYEYYYEEEEEEEEEEEEEEEEEEEEOAAEAAE..
33 .EEYYEYYYEOOOOEOOOOOOEOOOOOEOAAAEAEE..
34 ..EYYEYYYEOOOOEOOOOOOEOOOOOEOAAAEAE...
35 ..EAAAEYYEOOOOEOOOOOOEOOOOOEOAAEAAE...
36 ...EAZZZZAAAAAAAAAAAAAAAAAAAAAAAAE....
37 ...EEEEAAAAAAAAAAAAAAAAAAAAAAAEEEE....
38 ....EEYYEEEEEEEEEEEEEEEEEEEEOAAEE.....
39 ......EEEEOOOOEOOOOOOEOOOOOEEEE.......
40 ..........EEEEEEEEEEEEEEEEE...........
"""
if __name__=='__main__': run('H23',s,39,39,art=ART)
