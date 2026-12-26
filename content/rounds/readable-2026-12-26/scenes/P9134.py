from summer_kit import *
def draw():
    g=A(47,47,'V')
    a=g.poly([(4,14),(10,8),(37,8),(43,14),(43,40),(4,40)]);line(g,a);g.fill(a,'N')
    for x in (1,36): speaker(g,x,18,10,22,'P','N',None,'Y')
    # the bulbs
    P=bez((-1,4),(12,14),(23.5,6))+bez((23.5,6),(35,14),(48,4));rope(g,P)
    for x,y,c in ((2,8,'Y'),(9,11,'P'),(16,10,'G'),(26,9,'R'),(33,11,'Y'),(40,9,'P')): bulb(g,x,y,c,5,5)
    # the drums
    for x,s in ((15,1),(29,-1)): beam(g,(x+1.5,23),(x+1.5,40),.6,'K',False)
    for x in (12,27): m=E(x,20,8,3,2.2);line(g,m);g.fill(m,'Y')
    for x in (15,24): m=g.rect(x,25,7,6);line(g,m);g.fill(m,'R');g.fill(g.rect(x,25,7,2),'W')
    m=E(15,28,16,14,2.1);line(g,m);g.fill(m,'R');i=E(17,30,12,10,2.1);line(g,i);g.fill(i,'W');star(g,19,30,8,8,'O',out=False)
    # the floor
    m=g.rect(0,40,47,3);line(g,m);g.fill(m,'O')
    m=g.rect(0,44,47,3);line(g,m);g.fill(m,'G')
    return g
