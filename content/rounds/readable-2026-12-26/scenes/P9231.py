from valentine_kit import *
from lib import *
PAL=dict(B='#7E3F1E',N='#2B7FE0',S='#9BE3FF',P='#FF9CC8')
def draw():
    g=A(42,42,'S')
    cl(g,25,4,'L')
    # the far shore, the lake with its ripples, the meadow
    g.fill(E(6,13,14,14)|E(20,14,13,10)|E(31,12,16,12)|g.rect(0,17,42,3),'G')
    g.fill(g.rect(0,20,42,8),'G');g.fill(E(-12,19,54,10,3),'N');g.fill(g.rect(28,23,6,1)|g.rect(21,25,3,1),'S')
    g.fill(g.rect(0,27,42,15),'G')
    # the cherry tree: trunk, a bough, the crown with its blossoms
    t=g.poly([(0,6),(8,6),(6,13),(6,24),(8,32),(3,32),(0,37)])|g.poly([(5,15),(12,5),(19,5),(6,19)]);line(g,t,only=lambda p:p[1]<31);g.fill(t,'B')
    c=E(-6,-7,16,17)|E(5,-8,14,16)|E(15,-7,13,12);line(g,c);g.fill(c,'P')
    for x,y in ((1,1),(10,1),(19,-4)): blossom(g,x,y,'W','R')
    g.fill(g.rect(18,0,9,2),'P')
    # the cloth
    b=g.poly([(3,31),(39,31),(46,43),(-4,43)]);line(g,b,only=lambda p:p[0]>4);g.fill(b,'R')
    for k in (-1,0,1): g.fill({p for p in b if abs(p[0]+.5-(22+k*13*(1+(p[1]-31)*.045)))<1.1},'W')
    g.fill({p for p in b if p[1]>39 or (p[1]>31 and ((p[0]-2,p[1]) not in b or (p[0]+2,p[1]) not in b))},'R')
    # the basket
    h=E(6,13,14,18)-E(8,15,10,16);line(g,h);g.fill(h,'O')
    k=g.poly([(4,26),(21,26),(19.5,40),(5.5,40)]);line(g,k);g.fill(k,'O')
    for j in range(5):
        for i in range(-1,4): g.fill(g.rect(i*8+(2 if j%2 else 6),27+j*3,4,3)&k,'B')
    r=g.rect(3,24,19,2);line(g,r);g.fill(r,'O')
    n=g.poly([(7,24),(18,24),(18,30),(12.5,36),(7,30)]);line(g,n,only=lambda p:p[1]>23);g.fill(n,'W');g.fill(hm(9,26,7),'R')
    # the cake on its plate
    p=g.rect(24,38,11,2,1);line(g,p);g.fill(p,'W')
    m=g.rect(25,28,9,9);line(g,m);g.fill(m,'O');g.fill(g.rect(25,34,9,1),'W');g.fill(g.rect(25,28,9,4)|g.rect(26,32,2,1)|g.rect(30,32,2,1),'P')
    s=pix(g,26,21,['.GG.GG.','..GGG..','.RRRRR.','RRRRRRR','RRRRRRR','.RRRRR.','..RRR..'],'K');dots(g,{(27,24),(28,24),(27,25)},'W')
    # a glass of pink lemonade
    g.fill(g.rect(38,16,1,6)|g.rect(39,16,2,1),'R')
    q=g.poly([(36,22),(41,22),(41,36),(37,36)]);line(g,q);g.fill(q,'P');g.fill(g.rect(35,22,7,2)&q,'W')
    dots(g,{(37,27),(37,28),(37,29)},'W')
    return g
