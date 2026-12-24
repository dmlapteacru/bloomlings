"""P1167: a rosemary bush of six upright needled sprigs in a broad stone bowl."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-20,pitch=22)
st=Mat('DXW',share=(.3,.5,.2),line='D');gr=Mat('MGL',share=(.4,.45,.15),line='M')
s.add(cut(cone(2.1,3.1,1.1,.25),at(cyl(2.7,.4,.1),0,1.2,0)),st);s.add(at(torus(2.95,.28,axis='y'),0,1.1,0),st);s.add(at(cyl(2.7,.15),0,.8,0),Mat('E'))
for i,(x,a) in enumerate(((-2,28),(-1.2,13),(-.3,2),(.6,-8),(1.4,-18),(2,-32))):
    top=(x-math.sin(math.radians(a))*3.6,1+math.cos(math.radians(a))*3.6,0)
    s.add(cap((x*.7,.9,0),top,.14),Mat('A'))
    for k in range(1,8):
        t=k/8;b=np.array((x*.7,.9,0))*(1-t)+np.array(top)*t
        for sx in(-1,1): s.add(cap(b,b+(sx*.55,.45,.15*sx),.13),gr)
# --- painted in cells ---
from e2_lib import *
p=C(42,42);X,Y=p.X,p.Y;q=p.put;sh=p.shift
def stamp(x,y,c):
    if 0<=x<42 and 0<=y<42: p.g[y,x]=c
# the bowl's mouth and soil (behind the sprigs)
rim=p.ell(20.5,28.5,17.5,4.8);p.rim(rim,'D');q(rim,'W');q(rim&~sh(rim,-3,-2),'X')
soil=p.ell(20.5,28.7,14.6,3.0);q(soil,'E');p.rim(soil,'D')
q(soil&~sh(soil,1,1),'D');q(p.ell(17,30,7,1.2)&soil,'A')
def sprig(bx,by,tx,ty,bend,tone):
    """A stem from base to tip with pairs of thin needles standing up and out, each a lit cell over a shaded one."""
    hi_,mid,lo=tone
    n=int(by-ty)+1
    axis=[(int(round(bx+(tx-bx)*i/(n-1)+bend*math.sin(math.pi*i/(n-1)))),int(by-i)) for i in range(n)]
    for i in range(3,n-2,3):
        x,y=axis[i];L_=3
        for k in range(1,L_+1):
            stamp(x-k,y-k,hi_);stamp(x-k,y-k+1,mid)
            stamp(x+k,y-k,mid);stamp(x+k,y-k+1,lo)
    for i,(x,y) in enumerate(axis): stamp(x,y,'A' if i<n-4 else mid)
    x,y=axis[-1]
    p.lay(x-1,y-2,f".{hi_}. {hi_}{hi_}{mid} {hi_}{mid}{lo}")
sprig(13,28,8,6,-1,('G','M','M'));sprig(28,28,33,7,1,('G','M','M'))
sprig(20,29,20,3,0,('L','G','M'))
sprig(13,30,4,15,-1,('L','G','M'));sprig(28,30,37,15,1,('L','G','M'))
# little violet flowers at some needle tips
for x,y in((5,8),(17,9),(24,16),(34,10),(3,18)):
    p.lay(x-1,y-1,".H. HHH .H.")
# the stone bowl: its front wall under the rim
wall=p.poly([(3.2,29),(37.8,29),(34,37),(30,40),(11,40),(7,37)])&~p.ell(20.5,28.5,17.5,4.8)
p.rim(wall&~rim,'D');q(wall,'X')
q(wall&(X<17-(Y-30)*.3),'W')
q(wall&(X>30-(Y-30)*.6),'D')
q(wall&~sh(wall,0,-1),'X')
lip=rim&(Y>29)&~p.ell(20.5,27.6,15.6,3.8);q(lip,'W');q(lip&(X>26),'X')
q(sh(rim,0,1)&~rim&wall,'D')
for x,y in((9,34),(10,34),(22,36),(23,36),(27,33),(15,37)):
    if wall[y,x]: q(p.ell(x+.5,y+.5,1.1,.6)&wall,'X' if x<17 else 'D')
if 'paint' in sys.argv: out(p,'P1167');sys.exit()
# --- the cells gone over by hand ---
ART="""
 1 ..................L...................
 2 ...............L.LLG.G................
 3 ...............GLLGMGM................
 4 ......G.........GLGGM.................
 5 .....GGM.......L.GGM.G.........G......
 6 .....GMM.......GL.G.GM........GGM.....
 7 ...H..M..M......GLAGM.......G.GMM.M...
 8 ..HHH.M.MM.....H.GAM.G......MG.M.MM...
 9 ...HMGMMM.....HHH.A.GM.......MGMHM....
10 ....GMAM..M....HGLAGM......G..MHHH....
11 ....MGA..MM....L.GAM.G.....MG..AHM....
12 .....MGAMM.....GL.A.GM......MGAMM.....
13 ..L.G.MAM.M.....GLAGM......G.MAM.M.L..
14 .LLGMG.A.MM....L.GAM.G.....MG.A.MMLLG.
15 LLGM.MGAMM.....GL.A.GMH.....MGALM.LGMG
16 GLG..GMAM..M....GLAGMHHH..G..MAGL..GGM
17 .HLGGMG.A.MM...L.GAM.GH...MG..AMGLGGM.
18 HHHGM.MGGMM....GL.A.GM.....MGLMM.GGM..
19 .HGLA.GGMM..M...GLAGM....G..MGLM.AGM..
20 ...GA.GMA..MM..L.GAM.G...MG..AGL.AM...
21 ...LGAMMGGMM...GL.A.GM....MGLAMGAMG...
22 ...GLA.GGMM..M..GLAGM...G..MGLM.AGM...
23 ....GLAGMADDMMDLDGAMDGDDMGDDAGLAGM....
24 .....GAMMGAMGWWGLWAWGMWWWLGWAMGAM.....
25 ...DDWGAWMAGMDDDGLAGMDDDDGLAMWAMDD....
26 .DDWWDDGADGMDDDDDGAMDDDDDDGLDAMDWXDD..
27 DWWWDDDDGAMAEEEEEEAEEEEEEEAGAMDDDXXXD.
28 DWWDDDEEEAEAEEEEEEAEEEEEEEAEAEEEEDXXD.
29 DWWWWEEEEAAAAAAAAAAAAEEEEEEAEEEEXXXXD.
30 .DDWWWWWEAAAAAAAAAAAAEEEEEAEEXXXXXDD..
31 .DXDDWWWWWWWWWWWWWWWWWWWXXXXXXXXDDXD..
32 ..DWWDDDDWWWWWWWWWWWWWWWXXXXDDDDDDD...
33 ..DXWWWWWDDDDDDDDDDDDDDDDDDDDDDDDXD...
34 ...DWWXXXXWWWWXXXXXXXXXXXDDDDDDDDD....
35 ...DXWWWWWWWWXXXXXXXXXXXXDDDDDDDXD....
36 ....DXWWWWWWWXXXXXXDDDDXDDDDDDDXD.....
37 .....DXWWWWWXXXXXXXXXXXXDDDDDDXD......
38 ......DXWWWWXXXXXXXXXXXDDDDDDXD.......
39 .......DXXXXXXXXXXXXXXXXXXXXXD........
40 ........DDDDDDDDDDDDDDDDDDDDD.........
"""
run('P1167',s,40,40,art=ART)
