from easter_kit import *
PAL=dict(S='#7FD6FF',G='#4DBB3C',B='#8E4B22',Y='#FFDC2E',O='#F58A1F',P='#FF9CC8',V='#8A4FE0')
def draw():
    g=A(45,44,'S')
    g.fill(cloud(g,35,3,16,8),'W')
    g.fill(E(-10,24,40,30,2.3)|E(20,20,40,34,2.3),'G')
    # the lemon tree's crown
    m=E(-7,-6,17,17)|E(3,-7,15,14)|E(-5,4,12,12);line(g,m);g.fill(m,'G')
    for x,y in ((1,2),(9,1),(1,10)): g.fill(g.rect(x,y,4,3)|g.rect(x+1,y-1,2,5),'Y')
    # the blanket
    b=g.poly([(6,36),(42,34),(50,46),(-3,46)]);line(g,b);g.fill(b,'P')
    g.fill({p for p in b if (p[0]+p[1]//2)%12 in (0,1,2)},'W')
    # the chick
    for x in (21,29): f=g.rect(x,38,6,2,1);line(g,f);g.fill(f,'O')
    m=body(g,E(17,13,23,25,2.4),'Y','O',k=2)
    w=E(18,26,7,9);line(g,w,only=lambda p:p[0]>18 and p[1]>26);g.fill(w,'Y')
    for x in (21,31): eye2(g,x,18,4,5)
    k=g.rect(26,22,5,4,1);g.fill(k,'O')
    g.fill(g.rect(18,23,4,2)|g.rect(34,23,4,2),'P')
    # the hat
    c=E(19,1,18,13,2.6);b=E(12,10,32,6,2.3)|E(11,12,8,5,2.2)|E(37,12,8,5,2.2);b={p for p in b if p[0]<44};line(g,b|c);g.fill(c|b,'O');g.fill(cut(c,lambda i,j:7<=j<=9),'V');g.fill({p for p in b if (p[0],p[1]+2) not in b},'B')
    g.fill(g.rect(22,4,2,2),'Y')
    # the basket
    h=E(1,17,15,18,2.2)-E(3,19,11,16,2.2);line(g,h);g.fill(h,'B')
    q=pegg(g,2,22,7,9,'P');g.fill(g.rect(2,25,7,2)&q,'W');q=pegg(g,8,22,7,9,'V')
    basket(g,0,28,17,10,'O','B')
    # a little cake
    c=g.rect(35,34,8,7);line(g,c);g.fill(c,'O');g.fill(g.rect(35,37,8,2),'B');t=E(34,31,10,5,2.5);line(g,t);g.fill(t,'W');k=g.rect(37,28,3,3);line(g,k);g.fill(k,'V')
    return g
