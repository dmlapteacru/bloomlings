from easter_kit import *
PAL=dict(S='#7FD6FF',G='#6CCB3A',D='#0B5C4A',O='#F2A04A',B='#8E4B22',Y='#FFD31A',P='#FF8FC0')
def draw():
    g=A(40,41,'S')
    g.fill(cloud(g,24,1,13,6),'W')
    # the tree, the hill with its burrow
    t=g.rect(1,6,4,14);line(g,t);g.fill(t,'B')
    h=E(-6,8,52,60,2.2);line(g,h);g.fill(h,'G')
    m=E(-6,-7,15,15)|E(3,-8,12,12);line(g,m);g.fill(m,'D')
    for x,y in ((1,1),(8,-1)): g.fill(g.rect(x,y,3,2),'G')
    bloom(g,17,9);bloom(g,29,11)
    b=E(1,15,38,50,2.2);g.fill(b,'O')
    r=set()
    for i,j in b:
        t=(0,1,2,2,1,0)[i%6]
        if (i,j-2-t) not in b: r.add((i,j))
    g.fill(r,'D');g.fill({(i,j) for i,j in b-r if (i,j-1) in r},'K')
    # the door in its frame
    f=E(11,18,18,44,2.5);f={p for p in f if p[1]<39};line(g,f);g.fill(f,'B')
    d=E(14,21,12,36,2.5);d={p for p in d if p[1]<39};line(g,d);g.fill(d,'D')
    w=E(15,24,10,9,2.4);line(g,w);g.fill(w,'S')
    g.fill(g.rect(17,25,2,4)|g.rect(21,25,2,4)|(E(16,28,8,7,2.4)&w),'W');g.fill(g.rect(18,29,1,2)|g.rect(21,29,1,2),'K');g.fill(g.rect(19,31,2,1),'P');g.keep|={(19,31),(20,31)}
    g.fill(g.rect(23,35,2,2),'Y')
    # the lantern
    g.fill(g.rect(33,18,1,4),'K');l=g.rect(31,23,6,7,1);line(g,l);g.fill(l,'Y');g.fill(g.rect(31,23,6,1)|g.rect(32,22,4,1),'K');g.fill(g.rect(33,25,2,3),'W')
    # the ground
    r=g.rect(-1,38,42,5);line(g,r);g.fill(r,'G')
    for x in (15,21): g.fill(g.rect(x,39,4,2),'W')
    # the eggs, a daisy
    q=pegg(g,1,27,8,11,'P');g.fill(zig(q,30,3,4,1,1),'W')
    q=pegg(g,7,30,7,9,'Y');g.fill(g.rect(7,34,7,2)&q,'P')
    daisy(g,31,33)
    return g
