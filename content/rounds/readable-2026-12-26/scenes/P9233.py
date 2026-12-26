from valentine_kit import *
from lib import *
PAL=dict(T='#FFC38A',N='#2A49B8',G='#58B036',B='#7E3D1C',Y='#FFE04A',P='#FF93C2',R='#E8284F')
def draw():
    g=A(48,48,'T')
    # ivy on the wall
    # the window
    f=g.rect(16,9,30,24);line(g,f);g.fill(f,'B');g.fill(g.rect(18,11,12,20)|g.rect(32,11,12,20),'N')
    g.fill(hm(34,14,8),'Y')
    # the awning
    awn(g,-3,9,'RWRWRWR',14,5,3,{'R':'P'} if 0 else {})
    # the lantern
    g.fill(g.rect(5,2,4,2)|g.rect(6,4,2,3),'K');pix(g,2,7,['...KKKK...','..KKKKKK..','KKKKKKKKKK'],None);q=g.poly([(3,10),(11,10),(10,18),(4,18)]);line(g,q);g.fill(q,'Y');g.fill(g.rect(5,19,4,2),'K')
    # chairs
    for f in (0,1):
        F=lambda m:{(47-x,y) for x,y in m} if f else m
        k=F(E(1,24,11,20)-g.rect(0,38,14,10));line(g,k);g.fill(k,'B');i=F(E(4,27,5,9));g.fill(i,'T')
        st=F(g.rect(1,37,13,3,1));line(g,st);g.fill(st,'R');
        for x in (2,10): l=F(g.rect(x,41,2,8));line(g,l);g.fill(l,'B')
    # the round table with its cloth
    t=E(11,29,26,8,2.6)|g.poly([(11,33),(37,33),(39,43),(9,43)]);line(g,t);g.fill(t,'W')
    hrt(g,20,35,9,'R',None,None)
    # the vase with roses
    v=g.rect(21,25,6,6,1);line(g,v);g.fill(v,'P')
    leaf2(g,26,21,'G');leaf2(g,15,21,'G',True)
    rosy(g,14,13,'R','P');rosy(g,24,13,'R','P')
    return g
