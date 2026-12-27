from valentine_kit import *
from lib import *
PAL=dict(O='#FFB489',V='#8F7BE8',B='#8A4524',P='#FF7FB8',R='#D91848',Y='#FFD93A',S='#A6E4FF')
def draw():
    g=A(44,44,'O')
    # the window
    g.fill(g.rect(0,0,14,17),'W');g.fill(g.rect(2,2,4,5)|g.rect(8,2,4,5)|g.rect(2,9,4,8)|g.rect(8,9,4,8),'V')
    # stars on a cord
    for x in range(14,44): g.fill({(x,round(2.4*(1-((x-29)/15)**2)))},'K')
    for x,y in ((15,3),(25,4),(35,3)): star7(g,x,y,'Y')
    # the picture of a heart
    f=g.rect(17,12,12,10);line(g,f);g.fill(f,'Y');g.fill(g.rect(18,13,10,8),'W');g.fill(hm(19,14,8),'R')
    # the rug, the night table and the lamp
    g.fill(g.rect(0,38,44,6),'P')
    n=g.rect(1,30,13,11);line(g,n);g.fill(n,'B');q=g.rect(0,28,16,2);line(g,q);g.fill(q,'B');g.fill(g.rect(3,34,10,1),'K');g.fill(g.rect(7,36,3,2),'Y')
    s=g.rect(7,23,3,4)|g.rect(5,26,7,2);line(g,s);g.fill(s,'Y')
    l=g.poly([(5,13),(12,13),(15,23),(2,23)]);line(g,l);g.fill(l,'W');g.fill({p for p in l if (p[0]+3,p[1]) not in l},'S');g.fill({p for p in l if p[1]>=21},'P')
    # the bed: headboard, pillow, blanket, the heart cushion
    h=E(29,13,20,36,2.4)|g.rect(24,27,21,17);line(g,h);g.fill(h,'B');g.fill(hm(34,16,7),'P')
    p=E(22,23,21,14,2.7);line(g,p);g.fill(p,'W');g.fill({q for q in p if (q[0]+2,q[1]+1) not in p},'S')
    b=g.rect(15,36,30,9);line(g,b,only=lambda p:p[1]<36);g.fill(b,'P');g.fill(g.rect(26,36,18,3),'W')
    hrt(g,27,26,13,'P','R','W')
    # a gift on the blanket
    t=g.rect(16,35,9,7);line(g,t);g.fill(t,'R');g.fill(g.rect(19,35,3,7),'Y')
    bow(g,15,30,11,'Y')
    return g
