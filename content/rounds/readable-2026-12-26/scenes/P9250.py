from valentine_kit import *
from lib import *
PAL=dict(N='#2A3FB5',S='#9CCBFF',B='#8A4630',D='#0F6B50',Y='#FFE04A',O='#FF8A1F',R='#EE1C4A')
def fir(g,x,y,w):
    m=set()
    for k in range(2): m|=g.poly([(x+w/2,y+k*4-1),(x+w/2+w*(.28+.11*k),y+k*4+6),(x+w/2-w*(.28+.11*k),y+k*4+6)])
    line(g,m);g.fill(m,'D');return m
def draw():
    g=A(39,37,'N')
    for x,y in ((10,2),(15,7)): g.fill(g.rect(x,y,2,2),'W')
    g.fill(E(-8,24,30,20),'S')
    # the cottage: chimney, front, the steep roof under snow
    c=g.rect(33,1,4,9);line(g,c);g.fill(c,'B');q=g.rect(32,-1,6,3);line(g,q);g.fill(q,'W')
    w=g.rect(19,14,21,18)|g.poly([(19,14.5),(38,14.5),(28.5,5)]);line(g,w);g.fill(w,'B')
    r=g.poly([(28.5,1),(44,16.5),(38.5,16.5),(28.5,6.5),(18.5,16.5),(13,16.5)]);line(g,r);g.fill(r,'W')
    u=g.poly([(28.5,5),(40,16.5),(38.5,16.5),(28.5,6.5),(18.5,16.5),(17,16.5)]);g.fill(u&r,'S')
    # the window with its hearts
    f=g.rect(22,17,14,12);line(g,f);g.fill(f,'O');g.fill(g.rect(23,18,5,10)|g.rect(30,18,5,10),'Y')
    for x in (23,30): g.fill(hm(x,20,5),'R')
    # the lantern
    g.fill(g.rect(3,12,2,20),'K');q=g.rect(1,6,6,6);line(g,q);g.fill(q,'Y');pix(g,0,2,['...WW...','..WWWW..','.WWWWWW.','WWWWWWWW'],'K')
    # snow in front, a fir
    s=E(12,30,34,20)|E(-10,30,30,20);line(g,s);g.fill(s,'W')
    fir(g,29,28,11)
    # the snowman
    b=E(6,24,15,13);body(g,b,'W','S',k=2)
    h=E(8,14,11,11);body(g,h,'W','S',k=2)
    c=g.rect(7,24,13,3,1)|g.rect(9,26,3,6);line(g,c);g.fill(c,'R')
    g.fill(g.rect(9,8,9,6)|g.rect(7,14,13,1),'K');g.fill(g.rect(9,11,9,3),'R')
    g.fill(g.rect(11,17,2,3)|g.rect(15,17,2,3)|g.rect(14,29,2,2)|g.rect(14,33,2,2),'K')
    n=g.rect(14,20,5,2);g.fill(n,'O');g.fill({(10,21),(11,22),(12,23),(13,23)},'K')
    return g
