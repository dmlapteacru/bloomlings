"""P0904: the turnip king: a plump cream turnip in a big golden crown and a pink mantle, leaves for hair, short legs."""
import os,sys;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
body=Mat('AZC',share=(.05,.27,.68),line='E');leaf=Mat('MGL',share=(.3,.5,.2),line='M');gold=Mat('AOYC',share=(.10,.24,.56,.10),line='E',gloss=.15)
cape=Mat('RPK',share=(.25,.55,.20),line='R');fur=Mat('ZC',share=(.3,.7),line='E');eye=Mat('J',line='J');gem=Mat('R',line='E',small=True);pk=Mat('P',line='P',small=True)
s=Scene(yaw=-17,pitch=12)
s.add(melt(.5,at(ell(2.35,2.0,2.05),0,.5,0),at(ell(1.75,1.5,1.55),0,-.9,0),at(cone(.5,.12,.5,.05),0,-2.35,0,rx=180)),body)
for sx in(-1,1):
    s.add(at(ell(.36,.5,.22),sx*.95,.72,1.80,ry=sx*20),eye)
    s.add(at(ell(.36,.24,.16),sx*1.5,.12,1.55,ry=sx*36),pk)
    s.add(melt(.2,cap((sx*.8,-1.9,.3),(sx*.9,-2.5,.4),.5,.48),at(ell(.62,.38,.8),sx*.95,-2.75,.7)),body)
# leaves round the crown
def lf(L,w):
    return lambda P: ell(w,L,.24)(P-np.array([0,L*.9,0])-np.stack([0*P[:,0],0*P[:,0],-.12*P[:,1]**2*.4],-1))*.8
for rz,rx,L,w,x,y,z in((0,-6,1.35,.78,0,2.9,-.2),(38,0,1.35,.72,-.3,2.9,.0),(-38,0,1.35,.72,.3,2.9,.0),(84,6,1.35,.72,-1.1,2.1,-.6),(-84,6,1.35,.72,1.1,2.1,-.6)):
    s.add(at(lf(L,w),x,y,z,rx=rx,rz=rz),leaf)
CY=2.05
def crown(P):
    q=P-np.array([0,CY,.15]);a=np.arctan2(q[:,0],q[:,2]);r=ln(q[:,[0,2]]);R=1.35+.22*q[:,1];tri=np.abs(((a/(2*np.pi)*6)%1)-.5)*2;h=.6+.85*tri
    d=np.maximum(np.abs(r-R)-.15,np.maximum(-q[:,1],(q[:,1]-h)*.6));return d*.7
s.add(crown,gold);s.add(at(torus(1.38,.2,'y'),0,CY+.12,.15),gold)
for k in range(6):
    a=k*math.pi/3;s.add(at(ball(.25),1.68*math.sin(a),CY+1.55,.15+1.68*math.cos(a)),gold)
s.add(at(ell(.26,.3,.14),0,CY+.55,1.62),gem)
# the mantle: a wide bell behind, its fur collar over the shoulders
def bell(P):
    q=P-np.array([0,-1.3,-.35]);r=np.hypot(q[:,0],q[:,2]*1.1);R=2.35-.42*q[:,1]+.14*np.sin(np.arctan2(q[:,0],-q[:,2])*9)*np.clip(-q[:,1]+.4,0,1);a=np.abs(np.arctan2(q[:,0],q[:,2]))
    d=np.maximum(np.abs(r-R)-.16,np.abs(q[:,1])-1.35);return np.maximum(d,(math.radians(48)-a)*r)*.6
s.add(bell,cape)
s.add(cut(at(torus(2.12,.42,'y'),0,-.45,-.1),lambda P:.0-P[:,2]*0-1.0) if 0 else at(torus(2.05,.40,'y'),0,-.62,0,rx=10),fur)
s.add(at(ell(.42,.42,.3),0,-1.0,2.35),gold)
for sx in(-1,1): s.add(at(ell(.52,.46,.5),sx*1.55,-1.45,1.75),body)
s.add(tube([(-.42,.02,2.02),(-.2,-.12,2.04),(0,-.16,2.05),(.2,-.12,2.04),(.42,.02,2.02)],.07),Mat('E',line='E',small=True))
ART=None
if __name__=='__main__': run('P0904',s,38,40,art=ART)
