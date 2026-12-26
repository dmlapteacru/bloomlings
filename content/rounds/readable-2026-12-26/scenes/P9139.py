from motifs import *
from lib import *
def draw():
    g=A(38,38,'S')
    cloud(g,2,3,12,6);cloud(g,28,2,12,5)
    m=g.poly([(9,17),(17,6),(20,4),(23,6),(32,17)]);line(g,m);g.fill(m,'N');g.fill({p for p in m if p[1]<8},'W')
    for a in ((-6,11,17,14),(26,11,18,14)): body(g,E(*a),'G')
    g.fill(g.rect(0,18,38,20),'N');g.fill(g.rect(0,18,38,1),'K')
    for x,y,w in ((3,21,8),(24,22,9),(1,34,8),(16,35,8)): g.fill(g.rect(x,y,w,1)|g.rect(x+2,y+1,w-3,1),'S')
    # the boat, seen a little from above: the rim, the inside with two seats, the hull
    h=g.poly([(1,26),(31,26),(27,34),(6,34)]);line(g,h);g.fill(h,'R');g.fill({p for p in h if p[1]>31},'W')
    r=E(0,21,32,8,2.6);line(g,r);g.fill(r,'W');i=E(2,22,28,5,2.6);g.fill(i,'B')
    for x in (9,19): g.fill(g.rect(x,22,4,5)&i,'O')
    # a little house on the shore
    body(g,g.rect(2,12,8,5),'W');body(g,g.poly([(1,12),(6,7),(11,12)]),'R');g.fill(g.rect(5,14,2,3),'B')
    # the pier
    p=g.rect(28,31,12,3);
    for x in (29,35): body(g,g.rect(x,26,3,12),'B')
    body(g,p,'O')
    return g
