from valentine_kit import *
from lib import *
PAL=dict(T='#FFC98F',B='#93491F',S='#6FCBFF',G='#3FA63A',P='#FF86BC',M='#8E1550')
def draw():
    g=A(38,36,'T')
    # the window
    g.fill(g.rect(31,0,7,22),'S');g.fill(g.rect(29,0,2,22)|g.rect(29,20,9,2)|g.rect(31,7,7,2),'W')
    # the table
    g.fill(g.rect(0,32,38,4),'B');g.fill(g.rect(0,31,38,1),'K')
    # strings, balloons
    for P in ([(9,17),(11,21),(17,26)],[(24,15),(24,20),(18,26)]):
        for a,b in zip(P,P[1:]):
            for k in range(41): t=k/40;g.fill({(int(a[0]+(b[0]-a[0])*t+.5),int(a[1]+(b[1]-a[1])*t+.5))},'K')
    hrt(g,2,4,14,'P','R',k=2);hrt(g,14,1,16,'R','M',k=2,h=14);hrt(g,11,10,13,'W','S',None,k=2)
    g.fill(g.rect(17,22,1,5),'K')
    # the gift that holds them
    b=g.rect(12,29,11,8);line(g,b);g.fill(b,'P');g.fill(g.rect(16,31,3,6),'W')
    bow(g,10,25,15,'R','M')
    # a letter; a flower in a vase
    e=g.rect(0,26,8,8);line(g,e);g.fill(e,'W');g.fill(hm(1,27,6),'R')
    v=E(28,28,8,7)|g.rect(30,26,4,3);line(g,v);g.fill(v,'S');dots(g,{(29,30),(29,31),(30,30)},'W')
    pix(g,27,23,['GGG....GGG','GGGG..GGGG','.GGGGGGGG.','...GGGG...'],'K')
    blossom(g,27,14,'P','R','K',big=True)
    return g
