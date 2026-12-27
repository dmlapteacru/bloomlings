from summer_kit import *
def draw():
    g=A(42,42,'S')
    cloud(g,27,3,13,6)
    body(g,E(14,15,42,20),'D')
    m=g.rect(0,22,42,20);line(g,m);g.fill(m,'G')
    # the tree
    t=g.poly([(4,8),(10,8),(10,20),(12,29),(1,29),(4,20)]);line(g,t);g.fill(t,'B')
    for a in ((-7,-6,20,15),(9,-7,17,15),(-3,3,13,10)): body(g,E(*a),'G','D',k=2)
    for x,y in ((1,2),(12,1),(19,1),(3,8)): m=E(x,y,4,4,2.2);line(g,m);g.fill(m,'R')
    # the rug
    m=g.poly([(7,34),(38,34),(41,40),(3,40)]);line(g,m);stripes(g,m,'RW',5,1,-.5)
    # the basket: what is in it, the handle, the wicker, the cloth
    h=E(13,9,20,28,2.2)-E(16,12,14,22,2.2);h={p for p in h if p[1]<24};line(g,h);g.fill(h,'O')
    m=E(23,15,7,10);line(g,m);g.fill(m,'B')
    m=E(17,16,7,8);line(g,m);g.fill(m,'R');g.fill(g.rect(18,18,2,2),'W');g.fill(g.rect(20,14,3,2),'G')
    b=g.poly([(12,23),(34,23),(31.5,37),(14.5,37)]);line(g,b);g.fill(b,'O')
    for y in (27,32): g.fill({p for p in b if y<=p[1]<y+2},'B')
    c=g.poly([(11,22),(29,22),(20,32)]);line(g,c);g.fill(c,'R');g.fill(g.poly([(15,22),(25,22),(20,28)]),'W')
    # the flask
    m=g.rect(35,20,6,16,1);line(g,m);g.fill(m,'N');g.fill(g.rect(35,25,6,3),'S');m=g.rect(36,16,4,4);line(g,m);g.fill(m,'W')
    # an apple on the rug
    m=E(1,30,8,8);line(g,m);g.fill(m,'R');g.fill(g.rect(3,32,2,2),'W');g.fill(g.rect(5,28,3,2),'G')
    return g
