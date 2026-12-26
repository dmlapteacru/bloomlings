from easter_kit import *
PAL=dict(S='#8FDCFF',G='#5CC43A',O='#FF8A1E',B='#8E4B22',Y='#FFD31A',P='#FFA6D0',R='#E3357A')
def draw():
    g=A(43,44,'S')
    g.fill(E(20,29,40,30,2.2),'G')
    # trunk
    t=g.poly([(0,0),(9,0),(8,14),(8,29),(11,39),(0,39)]);line(g,t);g.fill(t,'B');g.fill(g.rect(1,14,2,13)|g.rect(4,20,2,14),'O')
    h=E(-20,37,84,20,2.3);line(g,h,only=lambda p:p[0]<12);g.fill(h,'G')
    # the ropes and the crown
    for x in (13,38): r=g.rect(x,6,2,29);line(g,r);g.fill(r,'Y')
    canopy(g,43,11,'P','R',12,step=9)
    for x,y in ((1,2),(10,5),(12,-2),(24,2),(38,1)): bloom(g,x,y)
    # the bunny
    ears(g,[(18,6,6,13,-2),(28,6,6,13,2)])
    m=body(g,E(17,26,19,14,2.4),'P','R')
    s=g.rect(10,35,32,4,1);line(g,s);g.fill(s,'O');g.fill(cut(s,lambda i,j:j>=37),'B')
    body(g,E(16,14,21,15,2.5),'W','S');face(g,26,18,21,4,4,7,shut=True)
    for x in (12,35): body(g,E(x,24,6,6),'W')
    for x in (17,27): q=body(g,E(x,32,9,9),'W');g.fill(E(x+2,35,5,4),'P')
    daisy(g,2,37);daisy(g,38,41)
    return g
