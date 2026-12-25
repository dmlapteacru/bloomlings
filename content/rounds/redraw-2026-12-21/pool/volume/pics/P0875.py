"""P0875: a tennis ball cracked open like an egg, a volcano bursting out of its top, its lava running down over the ball.
The solid model (hi) gave the view; the cells are painted from its construction: the ball's light and its seam worked out on the sphere."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
from paint import C
# ---------------------------------------------------------------- the model
s=Scene(yaw=-20,pitch=22)
R=4.0;K=.82;Y0=-1.6
L=local(y=Y0,s=K);put=lambda f,m:s.add(at(f,y=Y0,s=K),m);on=lambda g:(lambda P:g(L(P)))
# the seam of a tennis ball: x = a cos t + b cos 3t, y = a sin t - b sin 3t, z = c sin 2t on the unit ball
t=np.linspace(0,2*np.pi,720,endpoint=False);a=.72;b=.28;c=2*math.sqrt(a*b)
SE0=np.stack([a*np.cos(t)+b*np.cos(3*t),a*np.sin(t)-b*np.sin(3*t),c*np.sin(2*t)],-1)
SE=SE0@rot(rz=-76).T@rot(rx=23,ry=-7).T                                            # in the view's axes
SEW=SE@s.cam()
def seam(P):
    U=P/np.maximum(ln(P),1e-6)[:,None];d=np.min([ln(U-q) for q in SEW[::3]],0);r=np.full(len(P),-1);r[(d<.115)&(ln(P)>R-.2)]=0;r[ln(P)<R-.22]=1;return r
def tri(u): return np.abs((u%1)*2-1)
def crack(P):
    th=np.arctan2(P[:,0],P[:,2])/(2*np.pi)+.03;return (1.05+1.0*tri(th*9)-P[:,1])*.6
ball=lambda P:np.maximum(np.maximum(ln(P)-R,(R-.6)-ln(P)),-crack(P))
seamM=Mat('ZW',share=(.25,.75),line='Z');ins=Mat('M',line='M')
put(ball,Mat('MGL',share=(.10,.26,.64),line='M',pattern=on(seam),subs=(seamM,ins)))
def lava(P):
    th=np.degrees(np.arctan2(P[:,0],P[:,2]))-20;y=P[:,1];r=np.full(len(P),-1);q=ln(P[:,[0,2]]);x=q*np.radians(th)
    for x0,yb,w in((-1.35,2.7,.44),(.05,1.6,.55),(1.55,2.9,.44)): r[np.hypot(x-x0,np.minimum(y-yb,0))<w*(1+.12*np.sin(y*3+x0))]=0
    r[(y>4.35)]=0
    return r
lav=Mat('ROY',share=(.3,.45,.25),line='R')
put(at(cut(cone(3.1,1.2,2.1,.15),at(ell(.85,.7,.85),0,2.2,0)),0,2.6,0),Mat('EAZ',share=(.32,.50,.18),line='E',pattern=on(lava),subs=(lav,)))
put(join(cap((0,4.3,0),(0,5.5,0),.85,.7),tube([(0,5.0,0),(-.6,6.2,0),(-1.7,6.5,0),(-2.5,5.6,.1)],.55,.46),tube([(0,5.0,0),(.6,6.2,0),(1.7,6.5,0),(2.5,5.6,.1)],.55,.46),tube([(0,5.2,0),(-.1,6.5,0),(.1,7.2,0)],.6,.5)),lav)
# ---------------------------------------------------------------- the cells
W,H_=42,42;g=C(W,H_);CX,CY,RR=21.,22.4,18.7
X,Y=g.X,g.Y
u=(X-CX)/RR;v=-(Y-CY)/RR;n=np.sqrt(np.clip(1-u*u-v*v,0,1));N=np.stack([u,v,n],-1);LI=np.array([-.50,.62,.60]);LI/=ln(LI);lam=N@LI
ballm=g.ell(CX,CY,RR,RR)
FR=[(-1,22),(4.0,16.0),(8.0,22.4),(12.3,18.6),(16.5,25.6),(20.8,20.2),(25.2,25.6),(29.7,18.6),(34.0,22.4),(38.4,15.6),(45,15.6)]          # the crack in front
front=ballm&g.poly(FR+[(45,50),(-3,50),(-3,22)])
BK=[(1.0,20),(6.4,10.6),(10.6,17),(11,24),(31,24),(31.4,17),(35.8,10.6),(41,20),(38,24),(4,24)]                              # two teeth of the far side
back=g.poly(BK)&ballm&~front
g.put(back,'M')
g.put(front,'G');g.put(front&(lam>.18),'L');g.put(front&(lam<-.17),'M')
d=np.min([np.linalg.norm(N-q,axis=-1) for q in SE],0)
sm=front&(d<.088);sd=C.shift(sm,1,1)&front&~sm;g.put(sd&(lam>.18),'G')
g.put(sm,'W');g.put(sm&(lam<-.03),"Z")
# the volcano
cone_=g.poly([(15.8,10.2),(26.2,10.2),(28.4,14),(32.0,20),(35.4,28),(6.6,28),(10.0,20),(13.6,14)])&~front
g.put(cone_,'A')
g.put(cone_&g.poly([(15,9),(17,9),(15.9,14),(13.2,19.5),(11.2,28),(4,28)]),'Z')
g.put(cone_&g.poly([(24.4,10),(26.0,14),(28.4,20),(29.6,28),(38,28),(30,10)]),'E')
st=[g.line([(17.8,10.4),(16.6,14.5),(15.9,18.0)],2.8),g.line([(21.2,10.4),(21.0,16),(21.0,18.6)],3.2),g.line([(24.6,10.4),(26.0,15.6)],2.6)]
lv=np.logical_or.reduce(st)&cone_
g.put(lv,'O')
for m in st: m=m&cone_;g.put(m&~C.shift(m,-1,0),'R');g.put(m&~C.shift(m,1,0)&C.shift(m,0,2),'Y')
# the crater and the fountain: a crown of three thick jets, and two drops
g.put(g.ell(21,10.4,6.2,2.0),'E');g.put(g.ell(21,10.4,5.0,1.2),'R')
jets=[g.line([(21,10.6),(21,3.4)],3.4)|g.ell(21,3.2,2.3,2.4),g.line([(19.4,10.6),(17.8,7.4),(15.4,5.0)],3.0)|g.ell(15.1,4.9,2.1,2.1),g.line([(22.6,10.6),(24.2,7.4),(26.6,5.0)],3.0)|g.ell(26.9,4.9,2.1,2.1)]
ft=np.logical_or.reduce(jets);dr=g.ell(9.5,8.0,1.7,1.7)|g.ell(32.5,8.0,1.7,1.7)
g.rim(ft&(Y<11),'R');g.rim(dr,'R');g.put(ft|dr,'O')
for m in jets+[dr]: g.put(m&~C.shift(m,1,1)&(Y<9),'Y')
g.put(g.ell(20.8,8.8,1.5,2.),'Y')
g.put(back&C.shift(~ballm|(g.g=='.'),1,1)&back,'G')
g.put(g.grow(front)&~front&(cone_|back),'E')
g.put(g.grow(cone_)&back,'E')
al=(front|back|cone_)
o=g.grow(al)&(g.g=='.');g.put(o,'E')
# ---------------------------------------------------------------- the cells above gone over by hand
ART="""
 0 ..................RRRR..................
 1 .................RYYYYR.................
 2 .............RRR.RYOOOR.RRR.............
 3 ............RYYYRRYOOORRYYYR............
 4 ........R..RYYOORRYOOORRYYOOR..R........
 5 .......RYR.RYOOOORYOOORYYOOOR.RYR.......
 6 ......RYYOR.ROOOOOYOOOYYOOOR.RYYOR......
 7 ......RYOOR..RROOOYYYYYOORR..RYOOR......
 8 .......RRR.....ROOYYYYOOR.....RRR.......
 9 ...............ROOYYYYOOR...............
