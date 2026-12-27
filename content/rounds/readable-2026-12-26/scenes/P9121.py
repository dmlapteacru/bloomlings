from summer_kit import *
PAL=dict(Y='#FFDC6B')
def draw():
    g=A(41,41,'S')
    cloud(g,17,1,10,5)
    g.fill(g.rect(0,13,41,16),'N');wave(g,6,22,6,'S')
    # the sail, whole
    for m,c in ((g.poly([(34,0),(34,11),(28.5,11)]),'W'),(g.poly([(36,2),(40,11),(36,11)]),'R'),(g.poly([(28,12.5),(40,12.5),(37.5,16),(30.5,16)]),'O')): line(g,m);g.fill(m,c)
    # foam, sand
    s={(x,y) for x in range(41) for y in range(41) if y>=28+1.2*math.sin(x/4.2)};g.fill({(x,y-1) for x,y in s}|{(x,y-2) for x,y in s},'W');g.fill(s,'Y')
    # the palm: a whole trunk, four leaves
    trunk(g,(4.6,7),(2.2,22),(3.4,42),1.6,2.1,'O')
    leaf(g,(5,6),(0,6),(-3,15),2.4,.6,'G','D');leaf(g,(5,6),(9,6),(11,14),2.2,.6,'G','D');leaf(g,(4,5),(0,0),(-6,4),2.3,.6,'G','D');leaf(g,(4,5),(8,-1),(16,5),2.4,.6,'G','D')
    # a bush with one flower at its foot
    body(g,E(-3,34,16,12),'G');pic(g,1,31,F9,dict(C='R',M='Y'))
    # the umbrella
    beam(g,(17,19),(15.5,42),1,'O')
    panels(g,dome(17,20.5,10.6,11,5,1.4,5),'RWRWR')
    # the deck chair from its side: two crossed legs, a striped seat
    beam(g,(36,33),(22.5,40),1,'O');beam(g,(23,33),(37.5,40),1,'O')
    k=g.poly([(35.5,20),(40,20),(36.5,33),(32,33)]);t=g.rect(21,30,13,3);line(g,k|t)
    for x,y in k: g.fill({(x,y)},'RW'[(y-19)//3%2])
    for x,y in t-k: g.fill({(x,y)},'RW'[(x-21)//3%2])
    return g
