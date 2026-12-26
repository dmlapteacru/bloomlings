from easter_kit import *
PAL=dict(S='#8FDCFF',G='#5CC43A',D='#0B5C4A',O='#FF8A1E',B='#8E4B22',Y='#FFD31A',P='#FF8FC0')
def draw():
    g=A(40,42,'S')
    g.fill(cloud(g,2,1,13,6),'W')
    h=E(-14,8,34,30,2.2)|E(14,12,40,40,2);line(g,h);g.fill(h,'D')
    picket(g,0,10,5,7)
    g.fill(E(16,24,44,40,2),'G')
    # the bed with its carrots
    b=E(-15,26,32,30,2.6);line(g,b);g.fill(b,'B')
    for x in (0,8): carrot(g,x,25,13,w=7)
    # the bunny
    ears(g,[(20,0,6,12,-1),(32,0,6,12,1)])
    b=E(17,18,23,24,3);body(g,b,'W')
    m=body(g,E(18,8,21,14,2.5),'W','S');face(g,28,12,20,4,5,7)
    # the basket and its eggs
    for x,c,k in ((21,'P','W'),(29,'Y','O')):
        q=pegg(g,x,23,7,11,c);g.fill(zig(q,26,3,4,1,x),k)
    basket(g,20,30,17,10,'O','B')
    for x in (16,35): body(g,E(x,28,6,6),'W')
    return g
