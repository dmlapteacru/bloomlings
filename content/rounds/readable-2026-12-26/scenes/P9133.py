from summer_kit import *
def draw():
    g=A(42,42,'S')
    cloud(g,12,1,13,6)
    # the hedge, the tree, the umbrella
    body(g,E(7,8,48,20),'G')
    tree(g,-6,-5,18,13,'G','O',3,7,3,7)
    beam(g,(34,6),(34,17),1,'O');panels(g,dome(34,9,8.6,8.5,0,1.3,5),'YWYWY')
    # the edge of the pool, the water
    g.fill(g.rect(0,15,42,3),'W');g.fill(g.rect(0,14,42,1)|g.rect(0,18,42,1),'K')
    for x in (7,17,27,37): g.fill(g.rect(x,15,1,3),'K')
    g.fill(g.rect(0,19,42,24),'N');wave(g,28,22,10,'S');wave(g,-1,23,8,'S');wave(g,22,40,10,'S')
    # the flamingo ring
    o=E(1,28,24,12,2.3);line(g,o);g.fill(o,'P');g.fill({p for p in o if (p[0],p[1]+3) not in o},'R');i=E(6,30,14,5,2.2);line(g,i);g.fill(i,'S')
    n=brush(g,bez((14,34),(5,28),(12,22)),(2.8,2.2,2.2))|E(10,17,10,8,2.3);line(g,n);g.fill(n,'P')
    b=g.rect(20,20,4,3)|g.rect(22,21,3,4);line(g,b);g.fill(b,'Y');g.fill(g.rect(22,23,3,2),'K');eyes(g,16,16,19,2,3)
    # the ball
    globe(g,34,33.5,6.6,'RWYWR',20)
    return g
