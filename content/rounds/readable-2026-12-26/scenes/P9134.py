from summer_kit import *
def draw():
    g=A(47,48,'V')
    g.fill(disc(12,3,3.6)-disc(14,1.8,3.2),'Y')
    for x,y in ((33,1),(41,3),(22,1)): g.fill(g.rect(x,y,2,2),'W')
    a=g.poly([(3,18),(8,13),(39,13),(44,18),(44,44),(3,44)]);line(g,a);g.fill(a,'N')
    for x in (0,37): speaker(g,x,20,10,22,'P','N','K')
    # the drums
    beam(g,(34.5,19),(34.5,30),.6,'K',False);m=E(30,17,10,3,2.2);line(g,m);g.fill(m,'Y')
    m=g.rect(25,21,8,8);line(g,m);g.fill(m,'P');g.fill(g.rect(25,21,8,2),'W')
    m=E(23,27,15,15,2.1);line(g,m);g.fill(m,'R');g.fill(E(25,29,11,11,2.1),'W');star(g,26,30,9,9,'Y',out=False)
    # the guitar
    pic(g,11,15,GUITAR)
    # the bulbs
    P=bez((-1,3),(12,15),(23.5,7))+bez((23.5,7),(35,15),(48,3));rope(g,P)
    for x,y,c in ((1,7,'P'),(8,10,'Y'),(21,8,'R'),(27,10,'P'),(34,10,'Y'),(41,7,'G')): bulb(g,x,y,c,5,5)
    # the floor, the lawn
    for y,h,c in ((42,2,'O'),(45,4,'G')): m=g.rect(0,y,47,h);line(g,m);g.fill(m,c)
    return g
