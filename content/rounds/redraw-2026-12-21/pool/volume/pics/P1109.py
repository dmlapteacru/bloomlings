"""P1109: a pair of rain boots, the toes to the lower left; blue rubber, yellow turned-down cuffs, red soles, a cream patch."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from set05_tools import tok
SOLE=[(-.62,-.75),(-.35,-1.0),(.35,-1.0),(.62,-.75),(.66,-.2),(.62,.3),(.78,.85),(.82,1.4),(.62,1.9),(.25,2.12),(-.25,2.12),(-.62,1.9),(-.82,1.4),(-.78,.85),(-.62,.3),(-.66,-.2)]
def boot(s,x,z,ry,patch=False):
    L=local(x,0,z,ry=ry);on=lambda f:(lambda P:f(L(P)))
    def pat(P):
        q=L(P);r=np.full(len(P),-1);r[(ln((q-np.array([.8,2.12,.02]))*np.array([.3,1,1]))<.42)]=0;return r
    blue=Mat('NBS',share=(.24,.62,.14),line='N',up=-.18,pattern=pat if patch else None,subs=(Mat('ZC',share=(.2,.8),line='A'),))
    red=Mat('ER',share=(.25,.75),line='E');yel=Mat('AOY',share=(.06,.28,.66),line='A',up=.12);dark=Mat('E',line='E')
    shaft=at(cone(.70,.80,1.0,.1),0,1.8,-.12);foot=at(ell(.80,.72,1.02),0,.92,1.05);heel=at(ell(.72,.8,.85),0,.95,-.12)
    s.add(on(both(melt(.55,shaft,foot,heel),lambda P:.42-P[:,1])),blue)
    s.add(on(at(plate(SOLE,.24,.10),0,.24,0,rx=90)),red)
    s.add(on(cut(at(cone(1.08,.98,.40,.16),0,3.15,-.12),at(cyl(.74,1),0,3.95,-.12))),yel)
    s.add(on(at(cyl(.80,.1),0,2.92,-.12)),dark)
s=Scene(yaw=0,pitch=20)
boot(s,.75,.75,-52,True);boot(s,-.62,-.85,-40)
# the model's cells were the base; drawn over by hand, a token is a letter and its columns
ART=tok("""
0: A9-16
1: A7-8 Y9-16 A17-18
2: A6 C7-8 Y9 A10-15 Y16-18 A19
3: A5 C6 Y7 E8-17 Y18-19 A20
4: A5 Y6-8 E9-16 Y17-18 A19-25
5: A5 Y6-10 E11-14 Y15-16 A17-18 Y19-25 A26-27
6: A5 Y6-14 O15 A16 C17-18 Y19 A20-24 Y25-27 A28
7: A5 Y6-12 O13-14 A15 C16 Y17 E18-26 Y27-28 A29
8: A5 Y6-12 O13-14 A15 Y16-18 E19-25 Y26-28 A29
9: A6 Y7-11 O12-14 A15 Y16-20 E21-23 Y24-27 O28 A29
10: A7-15 Y16-25 O26-28 A29
11: N8-14 A15 Y16-24 O25-28 A29
12: N8 S9-10 B11-13 N14 A15 Y16-24 O25-28 A29
13: N8 S9-10 B11-14 N15 A16 Y17-23 O24-27 A28
14: N7 B8 S9 B10-14 N15-16 A17-27
15: N6 B7-14 N15-16 N17-28
16: N4-5 B6-14 N15-17 S18-19 B20-22 C23-25 N26-28
17: N3 B4 S5-7 B8-13 N14-16 B17 S18-19 B20-21 C22-26 N27-28
18: N2 B3 S4-7 B8-13 N14-15 B16-17 S18-19 B20-21 C22-25 Z26 N27-28
19: N2 S3-6 B7-12 N13-14 B15-21 C22-24 Z25-26 N27-28
20: N2 S3-5 B6-11 N12-13 B14 S15-17 B18-22 Z23-25 B26 N27-28
21: N2 B3-10 N11-12 B13 S14-17 B18-25 N26-28
22: N2 B3-9 N10-11 B12 S13-16 B17-25 N26-28
23: N3 B4-7 N8-9 N10 B11 S12-15 B16-25 N26-28
24: E2 N3-8 N9-10 B11 S12-13 B14-24 N25-28
25: E1 R2-3 N4-7 E8 E9 N10 B11-23 N24-28
26: E1 R2-8 E9 N10 B11-22 N23-27 R28 E29
27: E1 R2-8 E9 R10 N11 B12-19 N20-24 R25-27 E28-29
28: E2 R3-7 E8-9 R10-11 N12-20 R21-25 E26-29
29: E3-9 R10-23 E24-28
30: E9 R10-21 E22-25
31: E10 R11-18 E19-22
32: E11-20
""",31)
run('P1109',s,31,31,art='\n'.join(ART),edge=.13)
