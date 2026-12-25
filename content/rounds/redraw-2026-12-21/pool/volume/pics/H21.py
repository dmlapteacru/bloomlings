"""H21: the golden fish of Pushkin's tale: a round golden fish with long veil fins, big scales, a small crown and big friendly eyes, leaping out of a blue wave."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-32,pitch=10)
fi=Mat('AOYC',line='E') ;fi=Mat('OYC',share=(.3,.55,.15),line='E');fn=Mat('OC',share=(.4,.6),line='E');wh=Mat('W',line='E');no=Mat('E',line='E');wa=Mat('NBS',share=(.3,.5,.2),line='N');fo=Mat('W',line='N');re=Mat('R',line='E')
B=dict(x=.2,y=1.0,z=0,rz=0,rx=-22)
bod=at(ell(2.2,2.5,2.9),**B);s.add(bod,fi)
for x in(-1.35,1.35): s.add(at(ball(.85),x,2.3,1.9),wh);s.add(at(ball(.55),x*1.08,2.35,2.45),no)
s.add(at(ell(.5,.35,.3),0,1.6,3.0),re)
s.add(at(plate([(0,0),(-1.6,1.8),(-3.6,2.2),(-2.8,.4),(-3.8,-1.2),(-1.6,-1.0)],.25,.1),0,.2,-2.4,ry=-90),fn)
s.add(at(plate([(-1.8,-.4),(-2.6,1.8),(-1.2,2.4),(1.2,1.0),(1.4,-.2)],.25,.1),0,3.0,-.8,ry=-90),fn)
for x in(-1,1): s.add(at(ell(.35,1.7,.9),x*2.7,-.2,.4,rz=x*50),fn)
s.add(at(cyl(.75,.4,.1),0,3.7,1.0,rx=-10),fi)
for i in range(5): a=i*2*math.pi/5;s.add(at(cone(.3,.05,.5,.03),.65*math.cos(a),4.4,1.0+.65*math.sin(a)),fi)
s.add(at(ell(4.4,1.1,2.6),0,-3.6,0),wa)
for x,y,r in((-3.6,-2.7,.8),(-2.2,-2.2,.8),(3.6,-2.7,.8),(2.3,-2.3,.8)): s.add(at(ball(r),x,y,1.2),fo)
ART='''
 0 ................E.............EE........
 1 ..........E....EYE...EE...EEEECCE.......
 2 .........ECEE.EYYYE.EOOEEECCCCCCE...EEE.
 3 .........ECCCEYYYYEEOOEECCCCOOOCE..ECCCE
 4 ..........ECCYYYYYYOOOECCCOOOOOCE.ECCCE.
 5 ..........ECCYYYYYYOOOECCOOCCOCE.ECOOCE.
 6 ..........ECCRRYRRYOOOECOCCCOOCEECCOOE..
 7 ...........ECRRYRRYOOOEOOCCCOCCECCCOCE..
 8 ...........ECYYYYEEEEEEECCCOOCECCCOCCE..
 9 ..........EYEEEEEYYYYYYYECOOCCECCOOCCE..
10 ........EEYYYYYYYYYYYOYYOEECCCECCOCCCE..
11 .......EEEEYYYYYEEEEYYOOYYOECECCOCCCCE..
12 ......EWWWWEYYYEWWWWEYYYYYYOEYCOOCCCCCE.
13 .....EWWEWWEYYEWWEEWWEYOYYOOEYYOCCOOOCE.
14 .....EWWWEWWEEWEWWEEWWEOOOOOOEYYCOOCCCE.
15 .....EEWWEEWEEWEWWEEWWEYYYYYYEYYOCCCEE..
16 ....EEEEEEEWEEWEEEEEEWEYYYYYYOEYCCCE....
17 ....EEEEEEEWEEWEEEEEWWEYOOYYOOEYCCCE....
18 ....EEWEEWWEYYEEEEEWWEOOOYOOYOEYOCCCE...
19 ....ECEWEWWEYYYEWEEWEYYYYYYYYOEYOOOCCE..
20 ....ECCEEEEYYYYYEEEEYYEEEEEYYOEYCCOOCE..
21 ....ECCYYYYYYYYYYYYYYECCCCCEEEEYCCCOOCE.
22 .....ECYYEEEEYYYYYYYECCCCCCCCCECCCCCOCE.
23 .....ECYERRRREYYOYYOEOOOOOOOCCCEEECCCCCE
24 ......EYERRRREYYOOOOECCCCCCOOCCCE.EEEEE.
25 ......ENNEEEEYYYYYYYYEOOOOCCCOOCCE......
26 .....NNWWNNYYYYYYYYYYYECCOOOOCOOCEE.....
27 ....NWWWWWWNYYOYYOOYYOOEECCCOOCOOEC.....
28 ...NWWWBBWWWNOYOOYYOOOOOEECCCOOOEECE....
29 ..NWWBBBBBBWNEOOOOOOOEEECCEEEENNNNNE....
30 .NWWBBBBBBBN..EEEEEEE..ECCCCNNWWWWWN....
31 .NWBSSBBBBBN............EENNWWWWWWWWN...
32 .NBBSSBBBBBWNNN......NNNNNWWWWBBBBBWWN..
33 .NBBSBBBBBBWWWWNNNNNNWWWWWWWBBBBBBBNWWN.
34 NNBBSBBBBBBBWWWWWWWWWWWWWWBSSSSBBBBNNWN.
35 NBBBBSSSSBBBBBSSSSSSSSSSSSBBBBBBBBBNNNNN
36 .NNNNNNNNNBBBBBBBBBBBBBBBBBBBBBBNNNNNNN.
37 ....NNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNN...
38 .......NNNNNNNNNNNNNNNNNNNNNNNNNNN......
'''
if __name__=='__main__': run('H21',s,38,38,art=ART)
