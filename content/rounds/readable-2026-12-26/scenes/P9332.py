from easter_kit import *
PAL=dict(S='#7FD6FF',G='#4DBB3C',B='#9A5226',Y='#FFE07A',P='#FF8FC0',R='#D6286B',V='#8A4FE0')
def draw():
    g=A(41,42,'S')
    g.fill(cloud(g,0,3,12,7),'W');g.fill(cloud(g,33,8,12,6),'W')
    for m in (E(-6,17,16,20,2.3),E(31,17,16,20,2.3)): line(g,m);g.fill(m,'G')
    # the chimney, the house's ears
    c=g.rect(31,8,5,12);line(g,c);g.fill(c,'B');c=g.rect(30,6,7,3);line(g,c);g.fill(c,'B')
    ears(g,[(12,1,7,13,-1),(22,1,7,13,1)])
    # walls and roof
    w=g.poly([(20.5,12),(35,25),(35,40),(6,40),(6,25)]);line(g,w);g.fill(w,'Y')
    r=g.poly([(20.5,7),(42,25),(42,32),(20.5,14),(-1,32),(-1,25)]);line(g,r);g.fill(r,'P');g.fill({p for p in r if (p[0],p[1]+2) not in r},'R')
    q=E(17,17,7,7,2.6);line(g,q);g.fill(q,'B');g.fill(E(18,18,5,5),'S')
    # the door with its wreath
    d=E(14,26,13,14,3)|g.rect(14,33,13,8);line(g,d);g.fill(d,'B')
    q=E(16,29,9,9)-E(19,32,3,3);g.fill(q,'G');g.fill(g.rect(18,30,2,2)|g.rect(22,33,2,2),'Y');g.fill(g.rect(17,34,2,2),'V');g.fill(g.rect(20,36,2,2)|g.rect(22,30,2,2),'P')
    # the window
    q=g.rect(29,28,5,8);line(g,q);g.fill(q,'S');g.fill(g.rect(29,31,5,2),'W')
    # the ground, the path
    h=g.rect(0,40,41,3);line(g,h);g.fill(h,'G');
    # the bunny and an egg
    small_bunny(g,1,27,13,11,9)
    q=pegg(g,33,33,8,10,'V');g.fill(zig(q,36,3,4,1,33),'P')
    return g
