"""P0906: a cake of hay bales: plump bales tied with twine, pink icing running down, a cherry on the top."""
import sys;R='/tmp/claude-0/s/053257380659/scratchpad/mem/poolredraw';sys.path[:0]=[R,R+'/vol']
from vox import *
from c_paint import G,poly,lay
from c_cells import Cells
from c_tok import rows
HI='hi' in sys.argv
YAW,PIT=-30,17
s=Scene(yaw=YAW,pitch=PIT);KIND=[]
hay=Mat('AOYC',at=(.3,.5,.75));tw=Mat('E');ice=Mat('RPKW',at=(.2,.45,.85));ch=Mat('ERP',at=(.3,.7));st=Mat('M');lf=Mat('MG',at=(.5,))
def add(f,m,kind): s.add(f,m);KIND.append(kind)
def bale(a,b,c,x,y,z,tws):
    """A bale, half sizes a (long) b c: it swells between the twines."""
    bx=box(a,b,c,.34)
    def f(P):
        g=sum(np.exp(-((P[:,0]-t)/.17)**2) for t in tws);return bx(P)+.15*g-.04
    add(at(f,x,y,z),hay,'hay')
    for t in tws: add(at(both(at(box(.10,b,c,.09),t,0,0),lambda P:-bx(P)-.35),x,y,z),tw,'twine')
def icing(a,c,y,drips,x=0,z=0,th=.17,w=.3):
    D=[at(box(a,th,c,.17),x,y,z)]
    for face,u,l in drips:
        p=(x+u,y,z+c-.12) if face=='f' else (x+a-.12,y,z-u);D.append(cap(p,(p[0],p[1]-l,p[2]),w,w+.05))
    add(melt(.2,*D),ice,'ice')
A1,C1,B1=2.35,1.7,1.12
bale(A1,B1,C1/2+.02,0,B1,C1/2,(-1.0,.95));bale(A1,B1,C1/2+.02,0,B1,-C1/2,(-1.0,.95))
y=2*B1+.08
icing(A1+.1,C1+.1,y,(('f',-2.02,.95),('f',-1.45,.2),('f',-.35,.75),('f',.25,.2),('f',1.55,.95),('f',2.1,.3),('s',-.9,.75),('s',.45,.95),('s',1.45,.4)))
A2,C2,B2=1.4,1.15,.95
y2=y+.12;bale(A2,B2,C2,-.05,y2+B2,0,(-.6,.6))
y3=y2+2*B2+.08
icing(A2+.1,C2+.1,y3,(('f',-1.2,.8),('f',-.72,.15),('f',.0,.7),('f',1.15,.75),('s',-.35,.35),('s',.75,.75)),x=-.05,w=.27)
r=.74;C=(-.05,y3+.12+r*.86,.05)
add(at(ball(r),*C),ch,'cherry')
add(tube([(C[0],C[1]+r*.8,C[2]),(C[0]+.06,C[1]+r+.3,C[2]),(C[0]+.35,C[1]+r+.62,C[2])],.10,.12),st,'stem')
add(at(at(ell(.56,.13,.3),.5,0,0),C[0]+.1,C[1]+r+.22,C[2],rz=6,ry=-25,rx=40),lf,'leaf')
def paint(c):
    g=G(w=c.w,h=c.h);H,W=c.h,c.w;K=[[KIND[c.id[y,x]] if c.id[y,x]>=0 else '' for x in range(W)] for y in range(H)]
    for y in range(H):
        for x in range(W):
            i=c.id[y,x]
            if i<0: continue
            k=K[y][x];n=c.N[y,x];v=c.v[y,x];P=c.P[y,x];up=n[1]>.6;side=n[0]>.55*abs(n[2])+.25
            if k=='hay':
                low=y2 if P[1]>y2 else 0;h=P[1]-low;T=(-A2-.05,-.65,.55,A2-.05) if low else (-A1,-1.0,.95,A1);j=max(0,min(2,sum(P[0]>a for a in T)-1));u=(P[0]-T[j])/(T[j+1]-T[j])
                if side: q='O'
                else: q='O' if h<.2 or u>.86 and j<2 else 'Y'
                if K[y-1][x]=='ice': q='A' if side else 'O'
            elif k=='twine': q='E'
            elif k=='ice': q=('P' if v<.6 else 'K') if up else 'P' if side or v<.42 else 'K'
            elif k=='cherry': q='E' if v<.30 else 'P' if c.sp[y,x]>.94 else 'R'
            elif k=='stem': q='M'
            else: q='G' if v>.6 else 'M'
            g.put(x,y,q)
    m={(x,y) for y in range(H) for x in range(W) if g.at(x,y)!='.'}
    edge={'hay':'A','twine':'E','ice':'R','cherry':'E','stem':'M','leaf':'M'}
    for y in range(H):
        for x in range(W):
            if (x,y) in m: continue
            for a,b in((0,1),(-1,0),(1,0),(0,-1)):
                if (x+a,y+b) in m: g.put(x,y,edge[K[y+b][x+a]]);break
    return g
