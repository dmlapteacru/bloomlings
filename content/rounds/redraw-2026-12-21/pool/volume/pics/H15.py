"""H15: the Grey Wolf dressed as grandmother: a grey wolf's head in a frilly nightcap with a pink ribbon, golden glasses on the long muzzle, a sly toothy smile, a blue blanket held to the chin with two paws."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-30,pitch=8)
fur=Mat('DX',share=(.3,.7),line='D');lt=Mat('XW',share=(.3,.7),line='D');cap_=Mat('KW',share=(.35,.65),line='D');rib=Mat('P',line='D');no=Mat('J',line='J');gl=Mat('Y',line='D');bl=Mat('NB',share=(.35,.65),line='N');sheet=Mat('KW',share=(.3,.7),line='D')
s.add(melt(.5,at(ell(2.5,2.2,2.1),0,.9,0),at(ell(1.0,.9,.8),-1.7,-.1,.8),at(ell(1.0,.9,.8),1.7,-.1,.8)),fur)
s.add(melt(.4,cap((0,.1,1.4),(0,-.35,3.9),1.25,.95)),fur)
s.add(cap((0,-.75,1.2),(0,-1.05,3.7),1.0,.75),lt)
s.add(at(ell(.62,.48,.5),0,.35,4.7),no)
for x in(-1.0,1.0):
    s.add(at(ell(.75,.8,.4),x,1.35,1.75),lt);s.add(at(ball(.38),x-.1,1.3,2.15),no);s.add(at(torus(.86,.13),x,1.35,2.2),gl)
for x in(-1.7,1.7): s.add(at(cone(.85,.12,.95,.1),x*.95,4.3,-.3,rz=-x*12),fur)
s.add(at(ell(3.0,1.9,2.6),0,3.2,-.5),cap_)
s.add(at(torus(2.65,.28,'y'),0,2.45,-.1,rx=14),rib)
for a in np.linspace(0,2*math.pi,15)[:-1]: s.add(at(ball(.78),2.95*math.cos(a),1.95-.0*math.sin(a),2.6*math.sin(a)),cap_)
s.add(at(box(4.3,1.6,2.4,1.0),0,-4.0,.2),bl);s.add(at(box(4.4,.55,2.6,.5),0,-2.6,.35),sheet)
for x in(-2.3,2.3): s.add(melt(.3,at(ell(1.0,.85,.8),x,-2.5,3.0),*[at(ball(.42),x+d,-3.05,3.3) for d in(-.6,0,.6)]),fur)
ART='''
 0 ........JJJ.........................JJJ.
 1 .......JXXXJJ.....JJJJJJJJJJJ....JJXXXJ.
 2 .......JXXXXXJJ.JJWWWWWWWWWWWJJ.JXXXXXJ.
 3 ........JXPXXXJJWWWWWWWWWWWWWWWJXXXPXJ..
 4 ........JXXPPJWWWWWJJJJJJJJJJWWWJPPXXJ..
 5 .........JXPJWWWWJJPPPPPPPPPPJJWKJPXJ...
 6 .........JXPJWWJJPPPJJJJJJJPPPPJKJPXJ...
 7 ..........JJJJPPPPJJWWWJWWWJJJPPPJJJ....
 8 ...........JPPPJJJWWWWWWJWWWWJWWJPPPJ...
 9 ..........JPPJJWWJWWJWWWWJWWWWJWWJJPPJ..
10 ..........JJJWWWWJWWJWWWWJWWWWJKWWWJJJ..
11 ...........JJJJJJJJJJJJJJJJJJJJKWWWWKJ..
12 ...........JJYYYYYJJXJJYYYYYJJXJKWWKKJ..
13 ..........JJYXXXXXYJXJYXXXXXYJXXKKKKJ...
14 ..........JYXXXXXXXYJYXXXXXXXYJXJJJJJ...
15 ..........JYJJJJJJJYYYJJJJJJJYJXJWWWKJ..
16 .....JJJJ.JYWWJJWWWYJYWWJJWWWYJXJWWWWKJ.
17 ...JJJJJJJJYWJJJWWWYXYWJJJWWWYJXJWWWWKJ.
18 ..JJJWWJJJJYWJJJWWWYXYWJJJWWWYJXJWWWKKJ.
19 ..JJJWWJJJJJYWWWWWYJXJYWWWWWYJXXJWWKKJ..
20 ..JJJJJJJJXXJYYYYYJXXXJYYYYYJXXXDJKKKJ..
21 ..JJJJJJJJXXXJJJJJXXXXXJJJJJXXXXDDJJJJ..
22 ....JJXXXXXXXXXXXXXXXXXXXXXJJJXXDDDDJ...
23 .....JJJJJJJJJJJJJJJJXXJJJJWWJXXDDDDDJ..
24 ......JWWJWWJWWJWWJWJJJJWWJWWJXXDDDJJ...
25 ......JWWJWWJWWJWWJWJWWJWWJWJJXXDDJ.....
26 .......JJJJJJJJJJJJJJWWJWJJJXXXDDDDJ....
27 .......JJJJXXXXXXXXXJJJJJXXXXXXJJJJ.....
28 .....JJXXXXJXXXXXXXXXXXXXXDDDDJXXXXJJ...
29 ...JJJXXXXXXJDXXXXXXXXXDDDDDDJXXXXXXJJJ.
30 .JJWJXXXXXXXDJJJJJJJJJJJJJJJJJXXXXXXDJKJ
31 .JWWJXXXXXXXDJWWWWWWWWWWWWWWWJXXXXXXDJKJ
32 .JKKJJXJXXJDDJKKKKKKKKKKKKKKKJJXXXJDJJKJ
33 ..JJJJJJJJJJJJKKKKKKKKKKKKKKKKJJJJJJJJJ.
34 .NBBBBBBNPPPPNJJJJJJJJJJJJJJJNBBBNPPPPN.
35 NBBBBBBNPPPPPPNBBBBBNPPPPPPNBBBBBNPPPPPN
36 NBBBBBNNPPPPPNNNBBBBNNPPPPPNNBBBBNNPPPN.
37 .NNNNN..NNNNN...NNNN..NNNNN..NNNN..NNN..
'''
if __name__=='__main__': run('H15',s,38,38,art=ART)
