"""P1155: a plump turquoise plush bunny sitting, a huge red heart-shaped button sewn on its belly."""
import sys,os;sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from vox import *
s=Scene(yaw=20,pitch=12)
fur=Mat('MTS',share=(.27,.63,.10),line='M',gloss=0)
crm=Mat('ZC',share=(.28,.72),line='Z')
pk=Mat('P',line='P')
eye=Mat('J',line='J');nose=Mat('P',line='E',small=True)
HD=dict(x=0,y=5.15,z=.35,rz=-5)
hx_=lambda f,**k:at(at(f,**k),**HD)
# body, head
s.add(at(ell(2.25,2.25,1.9),0,2.1,0),fur)
s.add(at(ell(2.35,1.85,1.85),**HD),fur)
# ears: thick, upright, the right one leaning out
for sx,rz in((-1,9),(1,-14)):
    e=at(ell(.82,1.75,.62),sx*1.15,2.55,-.15,rz=rz);s.add(at(e,**HD),fur)
    i=at(ell(.46,1.25,.4),sx*1.17,2.5,.30,rz=rz);s.add(at(i,**HD),pk)
# muzzle
s.add(hx_(melt(.3,at(ell(.82,.66,.6),-.5,-.62,1.55),at(ell(.82,.66,.6),.5,-.62,1.55),at(ell(.6,.5,.5),0,-1.0,1.45))),crm)
s.add(hx_(ell(.36,.25,.25),x=0,y=-.2,z=2.12),nose)
for sx in(-1,1): s.add(hx_(ell(.40,.50,.25),x=sx*1.3,y=.22,z=1.55,ry=sx*32),eye)
# arms, feet
for sx in(-1,1):
    s.add(melt(.3,cap((sx*1.9,3.2,.6),(sx*2.35,1.9,1.35),.62,.68)),fur)
    s.add(at(ell(.85,1.0,.75),sx*1.75,.75,1.75,ry=sx*16,rz=sx*-10),fur)
    s.add(at(ell(.5,.62,.3),sx*1.86,.78,2.36,ry=sx*16,rz=sx*-10),crm)
s.add(at(ball(.75),-2.0,1.0,-1.5),crm)
# the heart button
t=np.linspace(0,2*np.pi,44,endpoint=False);hh=[(1.62*np.sin(a)**3,1.62*(13*np.cos(a)-5*np.cos(2*a)-2*np.cos(3*a)-np.cos(4*a))/16) for a in t]
H1=dict(x=0,y=2.25,z=1.92,rx=-6)
red=Mat('ERP',share=(.16,.62,.22),line='E')
rh=plate(hh,.26,.18);inn=plate([(a*.74,b*.74) for a,b in hh],.25,.05)
s.add(at(cut(rh,at(inn,0,.02,.44)),**H1),red)
for sx in(-1,1): s.add(at(cyl(.2,.3,0,axis='z'),sx*.42,2.3,2.0),Mat('E',line='E',small=True))
s.parts=[(at(f,0,-3.75,0),m,k) for f,m,k in s.parts]
# --- painted in cells after the model ---
from set23 import P as Pt
DK='N'
p=Pt(38,46);X,Y=p.X,p.Y;q=p.put
def part(m,line=DK,body='T',sh=(2,2),dk=DK):
    p.rim(m,line);q(m,body)
    if sh: q(p.dark(m,*sh),dk)
    return m
tail=p.ell(4.5,32.5,3.5,3.5);part(tail,'E','C',(1,1),'Z')
# ears
eL=p.ell(12.0,8.5,3.6,7.0,0)|p.ell(12.2,12,3.6,5);eR=p.ell(24.4,8.6,3.5,7.0,16)|p.ell(23.2,12,3.5,5,16)
for e,(cx,cy,a) in((eL,(12.5,9.6,0)),(eR,(24.6,9.6,16))):
    part(e,sh=(1,0));i=p.ell(cx,cy,1.6,4.6,a);q(i,'P');q(p.lite(e,0,1,1)&(Y<8)&~i,'S')
# body
body=p.ell(18.5,31.4,10.2,8.8);part(body,sh=(3,3))
# head
head=p.ell(17.5,18.8,11.5,8.0);
q(p.shift(head,1,2)&body,DK)
part(head,sh=(2,2));q(p.ell(12.0,14.2,4.4,1.7,-24)&head,'S')
# arms
for a,b in(((9.3,27.2),(7.2,31.4)),((28.0,27.2),(30.6,31.4))):
    m=p.line([a,b],6.6,0);part(m,sh=(1,1))
