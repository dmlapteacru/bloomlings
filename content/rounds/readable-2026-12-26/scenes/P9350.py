from easter_kit import *
PAL=dict(S='#8FE3FF',G='#5CC43A',D='#0B5C4A',O='#F0851E',Y='#FFD31A',V='#7A3FD0',L='#C79BFF')
def boot(g,x,y,h=13,w=9):
    m=g.rect(x,y,w,h+3)|E(x,y+h-3,w+6,9,2.5);m={p for p in m if p[1]<y+h+5};line(g,m);g.fill(m,'Y')
    g.fill({p for p in m if p[1]>=y+h+3},'O');g.fill({p for p in m if p[0]>=x+w-2 and p[1]<y+h-2},'O');g.fill(g.rect(x,y,w,3),'W');g.fill(g.rect(x,y+3,w,1),'K');return m
def draw():
    g=A(40,40,'S')
    h=E(-10,8,34,30,2.2)|E(12,2,44,40,2.3);line(g,h);g.fill(h,'D')
    picket(g,19,5,5,9,gap=2)
    m=g.rect(-1,27,42,20);line(g,m);g.fill(m,'G')
    # flowers behind the boots
    for x,y in ((4,7),(13,6)): flower(g,x,y,'L','Y',4)
    # the boots
    boot(g,7,16);boot(g,1,19)
    # the can: its handle, spout and body
    q=E(20,13,13,16,2.6)-E(22,15,9,14,2.6);line(g,q);g.fill(q,'L')
    q=g.poly([(30,35),(30,29),(34,20),(37.5,21.5),(34,34)]);line(g,q);g.fill(q,'V')
    q=g.poly([(31.5,18),(34,15.5),(40,19),(38.5,22.5)]);line(g,q);g.fill(q,'L')
    b=g.poly([(20,22),(32,22),(33.5,36),(18.5,36)]);line(g,b);g.fill(b,'V');g.fill({p for p in b if p[0]<=21},'L');g.fill(g.rect(18,22,16,2)&b,'L')
    daisy(g,24,26,out=False)
    bloom(g,34,33,'L');bloom(g,3,26,'W','O')
    for x,y in ((37,24),(36,28)): g.fill(g.rect(x,y,2,2),'S')
    return g