# The hand: the model's cells (run with `raw` to see them) drawn over row by row.
ART="""
0: M22-26
1: M17-18 M21 G22-26 M27
2: M18-20 M21 G22-25 M26
3: M19 M20-21 M22-25
4: E17-20 M19
5: E15 R16-21 M19 E22
6: E15 R16 P17-18 R19-21 E22
7: E14 R15 P16 W17 P18 R19-22 E23
8: E14 R15 P16 W17 P18 R19-22 E23
9: R12-13 E14 R15-16 P17 R18-21 E22-23 R24-26
10: R10-11 W12-13 E14 R15-21 E22-23 P24-26 R27-29
11: R9 W10-14 E15 R16-20 E21-22 P23-25 K26-29 R30
12: R8 K9 W10-14 E15-16 R17-19 E20-22 P23-25 K26-30 R31
13: R8 K9-12 W13-16 E17-20 P21-24 K25-28 P29-30 R31
14: R8 K9-15 W16-21 K22-25 P26-30 R31
15: R8 K9-19 W20-23 P24-30 R31
16: R8 K9-11 P12 O13 E14 K15-17 P18 O19 E20 K21-23 P24-30 R31
17: R8 K9-10 P11 O12 Y13 E14 K15-16 P17 O18 O19 E20 K21-22 P23 A24-25 P26-27 A28 P29-30 R31
18: R8 K9-10 P11 Y12 Y13 E14 P15-16 O17-19 E20 K21-22 P23 O24-25 P26-27 O28 P29 R30
19: R8 P9-10 O11 C12-13 E14 O15-16 C17-18 O19 E20 P21-22 O23 O24-25 A26-27 O28 O29 O30-32
20: A6-8 O9-10 Y11-13 E14 Y15-18 O19 E20 O21-22 Y23 O24-26 A27-28 O29 A30
21: R7-8 A9 Y10 C11-12 O13 E14 C15-17 Y18 O19 E20 Y21-23 O24-29 A30 R31-36
22: R4-6 W7 O8-9 Y10-12 O13 E14 Y15-18 O19 E20 C21-22 Y23 O24 A25-26 O27-29 A30 P31-33 K34-36 R37
23: R3 W4-9 A10 O11-12 Y13 E14 Y15 O16-18 O19 E20 Y21-22 O23-26 A27-28 A29-31 P32-33 K34-37 R38
24: R2 W3-8 A9 A10 A11-13 E14 O15-19 E20 O21-26 A27-28 P29-32 K33-36 P37-38 R39
25: R2 K3-6 W7-14 A15-19 E20 A21-26 P27-31 K32-35 P36-38 R39
26: R3 K4-11 W12-20 P21-29 K30-33 P34-38 R39
27: R3 K4-16 W17-24 K25-30 P31-38 R39
28: R3 K4-7 P8 O9 E10 K11-17 P18 K19-20 W21-26 P27-38 R39
29: R3 K4-6 P7 O8-9 E10 K11-16 P17 O18 O19 E20 K21-26 P27-38 R39
30: R3 K4-5 P6 O7 C8-9 E10 K11-14 P15 O16-19 E20 K21-25 P26 A27-28 P29-31 A32 P33-35 A36 P37-38 R39
31: R3 K4-5 P6 Y7-9 E10 P11-13 O14 Y15 C16-18 O19 E20 K21-24 P25 O26 A27 O28 P29-30 A31 O32 P33-34 A35 O36 P37 R38
32: R3 P4-5 O6 C7-8 Y9 E10 O11-13 Y14-18 O19 E20 K21-24 P25 Y26 O27-28 A29-30 O31-32 A33-34 O35-36 A37
33: O1-3 O4-5 Y6-9 E10 C11-14 Y15-18 O19 E20 P21-24 O25 Y26 O27-36 A37
34: A3 Y4 C5-7 Y8 O9 E10 Y11-14 C15-17 Y18 O19 E20 O21-24 Y25-26 O27-29 A30-32 O33-36 O37-39
35: A3 Y4-8 O9 E10 Y11 O12-14 Y15-18 O19 E20 C21-23 Y24-26 O27-34 A35-36 A37
36: A2-3 O4-5 Y6-8 O9 E10 Y11-15 O16-18 O19 E20 Y21-26 O27 A28-30 O31-35 A36
37: O1-4 Y5-6 O7-8 O9 E10 C11-13 Y14-18 O19 E20 Y21-22 C23-25 Y26 O27-32 A33-34 A35-37
38: A5 O6-9 E10 O11-14 Y15-17 O18-19 E20 Y21-26 O27-28 A29-31 O32 A33
39: A4-9 E10 O11-18 O19 E20 Y21-23 O24-26 O27-30 A31-32
40: E10 A11-18 A19 E20 O21-29 A30-33
41: A20-29
"""
if __name__=='__main__':
    if HI: s.hi('vol/m906-hi.png')
    if not 'raw' in sys.argv and not HI: save('main-906',rows(ART));sys.exit()
    c=Cells(s,38,39,bias={i:1.8 for i,k in enumerate(KIND) if k in('twine','stem')})
    g=paint(c)
    r=trim(g.rows());json.dump(r,open('vol/c906base.json','w'))
    if 'raw' in sys.argv: print('   '+''.join(str(i%10) for i in range(len(r[0]))));[print(f'{i:2d} {q}') for i,q in enumerate(r)]
    save('main-906',rows(ART))
