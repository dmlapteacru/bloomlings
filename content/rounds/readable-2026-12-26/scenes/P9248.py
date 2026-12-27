from valentine_kit import *
from lib import *
PAL=dict(T='#FFCB94',S='#8CE2FF',N='#1F6FDD',G='#9AD62F',D='#0F6B50',P='#FF9ECA',R='#E4304F')
def draw():
    g=A(50,50,'S')
    cl(g,17,0,'L')
    # trees: one in blossom, one green
    m=E(-9,-4,21,22)|E(4,-5,12,12);line(g,m);g.fill(m,'P')
    m=E(37,-4,24,22)|E(32,-6,14,13);line(g,m);g.fill(m,'G')
    g.fill(g.rect(0,16,50,14),'D')
    # the water
    g.fill(g.rect(0,29,50,21),'N')
    # lamps at the ends of the bridge
    for x in (3,45):
        g.fill(g.rect(x,9,2,12),'K');q=g.rect(x-2,4,6,5);line(g,q);g.fill(q,'W');pix(g,x-3,0,['...KK...','..KKKK..','.KKKKKK.','KKKKKKKK'])
    # the bridge: its stones and rail
    o={p for p in E(-6,10,62,50,2.1) if p[1]<31};i={p for p in E(8,19,34,34,2.2)}
    b=o-i;line(g,b);g.fill(b,'T');g.fill({p for p in i if p[1]<29},'D');g.fill({p for p in i if p[1]>=29},'N');line(g,i,only=lambda p:p[1]<31)
    r={p for p in b if (p[0],p[1]-3) not in o};g.fill(r,'W');g.fill({p for p in b if (p[0],p[1]-3) in o and (p[0],p[1]-4) not in o},'K')
    hrt(g,20,8,10,'R')
    # lilies
    lily(g,-2,40,w=13);lily(g,39,40,w=13)
    # the swans
    pix(g,7,25,SWAN,'K');pix(g,25,25,SWAN,'K',True)
    g.fill(g.rect(13,47,8,1)|g.rect(29,47,8,1),'S')
    return g
