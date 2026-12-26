from valentine_kit import *
from lib import *
PAL=dict(B='#7E3A22',S='#7FDCFF',D='#0E6A48',G='#7CC92F',P='#FF9CC8',Y='#FFCF1F')
def draw():
    g=A(40,40,'S')
    cl(g,18,2,'L')
    # a tree and the cottage before it
    m=E(-8,-5,18,18)|E(20,14,24,16);line(g,m);g.fill(m,'D')
    w=g.rect(2,12,15,14)|g.poly([(2,12.5),(17,12.5),(9.5,5)]);line(g,w);g.fill(w,'W')
    r=g.poly([(9.5,1),(22,14),(17.5,14),(9.5,6),(1.5,14),(-3,14)]);line(g,r);g.fill(r,'P')
    q=g.rect(6,13,6,6);line(g,q);g.fill(q,'Y');g.fill(g.rect(9,13,1,6)|g.rect(6,16,6,1),'K') if 0 else None
    # meadow, hedge and fence, stepping stones
    g.fill(g.rect(0,26,40,14),'G')
    h=E(-4,20,12,12)|E(5,21,10,8);g.fill(h,'D');pickets(g,0,23,3,9,'D')
    g.fill(E(12,33,10,3)|E(9,38,13,4),'W')
    # the mailbox on its post
    p=g.rect(24,29,5,12);line(g,p);g.fill(p,'B')
    b=(E(23,11,16,16,2.6)|g.rect(21,11,10,8)|g.rect(21,18,18,11));line(g,b);g.fill(b,'R');g.fill(g.rect(21,27,18,2),'B');g.fill(g.rect(28,13,7,2),'P')
    f=E(14,11,13,14,2.6)|g.rect(14,17,13,12);line(g,f);g.fill(f,'P');i=E(16,13,9,12,2.6)|g.rect(16,18,9,9);g.fill(i,'B')
    e=g.rect(16,18,9,9);g.fill(e,'W')
    g.fill(hm(17,20,7),'R')
    s=g.rect(32,2,6,4)|g.rect(32,2,2,9);line(g,s);g.fill(s,'Y')
    blossom(g,31,31,'P','Y','K',big=True);blossom(g,1,33,'P','Y','K',big=False)
    return g
