from valentine_kit import *
from lib import *
PAL=dict(N='#2238A0',O='#F2902E',B='#7A3517',Y='#FFD84A',P='#FF93C4',R='#E0183F',S='#8FD8FF')
def draw():
    g=A(41,38,'N')
    # the window's cross, sill and stars
    g.fill(g.rect(19,0,3,16)|g.rect(6,4,29,2)|g.rect(5,15,31,3),'O')
    g.fill(g.rect(13,1,2,2)|g.rect(26,1,2,2),'Y')
    # steam: a curl and a heart
    pix(g,12,6,['..WW','.WWW','WWW.','WW..','WWW.','.WWW','..WW'])
    g.fill(hm(24,7,7),'W')
    for s in (0,1): curtain(g,s,10,5,8,13,25,'P','R','Y')
    g.fill(g.rect(0,0,9,2)|g.rect(32,0,9,2),'P')
    # the table
    g.fill(g.rect(0,25,41,13),'B');g.fill(g.rect(0,24,41,1),'K');g.fill(g.rect(0,25,41,2),'O')
    # two mugs with cocoa, touching
    for x,f in ((9,0),(21,1)):
        h=g.rect(x-5,18,8,9,2) if not f else g.rect(x+8,18,8,9,2);line(g,h);g.fill(h,'W')
        i=g.rect(x-3,20,2,5) if not f else g.rect(x+12,20,2,5);g.fill(i,'K');g.fill({p for p in i if p[0] in (x-2,x+12) and 21<=p[1]<=23},'P')
        b=g.rect(x,17,11,13)-g.rect(x,29,1,1)-g.rect(x+10,29,1,1);line(g,b);g.fill(b,'W');g.fill({p for p in b if (p[0]+2,p[1]) not in b or (p[0]+2,p[1]+2) not in b},'S')
        g.fill(g.rect(x,17,11,2),'B')
        q=g.rect(x+2,14,3,4)|g.rect(x+6,14,3,4);line(g,q);g.fill(q,'P')
        g.fill(hm(x+2,20,7),'R')
    # a napkin and two heart cookies on a plate
    n=g.poly([(-1,31),(9,31),(11,39),(-1,39)]);line(g,n);g.fill(n,'P');g.fill(hm(1,32,7),'W')
    d=E(14,31,25,6,2.6);line(g,d,only=lambda p:p[1]>30);g.fill(d,'S')
    for x,c in ((17,'R'),(27,'P')): hrt(g,x,29,9,'O',None,None);g.fill(hm(x+2,30,5),c)
    return g
