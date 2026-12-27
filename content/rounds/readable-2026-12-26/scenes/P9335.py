from easter_kit import *
PAL=dict(S='#7FD6FF',G='#2FA04A',O='#F28A2E',B='#8E4B22',Y='#FFD65C',P='#FF8FC0',V='#8A4FE0')
def draw():
    g=A(46,46,'Y')
    # the window
    w=g.rect(34,-2,16,22);line(g,w);g.fill(w,'B');g.fill(g.rect(36,-2,4,9)|g.rect(42,-2,5,9)|g.rect(36,9,4,9)|g.rect(42,9,5,9),'S')
    bunting(g,[1,8,15],1,['P','S','V'],5,5,1)
    # flowers behind the egg
    tulip(g,1,11,'P','P',9,'G','v');tulip(g,10,12,'P','P',10,'G','v')
    # the bunny
    ears(g,[(22,5,6,13,-1),(32,5,6,13,3)])
    body(g,E(19,27,23,16,2.4),'W','S')
    m=body(g,E(19,14,21,16,2.5),'W','S');face(g,28,19,20,4,5,7)
    # the table
    t=g.rect(-1,37,50,12);line(g,t);g.fill(t,'O');g.fill(g.rect(0,43,46,3),'B')
    # the egg
    q=pegg(g,1,21,16,21,'V',None);g.fill(zig(q,28,3,6,2,1),'Y');g.fill(zig(q,35,3,6,2,1),'W');g.fill(g.rect(5,24,2,2),'W')
    # the brush and the paw
    b=g.rect(20,32,14,2);line(g,b);g.fill(b,'O');b=g.rect(15,31,5,4,1);line(g,b);g.fill(b,'P')
    body(g,E(24,30,6,6),'W')
    # the paints
    for x,c in ((19,'P'),(28,'S'),(37,'Y')):
        j=g.rect(x,37,7,8)-{(x,44),(x+6,44)};line(g,j);g.fill(j,'W');g.fill(g.rect(x,37,7,3)|g.rect(x+4,40,2,2),c)
    return g
