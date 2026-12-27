from valentine_kit import *
from lib import *
PAL=dict(S='#7FD6FF',D='#0F6B50',G='#8CCB34',P='#FF8FC0',R='#E6204A',O='#D97B2C',Y='#FFE04A')
def cottage(g,x,y,w,h):
    """white walls under a red gable; y the eaves"""
    b=g.rect(x,y,w,h);line(g,b);g.fill(b,'W')
    r=g.poly([(x-1.5,y+.01),(x+w+1.5,y+.01),(x+w/2,y-w/2-2)]);line(g,r);g.fill(r,'R')
def draw():
    g=A(37,39,'S')
    cl(g,-6,17,'L');cl(g,31,1,'M')
    # hills
    g.fill(E(-10,26,30,20)|E(14,28,40,20),'D');g.fill(g.rect(0,36,37,3)|E(-6,34,26,10),'G')
    # the cottage and the church
    cottage(g,2,32,8,7);g.fill(g.rect(4,34,4,5),'Y')
    t=g.rect(30,28,5,11);line(g,t);g.fill(t,'W');r=g.poly([(28.5,28),(36.5,28),(32.5,19.5)]);line(g,r);g.fill(r,'R')
    cottage(g,23,34,7,5);g.fill(g.rect(31,30,3,4),'Y')
    # the balloon: a heart in a heart in a heart
    h=heart_mask(5,1,23,19);line(g,h);g.fill(h,'P');g.fill(heart_mask(8,4,17,14),'W');g.fill(hm(11,6,11),'R');dots(g,{(13,8),(14,8),(13,9)},'W')
    # ropes and basket
    g.fill(g.rect(12,16,1,8)|g.rect(20,16,1,8),'K')
    b=g.rect(12,26,9,6,1);line(g,b);g.fill(b,'O');q=g.rect(11,24,11,2);line(g,q);g.fill(q,'Y')
    # a little one flies along
    hrt(g,30,12,5,'R',None,None)
    return g
