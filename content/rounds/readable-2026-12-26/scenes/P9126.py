from summer_kit import *
def draw():
    g=A(43,43,'S')
    # the palm
    trunk(g,(6,6),(2,16),(3,30),1.4,2,'B')
    leaf(g,(6,5),(1,5),(-2,14),2.4,.6,'G','D');leaf(g,(5,4),(1,0),(-5,3),2.3,.6,'G','D')
    body(g,E(35,18,14,14),'G')
    # the hut
    g.fill(g.rect(11,12,28,17),'D')
    for x in (10,37): m=g.rect(x,12,3,17);line(g,m);g.fill(m,'B')
    # the roof in two layers of thatch
    def thatch(P,x0,n,y,T):
        r=g.poly(P);w=len(T[0])
        for k in range(n):
            for j,t in enumerate(T): r|={(x0+k*w+i,y+j) for i,c in enumerate(t) if c!='.'}
        line(g,r);g.fill(r,'Y');g.fill({p for p in r if p[1]>=y-1},'O')
    thatch([(12,4),(36,4),(42,12),(6,12)],6,6,12,('######','.####.','..##..'));thatch([(17,-1),(31,-1),(36,5),(12,5)],12,4,5,('######','.####.','..##..'))
    # the drinks: a tall glass, a coconut, a cocktail
    b=g.rect(14,20,6,7);line(g,b);g.fill(b,'S');g.fill(g.rect(14,20,6,2),'W')
    m=E(18,18,4,4);line(g,m);g.fill(m,'Y')
    beam(g,(27,20),(29,15.5),.8,'P',False)
    b=E(23,16,8,12,2.2)&g.rect(23,20,8,8);line(g,b);g.fill(b,'B');g.fill(g.rect(23,20,8,2)&b,'W')
    b=g.rect(33,19,3,8);line(g,b);g.fill(b,'P');g.fill(g.rect(33,19,3,2),'Y')
    # the counter and its bunting
    m=g.rect(9,32,31,12);line(g,m);g.fill(m,'O');g.fill(g.rect(9,40,31,3),'B')
    m=g.rect(7,28,36,3);line(g,m);g.fill(m,'Y')
    bunting(g,(15,21,27,33),31,'PWPW',5,6)
    g.fill(g.rect(0,40,9,3)|g.rect(41,40,3,3),'G')
    # the menu
    m=g.rect(0,26,13,15);line(g,m);g.fill(m,'Y')
    g.fill(g.rect(2,28,9,11),'D');g.map(3,29,['PPPPPPP','.PPPPP.','..PPP..','...W...','...W...','...W...','.WWWWW.'])
    pic(g,30,0,F11,dict(C='P',M='Y'))
    return g
