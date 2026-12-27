from easter_kit import *
PAL=dict(S='#7FD6FF',O='#E98A35',B='#8E4B22',Y='#FFD84A',P='#FF8FC0',V='#8A4FE0',R='#D6286B')
def cup(g,x,y,w,c='O',s='B'):
    p=g.poly([(x-.2,y),(x+w+.2,y),(x+w-2,y+9),(x+2,y+9)]);line(g,p);g.fill(p,c);g.fill({q for q in p if (q[0]-x)//4==1},s)
def donut(g,x,y,c,w=11):
    m=E(x,y,w,7,2.3);line(g,m);g.fill(m,'O');t=E(x,y,w,5,2.3);g.fill(t,c);g.fill(g.rect(x+w//2-1,y+2,3,2),'S' if c!='W' else 'B')
def draw():
    g=A(42,41,'Y')
    # the case under the shelf, the bottom board, the posts
    g.fill(g.rect(0,31,42,10),'S');g.fill(g.rect(0,39,42,2),'O');g.fill(g.rect(3,31,36,1),'K')
    for x,k in ((0,2),(40,39)): g.fill(g.rect(x,5,2,36),'B');g.fill(g.rect(k,5,1,34),'K')
    for x,c,w in ((3,'P',12),(16,'W',11),(28,'V',11)): donut(g,x,32,c,w)
    # bunny cakes
    cup(g,3,22,12,'V','S');small_bunny(g,3,15,12,10,7,body_h=0,ew=2,near=1)
    cup(g,16,22,12,'P','R');small_bunny(g,16,15,12,10,7,body_h=0,ew=2,near=1,c0='O',sh='B',inn='B',ck='R')
    # the Easter cake
    b=g.rect(30,20,8,11);line(g,b);g.fill(b,'O');g.fill(g.rect(36,20,2,11),'B')
    i=E(29,13,10,9,2.3)|g.rect(30,20,2,4)|g.rect(36,20,2,4);line(g,i);g.fill(i,'W')
    for x,y,c in ((31,16,'P'),(35,15,'V'),(34,19,'P')): g.fill(g.rect(x,y,2,2),c)
    k=E(32,9,4,4);line(g,k);g.fill(k,'R')
    # the awning
    awn(g,0,4,'PWPWPWP',0,6,1,{},2)
    return g
