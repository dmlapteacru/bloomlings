from easter_kit import *
PAL=dict(S='#7FD6FF',G='#4DBB3C',B='#8E4B22',Y='#FFD31A',O='#F58A1F',P='#FF9CC8',V='#8A4FE0')
def draw():
    g=A(45,44,'S')
    g.fill(cloud(g,33,3,14,7),'W')
    m=E(-16,17,44,40,2.2)|E(14,20,50,40,2.2);g.fill(m,'G')
    bloom(g,0,24);bloom(g,24,37,'P')
    # blossom
    m=E(-8,-8,18,19)|E(3,-9,15,14)|E(-6,3,12,12);line(g,m);g.fill(m,'P')
    for x,y in ((1,1),(9,-1),(0,8)): bloom(g,x,y)
    # the eggs
    q=pegg(g,14,4,11,14,'V');g.fill(zig(q,8,3,6,1,14),'W')
    q=pegg(g,25,6,11,14,'Y');g.fill(g.rect(25,10,11,2)&q,'O');
    q=pegg(g,7,12,10,13,'P');g.fill(zig(q,16,3,6,1,7),'Y')
    q=pegg(g,29,13,10,13,'V');g.fill(g.rect(29,17,10,3)&q,'P')
    q=pegg(g,17,12,12,14,'S');g.fill(zig(q,17,3,6,1,17),'W')
    # the barrow
    l=g.poly([(29,31),(34,31),(36,41),(32,41)]);line(g,l);g.fill(l,'B')
    h=g.poly([(27,29),(45,23),(45,26.5),(28,33)]);line(g,h);g.fill(h,'B')
    t=g.poly([(5,24),(38,24),(33,36),(10,36)]);line(g,t);g.fill(t,'O');g.fill(g.rect(4,30,40,1)&t,'B');g.fill(cut(t,lambda i,j:j>=35),'B')
    r=g.rect(3,22,37,3,1);line(g,r);g.fill(r,'O');g.fill(g.rect(6,22,10,1),'Y')
    # the wheel
    w=E(3,29,14,14,2.05);body(g,w,'B');i=E(5,31,10,10,2.05);g.fill(i,'Y');g.fill((g.rect(9,31,2,10)|g.rect(5,35,10,2))&i,'B');k=g.rect(8,34,4,4,1);line(g,k);g.fill(k,'O')
    # the bow
    for q in (E(20,24,6,7,2.4),E(27,24,6,7,2.4),g.poly([(23,29),(26,29),(24,37),(20,36)]),g.poly([(27,29),(30,29),(33,36),(29,37)])): line(g,q);g.fill(q,'P')
    k=g.rect(24,26,5,4,1);line(g,k);g.fill(k,'P')
    daisy(g,37,36)
    return g
