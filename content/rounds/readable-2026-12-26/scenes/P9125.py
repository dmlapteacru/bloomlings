from summer_kit import *
def draw():
    g=A(39,39,'S')
    cloud(g,17,8,12,6)
    g.fill(g.rect(0,17,39,16),'N');g.fill(g.rect(0,16,39,1),'K');wave(g,11,19,8,'S')
    # the sand
    m=E(-6,29,51,20,2.2);line(g,m,'W');g.fill(m,'Y')
    # the palms
    trunk(g,(9,7),(3,16),(4,36),1.4,2,'B');trunk(g,(37,-2),(33,14),(35,35),1.4,2,'B')
    for a,b,c in (((9,7),(3,5),(-1,15)),((9,7),(14,7),(14,15)),((9,6),(3,0),(-5,4)),((9,6),(15,-1),(21,5))): leaf(g,a,b,c,2.3,.6,'G','D')
    for a,b,c in (((38,-1),(28,-1),(25,8)),((38,0),(37,4),(40,10))): leaf(g,a,b,c,2.3,.6,'G','D')
    # the hammock: the ropes round the trunks, a pillow, the striped cloth
    for a,b in (((2,19),(9,22)),((36,18),(31,22))): beam(g,a,b,.8,'W')
    m=E(10,18,8,8,2.6);line(g,m);g.fill(m,'Y');g.fill(g.rect(12,19,2,2),'W')
    m=set()
    for x in range(8,33):
        u=(x+.5-20.5)/12.5;m|={(x,y) for y in range(round(25-3.6*u*u),round(34-8*abs(u)**2.6))}
    line(g,m);stripes(g,m,'WR',4.2,6);g.fill({(x,y) for x,y in m if (x,y-3) not in m},'K');g.fill({(x,y) for x,y in m if (x,y-2) not in m},'R')
    pic(g,1,29,F9,dict(C='R',M='Y'))
    return g
