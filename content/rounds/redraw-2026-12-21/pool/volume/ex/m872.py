"""P0872: a mine inside a turnip: a timbered portal in its side, a cart of gems rolling out."""
import sys;R='/tmp/claude-0/s/053257380659/scratchpad/mem/poolredraw';sys.path[:0]=[R,R+'/vol']
from vox import *
from c_paint import G
from c_cells import Cells
from c_tok import rows
HI='hi' in sys.argv
s=Scene(yaw=19,pitch=14);KIND=[]
vio=Mat('VH');whi=Mat('HW');MT=dict(leaf=Mat('MGL'),stem=Mat('MG'),wood=Mat('EAO'),dark=Mat('J'),iron=Mat('JX'),rail=Mat('X'),earth=Mat('EA'),gemo=Mat('AOY'),geml=Mat('MGL'),wheel=Mat('JX'),root=whi)
def add(f,k,m=None): s.add(f,m or MT[k]);KIND.append(k)
edge=lambda P:.30+.10*np.sin(np.arctan2(P[:,0],P[:,2])*5)
body=melt(.35,ell(2.95,1.95,2.3),at(tube([(0,0,0),(-.2,-.45,.1),(-.7,-.85,.25),(-1.45,-.85,.35),(-1.8,-.55,.4)],.55,.09),-1.1,-1.4,.2))
PZ=1.95
hole=at(box(1.12,1.25,1.6,.05),0,-.55,PZ+.2)
add(cut(body,hole),'skin',Mat('VH',pattern=lambda P:np.where(P[:,1]<edge(P),0,-1),subs=[whi]))
add(at(box(1.12,1.25,.05),0,-.55,PZ-1.3),'dark')
# the portal: two posts and a lintel standing out of the turnip
for x in(-1.3,1.3): add(at(box(.24,1.32,.34,.07),x,-.62,PZ),'wood')
add(at(box(1.78,.25,.40,.07),0,.90,PZ+.02),'wood')
# the ground, the sleepers and the rails
add(at(box(1.2,.10,1.15,.08),0,-1.95,PZ+.8),'earth')
for x in(-.62,.62): add(at(box(.08,.08,1.25,.03),x,-1.80,PZ+.85),'rail')
# the cart and its gems
CZ=PZ+.7;CY=-1.02
def cart(P):
    w=.80+.16*np.clip((P[:,1]+.42)/.84,0,1);Q=P.copy();Q[:,0]=P[:,0]*.96/w;return box(.96,.42,.72,.08)(Q)*.85
add(at(cart,0,CY,CZ),'iron');add(at(box(1.06,.09,.82,.05),0,CY+.42,CZ),'iron')
for x in(-.62,.62):
    for z in(-.42,.42): add(at(cyl(.29,.09,.04,axis='x'),x,-1.52,CZ+z),'wheel')
def octa(a,b,c): return lambda P:(np.abs(P[:,0])/a+np.abs(P[:,1])/b+np.abs(P[:,2])/c-1)*min(a,b,c)*.6
add(at(octa(.66,.80,.66),-.42,CY+.72,CZ,ry=30,rz=12),'gemo');add(at(octa(.62,.72,.62),.46,CY+.66,CZ+.05,ry=20,rz=-14),'geml')
for rz,l,X,Z in((0,.80,0,-.15),(50,.84,-.25,.1),(-50,.84,.25,.1)):
    add(at(join(at(ell(.56,.92,.2),0,1.55,0),at(cone(.36,.03,.32),0,2.30,0)),X,1.72,Z,rz=rz,rx=8,s=l),'leaf');add(at(cap((0,-.1,0),(0,.9,0),.16,.13),X,1.72,Z,rz=rz,rx=8,s=l),'stem')
