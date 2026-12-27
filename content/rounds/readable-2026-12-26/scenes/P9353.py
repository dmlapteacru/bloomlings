from easter_kit import *
PAL=dict(S='#8FE3FF',G='#6CCB3A',D='#0B5C4A',R='#E8364A',O='#F2A860',Y='#FFD31A',V='#8A4FE0')
def draw():
    g=A(38,38,'S')
    g.fill(cloud(g,25,1,12,6),'W')
    h=E(-12,11,34,30,2.2)|E(20,13,34,34,2.2);line(g,h);g.fill(h,'D')
    m=E(-10,28,58,30,2.5);line(g,m);g.fill(m,'G')
    # the big mushroom and its face
    s=g.poly([(11,16),(26,16),(25.5,25),(28,34),(9,34),(11.5,25)]);line(g,s);g.fill(s,'O')
    c=E(4,1,29,30,2.2);c={p for p in c if p[1]<17};line(g,c);g.fill(c,'R')
    for x,y,w,h in ((7,8,6,6),(16,2,7,6),(26,9,5,6),(18,11,5,4)): g.fill(E(x,y,w,h,2.3)&c,'W')
    eyes(g,14,21,20,2,3);g.fill(g.rect(17,24,3,1)|{(16,23),(20,23)},'K');g.fill(g.rect(12,23,3,2)|g.rect(22,23,3,2),'R')
    # the little one
    s=g.rect(30,27,4,8);line(g,s);g.fill(s,'O')
    c=E(27,20,10,14,2.2);c={p for p in c if p[1]<28};line(g,c);g.fill(c,'R')
    for x,y in ((28,23),(33,22)): g.fill(E(x,y,4,4)&c,'W')
    # the eggs
    q=pegg(g,1,25,9,11,'V');g.fill(zig(q,29,3,6,1,1),'W')
    q=pegg(g,11,29,8,9,'Y');g.fill(g.rect(11,33,8,2)&q,'V')
    bloom(g,22,31)
    return g
