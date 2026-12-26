from lib import *
def draw():
    g=A(40,40,'S')
    c=E(3,4,9,6)|E(8,2,8,8)|E(12,5,9,5);g.fill(c,'W')
    g.fill(g.rect(0,14,40,11),'N')
    for m,c in ((g.poly([(30,1),(30,12),(21,12)]),'W'),(g.poly([(32,3),(39,12),(32,12)]),'R'),(g.poly([(20,13.5),(40,13.5),(36.5,17.5),(24,17.5)]),'B')): line(g,m);g.fill(m,c)
    g.fill(g.rect(0,24,40,1),'K');g.fill(g.rect(0,25,40,15),'W');g.fill(g.rect(0,37,40,3),'R')
    d={p for p in E(3,13,14,14) if p[1]<21};line(g,d);g.fill(d,'R');g.fill(g.rect(6,15,2,3),'W')
    b=g.poly([(3,22),(17,22),(14.6,35),(5.4,35)]);line(g,b);g.fill(b,'Y');g.fill({p for p in b if (p[0]+3,p[1]) not in b or p[1]>=33},'O')
    # the juice
    b=g.rect(30,20,8,14);line(g,b);g.fill(b,'O');g.fill(g.rect(30,20,8,2),'W');g.fill(g.rect(31,24,2,8),'Y')
    # a plate with a sandwich
    pl=g.rect(17,33,12,2,0);line(g,pl);g.fill(pl,'S')
    T=['.....YO.....','....YYYO....','...YYYYYO...','..YYYYYYYO..','.YYYYYYYYYO.','RRRRRRRRRRRR','GGGGGGGGGGGG','YYYYYYYYYYOO','YYYYYYYYYYOO']
    m={(17+i,24+j-1) for j,r in enumerate(T) for i,c in enumerate(r) if c!='.'};line(g,m);g.map(17,23,T)
    return g
