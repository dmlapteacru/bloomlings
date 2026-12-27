from summer_kit import *
BIG=['....OOOOO....','...OOOOOOO...','..YYYYYYYYY..','..YYYWWWYYY..','..YYWWWWWYY..','..YYWWWWWYY..','..YYYWWWYYY..','..YYYYYYYYY..','PP.PPPPPPP.PP','PPP.PPPPP.PPP','PPPP.PPP.PPPP','.PPPPPPPPPPP.','...PPPPPPP...']
SMALL=['..OOOO..','.YYYYYY.','.YYWWYY.','.YYWWYY.','.YYYYYY.','PPPPPPPP','.PPPPPP.']
def draw():
    g=A(46,46,'V')
    g.fill(E(18,1,9,9,2.1),'Y')
    # the hill, the water with the light on it
    body(g,E(1,15,38,24),'N')
    g.fill(g.rect(0,24,46,22),'N');g.fill(g.rect(0,24,46,1),'K')
    for x,y,w in ((10,26,6),(0,44,10),(33,44,11),(38,26,7)): wave(g,x,y,w,'V')
    # the tea house
    m=g.rect(26,15,15,8);line(g,m);g.fill(m,'Y')
    for x in (30,36): g.fill(g.rect(x,15,1,8),'K')
    g.fill(g.rect(31,15,5,8),'O')
    m=g.rect(23,22,21,2);line(g,m);g.fill(m,'B')
    m=g.poly([(28,9),(39,9),(41,12.5),(45,15),(22,15),(26,12.5)]);line(g,m);g.fill(m,'R')
    m=g.poly([(31,5),(36,5),(39,9),(28,9)]);line(g,m);g.fill(m,'R')
    # the blossoming tree
    trunk(g,(9,8),(9,17),(3,26),1.4,2.2,'B')
    for a in ((3,-5,13,11),(-6,-2,14,13),(5,5,11,8)): body(g,E(*a),'P')
    # the lanterns
    pic(g,18,22,SMALL)
    for x,y in ((1,28),(32,28),(16,32)):
        pic(g,x,y,BIG);g.fill(g.rect(x+3,y+14,7,1),'Y') if y+14<45 else None
    for x,y in ((16,14),(20,18),(13,20)): g.fill(g.rect(x,y,2,2),'P')
    return g
