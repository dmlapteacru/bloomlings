"""P0372: three wind-up party poppers on parade: bright cones with faces, streamers out of the mouth, a golden key at the back, one fat spring and a boot each."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from vox import *
gold=Mat('AOY',share=(.2,.3,.5),line='E');steel=Mat('NW',share=(.35,.65),line='N');boot=Mat('ERP',share=(.2,.6,.2),line='E');dark=Mat('E',line='E');eye=Mat('J',line='J')
red=Mat('ERP',share=(.15,.60,.25),line='E');blue=Mat('NB',share=(.35,.65),line='N');green=Mat('MG',share=(.35,.65),line='M');white=Mat('W',line='E');Gd=Mat('OY',share=(.3,.7),line='E')
s=Scene(yaw=0,pitch=14)
def popper(x,y,z,k,mat,tilt,rib):
    T=lambda f,X=0,Yy=0,Z=0,**q:at(at(f,X,Yy,Z,**q),x,y+1.6*k,z,rz=tilt,s=k)      # the cone leans about its tip
    B=lambda f,X=0,Yy=0,Z=0,**q:at(at(f,X,Yy,Z,**q),x,y,z,s=k)
    def pat(P):
        q=local(x,y+1.6*k,z,rz=tilt,s=k)(P);return np.where((q[:,1]>.45)&(q[:,1]<.85),0,-1)
    m=Mat(mat.ramp,share=mat.share,line=mat.line,pattern=pat,subs=(white,))
    s.add(T(cone(.40,1.32,1.2,.08),0,1.3),m)
    s.add(T(torus(1.30,.21,'y'),0,2.5),gold);s.add(T(cyl(1.2,.05),0,2.45),dark)
    for sx in(-1,1): s.add(T(ell(.22,.32,.16),sx*.42-.1,1.75,1.02,rx=-20),eye)
    s.add(T(ell(.52,.24,.52),0,.05),gold)
    for i in range(3): s.add(B(torus(.36,.17,'y'),0,.66+.36*i,0),steel)
    s.add(B(melt(.2,ell(.46,.42,.5),at(ell(.80,.32,.5),-.35,-.08,0)),0,.30,0),boot)
    s.add(T(cap((.6,.95,0),(1.35,.55,0),.14),0,0),gold)
    for d in(-1,1): s.add(T(at(torus(.30,.17,'z'),0,d*.42,0),1.60,.45,0,rz=-28),gold)
    for c,pts in rib: s.add(T(tube(pts,.24,.2)),c)
def rib(a,b,c): return [(a,[(-.4,2.4,.3),(-.8,3.3,.4),(-1.5,3.6,.4),(-1.9,3.1,.4)]),(b,[(.1,2.4,0),(.0,3.5,0),(-.4,4.2,0),(-1.0,4.2,0)]),(c,[(.6,2.4,.2),(.9,3.2,.2),(1.5,3.5,.2),(1.8,3.0,.2)])]
popper(-2.3,-.7,1.8,1.36,red,14,rib(Gd,blue,green));popper(1.0,.45,0,1.16,blue,12,rib(red,Gd,green));popper(3.55,1.6,-1.8,.98,green,10,rib(blue,red,Gd))
ART=None
if __name__=='__main__': run('P0372',s,40,38,art=ART)
