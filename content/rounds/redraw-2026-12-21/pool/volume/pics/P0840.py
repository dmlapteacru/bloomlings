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
# --- the lid: the dome, the cut face with its rim, the dark hollow (by formula; the rest is drawn by hand)
U=lambda x,y,cx,cy,a:((x-cx)*np.cos(a)+(y-cy)*np.sin(a),-(x-cx)*np.sin(a)+(y-cy)*np.cos(a));al=math.radians(9)
p_,q_=U(X,Y,18.4,13.4,al);cutf=(p_/16.0)**2+(q_/5.2)**2<=1;dome=((p_/16.0)**2+(q_/12.2)**2<=1)&(q_<0)|cutf
hol=(p_/13.8)**2+((q_+.1)/3.5)**2<=1
# --- the leaf with its hanging waves, each lit on the crest and dark in the fold beside it, and the lower bun
LEAF="""
....MMMM.........................MMM..
...MGGGGMGGGGGGGGGGGGGGGGGGGMGGMMGGGM.
...MGLLGGGGGGGGGGGGGGGGGGGGGGGGMGLLGM.
.MMMLLGGMGGGGGGGGGGGGGGGGGGGGMGMLLGMM.
MGGLMGGMMGGGGGGGGGGGGGGGGGGGGMMGGGMGGM
MGLLLMMGGGGGGGGGGGGGGGGGGGGGGGGMMMGLGM
MGLLGGMGGGGGGGGGGGGGGGGGGGGGGGGMGGLLGM
MGGGGMMGLLGGGGGGGGGGGGGGGGGLLGMMGGGGGM
.MGGGMGLLLLGGGGGGGGGGGGGGGLLLGGMMGGMM.
.EMMMMMGLLLGGGMMGGGGGGGMMGLLLGGGMMMME.
.EAAAAMGGLLGGGMGLLLLGGGMGGLLGGGMAAAAE.
.EOOAAMGGGGGGGMGLLLLLGGMGGGGGGMMAAAAE.
..EOOOAMMGGGGMMGGGGGGGGMMGGGGMMAAAAAE.
..EOOOOAAMMMMAAMMGGGGMMAAMMMMAAOOAAAE.
...EYYOOOAAAAOOAAMMMMAAOOAAAAOOOAAAE..
...EOYYYOOOOOOOOOAAAAOOOOOOOOOOAAAAE..
....EOYYYYOOOOOOOOOOOOOOOOOOOOAAAAE...
.....EEOOOOOOOOOOOOOOOOOOOOAAAAAEE....
.......EEEAAAOOOOOOOOOOAAAAAAEEE......
..........EEEEEEEEEEEEEEEEEEE.........
"""
stamp(0,20,LEAF)
c.rim(dome,'E');c.put(dome,'O');up=dome&~cutf
c.put(up&~(((p_+2.2)/15.8)**2+((q_+.4)/12.0)**2<=1),'A');c.put(up&(((p_+6.6)/7.2)**2+((q_+7.8)/2.1)**2<=1),'Y')
c.put(cutf,'Z');c.put(cutf&(q_<0)&(p_<7),'C');c.put(hol,'E')
for x,y,k in((7,7,'CC'),(12,4,'CC'),(15,7,'CC'),(20,4,'CC'),(22,7,'CC'),(27,6,'CC'),(28,9,'CC')): stamp(x,y,k)
CROWN="""
.........EEE.........
........ECYYE........
.EEE....EYYOE....EEE.
ECYYE...EYOOE...ECYYE
EYYOE...EEYEE...EYYOE
EYOOEEEEEYYOEEEEEYOOE
.EYYEEEEEYYOEEEEEYOE.
.EYYYEEEYYYOOEEEYYOE.
.EYCYEEEYYYOOEEEYOOE.
.EYCYYEYYYYYOOEYYOOE.
.EYCYYYYYYYYYOOYYOOE.
.EYCYYYYYYYYYYOYOOOE.
.EAAYYYYYYYYYYYOOAAE.
.EYYAAAAAAAAAAAAAOOE.
.EYRRYYYYRRRYYYYRROE.
.EYRRYYYYRCRYYYYRROE.
.EYYYYYYYRRRYYYYOOOE.
..EEEYYYYYYYYYYOEEE..
.....EEEEEEEEEEE.....
"""
stamp(8,11,CROWN)
ROWS=c.rows()
if __name__=='__main__': run('P0840',s,38,40,art='\n'.join(ROWS),edge=.13)
