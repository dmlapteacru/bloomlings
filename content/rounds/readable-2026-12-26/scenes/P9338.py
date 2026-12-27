from easter_kit import *
PAL=dict(S='#8FE3FF',N='#1C78D6',G='#4DBB3C',B='#8E4B22',Y='#FFD31A',O='#F58A1F',P='#FF9CC8')
def draw():
    g=A(43,43,'S')
    g.fill(E(16,16,40,20,2.3),'G')
    w=g.rect(-1,25,46,20);line(g,w);g.fill(w,'N')
    g.fill(g.rect(12,27,5,2)|g.rect(33,27,7,2),'S')
    # trunk and bough
    t=g.poly([(0,0),(6,0),(6,14),(14,17),(37,16),(37,20.5),(14,22),(7,21),(9,27),(0,27)]);line(g,t);g.fill(t,'B');g.fill(g.rect(2,16,2,8)|g.rect(8,18,9,1)|g.rect(8,19,7,1),'O')
    m=E(-7,-7,17,14)|E(-9,2,14,12);line(g,m);g.fill(m,'G')
    for x,y in ((1,1),(5,3),(0,8)): g.fill(g.rect(x,y,2,2),'P')
    # the eggs
    q=pegg(g,11,2,9,13,'N');g.fill(g.rect(11,6,9,2)&q,'W')
    q=pegg(g,29,2,9,13,'Y');g.fill(zig(q,6,2,4,1,29),'P')
    q=pegg(g,19,1,11,14,'P');g.fill(zig(q,4,3,6,1,19),'W')
    # the nest
    n=cut(E(7,1,34,18,2.6),lambda i,j:j>=12)|g.rect(6,10,36,4,1);line(g,n);g.fill(n,'O')
    g.fill({p for p in n if (p[0]+1,p[1]+2) not in n},'B')
    for x,y,k in ((9,12,6),(19,12,6),(30,12,6),(14,15,6),(26,15,6)): g.fill(g.rect(x,y,k,1),'B')
    # the duck
    b=E(22,30,19,10,2.4)|g.poly([(32,35),(41.5,28),(41,37)]);h=E(19,22,12,12,2.3);k=g.rect(16,28,4,3,1);line(g,k);g.fill(k,'O')
    line(g,b|h);g.fill(b|h,'W');g.fill({p for p in b if (p[0]+1,p[1]+2) not in b},'S')
    eye2(g,22,26,3,4);g.fill(g.rect(24,31,3,2),'P')
    w=E(29,31,10,6,2.3);line(g,w,only=lambda p:p[1]>34 or p[0]<30);g.fill(w,'W')
    # the duckling
    b=E(5,33,10,7,2.3)|g.poly([(10,36),(16,31),(15,38)]);h=E(4,28,8,8,2.3);k=g.rect(1,31,3,3,0)|{(1,32)};line(g,k);g.fill(k,'O')
    line(g,b|h);g.fill(b|h,'Y');g.fill({p for p in b if (p[0]+1,p[1]+2) not in b},'O');eyes(g,6,6,30,2,3)
    # the near bank
    b=E(-6,39,34,20,2.3)|E(16,41,40,20,2.3);line(g,b);g.fill(b,'G')
    return g
