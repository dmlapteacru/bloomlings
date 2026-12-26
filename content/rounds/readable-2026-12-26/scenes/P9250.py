from valentine_kit import *
from lib import *
PAL=dict(N='#2A3FB5',S='#9CCBFF',B='#8A4630',D='#0F6B50',Y='#FFE04A',O='#FF8A1F',R='#EE1C4A')
def fir(g,x,y,w):
    m=set()
    for k in range(2): m|=g.poly([(x+w/2,y+k*4-1),(x+w/2+w*(.28+.11*k),y+k*4+6),(x+w/2-w*(.28+.11*k),y+k*4+6)])
    line(g,m);g.fill(m,'D');return m
def draw():
    g=A(39,37,'N')
    for x,y in ((10,2),(12,9),(16,5)): g.fill(g.rect(x,y,2,2),'W')
    # snow hills
    g.fill(E(-8,24,30,20),'S')
    # the cottage: chimney, walls, snowy roof
    c=g.rect(30,1,5,8);line(g,c);g.fill(c,'B');q=g.rect(29,-1,7,3);line(g,q);g.fill(q,'W')
    w=g.rect(20,14,20,18);line(g,w);g.fill(w,'B')
    r=E(16,4,30,22,2.2);r={p for p in r if p[1]<14 or (p[0]<21 and p[1]<17)};line(g,r);g.fill(r,'W')
    g.fill({p for p in r if (p[1]>=12 and p[0]>22) or p[1]>=15},'S')
    # the window with its hearts
    f=g.rect(23,16,16,12);line(g,f);g.fill(f,'O');g.fill(g.rect(25,18,12,8),'Y');g.fill(g.rect(30,18,2,8),'O')
    for x in (25,32): g.fill(hm(x,20,5),'R')
    # the lantern
    g.fill(g.rect(3,12,2,20),'K');q=g.rect(1,6,6,6);line(g,q);g.fill(q,'Y');s=pix(g,0,2,['...WW...','..WWWW..','.WWWWWW.','WWWWWWWW'],'K')
    # snow in front, a fir
    s=E(12,28,34,20)|E(-10,30,30,20);line(g,s);g.fill(s,'W')
    fir(g,30,28,11)
    # the snowman
    b=E(6,24,15,13);body(g,b,'W','S',k=2)
    h=E(8,14,11,11);body(g,h,'W','S',k=2)
    c=g.rect(7,24,13,3,1)|g.rect(9,26,3,6);line(g,c);g.fill(c,'R')
    t=g.rect(9,8,9,6);g.fill(t|g.rect(7,14,13,2),'K');g.fill(g.rect(9,12,9,2),'R')
    g.fill(g.rect(11,18,2,2)|g.rect(15,18,2,2)|g.rect(14,29,2,2)|g.rect(14,33,2,2),'K')
    n=g.rect(14,20,5,2);g.fill(n,'O');g.fill({(11,22),(12,23),(13,23),(14,23)},'K')
    return g
