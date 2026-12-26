from valentine_kit import *
from lib import *
PAL=dict(S='#86E0FF',N='#1F6FDD',G='#8FD13A',D='#0F6B50',P='#FFA6CC',R='#EA2D57',Y='#FFD92E')
def draw():
    g=A(46,46,'S')
    # round trees, a hedge, the lawn
    for f in (0,1):
        F=lambda m:{(45-x,y) for x,y in m} if f else m
        m=F(E(-8,-4,20,21)|E(-6,8,16,12));line(g,m);g.fill(m,'G')
    h=E(-5,17,20,20)|E(31,17,20,20)|E(8,21,30,14);g.fill(h,'D')
    g.fill(g.rect(0,33,46,13),'G')
    # lamps
    for x in (3,41):
        g.fill(g.rect(x,14,2,21),'K');q=g.rect(x-2,8,6,6);line(g,q);g.fill(q,'Y');pix(g,x-3,4,['...KK...','..KKKK..','.KKKKKK.','KKKKKKKK'])
    # the two jets that make a heart
    a=heart_mask(10,5,26,26);line(g,a);g.fill(a,'W');b=heart_mask(13,8,20,20);g.fill(b,'N')
    # the lower basin
    w=E(7,26,32,8,2.8);line(g,w);g.fill(w,'S')
    b=g.poly([(7,33),(39,33),(33,42),(13,42)]);line(g,b);g.fill(b,'P')
    r=g.rect(5,31,36,3,1);line(g,r);g.fill(r,'W')
    f=g.rect(11,42,24,5);line(g,f);g.fill(f,'W')
    # the pillar, the upper bowl with its falling water, the heart on top
    s=g.rect(21,13,4,17);line(g,s);g.fill(s,'P')
    g.fill(g.rect(16,20,2,8)|g.rect(28,20,2,8),'S')
    u=g.rect(15,18,16,2)|g.rect(17,20,12,2)|g.rect(19,22,8,1);line(g,u);g.fill(u,'P');g.fill(g.rect(15,18,16,2),'W')
    hrt(g,18,4,10,'R')
    hrt(g,18,34,10,'R',None,None)
    # rose bushes at the sides
    for f in (0,1):
        m=E(37,34,14,18) if f else E(-5,34,14,18);line(g,m);g.fill(m,'D')
        rosy(g,37 if f else -1,37,'P','R')
    return g
