from easter_kit import *
PAL=dict(L='#B98CFF',G='#6CCB3A',D='#0B5C4A',O='#F2913A',B='#8E4B22',Y='#FFD83A',P='#FF9CC8')
def draw():
    g=A(39,39,'L')
    # the dawn: rays from the sun
    cx,cy=12,17
    for j in range(20):
        for i in range(39):
            a=math.degrees(math.atan2(cy-j-.5,i+.5-cx));k=int((a+12)//24)
            if k%2==0: g.a[j][i]='P'
    s=E(4,7,17,17,2.05);line(g,s);g.fill(s,'Y')
    # hills, the fence
    h=E(-16,14,38,30,2.2)|E(12,17,44,30,2.2);line(g,h);g.fill(h,'D')
    m=g.rect(-1,28,42,14);line(g,m);g.fill(m,'G')
    picket(g,2,18,3,9,gap=2);g.fill(g.rect(0,18,1,8),'D');g.fill(g.rect(0,25,17,1)&set(),'D')
    # the basket
    h=E(17,8,20,26,2.2)-E(19,10,16,24,2.2);line(g,h);g.fill(h,'B')
    q=pegg(g,20,14,7,12,'P');g.fill(zig(q,18,2,4,1,20),'W')
    q=pegg(g,28,14,7,12,'Y');g.fill(g.rect(28,18,7,2)&q,'P')
    basket(g,16,23,22,14,'O','B')
    # the bow
    for q in (g.poly([(25,28),(27,28),(26,34),(22,34)]),g.poly([(28,28),(30,28),(33,34),(29,34)]),E(20,24,7,6,2.4),E(29,24,7,6,2.4)) : line(g,q);g.fill(q,'P')
    k=g.rect(26,25,4,4,1);line(g,k);g.fill(k,'P')
    daisy(g,2,30);bloom(g,10,33,'P')
    return g
