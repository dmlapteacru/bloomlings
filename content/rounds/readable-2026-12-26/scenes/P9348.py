from easter_kit import *
PAL=dict(S='#7FD6FF',G='#4DBB3C',D='#0B5C4A',Y='#FFD31A',O='#FF8A1E',P='#FF9CC8',R='#E0304F')
def draw():
    g=A(52,50,'S')
    g.fill(cloud(g,30,11,15,7),'W')
    # hedges, meadow
    h=E(-10,24,30,30,2.3)|E(14,27,24,24,2.3)|E(32,24,28,30,2.3);line(g,h);g.fill(h,'D')
    m=E(-20,41,92,30,2.4);line(g,m);g.fill(m,'G')
    # blossom, bunting
    bunting(g,[27,35,43],0,['R','Y','P'],6,6,1)
    m=E(-8,-8,18,20)|E(2,-9,16,15)|E(-6,6,12,12);line(g,m);g.fill(m,'P')
    for x,y in ((1,1),(9,-1),(0,10)): bloom(g,x,y)
    # the chicks
    for x,a,b in ((26,'R','Y'),(39,'P','W')):
        hat(g,x+2,21,a,b,8,8,'Y' if a=='P' else 'W');chick_s(g,x,29)
    # the bunny
    ears(g,[(5,4,6,13,-2),(15,4,6,13,2)])
    body(g,E(5,28,15,16,2.5),'W')
    for x in (4,13): body(g,E(x,43,8,5),'W')
    body(g,E(2,14,21,15,2.5),'W','S');face(g,12,18,20,4,5,7)
    bloom(g,24,45)
    # the drum with its skin, ropes and sticks
    d=g.rect(5,31,15,12,1);line(g,d);g.fill(d,'R');g.fill(zig(d,36,2,8,3,4),'W')
    g.fill(cut(d,lambda i,j:j in (33,34,41,42)),'Y');t=E(6,30,13,4,2.4);g.fill(t,'W');g.fill(g.rect(7,30,3,2)|g.rect(9,31,4,2),'O')
    g.fill(g.rect(5,35,15,1),'K')
    q=g.poly([(20,30),(23,30),(27.5,21.5),(25,20.5)]);line(g,q);g.fill(q,'O');k=E(24,17,4,4);line(g,k);g.fill(k,'R')
    for x in (1,18): body(g,E(x,29,6,6),'W')
    return g
