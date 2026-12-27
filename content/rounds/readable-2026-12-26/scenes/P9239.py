from valentine_kit import *
from lib import *
PAL=dict(V='#9A7BFF',P='#FF9ACB',O='#F5953A',Y='#FFE46B',N='#2743A6',B='#8A4322',G='#58B036')
def draw():
    g=A(41,41,'V')
    # the evening sky, the sun going down
    g.fill(g.rect(0,14,41,12),'P');g.fill(E(15,13,14,14),'Y')
    # the town
    t=g.rect(5,20,9,20)|g.rect(12,22,16,20)|g.rect(28,18,6,20)|g.poly([(27,18),(35,18),(31,12.5)])|g.rect(33,21,9,20);g.fill(t,'N')
    for x,y in ((30,19),(18,23)): g.fill(g.rect(x,y,2,2),'Y')
    # the garland of hearts
    for x in range(8,38): g.fill({(x,1+round(4*(1-((x-23)/15)**2)))},'K')
    for x,y in ((11,5),(20,7),(29,5)): hrt(g,x,y,7,'Y','O',None,k=1)
    # the railing
    r=g.rect(-1,25,43,3);line(g,r);g.fill(r,'O')
    for x in (20,30):
        b=g.rect(x-1,29,3,9)|g.rect(x-2,32,5,4);line(g,b);g.fill(b,'O')
    r=g.rect(-1,38,43,4);line(g,r);g.fill(r,'O')
    p=g.rect(38,-1,4,43);line(g,p);g.fill(p,'B')
    # the post with ivy
    p=g.rect(-1,-1,5,43);line(g,p);g.fill(p,'B')
    m=E(-5,-5,14,12)|E(-6,3,11,8);line(g,m);g.fill(m,'G')
    # a pot of flowers
    v=g.poly([(4,31),(14,31),(13,41),(5,41)]);line(g,v);g.fill(v,'W');g.fill(hm(6,34,6),'P')
    m=E(1,17,16,14)|g.rect(3,28,12,3);line(g,m);g.fill(m,'G')
    blossom(g,2,19,'P','Y');blossom(g,10,20,'W','Y')
    return g
