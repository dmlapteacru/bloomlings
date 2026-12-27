from valentine_kit import *
from lib import *
PAL=dict(P='#FF9CCB',M='#B0387E',R='#E6193C',B='#7E3D1C',O='#F39A3C',Y='#FFE04A',S='#9ADFFF')
def draw():
    g=A(42,42,'P')
    # the curtains' folds
    for x in (0,14,28,40): g.fill(g.rect(x,0,2,32),'M')
    # the table
    g.fill(g.rect(0,33,42,9),'W');g.fill(g.rect(0,32,42,1),'K')
    for k in range(6): g.fill(E(k*8-3,38,8,8),'P')
    # the stand: plate, stem
    s=g.rect(13,17,3,15);line(g,s);g.fill(s,'Y')
    p=g.rect(2,14,25,2)|g.rect(5,16,19,1);line(g,p);g.fill(p,'W')
    cupcake(g,4,3,'W','P','O','Y');cupcake(g,16,3,'P','M','B','O')
    cupcake(g,2,21,'P','M','B','O');cupcake(g,18,21,'W','P','O','Y')
    # the glass bell with a cake
    q=g.rect(28,29,14,3,1);line(g,q);g.fill(q,'Y')
    d=E(29,13,12,12,2.9)|g.rect(29,19,12,10);line(g,d);g.fill(d,'S')
    k=g.rect(33,9,4,3);line(g,k);g.fill(k,'Y')
    c=g.rect(31,22,8,7);line(g,c,only=lambda p:p[1]<29);g.fill(c,'R');g.fill(g.rect(31,22,8,3)|g.rect(32,25,2,1)|g.rect(36,25,2,1),'W');q=g.rect(33,19,4,2);line(g,q);g.fill(q,'R')
    dots(g,{(31,16),(31,17),(30,18),(30,19)},'W')
    # the bow on the cloth
    t=g.rect(16,38,3,5)|g.rect(22,38,3,5);line(g,t);g.fill(t,'R');bow(g,13,34,15,'R')
    return g
