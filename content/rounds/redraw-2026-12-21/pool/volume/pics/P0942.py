"""P0942: a ropeway whose cabins are two mittens, pink and blue, on a thick golden cable over a green pylon."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-10,pitch=10)
gold=Mat('YC',share=(.75,.25),line='E');grn=Mat('MG',share=(.4,.6),line='M');cuf=Mat('ZC',share=(.3,.7),line='E')
sl=lambda x:3.6+.24*x
s.add(cap((-5,sl(-5),0),(5,sl(5),0),.27),gold)
s.add(cap((0,-3.8,-.6),(0,sl(0)-.8,-.6),.42,.32),grn);s.add(at(ell(3.4,1.9,1.6),0,-4.9,-.5),grn);s.add(cap((-1,sl(-1)-.75,-.4),(1,sl(1)-.75,-.4),.3),grn)
for x in(-.75,.75): s.add(at(cyl(.4,.3,.08,axis='z'),x,sl(x)-.62,0),gold)
for x,r,sg in((-2.75,'RP',1),(2.75,'NB',-1)):
    m=Mat(r,share=(.28,.72),line=r[0]);y=sl(x)
    s.add(cap((x,y,.2),(x,y-1.4,.2),.24),gold);s.add(at(cyl(.42,.28,.08,axis='z'),x,y+.1,.3),gold)
    s.add(at(box(1.25,.52,.75,.25),x,y-1.75,.2),cuf)
    s.add(melt(.35,at(ell(1.5,1.75,.85),x,y-3.6,.2),at(box(1.1,.6,.7,.3),x,y-2.6,.2),cap((x+sg*1.0,y-2.8,.25),(x+sg*2.0,y-3.6,.25),.5,.5)),m)
    s.add(at(box(.62,.5,.2,.12),x-sg*.15,y-3.45,1.0),cuf);s.add(at(box(.42,.3,.2,.06),x-sg*.15,y-3.45,1.12),Mat('S',line='N'))
# --- painted in cells over the model, then gone over by hand ---
ART="""
 0 .................................EEEEEEEE.
 1 .............................EEEEYYYECCYYE
 2 ........................EEEEEYYEYYYYYEYYYE
 3 ..................EEEEEEYYCCCYYEYYEYYEYYE.
 4 ............EEEEEECCYYYYYYYYYYYEYYYYYEEE..
 5 .......EEEEEYYYYYCYYEEEYYYYYYEEEEYYYE.....
 6 ..EEEEEYYYEYYYYYYYYEYYYEEEEEE...EEEEE.....
 7 .ECCYEYYYYYEYYYYYYEYYYYYE...EEEEEEEEEEEE..
 8 EYYYYEYYEYYEEEEEEEYYEEEYYE.ECCCCCCCCCCCCE.
 9 EYYYYEYYYYYE.....EYYEEEYYE.ECCBCCBCCBCCBE.
10 .EEEEEEYYYE......EYYEEEYYE.ECCBCCBCCBCCBE.
11 ......EEEEE.......EYYYYYE..ECCBCCBCCBCCBE.
12 ..EEEEEEEEEEEE....MEYYYEM..NEEEEEEEEEEEENN
13 .ECCCCCCCCCCCCE...MGEEEMM.NBBBBBBBBBBBBNNN
14 .ECCPCCPCCPCCPE...MGGGGMMNBBBBCCCCCCCCCNNN
15 .ECCPCCPCCPCCPE...MGGGGMNBBBBBCNNNCNNNCNNN
16 .ECCPCCPCCPCCPE...MGGGGNBBBBBBCNBBCNBBCNNN
17 .REEEEEEEEEEEERR..MGGGGNBBBBBBCNBBCNBBCNNN
18 .RPPPPPPPPPPPPPPR.MGGGNBBBBNNBCNBBCNBBCNNN
19 .RPPCCCCCCCCCPPPPRMGGGNBBBBNNBCCCCCCCCCNNN
20 .RPPCNNNCNNNCPPPPPRGGGNBBBNNBBBBBBBBBBNNNN
21 .RPPCNBBCNBBCPPPPPRRGGNBBNNNBBCBBBBBBBNNNN
22 .RPPCNBBCNBBCRRPPPPRGGGNNNN.NBCBBBBBBBNNN.
23 .RPPCNBBCNBBCRRPPPPRRGGMNN..NBCCBBBBBNNNN.
24 .RPPCCCCCCCCCRRRPPPRRGGMM...NBBCCBBBNNNNN.
25 .RPPPPPPPPPPRRRRPPPRRGGMM....NNNNNNNNNNN..
26 .RPPCPPPPPPPRRRRPPRRRGGMM.....NNNNNNNNN...
27 ..RPCPPPPPPPRRR.RRRRGGGMM......NNNNNNN....
28 ..RPCCPPPPPRRRR..RRGGGGMM.................
29 ..RPPCCPPPRRRRR...MGGGGMM.................
30 ...RRRRRRRRRRR...MGGGGGGMM................
31 ....RRRRRRRRR....MGGGGGGMM................
32 .....RRRRRRR.....MGGGGGGMM................
33 ................MMGGGGGGMMM...............
34 .............MMMMMGGGGGGMMMMMM............
35 ...........MMGGGGMGGGGGGMMGMMMMM..........
36 ..........MGGGGGGMGGGGGGMMGGGMMMM.........
37 .........MGGGGGGGGMMMMMMMGGGGGMMMM........
38 ........MGGGGGGGGGGGGGGGGGGGGGGMMMM.......
39 .......MGGGGGGGGGGGGGGGGGGGGGGGGMMMM......
40 .......MGGGGGGGGGGGGGGGGGGGGGGGGMMMM......
41 ........MMMMMMMMMMMMMMMMMMMMMMMMMMM.......
"""
run('P0942',s,38,38,art=ART)
