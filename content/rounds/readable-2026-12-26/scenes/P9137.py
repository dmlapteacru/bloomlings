from summer_kit import *
def draw():
    g=A(40,40,'S')
    cloud(g,1,0,12,6);cloud(g,31,1,12,6)
    g.fill(g.rect(0,15,40,11),'N');wave(g,0,18,5,'S');wave(g,35,20,6,'S')
    g.fill(g.rect(0,24,40,16),'W');g.fill(g.rect(0,26,40,14),'Y')
    # the flag
    g.fill(g.rect(19,0,1,9),'K');f=g.poly([(20,1),(29,3.5),(20,7)]);line(g,f);g.fill(f,'R')
    def tower(x,w,y,b,mer,top):
        m=g.rect(x,y,w,b-y)|g.rect(x-1,y,w+2,3)
        for a,k in mer: m|=g.rect(x-1+a,y-top,k,top)
        line(g,m);g.fill(m,'Y');g.fill({p for p in m if p[0]>=x+w-3 and p[1]>y+2}|{p for p in m if p[1]==y+2},'O');return m
    tower(14,12,11,30,((0,3),(5,4),(11,3)),3)
    w=g.rect(18,16,4,5)-{(18,16),(21,16)};line(g,w);g.fill(w,'B')
    tower(4,9,17,34,((0,3),(4,3),(8,3)),3);tower(27,9,17,34,((0,3),(4,3),(8,3)),3)
    for x,k in ((8,-1),(31,1)): g.fill(g.rect(x,8,1,6),'K');f=g.poly([(x+.5+k*.5,8),(x+.5+k*6.5,10.5),(x+.5+k*.5,13)]);line(g,f);g.fill(f,'P')
    for x in (7,30): w=g.rect(x,21,3,4);line(g,w);g.fill(w,'B')
    m=g.rect(12,27,16,9);line(g,m,only=lambda p:p[1]<27);g.fill(m,'Y')
    d={p for p in E(15,27,10,16,2.2) if p[1]<37};line(g,d);g.fill(d,'B');g.fill(g.rect(19,28,2,9),'O')
    # the bucket and the star
    b=g.poly([(1,31),(12,31),(10.6,40.5),(2.4,40.5)]);line(g,b);g.fill(b,'N');g.fill({p for p in b if p[1]<33},'S');g.fill({p for p in E(2,28,9,9)-E(3,29,7,7) if p[1]>32},'S')
    starfish(g,33.5,35.5,6.5,'R')
    return g
