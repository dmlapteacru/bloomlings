"""P1136: a compact toy snowmobile: blue body, big cream windscreen, golden seat, dark track, two red skis curling up in front."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
import numpy as np
s=Scene(yaw=33,pitch=19)
blue=Mat('NBS',share=(.30,.56,.14),line='N',gloss=.05)
red=Mat('RP',share=(.74,.26),line='D')
gold=Mat('OY',share=(.36,.64),line='D')
track=Mat('D',line='D')
hub=Mat('X',line='D',small=True);glass=Mat('ZC',share=(.22,.78),line='N');dark=Mat('D',line='D')
lamp=Mat('YC',line='N')
flat=lambda f,k:(lambda P:f(P*np.array([1,1,k])))
# body: a low hull and a high round hood
hull=at(box(2.0,.55,1.1,.45),.35,.30,0)
hood=at(ell(1.75,1.28,1.40),-1.05,.80,0,rz=8)
s.add(melt(.5,hull,hood,at(box(.7,.35,.9,.3),1.6,.65,0)),blue)
s.add(melt(.35,at(box(1.15,.46,.78,.40),1.25,1.42,0,rz=4),at(ell(.55,.72,.76),2.1,1.80,0)),gold)
def screen(P):
    q=local(x=-.55,y=1.65,z=0,rz=-22)(P);r=np.hypot(q[:,0]-1.7,q[:,2]);d=np.abs(r-1.75)-.15
    top=np.sqrt((q[:,2]/1.32)**2+((q[:,1]-.2)/1.45)**2)-1
    return np.maximum(np.maximum(d,top*.95),np.maximum(-q[:,1]-.3,q[:,0]-1.1))
s.add(screen,glass)
s.add(cap((.15,2.05,-1.2),(.15,2.05,1.2),.2),dark)
s.add(at(ell(.2,.40,.44),-2.68,.85,.0),lamp)
s.add(at(box(1.60,.62,.72,.56),1.30,-.70,0),track)
for x in(.25,1.25,2.25): s.add(at(cyl(.33,.06,.03,axis='z'),x,-.70,.72),hub)
for z in(-1.25,1.25):
    s.add(flat(tube([(.35,-1.3,z*.36),(-1.0,-1.33,z*.36),(-2.2,-1.30,z*.36),(-3.0,-.95,z*.36),(-3.3,-.15,z*.36)],.20,.17),.36),red)
    s.add(cap((-1.15,.1,z*.75),(-1.35,-1.1,z),.24),dark)
ART="""
.......................NNNN...............
......................NCCXXN..............
.....................NCCCCXXN.....DDDDD...
....................NCCCSSXXN....DYYYYOD..
...................NCCCCSSXXN...DYYYYYOOD.
...................NCCCSSCCXXN..DYYYYYOOD.
..................NCCCCSSCCXXN.DYYYYYYOOD.
..................NCCCSSCCCXXN.DYYYYYYOOD.
.................NCCCCSSCSCXXNDDDYYYYYOOD.
...............NNNNNCSSCCSCXDDDDDYYYYYOOD.
.............NBBSSNCCSSCSCCXDDDYYYYYYYOOD.
............NBSSSSNCCCCCSCCXXNDYYYYYYYOOD.
...........NBSSSSSSNCCCSCCCXXNDOOOOOOOOOD.
..........NBSSSSSSSBNCCSCCXXNNBDDDDDDDDDDN
.........NBBSSSSSSBBBNCCCCXXNBBBBBBBCCNNNN
.........NNNNBSSSBBBBBNNNNNNBBBBBCCCCNNNNN
........NNCCCNBBBBBBBBBBBBBBBBCCCCCBNNNNNN
........NCCCCYNBBBBBBBBBBBBBCCCCCBBNNNNNNN
........NCCCCYNBBBBBBBBBBCCCCCBBBNNNNNNNN.
........NCCCYYNBBBBBBBCCCCCCBBNNNNNNNNNND.
..DD....NNYYYNBBBBBCCCCCCBBBBNNNNNNNNNXXXD
.DPPD....NNNNBBBCCCCBBBBNNNNNNNNNNNNDXXXXD
DPPRD....NNBBBBBBBBBBNNNNNNNNNNNNDDDDXXDXD
DPRRD.....NNNBBBBNNNNNNNNNNNNNDDXXXDDXXXXD
DPRRRD....DDDNNNNNNNNNNNNNNNDDDXXXXXDDXXX.
.DPRRD...DPPPDDDDDDDXXDDDDXXXDDXXDXXDDDDD.
.DPRRRD..DPRRDDDDDDDXXDDDXXXXXDXXXXXDDD...
..DRRRRDDDPRRDDPPPPPXXDDDXXDXXDDXXXDD.....
..DRRRPPPDPRRDPRRRRDXXDDDXXXXXDDDD........
...DDRRRRDPRRRDDRRRDXXDDDDXXXDDDDD........
.....DRRRRDRRRRDDDDDXXDDDDDDDPPPPPD.......
......DDDDDRRRRRDDDDXXDDDDPPPPRRRRRD......
...........DRRRRRDDDDDDPPPPRRRRRRRD.......
............DRRRRRPPDDDRRRRRRRRDDD........
.............DRRRRRRRRRRRRRDDDD...........
..............DDRRRRRRRDDDD...............
................DDDDDDD...................
"""
if __name__=='__main__': run('P1136',s,40,38,art=ART)
