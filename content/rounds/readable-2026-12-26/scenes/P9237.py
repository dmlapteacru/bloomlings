from valentine_kit import *
from lib import *
PAL=dict(V='#8E5BC0',N='#1F3FA8',Y='#FFCF1F',P='#FF9ACB',R='#EE1C48',B='#7E3D1C',G='#4FAE35')
def draw():
    g=A(43,43,'V')
    # the night window: frame, moon, star
    g.fill(g.rect(23,0,20,24),'N');g.fill(g.rect(21,0,2,25)|g.rect(23,10,20,2)|g.rect(32,0,2,24),'P');g.fill(g.rect(20,0,1,26),'K')
    m=E(35,1,8,8)-E(33,0,7,7);g.fill(m,'Y');g.fill(g.rect(26,3,3,1)|g.rect(27,2,1,3),'Y')
    # the golden candelabrum
    for x,y in ((0,7),(7,1),(14,7)):
        pix(g,x,y,['..Y..','..YY.','.YYY.','YYYYY','YYWYY','.YYY.'],'K')
        c=g.rect(x+1,y+7,3,7);line(g,c);g.fill(c,'W')
    a=E(0,12,19,16)-E(3,6,13,18);a={p for p in a if p[1]>=21}|g.rect(-1,21,7,2)|g.rect(13,21,7,2)|g.rect(8,15,3,20)|g.rect(6,15,7,2);line(g,a);g.fill(a,'Y')
    # the table
    g.fill(g.rect(0,33,43,10),'W');g.fill(g.rect(0,32,43,1),'K')
    for k in range(6): g.fill(E(k*8-2,38,8,8),'P')
    # roses in a vase
    v=E(33,23,9,13)|g.rect(35,22,5,4);line(g,v);g.fill(v,'P');g.fill(hm(35,28,6),'W')
    leaf2(g,37,20,'G',dn=True);leaf2(g,30,20,'G',True,True)
    rosy(g,32,11,'P','R')
    # the cake with its strawberry, on a plate
    p=g.rect(12,39,23,2,1);line(g,p);g.fill(p,'Y')
    c=g.rect(14,27,19,12);line(g,c);g.fill(c,'B');g.fill(g.rect(14,33,19,2),'P');w=E(13,24,21,7,2.6);line(g,w,only=lambda p:p[1]<29);g.fill(w,'W')
    for x in (14,21,28): g.fill(g.rect(x,29,4,3),'W')
    pix(g,19,15,['..GG.GG..','...GGG...','.RRRRRRR.','RRRRRRRRR','RRRRRRRRR','RRRRRRRRR','.RRRRRRR.','..RRRRR..','...RRR...'],'K');dots(g,{(21,18),(22,18),(21,19)},'W')
    # a glass of wine
    b=g.rect(1,26,8,8)|g.rect(2,34,6,1);line(g,b);g.fill(b,'W');g.fill(g.rect(2,29,6,5),'R')
    s=g.rect(4,36,2,4)|g.rect(2,40,6,1);g.fill(s,'K')
    return g
