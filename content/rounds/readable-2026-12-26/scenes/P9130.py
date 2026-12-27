from summer_kit import *
def draw():
    g=A(37,38,'S')
    cloud(g,12,1,11,5)
    # the sea, an island with a palm, a small boat
    g.fill(g.rect(0,13,37,14),'N');g.fill(g.rect(0,12,37,1),'K')
    m={p for p in E(20,9,16,10,2.2) if p[1]<14};line(g,m);g.fill(m,'Y')
    beam(g,(28,11),(29,5),1,'O')
    leaf(g,(29,4),(33,1),(35,8),1.7,.6,'G');leaf(g,(29,4),(25,1),(23,8),1.7,.6,'G')
    for m,c in ((g.poly([(6,3),(6,12),(1.5,12)]),'W'),(g.poly([(8,4),(12,12),(8,12)]),'P'),(g.poly([(1,13.5),(13,13.5),(11,17),(3,17)]),'R')): line(g,m);g.fill(m,c)
    wave(g,14,16,8,'S')
    # the foam, the sand
    s={(x,y) for x in range(37) for y in range(38) if y>=23-x*.2+1.5*math.sin(x/3.6)};
    g.fill({(x,y-1-k) for x,y in s for k in range(3)},'W');g.fill(s,'Y')
    # the shell, the starfish, the snail's shell
    pic(g,1,22,SCALLOP,dict(C='P',D='R',E='R'))
    starfish(g,27.5,23.5,8.4,'O');eyes(g,24,29,20,2,3);smile(g,25,24,5);g.fill(g.rect(22,23,2,1)|g.rect(31,23,2,1),'P')
    pic(g,23,28,SNAIL,dict(C='W',I='P'))
    return g
