from valentine_kit import *
from lib import *
PAL=dict(O='#F2A15C',B='#7B3A1C',Y='#FFE668',P='#FF8FC0',G='#58B036',R='#DC1F4B')
def draw():
    g=A(48,47,'O')
    # greenery at the corner, the sign over the shop
    m=E(-7,-4,17,15);line(g,m);g.fill(m,'G')
    s=E(8,-3,33,13,3);line(g,s);g.fill(s,'W');g.fill(E(10,-1,29,9,3),'B');hrt(g,19,-1,11,'P','R','W')
    # the shop window
    f=g.rect(9,17,26,22);line(g,f);g.fill(f,'B');g.fill(g.rect(11,17,22,20),'Y')
    # upper shelf: chocolates in paper cups
    for x,c in ((12,'P'),(24,'W')):
        pix(g,x,19,[r.replace('C',c) for r in ['..CCCC..','.CCCCCC.','CCCCCCCC','CCBBBBCC','BBBBBBBB','.OOOOOO.','.OOOOOO.']],'K')
    g.fill(g.rect(11,26,22,1),'K');g.fill(g.rect(11,27,22,1),'B')
    # lower shelf: a heart of chocolates, a cake on its stand
    hrt(g,11,29,10,'R',None,'W')
    p=g.rect(23,36,10,1);line(g,p,only=lambda p:p[0]<33);g.fill(p,'W')
    c=g.rect(24,31,8,4);line(g,c);g.fill(c,'B');g.fill(g.rect(24,31,8,2)|g.rect(25,33,2,1)|g.rect(29,33,2,1),'P')
    # the door
    d=g.rect(36,17,11,29);line(g,d);g.fill(d,'B');q=g.rect(38,20,7,11);line(g,q);g.fill(q,'Y');g.fill(hm(39,23,5),'R');g.fill(g.rect(38,35,2,3),'Y')
    # awning
    awn(g,9,7,'PWPWPWPWP',1,5,3,{})
    # the wall below the window
    q=g.rect(9,39,26,2);line(g,q);g.fill(q,'W')
    # a rose in a white pot
    v=g.poly([(0,40),(8,40),(7,48),(1,48)]);line(g,v);g.fill(v,'W')
    pix(g,0,36,['GG....GG','GGG..GGG','.GGGGGG.','...GG...'],'K')
    rosy(g,0,28,'P','R',8)
    return g
