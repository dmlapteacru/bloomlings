"""P0840: a burger that opens like a treasure chest, a golden crown on the lettuce in it."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
from set05_tools import over
OPEN=(0,1.12,-1.95);T=dict(x=OPEN[0],y=OPEN[1],z=OPEN[2],rx=-37,rz=0)
SEED=[(0,1.42,.9),(-.8,1.3,.7),(.8,1.3,.7),(-1.4,1.0,1.1),(1.4,1.0,1.1),(-.4,1.1,1.5),(.45,1.1,1.5),(-1.0,.8,1.7),(1.0,.8,1.7),(0,.7,2.1),(-1.7,.55,.9),(1.7,.55,.9),(0,1.5,0),(-1,1.35,-.1),(1,1.35,-.1)]
back=local(**T)
def seeds(P):
    q=back(P)-np.array([0,0,2.05]);r=np.full(len(P),-1)
    for v in SEED:
        v=np.array(v);u=v/ln(v);w=q/ln(q)[:,None];r[(ln((w-u))<.085)&(q[:,1]>.1)]=0
    return r
bun=Mat('EAOY',share=(.10,.28,.50,.12),line='E');lid=Mat('EAOY',share=(.08,.24,.54,.14),line='E',pattern=seeds,subs=(Mat('C',small=True),))
crumb=Mat('AZC',share=(.3,.5,.2),line='E');hollow=Mat('EA',share=(.6,.4),line='E');leaf=Mat('MGL',share=(.28,.52,.20),line='M');gold=Mat('OYW',share=(.28,.64,.08),line='E');gem=Mat('R',line='E',small=True)
s=Scene(yaw=-12,pitch=15)
s.add(turned([(1.5,-1.0),(2.05,-.75),(2.25,-.25),(2.2,.15),(2.05,.3)],.12),bun)
def ruffle(P):
    a=np.arctan2(P[:,2],P[:,0]);r=ln(P[:,[0,2]]);R=2.32+.16*np.sin(a*11);h=.55+.16*np.sin(a*11+1.2)*np.clip(r/2,0,1)+.18*np.clip(1-r/2,0,1)
    return np.maximum(r-R,np.abs(P[:,1]-h)-.20)*.6
s.add(ruffle,leaf)
dome=both(at(ell(2.3,1.65,2.3),0,0,2.05),lambda P:-P[:,1])
s.add(at(cut(dome,at(ell(1.85,.8,1.85),0,0,2.05)),**T),lid)
s.add(at(cut(at(cyl(2.22,.07,.05),0,-.02,2.05),at(cyl(1.75,1),0,0,2.05)),**T),crumb)
s.add(at(both(at(ell(1.95,.95,1.95),0,.05,2.05),lambda P:.05-P[:,1]),**T),hollow)
CY=.92;CZ=.75
def crown(P):
    q=P-np.array([0,CY,CZ]);a=np.arctan2(q[:,0],q[:,2]);r=ln(q[:,[0,2]]);R=1.0+.16*q[:,1];tri=np.abs(((a/(2*np.pi)*6)%1)-.5)*2;h=.55+.62*tri
    d=np.maximum(np.abs(r-R)-.10,np.maximum(-q[:,1],(q[:,1]-h)*.6));return d*.7
s.add(crown,gold);s.add(at(torus(1.02,.15,'y'),0,CY+.08,CZ),gold)
for k in range(6):
    a=k*math.pi/3;s.add(at(ball(.17),1.2*math.sin(a),CY+1.24,CZ+1.2*math.cos(a)),gold)
for k in(-1,0,1): a=k*math.pi/3+0;s.add(at(ell(.17,.2,.1),1.06*math.sin(a),CY+.45,CZ+1.1*math.cos(a),ry=k*60),gem)
# the model's outlines (hi) carried into cells and painted by hand
c=C(44,44);g=c.g;X,Y=c.X,c.Y
def stamp(x,y,rows):
    for j,r in enumerate(rows.split()):
        for i,q in enumerate(r):
            if q!='.': g[y+j,x+i]=q
# --- the lower bun
bun_=c.poly([(5,29),(4.6,33),(6.4,36.4),(12,38.6),(21,39.3),(30,38.6),(35.6,36.4),(37.4,33),(37,29)],6)|((Y>28)&(Y<33)&(X>5)&(X<37))
c.rim(bun_,'E');c.put(bun_,'O')
c.put(bun_&~c.ell(17.6,26.6,17.6,11.6),'A');c.put(bun_&c.ell(10,34,3.6,1.3,14),'Y')
# --- the lettuce: a leaf with a frill of eight lobes, each with its lit crest and a fold beside it
LOBES=[(4.6,26.2),(8.4,28.8),(13,30.5),(18.4,31.2),(24,31.2),(29.2,30.5),(33.8,28.8),(37.4,26.2)]
leaf_=c.ell(21,25.6,17.6,4.2)
for x,y in LOBES: leaf_=leaf_|c.ell(x,y,3.0,2.7)
c.put(c.shift(leaf_,0,1)&bun_,'E');c.rim(leaf_,'M');c.put(leaf_,'G')
for i,(x,y) in enumerate(LOBES):
    e=c.ell(x,y,3.0,2.7);c.put(e&~c.ell(x-.9,y-.7,2.9,2.6),'M')
    if i<6: c.put(c.ell(x-.6,y-.2,1.6,1.0),'L')
c.put(leaf_&c.ell(21,28.2,11.2,1.9),'M')
# --- the lid: the dome, the cut face with its rim, the dark hollow
U=lambda x,y,cx,cy,a:((x-cx)*np.cos(a)+(y-cy)*np.sin(a),-(x-cx)*np.sin(a)+(y-cy)*np.cos(a));al=math.radians(9)
p_,q_=U(X,Y,21.4,14.4,al);cutf=(p_/16.8)**2+(q_/5.6)**2<=1;dome=((p_/16.8)**2+(q_/13.2)**2<=1)&(q_<0)|cutf
hol=(p_/14.4)**2+((q_+.1)/3.9)**2<=1
c.rim(dome,'E');c.put(dome,'O');up=dome&~cutf
c.put(up&~(((p_+2.4)/16.4)**2+((q_+.6)/13.0)**2<=1),'A');c.put(up&(((p_+6.5)/7.4)**2+((q_+8.6)/2.4)**2<=1),'Y')
c.put(cutf,'Z');c.put(cutf&(q_<0)&(p_<6),'C');c.put(hol,'E');c.put(hol&(q_>1.2),'A')
for x,y,k in((8,7,'C C'),(13,3,'CC'),(15,7,'CC'),(20,4,'CC'),(24,7,'CC'),(27,3,'CC'),(31,6,'C. .C'),(34,10,'C C'),(29,10,'CC')): stamp(x,y,k)
# --- the crown
CX=21;arc=lambda y0:y0-.016*(X-CX)**2
def spike(x,y,x0,x1,y1): return c.poly([(x-.9,y),(x+.9,y),(x1,y1),(x0,y1)])
back_=spike(16.5,18,13.8,19.2,24)|spike(25.5,18,22.8,28.2,24);c.put(back_,'A')        # the far points, in the shade
fr=spike(11.5,16,12.2,17.4,24.4)|spike(21,15,16.6,25.4,24.4)|spike(30.5,16,24.6,29.8,24.4)|((Y>23)&(Y<arc(28.6))&(X>12)&(X<30))
balls=c.ell(11.5,14.5,1.9,1.9)|c.ell(21,13.5,2.2,2.2)|c.ell(30.5,14.5,1.9,1.9)
c.rim(fr|balls,'E');c.put(fr|balls,'Y');c.put(fr&(X>27),'O');c.put(fr&(X>22.6)&(Y<arc(24.2)),'O',fr&(X<25.4));c.put(fr&(X>29.4),'O')
band=fr&(Y>arc(25.2));c.put(fr&(Y>arc(24.2))&~band,'A')
for x,y in((10,13),(20,12),(29,13)): g[y,x]='C';
stamp(20,25,"RCR RRR .R.");stamp(14,25,"RR RR");stamp(26,25,"RR RR")
# --- the hand: the dome's light and seeds, the lettuce's folds, the balls
HAND="""
2: Y12-15 C21-22 O26
3: O10-27 Y10-17 C12-13
4: O8-28 Y8-18 C28
5: E6 O7-28 Y7-15 C17-18 C29
6: O6-29 Y6-11 C7-8 C24-25 A31
7: O5-32
8: O5-8 C9-18
9: C32
10: C33 O31-32
11: O31-34
13: Y10-11 O21 Y29-30
14: O11 O21 O30
15: O10-11 O29-30
16: A13-16
17: E31 A13-15
22: M5-7 G8-9 G30-31 M32-34
23: .0-1 M2-4 G5-9 G30-34 M35-37 .38-39
24: .0 M1 G2-3 L4-6 G7-9 G30-36 M37-38 .39
25: M0 G1 L2-5 G6 M7 G8-9 G30-31 M32 G33-37 M38 .39
26: M0 G1 L2-4 G5 M6 G7-9 G30-32 M33 G34-37 M38 .39
27: M0 G1-4 M5 G6-10 M29 G30-33 M34 G35-37 M38 .39
28: .0 M1 G2-3 M4-5 L6-8 G9 M10-11 M28 G29-31 M32 G33-35 M36-37 .38-39
29: E1 M2-4 G5 L6-7 G8 M9-17 M22-28 G29-31 M32 G33 M34-35 A36-37 E38
30: E1 O2-3 M4 G5-8 M9 L10-13 G14 M15 L16-18 G19 M20 L21-23 G24 M25 G26-28 M29 G30-31 M32-34 A35-37 E38
31: E1 O2-4 M5-6 G7-8 M9 L10-11 G12-13 M14 L15-16 G17-19 M20 L21-22 G23-24 M25 G26-28 M29-31 A32-37 E38
32: E2 O3-6 M7-9 G10-13 M14 G15-19 M20 G21-25 M26 G27-28 M29 O30 A31-36 E37
33: E3 O4-5 Y6-9 M10-13 G14-19 M20 G21-25 M26-28 O29-30 A31-35 E36
34: E3 O4-6 Y7-10 O11-13 M14-19 O20 M21-25 O26-28 A29-35 E36
35: E4-5 E34-35
"""
ROWS=over(c.rows(),HAND);del ROWS[36]
if __name__=='__main__': run('P0840',s,38,40,art='\n'.join(ROWS),edge=.13)
