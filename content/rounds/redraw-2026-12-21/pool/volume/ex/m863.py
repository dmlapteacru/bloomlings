"""P0863: a plump armadillo floating in a swim ring. The solid model below (hi) gave the form, the view (yaw -27, pitch 27) and the light;
the picture is drawn over it by hand in layers, from the back to the front: the ring, the tail, the shell, the ring's front, the head, the paws."""
import sys;sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.dirname(__import__('os').path.abspath(__file__))))
from vox import *
def model():
    SH=dict(x=-.35,y=.95,z=-.05,rz=6);loc=local(**SH)
    def bands(P):
        q=loc(P);x=q[:,0]+.10*q[:,1];r=np.full(len(P),-1)
        for c in(-.70,-.30,.10,.50): r[np.abs(x-c)<.045]=0
        return r
    def stripe(P): a=np.degrees(np.arctan2(P[:,2],P[:,0]))+8;return np.where((a%60)<30,0,-1)
    skin=Mat('AZC',at=(.36,.72),line='E');nose=Mat('J',line='J',small=True);inn=Mat('P',line='E')
    s=Scene(yaw=-27,pitch=27)
    s.add(torus(1.78,.52,'y'),Mat('ERP',at=(.40,.86),line='E',pattern=stripe,subs=[Mat('XW',at=(.64,),line='E')]))
    s.add(at(ell(1.5,1.34,1.12),**SH),Mat('DXZW',at=(.52,.84,.95),line='E',pattern=bands,subs=[Mat('D',line='D',small=True)]))
    H_=lambda f:at(f,1.28,1.46,.60,ry=-22,rz=-6,s=1.02)
    s.add(H_(melt(.3,ell(.86,.76,.78),cap((.4,-.22,0),(1.28,-.36,0),.42,.22))),skin);s.add(H_(at(ball(.23),1.50,-.32,0)),nose)
    s.add(H_(both(ell(.93,.83,.85),lambda P:(.34+.35*np.abs(P[:,2])-.05*P[:,0]-P[:,1])*.8)),Mat('DXZ',at=(.30,.70),line='E'))
    for z in(.36,-.36): s.add(H_(at(ball(.13),.66,.12,z*1.35)),nose)
    for z,r in((.42,20),(-.42,-20)): s.add(H_(at(at(ell(.14,.46,.28),0,.40,0),-.25,.55,z,rx=r)),skin);s.add(H_(at(at(ell(.10,.33,.16),0,.40,0),-.16,.55,z,rx=r)),inn)
    s.add(cap((.75,.75,1.1),(.92,.45,1.95),.28,.31),skin);s.add(cap((1.75,.75,.75),(2.05,.45,1.0),.28,.30),skin)
    s.add(tube([(-1.5,.8,-.1),(-1.95,.85,-.1),(-2.25,1.25,-.1),(-2.1,1.85,-.1)],.34,.13),Mat('DXZ',share=(.12,.56,.32),line='E'));return s
# A token is a letter and its columns; a layer covers what is under it.
BACK="""
16 E33-37
17 W34-36 E37-38
18 P32-33 W34-38 E39
19 P31-33 W34-39 E40
20 E3 P4-8 R9 W30-40 E41
21 E2 P3-8 R9-10 E11-14 W31-34 P35-39 R40 W41 E42
22 E2 P3-8 R9-10 E11-16 W31-34 P35-39 R40-41 E42
23 E1 P2-7 R8-10 E11-16 W31-34 P35-39 R40-41 E42
24 E1 P2-3 W4-9 R10 E11-16 W31-33 P34-38 R39-41 E42
"""
TAIL="""
5 E5-6
6 E4 Z5 X6 E7
7 E3 Z4 X5-6 E7
8 E3 D4-6 E7
9 E2 Z3 X4-6 E7
10 E2 Z3 X4-6 E7
11 E2 D3-6 E7
12 E2 Z3-4 X5-6 E7
13 E3 Z4 X5-6
14 E3 X4 D5-6
15 E4 D5 X6
16 E5 X6
17 E6
"""
# The shell: its outline by rows, the three grooves between the plates, and how far down each column stays lit or falls into shade.
RIM={4:(16,22),5:(16,22),6:(13,24),7:(11,25),8:(10,26),9:(9,26),10:(9,28),11:(8,28),12:(8,28),13:(8,28),14:(7,28),15:(7,28),16:(7,28),17:(7,28),18:(7,28),19:(7,28),20:(8,28),21:(8,28),22:(9,28),23:(10,28),24:(12,28),25:(13,28)}
GROOVE={5:(17,21),6:(15,19,23),7:(14,18,22),8:(13,17,21),9:(13,17,21),10:(12,16,20),11:(12,16,20),22:(12,16,20),23:(12,16,20),24:(13,17,21),25:(14,18)}
LIT=lambda x:16 if x<9 else 15 if x<12 else 14 if x<14 else 13 if x<16 else 12 if x<18 else 11 if x<20 else 10 if x<22 else 9 if x<24 else 8
SHADE=lambda x:23 if x<10 else 22 if x<13 else 21 if x<15 else 20 if x<17 else 19 if x<18 else 18 if x<20 else 16
GLINT={7:(15,17),8:(14,16),9:(14,16),10:(13,15),11:(13,14)}
def shell():
    L=['4 E16-22','5 E13-15 E23-24','6 E11-12 E25-26','7 E10 E26-27','8 E9 E27-28','9 E8 E27-28','10 E8','11 E7','12 E7','13 E7']+[f'{y} E6' for y in range(14,20)]+['20 E7','21 E7','22 E8','23 E9','24 E10-11','25 E11-12','26 E13-28','27 E14-28']
    for y,(a,b) in RIM.items():
        if y==4: continue
        for x in range(a,b+1):
            gr=x in GROOVE.get(y,(11,15,19));k=0 if y<=LIT(x) else 1 if y<SHADE(x) else 2
            L.append(f"{y} {('DDE' if gr else 'ZXD')[k]}{x}")
            if not gr and y in GLINT and GLINT[y][0]<=x<=GLINT[y][1]: L.append(f'{y} C{x}')
    return chr(10).join(L)
