from summer_kit import *
BURGER=['..OOOOOO..','.OOOOOOOO.','OOOOOOOOOO','GGGGGGGGGG','BBBBBBBBBB','BBBBBBBBBB','YYYYYYYYYY','OOOOOOOOOO','.OOOOOOOO.']
LAMP=['.BBB.','BBBBB','YYYYY','YWWWY','YWWWY','YWWWY','YYYYY','BBBBB']
def draw():
    g=A(41,41,'P')
    g.fill(g.rect(0,9,41,9),'O')
    s=E(19,10,16,15,2);g.fill(s,'Y')
    g.fill(g.rect(0,17,41,12),'V');g.fill(g.rect(0,16,41,1),'K')
    # the trunk
    m=g.rect(-1,6,4,24);line(g,m);g.fill(m,'B')
    # the branch, the bulbs
    P=bez((10,1),(25,7),(40,1));rope(g,P)
    leaf(g,(-2,10),(3,3),(14,2),1.7,.9,'B',None,2.3)
    for a in ((-6,-7,13,12),(5,-7,12,8),(34,-6,14,12)): body(g,E(*a),'G')
    for x,y in ((13,4),(20,5),(27,5),(34,4)): bulb(g,x,y,'Y',4,4);g.fill(g.rect(x+1,y+1,2,2),'W')
    # the lawn
    g.fill(g.rect(0,30,41,11),'G');g.fill(g.rect(0,29,41,1),'K')
    # the grill: legs, the bowl, the grate, the food
    for a,b in (((26.5,33),(23.5,40)),((34.5,33),(37.5,40))): beam(g,a,b,.9,'B')
    b={p for p in E(22,18,17,19,2.1) if p[1]>=27};line(g,b);g.fill(b,'R');g.fill(g.rect(24,29,2,2),'W')
    for x in (27,31,35): g.fill(g.rect(x,31,2,2),'Y')
    r=g.rect(21,25,19,2);line(g,r);g.fill(r,'W')
    g.fill(g.rect(19,22,22,1),'K')
    for x,w,c in ((21,5,'B'),(27,3,'R'),(31,5,'B'),(37,3,'G')): m=g.rect(x,20,w,5,0);line(g,m);g.fill(m,c)
    # the table under its striped cloth
    for x in (2,12): m=g.rect(x,34,2,7);line(g,m);g.fill(m,'B')
    t=g.rect(-1,29,18,6);line(g,t);stripes(g,t,'RW',3,2)
    pic(g,0,20,LAMP);pic(g,6,19,BURGER)
    return g
