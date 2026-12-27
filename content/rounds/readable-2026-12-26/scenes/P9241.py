from valentine_kit import *
from lib import *
PAL=dict(S='#86E0FF',N='#1F6FDD',G='#8FD13A',D='#0F6B50',P='#FFA6CC',R='#EA2D57',Y='#FFD92E')
def draw():
    g=A(46,46,'S')
    cl(g,17,-3,'M')
    # round trees, a hedge, the lawn
    for f in (0,1):
        F=lambda m:{(45-x,y) for x,y in m} if f else m
        m=F(E(-9,-4,20,22)|E(-6,8,15,13));line(g,m);g.fill(m,'G')
    h=E(-5,18,20,20)|E(31,18,20,20)|g.rect(6,17,34,18);g.fill(h,'D')
    g.fill(g.rect(0,34,46,12),'G')
    # lamps
    for x in (2,42):
        g.fill(g.rect(x,14,2,22),'K');q=g.rect(x-1,8,4,6);line(g,q);g.fill(q,'Y');pix(g,x-2,4,['..KK..','.KKKK.','KKKKKK'])
    # the two jets that make a heart, the water between them
    a=heart_mask(10,3,26,27);line(g,a);g.fill(a,'W');g.fill(heart_mask(13,6,20,21),'S');g.fill(heart_mask(15,8,16,17),'N')
    # the lower basin: water, rim, bowl, foot
    w=E(8,26,30,9,2.8);line(g,w);g.fill(w,'S')
    b=g.poly([(6,33),(40,33),(37,42),(9,42)]);line(g,b);g.fill(b,'P')
    r=g.rect(5,31,36,3,1);line(g,r);g.fill(r,'W')
    f=g.rect(12,42,22,5);line(g,f);g.fill(f,'W')
    # a heart on its pillar in the middle
    s=g.rect(21,20,4,10);line(g,s);g.fill(s,'P');s=g.rect(18,20,10,2);line(g,s);g.fill(s,'P')
    hrt(g,18,10,10,'R')
    for x in (10,19,28): g.fill(hm(x,36,8) if x==19 else set(),'R')
    # roses at the sides
    for f in (0,1):
        rosy(g,36 if f else 0,36,'P','R')
    return g
