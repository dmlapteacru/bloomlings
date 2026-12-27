from easter_kit import *
PAL=dict(S='#7FD6FF',G='#4DBB3C',B='#8E4B22',Y='#FFD31A',O='#F58A1F',P='#FFA6D0',R='#DB2F72')
def hang(g,x,y,w,h,c,sh=None,rope='Y'):
    r=g.rect(x+w//2-1,6,2,y-6);line(g,r);g.fill(r,rope);return pegg(g,x,y,w,h,c,sh)
def draw():
    g=A(43,44,'S')
    m=E(-10,31,40,30,2.3)|E(16,29,40,30,2.3);g.fill(m,'G')
    # the trunk
    t=g.poly([(15,10),(28,10),(25.5,21),(25.5,30),(30,42),(13,42),(17.5,30),(17.5,21)]);line(g,t);g.fill(t,'B')
    g.fill(g.rect(19,18,2,14)|g.rect(22,24,2,10)|g.rect(18,35,2,5),'O')
    # the eggs
    q=hang(g,1,19,8,10,'Y');g.fill(zig(q,23,2,4,1,1),'R')
    q=hang(g,8,25,8,10,'P') if 0 else hang(g,9,24,7,9,'P');g.fill(g.rect(9,28,8,2)&q,'W')
    q=hang(g,34,19,8,10,'R');g.fill(g.rect(34,23,8,3)&q,'W')
    q=hang(g,27,24,7,9,'O');g.fill(g.rect(27,28,8,2)&q,'Y')
    # the crown: two rows of round masses, each with its shade
    m=g.rect(-2,-2,49,14)
    for x,y in ((-5,5),(5,7),(14,4),(24,7),(34,5)): m|=E(x,y,12,10,2.2)
    line(g,m);g.fill(m,'P');g.fill({p for p in m if (p[0]+1,p[1]+2) not in m},'R')
    u=g.rect(0,-2,43,5)
    for x,y in ((-3,-3),(9,-1),(20,-3),(31,-1)): u|=E(x,y,13,9,2.2)
    g.fill({p for p in m if p not in u and p[1]>4 and ((p[0],p[1]-1) in u or (p[0],p[1]-2) in u)},'R')
    for x,y in ((2,0),(14,2),(25,-1),(36,1),(6,10),(18,8),(36,9)): bloom(g,x,y)
    daisy(g,2,34);tulip(g,34,33,'R','R',3,'G',False)
    return g
