from valentine_kit import *
from lib import *
PAL=dict(S='#7FD9FF',O='#F6A03C',B='#86401F',P='#FF93C2',R='#E3203F',G='#58B83A',Y='#FFE04A')
def draw():
    g=A(45,45,'S')
    cl(g,-4,3,'L');cl(g,33,1,'L',fl=True)
    # bushes and grass behind
    g.fill(E(-8,20,16,20)|E(37,20,16,20)|g.rect(0,31,45,14),'G')
    # the inside
    g.fill(g.rect(5,16,35,17),'B')
    for x in (3,39): p=g.rect(x,17,3,28);line(g,p);g.fill(p,'O')
    pennants(g,[15,23,31],16,'YPY',7);g.fill(g.rect(7,16,8,1),'K')
    # things on the counter: a flower, a gift
    v=g.poly([(9,28),(17,28),(16,33),(10,33)]);line(g,v);g.fill(v,'W')
    pix(g,8,25,['GGG....GGG','GGGG..GGGG','.GGGGGGGG.'],'K')
    blossom(g,8,17,'P','Y','K',big=True)
    b=g.rect(20,26,9,7);line(g,b);g.fill(b,'W');g.fill(g.rect(23,26,3,7),'R')
    bow(g,19,21,11,'R')
    # the counter with its cloth
    f=g.rect(6,36,33,9);line(g,f);g.fill(f,'O');g.fill(g.rect(17,36,1,9)|g.rect(28,36,1,9),'K')
    c=g.rect(4,33,37,2)|{p for k in range(6) for p in g.rect(4+k*6,35,7 if k==5 else 6,2)-{(4+k*6,36),(9+k*6+(k==5),36)}};line(g,c);g.fill(c,'P')
    # the board with a heart
    q=g.rect(30,24,12,18,1)|g.rect(30,41,3,4)|g.rect(39,41,3,4);line(g,q);g.fill(q,'Y');g.fill(g.rect(32,26,8,14),'W');g.fill(hm(32,29,8),'R')
    # the tent roof with its heart
    awn(g,6,8,'RWRWRWR',2,6,9,{})
    hrt(g,16,0,13,'R',None,'W')
    return g
