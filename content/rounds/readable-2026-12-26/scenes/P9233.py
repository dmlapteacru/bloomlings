from valentine_kit import *
from lib import *
PAL=dict(T='#FFC38A',N='#2A49B8',G='#58B036',B='#7E3D1C',Y='#FFE04A',P='#FF93C2',R='#E8284F')
def draw():
    g=A(48,48,'T')
    # ivy over the wall and by the ground
    m=E(-6,-7,16,11)|E(4,-8,13,10);line(g,m);g.fill(m,'G')
    # the window
    f=g.rect(16,9,30,15);line(g,f);g.fill(f,'B');g.fill(g.rect(18,11,12,11)|g.rect(33,11,11,11),'N')
    g.fill(hm(34,12,9),'Y')
    # the awning
    awn(g,-3,9,'RWRWRWR',14,5,3,{})
    # the lantern
    g.fill(g.rect(6,3,3,3),'K');pix(g,2,5,['...KKKK...','..KKKKKK..','KKKKKKKKKK'],None);q=g.poly([(3,8),(11,8),(10,16),(4,16)]);line(g,q);g.fill(q,'Y');g.fill(g.rect(5,16,4,2),'K')
    # the floor
    g.fill(g.rect(0,41,48,7),'T')
    # chairs
    for f in (0,1):
        F=lambda m:{(47-x,y) for x,y in m} if f else m
        k=F(g.rect(0,24,12,15,2));line(g,k);g.fill(k,'B')
        for x in (2,6): g.fill(F(g.rect(x,27,3,9)),'T')
        st=F(g.rect(0,37,13,3,1));line(g,st);g.fill(st,'R');
        for x in (1,9): l=F(g.rect(x,41,2,8));line(g,l);g.fill(l,'B')
    # the round table with its cloth
    for x in (21,): l=g.rect(x,43,6,6);line(g,l);g.fill(l,'B')
    t=E(11,29,26,8,2.6)|g.poly([(11,33),(37,33),(39,43),(9,43)]);line(g,t);g.fill(t,'W')
    for k in range(5): g.fill(g.rect(9+k*6,41,6,2,1)&t,'P')
    hrt(g,20,33,9,'R',None,None)
    # the vase with roses, two cups
    v=g.rect(21,25,6,5,1);line(g,v);g.fill(v,'P')
    leaf2(g,29,20,'G');leaf2(g,12,20,'G',True)
    rosy(g,15,16,'R','P',8);rosy(g,25,16,'R','P',8);rosy(g,19,11,'P','R')
    return g
