from valentine_kit import *
from lib import *
PAL=dict(O='#F2A768',D='#0E5C40',G='#6CC22E',P='#FF9ACB',R='#E6204A',Y='#FFE04A')
def draw():
    g=A(44,44,'D')
    # the ground and the path
    g.fill(g.rect(0,36,44,8),'G')
    p=E(6,39,32,12);line(g,p);g.fill(p,'O')
    # the arbour: a green arch
    a=E(-4,-3,52,66,2.3)-E(7,8,30,60,2.4);a={q for q in a if q[1]<42};line(g,a);g.fill(a,'G')
    # a lantern under the arch
    g.fill(g.rect(21,6,2,5),'K');pix(g,18,10,['...KK...','.KKKKKK.','KKKKKKKK']);q=g.rect(19,13,6,5);line(g,q);g.fill(q,'Y')
    # roses on it
    for x,y,c,s in ((17,-1,'P','R'),(4,1,'R','P'),(30,1,'R','P'),(-4,11,'P','R'),(38,11,'P','R'),(-1,23,'R','P'),(35,23,'R','P')): rosy(g,x,y,c,s)
    # the bench
    b=E(10,20,24,18,2.6);b={q for q in b if q[1]<33};line(g,b);g.fill(b,'W')
    for x in (13,17,21,25,29): g.fill(g.rect(x,24,2,8),'D')
    s=g.rect(8,32,28,3);line(g,s);g.fill(s,'W')
    for x in (9,32): l=g.rect(x,36,3,6);line(g,l);g.fill(l,'W')
    # a heart cushion
    hrt(g,20,23,12,'R',None)
    return g
