from summer_kit import *
def draw():
    g=A(45,45,'N')
    g.fill(g.rect(0,9,3,26),'B');g.fill(g.rect(3,9,1,26),'K')
    awn(g,-1,9,'RWRWRWRWR',0,5,0,{},2)
    # the ducks on their shelf
    for x in (4,14,24): pic(g,x,14,DUCK)
    g.fill(g.rect(4,25,41,2),'S');g.fill(g.rect(4,24,41,1)|g.rect(4,27,41,1),'K')
    # the rings
    for x,c in ((4,'W'),(13,'P'),(22,'Y')):
        o,i,l=ring_(g,x,28,8,6,c);g.fill(l,'K')
    # the counter
    g.fill(g.rect(0,34,45,3),'O');g.fill(g.rect(0,33,45,1)|g.rect(0,37,45,1),'K')
    stripes(g,g.rect(0,38,45,7),'RWRWRWRWR',5,0)
    star(g,16,33,13,13,'Y','O')
    # the bear
    for x in (31,40): body(g,E(x,12,5,5),'O')
    body(g,E(32,24,12,13,2.5),'O');g.fill(E(35,27,6,7),'Y')
    body(g,E(31,14,14,11,2.5),'O','B',k=1);g.fill(E(35,19,6,5),'Y')
    eyes(g,33,41,17,2,2);g.fill(g.rect(37,19,2,1)|g.rect(36,22,4,1),'K')
    for x in (30,42): body(g,E(x,27,4,6),'O')
    for x in (31,39): body(g,E(x,33,6,5),'O')
    return g