SHELL=shell()
FRONT="""
25 E1 P2 W3-10 R11 E12-36 W37-39 R40-41 E42
26 E1 W2-9 P10-12 E13-36 W37-39 R40-41 E42
27 E1 W2-8 P9-13 E14-26 P27-32 W33-39 X40 E41-42
28 E1 W2-7 P8-15 W16-24 P25-32 W33-39 X40 E41-42
29 E2 W3-7 P8-15 W16-24 P25-31 R32-33 W34-38 X39-41 E42
30 E2 X3 W4-6 P7-14 R15 W16-24 P25-28 R29-33 W34-38 X39-41 E42
31 E3 X4 W5-6 P7-10 R11-15 W16-24 R25-33 W34-37 X38-40 E41
32 E4 X5 W6 R7-15 W16-24 R25-33 W34-35 X36-39 E40
33 E5 X6 R7-15 W16-24 R25-33 X34-38 E39
34 E6-7 R8-15 W16-22 X23-24 R25-32 E33 X34-36 E37-38
35 E8-9 R10-15 W16-19 X20-24 R25-30 E31-36
36 E10-12 R13-15 X16-24 R25-26 E27-33
37 E13-16 X17-24 E25-30
38 E17-25
"""
HEAD="""
5 E34-35
6 E33 C34 Z35 E36
7 E32 C33 Z34 P35 E36
8 E31 C32 Z33 P34-35 E36
9 E31 C32 Z33 P34-35 E36
10 E30 C31 Z32 P33-34 E35
11 E28-30 C31 Z32 P33-34 E35
12 Z28-31 X32-34 E35
13 Z28-32 X33-35 E36
14 Z28-31 X32-36 E37
15 E23 C24-26 D27-29 X30-36 E37
16 E23 C24-29 D30-32 X33-36 E37
17 E22 C23-30 Z31-32 D33-35 X36-37 E38
18 E22 C23-28 J29-31 Z32-35 D36-37 E38
19 E22 C23-28 W29 J30-31 Z32-35 W36 J37 E38
20 E22 C23-27 Z28 J29-31 Z32-35 J36-37 E38
21 E23 C24-25 Z26-28 J29-31 Z32-33 C34-35 J36-37 E38
22 E23 Z24-31 C32-36 Z37 E38
23 E23 Z24-25 P26-28 Z29-31 C32-36 Z37 E38
24 E23 Z24-25 P26-28 Z29 E30 Z31 C32-35 Z36 J37-39
25 E24-25 Z26-30 E31-34 A35 J36 W37 J38-40
26 E25-26 Z27-34 A35 J36-40
27 E27-29 Z30-33 E34-35 J36-40
28 E30-33 J37-39
7 E24-26
8 E23 C24-25 Z26 E27
9 E22 C23 Z24 P25-26 E27
10 E22 C23 Z24 P25-26 Z27 E28
11 E22 Z23-24 P25-27 E28
12 E22 Z23-24 P25-27 E28
13 E22 Z23-24 P25-27 E28
14 E22 A23 Z24 P25-26 E27
15 E23 A24 E25-26
"""
PAWS="""
20 E20-21 C22
21 E20 C21-22
22 E19 C20-22 Z23
23 E19 C20-22 Z23-24
24 E18 C19-22 Z23-24 A25
25 E18 C19-22 Z23-24 A25 E26
26 E17 C18-22 Z23-24 A25 E26
27 E17 C18-22 Z23-24 A25 E26
28 E17 C18-19 E20 C21-22 E23 Z24 A25 E26
29 E17 C18-19 E20 C21-22 E23 Z24 A25 E26
30 E17 Z18-19 E20 Z21-22 E23 A24-25 E26
31 E18-25
27 E30-36
28 E29 C30-33 Z34-35 A36 E37
29 E29 C30-31 E32 C33 Z34 E35 A36 E37
30 E29 Z30-31 E32 Z33-34 E35 A36 E37
31 E30-36
"""
def draw():
    g=[['.']*46 for _ in range(44)]
    for L,up in((BACK,0),(TAIL,2),(SHELL,2),(FRONT,0),(HEAD,2),(PAWS,0)):
        for l in L.strip().split('\n'):
            y,*ts=l.split()
            for t in ts:
                a,_,b=t[1:].partition('-')
                for x in range(int(a),int(b or a)+1): g[int(y)-up][x]=t[0]
    return [''.join(r) for r in g]
if __name__=='__main__':
    if 'hi' in sys.argv: model().hi('vol/m863-hi.png')
    save('main-863',model().cells(40,40,inner=False) if 'raw' in sys.argv else draw())
