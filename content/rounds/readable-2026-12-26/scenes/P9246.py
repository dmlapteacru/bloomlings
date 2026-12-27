from valentine_kit import *
from lib import *
PAL=dict(S='#8CE2FF',G='#7CCB2E',D='#0F6B50',B='#7E3F1E',O='#F2A04A',P='#FF9CCB',R='#E3264E')
def draw():
    g=A(41,41,'S')
    cl(g,18,12,'M');cl(g,33,17,'M')
    # bushes and grass
    g.fill(E(30,22,18,20)|E(4,25,14,16),'D');g.fill(g.rect(0,34,41,7),'G')
    # the trunk, the bough
    t=g.poly([(0,4),(9,4),(8,14),(8,28),(12,37),(-1,37)])|g.rect(7,8,36,3)|g.poly([(8,11),(15,11),(8,18)]);line(g,t);g.fill(t,'B')
    # the swing: ropes, back with its heart, seat
    for x in (15,34): r=g.rect(x,11,2,22);line(g,r);g.fill(r,'O')
    b=E(15,21,21,24,2.8);b={p for p in b if p[1]<33};line(g,b);g.fill(b,'O')
    hrt(g,20,23,11,'R',None,'W')
    s=g.rect(13,32,25,3);line(g,s);g.fill(s,'O')
    # the crown and its blossoms
    c=E(-6,-6,17,16)|E(6,-7,15,15)|E(18,-7,14,16)|E(29,-6,17,15);line(g,c);g.fill(c,'P')
    for x,y in ((1,0),(10,-1),(20,0),(31,-1)): blossom(g,x,y,'W','R')
    # flowers in the grass
    blossom(g,2,34,'P','W','K');blossom(g,33,34,'P','W','K')
    return g
