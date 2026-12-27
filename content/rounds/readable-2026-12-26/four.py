"""The four trial pictures of 2026-12-26 (README.md): python3 four.py writes four.json and prints their numbers."""
from lib import *
SL=['...YYYYY...','.YYWWWWWYY.','.YWYYWYYWY.','YWYYYWYYYWY','YWYYYWYYYWY','YWWWWWWWWWY','YWYYYWYYYWY','YWYYYWYYYWY','.YWYYWYYWY.','.YYWWWWWYY.','...YYYYY...']
def lemonade():
    g=A(38,38,'S')
    g.fill(E(-6,15,12,18)|E(32,15,12,18)|g.rect(0,27,38,11),'G')
    g.fill(g.rect(4,10,30,16),'D')
    g.fill(g.rect(3,11,2,15)|g.rect(33,11,2,15),'B');g.fill(g.rect(5,11,1,15)|g.rect(32,11,1,15),'K')
    awn(g,4,6,'YWYWYWY',2,5,4,{'Y':'O'}) if 0 else awn(g,4,6,'YWYWYWYWY',1,4,3,{'Y':'O'})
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
    return 'P9136',g,set()
def market():
    g=A(42,42,'G')
    g.fill(g.rect(4,11,34,31),'D')
    g.fill(g.rect(2,12,2,30)|g.rect(38,12,2,30),'B');g.fill(g.rect(1,12,1,30)|g.rect(40,12,1,30)|g.rect(4,12,1,30)|g.rect(37,12,1,30),'K')
    awn(g,2,7,'RWRWRWR',3,5,3,{}) if 0 else awn(g,2,7,'RWRWRWRWR',3,4,3,{})
    for y,h in ((26,2),(38,4)): g.fill(g.rect(5,y,32,h),'O');g.fill(g.rect(5,y-1,32,1),'K')
    g.fill(g.rect(5,28,32,1),'K')
    # pineapple
    cr=['..G...G..','G.GG.GG.G','GGGGGGGGG','.GGGGGGG.','..GGGGG..'];g.map(7,12,cr)
    b=E(7,16,9,9);line(g,b,only=lambda p:p[1]>=16);g.fill(b,'Y');g.fill({p for p in b if (p[0]+2,p[1]+2) not in b},'O')
    g.fill({(9,18),(10,19),(11,20),(12,19),(13,18),(10,21),(9,22),(12,21)},'O') if 0 else None
    # melon
    m=E(19,14,17,11);line(g,m);g.fill(m,'G')
    for x in (22,26,31):
        for y in range(14,25):
            o=(1 if y in(14,24) else 0)*(1 if x<26 else -1 if x>27 else 0);g.fill({(x+o,y),(x+1+o,y)}&m,'D')
    # grapes
    for r,(y,xs) in enumerate(((30,(6,11,16)),(34,(8,13)))):
        for x in xs:
            q=g.rect(x,y,4,4,1);line(g,q);g.fill(q,'V')
    g.fill(g.rect(11,28,4,2),'G')
    for x in (6,11,16): g.fill({(x+1,31),(x+1,30)},'W') if 0 else None
    # apples
    for x in (21,):
        q=E(x,31,7,7);line(g,q);g.fill(q,'R');g.fill(g.rect(x+1,33,1,2)|{(x+2,32)},'W');g.fill(g.rect(x+3,29,2,2),'G')
    # a slice
    s=lambda k:{(i,j) for j in range(30,38) for i in range(29,37) if ((i+.5-33)/(4.2-k*.1))**2+((j-29.5)/(8.4-k*1.9))**2<=1}
    q=s(0);line(g,q);g.fill(q,'G');g.fill(s(1),'R');sd={(31,31),(34,31),(32,33)};g.fill(sd,'K')
    # the stall fills the picture: its stripes, posts and counter reach the edges, so several colours are open from the start (crop)
    B=A(38,40,'G');B.a=[r[2:40] for r in g.a[2:42]];return 'P9140',B,{(x-2,y-2) for x,y in sd}
def lunch():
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
    return 'P9144',g,set()
def terrace():
    g=A(38,38,'S')
    g.fill(g.rect(0,17,38,8),'N')
    g.fill(E(-5,10,12,14)|E(31,10,12,14)|g.rect(0,24,38,14),'G')
    f=lambda w:{p for p in E(19-w//2,2,w,24,2) if p[1]<13}
    u=f(34);line(g,u);g.fill(u,'P');g.fill(f(22),'W');g.fill(f(10),'P');g.fill({p for p in u if p[1]>=11 and not(p in f(22) and p not in f(10))},'R')
    g.fill(g.rect(18,14,2,8),'O');g.fill(g.rect(17,14,1,8)|g.rect(20,14,1,8),'K')
    for x,s in ((1,1),(37,-1)):
        q=lambda a,b,w,h:g.rect(x+a if s>0 else x-a-w,b,w,h)
        m=q(0,18,3,18)|q(3,28,8,3)|q(9,31,2,5)|q(3,26,7,2);line(g,m);g.fill(m,'Y');g.fill(q(3,30,8,1)|q(2,18,1,8),'O');g.fill(q(3,26,7,2),'P')
    g.fill(g.rect(18,26,2,10),'O');g.fill(g.rect(17,26,1,10)|g.rect(20,26,1,10),'K')
    t=g.rect(9,22,20,3,1);line(g,t);g.fill(t,'W');b=g.rect(14,35,10,2);line(g,b);g.fill(b,'O')
    for x,c in ((11,'R'),(23,'O')):
        b=g.rect(x,16,4,5);line(g,b);g.fill(b,c);g.fill(g.rect(x,16,4,1),'W')
    return 'P9142',g,set()
FS=(lemonade,market,lunch,terrace)
def make():
    o=[]
    for f in FS:
        c,g,keep=f();R=tidy(g.rows(),keep);cols=sorted({c for r in R for c in r});P,D=tune(PAL,cols);t,R0,p0=load('summer-fest',c);cnt=collections.Counter(c for r in R for c in r);N=sum(cnt.values())
        print(c,t,f'{len(R[0])}x{len(R)}',N,'k',len(cols),'patches,tiny',patches8(R),D[:2],{k:round(100*v/N) for k,v in cnt.most_common()})
        o.append((c,t,R0,p0,R,P))
    return o
if __name__=='__main__':
    o=make();json.dump({x[0]:dict(title=x[1],rows=x[4],pal=x[5]) for x in o},open(os.path.dirname(os.path.abspath(__file__))+'/four.json','w'),ensure_ascii=False,indent=1)
