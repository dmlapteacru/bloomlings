"""P1109: a pair of rain boots, the toes to the lower left; blue rubber, yellow turned-down cuffs, red soles, a cream patch."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from set05_tools import tok
SOLE=[(-.62,-.75),(-.35,-1.0),(.35,-1.0),(.62,-.75),(.60,-.1),(.58,.4),(.80,1.0),(.88,1.55),(.70,2.1),(.28,2.36),(-.28,2.36),(-.70,2.1),(-.88,1.55),(-.80,1.0),(-.58,.4),(-.60,-.1)]
def boot(s,x,z,ry,patch=False):
    L=local(x,0,z,ry=ry);on=lambda f:(lambda P:f(L(P)))
    def pat(P):
        q=L(P);r=np.full(len(P),-1);r[(ln((q-np.array([.7,1.95,.10]))*np.array([.3,1,1]))<.36)]=0;return r
    blue=Mat('NBS',share=(.24,.62,.14),line='N',up=-.18,pattern=pat if patch else None,subs=(Mat('ZC',share=(.2,.8),line='A'),))
    red=Mat('ER',share=(.25,.75),line='E');yel=Mat('AOY',share=(.06,.28,.66),line='A',up=.12);dark=Mat('E',line='E')
    shaft=at(cone(.62,.72,1.0,.1),0,1.95,-.20);foot=at(ell(.86,.74,.98),0,.98,1.28);heel=at(ell(.70,.74,.80),0,.92,-.20)
    s.add(on(both(melt(.40,shaft,foot,heel),lambda P:.42-P[:,1])),blue)
    s.add(on(at(plate(SOLE,.24,.10),0,.24,0,rx=90)),red)
    s.add(on(cut(at(cone(1.02,.96,.40,.16),0,3.18,-.20),at(cyl(.70,1),0,3.98,-.20))),yel)
    s.add(on(at(cyl(.78,.1),0,2.95,-.20)),dark)
s=Scene(yaw=0,pitch=22)
boot(s,1.0,.85,-60,True);boot(s,-.55,-1.05,-50)
# the model's cells were the base; drawn over by hand, a token is a letter and its columns
ART=tok("""
0: A11-18
1: A9-10 C11-13 Y14-18 A19-20
2: A8 C9 Y10 A11-18 Y19-20 A21
3: A8 Y9 E10-19 Y20 A21
4: A8 Y9 E10-19 Y20 A21
5: A8 Y9-10 E11-18 Y19-20 A21 A22-29
6: A8 Y9-17 O18-19 A20-21 C22-24 Y25-29 A30-31
7: A8 Y9-16 O17-18 A19 C20 Y21 A22-29 Y30-31 A32
8: A8 Y9-15 O16-18 A19 Y20 E21-30 Y31 A32
9: A9 Y10-14 O15-18 A19 Y20 E21-30 Y31 A32
10: A10-18 A19 Y20-21 E22-29 Y30-31 A32
11: N10-18 A19 Y20-28 O29-31 A32
12: N10 S11-12 B13-15 N16-18 A19 Y20-27 O28-31 A32
13: N10 S11-12 B13-15 N16-18 A19 Y20-26 O27-31 A32
14: N10 S11 B12-16 N17-19 A20 Y21-25 O26-30 A31
15: N6-9 B10-17 N18-20 A21-30
16: N4-5 B6-17 N18-30
17: N3 B4 S5-8 B9-17 N18-20 B21-28 N29-30
18: N2 B3 S4-8 B9-17 N18-20 B21-22 C23-25 B26-28 N29
19: N1 B2 S3-7 B8-14 N15-19 B20-21 C22-26 B27-28 N29
20: N1 B2 S3-6 B7-12 N13-14 B15-21 C22-26 N27 B28 N29-30
21: N1 B2 S3-4 B5-10 N11-12 B13-14 S15-17 B18-21 C22-26 N27 B28-29 N30-31
22: N1 B2-9 N10-11 B12 S13-17 B18-22 C23-25 N26 B27-29 N30-31
23: N1 B2-8 N9-10 B11 S12-16 B17-23 N24-25 B26-28 N29-31
24: E0 N1-2 B3-6 N7-10 B11 S12-15 B16-28 N29-31
25: E0 P1-2 N3-8 E9 N10 B11 S12-13 B14-27 N28-31
26: E0 P1-3 R4-8 E9 N10 B11-26 N27-30 E31
27: E0 R1-8 E9 P10 N11 B12-22 N23-28 R29-30 E31
28: E1 R2-7 E8-9 P10-11 N12 B13-18 N19-23 R24-30 E31
29: E2-9 P10-12 N13-19 R20-29 E30
30: E9 R10 P11-14 R15-27 E28-29
31: E9 R10-23 E24-27
32: E10 R11-20 E21-23
33: E11-20
""",33)
if __name__=='__main__': run('P1109',s,31,33,art='\n'.join(ART),edge=.13)
