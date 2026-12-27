from easter_kit import *
PAL=dict(G='#3FAE3C',D='#0B5C4A',L='#DDF58A',O='#F58A1F',P='#FF8FC0',V='#8A4FE0',Y='#FFD31A')
def draw():
    g=A(43,43,'D')
    for x in (0,40): g.fill(g.rect(x,6,3,30),'Y')
    g.fill(g.rect(3,6,1,30)|g.rect(39,6,1,30),'K')
    # Sprig behind his counter
    sprig(g,9,3)
    g.fill(g.rect(35,7,3,2),'G')
    # the pot of tulips
    tulip(g,0,12,'P','P',6,'G',False);tulip(g,6,15,'V','V',5,'G',False)
    g.fill(g.rect(1,20,5,3),'G')
    p=g.poly([(.5,23),(12.5,23),(11,33),(2,33)]);line(g,p);g.fill(p,'W');g.fill(cut(p,lambda i,j:j in (26,27,28)),'P')
    # the counter
    c=g.rect(-1,32,46,12);line(g,c);g.fill(c,'O');g.fill(g.rect(0,32,43,3),'Y');g.fill(g.rect(0,35,43,1),'K');g.fill(g.rect(8,36,1,8)|g.rect(20,36,1,8),'K')
    # the board with the egg
    b=g.rect(25,31,13,13,1);line(g,b);g.fill(b,'W');q=pegg(g,28,33,7,8,'V');g.fill(g.rect(28,36,7,2)&q,'P')
    awn(g,0,5,'PWPWPWP',1,6,3,{},3)
    return g
