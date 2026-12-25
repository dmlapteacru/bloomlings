"""H18: Andersen's steadfast tin soldier at attention on one leg on a small round stand: red coat with golden buttons and white crossed belts, blue trousers, tall black shako with a white plume, a toy gun at his shoulder."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=-14,pitch=10)
co=Mat('RP',share=(.85,.15),line='J');sh=Mat('JN',share=(.7,.3),line='J');sk=Mat('K',line='J');w=Mat('XW',share=(.25,.75),line='J');go=Mat('Y',line='J');tr=Mat('NB',share=(.35,.65),line='J');ti=Mat('XW',share=(.7,.3),line='J');no=Mat('J',line='J')
s.add(at(ell(1.9,1.75,1.7),0,1.6,0),sk)
s.add(at(cone(1.7,2.05,1.15,.15),0,3.7,0),sh);s.add(at(ell(1.9,.25,1.3),0,2.65,.9),sh);s.add(at(ell(.55,.6,.2),0,3.7,1.9),go)
s.add(at(ell(.6,1.1,.5),.0,5.3,.7),w)
s.add(at(ell(1.9,2.0,1.4),0,-1.2,0),co)
for x in(-1,1): s.add(cap((x*1.9,-.2,.1),(x*2.2,-2.2,.3),.62,.55),co);s.add(at(ell(.75,.3,.6),x*1.8,.15,.0),go);s.add(at(ball(.5),x*2.2,-2.7,.4),w)
for x in(-1,1): s.add(at(box(.28,1.7,.12,.05),0,-1.1,1.45,rz=x*38),w)
s.add(cap((0,-2.7,0),(0,-5.0,0),.95,.8),tr);s.add(at(ell(.95,.5,1.2),0,-5.2,.3),sh)
s.add(at(cyl(2.7,.45,.2),0,-5.8,0),ti)
s.add(cap((2.6,-2.8,.7),(2.6,4.0,-.2),.3,.25),ti)
for x in(-.75,.75): s.add(at(ell(.28,.34,.2),x,1.75,1.6),no);s.add(at(ell(.35,.25,.2),x*1.5,1.1,1.45),Mat('P',line='P'))
ART='''
 0 ............JWWWXJ.........JWWJ...
 1 ......JJJJJJWWWWXXJJJJJJ...JWWWJ..
 2 .....JJJJJJJWWWWXXJJJJJJJ..JWWWJ..
 3 .....JJNNJJJWWWWXXJJJJJJJ..JWWWJ..
 4 .....JJNNJJJJWWWXJJJJJJJJ..JWWWJ..
 5 .....JJNNJJJJYYYYJJJJJJJJ..JWWWJ..
 6 .....JNNJJJJYYWYYYJJJJJJJ..JWWXJ..
 7 .....JNNJJJJYWYYYYJJJJJJJ...JWXJ..
 8 ....JJNNJJJJJYYYYJJJJJJJJJ..JWXJ..
 9 ....JYYYYYYYYYYYYYYYYYYYYJ..JWXJ..
10 ....JJNNNNNNNNNNNNNNNNNNJJ..JWXJ..
11 ...JNNNNNNNNNNNNNNNNNNNNNNJ.JWXJ..
12 ....JJNNNNNNNNNNNNNNNNNNJJ..JWXJ..
13 .....JJJWJJJJJJJJJJWJJJJJ...JWXJ..
14 .....JKKWJJKKKKKKKKWJJKKJ...JWXJ..
15 .....JKKJJJKKKKKKKKJJJKKJ...JWXJ..
16 .....JKKJJJKKKPPKKKJJJKKJ...JWXJ..
17 .JJJJJPPPKKKKKKKKKKKKPPPJJJJJWXJ..
18 JYYYYYPPPKKJKKKKKKJKKPPPYYYYYJXJ..
19 JYYYYYYJKKKKJJJJJJKKKKJYYYYYYJXJ..
20 JYYYYYYYJKKKKKKKKKKKKJYYYYYYYJXJ..
21 .JYYYYJJRJJKKKKKKKKJJRJJYYYYJYYYJ.
22 .JJJJJRJRRRJJJJJJJJRRRJRJJJJJYYYJ.
23 .JPRRRRJRRRRWWWWWWRRRRJRRRRRJXXXJ.
24 JPPRRRJRRRRWWYYYYWWRRRRJRRRRRJXXJ.
25 JPJJJJJRRWWWWYWWYWWWWRRJJJJJRJXXJ.
26 JJWWWWJWWWWWRYYYYRWWWWWJWWWWJJXXXJ
27 JWWWWWJWWWWRRRYYRRRWWWWJWWWWWJXXXJ
28 JWWWWWJJJJJJJJJJJJJJJJJJWWWWWJXXXJ
29 .JWWWWJJBBBBNNNJBBNNNNJJWWWWJXXXXJ
30 ..JJJJ.JBBBBNNNJBBNNNNJ.JJJJJXXXXJ
31 .......JBBBBNNNJJBNNJJ......JXXJJ.
32 .......JBBBBNNNJ.JJJ.........JJ...
33 .......JBBBBNNNJ..................
34 ....JJJJJNJJJJJJJJJJJJJJJJ........
35 ..JJWWJJJNNJJJJJWWWWWWWWWXJJ......
36 .JXWWJJJJJJJJJJJWWWWWWWWWWXXJ.....
37 .JXXWJJJJJJJJJJWWWWWWWWWWXXXJ.....
38 .JXXXXWWWWWWWWWWWWWWWWXXXXXXJ.....
39 .JXXXXXXXXXXXXXXXXXXXXXXXXXXJ.....
40 ..JJXXXXXXXXXXXXXXXXXXXXXXJJ......
41 ....JJJJJJJJJJJJJJJJJJJJJJ........
'''
if __name__=='__main__': run('H18',s,38,40,art=ART)
