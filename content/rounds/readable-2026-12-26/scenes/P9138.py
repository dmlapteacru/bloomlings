from summer_kit import *
def draw():
    g=A(45,45,'N')
    g.fill(g.rect(0,8,2,26),'B');g.fill(g.rect(2,8,1,26),'K')
    awn(g,-1,9,'RWRWRWRWR',0,5,0,{},2)
    # the ducks on their shelf
    g.fill(g.rect(3,22,42,2),'O');g.fill(g.rect(3,21,42,1)|g.rect(3,24,42,1),'K')
    for x in (3,13,23): pic(g,x,12,DUCK)
    # the rings
    for x,c in ((3,'S'),(13,'P'),(22,'Y')): m=E(x,24,9,8,2.2);line(g,m,only=lambda p:p[1]>24);g.fill(m-{p for p in m if p[1]<25},c);g.fill(E(x+2,26,5,4,2.2),'N')
    # the counter
    g.fill(g.rect(0,32,45,3),'O');g.fill(g.rect(0,31,45,1)|g.rect(0,35,45,1),'K')
    stripes(g,g.rect(0,36,45,9),'RWRWRWRWR',5,0)
    pic(g,16,32,STAR13,dict(E='O'))
    # the bear
    for x in (32,40): body(g,E(x,11,5,5),'O');g.fill(g.rect(x+1+(x>35),13,2,2),'Y')
    body(g,E(33,22,11,12,2.5),'O');g.fill(E(35,26,7,6),'Y')
    body(g,E(32,13,13,11,2.5),'O');g.fill(E(35,18,7,5),'Y')
    eyes(g,34,41,16,2,3);g.fill(g.rect(37,18,3,1)|{(38,19)},'K');smile(g,36,20,5);g.fill(g.rect(33,19,2,2)|g.rect(42,19,2,2),'P')
    pic(g,36,24,BOW5,dict(C='R'))
    for x in (31,42): body(g,E(x,26,4,6),'O')
    for x in (32,39): body(g,E(x,31,6,5),'O');g.fill(g.rect(x+2,33,2,2),'Y')
    return g
