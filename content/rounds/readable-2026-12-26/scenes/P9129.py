from summer_kit import *
def draw():
    g=A(37,37,'S')
    cloud(g,1,2,13,6)
    cloud(g,29,2,15,7)
    body(g,E(-9,20,27,20),'D');body(g,E(12,22,38,20),'D')
    boards(g,23,18,3,9)
    m=E(-10,26,58,24);line(g,m);g.fill(m,'G')
    # the tail and its bows
    T,Bt,C,R,L=(29.5,1),(14.5,21.5),(24.7,7.6),(31.6,12.7),(17.8,2.5)
    rope(g,bez(Bt,(11,25),(7,18)),'K',.6);rope(g,bez((7,18),(4,13),(-1,16)),'K',.6)
    pic(g,7,18,BOW,dict(C='R'));pic(g,-1,11,BOW,dict(C='Y'))
    m=g.poly([T,R,Bt,L]);line(g,m)
    for P,c in (([T,C,L],'Y'),([T,R,C],'R'),([L,C,Bt],'P'),([C,R,Bt],'N')): g.fill(g.poly(P)&m,c)
    # the flowers
    for x,y,c in ((0,27,'W'),(13,28,'P'),(26,26,'W')): pic(g,x,y,F11,dict(C=c,M='Y'))
    return g
