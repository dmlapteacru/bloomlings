from valentine_kit import *
from lib import *
PAL=dict(N='#2036A0',V='#9C84F5',Y='#FFE45A',P='#FF95C6',R='#E3264E',O='#E8873A',G='#4FAE35')
def draw():
    g=A(43,43,'N')
    # the moon in its glow, stars
    g.fill(E(22,-2,17,17),'V');g.fill(E(25,1,11,11),'Y')
    g.fill(g.rect(4,1,2,2)|g.rect(16,3,2,2),'Y')
    # the evening haze and the town
    g.fill(g.rect(0,17,43,10),'V')
    t=g.rect(12,20,7,8)|g.poly([(11,20),(20,20),(15.5,14)])|g.rect(23,21,8,8);g.fill(t,'N')
    for x,y in ((14,21),(26,23)): g.fill(g.rect(x,y,2,2),'Y')
    # flags on a cord
    for i,(x,y) in enumerate(((0,6),(8,9),(16,11),(24,12),(33,10))):
        for q in range(8): g.fill({(x+q,y-1+(1 if i<3 and q>5 else 0))},'K')
        m=set()
        for j in range(4): m|=g.rect(x+j,y+j,7-2*j,1)
        m|={(a,b+1) for a,b in m};line(g,m);g.fill(m,'PWPWP'[i])
    # the rail, the floor
    g.fill(g.rect(0,29,43,14),'N')
    r=g.rect(-1,26,45,2);line(g,r);g.fill(r,'W')
    for x in (10,20): p=g.rect(x,29,3,8);line(g,p);g.fill(p,'W')
    g.fill(g.rect(0,38,43,5),'O')
    # the pink seat with its cushions
    s=g.rect(8,29,25,15,1);line(g,s);g.fill(s,'P')
    hrt(g,9,24,12,'R',None,'W')
    q=g.rect(20,28,11,10,1);line(g,q);g.fill(q,'W');g.fill(hm(22,30,7),'R')
    # a pot of flowers
    v=g.poly([(0,34),(7,34),(6,43),(1,43)]);line(g,v);g.fill(v,'W');g.fill(g.rect(0,38,8,2)&v,'P')
    m=E(-4,22,12,12);line(g,m);g.fill(m,'G');blossom(g,0,24,'P','Y')
    # the lantern with its candle
    c=g.rect(34,24,8,14);line(g,c);g.fill(c,'Y')
    w=g.rect(36,33,4,5);g.fill(w,'W');f=pix(g,36,27,['..O.','.OO.','.OOO','OOOO','OOOO','.OO.'])
    h=g.rect(36,19,4,2)|g.rect(34,21,8,2)|g.rect(33,23,10,1);line(g,h);g.fill(h,'O')
    b=g.rect(33,38,10,3);line(g,b);g.fill(b,'O')
    return g