# The hand: the bulb, the root and the leaves painted by their own light, the portal and the cart drawn row by row.
from c_paint import ell as oval,leaf,horn as rod
BX,BY,BA,BB=21.6,22.4,18.7,11.9
TOUCH="""
2: ~33-36
3: M31-36
30: H10-13
31: V8-9 H10-13
32: V8 W9-10 H11-13
33: V8 W9-11 H12-13
"""
PORTAL="""
17: E28-37
18: E20-27 O28-36 E37
19: E12-19 O20-27 A28-36 E37
20: E11 O12-19 A20-36 E37
21: E11 O12 A13-27 E28-37
22: E11 O12 A13-19 E20-27 J28-31 E32 A33-34 E35
23: E11-19 J19-31 E32 A33-34 E35
24: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
25: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
26: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
27: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
28: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
29: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
30: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
31: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
32: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
33: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
34: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
35: E14 O15 A16-17 E18 J19-31 E32 A33-34 E35
36: E14 O15 A16-17 E18 J19 A20-34 E35
37: E14 O15 A16-17 E18 A19-35 E36
38: E14-18 E19 A20-36 E37
39: E19-20 A21-37 E38
40: E21-23 A24-36 E37-38
41: E24-36
"""
CART="""
23: O22 L29
24: W21 O22-23 A24 L28 G29
25: W20-21 O22-23 A24 L27-28 G29-30 M31
26: W20 O21-23 A24-25 W26 L27-28 G29-30 M31
27: O19-23 A24-25 L26-28 G29-30 M31
28: O19-23 A24-25 L26-29 G30 M31
29: J18 W19-23 X24-34 J35
30: J18 W19 X20-33 J34-35
31: J19-34
32: J19 W20-21 X22-31 J32-34
33: J19-20 W21 X22-31 J32-33
34: J19-20 W21-22 X23-30 J31-32
35: J19-32
36: J19-20 X21-22 J23 J27 X28-29 J30-31
37: J19 X20 W21 X22-23 J24 J26 X27 W28 X29-30 J31
38: J19 X20-23 J24 J26 X27-30 J31
39: J20 X21-22 J23 X24-25 J27 X28-29 J30 X31-33
40: J21-22 X24-27 J28-29 X32-35
"""
def lay(g,text):
    for y,r in enumerate(rows(text)):
        for x,c in enumerate(r):
            if c!='.': g.put(x,y,'.' if c=='~' else c)
def draw():
    g=G(w=46,h=44)
    rod(g,[(13.4,31),(11.8,34.6),(8.6,37.2),(5.2,37.3),(3,35.9)],3.0,.5,'W','W','H','V')
    def lam(x,y): u,v=(x-BX)/BA,(y-BY)/BB;n=max(0,1-u*u-v*v)**.5;return -.55*u-.60*v+.58*n
    line=lambda x:25.0-.013*(x-BX)**2+1.0*math.sin(x*.62+1.4)
    k=g.fill(oval(BX,BY,BA,BB),lambda x,y:('W' if lam(x,y)>.985 and x<14 else 'H' if lam(x,y)>.90 and y<line(x)-3.2 else 'V') if y<line(x) else ('W' if lam(x,y)>.34 and x<11.6+max(0,24-y) else 'H'))
    g.rim(k,'V',out=False)
    for bx,by,tx,ty,w,bend in((19.4,13.6,7.6,4.6,7.2,-.9),(24,13.6,36,3.4,7.2,.9),(21.6,13.4,21.6,.2,7.6,.0)):
        inside,side,along=leaf(bx,by,tx,ty,w,bend);L=math.hypot(tx-bx,ty-by);px,py=-(ty-by)/L,(tx-bx)/L;up=1 if px*-.55+py*-.72>0 else -1
        def tone(x,y):
            q=side(x,y)*up;a=along(x,y)
            if abs(side(x,y))<.24 and a<.86: return 'L'
            return 'L' if q>.45 and .3<a<.8 and abs(px)>.9 else 'M' if q<-.62 else 'G'
        k=g.fill(inside,tone);g.rim(k,'M')
    for y in range(19,31): g.put(36,y,'V')
    lay(g,PORTAL);lay(g,CART);lay(g,TOUCH);return g.rows()
if __name__=='__main__' and not HI and 'raw' not in sys.argv: save('main-872',draw())
elif __name__=='__main__':
    if HI: s.hi('vol/m872-hi.png')
    c=Cells(s,40,40)
    Q=dict(leaf='G',stem='M',wood='A',dark='J',iron='X',rail='W',earth='E',gemo='O',geml='L',wheel='D',root='W')
    g=G(w=c.w,h=c.h)
    for y in range(c.h):
        for x in range(c.w):
            i=c.id[y,x]
            if i<0: continue
            k=KIND[i];v=c.v[y,x];q=Q.get(k)
            if k=='skin': q=('V' if v<.55 else 'H') if c.P[y,x][1]>edge(c.P[y:y+1,x])[0] else ('H' if v<.5 else 'W')
            g.put(x,y,q)
    r=trim(g.rows());print('   '+''.join(str(i//10) for i in range(len(r[0]))));print('   '+''.join(str(i%10) for i in range(len(r[0]))));[print(f'{i:2d} {q}') for i,q in enumerate(r)]
    pass
