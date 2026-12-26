from lib import *
def draw():
    g=A(38,38,'S')
    g.fill(g.rect(0,17,38,8),'N')
    g.fill(E(-5,10,12,14)|E(31,10,12,14)|g.rect(0,24,38,14),'G')
    f=lambda w:{p for p in E(19-w//2,2,w,24,2) if p[1]<13}
    u=f(34);line(g,u);g.fill(u,'P');g.fill(f(22),'W');g.fill(f(10),'P');g.fill({p for p in u if p[1]>=11 and not(p in f(22) and p not in f(10))},'R')
    g.fill(g.rect(18,14,2,8),'O');g.fill(g.rect(17,14,1,8)|g.rect(20,14,1,8),'K')
    for x,s in ((1,1),(37,-1)):
        q=lambda a,b,w,h:g.rect(x+a if s>0 else x-a-w,b,w,h)
        m=q(0,18,3,18)|q(3,28,8,3)|q(9,31,2,5)|q(3,26,7,2);line(g,m);g.fill(m,'Y');g.fill(q(3,30,8,1)|q(2,18,1,8),'O');g.fill(q(3,26,7,2),'P')
    g.fill(g.rect(18,26,2,10),'O');g.fill(g.rect(17,26,1,10)|g.rect(20,26,1,10),'K')
    t=g.rect(9,22,20,3,1);line(g,t);g.fill(t,'W');b=g.rect(14,35,10,2);line(g,b);g.fill(b,'O')
    for x,c in ((11,'R'),(23,'O')):
        b=g.rect(x,16,4,5);line(g,b);g.fill(b,c);g.fill(g.rect(x,16,4,1),'W')
    return g
