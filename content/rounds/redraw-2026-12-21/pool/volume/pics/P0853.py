"""P0853: a smiling quokka in three quarters with half a peach for a backpack, a green leaf on it."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=26,pitch=12)
belly=Mat('ZC',share=(.3,.7),line='E')
HD=dict(x=.25,y=3.75,z=.7,rx=0,ry=-14)
def pat(P):
    r=np.full(len(P),-1);Q=local(**HD)(P);head=P[:,1]>2.25
    r[(~head)&(((P[:,0]-.1)/1.05)**2+((P[:,1]-.75)/1.35)**2<1)&(P[:,2]>.2)]=0
    r[head&(Q[:,2]>.9)&(((Q[:,0])/1.15)**2+((Q[:,1]+.75)/.75)**2<1)]=0
    return r
fur=Mat('EAZ',share=(.12,.62,.26),line='E',pattern=pat,subs=(belly,))
limb=Mat('EAZ',share=(.18,.60,.22),line='E')
head=at(ell(2.15,1.75,1.75),**HD);muz=at(ell(1.35,.85,.95),-.05,3.0,2.1,ry=-14)
body=at(ell(1.75,2.0,1.6),0,.75,0)
s.add(melt(.45,head,muz,body,cap((-1.45,1.6,.6),(-1.0,.75,1.55),.42,.36)),fur)
ear=Mat('EAZ',share=(.2,.6,.2),line='E');inn=Mat('P',line='E')
for x in(-1.45,1.35):
    s.add(at(ell(.62,.62,.4),x+.05,5.3,.3+.12*x),ear);s.add(at(ell(.34,.36,.2),x+.05,5.26,.66+.12*x),inn)
nose=Mat('J',line='J');eye=Mat('J',line='J')
s.add(at(ell(.58,.42,.35),-.1,3.4,2.9),nose)
for x,z in((-1.45,1.95),(1.0,2.2)): s.add(at(ell(.40,.50,.3),x,4.05,z),eye)
s.add(melt(.2,cap((1.5,1.55,.7),(1.2,.75,1.6),.42,.38)),limb)
for x in(-.95,1.1): s.add(at(ell(.62,.42,1.35),x,-1.2,.95,ry=x*8),limb)
stone=Mat('EA',share=(.4,.6),line='E');flesh=Mat('OY',share=(.25,.75),line='R')
T=dict(x=-1.85,y=1.35,z=-1.0,ry=-52,rx=-6)
def pp(P):
    Q=local(**T)(P);r=np.full(len(P),-1);f=Q[:,2]>.47;q=np.hypot(Q[:,0],Q[:,1]);r[f&(q<1.72)]=0;r[f&(((Q[:,0])/.62)**2+((Q[:,1])/.82)**2<1)]=1;return r
skin=Mat('RPO',share=(.3,.5,.2),line='R',pattern=pp,subs=(flesh,stone))
s.add(at(cut(ell(2.1,2.05,2.0),at(box(5,5,2),0,0,2.5)),**T),skin)
s.add(tube([(-.6,-.6,-1.2),(-1.6,-1.2,-1.9),(-2.9,-1.35,-1.9),(-4.0,-1.0,-1.7)],.55,.32),limb)
strap=Mat('RP',share=(.4,.6),line='R')
leaf=Mat('MG',share=(.35,.65),line='M')
s.add(at(ell(1.1,.5,.25),-2.7,3.75,-.6,rz=30,rx=30),leaf)
# painted over the model in smooth masks (set12.py) and gone over by hand (set12_h0853.py)
ART="""
 0 .............EEEE...............EEE..
 1 ............EAAAAE..EEEEEEEEE..EAAAE.
 2 ...........EAAAPAAEEZZZZZZZZAEEAPPAAE
 3 ...........EAAPPEEZZZZZZZZZZZAAEEPPAE
 4 ...........EAAPEZZZZZZZZZZZZZZAAAEPAE
 5 ...........EAAEZZZZZZZZZZZZZZZAAAAEAE
 6 ....MMM.....EEZZZZZZZZZZZZZZZZAAAAEE.
 7 ..MMGGGMMM...EZZZJJJZZZZZZZZZAAAJJAE.
 8 .MGGGGGGGGM.EAZZJJCCJZZZZZZZAAAJCCJEE
 9 MGMMMGGGGGGMEAAAJJCCJZZZJJJJJAAJCCJEE
10 .MGGGGMMMGGGEAAAJJJJJAAJJCCJJJAJJJJEE
11 ..MGGGGGGMMMEAAAJCJJJAAAJJJJJAAJJJJEE
12 ...MGGGGGGGGEAAAAJJJCCCCCCJCCCCCJJAEE
13 ....MMMGGMMMEAAPPAACECCCCCECCCCCEAPEE
14 ....RPPMMPPPEAAPPAACCECCCCECCCCECZPEE
15 ...RPPPPYYYYYEAAAAACCCEEEEEEEEECCZEE.
16 ...RCPPYYYYYYEAAAAACCCCCERRRECCCCZEE.
17 ..RCPPYYYYYYYYEAAAACCCCCCEEECCCCZZE..
18 ..RCPYYYYRRRYYYEEEAAZCCCCCCCCCZZEE...
19 ..RCPYYYRAAARYYEEEEAAAZZZCCZZZZE.....
20 ..RPPYYYRZAARYYEEPPEEEEEEEEEEEPPEE...
21 ..RPPYYRZZAAEREAAPPREEEEEEEEEEPPRAE..
22 ..RPPYYRAZAAEREZAAPPRCCCCCCCCPPRAAAE.
23 ..RPPYYRAAAEEREZZAPPRCCCCCCCCPPRAAAE.
24 ..RPPYYYRAAERYEZZAPPRCCCCCCCZPPRAAAE.
25 ..RPPYYYRAEERYEZAAPPREECCCCEEPRAAAAE.
26 ...RPPYYYRRRYYEZAPPRAAAECCEAAAAAAAAE.
27 ....RPYYYYYYYYEAAAAAAAAAECEAAAAAAAAE.
28 ....RRRYYYYYYYEEAAAAAEAEECZEAEAEAAE..
29 .EEE.RRRRYYYYRREEEEEEEEECCZEEEEEEEE..
30 EAAAEEERRRRRRRREEEAAEECCCCCZZEEAEE...
31 EAZZZZZARRRRRREZZZZZZAAECCEZZZZZZZAE.
32 EZAAAAAAAAAAAEZZZZZZZZAAEEAZZZZZZZAAE
33 .EAAAAAAAAAAAEAZZZZZZAAAEEAAZZZZZAAAE
34 ..EEEAAAAAAAAEAAAAAAAAAAEEEAAAAAAAAAE
35 .....EEEEEEEEEEEAAAAAAEEE..EEAAAAAEE.
36 ................EEEEEE.......EEEEE...
"""
run('P0853',s,38,38,art=ART)