10 .....E.......EERROOYYOORREE.......E.....
11 ....ELE......EZEEOOOOOOEEEE......ELE....
12 ...ELLME....EZZYORAYORAYOREE....ELGGE...
13 ...ELLME....EZOORAOOORAYOREE....ELGME...
14 ..ELLLMMM..EZZOORAOOORAYOREEE..ELGGGME..
15 ..ELLLMMMM.EZZYORAYOORAAOREEE.ELGGGGME..
16 .ELLLMMMMEEZZZYORAYOORAAAAEEEEELGGGGMZE.
17 .ELLLMMMMEZZZAOORAYOORAAAAAEEELGGGGMZZE.
18 .ELLLLMMMEEEZAARAAYOORAAAAAEEEEMGGGMZZE.
19 .ELLLLMMEELLEAAAAAAORAAAAAAELLEEMMMWZZE.
20 ELLLLLLEELLWEAAAAAAEEAAAAAELLLLEEEWWZZME
21 ELLLLLLLLLLWWEAAAAELLEAAAAELLLLLLWWWZMME
22 ELLLLLLLLLLWWWEAAELLLLEAAELLLLLGWWWZGMME
23 ELLLLLLLLLWWWGEAELLLLLEAAELLLLLWWWZGMMME
24 ELLLLLLLLWWWWGLELLLLLLLEELLLLLWWWWGGMMME
25 .ELLLLLLLWWWGGLLLLLLLLLLLLLLLWWWWGGMMME.
26 .ELLLLLLWWWWGLLLLLLLLLLLLLLLWWWWGGGMMME.
27 .ELLLLLWWWWGGLLLLLLLLLLLLLLWWWWGGGMMMME.
28 .EWWWWWWWWGGLLLLLLLLLLLLLLLWWWGGGMMMMME.
29 ..EWWWWWWGGLLLLLLLLLLLLLLLWWWGGGMMMMME..
30 ..EWWWWWGGLLLLLLLLLLLLLLGWWWWGGMMMMMME..
31 ...EGGGGGLLLLLLLLLLLLLGGWWWZGGMMMMMME...
32 ...EGLLLLLLLLLLLLLLLGGGGWWWZGMMMMMMME...
33 ....EGLLLLLLLLLLLGGGGGGWWWZGMMMMMMME....
34 .....EGGGLLLLLGGGGGGGGGWWZZGMMMMMME.....
35 ......EGGGGGGGGGGGGGGGWWZZMMMMMMME......
36 .......EGGGGGGGGGGGGGGWZZZMMMMMME.......
37 ........EGGGGGGGGGGGGGZZZMMMMMME........
38 .........EMMGGGGGGMMMZZZZMMMMME.........
39 ..........EEMMMMMMMMMZZZZMMMEE..........
40 ............EEEMMMMMMZZZMEEE............
41 ...............EEEEEEEEEE...............
"""
if __name__=='__main__': run('P0875',s,40,42,art=ART)
