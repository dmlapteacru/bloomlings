from easter_kit import *
PAL=dict(S='#8FE3FF',N='#1C78D6',G='#4DBB3C',D='#0B5C4A',B='#8E4B22',Y='#D9F02E',V='#9A5FE8')
LO=['.......K.......','......KWK......','..KK.KWWWK.KK..','.KWWKKWWWKKWWK.','.KWWWKWWWKWWWK.','KKKWWKWWWKWWKKK','KWWKWWKWKWWKWWK','KWWWKWWWWWKWWWK','.KWWWWYYYWWWWK.','..KKWWWWWWWKK..','....KKKKKKK....']
def garland(g,x,y,n,c,out=False):
    """a hanging bough of n leaf pairs, 4 wide"""
    m=g.rect(x+1,y+n*4,2,2)
    for k in range(n): m|=g.rect(x,y+k*4,4,3)|g.rect(x+1,y+k*4+3,2,1)
    if out: line(g,m)
    g.fill(m,c)
def draw():
    g=A(43,43,'S')
    g.fill(cloud(g,31,6,11,7),'W')
    # far bank
    h=E(4,17,26,20,2.2)|E(22,14,32,24,2.2);line(g,h,only=lambda p:p[0]>31);g.fill(h,'D')
    w=g.rect(-1,25,46,22);line(g,w);g.fill(w,'N')
    for x,y,k in ((14,29,8),(33,26,7)): g.fill(g.rect(x,y,k,2),'S')
    # the trunk and the near bank
    t=g.poly([(3,0),(10,0),(9.5,12),(10,25),(14,34),(-1,34),(3,25),(3.5,12)]);line(g,t,only=lambda p:p[0]>5 or p[1]>21);g.fill(t,'B');g.fill(E(5,17,4,5,2.2),'K')
    b=E(-16,31,36,30,2.4)|E(-8,40,48,30,2.4);line(g,b);g.fill(b,'G')
    # the willow: its crown and its hanging boughs
    for x,y,n in ((-1,10,3),(15,9,3),(22,9,2),(28,6,2)): garland(g,x,y,n,'G')
    c=E(-9,-10,22,21)|E(6,-12,18,24)|E(16,-12,16,22)|E(23,-11,11,17);g.fill(c,'G')
    for x,y,n in ((1,3,3),(6,2,2),(12,3,4),(18,2,5),(24,3,3),(29,2,2)): garland(g,x,y,n,'Y')
    # the eggs
    q=pegg(g,2,30,9,12,'V');g.fill(zig(q,34,3,6,1,2),'W')
    q=pegg(g,12,33,8,10,'Y');g.fill(g.rect(12,37,8,2)&q,'V')
    # the water lily
    l=E(23,35,19,5,2.2);line(g,l);g.fill(l,'G');g.map(25,27,LO)
    return g
