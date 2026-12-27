from easter_kit import *
PAL=dict(S='#6FD0FF',G='#4DBB3C',D='#0B5C4A',L='#DDF58A',Y='#FFC81A',P='#FF8FC0',V='#8A4FE0')
def draw():
    g=A(48,48,'S')
    g.fill(cloud(g,35,3,16,8),'W')
    # hedge and fence
    h=E(-6,15,24,24,2.2)|E(28,14,28,26,2.2);line(g,h);g.fill(h,'D')
    picket(g,0,20,10,10,gap=3)
    g.fill(g.rect(0,31,48,17),'G');g.fill(g.rect(0,30,48,1),'K')
    # blossom in the corner
    m=E(-8,-8,18,18)|E(4,-9,15,15)|E(-6,4,12,12);line(g,m);g.fill(m,'P')
    for x,y in ((1,1),(9,-1),(0,9)): bloom(g,x,y)
    # Sprig in his tunic of leaves
    b=body(g,E(14,30,16,20,2.4),'L')
    sprig(g,8,3)
    k=cut(b,lambda i,j:j>=36+(2 if (i-14)%6 in (0,1) else 0));g.fill(k,'G');g.fill({p for p in b-k if (p[0],p[1]+1) in k},'K')
    g.fill(g.rect(31,8,3,1)|g.rect(32,9,4,3)|{(36,10),(37,11)},'G')
    # the eggs
    q=pegg(g,31,26,16,20,'V');g.fill(zig(q,32,3,6,2,31),'Y');g.fill(zig(q,39,3,6,2,31),'W');g.fill(g.rect(35,28,2,2),'W')
    a=E(27,34,8,6);body(g,a,'L')
    q=pegg(g,12,37,9,11,'Y');g.fill(g.rect(12,41,9,3)&q,'P')
    q=leaf(g,4.4,48,-.4,40,4)|leaf(g,4.6,48,9.4,40,4)|g.rect(4,39,1,9);g.fill(q,'D');tulip(g,1,31,'P','V')
    daisy(g,24,41)
    return g
