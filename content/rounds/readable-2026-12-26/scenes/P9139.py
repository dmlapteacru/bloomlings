from summer_kit import *
def draw():
    g=A(38,38,'S')
    cloud(g,7,0,10,5);cloud(g,29,4,12,5)
    m=g.poly([(10,18),(19,4),(21,2),(23,4),(35,18)]);line(g,m);g.fill(m,'N');g.fill({p for p in m if p[1]<7+(p[0]%4>1)},'W')
    for a in ((-8,9,22,16),(23,10,24,16)): body(g,E(*a),'G')
    # the house
    m=g.rect(3,11,7,5);line(g,m);g.fill(m,'W');g.fill(g.rect(5,13,2,3),'B');m=g.poly([(6.5,4),(12.5,11),(.5,11)]);line(g,m);g.fill(m,'R')
    # the lake
    g.fill(g.rect(0,17,38,21),'N');g.fill(g.rect(0,16,38,1),'K')
    for x,y,w in ((12,18,8),(1,35,9),(16,36,9)): wave(g,x,y,w,'S')
    pic(g,27,17,DUCK)
    # the boat, seen a little from above
    H=set();R_=set();I=set()
    for x in range(0,29):
        u=(x+.5-14.5)/14.5;yc=24.7-5*max(0,-u-.25)**1.5-1.5*max(0,u-.3)**1.5;h=3*(1-abs(u)**(2 if u<0 else 4))**.75
        for y in range(16,38):
            Y=y+.5
            if abs(Y-yc)<=h+.6: R_.add((x,y))
            if abs(Y-yc)<=h-.9 and abs(u)<.84: I.add((x,y))
            if yc<=Y<=yc+10*(1-abs(u)**(2.4 if u<0 else 6))**.8: H.add((x,y))
    m=H|R_;line(g,m);g.fill(m,'R');g.fill({p for p in m if p[1]>=31},'W')
    line(g,R_,only=lambda p:p in m);g.fill(R_,'W');g.fill(I,'B')
    for x in (8,17): g.fill(g.rect(x,18,4,12)&I,'O')
    # the pier
    for x in (30,36): m=g.rect(x,28,3,12);line(g,m);g.fill(m,'B')
    m=g.rect(29,32,12,3);line(g,m);g.fill(m,'O')
    return g
