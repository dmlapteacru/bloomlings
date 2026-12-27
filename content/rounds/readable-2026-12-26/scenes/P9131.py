from summer_kit import *
def draw():
    g=A(43,43,'S')
    cloud(g,9,2,13,6)
    g.fill(g.rect(0,17,43,14),'N');g.fill(g.rect(0,16,43,1),'K');wave(g,8,19,8,'S');wave(g,0,24,4,'S')
    # the pier and its rail
    for x in (9,17): m=g.rect(x,23,2,8);line(g,m);g.fill(m,'O')
    m=g.rect(6,25,16,2);line(g,m);g.fill(m,'O')
    g.fill(g.rect(0,31,43,12),'O');g.fill(g.rect(0,30,43,1),'K')
    for y in (34,38): g.fill(g.rect(0,y,43,1),'K')
    pic(g,11,17,GULL,only=lambda p:p[1]<25)
    # the lamp
    m=g.rect(3,13,2,27)|g.rect(1,38,6,3);line(g,m);g.fill(m,'V')
    m=E(1,3,6,10,2.6);line(g,m);g.fill(m,'Y');m=g.rect(1,2,6,2);line(g,m);g.fill(m,'V');g.fill(g.rect(2,6,1,3),'W')
    # the stall
    g.fill(g.rect(23,20,20,9),'V');g.fill(g.rect(22,20,1,23),'K')
    for x,c in ((25,'W'),(31,'P'),(37,'Y')):
        m=g.rect(x,24,5,4);line(g,m);g.fill(m,'O');m=E(x,20,5,5);line(g,m);g.fill(m,c)
    m=g.rect(23,33,20,10);line(g,m);g.fill(m,'P')
    m=g.rect(22,29,22,2)|{(x,y) for x in range(22,44) for y in range(31,37) if y<32.5+2.2*math.cos((x-24.5)*2*math.pi/7)+1.6};line(g,m);g.fill(m,'W')
    awn(g,14,5,'RWRWR',21,5,2,{},2)
    # the big cone on its roof
    m=g.poly([(26.5,8),(38.5,8),(32.5,19)]);line(g,m);g.fill(m,'O')
    m={p for p in E(25,0,15,15,2.2) if p[1]<8}|g.rect(26,8,4,3,1)|g.rect(31,8,4,4,1)|g.rect(36,8,3,2,0);line(g,m);g.fill(m,'P');g.fill(g.rect(28,2,2,3),'W')
    return g
