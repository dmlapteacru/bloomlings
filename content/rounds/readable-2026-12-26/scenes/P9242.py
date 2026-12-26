from valentine_kit import *
from lib import *
PAL=dict(N='#2238A0',O='#F2902E',B='#7A3517',Y='#FFD84A',P='#FF93C4',R='#E0183F')
def draw():
    g=A(39,39,'N')
    # the window's cross and stars
    g.fill(g.rect(18,0,3,24)|g.rect(6,4,27,2),'O')
    g.fill(g.rect(12,1,2,2)|g.rect(25,1,2,2),'Y')
    # steam: a curl and a heart
    pix(g,11,7,['..WW','.WWW','WWW.','WW..','WWW.','.WWW','..WW','.WWW'])
    g.fill(hm(23,8,7),'W')
    curtain(g,0,9,4,8,19,26,'P','R','Y');curtain(g,1,9,4,8,19,26,'P','R','Y')
    # the table
    g.fill(g.rect(0,25,39,14),'B');g.fill(g.rect(0,24,39,1),'K');g.fill(g.rect(0,25,39,2),'O')
    # two mugs with cocoa
    for x,f in ((7,0),(21,1)):
        h=g.rect(x-3 if not f else x+9,19,5,8,1)-(g.rect(x-1,21,2,4) if not f else g.rect(x+10,21,2,4));line(g,h);g.fill(h,'W')
        b=g.rect(x,17,11,13)-g.rect(x,29,1,1)-g.rect(x+10,29,1,1);line(g,b);g.fill(b,'W')
        g.fill(g.rect(x,17,11,2),'B')
        q=g.rect(x+2,15,3,3)|g.rect(x+6,15,3,3);line(g,q);g.fill(q,'P')
        g.fill(hm(x+2,20,7),'R')
    # a napkin and two heart cookies
    n=g.poly([(-1,33),(11,33),(15,40),(-1,40)]);line(g,n);g.fill(n,'P');g.fill(g.rect(0,36,18,2)&n,'W')
    for x,c in ((17,'R'),(28,'P')): hrt(g,x,30,9,'O',None,None);g.fill(hm(x+2,31,5),c)
    return g
