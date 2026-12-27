from lib import *
KEEP={(29,29),(32,29),(30,31)}
def draw():
    g=A(42,42,'G')
    g.fill(g.rect(4,11,34,31),'D')
    g.fill(g.rect(2,12,2,30)|g.rect(38,12,2,30),'B');g.fill(g.rect(1,12,1,30)|g.rect(40,12,1,30)|g.rect(4,12,1,30)|g.rect(37,12,1,30),'K')
    awn(g,2,7,'RWRWRWRWR',3,4,3,{})
    for y,h in ((26,2),(38,4)): g.fill(g.rect(5,y,32,h),'O');g.fill(g.rect(5,y-1,32,1),'K')
    g.fill(g.rect(5,28,32,1),'K')
    # pineapple
    cr=['..G...G..','G.GG.GG.G','GGGGGGGGG','.GGGGGGG.','..GGGGG..'];g.map(7,12,cr)
    b=E(7,16,9,9);line(g,b,only=lambda p:p[1]>=16);g.fill(b,'Y');g.fill({p for p in b if (p[0]+2,p[1]+2) not in b},'O')
    g.fill({(9,18),(10,19),(11,20),(12,19),(13,18),(10,21),(9,22),(12,21)},'O') if 0 else None
    # melon
    m=E(19,14,17,11);line(g,m);g.fill(m,'G')
    for x in (22,26,31):
        for y in range(14,25):
            o=(1 if y in(14,24) else 0)*(1 if x<26 else -1 if x>27 else 0);g.fill({(x+o,y),(x+1+o,y)}&m,'D')
    # grapes
    for r,(y,xs) in enumerate(((30,(6,11,16)),(34,(8,13)))):
        for x in xs:
            q=g.rect(x,y,4,4,1);line(g,q);g.fill(q,'V')
    g.fill(g.rect(11,28,4,2),'G')
    for x in (6,11,16): g.fill({(x+1,31),(x+1,30)},'W') if 0 else None
    # apples
    for x in (21,):
        q=E(x,31,7,7);line(g,q);g.fill(q,'R');g.fill(g.rect(x+1,33,1,2)|{(x+2,32)},'W');g.fill(g.rect(x+3,29,2,2),'G')
    # a slice
    s=lambda k:{(i,j) for j in range(30,38) for i in range(29,37) if ((i+.5-33)/(4.2-k*.1))**2+((j-29.5)/(8.4-k*1.9))**2<=1}
    q=s(0);line(g,q);g.fill(q,'G');g.fill(s(1),'R');sd={(31,31),(34,31),(32,33)};g.fill(sd,'K')
    # the stall fills the picture: its stripes, posts and counter reach the edges, so several colours are open from the start (crop)
    B=A(38,40,'G');B.a=[r[2:40] for r in g.a[2:42]];return B