q(p.line([(7.9,26.4),(6.4,29.8)],1.7,0),'S')
# feet
for cx,cy,a in((10.5,36.8,8),(27.5,36.6,-10)):
    m=p.ell(cx,cy,4.6,4.3);part(m,sh=(1,1));s_=p.ell(cx,cy+.4,2.6,2.6,a);q(s_,'C');q(p.dark(s_,1,1),'Z')
# muzzle
mz=p.ell(16.8,21.8,3.6,2.5)|p.ell(21.8,21.8,3.4,2.5)|p.ell(19.4,23.0,3.4,2.4);q(mz,'C');q(p.dark(mz,1,1),'Z')
p.lay(18,19,"PPP PPP .P.")
p.lay(16,22,"...E... E..E..E .EE.EE.")
for x in(11,23): p.lay(x,15,".JJ. JCCJ JCJJ JJJJ JJJJ .JJ.")
# the heart button
cx,cy=18.5,32.2
def heart(k,dx=0,dy=0):
    t=np.linspace(0,2*np.pi,60,endpoint=False);return p.poly([(cx+dx+k*np.sin(a)**3,cy+dy-k*.95*(13*np.cos(a)-5*np.cos(2*a)-2*np.cos(3*a)-np.cos(4*a))/16) for a in t])
h=heart(8.0);p.rim(h,'E');q(h,'R')
q(p.lite(h,0,1,1)&(X<cx+7)&(Y<cy+1),'P')
p.lay(15,30,"EE EE");p.lay(20,30,"EE EE");p.lay(17,30,"CCC CCC")
if 'show' in sys.argv: p.show();sys.exit()
# --- the cells gone over by hand ---
ART="""
 1 ..........NNNN..........NNNN........
 2 .........NSSSTN........NSSSTN.......
 3 ........NSSTTTNN......NSSTTTNN......
 4 ........NSTTPTNN.....NSSTTPTNN......
 5 ........NSTPPTNN.....NSTTPPTNN......
 6 ........NSTPPPNN....NSSTPPPTN.......
 7 .......NSSTPPPTNN...NSTTPPPNN.......
 8 .......NTTTPPPTNN...NTTPPPTNN.......
 9 .......NTTTPPPTNN..NTTTPPPTN........
10 ........NTTPPPTNNNNNNTTPPPNN........
11 ........NTTTPPNTTTTTTNTTPTNN........
12 ........NNTSSSSTTTTTTTTTTNN.........
13 ........NTSSSSSSTTTTTTTTTTN.........
14 .......NTSSSSSTTTTTTTTTTTTTN........
15 ......NTSSSSJJTTTTTTTTTTJJTNN.......
16 .....NTTSSTJCCJTTTTTTTTJCCJNNN......
17 .....NTTTTTJCJJTTTTTTTTJCJJNNN......
18 .....NTTTTTJJJJTTTTTTTTJJJJNNN......
19 .....NTTTTTJJJJCCCPPPCCJJJJNNN......
20 .....NTTTTTTJJCCCCPPPCCCJJTNNN......
21 ......NTTTTTTCCCCCCPCCCCCZTNN.......
22 ......NNTTTTTCCCECCECCECCZNNN.......
23 .......NNTTTTZCCCEECEECCZZNNNN......
24 ......NTNNTTTTZZCCCCCCZZZNNTTTN.....
25 .....NTTTTNNNNNZZZZZZZNNNTTTTTNN....
26 .....NTSSTTTEEEEENNNEEEEETTTTTTN....
27 ....NTSSTTTEPPPPPENEPPPPPETTTTTTN...
28 ...ENTSSTTEPPRRRRREPPRRRRRETTTTTNN..
29 ..ENTTSTTTEPRRRRRREPRRRRRRETTTTTTN..
30 .ECNTTSTTTEPRRREECCCEERRRRETTTTTTNN.
31 ECCNTTTTTNEPRRREECCCEERRRRETTTTTTNN.
32 ECCNTTTTNNEPRRRRRRRRRRRRRRETTNNNNNN.
33 ECCCNTTNTTTERRRRRRRRRRRRRETTTTTNNN..
34 .ECCCNNTTTTTERRRRRRRRRRRETTTTTTNN...
35 ..EZZNTTTCCCTERRRRRRRRRETTCCCTTNN...
36 ...EENTTCCCCZTERRRRRRRETTCCCCZTNN...
37 .....NTTCCCCZTNEERRREENTTCCCCZTNN...
38 .....NTTCCCCZTNNNERENNNTTCCCCZTNN...
39 ......NTTZZZTNNNNERENNNTTTZZZTNN....
40 .......NNTTTNN.NNNENNN.NNTTTNNN.....
41 ........NNNNN...........NNNNN.......
"""
run('P1155',s,30,39,art=ART)
