from summer_kit import *
def draw():
    g=A(44,44,'S')
    cloud(g,2,2,14,7);cloud(g,15,10,10,5)
    body(g,E(-10,14,34,20),'D');body(g,E(20,17,44,20),'D')
    # the far field
    m=g.rect(0,21,44,22);line(g,m);g.fill(m,'Y')
    # the mill
    b=g.poly([(29.5,12),(38.5,12),(41.3,28),(26.7,28)]);line(g,b);g.fill(b,'W')
    r={p for p in E(27,3,14,18,2.1) if p[1]<13};line(g,r);g.fill(r,'R')
    d=g.rect(32,20,4,8)-{(32,20),(35,20)};line(g,d);g.fill(d,'B')
    for a in (45,135,225,315):
        t=math.radians(a);cx,cy=34,12.5;dx,dy=math.cos(t),math.sin(t);nx,ny=-dy,dx
        P=[(cx+dx*1-nx*.8,cy+dy*1-ny*.8),(cx+dx*13-nx*.8,cy+dy*13-ny*.8),(cx+dx*13+nx*2.6,cy+dy*13+ny*2.6),(cx+dx*4+nx*2.6,cy+dy*4+ny*2.6)]
        m=g.poly(P);line(g,m);g.fill(m,'O')
    k=disc(34,12.5,1.6);line(g,k);g.fill(k,'B')
    # the leaves and the flowers
    m=g.rect(0,30,44,16)|E(-6,27,24,10)|E(12,26,14,12)|E(28,28,20,8);line(g,m);g.fill(m,'G')
    for a,b,c in (((9,44),(8,38),(-2,37)),((26,44),(26,37),(33,33)),((22,34),(28,33),(30,30)),((40,44),(40,39),(47,38))): leaf(g,a,b,c,2.3,.6,'D')
    pic(g,16,20,SUN_S,dict(C='Y',M='B',E='O'))
    for x,y in ((0,23),(29,29),(13,31)): pic(g,x,y,SUN,dict(C='Y',M='B',E='O'))
    return g
