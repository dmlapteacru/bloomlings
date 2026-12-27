from lib import *
SL=['...YYYYY...','.YYWWWWWYY.','.YWYYWYYWY.','YWYYYWYYYWY','YWYYYWYYYWY','YWWWWWWWWWY','YWYYYWYYYWY','YWYYYWYYYWY','.YWYYWYYWY.','.YYWWWWWYY.','...YYYYY...']
def draw():
    g=A(38,38,'S')
    g.fill(E(-6,15,12,18)|E(32,15,12,18)|g.rect(0,27,38,11),'G')
    g.fill(g.rect(4,10,30,16),'D')
    g.fill(g.rect(3,11,2,15)|g.rect(33,11,2,15),'B');g.fill(g.rect(5,11,1,15)|g.rect(32,11,1,15),'K')
    awn(g,4,6,'YWYWYWYWY',1,4,3,{'Y':'O'})
    m={(13+i,1+j) for j,r in enumerate(SL) for i,c in enumerate(r) if c!='.'};line(g,m);g.map(13,1,SL)
    # the counter
    g.fill(g.rect(1,25,36,1),'K');g.fill(g.rect(1,26,36,3),'B');g.fill(g.rect(3,29,32,9),'O');g.fill(g.rect(3,29,32,1),'K')
    g.fill(g.rect(11,30,1,8),'K')
    # two glasses
    for x in (7,14):
        g.fill(g.rect(x+3,13,1,4)|{(x+4,13)},'R');b=g.rect(x,17,5,8);line(g,b,only=lambda p:p[1]>16);g.fill(b,'Y');g.fill(g.rect(x,17,5,1),'W');g.fill(g.rect(x+4,18,1,7)|g.rect(x+3,22,1,3),'O')
    # the jug
    h=g.rect(29,16,3,6);line(g,h);g.fill(h,'W');b=g.rect(21,14,8,11,1);line(g,b);g.fill(b,'W');g.fill(g.rect(22,17,6,7),'Y');g.fill(g.rect(26,17,2,7)|g.rect(24,22,2,2),'O');g.fill(g.rect(30,18,1,2),'D')
    # a crate of lemons
    for x in (19,25,31):
        q=E(x,28,5,5);line(g,q);g.fill(q,'Y');g.fill({p for p in q if p[0]>=x+4 or p[1]>=32},'O')
    c=g.rect(18,32,18,6);g.fill(c,'B');g.fill(g.rect(17,31,20,1)|g.rect(17,32,1,6)|g.rect(36,32,1,6)|g.rect(18,35,18,1),'K')
    return g
