from easter_kit import *
PAL=dict(S='#7FD6FF',G='#4DBB3C',B='#9A5226',Y='#FFE07A',P='#FF8FC0',R='#D6286B',V='#8A4FE0')
def draw():
    g=A(42,43,'S')
    g.fill(cloud(g,2,3,13,7),'W')
    t=E(-7,14,16,18,2.3)|E(3,18,15,18,2.3)|g.rect(0,24,16,16);g.fill(t,'G')
    t=E(37,19,12,22,2.3);g.fill(t,'G')
    # the chimney, the house's ears
    c=g.rect(35,9,5,12);line(g,c);g.fill(c,'B');c=g.rect(34,7,7,3);line(g,c);g.fill(c,'B')
    ears(g,[(18,1,6,14,-1),(29,1,6,14,1)])
    # walls and roof
    w=g.poly([(27,12),(39,23),(39,40),(16,40),(16,23)]);line(g,w);g.fill(w,'Y')
    r=g.poly([(27,8),(42,22.5),(42,28.5),(27,14),(12,28.5),(12,22.5)]);line(g,r);g.fill(r,'P');g.fill({p for p in r if (p[0],p[1]+2) not in r},'R')
    q=E(24,17,6,6,2.6);line(g,q);g.fill(q,'B');g.fill(g.rect(25,18,4,4,1),'S')
    # the door with its wreath
    d=E(18,26,11,14,3)|g.rect(18,32,11,8);line(g,d);g.fill(d,'B')
    q=E(19,28,9,9)-E(22,31,3,3);g.fill(q,'G');g.fill(g.rect(21,29,2,2)|g.rect(25,32,2,2),'Y');g.fill(g.rect(20,33,2,2)|g.rect(24,29,2,2),'P')
    # the window
    q=g.rect(32,26,5,6);line(g,q);g.fill(q,'S');g.fill(g.rect(32,28,5,2),'W')
    # the ground
    h=g.rect(0,40,42,3);line(g,h);g.fill(h,'G');bloom(g,15,38);bloom(g,28,38)
    # the bunny and an egg
    small_bunny(g,1,26,13,10,9,body_h=7,ew=2);q=pegg(g,4,37,7,6,'Y');g.fill(g.rect(4,39,7,2)&q,'R')
    q=pegg(g,33,34,7,8,'V');g.fill(g.rect(33,37,7,2)&q,'P')
    return g
